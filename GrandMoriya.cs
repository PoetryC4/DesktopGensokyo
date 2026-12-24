// The shrine on the mountain. Logs share one banded cross-section so the
// carrier, the shrine builders and the thunderstorm use matching timber.
static partial class StageArt
{
    sealed partial class Ink
    {
        void Pillar10(int x,int foot,int h,int r)
        {
            for(int i=-r;i<=r;i++)
            {
                int c=Math.Abs(i)==r?NWood:i>r/2?NCopper:i%4==0?0xe28a45:0xf7be66;
                Line(x+i,foot-h,x+i,foot,c);
            }
            NOval(x,foot-h,r,3,NWood);NOval(x,foot-h,r-1,2,Cream);
            Arc(x,foot-h,r/2,1,0,360,NCopper);
            for(int j=0;j<2;j++)
            {
                int y=foot-6-j*(h-13);
                NBox(x-r-1,y,2*r+3,4,Velvet);Line(x-r,y+1,x+r,y+1,Gold);
                for(int i=-r;i<r;i+=5) Line(x+i,y+2,x+i+2,y,White);
            }
        }
        void Mecha10(int rise)
        {
            int y=26-rise,bow=Lift9(10,14,7);
            // Boots, gauntlets and piston sleeves. The near and far hands
            // strike four beats apart, compressing the shoulder on return.
            for(int s=-1;s<=1;s+=2)
            {
                int punch=s<0?Lift9(3,7,20):Lift9(7,11,20);
                int x=s*18;
                NBox(x-9,y+13,19,21,Velvet);NBox(x-8,y+13,16,18,0x596e9d);
                NBox(x-6,y+15,9,11,Ice);NBox(x-12,y+25,25,11,Velvet);
                NBox(x-10,y+27,21,7,Ruby);Line(x-8,y+28,x+6,y+28,Rose);
                x=32*s;
                Disk(x,y-5,14,Navy);Disk(x,y-6,12,0x617bbc);Disk(x,y-7,9,Blue);
                Arc(x,y-7,8,8,210,326,Ice);Disk(x,y-6,4,Gold);
                int u=(41+punch/2)*s,v=y+9-punch;
                for(int j=-6;j<=6;j++)Line(x,y+j,u,v+j,j%3==0?Velvet:0x8d9bb1);
                NBox(u-12,v-11,25,23,Navy);NBox(u-10,v-9,21,18,Ruby);
                for(int i=0;i<4;i++)
                {
                    NBox(u-9+5*i,v-7,4,12,Red);NBox(u-9+5*i,v-7,4,3,Rose);
                }
                NBox(u-4,v+2,12,6,Wine);NBox(u-3,v+3,10,3,Red);
                if(punch>10)NSparks(u,v,18,11,Gold);
            }
            NBox(-29,y-21,59,44,Velvet);NBox(-27,y-19,55,37,Navy);NBox(-24,y-18,49,34,0x3a5886);
            int h=y-33+bow;
            NBox(-16,h-10,33,23,Velvet);NBox(-14,h-8,29,19,0x829aca);
            NBox(-13,h-2,27,8,Navy);NBox(-11,h,23,3,Mint);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=-1;i<=1;i++)Line(0,h+i,s*21,h-15+i,i==1?Amber:Gold);
                NBox(16*s-3,h-1,7,11,Navy);NBox(16*s-2,h,5,9,Cyan);
            }
            Disk(0,h-4,5,Navy);Disk(0,h-4,4,Red);Star(-1,h-5,2,Gold);
            Figure(41,Pose.Wave,f%3,0,y+bow);
            NBox(-25,y+11,51,13,Navy);NBox(-22,y+12,45,10,0x556f9b);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<4;i++)Line(0,y+21-i,s*26,y+9-i,i==0?Amber:Gold);
                for(int j=0;j<4;j++)NBox(s*(11+j*3),y+18,2,4,Ice);
            }
            Disk(0,y+19,7,Velvet);Disk(0,y+19,5,Ruby);ScStar(0,y+19,4,White);
        }
        void Sanae10(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                    for(int i=0;i<7;i++)
                    {
                        int x=(i%2==0?1:-1)*(22+i*7),q=(f*5+i*27)%64,y=-37+q;
                        if(i%3==0)ScFrog(x,y);
                        else if(i%3==1)ScStar(x,y,6,Gold);
                        else Pillar10(x,y+7,19,5);
                        if(q>50)Ripple(x,25,q-51,Mint,10);
                        else Line(x-2,y-6,x-2,y-13,White);
                    }
                    Arc(0,21,23+t*6,10,0,360,Cyan);
                    Scatter9(0,8,16,Ice,57);
                    break;
                case Pose.Trick:
                {
                    int x=R(4*t*Sin(f*25)),y=Tw(5,10,-25,19);
                    Pond9(23,Blue,49);
                    if(Journey)
                    {
                        int u=f<6?x:Tw(6,10,14,0);
                        NBox(u-43,y-6,87,15,NWood);NBox(u-42,y-5,85,11,NCopper);
                        NBox(u-42,y-5,85,5,Gold);
                        NOval(u+42,y,4,7,NWood);NOval(u+42,y,3,6,Cream);
                        Arc(u+42,y,1,3,0,360,NCopper);
                        for(int s=-1;s<=1;s+=2)
                        {
                            NBox(u+s*31,y-6,6,15,Velvet);NBox(u+s*31+1,y-5,2,13,Ice);
                        }
                        Figure(41,f>9?Pose.Wave:Pose.Walk,f%3,x,f<8?0:-8);
                    }
                    if(f>=9)Ripple(4,24,f-9,Mint,42);
                    else NSparks(-37,17,6+f,8,White);
                    break;
                }
                case Pose.Treasure:
                    if(Journey)Mecha10(10+3*t);
                    for(int s=-1;s<=1;s+=2)
                    {
                        NCloud(s*34,31,4+f%4,White,0x7ea2c4);
                        NSteam(s*49,28,15+f,Ice);
                    }
                    Scatter9(0,-12,14,Gold,62);
                    break;
                case Pose.Skill:
                {
                    if(Journey)Figure(0,f<9?Pose.Yawn:Pose.Walk,f%3,42+Tw(8,13,0,13),0,f<9);
                    NBox(10,-6,11,20,Velvet);NBox(11,-4,9,14,Ice);
                    NBox(12,-1,7,5,NLeaf);Star(16,2,2,White);Dot(15,11,White);
                    for(int j=0;j<4;j++)
                    {
                        int age=(f+4*j)%16,x=-32+age*4,y=-8-R(30*Sin(age*12));
                        if(Math.Abs(x)<15 && y>-18)continue;
                        NPage(x,y,6,8,NPine);NBox(x-4,y-5,9,3,Red);
                        Line(x-3,y-4,x-3,y+3,Red);Line(x+3,y-4,x+3,y+3,Red);
                    }
                    break;
                }
                case Pose.Flourish:
                    Pond9(15,Blue,64);
                    for(int j=0;j<8;j++)
                    {
                        int a=f*12+45*j,x=R(55*Cos(a)),y=-9+R(33*Sin(a));
                        if(j%2==0) ScFrog(x,y);else ScStar(x,y,6,Gold);
                        Star(x+6,y-8,2,Ice);
                    }
                    for(int i=0;i<5;i++)
                    {
                        int a=72*i-90+f*4,b=a+144;
                        Line(R(51*Cos(a)),22+R(13*Sin(a)),R(51*Cos(b)),22+R(13*Sin(b)),Gold);
                    }
                    break;
            }
        }
        void Kanako10(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                {
                    int y=Tw(2,6,-2,24)-Tw(11,15,0,26),x=35+(f is 6 or 8?2:0);
                    Pillar10(x,y,47,12);
                    if(f is >=6 and <=13)
                    {
                        for(int i=0;i<6;i++)
                        {
                            int u=x+(i-3)*7,v=31+i%3*3;
                            Line(x,23,u,v,Velvet);Line(u,v,u-3,v+3,Velvet);
                            Line(u-3,v+3,x+(i-3)*10,v+9,Velvet);
                        }
                        Ripple(x,23,f-6,Gold,30);
                        for(int s=-1;s<=1;s+=2)NCloud(x+s*(12+(f-6)*2),23-Lift9(6,13,8),4,Cream,NCopper);
                    }
                    NSake(-15,7-Lift9(7,13,14),9,Cream);
                    Scatter9(30,20,14,Amber,42);
                    break;
                }
                case Pose.Trick:
                {
                    int lift=Lift9(5,10,11);
                    if(Journey)Figure(41,f<6?Pose.Wave:Pose.Shock,f%3,33+lift,-lift,true);
                    for(int i=0;i<3;i++)
                    {
                        int u=23+i*4;
                        Line(u,-24+i*3,u+6,-32+i*4,Gold);
                    }
                    NSake(-16,1+Float9,12,Gold);
                    if(f is >=6 and <=9)NSparks(19,-2,8+lift,9,Gold);
                    for(int j=0;j<10;j++)
                    {
                        int q=(j*7+f*2)%22;
                        Gem(-14-q*2,2-q*5+q*q/4,2,Gold);
                    }
                    break;
                }
                case Pose.Treasure:
                {
                    int x=40;
                    for(int i=0;i<3;i++)NBeam(x-26+i*2,23-i*4,53-i*4);
                    if(f>=3)
                    {
                        Pillar10(29,14,23,4);Pillar10(51,14,23,4);
                        if(f>=5)NBox(33,-7,15,22,NWood);
                        if(f>=7)
                        {
                            int h=Tw(7,10,-34,-16);
                            for(int j=0;j<12;j++)
                            {
                                int r=7+j*2;
                                Line(x-r,h+j,x+r,h+j,j==11?Gold:j%4==0?Navy:NPine);
                            }
                            NBeam(15,h+12,51);NBox(37,h+11,7,8,Ruby);
                            Star(40,h+15,2,Gold);
                        }
                        if(f>=10)Desk9(x,9,13);
                    }
                    int u=11+R(6*Cos(f*73)),v=-14+Float9;
                    Line(9,6,u,v,NCopper);NBox(u-5,v-3,11,7,Velvet);
                    NBox(u-4,v-2,9,4,0x7592b9);
                    Scatter9(28,-8,11,Gold,34);
                    break;
                }
                case Pose.Skill:
                {
                    int d=Lift9(1,10,6),h=7-Lift9(0,10,12);
                    if(Journey)Figure(22,Pose.Wave,f%3,46,Float9,true);
                    NSake(8+d,h,9,Cream);NSake(38-d,h+1,9,Gold);
                    if(f>=4 && f<=9)NSparks(23,-6,6+f,11,Gold);
                    if(f>9)NCloud(23,4-Lift9(9,15,21),4,White,Ice);
                    Scatter9(17,-10,9,Gold,35);
                    break;
                }
                case Pose.Flourish:
                {
                    int height=Lift9(1,14,20);
                    for(int s=-1;s<=1;s+=2)
                    {
                        NCloud(45*s,-28+Float9,11,Night,Velvet);
                        int u=45*s;
                        for(int j=0;j<7;j++)
                        {
                            int v=R(11*Sin(f*84+j*107))*s+45*s;
                            for(int i=-1;i<=1;i++)Line(u+i,-25+j*9,v+i,-16+j*9,i==0?White:f%2==0?Cyan:Gold);
                            u=v;
                        }
                        NSparks(u,37,9,8,Cyan);
                    }
                    if(Journey)
                    {
                        Pillar10(0,41,20+height,10);
                        Figure(42,Pose.Wave,f%3,0,-height);
                    }
                    break;
                }
            }
        }
        void Suwako10(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                {
                    int x=R(t*5*Sin(f*28)),lift=R(15*Math.Abs(Sin(f*45)));
                    Pond9(26,Cyan,64);
                    if(Journey)
                    {
                        int y=17-lift;
                        Figure(43,Pose.Sit,4,x,y-29);
                        NOval(x,y,23,12,NPine);NOval(x,y-1,22,11,NLeaf);NOval(x,y+5,16,7,NLime);
                        for(int s=-1;s<=1;s+=2)
                        {
                            int u=x+s*14;
                            Disk(u,y-8,8,NPine);Disk(u,y-8,7,NLime);
                            Disk(u,y-8,5,White);Disk(u+1,y-8,3,Velvet);Dot(u,y-9,White);
                            NOval(x+s*19,y+8,9,6,NPine);NOval(x+s*20,y+7,7,5,NLeaf);
                            for(int j=0;j<3;j++)Disk(x+s*(16+j*4),y+12,2,NLime);
                        }
                        Arc(x,y-3,7,5,15,165,Velvet);
                    }
                    Ripple(x,30,f%4,Mint,30);
                    break;
                }
                case Pose.Trick:
                {
                    int x=R(t*3*Sin(f*27)),u=Tw(1,8,20,51)-Tw(9,14,0,31);
                    int v=-Lift9(7,12,19),a=f*(f+13);
                    if(Journey)Figure(43,Pose.Walk,f%8,x,Float9);
                    for(int j=0;j<5;j++)
                        Arc(u,v,21-j,21-j,0,360,j is 0 or 4?Velvet:j==2?White:0x91b8ce);
                    for(int j=0;j<5;j++)
                    {
                        int b=a+72*j;
                        Arc(u,v,19,19,b,b+28,Gold);
                        Star(u+R(19*Cos(b)),v+R(19*Sin(b)),2,Cyan);
                    }
                    if(f is 8 or 9)NSparks(64,-8,7,7,Gold);
                    break;
                }
                case Pose.Treasure:
                {
                    int x=-31,y=-16+Float9;
                    NOval(x,y,21,16,Velvet);NOval(x,y,20,15,f<9?Lilac:Ice);
                    Disk(x+13,y+14,4,White);Disk(x+18,y+19,2,White);
                    if(f<9)
                    {
                        ScFrog(x,y);Line(x-10,y-7,x-4,y-5,Velvet);Line(x+10,y-7,x+4,y-5,Velvet);
                        Star(x+10,y-9,3,Gold);
                    }
                    else NightHeart(x,y,7,Rose);
                    if(f>=6 && f<=13)Figure(42,Pose.Look,f%3,Tw(6,9,55,38),0,true);
                    Star(-47+2*f,-37,2+f%3,Gold);
                    break;
                }
                case Pose.Skill:
                {
                    int x=-2*t,u=37+Float9,v=25-Lift9(5,14,29);
                    Pond9(24,Night,64);
                    NBeam(-66,21,79);NBeam(-59,25,63);
                    if(Journey)Figure(43,Pose.Sit,4,x,0);
                    Line(x+7,7,14,-16,NWood);Line(14,-16,u,-23,Gold);
                    Line(u,-23,u,v,White);
                    if(f is >=7 and <=12)
                    {
                        ScFrog(u,v+5);S7Surprise(x+13,-23,Gold);
                    }
                    else Disk(u,v,3,Red);
                    Ripple(u,27,f%7,Ice,23);
                    break;
                }
                case Pose.Flourish:
                    Pond9(18,NPine,65);
                    for(int j=0;j<7;j++)
                    {
                        int x=-55+j*18+Float9,y=20+j%2*11;
                        NOval(x,y,11,4,NLeaf);Arc(x,y,10,3,185,350,NLime);
                        int r=3+R(4*Math.Abs(Sin(15*f+j*25)));
                        LotusBud(x,y-r,r);Star(x,y-2*r-4-(j*7+f*3)%32,2+j%3,Gold);
                    }
                    for(int s=-1;s<=1;s+=2)
                    {
                        ScFrog(s*33,7-Lift9(2,13,17));NightHeart(s*33,-14-Lift9(2,13,17),4,Rose);
                    }
                    break;
            }
        }
    }
}
