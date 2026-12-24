// The scenery and evidence are separate 2x layers. Draw with integer ink
// on the logical grid: no opacity curves, interpolation or scaled sprites.
internal static partial class IncidentArt
{
    internal static Bitmap Paint(string key,int phase,int frame) =>
        new Tile(144,84,phase,frame).Draw(key,false);
    internal static Bitmap Clue(string key,int frame) =>
        new Tile(48,40,2,frame).Draw(key,true);

    sealed partial class Tile(int width,int height,int phase,int f)
    {
        readonly int[,] ink=new int[width,height];
        const int Plum=0x34223f,Violet=0x59406b,Heather=0x967798,Lilac=0xc8abd3,
            Night=0x292441,Dusk=0x464575,Blue=0x547aca,Sky=0x65ccef,
            Mint=0x97f0e2,Ice=0xcaf8ff,Pearl=0xfffbef,Cream=0xffedab,
            Gold=0xffc74d,Amber=0xf18e43,Bark=0x723f54,Wood=0xb8624e,
            Wine=0x86294e,Ruby=0xcf3451,Blush=0xff7179,Rose=0xea5591,
            Pink=0xffa5bd,Petal=0xffdeeb,Deep=0x164953,Teal=0x277777,
            Lake=0x41b7bc,Jade=0x359460,Leaf=0x77d14f,Lime=0xd4f983;
        static readonly int[] Sway=[0,1,1,1,0,-1,-1,-1];
        static readonly int[] Jump=[0,1,-3,-9,-13,-12,-6,1];
        int Wave(int shift=0)=>Sway[(f+shift)&7];
        bool End=>phase==3;
        bool Active=>phase is 1 or 2 || End && f<3;

        public Bitmap Draw(string key,bool clue)
        {
            if((uint)f>=8 || (uint)phase>=4)throw new ArgumentOutOfRangeException();
            switch(key)
            {
                case "mist":
                    if(clue)
                    {
                        Bat(24,20+Wave(),f);
                        Twinkle(14,13,Blush,0);Twinkle(34,27,Gold,4);
                    }
                    else Tower();
                    break;
                case "spring":if(clue)SnowFlower(24,20+Wave());else Bough();break;
                case "night":if(clue)Moon(22,19+Wave(),9,true);else Eaves();break;
                case "frog":
                    if(clue)
                    {
                        Frog(24,27+Jump[f]/3,f);
                        for(int side=-1;side<=1;side+=2)
                        {
                            int n=f<4?f:7-f;
                            P(24+side*(10+n),26-n-f/3,Sky);
                            P(24+side*(10+n),25-n-f/3,Ice);
                        }
                    }
                    else Pond();
                    break;
                default:
                    if(!DrawDawn(key,clue) && !DrawDusk(key,clue) && !DrawStars(key,clue))
                        throw new ArgumentOutOfRangeException(nameof(key));
                    break;
            }
            if(!clue && End && f<5)
            {
                // A short amber scatter signals the moment the spell breaks.
                int cx=key switch {"mist"=>104,"spring"=>69,"night"=>43,_=>71};
                int cy=key switch {"mist"=>23,"spring"=>26,"night"=>26,_=>39};
                for(int i=0;i<8;i++)
                {
                    double a=Math.PI*i/4;
                    int u=cx+R(Math.Cos(a)*(13+3*f)),v=cy+R(Math.Sin(a)*(10+2*f));
                    Twinkle(u,v,Gold,2+(i&1));
                }
            }
            if(clue)
            {
                // One mote circles the evidence, a different hold on every beat.
                int[] px=[16,13,7,-5,-13,-16,-11,8],py=[-5,5,12,13,7,-5,-11,-13];
                int color=key switch {"frog"=>Mint,"mist"=>Blush,"spring"=>Ice,_=>Cream};
                P(24+px[f],20+py[f],color);
            }
            var b=new Bitmap(width*2,height*2);
            for(int y=0;y<height;y++)for(int x=0;x<width;x++)
            {
                int c=ink[x,y];if(c==0)continue;
                Color color=Color.FromArgb(unchecked((int)0xff000000)|c);
                b.SetPixel(x*2,y*2,color);b.SetPixel(x*2+1,y*2,color);
                b.SetPixel(x*2,y*2+1,color);b.SetPixel(x*2+1,y*2+1,color);
            }
            return b;
        }
        void P(int x,int y,int c)=>ink[x,y]=c;
        void Bar(int x,int y,int length,int c)
        {
            for(int i=0;i<length;i++)P(x+i,y,c);
        }
        void Box(int x,int y,int w,int h,int c)
        {
            for(int i=0;i<h;i++)Bar(x,y+i,w,c);
        }
        static int R(double n)=>(int)Math.Round(n);
        void Line(int x,int y,int u,int v,int c)
        {
            int n=Math.Max(1,Math.Max(Math.Abs(x-u),Math.Abs(y-v)));
            for(int j=0;j<=n;j++)P(x+R((u-x)*j/(double)n),y+R((v-y)*j/(double)n),c);
        }
        void Oval(int x,int y,int a,int b,int c)
        {
            for(int h=-b;h<=b;h++)
            {
                int span=R(a*Math.Sqrt(1-h*h/(double)(b*b)));
                Bar(x-span,y+h,2*span+1,c);
            }
        }
        void Twinkle(int x,int y,int c,int seed)
        {
            int n=(f+seed)&7;
            if(n==0 || n==7)return;
            int h=n==4?2:n is 3 or 5?1:0;
            Bar(x-h,y,h*2+1,c);Box(x,y-h,1,h*2+1,c);
            if(h>0)P(x,y,Pearl);
        }
        // Four little brackets mark the piece of evidence for the investigator.
        void Focus(int x,int y,int c)
        {
            foreach(int dx in new[]{-1,1})foreach(int dy in new[]{-1,1})
            {
                int u=x+dx*(15+Wave()),v=y+dy*(12+Wave());
                Line(u,v,u-dx*4,v,c);Line(u,v,u,v-dy*4,c);
                P(u-dx,v-dy,Pearl);
            }
        }

        // A red familiar, with two discrete strokes and a tucked-wing hold.
        void Bat(int x,int y,int beat)
        {
            int flap=beat&3;
            for(int s=-1;s<=1;s+=2)
            {
                void D(int a,int b,int c)=>P(x+s*a,y+b,c);
                D(2,-4,Plum);D(2,-3,Plum);D(1,-3,Plum);
                int wing=flap switch {0=>-5,1 or 3=>-2,_=>2};
                for(int j=3;j<=10;j++)
                {
                    int top=R(wing*(j-3)/7.0)-(j is >=5 and <=8?3:1);
                    int bottom=top+(j switch { 10=>0,9=>3,8=>6,7=>5,6=>4,5=>6,4=>4,_=>3 });
                    for(int h=top;h<=bottom;h++)
                        D(j,h,h==top || h==bottom?Plum:h==top+1?Blush:j is 4 or 7?Wine:Ruby);
                }
            }
            Oval(x,y,2,2,Plum);Bar(x-1,y-2,3,Ruby);
            P(x-1,y,Cream);P(x+1,y,Cream);P(x,y+2,Ruby);P(x,y+3,Plum);P(x,y+1,Wine);
        }
        void Cloud(int x,int y,int deep,int mid,int bright)
        {
            Bar(x-17,y,5,mid);Bar(x-11,y,19,deep);Bar(x+6,y+2,11,mid);
            Bar(x-9,y-1,20,mid);Bar(x+7,y-2,7,bright);
            Bar(x-5,y-2,8,bright);Bar(x-3,y-3,5,mid);
            Bar(x-15,y+3,15,deep);Bar(x-3,y+2,7,mid);
            Bar(x+11,y-5,4,mid);P(x+16,y-5,bright);
        }
        void Spire(int x,int y,int size,int h)
        {
            int w=size-2;
            Box(x-w,y,w*2+1,h,Plum);Box(x-w+1,y,2*w-1,h,Violet);
            Box(x+1,y,w-1,h,Dusk);
            Box(x-w+1,y,1,h,Heather);
            for(int i=0;i<=size*2;i++)
            {
                int half=R(i*i/(4.0*size));
                Bar(x-half,y-size*2+i,2*half+1,Plum);
                if(half>0)Bar(x-half+1,y-size*2+i,2*half-1,Wine);
                if(half>1)Bar(x-half+1,y-size*2+i,half-1,Ruby);
                if(half>2 && i%3==0)P(x-half+1,y-size*2+i,Blush);
            }
            Bar(x-size-1,y+1,2*size+3,Plum);
            Bar(x-size,y,2*size+1,Wood);
            Box(x,y-2*size-5,1,6,Plum);Bar(x-1,y-2*size-4,3,Gold);
            P(x,y-2*size-5,Cream);
            if(size<=7)
            {
                Box(x-2,y+5,5,8,Plum);Bar(x-1,y+4,3,Plum);
                Box(x-1,y+6,3,6,Gold);P(x,y+5,Cream);
                Box(x,y+7,1,5,Wood);Bar(x-1,y+8,3,Amber);
                Bar(x-w,y+14,2*w+1,Lilac);
                return;
            }
            Oval(x,y+10,8,8,Plum);Oval(x,y+10,7,7,Wood);
            Oval(x,y+10,6,6,Gold);Oval(x,y+10,5,5,Cream);
            P(x-5,y+10,Bark);P(x+5,y+10,Bark);P(x,y+5,Bark);P(x,y+15,Bark);
            Line(x,y+10,x,y+6,Plum);Line(x,y+10,x+(End?3:-3),y+8,Plum);
            P(x,y+10,Ruby);Bar(x-w,y+19,2*w+1,Plum);Bar(x-w+1,y+20,w,Heather);
        }
        void Tower()
        {
            int drift=Wave()*2;
            bool dawn=End && f>3;
            int a=dawn?Wood:Wine,b=dawn?Amber:Ruby,c=dawn?Cream:Blush;
            if(Active)
            {
                Cloud(35+drift,25,a,b,c);
                Cloud(104-drift,42,a,b,c);
                Cloud(22+Wave(2)*2,48,a,b,c);
            }
            // Roofs overlap a continuous row of luminous windows.
            Box(43,57,56,12,Plum);Box(45,59,52,8,Violet);
            for(int i=46;i<98;i+=6)
            {
                Box(i,60,3,5,Plum);Box(i+1,61,1,3,(f+i)%8==1?Cream:Gold);
            }
            Spire(49,50,6,19);Spire(92,48,6,21);Spire(70,39,10,31);
            Box(43,68,56,3,Plum);Box(50,71,39,1,Violet);
            for(int i=0;i<(Active?6:3);i++)
                Cloud(24+19*i+Wave(i)*2,64+((i*5+3)%11),a,b,c);
            Cloud(100+drift,70,a,b,c);
            if(Active)Cloud(62-drift,54,a,b,c);
            if(phase==2)Focus(105,23,Gold);
            if(!End || f<4)Bat(105+Wave(2)*2,23+Wave()*2-(End?f*3:0),f);
            if(phase==1)Bat(34-drift,39+Wave(1),f+1);
            for(int i=0;i<7;i++)Twinkle(15+i*19,12+(i*17)%40,dawn?Cream:Blush,i);
        }

        static int Colour(char c)=>c switch {
            'K'=>Plum, 'V'=>Violet, 'A'=>Wine, 'B'=>Rose, 'C'=>Pink, 'D'=>Petal,
            'E'=>Pearl, 'F'=>Gold, 'G'=>Cream, 'H'=>Amber,
            't'=>Deep, 'j'=>Jade, 'g'=>Leaf, 'l'=>Lime,
            'b'=>Sky, 'i'=>Ice, 'f'=>Blue, 'o'=>Night, 'r'=>Blush,
            _=>throw new ArgumentException("Unknown ink")
        };
        void Stamp(int x,int y,params string[] rows)
        {
            for(int i=0;i<rows.Length;i++)
                for(int j=0;j<rows[i].Length;j++)
                    if(rows[i][j]!='.')P(x+j,y+i,Colour(rows[i][j]));
        }
        void SnowFlower(int x,int y)
        {
            // A notch in each petal, frost on the edge, amber pollen at the heart.
            Stamp(x-8,y-8,
                "......ff.ff......",
                ".....fEiEiEf.....",
                ".....iDDDDDi.....",
                ".....iCDDCCi.....",
                ".ffi.fiCCCi.iff..",
                "fEEiifCBBCfiEEif.",
                ".iDDCCBGBBCCDDi..",
                "fiDCCBGFEGBCCDif.",
                ".fiCCCBGGBCCCiif.",
                "..fiiCBBBBCiif...",
                "....iCBBCBCi.....",
                "...iDCBCiBCDi....",
                "...iDCCi.iCDi....",
                "...iDiif.fiEi....",
                "....fi....if.....");
            if(Wave(1)>0)Twinkle(x-6,y-4,Pearl,2);
            Twinkle(x+10,y-7,Ice,0);Twinkle(x-9,y+7,Pink,4);
        }
        void Bud(int x,int y,bool snow)
        {
            if(snow)
                Stamp(x-3,y-3,"..ii...",".iEEii.","iEDDDii","biDDCib",".biCib.","..bfb..");
            else
                Stamp(x-3,y-3,"..B.B..",".BDEDB.","BCCDCCB","BDCFCDB",".BCCCB.",".BDBDB.","..B.B..");
        }
        void Flurry(int x,int y,bool pink,bool large)
        {
            if(pink)
            {
                Bar(x,y,2,Blush);Bar(x+1,y-1,2,Petal);P(x+1,y,Pink);P(x+2,y-2,Rose);
                if(large)P(x+2,y,Pink);
            }
            else if(large)Stamp(x-2,y-2,"..b..",".bib.","biEib",".bib.","..b..");
            else {P(x,y,Ice);P(x,y+1,Sky);}
        }
        void Bough()
        {
            bool thaw=End && f>=3;
            int snowLine=phase==0?53:End?f*19:0;
            void Limb(int x,int y,int u,int v,int girth)
            {
                int n=Math.Max(Math.Abs(x-u),Math.Abs(y-v));
                for(int j=0;j<=n;j++)
                {
                    int a=x+R((u-x)*j/(double)n),b=y+R((v-y)*j/(double)n);
                    int w=girth-(j*2/n);
                    w=Math.Max(1,w);
                    Box(a,b-w,1,2*w+1,Plum);
                    if(w>=2)Box(a,b-w+1,1,w,Bark);
                    if(w>=3 && j%4<3)P(a,b-w+1,Wood);
                    if(a>snowLine && Math.Abs(u-x)>=Math.Abs(v-y) && (j+2)%13>1)
                    {
                        int h=(a/3%2)+2;
                        Box(a,b-w-h,1,h,Ice);
                        P(a,b-w,Sky);if(j%3==0)P(a,b-w-h,Pearl);
                    }
                }
            }
            // The branches and the snow line stay fixed; only the loose petals move.
            Limb(17,65,40,52,5);Limb(40,52,65,51,4);
            Limb(65,51,85,37,3);Limb(85,37,113,34,2);
            Limb(38,52,43,31,3);Limb(43,31,58,22,2);
            Limb(42,41,29,31,2);Limb(54,51,77,61,2);
            Limb(76,61,97,56,2);Limb(83,38,86,21,2);
            Limb(86,21,95,17,1);Limb(98,35,107,24,1);
            Limb(99,35,115,44,1);
            // Snow bank below the broken-off sprig.
            Oval(26,70,14,2,Blue);Oval(28,69,11,2,Sky);
            Oval(25,68,10,2,thaw?Jade:Ice);Bar(36,70,12,thaw?Leaf:Ice);
            if(thaw)Bar(17,67,12,Leaf);
            (int x,int y)[] flowers=[
                (28,30),(34,32),(41,32),(48,27),(56,23),(60,19),(55,17),
                (74,60),(81,59),(88,56),(96,56),(99,52),(43,44),
                (82,24),(86,21),(94,17),(110,31),(117,33),(106,23),
                (113,43),(119,44),(102,38),(68,49),(34,50)
            ];
            Limb(54,24,55,17,1);Limb(55,24,60,19,1);
            Limb(34,54,34,49,1);Limb(86,28,82,24,1);Limb(64,52,68,48,1);
            Limb(105,37,102,39,1);Limb(96,56,99,52,1);
            Limb(86,58,86,54,1);Limb(114,43,119,44,1);
            Limb(111,35,117,33,1);Limb(35,37,34,32,1);
            Limb(105,29,106,23,1);Limb(91,19,96,16,1);
            int i=0;
            foreach(var (x,y) in flowers)
            {
                if(i%3==0)
                {
                    int s=(i&1)==0?1:-1;
                    Line(x,y,x+4*s,y-3,Jade);Line(x+2*s,y,x+5*s,y-3,thaw?Leaf:Teal);
                }
                Bud(x,y,x>snowLine && i%4!=0); i++;
            }
            if(phase==2)
            {
                int x=69,y=26+Wave();
                Focus(x,y,Ice);SnowFlower(x,y);
            }
            if(Active)
            {
                for(int j=0;j<4;j++)
                {
                    int x=31+j*22,y=j switch {0=>56,1=>52,2=>45,_=>37};
                    Line(x,y+2,x,y+8-j,Sky);Line(x+1,y+2,x+1,y+6-j,Ice);
                    int drop=(f+2*j)&7;
                    if(drop<5)P(x,y+9-j+drop*2,Ice);
                }
            }
            for(int j=0;j<(Active?33:14);j++)
            {
                int step=(f+5*j)&7;
                int x=8+j*37%126+Wave(j)*2;
                int y=8+j*13%39+step*4;
                Flurry(x,y,thaw || (!Active && j%3==0),j%4==0);
            }
            for(int j=0;j<5;j++)Twinkle(17+j*24,16+j*17%44,thaw?Gold:Ice,3*j);
        }

        // A moon like cracked porcelain: the missing right-hand sliver is
        // a separate curved chip rather than a mouth-shaped sector.
        void Moon(int x,int y,int radius,bool broken)
        {
            int gap=broken?3+Wave():0;
            int Crack(int h)=>radius/2+(h<-5?1:h<-2?0:h<0?-1:h<2?1:h<4?0:-1);
            for(int h=-radius;h<=radius;h++)
            {
                int span=R(Math.Sqrt(radius*radius-h*h));
                for(int dx=-span;dx<=span;dx++)
                {
                    int dist=h*h+dx*dx;
                    int c=dist>(radius-1)*(radius-1)?Amber:
                        dist>(radius-2)*(radius-2)?Gold:h+dx<-5?Pearl:Cream;
                    if(dx>=Crack(h) && broken)
                    {
                        bool edge=dx==Crack(h) || dx<Crack(h-1) || dx<Crack(h+1);
                        P(x+dx+gap,y+h+2,edge?Amber:c);
                    }
                    else
                    {
                        if(broken && dx==Crack(h)-1)c=Amber;
                        P(x+dx,y+h,c);
                    }
                }
            }
            Bar(x-5,y+2,3,Gold);Bar(x-4,y+3,3,Gold);P(x-1,y+5,Gold);
            if(broken)
            {
                Twinkle(x+radius+4,y-6,Cream,1);Twinkle(x+8,y+10,Pearl,4);
            }
            Twinkle(x-radius+1,y-5,Pearl,5);
        }
        void Eaves()
        {
            bool dawn=End && f>=4;
            int mx=43,my=dawn?29+(f-4)*4:26;
            if(phase==2)Focus(mx+2,my+1,Cream);
            Moon(mx,my,phase is 0 or 2?10:12,Active);
            for(int i=0;i<(Active?24:10);i++)
            {
                int x=9+17*i%126,y=7+(i*31)%46;
                if(Math.Abs(x-mx)>13 || Math.Abs(y-my)>11)
                    Twinkle(x,y,dawn?Blush:i%2==1?Lilac:Cream,i);
            }
            if(Active)
            {
                int k=(f+1)&7;
                for(int j=0;j<5;j++)
                    if(k>=j && k<7)Line(96-8*k+4*j,10+k*3-j,99-8*k+4*j,9+k*3-j,j==0?Cream:Heather);
            }
            int a=dawn?Wine:Dusk,b=dawn?Blush:Blue,c=dawn?Cream:Lilac;
            Cloud(29+Wave(),37,a,b,c);
            Cloud(64-Wave(),46,a,b,c);
            if(Active)Cloud(105+Wave(3)*2,24,a,b,c);
            // Moonlit tiled roof, turned-up hip and a small swinging wind bell.
            for(int i=0;i<49;i++)
            {
                int x=81+i,y=49-R((i-9)*(i-9)*.0075);
                Box(x,y,1,8,Night);P(x,y,b);P(x,y+1,a);P(x,y+3,Violet);
                if(i%4==0)Box(x,y,1,4,c);
                if(i%4==1)Box(x,y,1,4,Dusk);
                P(x,y+6,Wood);P(x,y+7,Plum);
            }
            Line(80,45,84,50,Night);Line(81,45,85,50,c);
            for(int i=0;i<4;i++)
            {
                int u=130-i*4;
                int v=39+i*2;
                Box(u,v,2,6,Plum);P(u,v,Gold);P(u+1,v,Amber);
            }
            Box(114,54,8,15,Plum);Box(115,54,2,15,Wood);Box(117,54,3,15,Bark);
            Box(124,53,5,14,Wine);Box(125,54,4,12,Cream);
            Bar(120,60,9,Wood);Box(111,68,20,2,Night);
            Box(87,57,39,2,Bark);Box(89,59,24,1,Plum);Box(91,56,7,4,Wood);
            int bell=94+Wave();
            Line(94,58,bell,61,Gold);
            Stamp(bell-4,60,"...ttt...","..biEEb..",".biibbbb.",".biibbfb.",".fbffbff.",".tbbbbbt.","..ttttt..");
            Line(bell,66,bell+Wave(),68,Cream);
            for(int h=0;h<7;h++)Bar(bell-1+Wave()+h*Wave(1)/3,69+h,3,h%3==0?Blush:Ruby);
            // Soft horizontal reflections below, reeds in the near corner.
            for(int i=0;i<7;i++)
            {
                int len=22-2*i;
                int x=41-len/2+Wave(i)*3;
                Bar(x,53+i*3,len,i%2==0?Gold:b);
                Bar(x+2,53+i*3,4,c);
            }
            for(int i=0;i<6;i++)
            {
                int x=16+i*8,y=65+(i*11)%7;
                Bar(x,y+3,9,Teal);Bar(x+2,y+2,6,Lake);
            }
            for(int i=0;i<4;i++)
            {
                int x=12+i*4,xx=x-3+Wave(i),tip=49+5*(i%3);
                Line(x,72,xx,tip,Teal);Line(x,71,x+5,61,Jade);
                Line(xx,tip+2,xx-3,tip-5,Amber);
                Line(xx+1,tip+1,xx-2,tip-5,Cream);
            }
        }

        // Four held drawings: crouch, spring, stretch and blink.
        void Frog(int x,int y,int beat)
        {
            int age=beat&7;
            bool blink=age==1, spring=age is 2 or 6, air=age is 3 or 4 or 5;
            int top=y-(air?14:spring?13:blink?10:12);
            if(air)
            {
                Stamp(x-10,top+7,
                    ".ttt.............ttt.",
                    "tllgt...........tgllt",
                    ".tggjt.........tjggt.",
                    "..ttttt.......ttttt..",
                    "....tglt.....tlgt....",
                    "...tggjt.....tjggt...",
                    "..tjtggtt...ttggtjt..",
                    ".ttggjtggtttggtjggtt.",
                    "tggtt..ttgggtt..ttggt",
                    ".tt......ttt......tt.");
            }
            else
            {
                Stamp(x-10,y-5,
                    "....ttt.......ttt....",
                    "..ttglgt.....tglgtt..",
                    ".tlgjgjt.....tjgjglt.",
                    ".tgjggt.......tggjgt.",
                    "..ttgjjtt...ttjjgtt..",
                    ".tggttttt...tttttggt.",
                    "..tt.............tt..");
            }
            int mid=top+(blink?4:6);
            if(blink)Stamp(x-8,top,
                "...ttt.....ttt...",
                "..tllgtttttgllt..",
                ".tgoogggggggoogt.",
                ".tgggggggggggggt.");
            else Stamp(x-8,top,
                "...ttt.....ttt...",
                "..tlllt...tlllt..",
                ".tgEEggtttggEEgt.",
                ".tEooEglglEooEgt.",
                ".tEoEEggggEoEEgt.",
                ".tgggggggggggggt.");
            Stamp(x-8,mid,
                "tggCCgggggggCCggt",
                ".tjggtgggggtggjt.",
                "..tgggtttttgggt..",
                "...tjlEEEEEljt...",
                "...tgglGGGlggt...",
                "..tglgtGGGtglgt..",
                "..ttttttttttttt..");
            if(air)
            {
                Bar(x-5,mid+5,11,Jade);Bar(x-3,mid+5,7,Cream);
                Bar(x-5,mid+6,11,Deep);Bar(x-3,mid+6,7,Gold);Bar(x-3,mid+7,7,Deep);
            }
        }
        void Pad(int x,int y,int size)
        {
            Oval(x,y+1,size,4,Deep);Oval(x,y,size,4,Jade);
            Bar(x-size+3,y-2,size-5,Leaf);Bar(x-size+6,y-3,size-6,Lime);
            Line(x-2,y,x+5,y-3,Teal);Line(x-2,y,x-6,y+2,Teal);
            Line(x,y,x+size,y+2,Deep);
            Line(x+3,y+1,x+size-2,y+3,Lake);
            Line(x+5,y+2,x+size-3,y+4,Sky);
        }
        void Lily(int x,int y)
        {
            Stamp(x-7,y-10,
                ".......A.......",
                "......BDB......",
                "...A..BEB..A...",
                "...BDBCEDBDB...",
                "...BEDCEDEEB...",
                ".BBBCDCEDCCBBB.",
                ".BDECBBGBBCEDB.",
                "..BCDDFEFDDDCB..",
                "...BBCFFFFCBB...",
                ".....BBBBB.....");
        }
        void Ripple(int x,int y,int seed)
        {
            int j=(seed+f)&7;
            if(j>=7)return;
            int span=5+2*j;int c=j<4?Mint:Lake;
            Bar(x-span,y+2,span/2,c);Bar(x+span/2,y+2,span/2,c);
            Bar(x-span+3,y-1,4,Sky);Bar(x+span-8,y-1,4,Sky);
            Bar(x-span/2,y+3,span,j<=2?Ice:Teal);
            if(j<4)for(int s=-1;s<=1;s+=2)
            {
                int dy=j switch {0=>-2,1=>-6,2=>-5,_=>-1};
                Box(x+(3+j*2)*s,y+dy,1,2,Mint);
                P(x+(5+j*2)*s,y+dy+2,Ice);
            }
        }
        void Pond()
        {
            for(int i=0;i<17;i++)
            {
                int x=13+29*i%107+Wave(i),y=51+(11*i)%25,n=5+(i*7)%11;
                Bar(x,y,n,Teal);Bar(x+1,y,n/2,Lake);
                if(i%2==1)Bar(x+4,y-1,3,Mint);
            }
            for(int s=-1;s<=1;s+=2)
            {
                int x=72+s*52;
                for(int j=0;j<5;j++)
                {
                    int u=x+j*2*s,tip=28+(j*7+(s+1)*4)%22;
                    int v=u+j*s+Wave(j);
                    Line(u,63,v,tip,Jade);
                    Line(u,62,u-5*s,46+j,Leaf);
                    Line(u+s,61,u-4*s,48+j,Teal);
                    if(j%2==0)
                    {
                        Box(v-1,tip-6,3,9,Bark);Box(v-1,tip-6,1,7,Wood);
                        P(v,tip-7,Amber);P(v-1,tip-5,Gold);
                    }
                }
            }
            Ripple(41,65,2);Ripple(101,64,6);
            int yy=50+Wave();
            Pad(71,yy,17);Pad(36,59,14);Pad(108,59,14);
            Pad(55,70,10);Lily(55,70);Pad(90,71,10);Lily(90,71);
            if(Active)
            {
                Frog(36,57+Jump[(f+3)&7],f+3);
                Frog(108,57+Jump[(f+6)&7],f+6);
            }
            else
            {
                Lily(36,60);Lily(108,60);
            }
            if(phase==2)Focus(71,yy-10,Gold);
            if(!End || f<7)
            {
                int hop=phase switch { 0=>Jump[f]/2,1=>Jump[f],2=>0,_=>Jump[f] };
                Frog(71,yy-2+hop,phase==2?(f<2?1:0):f);
            }
            else { Ripple(72,47,3);Lily(71,yy); }
            // Fireflies outline the pond without filling in the water.
            for(int i=0;i<(Active?10:5);i++)
                Twinkle(23+10*i+Wave(i),12+(11*i)%23+Wave(i+1),Lime,i);
        }
    }
}
