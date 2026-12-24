static partial class StageArt
{
    sealed partial class Ink
    {
        void Bloom19(int x,int y,int r)
        {
            NOval(x,y+1,r,r/5,NPine);NOval(x,y,r-1,r/6,NLeaf);
            for(int petal=-3;petal<=3;petal++)
            for(int j=0;j<r;j++)
            {
                int h=R(j*Cos(petal*22)*.75),u=x+R(j*Sin(petal*22));
                int w=R(r*.17*Sin(180*j/r));
                Line(u-w,y-h,u+w,y-h,petal%2==0?Pink:Rose);
                Dot(u-w,y-h,White);Dot(u+w,y-h,Ruby);
            }
            NOval(x,y-1,r/3,2,Gold);
        }
        void Sutra19(int x,int y,int h)
        {
            NBox(x-7,y-h,15,h*2,Gold);NBox(x-6,y-h,13,h*2,Cream);
            for(int j=0;j<h/2;j++)
            {
                int v=y-h+3+j*4;
                Line(x-4,v,x+4,v,Amber);Dot(x,v-1,Ruby);Dot(x,v+1,Red);
                Dot(x-3+j%3,v+1,Ruby);Dot(x+2+j%2,v+1,Ruby);
            }
            for(int s=-1;s<=1;s+=2)
            {
                NBox(x-10,y+s*h-1,21,3,NCopper);NBox(x-8,y+s*h-1,17,2,Lilac);
            }
        }
        void Rider19(int x,int y)
        {
            for(int s=-1;s<=1;s+=2)
            {
                int u=x+16*s;
                Disk(u,y,9,Velvet);Disk(u,y,7,Gold);Disk(u,y,5,Plum);
                for(int i=0;i<6;i++)
                {
                    int a=f*71+i*60;
                    Line(u,y,u+R(6*Cos(a)),y+R(6*Sin(a)),Pink);
                }
                Disk(u,y,2,Cream);
            }
            Line(x+16,y,x+11,y-20,Navy);Line(x+7,y-20,x+16,y-20,Gold);
            NBox(x-19,y-10,33,10,Iris);NBox(x-18,y-9,33,6,Plum);
            for(int j=-16;j<14;j+=6)
            {
                int u=x+j;
                NBox(u,y-8,4,3,Gold);Dot(u+1,y-6,Ruby);Dot(u+3,y-5,Pink);
            }
            Disk(x+17,y-11,5,Amber);Disk(x+18,y-12,4,Cream);
            for(int i=0;i<4;i++)
            {
                int v=y-11+3*i;
                Line(x-18,v,x-27-(i*5+f*4)%12,v+Float9,i%2==0?Gold:Lilac);
            }
        }
        void Byakuren19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    for(int j=0;j<3;j++)
                    {
                        int r=23+(j*9+f*3)%23;
                        Arc(0,0,r,r,0,360,j==0?Gold:Cream);
                    }
                    for(int j=0;j<12;j++)
                    {
                        int a=30*j+f*7;
                        Gem(R(31*Cos(a)),R(31*Sin(a)),4,Gold);
                    }
                    Figure(60,Pose.Look,f%3,48,0,true);
                    if(Journey)Figure(59,p,f%3,0,-Float9);
                    if(f<8)ScSmoke(48,-31,8-f,NCoal);else NightHeart(48,-31+Float9,6,Pink);
                    Say19(0,-37+Float9,"南无三",Cream);
                    break;
                }
                case Pose.Trick:
                {
                    for(int side=-1;side<=1;side+=2)
                    {
                        if(side==1 && Journey)Roll19(59,p,f%3,0,Float9,Swing19(8,12,14,-14));
                        for(int i=0;i<4;i++)
                        {
                            int a=f*25+i*90;
                            if((Sin(a)<0?-1:1)!=side)continue;
                            int x=R(46*Cos(a)),y=R(20*Sin(a));
                            Sutra19(x,y,3+Open9*2);
                            if(f is >=4 and <=12)for(int j=1;j<=5;j++)
                            {
                                int d=(4*j+f*3)%22;
                                Gem(x+R(d*Cos(a)),y+R(d*Sin(a)),2,Gold);
                            }
                        }
                    }
                    break;
                }
                case Pose.Treasure:
                {
                    int x=Tw(1,4,0,-35)+Tw(4,9,0,73)-Tw(10,14,0,38);
                    int y=-Lift9(2,12,18),brake=Swing19(8,10,13,10);
                    for(int i=0;i<9;i++)
                    {
                        int u=-65+(i*19+f*17)%104,v=-35+i*8;
                        Line(u,v,u+12+i,v,i%2==0?Gold:Pink);
                    }
                    if(Journey)Roll19(59,p,f%3,x+brake,y-2-brake,Swing19(1,8,9,19)+brake*5);
                    Rider19(x,y+13);
                    if(f>=9)Arc(x+10,y+2,23,24,-80,80,Gold);
                    break;
                }
                case Pose.Skill:
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(47-Swing19(1,7,15,21));
                        Figure(s<0?3:60,f<6?Pose.Look:Pose.Sit,f<6?f%3:5+f%3,x,6,s>0);
                        if(f>=3 && f<14)
                        {
                            Pat19(9*s,3,x,-12+Float9);
                            NSparks(x,-13+Float9,8,7,Gold);
                            if(f>7)NightHeart(x,-26+Float9,5,Rose);
                        }
                        else ScWord(x,-19+Float9,true,Gold);
                    }
                    break;
                case Pose.Flourish:
                    for(int i=0;i<10;i++)
                    {
                        int a=i*36+f*12,x=R(50*Cos(a)),y=R(31*Sin(a));
                        Bloom19(x,y,7+i%3);
                    }
                    Bloom19(0,27,21+Open9*3);
                    if(Journey)Figure(59,Pose.Sit,5+f%3,0,-Open9);
                    for(int i=0;i<7;i++)Gem(-24+i*8,-29-Math.Min(17,3*Open9)+i%2*6,3,Gold);
                    break;
            }
        }

        void Ufo19(int x,int y,int r)
        {
            NOval(x,y-4,r/2,r/2,Blue);NOval(x,y-5,r/2-1,r/2-1,Cyan);
            Arc(x,y-5,r/2-3,r/2-3,198,270,White);
            NOval(x,y+1,r,6,Navy);NOval(x,y-1,r,5,Lilac);NOval(x,y-3,r-4,3,Ice);
            for(int j=0;j<5;j++)Disk(x+(j-2)*(r/3),y+2,2,Spectrum[(j+f)%7]);
        }
        void Nue19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    int y=Float9;
                    if(f is >=2 and <5)Ufo19(0,y,23);
                    if(f is >=5 and <8)ScWord(0,y,true,Rose,5);
                    if(f is >=8 and <11)
                    {
                        NBox(-2,-13,5,35,Navy);NBox(-21,-15,35,18,Blue);
                        for(int i=0;i<10;i++)Line(14+i,-15+i,14+i,3-i,Blue);
                        NBox(-14,-8,22,4,White);
                        for(int i=0;i<=6;i++)Line(6+i,-12+i,6+i,-6,White);
                        for(int i=0;i<=6;i++)Line(6+i,-6,6+i,-i,White);
                    }
                    if(f is 11 or 12)Roll19(1,Pose.Look,f%3,0,y,0,false,NCoal);
                    if(f==13)Figure(60,p,2,0,0);
                    for(int j=-1;j<=1;j++)ScWord(39+j*11,-17+R(7*Sin(f*46+j*50)),true,Spectrum[(f+j+7)%7],2);
                    for(int j=0;j<4;j++)ScSmoke(-22-j*6,15-(f*5+j*9)%39,3+j,NCoal);
                    break;
                }
                case Pose.Trick:
                {
                    int reach=8+Swing19(1,7,12,35);
                    Figure(55,Pose.Shock,f%3,48,-Lift9(5,11,14),true);
                    for(int s=-1;s<=1;s+=2)
                    {
                        NCloud(19*s,9,6,NCoal,Plum);
                        for(int j=0;j<3;j++)for(int k=0;k<reach;k++)
                        {
                            int x=s*(16+k),y=8+R((j-1)*k*.75+6*Sin(k*10+40*f+j*53));
                            Disk(x,y,k<reach-3?2:1,NCoal);Disk(x,y-1,1,s>0?Red:Blue);
                            if(k==reach-1)Gem(x,y,4,s>0?Rose:Cyan);
                        }
                    }
                    if(f>=9)
                    {
                        int x=Tw(9,12,-48,-27);
                        Figure(59,Pose.Wave,f%3,x,0);Pat19(x+9,3,-9,0);
                        ScWord(0,-29+Float9,false,Gold,2);
                    }
                    break;
                }
                case Pose.Treasure:
                {
                    int x=Tw(1,5,0,26)-Tw(10,14,0,26),y=-Swing19(1,6,14,27);
                    if(f is >=4 and <=11)
                    {
                        for(int i=0;i<40;i++)
                        {
                            int w=4+i/3;
                            if((i+f)%3==0)Line(x-w,y+i,x+w,y+i,Mint);
                            Dot(x-w,y+i,Ice);Dot(x+w,y+i,Ice);
                        }
                    }
                    if(Journey)Ufo19(x,y,19);
                    int u=26+R(6*Sin(f*78)),v=17-Swing19(4,9,12,27);
                    Peach19(u,v,5);
                    if(f>=10)Figure(54,Pose.Look,f%3,-Tw(10,15,51,36),0);
                    break;
                }
                case Pose.Skill:
                {
                    int x=Tw(2,9,52,27),lean=Swing19(6,11,14,12);
                    for(int i=0;i<4;i++)
                        ScSmoke(-28+i*13,8+R(5*Sin(i*42+f*31)),6,f<8?NCoal:Pink);
                    Figure(59,Pose.Wave,f%3,x,0,true);
                    if(Journey)Roll19(60,p,f%3,lean,lean/2,lean*2);
                    if(f>=5)Pat19(x-9,2,lean+3,-17+lean/2+Float9);
                    if(f<8)Say19(-19,-35+Float9,"我长大了",Cream);
                    else NightHeart(-9,-29+Float9,6,Pink);
                    break;
                }
                case Pose.Flourish:
                {
                    for(int j=0;j<3;j++)
                    {
                        int x=21+j*16,y=7+j*5;
                        NBox(x-2,y-13,5,27,Navy);Gem(x,y-13,5,Spectrum[j]);
                        int u=Tw(j*3,7+j*3,-21,x),v=y-Lift9(j*3,7+j*3,32+j*6);
                        Arc(u,v,14,5,0,360,Spectrum[j]);Arc(u,v,14,6,0,360,Gold);
                    }
                    if(Journey)Figure(60,p,f%3,-Swing19(0,5,14,29),0);
                    Ufo19(-17+2*f,-32+Float9,13);
                    break;
                }
            }
        }
    }
}
