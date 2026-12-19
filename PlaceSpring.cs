// Spring landmarks use logical pixels throughout. Both loops run on the same
// wind and lighting clock, so an arriving guest never resets the background.
static partial class StageArt
{
    sealed partial class Ink
    {
        public void PlaceSpring(int id)
        {
            int beat=f&15;
            double wind=beat*22.5;
            switch(id)
            {
                case 14: PSpringSakura(beat,wind); break;
                case 19: PSpringHakugyoku(beat,wind); break;
                case 21: PSpringVeil(beat,wind); break;
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
        }

        void PSpringOval(int x,int y,int rx,int ry,int ink)
        {
            for(int v=-ry;v<=ry;v++)
            {
                int u=R(rx*Math.Sqrt(1-v*v/((ry+.15)*(ry+.15))));
                Line(x-u,y+v,x+u,y+v,ink);
            }
        }
        void PSpringBox(int x,int y,int w,int h,int ink)
        {
            for(int i=0;i<h;i++) Line(x,y+i,x+w-1,y+i,ink);
        }
        void PSpringStroke(int ink,params int[] chain)
        {
            for(int i=2;i<chain.Length;i+=2)Line(chain[i-2],chain[i-1],chain[i],chain[i+1],ink);
        }
        void PSpringShape(int ink,params int[] xy)
        {
            int top=xy[1],bot=top;
            for(int i=3;i<xy.Length;i+=2){top=Math.Min(top,xy[i]);bot=Math.Max(bot,xy[i]);}
            Span<int> crossings=stackalloc int[xy.Length/2];
            for(int y=top;y<=bot;y++)
            {
                int n=0;
                for(int i=0,j=xy.Length-2;i<xy.Length;j=i,i+=2)
                {
                    if((xy[i+1]>y)==(xy[j+1]>y))continue;
                    crossings[n++]=xy[i]+R((y-xy[i+1])*(xy[j]-xy[i])/(double)(xy[j+1]-xy[i+1]));
                }
                crossings[..n].Sort();
                for(int i=0;i<n-1;i+=2)Line(crossings[i],y,crossings[i+1],y,ink);
            }
            PSpringStroke(ink,xy);
            Line(xy[0],xy[1],xy[^2],xy[^1],ink);
        }
        // Irregular clumps of small flowers. The far side of a bough is drawn
        // first in cool shadow, then a few coherent groups catch the light.
        static readonly int[][] PSpringCanopy=[
            [0x683561,0x9b4979,0xc75888,0xe5799e,0xf494ac,0xffabc5],
            [0x914667,0xd95a85,0xf17c9e,0xff9dba,0xffbad1,0xffd4df],
            [0xac4a74,0xef7598,0xff9fb5,0xffbacd,0xffd8df,0xfff4ed],
            [0x28244d,0x362864,0x4d3477,0x634c95,0x846ab2,0xae8dcd]
        ];
        void PSpringCloud(int x,int y,int rx,int ry,int depth,int seed)
        {
            var p=PSpringCanopy[depth];
            // Overlapping facets, with a scalloped rather than circular rim.
            var rng=new Random(11+seed*839);
            int n=rx+ry;
            Span<(int u,int v,int r)> brush=stackalloc (int,int,int)[n];
            for(int j=0;j<n;j++)
            {
                double a=(j+.35)*360/n;
                int r=rng.Next(2,5);
                int u=x+R((rx-r+1)*Cos(a)),v=y+R((ry-r+2)*Sin(a));
                brush[j]=(u,v,r);
                PSpringOval(u,v,r,r-1,p[0]);
            }
            PSpringOval(x,y,rx,ry-1,p[1]);
            foreach(var (u,v,r) in brush)PSpringOval(u,v,r-1,r-2,p[v>=y?1:2]);
            for(int j=0;j<n*2;j++)
            {
                double a=j*137;
                int u=x+R(rng.Next(1,rx-1)*Cos(a));
                int v=y+R(rng.Next(1,ry)*Sin(a));
                int r=rng.Next(1,4),k=v>y+2?1:v>=y?2:3;
                PSpringOval(u,v,r,r-1,p[k]);
            }
            for(int j=0;j<n*2;j++)
            {
                int u=x+rng.Next(2-rx,rx-1), dist=R((ry-1)*Math.Sqrt(1-(u-x)*(u-x)/(double)(rx*rx)));
                int v=y+rng.Next(-dist,dist+1),k=v>=y+1?2:v>=y-2?3:4;
                if((j+u)%3==0)k++;
                int color=p[k];
                Line(u-1,v,u+1,v,color);Dot(u,v-1,color);
                if((j&1)==1){Dot(u-1,v-1,p[Math.Min(5,k+1)]);Dot(u+1,v+1,color);}
            }
        }
        void PSpringBloom(int x,int y,int tint)
        {
            for(int j=0;j<5;j++)
            {
                int a=j*72+16,u=x+R(2*Cos(a)),v=y+R(2*Sin(a));
                Dot(u,v,tint);Dot(u+(j==1?-1:1),v,tint);
                Dot(x+R(Cos(a)),y+R(Sin(a)),tint);
            }
            Dot(x,y,0xd64f79);Dot(x,y-1,0xffcd66);
        }
        void PSpringPetal(int x,int y,double a,int tint)
        {
            int u=R(Cos(a)),v=R(Sin(a));
            Dot(x-u,y-v,tint); Dot(x,y,0xffcadb);Dot(x+u,y+v,White);
            if(Sin(2*a)>.2)Dot(x+v,y-u,tint);
        }
        void PSpringSakura(int beat,double wind)
        {
            // A low mound, loose grass, and lit moss under the roots.
            const int soil=0x563143,bark=0x593043,shadow=0x341f38,wood=0x93484b,light=0xd07960;
            PSpringOval(0,35,42,5,soil);
            var rng=new Random(168);
            for(int j=0;j<41;j++)
            {
                int x=rng.Next(-44,45),y=35+rng.Next(-2,3),w=rng.Next(3,10);
                PSpringOval(x,y,w,2,0x325348);
                PSpringOval(x,y-1,w-1,1,0x598247);
            }
            for(int j=0;j<90;j++)
            {
                int x=rng.Next(-47,46),y=rng.Next(31,38),h=rng.Next(1,5);
                int g=(j%4) switch {0=>0x788e3d,1=>0x99bb4e,2=>0xb6dc5e,_=>0x436d41};
                Line(x,y,x+R(2*Sin(wind+x*7))-1,y-h,g);
                if(j%6==0){Line(x-2,y,x-6,y,g);Dot(x-6,y-2,0xcbe868);}
            }
            // The crown leans left, with an open arch under the low right arm.
            PSpringCloud(-43,-10,15,7,0,1);
            PSpringCloud(-21,-13,17,11,0,2);
            PSpringCloud(5,-18,24,12,0,3);
            PSpringCloud(28,-9,19,9,0,4);
            PSpringCloud(43,0,14,6,0,5);
            PSpringCloud(-26,-3,11,6,0,6);
            // Long angular branches with tapered forks. Ink a dark rim first.
            void Arm(int w,params int[] path)
            {
                for(int pass=0;pass<3;pass++)
                for(int j=2;j<path.Length;j+=2)
                {
                    int s=Math.Max(0,w-(j-2)/2);
                    for(int i=pass;i<=2*s+1-pass;i++)
                    {
                        int dy=i-s;
                        Line(path[j-2],path[j-1]+dy,path[j],path[j+1]+dy,pass==0?shadow:pass==1?bark:wood);
                        if(i==pass)Line(path[j-2],path[j-1]+dy,path[j],path[j+1]+dy,pass==2?light:pass==1?wood:bark);
                    }
                }
            }
            Arm(4,0,13,-7,4,-19,-2,-30,-5,-43,-14,-50,-14);
            Arm(2,-24,-4,-27,-12,-39,-19,-45,-24);
            Arm(2,-35,-8,-44,-7,-56,-10);
            Arm(1,-44,-7,-50,-2,-56,-2);
            Arm(4,2,8,12,-2,10,-14,21,-25,26,-29);
            Arm(2,10,-5,23,-5,35,-18,40,-20);
            Arm(3,6,11,19,4,33,4,41,-2,50,-3);
            Arm(1,22,4,28,0,30,-6);
            Arm(1,33,4,43,8,52,2);
            Arm(3,-3,5,-4,-10,-14,-16,-13,-28);
            Arm(2,-5,-8,1,-17,1,-28);
            Arm(1,-7,-12,-22,-10,-29,-16);
            PSpringShape(shadow,-31,35,-19,30,-14,29,-6,19,-6,14,-10,6,-19,-1,-12,-3,-5,1,-2,-6,2,-4,1,4,7,-1,12,-1,9,8,17,5,15,10,8,13,5,19,0,24,2,29,11,32,22,35,5,35,-1,33,-6,37,-12,36,-11,33,-19,35);
            PSpringShape(bark,-22,33,-13,29,-4,18,-6,11,-11,4,-4,7,-1,-2,0,6,10,0,7,10,14,7,5,14,3,19,-2,24,1,30,10,34,-2,32,-8,36,-11,32);
            PSpringShape(wood,-18,32,-8,25,-3,16,-4,9,-12,2,-5,5,-2,3,0,9,8,3,4,12,-2,18,-6,29,-11,29);
            PSpringStroke(light,-22,32,-14,30,-9,24,-6,23,-3,15,-4,10,-7,7);
            PSpringStroke(wood,-9,35,-5,30,-4,25,-1,22);
            PSpringStroke(light,10,33,1,31,-1,27);
            PSpringStroke(bark,-4,25,-4,21,2,13,0,11,3,8);
            PSpringStroke(shadow,-15,32,-10,31,-7,28);
            PSpringStroke(wood,0,19,2,15,6,12,10,11);
            // Wind-blown white silk wrapped around the bole.
            for(int i=0;i<2;i++)
            {
                for(int u=31;u>=0;u--)
                {
                    int x=4+u,y=15+i*3+R((3+i)*Sin(12*u-wind+105*i)*Math.Min(1,u/10.0))+i*u/6;
                    Line(x,y-1,x,y+1,0x834658);
                    Dot(x,y,0xffd5dd);Dot(x,y-1,Sin(13*u-wind+100*i)>.5?0xffcee6:White);
                    if(i==1 && u>23 && u<28) Dot(x,y-1,Ruby);
                }
            }
            for(int x=-6;x<=6;x++)
            {
                int y=16-x/4;
                Line(x,y,x,y+3,0x913f57);Line(x,y,x,y+2,x>2?0xffc1cd:White);Dot(x,y+2,0xf09bad);
            }
            PSpringShape(0xd96a89,5,15,0,10,1,15,5,15,11,10,12,14,5,16);
            PSpringStroke(White,1,13,2,11,5,15,11,11,10,13,6,15);
            PSpringBloom(5,15,White);
            int sway=R(Sin(wind));
            PSpringCloud(-35,-20,17,9,1,7);
            PSpringCloud(-11,-23,23,11,1,8);
            PSpringCloud(22,-22,18,10,1,9);
            PSpringCloud(42+sway,-11,13,8,1,10);
            PSpringCloud(2,-30,20,10,2,11);
            PSpringCloud(-21,-27,15,8,2,12);
            PSpringCloud(-47+sway,-14,12,7,2,13);
            PSpringCloud(-28,-12,11,6,2,14);
            PSpringCloud(-8,-15,14,7,2,15);
            PSpringCloud(27,-18,14,7,2,16);
            PSpringCloud(48+sway,-3,11,6,2,17);
            PSpringCloud(19,0,8,5,1,18);
            PSpringCloud(-37+sway,0,9,5,1,19);
            PSpringCloud(-53+sway,-4,7,5,1,20);
            foreach(var (x,y) in new (int,int)[]{(-52,-16),(-36,-21),(-23,-10),(-12,-17),(-25,-27),(0,-32),(17,-25),(30,-20),(42,-11),(53,-3),(-34,-1),(22,0),(-3,-12),(47,-1),(10,-33),(-46,-4)})
                PSpringBloom(x,y,White);
            // Pussy-willow sprays hanging from the tips.
            foreach(var (x,y) in new (int,int)[]{(-57,-2),(-41,2),(-36,3),(-27,-8),(22,1),(48,3),(55,0),(33,-16)})
                for(int i=0;i<8;i++)
                {
                    int u=x+R(i*.4*Sin(wind-i*11+x*8));
                    Dot(u,y+i,0xac4968);
                    if(i%3!=1)PSpringPetal(u+(i%2==1?1:-1),y+i,wind+i*89,0xff85a0);
                }
            for(int j=0;j<31;j++)
            {
                int x=rng.Next(-53,53),y=rng.Next(32,41);
                PSpringPetal(x,y,j*131,0xff80a1);
                if(j%6==0)PSpringBloom(x,31,0xffc4cd);
            }
            for(int j=0;j<(f<16?13:44);j++)
            {
                double t=(beat+j*1.691)%16;
                int x=(j*53+14)%106-53+R(6*Sin(wind+j*69)+5*t/16);
                int y=-19+R(57*t/16);
                if(j>=13)
                {
                    x=R(62*Cos(wind+j*61));y=R(23*Sin(wind+j*61)+10*Sin(j*123))+5;
                    if(j%7==0)PSpringBloom(x,y,0xffbfdf);
                }
                PSpringPetal(x,y,wind*2+j*79,0xf7749b);
            }
        }

        void PSpringWisp(int x,int y,double a)
        {
            int u=R(3*Sin(a)),v=R(2*Cos(a));
            PSpringShape(0x5d60bf,x-4,y,x-2,y-6,x+u,y-10,x+2,y-5,x+4,y,x,y+4);
            PSpringOval(x,y,3,3,0x569bec);
            PSpringStroke(Cyan,x-2,y,x-1,y-4,x+u,y-8,x+v,y-10);
            PSpringOval(x,y,2,2,Mint);
            Line(x,y+1,x+1,y-2,White);Dot(x-1,y,Ice);
            Dot(x-3+u,y-7+v,Ice);
        }
        void PSpringButterfly(int x,int y,double a)
        {
            int w=2+R(2*Sin(a));
            foreach(int s in new[]{-1,1})
            {
                PSpringShape(0x733674,x,y,x+s*(w+1),y-4,x+s*w,y,x+s*2,y+2,x,y+1);
                Line(x+s,y-1,x+s*w,y-3,0xffb2ee);
                Dot(x+s*w,y-2,White);Dot(x+s*2,y+1,0xef729e);
            }
            Line(x,y-1,x,y+2,0x41214d);
        }
        void PSpringHakugyoku(int beat,double wind)
        {
            const int ink=0x241739,black=0x231e46,slate=0x474375,tile=0x7273a4,rim=0xa6cbe1,
                bronze=0xce935a,redwood=0xb64960,mulberry=0x63244c,glow=0xffd092;
            // Thin crescent above the right ridge.
            for(int y=-12;y<=12;y++)for(int x=-12;x<=12;x++)
            {
                int r=x*x+y*y;
                if(r<=144 && (x+5)*(x+5)+(y+4)*(y+4)>120)
                    Dot(x+43,y-30,r>126?0xffbc88:x+y>7?Cream:White);
            }
            for(int j=0;j<11;j++)
                Star(28+(j*19)%33,-39+(j*7)%23,R(1+Sin(wind+j*77)),j%2==0?Ice:Gold);
            // Violet garden, two ranks of shrubs and the low pavilion fence.
            PSpringOval(0,34,52,6,black);
            for(int s=-1;s<=1;s+=2)
            {
                PSpringOval(s*39,33,20,5,slate);
                PSpringCloud(47*s,18,13,10,3,80+s);
                PSpringCloud(40*s,9,12,11,3,73+s);
                PSpringCloud(55*s,25,8,6,3,90+s);
                for(int dx=22;dx<=55;dx+=6)
                {
                    int x=dx*s;
                    PSpringBox(x-1,14,3,14,black);
                    Line(x-1,14,x+1,14,bronze);
                    Dot(x,13,Cream);
                }
                for(int h=18;h<=24;h+=6)
                {
                    Line(25*s,h,56*s,h,mulberry);
                    Line(25*s,h-1,56*s,h-1,redwood);
                    Line(25*s,h-2,56*s,h-2,0xf28285);
                }
            }
            // A second stairway vanishes into glowing mist behind the gate.
            PSpringBox(-35,-15,71,31,ink);
            for(int v=-4;v<16;v++)
            {
                int c=v<-1?0x6540a0:v<3?0x755aa8:v<5?0xaf78b9:v<9?0xebacd1:0xf9dccb;
                Line(-17,v,17,v,c);
                if(v>5 && v%2==1)Line(3-v,v,v-3,v,0x9b81ae);
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<2;j++)
                {
                    int x=(18+16*j)*s;
                    PSpringBox(x-3,-9,7,26,ink);PSpringBox(x-2,-8,5,23,mulberry);
                    PSpringBox(x-2,-7,2,21,redwood);Line(x-2,-8,x-2,13,0xe07977);
                    for(int k=-1;k<=1;k+=2)
                    {
                        int y=k==1?12:-2;
                        PSpringBox(x-4,y,9,3,black);
                        Line(x-3,y,x+3,y,bronze);Dot(x-2,y,Cream);
                        Line(x-4,y+2,x+4,y+2,slate);
                    }
                    PSpringBox(x-5,15,11,3,slate);Line(x-4,15,x+4,15,rim);
                }
                int a=26*s;
                // Back-lit lattice and pale half curtains.
                PSpringBox(a-4,-3,9,15,0xec878b);PSpringBox(a-3,1,7,8,glow);
                for(int u=-4;u<=4;u+=4)Line(a+u,-3,a+u,12,mulberry);
                for(int y=-2;y<=12;y+=4)Line(a-4,y,a+4,y,mulberry);
                PSpringShape(0xffb5d4,s*16,-5,s*3,-5,s*8,0,s*15,4);
                PSpringStroke(White,s*5,-4,s*11,1,s*15,3);
                PSpringStroke(0xc15184,s*8,-4,s*13,-1,s*16,0);
                Line(14*s,4,15*s,8,Gold);
            }
            // Swept, overlapping tiled roofs. Each ridge has its own lit lip,
            // underside, rafters and curved corner ornament.
            void Roof(int span,int y,int rise)
            {
                int H(int dx)=>y-R(8*Math.Pow(Math.Abs(dx)/(double)span,4));
                for(int i=-span;i<=span;i++)
                {
                    int h=H(i),d=Math.Abs(i);
                    int top=y-rise+R(6.0*Math.Max(0,d-span*.4)/(span*.6));
                    if(d<span-4)
                    {
                        Line(i,h,i,h+5,ink);
                        Dot(i,h+3,d%4<2?redwood:mulberry);
                        if(d<span-8)Dot(i,h+4,d%4<2?bronze:mulberry);
                    }
                    if(top<h)
                    {
                        Line(i,top,i,h,slate);Line(i,top,i,h-5,black);
                        for(int k=h-7;k>top;k-=3)Dot(i,k,0x39315f);
                    }
                }
                for(int i=-span+3;i<span;i+=4)
                {
                    int h=H(i),d=Math.Abs(i),v=y-rise+R(6.0*Math.Max(0,d-span*.4)/(span*.6));
                    if(h>v){Line(i,v+(h-v)/2,i,h-1,black);Line(i-1,h-2,i*3/4,v,tile);}
                }
                for(int i=-span;i<=span;i++)
                {
                    int h=H(i);
                    Line(i,h-2,i,h+1,black); Dot(i,h-2,tile); Dot(i,h-1,rim);
                    if(Math.Abs(i)%4==0){Dot(i,h,Cream);Dot(i,h+1,bronze);}
                }
                for(int s=-1;s<=1;s+=2)
                {
                    int x=s*span,z=H(x);
                    PSpringStroke(ink,x-s*7,z+2,x,z-2,x-s,z-5,x-4*s,z-5);
                    PSpringStroke(0xf1b669,x-5*s,z+1,x-s,z-2,x-2*s,z-4,x-3*s,z-3);
                }
            }
            PSpringBox(-28,-25,57,8,mulberry);
            for(int x=-24;x<=24;x+=6)
            {
                Line(x,-24,x,-18,ink);Line(x+1,-24,x+1,-18,redwood);
                PSpringBox(x+2,-23,3,4,0xffaa83);
            }
            Roof(37,-24,11);
            PSpringShape(black,-24,-39,-20,-35,20,-35,24,-39,22,-34,20,-32,-20,-32,-22,-34);
            PSpringStroke(rim,-24,-39,-20,-36,20,-36,24,-39);
            Line(-19,-34,19,-34,bronze);
            for(int s=-1;s<=1;s+=2)
            {
                int x=19*s;
                PSpringStroke(ink,x-3*s,-34,x,-41,x+3*s,-39,x+2*s,-36);
                PSpringStroke(Gold,x-2*s,-35,x,-40,x+2*s,-39,x+1*s,-38);
            }
            Roof(46,-9,12);
            // Ornate triangular gable and the ghost crest above the lintel.
            PSpringShape(ink,-24,-9,-13,-16,0,-26,13,-16,24,-9);
            PSpringShape(mulberry,-17,-10,0,-23,17,-10);
            for(int s=-1;s<=1;s+=2)
            {
                PSpringStroke(bronze,0,-24,s*12,-15,s*20,-10,s*23,-10);
                PSpringStroke(rim,0,-27,s*15,-15,s*24,-11,s*28,-12);
                PSpringStroke(tile,0,-26,s*15,-14,s*24,-10);
                PSpringStroke(redwood,s*4,-12,s*10,-12,s*6,-15);
                Dot(s*11,-12,Cream);
            }
            PSpringOval(0,-14,5,5,bronze);PSpringOval(0,-14,4,4,black);
            PSpringOval(-1,-14,2,2,Pink);PSpringStroke(Pink,0,-13,2,-15,1,-17);
            Dot(-1,-14,black);Dot(-2,-15,White);
            PSpringBox(-20,-8,41,4,mulberry);Line(-20,-8,20,-8,bronze);Line(-18,-5,18,-5,redwood);
            // Foreshortened stone steps. The handrails project down the sides.
            for(int j=0;j<9;j++)
            {
                int w=15+2*j,y=15+3*j;
                PSpringBox(-w,y,w*2+1,4,0x322959);
                Line(-w,y,w,y,j%3==0?0xe2d5eb:0xb2c2df);Line(-w+1,y+1,w-1,y+1,tile);
                Line(-w+1,y+2,w-1,y+2,slate);
                for(int x=-(j%2)*9;x<w;x+=18){Dot(x,y,slate);Dot(x,y+1,black);Dot(-x,y+1,slate);}
            }
            for(int s=-1;s<=1;s+=2)
            {
                PSpringShape(black,s*16,16,s*20,15,s*36,38,s*36,41,s*30,41,s*30,38);
                Line(18*s,16,33*s,38,tile);Line(17*s,16,32*s,38,rim);
                for(int i=0;i<3;i++)
                {
                    int u=(20+7*i)*s,v=9+11*i;
                    PSpringBox(u-2,v,5,10,black);
                    Line(u-1,v,u-1,v+8,redwood);Line(u,v,u,v+8,mulberry);
                    PSpringOval(u,v-1,2,2,bronze);Dot(u-1,v-2,Cream);
                }
                Line(20*s,11,34*s,33,redwood);Line(20*s,10,34*s,32,0xff9696);
                PSpringCloud(s*48,32,11,5,3,66+s);
                // Stone tōrō lanterns, lit in blue rather than candle gold.
                int x=s*45,y=31;
                PSpringBox(x-5,y-2,11,3,black); Line(x-4,y-2,x+4,y-2,rim);
                PSpringBox(x-2,y-10,5,8,black);PSpringBox(x-1,y-9,2,7,tile);
                PSpringBox(x-5,y-11,11,3,black);Line(x-5,y-10,x+5,y-10,rim);
                PSpringBox(x-4,y-18,9,7,black);PSpringBox(x-3,y-17,7,6,0x628ad1);
                PSpringBox(x-2,y-16,5,5,Sin(wind*s)>0?Ice:Cyan);
                Line(x-1,y-17,x-1,y-11,slate);Line(x-3,y-14,x+3,y-14,slate);
                PSpringShape(black,x-8,y-17,x,y-24,x+8,y-17);
                PSpringStroke(tile,x-8,y-18,x,y-24,x+8,y-18);
                PSpringStroke(rim,x-6,y-19,x,y-24,x+5,y-20);
                PSpringOval(x,y-24,2,2,slate);Dot(x-1,y-25,rim);
                PSpringWisp(x+s*R(3*Sin(wind)),y-28+R(3*Cos(s*wind+25)),wind*2);
                for(int j=0;j<8;j++)
                {
                    int u=s*(12+(j*17)%38),v=24+(j*13)%16;
                    PSpringPetal(u,v,137*j,0xe787b3);
                }
            }
            for(int j=0;j<(f<16?2:7);j++)
            {
                double a=wind+j*151;
                PSpringButterfly(R(55*Cos(a)),R(16*Sin(a*2))+8+(j%2)*5,a*4);
            }
            if(f>=16)
            {
                for(int j=0;j<7;j++)
                {
                    double a=wind+j*360.0/7;
                    PSpringWisp(R(51*Cos(a)),R(23*Sin(a))+9,wind*2+j*61);
                }
                for(int j=0;j<12;j++)
                {
                    int u=(j*43+beat*7)%112-56;
                    PSpringPetal(u,R(11*Cos(wind+j*103))+14,wind*2+j*23,0xfd97c8);
                }
            }
        }

        void PSpringRibbon(int x,int y,int side,double wind)
        {
            const int wine=0x571131,red=0xd41f48,shade=0x941540,high=0xff5160,lite=0xffb597;
            // Narrow forked tails caught in opposing currents.
            for(int j=0;j<2;j++)
            {
                for(int i=0;i<=22;i++)
                {
                    int k=R(i*.25*Sin(wind-i*14+j*87));
                    int u=x+side*(j==0?i/4:-i/2)+k,v=y+i+(j==0?1:4);
                    for(int w=-3;w<=3;w++)
                    {
                        if(i>=20 && Math.Abs(w)<i-19)continue;
                        Dot(u+w,v,w is -3 or 3?wine:w==-2?lite:w==2?shade:Cos(i*23+wind)>0?red:high);
                    }
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                int n=R(1.7*Sin(wind+60*s));
                int u=x+s*11,v=y-8+n;
                PSpringShape(wine,x,y,x+10*s,v-3,u+2*s,v-2,u+3*s,y+2,u,y+5,x,y+2);
                PSpringShape(red,x,y-1,u,v-2,u+2*s,y,u,y+4,x+4*s,y+2);
                PSpringShape(shade,x+3*s,y+1,u+s,y-2,u,y+3);
                PSpringStroke(high,x+s,y-2,u-s,v-1,u+s,v+1,u+s,y-3);
                PSpringStroke(lite,x+5*s,y-4,u-s,v,u+s,v+2);
                Line(x+4*s,y,u-2*s,y-3,high);
                Line(x+3*s,y+1,u-s,y+3,red);
            }
            PSpringOval(x,y,4,4,wine);PSpringOval(x,y,3,3,red);
            PSpringOval(x-1,y-1,2,2,high);Dot(x-2,y-1,lite);
            Gem(x,y,2,Gold);
        }
        void PSpringEye(int x,int y,int w,int h,double wind,int blink)
        {
            int r=blink==0?0:blink is 1 or 15?h/2:h;
            int look=R(w*.24*Sin(wind)),lift=R(.16*r*Cos(wind));
            for(int i=-w;i<=w;i++)
            {
                int hh=R(r*(1-i*i/(double)(w*w))),v=y-R(.14*i);
                Line(x+i,v-hh-1,x+i,v+hh+1,0x712d84);
                Dot(x+i,v-hh-1,0xf272ba);
                if(r==0)continue;
                for(int j=-hh;j<=hh;j++)
                {
                    int dx=i-look,dy=j-lift,dist=dx*dx+dy*dy;
                    int c=j<-hh+2?0xd9a8db:0xfff0df;
                    if(dist<h*h)c=dist>(h-1)*(h-1)?0x501530:dy<0?0x9c174b:0xf84153;
                    if(dist<(h-2)*(h-2)&&dy>h/3)c=0xff8d38;
                    if(Math.Abs(dx)*3+Math.Abs(dy)<h)c=0x250d39;
                    Dot(x+i,v+j,c);
                }
            }
            if(r>0)
            {
                Dot(x+look-1,y-1,White);
                if(w>10)
                {
                    PSpringOval(x+look-2,y-2,1,1,White);Dot(x+look+3,y+2,Cream);
                    for(int j=-2;j<=2;j++)
                    {
                        int u=x+6*j,v=y-R(j*.8)-R(r*(1-36*j*j/(double)(w*w)))-1;
                        Line(u,v,u+j,v-3,0xf272ba);
                    }
                }
            }
        }
        void PSpringPaw(int x,int y,int s,int h)
        {
            const int cocoa=0x4b2046,ginger=0xda6546,milk=0xffeed4;
            for(int j=h;j>=0;j--)
            {
                int u=x+R(5*Sin(j*8))*s;
                Line(u-5,y+j,u+5,y+j,cocoa);
                Line(u-4,y+j,u+4,y+j,j%7<3?ginger:0xffa451);
            }
            PSpringOval(x,y,8,7,cocoa);PSpringOval(x,y,7,6,milk);
            for(int j=-1;j<=1;j++)
            {
                int u=x+j*5,v=y-7+Math.Abs(j)*2;
                PSpringOval(u,v,3,3,cocoa);PSpringOval(u,v+1,2,3,milk);PSpringOval(u,v,1,1,Rose);
            }
            PSpringOval(x,y+1,4,3,0xec7892);PSpringOval(x,y,3,2,0xffa2ae);
            Dot(x-1,y-1,White);
        }
        void PSpringVeil(int beat,double wind)
        {
            const int voidInk=0x140f31,aura=0x452079,edge=0xb238a0;
            // A reflection in a disappearing checkerboard.
            for(int y=28;y<=39;y++)
            {
                int r=R(45*Math.Sqrt(1-(y-33.5)*(y-33.5)/36));
                for(int x=-r;x<=r;x++)
                {
                    int d=Math.Abs(x);
                    if(d>r-4&&(x+3*y)%4<1)continue;
                    Dot(x,y,((x+56)/(5+(y-28)/3)+(y-28)/3)%2==0?0x6d479a:0x342453);
                }
            }
            for(int j=0;j<3;j++)
            {
                int r=15+(j*12+beat*2)%36;
                Arc(0,34,r,r/6,0,360,j==2?0xda99ff:0x9c56d1);
            }
            // Twisting almond aperture with a trailing violet double contour.
            int Mid(int x)=>-4-R(x*.23)+R(2*Sin(x*4+wind));
            int Span(int x)=>R((26+Sin(wind))*(1-x*x/2916.0));
            for(int x=-54;x<=54;x++)
            {
                int y=Mid(x),r=Span(x);
                Line(x,y-r-2,x,y+r+2,aura);
                Line(x,y-r,x,y+r,voidInk);
                for(int s=-1;s<=1;s+=2)
                {
                    for(int j=1;j<7&&j<r;j++)
                        Dot(x,y+s*(r-j),j<3?0x5c237e:0x2b195d);
                    Dot(x,y+s*r,edge);Dot(x,y+s*(r+1),s==1?0xf792d6:0xcf79ff);
                    int z=r+5+R(2*Sin(8*x+wind+s*60));
                    if(Math.Abs(x)<48 && Sin(wind+x*4+s*60)>.1)
                        Dot(x,y+s*z,0xd494fa);
                    if(Math.Abs(x)<34)Dot(x,y+s*(r+4),0x762aa4);
                }
            }
            for(int j=0;j<46;j++)
            {
                int x=(j*37)%76-38,y=Mid(x)+R(.75*Span(x)*Cos(77*j));
                Star(x,y,R(1+Sin(j*87+2*wind)),j%3==0?Pink:Purple);
            }
            foreach(var (x,v,w,j) in new (int,int,int,int)[]{
                (-33,-3,8,0),(31,-3,9,4),(-15,-14,7,5),(12,-15,8,11),
                (22,10,6,8),(-20,11,7,1),(1,16,5,9)})
                PSpringEye(x,Mid(x)+v,w,4,wind+61*j,(beat+3*j)%16);
            PSpringEye(0,-4,16,10,wind,(beat+5)%16);
            // Small fragments of an impossible night on the far side.
            for(int j=0;j<7;j++)
            {
                int x=-45+14*j,y=-26-R(12*Sin(20+j*22))+R(2*Sin(wind+j*73));
                if(j%2==1)Star(x,y,2,Cream);
                else
                {
                    PSpringShape(aura,x-4,y,x,y-5,x+4,y,x,y+5);
                    PSpringStroke(Gold,x-3,y,x,y-4,x+3,y,x,y+4,x-3,y);
                    Gem(x,y,2,Lilac);
                }
            }
            PSpringRibbon(-49,6+R(Sin(wind)), -1,wind);
            PSpringRibbon(49,-14+R(Sin(wind+80)),1,wind+120);
            if(f>=16)
            {
                int h=8+R(6*Cos(wind));
                PSpringPaw(26+R(4*Sin(wind)),-3-h,1,h);
                PSpringPaw(-24+R(4*Sin(wind+90)),h-8,-1,16-h);
                for(int j=0;j<8;j++)
                {
                    double a=j*45+wind;
                    int x=R(39*Cos(a)),y=R(24*Sin(a))-R(x*.23)-3;
                    Star(x,y,2,Gold);
                }
            }
        }
    }
}
