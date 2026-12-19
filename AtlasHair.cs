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
                case Hatate: case Sunny: case Benben: case Seiran:
                    for(int side=0;side<2;side++)
                    {
                        int start=who==Hatate?7:who==Sunny?8:15;
                        int length=who==Hatate?20:who==Sunny?12:who==Seiran?11:19;
                        for(int j=0;j<length;j++)
                        {
                            int u=x+(side==0?-4:18)+(side*2-1)*(j<4?j/2:1)
                                +(Air?-j/2:Sway*j/14)+(j>=length-4?side*2-1:0);
                            Art(u,y+start+j,j==0?"..DDDD":j==1?".DhhhhD":j==length-1?"..D..D":
                                j==length-2?".DdDDdD":j==length-3?"DdhhddD":
                                j%7==3?"DhHHhHdD":j%7==5?"DhhhdhdD":"DdhhhhdD");
                        }
                    }
                    break;
                case Luna:
                    foreach(int i in new[]{-1,1})for(int j=0;j<3;j++)
                        Art(x+7+11*i-i*j,y+11+4*j,".DDDDDD",".DhHHhhdD","DhhhhddD","DdhdDDD",".DddhhdD","..DDDDD");break;
                case Star: case Kokoro: case Kagerou: case Clownpiece: case Junko:
                    JourneyLocks(who==Star?31:33);break;
                case Seiga: case Mamizou: case Wakasagihime: case Raiko: case Yatsuhashi: case Yoshika:
                case Miko: case Hecatia: case Sagume: case Kasen: case Sumireko:
                    JourneyLocks(who is Hecatia or Sumireko?26:22);break;
                case Futo:
                    for(int j=0;j<20;j++)
                        Art(x-3-(Air?j/2:0)+Sway*j/14,y+6+j,
                            j==0?"...DDDDD":j<3?".DHHhhhhD":j<16?"DhhHhhdhD":j<18?"DdhhhhddD":j<19?".DdhdDD":"..DD");
                    break;
            }
            if(who==Seija)
            {
                for(int j=0;j<12;j++)
                {
                    int w=8+j/2,k=(Air?-j/2:0);
                    Line(18+k-w,19+y+j,18+k+w,19+y+j,'r');
                    Line(19+k-w,19+y+j,17+k+w,19+y+j,j==10?'r':'R');
                }
                Art(4,25+y,".w...w................w...w","www.www..............www.www",".w...w................w...w");
                Art(5,28+y,"5566..................6655","56676................67665","56666................66665","5555..................5555");
            }
            if(who is Miko or Sumireko or Sekibanki)
            {
                int dark=who==Miko?'V':'K';
                for(int j=0;j<16;j++)
                {
                    int w=7+j/2;
                    for(int i=-w;i<=w;i++)
                    {
                        int r=w-Math.Abs(i);
                        char ink= r==0?(char)dark:r==1||j==15?(who==Miko?'y':'M'):
                            r==2||r==3?(who==Miko?'c':who==Sekibanki?'a':'R'):who==Sekibanki?'v':'r';
                        Dot(18+i-(Air?j/2:0),18+j+Offset-Math.Abs(i)/6,ink);
                    }
                }
            }
            if(who is Sunny or Luna or Star or Sagume or Clownpiece)
            {
                for(int side=0;side<(Side||who==Sagume?1:2);side++)
                {
                    string[] plume=who switch {
                        Sunny=>["..y",".ywy","ywwwy","ywYwwy","ywY.wwy",".yww.wwy",".ywYw.wwy","..ywwYwwy",
                            "...tyYwwyy","...yYyyyyyy","..ywwwwwwy",".ywwYwwyy","ywwwwyy","ywwyy",".yy"],
                        Luna=>["g","gwg","gwWgg",".gwWwgg",".gWwwwWgg","..gWwwwwwg","....gWWwwwgg",".....ggWWWWWg","...ggwwwwgg",
                            "..gwwwWgg",".gwwWgg","gwWgg","gWg","gg"],
                        Star=>[".b",".bub","buwub","bwuwwb","bwuwwwb","buw.uwwb",".buwwuwwb",".bbuwwwwwb","bwuubbwwbbb",
                            "bwwwwbbbb",".buwwwuwb","..bbuwwwb","....bbuwb","......bb"],
                        Sagume=>["g","gwg","gwwg","gwwwgg",".gwwwwgg","ggWWWwwwgg","gwwwwwWWwwgg","gWWwwwwwwWwwg",
                            ".gwwWWWWwwwwWg","ggWWwwwwwWWWWg","gwwwwWWWWwwwwg","gWWWwwwwwwWWgg","gggWWWWWwwwwg",
                            ".gwwwwwwWWWg","gwwwWWwwwwg","gWWgwwWggg",".ggwwWg","..gWgg","..gg"],
                        _=>[".K",".KMK",".KjMK","KjjaMK","KjaajMKK","KaaAajMMK","KaajKaajMK","KjMKaaAajMK",
                            "KK.KajjjjMKK","K..KjKKKKK","...KK"]
                    };
                    int v=(who==Sagume?10:15)+Offset-(Air||Grab?2*N+3:Settle);
                    for(int j=0;j<plume.Length;j++)for(int u=0;u<plume[j].Length;u++)
                        if(plume[j][u]!='.')Dot(side==0?u:35-u,v+j,plume[j][u]);
                }
            }
            if(who is Mamizou or Kagerou)
            {
                int spread=who==Mamizou?5:3;
                for(int j=0;j<17;j++)
                {
                    int u=13-j*3/5+Sway*j/16,v=37-((j*j)/16)-(Air?4:0);
                    int w=Math.Min(spread,Math.Min(j+1,17-j));
                    for(int i=-w;i<=w;i++)
                        Dot(u+i,v,Math.Abs(i)==w?'D':who==Mamizou?(j/4%2==0?'d':'h'):
                            j>=13?'W':i<1?'d':'h');
                    if(j>8)Line(u-w+1,v-1,u+w-1,v-1,who==Mamizou?(j/4%2==0?'d':'h'):j>=13?'W':'h');
                }
            }
            if(who==Seiga)
            {
                for(int i=0;i<2;i++)
                {
                    int u=i==0?1:25;
                    Art(u,19+Offset+Sway,"...ggg",".ggwwwgg","gwwWWwwwgg","gWWggWWwwwg","gWg..ggWWwg",
                        "gwg....ggWg","gWg.....gg","gWWg","gwwWgg",".gwwwWgg","..ggwwwwgg","....ggWwwwgg","......gggWWg");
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
                        int u=18+side*(14-j),v=(side==1?7:10)+8*j+Offset+(Still?0:Sway);
                        for(int k=0;k<10;k++) {
                            int q=u+side*((k<5?k/2:4-k/2)-(k>6?(k-6)*2:0));
                            Art(q-2,v+k,k==0?"..z":k<3?".zQz":k<8?"zQwQz":".zQQz");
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
                    Art(x+1,y+1,".....gg.gg.gg","..gggwwgwwgwwggg",".gwwgWwwwwwwWgwwg","gWwwwggggggggwwwWg","gwwgg........ggwwg");
                    foreach(int u in new[]{x-4,x+17})Art(u,y+4,"rrr...rr","rTRr.rTRr","rRRRTRRRr",".rRRRRRr","..rRrRr",".rRr..rRr");
                    break;
                case Luna:
                    Art(x-1,y,".........ggggggg",".....ggggwwwwwwwggg","...ggwwwwwwwwwwwwwwgg","..gwwwwwwwwwWwwwwwwwwg",
                        ".gWwWWwwwwwwwwwWWwwwwWg","gWwwggggggggggggggwwWWg","gwwWgwwwggwwggwwggWwwwg",".gggg.gg..gg..gg..gggg");
                    foreach(int u in new[]{x-3,x+17}) Art(u,y+4,"KKK...KK","KMgK.KMK","KMMKMKMK",".KMMKMK","..K..KK",".MK..KM");
                    break;
                case Star:
                    Art(x-1,y,"ggggggg..........ggggggg","gWCCCCcgg......ggcCCCCWg","gwCccccccggggggccccccCwg",
                        "gWccvccccvvccvvccccvccWg","gwcccvcvDDDDDDDDvcvcccwg","gWccccDD........DDccccWg",".ggVDD............DDVgg");
                    break;
                case Kyouko:
                    Art(x-6,y+5,".....00000","...00122210","..01221110",".01221110","01221110","0111110","011110","01110",".000");
                    Art(x+17,y+5,".00000","01222200",".01111210","..01112210","...01112210","....0111110",".....011110","......01110",".......000");
                    break;
                case Yoshika:
                    Art(x-1,y,".......55555555","....55577777776555","..55766666676666655",".57666666y666666665",
                        "5766666yyyyy66666665","56666666yyy666666665","55555555y5y555555555",".566666666666666666655","..55555555555555555555");
                    if(pose!=Pose.Treasure||frame==0)Art(x+10,y+8,"YYY","YrY","rrr","YrY","rrr","YrY","YrY","YYY");
                    break;
                case Seiga:
                    foreach(int u in new[]{x+1,x+11}) Art(u,y,"..DDDDD",".DhHHhhD","DhdDDDhdD","Dhd...Dhd","Dhd...Dhd",".Dhd.DhdD","..DhhhdD");
                    Line(x-3,y+6,x+23,y+2,'M');Line(x-3,y+5,x+23,y+1,'w');
                    Art(x-4,y+4,".bb","buwb","bubb",".bb");
                    break;
                case Tojiko:
                    Art(x+4,y-2,"..KKKKKKKK",".KMgMMMMMMK","KMgMMMMMMMK","KMgMMKgMMMK","KMMMMKMMMMK",
                        "KMMMMKKMMMK","KKKKKKKKKKK","KMMMMMMMMMK","KKKKKKKKKKK");
                    Art(x+7,y,"bwwwb","bw5wb","b555b","bwwwb","bw5wb","bwwwb","bbbbb");
                    break;
                case Futo:
                    Art(x+4,y-2,"....VVVVVV","...VCCCCcvV","..VCcccvvvV","..VcccvvvvV",".VccccvvvvV",
                        ".VccccvvwwwV",".VccwwwwvvvV","VwwwvvvVVVVV","VVVVVVV");
                    Art(x+1,y+4,"gwg...gwg","gwwgggwwg",".gwwwwWg","..gg.ggg");
                    break;
                case Miko:
                    Art(x+2,y,"D...............D","DhD...........DhD","DhhdD.......DdhhD","DhHhhdDDDDDdhhHhD",".DhhHhhhhhhhhHhhD",
                        ".DhhhhhhHHhhhhhhD","..DhhHhhhHHhhHhhD");
                    foreach(int u in new[]{x-1,x+18})Art(u,y+10,"..VV",".VCcvV","VCccvV","VCCcvV","VcccvV",".VvvV","..VV");
                    break;
                case Mamizou:
                    foreach(int u in new[]{x-1,x+15})Art(u,y+1,"..DDD",".DhdhD","DhDpphD","DhdpshdD","DhhddhdD",".DhhhhD");
                    Art(x+5,y,"....88888","..88llll88",".8lll88lll8","8ll88lll888","88888888","..y..y");
                    AtlasGlasses(x,y,'0');
                    break;
                case Kokoro:
                    if(!WideAct)AtlasMask(x-5,y+3,Grab?frame:Settle);
                    break;
                case Wakasagihime:
                    Art(x-4,y+11,"g","gwgg","gwWwg","gbwwWg",".gubWg","..gbwg","...ggg");
                    Art(x+19,y+11,".....g","...ggWg","..gwwwg",".gWwbbg","gWbbwg","gbwwg",".ggg");
                    Art(x+1,y+17,"DhhhdD","DdhhddD",".DhDdD","..DdD","...D");
                    break;
                case Sekibanki:
                    if(!WideAct)Art(x+14,y+3,"rr....rr","r77rr77r","r766776r",".r6666r","..r66r","..6..6");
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
                    Art(x+1,y+1,"M","Mg","MWg","MgWg","..MgM");
                    Art(x+15,y+1,"....M","...gM","..gWM",".gWgM","MgM");
                    Art(x+8,y+3,"..rRr","..rRr",".rRRr","rRRr","rRr",".RRr","..Rr","..rR","...R","...r");
                    foreach(int u in new[]{x+2,x+17})Art(u,y+8,"W","ww","Ww","Www",".Ww",".Ww","..w");
                    break;
                case Shinmyoumaru:
                    Art(x,y,"......KKKKKKKK",".....KMMMMMMMMK","...KKKKKKKKKKKKKK","..KMMMyMMMMMMyMMMK",".KMyMyYyMyMMyYyMyMK","KMMMyMyMyMMMMMyMMMMK",
                        "KKKKKKKKKKKKKKKKKKKKK","rRRRRRRRRRRRRRRRRRRRr","rrrrrrrrrrrrrrrrrrrrr");
                    break;
                case Raiko:
                    Art(x-1,y+7,"...DdD","..DhhdD",".DhHhhdD",".DhhhhD","DdhhddD","DdhDdD",".DDdD");
                    Art(x+17,y+16,"DhhD","DdhD","..Dg","..gy","..yy","...y");
                    break;
                case Sumireko:
                    Art(x-2,y,".......KKKKKKKKKK",".....KKggMMMMMMMMKK","....KMgMMMMMMMMMMMK","....KMMMMMMMMMMMMMK",
                        "....KMMKKKKKKKKKKMK","..KKKKMMMMMMMMMMMMKKKKK","KKMMMMMMMMMMMMMMMMMMMMMKK",".KKKKKKKKKKKKKKKKKKKKKK");
                    Art(x+12,y+1,"gg....gg","gWggggWg","gwWwwWwg","gwWggWwg",".gg..gg");
                    AtlasGlasses(x,y,'r');break;
                case Kasen:
                    foreach(int u in new[]{x-3,x+16})Art(u,y,"...gggg","..gwwwwg",".gwwwwwwg","gwwWwwwWwg",
                        "gwwWwwwwWg","gWWWwwwWWg",".gWWWWWWg","..gggggg",".rTRr.rr",".rRRrrRRr");
                    break;
                case Seiran: BunnyEars(x,y,Grab?N:0);Art(x+1,y+4,"yyy","yYy","tyt");break;
                case Ringo:
                    Art(x-1,y,".......000000000","...000022221111100","..02221111111111110",".0211y1111y1111y1110",
                        ".011yYy11yYy11yYy110",".0111y1111y1111y1110","..00000000000000000");
                    foreach(int u in new[]{x-3,x+19})Art(u,y+3,"..gg",".gWwg","gwwwg","gwwwg","gwwWg","gwwwg","gwwWg","gwwWg",".gWg","..g");break;
                case Doremy:
                    Art(x-3,y,".....jjjjjjjjjjj","...jjAAAAAaaaaaajj","..jAaaaaaaaaaaaaaaj",".jAaaajjjaaaaaaaaaaj",
                        "jAaaaj..jaaaaaaaaaaaj","jaaaj...jjjjjjjjjjjjj","jaaj..ggwwwwwwwwwwwwgg","jjj.gwwwwWWwwwwwwWWwwg",
                        "..ggWWWWggggggggggggWg");
                    Art(x-5,y+6+Settle,"..gg",".gwwg","gwwwwg","gwwWwg",".gWWg","..gg");break;
                case Sagume:
                    Art(x+14,y+7,"....DDD","..DDhhhD",".DhhHhhdD","DhhhdDhdD",".DdhDDdD","..DDDD");
                    Art(x,y+11,".gWWg","gWWWWg",".ggWWg","...ggg");break;
                case Clownpiece:
                    Art(x-5,y,"....jjjjj..............jjjjj","..jjAaaaajj..........jjAaaaajj",".jAaaawaaaajj......jjaaaawaaaaj",
                        ".jaawaaaawaaajjjjjjaawaaaaawaaj",".jajjjawaaaaawaaaawaaaawajjjjaj",
                        "jaj...jaawaaawaaawaaawaaj....jaj","jaj...jaaaawaaawaaawaaaaj....jaj","jj....jjjjjjjjjjjjjjjjjjj....jj");
                    foreach(int u in new[]{x-6,x+24})Art(u,y+7,".88","8ll8","8ll8",".88");break;
                case Junko:
                    Art(x-2,y-2,"KKKK......KKKKK......KKKK","KMgMKKKKKKMMMMMKKKKKKMgMK","KMMMMMMMMyMMMMyMMMMMMMMMK",
                        "KMMMrMMMyMMMMMMyMMMMrMMMK","KMMrRrMMyyMMMMyyMMMrRrMMK","KMMMrMMMMyyyyyyMMMMMrMMMK",
                        "KKKKKKKKKKKKKKKKKKKKKKKKK","K....rrrrrrrrrrrrrrr....K","K.......................K");
                    foreach(int u in new[]{x-2,x+22})Art(u,y+7,"y","K","K","K","y","KK","KK","KK");break;
                case Hecatia:
                    AtlasPlanet(x+7,y-2,2);
                    Art(x+5,y+4,"KyyKKKKKKyyK","KMMMMMMMMMMK",".KKKKKKKKKK");
                    break;
            }
        }
    }
}
