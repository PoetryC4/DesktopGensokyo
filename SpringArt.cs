// TH07 export cels. The 36 × 44 grid, face, limbs and foot anchors are shared with TH06.
static partial class CastArt
{
    const int Letty = 11, Chen = 12, Alice = 13, Lily = 14, Lunasa = 15, Merlin = 16,
        Lyrica = 17, Youmu = 18, Yuyuko = 19, Ran = 20, Yukari = 21;

    sealed partial class Cel
    {
        void SpringBack()
        {
            int n = Still ? 0 : N;
            if (who == Chen)
            {
                // The two hooked tips twitch in opposite directions.
                for (int i = 0; i < 2; i++)
                {
                    int x = i == 0 ? 1 : Side ? 6 : 34, y = 21 + Offset + (i == 0 ? n : -n);
                    int dir = x < 18 ? 1 : -1;
                    for (int k = 0; k < 3; k++)
                    {
                        char c = k == 1 ? 'd' : 'D';
                        Line(x + k*dir, y, x + k*dir, y+7, c);
                        Line(x + k*dir, y+7, x+(k+4)*dir, y+11, c);
                        Line(x+(k+4)*dir, y+11, 17, 31, c);
                    }
                    Art(x-(dir < 0 ? 3 : 0), y-2, ".DDD","DddhD","DddD");
                }
            }
            if (who == Ran)
            {
                // A layered nine-lobed fan with cream tips and ochre shadows.
                for (int i = 0; i < 9; i++)
                {
                    double a = (0 + i*22.5) * Math.PI / 180;
                    int tx = 17 + (int)Math.Round(15*Math.Cos(a)), ty = 16 + Offset + (int)Math.Round(22*Math.Sin(a));
                    int ox = 17, oy = 30;
                    for (int j = 0; j <= 14; j++)
                    {
                        int x = ox + (tx-ox)*j/14, y = oy + (ty-oy)*j/14;
                        int r = j < 9 ? 4 : (15-j)*2/3;
                        for (int u = -r; u <= r; u++)
                            for (int v = -r; v <= r; v++)
                                if (u*u+v*v <= r*r)
                                    Dot(x+u, y+v, j == 14 || u*u+v*v >= r*r ? 'D' :
                                        j >= 11 ? 'H' : v > 0 ? 'd' : 'h');
                    }
                }
            }
            if (who is Lily or Yukari or Yuyuko or Letty or Alice or Merlin)
            {
                int end = who is Lily or Yukari ? 33 : who == Yuyuko ? 26 : 23;
                for (int i = 0; i < (Side ? 1 : 2); i++)
                    for (int j = 9; j < end; j++)
                    {
                        int x = 6 + HeadX + i*16 + (Air ? -(j-10)/2 : (i*2-1)*(j-9)/8);
                        if (j > end-5) x += (j-end+5)/2 * (1-i*2);
                        Art(x,j+HeadY, j == end-1 ? ".DD.DD" : j == end-2 ? "DddDddD" :
                            j%7 == 0 ? "DhHhhddD" : "DdhhhhddD");
                    }
            }
            if (who == Lily)
                for (int i = 0; i < (Side ? 1 : 2); i++)
                {
                    string[] wing = ["g","gwg","gwwgg",".gwwwgg","gWwwwwwgg","gwwwWwwwwg",
                        ".gwwWwwWwwg",".ggWWwwwwwg",".gwwwWWwwg","..ggWwwwg","...gwWgg","....gg"];
                    for (int j = 0; j < wing.Length; j++)
                        for (int u = 0; u < wing[j].Length; u++)
                            if (wing[j][u] != '.') Dot(i == 0 ? u : 35-u,13+j+Offset+n*2,wing[j][u]);
                }
        }

        void SpringHat(int x, int y)
        {
            switch (who)
            {
                case Letty:
                    Art(x-2,y,".........ggggggg",".....ggggwwwwwwwggg","...ggWwwwwwwwwwwwwwgg",
                        "..gWwwwwwwwwwwwwwwwwwg",".gWwwwWWwwwwwwwwWwwwwwg",
                        "gWWWWgvvccccccccvvggWWWg","gWggvcCCccccccccccvvggWg",
                        ".gvvVggggggggggggggVVvg","..ggwWwwWwwWwwWwwWwwgg","...gg.gg.gg.gg.gg.gg");
                    Art(x-1,y+5,"..j.j",".jAuAj","juwwuAj",".jAuAj","..j.j");
                    break;
                case Chen:
                    Art(x,y+1,"......jjjjjjjj","...jjjAAAAAAAAjjj","..jAAaaaaaaaAAAAaj","..jaaaaaaaaaaaaaajj",
                        ".jaaaaaaaajjjjjjjaj",".jjjjjjjjjyyyyyyyjjj","..yyyyyyyytttttttty","...ttttttt");
                    Art(x-2,y,".DD","DhhdD","DhHHhdD","DhpphhdD","DhpsphhdD","DhpphhhddD","DhdhhhhddD",".DdhhhddD","..DhhddD");
                    Art(x+15,y,"......DD","....DdhhD","..DdhHHhD",".DdhhpphD","DdhhpsphD","ddhhhpphD","dhhhhddhD",".dhhhddD","..ddhhD");
                    Art(x+20,y+8,".t.","tyt",".Yt",".t");
                    break;
                case Alice:
                    Art(x,y+2,".......jjjjjjjj",".....jjAAAAAAAAjj","....jAaaaaaaaaaaaj",
                        "...jAajjjjjjjjjjaaj","..jAaj..........jaaj","..jaj............jaj",".jaj..............jaj",".ja...............jaj");
                    Art(x-1,y+7,"jj..jj","jAajAaj","jaAaaaj",".jajjj",".jaaj","..jj");
                    break;
                case Lily:
                    Art(x-1,y,"..........VV","........VVwwV",".......VwwwwwV",".....VVwwwwwwwVV","....VwwwwwwwwwwwV",
                        "...VwwwwwwwwwwwwwVV","..VwwwaaajjjjaawwwwV",".VwaaajjjwwwwjjaaawwV",
                        "VgggwwwwwwwwwwwwwwgggV","gWwwgwwWwwgwwWwwgwwwWg",".ggg.ggggg.ggggg.gggg");
                    Art(x+17,y+6,"..aa",".aAwa","awYwa",".awa","..a");
                    break;
                case Lunasa: case Merlin: case Lyrica:
                    int dx = who == Merlin ? 5 : who == Lyrica ? -2 : 1;
                    Art(x+dx,y+1,".......VV","......VCcV",".....VCCccV","....VCcccccV","...VCcccccvcV",
                        "..VCcccccccvvV",".VaaaajjjjaaavV","VvvvvvcccccvvvvV",".VVVVVVVVVVVVVV");
                    if (who == Lunasa) Art(x+dx+5,y,".tyyy","tyYt","tyt","tyYttt",".tyyyt");
                    if (who == Merlin) Art(x+dx+5,y,"..a",".aAa","aAuAa",".aAa","..a");
                    if (who == Lyrica) Art(x+dx+4,y,"...y","..tyt","yyYYyyy",".tyYyt","..y.y",".t...t");
                    Art(x-1,y+9,".VcccV","VCCccV","VcccvV",".VvvV","..VV");
                    break;
                case Youmu:
                    Art(x+1,y+3,".......jjjjjjjj",".....jjaaaaaaaajj","....jjaajjjjjjjaaj","...jaj.........jaj","..jaj...........jaj");
                    Art(x-3,y+1,"jjj......jj","jAAjj...jaaj","jaAaaajjaAaj","jaaaAajaAaaj",".jaaajAjaaj",".jjajjjjjj",
                        "..jjaj..jaj","...jaaj..jj","...jjjj");
                    break;
                case Yuyuko:
                    Art(x-2,y+1,".......VVVVVVVVVV",".....VVCCCCCCCcccVV","...VVCCccccccccccccVV",
                        "..VCccccccccccccccccvV",".VCccccccvvvvvvvvvvvcvV","VccvvgggggwwwwwgggggvvvV",
                        "VvgwwwwwwwwwwwwwwwwwwggV",".gWwgwwWwwgwwWwwgwwWwwg","..gg.ggggg.ggggg.ggggg");
                    Art(x+7,y,"....g","...gwg","..gwwwg",".gwrrrwg",".gwRwRwg","gwRRwRwwg","gwwwwRwwg","ggwRRwwwgg");
                    Art(x-1,y+16,".DhhhdD","DhhHhhdD","DdhhhdD",".DdddD","..DD");
                    break;
                case Ran:
                    Art(x-2,y,"..gg................gg",".gwwgg............ggwwg",".gwwwwgg.gggggggggwwwwg",
                        "gWwwwwwwgwwwwwwwwwwwwwWg","gWwwwwwwwwwwwwwwwwwwwwWg","gWwwwWWWWwwwwwwWWWWwwwWg",
                        "gWWggaaaaaaaaaaaaaaggWWg","gggWWWwwwwwwwwwwwwWWWggg",".gwwgwwWwwgwwWwwgwwwWg");
                    foreach(int u in new[]{x-2,x+20})
                        Art(u,y+6,".rrr","ryYYr","ryrYr","rYryr","ryrYr","ryyYr",".rrr");
                    break;
                case Yukari:
                    Art(x-2,y,".......gggggggggg","....gggwwwwwwwwwwggg","..ggwwwWWwwwwwwWWwwwgg",".gwwwwwwwwwwwwwwwwwwwwg",
                        "gWwwwwwwwwwwwwwwwwwwwwwg","gWWWwwWwwwwwwwwwwWwwWWWg","gWWrRRRRRRRRRRRRRRRRrWWg",
                        ".gggggwwwwwwwwwwwwggggg","gwwwwWgwwWwwgwwWwwgwwwwg",".ggggg.ggggg.ggggg.gggg");
                    Art(x-2,y+4,"rrr....rr","rTRrrrrTRr","rRTRRTRRRr",".rRRrrRRr",".rrr..rr","..rRr..rRr","..rr...rr");
                    break;
            }
        }
        void SpringDress(int x, int y, int u, int v)
        {
            switch (who)
            {
                case Letty:
                    Art(u-2,v+1,"gWWwwwwwwwwwwwWg","gwwwWwwwwwwwWwwg",".gWwwwWWWWwwwWg","..gggggggggggg");
                    Art(u+5,v+2,"..a",".aAa","aAwAa",".aAa","..a");
                    Art(x+2,y+8,"wwWWwwWWwwWWwwWW",".gwwggwwggwwggw"); break;
                case Chen: case Alice:
                    Art(u-1,v+2,"gwwwwWjjWwwwwg","gWwwgRAaRgwwWg",".gWg.RaR..gWg");
                    Art(u+1,v+7,who == Chen ? "tyyyYYyyyt" : "jaaAAaaaaj");
                    Art(x+1,y+8,".ggWWWWWWWWWWWWgg","ggwggwwggwwggwwggg"); break;
                case Lily:
                    Art(x+1,y+7,"a..a..a..a..a..a.a",".aa.aa.aa.aa.aa.a"); break;
                case Lunasa: case Merlin: case Lyrica:
                    Art(u+4,v+4,"yt.ty","yt.ty","yt.ty","jjjjj");
                    Art(x+1,y+8,"tyyyYyyyyYyyyyYyyt",".vvvvvvvvvvvvvvvv"); break;
                case Youmu:
                    Art(x+4,y+5,".ww...ww..ww","w..w.w..ww..w",".ww...ww..ww"); break;
                case Yuyuko:
                    Art(u,v+2,".gww....gwwg","..gww..gwwg","...gwwgwwg","....gwwgg",".jjaAAAaajj",".jjaaaaAAjj");
                    Art(x+2,y+6,".w..w......w..w",".wwww......wwww","..ww..wwww..ww","ggWwwwWwwWwwwWgg"); break;
                case Ran: case Yukari:
                    Art(u+2,v+3,"jaAAAAaj","jAaAAaAj","jAAAAAAj");
                    for(int i=0;i<9;i++) Art(x+6,y+1+i,who==Ran ? "jAaaaaAj" : "VvwwwwvV");
                    Art(x+8,y+2,who==Ran ? "yyyy" : "jjjj","....",who==Ran ? "y.yy" : "j.jj","....",who==Ran ? "yy.y" : "jj.j"); break;
            }
        }

        void Wisp(int x,int y) => Art(x,y,".....g","....gwg","...gwwg","..gwwwWg",
            ".gwwwwwWg","gwwwuwwwg","gwuuwwwwg","gWuwwwuWg",".gWwwwWg","..ggggg");
        void Doll(int x,int y) => Art(x,y,"rRr.rRr","tYyyYyt","tysssytt","tyKsKyt","tWwRwwt",
            ".gbWbg",".bwwwb","gbbgWbg",".Wg.gW",".r...r");
        void Piano(int x,int y)
        {
            Art(x,y,".MMMMMMMMMMMMMMMMM","KwwKwwKwwwwKwwKwwwK","KwwKwwKwwwwKwwKwwwK",
                "KwWwWwWwWwWwWwWwWwK",".ggggggggggggggggg",".KKKKKKKKKKKKKKKKK");
            Dot(x+9+N*4,y+3,'P');
        }
        void Fan(int x,int y) => Art(x,y,"...jjjjjjjj","..jAwwAAwwAj",".jAwwwAAwwwAj","jAAawwAAwwaAAj",
            "jAjaawAAwaajAj",".jjjaaAAaajjj","...jjaaaajj",".....jyyj","......tt");
        void Petal(int x,int y) => Art(x,y,".PwP","PwP",".P");
        void SpringArms()
        {
            int y = Offset, n = Acting ? N : 0, up = Acting ? 3 - 3*Math.Abs(n) : 0;
            void Hands(int l,int h,int r,int k)
            {
                Arm(13,22+y,l,h+y);
                Arm(22,22+y,r,k+y);
            }
            switch(who)
            {
                case Letty:
                    if(pose == Pose.Special) Hands(7-n*3,24-up,28+n*3,24-up);
                    else if(pose == Pose.Flourish)
                    {
                        Hands(17,27,26,26);
                        Art(20,19+y+n,".gggg",".gwwg","gwKwKg","gwwtwg",".RrrR","gwwwwwg","gwwKwwg","gwwKwwg",".ggggg");
                    }
                    else
                    {
                        Hands(17,25-up,24,24-up);
                        if(pose==Pose.Skill) Art(28,11-n*3,"gggg","..g",".g","gggg");
                        else if(pose==Pose.Treasure) Art(24,17-n*3,"..b","u.u.u",".uwu","buwub",".uwu","u.u.u","..b");
                        else Art(21+n,20+y-(Acting ? frame*3 : 0),".w..u","..Ww","u..w");
                    }
                    break;
                case Chen:
                    if (pose == Pose.Special) Hands(7+n*4,23-up,30,24-up);
                    else if (pose == Pose.Trick)
                    {
                        Hands(6,24+n*3,15,24+n);
                        Art(2,22+n*3,".DddD","DhhdD","DddD","DdD","DdD");
                    }
                    else if(pose == Pose.Treasure)
                    {
                        Hands(16,24,21,24);
                        Art(10,23+n,".DD.........DD","DdhDDDDDDDDDdhD","DdhHHhhhhHhhddD","DhdhhdddhhhhhdD","DdddhhhhhdddddD",".DDDDDDDDDDDDD");
                    }
                    else if(pose == Pose.Flourish)
                    {
                        Hands(21,25-up,29,21-up);
                        Line(34,9,30+n*3,16+n*4,'t'); Art(28+n*3,16+n*4,".rRr","rRTRr","rRRRr",".rrr");
                    }
                    else
                    {
                        Hands(16,25,22+n*3,20-up);
                        Art(21+n*3,19+y-up,"pop","sss",".o");
                    }
                    break;
                case Alice:
                    Hands(pose == Pose.Special ? 6 : 17,pose == Pose.Special ? 22-n*3 : 26,27,23-up);
                    if(pose==Pose.Trick)
                        Art(13,22+n,".....g","gwwwwwwgg","gWttttg.g",".gwwwWgg","ggggggggg");
                    if(pose==Pose.Treasure) { Line(13,23-n*2,22,25,'W'); Dot(13,23-n*2,'M'); }
                    if(pose is Pose.Special or Pose.Flourish)
                    {
                        Line(27,21-up,32,28+n,'W'); Line(26,21-up,23,28+n,'w');
                        Line(8,22+n,30,29-n,'W');
                        if(pose==Pose.Flourish) Line(12,28-n,28,21+n,'w');
                    }
                    if(pose==Pose.Skill) Art(21,20+n,".M..M",".KKKK","KKRKRK",".KKKK","KKKKKK","..KK",".K..K");
                    else Doll(22+n*2,22+y-up);
                    break;
                case Lily:
                    Hands(Acting ? 6 : 17,25-up,Acting ? 29 : 24,24-up);
                    if(pose==Pose.Flourish)
                        for(int i=0;i<4;i++) Art(7+i*6,7+(i%2)+n,".ww","wyyw",".ww");
                    else if(pose==Pose.Skill) { for(int i=0;i<=frame;i++) Dot(27+i*3,16,'K'); }
                    else if(pose==Pose.Treasure) Art(27,10+n*3,".rrr","rRwRr","..r","..r","...","..r");
                    else
                    {
                        Art(20,20+y-up,"..w",".wyw","..w","..a","..a");
                        Petal(25+n*3,21+y+n*2);
                        if(Acting) Petal(5+n,16-n*6);
                    }
                    break;
                case Lunasa:
                    Hands(13-n*3,26+n,25,22+n);
                    Art(12,21+y+n,"............ttty","..rr..rr..rtttt","rtYYrrttrttt","rtytttttttr","rttttrttrr",".rrr..rr");
                    Line(12-n*3,28+y,21-n*4,pose==Pose.Trick ? 11+n*3 : 20+y,'M');
                    if(pose==Pose.Treasure) Art(28,11+up,".R.R","R...R","..R","R...R",".R.R");
                    if(pose==Pose.Skill) Art(28,7+up,"..yY","..yt",".tyyY","...y","..y");
                    if(pose==Pose.Flourish) Art(11-n*2,24,"ttyyt","tYYYt",".ttt");
                    break;
                case Merlin:
                    int lower = Acting && frame == 2 ? 2 : 0;
                    Hands(17,24-up+lower,25-lower,24-up+lower);
                    Art(17-lower,20+y-up+lower,".............jt",".......yy...jYt","....t.t.t..jyYt","tyyYyyyyYyyYyYt",
                        "...yt.t.t.tyyYt","...yt.....ytjYt","....yyyyyyt..jt");
                    if(pose==Pose.Treasure) Art(7+4*frame,2+up,".y","yYy",".y");
                    if(pose==Pose.Skill) Art(3,14-up,".bb",".bb",".bb","..",".b");
                    if(pose==Pose.Flourish) Art(26+n,25,"rRRRr","rRTRr","rRrRr","r...r");
                    if(pose==Pose.Trick) Art(32,10+n*3,".MM",".M",".M","MM");
                    break;
                case Lyrica:
                    Hands(15-n*2,25-up,25+n*2,25);
                    Piano(10+n*2,pose==Pose.Treasure ? 38+n : 25+y);
                    if(pose==Pose.Trick) Art(27,10-n*3,"MMM","...M","..M","....","..M");
                    if(pose==Pose.Skill) Art(24+n*3,18-up,".tty","tyYyt","tyYyt",".tty");
                    if(pose==Pose.Flourish) Piano(6-n*4,19-n*3);
                    break;
                case Youmu:
                    if(pose==Pose.Special)
                    {
                        Hands(15,24,26,21+5*n); Petal(27,11+4*frame);
                        Line(23,22+4*n,33,19+10*n,'W'); Line(24,22+4*n,34,19+10*n,'u');
                    }
                    else if(pose==Pose.Treasure)
                    {
                        Hands(17,26,24,23);
                        Line(27+3*n,16,14-5*n,34,'t'); Art(9-5*n,32,"...ttt","..tyytt",".tyyytyt","tytytytt","tttttttt");
                    }
                    else if(pose==Pose.Skill)
                    {
                        Hands(12,28,24,25-up); Art(23,16-up,".PP","PPP",".ww","www",".aa","aaa",".t",".t");
                    }
                    else
                    {
                        Hands(17,26,25,26);
                        Wisp(pose==Pose.Flourish ? 14+10*n : 17+n,pose==Pose.Trick ? 18+n : 20+y-up);
                    }
                    break;
                case Yuyuko:
                    Hands(15,26,23,24-up);
                    if(pose is Pose.Special or Pose.Treasure or Pose.Flourish) Fan(19-n*2,20-up);
                    if(pose==Pose.Treasure) Art(6,16+n*5,"PP..PP","wPRRPw",".PRRP",".P..P");
                    else if(pose==Pose.Skill)
                    {
                        Art(26,12-frame*3,".ggg","guuug","gwwwg",".gWg","..g");
                        for (int row=24;row<42;row++)
                            for (int col=5+(row+frame)%2;col<30;col+=2)
                                if ((row+frame)%3 != 0) pixels[col,row]='\0';
                    }
                    else if(!Acting || pose==Pose.Trick)
                    {
                        Art(16,25+y-up,"WwwwwwwW",".gggggg");
                        if(pose!=Pose.Trick || frame<2)
                            Art(16,21+y-up,".PPwPP","PwwwwPP","aaPPPPa",".jaaaa");
                        if(pose == Pose.Trick && frame==0) Art(9,26,".PPPP","PPwwPP","aaaaaa",".gggg");
                        if(pose == Pose.Trick && frame==2) Art(26,15,"..Y",".yYy","..Y");
                    }
                    break;
                case Ran:
                    Hands(Acting ? 10 : 15,25-up,25+n*3,23-up);
                    if(pose is Pose.Special or Pose.Trick)
                        for(int i=0;i<3;i++) Art(7+i*8,23+i*n*2,"jYYj","jyYj","jYyj","jyYj","jYYj");
                    else if(pose==Pose.Treasure)
                    {
                        Art(16,23,"D..DDD..D","DhdhhhhdD","DhhHHhhhD","DhKKdKKdD",".DDpppDD");
                        Art(15+n*3,21,"ttttttt","t.t.t.t");
                    }
                    else if(pose==Pose.Flourish) Art(14,22+n,".tyyt.twtt","tyYYtttyyt","tyyyt.tyyt","rrrrrrrrrr","rRRRRRRRRr",".rrrrrrrr");
                    else Art(14,22+y+n,"tttttttttt","tyYtyyytyt","tYtyttytyt","tttttttttt","ttYttyYtyt","tttttttttt");
                    break;
                case Yukari:
                    Hands(15,25,24+n*3,23-up);
                    Fan(13+n*3,18+y-up);
                    if(pose is Pose.Special or Pose.Treasure or Pose.Flourish)
                    {
                        Art(3,27+n*3,".jKKKKKKKKKKj","jKKwRKwKKwRwKj",".jKKKKKKKKKKj");
                        if(pose==Pose.Flourish) Art(7+n,22,"s.ss","ssss","osso",".ss",".WW",".WW");
                    }
                    else if(pose==Pose.Skill) Art(29,12+n,".y","yYy",".y");
                    break;
            }
        }

        void SpringDetails()
        {
            if(who==Youmu && pose is not (Pose.Idle or Pose.Trick or Pose.Flourish))
                Wisp(1,16+Offset+(Still ? 0 : N*3));
            if(who==Alice && (Air || Grab)) Doll(1,23+N*2);
            if(who==Lyrica && Air) Piano(7,37+N);
            if(who==Lily && Air) Petal(2,25+N);
            if(who==Yukari && Air)
            {
                Line(25,26,34,22,'M'); Art(25,20,"....rRr","..rrAARrr",".rawwwwaRr","rraaRRaaRrr");
            }
        }
    }
}
