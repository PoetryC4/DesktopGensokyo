static partial class StageArt
{
    sealed partial class Ink
    {
        void Sun19(int x,int y,int r)
        {
            if(r<2){Star(x,y,2,Gold);return;}
            Disk(x,y,r,Red);Disk(x,y,r-1,Amber);
            for(int a=0;a<360;a+=36)
            {
                int b=a+f*19,h=r+2+R(2*Sin(a+f*26));
                Line(x+R(r*Cos(b)),y+R(r*Sin(b)),x+R(h*Cos(b+13)),y+R(h*Sin(b+13)),Gold);
            }
            Disk(x,y,r*3/4,Gold);Disk(x,y,r/2,Cream);
            Arc(x,y,r*2/3,r*2/3,f*26,100+f*26,White);
        }
        void Rod19(int x,int y,int a)
        {
            for(int k=-13;k<=13;k++)
            {
                int u=x+R(k*Cos(a)),v=y+R(k*Sin(a)),ring=Math.Abs(k);
                Disk(u,v,ring is 8 or 12?5:4,Navy);
            }
            for(int k=-13;k<=13;k++)
                Disk(x+R(k*Cos(a)),y+R(k*Sin(a)),3,NCopper);
            for(int k=-12;k<=12;k++)
            {
                int u=x+R(k*Cos(a)),v=y+R(k*Sin(a));
                if(Math.Abs(k) is 8 or 11)
                    Line(u-R(Sin(a)*3),v+R(Cos(a)*3),u+R(Sin(a)*3),v-R(Cos(a)*3),Gold);
                else Dot(u+R(Sin(a)*2),v-R(Cos(a)*2),Amber);
            }
            Disk(x+R(13*Cos(a)),y+R(13*Sin(a)),3,Red);
        }
        void Okuu19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    int x=Tw(1,6,19,2)+Tw(6,11,0,45),y=Tw(1,6,-4,-32)+Tw(7,11,0,36);
                    Rod19(-19,12,-65+f*3);
                    if(f<11)Sun19(x,y,Math.Min(14,f*2+1));
                    else
                    {
                        int radius=Tw(11,14,10,21),core=Tw(11,15,14,1);
                        Sun19(x,y,core);
                        for(int j=0;j<18;j++)
                        {
                            int a=j*20+f*5;
                            Disk(x+R(radius*Cos(a)),y+R(radius*Sin(a)),j%3,j%2==0?Gold:Amber);
                        }
                        Say19(-20,-35+Float9,"好亮",Cream);
                        Pat19(12,3,3,-5);
                    }
                    break;
                }
                case Pose.Trick:
                {
                    int x=Tw(5,11,0,30)-Tw(11,14,0,30);
                    if(Journey)Roll19(52,p,f%3,x,-Lift9(5,10,8),Swing19(5,9,11,17));
                    int u=Tw(1,7,15,51)-Tw(8,11,0,4)-Tw(11,15,0,34);
                    int v=Tw(0,4,0,16)-Tw(10,14,0,13);
                    Rod19(u,v,Tw(1,9,-80,535)-Tw(10,15,0,238));
                    for(int j=0;j<4;j++)Line(u-17-j,v-6+j*4,u-17-j-(j+f)%9,v-6+j*4,Ice);
                    if(f>=9)ScWord(43,-32+Float9,true,Rose,2);
                    break;
                }
                case Pose.Treasure:
                {
                    Figure(51,Pose.Think,f%3,-41,0);
                    if(Journey)Roll19(52,p,f%3,0,0,Swing19(1,8,15,29));
                    ScWord(14,-33+Float9,true,Gold,2);
                    for(int j=0;j<5;j++)
                    {
                        int x=24+7*j,y=-28+R(5*Sin(f*27+j*54));
                        if(j%2==0)ScWord(x,y,true,Spectrum[j]);else Gem(x,y,4,Spectrum[j]);
                    }
                    if(f>=7)Drop19(-27,-29+f,Cyan);
                    break;
                }
                case Pose.Skill:
                {
                    NOval(0,22,20+2*f,3,NCoal);
                    for(int s=-1;s<=1;s+=2)
                    for(int j=0;j<5;j++)
                    {
                        int h=(j*12+4*f)%60;
                        ScSmoke(s*(17+h/2)+R(4*Sin(j*44+f*25)),17-h,Math.Min(7,2+h/11+(f>=11?3:0)),j%2==0?0x58517b:NCoal);
                    }
                    if(f is 7 or 8 or 11 or 12)Say19(0,-34+Float9,"咳",Silk);
                    break;
                }
                case Pose.Flourish:
                {
                    int x=33,y=-7,u=x-23+3*f;
                    Sun19(x,y,18);
                    Disk(u,y,18,Navy);Arc(u,y,18,18,f*24,80+f*24,Lilac);
                    if(f is >=6 and <=9)Arc(x,y,19,19,0,360,Cream);
                    for(int j=0;j<5;j++)Gem(-51+j*14,-32+R(10*Cos(f*23+j*62)),3,Spectrum[j]);
                    break;
                }
            }
        }

        void Rose19(int x,int y,int r)
        {
            Line(x,y,x,y+2*r+1,NPine);
            for(int i=0;i<r;i++)Line(x+i,y+r+2,x+r,y+3,NLeaf);
            for(int i=0;i<5;i++)
            {
                int u=x+R(r*.6*Cos(72*i)),v=y+R(r*.6*Sin(72*i));
                Disk(u,v,r/2,Wine);Disk(u,v-1,r/2,Red);
            }
            Disk(x,y,r/2,Ruby);Arc(x,y,r/2,r/2,-120,70,Pink);Dot(x,y,Gold);
        }
        void Hat19(int x,int y)
        {
            NOval(x,y-5,10,5,NCoal);NBox(x-10,y-6,21,6,NCoal);
            NBox(x-10,y-4,21,3,Gold);NOval(x,y,15,2,NCoal);
            for(int s=-1;s<=1;s+=2)Disk(x-8+s*3,y-4,3,Gold);
            Disk(x-8,y-6,4,NLeaf);Disk(x-8,y-6,3,Velvet);Arc(x-8,y-6,2,2,40,200,Mint);
        }
        void Koishi19(Pose p)
        {
            switch(p)
            {
                case Pose.Special:
                {
                    NBeam(-62,15,125);NBox(-57,19,6,18,NWood);NBox(51,19,6,18,NWood);
                    Figure(1,Pose.Walk,f%8,28+f,Float9);
                    if(f is >=4 and <=13)
                    {
                        Roll19(53,Pose.Sit,5+f%3,0,-4,Swing19(6,10,14,13));
                        int shift=R(3*Cos(f*72));
                        for(int s=-1;s<=1;s+=2)
                        {
                            NBox(s*5-2,15,5,5+s*shift,Velvet);NBox(s*5-3,20+s*shift,7,3,NPine);
                        }
                        if(f>=7)ScWord(-22,-27+Float9,true,Gold,2);
                    }
                    S7Butterfly(-55+2*f,-6+Float9,Mint,f);
                    break;
                }
                case Pose.Trick:
                {
                    int a=Tw(1,5,0,180)+Tw(10,14,0,180);
                    int y=-Swing19(1,6,14,16)+Float9;
                    if(Journey)Roll19(53,p,f%3,0,y,a);
                    if(f is >=5 and <=10)
                    {
                        Pat19(-10,y,-10,y+17);
                        Pat19(9,y,20,y+R(5*Sin(f*82)));
                    }
                    Figure(50,f<9?Pose.Walk:Pose.Shock,f%3,Tw(2,12,52,35),-Lift9(9,13,7),f>=9);
                    if(f>=9)ScWord(42,-30-f%4,false,Gold);
                    Arc(0,y,30,30,a+f*6,a+90+f*6,Mint);
                    break;
                }
                case Pose.Treasure:
                {
                    Figure(0,Pose.Look,f%3,47,0,f>8);
                    if(f is >=2 and <11)
                    {
                        if(f<9)Figure(53,p,1+f%2,0,0);
                        else Roll19(53,p,1,0,-f+6,0,true);
                        Hat19(Tw(1,5,0,16),Tw(1,5,-13,10));
                    }
                    if(f>=4)Rose19(Tw(5,11,15,33),-3-Lift9(3,13,14)+Tw(10,14,0,12),6);
                    if(f>=10)ScWord(47,-27+Float9,true,Red);
                    S7Butterfly(-29+f*3,-32+R(5*Sin(f*40)),Pink,f);
                    break;
                }
                case Pose.Skill:
                {
                    int x=Tw(1,3,0,-45)+Tw(3,12,0,90)-Tw(12,14,0,45);
                    if(Journey)
                    {
                        for(int k=3;k>0;k--)
                            Roll19(53,Pose.Walk,(f+8-k)%8,Math.Max(-53,x-12*k),R(5*Sin((f-k)*40)),2,true,k==3?NPine:k==2?NLeaf:Mint);
                        Figure(53,Pose.Walk,f%8,x,R(5*Sin(f*40)));
                    }
                    for(int i=0;i<3;i++)
                    {
                        int u=x+2+7*i,v=-33+R(5*Sin(f*47+i*41));
                        Disk(u,v,2,Mint);Line(u+2,v,u+2,v-6,Mint);Line(u+2,v-6,u+5,v-4,Gold);
                    }
                    break;
                }
                case Pose.Flourish:
                {
                    for(int d=0;d<3;d++)
                    for(int i=0;i<180;i++)
                    {
                        if((i+f*2+44*d)%60<9)continue;
                        double a=i*2;
                        int x=R((53-10*d)*Math.Pow(Sin(a),3));
                        int y=R((2.3-.44*d)*(-13*Cos(a)+5*Cos(a*2)+2*Cos(a*3)+Cos(a*4)))-4;
                        Disk(x,y,1,d==0?Rose:d==1?Gold:Mint);
                    }
                    int u=R(36*Sin(f*24)),v=R(-13*Sin(f*48));
                    if(Journey)Figure(53,p,f%3,u,v,u<0);
                    Rose19(-u,-v,5);
                    break;
                }
            }
        }
    }
}
