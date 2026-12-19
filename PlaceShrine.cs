// Painted back to front in separate depth planes. All positions use the
// native two-pixel grid. Beat 16 restarts the weather under the visitor cues.
static partial class StageArt
{
    sealed partial class Ink
    {
        const int PShrineInk=0x281f39, PShrineStone=0x585574, PShrineEdge=0x9e9eba,
            PShrineTimber=0x643648, PShrineRed=0xee3e43, PShrineShade=0x9a2440;

        public void PlaceShrine(int id)
        {
            int beat=f%16;
            PShrineGround(id==1);
            if(id==0) PShrineHall(beat);
            else if(id==1) PShrineShop(beat);
            else throw new ArgumentOutOfRangeException(nameof(id));
        }

        void PShrineBox(int x,int y,int w,int h,int fill,int border=-1)
        {
            for(int j=0;j<h;j++)
            {
                int edge=border<0 ? fill : border;
                if(j==0 || j==h-1) Line(x,y+j,x+w-1,y+j,edge);
                else
                {
                    Line(x,y+j,x+w-1,y+j,fill);
                    Dot(x,y+j,edge); Dot(x+w-1,y+j,edge);
                }
            }
        }
        void PShrineOval(int x,int y,int w,int h,int color)
        {
            for(int j=-h;j<=h;j++)
            {
                int r=R(w*Math.Sqrt(Math.Max(0,1-j*j/((h+.24)*(h+.24)))));
                Line(x-r,y+j,x+r,y+j,color);
            }
        }
        void PShrineBand(int x,int y,int w,params int[] colors)
        {
            foreach(int c in colors){ Line(x,y,x+w-1,y,c); y++; }
        }
        void PShrineGround(bool forest)
        {
            int soil=forest?0x59415e:0x844a4d;
            for(int i=-63;i<=63;i++)
            {
                int d=R(8*Math.Sqrt(1-i*i/4000.0)),v=33+d+(173-i*i%7)%3;
                Line(i,33-d,i,v,PShrineInk);
                Line(i,34-d,i,v-1,soil);
                Line(i,34-d,i,v-3,forest?0x396159:0x547856);
                if(i%4!=0) Dot(i,v-2,forest?0x34644e:0x9a6955);
                if(i%7<0) Dot(i,v-4,0xa3cb62);
            }
            for(int i=-6;i<=6;i++)
            {
                int x=i*9,y=37-i*i/6;
                PShrineOval(x,y,8,2,0x30404c);
                PShrineOval(x-1,y-1,7,2,forest?0x42754e:0x72914d);
                Dot(x-3,y-2,0xc5dc7c);
            }
            for(int i=0;i<4;i++)
            {
                int x=(forest?-5:-16)+(i%2)*2,y=31+3*i;
                PShrineOval(x,y,10+i,2,PShrineStone);
                PShrineOval(x,y-1,10+i,1,i%2==0?0xcaa99d:0xe9cda5);
                Line(x-5+i*3,y-1,x-4+i*3,y,0xa27a79);
            }
        }
        void PShrinePlant(int x,int y,bool rose)
        {
            for(int i=-2;i<=2;i++)
            {
                int u=x+i*2,v=y-3-(i*i+2*i+6)%4;
                Line(x,y,u,v,0x264352); Line(x,y-1,u,v-1,i<0?0x9ccf4e:0x4b9a57);
            }
            for(int i=-1;i<=1;i+=2)
            {
                int u=x+i*3,v=y-3+i;
                Line(u-1,v,u+1,v,rose?Rose:Gold); Line(u,v-1,u,v+1,rose?Pink:Cream);
                Dot(u,v,White);
            }
        }
        void PShrineSakura(int x,int y,int side)
        {
            // Dark cherry wood and little staggered banks of blossom.
            for(int j=0;j<=27;j++)
            {
                int u=x+side*(R(3*Sin(11*j))+j/4);
                Line(u-2,y-j,u+2,y-j,PShrineInk);
                Line(u-1,y-j,u+1,y-j,PShrineTimber); Dot(u-1,y-j,0x9e5457);
            }
            for(int j=y-1;j<=31;j++)
            {
                int u=x+side*R(3*Sin((j-y)*11));
                Line(u-3,j,u+3,j,PShrineInk);
                Line(u-2,j,u+2,j,PShrineTimber);
                Dot(u-2,j,0x9e5457);
            }
            for(int i=0;i<7;i++)
            {
                int a=185+i*25;
                int u=x+side*(3+R(10*Cos(a))),v=y-25+R(11*Sin(a));
                Line(x+side*5,y-19,u,v,PShrineInk);
                Line(x+side*5,y-18,u+1,v,PShrineTimber);
                for(int j=0;j<4;j++)
                {
                    int p=u+R(3*Cos(j*90)),q=v+R(3*Sin(j*90));
                    PShrineOval(p,q,5,4,0x832f63);
                    PShrineOval(p,q-1,5,3,0xdd4878);
                    PShrineOval(p-1,q-2,4,2,(i+j)%2==0?0xff8598:0xffadbf);
                    Dot(p-2,q-3,0xffdde0); Dot(p+2,q-2,0xffcbd2);
                }
            }
        }

        void PShrinePillar(int x,int y,int h,int w)
        {
            PShrineBox(x-w,y,2*w+1,h,PShrineShade,PShrineInk);
            PShrineBox(x-w+1,y+2,2*w-2,h-3,PShrineRed);
            Line(x-w+1,y+3,x-w+1,y+h-4,0xff8960);
            PShrineBand(x-w-1,y+h-4,2*w+3,PShrineInk,Gold,PShrineTimber,PShrineInk);
        }
        void PShrineShide(int x,int y,int t)
        {
            int gust=R(1.5*Sin(t*22.5));
            for(int i=0;i<4;i++)
            {
                int u=x+(i%2)*2+R(gust*i*.68),v=y+i*2;
                Line(u,v,u+2,v,Cream); Line(u-1,v+1,u+1,v+1,White);
                Dot(u+2,v+1,0xabbbdb);
            }
        }
        void PShrineRope(int x,int y,int radius,int depth,int t)
        {
            for(int i=-radius;i<=radius;i++)
            {
                int v=y+depth-R((double)i*i*depth/(radius*radius));
                Line(x+i,v,x+i,v+3,PShrineTimber);
                Dot(x+i,v+1,(i+55)%4==1?0xb16b34:Gold);
                Dot(x+i,v+2,(i+55)%4==0?Gold:0xc17335);
                if((i+1)%4==0) Dot(x+i,v,Cream);
            }
            foreach(int i in new[]{-3,-1,1,3})
            {
                int u=i*radius/4;
                PShrineShide(x+u-1,y+depth-R((double)u*u*depth/(radius*radius))+3,t+i);
            }
        }
        void PShrineGate(int t)
        {
            const int x=32;
            for(int s=-1;s<=1;s+=2)
            {
                int p=x+19*s;
                PShrinePillar(p,-27,59,4);
                PShrineBox(p-5,25,11,9,0x38314e,PShrineInk);
                Line(p-4,26,p+4,26,Gold); Line(p-3,27,p-3,32,PShrineStone);
                PShrineBand(p-7,33,15,PShrineInk,PShrineEdge,PShrineStone,PShrineInk);
                PShrineBand(p-6,-27,13,PShrineInk,0x762943,PShrineShade,0x752a35);
            }
            PShrineBox(x-28,-21,57,6,PShrineShade,PShrineInk);
            PShrineBand(x-27,-20,55,0xff9460,PShrineRed,PShrineRed);
            for(int i=-32;i<=32;i++)
            {
                int u=x+i,d=Math.Abs(i),v=-32-R(Math.Pow(d/32.0,4)*6);
                Line(u,v,u,v+4,PShrineInk);
                Dot(u,v+1,0x615578); Dot(u,v+2,0x393350);
                if(d<31)
                {
                    Line(u,v+4,u,v+7,PShrineShade);
                    Dot(u,v+4,0xff8659); Dot(u,v+5,PShrineRed); Dot(u,v+7,0x67203c);
                }
                if(d==29 || d==27) Dot(u,v+2,Gold);
            }
            PShrineBox(x-5,-27,11,13,Gold,PShrineInk);
            PShrineBox(x-3,-25,7,9,0x3b2a48);
            PShrineOval(x,-21,2,3,Gold); Dot(x,-22,PShrineInk); Dot(x,-20,White);
            PShrineRope(x,-15,16,5,t);
        }

        void PShrineLantern(int x,int y,int t)
        {
            PShrineBand(x-6,y-3,13,PShrineInk,PShrineEdge,PShrineStone,PShrineInk);
            PShrineBox(x-3,y-12,7,10,PShrineStone,PShrineInk);
            PShrineBox(x-2,y-10,2,8,0xb5afbf);
            PShrineBand(x-5,y-12,11,PShrineInk,PShrineEdge,0x726981);
            PShrineBox(x-4,y-20,9,9,Amber,PShrineInk);
            PShrineBox(x-2,y-19,5,7,Gold); PShrineBox(x-1,y-18,3,5,t%5<2?White:Cream);
            Line(x-3,y-15,x+3,y-15,0xcc733b);
            for(int i=-7;i<=7;i++)
            {
                int u=x+i,v=y-26+Math.Min(5,Math.Abs(i));
                Line(u,v,u,y-20,PShrineInk); Dot(u,v,0xb6bfca);
                if(v<y-21) Dot(u,v+1,PShrineStone);
            }
            Line(x-6,y-21,x+6,y-21,0x7b7793);
            PShrineOval(x,y-27,2,2,PShrineInk); Dot(x-1,y-28,White);
        }
        void PShrineTemple(int x,int t)
        {
            // Raised verandah, warm shoji, lattices and struts under the eaves.
            PShrineBox(x-32,20,65,9,PShrineTimber,PShrineInk);
            for(int i=-3;i<=3;i++) PShrineBox(x+i*9-2,24,5,7,PShrineStone,PShrineInk);
            PShrineBox(x-29,-13,59,34,0x511d38,PShrineInk);
            for(int i=-2;i<=2;i++)
            {
                int u=x+i*11;
                PShrineBox(u-5,-5,11,25,0x6a3340,PShrineInk);
                PShrineBox(u-4,-4,9,17,i==0?0xb54e3f:0xf59751);
                if(i!=0)
                {
                    PShrineBox(u-3,-2,7,12,t%8==2?0xffed9e:0xffda88);
                    for(int j=-1;j<=3;j++) Line(u-4,j*4,u+4,j*4,0x99473c);
                    Line(u,-4,u,12,0xa3433b);
                }
                Line(u-4,15,u+3,15,0xb3553f);
            }
            foreach(int s in new[]{-1,1})
            {
                PShrinePillar(x+27*s,-11,32,2); PShrinePillar(x+15*s,-11,32,2);
                PShrineBox(x+21*s-8,13,17,7,PShrineShade,PShrineInk);
                for(int i=0;i<4;i++) PShrineBox(x+(15+4*i)*s,14,2,5,0x41213a);
                PShrineBand(x+21*s-10,12,21,0xffaf69,PShrineRed,PShrineShade);
            }
            PShrineBand(x-32,20,65,PShrineInk,0xcb6242,0x82333b,PShrineInk);
            PShrineBand(x-30,-11,61,0xff7b46,PShrineRed,PShrineShade,0x552033);
            for(int j=-4;j<=4;j++) PShrineBand(x+j*7-2,-13,5,Gold,0xa64038,PShrineTimber);
            // Tiled bellcast roof. Ridges fan out towards the curled corners.
            for(int i=-38;i<=38;i++)
            {
                int d=Math.Abs(i), top=-34+R(18*(1-Math.Pow(1-d/38.0,2)));
                int bottom=-11-R(6*Math.Pow(d/38.0,4));
                for(int j=top;j<=bottom;j++)
                {
                    int a=(bottom-j), tile=(d*23/(41-a))%3;
                    int c=tile==0?0x453b63:tile==1?0x66678c:0x8088aa;
                    if(i>0)c=tile==2?0x5b5b7e:0x443955;
                    Dot(x+i,j,a%5==4?0x38334d:a%5==0?0x858ca7:c);
                }
                Dot(x+i,top,PShrineInk);
                Dot(x+i,bottom,PShrineInk);
                Dot(x+i,bottom+1,d%3==0?0xb4acc5:0x656286);
                Dot(x+i,bottom+2,PShrineInk);
                if(d<36) Dot(x+i,bottom+3,0xc45a42);
            }
            // The front gable sits in relief over the broad eaves.
            for(int i=-22;i<=22;i++)
            {
                int u=x+i,v=-33+R(Math.Abs(i)*.84);
                Line(u,v,u,-13,PShrineShade);
                if(i%4==0) Line(u,v,u,-14,0x67223a);
                Dot(u,v,PShrineInk); Dot(u,v+1,PShrineEdge); Dot(u,v+2,0x53466b);
                Dot(u,v+3,PShrineInk); Dot(u,v+4,Gold); Dot(u,v+5,0xff5741);
            }
            PShrineBand(x-13,-37,27,PShrineInk,PShrineEdge,0x666485,PShrineInk);
            for(int s=-1;s<=1;s+=2)
            {
                int u=x+s*12;
                PShrineOval(u,-36,2,3,PShrineInk); Dot(u,-37,Gold);
                Line(x-s*5,-29,x+s*7,-41,PShrineInk); Line(x-s*5,-28,x+s*7,-40,0xe48b45);
                Dot(x+s*7,-40,Gold);
            }
            PShrineBox(x-4,-24,9,12,Gold,PShrineInk);
            PShrineBox(x-3,-23,7,10,0x392540);
            for(int j=0;j<2;j++)
            {
                Line(x-1,-21+4*j,x+1,-21+4*j,Gold); Line(x,-22+4*j,x,-19+4*j,Cream);
            }
            PShrineRope(x,-8,24,3,t+3);
            int bell=x+R((f>=16?3:1)*Sin(t*45));
            PShrineOval(x,-3,3,3,PShrineInk); PShrineOval(x,-3,2,2,Gold);
            for(int i=0;i<16;i++)
            {
                int u=x+R((bell-x)*i/16.0);
                Line(u-1,i,u+1,i,i%4<2?Red:White);
                Dot(u-1,i,i%4<2?PShrineShade:Pink);
            }
            PShrineBox(bell-2,14,5,5,Gold,PShrineTimber);
            for(int i=0;i<3;i++) PShrineBand(x-13-i*2,24+i*3,27+4*i,0xe4c7a1,0x897688,PShrineInk);
            // Offering chest and grating.
            PShrineBox(x-11,19,23,13,0xaa5536,PShrineInk);
            PShrineBox(x-12,18,25,5,0x451f34,PShrineInk);
            for(int i=-10;i<=10;i+=4) Line(x+i,19,x+i-1,21,0xfca74a);
            PShrineBand(x-12,22,25,Gold,0x713344);
            PShrineBand(x-11,29,23,0xe78e41,PShrineTimber,PShrineInk);
            for(int i=-1;i<=1;i+=2) PShrineBox(x+i*9-1,24,2,5,0x522b36);
            PShrineOval(x,26,3,2,Gold); PShrineBox(x-1,25,3,3,PShrineTimber);
        }

        void PShrineHall(int t)
        {
            PShrineSakura(-46,15,-1); PShrineSakura(43,13,1);
            for(int i=0;i<4;i++)
            {
                int x=37-i*2,y=27+3*i;
                PShrineOval(x,y,4+i*2,2,PShrineStone);
                PShrineOval(x,y-1,3+i*2,1,0xc9b0a6);
                Dot(x-2,y-1,0xffdeb4);
            }
            PShrineTemple(-16,t); PShrineGate(t);
            PShrineLantern(-57,35,t); PShrineLantern(59,37,t+4);
            foreach(int x in new[]{-61,-49,-32,4,23,41,54}) PShrinePlant(x,39-x*x/820,true);
            for(int i=0;i<8;i++)
            {
                int a=(t+i*7)%16;
                int u=-58+(i*17)%108+a/2+R(3*Sin(22.5*a+i*45)),v=-36+a*5;
                Dot(u,v,0xc24a74); Dot(u+1,v,Pink);
                if(a%4<3) Dot(u+1,v-1,0xffe2e2);
            }
            if(f<16) return;
            // Coins tumble into the grating while paired ofuda stream through the gate.
            for(int i=0;i<4;i++)
            {
                int a=(t+i*4)%16;
                double p=a/15.0;
                int x=-16+R((i%2==0?-19:19)*(1-p)),y=18-R(28*Sin(180*p));
                int w=a%4==0?1:3;
                PShrineOval(x,y,w,3,0x8f3f30); PShrineOval(x,y,w-1,2,Gold);
                Dot(x,y,PShrineTimber); Dot(x,y-2,White);
                if(a>12) Star(x+(i%2==0?4:-4),16,15-a,Cream);
            }
            for(int i=0;i<3;i++)
            {
                double a=t*22.5+i*120;
                int x=32+R(12*Cos(a)),y=12+R(8*Sin(a)),s=R(1.4*Cos(a));
                for(int j=-5;j<=5;j++)
                {
                    int u=x+R(s*j*.45);
                    Line(u-2,y+j,u+2,y+j,Math.Abs(j)==5?PShrineRed:White);
                    if(Math.Abs(j)<4) Dot(u,y+j,Red);
                    if(j%3==0) Dot(u+1,y+j,PShrineShade);
                }
                Star(x+3,y-7,(t+i)%3,Gold);
            }
        }

        void PShrineMushroom(int x,int y,int r,int hue)
        {
            int[] dark=[0x81274c,0x462c7a,0x13546c], mid=[0xe74359,0x8651cb,0x209da2], light=[0xff8862,0xd38cff,0x63ecce];
            int h=R(.96*r);
            PShrineOval(x,y-h/2,r/3+1,h/2+1,PShrineInk);
            PShrineOval(x,y-h/2,r/3,h/2,0xd08764);
            PShrineOval(x-1,y-h/2,r/5,h/2,0xffdfa0);
            PShrineOval(x,y-h,r,Math.Max(2,r/4),PShrineInk);
            PShrineOval(x,y-h,r-1,Math.Max(1,r/4-1),0xbb635a);
            for(int j=2-r;j<r-1;j+=3) Dot(x+j,y-h+r/4-1,0xffbe7b);
            for(int i=-r;i<=r;i++)
            {
                int v=y-h-R(.83*Math.Sqrt(r*r-i*i)),z=y-h-1;
                Line(x+i,v,x+i,z,dark[hue]);
                if(v<z) Line(x+i,v,x+i,z-1,mid[hue]);
                if(v<z-2 && i<r/3) Line(x+i,v+1,x+i,v+2,light[hue]);
                Dot(x+i,v,PShrineInk);
            }
            for(int i=-1;i<=1;i++)
            {
                int a=x+R(i*r*.61),b=y-h-R(r*(i==0?.55:.3));
                if(r<9) Dot(a,b,White);
                else PShrineOval(a,b,i==0?2:1,1,Cream);
            }
        }
        void PShrineBottle(int x,int y,int glass,int glow)
        {
            PShrineOval(x,y-3,3,3,PShrineInk);
            PShrineBox(x-1,y-8,3,5,Ice,PShrineInk);
            PShrineBand(x-1,y-8,3,0xd18651,0x83414b,Ice);
            PShrineOval(x,y-3,2,2,glass); Line(x-2,y-4,x+1,y-4,glow);
            Dot(x-1,y-3,White); Dot(x+1,y-1,glow);
        }
        void PShrineBooks(int x,int y,int n)
        {
            for(int i=0;i<n;i++)
            {
                int u=x-6+i%2*2,v=y-3*i;
                PShrineBand(u,v-3,13,PShrineInk,Spectrum[(1+3*i)%7],0xffdcab,PShrineTimber);
                Dot(u+2,v-1,Gold); Dot(u+10,v-1,PShrineShade);
            }
        }
        void PShrineSpark(int x,int y,int r,int shade)
        {
            for(int i=0;i<5;i++)
            {
                int a=72*i-90;
                for(int j=0;j<r;j++)
                {
                    int u=x+R((r-j)*Cos(a)),v=y+R((r-j)*Sin(a)),half=R(.5*j);
                    Line(u-R(half*Sin(a)),v+R(half*Cos(a)),u+R(half*Sin(a)),v-R(half*Cos(a)),shade);
                }
            }
            Star(x,y,1,Cream);
        }

        void PShrineHat(int t)
        {
            // A soft curl at the tip and staggered, scalloped courses of slate.
            const int dark=0x383058, shade=0x493f76, slate=0x625391, light=0x9174be;
            for(int j=0;j<=31;j++)
            {
                int y=-41+j;
                int left=j<8? -12-R(1.7*j):j<13?-26+2*(j-8):-16-R((j-13)*.35);
                int right=-9+R(23*(1-Math.Exp(-j*.15)))+R(.38*j);
                for(int x=left;x<=right;x++)
                {
                    int d=x-left,w=right-left,row=R(3*Sin(4*d))+j;
                    int tile=(d+row/5*3)%7;
                    int col=d<w/4?slate:d<w*.6?shade:dark;
                    if(tile<=1 && row%5>=3) col=d<w/3?light:d<w*.6?slate:shade;
                    if(row%5==0 && tile>0 && tile<6) col=d<w/3?shade:dark;
                    if(x==left || x==right || j==0) col=PShrineInk;
                    else if(x==left+1 || j==1) col=light;
                    else if(x==right-1) col=0x302344;
                    Dot(x,y,col);
                }
            }
            for(int i=0;i<=6;i++) Line(-26+i,-33+i/2,-26+i,-30+i/2,PShrineInk);
            PShrineBand(-26,-34,8,PShrineInk,slate,shade);
            Line(-24,-31,-24,-25,Gold);
            PShrineSpark(-24,-23,4,Gold);
            // A warm circular attic window, framed in copper.
            PShrineOval(2,-27,7,7,PShrineInk); PShrineOval(2,-27,6,6,0xb16652);
            PShrineOval(2,-27,5,5,0xffaf43); PShrineOval(2,-27,4,4,Cream);
            Line(2,-32,2,-22,0x784145); Line(-3,-27,7,-27,0x784145);
            Dot(-1,-30,White); Dot(4,-24,White);
            // Linen hatband follows the curved ridge.
            for(int i=-22;i<=23;i++)
            {
                int y=-18-R(3*i*i/529.0);
                Line(i,y,i,y+8,PShrineInk);
                Line(i,y+1,i,y+7,i>12?0xa88db7:0xd3c2df);
                Line(i,y+1,i,y+3,i>12?0xf4cbd5:0xfff4db);
            }
            for(int i=-42;i<=42;i++)
            {
                int x=i-1,d=Math.Abs(i),v=-12-R(5*Math.Pow(d/42.0,3)),h=v+11;
                int k=Math.Min(9,42-d);
                Line(x,h-k-1,x,h+2,PShrineInk);
                if(k>0)
                {
                    Line(x,h-k,x,h-1,x<0?shade:dark);
                    Dot(x,h-k,x<0?light:slate);
                    if(k>4) Dot(x,h-3-(d/3)%2,x<0?slate:shade);
                    Dot(x,h,d%7==2?Gold:0x976076);
                    Dot(x,h+1,0x593855);
                }
            }
            // Paired white bows with a gold star pin and a fluttering ribbon.
            for(int side=-1;side<=1;side+=2)
            {
                int a=-14;
                for(int i=1;i<=10;i++)
                {
                    int w=1+i/2,x=a+i*side,v=-13-i/3;
                    Line(x,v-w,x,v+w,PShrineInk);
                    if(i<10) Line(x,v-w+1,x,v+w-1,i<4?0xbaade6:0xfaf6ff);
                    if(i<8) Dot(x,v,0xc5b8e3);
                }
                for(int i=0;i<10;i++)
                {
                    int x=a+side*(i/2+3)+R(i*.15*Sin(t*22.5));
                    Line(x-2,-12+i,x+2,-12+i,0xb69dd5);
                    Line(x-1,-12+i,x+1,-12+i,White);
                }
            }
            PShrineOval(-14,-13,4,4,0x7c4266); PShrineSpark(-14,-13,4,Gold);
            for(int j=0;j<3;j++)
            {
                int a=10+17*j;
                double angle=22.5*t+41*j;
                int x=a+R((7+2*j)*Cos(angle)),y=-21+R(7*Sin(angle));
                Star(x,y,1+R(1.3*(1+Cos(2*angle))),j==1?Ice:Gold);
            }
        }
        void PShrineChimney(int t)
        {
            PShrineBox(16,-24,10,16,0x884457,PShrineInk);
            for(int j=0;j<4;j++)
            {
                PShrineBand(17,-23+j*4,8,0xcd705b,0xb55e57,0xb55e57,0x523146);
                Line(19+j%2*3,-23+j*4,19+j%2*3,-21+j*4,PShrineTimber);
            }
            PShrineBox(14,-27,14,6,0x8a4764,PShrineInk);
            PShrineBand(15,-26,12,0xe98e6f,0xb25553);
            for(int i=0;i<3;i++)
            {
                int age=(t+5*i)%16;
                int x=21+R(1.24*age+2*Sin(age*32)),y=-28-R(age*.9);
                int r=1+Math.Min(4,Math.Min(age,15-age));
                PShrineOval(x,y,r+1,r,0x977eae);
                PShrineOval(x-1,y-1,r,Math.Max(1,r-1),0xd6bcdb);
                PShrineOval(x+1,y-1,Math.Max(1,r-1),Math.Max(1,r-2),0xffdfd6);
            }
        }
        void PShrineStorefront(int t)
        {
            // Plaster between dark timber uprights. The barrel-shaped shopfront
            // bows to either side, with a recessed, round-topped green door.
            for(int j=0;j<38;j++)
            {
                int w=31+R(3*Sin(180*j/37.0));
                int y=-6+j;
                Line(-w,y,w,y,PShrineInk);
                for(int i=-w+1;i<w;i++)
                {
                    int d=Math.Abs(i),c=d>31?0x6e3749:d>27?0xbc6653:d>24?0xe59962:0xffcf8c;
                    if(i>22 || j<12) c=d<26?0xc28163:0x945054;
                    if((i+54*j+190)%17<3 && j%4==0) c=0xd69063;
                    if(j>31) c=(i+j/3*4+80)%9==2 || j%3==0?0x633447:0x95535a;
                    Dot(i,y,c);
                }
            }
            foreach(int s in new[]{-1,1})
            {
                for(int j=0;j<23;j++) PShrineBand(s*(29+j/10)-1,j,3,PShrineTimber);
                Line(s*5,10,s*24,-3,PShrineTimber); Line(s*5,11,s*24,-2,0x8e4e47);
            }
            foreach(var (x,w) in new[]{(-21,6),(17,10)})
            {
                PShrineBox(x-w-1,5,w*2+3,17,0x904649,PShrineInk);
                PShrineBox(x-w,7,w*2+1,14,0xff9b47,PShrineTimber);
                PShrineBox(x-w+2,9,w*2-3,10,t%8<3?0xffef9c:0xffdf83);
                Line(x-w,13,x+w,13,0xa04443);
                for(int i=0;i<w;i+=5) for(int s=-1;s<=1;s+=2)
                    Line(x+s*i,7,x+s*i,19,0x77384b);
                PShrineBand(x-w-3,20,2*w+7,PShrineInk,0xd67848,0x703947,PShrineInk);
            }
            PShrineOval(-4,15,10,12,PShrineInk);
            PShrineBox(-14,15,21,16,PShrineInk);
            for(int i=-9;i<=9;i++)
            {
                int x=i-4,y=15-R(Math.Sqrt(82-i*i)*1.2);
                Line(x,y,x,29,0x8c4746);
                Line(x,y+2,x,29,i%4==2||i%4==-2?0x1b3842:i<2?0x357769:0x285556);
                Dot(x,y,0xf19d62); Dot(x,y+1,PShrineTimber);
            }
            PShrineOval(-4,14,5,5,PShrineInk); PShrineOval(-4,14,4,4,0xc37042);
            PShrineOval(-4,14,3,3,Gold); PShrineOval(-3,13,2,2,0x7e4751);
            PShrineOval(1,23,2,2,PShrineInk); PShrineOval(1,23,1,1,Gold);
            PShrineBand(-15,30,23,PShrineInk,0xdba385,0x8d6468,PShrineInk);
            PShrineBottle(12,19,0xbd397d,Pink); PShrineBottle(20,19,0x278d89,Mint);
            PShrineBooks(-22,20,2);
        }

        void PShrineShop(int t)
        {
            PShrineMushroom(-43,33,17,0); PShrineMushroom(49,33,12,1);
            PShrineMushroom(-55,34,9,1);
            PShrineStorefront(t); PShrineChimney(t); PShrineHat(t);
            // The swinging sign hangs from a curved arm at the brim.
            int sway=R(2*Sin(22.5*t));
            PShrineBand(32,-8,26,PShrineInk,0xf79a5f,PShrineTimber,PShrineInk);
            for(int i=-1;i<=1;i+=2) Line(47+i*7,-5,47+i*7+sway,2,Gold);
            PShrineBox(36+sway,1,23,13,0x89485c,PShrineInk);
            PShrineBox(37+sway,2,21,11,0x502c51,0xe2895a);
            PShrineSpark(47+sway,7,5,Gold);
            for(int i=-1;i<=1;i+=2) Dot(47+sway+i*8,7,Cream);

            // A leaning broom and basket of forest mushrooms.
            for(int j=-1;j<=1;j++) Line(-43+j,28,-28+j,-3,j==-1?0xffbb61:PShrineTimber);
            for(int i=-6;i<=6;i++)
            {
                int x=-46+i,y=35+i/3;
                Line(x,y,-40,22,i%2==0?0x87413c:0xd97938); Dot(x,y,PShrineInk);
            }
            Line(-45,23,-38,26,0x602443); Line(-45,24,-38,27,Gold);
            PShrineMushroom(-31,36,10,2); PShrineMushroom(-23,36,7,0);
            PShrineMushroom(56,38,6,0);
            // Open bookstall and flasks. Green tonic bubbles over the shelf.
            PShrineBox(14,27,32,10,0x663442,PShrineInk);
            for(int i=0;i<9;i++)
            {
                int x=17+i*3;
                Line(x,28,x,35,Spectrum[i%7]); Line(x+1,29,x+1,35,Spectrum[i%7]);
                Dot(x,31+i%3,White);
            }
            PShrineBand(11,25,38,PShrineInk,0xe29659,0x763948,PShrineInk);
            PShrineBooks(20,25,2);
            PShrineBottle(31,24,0xa049e2,Pink); PShrineBottle(39,24,0x24b895,Mint);
            for(int i=0;i<2;i++)
            {
                int age=(t+8*i)%16,x=39+R(2*Sin(age*36));
                Dot(x,15-age/2,Mint); Dot(x+1,15-age/2,White);
            }
            foreach(int x in new[]{-55,-38,-20,10,49,60}) PShrinePlant(x,39-x*x/800,false);
            if(f<16) return;
            // A visitor wakes the sigil. A potion rises through its rotating star.
            int u=-44,v=-17, radius=15+R(1.5*Cos(t*45));
            Arc(u,v,radius,radius,0,360,0x8868cc);
            for(int i=0;i<5;i++)
            {
                double a=72*i+22.5*t;
                int x=u+R(radius*Cos(a)),y=v+R(radius*Sin(a));
                Line(x,y,u+R(radius*Cos(a+144)),v+R(radius*Sin(a+144)),0xe096ff);
                Arc(u,v,radius+3,radius+3,R(a),R(a)+32,Gold);
                Star(x,y,(t+i)%3,Ice);
            }
            PShrineBottle(u,v+4+R(3*Sin(t*22.5)),0x2fa8be,Ice);
            for(int i=0;i<4;i++)
            {
                int age=(t+4*i)%16,x=31+age*2,y=-32+R(27*Sin(age*6));
                PShrineSpark(x,y,3+age%2,i%2==0?Gold:Cyan);
                Dot(x-4,y-2,White); Dot(x-5,y-4,Gold);
            }
        }
    }
}

