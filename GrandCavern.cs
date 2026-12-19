static partial class StageArt
{
    sealed partial class Ink
    {
        void Tub19(int x,int y,int r)
        {
            NOval(x,y,r,4,Gold);NOval(x,y,r-2,3,NWood);
            for(int i=-r;i<=r;i++)
            {
                int h=3-i*i*3/(r*r);
                Line(x+i,y+h,x+i,y+r+h,i%5==0?NWood:i%5==1?Gold:NCopper);
                Dot(x+i,y+h+3,White);Dot(x+i,y+r+h-3,Ice);
            }
            Arc(x,y,r,r,180,360,Gold);
        }
        void Kisume19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    int h=Tw(1,6,11,-7)-Lift9(7,12,16)+Tw(10,14,0,13);
                    Line(-65,-46,-6,-51+Float9,NWood);Line(-6,-51+Float9,0,h-17,Ice);
                    if(Journey)Figure(46,Pose.Special,f%3,0,h);
                    NBeam(-38,6,76);NBox(-36,10,72,25,NWood);
                    for(int i=0;i<4;i++)for(int j=0;j<5;j++)
                        NBox(-35+14*j,10+i*6,13,5,(i+j)%2==0?Iris:Night);
                    if(f is >=8 and <13)Say19(34,-38+Float9,"哇",Cream);
                    break;
                }
                case Pose.Trick:
                {
                    int x=Tw(1,4,0,-46)+Tw(4,11,0,86)-Tw(11,14,0,40);
                    for(int i=0;i<5;i++)NBeam(-54+17*i,20+2*i,18);
                    if(Journey)Roll19(46,Pose.Trick,f%3,x,-Lift9(3,11,12),Tw(3,11,0,540)+Tw(12,14,0,180));
                    if(f>=10)for(int s=-1;s<=1;s+=2)
                    {
                        Line(x+s*4,-17,x+s*(7+Float9),-28+s*Float9,Silk);
                        Disk(x+s*(7+Float9),-28+s*Float9,3,Ruby);
                    }
                    for(int j=1;j<=4;j++)Disk(x-j*5,15+j-f%3,j%3+1,Cream);
                    break;
                }
                case Pose.Treasure:
                {
                    int x=Tw(0,4,16,53)-Tw(7,14,0,53),y=22-Tw(7,14,0,49);
                    Line(10,3,x,-30+Float9,NCopper);Line(x,-30+Float9,x,y-3,Ice);
                    Arc(x+3,y-5,3,4,0,180,White);
                    Star(f<7?53:x,y,6+f%3,Gold);
                    if(f>=9)Figure(1,Pose.Think,f%3,-43,0);
                    break;
                }
                case Pose.Skill:
                {
                    Figure(55,Pose.Think,f%3,Tw(3,10,52,29),0,true);
                    int x=Swing19(5,11,14,-22);
                    if(Journey && f<10)Figure(46,Pose.Shock,f%3,x,-Lift9(2,7,19));
                    if(f>=10)Tub19(x,2,16);
                    NOval(x,Tw(7,11,-37,2)+Float9,16,4,Gold);
                    if(f>5)ScWord(x,-29+Float9,true,Rose,2);
                    break;
                }
                case Pose.Flourish:
                    Arc(0,25,52,12,0,360,Gold);Arc(0,27,52,12,0,360,NWood);
                    for(int i=0;i<10;i++)
                    {
                        int u=R(48*Cos(i*36+f*8)),v=R(25*Sin(i*36+f*8));
                        Star(u,v-12,2+i%4,Gold);Dot(u,26+v/4,Ice);
                    }
                    NMoon(38,-22+Float9,10);break;
            }
        }
        void Web19(int x,int y,int r,int tilt)
        {
            for(int k=0;k<10;k++)
            {
                int a=36*k+tilt;
                Line(x,y,x+R(r*Cos(a)),y+R(r*Sin(a)),Ice);
                for(int i=4;i<r;i+=5)
                {
                    int u=x+R(i*Cos(a)),v=y+R(i*Sin(a));
                    Line(u,v,x+R(i*Cos(a+36)),y+R(i*Sin(a+36)),Cyan);
                    if((k+i+f)%6==0)Star(u,v,1,White);
                }
            }
        }
        void Yamame19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                    Line(9,1,44,-9,White);Web19(44,-9,7+Tw(0,11,0,18),Float9);
                    if(f>7)Say19(34,22+Float9,"欢迎光临",Cream);
                    break;
                case Pose.Trick:
                {
                    int x=R(43*Sin(45*f)),y=-R(18*Math.Abs(Sin(45*f)));
                    if(f<11)for(int s=-1;s<=1;s+=2)Line(0,-51,x+s*15,y+11,White);
                    else Line(0,-51,-f,-9+Float9,Ice);
                    if(Journey)Roll19(47,Pose.Sit,4+f%5,x,y,Tw(10,14,0,360));
                    Web19(-55,-35,13,f*3);break;
                }
                case Pose.Treasure:
                {
                    int h=Tw(2,13,0,4);
                    for(int k=0;k<=h;k++)for(int j=0;j<3;j++)
                    {
                        int x=22+j*12-k%2*3,y=24-k*7;
                        NBox(x,y,11,6,Iris);NBox(x,y,10,4,0xb6afcf);
                    }
                    int b=19-h*7-Lift9(1,12,10);
                    Line(7,2,29,b,NCopper);NBox(24,b-4,14,7,Navy);NBox(26,b-3,12,3,Ice);
                    Star(26,b+3,1+f%3,Gold);Line(-63,21,-28,21,Ice);Line(-63,22,-28,22,Gold);
                    Tub19(-44,7,11);Line(-46,-4,-53+f,-17,NCopper);Disk(-53+f,-17,3,Cyan);
                    break;
                }
                case Pose.Skill:
                {
                    int x=Tw(1,9,29,53);
                    Figure(0,Pose.Shock,f%3,x,0,true);
                    NBox(x-7,-5,14,6,Ice);Line(x-6,-2,x+6,-2,White);
                    if(Journey)Figure(47,f<7?Pose.Wave:Pose.Sit,f<7?f%3:4+f%4,-8,0);
                    Web19(-45,0,Tw(4,14,3,24),f);
                    if(f>=10)Say19(-43,-4,"唉",Silk);break;
                }
                case Pose.Flourish:
                    for(int i=0;i<11;i++)
                    {
                        int x=22+4*i;
                        Line(x,-26+i*2,x+Float9,18,Ice);
                        Disk(x,18,2,Gold);
                        if((f+i)%6==0){Disk(x,-11+Float9,3,Rose);Line(x+3,-11+Float9,x+3,-24+Float9,Rose);}
                    }
                    Line(20,-27,64,-5,Gold);Line(20,19,64,19,Gold);
                    Web19(-41,2,21,f*4);break;
            }
        }
        void Acid19(int x,int y)
        {
            for(int i=0;i<7;i++)
            {
                int k=(3*f+7*i)%33,u=x+R(7*Sin(i*61+k*8)),v=y-k;
                Disk(u,v,1+i%4,NLeaf);Dot(u-1,v-1,NLime);
            }
        }
        void Parsee19(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                {
                    Figure(36,Pose.Hum,f%3,12,0);Figure(37,Pose.Hum,f%3,48,0,true);
                    NightHeart(30,-30+Float9,5,Rose);
                    int x=Swing19(1,6,14,-37);
                    if(Journey)Figure(48,f<10?Pose.Think:Pose.Sit,f<10?f%3:4+f%4,x,10-Lift9(4,11,9));
                    NBeam(-63,12,54);NBeam(-64,24,128);
                    NBox(-62,-39,46,8,NPine);NBox(-60,-37,1+Tw(0,11,0,41),4,NLime);
                    Acid19(-58,19);break;
                }
                case Pose.Trick:
                    Pond9(21,NLeaf,46+t*3);
                    for(int s=-1;s<=1;s+=2)Acid19(26*s,11);
                    for(int i=0;i<13;i++)
                    {
                        int y=-2+i,x=3+R(Sin(i*30+f*56)*2);
                        Line(x-i/2,y,x+i/2,y,i%4==0?Lilac:Silk);
                    }
                    NCloud(Float9,-29,7,Velvet,Plum);break;
                case Pose.Treasure:
                    if(Journey)Figure(48,Pose.Sit,4+f%5,-14,0);
                    for(int i=0;i<3;i++)
                        Arc(30,18,17+i*3,5+i*2,0,Math.Max(1,Tw(0,9,0,360)-Tw(10,15,0,360)),NLime);
                    Line(0,7,30+R(20*Cos(f*44)),18+R(7*Sin(f*44)),NWood);
                    if(f>9)Say19(23,-21+Float9,"算了",Mint);
                    break;
                case Pose.Skill:
                    NMoon(-42,-29,13);Pond9(27,Night,59);
                    if(Journey)Figure(48,Pose.Sit,4+f%5,-7,0);
                    NSake(-26,5-Lift9(1,10,16),12,White);
                    Figure(49,Pose.Wave,f%3,Tw(4,11,56,39),0,true);
                    DNDango(Tw(6,13,45,13),9+Float9);
                    if(f>11)Say19(13,-30,"谢了",Silk);break;
                case Pose.Flourish:
                {
                    int x=R(31*Sin(f*12));
                    Pond9(19,NLeaf,59);
                    if(Journey)
                    {
                        Figure(48,Pose.Flourish,f%3,-x,Float9);
                        Roll19(48,Pose.Flourish,f%3,x,0,0,true,NLime);
                    }
                    for(int s=-1;s<=1;s+=2)Acid19(s*(33+x/2),10);
                    break;
                }
            }
        }
    }
}
