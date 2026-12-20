// A 2× foreground for the three rare vignettes. Keep all lettering
// upright even when the actor in the independent body layer faces left.
internal static class LuckyArt
{
    internal static Bitmap Paint(string key,int f)
    {
        if((uint)f>=16) throw new ArgumentOutOfRangeException(nameof(f));
        var tile=new Tile(f);
        switch(key)
        {
            case "clock": tile.Clock(); break;
            case "nine": tile.Nine(); break;
            case "dream": tile.Dream(); break;
            default:throw new ArgumentOutOfRangeException(nameof(key));
        }
        return tile.Bake();
    }

    sealed class Tile(int f)
    {
        const int Dark=0x352850, Indigo=0x60518d, Lilac=0xc598f0, Pink=0xff97bc,
            Blue=0x448bd8, Sky=0x6fdcef, Ice=0xcffcff, White=0xfffaff,
            Brass=0xae5b36, Gold=0xffc856, Honey=0xffefa1;
        readonly int[,] art=new int[80,72];
        int Stage => Math.Min(4,Math.Min(f,15-f));
        public Bitmap Bake()
        {
            var bitmap=new Bitmap(160,144);
            for(int y=0;y<72;y++) for(int x=0;x<80;x++)
            {
                if(art[x,y]==0) continue;
                var color=Color.FromArgb(unchecked((int)0xff000000) | art[x,y]);
                for(int j=0;j<2;j++) for(int i=0;i<2;i++) bitmap.SetPixel(2*x+i,2*y+j,color);
            }
            return bitmap;
        }
        void Dot(int x,int y,int rgb) => art[x+40,y+36]=rgb;
        static int R(double n)=>(int)Math.Round(n);
        static int X(double angle,int radius)=>R(radius*Math.Sin(angle*Math.PI/180));
        static int Y(double angle,int radius)=>-R(radius*Math.Cos(angle*Math.PI/180));
        void Line(int x,int y,int u,int v,int rgb)
        {
            int n=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
            for(int i=0;i<=n;i++) Dot(x+R((u-x)*i/(double)n),y+R((v-y)*i/(double)n),rgb);
        }
        void Glint(int x,int y,int r,int hue)
        {
            Line(x-r,y,x+r,y,hue); Line(x,y-r,x,y+r,hue);
            Dot(x,y,White);
        }
        void Oval(int x,int y,int w,int h,int rgb)
        {
            for(int dy=-h;dy<=h;dy++)
            {
                int dx=R(w*Math.Sqrt(1-dy*dy/(double)(h*h)));
                Line(x-dx,y+dy,x+dx,y+dy,rgb);
            }
        }

        // Build the twelve hour markers in quadrants. The hands themselves
        // are on the lower right so they never sweep across the actor's eyes.
        static readonly string[] Hours=["XII","I","II","III","IV","V","VI","VII","VIII","IX","X","XI"];
        void Hour(int x,int y,string number,int color)
        {
            int width=number.Sum(c=>c=='I'?2:4)-1;
            for(int shadow=1;shadow>=0;shadow--)
            {
                int left=x-width/2+shadow,top=y-2+shadow,c=shadow==1?Dark:color;
                foreach(char ch in number)
                {
                    if(ch=='I') Line(left,top,left,top+4,c);
                    if(ch=='X')
                    {
                        Line(left,top,left+2,top+4,c); Line(left+2,top,left,top+4,c);
                    }
                    if(ch=='V')
                    {
                        Line(left,top,left,top+2,c); Line(left+2,top,left+2,top+2,c);
                        Line(left+1,top+3,left+1,top+4,c);
                    }
                    left+=ch=='I'?2:4;
                }
            }
        }
        public void Clock()
        {
            bool stopped=f is >=6 and <=10;
            int accent=stopped?Sky:Gold,light=stopped?Ice:Honey;
            for(int i=0;i<60;i++)
            {
                if(Stage<(i%5==0?1:3))continue;
                int a=i*6;
                if(i%5==0)
                    Line(X(a,35),Y(a,31)-2,X(a,37),Y(a,33)-2,light);
                else Dot(X(a,37),Y(a,33)-2,accent);
            }
            for(int i=0;i<12;i++)
            {
                int a=30*i;
                if(i%3<Stage-1)
                    Hour(X(a,30),Y(a,26)-2,Hours[i],i%3==0?White:light);
                if(i%3==0 || Stage>=3)
                {
                    int p=a+15;
                    Glint(X(p,34),Y(p,30)-2,1+(f+i)%2,accent);
                }
            }
            if(Stage<2)return;
            if(stopped)
                Glint(X((f-6)*72,24),Y((f-6)*72,27),1,White);
            int x=28,y=23+(4-Stage);
            // Set the crown on the diagonal, clear of IV and V.
            Oval(x+7,y-8,3,3,Dark); Oval(x+7,y-8,2,2,Gold); Oval(x+7,y-8,1,1,Dark);
            Line(x+4,y-7,x+7,y-4,Brass);
            Oval(x,y,9,9,Dark); Oval(x,y,8,8,Brass);
            Oval(x,y-1,8,7,Gold); Oval(x,y,7,7,Honey); Oval(x,y,6,6,Dark);
            for(int a=0;a<360;a+=30) Dot(x+X(a,5),y+Y(a,5),a%90==0?light:Indigo);
            int hand=f switch { 2=>210,3=>246,4=>288,5=>323,<=10=>0,11=>48,12=>94,_=>143 };
            Line(x,y,x+X(hand,5),y+Y(hand,5),stopped?Sky:Pink);
            Line(x,y,x-3,y-2,White); Dot(x,y,Gold);
            Glint(x-6,y-5,1+f%2,White);
        }

        static readonly string[] Digit=[
            "..####...",".######.","###..###","##....##","##....##","###..###",
            ".#######","..####.#",".....###","....###.","...###..","..###..."];
        public void Nine()
        {
            const int x=25,y=-9;
            if(Stage>=2)
            {
                if(Stage>=3)
                {
                    for(int i=0;i<Digit.Length;i++)
                    for(int j=0;j<Digit[i].Length;j++)
                    {
                        if(Digit[i][j]!='#')continue;
                        if(Stage==3 && (i+j)%2==1)continue;
                        Dot(x-4+j,y-5+i,Blue);
                        Dot(x-4+j,y-6+i,(i+j+f)%5==0?White:Ice);
                    }
                }
                for(int a=0;a<360;a+=3)
                {
                    if(Stage==2 && a%40>=23) continue;
                    Dot(x+X(a,11),y+Y(a,11),Blue);
                    Dot(x+X(a,10),y+Y(a,10),a%20<10?Ice:Sky);
                }
            }
            // Nine faceted chips fly in, lock to the ring, then break
            // loose on separate paths. Smaller flakes trail the fragments.
            for(int j=0;j<9;j++)
            {
                if(Stage==0 && j%2!=0)continue;
                int a=40*j+10;
                int dx=X(a,10)+x,dy=Y(a,10)+y;
                if(f<4)
                {
                    dx-=R((4-f)*(j%3+1)*.9);
                    dy-=R((4-f)*(j%4)*.85);
                }
                if(f>11)
                {
                    dx+=R((f-11)*Math.Sign(dx-x)*.6);
                    dy+=(f-11)*(j%3+1);
                }
                if(Stage==4 && (j+f)%4==0) Glint(dx,dy,2,White);
                else
                {
                    Dot(dx,dy,Ice); Dot(dx+1,dy,Blue); Dot(dx,dy-1,White);
                    Dot(dx,dy+1,Sky);
                }
            }
            for(int j=0;j<4;j++)
            {
                int a=221+29*j+f*2;
                int r=(j+f)%3;
                Glint(X(a,31),Y(a,27),r,Sky);
            }
        }

        void Bubble(int x,int y,int r)
        {
            Oval(x,y,r,r,Indigo);
            if(r<2){Dot(x,y,White);return;}
            Oval(x,y,r-1,r-1,Lilac);
            Dot(x-1,y-1,White);
        }

        public void Dream()
        {
            if(Stage<3)
            {
                Bubble(21,-10-f,1+Stage);
                if(Stage>=1) Bubble(20,-18-f/2,Stage+1);
                if(Stage>=2) Bubble(13,-24-f/3,4);
                return;
            }
            Bubble(21,-11,1); Bubble(20,-16,2); Bubble(16,-21,3);
            int x=0,y=-28;
            int w=Stage==3?12:18;
            // A scalloped thought cloud, with a deep-blue night sky inside.
            for(int layer=0;layer<3;layer++)
            {
                int rgb=layer switch { 0=>Indigo,1=>Lilac,_=>Dark };
                Oval(x,y,w-layer,6-layer,rgb);
                for(int s=-1;s<=1;s+=2)
                {
                    Oval(s*(w-6),y,6-layer,6-layer,rgb);
                    Oval(s*(w-11),y,7-layer,7-layer,rgb);
                }
            }
            if(Stage==3){ Glint(1,y,f==3?3:2,Honey); return; }
            // Crescent moon.
            int mx=-11,my=y-(f%4==1?1:0);
            Oval(mx,my,3,4,Honey); Oval(mx+1,my-1,2,3,Dark);
            Dot(mx-2,my-2,White);
            // Two tiers of lace and a stitched pink heart on a tiny pillow.
            int py=y+(f is 5 or 6 or 9 or 10?0:1);
            for(int j=-3;j<=3;j++)
            {
                int width=Math.Abs(j)==3?4:6;
                Line(-width,py+j,width,py+j,Math.Abs(j)==3?Lilac:j>=2?Sky:Ice);
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int t=-1;t<=1;t+=2)
                {
                    Line(5*s,py+2*t,7*s,py+3*t,Lilac);
                    Dot(6*s,py+3*t,White);
                }
                Line(-4,py+s,4,py+s,White);
            }
            Dot(-1,py-1,Pink); Dot(1,py-1,Pink);
            Line(-1,py,1,py,Pink); Dot(0,py+1,Pink);
            Glint(11,y-1,1+(f%3==0?1:0),Gold);
            Dot(13,y+2,Honey); Dot(-6,y-3,White);
            if(f%3==2) Glint(21,-27,1,Honey);
            if(f%2==1) Glint(-21,-30,1,Lilac);
        }
    }
}
