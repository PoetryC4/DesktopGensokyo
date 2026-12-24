static partial class StageArt
{
    sealed partial class Ink
    {
        void Iku19(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(21+7*t),y=R(21*Sin(f*47+90*s));
                        Ribbon19(12*s,4,x,f*38+90*s,Red,Silk);
                        Bolt19(s*16,9,x,y);Bolt19(x,y,x-s*13,y-18);
                        Star(x,y,3+f%3,Cyan);
                    }
                    break;
                case Pose.Trick:
                {
                    int x=Swing19(1,7,14,24)-Swing19(0,3,7,14),hop=Lift9(5,10,14);
                    for(int i=0;i<4;i++)Line(-50-i,22+i,47+i,22+i,i==2?Cream:Red);
                    Figure(45,f<6?Pose.Think:Pose.Shock,Math.Min(2,hop/5),45+hop/2,-hop,true);
                    if(Journey)Figure(44,f>9?Pose.Look:Pose.Walk,f>9?f%3:f%8,x,0);
                    if(f is >=5 and <=10){Bolt19(x+6,-2,43,2-hop);NSparks(42,-6-hop,11,9,Cyan);}
                    if(f>=10)Say19(x-7,-33+Float9,"失礼了",Silk);
                    else Star(x+11,20,1+f%3,Ice);
                    break;
                }
                case Pose.Treasure:
                    Desk9(34,11,23);
                    TeaCup(30+Float9,5-Lift9(2,10,18));
                    Figure(41,f>8?Pose.Think:Pose.Look,f%3,-43,1);
                    if(f<=8)Say19(5,-34,"请用茶",Cream);
                    else {Say19(12,-35,"云也喝吗",Ice);ScWord(-42,-32+Float9,true,Gold);}
                    NSteam(32,-1-Lift9(2,10,18),8,White);
                    break;
                case Pose.Skill:
                {
                    int u=40+Float9;
                    Figure(45,f<9?Pose.Shock:Pose.Hum,f%3,43,0,true);
                    NCloud(u,-34,8,Night,Iris);Rain19(43,-27,21,13,50);
                    if(f>=4)Parasol9(Tw(4,11,16,43),-19-Lift9(4,11,6),5+Tw(4,8,0,19));
                    NCloud(-20,-30+Float9,5,Ice,Blue);
                    Line(-37,11,-37,-8,NCopper);JPinwheel(-37,-8,42*f,Red,10);
                    break;
                }
                case Pose.Flourish:
                {
                    int x=R(33*Sin(24*f)),y=-Lift9(1,14,12);
                    for(int i=0;i<6;i++)
                    {
                        int u=R(57*Cos(24*f+i*60)),v=R(23*Sin(f*24+i*60));
                        Star(u,v-10,2+i%3,i%2==0?Pink:Gold);Line(u,v-7,u,v-3,White);
                    }
                    NOval(0,21,60,10,Plum);Arc(0,21,59,9,f*17,235+f*17,Pink);
                    Ribbon19(-62,-6,62,f*30,Red,Silk);
                    if(Journey)Figure(44,Pose.Flourish,f%3,x,y,Cos(f*24)<0);
                    for(int s=-1;s<=1;s+=2)NCloud(s*48,19+Float9,10,Ice,Lilac);
                    break;
                }
            }
        }
        void Rock19(int x,int y,int r)
        {
            for(int i=-r;i<=r;i++)
            {
                int h=r-Math.Abs(i)/2;
                Line(x+i,y-h/2,x+i,y+h/2,Navy);
                Line(x+i,y-h/2,x+i,y-1,Math.Abs(i)<r*.4?Iris:Night);
                Dot(x+i,y-h/2,Lilac);Dot(x+i,y+i*i/(r*4),Gold);
            }
            for(int i=-1;i<=1;i++)JPaper(x+i*r/2,y+6,i);
        }
        void Tenshi19(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                {
                    int jump=Lift9(1,5,9);
                    NCloud(Float9,-34,3+t,0x514e77,Navy);
                    if(f>=5)Rain19(0,-28,20,24,52);
                    if(Journey)Figure(45,f<5?Pose.Launch:f<8?Pose.Land:Pose.Think,f%3,0,-jump);
                    if(f>4)for(int s=-1;s<=1;s+=2)
                    {
                        Ripple19(s*12,22,15);Drop19(s*(17+(f*3)%13),17+Float9,Blue);
                    }
                    if(f>=9)Bolt19(-11,-30,-31,-5);
                    break;
                }
                case Pose.Trick:
                {
                    int x=20+Tw(0,5,-11,12),y=Tw(1,4,6,-15)+Tw(4,6,0,19);
                    int quake=f>=6 && f<12?(f%2==0?3:-3):0;
                    if(Journey)Roll19(45,f<7?Pose.Trick:Pose.Shock,f%3,-Math.Abs(3*quake),quake,quake*5);
                    for(int j=0;j<25;j++)
                    {
                        int w=4-j/6;
                        Line(x-w,y+j,x+w,y+j,Red);Dot(x,y+j,Gold);Dot(x+w,y+j,Silk);
                    }
                    NBox(x-1,y-12,3,13,Velvet);NBox(x-9,y-1,19,4,Gold);
                    Gem(x,y,4,Red);Disk(x,y-13,3,Ruby);
                    for(int j=0;j<7;j++)
                    {
                        int u=x,v=y+23,a=46*j,w=Tw(5,9,0,33);
                        for(int i=1;i<=w;i+=3)
                        {
                            int k=x+R(i*Cos(a)),b=y+23+R(.36*i*Sin(a))+i%4;
                            Line(u,v,k,b,j%2==0?Gold:Red);u=k;v=b;
                        }
                    }
                    if(f>=6){Arc(x,28,20+(f-6)*2,6,0,360,Amber);Star(x,29,f%4+1,White);}
                    break;
                }
                case Pose.Treasure:
                {
                    int h=12+Float9;
                    NCloud(-10,h+5,14,White,0xbfe4ff);
                    if(Journey)Roll19(45,Pose.Sit,4+f%5,-14,h-17,-17);
                    int x=Tw(7,12,1,39),y=h-20-Lift9(7,12,19);
                    if(f<8)Peach19(x,y,8-f/2);else Disk(x,y,3,NCopper);
                    if(f>=7)Figure(44,Pose.Think,f%3,49,0,true);
                    if(f>10)ScWord(47,-30,false,Red);
                    else Drop19(-5,f*2-5,Silk);
                    break;
                }
                case Pose.Skill:
                    for(int s=-1;s<=1;s+=2)
                    {
                        NCloud(s*39,18,8,Ice,Lilac);
                        Line(s*45,17,s*45,-24,Gold);
                        NBox(s*45-9,-24,19,33,Wine);NBox(s*45-8,-23,17,31,Red);
                        Peach19(s*45,-6+Float9,4);
                        Star(s*55,-21+2*f,2,Gold);
                    }
                    Say19(0,-34+Float9,f<10?"比那名居天子":"听见没",Cream);
                    if(f>9)NSparks(0,1,25,15,Red);else ScCrown(0,-21);
                    break;
                case Pose.Flourish:
                {
                    int x=R(48*Sin(f*24)),y=-Lift9(1,14,17)+Float9;
                    for(int i=0;i<6;i++)NCloud(53-(17*i+5*f)%112,26+i%2*9,8,Ice,Blue);
                    Rock19(x,y+22,21);
                    if(Journey)Figure(45,Pose.Flourish,f%3,x,y-5,Cos(f*24)<0);
                    for(int i=1;i<=5;i++)Star(R(49*Sin((f-i)*24)),y+22+i,3-i/2,Red);
                    break;
                }
            }
        }
    }
}
