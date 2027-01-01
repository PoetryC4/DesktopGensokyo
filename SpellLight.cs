using System.Numerics;
using static System.MathF;

internal static partial class PlayArt
{
    sealed partial class Painter
    {
        // Concentric bands preserve the pixel steps. Alpha is composited on
        // the real desktop as well as on the gallery's dark backdrop.
        void Disc(Point p,float radius,Color color)
        {
            int r=(int)Round(radius);
            if (r<1) return;
            brush.Color=color;
            g.FillEllipse(brush,p.X-r,p.Y-r,2*r+1,2*r+1);
        }
        void Rim(Point p,int r,Color color,int width=1)
        {
            pen.Color=color;
            pen.Width=width;
            g.DrawEllipse(pen,p.X-r,p.Y-r,2*r,2*r);
        }
        static Color Fade(Color c,int alpha) => Color.FromArgb(Math.Clamp(alpha,0,255),c);

        public void Bloom(PlayBullet shot,Color tone,float scale)
        {
            Point c=Point.Round(shot.Center);
            float focus=shot.Focus;
            float size=shot.Style switch { Shot.Medium => 47, Shot.Rice => 40, _ => 19 };
            float r=shot.Radius+(size*scale-shot.Radius)*(1-focus);
            // A soft coloured fringe around a milky, translucent core. The
            // saturated rim comes into focus before the first live frame.
            int opacity=(int)(21+62*focus);
            for (int i=5;i>=0;i--)
                Disc(c,r*(.86f+.068f*i),Fade(tone,opacity*(6-i)/6));
            for (int i=4;i>=0;i--)
                Disc(c,r*(.53f+.075f*i),Fade(White,opacity+(4-i)*3));
            if (focus>=.5f)
                Rim(c,Math.Max(2,(int)(r*.88f)),Fade(tone,(int)(190*focus)),2);
        }

        public void Boundaries(PlayField field)
        {
            Point c=Point.Round(field.Caster);
            int tick=field.Tick;
            float appear=Math.Clamp(Min(tick-11,field.ResultTick-tick)/8f,0,1);
            Color rim=Rgb(0xa6b9ff), red=Rgb(0xff5469);
            int inner=(int)field.BarrierHalf(false);
            int r=(int)(inner*.81f*appear);
            Rim(c,r,Fade(red,177),2);
            Rim(c,r+4,Fade(Paper,110));
            for (int k=0;k<6;k++)
            {
                float a=tick*.022f+k*Tau/6;
                Line(Offset(c,r,a),Offset(c,r,a+Tau/3),Fade(red,171),2);
            }
            for(int layer=0;layer<2;layer++)
            {
                int half=(int)(field.BarrierHalf(layer==1)*appear);
                Point Corner(int i)=>new(c.X+(i%4 is 0 or 3 ? -half : half),
                    c.Y+(i%4<2 ? -half : half));
                for(int k=0;k<4;k++)
                {
                    Point p=Corner(k), q=Corner(k+1), last=p;
                    Line(p,q,Fade(Rgb(0x7970ff),90),5);
                    Line(p,q,Fade(rim,200));
                    int steps=Math.Max(1,half/8);
                    for(int j=1;j<=steps;j++)
                    {
                        int z=j==steps ? 0 : (j*17+7*k+tick/2*5)%9-4;
                        var next=new Point(p.X+(q.X-p.X)*j/steps+(p.X==q.X ? z : 0),
                            p.Y+(q.Y-p.Y)*j/steps+(p.Y==q.Y ? z : 0));
                        Line(last,next,Fade(White,155));
                        last=next;
                    }
                    Spark(p,4,White);
                }
            }
        }

        readonly record struct Band(float Width,Color Color);
        // Two palettes, four fade steps. These 23 layers would otherwise
        // cover most of a 4K desktop repeatedly for every simultaneous ray.
        static readonly Band[][] SparkBands=Enumerable.Range(0,8)
            .Select(i=>ComposeSpark(i>=4,(1+i%4)*.25f)).ToArray();

        static Band[] ComposeSpark(bool moon,float fade)
        {
            Color edge=Rgb(moon ? 0x4b59ff : 0xff7cae);
            Color glow=Rgb(moon ? 0x91daff : 0xffc6dc);
            var layers=new List<Band>();
            void Add(float width,Color color,int alpha)=>layers.Add(new(width,Fade(color,(int)(alpha*fade))));
            for(int i=9;i>=1;i--) Add(1+i*.029f,edge,6+(10-i)*4);
            Add(1,edge,138);
            for(int i=0;i<5;i++) Add(.98f-.025f*i,glow,52);
            for(int i=0;i<7;i++) Add(.93f-.048f*i,White,91);
            Add(.52f,White,177);

            Color Composite(float width)
            {
                int a=0,r=0,g=0,b=0;
                foreach(var layer in layers)
                {
                    if(layer.Width<width) continue;
                    var c=layer.Color;
                    int Over(int source,int dest)=>(source*c.A+127)/255+(dest*(255-c.A)+127)/255;
                    a=Over(255,a); r=Over(c.R,r); g=Over(c.G,g); b=Over(c.B,b);
                }
                int Channel(int v)=>Math.Min(255,(v*255+a/2)/a);
                return Color.FromArgb(a,Channel(r),Channel(g),Channel(b));
            }
            return layers.Select(l=>l.Width).Distinct().OrderDescending()
                .Select(w=>new Band(w,Composite(w))).ToArray();
        }

        public void Ray(PlayBeam b,int width,int height,int tick)
        {
            var dir=new Vector2(Cos(b.Angle),Sin(b.Angle));
            var normal=new Vector2(-dir.Y,dir.X);
            Point P(float x,float y)
            {
                var v=b.Origin+dir*x+normal*y;
                return new((int)Round(v.X),(int)Round(v.Y));
            }
            static float ToEdge(float pos,float slope,int limit) =>
                Abs(slope)<.000001f ? float.PositiveInfinity : ((slope>0 ? limit : 0)-pos)/slope;
            float distance=Min(ToEdge(b.Origin.X,dir.X,width),ToEdge(b.Origin.Y,dir.Y,height))+b.Radius*2;
            if (float.IsFinite(b.Length) || b.Ink>=0)
            {
                // Joined strips use the same centre line and thickness as
                // collision prediction. Short caps hide seams at the joints.
                int extent=(int)Ceiling(float.IsFinite(b.Length) ? b.Length : distance);
                Color tone=Rgb(b.Ink>=0 ? b.Ink : 0xff517a);
                int t=b.Age-b.Warmup;
                float opacity=t<b.Sustain ? 1 : Max(0,(b.Sustain+3-t)/4f);
                if (opacity<=0) return;
                bool warning=t<0;
                float radius=warning ? 1 : t<b.Sustain ? b.WidthAt(0) : b.Radius*opacity;
                void Stripe(float half,Color c,int alpha)
                {
                    float rim=Max(.5f,half);
                    Line(P(0,0),P(extent,0),Fade(c,(int)(alpha*opacity)),Math.Max(1,(int)Round(rim*2)));
                }
                pen.StartCap=pen.EndCap=System.Drawing.Drawing2D.LineCap.Round;
                Stripe(radius+4,tone,warning?28:43);
                Stripe(radius+2,tone,warning?62:124);
                Stripe(radius,tone,warning?149:245);
                if(!warning) Stripe(radius*.58f,White,246);
                else if(!float.IsFinite(b.Length))
                    for(int j=18;j<extent;j+=42) Line(P(j,0),P(j+10,0),White);
                pen.StartCap=pen.EndCap=System.Drawing.Drawing2D.LineCap.Flat;
                return;
            }
            Color edge=Rgb(b.Moon ? 0x4b59ff : 0xff7cae);
            int age=b.Age-b.Warmup;
            if (age<0)
            {
                // Dashes converge towards the source. Hollow diamonds and a
                // hairline make the warning readable on light desktops too.
                Line(P(20,0),P(distance,0),Fade(edge,140),5);
                Line(P(20,0),P(distance,0),White);
                for(int x=52+(-age*9)%64;x<distance;x+=64)
                {
                    Line(P(x+9,4),P(x,0),White,2);
                    Line(P(x+9,-4),P(x,0),White,2);
                }
                return;
            }
            float fade=age<b.Sustain ? 1 : (b.Sustain+3-age)/4f;
            float r=age<b.Sustain ? b.WidthAt(0) : b.Radius*fade;
            if (r<=0) return;
            // Paint each strip only once. The white core overlaps two glow
            // widths out of order, so colour is composed in the original
            // layer order, while geometry runs strictly outside to inside.
            float neck=Min(distance*.8f,Max(8,r*1.38f));
            var contours=new Point[14];
            var bands=SparkBands[(b.Moon?4:0)+(int)(fade*4)-1];
            for(int i=0;i<bands.Length;i++)
            {
                float w=r*bands[i].Width;
                contours[7]=P(0,0);
                contours[8]=P(neck*.45f,-w*.52f);
                contours[9]=P(neck,-w);
                contours[10]=P(distance,-w);
                contours[11]=P(distance,w);
                contours[12]=P(neck,w);
                contours[13]=P(neck*.45f,w*.52f);
                if(i>0) g.FillPolygon(brush,contours,System.Drawing.Drawing2D.FillMode.Alternate);
                Array.Copy(contours,7,contours,0,7);
                brush.Color=bands[i].Color;
            }
            g.FillPolygon(brush,contours.AsSpan(7));
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<18;i++)
                {
                    float u=(i*137+tick*(26+i%3*7)+side*7)%521/521f;
                    float x=r*1.4f+u*distance;
                    float y=side*(.73f+(i%7)*.065f)*r;
                    Line(P(x,y),P(x+32+i*5,y),Fade(White,(int)(168*fade)),1+i%3);
                    if(i%3==1)
                    {
                        Point star=P(x,y+side*4);
                        int a=(int)(218*fade),w=2+i%5;
                        Box(star.X-w,star.Y,2*w+1,1,Fade(White,a));
                        Box(star.X,star.Y-w,1,2*w+1,Fade(White,a));
                    }
                }
            }
        }

        public void StopDial(PlayField field)
        {
            var p=Point.Round(field.Caster);
            int t=field.ClockStop;
            float spread=(t+1)*field.PixelScale;
            int face=(int)(163*field.PixelScale);
            Color ivory=Fade(White,145),gold=Fade(Gold,128);
            Disc(p,face,Fade(Rgb(0x532645),55));
            Rim(p,face,ivory,2);
            Rim(p,face-6,gold);
            int wave=(int)(face+27*spread);
            Rim(p,wave,Fade(White,151-12*t),5);
            Rim(p,wave+8,Fade(White,105-8*t),2);
            for(int i=0;i<60;i++)
                Line(Offset(p,face-8,i*Tau/60),Offset(p,face-(i%5==0 ? 25:14),i*Tau/60),
                    i%5==0 ? ivory : gold,i%5==0 ? 3:1);
        }

        public void Charge(PlayField f)
        {
            var b=f.Beams[0];
            var p=Point.Round(f.Caster);
            Color tone=b.Moon ? Rgb(0x5864ff) : Rgb(f.Palette[(f.Tick/4)%f.Palette.Length]);
            int r=(int)(Math.Clamp(f.PixelScale,.86f,1.5f)*(b.Moon?45:55));
            if (b.Age<b.Warmup) r=r*(b.Warmup+b.Age)/(2*b.Warmup);
            for(int j=6;j>=0;j--) Disc(p,r+j*3,Fade(tone,14+8*(6-j)));
            for(int j=0;j<6;j++) Disc(p,r*(.92f-.056f*j),Fade(White,42+9*j));
            Rim(p,r,Fade(White,200),2);
            for(int i=0;i<12;i++)
                Spark(Offset(p,r+3, i*Tau/12+f.Tick*.076f),i%3+2,tone);
        }
    }
}
