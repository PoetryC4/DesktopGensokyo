// Scarlet cast. Keys are expressed in logical pixels from the centre of the actor.
// A dash hands the whole pose to the overlay during travel or a change of costume.
static partial class StageArt
{
    internal static string GrandScarletBody(int id, Pose p) => (id,p) switch
    {
        (0,Pose.Flourish) => "0001112------210",
        (0,Pose.Trick) => "0012120012121210",
        (1,Pose.Trick) => "00------------20",
        (2,Pose.Skill) => "00------------10",
        (3,Pose.Treasure) => "00------------10",
        (4,Pose.Trick) => "00001111222211--",
        (4,Pose.Flourish) => "000111222222----",
        (5,Pose.Special) => "00111221111----0",
        (6,Pose.Special) => "001112222--11100",
        (8,Pose.Special) => "00011-------2210",
        (8,Pose.Skill) => "0001122-------10",
        (9,Pose.Treasure) => "--00111222211---",
        (10,Pose.Flourish) => "------011221----",
        _ => "0001111222222110"
    };
    // Retain the hand props where appropriate. The enlarged objects and
    // moving props replace the corresponding miniature baked into the old cels.
    internal static bool ScarletUsesAct(int id, Pose p) => (id,p) switch
    {
        (0,Pose.Flourish) or (1,Pose.Flourish) => false,
        (2,Pose.Special or Pose.Treasure or Pose.Trick) => false,
        (3,Pose.Treasure) => false,
        (4,Pose.Special or Pose.Trick or Pose.Skill or Pose.Flourish) => false,
        (6,Pose.Special) or (7,Pose.Special) => false,
        (9,Pose.Special or Pose.Trick or Pose.Flourish) => false,
        (10,Pose.Trick or Pose.Skill) => false,
        _ => true
    };

    sealed partial class Ink
    {
        public void GrandScarlet(int id, Pose p)
        {
            switch(id)
            {
                case 0: ScShrine(p); break;
                case 1: ScWitch(p); break;
                case 2: ScNight(p); break;
                case 3: ScFairy(p); break;
                case 4: ScIce(p); break;
                case 5: ScGate(p); break;
                case 6: ScLibrary(p); break;
                case 7: ScElements(p); break;
                case 8: ScClock(p); break;
                case 9: ScMistress(p); break;
                case 10: ScSister(p); break;
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
        }

        int ScRise => Math.Min(6,Math.Min(f+1,16-f));
        static int ScMix(int a,int b,double t) => R(a+(b-a)*Math.Clamp(t,0,1));
        double ScPhase(int start,int end) => Math.Clamp((f-start)/(double)(end-start),0,1);

        void ScRect(int x,int y,int w,int h,int c)
        {
            for(int j=0;j<h;j++) Line(x,y+j,x+w-1,y+j,c);
        }
        void ScWord(int x,int y,bool question,int color,int scale=1)
        {
            string[] cells=question ? [".###.","##.##","#..##","..##.",".##..",".....",".##.."]
                                    : [".###.",".###.",".###.",".###.","..#..",".....","..#.."];
            for(int pass=1;pass>=0;pass--)
            for(int j=0;j<cells.Length;j++) for(int i=0;i<5;i++)
                if(cells[j][i]=='#') ScRect(x+(i-2)*scale-pass,y+(j-3)*scale-pass,
                    scale+2*pass,scale+2*pass,pass==1 ? Velvet : color);
        }
        void ScSmoke(int x,int y,int size,int tint)
        {
            for(int outline=1;outline>=0;outline--)
            for(int i=0;i<4;i++)
                Disk(x+R(size*.8*Cos(i*90+17)),y+R(size*.6*Sin(i*90+17)),size+outline,outline==0?tint:Iris);
            Arc(x-1,y-size,size,Math.Max(1,size/2),180,280,White);
        }
        void ScLeaf(int x,int y,int tone)
        {
            for(int i=-3;i<=3;i++)
            {
                int h=2-Math.Abs(i)*2/3;
                Line(x+i,y-i/2-h,x+i,y-i/2+h,i<0?0x2c966c:tone);
            }
            Line(x-4,y+3,x+2,y-1,Cream);
        }
        void ScStar(int x,int y,int r,int color)
        {
            for(int a=0;a<360;a+=72)
            {
                int u=x+R(r*Cos(a-90)),v=y+R(r*Sin(a-90));
                for(int j=-1;j<=1;j+=2)
                {
                    int k=x+R(r*.44*Cos(a-90+j*36)),l=y+R(r*.44*Sin(a-90+j*36));
                    for(int i=0;i<=r;i++) Line(x,y,ScMix(k,u,i/(double)r),ScMix(l,v,i/(double)r),color);
                    Line(k,l,u,v,j==1?White:Gold);
                }
            }
            Star(x,y,Math.Max(1,r/4),Cream);
        }
        void ScBat(int x,int y,int j)
        {
            Stamp(x-6,y-3,(f+j)%3==1
                ? ["....d...d","..ddd...ddd",".dpvddrddvpd.","dvddbdddbddvd","dd..ddddd..dd","d.....d.....d"]
                : ["dd.........dd","dvd.......dvd","dvpdd...ddpvd",".ddvddrddvdd","...dddbddd","....ddddd","......d"]);
        }
        void ScSplash(int x,int y,int r,int tint)
        {
            Arc(x,y,r,Math.Max(1,r/4),5,170,tint);
            Arc(x,y,r,Math.Max(1,r/4),195,350,White);
            for(int i=0;i<6;i++) Line(x+(i-3)*r/4,y-1,x+(i-3)*r/3,y-r/3-(i+f)%4,i%2==0?Ice:tint);
        }
        void ScTorii(int x,int y,int span)
        {
            for(int s=-1;s<=1;s+=2)
            {
                int u=x+s*(span-6);
                ScRect(u-2,y-36,5,37,Wine); ScRect(u-1,y-35,3,34,Red);
                Line(u-1,y-32,u-1,y-5,Rose);
                ScRect(u-3,y-4,7,5,Velvet); ScRect(u-3,y-4,7,1,Gold);
                Line(x,y-26,u,y-28,Gold);
                Stamp(x+s*(span/2)-1,y-27,".ww","ww.","ww.",".ww",".wi","ii.");
            }
            ScRect(x-span,y-32,2*span+1,3,Ruby);
            Line(x-span,y-32,x+span,y-32,Red);
            for(int u=-span-2;u<=span+2;u++)
            {
                int v=y-38-Math.Max(0,Math.Abs(u)-span+4)/3;
                Line(x+u,v,x+u,v+3,Velvet);
                Dot(x+u,v+2,Red); Dot(x+u,v+3,Wine);
            }
            Stamp(x-2,y-35,"ggggg","gbbbg","gbwbg","gbwbg","gbbbg","ggggg");
        }
        void ScShrine(Pose p)
        {
            int t=ScRise;
            switch(p)
            {
                case Pose.Special:
                    for(int s=-1;s<=1;s+=2)
                    {
                        int r=19+t*3, a=f*19+(s<0?180:0);
                        Arc(0,0,r+5,r,a,a+147,s==1?Red:White);
                        Arc(0,0,r+7,r+2,a,a+120,Gold,7);
                        YinYang(R((r+5)*Cos(a)),R(r*Sin(a)),4);
                        for(int j=0;j<3;j++)
                        {
                            int angle=a+35+43*j;
                            int x=R((r+5)*Cos(angle)),y=R(r*Sin(angle));
                            Stamp(x-3,y-6,"rrrrrrr","rwwwwwr","rwrwrwr","rwrrrwr","rwwrwwr","rwrrrwr",
                                "rwwrwwr","rwrwrwr","rwwrwwr","rwwwwwr","rrrrrrr");
                            Star(x+4,y-5,1+(j+f)%2,Cream);
                        }
                    }
                    if(f>=5 && f<13) for(int s=-1;s<=1;s+=2)
                        ScTorii(s*54,20+Math.Abs(f-9)*2,14);
                    break;
                case Pose.Trick:
                    // The second orb rebounds between the two shrine bells.
                    int b=f%8, u=19+(f<8?b:7-b)*6, v=9-R(42*Sin(180*b/7.0));
                    for(int i=1;i<4;i++) Star(u+(f<8?-1:1)*i*3,v+R(i*2*Cos(b*25)),i%2,Gold);
                    YinYang(u,v,6);
                    for(int j=0;j<2;j++)
                    {
                        int x=20+j*40, y=17+R(3*Sin(45*f+180*j));
                        Stamp(x-5,y,"....ggg","...gwwgg","..gwwgggg",".gwwgggggg","ggggggggggg","bbbbbbbbbbb","ggggggggggg","....oo");
                        if(Math.Abs(x-u)<9) ScSplash(x,y,9,Gold);
                    }
                    break;
                case Pose.Treasure:
                    ScTorii(43,17,22);
                    int bell=43+R(6*Sin(f*57));
                    Line(43,-7,bell,6,Gold);
                    Stamp(bell-4,4,"...ggg","..gwwgg",".gwwgggg","ggggggggg","bgggbgggb",".bbbbbbb","....r");
                    for(int i=0;i<4;i++)
                    {
                        int q=f-i*2;
                        if(q is <0 or >8) continue;
                        int x=44-4*q, y=2-R(37*Sin(180*q/8));
                        GoldCoin(x,y,4); Star(x+4,y-4,2,Cream);
                    }
                    if(f>=10) for(int i=0;i<3;i++) GoldCoin(21+i*8,19-Math.Min(3,f-10)*i,3);
                    break;
                case Pose.Skill:
                    int edge=ScMix(-8,51,ScPhase(1,12));
                    ScLeaf(-22+4*f,18-R(9*Sin(12*f)),Amber);
                    for(int j=0;j<12;j++)
                    {
                        int x=Math.Max(edge,-21+6*j), h=x==edge ? R((5+j)*Sin(180*ScPhase(2,13))) : 0;
                        int y=21-h-(j*7%6);
                        ScLeaf(x+(x==edge?j-5:0),y,j%2==0?Gold:Amber);
                    }
                    for(int j=0;j<3;j++) Arc(edge-4,14,11+j*3,5+j,300,430,j==1?Mint:White);
                    if(f>8) ScSmoke(52,7-(f-9)*3,Math.Min(5,16-f),Silk);
                    break;
                case Pose.Flourish:
                    int dx=f<7?0:f<11?42:Math.Max(0,42-(f-10)*14);
                    if(f>=7 && f<=12) Figure(0,f<11?Pose.Look:Pose.Cruise,f%3,dx,0,true);
                    if(f<8) ScWord(0,-27-f,false,Gold,2);
                    if(f<11) GoldCoin(46,19,4);
                    if(f>=4 && f<=12)
                    {
                        for(int i=0;i<7;i++)
                        {
                            int q=4+6*i;
                            Stamp(q,10+R(3*Sin(44*i+f*21)), "wwrww","wwrww",".rrr.","..r..");
                            Star(q,15,1,Gold);
                        }
                    }
                    if(f>=10)
                    {
                        GoldCoin(dx+13,10-3*(f-10),5);
                        Star(dx+20,8-3*(f-10),3,Gold);
                    }
                    break;
            }
        }

        void ScShelf(int x,int y)
        {
            ScRect(x-14,y-35,29,36,Velvet);
            for(int j=0;j<3;j++)
            {
                int v=y-j*11;
                Line(x-14,v,x+14,v,0x884156); Line(x-12,v-1,x+12,v-1,Gold);
                for(int i=0;i<6;i++)
                {
                    int u=x-12+i*4, h=6+(i+j*2)%4;
                    ScRect(u,v-1-h,3,h,Spectrum[(i+2*j)%7]);
                    Dot(u+1,v-3,Cream); Line(u,v-h+1,u+2,v-h+1,Wine);
                }
            }
            ScRect(x-16,y-37,33,3,0x92415b); Line(x-15,y-37,x+15,y-37,Gold);
            ScStar(x,y-37,5,Amber);
        }
        void ScMushroom(int x,int y,int c)
        {
            Stamp(x-3,y,"ddsswdd",".dswwd",".dswwd",".dsssd","dsswwsd",".ddddd");
            Disk(x,y-3,6,Velvet); Disk(x,y-3,5,c);
            ScRect(x-7,y-3,15,4,Velvet); ScRect(x-6,y-3,13,3,c);
            Disk(x-2,y-5,1,White); Disk(x+3,y-3,1,Silk); Dot(x-5,y-2,White);
        }
        void ScRaster(Bitmap image,int x,int y,int mode,int revealFrom=-22)
        {
            for(int j=Math.Max(0,22+revealFrom);j<44;j++) for(int i=0;i<36;i++)
            {
                var pixel=image.GetPixel(i*2,j*2);
                if(pixel.A==0) continue;
                int color=pixel.ToArgb()&0xffffff;
                if(mode==1)
                {
                    if(j>12 && !(j<=15 && (i<9 || i>=26))) continue;
                    if(j==12 && i>=11 && i<=23) color=Velvet;
                }
                if(mode==2) color=(i+j+f*3)%18<2 ? White : (pixel.R+pixel.G+pixel.B) switch
                    { <280=>Night, <490=>Blue, <620=>Cyan,_=>Ice };
                if(mode==3)
                {
                    if((i+j)%2==1) continue;
                    color=(pixel.R+pixel.G+pixel.B)>500 ? Ice:Blue;
                }
                Dot(x+i-18,y+j-22,color);
            }
        }
        void ScWitch(Pose p)
        {
            int t=ScRise;
            switch(p)
            {
                case Pose.Special:
                    int r=4+3*t;
                    for(int j=0;j<2;j++) for(int i=0;i<8;i++)
                    {
                        int a=45*i+f*9+j*22, x=22+j*14;
                        int u=x+R((r/3.0)*Cos(a)),v=-2+R(r*Sin(a));
                        Line(u,v,x+R(r/3.0*Cos(a+45)),-2+R(r*Sin(a+45)),j==0?Cyan:Gold);
                        Star(u,v,1,White);
                    }
                    if(f<6)
                    {
                        for(int i=0;i<7;i++)
                        {
                            int a=i*51+f*17, x=32+R((26-f*4)*Cos(a)),y=R((26-f*4)*Sin(a));
                            if(x>12) ScStar(x,y,3,Spectrum[i]);
                        }
                        Star(13,-2,f+1,Cyan);
                    }
                    else if(f<13)
                    {
                        int reach=f==6?40:68;
                        for(int x=11;x<=reach;x++)
                        {
                            int w=Math.Max(1,R((x-6)*(.16+.09*Sin(180*(f-6)/6))));
                            for(int j=-w;j<=w;j++) Dot(x,j-2,Math.Abs(j)<w*.48?White:Spectrum[(Math.Abs(j)+f)%7]);
                        }
                        for(int i=0;i<10;i++)
                        {
                            int x=18+(f*13+i*11)%50,y=(i%2==0?1:-1)*(x/4+3+i%4);
                            Line(x-5,y,x,y,Spectrum[i%7]); Star(x,y,2,Cream);
                        }
                    }
                    else for(int i=0;i<5;i++) ScSmoke(17+i*11,(i%2==0?-1:1)*(f-10)*3,17-f,i%2==0?Ice:Lilac);
                    break;
                case Pose.Trick:
                    if(f is >=2 and <=13)
                    {
                        using var bare=PixelArt.BareMarisa(f%3);
                        ScRaster(bare,0,0,0);
                        using var hat=PixelArt.Paint(true,Pose.Trick,0);
                        ReadOnlySpan<int> x=[0,0,6,21,38,50,53,46,31,10,-16,-31,-22,-7];
                        ReadOnlySpan<int> y=[0,0,-8,-17,-12,-3,6,2,-11,-19,-17,-9,-14,-9];
                        ScRaster(hat,x[f],y[f],1);
                        Star(x[f]-12,y[f]-12,2,Gold);
                    }
                    for(int i=0;i<4;i++)
                    {
                        int u=-64+(f*7+i*23)%116,v=-24-i*4;
                        Line(u,v,u+13,v,i%2==0?Ice:Gold); Star(u+13,v,1,Cream);
                    }
                    break;
                case Pose.Treasure:
                    ScShelf(49,17);
                    Star(34+2*f,-22,2,Cream);
                    double q=ScPhase(3,12);
                    int bookX=ScMix(47,1,q),bookY=R(-8-22*Sin(q*180)-11*q);
                    if(f<13)
                    {
                        Spellbook(bookX,bookY,Ruby);
                        for(int i=0;i<4;i++) Star(bookX+i*3,bookY+6+i,i%2,Gold);
                    }
                    else ScWord(43,-29,true,Gold,2);
                    if(f>=8) Figure(7,f<12?Pose.Think:Pose.Look,f%3,-43,0);
                    break;
                case Pose.Skill:
                    for(int i=0;i<4;i++)
                    {
                        int x=24+11*i,y=17-R(4*Sin(f*25+i*60));
                        if(f<i*2) Dot(x,19,Gold); else ScMushroom(x,y,i<3?Spectrum[i]:Plum);
                    }
                    if(f>=5)
                    {
                        int y=1-4*(f-5);
                        ScSmoke(46,y,Math.Min(9,2+t),0x7ee799);
                        if(f<=13) Stamp(41,y-5,"..dddddd..",".dwwwwwwd.","dwwwwwwwwd","dwddwwddwd","dwddwwddwd",
                            ".dwwddwwd.","..dwwwwd..","..dwddwd..","...dddd...");
                    }
                    break;
                case Pose.Flourish:
                    ReadOnlySpan<int> xx=[40,56,19,61,27,40], yy=[-32,9,-15,-16,10,-32];
                    for(int i=0;i<5;i++)
                    {
                        double end=ScPhase(i*2,2+i*2);
                        if(end==0 && i>0) break;
                        int x=ScMix(xx[i],xx[i+1],end), y=ScMix(yy[i],yy[i+1],end);
                        Line(xx[i],yy[i],x,y,Amber); Line(xx[i],yy[i]-1,x,y-1,Gold); Star(x,y,3,White);
                    }
                    if(f>=10) for(int j=0;j<9;j++)
                        ScStar(40+R(27*Cos(j*40+f*14)),-11+R(28*Sin(j*40+f*14)),2+j%3,Spectrum[j%7]);
                    break;
            }
        }
        void ScEyes(int x,int y,bool blink)
        {
            for(int s=-1;s<=1;s+=2)
            {
                Disk(x+s*4,y,4,Velvet);
                if(!blink) {Disk(x+s*4,y,2,Red); Dot(x+s*4-1,y-1,White); Dot(x+s*4,y+1,Rose);}
                else Line(x+s*4-2,y,x+s*4+2,y,Red);
            }
        }
        void ScNight(Pose p)
        {
            int t=ScRise;
            switch(p)
            {
                case Pose.Special:
                    int r=6*t;
                    for(int i=0;i<9;i++)
                    {
                        int a=f*15+i*40,x=R((r+6)*Cos(a)),y=R((r+6)*Sin(a));
                        Disk(x,y,t,Iris); Disk(x,y,t-1,Velvet); Dot(x-1,y-1,Lilac);
                    }
                    if(f>=2 && f<=13)
                    {
                        Disk(0,0,r,Plum); Disk(0,0,r-2,Velvet); Disk(0,0,r-5,0x16122d);
                        for(int j=0;j<12;j++) Star(R((r-6)*Cos(j*30+f*6)),R((r-6)*Sin(j*30+f*6)),j%2,Lilac);
                        ScEyes(R(4*Sin(f*42)),-5,f==8);
                    }
                    else ScBat(25+t*2,-4,f);
                    break;
                case Pose.Trick:
                    Figure(4,f<6?Pose.Stand:Pose.Look,f%3,44,0,true);
                    ScWord(-4,-28-t,true,Lilac,2);
                    if(f>=5) ScWord(43,-28-f%3,true,Ice,2);
                    for(int i=0;i<5;i++)
                    {
                        int x=9+i*6,y=-19-R(10*Sin(i*36));
                        Disk(x,y,(f+i)%3+1,(f+i)%2==0?Lilac:Purple);
                    }
                    break;
                case Pose.Treasure:
                    int cx=42, cy=R(3*Sin(37*f));
                    for(int j=0;j<3;j++)
                    {
                        int a=f*18+j*120;
                        Star(cx+R(21*Cos(a)),cy+R(21*Sin(a)),j+1,Rose);
                    }
                    Stamp(cx-10,cy-5,"......rrrrrrrr......","r....rRsswwsRRr....r","rr..rRwRsswRsRRr..rr","rRrrRsRwwRsRwwRRrrRr",
                        "rRRrRRRwRsRwwRRRrRRr","rRrrRRRRsRsRRRRRrrRr","rr..rRRsRsRRRRrr..rr","r....rRRRRRRRrr....r","......rrrrrrrr......");
                    if(f>=4)
                    {
                        int bite=Math.Min(15,(f-3)*4);
                        Disk(cx,cy,bite+1,Iris); Disk(cx,cy,bite,Velvet);
                        ScEyes(cx,cy-4,f==6);
                        if(f>=9)
                        {
                            int v=(f-9)*3;
                            Stamp(cx-7,v, "s...r.......s","ss.rss..r..ss","rRsssrrsssRrr","rs...s.s..s.s");
                            if(f>12) ScWord(24,-20,false,Gold);
                        }
                    }
                    break;
                case Pose.Skill:
                    Crescent(48,-31,13);
                    for(int i=0;i<6;i++)
                    {
                        int x=(i*21+156-f*6)%126-63,y=22+i%3*4;
                        for(int j=0;j<9;j++) Line(x-j,y+9+j,x+j,y+9+j,Navy);
                        ScRect(x-6,y+18,13,5,Iris); Dot(x-3,y+19,Gold); Dot(x+4,y+19,Gold);
                    }
                    if(f>=2 && f<=13)
                    {
                        int x=R(33*Sin(360*(f-2)/11)),y=-R(12*Sin(180*(f-2)/11));
                        int s=f<5 || f>=11?1:-1;
                        for(int i=0;i<6;i++) Line(x-s*13,y+i*3,x-s*(23+3*i),y+i*3+2,i%2==0?Purple:Iris);
                        Figure(2,Pose.Cruise,f%3,x,y,s<0);
                    }
                    break;
                case Pose.Flourish:
                    for(int i=0;i<5;i++)
                    {
                        int x=R((34+4*t)*Cos(72*i-90)),y=R((24+2*t)*Sin(72*i-90));
                        if(f<i*2 || f>=12+i) ScBat(x,y,i);
                        else { Disk(x,y,10,Iris); Disk(x,y,9,Velvet); ScEyes(x,y,(f+i)%5==0); }
                    }
                    break;
            }
        }

        void ScFairy(Pose p)
        {
            int t=ScRise;
            switch(p)
            {
                case Pose.Special:
                    int y=f<7?5:f<11?5-(f-7)*4:-11+3*(f-11);
                    Figure(4,f<7?Pose.Nap:f<11?Pose.Recover:Pose.Wave,f%3,42,y,true);
                    Arc(42,24,12+t*2,4,0,360,Mint);
                    for(int i=0;i<7;i++)
                    {
                        int h=18-(i*9+f*5)%52, x=42+R(21*Cos(51*i+f*13));
                        if(Math.Abs(x-42)<12 && h>-21) continue;
                        Line(x,h+3,x,h+6,Gold); Star(x,h,i%3,Cream);
                    }
                    int v=-22-t*2;
                    ScRect(39,v-8,7,17,0x258a85); ScRect(34,v-3,17,7,0x258a85);
                    ScRect(40,v-7,5,15,Mint); ScRect(35,v-2,15,5,Mint);
                    Star(42,v,4,White);
                    break;
                case Pose.Trick:
                    Figure(4,f<7?Pose.Think:Pose.Wave,f%3,47,0,true);
                    int u=ScMix(15,40,ScPhase(3,10)),h0=R(1-13*Sin(ScPhase(3,10)*180));
                    Stamp(u-3,h0,".bbbbb.","bwiiccb","bwicccb","biicccb","biccccb","bcccccb",".bbbbb.","...g","...g","...o");
                    if(f>=10) { NightHeart(45,-27-t,6,Rose); ScStar(27,-25,4,Gold); }
                    for(int j=0;j<4;j++) Snowflake(20+j*5,11+R(4*Sin(f*40+j*80)),2);
                    break;
                case Pose.Treasure:
                    // She darts behind the tree, peeks from the far side, hides,
                    // then walks back out. Only the leaves sway with her.
                    int x0=-29;
                    ReadOnlySpan<int> hide=[0,0,-5,-19,-28,-29,-35,-41,-40,-31,-23,-18,-15,-8,0,0];
                    if (f is >=2 and <=13)
                    {
                        bool step=f<=4 || f>=12;
                        if (step) Figure(3,Pose.Walk,f%8,hide[f],0,f<5);
                        else Figure(3,Pose.Stand,f==8?2:f%2,hide[f],f==5?2:0,f<9);
                    }
                    for(int i=-11;i<=11;i++)
                    {
                        int start=-20+Math.Abs(i)/3;
                        Line(x0+i,start,x0+i,20,i==-11 || i==11 ? Velvet : i%5==0?0x95513e:i<1?0xba7346:0x7b4039);
                        if(Math.Abs(i)%4==1) Line(x0+i,4+i,x0+i,9+i,0xe99d58);
                    }
                    for(int i=-2;i<=2;i++)
                    {
                        int x=x0+i*10+R(Sin(f*50+i*25)),y1=-28+Math.Abs(i)*3;
                        Disk(x,y1,13,0x23564f); Disk(x-1,y1-3,11,0x32976d); Disk(x-3,y1-6,7,0x8bd959);
                        Daisy(x+4,y1,2);
                    }
                    for(int j=0;j<5;j++) ScLeaf(x0+26+(j*11+f)%33,-15+(j*12+f*2)%33,Mint);
                    if (f is 7 or 8 or 11) Star(hide[f]+(f<9?-11:11),-11,3,Cream);
                    break;
                case Pose.Skill:
                    for(int s=-1;s<=1;s+=2)
                    for(int i=0;i<2;i++)
                    {
                        int span=16+5*t+R(9*Sin(f*76))-i*10;
                        Star(s*(22+2*f),-29+f,2,Gold);
                        for(int a=0;a<360;a+=2)
                        {
                            double q=(1-Cos(a))/2;
                            int x=12+R(span*q),y1=6+R(q*(i==0?-27:17)+Sin(a)*(i==0?11:8));
                            Dot(x*s,y1,a<180?Gold:Ice);
                            if(a%30==0) Line(12*s,6,x*s,y1,0x80deb2);
                            if(a%90==0) Star(x*s,y1,2,White);
                        }
                    }
                    break;
                case Pose.Flourish:
                    ScRect(19,17,43,3,0x96494d); Line(19,17,61,17,Cream);
                    ScRect(22,20,4,5,Wine); ScRect(55,20,4,5,Wine);
                    TeaCup(31,12); TeaCup(50,12);
                    for(int i=0;i<2;i++) for(int j=0;j<8;j++)
                    {
                        int v0=(j*2+f)%19;
                        Dot(31+i*19+R(2*Sin(v0*27+f*30)),5-v0,Ice);
                    }
                    NightHeart(41,-15-t,4+t,Rose);
                    Daisy(24,12,2); Daisy(58,10,2);
                    break;
            }
        }
        static readonly string[] ScDigits = ["", "26227","61647","61616","55711","74616","34752","71122","25252","25716"];
        void ScDigit(int x,int y,int n,int size,int color)
        {
            var rows=ScDigits[n];
            for(int v=0;v<5;v++) for(int u=0;u<3;u++)
                if(((rows[v]-'0') & (4>>u))!=0)
                    ScRect(x+(u-1)*size-size/2,y+(v-2)*size-size/2,size,size,color);
        }
        void ScFrog(int x,int y)
        {
            for(int s=-1;s<=1;s+=2)
            {
                Disk(x+s*5,y-3,4,0x204656); Disk(x+s*5,y-3,3,0x9de154);
                Disk(x+s*5,y-4,2,White); Disk(x+s*5,y-4,1,Velvet);
            }
            ScRect(x-7,y-1,15,5,0x83dc57); Line(x-3,y+1,x+2,y+1,Velvet);
            ScRect(x-4,y+4,9,3,Cream);
            for(int s=-1;s<=1;s+=2) {Disk(x+s*6,y+5,3,0x38955a);Line(x+s*6,y+7,x+s*10,y+7,Mint);}
        }
        void ScIce(Pose p)
        {
            int t=ScRise;
            switch(p)
            {
                case Pose.Special:
                    for(int j=0;j<Math.Min(9,f+1);j++)
                    {
                        int x=R(42*Cos(180+j*22.5)),y=R(30*Sin(180+j*22.5));
                        Disk(x,y,6,Blue); Disk(x,y,5,Ice); ScDigit(x,y,j+1,1,j==8?Red:Night);
                    }
                    if(f>=9)
                    {
                        ScSmoke(-21,-14-4*(f-9),3,Ice);
                        Disk(43,0,16,Blue); Disk(43,0,14,White); ScDigit(43,0,9,4,Red);
                        for(int i=0;i<8;i++) Star(43+R(20*Cos(i*45+f*8)),R(20*Sin(i*45+f*8)),2,Gold);
                    }
                    break;
                case Pose.Trick:
                    ReadOnlySpan<int> hop=[53,47,40,34,30,27,25,23,22,22,24,28,33,42,52,61];
                    ReadOnlySpan<int> lift=[12,3,-1,4,10,9,7,2,-2,-5,-6,1,10,-2,-13,-4];
                    int x0=hop[f],y0=lift[f];
                    Arc(48,21,22,4,0,360,Cyan); Arc(49,22,15,2,0,360,Ice);
                    if(f>=14) Figure(4,Pose.Cruise,1,8+(f-14)*20,0);
                    if(f is >=4 and <=11)
                    {
                        ScRect(x0-12,y0-10,25,21,Blue); ScRect(x0-11,y0-9,23,19,Cyan);
                        ScRect(x0-10,y0-8,21,15,Ice);
                    }
                    ScFrog(x0,y0);
                    if(f is >=4 and <=11)
                    {
                        Line(x0-9,y0+4,x0,y0-8,White); Line(x0-5,y0+6,x0+3,y0-5,White);
                        Star(x0+9,y0-9,3,Cream);
                    }
                    if(f is 12 or 13) ScSplash(32,15,13,Cyan);
                    break;
                case Pose.Treasure:
                    int length=9*t+6;
                    Star(11+3*f,18,2,White);
                    for(int i=-length;i<=length;i++)
                    {
                        int h=R((.5+.5*Cos(32*i))*(2+t))+2;
                        Line(i,22,i,22+h,Blue); Line(i,22,i,20+h,Cyan); Dot(i,21,White);
                    }
                    for(int j=-t;j<=t;j++)
                    {
                        if(j==0) continue;
                        int h=2+2*(t-Math.Abs(j));
                        int x=10*j,y=21-h;
                        Line(x,22,x,y,White); Snowflake(x,y,h);
                        if(f>=11) Gem(x,32+f%4,2,Cyan);
                    }
                    break;
                case Pose.Skill:
                    for(int i=0;i<6;i++)
                    {
                        int a=f*f*2+i*60,r=23+t*3;
                        int x=R(r*Cos(a)),y=R(r*Sin(a));
                        Arc(0,0,r,r,a-43,a-7,i%2==0?Blue:Ice);
                        for(int j=-7;j<=7;j++)
                        {
                            int w=1+(7-Math.Abs(j))/2;
                            for(int k=-w;k<=w;k++) Dot(x+R(j*Cos(a)-k*Sin(a)),y+R(j*Sin(a)+k*Cos(a)),
                                Math.Abs(k)==w?Blue:k<0?Ice:k==0?White:Cyan);
                        }
                        Star(x+3,y-4,2,White);
                    }
                    break;
                case Pose.Flourish:
                    ScRect(22,18,42,5,Blue); ScRect(24,18,38,3,Ice);
                    int roof=ScMix(18,-23,ScPhase(0,8));
                    using(var statue=CastArt.Paint(4,Pose.Wave,0)) ScRaster(statue,43,0,2,roof);
                    Snowflake(43,roof,5);
                    Star(49,14-f*2,1+f%2,White);
                    if(f>=8)
                    {
                        Line(52,-12,52,-39,Navy); ScRect(53,-39,14,11,Red);
                        ScDigit(60,-34,9,1,White);
                    }
                    if(f>=12) Figure(4,f==12?Pose.Shock:Pose.Land,f%3,3,2);
                    break;
            }
        }

        void ScKnife(int x,int y,double a,int size=10)
        {
            for(int i=-6;i<=size;i++)
            {
                int w=i==-1?4:i<=0?1:i==size?0:i<size*.6?2:1;
                for(int j=-w;j<=w;j++)
                {
                    int c=i==-1?Gold:i<0?Night:j==-w?Blue:j==w?Navy:j<0?Ice:White;
                    Dot(x+R(i*Cos(a)-j*Sin(a)),y+R(i*Sin(a)+j*Cos(a)),c);
                }
            }
            Star(x,y,1,Gold);
        }
        void ScPillar(int x)
        {
            ScRect(x-7,-23,15,45,Velvet);
            for(int j=0;j<8;j++)
            {
                ScRect(x-6,-22+j*5,13,4,j%2==0?Wine:Ruby);
                Line(x-5,-22+j*5,x+4,-22+j*5,0xdf6b62);
                int u=x+(j%2==0?2:-2); Line(u,-22+j*5,u,-19+j*5,Velvet);
            }
            for(int i=0;i<2;i++) ScRect(x-9,-24+41*i,19,4,Plum);
            Disk(x,-30,6,Wine); Disk(x,-30,5,Amber); Disk(x-1,-32,2,Cream);
            ScRect(x-7,-26,15,2,Gold); ScRect(x-7,-36,15,2,Velvet);
            Star(x,-38,2,Gold);
        }
        void ScGate(Pose p)
        {
            int t=ScRise;
            switch(p)
            {
                case Pose.Special:
                    ScPillar(-23);
                    ScLeaf(-58+2*f,-19+f*2,Gold);
                    for(int i=0;i<6;i++)
                    {
                        int x=-65+i*6;
                        Line(x,20,x,-15+i,Navy); ScRect(x-1,-14+i,3,3,Gold);
                        Line(x,-14+i,x,-17+i,Gold);
                    }
                    Line(-67,-2,-31,-2,Iris); Line(-67,10,-31,10,Iris);
                    if(f<11)
                    {
                        int y=-16-f*2;
                        ScSmoke(34,y,9,White);
                        Stamp(27,y-5,".....ooo......","...ooggggo....","..ogwggwgggo..",".ogwogwogwggo.",
                            "oggggggggggggo","oggggggggggggo",".oooooooooooo.");
                        Disk(18,y+8,2,Ice); Dot(14,y+12,White);
                    }
                    else if(f<15) { Figure(5,Pose.Shock,f%3,0,0); ScWord(23,-22,false,Gold,2); }
                    break;
                case Pose.Trick:
                    int r=8+3*t,x0=20+t*3;
                    Arc(x0,0,r,r,0,360,Mint);
                    Arc(x0,0,r-2,r-2,20*f,20*f+205,Gold);
                    YinYang(x0,0,r/2);
                    for(int i=0;i<7;i++)
                    {
                        int a=i*51+f*34;
                        ScLeaf(x0+R((r-4)*Sin(a)),R((r-4)*Cos(a)),i%2==0?Mint:Amber);
                    }
                    break;
                case Pose.Treasure:
                    for(int i=0;i<7;i++)
                    {
                        int x=ScMix(31,49,ScPhase(4,10));
                        int len=t*4,a=i*25-165;
                        for(int j=0;j<=len;j++)
                        {
                            int u=x+R(j*Cos(a)),v=9+R(j*Sin(a));
                            int w=R(4*Sin(j*180.0/len));
                            for(int k=-w;k<=w;k++) Dot(u+R(k*Sin(a)),v-R(k*Cos(a)),k==-w?White:Spectrum[i]);
                        }
                        Line(10,4,x,4+i,Spectrum[i]);
                        if(f>7) ScStar(15+7*i,-18-R(12*Sin(i*30))+f-8,4,Spectrum[i]);
                    }
                    Arc(35,12,10+4*t,t+1,0,360,Gold);
                    break;
                case Pose.Skill:
                    ScPillar(-30);
                    Gem(17,-19+f*2,2,Cyan);
                    for(int i=0;i<3;i++)
                    {
                        int q=f-2*i;
                        if(q<0) continue;
                        int x=ScMix(58,-14,q/6.0),y=-26+7*i;
                        if(q<6)
                        {
                            // Pass above the hat before settling in the masonry.
                            y-=R((12+8*i)*Sin(q*30));
                            Line(x,y,x+13,y,Ice);
                        }
                        ScKnife(x,y,180);
                        if(q is 6 or 7) Star(-24,y,4,Gold);
                    }
                    if(f>9) ScWord(24,-15,true,Cyan);
                    break;
                case Pose.Flourish:
                    ScRect(22,17,40,3,Wine); Line(22,17,61,17,Gold);
                    TeaCup(31,12);
                    Stamp(41,4,"......ggg......","....gwwwwwg","...diiiiiiid","w..dwwwiiwwdwww",
                        "wwwiwwwwwwiww.w","..wiicccciiw..w","..wiwwwwwwiwwww","...wiiiiiiw","....bbbbbb");
                    for(int i=0;i<4;i++) ScLeaf(27+i*9,9-(i*11+3*f)%36,i%2==0?Mint:Gold);
                    LotusBud(40,-18,t+4);
                    break;
            }
        }
        void ScStack(int x,int y,int i)
        {
            int hue=Spectrum[i%7];
            ScRect(x-8,y-3,17,6,Velvet); ScRect(x-7,y-2,15,4,hue);
            ScRect(x-5,y-1,13,2,Cream); Dot(x-6,y-1,Gold);
            Line(x+4,y,x+4,y+2,Red);
        }
        void ScLibrary(Pose p)
        {
            int t=ScRise;
            switch(p)
            {
                case Pose.Special:
                    ScShelf(-44,18);
                    for(int i=0;i<8;i++)
                    {
                        double fall=ScPhase(6,10)-ScPhase(10,15);
                        int x=ScMix(20+R(i*.6*Sin(f*48)),16+(i%4)*13,fall);
                        int y=ScMix(15-i*6,19-i/4*6,fall)-R(10*Sin(fall*180));
                        ScStack(x,y,i);
                    }
                    if(f is 9 or 10) Figure(6,Pose.Land,1,0,0);
                    if(f<6) Gem(30,-25+f,3,Cyan);
                    if(f>=11) ScWord(25,-37,false,Gold);
                    break;
                case Pose.Trick:
                    ScShelf(49,18);
                    for(int j=0;j<7;j++)
                    {
                        double a=ScPhase(j,9+j);
                        int x=ScMix(-43,44,a),y=ScMix(14,-10,a)-R(41*Sin(180*a));
                        if(a==0) y-=j*6;
                        if(a>=1) continue;
                        ScStack(x,y,j);
                        Star(x+7,y-5,2,Spectrum[j]);
                    }
                    break;
                case Pose.Treasure:
                    ScShelf(-48,19);
                    if(f<9)
                    {
                        ScSmoke(37,-14-f,12,Silk);
                        NightHeart(37,-16-f,8,Red); ScBat(36,-13-f,0);
                        ScStar(51,-27,4,Gold);
                    }
                    else
                    {
                        Figure(7,Pose.Treasure,f%3,45,0,true);
                        ScWord(17,-17-f,false,Gold);
                        for(int j=0;j<4;j++) ScStack(-22,16-j*6,j);
                    }
                    break;
                case Pose.Skill:
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(27+R(4*Sin(45*f)));
                        Line(x,16,x,-24,Gold);
                        for(int i=0;i<22;i++)
                        {
                            int y=-24+R(3*Sin(f*45+i*13));
                            Line(x+i*s,y,x+i*s,y+13-i/3,i%5==0?Rose:Ruby);
                            Dot(x+i*s,y,Cream);
                        }
                        ScBat(x+s*9,-18+R(2*Sin(45*f)),1);
                        if(f>=4) for(int j=0;j<14;j++)
                        {
                            int u=s*(18+j*3),v=-37+(j*11+f*7)%58;
                            Line(u,v,u+s,v+2,Spectrum[j%7]);
                        }
                    }
                    break;
                case Pose.Flourish:
                    Figure(7,f<7?Pose.Look:f<11?Pose.Think:Pose.Wave,f%3,48,0,true);
                    int d=ScMix(13,36,ScPhase(0,4)-ScPhase(4,7)+ScPhase(8,13));
                    if(f<8) TeaCup(d,7);
                    else Spellbook(d,3,Plum);
                    if(f is >=4 and <=8) ScWord(46,-30,true,Lilac);
                    if(f>=12) NightHeart(44,-29,6,Rose);
                    break;
            }
        }

        void ScPlanet(int i,int x,int y)
        {
            Disk(x,y,7,Velvet); Arc(x,y,7,7,0,360,Spectrum[i]);
            switch(i)
            {
                case 0: GoldCoin(x,y,4); break;
                case 1: ScLeaf(x,y,Mint); break;
                case 2: Gem(x,y,5,Cyan); break;
                case 3: Flame(x,y+1); break;
                case 4: Stamp(x-4,y-3,"....g","...ggo","..gggoo","..googo","oggoooggo","oggoooggo"); break;
                case 5: Star(x,y,5,Amber); Disk(x,y,3,Gold); break;
                case 6: Crescent(x,y,5); break;
            }
        }
        void ScElements(Pose p)
        {
            int t=ScRise;
            switch(p)
            {
                case Pose.Special:
                    int radius=28+t*2;
                    Arc(0,0,radius,radius,0,360,Lilac);
                    Arc(0,0,radius-3,radius-3,f*12,f*12+360,Gold,9);
                    for(int j=0;j<7;j++)
                    {
                        int a=j*360/7+f*8;
                        int x=R(radius*Cos(a)),y=R(radius*Sin(a));
                        Line(x,y,R(radius*Cos(a+103)),R(radius*Sin(a+103)),Iris);
                    }
                    for(int i=0;i<7;i++)
                    {
                        int a=i*360/7+f*8,x=R(radius*Cos(a)),y=R(radius*Sin(a));
                        if(i<=f) ScPlanet(i,x,y); else Arc(x,y,4,4,0,360,Purple);
                        if(f>=8) Star(x+R((f-7)*Cos(a)),y+R((f-7)*Sin(a)),2,Spectrum[i]);
                    }
                    break;
                case Pose.Trick:
                    ScShelf(-41,17);
                    int u=38;
                    ScRect(u-2,-9,5,29,Wine); Line(u-9,19,u+9,19,Gold);
                    for(int j=0;j<10;j++) Line(u-6-j/2,-16+j,u+6+j/2,-16+j,j==9?Gold:Plum);
                    Disk(u,-5,3,Cream); Crescent(u,-20-f%3,6);
                    Arc(u,-5,14,14,19*f,19*f+110,Gold,12);
                    for(int i=0;i<4;i++)
                    {
                        int q=(f+3*i)%12,x=25+q*3,y=14-R(9*Sin(q*15));
                        Stamp(x,y,"ggggggg","gwwwwwg","gwaaawg","gwwwwwg","ggggggg");
                    }
                    break;
                case Pose.Treasure:
                    int aid=ScMix(55,35,ScPhase(0,5)-ScPhase(11,15));
                    Figure(6,f<5?Pose.Cruise:Pose.Wave,f%3,aid,0,true);
                    int v=ScMix(aid-10,11,ScPhase(3,9));
                    if(f<12) Bottle(v,3-R(5*Sin(f*25)),Mint);
                    if(f<7) ScSmoke(18,-8-f*2,2+f%3,Ice);
                    else for(int i=0;i<4;i++) ScStar(-16+i*10,-25-R(6*Sin(f*25+i*60)),3,Gold);
                    break;
                case Pose.Skill:
                    for(int i=0;i<7;i++)
                    {
                        int x=(i<3?-1:1)*(22+(i%4)*13),y=14;
                        int h=R((17+5*t)*(.75+.25*Cos(i*51+f*31)));
                        for(int k=-4;k<=4;k++)
                            Line(x+k,y,x+k,y-h+3*Math.Abs(k),k==0?White:Math.Abs(k)==4?Plum:Spectrum[i]);
                        Gem(x,y-h,5,Spectrum[i]); Arc(x,y,7,3,0,360,Gold);
                    }
                    Arc(0,17,66,9,0,360,Lilac); Arc(0,17,60,6,0,360,Gold,5);
                    for(int i=0;i<7;i++) ScPlanet(i,-48+i*16,-32-R(7*Sin(30*i)));
                    break;
                case Pose.Flourish:
                    for(int i=0;i<8;i++)
                    {
                        int side=i<4?-1:1;
                        double a=ScPhase(i/2,9+i/2);
                        int x=ScMix(side*(27+R(10*Sin(i*78+f*23))),side*(21+i%4*12),a);
                        int y=ScMix(-32+i%4*15,6,a)+(i==6 && f is 12 or 13?3:0);
                        ScRect(x-4,y-10,9,21,0xf3d4a8);
                        Line(x-4,y-10,x+4,y-10,White);
                        for(int j=-1;j<=1;j+=2) ScRect(x-6,y+j*10,13,2,0x9f5353);
                        for(int j=-2;j<=2;j++) Line(x-2,y+j*3,x+2,y+j*3,Wine);
                        ScRect(x-5,y-1,11,3,Spectrum[i%7]); Dot(x,y,Gold);
                    }
                    if(f>=12) ScWord(46,-12,f<14,Gold);
                    Star(-60+8*f,21,2,Gold);
                    break;
            }
        }
        void ScDial(int x,int y,int r,int angle)
        {
            Arc(x,y,r+1,r+1,0,360,Navy); Arc(x,y,r,r,0,360,Gold); Arc(x,y,r-2,r-2,0,360,Ice);
            for(int j=0;j<12;j++)
            {
                int a=j*30, d=j%3==0?7:4;
                Line(x+R((r-1)*Cos(a)),y+R((r-1)*Sin(a)),x+R((r-d)*Cos(a)),y+R((r-d)*Sin(a)),j%3==0?Gold:Ice);
            }
            Line(x,y,x+R((r-4)*Cos(angle)),y+R((r-4)*Sin(angle)),White);
            Line(x,y,x+R((r-8)*Cos(angle/12-50)),y+R((r-8)*Sin(angle/12-50)),Gold);
            Disk(x,y,2,Ruby); Dot(x,y,White);
        }
        void ScClock(Pose p)
        {
            int t=ScRise;
            switch(p)
            {
                case Pose.Special:
                    ScDial(-43,-10,21,f>=4&&f<=11?90:30*f);
                    for(int i=0;i<3;i++)
                    {
                        int x=ScMix(26+i*14,30+i*13,ScPhase(5,10));
                        int y=ScMix(-21+(i*31)%40,14,ScPhase(5,10));
                        TeaCup(x,y);
                    }
                    ScRect(21,19,45,2,Gold);
                    if(f is >=5 and <=11)
                    {
                        int x0=ScMix(-20,18,ScPhase(5,9)-ScPhase(9,11));
                        using var echo=CastArt.Paint(8,Pose.Cruise,1);
                        ScRaster(echo,x0-18,3,3);
                        Figure(8,Pose.Cruise,f%3,x0,0);
                        ScRect(21,-35,4,11,Ice); ScRect(28,-35,4,11,Ice);
                    }
                    break;
                case Pose.Trick:
                    int x1=42;
                    for(int j=0;j<3;j++) Arc(x1,-3,8+j*7,8+j*7,0,360,j==1?Gold:Blue);
                    Star(x1+R(22*Cos(f*22)), -3+R(22*Sin(f*22)), 2, White);
                    for(int j=0;j<6;j++)
                    {
                        int a=j*60+30;
                        if(f<j*2) continue;
                        int x=ScMix(16,x1+R(19*Cos(a)),ScPhase(j*2,j*2+3));
                        int y=ScMix(1,-3+R(19*Sin(a)),ScPhase(j*2,j*2+3));
                        ScKnife(x,y,a+180);
                        if(f>=12) Star(x,y,3,Cyan);
                    }
                    if(f>=13) Daisy(42,-3,3);
                    break;
                case Pose.Treasure:
                    ScRect(24,18,39,3,Gold); ScRect(26,19,35,1,Iris);
                    for(int j=0;j<2;j++) TeaCup(34+j*17,13);
                    TeaCup(43,4);
                    int h=ScMix(-9,-20,ScPhase(0,5)-ScPhase(11,15));
                    Stamp(17,h-8,".......ggg",".....wwiiwww","....iiwwwwwii","...bgggggggggb","..biwwwwwwwwwib..iw",
                        "iibiwiwwwwwwiib.iii","w.iicwiwwwwciiiiw","wi.iicciiiicciiw","wi.iicccccccciw",".ww.iiicccciii",".....bbbbbbbb");
                    if(f>=3 && f<=12)
                    {
                        for(int i=0;i<=16;i++)
                        {
                            double q=i/16.0;
                            int x=ScMix(35,43,q),y=ScMix(h-3,-1,q)-R(5*Sin(180*q));
                            Dot(x,y,Wine); Dot(x+1,y,Amber);
                        }
                        Star(42,-1,2,Cream);
                    }
                    for(int i=0;i<7;i++) Dot(53+R(2*Sin(f*35+i*52)),6-2*i,Ice);
                    break;
                case Pose.Skill:
                    ScDial(38,-10,26,-90+Math.Min(8,f)*45);
                    Arc(38,-10,29,29,16*f,16*f+88,Gold,5);
                    if(f>=7 && f<=13)
                    {
                        using var shade=CastArt.Paint(8,Pose.Stand,1);
                        ScRaster(shade,0,0,3);
                        int x=f<12?-43:-43+(f-11)*15;
                        for(int j=-2;j<=2;j++) Line(x,8*j,4,8*j,Ice);
                        Figure(8,f<12?Pose.Skill:Pose.Cruise,f%3,x,0);
                    }
                    break;
                case Pose.Flourish:
                    for(int i=0;i<9;i++)
                    {
                        int a=i*40+f*16;
                        double q=ScPhase(i%4,11+i%4);
                        int x=ScMix(R(55*Cos(a)),14,q),y=ScMix(R(37*Sin(a)),6,q);
                        if(q<1 && (Math.Abs(x)>13 || Math.Abs(y)>17)) ScKnife(x,y,a+135);
                    }
                    Arc(0,20,t*6+6,t,0,360,Gold);
                    if(f>=11) { ScStar(-21,6,4,Ice); ScStar(21,6,4,Ice); }
                    break;
            }
        }

        void ScCrown(int x,int y)
        {
            Stamp(x-9,y-6,"g........g........g","gg......gwg......gg","gwg....gwwgg....gwg",".gwg..ggggggg..gwg",
                ".ggggggggggggggggg","..gggggggrggggggg","..ggsgggrwrgggsgg","...ggggggrgggggg","...ooooooooooooo","...ggggggggggggg");
            Star(x-9,y-6,2,Cream); Star(x+9,y-6,2,Cream);
        }
        void ScGoblet(int x,int y,int color)
        {
            for(int j=0;j<11;j++)
            {
                int w=9-j*j/15;
                Line(x-w,y+j,x+w,y+j,j==0?Gold:j<3?Ice:color);
                Dot(x+w,y+j,White); Dot(x-w+1,y+j,Silk);
            }
            ScRect(x-1,y+11,3,7,Ice); ScRect(x-6,y+18,13,2,Gold);
            Star(x+7,y,2,White);
        }
        void ScMistress(Pose p)
        {
            int t=ScRise;
            switch(p)
            {
                case Pose.Special:
                    Disk(46,-28,10,Amber); Disk(45,-29,8,Gold);
                    for(int i=0;i<10;i++)
                    {
                        int a=f*8+i*36;
                        Line(46+R(13*Cos(a)),-28+R(13*Sin(a)),46+R(18*Cos(a)),-28+R(18*Sin(a)),Cream);
                    }
                    int h=f is >=9 and <=11?-1:1,span=19+3*t;
                    Line(9,4,14,-33,Wine); Line(10,4,15,-33,Gold);
                    for(int i=-span;i<=span;i++)
                    {
                        int u=14+i,v=-28+R(h*(i*i*12.0/(span*span)-7));
                        Line(u,v,u,-21,i%12==0?Ruby:i%12==1?Silk:i<0?Rose:Red);
                        Dot(u,v,Velvet);
                        int fold=R(2*Cos(i*36));
                        Line(u,-21,u,-18+fold,Silk); Dot(u,-18+fold,White);
                    }
                    if(h<0) ScWord(-25,-18,false,Gold);
                    break;
                case Pose.Trick:
                    int x0=40+R(10*Sin(f*32)),y0=12-R(34*Sin(ScPhase(2,13)*180));
                    TeaCup(x0,y0);
                    for(int i=0;i<=40;i++)
                    {
                        double q=i/40.0;
                        int x=ScMix(8,x0,q),y=ScMix(4,y0,q)+R((10-t)*Sin(180*q)*Sin(720*q+f*40));
                        Dot(x,y,Red); Dot(x,y+1,Ruby);
                    }
                    NightHeart(x0,y0-12,5,Rose);
                    if(f>=7) for(int i=0;i<5;i++) Gem(x0-12+i*6,y0-7-R(11*Sin(36*i)),2,Amber);
                    break;
                case Pose.Treasure:
                    ScRect(-37,-33,75,4,Velvet); Line(-37,-29,37,-29,Ruby);
                    if(f<2 || f>=13) Figure(9,f<2?Pose.Stand:Pose.Shock,f%3,0,0);
                    else for(int s=-1;s<=1;s+=2) Line(s*4,-30,s*4,-17,Gold);
                    for(int i=0;i<4;i++) ScBat(-41+12*i,-26+R(11*Sin(f*37+i*51)),i);
                    if(f>=6) Figure(10,f<10?Pose.Cruise:Pose.Wave,f%3,ScMix(54,38,ScPhase(6,11)),1,true);
                    if(f>=11) ScWord(-23,-4,false,Gold,2);
                    break;
                case Pose.Skill:
                    ScRect(21,18,39,3,Wine); Line(21,18,59,18,Gold);
                    ScGoblet(40,-2,f<10?Ruby:Amber);
                    if(f<10)
                    {
                        for(int j=0;j<3;j++) Gem(37+j*4,-6-(f*4+j*7)%17,3,Red);
                        ScBat(40,-28,0);
                    }
                    else
                    {
                        Disk(45,-3,6,Gold); Disk(45,-3,5,Amber);
                        for(int a=0;a<360;a+=60) Line(45,-3,45+R(5*Cos(a)),-3+R(5*Sin(a)),Cream);
                        ScLeaf(51,-9,Mint);
                        Figure(8,Pose.Think,f%3,-42,0);
                        ScLeaf(34,7-2*f,Mint);
                    }
                    break;
                case Pose.Flourish:
                    int c=ScMix(33,0,ScPhase(3,11)),y1=ScMix(13,-24,ScPhase(3,11))-R(21*Sin(ScPhase(3,11)*180));
                    ScCrown(c,y1);
                    for(int s=-1;s<=1;s+=2)
                    {
                        int edge=22+t*5;
                        for(int i=0;i<14;i++)
                        {
                            int x=s*(edge+i),top=-35+i/4,bottom=19-i%4;
                            Line(x,top,x,bottom,i%5==0?Red:i%5==1?Ruby:Wine);
                            Dot(x,bottom,Gold);
                        }
                        ScRect(s*edge+(s<0?-12:0),2,13,2,Gold);
                    }
                    if(f>=12) for(int i=0;i<7;i++) ScStar(-33+i*11,-33-R(6*Sin(i*30)),3,Gold);
                    break;
            }
        }
        void ScBear(int x,int y)
        {
            for(int s=-1;s<=1;s+=2)
            {
                Disk(x+s*8,y-10,4,Wine); Disk(x+s*8,y-10,3,Amber);
                Disk(x+s*9,y+5,4,Amber); Disk(x+s*6,y+11,5,Wine);
                Disk(x+s*6,y+11,4,Amber); Disk(x+s*6,y+11,2,Cream);
            }
            Disk(x,y+6,8,Amber); Disk(x,y+7,5,Cream);
            Disk(x,y-4,10,Wine); Disk(x,y-4,9,Amber);
            Disk(x,y-1,4,Cream);
            for(int s=-1;s<=1;s+=2) { Disk(x+s*4,y-5,2,Velvet); Dot(x+s*4,y-6,White); }
            Disk(x,y-2,1,Wine);
            Stamp(x-5,y+5,"rr.......rr","rRrrrgrrrRr","rrRRrgrRRrr","rrr.....rrr");
        }
        void ScSister(Pose p)
        {
            int t=ScRise;
            switch(p)
            {
                case Pose.Trick:
                    int x=40+(f is >=2 and <=5?3*(f%2)*2-3:0), y=-1;
                    if(f<6 || f>=13)
                    {
                        ScBear(x,y);
                        Line(12,4,x-13,4,Rose); Star(x-13,4,2+f%3,Gold);
                        if(f>=13) ScWord(26,-23,true,Gold);
                    }
                    else
                    {
                        int r=8+R(20*Sin(180*(f-6)/6));
                        for(int j=0;j<16;j++)
                        {
                            int a=j*22+f*9;
                            int u=x+R(r*Cos(a)),v=y+R(r*Sin(a));
                            ScRect(u-2,v-2,4,4,j%3==0?Wine:j%3==1?Amber:Cream);
                            Dot(u-1,v-1,White);
                        }
                        ScStar(x,y,4+r/3,Red);
                        if(f==9) Arc(x,y,32,33,0,360,Gold,8);
                    }
                    break;
                case Pose.Treasure:
                    for(int i=0;i<8;i++)
                    {
                        int a=i*45+f*9, r0=24+3*t, u=R((r0+7)*Cos(a)),v=R(r0*Sin(a));
                        Arc(0,0,r0+7,r0,a,a+42,CrystalColors[i]);
                        Line(R(16*Cos(a)),R(19*Sin(a)),u,v,CrystalColors[i]);
                        Disk(u,v,8,Plum); Arc(u,v,8,8,0,360,CrystalColors[i]);
                        switch((i+f/4)%3)
                        {
                            case 0: ScStar(u,v,6,CrystalColors[i]); break;
                            case 1: ScBat(u,v,i); break;
                            case 2: ScMushroom(u,v+1,CrystalColors[i]); break;
                        }
                    }
                    break;
                case Pose.Skill:
                    double q=ScPhase(5,11), a0=-78+114*q;
                    int length=18+6*t;
                    for(int i=0;i<4;i++)
                    {
                        int r1=32+i*6;
                        Arc(9,5,r1,r1,-78,R(a0),i%2==0?Red:Gold);
                    }
                    for(int i=0;i<=length;i++)
                    {
                        int u=9+R(i*Cos(a0)),v=5+R(i*Sin(a0));
                        int w=1+R(5*Sin(180*i/length));
                        for(int j=-w;j<=w;j++) Dot(u-R(j*Sin(a0)),v+R(j*Cos(a0)),
                            Math.Abs(j)==w?Ruby:Math.Abs(j)<2?Cream:Gold);
                        if(i>7 && (i+f)%8==0) Flame(u,v-2);
                    }
                    Line(9,5,3,11,Gold);
                    if(f>=10)
                    {
                        int w=ScMix(20,1,ScPhase(11,15));
                        ScRect(43-w,25,w*2,3,Velvet);
                        if(f<=13) for(int i=-1;i<=1;i++) Flame(43+i*w/2,22);
                        else ScSmoke(44,16,4,Ice);
                    }
                    break;
                case Pose.Flourish:
                    int h=ScMix(-27,0,ScPhase(0,6)-ScPhase(11,15));
                    if(f<6 || f>11) Figure(10,Pose.Flourish,f%3,0,h);
                    for(int j=0;j<6;j++)
                    {
                        int s=j%2==0?1:-1;
                        ScBat(s*(21+j*4),h+R(17*Sin(f*30+60*j)),j);
                    }
                    if(f is >=6 and <=11)
                    {
                        for(int s=-1;s<=1;s+=2)
                        {
                            ScWord(s*32,-17,false,Gold,2);
                            for(int j=0;j<5;j++) Gem(s*(19+9*j),11+R(8*Sin(f*31+j*60)),4,CrystalColors[j]);
                        }
                    }
                    break;
            }
        }
    }
}
