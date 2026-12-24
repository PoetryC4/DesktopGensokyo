// Coordinates in the drawing routines are half-resolution pixels relative
// to the left perch. No scaling, rotation or resampling of actor sprites.
static partial class LedgeArt
{
    public static Bitmap Paint(LedgeRoute route,int beat)
    {
        var b=new Bitmap(route.Field.Width,route.Field.Height);
        new Pixels(route,b,beat).Draw();
        return b;
    }
    sealed partial class Pixels(LedgeRoute route,Bitmap b,int t)
    {
        const int Ink=0x2d2340, Black=0x17102b, White=0xfffbe1, Gold=0xffbf46, Peach=0xff7953,
            Red=0xd2344f,Ruby=0x80213d,Wood=0xab5139,Honey=0xf49a45,Jade=0x207372,
            Mint=0x63edc5,Blue=0x378bd2,Sky=0x78dffc,Lilac=0xeaa3ff,Purple=0x9950df,Slate=0x566184;
        readonly int tx=(route.A.X-route.Field.Left)/2,ty=(route.A.Edge.Y-route.Field.Top)/2;
        readonly int dx=(route.B.X-route.A.X)/2,dy=(route.B.Edge.Y-route.A.Edge.Y)/2;
        void Dot(int x,int y,int rgb)
        {
            x=(tx+x)*2;y=(ty+y)*2;
            if(x<0||y<0||x+1>=b.Width||y+1>=b.Height)return;
            Color color=Color.FromArgb(unchecked((int)0xff000000)|rgb);
            b.SetPixel(x,y,color);b.SetPixel(x+1,y,color);b.SetPixel(x,y+1,color);b.SetPixel(x+1,y+1,color);
        }
        void Box(int x,int y,int w,int h,int rgb)
        {
            for(int j=0;j<h;j++)for(int i=0;i<w;i++)Dot(x+i,y+j,rgb);
        }
        void Line(int x,int y,int u,int v,int rgb)
        {
            int n=Math.Max(Math.Abs(u-x),Math.Abs(v-y));
            if(n==0){Dot(x,y,rgb);return;}
            for(int i=0;i<=n;i++)Dot(x+(u-x)*i/n,y+(v-y)*i/n,rgb);
        }
        void Glint(int x,int y,int rgb)
        {
            Line(x-1,y,x+1,y,rgb);Line(x,y-2,x,y+2,rgb);Dot(x,y,White);
        }
        void Tag(int x,int y)
        {
            for(int s=-1;s<=1;s+=2)
            {
                Line(x+s,y,x+4*s,y-2,Red);Line(x+s,y,x+4*s,y+1,Red);
                Line(x+4*s,y-2,x+4*s,y+1,Ruby);Dot(x+3*s,y-1,White);
                Line(x+s,y+1,x+3*s,y+5,Red);Dot(x+3*s,y+3,White);
            }
            Box(x-1,y-1,3,3,Red);Dot(x,y-1,White);Dot(x,y,Gold);
        }
        void Rail(int x,int y)
        {
            Box(x-32,y,64,6,Ink);Box(x-31,y+1,62,3,Slate);
            Line(x-29,y+1,x+29,y+1,Lilac);
            for(int j=0;j<3;j++)Box(x-29+j*4,y+2,2,2,j==0?Peach:j==1?Gold:Mint);
            Box(x+21,y+3,6,1,White);
        }
        public void Draw()
        {
            if(route.Model)
            {
                if(t>=0 && route.Act.Key is "flutter" or "tide" or "well")PartedRail();
                else Rail(0,0);
                if(route.Act.Pair)Rail(dx,dy);
            }
            if(t<0)return;
            switch(route.Act.Key)
            {
                case "fish":Fish();break;
                case "swing":Swing();break;
                case "gap":Gap();break;
                case "bridge":Bridge();break;
                default:if(route.Act.Across)DrawCrossing();else DrawSolo();break;
            }
        }
        void Fish()
        {
            if(t<7 || t>=66)return;
            int tug=t is 33 or 38 or 43?4:0;
            int lift=Math.Clamp(t-45,0,7);
            int headX=15+Math.Min(7,t-7)*3-lift;
            int headY=-29+tug-2*lift;
            int x=headX+(t/4%3)-1;
            int y=42-Math.Max(0,14-t)*8-lift*8+tug;
            for(int k=0;k<2;k++)Line(6,-12+k,headX,headY+k,k==0?Gold:Wood);
            Line(headX,headY,x,y,White);
            Box(headX-1,headY-1,3,2,Red);Dot(headX,headY-1,White);
            if(t>=12 && t<52)
            {
                Box(x-1,y-4,3,5,Ruby);Box(x-1,y-3,3,2,Peach);Box(x-1,y-1,3,1,White);
            }
            if(t>=14 && t<56)
            {
                int wave=3+t%7;
                Line(35-wave,42,32,42,Sky);Line(38,42,35+wave,42,Sky);
                Line(32-wave,44,33-wave,44,Blue);Line(37+wave,44,39+wave,44,Blue);
            }
            if(t>=39)
            {
                int u=x-2,v=y+4;
                Box(u-4,v-2,9,5,Red);Box(u-3,v-3,7,7,Red);
                Box(u-3,v-2,7,4,Peach);Box(u-2,v+1,5,2,White);Box(u-1,v-4,4,2,Gold);
                Dot(u-2,v-1,White);Dot(u-2,v,Black);
                Line(u+4,v,u+7,v-(t%2+2),Gold);Line(u+4,v+1,u+7,v+3,Peach);
                Line(u+6,v-1,u+6,v+2,Peach);
                if(t>=47)
                    for(int i=0;i<4;i++)Dot(28+(i*7)%13,39-((t+i*4)%11),Sky);
                if(t>=51)
                {
                    Box(u-4,v+5,7,5,Wood);Box(u-3,v+4,5,7,Honey);
                    Box(u-3,v+5,5,5,Gold);Box(u-2,v+6,3,3,Wood);Line(u-2,v+4,u,v+4,White);
                    if(t%5<3)Glint(u-8,v+6,Gold);
                }
            }
        }
        void Swing()
        {
            if(t<4 || t>68)return;
            var seat=route.Swing(t);
            int x=(seat.X-route.A.X)/2, y=(seat.Y-route.A.Edge.Y)/2;
            int half=Math.Min(19,Math.Min(t-3,69-t)*4);
            for(int s=-1;s<=1;s+=2)
            {
                int a=s*half;
                Line(a,0,x+a,y,Red);Line(a+1,0,x+a+1,y,Peach);
                Tag(a,0);
                if(y>20)
                {
                    int star=a+x/2;
                    Glint(star,y/2+(t/4)%3,Gold);
                    Box(star-1,y/2+4,3,2,Lilac);
                }
            }
            Box(x-half-2,y,2*half+5,4,Ink);Box(x-half-1,y+1,2*half+3,2,Wood);
            Line(x-half+1,y,x+half-1,y,Gold);
            for(int i=-1;i<=1;i+=2)
            {
                Line(x+half*i,y+2,x+half*i,y+6,Ruby);
                Dot(x+half*i,y+5,White);Box(x+half*i-1,y+7,3,2,Gold);
            }
        }
        void Gap()
        {
            void Portal(int x,int y,int n)
            {
                if(n<=0)return;
                int radius=3*n;
                for(int i=-radius;i<=radius;i++)
                {
                    int height=(radius-Math.Abs(i))*(n>=6?2:1)/4;
                    Line(x+i,y-height,x+i,y+height,Black);
                    Dot(x+i,y-height-1,Purple);Dot(x+i,y+height+1,Purple);
                    if(Math.Abs(i)%4!=0)Dot(x+i,y-height,Lilac);
                }
                Tag(x-radius,y);Tag(x+radius,y);
                if(n>=5)for(int side=-1;side<=1;side+=2)
                {
                    int px=x+side*6, blink=t%9==0?0:1;
                    Line(px-3,y,px+3,y,White);
                    if(blink==1)Box(px-2,y-1,5,3,White);
                    Box(px-1,y-blink,2,1+2*blink,Red);Dot(px,y,Black);
                }
            }
            Portal(0,-9,Math.Clamp(Math.Min(t-11,31-t),0,8));
            Portal(dx,dy-9,Math.Clamp(Math.Min(t-23,44-t),0,8));
            if(t is >=23 and <34)
            {
                int x=(t-23)*dx/10,y=(t-23)*dy/10-9;
                Glint(x,y,Lilac); Glint(x-4,y-5,Gold);
            }
        }
        void Bridge()
        {
            if(t<4||t>72)return;
            int pieces=Math.Max(10,dx/6);
            int first=Math.Clamp((t-60)*pieces/11,0,pieces);
            int last=Math.Clamp((t-4)*pieces/12,0,pieces);
            for(int i=first;i<last;i++)
            {
                int x=i*dx/pieces,xx=(i+1)*dx/pieces, y=i*dy/pieces;
                Box(x,y,xx-x,5,Ink);
                Box(x+1,y+1,xx-x-1,3,Wood);Line(x+1,y,x+1,y+3,Honey);
                Line(x+1,y,xx-1,y,Gold);
                Dot(x+2,y+2,Ink);
                Dot(x+2,y+1,White);
                int dip=i*(pieces-i)*24/(pieces*pieces);
                Line(x,y+6+dip,xx,y+6+dip,Jade);
                if(i%2==0)Line(x,y+4,x,y+6+dip,Jade);
            }
            int cart=(t<60?last:first)*dx/pieces;
            if(last<pieces || first>0)
            {
                int v=cart*dy/dx;
                Box(cart-5,v-2,11,7,Ink);Box(cart-4,v-1,9,5,Jade);
                Line(cart-3,v-1,cart+3,v-1,Mint);
                for(int i=-1;i<=1;i+=2)Box(cart+3*i-1,v+4,3,2,Slate);
                Box(cart-1,v,3,3,Gold);
                Glint(cart,v-5,t%2==0?White:Gold);
            }
        }
    }
}
