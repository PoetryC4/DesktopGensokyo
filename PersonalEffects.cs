// Prop positions are relative to the figure centre, in 2 px cells.
// Frame 0 is the anticipation, 4–6 the payoff, 7–8 the recovery.
static partial class StageArt
{
    sealed partial class Ink
    {
        static readonly int[] CrystalColors = [Ice,Blue,Purple,Rose,Amber,Gold,0xa8ed60,Cyan];
        void WingsOpen()
        {
            if (f==0) { Star(-20,0,1,Cyan); Star(20,0,1,Cyan); return; }
            ReadOnlySpan<int> width = [20,22,21,28,38,46,42,33,26];
            int span=width[f], rise=span/2;
            for(int s=-1;s<=1;s+=2)
            {
                int Y(int u) => 2-R(rise*Sin((u-8)*108.0/(span-8)));
                for(int x=9;x<=span+3;x++)
                {
                    int y=Y(x);
                    Line(s*x,y-1,s*x,y+1,Velvet);
                    Dot(s*x,y,x%5==0 ? 0x966674 : 0x524460);
                    if(x>=span) Dot(s*x,y+2,Velvet);
                }
                for(int j=0;j<8;j++)
                {
                    int x=12+R((span-12)*j/7.0),y=Y(x)+2;
                    int d=2+R(1.4*Sin(48*j-60*f)), r=span>=36?4:span>=25?3:2;
                    Line(s*x,y,s*x,y+d,Velvet);
                    Dot(s*x,y+d,Gold);
                    Gem(s*x,y+d+r+1,r,CrystalColors[j]);
                    if((j+f)%4==0 && f>=4 && f<=6) Star(s*(x+1),y+d+r+2,2,White);
                }
            }
        }
        void YinYang(int x,int y,int r)
        {
            Disk(x,y,r+1,Ruby);
            Disk(x,y,r,White);
            for(int j=-r;j<=r;j++) Line(x,y+j,x+R(Math.Sqrt(r*r-j*j)),y+j,Red);
            Disk(x,y-r/2,r/2,Red); Disk(x,y+r/2,r/2,White);
            Dot(x,y-r/2,White); Dot(x,y+r/2,Red);
        }
        void GoldCoin(int x,int y,int r)
        {
            Disk(x,y,r+1,0xa15436); Disk(x,y,r,Gold);
            Arc(x,y,r,r,180,275,Cream);
            Disk(x,y,1,0x9c583d);
        }
        void NightHeart(int x,int y,int size,int color)
        {
            for(int a=0;a<=360;a+=4)
            {
                double t=Sin(a);
                Dot(x+R(size*t*t*t),y-R(size*(13*Cos(a)-5*Cos(2*a)-2*Cos(3*a)-Cos(4*a))/16),color);
            }
        }
        void Sugar(int x,int y)
        {
            Stamp(x-3,y-3,"..wwwwa",".wwwwaa","wwwwaaa","wwwwaaa","wiiiaa","iiiaa","aaaa");
        }
        void TeaCup(int x,int y)
        {
            Stamp(x-6,y-4,".aaaaaaaaaa","awwggggggwwa","aoggggggggoaaa","awwwwwwwwwaw.a",
                ".accwwwwccwaa",".awwwwwwwwa","..aawwwwaa","aaaawwwwaaaa",".iiiiiiiiii");
            if(f<7) for(int i=0;i<4;i++) Dot(x+R(1.3*Sin(f*80+i*67)),y-6-i,Ice);
        }

        public void Personal(int id)
        {
            int t=f<=5?f:10-f;
            int radius=8+t*5;
            var g=Gestures.At(id,Pose.Encore,f);
            int hand=g.R-18, h=g.Ry-22;
            if(id>=61) { FinaleEncore(id,t,hand,h); return; }
            if(id>=44) { LotusEncore(id,t,hand,h); return; }
            if(id>=31) { MountainEncore(id,t,hand,h); return; }
            if(id>=11) { Later(id,t,hand,h); return; }
            switch(id)
            {
                case 0:
                    for(int side=-1;side<=1;side+=2)
                    {
                        int a=36*f+(side<0?180:0);
                        // A tall ellipse takes the back pass over the ribbon.
                        int x=R(radius*Cos(a)),y=R((radius-1)*Sin(a))+2;
                        if(t<3) { x=side*(6+2*t); y=6-t; }
                        for(int i=1;i<=3;i++)
                            if(t>=3) Star(R(radius*Cos(a-i*7)),2+R((radius-1)*Sin(a-i*7)),i==1?1:0,Gold);
                        YinYang(x,y, t<3?3:5);
                    }
                    break;
                case 1:
                    ReadOnlySpan<int> sx=[-6,-2,2,10,18,30,38,40,39], sy=[6,3,2,-2,-10,-14,-8,3,12];
                    if(f>2) for(int j=0;j<5;j++)
                        Star(sx[f]-j*3,sy[f]+(f<6?j:-j*2),j==1?2:1,j%2==0?Ice:Gold);
                    Stamp(sx[f]-5,sy[f]-4,".ddddddddd","dggggwggggd","dwwwwrwwwwd","dggggRggggd",
                        "dggggRggggd","dggggRggggd","doooorooood",".ddddddddd");
                    Star(sx[f],sy[f]-4,2,Gold);
                    if(f==8) { Arc(39,16,10,2,0,360,Gold); Star(31,9,2,White); }
                    break;
                case 2:
                    int candy=16+3*t;
                    if(f<5) Stamp(candy-6,3,"s...rrr...s","rs.rrswr.sr","rrsrrrsrsrr","rs.rrsrr.sr","s...rrr...s");
                    int r=f<5?f*2:2*(8-f)+3;
                    int xx=f<5?Math.Max(6,26-f*6)+candy:31-(f-5)*3;
                    Disk(xx,4,r+1,Iris); Disk(xx,4,r,Velvet);
                    if(r>=4) Stamp(xx-3,2,"rw...wr","rr...rr","...w");
                    if(f>5) Stamp(30,7+3*(f-6),"s...s","srsrs","..s");
                    break;
                case 3:
                    int dx=f<4?hand+2:15+4*(f-4),dy=f<4?h-3:-9-(f-4)*3;
                    Stamp(dx-6,dy-3,"aaaaaaaaaaaa","awwsssssswwa","aswwwwwwwwsa","assswwwwsssa","aswwswwswwsa","awwwwwwwwwwa","aaaaaaaaaaaa");
                    Daisy(dx,dy,2);
                    if(f>=4) for(int j=0;j<4;j++) Daisy(dx-7-j*5,dy+6+j*4,1);
                    break;
                case 4:
                    for(int j=0;j<6;j++)
                    {
                        int a=j*60+f*f*4;
                        int x=R((13+t*4)*Cos(a)), y=R((12+t*4)*Sin(a));
                        if(t<3) { x=(j%2==0?1:-1)*(17+j/2*5); y=10-3*t; }
                        if(f>=7) { y=11+j%3*3; x=(j%2==0?1:-1)*(15+j/2*7); a=90+(j-2)*13; }
                        int ux=R(Cos(a)*7),uy=R(Sin(a)*7);
                        Line(x-ux/2,y-uy/2,x,y,Blue);
                        int nx=R(1.6*Sin(a)),ny=-R(1.6*Cos(a));
                        for(int d=-2;d<=2;d++)
                            Line(x+d*nx/2,y+d*ny/2,x+ux,y+uy,d<0 ? Cyan : Ice);
                        Line(x+uy/3,y-ux/3,x-uy/3,y+ux/3,Gold);
                        Dot(x,y,White);
                    }
                    if(f>=6) for(int j=0;j<3;j++) Star(-10+j*10,-25+(j+f)%3,2,Gold);
                    break;
                case 5:
                    for(int j=-1;j<=1;j+=2)
                    {
                        int lead=j*(12+4*t);
                        Arc(lead,4,4+2*t,2*t+2,210+f*40,410+f*40,Mint);
                        for(int v=0;v<4;v++)
                        {
                            int a=v*90+f*40;
                            Stamp(lead+R(11*Cos(a))-2,4+R(10*Sin(a)),"..ggg",".gRRo","oRoo","oo");
                        }
                    }
                    if(f>3 && f<7) LotusBud(0,15,6);
                    break;
                case 6:
                    for(int i=0;i<=Math.Min(4,f);i++)
                    {
                        int x=21+(f<6?R(Sin(50*i+75*f)*i*1.6):0);
                        int y=16-8*i;
                        if(f==i) { x+=6; y-=9; }
                        Spellbook(x,y,i%2==0?Ruby:Night);
                    }
                    if(f>=6) Star(25,-20,2,Gold);
                    break;
                case 7:
                    Spellbook(0,7,Plum);
                    int u=f<5?f*6:6*(9-f);
                    Crescent(u, f<5?1-f*5:-19+5*(f-5),4+t);
                    for(int j=0;j<5;j++) Star(14+R(12*Cos(f*40+j*20)),-10+R(18*Sin(f*40+j*20)),j%2,Gold);
                    if(f>=7) Stamp(1,4,"ggg","rRr","rRr","r.r");
                    break;
                case 8:
                    TeaCup(23,13);
                    int sugarY=f<3?f*6-23:f<6?-6:f==6?2:9;
                    if(f<7) Sugar(23,sugarY);
                    if(f is >=3 and <=5)
                    {
                        Arc(23,-6,12,12,0,360,Gold);
                        Arc(23,-6,10,10,0,359,White,30);
                        Line(23,-6,23,-14,Navy); Line(23,-6,29,-8,Navy);
                    }
                    if(f>=7) for(int i=-1;i<=1;i++) Star(23+6*i,7-2*(f%2)-i*i,1,Amber);
                    break;
                case 9:
                    for(int s=-1;s<=1;s+=2)
                    {
                        int u0=s*(11+4*t);
                        Line(s*(hand-1),h,u0,-2,Red);
                        NightHeart(u0,-8,3+t,Rose);
                        Gem(u0,-2,3,Red);
                        if(f>3) Star(u0+s*5,-14,2,Silk);
                    }
                    break;
                case 10: WingsOpen(); break;
            }
        }
    }
}
