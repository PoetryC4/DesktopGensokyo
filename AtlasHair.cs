static partial class CastArt
{
    sealed partial class Cel
    {
        // All costume attachments share the same integer head origin. "left" and
        // "right" describe the front drawing; the app mirrors a completed cel.
        void AtlasBack()
        {
            int x=7+HeadX,y=HeadY;
            switch(who)
            {
                case Hatate:
                    // High ties, two tapered S-curves and a narrow turned tip.
                    foreach(int side in new[]{-1,1})
                        for(int j=0;j<21;j++) {
                            int curl=j<5?j/2:j<11?3-(j-5)/2:j<16?(j-11)/2:3-(j-16);
                            int u=x+11+side*(11+curl)+(Air?-j/2:Sway*j/16);
                            u=Math.Clamp(u,3,32);
                            Art(u-3,y+6+j,j==20?"..DD":j>17?".DdhdD":j>15?"DdhhhdD":j%9==3?"DhHHhhD":"DdhhhdD");
                        }
                    break;
                case Sunny:
                    foreach(int u in new[]{x-4,x+16})
                        Art(u,y+6,".DDDDDD",".DhhhhhdD","DhHHhhdhD","DhhdhhhdD","DhdhhhdhD","DhdhdhdD",".DhdDhD",".DdD.D","..D");
                    break;
                case Benben:
                    JourneyLocks(21);
                    foreach(int side in new[]{-1,1})
                        for(int j=0;j<13;j++) {
                            int u=x+10+side*(9+(j<6?j/2:6-j/2))+(Air?-j/2:Sway*j/13);
                            Art(u-2,y+18+j,j==12?"..D":j>9?".DdD":j<3?"DhhhdD":"DdhhD");
                        }
                    break;
                case Seiran:
                    JourneyLocks(23);
                    foreach(int u in new[]{x-3,x+16})
                        Art(u,y+12,"..DDDDD",".DhhHhhdD","DhhHHhhhdD","DdhhhhhhdD","DdhhhdhddD",
                            ".DdhhdddD","..DddhdD",".DhhhhhhdD","DdhHHhhhhdD","DdhhhhhddD",".DdhdhdD","..DD.DD");
                    break;
                case Luna:
                    foreach(int i in new[]{-1,1})for(int j=0;j<3;j++)
                        Art(x+7+11*i-i*j,y+11+4*j,".DDDDDD",".DhHHhhdD","DhhhhddD","DdhdDDD",".DddhhdD","..DDDDD");break;
                case Star: case Kokoro: case Kagerou: case Clownpiece: case Junko:
                    JourneyLocks(who==Star?31:33);break;
                case Seiga: case Mamizou: case Wakasagihime: case Raiko: case Yatsuhashi: case Yoshika:
                case Miko: case Hecatia: case Sagume: case Kasen: case Sumireko: case Tojiko:
                case Kyouko: case Sekibanki: case Seija: case Ringo:
                    JourneyLocks(who switch {
                        Hecatia=>26, Sumireko or Kasen=>23, Yatsuhashi or Ringo or Tojiko=>19,
                        Kyouko or Seiga or Seija or Sagume or Wakasagihime=>20, _=>21
                    });
                    break;
                case Futo:
                    for(int j=0;j<20;j++)
                        Art(x-3-(Air?j/2:0)+Sway*j/14,y+6+j,
                            j==0?"...DDDDD":j<3?".DHHhhhhD":j<16?"DhhHhhdhD":j<18?"DdhhhhddD":j<19?".DdhdDD":"..DD");
                    break;
            }
            if(who is Sumireko or Sekibanki)
            {
                for(int j=0;j<16;j++)
                {
                    int w=7+j/2;
                    for(int i=-w;i<=w;i++)
                    {
                        int r=w-Math.Abs(i);
                        char ink=r==0?'K':who==Sekibanki ? r<3?'c':r==3?'j':'n':
                            r<3?'M':(i+3*j+40)%7==0 && j%4!=0?'Q':'r';
                        Dot(18+i-(Air?j/2:0),18+j+Offset-Math.Abs(i)/6,ink);
                    }
                }
            }
            if(who is Sunny or Luna or Star or Sagume or Clownpiece)
            {
                for(int side=0;side<(Side||who==Sagume?1:2);side++)
                {
                    string[] plume=who switch {
                        Sunny=>[".B",".BwB",".BwwB",".BwWwB","..BwWwB","..BwWWwB","...BwWWwB","...BwwWWwB",
                            "....BwwwwwwB","....BWWWwwww","...BwwwwwB","..BwwWWwB","..BwWwwB",".BwwwB",".BwB"],
                        Luna=>["g","gwg","gwWgg",".gwWwgg",".gWwwwWgg","..gWwwwwwg","....gWWwwwgg",".....ggWWWWWg","...ggwwwwgg",
                            "..gwwwWgg",".gwwWgg","gwWgg","gWg","gg"],
                        Star=>[".gBB",".BwWwB","..BwwwB",".BwwWwwB",".BwWwwwwB","..BwwWWwwB","...BwwWWwwB","....BwwwwwB",".....BWWWwwB",
                            "...BwwwwwB","..BwwWwwwB","..BwwWwwB","...BwwBB","....BB"],
                        Sagume=>["g","gwg","gwwg","gwwwgg",".gwwwwgg","ggWWWwwwgg","gwwwwwWWwwgg","gWWwwwwwwWwwg",
                            ".gwwWWWWwwwwWg","ggWWwwwwwWWWWg",".gwwwWWWWwwwwg","..gWwwwwwwWWgg","gggWWWWWwwwwg",
                            ".gwwwwwwWWWg","..gWWWwwwwg",".ggwwwWggg","gwwWWgg","ggggg"],
                        _=>["..f","..fFf",".fFQFf",".fQFFff","fFfFQFFff","ff.fFQQFf","f..ffFQFFf","....fFQFFFf",
                            "....ffFfffff","...fFQFff","...fff"]
                    };
                    int v=(who==Sagume?10:15)+Offset-(Air||Grab?2*N+3:Settle);
                    for(int j=0;j<plume.Length;j++)for(int u=0;u<plume[j].Length;u++)
                        if(plume[j][u]!='.')Dot(side==0?u:35-u,v+j,plume[j][u]);
                }
            }
            if(who is Mamizou or Kagerou)
            {
                int spread=who==Mamizou?6:3;
                for(int j=0;j<17;j++)
                {
                    int u=13-j*3/5+Sway*j/16,v=37-((j*j)/16)-(Air?4:0);
                    if(who==Mamizou){u=Math.Max(6,11-j/2)+Sway*j/17;v=36-j-(Air?2:0);}
                    else u=Math.Max(u+1,4);
                    int w=Math.Min(spread,Math.Min(j+1,17-j));
                    for(int i=-w;i<=w;i++)
                        Dot(u+i,v,Math.Abs(i)==w?'D':who==Mamizou?((j+Math.Abs(i)/2)/4%2==0?'D':'j'):
                            j>=14?'H':i<1?'d':'h');
                    if(j>8 && who==Kagerou)Line(u-w+1,v-1,u+w-1,v-1,j>=14?'H':'h');
                }
            }
            if(who==Doremy)
            {
                Line(15,31+Offset,5,36+Offset,'K');
                Line(5,36+Offset,3,26+Offset+Sway,'M');
                Art(1,24+Offset+Sway,".KKK","KMccK","KccvK",".KvK","..K");
            }
            if(who==Junko)
                for(int side=-1;side<=1;side+=2)
                    for(int j=0;j<(side==1?4:3);j++)
                    {
                        int u=18+side*(13-j),v=(side==1?6:9)+8*j+Offset+(Still?0:Sway);
                        for(int k=0;k<12;k++)
                        {
                            int curl=k<5?k/2:k<8?7-k:7-k-(k-8);
                            int q=u+side*curl;
                            Dot(q,v+k,'F');
                            if(k>0 && k<10)Dot(q-side,v+k,k is 3 or 4 or 5?'Q':'E');
                            if(k>2 && k<8)Dot(q-2*side,v+k,'m');
                            if(k>=7)Dot(q+side,v+k,'F');
                        }
                    }
        }

        void AtlasGlasses(int x,int y,char rim)
        {
            for(int i=0;i<2;i++)
            {
                int u=x+(i==0?5:12);
                const int w=5;
                for(int j=0;j<5;j++){
                    Dot(u,y+13+j,rim);Dot(u+w,y+13+j,rim);
                }
                Line(u+1,y+18,u+w-1,y+18,rim);
                Dot(u+1,y+12,'w');
            }
            Line(x+10,y+14,x+12,y+14,rim);
        }

        void AtlasMask(int x,int y,int expression)
        {
            Art(x,y,".rr...rr","rTRr.rTRr","rRwwwwwRr","gwwwwwwwg","gRwwwwwRg",
                expression%2==0?"gwKKwKKwg":"gwKwwwKwg",
                "gRwwwwwRg",".gwWrWwg","..gwwwg","...ggg");
        }

        void AtlasPlanet(int x,int y,int world)
        {
            if(world==0)Art(x,y,"..bbb",".buuub","bulllub","bl8uubb","bulb88b",".bbub8","..bbb");
            if(world==1)Art(x,y,"..yyy",".yYwYy","yYYyYYy","yYYyYty","ywYYYyy",".yyyyy","..ttt");
            if(world==2)Art(x,y,"..rrr",".rPTRr","rPTTRRr","rTrrRPr","rRRPRrr",".rRRrr","..rrr");
        }

        void AtlasHat(int x,int y)
        {
            switch(who)
            {
                case Hatate:
                    Art(x+5,y,"...jjjjj","..jAAAAaj",".jAaaaaaaj","jAaaajaaaaj","jajjaajjaaj",".jjjjjjjjj");
                    foreach(int u in new[]{x-3,x+17}) Art(u,y+6,"jj...jj","jAj.jAj","jaajAaj",".jaaaaj","..j.jj",".aj.ja");
                    break;
                case Sunny:
                    Art(x+2,y+1,"....gg..gg..gg","..ggwwggwwggwwg",".gwwwWwwwwWwwwWg","gWwwggggggggwwWWg");
                    foreach(int u in new[]{x-3,x+18})Art(u,y+5,"rr...r","rCRrrCr","rccRccr",".rrcrr",".cr.rc");
                    break;
                case Luna:
                    Art(x-1,y,".........ggggggg",".....ggggwwwwwwwggg","...ggwwwwwwwwwwwwwwgg","..gwwwwwwwwwWwwwwwwwwg",
                        ".gWwWWwwwwwwwwwWWwwwwWg","gWwwggggggggggggggwwWWg","gwwWgwwwggwwggwwggWwwwg",".gggg.gg..gg..gg..gggg");
                    foreach(int u in new[]{x-3,x+17}) Art(u,y+4,"KKK...KK","KMgK.KMK","KMMKMKMK",".KMMKMK","..K..KK",".MK..KM");
                    break;
                case Star:
                    Art(x+3,y,"VVVVV.....VVVVV","VvCccVVVVVccCvV","VccCccvcvccCccV","VgWWggvcvggWWgV",
                        "VvcccvVVVvcccvV",".VccV.....VccV","..Vv.......vV");
                    Art(x+5,y+9,"hhdhhhhhhdhh","hhdhhhdhhdhh","ddhddhdhdddh","ppdppdpdpppd");
                    break;
                case Kyouko:
                    Art(x-4,y+5,".....DDDDD","...DD01100D","..D0011100D",".D0111000D","D0110000D","D00000DD","D00DDD","D.D");
                    Art(x+15,y+5,".DDDDD","D00110DDD",".D0011100D","..D0011100DD","...D00001100D","....D000000D",".....DD00DD",".......D.D");
                    foreach(int u in new[]{x-1,x+17})
                        Art(u,y+15,".DdhhD","DhhddD","DdhhdD",".DhHhdD","..DdhhD",".DhdDD","..DD");
                    break;
                case Yoshika:
                    Art(x-2,y,".............fffff","..........fffFFFFFff","........fFFQFFFFFyFFf","......ffFFfFFFFFyyyFFf",
                        "...rrrfffFffFFFFyFyFFf",".rRcccRRRrrfFfFFFFFFFf","rRRrrrrrrrrrrrfFffFFff","rrr.......rrRRrfFfff","r...........rrrrr");
                    if(pose!=Pose.Treasure||frame==0)Art(x+10,y+7,"YYY","YrY","rrr","YrY","rrr","YrY","YrY","YYY");
                    break;
                case Seiga:
                    foreach(int u in new[]{x+2,x+11})Art(u,y,"..DDDDD",".DhHHhhD","DhdDDDhdD","Dhd...Dhd","Dhd...Dhd",".Dhd.DhdD","..DhhhdD");
                    Line(x-4,y+1,x+23,y+7,'D');Line(x-4,y,x+23,y+6,'q');
                    Art(x-4,y,".qq","qyYq","yq.q",".q","..y","..q","...y");
                    foreach(int u in new[]{x-1,x+17}) Art(u,y+16,"DhhhD","DdhhhD",".DhdDD",".DhD",".DD");
                    break;
                case Tojiko:
                    Art(x+4,y-2,"....KKKKK","...KMggMMK","...KMMMMMK","...KMMMMMK.KK","...KMMMMMK.K.K","..aAAaMMMK..KK",
                        "K.aaAAaaaKKK",".KKKaaaaaK","...KKKKKK");
                    foreach(int u in new[]{x-1,x+17})Art(u,y+13,".DhhdD","DhdhhD","DhdhdD",".DddhD","..DhdDD",".DdD.D","..D");
                    break;
                case Futo:
                    Art(x+5,y-2,"....VVVVVV","...VvWvvVvV","..VcWvWvvvV","..VWvvvWvvV",".VcvWvvvWvV",
                        ".VvvvWWvvWV","VWvvvvvWWvV","VvWWWWWvvvV","VVVVVVVVVV");
                    Art(x+15,y+4,"WWg",".gWgg","...gWWgg",".....gWgg",".......gWW");
                    break;
                case Miko:
                    Art(x,y,"...D.............D","D..DhD.........DhD..D","DhhHhhD.......DhhHhhD",".DdHhhdDDDDDDDdhhHdD",
                        "DDhhHhhhdhhhhdhhHhhDD",".DdhhhhdhHHHhdhhhhdD","DhhhdhddhhHHhhdhdhhhD",".DDdhhhddhHhdhhhdDD");
                    foreach(int u in new[]{x-1,x+17})Art(u,y+10,"..VVV",".VcMMV","VcMyyMV","VCMyMyV","VcMyyMV",".VvMMV","..VVV");
                    break;
                case Mamizou:
                    foreach(int u in new[]{x-1,x+15})Art(u,y,"..D",".DKD",".DKhD","DKDppD","DKdpdhD","DhhddhdD",".DhhhhD");
                    Art(x+4,y+1,".......GGGGG","....GGG8888G","..GG88L888G",".G8888G88G","G888GGGGG","GGGGG");
                    AtlasGlasses(x,y,'0');
                    break;
                case Kokoro:
                    if(!WideAct) {
                        Art(x-4,y+3,".KKKKKK","KMMMMMMK","MeeeeeewM","MwwwwwwwM",
                            "MwKKwKKwM","MwWwwwWwM","Mewwwwwem",Settle==1?".mwrRrwM":".merRrem","..mwwwm","...mmm");
                        Art(x-5,y+8,"r","R","R","r","rR","rR");
                    }
                    break;
                case Wakasagihime:
                    foreach(int u in new[]{x-2,x+18}) Art(u,y+13,".DddD","DhhhdD","DhhdhD",".DhhdD","DhdDdD",".DdDD","DddD",".DD");
                    Art(x-4,y+11,"D","DhDD","DhdhD","DdhhhD",".DdhhD","..DddD","...DD");
                    Art(x+19,y+11,".....D","...DDhD","..DhhhD",".DdhhD","DddhhD","DdhDD",".DD");
                    break;
                case Sekibanki:
                    if(!WideAct)Art(x-2,y+1,"j......................j","jaaaj...............jaaj","jAaaaajj.........jjaaAaj","jaaAaaaaajjjjjjaaaaaaaaj",
                        "jvaaaajDDDDDDDDjjaaaavaj","jaajDD..........DDjaaaaj",".jj..................jj");
                    Art(x+4,y+9,"hhhhhdhhhhhdh","hhhdhdhhhhdhd","dhhdddhhhdhdd","pddppppdppdpp");
                    break;
                case Kagerou:
                    Art(x-2,y,".D",".DhD",".DhhD","DhdphD","DhdpshD","DhddphhD","DhhhddhhD",".DhhhhhhD");
                    Art(x+14,y,".......D",".....DhD","....DhhD","...DhphdD","..DhsphdD",".DhhpddhD","DhhddhhhD","DhhhhhhD");
                    break;
                case Benben:
                    Art(x-1,y+4,"...888","88.ll8","8ll88.ww","..8.wwWwg","...gwYyww","...wwyYwg","...gwwgw",".88.gg","8ll8");
                    break;
                case Yatsuhashi:
                    Art(x,y+2,"......jjjjjjjjjj","....jjAAAAAAAAAAjj","...jAaKaaKaaKaaKAaj","..jAKaKKKKKKKKKKaKAj",".jAaK...........KaAj","jaj...............jaj");
                    break;
                case Seija:
                    Art(x,y+1,"..........DDDDDD","........DDdhhdD",".....DDDhhhdDD","...DdhdhhDD","..DhHD");
                    Art(x+8,y+4,"..rr","..wRRr",".wwrRRr","wwWWrRr","wwW..rRr","wW....rR","W......r");
                    Art(x+2,y+8,"...wWWww","..wwwwW","..wwW","..wW",".Ww",".W");
                    foreach(int u in new[]{x-1,x+17}) Art(u,y+14,".DhhdD","DhhhdD","DhhhdD","DhhdD","DhdDD.DD",".DdhhhD","..DDDD");
                    Art(x+2,y+5,"..gg",".gWg","gWg");Art(x+17,y+5,"g","gWg",".gg");
                    break;
                case Shinmyoumaru:
                    Art(x-1,y,".......KKKKKKKKK",".....KKMMMMMMMMMKK","....KMMKKKKKKKKKMMK","..KKKKKKKKKKKKKKKKKKK",".KMMMyMMMMMyMMMMMMMyMK",
                        ".KMMyYyMMMMMyyMMMyMyMK","KyyMMyMyyyMMMMMMyMyyMyK","rrrrKKKKKKKKKKKKKKKrrr","rrr.................rr");
                    break;
                case Raiko:
                    Art(x+2,y+6,"..HhHhhhhhhdd","..hhhdhhHhhhd","..hhhhdhhhhhhd","...hhhhdhhhhhd","...dhhhhdhhhhdd",".....ddhhdhhhd",".......dddhhdd");
                    foreach(int u in new[]{x-1,x+17}) Art(u,y+13,"DhhhdD","DdhhhD",".DhdhdD",".DdhhhD","..DhhddD","...DdDD","....D");
                    break;
                case Sumireko:
                    Art(x-2,y,".......KKKKKKKKKK",".....KKggMMMMMMMMKK","....KMgMMMMMMMMMMMK","....KMMMMMMMMMMMMMK",
                        "....KMMKKKKKKKKKKMK","..KKKKMMMMMMMMMMMMKKKKK","KKMMMMMMMMMMMMMMMMMMMMMKK",".KKKKKKKKKKKKKKKKKKKKKK");
                    Art(x+12,y+1,"gg....gg","gweggeWg","gewWWweg","gWeggWeg",".gg..gg");
                    foreach(int u in new[]{x-2,x+18})Art(u,y+13,".DhhhD",".DhhdD","DdhddD","DhhhdD",".DhhhD","..DddhD","..DhhddD",".DddDD","..D");
                    AtlasGlasses(x,y,'r');
                    break;
                case Kasen:
                    foreach(int u in new[]{x-2,x+16})Art(u,y,"...gggg","..gweeeg",".gwwweeeg","gweeeeeeEg",
                        "gweeeeeEEg","geeeeEEEg",".gEEEggg","..gggrrr","..r..r.r");
                    Art(x-4,y+15,"...Dhh","..DhhD",".DhdDD","DddD","DD");
                    Art(x+19,y+16,"DhhD",".DhhDD","..DhdhD","...DDDD");
                    break;
                case Seiran:
                    foreach(int i in new[]{0,1}) {
                        int u=x+2+9*i+(Grab?N:0);
                        Art(u,y-2,"......K",".....Kr","....KRw","...KRRg","..KRRg","..KRrg",".KRrg",".KRrK","..KK");
                        if(i==0)Art(u+2,y+1,"yY","ty","y");
                    }
                    break;
                case Ringo:
                    foreach(int u in new[]{x-3,x+19})Art(u,y+4,"..gg",".gWwg","gwwwg","gwwwg","gwwWg",".gwwWg","..gWWg","...gg");
                    Art(x-1,y,".......000000000","....000122211111000","..00122211111111110",".01221111111121111110",
                        ".011111111111122111110","000111111111211111110",".0011111111000000000","..000000000");
                    Art(x+8,y+10,"hhdhhhd","dhhdhhh",".ddhdhd","..pdh");
                    break;
                case Doremy:
                    Art(x+1,y,".......jjjjjjjj",".....jjAAAaaaaajj","...jjAaaaaaaaaaaaj","..jAaaaaaaaaaaaaaaj",
                        ".jAaaaaaaaaaaaaaaaaj",".jaaaaaaaaajajaaaaaj","jajajajajajaaajjaajj","gweweweweweweeeggaj","gggggggggggggg...jj");
                    Art(x+2,y+10,"Dhdhhd","Ddhhd","DdhD","DhdD",".DD");
                    break;
                case Sagume:
                    Art(x+14,y+7,"....DDD","..DDhhhD",".DhhHhhdD","DhhhdDhdD",".DdhDDdD","..DDDD");
                    Art(x,y+11,".gWWg","gWWWWg",".ggWWg","...ggg");break;
                case Clownpiece:
                    Art(x-5,y,"....jjjjj..............jjjjj","..jjAaaaajj..........jjAaaaajj",".jAaaawaaaajj......jjaaaawaaaaj",
                        ".jaawaaaawaaajjjjjjaawaaaaawaaj",".jajjjawaaaaawaaaawaaaawajjjjaj",
                        "jaj...jaawaaawaaawaaawaaj....jaj","jaj...jaaaawaaawaaawaaaaj....jaj","jj....jjjjjjjjjjjjjjjjjjj....jj");
                    foreach(int u in new[]{x-6,x+24})Art(u,y+7,".88","8ll8","8ll8",".88");break;
                case Junko:
                    Art(x-1,y-2,".........KKKKKK","......KKKyyyyyyKKK",".....KyyKKKKKKKKyyK","...KyyKKKyKyyKKKKKyyK",
                        "..KyKKKKKyyKyKKKKKKKyK",".KyKKRyKKKKKKKKKKRyKKyK","KyKKyyRKKKKKKKKKyyRKKKyK",
                        "KyyyKKKKKKKKKKKKKKKKyyyK","KKKKKKKKKKKKKKKKKKKKKKKK");
                    foreach(int u in new[]{x-1,x+21})Art(u,y+7,"KK","MM","K","KK","MM","K","KK","MM","K","KK");
                    break;
                case Hecatia:
                    AtlasPlanet(x+7,y-2,2);
                    Art(x+4,y+3,".KKKKKKKKKKKK","KMKKKKKKKKKKMK","KMMMMMMMMMMMMK",".KKKKKKKKKKKK");
                    break;
            }
        }
    }
}
