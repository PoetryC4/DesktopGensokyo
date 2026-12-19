using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {

        void Dream20(int x,int y,int r,int scene)
        {
            Disk(x,y,r,Night);
            if(r>=11)
            {
                NMoon(x-r/3,y-r/3,r/3);Star(x+5,y-r/2,2,Gold);
                if(scene==0)
                {
                    NCloud(x+4,y+3,r/4,Lilac,Pink);
                    NSparrow(x+4,y+1,1);
                }
                else Guest20(scene,x+3,y+2);
            }
            S7Bubble(x,y,r);
        }
        void Feather20(int x,int y,int length,int a)
        {
            // A silver flight feather with a narrow blue quill.
            for(int j=0;j<length;j++)
            {
                int u=x+R(j*Cos(a)),v=y+R(j*Sin(a)+4*Sin(j*180/length));
                int w=R(4*Sin(j*180/length));
                Line(u,v-w-1,u,v+w+1,0x93bfea);
                Line(u,v-w,u,v+w,j%7==0?Ice:White);
                Dot(u,v,0xa6dffd);
            }
        }
        void Crane20(int x,int y,int h)
        {
            PSpringShape(White,x-12,y+3,x+5,y-2,x+10,y-9,x+9,y-2,x+3,y+5);
            PSpringShape(Ice,x-6,y+1,x-8,y+h,x+3,y+2,x-2,y+5);
            Line(x-8,y+h,x+3,y+2,Blue);Line(x+10,y-9,x+13,y-7,Amber);
        }
        void Flag20(int x,int y,int a)
        {
            NBox(x-1,y,2,30,NWood);Disk(x,y,2,Gold);
            for(int j=1;j<=24;j++)
            {
                int v=y+2+R(2*Sin(a+j*13));
                for(int k=0;k<14;k++)Dot(x+j,v+k,j<12&&k<8?
                    (j%3==0&&k%3==1?White:Night):k/2%2==0?Red:White);
            }
        }
        void Torch20(int x,int y,int a)
        {
            int u=x+R(17*Cos(a)),v=y+R(17*Sin(a));
            for(int j=-1;j<=1;j++)Line(x+j,y,u+j,v,j==0?Gold:NCopper);
            Disk(u,v,5,Ruby);Disk(u,v,4,Amber);
            LKFlame(u,v,Amber,f);Star(u,v-2,3,Cream);
        }
        void Triple20(Pose pose,int x,int y,int world)
        {
            using var b=Effects.Paint(89,pose,(Key20+world)%3);
            bool blue=world==0;
            for(int j=0;j<44;j++)for(int i=0;i<36;i++)
            {
                var rgb=b.GetPixel(i*2,j*2);
                if(rgb.A==0)continue;
                int ink=rgb.ToArgb()&0xffffff;
                if(world!=2)ink=ink switch
                {
                    0xff8e81=>blue?0x98e7ff:0xffefa0,
                    0xdc3346=>blue?0x3969d4:0xf4bd3f,
                    0x8b2442=>blue?0x373688:0xbc5b2d,
                    0x491730=>blue?0x23214e:0x703531,
                    0xfb535e=>blue?0x3dd3fa:0xffbe37,
                    0xa42e42=>blue?0x203484:0x8a4444,
                    _=>ink
                };
                Dot(x+i-18,y+j-22,ink);
            }
            if(world!=2)Globe20(x-1,y-18,4,world);
        }

        void Moons20(int id,Pose p)
        {
            int t=f-2,h=Float9,a=30*t,x,y;
            switch(id)
            {
                case 85:
                    if(p==Special)
                    {
                        Play20(id,p,-17,h);
                        x=Tw(2,10,-2,32);y=Tw(2,10,0,-20);
                        if(t<9)Dream20(x,y,4+t*2,0);
                        else {Stars20(x,y,17+t,7,Pink);S7Sleep(x,y);}
                    }
                    else if(p==Trick)
                    {
                        int r=12+Swing19(2,8,13,29);
                        Arc(0,0,r,r,0,359,Lilac);Stars20(0,0,r-5,8,Cream);
                        for(int j=0;j<3;j++)
                        {
                            x=R(r*Cos(a+120*j));y=R(r*Sin(a+120*j));
                            S7Bubble(x,y,9);Star(x,y,3,Pink);
                        }
                        Play20(id,p,0,h);
                        if(t>8)Say19(0,33,"好梦？",Pink);
                    }
                    else if(p==Treasure)
                    {
                        NCloud(-15,22,15,Pink,Lilac);
                        Spin20(id,p,-15,t>7?5:h,t>7?-27:0);
                        for(int j=0;j<3;j++)
                        {
                            int d=Tw(3+j*2,7+j*2,52-5*j,0);
                            if(d>0)
                            {
                                x=d-4;y=-6+(j-1)*d/3;
                                Disk(x,y,8,Velvet);S7Bubble(x,y,8);
                                for(int s=-1;s<=1;s+=2)Line(x+4*s,y-3,x+s,y,Red);
                            }
                        }
                        if(t>7)S7Sleep(4,-14);
                    }
                    else if(p==Skill)
                    {
                        NCloud(-11,18,15,Ice,Pink);
                        Spin20(id,p,-9,h,t<3?-56:0);
                        if(t<7)
                        {
                            Guest20(87,31,h*3);Music20(48,h-13,Rose);
                            if(t<3)S7Sleep(-20,-13);else S7Surprise(5,-18,Amber);
                        }
                        else {Dream20(33,1+h,18,87);Say19(-7,-33,"再睡五分",Pink);}
                    }
                    else
                    {
                        Play20(id,p,-25,h);
                        for(int s=-1;s<=1;s+=2)
                        {
                            int k=(t*3+s*9+18)%34;
                            Dream20(22+s*21,7-k,14,s<0?62:87);
                            Star(22+s*21,24-k,2,Pink);
                        }
                        NBeam(-5,28,62);Ribbon19(-5,-32,56,a,Plum,Pink);
                    }
                    break;
                case 86:
                    if(p==Special)
                    {
                        Play20(id,p,-15,h);NPage(28,1,27,16,Ice);
                        if(t>=2)Say19(28,0,t<5?"请…":t<8?"请让一…":"请让一下",White);
                        NFeather(7+t*3,10+h,-39,13,White);
                        if(t>8)Drop19(49,21+h,Velvet);
                    }
                    else if(p==Trick)
                    {
                        Play20(id,p,0,h);
                        if(t<5)Say19(0,-34,"今天晴…",White);
                        else
                        {
                            NCloud(0,-28,10,Night,Blue);
                            Rain19(0,-23,19,18,42);
                            Drop19(15,3+h,Cyan);
                        }
                        TeaCup(24,14+h);
                        if(t>6)Ripple19(26,20,17);
                    }
                    else if(p==Treasure)
                    {
                        Play20(id,p,0,h);
                        for(int j=0;j<Math.Min(10,t+1);j++)
                        {
                            int k=t>=8?Tw(10,13,26,-12+j*2):26;
                            NPage(k+j%2*3,20-j*3,12,4,Blue);
                        }
                        Feather20(13,1+h,16,-53);
                        if(t>7)for(int j=0;j<4;j++)NPage((j*11-18),12+h*j,9,5,Navy);
                        else {NBox(24,6-3*t,6,9,Red);Line(23,15-3*t,31,15-3*t,Ruby);}
                    }
                    else if(p==Skill)
                    {
                        int k=Swing19(2,8,13,35);
                        for(int j=0;j<8;j++)Feather20(5,4-j,17+k-j*2,153+j*10);
                        for(int j=0;j<5;j++)Star(-16-8*j,14+h*j,2,Ice);
                        Play20(id,p,11,h);
                        if(t>8)NPage(17,-6,9,9,Blue);
                    }
                    else
                    {
                        Play20(id,p,-12,h);
                        for(int j=0;j<3;j++)
                        {
                            int k=(t+j*4)%12;
                            x=54-k*5;y=6-3*k;
                            Crane20(x,y,R(9*Sin(a+j*115)));
                            Star(x+12,y+8,1,Ice);
                        }
                        if(t>7)Say19(-14,28,"…",White);
                    }
                    break;
                case 87:
                    if(p==Special)
                    {
                        Flag20(-36,-18,h*11);
                        for(int j=0;j<7;j++)
                        {
                            int b=a-16*j;
                            Star(10+R(24*Cos(b)),R(25*Sin(b)),3,Spectrum[j]);
                        }
                        Play20(id,p,0,-DNPeak(9,13,12));
                        Torch20(10,0,t<8?a:58);
                        if(t>7){LKFlame(9,18,Amber,f);S7Surprise(12,-31,Gold);}
                    }
                    else if(p==Trick)
                    {
                        for(int j=0;j<2;j++)Arc(0,0,12+(t*5+j*20)%42,10+(t*4+j*18)%35,0,359,j==0?Red:Amber);
                        Play20(id,p,0,h);Torch20(11,3,-55);
                        for(int s=-1;s<=1;s+=2)
                        {
                            int k=s*R(8*Sin(80*t));
                            x=s*39;
                            Disk(x,3+k,13,Ruby);Guest20(s<0?83:88,x,3+k,s>0);
                            Music20(x,-14+k,Gold);
                        }
                    }
                    else if(p==Treasure)
                    {
                        NBeam(-19,13,38);NBox(-16,17,32,11,Ruby);
                        Flag20(13,-31,a);
                        Spin20(id,p,0,-8+h,t<6?0:(t-5)*60);
                        Guest20(83,-39,14,true);Guest20(88,38,14,true);
                        Say19(0,-40,"自由！",Cream);
                    }
                    else if(p==Skill)
                    {
                        x=DNTrack(-34,(8,29),(10,40),(13,0));
                        int b=t<7?180+h*3:180+72*(t-6);
                        Spin20(id,p,x,-Math.Abs(h*3),b);
                        Torch20(x-5,-16,-120+h*10);Flag20(x-19,-2,a);
                        NBeam(-54,24,109);
                    }
                    else
                    {
                        for(int j=0;j<3;j++)
                        {
                            int k=(j*4+t)%12;
                            x=-42+j*42;y=24-Math.Min(6,k)*8;
                            if(k<6)Star(x,y,3,White);
                            else Stars20(x,y,3*(k-5),9,j==0?Red:j==1?White:Blue);
                        }
                        Play20(id,p,0,h);Flag20(14,-8,a);
                    }
                    break;
                case 88:
                    if(p==Special)
                    {
                        for(int s=-1;s<=1;s+=2)
                        {
                            int d=Swing19(2,8,13,18);
                            x=(17+d)*s;LotusBud(x,21,10);
                            for(int j=-2;j<=2;j++)LKFlame(x+j*5,13+j*j*2-d/2,j%2==0?Blue:Purple,f+j);
                            if(t is >=3 and <=7)BowCastle20(x,-4,2);
                            else Stars20(x,-12,d+3,6,Lilac);
                        }
                        Play20(id,p,0,h);
                    }
                    else if(p==Trick)
                    {
                        NMoon(38,-12,17);
                        for(int j=-2;j<=2;j++)LKFlame(j*10,-2-Swing19(3,8,13,25)+j*j*5,Purple,f+j);
                        Play20(id,p,0,h);
                        if(t>=3)Say19(0,-39,"怨恨 +1",Pink);
                        if(t>=8)Guest20(87,-61+t*3,6+h);
                    }
                    else if(p==Treasure)
                    {
                        x=DNTrack(-36,(10,35),(13,0));
                        for(int j=0;j<6;j++)
                        {
                            int k=t-j*2;if(k<0||k>6)continue;
                            LotusBud(-37+j*15,26,12-k);LKFlame(-37+j*15,20-k,Blue,k);
                        }
                        Figure(id,Walk,f%8,x,h,t>8);
                    }
                    else if(p==Skill)
                    {
                        NMoon(31,-20,21);BowCastle20(31,-7,2);
                        NCloud(35,-4+h,11,Ice,Blue);
                        NBeam(-47,19,50);Figure(id,Sit,4+f%5,-20,h-1);
                        if(t>8)Say19(-13,-34,"有事吗？",White);
                        else for(int j=0;j<7;j++)Star(j*15-44,29+h*(j%3),1+(j+t)%3,Cream);
                    }
                    else
                    {
                        NMoon(0,-2,31);
                        for(int j=0;j<12;j++)
                        {
                            int b=j*30+a/2;
                            x=R(39*Cos(b));y=R(39*Sin(b));
                            if(t+j>=11)LKFlame(x,y,Blue,f+j);else Gem(x,y,4,Lilac);
                        }
                        Play20(id,p,0,h);
                    }
                    break;
                case 89:
                    if(p==Special)
                    {
                        int d=DNTrack(0,(4,22),(6,38),(10,38),(13,0));
                        for(int s=-1;s<=1;s+=2)
                        {
                            Triple20(p,s*d,h*s,s<0?0:1);
                            if(t is >=2 and <=9)Globe20(s*d,25+h*s,6,s<0?0:1);
                        }
                        Triple20(p,0,h,2);Stars20(0,-1,t>8?21:28,9,Gold);
                    }
                    else if(p==Trick)
                    {
                        Play20(id,p,0,h);
                        for(int j=0;j<3;j++)
                        {
                            int b=a+120*j;
                            x=R(35*Cos(b));y=R(29*Sin(b));
                            if(j==1&&t>6){x=Tw(9,12,8,0);y=DNTrack(-36,(10,-35),(11,-22),(12,-31),(13,-24));}
                            Globe20(x,y,8,j);
                            if(j==0)Guest20(79,x,y-15);
                        }
                    }
                    else if(p==Treasure)
                    {
                        int world=t/4;
                        Triple20(p,0,h,world);
                        NBox(-5,2+h,10,6,world==0?Blue:world==1?Amber:Velvet);
                        if(world==0)ScStar(0,5+h,3,White);
                        else if(world==1)NightHeart(0,5+h,3,Red);
                        else Line(-4,5+h,4,5+h,Cream);
                        Say19(0,-35,world==0?"WEIRD":world==1?"自由":"地狱！",Cream);
                        Stars20(0,0,25,7,Spectrum[t%7]);
                    }
                    else if(p==Skill)
                    {
                        Globe20(-17,21,17,2);Figure(id,Sit,4+f%5,-17,-12+h);
                        Guest20(87,23,h*2);Guest20(88,49,h,true);
                        Stars20(37,-15,11+h,6,Gold);
                        NBox(-37,1,12,10,Red);
                        for(int i=0;i<3;i++){Line(-36+i*4,2,-36+i*4,9,White);Disk(-35+i*4,0+h,3,Cream);}
                        TeaCup(-4,4+h);
                    }
                    else
                    {
                        int k=Swing19(2,8,13,26);
                        for(int j=0;j<3;j++)
                        {
                            x=(j-1)*(23+k/3);y=-k+R((26-k)*Sin(a+120*j));
                            if(j>0)Line(x-23-k/3,-k+R((26-k)*Sin(a+(j-1)*120)),x,y,Gold);
                            Globe20(x,y,8,j);
                        }
                        Play20(id,p,0,9+h);
                        if(k>22)Stars20(0,-25,18,9,Ice);
                    }
                    break;
            }
        }
    }
}
