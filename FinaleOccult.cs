using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {

        void Rocket20(int x,int y,int flame)
        {
            PSpringShape(Velvet,x-7,y+7,x-10,y+11,x-9,y+1,x-6,y-4,
                x-5,y-10,x,y-16,x+5,y-10,x+6,y-4,x+9,y+1,x+10,y+11,x+7,y+7);
            PSpringShape(Red,x-8,y+8,x-6,y,x+6,y,x+8,y+8,x,y+5);
            NOval(x,y-2,5,11,White);
            PSpringShape(Ruby,x-4,y-9,x,y-14,x+4,y-9);
            Disk(x,y-3,4,Navy);Disk(x,y-3,3,Cyan);Dot(x-1,y-4,White);
            NBox(x-4,y+7,9,3,Navy);
            PSpringShape(Amber,x-4,y+10,x,y+11+flame,x+4,y+10);
            PSpringShape(Cream,x-2,y+10,x,y+10+flame/2,x+2,y+10);
        }

        void Dragon20(int x,int y)
        {
            for(int j=1;j<=x+5;j++)
            {
                int v=R(7*Sin((x+5-j)*14+f*29)*Sin(j*180/(x+5)));
                int u=j-6,w=v+y*j/(x+5);
                Disk(u,w,4,NPine);Disk(u,w,3,Mint);
                Line(u,w+1,u,w+2,Cream);if(j%3==0)Dot(u,w-2,Blue);
            }
            for(int s=-1;s<=1;s+=2)
            {
                PSpringStroke(Gold,x-3,y,x-8,y-9-s*2,x-7,y-12-s*2);
                PSpringShape(NPine,x,y,x-12,y+s*10,x-10,y+s*3,x-13,y+s*2);
            }
            Disk(x,y,7,NPine);Disk(x,y,6,Mint);NBox(x,y,12,6,NLime);
            PSpringStroke(NWood,x+2,y+2,x+11,y+2,x+10,y+5,x+3,y+5);
            Disk(x+2,y-2,3,White);Disk(x+3,y-2,2,Ruby);Dot(x+4,y-3,White);
            Line(x+8,y-2,x+10,y-2,NPine);
            Arc(x+11,y+8,9,8,-112,56,Gold);
        }

        void MoonGun20(int x,int y,int a)
        {
            for(int j=-13;j<23;j++)
            {
                int u=x+R(j*Cos(a)),v=y+R(j*Sin(a));
                int w=j<0?3:2;
                Disk(u,v,w,Velvet);Disk(u,v,w-1,j<0?NCopper:j>17?Cyan:Night);
            }
            int k=x+R(11*Cos(a)),m=y+R(11*Sin(a));
            Disk(k,m,3,Blue);Disk(k,m,2,Ice);
            Star(k,m,1,White);
        }

        void Occult20(int id,Pose p)
        {
            int t=f-2,h=Float9,a=30*t,x,y;
            switch(id)
            {
                case 81:
                    if(p==Special)
                    {
                        // A phone screen portal and a many-eyed city silhouette.
                        for(int i=-6;i<=6;i++)
                        {
                            int v=20-DNPeak(2,13,14+(i*17+112)%23);
                            NBox(i*10-5,v,9,22-v,Navy);
                            for(int j=v+3;j<20;j+=5)
                                for(int k=0;k<2;k++)if((j+k+t)%3!=0)NBox(i*10-3+4*k,j,2,2,Gold);
                        }
                        for(int s=-1;s<=1;s+=2)
                        {
                            x=42*s;y=-20+h*s;
                            Arc(x,y,15,8,0,359,Lilac);Disk(x,y,7,Purple);Disk(x+h,y,4,Velvet);Star(x+h-1,y-2,2,White);
                            for(int j=0;j<14;j++) Disk(x-6*s+R(6*Sin(16*j+a)),y+10+2*j,1+j/4,Plum);
                        }
                        Play20(id,p,0,h);Phone20(12,7+h);
                        if(t>=8)Say19(0,-35,"噗…",Pink);
                    }
                    else if(p==Trick)
                    {
                        for(int j=0;j<7;j++)
                        {
                            int b=a+j*360/7;
                            x=R(40*Cos(b));y=t<=7?R(33*Sin(b)):Tw(9,12,R(33*Sin(b)),21);
                            switch(j%4)
                            {
                                case 0:NPage(x,y,6,8,Blue);break;
                                case 1:Stick20(x,y,8,b,Gold);break;
                                case 2:Strip20(x,y,Cream);break;
                                default:GoldCoin(x,y,5);break;
                            }
                        }
                        Play20(id,p,0,h);if(t>7)DNSweat(-14,-11);
                    }
                    else if(p==Treasure)
                    {
                        Play20(id,p,-16,h);
                        x=Tw(5,9,-3,34);y=4-DNPeak(4,13,22);
                        if(t<7)
                        {
                            Disk(x,y,8,Plum);Disk(x,y,7,Purple);Disk(x-2,y-2,4,Lilac);
                            Star(x-3,y-3,2,White);Arc(x,y,13,5,a,a+240,Ice);
                        }
                        else for(int i=0;i<3;i++)Stars20(34,-16,(t-7)*5+i*4,8,Spectrum[i+4]);
                    }
                    else if(p==Skill)
                    {
                        bool caught=t>=7;
                        if(!caught)
                        {
                            Ribbon19(-1,3,-54,a,Plum,Rose);
                            ScStar(0,0,35,Lilac);Say19(0,-38,"秘封俱乐部",Pink);
                        }
                        else {Guest20(0,55-2*t,4,true);DNSweat(12,-14);}
                        Spin20(id,p,0,caught?8:h,caught?28:-4);Phone20(14,caught?16:h+4);
                    }
                    else
                    {
                        Play20(id,p,-13,h);Phone20(-1,3+h);
                        int y0=DNTrack(9,(5,9),(10,-34),(13,-34));
                        Rocket20(26,y0,6+2*h);NBeam(11,25,31);
                        if(t<5)Say19(0,-30,(5-t).ToString(),Cream);
                        else for(int j=-1;j<=1;j+=2)ScSmoke(28+j*t*2,24,4+h,Silk);
                    }
                    break;
                case 82:
                    if(p==Special)
                    {
                        Play20(id,p,-20,h);
                        x=Swing19(2,7,13,43)-9;y=DNTrack(6,(5,-15),(7,3),(9,3),(13,6));
                        if(t<5)Target20(36,3,10);
                        else
                        {
                            NBeam(2,19,59);
                            PSpringStroke(Velvet,15,19,24,14,26,20,37,16,48,23);
                            NSparks(34,7,12+t,8,Gold);
                        }
                        Ribbon19(-11,7,x,a,Silk,Rose);
                        if(t is >=2 and <=8) Fist19(x,y,false);
                        if(t>8)Say19(-12,-34,"失态了",Cream);
                    }
                    else if(p==Trick)
                    {
                        Play20(id,p,-15,h);TeaCup(-2,6+h);
                        Guest20(22,26,9+h,true);S7Sleep(37,-3);
                        Say19(-6,-34,t<6?"早睡早起":"莫要贪杯",Mint);
                    }
                    else if(p==Treasure)
                    {
                        NCloud(14,22,15,White,Ice);
                        Play20(id,p,-13,t<9?6:0);
                        x=15+Tw(9,13,0,30);y=6-DNPeak(9,14,28);
                        NSparrow(x,y,-1);
                        if(t<8)
                        {
                            Arc(15,7,8,5,a,a+238,White);
                            Line(-1,9,15+R(8*Cos(a)),7+R(5*Sin(a)),Silk);
                        }
                        else NightHeart(27,y-12,4,Pink);
                    }
                    else if(p==Skill)
                    {
                        Guest20(22,36,2+h,true);Play20(id,p,0,h);
                        int k=DNPeak(3,12,11);
                        for(int s=-1;s<=1;s+=2)PSpringShape(Gold,s*7,-16+h,s*12,-16-k+h,s*12,-13+h);
                        DNSweat(13,-12+h);
                        if(t>7)Say19(-10,30,"咳咳！",Cream);
                    }
                    else
                    {
                        Play20(id,p,-17,h);
                        int k=Swing19(2,8,13,40);
                        NCloud(-5,5,5,Ice,Mint);Dragon20(3+k,-k/2+h);
                        if(t is >=4 and <=8)Star(k+25,-k/2+h,4,Gold);
                    }
                    break;
                case 83:
                    if(p is Special or Flourish)
                    {
                        Play20(id,p,-27,h);
                        MoonGun20(-19,5+h,t>8?28:0);
                        Target20(49,p==Flourish?-17:4,11);
                        if(p==Flourish)
                        {
                            for(int j=0;j<2;j++)
                            {
                                x=12+16*j;y=j==1?-17:5;
                                Arc(x,y,5,13,a,a+315,Ice);Arc(x,y,7,15,-a,-a+304,Blue);
                            }
                        }
                        if(t<=8)
                        {
                            for(int j=0;j<3;j++)
                            {
                                int k=(t*4+6*j)%18;
                                x=p==Special?6+k*2:k<8?5+k:29+k-8;
                                y=p==Flourish&&k>=8?-17:4;
                                NOval(x,y,3,1,Cyan);Dot(x+1,y,White);
                            }
                            Stars20(46,p==Flourish?-17:4,t%4+3,5,Ice);
                        }
                        else {NBox(-8,9+h,5,10,Blue);DNSweat(-39,-10+h);}
                    }
                    else if(p==Trick)
                    {
                        x=Tw(8,13,-22,12);Play20(id,p,x,h);
                        Guest20(0,25+Tw(5,11,0,29),5,true);
                        x+=14;Disk(x,9+h,7,Navy);Disk(x,9+h,6,Mint);
                        NBox(x-3,-1+h,7,4,Gold);NBox(x-4,0+h,9,2,NCopper);
                        Line(x,6+h,x,12+h,Red);Line(x-3,9+h,x+3,9+h,Red);
                        Say19(x,-31,"绀珠药！",Ice);
                    }
                    else if(p==Treasure)
                    {
                        int v=Swing19(4,10,13,38);
                        Spin20(id,p,0,v/5,v/4);
                        MoonGun20(13,5,-90+v);
                        if(t>=3&&t<=9)S7Sleep(13,-12);
                        else NMoon(-31,-21+h,9);
                    }
                    else
                    {
                        x=Tw(2,5,16,-25);y=Tw(2,5,5,-27);
                        Play20(id,p,0,h);
                        MoonGun20(-3,y,0);NBox(x,0,2,19,NWood);
                        for(int j=0;j<18;j++)
                        {
                            int v=R(2*Sin(a+17*j));
                            Line(x-j,v,x-j,v+10,Silk);Dot(x-j,v,Ice);
                        }
                        if(t>4)Say19(0,30,"我投降！",Cream);
                    }
                    break;
                case 84:
                    if(p==Special)
                    {
                        Play20(id,p,-14,h);
                        NSake(20,12,19,Ruby);
                        int n=0;
                        for(int j=0;j<4;j++)for(int i=0;i<4-j;i++)
                        {
                            if(n++>=10-t)continue;
                            x=8+j*4+i*8;y=8-j*7;
                            Disk(x,y,4,NWood);Disk(x,y,3,j%2==0?Cream:White);
                        }
                        if(t<10)Disk(9-(t%3)*6,3-(t%3)*2,3,White);
                        else Say19(0,-35,"还有吗？",Gold);
                    }
                    else if(p==Trick)
                    {
                        Play20(id,p,-11,h);
                        DNTable(22,14,18);
                        if(t<8)
                        {
                            NPage(5,2,10,12,Navy);
                            Say19(0,-35,"升职计划",Cream);
                        }
                        else
                        {
                            NBox(-6,7,21,7,Plum);Guest20(83,-39,4+h);
                            DNSweat(-26,-14);
                        }
                        NBox(17,-4,20,17,NWood);
                        for(int j=0;j<4;j++)
                        {
                            x=21+4*j;Line(x,-3,x,11,Gold);
                            for(int k=0;k<3;k++)Disk(x,-2+k*4+(j+t)%4,1,White);
                        }
                    }
                    else if(p==Treasure)
                    {
                        DNStall(0,7,32,Math.Max(0,4-t/2));
                        Play20(id,p,0,h);NBeam(-32,12,65);DNDango(14,8);
                        Guest20(83,54-t,8+h,true);GoldCoin(36,1-DNPeak(3,11,23),4);
                    }
                    else if(p==Skill)
                    {
                        Play20(id,p,-11,h);Guest20(86,33,3,true);
                        x=Tw(5,12,0,25);DNDango(x,h);
                        if(t<8)Say19(-11,-33,"请用！",Pink);else DNSweat(-26,-13+h);
                    }
                    else
                    {
                        Play20(id,p,-14,h);NMoon(29,-19,19);
                        x=Tw(2,11,1,28);y=Tw(3,12,4,-18);
                        if(t<9)DNDango(x,y);else NightHeart(50,-29+h,4,Pink);
                        for(int s=-1;s<=1;s+=2)Line(29+6*s,-24,29+6*s,-21,Navy);
                        Arc(29,-17,4,3,0,180,Navy);Stars20(29,-19,24,7,Cream);
                    }
                    break;
            }
        }
    }
}
