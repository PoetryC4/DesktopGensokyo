using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    // All curves are rasterised into a cel once, on the native grid. No
    // transformed bitmap limbs and no interpolation between animation poses.
    sealed partial class NightCel
    {
        public void Stroke(int col,int width,params (int X,int Y)[] pts)
        {
            for(int i=1;i<pts.Length;i++)
                Line(pts[i-1].X,pts[i-1].Y,pts[i].X,pts[i].Y,col,width);
        }

        public void Curve(int col,int root,int tip,(int X,int Y) a,(int X,int Y) b,(int X,int Y) d)
        {
            int px=a.X,py=a.Y;
            for(int step=1;step<=32;step++)
            {
                float u=step/32f,v=1-u;
                int x=(int)Round(v*v*a.X+2*v*u*b.X+u*u*d.X);
                int y=(int)Round(v*v*a.Y+2*v*u*b.Y+u*u*d.Y);
                Line(px,py,x,y,col,(int)Round(root*v+tip*u));
                px=x; py=y;
            }
        }

        public void Jewel(int x,int y,int r,int rim,int body,int shine)
        {
            Poly(rim,(x,y-r-1),(x+r,y),(x,y+r+1),(x-r,y));
            if(r>1)Poly(body,(x,y-r+1),(x+r-1,y),(x,y+r),(x-r+1,y));
            Line(x-1,y-1,x,y,shine);
        }

        public void Wheel(int x,int y,int r,int col,int width=1,int phase=0,int arc=64)
        {
            (int X,int Y) Point(int j)
            {
                float a=(j+phase)*Tau/64;
                return (x+(int)Round(Cos(a)*r),y+(int)Round(Sin(a)*r));
            }
            var p=Point(0);
            for(int i=1;i<=arc;i++)
            {
                var q=Point(i);
                Line(p.X,p.Y,q.X,q.Y,col,width);
                p=q;
            }
        }
    }
}
