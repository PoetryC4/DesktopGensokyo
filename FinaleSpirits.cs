using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {

        void Wall20(int x,int y)
        {
            NBox(x-6,y-25,13,51,Navy);
            for(int j=0;j<8;j++)
            {
                NBox(x-5,y-24+j*6,11,5,j%2==0?Blue:Night);
                Dot(x+3,y-22+j*6,Cyan);
            }
            Arc(x,y,8,25,0,359,Mint);
            Arc(x,y,10,28,f*30,f*30+110,White);
        }

        void Tanuki20(int x,int y)
        {
            Disk(x-6,y-6,3,NWood);Disk(x+6,y-6,3,NWood);
            NOval(x,y,9,7,NCopper);NOval(x,y+2,7,4,Cream);
            for(int s=-1;s<=1;s+=2)
            {
                Disk(x+s*4,y-1,3,Velvet);Dot(x+s*3,y-1,Cream);
            }
            Line(x-1,y+2,x+1,y+2,Navy);Leaf20(x,y-7,NLeaf);
        }

        void Spirits20(int id,Pose p)
        {
            int t=f-2,h=Float9,a=30*t,x,y;
            switch(id)
            {
                case 66:
                    if(p==Special)
                    {
                        x=DNTrack(-16,(9,21),(11,21),(13,0));
                        y= -DNPeak(2,5,11)-DNPeak(5,9,18);
                        Spin20(id,p,x,y,t>7?h*4:0);
                        Ghost9(x-23,12-t*2,a);ScSmoke(x-12,20,4+h,Ice);
                        if(t>=7) Strip20(x+3+2*(t-7),-9+(t-7)*4,Gold);
                    }
                    else if(p==Trick)
                    {
                        Play20(id,p,0,t>5?h:0);
                        x=DNTrack(38,(7,4),(9,4),(12,42),(13,46));y=Tw(2,7,18,0)-DNPeak(9,13,10);
                        DNDango(x,y);
                        if(t<6)Leaf20(x+3,y+6,NLime);
                        if(t>=6){Guest20(67,-27,-10+h);Drop19(x-4,y+5+t,Cyan);}
                    }
                    else if(p==Treasure)
                    {
                        int b=Swing19(3,7,12,77);
                        Spin20(id,p,0,b/6,b);Guest20(67,37-2*t,-10+h,true);
                        Strip20(DNTrack(0,(8,28),(13,0)),DNTrack(-14,(8,19),(13,-14)),Gold);
                        if(t>=9)Stars20(1,-9,17,6,Gold);
                    }
                    else if(p==Skill)
                    {
                        Figure(id,p,0,0,0);
                        S7Butterfly(38-3*t,-25+h,Pink,t);
                        Strip20(t>7?(t-7)*9:0,-10+h,Gold);
                        Leaf20(21-4*t,-36+2*t,NLime);
                    }
                    else
                    {
                        Play20(id,p,-9,h);
                        int k=Tw(8,13,44,10);
                        Line(0,8,k+4,8,NWood);
                        for(int j=0;j<4;j++)
                            Ghost9(k-j*k/5,8-DNPeak(j+2,j+6,33),a+j*50);
                        if(t>=8)NightHeart(-32,-8-t,4,Pink);
                    }
                    break;
                case 67:
                    if(p==Special)
                    {
                        // A pair of apertures. Source vanishes by columns, leaving hair behind.
                        int left=-20,right=20,d=Tw(3,11,-24,24);
                        using var b=Effects.Paint(id,p,Key20);
                        for(int j=0;j<44;j++)for(int i=0;i<36;i++)
                        {
                            var rgb=b.GetPixel(2*i,2*j);if(rgb.A==0)continue;
                            int u=d+i-18;
                            Dot(u+(u<0?left:right),j-22+h,rgb.ToArgb());
                        }
                        Wall20(left,0);Wall20(right,0);
                        Stars20(t<6?left:right,0,23,8,Cyan);
                    }
                    else if(p==Flourish)
                    {
                        // A four-way maze. The paper charm stays in the first room
                        // while she gets out by passing through three corners.
                        for(int s=-1;s<=1;s+=2)
                        {
                            NBeam(-51,40*s,103);Wall20(51*s,0);
                            NBeam(s<0?-49:19,0,31);
                            NBox(-2,s<0?-39:10,5,31,NWood);
                            Line(0,10*s,0,39*s,Gold);
                        }
                        int u=DNTrack(-27,(3,-27),(5,27),(7,27),(9,-27),(11,-27),(13,0));
                        int v=DNTrack(-19,(5,-19),(7,19),(9,19),(11,-19),(13,0));
                        for(int j=0;j<3;j++)
                        {
                            int k=(t+11-j)%12;
                            Arc(R(27*Cos(30*k)),R(20*Sin(30*k)),7,9,a,a+217,Ice);
                        }
                        Strip20(-40,-19,Gold);
                        Play20(id,p,u,v,t is >=6 and <=9);
                    }
                    else if(p==Trick)
                    {
                        Play20(id,p,-13,h);Play20(66,Skill,38,3,true);
                        x=Tw(7,10,9,38);
                        Strip20(x,-7,Gold);
                        if(t<6)NFeather(x,5-t*2,-50,13,White);
                        else NSparks(x,0,t,6,Mint);
                    }
                    else if(p==Treasure)
                    {
                        Play20(id,p,-12,h);NPage(0,12,11,7,NCopper);
                        Disk(29,11,10,NWood);NOval(29,4,11,4,Gold);
                        NOval(29,4,9,2,Purple);
                        if(t<7)for(int j=0;j<3;j++)NSteam(27+j*3,2,t*4+j,Spectrum[(j+t)%7]);
                        else
                        {
                            ScSmoke(25,-6,13-t/2,Lilac);
                            for(int j=0;j<10;j++)Dot(-18+j,-7+h+(j*t)%4,NCoal);
                            Stars20(24,1,t*2,6,Pink);
                        }
                    }
                    else
                    {
                        Spin20(id,p,-20+h,0,12);
                        Wall20(-30,0);
                        int k=DNPeak(3,11,16);
                        Guest20(66,26,6-k);
                        MoonPlate20(26,18,12,h);Music20(0,-7-t,Gold);
                    }
                    break;
                case 68:
                    if(p==Special)
                    {
                        Play20(id,p,-13,h);
                        if(t<=6) Target20(32,4,11);
                        else {NOval(32,19,13,3,NCoal);ScSmoke(32,20-t*2,4+h,Night);}
                        NCloud(27,-28,9,Night,Plum);
                        if(t is >=3 and <=8)Bolt19(27,-27,32,8);
                        Stars20(32,4,t*2,7,Lilac);
                        Bolt19(-30,-11+h,-23,12);
                    }
                    else if(p==Trick)
                    {
                        x=R(24*Sin(a));y=h*3;
                        Ribbon19(x,y+12,x+(t>3&&t<9?37:-37),a,Mint,White);
                        Play20(id,p,x,y);
                        Bolt19(x,y+19,x+R(30*Cos(a)),y+31);
                    }
                    else if(p is Treasure or Skill)
                    {
                        int u=31-Swing19(2,8,13,17);
                        Play20(id,p,-u,h);Play20(p==Treasure?69:70,Special,u,-h,true);
                        if(p==Treasure)
                        {
                            Say19(0,-36,t<5?"东！":"西！",Gold);
                            Bolt19(-u+8,1,u-8,1);
                        }
                        else
                        {
                            NCloud(-u,-26,Math.Max(2,10-t),Night,Lilac);
                            NFeather(u-13,-8,210,18,Cream);
                            if(t>=6)Say19(17,27,"知道啦",Mint);
                        }
                    }
                    else
                    {
                        Play20(id,p,-15,h);NCloud(-14,23,12,Night,Purple);NCloud(37,13,9,Plum,Lilac);
                        Bolt19(0,17,37,6);
                        x=Tw(3,11,0,37);y=8-DNPeak(3,11,29);
                        NBox(x-7,y-5,14,10,White);PSpringStroke(Navy,x-7,y-5,x,y+1,x+6,y-5);Disk(x,y+1,1,Red);
                        if(t>7)Guest20(69,42,-3+h,true);
                    }
                    break;
                case 69:
                    if(p==Special)
                    {
                        Play20(id,p,0,h);
                        for(int j=0;j<4;j++)
                        {
                            int b=a+j*90;
                            x=R(36*Cos(b));y=R(30*Sin(b));
                            if(j==0&&t>=7){x=0;y=DNTrack(-38,(9,-36),(10,-16),(11,-24),(13,-19));}
                            MoonPlate20(x,y,10,2*h);
                        }
                        if(t>=8)S7Surprise(14,-19,Gold);
                    }
                    else if(p==Trick)
                    {
                        ScDial(0,0,32,2*a);Play20(id,p,0,h);
                        for(int j=0;j<4;j++)
                        {
                            int b=Math.Min(540,a*2)+j*90;
                            x=R(39*Cos(b));y=R(39*Sin(b));
                            if(j%2==1)NPage(x,y,4,6,Blue);else MoonPlate20(x,y,9,h);
                        }
                    }
                    else if(p==Treasure)
                    {
                        x=DNTrack(-28,(6,2),(9,27),(13,0));
                        int b=DNTrack(0,(6,0),(8,90),(10,90),(13,0));
                        MoonPlate20(Tw(6,9,4,-37),21,11,h);Spin20(id,p,x,b/8,b);
                        if(t>6) {Guest20(70,-44,6);DNSweat(x+14,-12);}
                    }
                    else if(p==Skill)
                    {
                        x=DNTrack(-36,(7,6),(10,8),(13,0));
                        Guest20(70,34,4,true);
                        Play20(id,p,x,-Math.Abs(h*3),t%2==0&&t>4);
                        MoonPlate20(x,23+h,11,h);
                        NightHeart(x+12,-18-t,4,Pink);
                    }
                    else
                    {
                        x=R(26*Sin(a));y=h*2;
                        Ripple19(0,32,53);Play20(id,p,x,y);MoonPlate20(x,y+20,24,h);
                        Stick20(x+14,y+13,16,-55+h*8,Gold);Drop19(x-22,y+14+h,Cyan);
                    }
                    break;
                case 70:
                    if(p==Special)
                    {
                        Play20(id,p);
                        for(int j=0;j<Math.Min(10,t+1);j++)
                        {
                            int b=36*j+a/6;
                            x=R(44*Cos(b));y=R(34*Sin(b));S7Bubble(x,y,7);
                            if(j%2==0)Music20(x,y,Gold);else NightHeart(x,y,3,Pink);
                        }
                        if(t>8)Say19(0,24,"准了！",Gold);
                    }
                    else if(p==Trick)
                    {
                        Play20(id,p,-13);Stick20(0,1,14,Tw(3,8,-95,-15),Gold);
                        int k=Tw(4,12,8,52);
                        Arc(-5,0,k,k*2/3,-63,63,Gold);
                        for(int j=0;j<4;j++)NPage(k+5,14*j-19+h,4,6,Amber);
                        if(t>=6)Say19(-13,-30,"准了！",Cream);
                    }
                    else if(p==Treasure)
                    {
                        for(int j=0;j<Math.Min(17,2*t+1);j++)
                        {
                            int b=j*360/17+a/4;
                            x=R(45*Cos(b));y=R(36*Sin(b));
                            Strip20(x,y,Gold);
                        }
                        Play20(id,p);NPage(0,9,6+Math.Min(9,t),7,NCopper);
                    }
                    else if(p==Skill)
                    {
                        Ribbon19(-4,1,-45,a,Ruby,Gold);
                        Spin20(id,p,0,0,t<8?0:14);
                        Stick20(9,6,14,t<8?h:56,Gold);
                        if(t<8)Stars20(0,0,26,8,Gold);else DNSweat(16,-12+h);
                    }
                    else
                    {
                        NCloud(0,11,16,Cream,Gold);Play20(id,p,0,-7+h);
                        for(int j=-2;j<=2;j++)
                        {
                            int b=(t+j+2)%5;
                            Guest20(66+j+2,j*22,28+b,b%2==0);Star(j*22,12+b,2,Gold);
                        }
                    }
                    break;
                case 71:
                    if(p==Special)
                    {
                        Play20(t<3||t>9?71:0,p,0,h);
                        Tanuki20(-18,8+h);Leaf20(1,-20+h,NLeaf);
                        if(t is 2 or 3 or 9 or 10)ScSmoke(2,3,10,White);
                        else Leaf20(39-2*t,-28+5*t,NLime);
                    }
                    else if(p==Trick)
                    {
                        Play20(id,p,-12,h);Line(-9,h-4,12,h-4,NWood);
                        NBox(10,h-8,6,6,NCopper);
                        x=15+3*t;y=-9-2*t;
                        if(t<4)Arc(x,y,t+2,t+2,0,359,Silk);
                        else if(t<8)NightHeart(x,y,7,Silk);
                        else Tanuki20(x,y);
                        NSteam(15,h-8,5+t,Silk);
                    }
                    else if(p==Treasure)
                    {
                        Play20(id,p,0,h);Drum20(0,11,10,Gold);
                        for(int s=-1;s<=1;s+=2)
                        {
                            Tanuki20(31*s,14+h*s*2);
                            Leaf20(s*20,21-Math.Abs(h)*7,NLime);
                        }
                        if(t>7)Say19(0,-33,"老了老了",Gold);
                    }
                    else if(p==Skill)
                    {
                        if(t<3||t>9)Play20(id,p,-17,h);
                        else
                        {
                            NSake(-18,13,14,Red);Line(-18,13,-18,-8,NWood);
                            S7Bloom(-18,-8,9,NLeaf);Tanuki20(-18,3+h);
                        }
                        Guest20(68,18+h,6);Guest20(69,50-h,6,true);Bolt19(25,0,44,0);
                        NSake(-2,10+h,6,Rose);
                    }
                    else
                    {
                        int face=(t/3) switch {0=>71,1=>62,2=>70,_=>71};
                        Play20(face,p,0,h,t%3==0);
                        for(int j=0;j<6;j++)Leaf20(R(33*Cos(a+j*60)),R(32*Sin(a+j*60)),NLime);
                        if(t%3==0)ScSmoke(0,0,10,Cream);
                        else Tanuki20(15,10);
                    }
                    break;
                case 72:
                    if(p==Special)
                    {
                        Play20(id,p,0,h);
                        if(t is >=1 and <=9)Mask20(0,-6+h,t/2);
                        else Say19(22,-28,"？",Pink);
                        Mask20(R(34*Cos(a)),R(32*Sin(a)),1+t/2);
                    }
                    else if(p is Trick or Treasure)
                    {
                        for(int j=0;j<4;j++)
                        {
                            int b=a+j*90;
                            x=R(34*Cos(b));y=R(31*Sin(b));
                            Mask20(x,y,j);
                            if(p==Trick)Gem(x+R((t%4)*5*Cos(b)),y+R((t%4)*5*Sin(b)),3,Spectrum[j]);
                            else S7Bloom(x/2,y/2,3,Pink);
                        }
                        Spin20(id,p,0,h,p==Trick?0:h*6);
                        if(p==Treasure&&t>7)DNBlush(0,h);
                    }
                    else if(p==Skill)
                    {
                        Play20(id,p,0,h);
                        x=Swing19(2,7,13,22);y=Swing19(2,7,13,22)-6;
                        Mask20(x,y,3);NightHeart(24,-8-t,4,Rose);
                        if(t is >=3 and <=9)DNBlush(0,h);
                    }
                    else
                    {
                        Play20(id,p,0,h);
                        for(int s=-1;s<=1;s+=2)Mask20(s*28,12+h*s,s+1);
                        int v=Tw(3,12,-38,-7);
                        Stars20(0,v,12,5,Gold);Mask20(0,v,0);
                    }
                    break;
            }
        }
    }
}
