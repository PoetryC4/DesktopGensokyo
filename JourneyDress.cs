// Keep the same trims on the moving skirt and the folds spread on the floor.
static partial class CastArt
{
    sealed partial class Cel
    {
        static string Sash => "RRttyyll88bb77zzQQ";
        void JourneyDress(int x,int y,int u,int v)
        {
            void Shirt(params string[] rows)=>Art(u+1,v+2,rows);
            void Hem(params string[] rows)=>Art(x+1,y+7,rows);
            switch(who)
            {
                case Iku:
                    Shirt("gwwRrrRwwg","KgwRRRRwgK","KMwwRRwwMK","KMMgYYgMMK","KMMMwWMMMK","KyyyyyyyyK");
                    Hem("...W....W....W....","gWwwWgWwwWgWwwWgWw","VVVVVVVVVVVVVVVVVV","wwgWwwgWwwgWwwgWww");
                    break;
                case Tenshi:
                    Shirt("WrrrwwrrrW","wrTRrrRTrw","wrRRRRRRrw","WwrrRRrrwW","gwwrwwrwwg","VVVVVVVVVV");
                    Art(x+4,y+3,".gWwwwwwwWg","gWwwwwwwwwWg","gWwwwwwwwwWg","gWWwwwwwwWWg",".ggWWwwWWgg");
                    Art(x+1,y+8,Sash);
                    break;
                case Yamame:
                    Shirt("VKKKyKKKKV","VvKKyKKKvV","VvcAyAacvV","VcccAccccV","VaaaaaaaaV","VVVVVVVVVV");
                    Art(x+3,y+3,"..a......a","..A...a..A...a","a....aA....a.A","A..a.......A");
                    Hem("VVaaaVVVaaaVVVaaaV","VVVaaVVVVaaVVVVaaV","VVVVVVVVVVVVVVVVVV","..aaaaaaaaaaaaaa");
                    break;
                case Parsee:
                    Shirt("jaAAaaaaaj","jaaaaaaAAj","jCjaaaajjD","DCCjjajcCD","DDCcccCCDd","DddddddddD");
                    Art(x+3,y+2,"..jAAj","...jaaj","....jaaj",".....jjj");
                    Hem("ccvccvccvccvccvccv","vvVvvVvvVvvVvvVvvV","CCvCCvCCvCCvCCvCCv","..VVVVVVVVVVVVVV");
                    break;
                case Yuugi:
                    Shirt("WraWwwWraW","gwrawwarwg","WwwraarwwW","wwwwrrwwwW","WwwwwwwwwW","gwWWwwwwWg","gWWgWWgWWg");
                    Hem("w..w..w..w..w..w..","wWwWwWwWwWwWwWwWwW","vvvvvvvvvvvvvvvvvv","..CCCCCCCCCCCCCC");
                    break;
                case Satori: case Koishi:
                    Shirt("gwWwggwWwg","jAAaWWaAAj","jaAAaaAAaj","jaAAaaAAaj","jAaAAAAaAj","jaaaaaaaaj");
                    if(who==Koishi)Art(u+3,v+3,"KK..KK","KMKKMK","KKyyKK",".K..K");
                    else Art(u+3,v+3,"yy..yy","yYyyYy",".yyyy","..yy");
                    Hem(".w...w...w...w....","wwWwwwWwwwWwwwWwww","wwgWwwgWwwgWwwgWww");
                    break;
                case Orin:
                    Shirt("gWwWggWwWg","VgwwwwwwgV","VvgWwwWgvV","VvvaAAvvvV","VVccccccVV","VVaaaaaaVV");
                    Art(x+7,y+4,"..AA","..aa",".aAAa","..aa","a.aa.a",".aaaa");
                    Hem("..a..a......a..a..",".aAaAaa....aaAaAa.","..aa.a......a.aa..","..wwWwwWwwWwwWww");
                    break;
                case Utsuho:
                    Shirt("WwwggggwwW","gwwKKKKwwg","gwwKrrKwwg","gwwKrrKwwg","gwwKKKKwwg","vwwwwwwwwv","VVVVVVVVVV");
                    Hem("WwWgWwWgWwWgWwWgWw","VvvvvvvvvvvvvvvvvV","wwgWwwgWwwgWwwgWww");
                    break;
                case Nazrin:
                    Shirt("gWwwggwwWg","jaaWwwWaaj","jaaa88aaaj","jaaa88aaaj","jaaaaaaaaj","jjjjjjjjjj","KVVVVyVVVK");
                    Art(u+3,v+3,".gggg","g8ll8g",".8ll8","..88");
                    Hem("vCCcvvvCCcvvvCCcvv","vvvvvvvvvvvvvvvvvv","VVVVVVVVVVVVVVVVVV");
                    break;
                case Kogasa:
                    Shirt("vVVVwwVVVv","wcvVwwVvcw","WwvcVVcvwW","WwwvccvwwW","gwwwvvwwwg","gwwwwwwwwg","VvvvvvvvvV");
                    Art(x+12,y+4,"..uw",".uwwu","..uu","u..w.u",".uuuu");
                    Hem("....w...w...w....w","..ww.wwww.wwww.ww.","wwWwwwWwwwWwwwWwww");
                    break;
                case Ichirin:
                    Shirt("wwWvvvvWww","wWWvccvWWw","WWgcCCcgWW","gWwccccwWg","gWwvvccwWg","gWwwvvvvWg","VyyyyyyyyV");
                    Art(x+4,y+3,"..WW","..Www","...Www","....Www",".....Www","......Www",".......Www");
                    Art(x+1,y+9,"aaaaaaaaaaaaaaaaaa");
                    break;
                case Murasa:
                    Shirt("V66VwwV66V","VVCVwwVCVV","wVVCVVCVVw","wwVVaaVVww","WwwaAAawwW","gwwaAAawwg","VVVVVVVVVV");
                    Art(u+4,v+6,".aa.","aAAa","aAaa","aa.a","a");
                    Hem("VVVVVVVVVVVVVVVVVV","wwwwwwwwwwwwwwwwww","VVVVVVVVVVVVVVVVVV","..wwwwwwwwwwwwww");
                    break;
                case Shou:
                    Shirt("waajyyjaaw","jaajAAjaaj","jaaayyaaaj","jAaaaaaaAj","jAAYaaYAAj","8888yy8888","VV88yy88VV");
                    Art(x+5,y+3,"..8AA88yy8","..8yy8.yyy",".8yy8...y",".8yy8","8yy8");
                    Hem("KKKcKyKcKyKcKKcKKK","KccKKccKKccKKccKKc","ccKKcccKccccKcccKc","..VVVVVVVVVVVVVV");
                    break;
                case Byakuren:
                    Shirt("wWWKyyKWWw","VwVwVVwVwV","VVVVwwVVVV","VVVwVVwVVV","VVVVwwVVVV","VVVwVVwVVV","VVVVwwVVVV");
                    Art(x+6,y+2,"...ww","..w..w","..w..w",".w....w","w......w");
                    Hem("aa..a..aa..a..a..a","VaaaaaaVVaaaaaaVVV","wwWWwwWWwwWWwwWWww");
                    break;
                case Nue:
                    Shirt("wwwwggwwww","VgwwwWwwgV","VvgWwwWgvV","VvvvggvvvV","VvvvvvvccV","VVVVVVVVVV");
                    Art(u+3,v+3,"..gg",".gKKg","gKKKKg",".gRRg","..gg");
                    Hem("..................","wwwwwwwwwwwwwwwwww","VVVVVVVVVVVVVVVVVV");
                    break;
            }
        }

        char JourneyHem(char c,int i,int v,int h)
        {
            int n=Math.Abs(i);
            if(v!=h-2)return c;
            return who switch {
                Tenshi=>Sash[Math.Clamp(9+i*2/3,0,17)],
                Iku or Yuugi or Satori or Koishi or Kogasa=>n%4==1?'W':'w',
                Yamame=>n%4<2?'a':'V',
                Parsee=>n%3==1?'V':'v',
                Orin=>n%5<2?'a':'v',
                Utsuho or Murasa or Nue=>'V',
                Ichirin=>'y',
                Shou=>n%4<2?'K':'c',
                Byakuren=>n%5<4?'a':'V',
                _=>c
            };
        }

        void JourneyLap(int top)
        {
            switch(who)
            {
                case Tenshi:Art(11,top,"..gWwwwwwwWg",".gWwwwwwwwwWg","gWWwwwwwwwwWWg",".ggWWwwwwWWgg");break;
                case Yamame:Art(9,top+2,"..a...a....a..a","..A.a.A..a.A..A","....A....A");break;
                case Parsee:Art(14,top,"jaaj","..jaaj","...jaaj");break;
                case Orin:Art(14,top,"...a","..aAa","a..a..a",".aaaaa");break;
                case Ichirin:Art(13,top,"Www",".Www","..Www","...Www","....Www");break;
                case Shou:Art(11,top,"..888yyy8888",".8AA8888AA8",".8yy8..8yy8","8yy8....8yy8");break;
                case Byakuren:Art(14,top,".w..w","..ww",".w..w","w....w");break;
            }
        }

        void JourneyShoe(int tx,int ty)
        {
            switch(who)
            {
                case Iku:case Satori:case Nue:
                    Art(tx-1,ty+1,"rRRr","rRTRr","rrrrr");break;
                case Tenshi:case Nazrin:case Koishi:case Byakuren:
                    Art(tx-1,ty-3,"KKK","KMK","KMM","KMM","KMMK","KMMMK","KKKKK");break;
                case Yuugi:
                    Art(tx-2,ty-2,"KgggK","KMMMK",".pso",".aaoo","jaaaaj","jjjjjj");break;
                case Orin:
                    Art(tx-1,ty,"aaa","VVVV","VccaV","VVVVV");break;
                case Utsuho:
                    if(leftFoot.X==tx && leftFoot.Y==ty)
                        Art(tx-2,ty-3,".gWWg","gWwwg","gWwwg","gWwwg","MMMggM","MgWWWg","MMMMMM");
                    else Art(tx-2,ty-2,".KggK","KMgMK",".KMK.","..MgMK","KMMMgM",".KKKKK");
                    break;
                case Murasa:case Kogasa:
                    Art(tx-1,ty+1,"VccV","VcCCV","VVVVV");break;
            }
        }

        void JourneyCuff(int x,int y,int tx,int ty,bool horizontal)
        {
            switch(who)
            {
                case Iku:case Yuugi:
                    Art(x-2,y+1,"rRRRr");break;
                case Parsee:
                    Art(x-2,y-1,".DDD","DdhdD","DDddD",".DDd");break;
                case Yamame:case Nazrin:
                    Art(x-2,y-1,".jjj","jaAaj","jaAaj",".jaa","..jj");break;
                case Satori:case Koishi:
                    Art(x-2,y-1,".jjj","jAAAa","jAAaa",".jaaa");break;
                case Orin:Art(tx-2,ty-2,"vaAav");break;
                case Ichirin:Art(tx-2,ty-2,"VyyyV");break;
                case Murasa:Art(x-2,y+1,"V666V");break;
                case Kogasa:Art(x-2,y+1,"VvcvV");break;
                case Byakuren:Art(tx-2,ty-2,"VayaV");break;
            }
            if(who==Yuugi)
            {
                int u=horizontal?tx+(tx<x?1:-1):tx;
                int v=horizontal?ty:ty+(ty<y?2:-2);
                Art(u-2,v-1,"KgggK","KMgMK","KMMMK","..K.K","..KKK");
            }
        }
    }
}
