static partial class StageArt
{
    sealed partial class Ink
    {
        void Gear10(int x,int y,int r)
        {
            for(int j=0;j<8;j++)
            {
                int a=f*20+j*45;
                int u=x+R(r*Cos(a)),v=y+R(r*Sin(a));
                NBox(u-2,v-2,5,5,Navy);NBox(u-1,v-1,3,3,Gold);
            }
            Disk(x,y,r,Navy);Disk(x,y,r-1,NCopper);Disk(x,y,r-2,Gold);
            Arc(x,y,r-2,r-2,180,320,Cream);Disk(x,y,r/2,Navy);
            Disk(x,y,r/3,0x5397b3);Dot(x-1,y-1,Ice);
        }
        void Bolt10(int x,int y)
        {
            Line(x-1,y+2,x+3,y-2,White);Line(x,y+3,x+4,y-1,Navy);
            NBox(x-3,y-2,5,5,Navy);NBox(x-2,y-1,3,3,Ice);
            Line(x-2,y-1,x,y+1,Blue);
        }
        void Cucumber10(int x,int y,int length)
        {
            for(int j=0;j<=length;j++)
            {
                int u=x+j/2,v=y-j;
                Line(u-3,v,u+3,v,NPine);Line(u-2,v,u+1,v,NLeaf);
                Dot(u+1,v,j%4==0?NPine:NLime);
            }
            NOval(x+length/2,y-length,3,2,NLime);Dot(x+length/2,y-length,Cream);
        }
        void Shield10(int x,int y)
        {
            Disk(x,y,12,Velvet);Disk(x,y,11,0x7085a1);Disk(x,y,10,Ice);Disk(x,y,9,White);
            Arc(x,y,11,11,210,290,White);
            for(int a=0;a<360;a+=60) Dot(x+R(10*Cos(a)),y+R(10*Sin(a)),Navy);
            Stamp(x-6,y-7,"......r......",".....rrr.....",".r...rrr...r.",".rrr.rrr.rrr.","..rrrrrrrrr..",
                "...rrrrrrr...","rr.rrrrrrr.rr",".rrrrrrrrrrr.","..rrrrrrrrr..","...rrrrrrr...",
                "..rrr.r.rrr..","......r......","......r......");
        }
        void Nitori10(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                {
                    int x=R(42*Sin(31*(f-1))*Sin((f-1)*14)),y=-Lift9(1,12,21)+Lift9(11,14,7);
                    for(int i=0;i<2;i++)
                    {
                        int u=x-9+i*12;
                        int height=Math.Min(45-y,4+t*7);
                        for(int j=0;j<height;j++)
                        {
                            int v=u-R(j*Cos(31*f)*.41)+R(1.5*Sin(j*15+f*31));
                            int w=Math.Min(2+j/10,(height-j)/2);
                            Line(v-w,y+j+7,v+w,y+j+7,Blue);
                            if(w>0)Line(v-w+1,y+j+7,v+w-1,y+j+7,Cyan);
                            if((j+4*f)%9<6)Dot(v,y+j+7,White);
                            if(j>height-10 && j%3==0)Dot(v+w+3,y+j+8,Ice);
                        }
                    }
                    if(Journey)Figure(39,f<11?Pose.Cruise:Pose.Shock,f%3,x,y,f>=4 && f<10);
                    for(int j=0;j<17;j++)
                    {
                        int k=(j*7+f*4)%34;
                        Gem(x+R((k+3)*.8*Cos(j*77)),y+k+11,1+j%3,Ice);
                    }
                    if(f>=11)Ripple(0,24,f-11,Cyan,47);
                    break;
                }
                case Pose.Trick:
                {
                    int e=Lift9(1,12,24),x=39;
                    Desk9(x,13,26);
                    NBox(x-15,-5,31,17,Velvet);NBox(x-14,-4,29,14,NPine);
                    for(int i=0;i<6;i++)NBox(x-12+4*i,0,2,8,(i+f)%3==0?NLime:Navy);
                    NBeam(x-17,-7-e,35);Gear10(x-e/2,-2-e/2,8);Gear10(x+8+e/2,-2-e,6);
                    Line(x,-8-e,x+6,-19-e,Navy);Disk(x+6,-19-e,3,f%2==0?Red:Ice);
                    int u=14+R(5*Sin(f*41)),v=-12+Float9;
                    for(int i=-1;i<=1;i++)Line(11+i,7,u+i,v,i==1?Navy:Ice);
                    Stamp(u-4,v-6,".ii...ii.","iii...iii","iiii.iiii","iiiiiiiii",".aaiiiaa.","..aaiaa..");
                    for(int j=0;j<2;j++)
                    {
                        int a=Tw(3,11,0,32);
                        Bolt10(28+j*12-a,-6+a-Lift9(3,11,28)-j*3);
                    }
                    if(f>11)S7Surprise(-13,-26+Float9,Gold);
                    break;
                }
                case Pose.Treasure:
                    Basket10(-35,21,0);
                    for(int i=0;i<4;i++)Cucumber10(-47+i*6,7,14+i%2*4);
                    Cucumber10(9,9,f<5?19:f<8?13:8);
                    if(f is >=4 and <=8)Scatter9(12,-7,10,NLime,22);
                    if(Journey)Figure(40,f>9?Pose.Wave:Pose.Walk,f%3,53-t*2,0,true);
                    Cucumber10(13+Tw(7,13,0,15),16-Lift9(7,14,10),16);
                    NSteam(-44,-17,10,Ice);
                    break;
                case Pose.Skill:
                {
                    int x=-Tw(1,4,0,26)+Tw(4,10,0,36)-Tw(11,14,0,10);
                    if(Journey)
                    {
                        Figure(0,f>=9?Pose.Shock:Pose.Stand,f%3,29,0,true);
                        Figure(1,f>=10?Pose.Shock:Pose.Stand,f%3,55,3,true);
                        if(f<10)
                        {
                            using var actor=Effects.Paint(39,Pose.Walk,f%8);
                            ScRaster(actor,x,0,f<4?2:3);
                            for(int j=0;j<4;j++)
                                Arc(x,18-(f*4+j*11)%44,21,5,10,165,j==0?White:Cyan);
                        }
                        else
                        {
                            Figure(39,Pose.Shock,1,x-8,0);
                            Cucumber10(x+5,14,20);S7Surprise(32,-28,Red);
                        }
                    }
                    Ripple(x,21,f%9,Cyan,24);
                    Star(x-14,17-f*3,2,Ice);
                    break;
                }
                case Pose.Flourish:
                {
                    int x=R(t*4*Sin(f*28)),y=6+Float9;
                    Pond9(21,Blue,66);
                    if(Journey)
                    {
                        NBox(x+20,y-32,5,35,Velvet);NBox(x+21,y-30,3,31,Gold);
                        NBox(x+19,y-33,12,7,Navy);NBox(x+27,y-32,3,5,Cyan);
                        Figure(39,Pose.Wave,f%3,x,y-13);
                        Gear10(x-33,y+7,7);
                        NOval(x,y+8,33,14,Navy);NOval(x,y+7,32,13,NCopper);
                        NOval(x,y+4,31,10,Gold);NOval(x,y-4,21,4,NPine);
                        Line(x-18,y-6,x+17,y-6,NLime);
                        for(int i=-1;i<=1;i++)
                        {
                            int u=x+17*i;Disk(u,y+7,7,Navy);Disk(u,y+7,6,Cyan);Disk(u,y+7,5,Blue);
                            Arc(u,y+7,4,4,185,286,White);Dot(u+3,y+9,Ice);
                        }
                    }
                    for(int j=0;j<6;j++)S7Bubble(-55+j*5,24-(f*4+j*13)%56,2+j%4);
                    break;
                }
            }
        }
        void Momiji10(Pose p)
        {
            int t=Open9;
            switch(p)
            {
                case Pose.Special:
                {
                    int x=42,y=Float9-9,r=9+t*2;
                    Disk(x,y,r+2,Velvet);Disk(x,y,r+1,White);Disk(x,y,r,Navy);
                    Disk(x,y,r-1,Blue);
                    for(int i=0;i<3;i++)
                    {
                        int u=x-3*t+(f*2+12*i)%(6*t+1);
                        int v=y+Math.Abs(x-u)/2;
                        for(int j=0;j<=r/2;j++)Line(u-j/2,v+j,u+j/2,v+j,j<4?White:NPine);
                    }
                    Arc(x,y,r-2,r-2,190,290,Ice);Arc(x,y,r/2,r/2,0,360,Ice);
                    Line(x-r,y,x+r,y,White);Line(x,y-r,x,y+r,White);
                    if(f>=7)
                    {
                        Line(-20,19,-20,-34,Gold);
                        for(int i=0;i<=22;i++)
                        {
                            int v=-32+R(2*Sin(i*13-f*45));Line(-21-i,v,-21-i,v+14,Red);
                        }
                        Leaf10(-31,-24,2);
                        if(f<12)S7Surprise(4,-32,Red);
                    }
                    break;
                }
                case Pose.Trick:
                {
                    int x=Lift9(1,13,18);
                    for(int i=0;i<5;i++)
                    {
                        int u=-48+i*20+f%5,v=24+4*(i%2);
                        NOval(u,v,4,3,NWood);for(int j=-1;j<=1;j++)Disk(u+3*j,v-5+Math.Abs(j),1,NCopper);
                    }
                    if(Journey)
                    {
                        Figure(40,f<6?Pose.Walk:Pose.Think,f%3,x,Float9);
                        int d=Lift9(2,11,18);
                        Line(x+8,9,x+23+d,10-d,Velvet);Line(x+8,8,x+23+d,9-d,Ice);
                        Star(x+22+d,8-d,3,White);
                        if(f==7||f==8)S7Surprise(x,-29,Amber);
                    }
                    Leaf10(61-7*f,-38+4*f,0);
                    break;
                }
                case Pose.Treasure:
                {
                    int x=-3*t;
                    NBox(-44,-26,9,50,NWood);NBox(-42,-24,4,46,NCopper);
                    NBeam(-49,-29,19);Leaf10(x-8,-20+Tw(6,12,0,40),2);
                    if(Journey)
                    {
                        Figure(40,f<7?Pose.Nap:Pose.Shock,f%3,x,-Lift9(6,10,14));
                        if(f>=5)Figure(33,Pose.Wave,f%3,51-Tw(5,9,0,25),0,true);
                    }
                    if(f<7)S7Sleep(1,-16);
                    else
                    {
                        S7Surprise(x,-30-Lift9(6,10,9),Ruby);
                        for(int j=0;j<Math.Min(f-6,6);j++)NPage(x+13+j%2*2,19-j*3,9,4,NCopper);
                    }
                    break;
                }
                case Pose.Skill:
                {
                    int a=f<11?188+R(42*Sin(f*68)):160;
                    // Ink the silhouette before the fur. Outlining each
                    // individual tuft would leave a seam across the tail.
                    for(int pass=0;pass<=1;pass++)
                    for(int i=0;i<=28;i++)
                    {
                        int u=-10+R(i*Cos(a)),v=11+R(i*Sin(a+17));
                        int r=R(7*Sin(i*6))+1;
                        if(pass==0)Disk(u,v,r+1,0x7c7492);
                        else
                        {
                            Disk(u,v,r,i<12?Silk:White);
                            if(i>16)Dot(u,v+r-1,Ice);
                        }
                    }
                    if(f<11)NightHeart(-32,-22+Float9,3+f%4,Pink);
                    else {NBeam(-45,10,37);S7Surprise(-16,-27+Float9,Red);}
                    Shield10(16,10);Scatter9(-30,5,7,Gold,33);
                    break;
                }
                case Pose.Flourish:
                {
                    Desk9(37,18,26);
                    NBox(15,-21,45,40,NWood);NBox(16,-20,43,38,Gold);
                    for(int i=0;i<=6;i++)Line(16+i*7,-19,16+i*7,17,NCopper);
                    for(int j=0;j<=5;j++)Line(16,-19+j*7,58,-19+j*7,NCopper);
                    for(int j=0;j<7;j++)
                    {
                        int u=19+j*7%42,v=j<3?-16:12;
                        if(j==5){u-=Tw(5,9,0,14);v-=Tw(5,9,0,21)+Lift9(3,9,16);}
                        Stamp(u-2,v-3,"..g..",".www.","wwdww","wdddw","wwdww","wwwww");
                    }
                    if(f>=9)NSparks(40,-9,9+f,11,Gold);
                    Leaf10(-28+Float9,-38+f*4,0);
                    break;
                }
            }
        }
    }
}
