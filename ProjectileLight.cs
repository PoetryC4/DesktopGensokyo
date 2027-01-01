using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using static System.MathF;

internal static partial class PlayArt
{
    // Only the paint extends past the hit radius. Cache the premultiplied
    // pixels, including their fringe, so a dense ring needs one blit per shot.
    readonly record struct TileKey(Shot Shape,int Radius,int Turn,Color Tone);
    sealed class TileStore
    {
        const int MaxPixels=3*1024*1024;
        readonly Dictionary<TileKey,Bitmap> tiles=new();
        readonly Queue<TileKey> order=new();
        int pixels;

        public Bitmap Get(TileKey key)
        {
            if(tiles.TryGetValue(key,out var tile)) return tile;
            tile=PaintTile(key);
            pixels+=tile.Width*tile.Height;
            while(order.Count>0 && (pixels>MaxPixels || order.Count>=1536))
            {
                var old=order.Dequeue();
                var image=tiles[old];
                pixels-=image.Width*image.Height;
                tiles.Remove(old);
                image.Dispose();
            }
            order.Enqueue(key);
            tiles.Add(key,tile);
            return tile;
        }
    }

    [ThreadStatic] static TileStore? tiles;
    sealed partial class Painter
    {
        void Print(Point p,Shot style,int radius,int turn,Color tone)
        {
            var key=new TileKey(style,Math.Clamp(radius,2,style is Shot.SunOrb or Shot.Moon ? 240 : 72),turn&(Turns-1),tone);
            var tile=(tiles??=new()).Get(key);
            g.DrawImageUnscaled(tile,p.X-tile.Width/2,p.Y-tile.Height/2);
        }
    }

    static Color Blend(Color a,Color b,float k)
    {
        k=Math.Clamp(k,0,1);
        return Color.FromArgb((int)Round(a.R+(b.R-a.R)*k),(int)Round(a.G+(b.G-a.G)*k),
            (int)Round(a.B+(b.B-a.B)*k));
    }

    // Keep the background visible through the large hollow shells. The
    // small beads instead have a clean white centre and a fine chromatic rim.
    static Color Pearl(Shot style,float d,int r,Color tone,Color edge,Color dark)
    {
        float u=d/r;
        if(style==Shot.Bubble)
        {
            if(u<.28f) return Color.FromArgb(104,Blend(Ink,edge,.28f));
            if(u<.65f)
            {
                float a=(u-.28f)/.37f;
                return Color.FromArgb((int)(104+151*a),Blend(dark,tone,a*a));
            }
            if(u<.87f) return Blend(tone,Color.White,(u-.65f)/.22f);
            if(u<1.01f) return Color.White;
            if(d<=r+1.2f) return Color.FromArgb(220,Blend(tone,Color.White,.5f));
            return Color.FromArgb((int)(118*Pow(Max(0,1-(u-1)*2.25f),2)),tone);
        }
        if(style==Shot.SunOrb)
        {
            if(u<.88f) return Blend(Color.White,tone,.19f*Pow(u/.88f,5));
            if(u<1) return Blend(Color.White,tone,.19f+.24f*(u-.88f)/.12f);
            return Color.FromArgb((int)(228*Pow(Max(0,1-(u-1)/.39f),2)),tone);
        }
        bool small=style is Shot.Small or Shot.Pellet;
        float core=small ? .61f : .52f;
        if(u<=core) return Color.White;
        if(u<=.82f) return Blend(Color.White,tone,(u-core)/(.82f-core));
        if(u<=1) return Blend(tone,edge,(u-.82f)/.18f);
        float outer=d-r;
        if(outer<.72f) return Color.FromArgb(215,dark);
        float spread=Max(2.4f,r*(small ? .70f : .82f));
        float intensity=Max(0,1-outer/spread);
        return Color.FromArgb((int)(136*intensity*intensity),tone);
    }

    static Bitmap PaintTile(TileKey key)
    {
        var shape=key.Shape;
        int r=key.Radius;
        var tone=key.Tone;
        var edge=Blend(tone,Ink,.39f);
        var dark=Blend(tone,Ink,.64f);
        bool orb=shape is Shot.Small or Shot.Medium or Shot.Large or Shot.Pellet or Shot.Bubble or Shot.SunOrb;
        float angle=key.Turn*Tau/Turns;
        float scale=ShotSizes.Radius(shape)/(float)r;
        float c=Cos(angle)*scale, s=Sin(angle)*scale;
        Masks.TryGetValue(shape,out var mask);
        if(!orb && shape!=Shot.Moon && shape!=Shot.Rosette && mask==null) throw new InvalidOperationException("缺少弹型 "+shape);
        int half=shape==Shot.SunOrb ? (int)Ceiling(1.4f*r) : orb ? (int)Ceiling(1.9f*r)+1 : shape==Shot.Rosette ? (int)Ceiling(r*1.13f) : mask==null ? r+2 :
            (int)Ceiling(Sqrt(mask[0].Length*mask[0].Length+mask.Length*mask.Length)*.5f/scale)+3;
        int side=2*half+1;
        int[] colors=new int[side*side];

        int Layer(int x,int y)
        {
            if(mask==null) return -1;
            int u=mask[0].Length/2+(int)Round(x*c+y*s);
            int v=mask.Length/2+(int)Round(y*c-x*s);
            return (uint)v<mask.Length && (uint)u<mask[v].Length ? "#xot+*".IndexOf(mask[v][u]) : -1;
        }
        bool soft=shape is Shot.WindSeal or Shot.Star or Shot.Rice or Shot.Scale or Shot.Petal
            or Shot.Flame or Shot.Needle or Shot.Crystal or Shot.Talisman or Shot.Knife or Shot.Butterfly
            or Shot.RedBolt or Shot.WispFire or Shot.LoomPin or Shot.DewSpike or Shot.Cantabile
            or Shot.CinderRock or Shot.JadeArc or Shot.GravityStone;
        Color outline=soft ? Color.FromArgb(shape==Shot.WindSeal ? 108 : 160,edge) : Ink;
        Color[] pigments=[outline,dark,tone,Blend(tone,White,.52f),Color.White,Gold];
        if(shape==Shot.WispFire)pigments[5]=Rgb(0xcaffbb);

        // Fractured stone has a dark body, so the incandescent fissures and
        // orbit read against a bright desktop as well as a dark one.
        if(shape is Shot.CinderRock or Shot.GravityStone)
        {
            pigments[0]=Color.FromArgb(206,Blend(tone,Ink,.80f));
            pigments[1]=Blend(tone,Ink,.81f);
            pigments[5]=shape==Shot.CinderRock?Rgb(0xffd564):Rgb(0xffebae);
        }

        for(int y=-half;y<=half;y++)
        for(int x=-half;x<=half;x++)
        {
            float distance=Sqrt(x*x+y*y);
            Color pixel;
            if(orb) pixel=Pearl(shape,distance,r,tone,edge,dark);
            else if(shape==Shot.Moon) pixel=LunarPixel(x,y,r);
            else if(shape==Shot.Rosette) pixel=RosePixel(x,y,r,angle,tone);
            else
            {
                int layer=Layer(x,y);
                if(layer<0 && (Layer(x-1,y)>0 || Layer(x+1,y)>0 || Layer(x,y-1)>0 || Layer(x,y+1)>0)) layer=0;
                if(layer>=0) pixel=pigments[layer];
                else if(soft)
                {
                    float reach=shape is Shot.WindSeal or Shot.Star ? 1.82f : 1.55f;
                    float opacity=Math.Clamp((reach-distance/r)/.9f,0,1);
                    pixel=Color.FromArgb((int)(opacity*opacity*(shape==Shot.Star ? 144 : 72)),tone);
                }
                else continue;
            }
            int a=pixel.A;
            colors[(y+half)*side+x+half]=(a<<24)|((pixel.R*a+127)/255<<16)
                |((pixel.G*a+127)/255<<8)|((pixel.B*a+127)/255);
        }
        var image=new Bitmap(side,side,PixelFormat.Format32bppPArgb);
        var data=image.LockBits(new(0,0,side,side),ImageLockMode.WriteOnly,image.PixelFormat);
        try { Marshal.Copy(colors,0,data.Scan0,colors.Length); }
        finally { image.UnlockBits(data); }
        return image;
    }
}
