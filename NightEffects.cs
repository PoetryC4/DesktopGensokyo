// Transparent visit and solo planes. Positions are two-pixel cells about the
// character centre; the actor's window and mouse target never grow with them.
static partial class StageArt
{
    sealed partial class Ink
    {
        static int NightColor(int id) => id switch
        {
            22=>Amber,23=>0xc1ff74,24=>Rose,25=>Ice,26=>Silk,27=>Lilac,28=>Mint,29=>Pink,_=>Gold
        };
        void Flame(int x,int y)
        {
            Stamp(x-3,y-5,"...r","..rR","..rRgr",".rRggRr","rRgwwgR","rRgwggR",".rgggR","..rrr");
        }
        void LightBug(int x,int y,int size)
        {
            Disk(x,y,size,0x9ce450);
            Dot(x,y,Cream);
            if (size>1) { Dot(x-1,y,White); Dot(x+1,y,White); }
        }
        void PaperLeaf(int x,int y,bool turned)
        {
            for(int j=0;j<9;j++)
            {
                int u=x-3+(turned ? j/3 : -j/3);
                Line(u,y+j-4,u+6,y+j-4,j==0||j==8?Iris:Cream);
                if(j is 2 or 4 or 6)Line(u+1,y+j-4,u+4,y+j-4,j==4?Red:Iris);
            }
        }
        void Bottle(int x,int y,int hue)
        {
            Stamp(x-4,y-6,"...ggg","...ava","...iwi","..iwwwi",".iwwwwwi","iwwwwwwwi",
                "iwwwwwwwi","iwwwwwwwi",".iwwwwwi","..iiiii");
            for(int j=0;j<4;j++) Line(x-3+j/3,y+j-1,x+3-j/3,y+j-1,hue);
            Dot(x-2,y-1,White); Dot(x-2,y,White);
        }
        void Bunny(int x,int y)
        {
            Stamp(x-5,y-6,".aa....aa",".ws....sw",".ws....sw",".wwaaaaww",".awwwwwwa","awRwwwwRwa",
                "awrswwsrwa",".awwwwwwa","..agggga","..awwwwa","..aa..aa");
        }
        void Lantern(int x,int y)
        {
            Stamp(x-4,y-6,"...vvv","..ddddd",".rRRRRRr","rRsgRgRRr","rRsgRgRRr","rRRgggRRr",
                "rRsgRgRRr",".rRgggRr","..ddddd","....g","...g.g");
        }
        public void NightToken(int id,int x,int y)
        {
            switch(id)
            {
                case 22:
                    Stamp(x-5,y-7,"....rrr","....ggg","...gwwgg","...gwggg","....rrr","...rrrrr","..gwwgggg",
                        ".ggwgggggg",".ggggggggg","..ggggggg","...ooooo");
                    break;
                case 23: LightBug(x,y,5); Star(x,y,8,Cream); break;
                case 24: Lantern(x,y); break;
                case 25: PaperLeaf(x-3,y,true); PaperLeaf(x+3,y,false); break;
                case 26: Bunny(x,y); break;
                case 27:
                    Disk(x,y,8,Plum); Disk(x,y,7,Lilac);
                    Stamp(x-6,y-2,"....wwwww","..wwrrdrrww","wwwrrddrRrwww","..wwrrdrrww","....wwwww");
                    break;
                case 28: Bottle(x,y,Mint); break;
                case 29: Disk(x,y,8,Cream); Disk(x+4,y-2,7,Velvet); Star(x+6,y+1,3,Pink); break;
                case 30: Flame(x,y); Star(x,y-6,2,Cream); break;
            }
        }
        void NightVisit(int id,bool enter)
        {
            int t=enter?f:9-f;
            int c=NightColor(id);
            if (id==26)
            {
                Arc(0,18,10+t,3,0,360,Rose);
                Arc(0,19,9+t,3,0,180,Silk);
                for(int j=0;j<3;j++) Star(-22+21*j,16-(t*4+7*j)%38,2,Gold);
                return;
            }
            if(id==24)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    int x=s*(12+2*t);
                    Line(x,-29,x,-9-t,Gold);
                    Lantern(x,-5-t);
                    Star(x,4+t*2,2,Pink);
                }
                return;
            }
            if (id==29)
            {
                int w=11+2*t;
                Arc(0,0,w,w,0,360,Cream);
                Arc(0,-1,w+1,w+1,180,282,Pink);
                for(int s=-1;s<=1;s+=2)
                {
                    Line(s*w,26,s*w,12-4*t,Mint);
                    for(int j=0;j<3;j++)Line(s*w,20-j*9,s*(w+6),14-j*9,Mint);
                }
                return;
            }
            for(int i=0;i<6;i++)
            {
                int a=i*60+t*16, x=R((8+t*3)*Cos(a)), y=R((9+t*3)*Sin(a));
                switch(id)
                {
                    case 22: Disk(x,y,2+(t+i)%4,i%2==0?Silk:White); Disk(x+3,y+1,2,Cream); break;
                    case 23: LightBug(x,y,1+(t+i)%2); LightBug(-30+i*4,10+R(Sin(a)*6),1); break;
                    case 25: if(i%2==0) PaperLeaf(x,y,t%2==0); else Star(x,y,2,c); break;
                    case 27:
                        Arc(0,0,10+t*3,5+t*2,i*60+t*4,i*60+t*4+41,i%2==0?Rose:Lilac);
                        Star(x,y,1,c); break;
                    case 28: Arc(x,y,3,3,0,360,c); Dot(x-1,y-1,White); break;
                    case 30:
                        if(i%2==0) Flame(x,y); else Star(x,y,2,Amber);
                        Line(x,y+1,x-2,y+4,Red);
                        break;
                }
            }
        }

        void Feast()
        {
            for(int s=-1;s<=1;s+=2)
            {
                int x=s*(18+Math.Min(5,f)*4), y=11-R(Sin(f*45)*5);
                Stamp(x-7,y-9,"g...........g","gg..ggggg..gg",".ggggggrgggg.","..ggggggggg..","..gwswswssg..",
                    "..gsdsdsdsg..","..gsssssssg..","...wwrwrww...","...vvvvvvv...","..vvpvpvpvv..","....d...d....");
                Stamp(x-4,y+2,"rrrrrrrrr",".rgggggr.","..rrrrr..","....g....","..ggggg..");
                Star(x,y-14,2,Gold);
                Lantern(s*24,-20+R(Cos(f*45)*3));
            }
            for(int j=0;j<6;j++) Star(-36+14*j, -30+(j*11+f*6)%25,1,j%2==0?Gold:Pink);
        }

        void Fireflies()
        {
            int span=17+Math.Min(f,5)*4;
            for(int j=0;j<28;j++)
            {
                int a=j*360/28;
                int x=R(span*Cos(a)), y=R((span-4)*Sin(a));
                if(f is 3 or 4 or 5)
                {
                    // A brief heart between two loose spirals.
                    x=R(34*Math.Pow(Sin(a),3));
                    y=R(-23*Cos(a)+10*Cos(2*a)+5*Cos(3*a)+2*Cos(4*a));
                }
                LightBug(x,y,(j+f)%4==0?2:1);
                if(j%4==0)Star(x+3,y-3,1,Cream);
            }
        }
        void Stall()
        {
            int w=18+Math.Min(3,Math.Min(f,7-f))*9;
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<3;j++) Line(s*w-j,-26,s*w-j,26,j==1?Amber:Wine);
                Lantern(s*(w-6),-16);
                if(f>=1)
                {
                    int x=s*(w-12);
                    Line(x-8,10,x+8,10,Velvet);
                    Line(x-7,11,x+7,11,Red);
                    for(int j=-1;j<=1;j++)
                    {
                        int u=x+j*5;
                        Line(u,3,u,15,Cream);
                        Stamp(u-1,4,"ogg","ggo","ogo","ggg","ogo");
                        if((f+j)%2==0) Stamp(u-1,-4-f%3,".w","w",".w","..w",".w");
                    }
                }
            }
            for(int x=-w-3;x<=w+3;x++)
            {
                int b=(x+50)/9%2;
                Line(x,-32,x,-26+b,b==0?Red:Wine);
                Dot(x,-31,Gold); Dot(x,-26+b,Silk);
                Line(x,14,x,18,x%10==0?Wine:Amber);
                Dot(x,13,Cream); Dot(x,19,Wine);
            }
        }
        void History()
        {
            for(int i=0;i<6;i++)
            {
                int a=i*60+21*f, r=40-(i+f)%6*4;
                int x=R(r*Cos(a)), y=R((r-7)*Sin(a));
                if(f>=5) { x=-37+i*15; y=-27+(7-f)*(i%2-1)*3; }
                PaperLeaf(x,y,f<5 && i%2==0);
                if(f>=5) Arc(x,y,4,4,0,360,Red);
                else Line(x,y+6,x/2,y/2,Ice);
            }
        }
        void Luck()
        {
            int y=17-Math.Min(f,4)*4;
            for(int i=-1;i<=1;i+=2)
            {
                int x=i*33;
                Bunny(x,y+R(6*Sin(f*50+i*90)));
                Arc(x,22,11,3,0,360,Rose);
                for(int j=0;j<4;j++)
                {
                    int u=x+i*(j-2)*6, v=14-(f*6+j*11)%43;
                    if(j==1) Stamp(u-2,v-3,".c.c",".ggg","gggg","ogg","og","g");
                    else Star(u,v,2+j%2,Gold);
                }
            }
        }
        void Wavelength()
        {
            for(int i=0;i<3;i++)
            {
                int r=17+(f*5+i*10)%31;
                Arc(0,-6,r,r*2/3,0,360,i==1?Pink:Lilac,3);
            }
            for(int x=-48;x<=48;x++)
            {
                if(Math.Abs(x)<12) continue;
                int y=-6+R(6*Sin(14*x+52*f));
                Dot(x,y,Red); Dot(x,y+1,Rose);
                if((x+48)%16==0) Star(x,y,2,White);
            }
        }
        void Pharmacy()
        {
            for(int s=-1;s<=1;s+=2)
            {
                int x=s*(24+Math.Min(5,f)*3);
                int hue=Spectrum[(f+(s==1?4:0))%7];
                Bottle(x,8,hue);
                for(int i=0;i<4;i++)
                {
                    int y=-(f*4+i*8)%33;
                    int dx=R(5*Cos(45*f+i*90));
                    Arc(x+dx,y,2+i%2,2+i%2,0,360,hue);
                    Dot(x+dx-1,y-1,White);
                }
                Line(x-5,14,x+5,14,Night);
            }
            Star(0,-26,3,Cream);
        }
        void Treasures()
        {
            for(int i=0;i<5;i++)
            {
                int x=(i-2)*20, y=-31+5*(i-2)*(i-2);
                if(f<i) { Star(x,y,1,White); continue; }
                Arc(x,y,9,9,0,360,Gold);
                if(f==i || f==6) Star(x+7,y-6,3,White);
                switch(i)
                {
                    case 0:
                        Disk(x,y,6,Blue); Disk(x,y,5,Mint); Star(x-1,y-1,3,White);break;
                    case 1:
                        Stamp(x-6,y-4,"ggggggggggggg","vvaaaaaaaaaav",".bvvvvvvvvvb.","..bbvvvvvbb..","...ggggggg...","....vvvvv....","...ggggggg...");break;
                    case 2:
                        Stamp(x-5,y-5,"...ggggg","..gRrrrRg",".gRRRrRRRg","grRRRrRRRrg","grRrRrRrRrg",
                            "gggrRrRrggg","...rRrRr","...ggggg"); Flame(x,y+2);break;
                    case 3:
                        Stamp(x-5,y-4,"..s.s.s.s..",".swswswsws.","swRwRwRwRws","swswswswsws",".swswswsws.","..RsswssR..","...RRRRR...");break;
                    case 4:
                        Line(x,y-6,x,y+6,Gold);
                        for(int j=-1;j<=1;j++)
                        {
                            Line(x,y+3,x+5*j,y-4+Math.Abs(j)*3,Gold);
                            Disk(x+5*j,y-4+Math.Abs(j)*3,2,Spectrum[(j+2)*2]);
                        }
                        break;
                }
            }
        }
        void Phoenix()
        {
            int reach = new[]{12,21,32,37,38,35,24,15}[f];
            for(int side=-1;side<=1;side+=2)
            {
                // Six tapering pinions, with the outer two arriving a beat late.
                for(int j=0;j<6;j++)
                {
                    int length=reach-2*j;
                    for(int t=0;t<=length;t++)
                    {
                        int x=side*(12+t);
                        int y=3-t*(4-j)/5-Math.Max(0,t-19)/2+j;
                        int w=1+Math.Min(3,(length-t)/3);
                        Line(x,y-w,x,y+w,Red);
                        Line(x,y-w+1,x,y+w-1,Amber);
                        if(t<length-2)Dot(x,y,Gold);
                        if(j==0 && t<length-6)Dot(x,y+1,Cream);
                    }
                }
                for(int j=0;j<6;j++)
                {
                    int x=side*(19+(6*j+2*f)%31),y=17-(f*7+j*13)%49;
                    if(j%2==0) Flame(x,y); else Star(x,y,2,Gold);
                }
            }
        }
        public void MoonScene(int id,Pose pose)
        {
            if(pose!=Pose.Special) { NightVisit(id,pose==Pose.Arrive); return; }
            switch(id)
            {
                case 22: Feast(); break;
                case 23: Fireflies(); break;
                case 24: Stall(); break;
                case 25: History(); break;
                case 26: Luck(); break;
                case 27: Wavelength(); break;
                case 28: Pharmacy(); break;
                case 29: Treasures(); break;
                case 30: Phoenix(); break;
            }
        }
    }
}
