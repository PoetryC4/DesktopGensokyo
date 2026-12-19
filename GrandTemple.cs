static partial class StageArt
{
    sealed partial class Ink
    {
        void Mouse19(int x,int y,int step)
        {
            Arc(x-8,y-2,4,3,140,380,Pink);NOval(x,y,6,4,0xaaa2c8);
            Disk(x+3,y-4,3,Navy);Disk(x+3,y-4,2,Pink);Dot(x+4,y-1,Velvet);
            Dot(x+6,y,Rose);Line(x-3,y+4,x-3+step,y+4,Silk);Dot(x+2-step,y+4,Silk);
        }
        void Cheese19(int x,int y)
        {
            for(int i=0;i<15;i++)
            {
                int h=6-i/2;
                Line(x+i-7,y-h,x+i-7,y+5,Amber);Line(x+i-7,y-h,x+i-7,y+1,Gold);
            }
            Disk(x-4,y-1,2,NCopper);Disk(x+1,y+1,1,Amber);Dot(x-1,y+3,Cream);
        }
        void Nazrin19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    int x=39+R((16-f)*Sin(65*f)),y=Tw(3,9,-10,19);
                    for(int s=-1;s<=1;s+=2)
                    {
                        Line(8,s*3+4,x+s*6,y-5,Navy);Line(x+s*6,y-5,x,y,Gold);
                        Arc(x,y,9+4*s,9+4*s,f*40,120+f*40,Mint);
                    }
                    int v=21-Swing19(8,11,15,31);
                    Disk(39,v,5,Navy);Disk(39,v-1,4,Cyan);Disk(38,v-2,2,Ice);
                    if(f is >=3 and <9)Say19(-23,-34+Float9,f<6?"滴":"滴滴",Mint);
                    if(f>=11)Drop19(14,-33+f,Cyan);
                    break;
                }
                case Pose.Trick:
                {
                    for(int j=0;j<4;j++)
                    {
                        int x=-59+j*22+3*f+(j==0?-f*2:0),y=24+R(2*Sin(90*f+90*j));
                        Mouse19(x,y,1-2*((j+f)%2));
                        if(j==0)continue;
                        if(j==1)GoldCoin(x,y-13,6);
                        if(j==2){NBox(x-6,y-18,12,11,White);NBox(x-3,y-14,7,2,Red);}
                        if(j==3)Gem(x,y-13,6,Gold);
                    }
                    if(f>9)ScWord(-43,-3+Float9,false,Rose,2);
                    break;
                }
                case Pose.Treasure:
                {
                    if(f>=8)Figure(58,Pose.Look,f%3,Tw(8,13,51,32),Float9,true);
                    Say19(-15,-33+Float9,f<4?"工资呢":f<9?"休假呢":"欢迎光临",Cream);
                    Mouse19(-55+2*f,15,f%3-1);Cheese19(-33,22);
                    Line(10,3,26,13+Float9,Navy);Line(26,13+Float9,32,8+Float9,Gold);
                    break;
                }
                case Pose.Skill:
                {
                    int x=Tw(1,4,0,-32)+Tw(4,10,0,69)-Tw(11,14,0,37);
                    int y=Swing19(1,5,11,23)-Lift9(9,14,14);
                    if(Journey&&f is not (>=5 and <10))Roll19(54,p,f%3,x,y,Tw(2,5,0,155)-Tw(8,10,0,155));
                    if(f is >=5 and <10)Arc(x,19,7,17,168,351,Pink);
                    for(int j=-5;j<=5;j++)
                    {
                        int u=j*11,h=5+Math.Max(0,7-Math.Abs(u-x)/3);
                        NOval(u,27,9,h,j%2==0?NWood:NCopper);
                        Line(u-3,26-h,u+2,26-h,Gold);
                    }
                    NBox(-61,27,124,19,NWood);
                    if(f>=10)GoldCoin(x,y-23,6);
                    for(int j=0;j<5;j++)Disk(x-13+j*6,12-(f*3+j*5)%18,2,NCopper);
                    break;
                }
                case Pose.Flourish:
                {
                    int x=39;
                    NBox(x-20,-19,41,41,Navy);NBox(x-18,-17,37,36,Night);
                    for(int j=0;j<4;j++)Cheese19(x-8+j%2*16,-8+j/2*16);
                    int travel=Swing19(2,8,15,22),w=18-travel*3/4;
                    NOval(x+travel,0,w,20,Navy);NOval(x+travel,0,w-1,18,Blue);
                    for(int j=0;j<6;j++)
                    {
                        int d=f*27+j*60;
                        Line(x+travel,0,x+travel+R(w*.75*Cos(d)),R(12*Sin(d)),Ice);
                    }
                    Disk(x+travel,0,3,Gold);Mouse19(22+2*f,24,f%2);break;
                }
            }
        }

        // The flexible tongue is attached below the central eye. Sweep a chain
        // of shaded disks along its curling centreline, then add one highlight.
        void Umbrella19(int x,int y,int r,int length,int phase)
        {
            Line(x,y,x,y+23,NWood);Line(x+1,y,x+1,y+23,Gold);
            Arc(x+3,y+23,3,4,0,180,Gold);NBox(x-1,y-16,3,6,Navy);
            int ray=Math.Max(1,r);
            for(int i=-r;i<=r;i++)
            {
                int h=12-i*i*9/(ray*ray),edge=R(2*Cos(720*i/ray+phase));
                Line(x+i,y-h-1,x+i,y+4+edge,Plum);
                Line(x+i,y-h,x+i,y+2+edge,(i+2*r)*6/ray%2==0?Purple:0x8650bb);
                Dot(x+i,y-h,Lilac);
            }
            for(int j=0;j<length;j++)
            {
                double a=phase+j*6;
                int u=x+R(j*.62*Sin(a)),v=y+5+R(j*(.6+.4*Cos(a)));
                Disk(u,v,3,Ruby);Disk(u,v-1,2,Rose);Dot(u-1,v-2,Pink);
            }
            Disk(x,y-3,6,Plum);Disk(x,y-3,5,White);Disk(x+R(2*Sin(phase)),y-3,3,Red);Dot(x,y-4,Velvet);
        }
        void Kogasa19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    int x=-Swing19(1,5,14,12),y=Tw(1,5,18,0)-Lift9(2,8,14)+Tw(10,13,0,14);
                    int guest=44-Swing19(6,10,15,26);
                    Figure(56,Pose.Look,f%3,guest,0,true);
                    if(Journey)Figure(55,p,f%3,x,y);
                    Umbrella19(x-28,y-7,7+Swing19(1,6,14,14),Swing19(3,7,11,33),f*33);
                    NBox(-33,11,47,23,NWood);NBox(-32,13,45,19,NCopper);NBeam(-37,9,55);
                    NBox(-13,10,7,18,Gold);
                    if(f is >=4 and <=8)Say19(16,-33+Float9,"哇",Pink);
                    if(f>=9){if(f<13)Pat19(guest-10,3,x+8,y-19);Arc(22,23,f-6,3,0,90*(f-8),Gold);}
                    break;
                }
                case Pose.Trick:
                {
                    int x=-Swing19(1,4,10,31)+Swing19(6,11,14,29),y=-Lift9(5,11,13);
                    Ripple19(0,21,27);
                    if(f<12)Rain19(0,-48,65,27,74);
                    if(Journey)Figure(55,p,f%3,x,y);
                    Umbrella19(x-7,-27+y/2,23-Tw(11,15,0,15),10,f*28);
                    for(int i=0;i<4;i++)Drop19(x+19+i*3,12-(i*7+4*f)%27,Cyan);
                    break;
                }
                case Pose.Treasure:
                {
                    int shut=Swing19(2,5,15,31);
                    if(Journey)Figure(55,p,f%3,0,0);
                    int x=32-shut;
                    if(f>=4 && f<13)
                    {
                        NOval(x,-1,17,22,Plum);NOval(x,-2,15,21,Purple);
                        for(int j=-1;j<=1;j++)Line(x,-22,x+j*12,16,Lilac);
                        NBox(x-8,2,7,2,Rose);
                    }
                    Umbrella19(x,-6,18-shut/3,0,47*f);
                    if(f<=6)Say19(-19,-34+Float9,"好可爱",Pink);
                    else NightHeart(x+18,-34+Float9,4,Rose);
                    break;
                }
                case Pose.Skill:
                {
                    Umbrella19(37,-9,21,Swing19(0,8,12,36),f*32);
                    for(int i=0;i<6;i++)
                    {
                        int a=f*37+i*60;
                        Drop19(37+R(28*Cos(a)),-4+R(26*Sin(a)),Cyan);
                    }
                    if(f>9)Figure(54,Pose.Look,f%3,-Tw(10,15,49,31),Float9);
                    break;
                }
                case Pose.Flourish:
                {
                    int x=23,y=3;
                    for(int i=0;i<7;i++)
                    {
                        int a=f*18+51*i,u=x+R(30*Cos(a)),v=y+R(30*Sin(a));
                        Line(x,y,u,v,Ice);Arc(x,y,31,31,a,a+49,Spectrum[i]);
                        NOval(u,v,6,4,Spectrum[i]);Drop19(u,v+2+(f+i)%14,Ice);
                    }
                    Umbrella19(x,y,15,18,f*18);
                    if(Journey)Figure(55,p,f%3,-Tw(1,5,0,30)+Tw(11,14,0,30),-Lift9(4,11,11));
                    break;
                }
            }
        }

        void Unzan19(int x,int y,int r)
        {
            NCloud(x,y,r,Pink,0xde86b2);
            for(int s=-1;s<=1;s+=2)
            {
                NOval(x+s*r/2,y-r/3,2,1,Wine);
                Line(x+s*2,y-r/2,x+s*r,y-r,Purple);
                NOval(x+s*r/2,y+2,r/2,2,White);
                Arc(x+s*r,y,4,3,0,180,White);
                Disk(x+s*(r+3),y+5,4,Pink);
            }
            Disk(x,y,2,Rose);
        }
        void Fist19(int x,int y,bool thumb)
        {
            NOval(x,y,17,12,Ruby);NOval(x,y-1,16,11,0xee85b1);
            for(int j=0;j<4;j++)
            {
                int u=x-10+j*7,v=y-4+j%2;
                NOval(u,v,5,9,Ruby);NOval(u,v-1,4,8,Pink);
                Line(u-1,v-6,u+1,v-6,White);Dot(u,v+2,Rose);
            }
            if(thumb)
            {
                NOval(x-12,y-12,5,13,Ruby);NOval(x-12,y-13,4,11,Pink);
            }
            else
            {
                NOval(x+3,y+5,12,5,Ruby);NOval(x+3,y+4,11,4,Pink);
                Line(x+9,y+3,x+9,y+6,Rose);
            }
        }
        void Ichirin19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    int x=Tw(2,7,-12,42)-Tw(9,14,0,30);
                    Unzan19(-29,-21+Float9,12);
                    if(f<=7)NCloud(50,17,10,White,Lilac);
                    else for(int i=0;i<6;i++)
                    {
                        int a=i*60+f*12;
                        NCloud(37+R(24*Cos(a)),12+R(20*Sin(a)),4,White,Ice);
                    }
                    NCloud(x-12,1,9,Pink,Rose);Fist19(x,-10+Swing19(3,7,13,19),f>=11);
                    if(Journey)Figure(56,p,f%3,-Swing19(1,5,14,37),4);
                    if(f is >=4 and <=9)Say19(21,-36+Float9,"南无",Cream);
                    break;
                }
                case Pose.Trick:
                {
                    int y=-Swing19(1,6,14,19)+Lift9(8,12,16);
                    // The seated costume already carries Unzan's face over
                    // her shoulder. One open cloud hand supports her weight.
                    int grip=f is 9 or 10?5:11;
                    NCloud(-34,y+23,grip,Pink,Rose);
                    NOval(-6,y+23,grip*2,9,Ruby);NOval(-6,y+22,grip*2,8,Rose);
                    for(int j=0;j<4;j++)
                    {
                        int u=grip+j*4,v=y+16+j*3+R(2*Sin(48*f+j*35));
                        NOval(u,v,grip+1,4,Ruby);NOval(u,v-1,grip,3,Pink);
                        Line(u+grip-4,v-2,u+grip-2,v-2,White);
                    }
                    NOval(-17,y+14,6,9,Ruby);NOval(-16,y+14,5,8,Pink);
                    if(Journey)Figure(56,Pose.Sit,5+f%3,0,y);
                    if(f<9)S7Sleep(14,y-9);
                    else ScWord(19,-20+Float9,false,Gold,2);
                    S7Butterfly(25+2*f,14+Float9,Gold,f);
                    break;
                }
                case Pose.Treasure:
                {
                    int r=21+Open9*2;
                    for(int i=0;i<12;i++)
                    {
                        int a=i*30+f*6;
                        Gem(R(r*Cos(a)),R(r*Sin(a)),4,i%2==0?Gold:Cream);
                    }
                    Arc(0,0,r-5,r-5,0,360,Gold);
                    Unzan19(-39,-10,10);Figure(51,Pose.Think,f%3,44,0,true);
                    if(Journey)Figure(56,p,f%3,0,-Float9);
                    for(int s=-1;s<=1;s+=2)NOval(-39+s*(10-Open9),12,4,10,Pink);
                    if(f<8)ScSmoke(44,-30,8-f,NCoal);else NightHeart(44,-30+Float9,5,Pink);
                    break;
                }
                case Pose.Skill:
                {
                    int spread=Swing19(3,7,13,28);
                    if(f is <5 or >10)Unzan19(-39,-8+Float9,f<5?13:9);
                    for(int i=0;i<8;i++)
                    {
                        int a=45*i+17*f;
                        NCloud(-38+R(spread*.8*Cos(a)),8+R(spread*Sin(a)),4,Pink,Rose);
                    }
                    Drop19(-44+f,8+f,Cyan);
                    if(f is >=4 and <=9)ScWord(18,-31+Float9,false,Gold,2);
                    break;
                }
                case Pose.Flourish:
                {
                    Arc(0,20,57,13,0,360,Gold);Arc(0,20,57,15,0,360,Cream);
                    Star(-44+6*f,34,3,White);
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(36-Swing19(1,6,11,18));
                        Unzan19(x,-23+Float9,9);Fist19(x,1+s*Float9,false);
                        NCloud(s*37,25,9,Ice,Lilac);
                    }
                    if(Journey)Figure(56,p,f%3,0,10-Lift9(4,10,18));
                    break;
                }
            }
        }
    }
}
