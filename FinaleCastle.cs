using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {

        // The neck seam is hidden by a second cuff of the same scarf. The face is
        // sampled only from her own current cel, so blinking survives every toss.
        void Banki20(Pose p,int body,int head,int rise,int tilt,bool extra=false)
        {
            using var b=Effects.Paint(74,p,Key20);
            if(!extra)
            {
                for(int j=20;j<44;j++)for(int i=0;i<36;i++)
                {
                    var rgb=b.GetPixel(i*2,j*2);
                    if(rgb.A!=0)Dot(body+i-18,j-22,rgb.ToArgb());
                }
                NOval(body,-1,9,3,0x253484);NOval(body,-2,7,2,0x485fc6);
                NOval(body,-3,5,1,Velvet);Line(body-6,-1,body-2,0,0x83b4ff);
            }
            double c=Cos(tilt),s=Sin(tilt);
            for(int j=-17;j<=17;j++)for(int i=-17;i<=17;i++)
            {
                int u=18+R(i*c+j*s),v=10+R(j*c-i*s);
                if(v is 20 or 21 && Math.Abs(u-17)<(v==20?6:4))
                {
                    int ink=v==20 && Math.Abs(u-17)<4?0xffe9dc:0xe08b87;
                    Dot(head+i,rise+j,ink);
                    continue;
                }
                if(u<0||u>=36||v<0||v>=20)continue;
                var rgb=b.GetPixel(u*2,v*2);
                if(rgb.A!=0)Dot(head+i,rise+j,rgb.ToArgb());
            }
        }
        void Wolf20(int x,int y,bool dark)
        {
            int c=dark?Velvet:0x552d45;
            PSpringShape(c,x-23,y+12,x-13,y-4,x-9,y-20,x-2,y-13,x+3,y-16,
                x+2,y-25,x+10,y-14,x+20,y-18,x+16,y-9,x+8,y-5,x+12,y+9,x-7,y+3,x-10,y+13);
            PSpringShape(c,x-17,y+4,x-35,y-2,x-29,y+8,x-23,y+10,x-25,y+12);
            Line(x+4,y-12,x+8,y-13,Gold);Dot(x+7,y-12,White);
            for(int j=0;j<3;j++)Arc(x+20,y-15,5+j*4,6+j*4,-61,23,Cream);
        }
        void BowCastle20(int x,int y,int tier)
        {
            for(int j=0;j<tier;j++)
            {
                int w=18-4*j,v=y-11*j;
                NBox(x-w+4,v-8,2*w-7,10,Cream);
                NBox(x-3,v-5,7,7,Navy);
                for(int s=-1;s<=1;s+=2)NBox(x+s*(w-5),v-7,2,9,Ruby);
                PSpringShape(Night,x-w,v-8,x,v-14,x+w,v-8);
                Line(x-w,v-8,x+w,v-8,Gold);Dot(x,v-14,Gold);
            }
        }
        void Needle20(int x,int y,int dir)
        {
            PSpringShape(Velvet,x-7,y-5*dir,x+7,y-5*dir,x,y+7*dir);
            PSpringShape(Red,x-5,y-4*dir,x+5,y-4*dir,x,y+5*dir);
            Line(x-1,y-dir,x,y+3*dir,White);
        }

        void Castle20(int id,Pose p)
        {
            int t=f-2,h=Float9,a=30*t,x,y;
            switch(id)
            {
                case 73:
                    Ripple19(0,23,54);
                    if(p==Special)
                    {
                        x=R(34*Sin(a));y=10-DNPeak(2,8,27)-DNPeak(8,13,18);
                        Spin20(id,p,x,y,R(43*Cos(a)));
                        for(int j=0;j<5;j++)Drop19(x-12-5*j,15-R(12*Sin(a+j*20)),Ice);
                    }
                    else if(p==Trick)
                    {
                        Play20(id,p,-6,h);
                        for(int j=0;j<3;j++)
                        {
                            int k=(j*4+t)%12;
                            x=7+k*4;y=-5-k*3;
                            if(k<10){S7Bubble(x,y,7);Music20(x,y,Cyan);}
                            else Stars20(x,y,k-1,6,Ice);
                        }
                        if(t>8)DNBlush(-6,h);
                    }
                    else if(p==Treasure)
                    {
                        x=DNTrack(-24,(6,11),(10,11),(13,0));y=DNTrack(4,(6,4),(7,-21),(10,-21),(12,10),(13,2));
                        Spin20(id,p,x,y,t>=5?R(22*Sin(a*2)):0);
                        int k=DNTrack(-20,(5,-11),(6,-11),(7,-36),(11,-36),(13,-43));
                        Line(17,-49,17,k,Ice);Arc(13,k,4,4,0,179,Gold);
                        Disk(17,k-7,3,Red);Line(15,k-6,19,k-6,White);
                        if(t>7)for(int j=0;j<7;j++)Drop19(j*10-25,21-DNPeak(10,14,25-j),Cyan);
                    }
                    else if(p==Skill)
                    {
                        Play20(id,p,0,h);
                        // Only a few scanlines of reflected colour under the ripples.
                        using var b=Effects.Paint(id,p,Key20);
                        for(int j=0;j<42;j+=4)for(int i=0;i<36;i++)
                        {
                            var rgb=b.GetPixel(2*i,2*j);
                            if(rgb.A!=0)Dot(i-18+R(2*Sin(a+j*22)),46-j/2,(rgb.ToArgb()&0xfefefe)>>1|0x21507c);
                        }
                        x=t<7?12:19;y=DNTrack(-15,(7,4),(8,-4),(11,25),(13,3));
                        NOval(x,y,6,3,Pink);
                        for(int i=0;i<6;i++)Line(x-5+i*2,y,x-5+i*2,y+5,Cream);
                        if(t>=8)S7Surprise(-13,-21,Gold);
                    }
                    else
                    {
                        Play20(id,p,-11,h);
                        for(int i=-3;i<=3;i++)
                        {
                            int k=Swing19(2,8,13,19);
                            Line(27,18,27+5*i,15-k+Math.Abs(i)*2,i%2==0?Rose:Pink);
                            Line(27,17,28+5*i,15-k+Math.Abs(i)*2,Silk);
                        }
                        Disk(27,14-DNPeak(4,13,34),6,Ice);Star(25,12-DNPeak(4,13,34),3,White);
                        NSake(27,18,16,Pink);
                    }
                    break;
                case 74:
                    if(p==Special)
                    {
                        x=R(43*Sin(a));y=-12-R(21*Sin(a/2));
                        Banki20(p,-x/3,x,y,h*8);
                        for(int j=1;j<=3;j++)Star(R(43*Sin(a-j*6)),-11-R(21*Sin(a/2-j*3)),3-j,Red);
                        if(t==8||t==9)Say19(-35,0,"这边！",Cream);
                    }
                    else if(p==Trick)
                    {
                        x=DNTrack(0,(5,-24),(8,24),(11,32),(13,0));
                        y=DNTrack(-12,(5,-30),(8,13),(9,-3),(10,13),(11,5),(12,11),(13,-12));
                        Banki20(p,x/3,x,y,a*2);
                        if(t>=5)Ripple19(26,23,21);
                        else Arc(0,-10,27,19,125+a,225+a,Blue);
                    }
                    else if(p==Treasure)
                    {
                        int k=Swing19(2,6,13,24);
                        DNTable(26,16,18);NBeam(-43,22,43);
                        Ribbon19(-k,1,k,a,Blue,Ice);
                        Banki20(p,-k,k,k*3/4-12,h*2);S7Sleep(27,-7+h);
                    }
                    else if(p==Skill)
                    {
                        int k=DNTrack(-12,(6,-12),(11,35),(13,0));
                        x=DNTrack(0,(4,5),(7,48),(10,48),(12,28),(13,0));
                        y=DNTrack(-12,(4,-12),(6,-21),(8,11),(12,11),(13,-12));
                        if(t<=4){Disk(-44+t*14,-12,7,Gold);Arc(-44+t*14,-12,4,7,0,359,Rose);}
                        else Say19(2,-34,t<9?"左左左！":"过啦！",Cream);
                        Banki20(p,k,x,y,t<=2?0:a*3);
                    }
                    else
                    {
                        int d=Swing19(2,6,13,30);
                        Banki20(p,0,0,-12,0);
                        for(int s=-1;s<=1;s+=2)Banki20(p,0,d*s,-10+h*s,s*13,true);
                        Phone20(-16,9);
                        for(int s=-1;s<=1;s+=2)for(int q=-1;q<=1;q+=2)
                            PSpringStroke(White,s*43,q*28,s*53,q*28,s*53,q*18);
                        if(t>=6)Star(-18,3,t==7?11:2,Ice);
                    }
                    break;
                case 75:
                    if(p is Special or Flourish)
                    {
                        NMoon(20,-14,27);
                        if(p==Flourish) Disk(DNTrack(-20,(8,20),(13,48)),-14,25,Night);
                        if(t>1&&t<=9)Wolf20(23,-7+h,p==Flourish);
                        Play20(id,p,-13,h);
                        if(t>=9)DNBlush(-13,h);
                        for(int i=0;i<4;i++)Paw20(-48+i*22,27+R(4*Sin(a+90*i)),Gold);
                    }
                    else if(p==Trick)
                    {
                        x=DNTrack(-32,(5,-32),(8,24),(10,43),(13,0));
                        y=4-DNPeak(5,9,17);Spin20(id,p,x,y,t>3&&t<8?46:0);
                        S7Butterfly(2+5*t,-3+h-DNPeak(5,13,23),Pink,t);
                        if(t>=7)ScSmoke(x-18,19,4,White);
                    }
                    else if(p==Treasure)
                    {
                        Play20(id,p,-8,h);
                        int r=20-Swing19(7,12,15,15);
                        for(int j=0;j<21;j++)
                        {
                            int u=1+r*j/14,v=15-R(23*Sin(j*4.2))+h;
                            Disk(u,v,2+R(6*Sin(j*9)),j>16?Cream:0x85505a);
                        }
                        NFeather(4+t*2,-7+h,80,14,White);
                    }
                    else
                    {
                        Play20(id,p,0,h);Paw20(22-2*t,-30+h,Pink);
                        if(t is >=4 and <=8){DNBlush(0,h);NightHeart(-26,-5-t,4,Pink);}
                        else if(t>8)Say19(0,30,"请、请不要…",Cream);
                    }
                    break;
                case 76:
                    if(p==Special)
                    {
                        for(int j=0;j<10;j++)
                        {
                            int b=36*j+12*t,r=14+(t*5+8*j)%31;
                            x=R(r*Cos(b));y=R(r*Sin(b));Drop19(x,y,Lilac);
                            Arc(0,0,r-4,r-4,b-11,b+11,j%2==0?Pink:White);
                        }
                        Play20(id,p,0,h);
                    }
                    else if(p==Trick)
                    {
                        for(int s=-1;s<=1;s+=2)
                        {
                            int c=s==1?Gold:Mint;
                            Ribbon19(-58,s*25,57,s*a,c,White);
                            Play20(s<0?id:77,Special,18*s,h*s,s<0);
                            for(int j=0;j<3;j++)Music20(s*(10+16*j),-32+R(6*Sin(a+j*60)),c);
                        }
                    }
                    else if(p==Treasure)
                    {
                        NBeam(-19,20,40);DNTable(27,13,15);
                        Play20(id,p,0,h);
                        int k=Swing19(2,6,11,18);
                        TeaCup(26-k,8-k/2);NSteam(25-k,3-k/2,8+h,White);
                        if(t>6){Guest20(77,44-t,2,true);DNSweat(14,-14);}
                    }
                    else if(p==Skill)
                    {
                        if(t<8) for(int s=-1;s<=1;s+=2)
                        {
                            Roll19(id,p,Key20,s*(4+t),h,s*6,true,Purple);
                            Bolt19(s*24,-24,s*(16+t),21);
                        }
                        Play20(id,p,0,h);
                        if(t>=8)Say19(0,-34,"失礼了",Cream);
                    }
                    else
                    {
                        Play20(id,p,0,h);
                        for(int j=0;j<6;j++)
                        {
                            int k=(t*2+j*3)%17;
                            x=R((9+k*3)*Cos(60*j+a/4));y=R((5+k*2)*Sin(60*j+a/4));
                            if(k<6)Music20(x,y,Gold);else S7Butterfly(x,y,Spectrum[j],k);
                        }
                    }
                    break;
                case 77:
                    if(p==Special)
                    {
                        Play20(id,p,-23,h);
                        for(int j=0;j<3;j++)
                        {
                            int k=(t+3*j)%9;
                            x=-14+8*k;y=10-j*12+h;
                            if(k<6)NPage(41,y,6,5,Gold);
                            else {NPage(41,y-6,6,2,Gold);NPage(41,y+6,6,2,Gold);}
                            Arc(x,y,9,11,-82,81,Mint);Arc(x,y,7,10,-71,72,White);
                        }
                        if(t>8)S7Surprise(-38,-22,Gold);
                    }
                    else if(p==Trick)
                    {
                        x=DNTrack(-38,(8,28),(9,32),(13,0));y=-DNPeak(4,8,14);
                        Spin20(id,p,x,y,t<7?0:(t-6)*72);
                        NBeam(x-19,y+19,38);NBeam(x-19,y+22,38);
                        for(int j=0;j<4;j++)Line(x-15,y+19+2*j,x+15,y+19+2*j,Cream);
                        for(int j=0;j<5;j++)NPage(49+(t>6?h*j:0),18-j*5-DNPeak(8,13,7*j),8,2,Plum);
                    }
                    else if(p==Treasure)
                    {
                        Play20(id,p,0,h);
                        int d=Swing19(3,7,13,24);
                        PSpringStroke(White,6,9,14,-d/2,19+d,-d);
                        if(t>4){DNSweat(14,-13);Arc(25,12,7,7,a,a+300,Silk);}
                    }
                    else if(p==Skill)
                    {
                        Play20(id,p,0,h,t>4);if(t>3)DNBlush(0,h);
                        NightHeart(24,-5-2*t,4,Pink);if(t>6)Say19(-11,-35,"哼！",Cream);
                    }
                    else
                    {
                        Play20(id,p,0,h);
                        for(int j=0;j<6;j++)
                        {
                            int b=a+j*60;
                            Arc(0,0,42+j,17+j,b,b+31,Ice);
                            Star(R((42+j)*Cos(b)),R((17+j)*Sin(b)),4,Spectrum[j]);
                        }
                    }
                    break;
                case 78:
                    if(p==Special)
                    {
                        int b=DNTrack(0,(4,0),(6,180),(10,180),(13,360));
                        for(int s=-1;s<=1;s+=2)
                        {
                            x=R(38*Cos(b))*s;y=R(38*Sin(b))*s;
                            NPage(x,y,8,10,Blue);Needle20(x,y,t is >=4 and <=8?-1:1);
                        }
                        Spin20(id,p,0,h,b);Arc(0,0,29,29,a,a+218,Red);
                    }
                    else if(p==Trick)
                    {
                        x=Swing19(6,11,13,32);
                        Play20(id,p,x,h);
                        for(int s=-1;s<=1;s+=2)Guest20(s==1?77:76,s*35-x/2,h*s,s==1);
                        if(t<7) Say19(0,-35,t<4?"？   ？":"！   ！",Cream);
                        else Bolt19(-45,-16,19,-16);
                    }
                    else if(p==Treasure)
                    {
                        x=DNTrack(-28,(10,30),(13,0));
                        NBeam(-50,22,101);Spin20(id,p,x,h,180+h*6);
                        Paw20(x-12,21,Red);Paw20(x+12,20,Ice);
                    }
                    else if(p==Skill)
                    {
                        x=DNTrack(-19,(7,41),(10,41),(13,0));
                        Guest20(79,x-26,4+h);
                        Spin20(id,p,x,-DNPeak(7,13,19),t>4?h*7:0);
                        if(t>5)Say19(14,26,"不是我！",White);else ScSmoke(x-15,18,4,White);
                    }
                    else
                    {
                        for(int s=-1;s<=1;s+=2)
                        {
                            Arc(39*s,0,21,31,0,359,Spectrum[(t+2+s)%7]);
                            Roll19(id,p,Key20,39*s,0,s*a,true,s<0?Cyan:Rose);
                            Line(39*s-14,-7+h,39*s-5,-16+h,Ice);
                        }
                        Spin20(id,p,0,h,-a);
                    }
                    break;
                case 79:
                    if(p==Special)
                    {
                        x=R(26*Sin(a));y=h;
                        Ripple19(0,25,53);Spin20(id,p,x,y,t>6?72*(t-6):0);
                        NSake(x,10,23,Red);
                        Stick20(x+19,y+12,15,-52+h*9,NCopper);
                        if(t>6)for(int j=0;j<5;j++)Drop19(x-17+j*9,12-j*h,Cyan);
                    }
                    else if(p==Trick)
                    {
                        int k=DNTrack(-103,(6,-115),(8,24),(9,31),(13,-45));
                        Play20(id,p,-9-Swing19(7,10,13,12),h);
                        Mallet20(2,h+4,k);
                        x=28+Swing19(7,10,13,11);
                        ScBear(x,6-DNPeak(7,13,29));
                        if(t>=5)Stars20(x,8,4+2*t,11,Gold);
                    }
                    else if(p==Treasure)
                    {
                        BowCastle20(-8,39,2);Ribbon19(-4,-2,-44,a,Rose,Gold);
                        Play20(id,p,-8,h);
                        for(int j=0;j<3;j++)NCloud(22+12*j,15-j*16+h,5,Cream,Pink);
                        NMoon(40,-31,12);
                    }
                    else if(p==Skill)
                    {
                        Play20(id,p,0,-Math.Abs(h*2));Guest20(78,33,h,true);
                        if(t>=3)Say19(0,-35,"我是公主！",Cream);
                        Stars20(-19,4,10,4,Rose);
                    }
                    else
                    {
                        Play20(id,p,-17,h);Mallet20(-6,7,-95+Swing19(3,6,13,126));
                        if(t>2)BowCastle20(30,19,Math.Min(4,t-2));
                        Stars20(31,0,27,10,Gold);
                    }
                    break;
                case 80:
                    if(p is Special or Trick)
                    {
                        Play20(id,p,0,h);
                        for(int s=-1;s<=1;s+=2)
                        {
                            int hit=(((p==Special?t:t/2+t)%2)*2-1)==s?1:0;
                            Drum20(s*22,9+hit*3,12,s<0?Ruby:Blue);
                            Stick20(s*15,-6+hit*6,10,s*(22+hit*21),Gold);
                            if(hit!=0)Bolt19(s*29,7,s*44,-8+h);
                            if(p==Trick)
                            {
                                for(int j=0;j<6;j++)
                                {
                                    int b=3+((j+f)*9)%23;
                                    NBox(s*(37+j*5),21-b,3,b,Spectrum[j]);
                                }
                            }
                        }
                        if(t>7)Arc(0,15,38+t,9+t,0,359,Ice);
                    }
                    else if(p==Treasure)
                    {
                        Spin20(id,p,0,h,t<8?R(25*Sin(a*2)):0);
                        if(t<8){Music20(27,-14+h,Cyan);Music20(-27,-14-h,Rose);}
                        else {NBeam(12,14,27);Stick20(18,3,10,h*16,Gold);DNSweat(-14,-10);}
                    }
                    else if(p==Skill)
                    {
                        Play20(id,p);
                        for(int s=-1;s<=1;s+=2)
                        {
                            x=s*R(24*Cos(a));y=s*R(27*Sin(a));
                            if(s==1&&t>7)y=20-DNPeak(10,13,24);
                            Stick20(x,y,10,s*2*a,Gold);Star(x,y-11,2,Ice);
                        }
                    }
                    else
                    {
                        Play20(id,p,0,h);Drum20(0,15,13,Red);
                        for(int j=-2;j<=2;j++)
                        {
                            int k=(t+j+4)%5;
                            NCloud(24*j,-30+k,5,Night,Purple);
                            if(k<2)Bolt19(24*j,-27,24*j,21);
                            else Drop19(24*j,13*k-34,Cyan);
                            if(j!=0)Music20(24*j,26-k*2,Ice);
                        }
                    }
                    break;
            }
        }
    }
}
