static partial class StageArt
{
    sealed partial class Ink
    {
        void Medicine9(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                    if(f is >=3 and <=12)
                    {
                        int x=Tw(3,6,53,35)+Tw(6,10,0,19);
                        Figure(14,f<6?Pose.Walk:Pose.Shock,f%3,x,-Lift9(6,10,9),true);
                        if(f>=6)Stamp(x-4,-36-Float9,".vvvvvvv.","vwwwwwwwv","vwdwwwdwv","vwddwddwv",
                            "vwwwwwwwv",".vvwwwvv.","..vwvwv..","..vvvvv..");
                    }
                    for(int j=0;j<11;j++)
                    {
                        int a=29*f+j*360/11,d=21+(j+2*f)%5*4+t*3;
                        int x=R(d*Cos(a)),y=R(d*.68*Sin(a))-3;
                        if(Math.Abs(x)<15 && y>-23 && y<6)continue;
                        int r=2+(j+f)%6;
                        S7Bubble(x,y,r);
                        if(r>=5)
                            Stamp(x-3,y-3,".vvvvv.","vwwwwwv","vwdwdwv","vwdwdwv",".vwwwv.","..w.w..");
                    }
                    Bell9(-38,19,10+t*4,-1);Bell9(29,22,7+t*2,-1);
                    break;
                case Pose.Trick:
                    for(int side=-1;side<=1;side+=2)
                    {
                        for(int j=0;j<4;j++)
                        {
                            int x=side*(21+12*j),height=5+Math.Max(0,t-j)*5;
                            Bell9(x,18+j%2*4,height,side);
                            if(f>4+j && f<14) S7Doll(x,-height+5-R(6*Math.Abs(Sin(j*72+f*40))),j+f);
                        }
                    }
                    Scatter9(-15,-1,10,Pink,38);
                    break;
                case Pose.Treasure:
                {
                    int x=56-Tw(1,6,0,21)+Tw(6,10,0,20);
                    if(Journey) Figure(13,f<7?Pose.Walk:Pose.Shock,f%3,x,-Lift9(6,10,10),true);
                    S7Doll(x-14,9+Float9,f);
                    if(f<7) NightHeart(17,-18,3+t/2,Pink);
                    else
                    {
                        S7Bubble(22,3,3+(f-7)%6);
                        S7Surprise(42,-26+Float9,Ruby);
                        for(int j=0;j<5;j++)Daisy(-33+9*j,-32+(f-7)*6+j%3*4,3);
                    }
                    break;
                }
                case Pose.Skill:
                {
                    int x=18+t*4;
                    if(Journey)Figure(31,Pose.Sit,Math.Min(4,Math.Min(f-2,13-f)),0,0);
                    for(int s=-1;s<=1;s+=2)
                    {
                        int a=f*27+s*45,u=s*x;
                        Line(u,-8,u+R(14*Cos(a)),R(14*Sin(a))-8,Gold);
                        Disk(u+R(14*Cos(a)),R(14*Sin(a))-8,4,White);
                        Gear10(u,-8,8);
                        Line(10*s,6,u,12,Silk); Disk(u,12,5,NWood);Disk(u,12,4,Cream);
                        Line(u-2,12,u+2,12,NCopper);
                        if(f>=8)NSparks(u,12,7+f%4,8,Gold);
                        Line(u,7,u,-1,NWood);Line(u+1,7,u+1,-1,NCopper);
                    }
                    break;
                }
                case Pose.Flourish:
                    for(int side=-1;side<=1;side+=2)
                    {
                        int x=side*(22+4*t);
                        Bell9(x,21,20+4*t,side);
                        int arc=R(8*Sin(f*26)),u=x+arc;
                        Line(x,-25,u,2,Gold);Line(x+side*11,-26,u+side*13,2,Gold);
                        S7Doll(u+side*6,-4,f);
                        Arc(u+side*6,0,13,8,0,180,Lilac);
                        Arc(u+side*6,2,13,8,0,180,Rose);
                    }
                    Crescent(0,-30,8);Scatter9(0,-8,12,Ice);
                    break;
            }
        }

        void Yuuka9(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                    for(int s=-1;s<=1;s+=2)
                    {
                        for(int j=5;j>=0;j--)
                        {
                            int x=s*(16+9*j),h=4+NLimit(f*2-j*2,t)*((j%3)+4),y=23-h;
                            Line(x,24,x+Float9,y,NPine); Line(x+1,24,x+Float9+1,y,NLeaf);
                            for(int k=0;k<2;k++)NOval(x+s*(3-6*k),y+h/2+4*k,4,2,k==0?NLeaf:NLime);
                            if(h>8) Sunflower9(x+Float9,y,Math.Min(6,h/4));
                        }
                        S7Butterfly(s*(20+R(10*Sin(18*f))),-32+Float9*2,s<0?Rose:Cyan,f);
                    }
                    break;
                case Pose.Trick:
                {
                    YuukaShade(-16,-23,11+2*t);
                    int r=f<6?2+2*f:Math.Max(2,14-(f-6)*2);
                    if(f is >=5 and <=12)
                    {
                        int tip=Tw(5,7,25,72),radius=1+Lift9(5,13,10);
                        for(int i=-radius;i<=radius;i++)
                        {
                            int col=Math.Abs(i)<=radius/2?White:Spectrum[(i+20+f)%7];
                            Line(17,4,tip,4+i,col);
                        }
                        for(int j=0;j<7;j++)Arc(24+6*j,4,4,10+j%3,220,482,Spectrum[(f+j)%7]);
                    }
                    for(int j=0;j<7;j++) Arc(20,4,r,r,j*51+f*21,j*51+f*21+51,Spectrum[j]);
                    Disk(20,4,r/2,White);Star(19,2,3,Gold);
                    if(f>10)for(int j=0;j<6;j++)Daisy(20+j*9,17+R(Sin(f*30+j*40)*3),3);
                    break;
                }
                case Pose.Treasure:
                    NMoon(49,-31,5+t);
                    for(int s=-1;s<=1;s+=2)
                    {
                        Desk9(s*38,12,14); TeaCup(s*39,6);
                        Sunflower9(s*58,16-Float9,4+t/2);
                    }
                    YuukaShade(-18,-23,10+t*3);
                    if(Journey)
                    {
                        using var body=CastArt.YuukaWithoutParasol(Pose.Sit,f<5?f-1:f<11?8:14-f);
                        PlaceCel(body,0,0);
                    }
                    S7Butterfly(24+f,-18+Float9*2,Pink,f);
                    break;
                case Pose.Skill:
                {
                    int rise=f<8?0:(f-7)*4;
                    for(int j=0;j<4;j++)
                    {
                        int x=31+8*j,y=-10-6*(j%2);
                        Line(46,24,x,y+5,NLeaf);Sunflower9(x-rise/2,y+rise,5);
                    }
                    int angle=R(8*Math.Abs(Sin(f*36)));
                    for(int s=-1;s<=1;s+=2)
                    {
                        Arc(17,-4+s*6,5,5,0,360,Ruby);
                        Line(20,-4+s*5,49,-4-s*angle,Navy);Line(23,-5+s*4,49,-5-s*angle,White);
                    }
                    if(f>=8) S7Butterfly(-17-f,-10+Float9,Cyan,f);
                    break;
                }
                case Pose.Flourish:
                    for(int j=0;j<20;j++)
                    {
                        int a=j*18+f*7,x=R((22+t*5)*Cos(a)),y=R((22+t*2)*Sin(a));
                        if(j%2==0)Sunflower9(x,y,3+t/2);else Daisy(x,y,4);
                    }
                    ScCrown(0,-39+Float9);break;
            }
        }
        void Aya9(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                    if(f<7)
                    {
                        Figure(0,Pose.Yawn,Math.Min(5,f),47,0,true);
                        Lens9(12,1,6);
                        if(f>=3)NSparks(12,1,5+(f-3)*4,14,Cream);
                    }
                    else
                    {
                        News9(36,-20+Tw(7,10,0,19),0);
                        News9(-35,8-Float9,1);
                        Ripple(36,-3,f-7,Gold,34);
                    }
                    for(int j=0;j<4;j++)NFeather(-30-j*9,-23+Float9+j*6,f*19,9,Navy);
                    break;
                case Pose.Trick:
                    for(int j=0;j<12;j++)
                    {
                        int q=(f*8+11*j)%128-64,y=(j%2==0?-26:21)+R(8*Sin(f*35+j*32));
                        if(j%3==0)PaperLeaf(q,y,j%2==0);else Leaf10(q,y,j);
                    }
                    for(int i=0;i<5;i++)
                    {
                        int start=158+f*14+18*i;
                        Arc(0,1,48+4*i,24+2*i,start,start+123,i%2==0?Ice:Cyan);
                    }
                    int tilt=R(37*Sin(f*43));
                    int cx=11+R(9*Cos(tilt)),cy=8+R(9*Sin(tilt));
                    Line(10,8,cx,cy,NWood);Line(10,9,cx,cy+1,Gold);
                    for(int branch=-3;branch<=3;branch++)
                    {
                        int angle=tilt+branch*24;
                        int u=cx+R(15*Cos(angle)),v=cy+R(15*Sin(angle));
                        for(int k=-2;k<=2;k++)
                            Line(cx+k,cy+k,u,v,branch%2==0?Red:Ruby);
                        Line(cx,cy,u,v,branch%2==0?Gold:Amber);
                    }
                    Disk(cx,cy,2,Gold);
                    break;
                case Pose.Treasure:
                {
                    ReadOnlySpan<int> route=[0,0,-13,-32,-49,-27,0,29,52,39,25,10,-13,-7,0,0];
                    int x=route[f],y=-Lift9(2,9,21);
                    if(Journey)
                    {
                        int dx=route[f-1]-x;
                        using var arm=Effects.Paint(33,Pose.Cruise,f%3);
                        ScRaster(arm,x+dx,y+5,3);
                        Figure(33,f==9?Pose.Shock:Pose.Cruise,f%3,x,y,dx>0);
                        if(f is 4 or 8 or 9)NSparks(x,y,13,11,Gold);
                    }
                    for(int j=0;j<9;j++)
                    {
                        int u=(j*41+f*13)%113-56;
                        NFeather(u,-27+6*j,f*15-j*26,7,NCoal);
                    }
                    break;
                }
                case Pose.Skill:
                    for(int s=-1;s<=1;s+=2)
                    for(int j=0;j<=Math.Min(9,f);j++)
                    {
                        int u=s*(22+10*(j%4)+j/4*3),v=18-8*(j/4);
                        Disk(u,v,6,Navy);Disk(u,v-1,5,White);Line(u-3,v-1,u+2,v+1,0x8ea6cf);
                    }
                    NFeather(12,5,300+Float9*12,21,Velvet);
                    NSteam(19,-8,10+f,Ice);
                    Desk9(0,13,19);
                    if(f>8)S7Surprise(-13,-30+Float9,Gold);
                    break;
                case Pose.Flourish:
                    for(int j=0;j<5;j++)
                    {
                        int a=f*17+j*72,x=R(54*Cos(a)),y=R(34*Sin(a));
                        if(Math.Abs(x)<22)PaperLeaf(x,y,j%2==0);
                        else News9(x,y,new[]{0,4,8,10,40}[j]);
                    }
                    Lens9(11,4,5);
                    break;
            }
        }

        void Komachi9(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special: case Pose.Flourish:
                {
                    bool dusk=p==Pose.Flourish;
                    int x=Tw(1,5,0,-25)+Tw(4,12,0,51)-Tw(11,14,0,26),y=12+Float9;
                    Pond9(19,dusk?Navy:Blue,27+t*7);
                    if(dusk)
                    {
                        NMoon(-39,-26,6+t);
                        for(int j=0;j<6;j++)
                        {
                            int u=(j*23+f*3)%127-63;
                            if(Math.Abs(u-x)<28)continue;
                            Lantern(u,11+Float9);Line(u-7,20,u+7,20,Gold);
                        }
                    }
                    else for(int j=0;j<3;j++)Ghost9(x-21+16*j,-24-R(6*Sin(f*31+j*42)),f*25+j);
                    if(Journey)
                    {
                        Figure(34,f>=8 && f<=10?Pose.Yawn:Pose.Special,f>=8 && f<=10?f-6:f%3,x,y-17);
                        Line(x+5,y-10,x+30+Float9*3,y+13,NWood);
                        Line(x+4,y-10,x+29+Float9*3,y+13,Gold);
                        Arc(x+29,y+6,11,9,0,162,Ice);
                        for(int k=0;k<10;k++)
                        {
                            int r=31-k*2;
                            Line(x-r,y+k,x+r,y+k,k%4==0?NWood:k==1?Gold:NCopper);
                        }
                        Line(x-32,y,x-36,y-5,Gold);
                        Line(x+32,y,x+36,y-5,Gold);
                    }
                    break;
                }
                case Pose.Trick:
                {
                    for(int i=0;i<9;i++)
                    {
                        int u=Tw(4,11,-56+14*i,42+i%3*8);
                        Leaf10(u,-18+(i*5+3*f)%26+Tw(8,12,0,13),i+f);
                    }
                    for(int j=0;j<4;j++)Arc(0,1,57+j*2,30+j,40+f*14,160+f*14,j==1?White:Cyan);
                    int a=Tw(1,10,-63,38)-Tw(10,15,0,88);
                    int x=8+R(39*Cos(a)),y=7+R(39*Sin(a));
                    for(int k=-1;k<=1;k++)Line(7,7+k,x,y+k,k==0?Gold:NWood);
                    for(int i=0;i<=30;i++)
                    {
                        int u=x-i/2-i*i/64,v=y-R(i*(.6+.4*Cos(a)));
                        int w=4-i/7;
                        Line(u-w,v,u+w,v,Navy);
                        if(w>0)Line(u-w+1,v,u+w-1,v,Ice);
                        Dot(u-w,v,White);
                    }
                    Disk(x,y,4,Wine);Disk(x,y,3,Red);Star(x,y,2,Gold);
                    break;
                }
                case Pose.Treasure:
                    if(f<8) S7Sleep(-29,-3);
                    else
                    {
                        Figure(35,f>11?Pose.Stand:Pose.Special,f%3,Tw(8,11,53,39),0,true);
                        S7Surprise(-17,-27+Float9,Rose);
                    }
                    Pond9(21,Cyan,30+t*6);
                    Line(8,6,33,-19-Float9,NWood);Line(33,-19-Float9,39,24,White);
                    NOval(39,20+Float9,3,2,Red);
                    break;
                case Pose.Skill:
                    if(Journey)Figure(34,Pose.Sit,Math.Min(4,Math.Min(f-2,13-f)),0,0);
                    Desk9(38,9,20);NBox(20,-14,36,24,NWood);NBox(22,-12,32,20,Cream);
                    for(int j=0;j<6;j++)
                    {
                        int u=25+5*j;Line(u,-11,u,6,NCopper);
                        for(int k=0;k<3;k++)NOval(u,-9+5*k+(f+j)%4,2,1,k==0?Ruby:Gold);
                    }
                    Ghost9(-37,Float9,f*41);GoldCoin(-37+Tw(3,12,0,51),-Lift9(3,12,20),5);
                    break;
            }
        }

        void Eiki9(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(23+4*t);
                        NBox(x-15,-31,31,51,Velvet);NBox(x-13,-29,27,46,Navy);
                        NBeam(x-17,-32,35);NBeam(x-17,17,35);
                        for(int j=0;j<3;j++)
                        {
                            int y=-22+j*16;
                            Arc(x-6,y,5,5,0,360,Gold);
                            if(f>=j*3+2+(s+1))
                            {
                                Line(x-10,y-4,x-2,y+4,Red);Line(x-2,y-4,x-10,y+4,Red);
                            }
                            if(j==0)Crescent(x+6,y,5);
                            if(j==1)GoldCoin(x+6,y,4);
                            if(j==2)NBox(x+3,y-3,7,7,Ice);
                        }
                        Ripple(x,-20+(f/5)*14,f%5,Red,18);
                    }
                    int angle=-74+R(48*Math.Abs(Sin(f*55)));
                    int tip=11+R(24*Cos(angle)),top=8+R(24*Sin(angle));
                    for(int i=-2;i<=2;i++)
                        Line(11+i,8,tip+i,top,Math.Abs(i)==2?NWood:i<0?Gold:Cream);
                    for(int i=0;i<3;i++)
                    {
                        int u=11+R((14+4*i)*Cos(angle)),v=8+R((14+4*i)*Sin(angle));
                        Line(u-1,v,u+1,v,Ruby);Dot(u,v+1,Ruby);
                    }
                    Disk(tip,top,2,Red);Dot(tip,top,Gold);
                    if(f%3==2)NSparks(tip,top,6,7,Gold);
                    ScCrown(0,-25+Float9);break;
                case Pose.Trick:
                {
                    int x=40,r=11+2*t;
                    NOval(x,-2,r+3,r+5,Gold);NOval(x,-2,r+1,r+3,Navy);
                    NOval(x,-2,r,r+2,Blue);
                    if(f>=3 && f<13)
                    {
                        Figure(34,Pose.Nap,f%3,x,-1,true);
                        S7Sleep(23,0);
                    }
                    Arc(x,-2,r+2,r+4,140+f*14,208+f*14,White);
                    Star(x+r,-3+Float9,3,White);
                    break;
                }
                case Pose.Treasure:
                {
                    int level=Lift9(1,14,24);
                    for(int j=0;j<level;j+=4)NBeam(-19+j/4,20-j,39-j/2);
                    if(Journey)Figure(35,Pose.Treasure,f%3,0,-level);
                    for(int side=-1;side<=1;side+=2)
                    {
                        Line(side*31,-32,side*31,21,Cream);
                        for(int k=0;k<=12;k++)Line(side*31,20-4*k,side*(k%3==0?37:34),20-4*k,Gold);
                        Line(side*31,-level+6,side*47,-level+6,Rose);
                        Star(side*31,21-3*f,3,White);
                    }
                    break;
                }
                case Pose.Skill:
                    Desk9(39,8,19);NPage(39,-6,12,11,NCopper);
                    Line(39,-15,39,2,Ruby);
                    Arc(44,-3+Float9,4,4,0,360,Red);
                    TeaCup(13,4+Float9);NSteam(14,1+Float9,10+f,Ice);
                    for(int j=0;j<4;j++)GoldCoin(-23-11*j,19-(f+j)%3*4,4);
                    break;
                case Pose.Flourish:
                    int dip=R(10*Sin(f*34));
                    Line(-41,-22-dip,41,-22+dip,Gold);ScCrown(0,-24);
                    for(int s=-1;s<=1;s+=2)
                    {
                        int y=dip*s,x=s*41;
                        Line(x,-22+y,x-16,8+y,White);Line(x,-22+y,x+16,8+y,White);
                        NSake(x,8+y,17,Gold);
                        if(s==1)NightHeart(x,-2+y,7,Rose);
                        else Spellbook(x,-1+y,Purple);
                        Star(x-s*3,-13+y-f,2+(f%3),Gold);
                    }
                    break;
            }
        }
    }
}
