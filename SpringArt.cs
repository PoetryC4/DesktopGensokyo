// TH07 export cels. The 36 × 44 grid, face, limbs and foot anchors are shared with TH06.
static partial class CastArt
{
    internal const int Chen = 12;
    const int Letty = 11, Alice = 13, Lily = 14, Lunasa = 15, Merlin = 16,
        Lyrica = 17, Youmu = 18, Yuyuko = 19, Ran = 20, Yukari = 21;

    sealed partial class Cel
    {
        // Each row is one held outline, from the hooked tip down to the skirt.
        // The tips lead in turn. The roots stay fixed, even when she blinks.
        void CatTails()
        {
            void Tail(bool right, int swing)
            {
                string[] rows = swing switch
                {
                    2 => [".....DD","....DhdD","...DddD","..DddD","..DdD",".DddD",".DhD",".DhD",".DdD"],
                    1 => ["....DD","..DDhdD",".DdddD",".DdDD",".DdD","DddD","DhD","DhD",".DdD"],
                    -1 => ["..DD",".DhdD","DddD","DdD","DdD",".DdD",".DhD","..DhD","..DdD"],
                    -2 => ["",".DD","DhdD","DdD","DdD",".DddD","..DhD","..DhD","..DdD"],
                    _ => ["...DD",".DDhdD",".DddD","DdDD","DdD","DdD",".DhD",".DhD",".DdD"]
                };
                int top = (right ? 18 : 19) + Offset;
                void Row(int y, string row)
                {
                    for (int u=0; u<row.Length; u++)
                        if (row[u]!='.') Dot(right ? 35-u : u, y,
                            y < top+3 && row[u]!='D' ? 'w' : row[u]);
                }
                for (int j=0; j<rows.Length; j++) Row(top+j,rows[j]);
                int bend = top+rows.Length;
                Row(bend,"..DdD");
                Row(bend+1,"..DddD");
                Row(bend+2,"...DddDD");
                Row(bend+3,"....DdhhddDDD");
                Row(bend+4,".....DDddddddD");
                Row(bend+5,".......DDDDDD");
            }
            int phase = tailCel switch { 3 => 1, 4 => 2, 5 => -1, 6 => -2, _ => 0 };
            Tail(false,phase);
            Tail(true,-phase);
        }

        void YoumuBack()
        {
            // The diagonal silhouette stays behind the hair, sleeves and skirt.
            int y = Offset - (Sit ? 3 : 0);
            int top = 10+y, end = (Air ? 32 : 37)+y;
            int start = pose == Pose.Special ? 9 : 1;
            for (int x=start; x<=34; x++)
            {
                int row = top + (int)Math.Round((end-top)*(x-1)/33.0);
                bool band = x is 1 or 2 or 10 or 11 or 29 or 32 or 33;
                Dot(x,row-2,'K');
                Dot(x,row-1,band ? 'Y' : x<9 ? 'C' : 'g');
                Dot(x,row,band ? 'y' : x<9 ? (x%2==0 ? 'w' : 'a') : 'M');
                Dot(x,row+1,band ? 't' : 'K');
                Dot(x,row+2,'K');
            }
            if (pose != Pose.Special)
            {
                Art(5,top+3,".....K","....KYK","...KYtK","..KYtK",".KYtK","KYtK",".KK");
                Art(1,top-2,"KYY","Kyt","KK");
            }
            Art(32,end-1,".KyK","KyYK","KytK",".KK");
        }

        void YuyukoHair()
        {
            // One nape under both curls. Wind sweeps the bottom rows together.
            int x = 7+HeadX;
            for(int j=8; j<=26; j++)
            {
                int gust = Air ? Math.Max(0,j-12)*2/3 : 0;
                int l = x-2 - gust + (j<12 ? (12-j)/2 : 0) - (j>=18 ? 1 : 0);
                int r = x+22 - (Side ? Math.Max(0,j-14)/2 : 0) + (j is >=18 and <=22 ? 1 : 0);
                if(j>22) { l+=j-22; r-=j-22; }
                for(int u=l;u<=r;u++)
                {
                    int edge = Math.Min(u-l,r-u);
                    char color = edge==0 || j==26 ? 'D' :
                        edge==1 || edge>=7 || j>=24 ? 'd' :
                        (j is 14 or 20) && edge is 2 or 3 ? 'H' : 'h';
                    Dot(u,HeadY+j,color);
                }
            }
            int curl = x-3-(Air ? 6 : 0);
            Art(curl,HeadY+19,"..dhhhhd","..hHHhhhd","..hhhhhhd",".Dhhddhhd",
                ".DhdDdhhdD","..DdhhhdD","...DdddD","....DDD");
            if(!Side)
                Art(x+17,HeadY+19,".dhhhhd",".dhHHhh",".dhhhhh",".dhhdhd",
                    ".dhhdhD","DdhhhdD",".DdddD","..DDD");
        }

        void SpringBack()
        {
            int n = Still ? 0 : N;
            if (who == Youmu) { YoumuBack(); return; }
            if (who == Yuyuko) { YuyukoHair(); return; }
            if (who == Chen && pose == Pose.Idle) { CatTails(); return; }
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
                    Art(x-(dir < 0 ? 3 : 0), y-2, ".DDD","DwwwD","DWWD");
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
            if (who is Lily or Yukari or Letty or Alice or Merlin)
            {
                int end = who is Lily or Yukari ? 33 : 23;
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
                    Art(x-2,y+2,".ggg","gwwWg","gwwwwg","gwwWg",".gWg");
                    break;
                case Chen:
                    Art(x,y+1,"......jjjjjjjj","...jjjAAAAAAAAjjj","..jAAaaaaaaaAAAAaj","..jaaaaaaaaaaaaaajj",
                        ".jaaaaaaaajjjjjjjaj",".jAAaaAAaaAAaaAAaajj","..ggwwggwwggwwggwwg","...gg..gg..gg..gg");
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
                        "..VCcccccccvvV",".VggwwgwgwgwwgvV","VwwWwwwwwwwwWwwV",".KKKKKKKKKKKKKK");
                    if (who == Lunasa) Art(x+dx+5,y,"....rr","...rTRr","....rRr","r..rRRr",".rRRRr","..rrr");
                    if (who == Merlin) Art(x+dx+4,y,"...a",".a.a.a","..aaa..","aaauaaa","..aaa..",".a.a.a","...a");
                    if (who == Lyrica) Art(x+dx+4,y,"...j","..jAj","jaAAaaj",".jaAaj","..aja",".j...j");
                    Art(x-1,y+9,".VcccV","VCCccV","VcccvV",".VvvV","..VV");
                    break;
                case Youmu:
                    Art(x,y,"........DDDDDD",".....DDDhhhhhhDDD","...DDhhhhhhhhhhhhDD",
                        "..DhhhhhhHHHHhhhhhhD","..DhhhhHHhhhhHHhhhhhD",
                        ".DhhhhHhhhhhhhhHhhhhD",".DhhhhhhhhhhhhhhhhhhhD",
                        "DhhhhhhhdhhhhhhhhhhhdD","DhhhhHhdhhhhhdhhHhhhdD",
                        "DhhhHhHdhhhhdhhdhHhhhdD","DhhhhhhdhhhdhhdhhhhdhdD",
                        "Dhhhhdd...........hdhdD",".Dhhdd............ddhdD");
                    Art(x,y+2,"......jjjjjj",".....jaaaaaajj","....jajjjjjjaajj","...jaj......jjaaj",
                        "...jj.........jjaaj","................jjaj","..................jj");
                    Art(x-3,y+1,"jjj......jj","jAAjj...jaaj","jaAaaajjaAaj","jaaaAajaAaaj",".jaaajAjaaj",".jjajjjjjj",
                        "..jjaj..jaj","...jaaj..jj","...jjjj");
                    break;
                case Yuyuko:
                    Art(x-2,y+1,".......VVVVVVVVVV",".....VVCCCCCCCcccVV","...VVCCccccccccccccVV",
                        "..VCccccccccccccccccvV",".VCccccccvvvvvvvvvvvcvV","VccvvgggggwwwwwgggggvvvV",
                        "VvgwwwwwwwwwwwwwwwwwwggV",".gWwgwwWwwgwwWwwgwwWwwg","..gg.ggggg.ggggg.ggggg");
                    Art(x+7,y,"....g","...gwg","..gwwwg",".gwrrrwg",".gwRwRwg","gwRRwRwwg","gwwwwRwwg","ggwRRwwwgg");
                    Art(x-1,y+10,".hhhh",".hHhh","hhHhd","hhhhhd","hhhdhd","hhhdhd",
                        "hhdhhd","hdhhdD","ddhhdD",".dhhdD",".dhdD","..dD");
                    Art(x+18,y+10,"hhhh","hhHh","hhHh","dhhh","dhhh","dhhh","hdhh","hhdh","hhdh","hdd");
                    break;
                case Ran:
                    Art(x-2,y,"..gg................gg",".gwwgg............ggwwg",".gwwwwgg.gggggggggwwwwg",
                        "gWwwwwwwgwwwwwwwwwwwwwWg","gWwwwwwwwwwwwwwwwwwwwwWg","gWwwwWWWWwwwwwwWWWWwwwWg",
                        "gWWggaaaaaaaaaaaaaaggWWg","gggWWWwwwwwwwwwwwwWWWggg",".gwwgwwWwwgwwWwwgwwwWg");
                    Art(x-2,y,".buu..",".ubWgg","b.gwWwg","..tyYYy","..tytyy","...yYtt","..ttt");
                    Art(x+15,y,"...uub","..gWbu.","gwWwg.b","yYYyt..","yytyt..","ttYy...","..ttt");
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
                    Art(u+4,v+2,"y.y.y","Y.Y.Y",".yyy.","..y..",".yyy.");
                    Art(x+3,y+2,"....gwwwwg","...gwwWWwwg","..gwwwWWwwwg","..gwwwWWwwwg",
                        ".gwwwWwwWwwwg","gWwwWwwwwWwwWg",".gWWwwWWwwWWg");
                    Art(x+2,y+8,"wwWWwwWWwwWWwwWW",".gwwggwwggwwggw"); break;
                case Chen:
                    Art(u,v+2,"yyyyywwyyyyy","yywwwwwwwwyy",".WwwWwwWwwW.","...gwwwwg...","...ww..ww");
                    Art(x+1,y+7,".wwwwwwwwwwwwwwww.","vccccccccccccccccv","gwwwwwwwwwwwwwwwwg"); break;
                case Alice:
                    Art(u-1,v+2,"gwwwwWaaWwwwwg","gWwwgRAaRgwwWg",".KKK.AaA..KKK");
                    Art(u+1,v+7,"jaaAAaaaaj");
                    Art(x+1,y+8,".ggWWWWWWWWWWWWgg","ggwggwwggwwggwwggg"); break;
                case Lily:
                    Art(x+1,y+7,"a..a..a..a..a..a.a",".aa.aa.aa.aa.aa.a"); break;
                case Lunasa: case Merlin: case Lyrica:
                    Art(u+5,v+3,"Aa","aj","..","Aa","aj");
                    Art(x+1,y+7,who==Lyrica ? ".ww..ww..ww..ww..w" : ".aa..aa..aa..aa..a",
                        who==Lyrica ? "w..ww..ww..ww..ww." : "a..aa..aa..aa..aa.",
                        who==Lunasa ? "gwwwwwwwwwwwwwwwwg" : "gKKKKKKKKKKKKKKKKg"); break;
                case Youmu:
                    Art(x+3,y+5,"..w....w....w",".ww...ww...ww","w.w..w.w..w.w",".w....w....w"); break;
                case Yuyuko:
                    Art(u,v+2,".gww....gwwg","..gww..gwwg","...gwwgwwg","....gwwgg",".VVvCCvvVVV",".VVvvvvCvVV");
                    Art(x+2,y+6,".w..w......w..w",".wwww......wwww","..ww..wwww..ww","ggWwwwWwwWwwwWgg"); break;
                case Ran:
                    Art(u+2,v+3,"jazzzzaj","jAaaaaAj","jAaaaaAj");
                    for(int i=0;i<10;i++) Art(x+6,y+1+i,"jAaaaaaj");
                    Art(x+7,y+2,"w.w.ww","..w..w","www.ww","..w...","..wwww",".w...w",".www.w"); break;
                case Yukari:
                    Art(u+1,v+2,"wwWwaawWww",".wWjaajWw.","...jaaj...","...jwaj...","...wwww...");
                    Art(x+1,y+7,"..vvcCccvvcCccvv..","gwWwwWwwWwwWwwWwwg",".gWggWggWggWggWgg"); break;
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
                        int h = 21+5*n;
                        Hands(15,24,26,h);
                        Petal(27,11+4*frame);
                        Line(23,h-2*n,28,h+n,'K');
                        Art(26,h-1,"ss.y","poYYy","..yt");
                        for(int j=0;j<7;j++)
                        {
                            int v=h+n+(int)Math.Round(j*n*.64);
                            Dot(29+j,v-1,'g'); Dot(29+j,v,'w'); Dot(29+j,v+1,'u');
                        }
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
