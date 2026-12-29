using System.Drawing.Drawing2D;
using System.Numerics;

// The doll is the emitter. Its dress stays upright when the square
// summoning seal rotates. No extra sprite sheet or runtime resampling.
internal static class AlicePuppets
{
    static readonly Bitmap Shanghai=Paint(false);
    static readonly Bitmap Hourai=Paint(true);

    static Bitmap Paint(bool bonnet)
    {
        string[] crown=bonnet ?
        [
            ".....xxx.xxx.....",
            "...xxwwsxwwsxx...",
            "..xwwswrrwswwsx..",
            "..xwsrryyrroosx..",
            ".xsoyyYyyyyoosx.."
        ] :
        [
            "...xx.......xx...",
            "...xrrxx.xxrrx...",
            "...xrRrrxrrRrx...",
            "...xorryyyyrOx...",
            "..xoyyYyYYyyox..."
        ];
        string[] body=
        [
            "..xyYyYyyyyYyox..",
            "..xyyoyyoyyoyox..",
            "..xyoYpoypppyox..",
            "..xypxppppxpyox..",
            ".xoypbppppbpyyox.",
            ".xoyOqppppqOyyox.",
            ".xyyOoxssxxoyyox.",
            ".xyoXwwrrwwXoyox.",
            ".xoXwBwrwBBwXox..",
            ".xoXspbwwbpsXox..",
            "..xxXbwsswbXxx...",
            "....XBwwwwwBX....",
            "...XBBwssswBBX...",
            "...XwswBwsBwsX...",
            "....XXxwxxwXX....",
            "......xO..Ox....."
        ];
        var bitmap=new Bitmap(34,42);
        int y=0;
        foreach(string line in crown.Concat(body))
        {
            for(int x=0;x<line.Length;x++)
            {
                int rgb=line[x] switch
                {
                    'x' or 'X'=>0x30253f, 'O'=>0x824256, 'r'=>0xda3045, 'R'=>0xff7883,
                    'y'=>0xffd05c, 'Y'=>0xfff49d, 'o'=>0xce773b, 'p'=>0xffe1bc, 'q'=>0xf5998e,
                    'b'=>0x4d5fa3, 'w'=>0xfff9ee, 's'=>0xbabada, 'B'=>bonnet?0xbc2846:0x354384,
                    _=>-1
                };
                if(rgb<0) continue;
                var color=Color.FromArgb(unchecked((int)0xff000000)|rgb);
                for(int dy=0;dy<2;dy++)
                for(int dx=0;dx<2;dx++)
                    bitmap.SetPixel(x*2+dx,y*2+dy,color);
            }
            y++;
        }
        return bitmap;
    }

    internal static void Draw(Graphics g,PlayBullet b,int tick)
    {
        bool red=(b.ColorIndex&1)!=0;
        var p=Point.Round(b.Center);
        if(tick>0 && b.Velocity!=PointF.Empty)
        {
            using var silver=new Pen(Color.FromArgb(219,247,245,255),2);
            using var edge=new Pen(red?Color.IndianRed:Color.MediumSlateBlue,1);
            Span<Point> corners=stackalloc Point[4];
            for(int j=0;j<2;j++)
            {
                for(int i=0;i<4;i++)
                {
                    float a=(tick%16)*MathF.PI/8+i*MathF.PI/2+.34f*j;
                    corners[i]=new(p.X+(int)(27*MathF.Cos(a)),p.Y+(int)(27*MathF.Sin(a)));
                }
                g.DrawPolygon(j==0?silver:edge,corners);
            }
        }
        g.DrawImage(red?Hourai:Shanghai,new Rectangle(p.X-17,p.Y-21,34,42),0,0,34,42,GraphicsUnit.Pixel);
    }
}

// Only draw the figures and trails. Their live shots and the positions of
// the moving emitters belong to the deterministic field, including recalls.
internal static class EarlyPageant
{
    internal static void Draw(Graphics g,PlayField field)
    {
        int t=field.Tick-PlayField.Release;
        if(t<0 || t>=field.AttackTicks) return;
        switch(field.Card.Figure)
        {
            case Figure.WhiteDolls:
                using(var thread=new Pen(Color.FromArgb(76,255,238,248),1))
                    foreach(var b in field.Bullets)
                        if(b.Style==Shot.Doll) g.DrawLine(thread,field.Caster,b.Center);
                break;
            case Figure.GuardianDance:
                if(t%100>=92) break;
                var p=field.DancePoint(t);
                var previous=field.DancePoint(t%100==0?t:t-1);
                using(var pen=new Pen(Color.FromArgb(134,255,229,186),2))
                    g.DrawLine(pen,previous.X,previous.Y,p.X,p.Y);
                Sprite(g,p,field.CasterId,t,p.X<previous.X);
                break;
            case Figure.Stygian:
                int singer=field.Card.RecalledFrom??field.CasterId;
                int side=-1;
                for(int id=15;id<=17;id++)
                {
                    if(id==singer) continue;
                    Sprite(g,field.Musician(side,t),id,t,side==1);
                    side+=2;
                }
                break;
            case Figure.KarmicSlash:
                int cut=t%70-54;
                if(cut is <0 or >11) break;
                int slash=cut/3;
                var r=g.VisibleClipBounds;
                using(var light=new Pen(Color.FromArgb(80,123,165,255),9))
                using(var core=new Pen(Color.FromArgb(212,245,255,255),2))
                    for(int i=0;i<=slash;i++)
                    {
                        float y=r.Height*(.12f+.15f*i);
                        float tilt=(i%2==0?1:-1)*r.Height*.06f;
                        g.DrawLine(light,0,y,r.Width,y+tilt);
                        g.DrawLine(core,0,y,r.Width,y+tilt);
                    }
                break;
        }
    }

    static void Sprite(Graphics g,Vector2 p,int id,int tick,bool left)
    {
        int frame=Animations.Frame(Pose.Cruise,tick/10d,id);
        var image=Sprites.Frame(id,Pose.Cruise,frame,left);
        var state=g.Save();
        try
        {
            g.InterpolationMode=InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode=PixelOffsetMode.Half;
            var rect=new Rectangle((int)p.X-18,(int)p.Y-22,36,44);
            g.DrawImage(image,rect,0,0,image.Width,image.Height,GraphicsUnit.Pixel);
        }
        finally { g.Restore(state); }
    }
}
