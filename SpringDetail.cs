// Character-specific silhouettes and travel poses on the shared 36 x 44 grid.
static partial class CastArt
{
    sealed partial class Cel
    {
        // Keep the dark edge one pixel wide when mirroring a lock or tail.
        void SpringSide(bool right,int x,int y,params string[] rows)
        {
            foreach(var row in rows)
            {
                for(int u=0;u<row.Length;u++)
                    if(row[u]!='.') Dot(right ? 35-x-u : x+u,y,row[u]);
                y++;
            }
        }

        void FoxFan()
        {
            // Four pairs of tapered tips. The centre tail curls under the train.
            int y = pose==Pose.Sit ? Math.Min(2,Offset) : Offset - (Sit ? 2 : 0);
            int beat = Still ? Settle : N;
            int flare = Grab ? 4 : Air ? 2 : 0;
            for(int i=0;i<2;i++)
            {
                bool right = i!=0;
                int sweep = right ? beat : -beat;
                SpringSide(right,1,10+y+sweep-flare,
                    ".D",".DHD",".DHHD","DHHHHD","DHHHHHD","DHhHHHD","DhhHhhhD",
                    "DdhhhhhD","DdhhhhhhD",".DdhhhhhD",".DdhhhhhhD","..DdhhhhhD",
                    "..DddhhhhhD","...DddhhhhhD","....DddhhhhhdD",".....DddddddddD");
                SpringSide(right,0,18+y-sweep-flare/2,
                    "D","DHD","DHHDD","DHHHHD","DHhHHhDD","DdhHhhhhD",".DhhhhhhhD",
                    ".DdhhhhhhhD","..DdhhhhhhhD","...DdhhhhhhhD","....DddhhhhhdD",
                    ".....DDddddddD",".......DDDDDDD");
                SpringSide(right,0,27+y+sweep,
                    "DD",".DHDD","DHHHHDDD","DHHHHhhhDDD",".DHHhhhhhhhD",
                    ".DdHhhhhhhhhD","..DdhhhhhhhhdD","...DDdhhhhhddD",".....DddddddD","......DDDDDD");
                SpringSide(right,1,32+y-sweep,
                    "........DDDDD","......DDhhhhhD",".....DhhhhhhhdD","....DhhhhhhhdD",
                    "...DHHHHhhhdD","..DHHHHhdddD","DDHHhhhdddD",".DDddddDD","...DDDD");
            }
            Art(9+beat,34+Math.Min(1,y),"......DhhhhD",".....DdhhhhdD",".....DdhhhhdD","....DdhhhhhdD",
                "...DdhHHhhdD","...DHHHHhdD",".DDHHHdddD","DHHHdddDD",".DDDDD");
        }

        void SpringLocks()
        {
            int y = HeadY;
            for(int i=0;i<(Side ? 1 : 2);i++)
            {
                bool right = i!=0;
                int x = 5+(right ? -HeadX : HeadX);
                switch(who)
                {
                    case Letty:
                        SpringSide(right,x,y+9,
                            "..DDDDD",".DhhhhhdD","DhhhhhhhdD","DhHHhhhdD","DhhhhhdD",
                            ".DhhhhhdD","DhhhddhhdD","DHhhddhhdD","DhhhddhhdD",".DhhddhhdD",
                            "..DhhhdD",".DhhhhdD",".DHHhdD",".DhhddD","..DddD","...DD");
                        break;
                    case Alice:
                        SpringSide(right,x,y+8,
                            "....DDDDD","..DDhhhhdD",".DhhhhhhhdD",".DhHhhhhhdD","DhhHhhhhhdD",
                            "DhhhhhhhhdD","DdhhhhhhdD","DdhhhhdhdD","DdhhhhdhdD","DdhhhhdhdD",
                            "DdhhhhdhdD","DdhhhhdddD",".DdhhhddD",".DdhhhdddD","..DddDdD","...DD");
                        break;
                    case Merlin:
                        SpringSide(right,x,y+9,
                            "..DDDDD",".DhhhhhD",".DHhhhhhD","DhHhhhhhD","DhhhhhhhD",".DdhhhhhD",
                            ".DhhhhdhD",".DhhdddhD","DhhddhhhD","DHhhdhhhD","DhhddddhD",".DdhhhhdD",
                            "DHHhhhhdD","DhhddhdD","DhdDdhD",".DhhddD","..DDD");
                        break;
                    default:
                        // A continuous nape under the long, windswept locks.
                        int end = who==Lily ? 30 : 33;
                        if(pose==Pose.Sit)end=Math.Min(end,39-y);
                        int edge = x;
                        for(int j=8;j<=end;j++)
                        {
                            int wind = Air ? Math.Max(0,j-11)/3 : 0;
                            edge = x - wind + (j<12 ? (12-j)/2 : 0) - Math.Max(0,j-12)/7;
                            if(j>23) edge += (Still ? Settle : N)*(j-23)/8;
                            SpringSide(right,edge,y+j,j switch
                            {
                                12 or 22 => "DhHHhhhdhddD",
                                13 or 23 => "DhhHhhdhdddD",
                                _ => "DdhhhhdhdddD"
                            });
                        }
                        if(who==Lily)
                            SpringSide(right,edge,y+end-1,"DdhhhhdhddD",".DdhhhdhdD",".DdhhdddD","..DddDdD","...DD");
                        else
                            SpringSide(right,edge,y+end-2,"DdhhhhdhddD","DhhHhhddhdD",".DhHhhhdhdD",
                                ".DhhhddhdD","..DdhhdDhD","...DDdhhdD",".....DDD");
                        break;
                }
            }
        }

        bool SpringTravelArms()
        {
            if (!Side && !Grab) return false;
            int y = Offset, n = N;
            void Hands(int lx, int ly, int rx, int ry)
            {
                Arm(13,22+y,lx,ly+y);
                Arm(22,22+y,rx,ry+y);
            }
            switch (who)
            {
                case Letty:
                    if (Air)
                    {
                        Hands(8,24-n,26,24+n);
                        Art(1,20+n*3,".u","uwu",".u");
                        Dot(6,16+n,'w');
                    }
                    else if (Grab) Hands(9,28,26,28);
                    else Hands(18,24+n,22,24-n);
                    break;
                case Chen:
                    if (Grab) Hands(12+n,30,24+n,30);
                    else if (Air) Hands(7,22-n,30,22+n);
                    else
                    {
                        Hands(17-n*3,25,24+n*3,24);
                        Art(22+n*3,24+y,".gWWg",".opso","..p");
                    }
                    break;
                case Alice:
                    if (Air)
                    {
                        Hands(15,25,26,23-n);
                        Line(15,25+y,6,22+n*2,'W');
                        Line(26,23+y-n,31,20+n,'W');
                        Doll(1,17+n*2);
                    }
                    else
                    {
                        int h = Grab ? 20 : 21;
                        Hands(18,26,25,27);
                        Doll(18,h+y);
                        Art(16,26+y,"pss......ssp",".po......op");
                    }
                    break;
                case Lily:
                    if (Grab) { Petal(4,25-n*3); Petal(28,31+n*2); return false; }
                    if (Step) Petal(3,30+n*3);
                    return false;
                case Lunasa:
                    if (Step)
                    {
                        Art(5,21+y,"..KKK",".KvgvK",".KvcvK",".KvcvK",".KvYvK",".KvcvK",
                            "KvcCcvK","KvcCcvK","KvcccvK","KvvvvvK",".KKKKK");
                        return false;
                    }
                    Hands(15,25,24,24+n);
                    Violin(12,20+y+n);
                    Art(14,24+y,"pss","op");
                    break;
                case Merlin:
                    Hands(16,25,Grab ? 29 : 24,Grab ? 19-n : 24-n);
                    Trumpet(Grab ? 17 : 15,(Grab ? 27+n*2 : 21-n)+y);
                    break;
                case Lyrica:
                    if (Air) return false;
                    Hands(15-2*n,26-n,24+n*2,26+n);
                    if (Grab) Piano(10,29+n);
                    else Art(12-n*2,26+y,"pss","o.o");
                    break;
                case Youmu:
                    if (Grab) Hands(10,22-n,26,22+n);
                    else if (Step) Hands(13,25,24+3*n,27);
                    else Hands(13,26,25,23+n);
                    break;
                case Yuyuko:
                    if (Step || Air) Hands(15,26,23,23+n);
                    else return false;
                    Fan(18,20+y+n);
                    break;
                case Ran:
                    if (Grab) return false;
                    Hands(18,25,25,25);
                    if (Air) Art(21,21+y+n,".jjj","jYYj","jtyj","jYtj","jtyj","jYYj","jjj");
                    break;
                case Yukari:
                    if (Grab) return false;
                    Hands(16,26,26,25+n);
                    if (Step)
                    {
                        Line(26,24+y+n,29,18+y+n,'M');
                        Art(24,24+y+n,".pss",".opM","M..M",".MM");
                    }
                    else Fan(16,18+y+n);
                    break;
                default: return false;
            }
            return true;
        }

        void Violin(int x,int y) => Art(x,y,
            "..............KK","............KKyK","..rrr..rrrKKgKK","rRttyrrtytKKK",
            "rtyytttytttr","rttKKKKtttr","rRtttrrtttr",".rrrr..rrr");

        void Trumpet(int x,int y) => Art(x,y,
            "..............Dt","......ttt....Dyt",".....tytyt..DyYt","tyyytyYyYtyyYwYt",
            "....t.y.y..tyYYt","....t.....t.Dyyt",".....yyyyy...Dyt","..............Dt");

        void Parasol(int x,int y)
        {
            Line(x,y,x+5,y-12,'M');
            int top = y-22;
            for (int i=0;i<2;i++)
                SpringSide(i!=0,0,top,"...............jjj","...........jjjjAAA","........jjjAAaaaaa",
                    "......jjAAaaAaaaaw","....jjAAaaaAaaaaaw","...jAAaaaaAaaaaaaw",
                    "..jAAaaaaAaaaaaaaw",".jAAaaaaAaaaaaaaaw",".jAaaaaAaaaaaaaaaw",
                    "jAaaaaAaaaaaaaaaaw","jAaaaAaaaaaaaaaaaw","jaaaAaaaaaaaaaaaaw",
                    "jaajjjaaaaaaaaaaaw","jjjwwwjjjjjjjjjjjj","gWggWggWggWggWggWg");
        }
    }
}
