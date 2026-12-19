// Flower View and Mountain of Faith. All props, shadows and moving actors
// share the same two-pixel grid. A travelling actor leaves the fixed cel
// only between drawings 2 and 13, returning before the final hold.
static partial class StageArt
{
    internal static string GrandMountainBody(int id,Pose p) => (id,p) switch
    {
        (31,Pose.Skill) or (32,Pose.Treasure) or (33,Pose.Treasure)
        or (34,Pose.Special or Pose.Skill or Pose.Flourish)
        or (35,Pose.Treasure) or (36,Pose.Trick or Pose.Skill)
        or (37,Pose.Trick or Pose.Treasure) or (38,Pose.Special)
        or (39,Pose.Special or Pose.Skill or Pose.Flourish)
        or (40,Pose.Trick or Pose.Treasure) or (41,Pose.Trick or Pose.Treasure)
        or (42,Pose.Flourish) or (43,Pose.Special or Pose.Trick or Pose.Skill)
            => "00------------10",
        (_,Pose.Treasure) => "0001112221102210",
        (_,Pose.Skill) => "0011201122212100",
        (_,Pose.Flourish) => "0001112122221100",
        (_,Pose.Trick) => "0001111222112110",
        _ => "0000111222222110"
    };

    sealed partial class Ink
    {
        bool Journey => f is >=2 and <=13;
        int Open9 => Math.Min(6,Math.Min(f*2,(15-f)*2));
        int Float9 => R(2*Sin(f*48));
        int Lift9(int begin,int end,int height) =>
            f<=begin || f>=end ? 0 : R(height*Sin(180.0*(f-begin)/(end-begin)));

        public void GrandMountain(int id,Pose p)
        {
            switch(id)
            {
                case 31: Medicine9(p); break;
                case 32: Yuuka9(p); break;
                case 33: Aya9(p); break;
                case 34: Komachi9(p); break;
                case 35: Eiki9(p); break;
                case 36: Shizuha10(p); break;
                case 37: Minoriko10(p); break;
                case 38: Hina10(p); break;
                case 39: Nitori10(p); break;
                case 40: Momiji10(p); break;
                case 41: Sanae10(p); break;
                case 42: Kanako10(p); break;
                case 43: Suwako10(p); break;
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
        }

        // Fan out, hang at the apex then fall away. Each object keeps its
        // own colour and phase, like the scatter after the last beat.
        void Scatter9(int cx,int cy,int n,int hue,int radius=36)
        {
            for(int j=0;j<n;j++)
            {
                int q=(f+3*j)%16,a=196+j*148%151;
                int x=cx+R(radius*Cos(a)*(q+3)/17),y=cy+q*q/9+R(radius*Sin(a)*q/14);
                if(Math.Abs(x)>70 || Math.Abs(y)>50 || Math.Abs(x)<15 && y<4 && y>-22)continue;
                Star(x,y,1+q%3,hue);
                if(q%2==0)Dot(x-R(2*Cos(a)),y-R(2*Sin(a)),hue);
            }
        }
        void Pond9(int y,int color,int width)
        {
            for(int j=0;j<8;j++)
            {
                int r=width-3*Math.Abs(4-j);
                Line(-r,y+2*j,r,y+2*j,j<4?color:Night);
                for(int i=0;i<4;i++)
                {
                    int x=(f*3+i*34+j*17)%(r*2)-r;
                    Line(x,y+2*j,Math.Min(r,x+3+(i+j)%7),y+2*j,(i+j)%3==0?White:Cyan);
                }
            }
            Arc(0,y+6,width+2,9,15+f*4,175+f*2,Ice);
        }
        void Bell9(int x,int y,int h,int side)
        {
            for(int j=0;j<h;j++)
            {
                int u=x+side*R(Sin(120.0*j/h)*7);
                Line(u-1,y-j,u+1,y-j,NPine);Dot(u,y-j,NLeaf);
            }
            for(int j=0;j<3;j++)
            {
                int v=y-h+j*7;
                if(v>y-3)break;
                int u=x+side*(6-j);
                Line(u,v,u-5*side,v-3,NLeaf); Line(u-5*side,v-3,u-8*side,v,NLime);
                Stamp(u-8*side-3,v,"..iii..",".iwwwi.",".iwwwi.","iwwwwwi","iwiiiii","i..i..i");
                Dot(u-8*side,v+6,Gold);
            }
            for(int j=0;j<h/2;j++)
            {
                int u=x-side*j,w=Math.Min(j,h/2-j)/2;
                Line(u-w,y-j,u+w,y-j,NLeaf);Dot(u,y-j,NLime);
            }
        }
        void Sunflower9(int x,int y,int r)
        {
            for(int a=0;a<360;a+=30)
            {
                int u=x+R(r*Cos(a+Float9*3)),v=y+R(r*Sin(a+Float9*3));
                Disk(u,v,Math.Max(1,r/2),a%60==0?Gold:Amber);
                Line(x,y,u,v,Cream);
            }
            Disk(x,y,r*2/3+1,NWood);Disk(x,y,r*2/3,NCopper);
            Dot(x-1,y-1,Gold); Dot(x+1,y,Amber);
        }
        void Parasol9(int x,int y,int w)
        {
            Line(x-1,y,x-1,y+30,NWood);Line(x,y,x,y+30,Gold);
            Arc(x-3,y+30,3,3,0,184,Gold);
            for(int i=-w;i<=w;i++)
            {
                int h=R(Math.Sqrt(1-i*i/(double)(w*w))*w*.46);
                int rib=(i+w)*8/(2*w+1);
                Line(x+i,y-h,x+i,y,rib%2==0?White:Silk);
                Dot(x+i,y-h-1,Ruby);
                Dot(x+i,y+Math.Abs(i%6)/3,Pink);
            }
            for(int i=-3;i<=3;i++)Line(x,y-w/2,x+i*w/4,y,0xe89faf);
            Star(x,y-w/2-2,2,Gold);
        }
        void Lens9(int x,int y,int r)
        {
            NBox(x-r-3,y-r+1,2*r+7,2*r,Velvet);
            NBox(x-r,y-r-2,r,3,Velvet); NBox(x-r+1,y-r-1,r-1,2,White);
            NBox(x-r-3,y-r+2,2*r+7,2,0x8ea6cf);
            Disk(x,y,r,Navy);Disk(x,y,r-1,White);Disk(x,y,r-2,Blue);
            Disk(x,y,r-3,Velvet);Dot(x+1,y-1,Cyan);Dot(x+r+2,y,Red);
        }
        void News9(int x,int y,int id,bool cover=true)
        {
            NBox(x-12,y-15,26,33,NWood);NBox(x-13,y-16,26,33,Velvet);
            NBox(x-12,y-15,24,31,0xfff0c9);
            NBox(x-10,y-13,20,3,Ruby);Line(x-10,y-9,x+9,y-9,Velvet);
            for(int j=0;j<10;j++)
            {
                int h=y-6+j*2;
                Line(x-10,h,x+6+j%4,h,0x977063);
                Dot(x-7+(j*7)%10,h,Cream);
            }
            if(cover)
            {
                NBox(x-10,y-7,19,15,Navy);
                using var actor=Effects.Paint(id,Pose.Shock,1);
                for(int u=0;u<18;u++)for(int v=0;v<14;v++)
                {
                    Color c=actor.GetPixel(u*4,v*4+4);
                    if(c.A!=0)Dot(x-10+u,y-7+v,c.ToArgb()&0xffffff);
                }
                Star(x+8,y+6,2,Gold);
            }
        }
        void Ghost9(int x,int y,int phase)
        {
            for(int i=0;i<10;i++)
                Disk(x+R(Sin(i*25+phase)*i*.7),y+i,Math.Max(0,4-i/2),Ice);
            NOval(x,y-2,6,6,Mint);Disk(x,y-3,5,White);
            Dot(x-2,y-3,Navy);Dot(x+2,y-3,Navy);Dot(x,y-1,Blue);
            Line(x-5,y-6,x,y-11,Cyan);Line(x,y-11,x+5,y-6,Cyan);
        }
        void Desk9(int x,int y,int w)
        {
            NBeam(x-w,y,2*w+1);
            for(int s=-1;s<=1;s+=2)
            {
                int u=x+s*(w-4);
                NBox(u-2,y+4,5,10,NWood);Line(u-1,y+4,u-1,y+12,NCopper);
                NBox(u-3,y+13,7,2,Gold);
            }
        }
        void MountainEncore(int id,int t,int hand,int h)
        {
            int x=hand+4*t,y=h-Lift9(0,8,19);
            switch(id)
            {
                case 31: 
                    Bell9(-25,20,9+t*4,-1);S7Doll(x,y,f);NightHeart(x,y-13,3,Pink);
                    break;
                case 32:
                    YuukaShade(-15,-23,12+t*2);
                    for(int j=0;j<10;j++)
                    {
                        int u=17+j*4,v=-34+(j*7+f*8)%47; Line(u,v,u-1,v+4,Cyan);
                    }
                    Sunflower9(27,12-t,2+t);
                    break;
                case 33:
                    Lens9(12,4,5);
                    if(f%2==0)NSparks(12,4,6+t,9,Cream);
                    if(f>1)News9(28,-10+f,0);
                    if(f>4)News9(-31,9-f,1);
                    break;
                case 34:
                    Line(hand,h,34,-21,NWood);Line(34,-21,34,18-5*t,Cream);
                    NMoon(34,18-5*t,7);Arc(34,20,10+t,3,0,360,Ice);
                    break;
                case 35:
                    News9(31,1,0,false);NBox(23,16-6*t,16,6,Ruby);Disk(31,12-6*t,4,Gold);
                    if(f>=5){Arc(31,2,8,8,0,360,Red);Line(26,1,30,5,Red);Line(30,5,35,-3,Red);}
                    break;
                case 36:
                    for(int i=0;i<4;i++)Leaf10(x+R(11*Cos(90*i+f*24)),y+R(7*Sin(90*i+f*24)),i);
                    break;
                case 37:
                    for(int s=-1;s<=1;s+=2)Spud10(15+s*3*t,12-t,s==1,true);
                    break;
                case 38:
                    for(int j=0;j<3;j++)Paper10(15+9*j,15-(f*5+14*j)%44,j%2==1);
                    break;
                case 39:
                    Gear10(29,-6,7+t);
                    for(int j=0;j<3;j++)Bolt10(29+R(18*Cos(f*31+j*120)),-6+R(18*Sin(f*31+j*120)));
                    break;
                case 40:
                    Shield10(19,6);NOval(48-6*t,-6+2*t,6,2,Gold);Leaf10(-19,20-6*t,f);
                    break;
                case 41:
                    Line(hand,h,x,y,NWood); ScStar(x,y,5,Gold);
                    for(int j=0;j<4;j++) Gem(x-4*j,y+5*j,2,Mint);
                    break;
                case 42:
                    NCloud(32,14,7,White,Blue);NSake(32,1-Float9,9,Cream);NSake(hand,h,6,White);
                    if(f>=4) Ripple(22,1,f-4,Gold,14);
                    break;
                case 43:
                    for(int s=-1;s<=1;s+=2) LotusBud(s*(10+t*3),-20+Float9,3+t);
                    Arc(0,-22,26+t,6,0,360,Mint); break;
            }
        }
    }
}
