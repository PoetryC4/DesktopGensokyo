// Autumn at the foot of the mountain. The colour of each leaf changes
// when it flips. A handful of the same props recur in the short encores.
static partial class StageArt
{
    sealed partial class Ink
    {
        void Leaf10(int x,int y,int j)
        {
            int c=(j%3) switch {0=>Red,1=>Amber,_=>Gold};
            int d=(f+j)%6,w=d is 2 or 5?2:5;
            Line(x,y,x-2,y+4,NWood);
            for(int a=-2;a<=2;a++)
            {
                int u=x+a*w/2,v=y-5+Math.Abs(a)*2;
                Line(x,y+2,u,v,c);Line(x+1,y+1,u+1,v+1,c);
                Line(x-1,y+1,u-1,v+1,c);Line(x,y,u,v+2,a==0?Cream:Ruby);
            }
        }
        void Spud10(int x,int y,bool dir,bool cut)
        {
            int s=dir?1:-1;
            for(int j=-6;j<=6;j++)
            {
                int h=y+j*s/3,w=3-j*j/14;
                Line(x+j,h-w-1,x+j,h+w+1,NWood);
                Line(x+j,h-w,x+j,h+w,j<3?Ruby:Wine);
                Dot(x+j,h-w,Rose);
            }
            Dot(x-2,y+1,Amber);Dot(x+3,y,Red);
            if(cut)
            {
                NOval(x-4*s,y-2,3,3,Gold);Arc(x-4*s,y-2,3,3,150,360,Cream);
                NSteam(x-4*s,y-6,9+f%7,Cream);
            }
        }
        void Basket10(int x,int y,int count)
        {
            Arc(x,y-10,12,15,175,360,NWood);Arc(x,y-10,11,14,175,360,Gold);
            for(int j=0;j<count;j++)
                Spud10(x-9+(j%3)*9,y-14-j/3*6,(j+f/4)%2==0,false);
            for(int j=0;j<15;j++)
            {
                int w=17-j/3;
                Line(x-w,y+j-13,x+w,y+j-13,NWood);
                for(int k=-w+1;k<w;k++)
                    Dot(x+k,y+j-13,j%4==0?NCopper:(k+2*(j/4)+20)%5==0?Amber:Gold);
            }
            NBeam(x-18,y-14,37);
        }
        void Rice10(int x,int y,int h,int angle)
        {
            int u=x+R(h*Cos(angle)),v=y+R(h*Sin(angle));
            Line(x,y,u,v,NLeaf);Line(x+1,y,u+1,v,NPine);
            for(int i=2;i<h;i+=3)
            {
                int a=i%2==0?angle-30:angle+30;
                int r=x+R((h-i)*Cos(angle)),s=y+R((h-i)*Sin(angle));
                Line(r,s,r+R(5*Cos(a)),s+R(5*Sin(a)),i<h*3/4?Gold:NLeaf);
                if(i<h*3/4)Dot(r+R(4*Cos(a)),s+R(4*Sin(a))-1,Cream);
            }
        }
        void Shizuha10(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                    for(int j=0;j<23;j++)
                    {
                        int age=(f*6+19*j)%93;
                        int x=R((26+j%6*7)*Cos(f*23+41*j)),y=-41+age*3/4;
                        if(Math.Abs(x)<16 && y>-26 && y<8)continue;
                        Line(x-6,y+3,x-2,y+1,Amber);Leaf10(x,y,j);
                    }
                    for(int i=0;i<Math.Min(f*2,22);i++)
                        Leaf10(-59+i*6,23+i%4*2,i);
                    break;
                case Pose.Trick:
                {
                    int x=-5*t;
                    if(t>0)
                    {
                        for(int j=0;j<56;j++)
                        {
                            int u=-49-R(j*Sin(j*4)*.12),v=23-j;
                            Line(u-6,v,u+4,v,NWood);Line(u-3,v,u+2,v,NCopper);
                            if(j%9<5)Dot(u-2,v,Amber);
                        }
                        for(int i=0;i<8;i++)
                        {
                            int u=-61+6*i,v=-25-(i*11)%13;
                            Line(-53,-5,u,v,NWood);
                            NCloud(u,v,t, i%2==0?Amber:Ruby,Red);Leaf10(u,v-7,i);
                        }
                    }
                    if(Journey)
                    {
                        Figure(36,Pose.Sit,Math.Clamp(Math.Min(f-2,13-f),0,4),x,0);
                        Figure(33,Pose.Walk,f%8,52-(f-2)*9,4,true);
                    }
                    for(int j=0;j<3;j++) Leaf10(-20+15*j+R(6*Sin(f*42+90*j)),-40+(f*5+j*23)%69,j);
                    break;
                }
                case Pose.Treasure:
                {
                    int x=55-Tw(1,7,0,33)+Tw(11,14,0,33);
                    if(Journey)Figure(37,f<7?Pose.Walk:Pose.Wave,f%3,x,-Lift9(6,10,7),true);
                    if(f>6 && f<12)NightHeart(17,-30+Float9,6,Rose);
                    int u=Tw(0,5,33,10)-Lift9(7,13,28),v=Tw(0,6,8,-3)+Lift9(7,13,20);
                    Spud10(u,v,false,true);
                    if(f is >=8 and <=11) S7Surprise(-16,-26,Ruby);
                    Scatter9(7,1,7,Gold);
                    break;
                }
                case Pose.Skill:
                {
                    int x=-Tw(4,8,0,33)+Tw(11,14,0,33);
                    if(Journey)Figure(36,f<5?Pose.Wave:Pose.Sit,f<5?1:Math.Min(4,Math.Min(f-5,13-f)),x,0);
                    if(f<=6)Figure(1,Pose.Walk,f,20+6*f,1);
                    if(f is >=7 and <=13)
                    {
                        int a=(f-7)*69;
                        Arc(x+20,21,10,3,0,a,NCopper);
                        Line(x+9,9,x+20+R(10*Cos(a)),21+R(3*Sin(a)),NWood);
                    }
                    Leaf10(-33+R(9*Sin(f*30)),-44+4*f,1);
                    break;
                }
                case Pose.Flourish:
                {
                    int w=4+t*3;
                    Desk9(33,14,29);
                    NPage(41,2,10,11,NCopper);NPage(31-w/2,2,w/2,11,NCopper);
                    int x=Tw(2,10,-29,40),y=-40+Tw(2,10,0,42);
                    Leaf10(x,y,0);Star(x+6,y-4,1+f%4,Gold);
                    if(f>9)Arc(40,2,9,9,0,Math.Min(360,67*(f-9)),Ruby);
                    Scatter9(28,-7,9,Amber);
                    break;
                }
            }
        }
        void Minoriko10(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                {
                    Basket10(-33,21,5);
                    // The charcoal brazier glows through its vents.
                    NOval(31,10,17,13,NWood);NBox(15,0,33,12,NCopper);
                    NOval(31,0,18,5,NCoal);Arc(31,0,18,5,0,362,Gold);
                    for(int j=0;j<6;j++)
                    {
                        int x=18+5*j;NBox(x,7,3,6,NCoal);NBox(x,9,3,2,j%2==f%2?Amber:Gold);
                        NSteam(x,-4,9+(4*j+f*3)%15,Cream);
                    }
                    if(f<8)Spud10(Tw(0,6,-26,31),-3-Lift9(0,6,24),true,false);
                    else
                    {
                        int d=Tw(8,12,0,8);Spud10(31+d,-12,false,true);Spud10(31-d,-12,true,true);
                        NightHeart(31,-30+Float9,4,Pink);
                    }
                    break;
                }
                case Pose.Trick:
                {
                    int x=R(Sin((f-1)*54)*3*t);
                    for(int j=0;j<15;j++)
                    {
                        int h=Math.Clamp((f-j%7)*5,0,16+j%4*5);
                        if(h>0)Rice10(-56+j*8,20+j%2*4,h,-90+R(20*Sin(f*29+23*j)));
                    }
                    if(Journey)
                    {
                        bool trip=f is 10 or 11;
                        Figure(37,trip?Pose.Shock:Pose.Wave,f%3,x,trip?5:-R(13*Math.Abs(Sin(f*60))));
                        if(trip)NSparks(x,19,20,13,Gold);
                    }
                    Scatter9(3,-7,12,Gold,46);
                    break;
                }
                case Pose.Treasure:
                {
                    int x=Tw(1,7,0,30)-Tw(7,12,0,46)+Tw(12,14,0,16);
                    int b=f<7?x-23:7+Tw(11,15,0,25);
                    if(f<8)Basket10(b,7+Float9,7-f/2);
                    if(Journey) Figure(37,f is 11 or 12?Pose.Shock:Pose.Walk,f%8,x,f%2*2,f>7 && f<11);
                    if(f>=8)Basket10(b,20-Lift9(10,14,12),Math.Max(0,5-(f-10)*2));
                    for(int j=0;j<4;j++)
                    {
                        int a=j*2+1;
                        if(f>=a && f<12-j)Spud10(-20-j*5-Math.Min(14,f-a),Tw(a,a+3,0,19+j),j%2==0,false);
                        if(f>11)Spud10(b+(f-11)*(3*j-5),6-Lift9(11,15,12+j*5)+3*j,j%2==0,false);
                    }
                    Scatter9(-10,11,5,Amber,30);
                    break;
                }
                case Pose.Skill:
                    if(Journey)Figure(36,Pose.Wave,f%3,51-t*2,0,true);
                    if(f<8)
                    {
                        NSteam(-12,-20,10+f,White);NSteam(13,-19,11+f,White);
                        Spud10(-17,-8-Lift9(0,8,18),false,false);
                    }
                    else NightHeart(-15,-24-Float9,5,Rose);
                    Spud10(Tw(4,11,40,8),8-Lift9(4,11,13),true,true);
                    break;
                case Pose.Flourish:
                {
                    int x=37,y=-8;
                    NBeam(x-10,21,21);NBox(x-3,y,7,29,NWood);
                    for(int i=0;i<6;i++)
                        Rice10(x,y,15+t*2,60*i+f*(f+7));
                    Disk(x,y,6,Ruby);Disk(x,y,4,Gold);Star(x,y,3,Cream);
                    for(int i=0;i<6;i++)Rice10(-24-i*6,26,12+t+i*3,-85+Float9*6);
                    Scatter9(25,-12,10,Gold,45);
                    break;
                }
            }
        }
        void Paper10(int x,int y,bool dark)
        {
            int c=dark?Velvet:White;
            int edge=dark?Lilac:Iris;
            Disk(x,y-5,3,edge);Disk(x,y-5,2,c);
            NBox(x-6,y-2,13,4,edge);NBox(x-5,y-1,11,2,c);
            for(int j=0;j<=6;j++)
            {
                Line(x-j/2-1,y+j,x+j/2+1,y+j,edge);
                if(j<6)Line(x-j/2,y+j,x+j/2,y+j,c);
            }
            Line(x-2,y+1,x+2,y+1,Ruby);Dot(x,y+1,Gold);
        }
        void Hina10(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                {
                    int x=R(6*t*Sin(25*f));
                    for(int i=0;i<2;i++)Arc(x,11,23+i*7,9+i*5,f*42+i*120,f*42+i*120+225,i==0?Rose:Lilac);
                    if(Journey)Figure(38,Pose.Wave,f%3,x,-Lift9(1,14,8),f%4<2);
                    for(int i=0;i<10;i++)
                    {
                        int a=39*f+36*i,u=x+R(31*Cos(a)),v=R(29*Sin(a));
                        if(i%2==0)Paper10(u,v,false);else S7Bubble(u,v,3+(i+f)%4);
                    }
                    break;
                }
                case Pose.Trick:
                    if(Journey) Figure(26,f<8?Pose.Shock:Pose.Wave,f%3,45,-Lift9(8,12,8),true);
                    for(int j=0;j<7;j++)
                    {
                        int q=Math.Clamp(f-j,0,6);
                        int x=45-q*5+R(9*Cos(f*25+j*59)),y=-30+6*q+R(6*Sin(f*39+j*59));
                        if(q<6)NCloud(x,y,3,Plum,Velvet);
                    }
                    Paper10(16,6,f>=7);
                    if(f>7){NMoon(46,-31,7);NSparks(46,-31,12,9,Gold);}
                    break;
                case Pose.Treasure:
                {
                    int x=Tw(4,8,0,36),y=Tw(1,4,-39,-22)+Tw(4,8,0,39)-Lift9(4,8,24);
                    for(int j=0;j<8;j++)Line(x-7+j/3,y+j,x+7-j/3,y+j,j==1?Gold:NCopper);
                    Line(x,y,x-3,y-8,NLeaf);Daisy(x-3,y-8,4);
                    if(f is >=4 and <=6) NSparks(0,-21,15,12,Gold);
                    for(int j=0;j<5;j++)
                    {
                        int a=Tw(4,9,0,Math.Abs(j-2)*21)-Tw(10,15,0,Math.Abs(j-2)*19);
                        Paper10(10+Math.Sign(j-2)*a,Tw(4,9,9,24)-Lift9(4,9,8+j*4)+j,false);
                    }
                    Scatter9(0,-17,7,Lilac,30);
                    break;
                }
                case Pose.Skill:
                {
                    int x=Tw(1,6,54,33)+Tw(6,10,0,22);
                    if(Journey)Figure(14,f<7?Pose.Walk:Pose.Shock,f%3,x,-Lift9(6,11,9),true);
                    for(int i=0;i<5;i++) S7Bubble(20+R(7*Cos(f*22+72*i)),3+R(23*Sin(f*22+72*i)),2+(i+f)%4);
                    Paper10(9+Lift9(2,14,14),8+Float9,false);
                    if(f>6 && f<11) S7Surprise(x,-29,Ruby);
                    break;
                }
                case Pose.Flourish:
                    Pond9(19,Plum,67);
                    for(int j=0;j<9;j++)
                    {
                        int x=(f*3+j*17)%125-62,y=19+j%3*7;
                        NOval(x,y,8,3,Wine);Line(x-6,y-1,x+6,y-1,Gold);
                        NBox(x-4,y-10,9,9,Ruby);NBox(x-3,y-9,7,7,Amber);
                        Gem(x,y-6,2+j%2,Cream);Star(x,y-15-(f*3+5*j)%28,2,Pink);
                        if(j%3==0)Paper10(x,y-16,false);
                    }
                    break;
            }
        }
    }
}
