// The two chapters share the cel rig and its anchors. Wide ornaments go
// behind the silhouette. Fringe, hats and hairpins stay clear of both eyes.
static partial class CastArt
{
    const int Medicine=31, Yuuka=32, Aya=33, Komachi=34, Eiki=35,
        Shizuha=36, Minoriko=37, Hina=38, Nitori=39, Momiji=40, Sanae=41, Kanako=42, Suwako=43;

    internal static bool YuukaCarries(Pose p) => p is Pose.Stand or Pose.Idle or Pose.Think or Pose.Sit
        or Pose.Rest or Pose.Hover or Pose.Walk or Pose.Dash or Pose.Approach or Pose.Cruise
        or Pose.Rain or Pose.Sun or Pose.Snow or Pose.Breeze;

    // In a hand-off the canopy moves independently on the stage.
    internal static Bitmap YuukaWithoutParasol(Pose p,int frame)
    {
        var body=Body(Yuuka,p,frame);
        body.ParasolOnStage=true;
        return body.Paint();
    }

    sealed partial class Cel
    {
        int Sway => Still ? Settle : Step ? step.Swing/2 : N;

        public bool ParasolOnStage;
        bool HasParasol => who==Yuuka && !ParasolOnStage && YuukaCarries(pose);
        void OpenParasol()
        {
            // Keep the dome, the far rim and the ribs in one rigid silhouette.
            // Only the shoulder height changes during a stride.
            Art(0,Offset,
                "........................00",
                "...........0000000000..030",
                "........0034444www44300030",
                "......003wwwwww4434wwww4300",
                ".....034wwwww4434wwww4433440",
                "....034www4333333333300234w40",
                "...034w4300000000001110234ww40",
                "..0344301111111111111110234ww40",
                "..03430111111111111111110234ww40",
                ".0343011111111111111111110234w40",
                ".03401111111111111111111110234430",
                ".03021111111111111111111111023330",
                ".001211111111111111111111111002330",
                ".011211111111111111111111111110230",
                "..011121111111111111111111111110230",
                "...01111111111111111111111111111020",
                "....0011111111111111111111111111020",
                "......01111111111111111111111111120",
                ".......0011111111111111111111111120",
                ".........0011111111111111111111110",
                "...........00111111111111111111110",
                ".............00011111111111111110",
                "................0001111111111110",
                "...................000011111110",
                ".......................000000");
        }

        void FestivalBack()
        {
            if(CarriesScythe) BackScythe();
            int x=7+HeadX, y=HeadY;
            switch(who)
            {
                case Yuuka:
                    if(HasParasol) OpenParasol();
                    break;
                case Aya:
                    for(int j=0;j<(Side?1:2);j++)
                    {
                        int lift=Air?-5+Sway*3:Grab?-7+Sway:seat!=0?0:1+Sway;
                        SpringSide(j==1,0,16+Offset+lift,".K",".KK",".KMK",".KMMKK",
                            ".KKMCCKK","K.KKMMMCKK","KKKMKKMMMCKK","KCMKKKMMKKMKK",
                            ".KKMMKKKMMMMK",".KCKKMMKKKMMK","..KKMMKKMKKKK",
                            ".KKKCKKMKKMKK","..KKKMMKKMMK","....KKKKMKKK","...KKKKKK",".....KK");
                    }
                    break;
                case Komachi:
                case Nitori:
                    for(int d=-1;d<=1;d+=2)
                    {
                        int root=x+(d<0?0:21);
                        int a=y+(who==Komachi?7:12);
                        if(CarriesScythe && d<0){root++;a+=2;}
                        for(int r=0;r<13;r++)
                        {
                            int w=r<3?2:r<7?3:r<10?2:r==12?0:1;
                            int u=root+d*(Math.Min(3,r/2)+1)+Math.Min(1,r/5)*Sway-(Air?r/2:0);
                            for(int k=-w;k<=w;k++)
                                Dot(u+k,a+r,Math.Abs(k)==w?'D':k==w-1||r>8?'d':r is 3 or 4?'H':'h');
                        }
                        Art(root-2,a-1,who==Komachi?".KKK":"..yy",who==Komachi?"KMMMK":".yty",who==Komachi?".KKKK":"..tt");
                    }
                    if(CarriesScythe) ScytheBlade();
                    break;
                case Eiki:
                case Hina:
                case Sanae:
                case Kanako:
                    if(who==Kanako) RopeHalo();
                    int len=who switch{ Eiki=>24,Kanako=>25,Hina=>34,_=>38};
                    len=Math.Min(len,42-y);
                    for(int r=10;r<=len;r++)
                    {
                        int tail=Math.Max(0,r-16);
                        int sweep=Air?-Math.Min(9,tail/2):Sway*tail/13;
                        int flare=who==Kanako?(r/2)%3:who==Eiki?0:tail/5;
                        int left=x+sweep-flare,right=x+21+sweep+flare-(Side?tail/2:0);
                        for(int u=left;u<=right;u++)
                        {
                            int k=Math.Min(u-left,right-u);
                            int end=len-((k%6) switch { 0=>4, 1=>2, 2=>1, 5=>2, _=>0 });
                            if(r>end)continue;
                            Dot(u,y+r,k==0||r==end?'D':r>end-3||k%5==1?'d':
                                who==Sanae && k is 3 or 4 && r>23?'H':'h');
                        }
                    }
                    break;
                case Momiji:
                    int bend=Grab?0:pose==Pose.Skill?N*5:Sway;
                    SpringSide(false,0,24+Math.Min(5,Offset)+bend,"....D","...DHD","..DHhD..D",
                        ".DHHhD.DhD","DHHHHhDhhD","DHHHhhhhhhD","DHHhhhhhhhdD","DhhhhhhdhhdD",
                        ".DhhhdhhhhhdD",".DhhhhhhhdhdD","..DdhhhhhddD","...DDddddD",".....DDDD");
                    break;
            }
            if(who==Nitori)
            {
                int h=19+Offset+(Grab?-4:Sway);
                Art(2,h,"...jjjjjj","..jAaaAaaaj",".jAaaaaaaaaj","jAaaaAAaaaaj",
                    "jAaaaaaaaaja","jaajjjjjjaaaj","jajwwwwWjaajj","jajwggyWjaaj",
                    "jaajjjjjjaaj","jAaAAAAaaajj","jAaaaaaaajjj","jajajajaajjj",
                    "jajjjjjjjj","jjgggggMj",".jgWgWWg",".MgggggM");
                if(Air) Art(0,h+13,"...buuub","..buwub",".buubb","uwb",".b");
            }

        }

        void RopeHalo()
        {
            int y=1+Math.Min(5,Offset)+Settle;
            for(int angle=0;angle<360;angle++)
            {
                double r=angle*Math.PI/180;
                for(int k=-2;k<=2;k++)
                {
                    int u=18+(int)Math.Round(Math.Cos(r)*(15+k));
                    int v=y+16+(int)Math.Round(Math.Sin(r)*(14+k));
                    int strand=(angle+2*k+360)%15;
                    Dot(u,v,Math.Abs(k)==2?'M':strand<4?'t':strand<9?'y':'Y');
                }
            }
            foreach(int u in new[]{1,29})
                Art(u,17+y,"gWWg","gwwg",".gwwg","gwwg","gWg",".gWg","..gwwg","..gWg","...g");
        }

        bool CarriesScythe => who==Komachi && pose is not (Pose.Trick or Pose.Treasure or Pose.Encore);

        void BackScythe()
        {
            // The shaft crosses behind the shoulders. Lift the butt as she sits.
            int y=13+Offset, butt=Air?29:36-Offset/2;
            for(int j=-2;j<=2;j++)
                Line(3,y+j,33,butt+j,"KgWMK"[j+2]);
            Art(29,butt-3,".KK",".yaK","yaRMK","KRMgK",".KMgK","...KK");
        }

        void ScytheBlade()
        {
            // Keep the silver wave in front of the far tail but behind the head.
            Art(0,Offset,
                "...........KKKKKKKK",
                ".......KKggWWWWwwwww",
                ".....KggWWWwwwK",
                "....KgWWwwwK",
                "...KgWwwwK",
                "..KgWWwwwK",
                "..gWWwwK",
                ".KgWwK",
                ".gWWwK",
                ".gWWWwK",
                ".gWWwwK",
                ".gwwKK",
                ".KayaK",
                ".KyYyMK",
                "..KjaKyK",
                "...KKayK",
                "....KKK");
            Art(1,15+Offset,".r","rR","Rr","r");
        }

        void FestivalHat(int x,int y)
        {
            void BowPin(int u,int v)
            {
                Art(u,v,"rrr....rrr","rTRr..rRTr","rRRRrrRrrr","rRrRyRRRRr",".rrrRrrrr",
                    "..rRrrRr",".rRr..rRr",".rr....rr");
            }
            void Tokin()=>Art(x+7,y,"..rrr",".rRTRr","rRRRRRr","rRrRrRr","rrRRRrr",".rrrrr");
            void Curl(int u,int v)
            {
                Art(u,v,"DdhhdD","DhHhdD","DhhddD",".DdhD","DdhhD","DhddD",".DddD","..D.D");
            }
            switch(who)
            {
                case Medicine:
                    Curl(x-1,y+13);Curl(x+17,y+13);
                    BowPin(x+12,y+1);
                    Art(x+1,y+8,".rrr.","rRwwr","rwRwr",".rrr");
                    break;
                case Yuuka:
                    Curl(x-1,y+12); Curl(x+17,y+12);
                    Art(x+2,y+6,"...hhHh","..hHhhd","..hhdd",".hhd",".hd","hd");
                    Art(x+15,y+8,"hhhHh","ddhhh",".ddhd","..ddd");
                    break;
                case Aya:
                    Tokin();
                    for(int k=0;k<2;k++)
                    {
                        int u=x+(k==0?0:17);
                        int v=y+9;
                        Line(u+1,v,u+1+Sway,v+11,'r');
                        for(int h=0;h<=8;h+=4) Art(u+(h==0?0:Sway),v+h,".gWg","gwwwg",".gWg");
                    }
                    break;
                case Komachi:
                    Art(x-(CarriesScythe?1:2),y+(CarriesScythe?7:5),".KKK","KMMKK","KMMMK",".KKK",".yy");
                    Art(x+19,y+5,".KKK","KKMMK","KMMMK",".KKK",".yy");
                    Art(x+4,y+16,"Dh","Dd","Dd","D");
                    break;
                case Eiki:
                    Art(x-1,y,"....VVVVVVVVVVVVVVVV","...VccCcccccccccCcCvV",
                        "...VCccccccccccccccvV","..VccccccccccccccccvvV",
                        "..VcccvcccccccccvccvvV",".VvvvvvvvvvvvvvvvvvvvvV",
                        "VaaAaaaaaAaaaaaaAaaaaaaV","VvvvvvvvvvvvvvvvvvvvvvvV",
                        ".VVVvVVVVVVVVVVVVVVvVVV");
                    Art(x+6,y,"...jjjjj","..jAAaaaj",".jAaajaaaj","jaaajyjaaaj",".jaajyjaaj","..jAayaaj","...jjajj","....jjj");
                    Art(x-4,y+6,"..rrRr","rRRRRrr",".rrRrrr","..rRr","..rrr");
                    Art(x+19,y+6,".gWg","gwwwWgg","gWWwWg",".gWWg");
                    for(int k=0;k<2;k++)
                    {
                        int u=x+(k==0?-2:20);
                        Art(u,y+10,".jj","jaaj","jyyj","jaaj","jyaj","jyyj","jaaj",".jj",".yy","aaaa","ayyy");
                    }
                    break;
                case Shizuha:
                    Art(x-1,y+11,"DhhhD","Dhhhhd","Dhhdd",".DhhdD",".DhdD",".DhD",".DD",".D");
                    Art(x+18,y+12,"ddhD","DhhD",".DhdD",".DhdD","DddD",".DD");
                    Maple(x+12,y+1);Maple(x+17,y+6);
                    break;
                case Minoriko:
                    Art(x-1,y,"........VVVVVVVV",".....VVVccccccCcVV",
                        "...VVccCccCccCcccvVV",".VVcCcCcccCccccvccvV",
                        ".VcCcccccccccccccccvVV","VccccvcccccvcvcccccccvV",
                        "VcvvvvvvvvvvvvvvvvvvvvV",".VjjjAAAAAAAAAAAAAjjjV","..VVVVVVVVVVVVVVVVVVV");
                    Art(x+13,y+1,".8l8..888","88ll88ll8",".8888888","..MzzMzzM",
                        ".MzQzMzQzM",".MzzMzzMM","..MzQzMzM","..MzzMzzM","...MzzMM","....MQzM",".....MM");
                    Curl(x,y+13); Curl(x+17,y+13);
                    break;
                case Hina:
                    Art(x-2,y,"rrrrrrrr..........rrrrrrrr","rRwwwwRRr........rRRwwwwRr","rRwRRRwwRr......rRwwRRRwRr",
                        "rRwRRRRRwRr....rRwRRRRRwRr","rRwRRRRRRwRrrrrRwRRRRRRwRr",".rwwRRRrrrRRwwRRrrrRRRwwr",
                        "..rwwrr...rrRRrr...rrwwr","...rr......rrrr......rr");
                    for(int k=0;k<2;k++)
                    {
                        int a=x+(k==0?0:17), b=y+14;
                        Art(a,b,"DdhhD","DhhhdD","DhhhdD",".DhhdD",".DhhdD",".DhdD",".DhdD");
                        int u=a+3;
                        for(int i=0;i<8;i++)
                        {
                            Line(u-1,b+6+i,u+1,b+6+i,'d');Dot(u,b+6+i,'h');
                            if(i>=2)u+=k==0?1:-1;
                        }
                    }
                    break;
                case Nitori:
                    Art(x-1,y,".......jjjjjjjjj",".....jjAAaaaaaaajj","...jjAAaaaaaaaaaaaj",
                        "..jAAaaaaaaaaaaaAaaj",".jAaaaaaaaaaaaaaaaajj",".jAaaaaaaaaaaaaaaaajj",
                        "jAaaaajjjjjjjjjjjjjjaj","jaajjjAaaaaaaaaaaaaaajj",".jjjAaaaaaaaaaaaaaaaaaaj",
                        "....jjjjjjjjjjjjjjjjjjj");
                    Art(x+10,y+1,"..wwww","..w..w","....ww","wwww","w.","www");
                    Art(x+1,y+11,"yy..","tyy.","ty..");
                    break;
                case Momiji:
                    for(int i=0;i<2;i++)
                    {
                        int top=y+(Air?4:Grab?0:1), baseX=x-3+i*21;
                        for(int row=0;row<9;row++)
                        {
                            int cx=baseX+(i==0?0:6)+(i==0?1:-1)*(row/2)+(Air?row/2-3:0);
                            int w=Math.Min(row,3);
                            for(int k=-w;k<=w;k++)
                                Dot(cx+k,top+row,Math.Abs(k)==w?'D':row>2 && Math.Abs(k)<2?'p':'H');
                        }
                    }
                    Tokin();
                    Art(x-1,y+13,"..hhD",".Dhhd","Dhhdd","DhdD","DhD",".DD");
                    Art(x+18,y+13,"Dhh","dhhD",".DhhD",".DhdD","..DhD","..D");
                    break;
                case Sanae:
                {
                    // Frog brooch and winding white snake on the same lock.
                    int u=x-2;
                    Art(u+1,y+6,".jaj..jaj","jawajjawaj",".jlaaaalj","jAlaaaalaj",".jaAAAAaj","...jjjj");
                    Art(u+3,y+7,"K....K");
                    Art(u+1,y+13,"DhhhdD","DhHhdD","DhhhdD","DhhhdD","DhhhdD",".DhhdD",".DhhhdD",".DhhhdD",".DhhddD","..DhhdD","...DDdD");
                    Art(u,y+15,"..gWWgg","gwwwwWg","gWWgg",".gwwWgg","....gWwg","..gwwWg",".gWWg",".gwKwWg","..grgg");
                    break;
                }
                case Kanako:
                    Curl(x-1,y+11);Curl(x+17,y+12);
                    Art(x+2,y+3,"..gggWWWWWWWWWWgg","gwwwWWgggggggWWwwg",".ggg..hhhhhhhh.gWWg",
                        "...............gwwWg","...............gKwwg","................ggg",".................r");
                    break;
                case Suwako:
                    Art(x-4,y+2,"........jjjjjjjjjjj","......jjAAAAAAAAAAajj",".....jAAAaaaaaaaaaaaaj","....jAAAaaaaaaaaaaaaaaj",
                        "....jAaaaaaaaaaaaaaaaaj","...jaaaaaaaaaaaaaaaaajjj",
                        "..jjjtttttttttttttttttjjj",".jAAAaaaaaaaaaaaaaaaaaaaajj",
                        "jAAaaaaaaaaaaaaaaaaaaaaaaaaj","jjjjjjjjjjjjjjjjjjjjjjjjjjjj");
                    for(int n=0;n<2;n++)
                    {
                        int px=x+(n==0?1:15);
                        Art(px,y,"..jjjjj",".jwwwWwj","jwwKKwwj","jwwKKwwj","jwWWWwwj",".jWWWwj","..jjjj");
                        Art(px+(n==0?0:2),y+16,"DhhD","DHhdD",".DhhdD","..DddD","..rrr","..rRr","..DhhD","...Dd");
                    }
                    break;
            }
        }

        void Maple(int x,int y)
        {
            Art(x,y,"...r","...R..r","r.TR.RR","rRRyRRR",".rRyRr","rrRRyRRr","...r.t");
        }
    }
}
