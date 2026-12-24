using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// Each drawing uses 180 × 92 logical pixels. The seating area starts just
// beyond the two outer lanterns. All motion is on the same grid as the cast.
internal static class FairArt
{
    public static Bitmap Paint(string key,int phase,int frame)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)phase,4u);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)frame,8u);
        return new Scene(phase,frame).Render(key);
    }

    sealed class Scene(int act,int f)
    {
        const int K=0x281f3d,V=0x4d375c,H=0x936782,J=0xd6adc1,
            Navy=0x293458,Dusk=0x405082,Blue=0x5679bc,Sky=0x77cced,Ice=0xc6f3ff,
            Bark=0x5f2e43,Wood=0xaa5142,Cedar=0xe98c4a,Tan=0xfac36d,
            Wine=0x892942,Red=0xcf3144,Flame=0xfc5845,Coral=0xff9981,
            Peach=0xfcd1a5,Gold=0xffcc4c,Lemon=0xffef94,White=0xfff9ef,
            Rose=0xbe4372,Blush=0xf57392,Pink=0xffaac6,Petal=0xffe3ed,
            Pine=0x194650,Jade=0x27796f,Green=0x47a86a,Leaf=0x93d758,Lime=0xddf378,
            Teal=0x3698b7,Aqua=0x6ce3db;
        static readonly int[] Sway=[0,1,1,1,0,-1,-1,-1];
        static readonly int[] Sides=[-1,1];
        readonly int[] canvas=new int[360*184];
        int W(int d=0)=>Sway[(f+d)&7];
        static int R(double a)=>(int)Math.Round(a);

        public Bitmap Render(string key)
        {
            switch(key)
            {
                case "shrine":Shrine();break;
                case "hatsu":NewYear();break;
                case "hina":Dolls();break;
                case "tanabata":Stars();break;
                case "mask":Pumpkins();break;
                case "bell":Belfry();break;
                case "sakura":Picnic(true);break;
                case "garland":Picnic(false);break;
                case "firefly":Lake();break;
                case "hanabi":Fireworks();break;
                case "tsukimi":MoonView();break;
                case "harvest":Harvest();break;
                case "yuki":Race();break;
                case "kotatsu":Stove();break;
                default:throw new ArgumentOutOfRangeException(nameof(key));
            }
            var b=new Bitmap(360,184,PixelFormat.Format32bppArgb);
            var data=b.LockBits(new(0,0,360,184),ImageLockMode.WriteOnly,b.PixelFormat);
            try {Marshal.Copy(canvas,0,data.Scan0,canvas.Length);}
            finally {b.UnlockBits(data);}
            return b;
        }
        void P(int x,int y,int c)
        {
            if((uint)x>=180 || (uint)y>=92)throw new IndexOutOfRangeException($"({x},{y})");
            int i=y*720+x*2;
            canvas[i]=canvas[i+1]=canvas[i+360]=canvas[i+361]=unchecked((int)0xff000000)|c;
        }
        void Bar(int x,int y,int w,int c)
        {
            for(int i=0;i<w;i++)P(x+i,y,c);
        }
        void Box(int x,int y,int w,int h,int c)
        {
            for(int j=0;j<h;j++)Bar(x,y+j,w,c);
        }
        void Panel(int x,int y,int w,int h,int c,int light)
        {
            Box(x,y,w,h,K);Box(x+1,y+1,w-2,h-2,c);
            Bar(x+1,y+1,w-2,light);Box(x+1,y+2,1,h-3,light);
        }
        void Line(int x,int y,int a,int b,int c)
        {
            int n=Math.Max(1,Math.Max(Math.Abs(a-x),Math.Abs(b-y)));
            for(int i=0;i<=n;i++)P(x+R((a-x)*i/(double)n),y+R((b-y)*i/(double)n),c);
        }
        void O(int x,int y,int a,int b,int c)
        {
            for(int i=-b;i<=b;i++)
            {
                int h=R(a*Math.Sqrt(1.0-i*i/(double)(b*b)));
                Bar(x-h,y+i,2*h+1,c);
            }
        }
        void Bead(int x,int y,int s,int c,int light)
        {
            O(x,y,s,s,K);O(x,y,s-1,s-1,c);
            if(s>=4)O(x-1,y-1,s-2,s-2,light);
            Bar(x-1,y-s+2,Math.Max(1,s/2),White);
        }
        void Spark(int x,int y,int c,int d)
        {
            int n=(f+d)&7;
            if(n==7)return;
            int r=n==3?2:n is 2 or 4?1:0;
            Bar(x-r,y,2*r+1,c);Box(x,y-r,1,2*r+1,c);
            if(r>0)P(x,y,White);
        }
        void Drift(int c,int light,bool up=false,int n=16)
        {
            for(int i=0;i<n;i++)
            {
                int y=4+((i*11+f*3+act*8)%24)+i*19%49;
                int x=16+i*17%146+W(i)*2;
                if(up)y=82-y;
                P(x,y,c);P(x+1,y-1,light);
                if(i%3==0)P(x+1,y,c);
            }
        }
        void Moon(int x,int y,int r)
        {
            O(x,y,r,r,Cedar);O(x,y-1,r-1,r-1,Gold);
            O(x-1,y-2,r-2,r-3,Lemon);O(x-2,y-3,r-5,r-6,White);
            Bar(x-r+3,y+1,4,Lemon);P(x-r+6,y+3,Lemon);
            for(int i=0;i<6;i++)Spark(x+(i%2==0?1:-1)*(r+5+i*3),y-9+i*4,Gold,i);
        }
        void Mist(int x,int y,int c,int l)
        {
            Bar(x-24+W(),y,16,c);Bar(x-13+W(),y-1,32,c);
            Bar(x-7,y-2,12,l);Bar(x+8,y,18,l);Bar(x+2,y+2,13,c);
        }
        void Ground(int baseColor=V,int mid=H,int light=J)
        {
            O(90,80,76,7,K);O(90,79,74,6,baseColor);
            O(90,77,69,5,mid);Bar(28,79,123,light);Bar(38,83,97,mid);
            for(int i=0;i<18;i++)Bar(20+(i*23)%136,79+i%5,2+i%4,(i&1)==1?mid:baseColor);
        }
        void Water()
        {
            for(int i=0;i<16;i++)
            {
                int len=i<5?38+i*6:70-(i-5)*3;
                int x=90-len+W(i);
                Bar(x,70+i,2*len,i<4?Dusk:i<11?Navy:K);
                if(i%3==1)Bar(x-5,70+i,2*len+9,Blue);
                Bar(x-9+W(i),70+i,4+i%7,Teal);
                Bar(x+2*len-4+W(i),70+i,i%9+3,Sky);
            }
            for(int i=0;i<20;i++)Bar(28+(i*23)%119+W(i)*2,72+i*5%15,2+i%8,i%3==0?Aqua:Blue);
        }
        void Lantern(int x,int y,int length,int d,bool lit=true)
        {
            Box(x,y-length,1,length+1,K);
            x+=W(d);Box(x-1,y+6,3,6,Wine);Box(x,y+6,1,6,Gold);
            O(x,y,6,8,K);O(x,y,5,7,Wine);O(x-1,y,4,6,lit?Flame:Red);
            if(lit)O(x,y-1,3,5,Gold);
            for(int i=-4;i<6;i+=3)Bar(x-4,y+i,9,lit?Cedar:Wine);
            Box(x-2,y-3,1,6,lit?Lemon:Flame);Box(x-1,y-3,1,2,lit?White:Coral);
            Box(x-3,y-8,7,2,K);Bar(x-2,y-7,4,Tan);Box(x-3,y+7,7,2,K);
        }
        void Platform()
        {
            Ground(Bark,Wood,Cedar);
            for(int i=0;i<4;i++)
            {
                Panel(30-i*2,68+i*4,121+4*i,5,Wood,Cedar);
                for(int j=0;j<3;j++)Bar(36+j*34+i*6,70+i*4,8,Tan);
            }
        }
        void Table(int y=70,int w=44)
        {
            foreach(int x in new[]{90-w+4,90+w-8})Panel(x,y+3,6,12,Bark,Wood);
            Panel(90-w,y,2*w+1,8,Bark,Cedar);
            Box(92-w,y+2,2*w-3,3,Wood);Bar(93-w,y+2,2*w-5,Tan);
            Bar(92-w,y+6,2*w-3,Cedar);
            for(int x=94-w;x<90+w;x+=8)Bar(x,y+5,3,Bark);
        }
        void Cup(int x,int y,bool full)
        {
            for(int i=0;i<5;i++)
            {
                Bar(x-6+i,y+i,13-2*i,K);
                if(i>0)Bar(x-5+i,y+i,11-2*i,i<3?Red:Wine);
            }
            Box(x-1,y+4,3,2,Wine);Bar(x-3,y+6,7,K);Bar(x-2,y+5,5,Flame);
            Bar(x-4,y+1,9,full?Gold:Bark);if(full)Bar(x-3,y+1,3,White);
            P(x-3,y+2,Coral);
        }
        void Roof(int x,int y,int w,int h,int body,int edge)
        {
            for(int i=0;i<=w;i++)
            {
                int top=y-h+R(h*Math.Sqrt(i/(double)w))-Math.Max(0,i-w+5)/2;
                foreach(int s in Sides)
                {
                    int a=x+s*i,b=y-Math.Max(0,i-w+7)/3;
                    Box(a,top,1,b-top+5,K);
                    if(i==w)continue;
                    Box(a,top+1,1,b-top+1,i%4==0?body:edge);
                    Box(a,top+2,1,b-top-1,body);P(a,b+1,edge);P(a,b+3,Cedar);
                }
            }
            Panel(x-8,y-h-1,17,5,body,edge);Bar(x-2,y-h+2,5,Gold);
        }
        void Post(int x,int y,int h)
        {
            Panel(x-3,y,7,h,Wine,Red);Box(x-1,y+1,2,h-2,Flame);
            Bar(x-2,y+h-6,5,Gold);Panel(x-4,y+h-5,9,6,V,H);
        }
        void Hall()
        {
            Box(51,40,79,30,K);Box(53,43,75,24,Bark);
            for(int i=0;i<12;i++)
            {
                int x=55+6*i;
                Box(x,45,5,19,act==0?Cedar:Gold);Box(x,53,5,11,act==0?Wood:Cedar);
                for(int j=0;j<5;j++)Bar(x,46+4*j,5,Wood);
                Box(x+2,45,1,19,Bark);
            }
            foreach(int x in new[]{51,73,107,129})Post(x,40,30);
            for(int i=0;i<3;i++)Panel(44-i*3,64+i*3,93+i*6,4,Wood,Cedar);
            Roof(90,39,54,23,Navy,Blue);
            foreach(int s in Sides)
            {
                Line(90,25,90+s*23,38,Wood);Line(90,26,90+s*21,38,Tan);
                Line(90,27,90+s*19,38,Bark);
            }
            Bead(90,33,4,Red,Gold);
        }
        void Gate()
        {
            foreach(int x in new[]{32,148})Post(x,12,66);
            for(int i=-77;i<=77;i++)
            {
                int dy=R(i*i/1300.0);
                Box(90+i,9-dy,1,8,K);Box(90+i,10-dy,1,2,Navy);
                Box(90+i,13-dy,1,2,Red);P(90+i,13-dy,Flame);
                if(Math.Abs(i)%4==1)P(90+i,10-dy,Blue);
            }
            Panel(20,21,141,5,Red,Flame);
            foreach(int x in new[]{32,148})Panel(x-5,15,11,4,Red,Tan);
            for(int a=-54;a<=54;a++)
            {
                int h=R(a*a/380.0);
                Box(90+a,34-h,1,3,Bark);P(90+a,35-h,a%3==0?Cedar:Tan);
                if(a%16==0)for(int i=0;i<8;i++)Bar(89+a+(i/2)%2+W(a),37-h+i,2,i%2==0?White:Peach);
            }
            Panel(84,13,13,17,Bark,Tan);Box(86,15,9,13,Navy);
            Bead(90,21,4,Wine,Red);Bar(88,21,5,White);P(89,20,White);P(91,22,White);
            foreach(int x in new[]{19,47,133,161})Lantern(x,35,x is 19 or 161?22:10,x,act!=0 || x<90);
        }
        void Shrine()
        {
            Hall();Platform();Gate();
            foreach(int x in new[]{29,151})
            {
                O(x,69,9,10,Bark);Box(x-8,61,17,16,Tan);Box(x+5,61,4,16,Wood);
                for(int i=-7;i<=7;i+=4)Box(x+i,61,1,16,Cedar);
                for(int i=-8;i<=8;i+=4)if(i!=0)Bar(x-9,69+i,19,i%8==0?K:Bark);
                Box(x-4,65,9,9,White);Bar(x-3,66,7,Red);Bar(x-2,72,5,Red);
                Box(x-1,67,3,5,Red);Bar(x-3,69,7,Red);
            }
            Table(70,50);
            // Two rows of cups leave the centre free for the pouring gourd.
            foreach(int s in Sides)for(int i=0;i<2;i++)
            {
                int x=90+s*(21+16*i),y=58-(act==2?14+W(i):0);
                Cup(x,y,act is 1 or 2);
            }
            for(int i=0;i<6;i++)
            {
                int x=50+i*16;
                int y=65-(act==2?(i%2==0?9:15)+W(i):0);
                Cup(x,y,act is 1 or 2);
                if(act==2)Spark(x+5,y-3,Lemon,i);
            }
            if(act is 0 or 3)Panel(78,66,24,7,White,Peach);
            if(act==0)for(int i=0;i<3;i++)Bar(81+i%2,68+i,13-i*2,Bark);
            if(act==1)
            {
                O(90,47+W(),6,6,K);O(90,47+W(),5,5,Cedar);
                O(89,46+W(),3,4,Tan);Bar(87,45+W(),3,White);
                O(90,55+W(),4,4,K);O(90,55+W(),3,3,Cedar);Bar(86,51+W(),9,Red);
                Bar(87,59+W(),7,K);Box(89,60+W(),2,6,Gold);
            }
            if(act==3)for(int i=0;i<10;i++)
            {
                int x=75+i*3,y=70-i%2*3;
                Bead(x,y,2,Cedar,Gold);P(x,y,Gold);
            }
            for(int i=0;i<8;i++)Spark(18+i*20,49+i%3*4,Gold,i);
            Drift(Flame,Gold,true,8);
        }

        void Bamboo(int x,int sign,bool wishes)
        {
            for(int i=0;i<5;i++)
            {
                int u=x+i*3*sign,y=60-12*i;
                for(int j=0;j<13;j++)Bar(u-sign*j/4,y+j,5,j%12==0?Pine:Jade);
                Box(u+1,y+1,1,4,Leaf);Bar(u,y+1,4,Lime);
                for(int d=-1;d<=1;d+=2)
                {
                    int b=u+12*d,v=y-4+W(i);
                    Line(u+1,y+4,b,v,Pine);
                    for(int k=-1;k<=1;k++)
                    {
                        int dx=b+d*8+k*2,dy=v+4*k+W(i);
                        Line(b,v,dx,dy,Pine);Line(b+2*d,v-1,dx,dy-1,Green);
                        Line(b+3*d,v-2,dx-2*d,dy-2,Leaf);
                    }
                    if(wishes && i>=1 && d==(i%2==0?1:-1)*sign)
                    {
                        int c=i switch {1=>Red,2=>Sky,3=>Blush,_=>Gold};
                        Box(b,v,1,4,White);Panel(b-2+W(i),v+3,6,12,c,White);
                        for(int j=0;j<3;j++)Bar(b+W(i),v+6+2*j,2,White);
                    }
                }
            }
        }
        void NewYear()
        {
            Hall();Ground(Dusk,Sky,White);
            foreach(int s in Sides)
            {
                int x=90+58*s;
                Bamboo(x,-s,false);
                for(int j=-1;j<=1;j++)
                {
                    int a=x+j*6,y=j==0?40:49;
                    Panel(a-3,y,7,26,Jade,Leaf);O(a,y,3,4,Pine);O(a,y,2,3,Lime);O(a,y,1,2,Green);
                }
                Panel(x-11,63,23,15,Wood,Tan);
                for(int i=-9;i<=9;i+=3)Box(x+i,64,1,13,Tan);
                Box(x-11,68,23,4,Wine);Bar(x-11,68,23,Flame);Flower(x,70,Red,White);
            }
            for(int j=0;j<2;j++)
            {
                Line(39,34+j,143,34+j,j==0?Bark:Tan);
                for(int i=0;i<9;i++)
                {
                    int x=50+i*10;
                    if((i&1)!=j)continue;
                    Box(x,35,1,6,Wine);Panel(x-5,40+j,11,10,Cedar,Tan);
                    for(int k=0;k<4;k++)Bar(x-5+k,40+j-k,11-2*k,Tan);
                    if(i==4)Flower(x,44,Red,Gold);else Bar(x-2,44+j,5,Red);
                }
            }
            Panel(62,64,57,17,Bark,Cedar);
            for(int u=66;u<118;u+=5)Box(u,65,2,15,Wood);
            Panel(60,61,61,6,Wood,Tan);Bar(63,64,55,K);
            Bead(90,73,6,Wine,Cedar);Box(88,71,5,5,Gold);Box(89,72,3,3,Bark);
            if(act is 1 or 2)
            {
                int x=act==1?84:113,y=act==1?56+W():29+W();
                O(x,y,6,4,Pine);O(x,y,5,3,Leaf);Bar(x-3,y+2,7,Lime);
                foreach(int d in Sides)
                {Bead(x+3*d,y-3,2,White,White);P(x+3*d,y-3,K);Bar(x+5*d-1,y+2,3,Green);}
            }
            else if(act==3)
            {
                Bead(90,50+f,4,Cedar,Gold);Box(89,49+f,3,3,Bark);
                Panel(105,26,13,24,White,Peach);
                Box(111,28,1,9,Red);Bar(108,31,7,Red);
                Line(111,32,108,36,Red);Line(111,32,114,36,Red);
                Bar(108,39,7,Red);Box(111,37,1,5,Red);Bar(109,41,5,Red);Box(109,43,5,4,Red);Box(110,44,3,2,White);
            }
            Drift(Sky,White,false,act==2?28:10);
        }
        void Flower(int x,int y,int body,int light)
        {
            for(int i=0;i<5;i++)
            {
                int u=x+R(Math.Sin(i*1.2566)*3),v=y-R(Math.Cos(i*1.2566)*3);
                O(u,v,2,2,body);O(u-1,v-1,1,1,light);
            }
            O(x,y,2,2,Gold);P(x,y-1,White);
        }
        void Branch(int x,int y,int s,bool autumn)
        {
            int line=autumn?Wine:Rose,mid=autumn?Flame:Pink,light=autumn?Gold:Petal;
            for(int h=0;h<7;h++)
            {
                Line(x+h,y+46,x+16*s+h,y+12,h==0?K:h<4?Bark:Wood);
                Line(x+11*s,y+19+h,x+39*s,y+9+h,h<2?Cedar:Bark);
                Line(x+12*s,y+28+h,x-6*s,y+19+h,h<2?Wood:Bark);
            }
            for(int i=0;i<13;i++)
            {
                int a=x+s*((i*17)%63-14),b=y+((i*7+4)%18);
                O(a,b,12,8,line);O(a,b-2,11,7,mid);O(a-2,b-4,8,5,light);
                for(int j=0;j<6;j++)Bar(a-10+(j*5+i)%17,b+(j*9+i)%9-5,3,j%2==0?mid:light);
            }
            for(int i=0;i<5;i++)Flower(x+(i*14-8)*s,y+6+i*9%17,line,light);
        }
        void Boat(int x,int y)
        {
            for(int i=0;i<11;i++)
            {
                Bar(x-27+i,y+i,55-2*i,K);
                if(i is >0 and <10)Bar(x-25+i,y+i,51-2*i,i<4?Tan:Wood);
                if(i==7)Bar(x-19,y+i,39,Gold);
            }
            for(int i=-1;i<=1;i++)Bar(x+i*14+W(i),y+10+i%2,11,Sky);
        }
        void Dolls()
        {
            Branch(34,19,1,false);Branch(146,16,-1,false);
            foreach(int u in new[]{36,146})
            {
                O(u,67,13,5,Pine);O(u,66,10,3,Jade);Bar(u-6,64,9,Leaf);
            }
            Water();int x=act==3?115+f*2:90+W(),y=66+W(2);
            Boat(x,y);
            foreach(int d in Sides)
            {
                int u=x+9*d,b=y+(act==1?2+W()*2:0);
                for(int i=0;i<13;i++)
                {
                    Bar(u-2-i/2,b-12+i,5+i,K);
                    Bar(u-1-i/2,b-12+i,3+i,i%4==1?Gold:d>0?Red:Blue);
                }
                int h=u-(act==1?3*d:0);
                O(h,b-16,7,6,K);O(h,b-15,5,4,White);Bar(h-4,b-18,9,K);
                P(h-2,b-15,Bark);P(h+2,b-15,Bark);P(h-3,b-14,Pink);P(h+3,b-14,Pink);
                if(d>0)Bead(h,b-22,3,Cedar,Gold);else Panel(h-2,b-29,5,8,Navy,Dusk);
            }
            if(act>=2)for(int i=-1;i<=1;i++)
            {
                Line(x,y-1,x+i*5,y-9,Green);Flower(x+i*4,y-9-i%2*2,Petal,White);
            }
            Drift(Blush,Petal,false,act+9);
        }
        void Stars()
        {
            Ground(Pine,Jade,Aqua);
            Bamboo(30,1,true);Bamboo(150,-1,true);
            for(int i=0;i<32;i++)
            {
                int x=23+i*31%136,y=7+(i*11+act*4)%57;
                Spark(x,y,i%2==0?Gold:Aqua,i);
            }
            if(act>=1)for(int i=0;i<=90;i++)
            {
                int x=45+i,y=40-R((90-i)*i/96.0);
                for(int j=0;j<3;j++)
                {
                    P(x,y+j*4,act==1?Sky:j==1?Gold:Lemon);
                    if(i%9==0)Box(x,y,1,9,Ice);
                }
                if(act>=2 && i%6==0)Spark(x,y-3+W(i),Gold,i/6);
            }
            if(act==3)
            {
                Panel(83,40,15,34,Rose,Pink);Box(85,42,11,30,Blush);
                for(int j=0;j<6;j++)
                {Bar(87+j%2,47+4*j,6-j%3,White);Box(90,46+4*j,1,3,White);}
                Box(90,32,1,10,Gold);
            }
            int u=act==3?90:78+act*10,v=act==3?37:19+W();
            for(int i=0;i<5;i++)
            {
                int x=u+R(10*Math.Sin(i*1.2566)),y=v-R(10*Math.Cos(i*1.2566));
                for(int j=-4;j<=4;j++)Line(u+j,v,u+R((x-u)*.9),y,Gold);
                Line(u,v,x,y,Lemon);
            }
            O(u,v,4,4,Lemon);O(u-1,v-1,2,2,White);
        }
        void Pumpkins()
        {
            Platform();
            foreach(int s in Sides)
            {
                int x=90+s*56;
                Panel(x-10,29,21,41,V,H);Roof(x,31,15,23,Navy,H);
                for(int i=-1;i<=1;i++)Panel(x+5*i-2,39,5,15,Gold,Flame);
                Line(x,14,90,34,K);
            }
            Moon(90,26,21);
            for(int i=-1;i<=1;i++)
            {
                int x=90+i*34,y=58+Math.Abs(i)*6+W(i),r=i==0?17:13;
                Panel(x-3,y-r-6,7,10,Jade,Leaf);
                for(int j=-1;j<=1;j++)
                {
                    int u=x+j*r/2;
                    O(u,y,r*2/3,r-1,Bark); O(u,y,r*2/3-1,r-2,Wood);
                    O(u-1,y-1,r*2/3-2,r-4,Cedar);
                }
                int c=act==3?i switch {-1=>Aqua,0=>Pink,_=>Lime}:Gold;
                foreach(int d in Sides)for(int j=0;j<=5;j++)
                {
                    int e=x+d*6-j/2;
                    Bar(e,y-8+j,j+1,K);if(j>1 && j<5)Bar(e+1,y-8+j,j-1,c);
                }
                for(int j=-9;j<=9;j++)
                {
                    int row=y+4-(act>=2?j*j/18:0);
                    Box(x+j,row,1,5,K);if(j%5!=0)Box(x+j,row+1,1,3,c);
                }
            }
            if(act>0)for(int i=0;i<10;i++)
            {
                int x=26+i*14,y=74+(i*5)%8-Math.Abs(W(i))*(act==1?9:1);
                Box(x-5,y-2,11,5,i%2==0?Pink:Sky);
                Bead(x,y,3,Red,i%2==0?Gold:Lime);
            }
            for(int i=0;i<3;i++)
            {
                int x=57+32*i+W(i),y=19+W(i+1)*2;
                O(x,y,3,3,K);
                foreach(int d in Sides)
                {
                    for(int a=2;a<=10;a++)
                        Box(x+d*a,y-2+a*W(i+2)/2,1,6-a%3,K);
                    P(x+2*d,y,Red);
                }
            }
        }
        void Belfry()
        {
            Platform();
            foreach(int s in Sides)Post(90+43*s,30,45);
            Roof(90,25,60,19,Navy,Blue);
            int x=83+(act==0?W()*2:0);
            Panel(x-3,28,7,8,Wood,Tan);
            O(x,48,19,17,K);O(x,48,18,16,Jade);
            Box(x-19,47,39,18,K);Box(x-18,45,37,18,Jade);Box(x+8,40,9,24,Pine);
            Box(x-14,40,3,21,Green);
            for(int i=0;i<3;i++)Panel(x-20,42+i*10,41,4,Pine,Leaf);
            for(int i=-3;i<=3;i++)Bead(x+5*i,49,2,Pine,Leaf);
            Panel(x-23,62,47,5,Pine,Gold);Bead(x,57,5,Bark,Tan);
            int u=act is 0 or 1?108+W()*4:113;
            Line(116,29,u+4,54,Wood);Line(135,29,u+27,54,Wood);
            Panel(u,52,33,10,Wood,Cedar);Box(u+3,53,2,8,Bark);
            Bar(u+7,56,18,Tan);O(u+33,57,3,5,Bark);O(u+33,57,2,4,Cedar);
            Box(49,29,1,8,Gold);Bead(49,39,5,Teal,Aqua);
            Line(49,42,49+W(),52,Lemon);Panel(47+W(),48,5,10,Sky,Ice);
            if(act<3)for(int d=0;d<=2;d++)
            {
                int r=5+d*3+f/2,a=act==2?48:81,b=act==2?39:55;
                for(int y=-7;y<=7;y++)P(a-r-(act==2?2:21)+y*y/10,b+y,Gold);
            }
            if(act==3)Drift(Blue,White);
            for(int i=0;i<5;i++)Spark(28+i*31,34+7*(i%3),Gold,i+act);
        }

        void Picnic(bool blossom)
        {
            Ground(Pine,Green,Leaf);
            if(blossom)
            {
                Branch(35,17,1,false);Branch(145,15,-1,false);
                foreach(int u in new[]{37,147})
                {
                    O(u,69,10,8,Pine);O(u,68,9,7,Green);O(u-1,65,6,4,Leaf);
                }
                for(int i=-2;i<=2;i++)Lantern(90+i*23,33+5*(2-Math.Abs(i)),11,i);
            }
            else
            {
                for(int i=0;i<14;i++)
                {
                    int u=23+i*10,v=41+(i*11)%23;
                    Line(u,v,u+2,77,Jade);Line(u+1,v,u+3,77,Leaf);
                    Flower(u,v,i%2==0?Red:Gold,i%2==0?Pink:Lemon);
                }
                int r=act==0?14:23;
                for(int i=0;i<24;i++)
                {
                    int x=90+R(r*Math.Sin(i*Math.PI/12)),y=32+R(r*Math.Cos(i*Math.PI/12))+W();
                    Flower(x,y,i%2==0?Green:Gold,i%2==0?Leaf:White);
                }
                if(act>=2)
                {
                    int x=act==2?97+W()*3:89,y=act==2?39+W(2)*3:47+W();
                    O(x,y,9,7,K);O(x,y,8,6,Wood);O(x+2,y+2,5,4,Peach);
                    O(x-3,y,4,3,Bark);O(x+4,y-4,5,5,Bark);O(x+4,y-4,4,4,Tan);P(x+5,y-5,K);Bar(x+9,y-3,3,Gold);
                    if(act==3)for(int j=0;j<4;j++)Spark(62+j*19,24+9*(j%2),White,j+3);
                }
            }
            Table(70,48);Cup(53,65,true);Cup(127,65,true);
            Panel(67,67,47,5,Bark,Tan);
            if(act<2 || !blossom)for(int i=0;i<4;i++)
            {
                int x=75+i*10;
                Bead(x,62,5,blossom?Rose:Green,blossom?Pink:Lime);
                if(act==1)Bar(x-2,59,4,White);
            }
            else if(act==3)for(int j=0;j<3;j++)for(int i=0;i<3;i++)Panel(74+i*11,53+j*5,10,6,Cedar,Gold);
            else for(int i=0;i<6;i++)Bar(73+i*6,65+i%2,5,Green);
            Drift(blossom?Blush:Leaf,blossom?Petal:Lime,false,act==1?21:12);
        }
        void Reed(int x,int y)
        {
            for(int j=-2;j<=2;j++)
            {
                int a=x+j*5+W(j),b=y-22-j*7%9;
                Line(x+j,y,a,b,Green);Line(x+j+1,y,a+1,b,Leaf);
                for(int i=0;i<8;i++)Bar(a+j*i/6,b-i,3,i%2==0?Gold:Tan);
            }
        }
        void Lake()
        {
            Moon(116,26,18);Mist(123,35,Blue,Sky);Reed(33,76);Reed(152,76);Water();
            int x=act==3?93+f*3:72+W();
            Boat(x,66+W(3));Lantern(x,56,22,0);
            Box(x-9,33,2,35,Bark);Bar(x-9,33,12,Cedar);
            if(act==2){Line(121,39,121,64,Ice);Bead(121,65,3,Leaf,Lime);}
            for(int i=0;i<5+act*6;i++)
            {
                int u=30+i*29%113+2*W(i),v=act==1?48+(i%5)*2+W(i):16+i*13%44+W(i)*2;
                O(u,v,2,2,Jade);P(u,v,Lemon);Spark(u,v,Lime,i);
                Bar(u-2,78+i%7,4,i%3==0?Lemon:Leaf);
            }
        }
        void Fireworks()
        {
            Water();
            for(int i=-1;i<=1;i+=2)
            {
                int x=90+i*51;
                Panel(x-12,61,25,11,Wood,Cedar);
                for(int j=-1;j<=1;j++)Panel(x+j*7-3,52,7,12,Navy,Blue);
            }
            for(int i=0;i<10;i++)Spark(32+i*12,8+i*11%42,Ice,i);
            for(int i=0;i<act;i++)
            {
                int x=act==1?90:act==2?64+i*48:42+i*48;
                int y=act==1?30:i==1?26:39;
                int c=i switch {0=>Blush,1=>Gold,_=>Sky},t=(f+i*3)%8;
                for(int j=0;j<20;j++)
                {
                    double a=j*Math.PI/10;
                    int r=9+t*2-j%2*4;
                    int u=x+R(Math.Cos(a)*r),v=y+R(Math.Sin(a)*r)+t/3;
                    Line(x+R(Math.Cos(a)*(r-4)),y+R(Math.Sin(a)*(r-4))+t/3,u,v,c);
                    P(u,v,j%2==0?White:Gold);
                    Bar(u,73+j*3%14,2+i,c);
                }
                Spark(x,y,White,i);
            }
            if(act==0)
            {
                int x=39+6*f,y=51-6*f;
                Line(x,y,x-5,y+5,Flame);Spark(x,y,Gold,1);P(x,y,Lemon);Bar(x,77,4,Gold);
            }
        }
        void MoonView()
        {
            int y=act switch {0=>24+W(),1=>22,2=>30,_=>20};
            Moon(90,y,17);Mist(57,24,Blue,Sky);Mist(125,37,H,J);
            Ground(Navy,Dusk,Blue);Reed(36,80);Reed(145,81);Reed(49,77);Reed(129,79);
            Panel(69,64,43,17,Wood,Tan);Bead(90,73,5,Bark,Cedar);
            Panel(62,61,57,6,Bark,Tan);
            for(int i=0;i<=(act==0?0:act<3?2:3);i++)
            for(int j=0;j<4-i;j++)Bead(75+j*10+i*5,58-i*7,5,J,White);
            for(int i=0;i<8;i++)Spark(38+i*14,8+i*7%23,Gold,i);
        }
        void Harvest()
        {
            Branch(40,17,1,true);Branch(140,20,-1,true);Ground(Bark,Wood,Tan);
            Reed(35,76);Reed(147,76);
            Panel(57,61,67,19,Bark,Cedar);
            for(int i=0;i<4;i++)for(int j=0;j<7;j++)Bar(59+j*9+i%2*3,65+i*4,6,Tan);
            for(int j=-2;j<=2;j++)
            {
                int x=90+j*14,y=51+Math.Abs(j)*4;
                if(act==0 && j!=0)continue;
                O(x,y,11,7,K);O(x,y,10,6,Rose);O(x-2,y-2,7,3,Blush);O(x+5,y,5,5,Gold);
                Bar(x+3,y-2,4,Lemon);
            }
            Panel(52,59,77,6,Bark,Cedar);Flower(63,62,Red,Gold);
            if(act>=2)for(int i=0;i<9;i++)
            {
                int y=75+W(i)*2;
                O(64+i*7,y,5,8,Red);O(64+i*7,y+2,4,6,Cedar);O(64+i*7,y+4,2,4,Gold);
            }
            if(act==3)for(int i=0;i<4;i++)
            {
                int x=57+i*22,y=41+i%2*5+W(i);
                Panel(x-4,y-6,9,13,Gold,Peach);
                for(int j=-3;j<=3;j+=3)Bar(x-2,y+j,5,Wine);
            }
            Drift(Flame,Gold,false,act==3?28:12);
        }
        void Rabbit(int x,int y,int r)
        {
            foreach(int d in Sides)
            {
                int u=x+d*r/2;
                O(u,y-r,3,r,Dusk);O(u,y-r,2,r-1,Ice);Box(u,y-r*2+3,1,r-2,Pink);
            }
            O(x,y,r+3,r,Dusk);O(x,y,r+2,r-1,Ice);O(x-1,y-2,r,r-3,White);
            foreach(int d in Sides){Box(x+4*d,y-2,2,3,Red);Bar(x+5*d-1,y+2,3,Pink);}
            P(x,y,Blush);
        }
        void Race()
        {
            Ground(Dusk,Sky,White);GroundDrifts();
            int flag=act==3?37:142;
            Panel(flag-2,28,5,49,Wood,Tan);
            for(int i=0;i<17;i++)Box(flag+(act==3?-1:1)*(i+2),30+i/3,1,14-i*3/4,i%6==0?White:Red);
            if(act>0)Rabbit(61,56,16);
            for(int i=0;i<3;i++)
            {
                int x=(act<2?26:act==2?62+f*5:95)+i*17;
                Rabbit(x,72+(act==2?W(i)*4:0),6);
            }
            if(act>=2)
            {
                for(int i=0;i<14;i++)Bar(137+i/3,56+i,10-i*2/3,Cedar);
                Box(139,51,5,6,Green);Bar(138,60,6,Gold);
            }
            Drift(Sky,White,false,act*4+12);
        }
        void GroundDrifts()
        {
            for(int i=0;i<6;i++)
            {
                int x=34+i*22,y=67-i%3*4;
                O(x,y,19,10,Blue);O(x,y-2,18,10,Ice);O(x,y-4,17,8,White);
            }
        }
        void Stove()
        {
            Ground(Bark,Wood,Tan);
            Panel(39,16,103,56,Bark,Cedar);Box(44,20,93,47,Dusk);
            Moon(110,37,14);
            for(int i=0;i<14;i++)Spark(48+i*23%84,24+i*9%37,Ice,i);
            for(int j=0;j<6;j++)Box(45+j*18,19,3,48,Wood);
            for(int j=0;j<4;j++)Box(43,20+j*14,95,2,Wood);
            foreach(int x in new[]{31,149})Lantern(x,36,16,x);
            for(int i=0;i<29;i++)
            {
                int w=42+i/2;
                Bar(90-w,55+i,2*w+1,K);
                for(int j=1-w;j<w;j++)
                {
                    int c=act==3?Blue:Red;
                    if((j+i/2+52)%12<3)c=act==3?Sky:Blush;
                    if(i%10<2)c=act==3?Ice:Coral;
                    P(90+j,55+i,c);
                }
            }
            if(act==0)
            {
                O(90,74,15,10,Bark);Bead(90,73,8+W(),Cedar,Gold);
            }
            if(act>0)for(int i=0;i<18;i++)
            {
                int x=37-i,y=79-i*i/12+W()*i/9;
                O(x,y,4,4,K);
            }
            if(act>0)for(int i=0;i<18;i++)
            {
                int x=37-i,y=79-i*i/12+W()*i/9;
                O(x,y,3,3,i%7<3?Wood:Cedar);
            }
            if(act>=2)for(int i=0;i<9;i++)Bead(26+i*16,23+W(i)*2+i%2*9,3,Blue,Ice);
            Panel(42,50,97,10,Bark,Tan);Box(44,52,93,4,Cedar);
            for(int i=0;i<3;i++)
            {
                int x=72+i*16+(i==0 && act==1?W()*10:0);
                Bead(x,48,6,Wood,Gold);Bar(x-2,42,6,Leaf);
            }
            Cup(124,48,true);Cup(55,48,true);
            Drift(Ice,White,false,8);
        }
    }
}
