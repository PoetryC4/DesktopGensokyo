// TH07.5 / TH08, 16 drawings per performance. Coordinates are logical cells.
// Sequence entries describe the actor, never the FX cel index.
static partial class StageArt
{
    internal static string GrandNightBody(int id, Pose p) => (id,p) switch
    {
        (22,Pose.Treasure) => "0011--------1100",
        (22,Pose.Skill) => "0012221100012211",
        (22,Pose.Flourish) => "00112-------2110",
        (23,Pose.Skill) => "000111222---2110",
        (24,Pose.Treasure) => "000011122----210",
        (25,Pose.Trick) => "0000111222222110",
        (25,Pose.Treasure) => "00111-------2110",
        (26,Pose.Trick) => "0010111122222110",
        (27,Pose.Skill) => "00011-------2110",
        (27,Pose.Treasure) => "0102011201120200",
        (28,Pose.Trick) => "0000111122222210",
        (29,Pose.Trick) => "0012012021022210",
        (30,Pose.Trick) => "0000---111222222",
        (_,Pose.Flourish) => "0001112221212100",
        (_,Pose.Special) => "0001111222222110",
        _ => "0000111222221110"
    };

    sealed partial class Ink
    {
        const int NLeaf=0x58c98a, NPine=0x216367, NLime=0xb4f960,
            NCopper=0xa05536, NWood=0x5f3543, NCoal=0x33293b;

        // Quick anticipation, hold while the actor works, then retract.
        int NRise => Math.Min(8,Math.Min(f*2,(15-f)*3));
        static int NLimit(int v,int max) => Math.Clamp(v,0,max);
        static int NMix(int a,int b,int t,int span=8) => a+R((b-a)*(double)NLimit(t,span)/span);
        void NBox(int x,int y,int w,int h,int color)
        {
            for(int j=0;j<h;j++) Line(x,y+j,x+w-1,y+j,color);
        }
        void NOval(int x,int y,int a,int b,int c)
        {
            for(int j=-b;j<=b;j++)
            {
                int w=R(a*Math.Sqrt(1-j*j/(double)Math.Max(1,b*b)));
                Line(x-w,y+j,x+w,y+j,c);
            }
        }
        void NBeam(int x,int y,int w)
        {
            NBox(x,y,w,4,NWood);
            Line(x,y,x+w-1,y,Gold);
            Line(x+1,y+1,x+w-2,y+1,NCopper);
            for(int j=3;j<w-1;j+=7) Dot(x+j,y+2,Amber);
        }
        void NSteam(int x,int y,int height,int color)
        {
            for(int j=0;j<height;j++)
            {
                int k=x+R(Sin(j*35-f*47)*2);
                if((j+f)%9>1) Dot(k,y-j,color);
                if((j+f)%9==4) Dot(k+1,y-j,White);
            }
        }
        void NSparks(int x,int y,int radius,int n,int c)
        {
            for(int j=0;j<n;j++)
            {
                int a=j*360/n+f*8,d=radius-j%3*2;
                Line(x+R(d*Cos(a)),y+R(d*Sin(a)),x+R((d+3)*Cos(a)),y+R((d+3)*Sin(a)),c);
                if(j%3==0) Star(x+R(d*Cos(a)),y+R(d*Sin(a)),1,White);
            }
        }
        void NCloud(int x,int y,int r,int c,int shade)
        {
            NOval(x,y,2*r,r,shade);
            Disk(x-r,y-r/2,r,c);
            Disk(x,y-r,r,c);
            Disk(x+r,y-r/3,r,c);
            Line(x-r,y+r/2,x+r,y+r/2,c);
        }
        void NMoon(int x,int y,int r)
        {
            Disk(x,y,r+1,Gold); Disk(x,y,r,Cream);
            Arc(x,y,r-1,r-1,175,320,White);
            Disk(x+r/3,y-r/3,r/4,0xffdc83);
            Disk(x-r/3,y+r/2,r/6,0xffdc83);
            Star(x-r,y-r/2,1+f%3,White);
        }
        void NSake(int x,int y,int w,int fill)
        {
            for(int j=0;j<=w/2;j++)
            {
                int r=w-3*j/2;
                Line(x-r,y+j,x+r,y+j,j==0?Gold:j==w/2?Wine:Red);
                if(j>0 && j<w/2) Line(x-r+1,y+j,x-r+2,y+j,Rose);
            }
            NBox(x-2,y+w/2+1,5,2,Wine);
            Line(x-w/3,y+w/2+3,x+w/3,y+w/2+3,Red);
            NOval(x,y,w,2,Ruby); NOval(x,y,w-1,1,fill);
            Line(x-w/2,y-1,x,y-1,White);
        }
        void NOni(int x,int y,int phase)
        {
            Stamp(x-7,y-8,"g...........g","gg..rr.rr..gg",".gggggrggggg.","..gwswswssg..",
                "..gsdsdsdsg..","..gsssssssg..","..ggwwrwwgg..","...vvvvvvv...","..vvpvpvpvv..");
            for(int s=-1;s<=1;s+=2)
            {
                Line(x+s*3,y-2,x+s*7,y-4+s*phase,White);
                Line(x+s*2,y+1,x+s*3,y+2+s*phase,Velvet);
            }
        }
        void NSuika(Pose p)
        {
            int t=NRise;
            switch(p)
            {
                case Pose.Special: // A string of lanterns and a growing party.
                {
                    int w=20+5*t;
                    Star(-w+f*2,-38+R(3*Sin(f*50)),2,Gold);
                    for(int i=-w;i<=w;i++)
                    {
                        int h=-26-12*i*i/(w*w);
                        Dot(i,h,NCopper); Dot(i,h-1,Gold);
                    }
                    for(int s=-1;s<=1;s+=2)
                    {
                        NBeam(s*(w-9)-10,13,21);
                        NSake(s*(w-9),7,6,Ice);
                        if(t<3) continue;
                        for(int j=0;j<2;j++)
                        {
                            int x=s*(w-18*j), y=-26-12*x*x/(w*w);
                            Line(x,y,x,y+5,Gold);
                            Lantern(x+s*((f+j)%3-1),y+8);
                            if(f>4) NOni(s*(w-6-j*15),1-R(5*Math.Abs(Sin(f*50+j*75))),s*(f%3-1));
                        }
                    }
                    if(f>=6 && f<=12)
                    {
                        NSparks(0,-35,6+f%3,10,Gold);
                        Stamp(-3,-39,"r..r..r","r.rrr.r","rrrrrrr","rrgggrr","rrrrrrr",".r...r");
                    }
                    break;
                }
                case Pose.Trick: // One tilted flask feeds a distant cup.
                {
                    int w=6+t, x=25+3*t;
                    NSake(x,9,w,f<5?Wine:Ice);
                    if(f is >=2 and <=12)
                    {
                        int reach=NMix(14,x,3*(f-2));
                        for(int j=14;j<=reach;j++)
                        {
                            double q=(j-14.0)/(x-14);
                            int h=R(-8+17*q-58*q*(1-q)+Sin(j*20-f*50));
                            for(int k=0;k<=3;k++) Dot(j,h+k,k==0?Cyan:k==3?Blue:k==1?White:Ice);
                        }
                        if(f>=5) for(int j=0;j<8;j++)
                        {
                            int a=190+j*22, d=4+(f*3+j*5)%13;
                            Gem(x+R(d*Cos(a)),8+R(d*Sin(a)),1+j%2,Cyan);
                        }
                    }
                    for(int j=0;j<3;j++)
                    {
                        int h=(f*3+j*8)%29;
                        Arc(-21-h/2,1-h,1+h/6,1+h/6,0,360,Ice);
                        Dot(-21-h/2,-h-1,White);
                    }
                    break;
                }
                case Pose.Treasure: // Compression, split into little oni, then pop back.
                {
                    int r=22+3*t;
                    Arc(0,17,r,6,0,360,Plum);
                    Arc(0,16,r,6,15+f*23,270+f*23,Gold);
                    for(int j=0;j<4;j++)
                    {
                        int a=f*23+j*90;
                        Gem(R(r*Cos(a)),16+R(6*Sin(a)),3,Amber);
                    }
                    if(f is >=4 and <=11)
                    {
                        int n=Math.Min(f-4,11-f);
                        for(int j=-n;j<=n;j++)
                            NOni(j*14,12-R(7*Math.Abs(Sin(f*55+j*32))),j%2);
                        if(n==0) for(int j=-2;j<=2;j++) NCloud(j*13,-6+j*j*2,5,White,Ice);
                    }
                    else for(int s=-1;s<=1;s+=2) Star(s*(r-4),-10+R(8*Cos(f*45)),2+t/2,Gold);
                    break;
                }
                case Pose.Skill: // Two wildly tilting wine jars land upright.
                {
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(20+3*t), flight=NLimit(f-(s<0?2:5),7);
                        int y=10-R(35*Sin(flight*180/7)), lean=R(6*Sin(flight*360/7));
                        NOval(x,20,9,2,Wine);
                        for(int j=-9;j<=8;j++)
                        {
                            int w=j<-5?5:j>6?6:9-j*j/13;
                            int u=x-lean*j/9;
                            Line(u-w,y+j,u+w,y+j,j==-9 || j==8?NWood:j<-6?Red:j is -5 or 5?Gold:NCopper);
                            if(j>-6 && j<7) Line(u-w+1,y+j,u-w+2,y+j,Amber);
                        }
                        Gem(x,y,5,Cream); Dot(x,y,Ruby);
                        if(flight is >0 and <7) Arc(x,10,14,36,175,365,Gold,9);
                        if(flight==7) Star(x+s*12,11,1+f%3,Gold);
                    }
                    break;
                }
                default: // The mist escapes the stopper and swallows the oni.
                {
                    int far=22+4*t;
                    for(int i=0;i<4+t;i++)
                    {
                        int a=i*137+f*21;
                        NCloud(R(far*Cos(a)),R((8+t*2)*Sin(a)),2+t/2,i%2==0?Silk:White,0xbbcbef);
                    }
                    if(f is >=5 and <=11)
                    {
                        for(int j=-2;j<=2;j++) NCloud(j*9,2+j*j*2,6,White,Ice);
                        NightToken(22,R(5*Sin(f*60)),12);
                        NSteam(0,4,31,Ice);
                    }
                    break;
                }
            }
        }

        void NBeetle(int x,int y,int dir,int color)
        {
            NOval(x,y,6,4,Velvet); NOval(x-dir,y-1,4,3,color);
            Line(x-4,y,x+3,y,Velvet); Dot(x+4*dir,y-1,Gold);
            for(int j=-1;j<=1;j+=2)
            {
                Line(x+4*dir,y+j,x+8*dir,y+4*j,Velvet);
                Line(x+8*dir,y+4*j,x+10*dir,y+2*j,Velvet);
                Line(x+j*3,y+2,x+j*(4+f%2),y+5,Velvet);
            }
        }
        void NLeafBoat(int x,int y,int size)
        {
            for(int j=-size;j<=size;j++)
            {
                int h=j*j/(2*size);
                Line(x+j,y-h,x+j,y+2-h/2,NPine);
                Line(x+j,y-h,x+j,y+1-h/2,j%4==0?NLeaf:0x77cd46);
                Dot(x+j,y-h,NLime);
            }
            Line(x,y,x-3,y-12,NPine);
            for(int j=0;j<9;j++) Line(x-2,y-12+j,x-2+j,y-12+j,j%4==0?Mint:Ice);
        }
        void NWriggle(Pose p)
        {
            int t=NRise;
            switch(p)
            {
                case Pose.Special: // Loose fireflies assemble a paper lantern.
                {
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(24+2*t);
                        Arc(x,-19,8,10,180,360,Gold);
                        if(t>=4)
                        {
                            for(int j=-13;j<=13;j++)
                            {
                                int w=14-j*j/27;
                                Line(x-w,j-5,x+w,j-5,Night);
                                if(j%4==0) Line(x-w,j-5,x+w,j-5,NPine);
                            }
                            NBeam(x-10,-21,21); NBeam(x-10,8,21);
                            for(int j=-1;j<=1;j++) Line(x+2*j,12,x+2*j+R(2*Sin(f*30)),20,Gold);
                        }
                        for(int j=0;j<32;j++)
                        {
                            int a=j*137+f*13, k=j*45;
                            int u=NMix(s*(30+R(29*Cos(a))),x+R((12-j/9)*Cos(k)),t);
                            int v=NMix(R(31*Sin(a)),R(3*Sin(k))-15+j/8*7,t);
                            if (Math.Abs(u)<9 && v is >=-14 and <=-3) u=s*(10+Math.Abs(u));
                            LightBug(u,v,(j+f)%5==0?2:1);
                        }
                        if(f is >4 and <13) Star(x,-5,3+f%4,Gold);
                    }
                    break;
                }
                case Pose.Trick: // A moving line of porters with three kinds of cargo.
                {
                    int path=24+5*t;
                    for(int x=-path;x<=path;x++) Dot(x,26+R(2*Sin(x*6)),x%5==0?NLime:NPine);
                    for(int j=0;j<3;j++)
                    {
                        int x=-56+(f*7+40*j)%112,y=19+R(2*Sin(6*x));
                        NBeetle(x,y,1,j==1?Blue:NLeaf);
                        if(j==0)
                        {
                            Disk(x,y-10,5,NCopper); Disk(x-1,y-11,3,Amber);
                            NOval(x,y-14,6,2,NWood); Line(x,y-14,x+2,y-18,NWood);
                        }
                        else if(j==1) { Disk(x,y-10,6,Blue); Disk(x,y-11,5,Cyan); Star(x-2,y-13,2,White); }
                        else NLeafBoat(x,y-7,10);
                        for(int a=0;a<3;a++) LightBug(x-9-a*3,y-1-a%2*3,1);
                    }
                    break;
                }
                case Pose.Treasure: // A close-up through the magnifier.
                {
                    int cx=29+2*t,r=12+t;
                    Line(cx-r/2,12,cx-r,27,Velvet); Line(cx-r/2+1,12,cx-r+1,27,Gold);
                    Disk(cx,-3,r+1,Velvet); Disk(cx,-3,r,0x425b77);
                    Arc(cx,-3,r-1,r-1,0,360,Mint);
                    Arc(cx,-3,r-3,r-3,210,261,Ice);
                    int hit=Math.Max(0,4-Math.Abs(8-f));
                    for(int s=-1;s<=1;s+=2) NBeetle(cx+s*(r/2+3-hit),-1+s*(f%2),-s,s==1?Rose:NLime);
                    if(hit>=3) NSparks(cx,-4,4+hit,8,Gold);
                    int page=-25-t;
                    NBox(page-12,-7,24,22,NWood); NBox(page-11,-6,22,19,Cream);
                    for(int j=0;j<5;j++) Line(page-8,-3+j*3,page-8+NLimit(4*(f-j),14),-3+j*3,NPine);
                    Line(page+3,f%10,page+12,f%10-14,Red);
                    break;
                }
                case Pose.Skill: // The swatter lands on an empty patch of grass.
                {
                    int h=R(-32+44*Sin(NLimit(f-3,10)*18)),x=33+R(8*Sin(f*34));
                    for(int j=0;j<3;j++) Line(x+8,h+j,68,h-18+j,j==1?Gold:NCopper);
                    for(int j=-8;j<=8;j++)
                        for(int i=-13;i<=13;i++)
                            if(Math.Abs(j+i/6)==7 || Math.Abs(i)==13 || i%4==0 || j%4==0)
                                Dot(x+i,h+j-i/5,i%4==0?Red:Rose);
                    if(f is >=7 and <=10)
                    {
                        NCloud(34,19,7,Silk,Ice); NSparks(34,14,15,15,Gold);
                    }
                    if(f is >=9 and <=11) Figure(23,Pose.Cruise,f-9,-(f==10?34:24),-8,true);
                    for(int j=0;j<9;j++)
                    {
                        int a=j*60+f*20;
                        int u=NMix(36+R(10*Cos(a)),-36+R(22*Cos(a)),NLimit(f-3,5),5);
                        LightBug(u,R((5+t*2)*Sin(a)),1+j%2);
                    }
                    break;
                }
                default: // A pond with two reeds, ripples and a little regatta.
                {
                    for(int j=0;j<4;j++)
                    {
                        int w=22+t*5-j*4;
                        for(int u=-w;u<=w;u++)
                            if((u+f*3+j*5)%11<6) Dot(u,16+j*4+R(2*Sin(u*12-f*30)),j%2==0?Cyan:Ice);
                    }
                    for(int s=-1;s<=1;s+=2)
                    {
                        int a=s*(24+5*t);
                        Line(a,16,a+s*3,4-t,NLeaf); NOval(a+s*3,1-t,2,5,NCopper);
                        int x=s*(55-(f*4+(s==1?13:0))%34), y=14+R(2*Sin(x*13+f*20));
                        NLeafBoat(x,y,13);
                        for(int j=0;j<5;j++) LightBug(x+j*5-9,y-4-j*4+R(3*Sin(f*28+j*45)),j%2+1);
                    }
                    break;
                }
            }
        }

        void NSparrow(int x,int y,int s)
        {
            NOval(x,y,5,3,Wine);
            Disk(x+s*3,y-2,3,Rose); Dot(x+s*4,y-3,Velvet);
            Line(x+s*6,y-2,x+s*7,y-2,Gold);
            for(int j=0;j<=6;j++)
            {
                int v=y+(f%2==0?-j:j/2);
                Line(x-s*j,v,x-s*j,v-3+j/2,j%2==0?Silk:Pink);
            }
            Line(x-s*3,y,x-s*8,y+2,Ruby);
        }
        void NSkewer(int x,int y,int sauce)
        {
            Line(x,y-7,x,y+7,Gold);
            for(int i=-2;i<=2;i+=2)
            {
                Line(x-3,y+i,x+3,y+i,NCopper);
                Line(x-3,y+i-1,x+3,y+i-1,i<=sauce?Ruby:Amber);
                Dot(x-1,y+i-1,Gold); Dot(x+2,y+i,Velvet);
            }
        }
        void NMystia(Pose p)
        {
            int t=NRise;
            switch(p)
            {
                case Pose.Special: // Unfurl a curtain, light the braziers, sell one skewer.
                {
                    int w=21+t*5;
                    for(int s=-1;s<=1;s+=2)
                    {
                        NBox(s*w-1,-34,3,57,NWood);
                        Line(s*w,-34,s*w,21,Amber);
                        Lantern(s*(w-6),-16+R(2*Sin(f*45)));
                        if(t<4) continue;
                        int x=s*(w-22);
                        NBeam(x-12,9,25);
                        for(int j=-1;j<=1;j++)
                        {
                            if(s==1 && j==1 && f>=11) continue;
                            Flame(x+7*j,9+(j+f)%2);
                            NSkewer(x+j*7,2-NLimit(f-8,3)*(s==1 && j==1 ? 5:0),f-7);
                            NSteam(x+j*7,-6,10+(f+j)%4,Silk);
                        }
                    }
                    NBeam(-w-3,-37,2*w+7);
                    for(int x=-w;x<w;x++)
                    {
                        int k=(x+w)%14;
                        if(k<13) Line(x,-33,x,-31-t+Math.Abs(k-6)/3,(x+w)/14%2==0?Ruby:Red);
                        if(k==6) Gem(x,-30,3,Gold);
                    }
                    if(f is >8 and <13) NSparrow(54,-28+2*(f-9),-1);
                    break;
                }
                case Pose.Trick: // The treble staff curves over the singer and becomes birds.
                {
                    int w=20+5*t;
                    for(int j=0;j<5;j++)
                        for(int u=-w;u<=w;u++)
                        {
                            int v=-38+j*3+(u*u)/125+R(2*Sin(f*45+u*8));
                            if(f<11 || (u+70)%6>f-11) Dot(u,v,j%2==0?Pink:Lilac);
                        }
                    for(int j=0;j<7;j++)
                    {
                        int x=-w+((f*5+j*19)%(2*w)), y=-32+x*x/125+R(5*Sin(f*42+j*77));
                        if(f>j+4) NSparrow(x,y-(f-j-5)/2,1);
                        else Music(j%3+15,x,y);
                    }
                    for(int s=-1;s<=1;s+=2) Arc(s*17,0,8+t*3,8+t,s==1?-72:108,s==1?72:252,Gold,4);
                    break;
                }
                case Pose.Treasure: // Close both shutters, fold the trolley and dash away.
                {
                    int w=30-NLimit(f-2,6)*3,x=-37+NLimit(f-8,4)*16-NLimit(f-12,3)*4;
                    for(int s=-1;s<=1;s+=2)
                    {
                        int u=x+s*(w-5);
                        Disk(u,16,5,NWood); Arc(u,16,4,4,0,360,Gold);
                        for(int i=0;i<4;i++) Line(u,16,u+R(3*Cos(90*i+f*41)),16+R(3*Sin(90*i+f*41)),Cream);
                        NBox(u-1,7-w,3,w+2,NCopper);
                    }
                    NBeam(x-w,9,2*w); NBeam(x-w,5-w,2*w);
                    NBox(x-w,8-w,2*w,Math.Min(w,NLimit(f,5)*3),Red);
                    for(int j=-w;j<w;j+=7) Line(x+j,8-w,x+j,8-w+Math.Min(w,NLimit(f,5)*3),Wine);
                    Lantern(x,1-w);
                    if(f is >=9 and <=12) Figure(24,Pose.Cruise,f%3,x+22,-3);
                    if(f>6) for(int j=0;j<3;j++) NCloud(x-w-3-j*5,14+j,2+j,White,Ice);
                    break;
                }
                case Pose.Skill: // Feather fan expands and molts.
                {
                    for(int s=-1;s<=1;s+=2)
                        for(int j=0;j<8;j++)
                        {
                            int a=-72+j*16+R(9*Sin(f*40)),d=8+t*4-j%3*3;
                            int x=s*(14+R(d*Cos(a))),y=R(d*Sin(a));
                            if(f<10)
                            {
                                for(int k=-3;k<=3;k++) Line(12*s,3,x+s*R(k*Sin(a)),y+R(k*Cos(a)),k==0?Lilac:Silk);
                            }
                            if(f>9) y+=2*(f-9);
                            Stamp(x-4,y-4,"......iiw","....iiww","..iiwwvw",".iiwwvw","iiivvw","wivvw",".vv",".v","v");
                        }
                    break;
                }
                default: // A lacquer brush sweeps across the grill.
                {
                    int w=20+t*5, q=NMix(-w+8,w-8,f-3,9);
                    NBeam(-w,19,2*w+1);
                    for(int i=-w+6;i<w-5;i+=10)
                    {
                        NSkewer(i,12,i<q?3:-3);
                        if(i<q && Math.Abs(i)>18) NSteam(i,2,t+4,Ice);
                    }
                    NOval(-w+5,11,9,4,Velvet); NOval(-w+5,10,8,3,Ruby);
                    Line(q,8,q+9,-7,NCopper); Line(q+1,8,q+10,-7,Gold);
                    Stamp(q-4,4,"..gggggg","..bbbbbb",".wwwiiii",".ssswwws","rRRrrrRr","rr.rr.r.");
                    for(int j=0;j<4;j++) Gem(q-j*4,7-R(5*Sin(f*36+j*25)),1,Rose);
                    break;
                }
            }
        }

        void NPage(int x,int y,int w,int h,int tone)
        {
            NBox(x-w-1,y-h-1,2*w+3,2*h+3,NWood);
            NBox(x-w,y-h,2*w+1,2*h+1,Cream);
            for(int k=-h+3;k<h-1;k+=4)
            {
                Line(x-w+3,y+k,x+w-3,y+k,tone);
                Dot(x-w+6+k%3,y+k,Cream);
            }
        }
        void NKeine(Pose p)
        {
            int t=NRise;
            switch(p)
            {
                case Pose.Special: // Unsorted leaves fall into the book and emerge dated.
                {
                    int w=10+t*2;
                    if(f>=9) Star(-52+(f-9)*17,-46,2,Gold);
                    for(int s=-1;s<=1;s+=2)
                    {
                        for(int i=0;i<=w;i++)
                        {
                            int v=13-R(4*Sin(158*i/w));
                            Line(s*i,v,s*i,v+13,Cream); Dot(s*i,v+14,NCopper); Dot(s*i,v+15,Ruby);
                            if(i>2 && i<w-3) for(int j=1;j<4;j++) Dot(s*i,v+3*j,Iris);
                        }
                    }
                    for(int i=0;i<7;i++)
                    {
                        int q=NLimit(2*f-i,10), a=i*51+f*13;
                        int x=NMix(R(57*Cos(a)),0,q,10), y=NMix(R(36*Sin(a)),13,q,10);
                        if(q>=10)
                        {
                            int rise=NLimit(3*(f-5-i/2),8);
                            x=NMix(0,17*(i-3),rise); y=NMix(13,-34,rise);
                            // The pages fan out past her shoulders, then close up overhead.
                            if (rise is >0 and <8) x+=(i<3?-1:1)*R(20*Sin(180*rise/8));
                            NPage(x,y,6,8,Blue);
                            if(rise==8) { Arc(x,y,5,5,0,360,Red); for(int j=0;j<=i;j++) Dot(x+j-3,y+6,Red); }
                        }
                        else PaperLeaf(x,y,i%2==0);
                    }
                    break;
                }
                case Pose.Trick: // A full moon reveals the horned beast.
                {
                    int r=5+t;
                    NMoon(0,-35,r);
                    for(int j=0;j<3;j++) Star(19+j*8,-40+R(4*Sin(32*f+58*j)),1+j%2,Gold);
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(19+t*2);
                        if(f is >=4 and <=12)
                        {
                            for(int j=0;j<=27;j++)
                            {
                                int u=x+s*(j-j*j/56),v=-6-j;
                                int a=7-j/4;
                                Line(u-a,v,u+a,v,NPine);
                                Line(u-a+1,v,u+a-1,v,j%6==0?Mint:Ice);
                            }
                            for(int j=-9;j<=8;j++)
                            {
                                int u=x+s*j;
                                Line(u,-8+Math.Abs(j)/2,u,9-Math.Abs(j)/2,NPine);
                                Dot(u,-7+Math.Abs(j)/2,Mint);
                            }
                            Line(x-5,-1,x+5,1,Gold); Gem(x,0,3,Red);
                            for(int j=0;j<4;j++) NCloud(x+s*(3+j*5),8+j*3+R(3*Sin(f*44+j*55)),3,Mint,NPine);
                        }
                        else NCloud(s*24,-27,3+t,White,Ice);
                    }
                    break;
                }
                case Pose.Treasure: // Wind up, head-butt the padded target, recoil.
                {
                    int hit=NLimit(f-6,4), x=35+hit*5;
                    NBox(x-2,-9,5,29,NCopper); NBeam(x-10,19,21);
                    for(int i=0;i<5;i++) Disk(x,-10,13-i*3,i%2==0?Red:Cream);
                    if(f is >=5 and <=11)
                    {
                        ReadOnlySpan<int> dx=[-6,4,20,22,14,6,1];
                        Figure(25,Pose.Treasure,1,dx[f-5],f==8?-4:0);
                        if(f>=7) NSparks(x-9,-11,7+(f-7)*3,14,Gold);
                    }
                    for(int j=0;j<4;j++)
                    {
                        int q=(f*3+j*7)%23;
                        Line(-20-q,-9+j*6,-28-q,-10+j*6,j%2==0?Cyan:White);
                    }
                    break;
                }
                case Pose.Skill: // Sliding blackboard, chalk lesson and a dozing pupil.
                {
                    int w=8+t*2;
                    NBox(-42-w,-24,2*w+1,35,NWood); NBox(-41-w,-23,2*w-1,32,0x255956);
                    NBeam(-44-w,10,2*w+5);
                    for(int j=0;j<4;j++)
                    {
                        int u=-42-w+4, y=-17+j*6;
                        for(int k=0;k<NLimit(f*4-j*8,2*w-9);k++)
                            if(k%5!=1) Dot(u+k,y-k%3,j%2==0?White:Mint);
                    }
                    int tip=-42+w-3;
                    Line(-7,1,tip,-19+f%4*6,Amber);
                    Bunny(41,10); NBeam(28,15,27);
                    if(f<9) Stamp(43,-f-6,"wwwww","...w","..w",".w","wwwww");
                    else if(f<12) Line(10+10*(f-9),-4,15+10*(f-9),-5,White);
                    else NSparks(41,-2,6+f%3,10,Gold);
                    break;
                }
                default: // Correction pen loops the bad line, ticks the revised sheet.
                {
                    int x=25+2*t;
                    NPage(x,-2,10+t,14+t,Blue);
                    NPage(-x,0,9+t,13+t,Night);
                    int q=NLimit(f-2,6)*60-90;
                    Arc(x,-5,12,5,-90,q,Red); Arc(x,-4,12,5,-90,q,Rose);
                    int a=x+R(12*Cos(q)),b=-5+R(5*Sin(q));
                    if(f>=9)
                    {
                        a=-x-11+NLimit(f-9,5)*4;b=2+Math.Min(f-9,2)*3-Math.Max(0,f-11)*5;
                        Line(-x-11,2,Math.Min(-x-3,a),Math.Min(8,2+(f-9)*3),Red);
                        if(f>=11) Line(-x-3,8,a,b,Red);
                    }
                    Line(a,b,a+13,b-20,Ruby); Line(a+1,b,a+14,b-20,Red); Gem(a,b,2,Gold);
                    break;
                }
            }
        }

        void NCarrot(int x,int y)
        {
            for(int j=0;j<=10;j++)
            {
                int w=(11-j)/3;
                Line(x-w,y+j,x+w,y+j,j%3==0?NCopper:Amber);
                Dot(x-w+1,y+j,Gold);
            }
            for(int j=-1;j<=1;j++) Line(x,y,x+j*4,y-6+Math.Abs(j),NLeaf);
        }
        void NClover(int x,int y,int r)
        {
            Line(x,y,x-r,y+3*r,NPine);
            for(int j=0;j<4;j++)
            {
                int u=x+R(r*Cos(90*j+f*4)),v=y+R(r*Sin(90*j+f*4));
                Disk(u,v,r,NPine); Disk(u,v,r-1,NLeaf); Dot(u-1,v-1,NLime);
            }
            Star(x,y,2,Cream);
        }
        void NTewi(Pose p)
        {
            int t=NRise;
            switch(p)
            {
                case Pose.Special: // The bait jumps out and the thief tumbles in.
                {
                    int x=36,d=4+t*2;
                    NOval(x,17,d+2,6,NCopper); NOval(x,16,d,5,Velvet);
                    int u=f<8 ? -54+11*f : 35, y=f<8 ? 4-R(16*Math.Abs(Sin(f*58))) : 5+(f-8)*3;
                    if(f<12) Bunny(u,y);
                    int a=NLimit(f-7,7);
                    NCarrot(x+3*a,1-R(28*Sin(a*180/7)));
                    Arc(x,16,d,5,0,170,Gold);
                    for(int j=0;j<6;j++)
                    {
                        int k=(f+j*4)%16;
                        Disk(x+(j%2==0?-1:1)*(d+1+k),16-R(9*Sin(k*12)),1,NCopper);
                    }
                    if(f>=11) { NSparks(x,9,7+t,11,Pink); Bunny(35,7-R(24*Sin((f-11)*45))); }
                    break;
                }
                case Pose.Trick: // The sweep tracks a carrot and a medicine bottle.
                {
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(26+t*2), y=-7, r=10+t;
                        Disk(x,y,r+1,NPine); Disk(x,y,r,0x1f4256);
                        for(int j=1;j<=3;j++) Arc(x,y,j*r/3,j*r/3,0,360,NLeaf,5);
                        int a=s*36*f+90;
                        for(int j=0;j<24;j+=4) Line(x,y,x+R(r*Cos(a-j)),y+R(r*Sin(a-j)),j==0?Mint:NLeaf);
                        if(s<0 && f>3) NCarrot(x-4,y-1);
                        if(s>0 && f>6) Bottle(x+4,y-1,Rose);
                        for(int j=0;j<3;j++) Arc(10*s,-18,5+j*3,5+j*4,s==1?-80:180,s==1?0:260,j==f%3?White:Pink);
                    }
                    break;
                }
                case Pose.Treasure: // A charm unfurls into four-leaf clovers.
                {
                    int x=26+t*2,y=R(4*Sin(f*32));
                    Arc(x,y-22,8,11,0,360,Ruby);
                    for(int j=-18;j<15;j++)
                    {
                        int w=Math.Min(12,25+j);
                        Line(x-w,y+j,x+w,y+j,Math.Abs(j)%14==0?Gold:Red);
                        Dot(x-w+2,y+j,Cream); Dot(x+w-2,y+j,Cream);
                    }
                    for(int j=-1;j<=1;j++) Line(x+2*j,y+15,x+j*5,y+23,Amber);
                    NClover(x,y-3,5);
                    for(int j=0;j<t;j++)
                    {
                        int a=j*49+f*16;
                        NClover(-37+R(22*Cos(a)),-4+R(25*Sin(a)),2+j%3);
                    }
                    break;
                }
                case Pose.Skill: // Innocent halo, two angel wings, suspicious footprints.
                {
                    Arc(0,-29,14+t,5,0,360,Gold); Arc(0,-30,14+t,5,180,330,Cream);
                    Star(R((14+t)*Cos(28*f)),-29+R(5*Sin(28*f)),2,White);
                    for(int s=-1;s<=1;s+=2)
                    {
                        for(int j=0;j<6;j++)
                        {
                            int end=14+4*t-j*2;
                            for(int k=0;k<end;k++)
                            {
                                int h=4+j*2-R((22-4*j+4*Sin(f*45))*Sin(83*k/end));
                                Line(s*(12+k),h,s*(12+k),h+4,Ice);
                                Dot(s*(12+k),h,White); Dot(s*(12+k),h+4,Blue);
                            }
                        }
                    }
                    for(int j=0;j<Math.Min(f,5);j++)
                    {
                        int x=18+10*j, y=24+j%2*4;
                        NOval(x,y,3,2,Pink); Dot(x+2,y-3,White); Dot(x-2,y-3,White);
                    }
                    if(f>=10) Stamp(31,-29,"w...w","w...w",".w.w.",".w.w.","..w..","..w..");
                    break;
                }
                default: // A rabbit and carrots trade places in two top hats.
                {
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(24+2*t),y=7;
                        int phase=f*12+s*90, u=R(39*Cos(phase)),v=2-R(37*Math.Abs(Sin(phase)));
                        if(s==1) Bunny(u,v); else NCarrot(u,v-2);
                        NBox(x-10,y,21,13,Velvet); NBox(x-14,y,29,3,Night);
                        NBox(x-10,y+4,21,4,Ruby); Gem(x,y+6,3,Gold);
                        for(int j=0;j<4;j++) Star(x+s*(j*5-7),y-(f*4+j*7)%22,1+j%2,Gold);
                    }
                    break;
                }
            }
        }

        void NReisen(Pose p)
        {
            int t=NRise;
            switch(p)
            {
                case Pose.Special: // Paired red eyes, synchronized by a beating carrier wave.
                {
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*Math.Max(36,26+t*2),y=-7;
                        for(int i=0;i<4;i++)
                        {
                            int r=9+(4*f+6*i)%22;
                            Arc(x,y,r,3*r/4,0,360,(i+f)%3==0?Rose:Lilac,3);
                        }
                        for(int j=-17;j<=17;j++)
                        {
                            int h=(t+2)*(289-j*j)/289;
                            Line(x+j,y-h,x+j,y+h,White);
                            Dot(x+j,y-h,Plum); Dot(x+j,y+h,Ruby);
                        }
                        Disk(x,y,t+1,Ruby); Disk(x,y,t,Red);
                        NOval(x,y,2,t,Velvet); Star(x-2,y-3,2,White);
                    }
                    for(int x=-65;x<=65;x++)
                    {
                        int y=-33+R((5+t)*Sin(x*13+f*45)*Cos(x*4));
                        Dot(x,y,Rose); Dot(x,y+1,White);
                    }
                    break;
                }
                case Pose.Trick: // A private rainstorm, complete with a folded umbrella.
                {
                    int w=17+t*3;
                    for(int j=-2;j<=2;j++) NCloud(j*w/2,-31+j*j,4+t/2,0x8e80af,Night);
                    for(int i=0;i<26;i++)
                    {
                        int u=(i%2==0?-1:1)*(16+(i*13)%(w-4));
                        int y=-22+(f*7+13*i)%41;
                        if(f<12) Line(u,y,u-1,y+3,Cyan);
                        else Arc(u,19,2+f%3,2,0,360,Ice);
                    }
                    if(f is >=5 and <=9) Stamp(30,-23,"....ggg","...ggg","..ggg",".gggggg","...ggg","..ggg",".gg","g");
                    if(f>=10)
                    {
                        Line(-34,8,-34,-12,Gold);
                        for(int j=-15;j<=15;j++)
                        {
                            int y=-14+j*j/28;
                            Line(-34+j,y,-34+j,-5+j%3,Math.Abs(j)<6?Pink:Rose);
                        }
                        Bunny(-34,11);
                    }
                    break;
                }
                case Pose.Treasure: // The pestle splashes, then little herb dumplings escape.
                {
                    int x=31+t, h=R(10*Sin(90*f));
                    for(int j=-2;j<=2;j++) Line(x+j,-5+h,x+12+j,-30+h,Math.Abs(j)==2?NWood:Amber);
                    NOval(x,-3+h,7,5,NCopper);
                    for(int j=0;j<15;j++) Line(x-17+j*j/21,3+j,x+17-j*j/21,3+j,j>12?Night:Ice);
                    NOval(x,3,18,4,Blue); NOval(x,3,16,3,NLeaf);
                    for(int j=0;j<10;j++)
                    {
                        int a=j*19,d=(j*7+f*5)%24;
                        Disk(x+R(d*Cos(a)),2-R((14-h)*Sin(d*7)),1+j%2,j%2==0?Mint:NLime);
                    }
                    for(int j=0;j<4;j++)
                    {
                        int u=-22-j*11;
                        if(f>j+2) Disk(u,10-R(16*Math.Abs(Sin(f*40+j*25))),4,j%2==0?Pink:Mint);
                        NBeam(u-5,15,11);
                    }
                    break;
                }
                case Pose.Skill: // Countdown, thrust, ceiling impact, parachute.
                {
                    NBeam(-29,20,59);
                    if(f<5)
                    {
                        for(int j=0;j<3;j++) Disk(22+j*9,-5,3,j*2<=f?NLeaf:Red);
                        for(int s=-1;s<=1;s+=2) NCloud(s*(20+3*f),17,4,White,Ice);
                    }
                    else if(f<=11)
                    {
                        ReadOnlySpan<int> ascent=[0,-9,-20,-28,-25,-16,-7];
                        int y=ascent[f-5];
                        Figure(27,f==9?Pose.Shock:Pose.Launch,1,0,y);
                        for(int s=-1;s<=1;s+=2)
                        {
                            int x=s*15;
                            NBox(x-3,y+1,7,13,Night); NBox(x-2,y+2,5,10,Ice);
                            if(f<=8)
                            {
                                for(int j=0;j<15;j++) Line(x-3+j/5,y+14+j,x+3-j/5,y+14+j,j<8?Gold:Amber);
                                NCloud(s*29,18,7,White,Ice);
                            }
                            else
                            {
                                Line(s*10,y-6,s*30,y-18,Gold);
                                NOval(s*29,y-18,13,5,Pink);
                                Arc(s*29,y-17,13,6,180,360,Red);
                            }
                        }
                        if(f is 8 or 9) for(int j=-3;j<=3;j++) Star(j*8,-49+Math.Abs(j)*2,3,Gold);
                    }
                    else for(int s=-1;s<=1;s+=2) NCloud(s*(18+4*(f-12)),18,18-f,White,Ice);
                    break;
                }
                default: // Twin oscilloscope traces converge on the same frequency.
                {
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=43*s, w=13+t;
                        NBox(x-w-2,-20,2*w+5,37,Velvet); NBox(x-w,-18,2*w+1,24,Navy);
                        for(int j=-w;j<=w;j++)
                        {
                            if(j%5==0) Line(x+j,-18,x+j,5,Night);
                            int y=-6+R(8*Sin(j*17+f*37));
                            int v=-6+R(8*Sin(j*(17+Math.Max(0,10-f))+f*37+s*Math.Max(0,10-f)*24));
                            Dot(x+j,y,Mint); Dot(x+j,v,v==y?White:Rose);
                        }
                        for(int j=-1;j<=1;j++)
                        {
                            Disk(x+10*j,11,3,Blue);
                            Line(x+10*j,11,x+10*j+R(3*Cos(f*18+j*20)),11+R(3*Sin(f*18+j*20)),Ice);
                        }
                    }
                    if(f>=9) { Arc(0,-30,20,6,0,360,Lilac); NightToken(27,0,-30); }
                    break;
                }
            }
        }

        void NEirin(Pose p)
        {
            int t=NRise;
            switch(p)
            {
                case Pose.Special: // Retort, condenser and changing distillate.
                {
                    int w=27+4*t;
                    NBeam(-w,15,2*w+1);
                    int x=-36;
                    Disk(x,0,12,Blue); Disk(x,0,11,Ice);
                    for(int j=-3;j<10;j++)
                    {
                        int a=R(Math.Sqrt(100-j*j));
                        Line(x-a,j,x+a,j,Spectrum[f/3%7]);
                    }
                    NBox(x-3,-22,7,12,Ice);
                    for(int j=-1;j<=1;j++)
                    {
                        Line(x+j,-22,-18+j,-36,j==0?White:Cyan);
                        Line(-18,-36+j,18,-36+j,j==0?White:Cyan);
                        Line(18+j,-36,38+j,-21,j==0?White:Cyan);
                        Flame(x+5*j,12+(j+f)%2);
                    }
                    for(int j=0;j<8;j++) Arc(-14+j*4,-36,3,6,13,315,Mint);
                    for(int j=0;j<3;j++)
                    {
                        int u=25+j*13;
                        Bottle(u,10,Spectrum[(f/3+j)%7]);
                        Gem(u,-17+(f*5+7*j)%20,2,Spectrum[(f+j)%7]);
                    }
                    for(int j=0;j<6;j++) Arc(x+R(6*Sin(f*35+j*90)),5-(f+3*j)%24,j%3+1,j%3+1,0,360,White);
                    break;
                }
                case Pose.Trick: // The fired arrow opens a six-sided stellar net.
                {
                    int x=NMix(20,45,f-6,3),r=6+NLimit(f-7,5)*4;
                    for(int j=0;j<5;j++)
                    {
                        int a=j*72+f*17;
                        Star(-35+R((8+t)*Cos(a)),-3+R((10+t)*Sin(a)),2,Ice);
                    }
                    if(f<=8)
                    {
                        Line(14,1,x+8,1,Cyan); Star(x+7,1,3+f%3,Gold);
                        for(int j=0;j<3;j++) Arc(x-j*4,1,4,6+j*3,-80,80,Ice);
                    }
                    else for(int j=0;j<6;j++)
                    {
                        int a=j*60+f*6, u=x+R(r*Cos(a)),v=R(r*Sin(a));
                        for(int i=1;i<=3;i++) Line(u,v,x+R(r*Cos(a+60*i)),R(r*Sin(a+60*i)),i==1?Blue:Cyan);
                        Star(u,v,2,Gold);
                        if(f>=11) Gem(x+R(8*Cos(a)),R(8*Sin(a)),3,Lilac);
                    }
                    break;
                }
                case Pose.Treasure: // A hesitant rabbit samples the medicine and multiplies.
                {
                    int x=52-Math.Min(7,f)*3;
                    Bottle(x-10,3,Lilac); NBeam(14,10,46);
                    if(f<7) { Bunny(x+5,4); Stamp(x+4,-14,".ggg","g...g","...g","..g",".....","..g"); }
                    else if(f<10) NCloud(x,-2,4+(f-7)*2,White,Lilac);
                    else for(int j=0;j<=Math.Min(2,f-10);j++) Bunny(26+j*15,3-R(8*Math.Abs(Sin(f*47+j*60))));
                    NPage(-34,-3,12,18,Night);
                    Arc(-34,-13+t,6,3,0,Math.Min(360,24*f),Red);
                    Line(-27,-11+t,-20,-29+t,Ruby);
                    break;
                }
                case Pose.Skill: // Lunar guard and two standards rise for a salute.
                {
                    NMoon(0,-37,4+t);
                    for(int s=-1;s<=1;s+=2)
                    {
                        int h=3+t*4,x=s*(22+2*t);
                        Line(x,19,x,-h,Gold); Gem(x,-h,4,Gold);
                        for(int j=1;j<25;j++)
                        {
                            int y=-h+3+R(3*Sin(f*40+j*13));
                            Line(x+s*j,y,x+s*j,y+15-j%3,j%5==0?Blue:Night);
                            if(j>5 && j<19) Dot(x+s*j,y+8,Gold);
                        }
                        Star(x+s*12,-h+10,4,Gold);
                        NBeam(x-13,17,27);
                        for(int j=0;j<2;j++)
                        {
                            int u=x+s*(j*13-6);
                            Bunny(u,10);
                            Line(u+3,10,u+7,10-t,Amber);
                            Gem(u+7,9-t,2,Cyan);
                        }
                    }
                    break;
                }
                default: // Open the apothecary drawers and check the stock row by row.
                {
                    int pick=f%6;
                    Gem(-40+5*f,-31+R(3*Cos(f*53)),3,Spectrum[f%7]);
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(26+2*t);
                        NBox(x-19,-22,39,40,NWood); NBeam(x-21,-24,43);
                        for(int j=0;j<6;j++)
                        {
                            int a=x+j%3*12-12,b=-11+j/3*17, selected=pick==j?4:0;
                            NBox(a-5,b-7,11,14,NCopper);
                            Bottle(a,b-selected,Spectrum[(j+3+s)%7]);
                            NBeam(a-5,b+3,11);
                            if(j==pick) Star(a+4,b-7,2,Gold);
                        }
                    }
                    break;
                }
            }
        }

        void NBamboo(int x,int y,int length,int dir)
        {
            for(int j=0;j<length;j++)
            {
                int a=x+dir*j/12;
                Line(a-2,y-j,a+2,y-j,NPine);
                if(j%10!=0) Line(a-1,y-j,a+1,y-j,NLeaf);
                if(j%10==6)
                {
                    for(int i=0;i<11;i++)
                    {
                        int h=y-j-i/2;
                        Line(a+dir*i,h,a+dir*i,h-2+i%2,0x459a66);
                    }
                }
            }
        }
        void NKaguya(Pose p)
        {
            int t=NRise;
            switch(p)
            {
                case Pose.Special: // Five jewel cases open in order around the princess.
                {
                    for(int i=-2;i<=2;i++)
                    {
                        int x=i*26,y=-37+i*i*7+R(2*Sin(f*42+72*i));
                        int prog=NLimit(f-i-2,5), r=5+prog;
                        Disk(x,y,r+2,Velvet);
                        Arc(x,y,r,r,0,360,Gold); Arc(x,y,r+2,r+2,f*18,165+f*18,Lilac);
                        for(int j=0;j<4;j++)
                        {
                            int a=j*90+f*9;
                            Gem(x+R((r+2)*Cos(a)),y+R((r+2)*Sin(a)),2,Gold);
                        }
                        if(prog<3) { Star(x,y,2+prog,Gold); continue; }
                        switch(i)
                        {
                            case -2: Disk(x,y,7,Blue); Disk(x,y,5,Mint); Star(x-2,y-2,3,White); break;
                            case -1: NSake(x,y-2,8,Gold); break;
                            case 0: Stamp(x-5,y-5,"...ggggg","..gRrrRrg",".gRRRrRRRg","grRRRrRRRrg","grRrRrRrRrg",
                                "gggrRrRrggg","...rRrRr","...rRrRr"); Flame(x,y+4); break;
                            case 1: Stamp(x-5,y-4,"..s.s.s.s..",".swswswsws.","swRwRwRwRws","swswswswsws",".swswswsws.","..RsswssR..","...RRRRR"); break;
                            case 2:
                                Line(x,y+7,x,y-6,Gold);
                                for(int k=-1;k<=1;k++) { Line(x,y+3,x+5*k,y-3,Gold); Gem(x+5*k,y-4,3,Spectrum[3+k]); }
                                break;
                        }
                    }
                    for(int s=-1;s<=1;s+=2) Arc(s*34,8,24,9,0,180,Gold);
                    break;
                }
                case Pose.Trick: // A tiny shoot-em-up, complete with a disappearing last life.
                {
                    int x=40,w=17+t;
                    NBox(x-w-2,-34,2*w+5,55,Velvet); NBox(x-w,-32,2*w+1,44,Navy);
                    for(int j=0;j<30;j++) Dot(x-w+(j*37)%(2*w),-32+(j*7+f*3)%42,Ice);
                    int ship=x+R((w-5)*Sin(f*42));
                    if(f<12)
                    {
                        Stamp(ship-4,3,"....w","...wiw","...wiw",".c.cic.c",".iccwcci.","ciwwgwwic","....r");
                        for(int i=0;i<4;i++) Line(ship,2-7*i-f%5,ship,-7*i-f%5,Cyan);
                        for(int i=-1;i<=1;i++)
                        {
                            int a=x+i*13+R(3*Sin(f*35)),v=-25+i*i*4;
                            Stamp(a-4,v,".r.....r","..rrrrr.",".rRrRrRr","rRwrRrwRr","rrrrrrrrr",".r.....r");
                            Gem(a,v+6+(f*3+i*3+5)%20,2,Rose);
                        }
                    }
                    else NSparks(ship,0,3+f%4,9,Amber);
                    for(int j=0;j<3;j++) Stamp(x-18+j*8,14,j>=f/5?"rR.rR":"dd.dd",j>=f/5?"rrrrr":"ddddd",j>=f/5?".rrr.":".ddd.");
                    Disk(x+14,16,3,f%2==0?Rose:Red);
                    break;
                }
                case Pose.Treasure: // Bamboo blinds part for moonrise over rippling water.
                {
                    int w=26+t*4;
                    for(int s=-1;s<=1;s+=2)
                    {
                        NBamboo(s*w,20,53+t,s); NBamboo(s*(w-9),20,32+t,s);
                        NBox(s*w,-35,2,54,NWood);
                        for(int j=0;j<11-t;j++) NBeam(s*w-10,-33+j*4,20);
                    }
                    NBeam(-w-2,-45,2*w+6);
                    NMoon(32,1-4*t,11);
                    Star(-24+3*f,-34+f/2,2,Cream);
                    Line(-34+3*f,-38+f/2,-26+3*f,-35+f/2,Gold);
                    for(int j=0;j<7;j++)
                    {
                        int x=32+R(3*Sin(f*33+j*45));
                        Line(x-10+j,17+j*2,x+11-j,17+j*2,j%2==0?Gold:Ice);
                    }
                    NCloud(-32,-22+R(3*Sin(f*38)),6,Ice,Lilac);
                    break;
                }
                case Pose.Skill: // A fan snaps open between two rivals.
                {
                    if(f>=3 && f<14) Figure(30,f<8?Pose.Stand:f<12?Pose.Shock:Pose.Think,f%3,48,0,true);
                    int cx=-20, cy=9, spread=12+7*t;
                    for(int j=0;j<4;j++) Blossom(-58+12*j+f,-43+(f*3+j*9)%43);
                    for(int i=-spread;i<=spread;i++)
                    {
                        int a=i-112,r=40-Math.Abs(i%10)/3;
                        int u=cx+R(r*Cos(a)),v=cy+R(r*Sin(a));
                        Line(cx,cy,u,v,i%10==0?Gold:Math.Abs(i)%20<10?Red:Ruby);
                        Dot(u,v,Cream);
                        if(i%20==0) Blossom(cx+R(29*Cos(a)),cy+R(29*Sin(a)));
                    }
                    if(f>6 && f<13) for(int j=0;j<3;j++) Flame(33+j*10,-27-R(5*Sin(j*90+f*42)));
                    break;
                }
                default: // Autumn moon, pampas grass and a dwindling pyramid of dango.
                {
                    NMoon(-36,-22,8+t);
                    for(int j=0;j<6;j++)
                    {
                        int x=-54+j*6, u=x+R(6*Sin(j*32+f*18));
                        Line(x,18,u,-5-j%3*4,Gold);
                        for(int k=0;k<7;k++) Line(u+k/2,-5-j%3*4-k,u+k/2+2,-6-j%3*4-k,Cream);
                    }
                    NBeam(18,11,41); NBox(30,15,17,6,NCopper);
                    int count=0;
                    for(int j=0;j<4;j++) for(int k=0;k<4-j;k++)
                    {
                        int x=26+4*j+8*k,y=7-j*7;
                        if(count++<10-NLimit(f-7,6))
                        {
                            Disk(x,y,4,Lilac); Disk(x,y-1,3,White);
                        }
                        else Star(x,y,1,Gold);
                    }
                    break;
                }
            }
        }
        void NFeather(int x,int y,int a,int length,int tone)
        {
            for(int j=0;j<length;j++)
            {
                int u=x+R(j*Cos(a)),v=y+R(j*Sin(a)+3*Sin(j*180/length));
                int w=R(4*Sin(j*180/length));
                Line(u,v-w,u,v+w,tone);
                if(w>1) Line(u,v-w+1,u,v+w-1,Amber);
                Dot(u,v,j%4==0?Cream:Gold);
            }
        }
        void NMokou(Pose p)
        {
            int t=NRise;
            switch(p)
            {
                case Pose.Special: // Fan the pinions in succession. Each tip sheds an ember.
                {
                    for(int s=-1;s<=1;s+=2)
                    {
                        for(int j=0;j<8;j++)
                        {
                            int a=-43+j*8+R(6*Sin(f*40-j*18));
                            int length=10+5*t-j*2;
                            NFeather(s*9,j, s==1?a:180-a,Math.Max(5,length),j%2==0?Red:Ruby);
                            int x=s*(10+R(length*Cos(a))), y=j+R(length*Sin(a));
                            if(t>5 && (j+f)%2==0) Flame(x,y);
                        }
                        for(int i=0;i<10;i++)
                        {
                            int k=(f*3+11*i)%32;
                            Gem(s*(17+i*5),-6+k-R(12*Sin(i*27)),2+i%3,i%2==0?Gold:Amber);
                        }
                    }
                    if(t>=6) { Arc(0,-12,26,26,194,346,Gold); Flame(0,-36); }
                    break;
                }
                case Pose.Trick: // Ashes gather in a brazier, a flame rises and cracks the shell.
                {
                    int r=20+3*t;
                    NOval(0,19,r,6,NCoal);
                    Arc(0,18,r,6,0,360,Red);
                    for(int j=0;j<24;j++)
                    {
                        int a=j*137+f*9,d=R((r+9)*Math.Abs(Cos(18*(f-1))));
                        int x=R(d*Cos(a)), y=14-R(d*.68*Math.Abs(Sin(a)));
                        if(f<=5) Disk(x,y,j%3+1,j%2==0?NCoal:NCopper);
                        else Gem(x,10-R((f-5)*4*Math.Abs(Sin(a))),1+j%3,j%2==0?Gold:Red);
                    }
                    if(f is >=4 and <=6)
                    {
                        NOval(0,7,7+f,10+f,Red); NOval(0,5,5+f,9+f,Amber);
                        NOval(0,4,2+f,6+f,Gold); Flame(0,-f);
                    }
                    for(int s=-1;s<=1;s+=2)
                    {
                        int a=20+NLimit(f-6,5)*7;
                        if(f>=6) for(int j=0;j<4;j++) Flame(s*(a-4*j),12-7*j-(f%3)*2);
                    }
                    break;
                }
                case Pose.Treasure: // A line of bamboo lanterns lights the path one by one.
                {
                    for(int j=0;j<6;j++)
                    {
                        int x=-51+7*f-j*3;
                        int h=-29-R(6*Sin(f*24-j*13));
                        if(j==0) Flame(x,h); else Star(x,h,1+j%2,j%2==0?Gold:Amber);
                    }
                    for(int s=-1;s<=1;s+=2)
                    {
                        for(int j=0;j<3;j++)
                        {
                            int x=s*(27+j*15), y=9+j*5;
                            NBamboo(x,y,26+j*10+t,s);
                            Line(x,y-25,x-s*6,y-25,NPine);
                            Line(x-s*6,y-25,x-s*6,y-16,Gold);
                            Lantern(x-s*6,y-13);
                            if(f>=2*j+(s>0?1:0)) Flame(x-s*6,y-12);
                            else Disk(x-s*6,y-12,3,Wine);
                        }
                        for(int j=0;j<6;j++) NOval(s*(9+j*8),23+j,4,1,j%2==0?Amber:Gold);
                    }
                    break;
                }
                case Pose.Skill: // A seal burns from the bottom. Ash becomes a flock of cranes.
                {
                    int cut=NLimit(4*(f-2),37),x=37;
                    for(int j=0;j<37-cut;j++)
                    {
                        Line(x-10,j-27,x+10,j-27,j<2||j>34?Ruby:Cream);
                        Dot(x-8,j-27,Red); Dot(x+8,j-27,Red);
                        if(j>4 && (j%5==0 || j%5==1)) Line(x-5,j-27,x+5,j-27,Red);
                        if(j>4) Dot(x+j%3-1,j-27,Ruby);
                    }
                    if(f<13) for(int j=-1;j<=1;j++) Flame(x+7*j,9-cut-(f+j)%3);
                    for(int j=0;j<4;j++)
                    {
                        int u=22-6*f+7*j, v=-24-4*j+R(5*Sin(f*47+j*80));
                        if(f<6) Star(u,v,1+j%2,Gold);
                        else Stamp(u-3,v-4,"...w","..wi....w",".iwwi.wwi","gwwwwww","...iiw","....i");
                    }
                    break;
                }
                default: // Sweet potatoes roast under the fallen leaves and split open.
                {
                    int x=37;
                    for(int j=0;j<3;j++) for(int k=0;k<6-j;k++)
                    {
                        int u=x-19+k*8+j*4;
                        NOval(u,17-j*5,6,4,(j+k)%2==0?NCopper:NWood);
                        Dot(u,15-j*5,Amber);
                    }
                    for(int j=-2;j<=2;j++) Flame(x+j*7,7-(f+j)%4);
                    int split=NLimit(f-6,6);
                    for(int s=-1;s<=1;s+=2)
                    {
                        int u=x+s*(6+2*split),v=-2-split;
                        NOval(u,v,9,6,Plum); NOval(u,v-1,8,5,Ruby);
                        NOval(u-s*5,v,2+split/2,5,Gold);
                        if(split>1) { NSteam(u-s*4,v-6,12,White); Dot(u-s*4,v-2,Cream); }
                    }
                    for(int j=0;j<6;j++)
                    {
                        int u=-29-5*j,v=(f*5+j*11)%55-35;
                        Stamp(u,v,j%2==0?"..r.g":"..g.r","rgrgrg",".rggr",".gg.g","..g");
                    }
                    break;
                }
            }
        }
        public void GrandNight(int id,Pose p)
        {
            switch(id)
            {
                case 22: NSuika(p); break;
                case 23: NWriggle(p); break;
                case 24: NMystia(p); break;
                case 25: NKeine(p); break;
                case 26: NTewi(p); break;
                case 27: NReisen(p); break;
                case 28: NEirin(p); break;
                case 29: NKaguya(p); break;
                case 30: NMokou(p); break;
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
        }
    }
}
