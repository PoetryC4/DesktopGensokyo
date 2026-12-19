// Sky, underground and the flying storehouse. All positions are in logical
// pixels. Keep pendants, ears and the two satori cords outside the eye lines.
static partial class CastArt
{
    const int Iku=44,Tenshi=45,Kisume=46,Yamame=47,Parsee=48,Yuugi=49,Satori=50,
        Orin=51,Utsuho=52,Koishi=53,Nazrin=54,Kogasa=55,Ichirin=56,Murasa=57,
        Shou=58,Byakuren=59,Nue=60;

    sealed partial class Cel
    {
        bool WideAct => Acting || pose==Pose.Encore;
        int Float => Step?step.Dip:Still?Settle:N;
        void JourneyBack()
        {
            int x=7+HeadX,y=HeadY;
            switch(who)
            {
                case Iku: JourneyLocks(25); Veil(); break;
                case Tenshi: JourneyLocks(36); break;
                case Kisume:
                    for(int s=-1;s<=1;s+=2)
                    {
                        int u=x+(s<0?-3:19);
                        Art(u,y+7,"..DDD",".DhhhdD","DhHhhdD","DhHHhhdD","DdhhhdD","DdhhhdD",
                            "DdhhddD",".DhhddD",".DdhddD","..DddD");
                        Art(u+(Air?-2:Sway),y+15,"..DhhdD","..DhdD","..DhdD",".DddD","DddD",".DD");
                        Art(u+(s<0?3:0),y+7,".jjj","jAAaj","jAaj","jjj");
                    }
                    if(Grab || Air)for(int s=-1;s<=1;s+=2)
                    {
                        int u=18+s*14;
                        Line(u,25,u,10,'V');Line(u+1,25,u+1,10,'C');
                        Line(u,10,18,1,'V');Line(u+1,10,19,1,'C');
                    }
                    break;
                case Yamame:
                    if(Air)Line(9+N,0,15,20,'W');
                    for(int s=-1;s<=1;s+=2)for(int i=0;i<3;i++)
                    {
                        int hip=18+s*6;
                        int joint=18+s*(17-i*2);
                        int h=22+5*i+Sway*(i==1?1:-1)+Math.Min(Offset,6);
                        int end=18+s*(Grab?10:16-i);
                        int v=Grab?h+4:Math.Min(42,h+8+(Step && (i+step.Key+(s>0?1:0))%2==0?-3:0));
                        for(int k=0;k<3;k++)
                        {
                            Line(hip,27+Offset+i*2+k,joint,h+k,"VaV"[k]);
                            Line(joint-k*s,h+1,end,v,"VcV"[k]);
                        }
                        Art(joint-1,h,"VAV","VaV");
                    }
                    break;
                case Parsee:
                    if(Air || Step)
                        Art(4,38+Sway,"....8.ll........8...l","..8lllll8.88.8ll8ll8l88","8888luuuuulllllluuull8888","...88888888..888888");
                    break;
                case Yuugi: JourneyLocks(32);break;
                case Satori: case Koishi: MindLoops(); break;
                case Orin:
                    for(int s=-1;s<=1;s+=2)
                    {
                        int u=18+s*(12+(Air?1:0))+Sway;
                        int h=16+Offset+Sway*s+(Grab?5:0);
                        if(Air){u=7+s*4;h=21+N*s*2;}
                        for(int k=-1;k<=1;k++)
                        {
                            Line(16,33+Offset,u+s*2+k,29+Offset,'K');
                            Line(u+s*2+k,29+Offset,u+s*3+k,h+4,k==0?'M':'K');
                        }
                        Art(u-3,h,"..KKKK",".KMggMK","KMMKKMK","KMK.KMK","KK...KK");
                    }
                    break;
                case Utsuho: JourneyLocks(34); RavenWings(); break;
                case Nazrin:
                    int bend=3+Math.Max(-1,Sway);
                    Line(17,32+Offset,3,34+Offset,'d');
                    Line(3,34+Offset,bend,22+Offset,'d');
                    Line(4,34+Offset,bend+1,22+Offset,'h');
                    Art(bend-2,19+Offset,".ddd","dhHhd","d.ddd");
                    if(!WideAct && !Air) Art(bend-3,23+Offset,"..jjj",".j...j","j.....j","jyyyyyj","jtttttj",".jtttj","..jjj");
                    break;
                case Ichirin:
                    if(!WideAct && !Grab)CloudFists(11+Offset);
                    break;
                case Shou:
                    for(int j=0;j<17;j++)
                    {
                        int u=11-j/2+Sway*j/12,v=37+Math.Min(4,Offset)-j;
                        Line(u-1,v,u+1,v,j%4<2?'K':'h');
                    }
                    Art(4+Sway,20+Offset,"KKK","KhhK",".KhK");
                    for(int s=-1;s<=1;s+=2)for(int j=0;j<13;j++)
                    {
                        int u=18+s*(10+j/4)+(Air?-j/2:0);
                        Line(u,21+j+Offset,u-5*s,21+j+Offset,j<11?'W':'y');
                        Dot(u,21+j+Offset,'g');
                    }
                    break;
                case Byakuren: JourneyLocks(36);break;
                case Nue: NueWings();break;
            }
        }

        void JourneyLocks(int end)
        {
            int y=HeadY, x=18+HeadX;
            for(int i=8;i<=end+2;i++)
            {
                int w=11+(i>14?1:0)-(i>24?(i-24)/5:0);
                if(end>=32 && i>23)w+=i is >26 and <32?1:0;
                int wind=Air?-(i-8)/2:(i-8)*Sway/20;
                for(int j=-w;j<=w;j++)
                {
                    int r=w-Math.Abs(j);
                    int last=end+Math.Abs((j+19)%6-3)-2;
                    if(i>last)continue;
                    int strand=(j+18+(i>23?(i-23)/4:0))%6;
                    char c=r==0 || i==last?'D':r==1 || strand==0 || i>=last-2?'d':
                        r==2 && i<22 || strand==2 && i>23 && i<29?'H':'h';
                    Dot(x+wind+j,y+i,c);
                }
            }
        }

        void Veil()
        {
            for(int s=-1;s<=1;s+=2)
            {
                int lastX=18,lastY=24+Offset;
                for(int i=1;i<=21;i++)
                {
                    int u=18+s*(i<14?i:14-(i-14)/3);
                    int v=22+Offset+(Air?-i*3/4:i*2/3)+(i<7?i/2:(14-i)/2)
                        +(Grab?4:0)+Sway*i/14;
                    if(i>13){u+=s;v+=Air?0:i-13;}
                    for(int j=-2;j<=2;j++)
                        Line(lastX,lastY+j,u,v+j,"rRwwg"[j+2]);
                    if(i%3==0)Dot(u,v+3,'W');
                    lastX=u;lastY=v;
                }
                if(Air)Art(15+s*13,13+N,"..u","uwu",".u","..w","..uu","..w",".u");
            }
        }

        // Draw the red and blue leads in three layers. The return
        // dips behind the skirt, the free loops pass behind the hands,
        // and the short front lead fastens at the third eye.
        char CordShade => who==Koishi?'5':'r';
        char CordTint => who==Koishi?'b':'R';
        char CordShine => who==Koishi?'u':'T';
        int CordSwing => Math.Clamp(Sway,-1,1);
        int HeartLeft => (Air?10:who==Koishi?16:14)+Offset-CordSwing;
        int HeartRight => (who==Koishi?13:Air?10:9)+Offset+CordSwing;
        void Lead(params (int x,int y)[] path)
        {
            for(int k=1;k>=0;k--)
            for(int j=1;j<path.Length;j++)
            {
                var (x,y)=path[j-1];
                var (u,v)=path[j];
                int dx=Math.Abs(v-y)>Math.Abs(u-x)?k:0;
                int dy=k-dx;
                Line(x+dx,y+dy,u+dx,v+dy,k==0?CordTint:CordShade);
            }
        }
        void MindLoops()
        {
            int y=Offset;
            // The loops turn back at their points. Keep both lobes clear.
            int billow=Air?2:CordSwing;
            Lead((5,HeartLeft+8),(2,26+y),(2,29+y),(4,31+y),(8,32+y),(16,25+y));
            Dot(2,27+y,CordShine);Dot(4,31+y,CordShine);
            Lead((31,HeartRight+7),(33,21+y),(33,25+y+billow),(31,29+y),(27,31+y),(19,26+y));
            Dot(33,23+y,CordShine);Dot(31,29+y,CordShine);
        }

        void HeartCords()
        {
            // The clefts need two clear pixels even when the sprite is
            // shown at native size. Taper each loop back to a single tip.
            void Knot(int x,int y,params string[] grid)
            {
                foreach(string row in grid)
                {
                    for(int i=0;i<row.Length;i++)
                    {
                        char c=row[i];
                        if(c!='.')Dot(x+i,y,c=='+'?CordShine:c=='o'?CordTint:CordShade);
                    }
                    y++;
                }
            }
            Knot(0,HeartLeft,
                "..++...+o..",
                ".o##o.o##o.",
                "+#...o...o#",
                "o#.......o#",
                ".+#.....o#.",
                "..o#...o#..",
                "...o#.o#...",
                "....oo#....",
                ".....o.....");
            Knot(27,HeartRight,
                ".++...+o.",
                "o##o.o##o",
                "+#..o..o#",
                "o#.....o#",
                ".o#...+#.",
                "..o#.o#..",
                "...oo#...",
                "....o....");
        }

        void RavenWings()
        {
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<13;i++)
                {
                    int x=s<0?i:35-i;
                    int y=(Air?9:Step?14:17)+Offset+i/2+(Air || Grab ? N*3 : Sway);
                    int n=(i*2+2)%5;
                    for(int j=0;j<=13+n;j++)
                    {
                        char c=j==0 || j>=12+n || i==0?'K':j==1 || (i+j)%7==1?'h':j>4?'D':'d';
                        if(i<8 && j>=5 && (i*7+j*17)%23==1)c=j%2==0?'W':'7';
                        Dot(x,y+j,c);
                    }
                }
            }
            if(Air)Art(1,10+N,"..MM.K","M.MMK",".K..K","..KKMM");
        }

        void NueWings()
        {
            for(int j=0;j<3;j++)
            {
                int h=12+8*j+(Air?N*3:Sway)+Math.Min(6,Offset);
                int u=5-j;
                for(int k=0;k<3;k++)
                {
                    char c="rRr"[k];
                    Line(12,24+k+Offset,u,h+k,c);
                    Line(u,h+k,1,h+5+k,c);
                    Line(1,h+5+k,5,h+6+k,c);
                    char d="5b5"[k];
                    Line(22,25+k+Offset,31,h+5+k,d);
                    Line(31+k,h+5,33+k,h-1,d);
                }
                Art(30,h-2,"...5","..5u5",".5ubu5","5b555b");
                Art(2,h+6,".RRRr","..rRr","...r");
            }
        }

        void JourneyHat(int x,int y)
        {
            void Round(char trim,char shine)
            {
                Art(x-4,y,"..........KKKKKKKKKK","........KKMMMMMMMMMMKK",".......KMMggMMMMMMMMMMK",
                    "......KMMMMMMMMMMMMMMMMK","......KMMMMMMMMMMMMMMMMK","......KMMMMMMMMMMMMMMMMK",
                    ".....KKKKKKKKKKKKKKKKKKKK","..KKKMMMMMMMMMMMMMMMMMMMMKKK","KKMMMMMMMMMMMMMMMMMMMMMMMMMMKK",
                    "..KKKKKKKKKKKKKKKKKKKKKKKKKK");
                Line(x+2,y+5,x+19,y+5,shine);Line(x+2,y+6,x+19,y+6,trim);
            }
            void Curl(int u,int v)=>Art(u,v,".DhhD","DhHhdD","DhdhdD","DhdDdD",".DhhdD","..DDd",".ddD");
            switch(who)
            {
                case Iku:
                    Round('r','R');
                    Art(x+13,y+1,".rrr....rrr","rRTRrr.rRTRr","rRRRrRRrRRRr",".rRRRrrRRRr","..rrrRRrrr","...rRrrRr","..rRr..rRr","..r.....rr");
                    Art(x-1,y+15,"DhhD","dhhdD",".DhhD","DhhD","Dhd","DDhD");
                    break;
                case Tenshi:
                    Round('M','K');
                    Art(x+2,y,"..88....l8",".8ll8..8ll8","88l88.88l88","..rTrrrTr","rTppTrTpTT","rTssTTrTTT","rRTTTRrRTr",".rRRRrr","..rrr");
                    Art(x+16,y+10,"dhhhd","dhHhd",".dhhd",".dhhd","..dhhd","..dhhd","...dhdD","..dhhdD","..dhdD","..dhD");
                    break;
                case Kisume:
                    Art(x+2,y+5,"..j..j",".jAjjAj","jAaAaaj","..jjjj");
                    break;
                case Yamame:
                    Art(x+12,y,"..DDDDD",".DhhhhhdD","DhhHHhhhdD","DhhhhdhhdD",".DdhdhddD","..DDDDDD");
                    Art(x+10,y+3,".KKK....KKKK","KMMgKK.KMgMMK","KMMMMKyKMMMK",".KKKKyyKKKK","....KyKMMK","...KMK.KMMK","..KMK...KMK");
                    break;
                case Parsee:
                    Art(x-4,y+12,"o.....","opp...","opspo.",".opssp","..ooop","....y");
                    Art(x+19,y+12,"......o","....opo","..opspo",".opsso","..ooo","...y");
                    Curl(x,y+13);Curl(x+17,y+13);
                    break;
                case Yuugi:
                    Art(x+7,y,"......j",".....ja","....jaj","...jAaj","...jyyaj","..jAyyaj",".jyyyyyyj",".jAayyaj","jaAaAaaj",".jjjjjj");
                    Art(x+2,y+13,"dhhD","dhhd","Dhhd","Dhhd","Dhd","Dd",".D");
                    break;
                case Satori:
                    Art(x,y+3,"........KKKKKKK",".....KKKMMMMMMMKKK","...KKMMMKKKKKKKMMMK","..KKMKKK.......KKMMK",".KMKK............KMK",".KK...............KK");
                    Art(x+1,y+6,"yy.yy","yYyYy","yyyyy",".yyy","..y");Curl(x+17,y+12);
                    break;
                case Orin:
                    Art(x,y,"K","KMK","KMPK","KMPPKK","KMppMMKK","KMMMK",".KK");
                    Art(x+14,y,".......K","......KM",".....KPM","...KKPPM",".KKMMppM","....KMMM",".....KK");
                    for(int i=0;i<2;i++)
                    {
                        int u=x+(i==0?1:18);
                        for(int j=0;j<4;j++)
                            Art(u+(j%2==0?0:-1)+(Air?-j:0),y+15+j*3,"DhhD","dHhhD",".DhdD","..dD");
                        Art(u-1-(Air?3:0),y+26,"88.88","8lll8",".8l8",".ddd");
                        Art(u-2,y+7,"88.88","8lll8",".8l8");
                    }
                    break;
                case Utsuho:
                    Art(x+1,y,".8888..........8888","8llll88......88llll8","8llllll88..88llllll8","8ll8lll88888lll8lll8",".8888888ll888888888","....88888ll88888","...8ll8......8ll8");
                    if(Grab || pose==Pose.Idle)Art(x+10,y+14,"rr","TT");
                    break;
                case Koishi:
                    if(pose==Pose.Treasure && frame>0)break;
                    Round('y','Y');
                    Art(x-1,y+3,".yy.....yy","yYYyy.yyYYy","yyytyytyyy","..yytyyy","...yyy","..y..yy");
                    Art(x,y+1,"..888",".8KKK8","8KMgMK8",".KMPMK",".8KKK8");
                    break;
                case Nazrin:
                    for(int i=0;i<2;i++)
                    {
                        int u=x+(i==0?-4:15);
                        Art(u,y+1,"...DDDDD",".DDhhhhhdD","DhhHHhhhhD","DhhoooohhdD","DhoppophhdD",
                            "DhopppphhdD","DhhoooohhdD",".DdhhhhddD","..DDhhhDD");
                    }
                    break;
                case Kogasa:
                    Art(x+13,y+5,"...w","..wu","..u","..b");
                    Curl(x+17,y+13);
                    break;
                case Ichirin:
                    Art(x-2,y+1,".........VVVVVVVV","......VVVccCCccccVVV","....VVccCCcccccccccVV","...VccCCcccccccccccccV",
                        "..VccCccccccccccccccccV",".VcccccVVyyyyyyyyVVccccV",".VcccVyyVVVVVVVVVVyyVccV","VcccVy..............yVccV");
                    for(int j=0;j<16;j++)
                    {
                        int w=j<4?4-j/2:j>10?4:3;
                        for(int i=0;i<w;i++) {
                            char c=i==0?'V':i==w-1?'C':'c';
                            Dot(x-2+i,y+9+j,c);Dot(x+22-i,y+9+j,c);
                        }
                    }
                    break;
                case Murasa:
                    Art(x,y+1,"......VVVVVVVV","...VVVwwwwwwwwVVV","..VwwwwwwwwwwwwwwV",".VwwwWWWWWWWWWWwwwV",
                        ".VWWWWWWWWWWWWWWWWV","..VVVVVVVVVVVVVVVV","..VwwwwwwwwwwwwwwV","..VVVVVVVVVVVVVVVV");
                    Art(x+9,y+2,".y.","yyy",".y","y.y","yyy");
                    break;
                case Shou:
                    for(int j=0;j<2;j++)
                    {
                        Art(x+(j==0?1:15),y+1+(pose==Pose.Idle?Sway*j:0),".KKKK","KyyyyK","KyppyyK","KyppyK",".KyyK");
                        Art(x+(j==0?2:15),y+7,"K.K","KKKK",".KK","..K");
                    }
                    Art(x+8,y,"..y",".yRy","yRTRy","yRRRy",".yyy");
                    Art(x+5,y+8,"KKK","..KK","...K");Art(x+14,y+9,".KKK","KKK","K");break;
                case Byakuren:
                    for(int v=10;v<=37;v++)for(int u=0;u<36;u++)
                    {
                        int z=v+HeadY;
                        if(z>43 || z<0 || v<13+(u%5)/2)continue;
                        char dye=pixels[u,z];
                        int band=v+(u%3);
                        if(dye is 'h' or 'd' or 'H' or 'D')
                            Dot(u,z,dye switch {
                                'D'=>band<21?'D':band<29?'4':'j',
                                'd'=>band<20?'1':band<27?'3':'a',
                                'H'=>band<20?'H':'Y',
                                _=>band<20?'0':band<27?'2':'A'
                            });
                    }
                    break;
                case Nue:
                    Art(x+16,y+6,".KKKK","KMMMMK","KRRMMK",".KKKK");
                    break;
            }
        }
    }
}
