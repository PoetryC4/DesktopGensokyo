static partial class CastArt
{
    sealed partial class Cel
    {
        void ScarletHair(int x,int y)
        {
            // The locks start inside the crown, then taper towards the neck.
            // Leave the seven-cell strip around both eyes clear when turning.
            int breeze = Air ? -2 : Step ? N : 0;
            if (who is Rumia or Remilia or Flandre or Cirno or Sakuya)
            {
                for (int side=0;side<2;side++)
                {
                    int a=x+(side==0 ? -1 : 19);
                    if(who==Cirno)
                    {
                        Art(a,y+9,side==0?"DhhH":"HhdD","Dhhh",".Dhd",".Dhd",".Ddd","..DD");
                        Art(a+breeze,y+14,".dhD","DhdD","ddD","D");
                    }
                    else if(who==Remilia)
                    {
                        Art(a,y+8,".Dhh","DhhH","Dhhh","Ddhh",".Dhd",".dhh","Ddhh","DhdD","DhhD",".Dhh","..DD");
                        Art(a+breeze-1,y+14,".Ddhh","DdhhdD","DhdDhD","DdhhDD",".DddD","..DD");
                    }
                    else if(who==Rumia)
                    {
                        Art(a,y+10,".Dhh","Dhhh","DhhH","Dhhh","Dhdh",".Dhd",".Ddd","..DD");
                        Art(a+breeze,y+15,".Dhd","DhdD","DddD",".DD");
                    }
                    else if(who==Sakuya)
                        Art(a,y+10,".Dhh","DhhH","Dhhh","Dhdh","DhhD",".Dhd","..Dd");
                    else if(side==1)
                        Art(a,y+11,".hhD","DhhH","Dhhh","Dhdh",".Dhh",".Dhdh","..DdD","...D");
                }
            }
            if(who==Remilia)
                Art(x+5,y+6,"dhhhhdhhhhh","hhdhdhhhhdh","hddhdhhdhdh","ddhdhddhdhd","..dhdhd","...ddD","....d");
            if(who==Rumia)
                Art(x+4,y+4,"hHHhhhhhHhhhHH","Hhhhdhhhhhhhhh","hhhdhhhhdhhhd","hhdhhdhdhhhd","ddhhdhdhhd","..ddhdhdd","...dhhd","...ddd");
            if(who==Sakuya)
                Art(x+5,y+6,"hhhdhhHhhdhhh","hhdhhhhhhdhhd","hdhhhhdhdhdhd","ddhhdhdhdhd","...ddhd","....ddd");
            if(who==Flandre)
                Art(x+6,y+6,"hhHhhhhhdhh","hhdhhhdhhh","hhhhdhhhdd","hhdhhddd","..dhhd","...dd");
            if(who==Patchouli || who==Koakuma)
            {
                for(int side=0;side<2;side++)
                {
                    if(side==1 && Side) continue;
                    int a=x+(side==0 ? -1 : 18);
                    Art(a,y+8,".Dhhh","Dhhhh","DhHhh","DhHhd","Dhhhd","Dhhhd","Ddhhd","Ddhhd","Ddhhd","Ddhhd","Dddhd",".DddD","..DD");
                }
            }
        }

        void ScarletDress(int x,int y,int u,int v)
        {
            switch(who)
            {
                case Rumia:
                    Art(u+2,v+2,"wWvrrvWw",".wVTRVw","..VrRV","...rR","...rr");
                    Art(x+3,y+9,"WWgwWgwWgwWgwW",".VVvvvvvvvvVV");
                    break;
                case Dai:
                    Art(u+2,v+2,"wWjaajWw",".waaAaw","..jaaj","...jj");
                    break;
                case Meiling:
                    // Cheongsam overlap, paired frog clasps, split hem.
                    Art(u+2,v+3,"ccKwwKcc","cccWgccc","ccyWyycc","cccWgccc","ccyWyycc","cccWgccc");
                    Art(x+3,y+10,"..VvccCccvccWgV",".VvccCccvvccWgV","VvcccCccvccvWgV","VvvvvvvvvvvWgV","gWWWWWWWWWWg");
                    break;
                case Patchouli:
                    Art(x+3,y+10,"VccvcccvcccvV","VccvcccvcccvV","VvvvcccvvvvcV","gWgWgWgWgWgWg");
                    Art(u+2,v+2,"bub..jAj","bbb..jjj",".b....j");
                    break;
                case Remilia:
                    Art(x+1,y+7,"WccWccCcccCccWccW","wRwwRwwRwwRwwRwwR","WwwWwwWwwWwwWwwWw",
                        ".gvwgvwgvwgvwgvw",".gWWgWWgWWgWWgWg","..g..g..g..g..g");
                    Art(u+2,v+2,"jAa..aAj","jaaaaAaj",".jjAAjj","..jaaj","..j..j");
                    break;
                case Flandre:
                    Art(u+1,v+2,"cCwwYYwwCc","ccWwyywWcc","vccYyyYccv","vcccjjcccv","vvccccccvv");
                    Art(x+2,y+9,"vccvccCccCccvccv","gwwgwwgwwgwwgwwg",".gWgWWgWWgWWgWg");
                    break;
            }
        }
    }
}
