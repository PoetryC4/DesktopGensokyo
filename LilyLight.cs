using System.Drawing.Drawing2D;
using System.Numerics;
using static System.MathF;

internal static partial class PlayArt
{
    sealed partial class Painter
    {
        // Paint all the halos first, then all the cores. A petal passing in
        // front of a stem must never cut a dark stripe through the white.
        public void Lily(PlayField field)
        {
            var rays=field.Beams;
            foreach(var seed in field.Bullets)
                if(seed.Style==Shot.Bubble)
                {
                    var c=Point.Round(seed.Center);
                    Disc(c,seed.Radius*1.85f,Fade(Rgb(0xff638e),28));
                    Disc(c,seed.Radius*1.53f,Fade(Rgb(0xffbacf),59));
                    Disc(c,seed.Radius*1.27f,Fade(Color.White,96));
                }
            if(rays.Count==0) return;

            static Vector2 Tip(PlayBeam b) => b.Origin+b.Axis*b.Length;
            static Point Pixel(Vector2 v)=>new((int)Round(v.X),(int)Round(v.Y));
            var paths=new List<(PlayBeam Beam,Point[] Path,bool Stem)>(15);
            // Each stem is a single ray. Rejoin adjacent petal segments into
            // one polyline to avoid bright knots at the collision joints.
            for(int i=0;i<rays.Count;)
            {
                var b=rays[i];
                int end=i+1;
                while(end<rays.Count && rays[end].Radius==b.Radius &&
                    Vector2.DistanceSquared(Tip(rays[end-1]),rays[end].Origin)<.01f) end++;
                var points=new Point[end-i+1];
                points[0]=Pixel(b.Origin);
                for(int k=i;k<end;k++) points[k-i+1]=Pixel(Tip(rays[k]));
                paths.Add((b,points,end==i+1));
                i=end;
            }

            pen.LineJoin=LineJoin.Round;
            pen.StartCap=pen.EndCap=LineCap.Round;
            // The broad rose penumbra is translucent. The white centre
            // follows the live radius, including the first four ramp beats.
            ReadOnlySpan<(float Width,int Tint,int Alpha)> bands=[
                (3.92f,0xf90049,10),(3.51f,0xff0040,19),(3.16f,0xd20037,43),(2.69f,0xff0038,72),(2.30f,0xff0439,82),
                (2.03f,0xff1049,119),(1.73f,0xff335e,146),(1.49f,0xff7793,161),
                (1.27f,0xffbdd0,222),(1.06f,0xffecf3,229),(.89f,0xffffff,253)];
            foreach(var (width,tint,alpha) in bands)
            foreach(var (beam,points,stem) in paths)
            {
                int age=beam.Age-beam.Warmup;
                int tail=age-beam.Sustain;
                float strength=1, radius=beam.WidthAt(0);
                if(age<0)
                {
                    // Hairline while the bolt is harmless. Warm petals and
                    // the straight centre light up on different beats.
                    if(width<2 && width>.9f) continue;
                    float heat=(beam.Age+1f)/beam.Warmup;
                    radius=(.33f+.49f*heat)*field.PixelScale;
                    strength=width<1 ? .24f+.45f*heat : .51f+.46f*heat;
                }
                else if(tail>=0)
                {
                    float residual=Max(0,(3-tail)/4f);
                    strength=stem ? residual : residual*residual;
                    radius=beam.Radius*strength;
                }
                if(strength<=0) continue;
                float reach=stem || age<0 || width<=1 ? width : 1+(width-1)*1.23f;
                pen.Width=Max(1,Round(2*radius*reach));
                pen.Color=Fade(Rgb(tint),(int)(alpha*strength));
                g.DrawLines(pen,points);
            }
            pen.StartCap=pen.EndCap=LineCap.Flat;
            pen.LineJoin=LineJoin.Bevel;

            // Only live stem crossings bloom. The red rings stay readable
            // on light desktops and the white afterglow softens the joints.
            foreach(var (a,path,stem) in paths)
            {
                if(!stem) continue;
                if(a.Age<8)
                {
                    int opacity=8-a.Age;
                    float r=(20+a.Age*2)*field.PixelScale;
                    Disc(path[0],r,Fade(Rgb(0xff2b64),opacity*9));
                    Disc(path[0],r*.66f,Fade(Color.White,opacity*18));
                }
                if(a.WidthAt(0)<=0 || Abs(a.Axis.Y)<.5f) continue;
                foreach(var (b,_,otherStem) in paths)
                {
                    if(!otherStem || Abs(b.Axis.X)<.5f || b.WidthAt(0)<=0) continue;
                    var cross=new Vector2(a.Origin.X,b.Origin.Y);
                    if(Vector2.DistanceSquared(cross,a.Origin)>a.Length*a.Length ||
                       Vector2.DistanceSquared(cross,b.Origin)>b.Length*b.Length) continue;
                    var p=Pixel(cross);
                    float r=Min(a.WidthAt(0),b.WidthAt(0));
                    Disc(p,r*2.75f,Fade(Color.White,34));
                    Disc(p,r*2.29f,Fade(Color.White,62));
                    Disc(p,r*1.81f,Fade(Color.White,113));
                    Disc(p,r*1.48f,Fade(Color.White,188));
                }
            }
        }
    }
}
