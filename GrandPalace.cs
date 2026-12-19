static partial class StageArt
{
    sealed partial class Ink
    {
        void Yuugi19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    int shake=f is >=5 and <12 ? (f%2==0?1:-1)*(13-f)/2 : 0;
                    int x=Swing19(1,5,14,-17)+shake;
                    if(Journey)Roll19(49,p,f%3,x,shake,Swing19(1,4,7,-20)+Swing19(4,6,11,22));
                    Desk9(26+shake,13+shake,33);
                    int fist=7-Swing19(1,4,6,28)+shake;
                    Line(x+9,5,5,fist,Cream);Disk(5,fist,5,Amber);Disk(5,fist-1,4,Cream);
                    if(f<8)NSake(30+shake,6-Lift9(5,10,28),7,Cream);
                    else
                    {
                        NOval(32,12+shake,Math.Min(17,2*f-13),2,Ice);
                        NBox(33+shake,2+shake,9,10,Ruby);NBox(41+shake,0+shake,2,13,Gold);
                        if(f>=10)Say19(-19,-33+Float9,"哈哈",Cream);
                    }
                    for(int i=0;i<3;i++)NBox(i*10+15+Tw(4,13,0,14),7-Lift9(4+i,13+i,22+i*6)+i+f%2,6,3,Silk);
                    break;
                }
                case Pose.Trick:
                {
                    Desk9(37,18,26);
                    int y=2-Swing19(1,6,12,11),x=33-Swing19(1,6,12,26);
                    NSake(x,y,23,Cream);
                    if(f is >=5 and <=11)
                    {
                        for(int i=0;i<3;i++)Drop19(4+i*4,y+7+(f*4+7*i)%25,Ice);
                        NSteam(x+14,y-2,14,Ice);
                    }
                    if(f>=12)
                    {
                        Line(x-4,y+7,x,y+10,Wine);Line(x,y+10,x-2,y+12,Wine);
                        Line(x-2,y+12,x+1,y+14,Wine);
                        ScWord(51,-9-f%3,false,Rose,2);
                    }
                    Arc(x,y,27,7,f*23,f*23+55,Gold);
                    break;
                }
                case Pose.Treasure:
                {
                    int x=Tw(0,3,0,-40)+Tw(3,5,0,28)+Tw(5,7,0,29)+Tw(7,9,0,31)-Tw(10,14,0,48);
                    NBox(66,-27,3,54,NCopper);NBeam(-64,22,133);
                    for(int j=0;j<3;j++)if(f>=3+j*2)Ghost9(-40+j*29,13-(f-j)%6,f+j*3);
                    if(Journey)Roll19(49,p,f%3,x,-Lift9(3,5,7)-Lift9(5,7,8)-Lift9(7,9,10),Swing19(3,8,9,22)-Swing19(9,10,13,32));
                    for(int j=0;j<8;j++)
                    {
                        int u=-49+(j*17+Tw(4,13,0,74)+f)%106;
                        NBox(u,18-Lift9(3,15,10+4*j)+j%4,5,2,j%2==0?Amber:Cream);
                    }
                    if(f>=9)NSparks(54,-21,8+f%5,6,Gold);
                    break;
                }
                case Pose.Skill:
                {
                    if(f<10)Figure(22,f>5?Pose.Walk:Pose.Look,f%3,Tw(4,10,37,52),Float9,f<6);
                    if(f<6)Say19(-28,-34+Float9,"比比看",Cream);
                    else if(f<10)ScWord(42,-30+Float9,false,Gold);
                    else Say19(-25,-34+Float9,"加油",Cream);
                    Desk9(0,18,25);
                    int x=f<7?11:R(Sin(f*103)*10),y=3+Math.Abs(x)/2;
                    for(int s=-1;s<=1;s+=2)
                    {
                        for(int j=-2;j<=2;j++)Line(s*12+j,16,x+s*2+j,y,j==2?Amber:Cream);
                        Disk(x+s*2,y,4,Rose);Disk(x+s*2,y-1,3,Cream);
                        NBox(12*s-3,13,7,3,Gold);
                    }
                    Star(-29,6+f,3,Gold);
                    break;
                }
                case Pose.Flourish:
                {
                    int x=R(38*Sin(f*24)),y=6-x*x/180;
                    for(int s=-1;s<=1;s+=2)NBox(s*61-2,14,5,28,NWood);
                    Line(-61,15,x,22+y,Gold);Line(x,22+y,61,15,Gold);
                    if(Journey)Roll19(49,p,f%3,x,y,R(15*Cos(f*48)));
                    NSake(x+R(6*Cos(f*48)),y-33,16,Ice);
                    for(int i=0;i<3;i++)Drop19(x+18+i*3,y-29+(i*9+f*5)%33,Cyan);
                    break;
                }
            }
        }
        // The glint follows a continuous strand from the notch, over the
        // two lobes and back. Return the point where the free end attaches.
        (int X,int Y) HeartLead(int x,int y,int radius,int shade,int strand,int glint,int phase)
        {
            (int X,int Y) At(int a)
            {
                double s=Sin(a);
                return (x+R(radius*s*s*s),y-R(radius*(13*Cos(a)-5*Cos(2*a)-2*Cos(3*a)-Cos(4*a))/16));
            }
            for(int k=1;k>=0;k--)
            {
                var last=At(0);
                for(int a=4;a<=360;a+=4)
                {
                    var p=At(a);
                    Line(last.X,last.Y+k,p.X,p.Y+k,k==1?shade:strand);
                    last=p;
                }
            }
            var mark=At(phase);
            Star(mark.X,mark.Y,1,glint);
            return At(180);
        }
        void Mind19(int x,int y,int size)
        {
            int d=x<0?-1:1;
            var tip=HeartLead(x+d*17,y-5+Float9,9,Ruby,Rose,Cream,f*25);
            PSpringStroke(Ruby,tip.X,tip.Y,x+d*13,y+9,x+d*8,y+9,x,y+3);
            PSpringStroke(Rose,tip.X,tip.Y-1,x+d*13,y+8,x+d*8,y+8,x,y+2);
            Disk(x,y,8,Ruby);Disk(x,y-1,7,Rose);
            if(size==0){Arc(x,y,5,2,0,180,Wine);return;}
            NOval(x,y,6,size,Cream);Disk(x+R(Cos(f*45)*2),y,Math.Min(4,size),Wine);Dot(x-1,y-1,White);
        }
        void Pat19(int u,int v,int x,int y)
        {
            for(int i=-2;i<=2;i++)Line(u,v+i,x,y+i,i==2?Gold:Silk);
            NOval(x,y,5,3,Rose);NOval(x,y-1,5,2,Cream);
        }
        void Satori19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    Figure(19,f<9?Pose.Look:Pose.Shock,f%3,42,-Lift9(9,13,6),true);
                    Mind19(-22,1+Float9,Math.Min(5,Open9));
                    for(int i=0;i<6;i++)Disk(-20+i*10,-9-3*i-(f+i)%4,1+i/3,Pink);
                    if(f is >=4 and <=11)Say19(40,-38+Float9,"好饿",Cream);
                    if(f>=10)ScWord(59,-22-f%4,false,Rose);
                    break;
                }
                case Pose.Trick:
                {
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(52-Swing19(0,6,15,24));
                        Figure(s<0?51:52,f<5?Pose.Walk:Pose.Sit,f<5?f%8:5+f%3,x,5,s>0);
                        if(f>=(s<0?4:8)&&f<13)
                        {
                            Pat19(s*10,3,x,-11+Float9);NightHeart(x,-24-f%5,4,Rose);
                        }
                    }
                    NSparks(0,11,5+f%3,4,Gold);
                    break;
                }
                case Pose.Treasure:
                {
                    NBox(-58,-32,35,45,Navy);NBox(-56,-30,31,41,Night);
                    NMoon(-47,-20,6);Rain19(-40,-28,13,11,30);
                    NBeam(-59,-9,37);NBeam(-61,10,41);NBox(-42,-31,3,43,NWood);
                    int x=-Tw(6,14,0,16);
                    if(f<10)Figure(54,f<6?Pose.Look:Pose.Dash,f%3,Tw(5,10,31,53),0,f<6);
                    if(f is >=5 and <10)ScWord(44,-26-f%4,false,Gold);
                    if(Journey)Roll19(50,p,f%3,x,Tw(8,12,0,5),-Swing19(8,12,15,12));
                    Mind19(x+19,4,Math.Max(0,5-Math.Abs(f-5)));
                    break;
                }
                case Pose.Skill:
                {
                    Figure(51,Pose.Sit,5+f%3,42,5,true);
                    if(f>=5)Figure(53,Pose.Wave,f%3,Tw(5,10,-50,-20),-Lift9(6,11,9));
                    if(Journey)Roll19(50,p,f%3,0,-Lift9(8,12,6),Swing19(8,10,13,13));
                    Desk9(18,19,35);DNDango(31,16);
                    TeaCup(8+Swing19(7,10,13,13),11-Lift9(7,14,20));
                    TeaCup(42,13);
                    if(f>=8)for(int j=0;j<4;j++)Drop19(24+j*3,-7-Lift9(8,15,4*j)+f,NCopper);
                    NSteam(44,10,12+f%4,White);
                    break;
                }
                case Pose.Flourish:
                {
                    Desk9(36,18,22);
                    NBox(22,9,28,9,NCopper);NOval(34,8,14,4,Velvet);
                    NOval(34,8,5,2,Rose);Dot(34+R(9*Cos(54*f)),8+R(3*Sin(54*f)),Gold);
                    Arc(51,-3,6,13,-90,90,Gold);
                    for(int j=0;j<18;j++)
                    {
                        int h=2+j*j/32;
                        Line(52-j,-16-h,52-j,-16+h,j%5==0?Gold:Amber);
                    }
                    NOval(34,-16,5,12,Gold);NOval(34,-16,4,10,NWood);
                    for(int i=0;i<4;i++)
                    {
                        int d=(f*6+i*20)%78;
                        NightHeart(27-d,-18-Math.Min(18,d)+R(6*Sin(d*24)),4+i%2,i%2==0?Rose:Pink);
                    }
                    break;
                }
            }
        }

        void Wagon19(int x,int y,bool tip)
        {
            if(tip)
            {
                NBox(x-4,y-10,11,28,NWood);NBox(x-2,y-9,9,26,NCopper);
                NBeam(x-5,y+17,14);
            }
            else
            {
                Line(x-27,y-7,x-10,y+3,NWood);NBox(x-13,y-5,27,12,NCopper);
                NBeam(x-15,y-7,31);NBeam(x-13,y+4,27);
            }
            for(int j=-1;j<=1;j+=2)
            {
                int u=tip?x-6:x+j*9,v=tip?y+3+j*9:y+8;
                Disk(u,v,5,Navy);Disk(u,v,4,Gold);Disk(u,v,3,NWood);
                Line(u-R(4*Cos(f*60)),v-R(4*Sin(f*60)),u+R(4*Cos(f*60)),v+R(4*Sin(f*60)),Cream);
            }
        }
        void Orin19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    int x=-Swing19(0,3,8,36)+Swing19(5,8,14,15);
                    if(Journey)Roll19(51,p,f%3,x,-Lift9(7,12,15),Swing19(5,7,11,23));
                    bool tip=f is >=7 and <=11;
                    for(int i=0;i<3;i++)
                    {
                        int u=x+32+(i-1)*(8+Swing19(6,9,13,10));
                        if(i!=1)Ghost9(u,-4-Lift9(5+i,12+i,22),f+i);
                        else Star(u,-6-Lift9(7,13,38),5,Gold);
                    }
                    Wagon19(x+32,10,tip);break;
                }
                case Pose.Trick:
                {
                    if(f>9)Figure(53,Pose.Look,f%3,-Tw(9,15,52,29),Float9);
                    Wagon19(-32,6,false);
                    int x=Tw(1,6,64,29)-Tw(6,12,0,61),y=20-Lift9(6,12,52)-Tw(8,12,0,26);
                    Line(11,4,x-2,y-5,Ice);Line(13,4,x+2,y-5,Cyan);
                    Arc(x,y,6,6,158,382,Gold);Star(x,y,5,Gold);
                    if(f>11)ScWord(20,-24-f%5,true,Gold);
                    GoldCoin(47,18,4);break;
                }
                case Pose.Treasure:
                {
                    for(int j=0;j<4;j++)
                    {
                        if(f<6)NBeam(31,7+j*4,24);
                        else NOval(42,22,12,2,NCoal);
                    }
                    if(f<=8)for(int j=0;j<5;j++)
                    {
                        int k=Math.Max(0,f-j);
                        Ghost9(6+7*k,-2+k+j,f+j);
                    }
                    if(Journey)Roll19(51,p,f%3,0,-Lift9(7,14,7),Tw(7,14,0,720));
                    if(f>=6)
                    {
                        int a=Tw(7,14,0,720);
                        Ghost9(R(-19*Cos(a)),R(-19*Sin(a)),f);
                        Say19(-37,-31+Float9,"喵",Silk);
                    }
                    break;
                }
                case Pose.Skill:
                {
                    int x=Swing19(1,7,15,18),h=R(2*Sin(85*f));
                    Figure(50,Pose.Wave,f%3,37,0,true);
                    if(Journey)Roll19(51,p,f%3,x,h,12+h*4);
                    if(f>=6)
                    {
                        Pat19(29,3,x,-18+h);
                        NightHeart(x-8,-29-f%7,5,Rose);
                    }
                    for(int j=0;j<3;j++)Arc(x-19,1,3+j*3,5+j*3,138+h*4,221+h*4,Gold);
                    break;
                }
                case Pose.Flourish:
                {
                    int x=R(34*Sin(f*24)),y=R(8*Cos(f*24));
                    Arc(0,9,60,19,0,360,NWood);Arc(0,9,60,24,0,360,Gold);
                    for(int a=0;a<360;a+=12)Line(R(59*Cos(a)),9+R(19*Sin(a)),R(65*Cos(a)),9+R(25*Sin(a)),NCopper);
                    if(Journey)Figure(51,p,f%3,x,y-9);
                    Wagon19(x,y+3,false);
                    for(int j=1;j<=4;j++)
                    {
                        int a=f*24-j*26;
                        Ghost9(R(40*Sin(a)),R(10*Cos(a))+j*4,f+j);
                    }
                    NSteam(x+14,y,20+f%9,Ice);
                    break;
                }
            }
        }
    }
}
