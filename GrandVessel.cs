static partial class StageArt
{
    sealed partial class Ink
    {
        void Anchor19(int x,int y)
        {
            Disk(x,y-16,6,Navy);Disk(x,y-16,4,Ice);Disk(x,y-16,2,Blue);
            NBox(x-3,y-12,7,29,Navy);NBox(x-1,y-12,3,28,Blue);NBox(x-10,y-10,21,4,Ice);
            for(int i=0;i<5;i++)Arc(x,y,17-i,17-i,10,170,i==2?Ice:i==1?Blue:Navy);
            for(int s=-1;s<=1;s+=2)for(int j=0;j<9;j++)
            {
                int u=x+s*15;
                Line(u-j/2,y+j-2,u+j/2,y+j-2,j==8?Navy:Blue);Dot(u-j/2,y+j-2,Ice);
            }
        }
        void Vessel19(int x,int y,int r)
        {
            for(int i=-r;i<=r;i++)
            {
                int h=(r*r-i*i)/(r*3),u=x+i,v=y-i*i/(r*5);
                for(int j=1;j<=h;j++)
                    if((i+j+f)%2==0)Dot(u,v+j,j%4==1?Ice:Blue);
                Dot(u,v,White);Dot(u,v+1,Mint);Dot(u,v+h,Cyan);
                if(i%10==0 && h>6)Disk(u,v+4,2,Gold);
            }
            Line(x-r/2,y-2,x-r/2,y-33,Ice);
            for(int k=0;k<15;k++)Line(x-r/2-k,y-31+k/3,x-r/2-k,y-22-k/3+Float9,Mint);
        }
        void Spray19(int x,int y,int phase,int size)
        {
            for(int j=0;j<11;j++)
            {
                int a=188+j*14;
                Drop19(x+R(size*Cos(a)),y+R((size+3*Sin(j*43+phase))*Sin(a)),j%3==1?Ice:Cyan);
            }
        }
        void Murasa19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    int x=Tw(1,6,22,42)-Tw(9,14,0,18),y=Tw(0,4,4,-25)+Tw(4,7,0,31)-Tw(10,15,0,11);
                    NBeam(11,24,57);
                    for(int j=0;j<10;j++)
                    {
                        int a=f*25+j*21;
                        int u=10+(x-10)*j/9,v=(y-16)*j/9;
                        if(f>9){u=R(19*Cos(a));v=8+R(9*Sin(2*a));}
                        Arc(u,v,j%2==0?3:2,2,0,360,j%2==0?Ice:Blue);
                    }
                    Anchor19(x,y);
                    if(f is >=7 and <12)
                    {
                        Spray19(40,22,f,(f-6)*6);
                        Line(42,23,35,29,Navy);Line(35,29,40,31,Navy);Line(40,31,33,39,Navy);
                    }
                    break;
                }
                case Pose.Trick:
                case Pose.Skill:
                {
                    bool cruise=p==Pose.Trick;
                    int x=cruise?-Swing19(0,3,8,32)+Swing19(6,10,14,32):-16,y=Float9;
                    for(int j=0;j<4;j++)Arc(0,23+j*4,50+(j+f)%12,2,0,360,j%2==0?Ice:Blue);
                    if(cruise)
                    {
                        for(int i=0;i<3;i++)NBox(-57+(f*8+41*i)%114,23+i*5,8,3,Cream);
                        if(f>=10)NSparks(58,-8,9,6,Gold);
                    }
                    else
                    {
                        NLeafBoat(60-2*f,19,8);
                        if(f>6)Say19(11,-35+Float9,"有船迷路吗",Ice);
                    }
                    if(Journey)Figure(57,p,f%3,x,y,cruise&&f>=11);
                    Vessel19(x,y+14,36);
                    if(!cruise)Pat19(x+10,y+2,x+9,y-11);
                    break;
                }
                case Pose.Treasure:
                {
                    int rise=Lift9(4,10,15);
                    Figure(55,Pose.Shock,f%3,43,-rise,true);
                    if(f>=8)Figure(59,Pose.Look,f%3,Tw(8,12,-52,-31),0);
                    if(f<=9)Spray19(17+3*f,18,f,5+rise+f);
                    else Say19(0,-31+Float9,"对不起",Cream);
                    Ripple19(38,21,25);NSake(19,9+Float9,8,Cyan);break;
                }
                case Pose.Flourish:
                {
                    int x=39;
                    for(int i=0;i<2;i++)Arc(x,2,27-i,28-i,-70,250,i==0?Cyan:Ice);
                    for(int s=-1;s<=1;s+=2)Line(x+9*s,-24,x+9*s,-39,Ice);
                    NBeam(x-12,-40,25);
                    NOval(x,12,23,5,Blue);NOval(x,11,22,4,Cyan);
                    NLeafBoat(x+Float9,8,14);
                    for(int i=0;i<5;i++)Star(x-17+7*i,4-(i*13+f*4)%21,2+i%2,Gold);
                    break;
                }
            }
        }
        void Pagoda19(int x,int y)
        {
            NBox(x-5,y-7,11,16,Amber);NBox(x-2,y-7,5,16,Cream);
            NBox(x-1,y-16,3,10,Gold);
            for(int j=-1;j<=1;j++)
            {
                int v=y+8*j;
                for(int i=-9;i<=9;i++)
                {
                    int h=Math.Abs(i)/3;
                    Line(x+i,v+h-2,x+i,v+2,Amber);Dot(x+i,v+h-2,Gold);Dot(x+i,v+3,NWood);
                }
                Gem(x,v,3,j==0?Red:Gold);
            }
            Disk(x,y-16,2,Red);Dot(x-1,y-17,Cream);
        }
        void Tail19(int x,int y,int reach,int angle)
        {
            for(int j=0;j<reach;j++)
            {
                int u=x+j,v=y+R(j*.56*Sin(angle+6*j));
                Disk(u,v,3,(j/6)%2==0?NCopper:Velvet);
                Disk(u,v-1,2,(j/6)%2==0?Gold:NCoal);
            }
        }
        void Tiger19(int x,int y)
        {
            for(int s=-1;s<=1;s+=2)
            {
                Disk(x+s*18,y-13,7,Amber);Disk(x+s*18,y-13,4,Ruby);
            }
            NOval(x,y,23,20,Amber);NOval(x,y,21,19,Gold);
            for(int s=-1;s<=1;s+=2)
            {
                NOval(x+s*7,y+9,9,6,Cream);NOval(x+s*8,y-1,5,3,White);
                Disk(x+s*7,y-1,3,Velvet);Line(x+s*3,y-3,x+s*14,y-7,NCoal);
                for(int j=0;j<3;j++)Line(x+s*20,y-7+j*6,x+s*14,y-4+j*5,NCoal);
            }
            for(int j=0;j<3;j++)NBox(x-5,y-15+4*j,11,2,NCoal);
            NBox(x-1,y-15,3,10,NCoal);NOval(x,y+6,4,3,Navy);
            for(int s=-1;s<=1;s+=2)Arc(x+s*4,y+8,4,3,0,180,Wine);
        }
        void Shou19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    int y=Tw(0,5,9,-9)+Tw(9,15,0,15);
                    Pagoda19(22,y);Star(22,y-16,2+f%4,White);
                    if(f is >=5 and <=10)
                    {
                        for(int j=-5;j<=5;j++)Line(22+j,y-16,53+j,19,Math.Abs(j)>3?Amber:j==0?Cream:Gold);
                        NSparks(54,17,10,9,Amber);
                    }
                    if(f>=8)
                    {
                        NOval(53,21,15-f+4,3,NCoal);
                        Tail19(5,13,11+Swing19(8,12,15,41),f*65);
                    }
                    break;
                }
                case Pose.Trick:
                {
                    Tail19(3,13,40,f*41);
                    if(Journey)Roll19(58,Pose.Sit,f%3+5,0,3,f<9?0:R(12*Sin(f*48)));
                    Pagoda19(-23,5+R(4*Sin(f*28)));
                    if(f>7)S7Sleep(14,-20);
                    else for(int i=0;i<3;i++)Arc(-23,18,12+i*4,3,-20+f*15,130+f*15,Gold);
                    break;
                }
                case Pose.Treasure:
                {
                    if(f<8)
                    {
                        for(int i=0;i<3;i++)ScWord(-20+i*20,-29+R(4*Sin(f*50+i*30)),true,Gold,2);
                    }
                    else
                    {
                        int x=Tw(8,14,52,36);
                        Figure(54,Pose.Look,f%3,x,Float9,true);
                        Pagoda19(x-17,6+Float9);Say19(-7,-35+Float9,"考验你呢",Cream);
                    }
                    Mouse19(-51+f*2,19,f%2);
                    break;
                }
                case Pose.Skill:
                {
                    if(f<10)Tiger19(-27,-17+Float9);
                    int x=Tw(5,11,51,31);
                    if(f>=5)Figure(54,Pose.Wave,f%3,x,0,true);
                    Tail19(-7,14,33,34*f);
                    if(Journey)Roll19(58,p,f%3,0,0,Swing19(7,11,14,18));
                    if(f>=8)
                    {
                        Pat19(x-9,3,6,-18+Float9);NightHeart(-23,-19+Float9,5,Rose);
                        if(f>10)Say19(-36,-34+Float9,"喵",Cream);
                    }
                    break;
                }
                case Pose.Flourish:
                {
                    Pagoda19(20,6+Float9);
                    for(int j=0;j<7;j++)
                    {
                        int v=-36+12*j+R(4*Sin(j*25+31*f));
                        Line(21,-10+Float9,59,v,Spectrum[j]);Gem(60,v,5,Spectrum[j]);
                    }
                    Star(20,-10+Float9,3+f%4,Cream);
                    break;
                }
            }
        }
    }
}
