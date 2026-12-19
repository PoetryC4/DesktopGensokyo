static partial class CastArt
{
    sealed partial class Cel
    {
        // The same cloth patterns follow the pleats as the character settles onto a sill.
        char AtlasHem(char c,int i,int v,int h)
        {
            int r=Math.Abs(i);
            return who switch
            {
                Hatate => ((i+18)/3+v/3)%2==0 ? c=='v'?'V':'v' : c=='v'?'c':'C',
                Sunny when r<3+v/3 && v<h-1 => c=='v'?'W':'w',
                Luna when v==h-2 => 'a',
                Star when v==h-2 && r%4==2 => 'a',
                Kyouko when v==h-2 => 'K',
                Yoshika when v>=h-3 => (r+v)%2==0?'P':'v',
                Seiga when v==h-1 => 'A',
                Tojiko when r%5==1 => 'v',
                Futo when r%3==1 => 'v',
                Miko when r>=2+v/4 => c=='v'?'j':'a',
                Mamizou when r<4+v/3 => c=='v'?'a':'A',
                Kagerou when r<2+v/2 => c=='v'?'W':'w',
                Benben when v>=h-2 => v==h-1?'a':'j',
                Yatsuhashi when v==h-2+r%2 => 'a',
                Shinmyoumaru when v==h-2 => 'a',
                Raiko when v==h-2 => 'K',
                Sumireko when r%3==1 || v==h-2 => c=='v'?'W':'w',
                Kasen when r<=2 => r==2?'y':'a',
                Seiran when v>=h-2 => v==h-1?'r':'R',
                Ringo when r==0 => 'v',
                Doremy when v/3%2==1 => c=='v'?'W':'w',
                Sagume when r>4+v/3 => c=='v'?'j':'a',
                Clownpiece when i<0 => (i+20)/2%2==0?'R':'w',
                Clownpiece when i%4==v%4 => 'w',
                Junko when r<=2 => r==2?'y':'a',
                Hecatia => v%3==0 || r%4==0?'V':i< -3?'8':i>3?'z':'R',
                _=>c
            };
        }

        void AtlasLap(int top) => AtlasPattern(17,top);
        void AtlasPattern(int x,int y)
        {
            switch(who)
            {
                case Luna: Art(x-6,y+2,".a...aa....a","a...aAAa...aa","aa..aAAa....a",".a...aa....a");break;
                case Star:
                    Art(x-7,y+2,".a.....A.....a","aYa...aYa...aYa",".a.....a.....a");break;
                case Seiga: case Shinmyoumaru:
                    Art(x-6,y+1,".w......a","wAw....aAa",".w......a...w","....a......wAw","...aAa......w");break;
                case Tojiko:
                    foreach(int j in new[]{-6,-2,3})Art(x+j,y+1,"gWw","gaw","gww","gaa","gww","ggg");break;
                case Miko: Art(x+4,y+1,".KK","KyK","KyK","KyK","KyK","KK");break;
                case Mamizou: Art(x-4,y+4,".ja..aaj","..jyayj","...jyj");break;
                case Kokoro:
                    Art(x-7,y+1,"K..K.......K..K",".KK.........KK",".....KK.KK","K..K..K.K..K..K",".KK..K...K..KK","......KKK");break;
                case Kagerou:
                    Art(x-3,y,"...K","..KKK",".K.K.K","K..K..K","..KKK",".K.K.K","K..K..K");break;
                case Seija:
                    foreach(int j in new[]{-7,-1,5})Art(x+j,y,".M","MMM",".M",".K","KKK",".K");
                    foreach(int j in new[]{-4,2})Art(x+j,y+1,".R","RRR",".R",".R");break;
                case Kasen: Art(x-1,y,".y","y.y",".y","y.y",".y","y.y");break;
                case Seiran:
                    Art(x-7,y+1,".y....yyy....y","yyy..yy.....yyy",".y...yY......y",".....yy","......yyy");break;
                case Doremy: Art(x-6,y+1,".cc..cc..cc",".cc..cc..cc","...ww..ww..ww","...ww..ww..ww");break;
                case Junko: Art(x-1,y,".y","yyy","yby","yyy",".y","y.y");break;
            }
        }

        void AtlasDress(int x,int y,int u,int v)
        {
            if(who is not (Wakasagihime or Ringo))
            {
                for(int j=0; j<11 && y+j<44; j++)
                {
                    int border=j switch {0=>6,1=>5,2 or 3=>4,4=>3,5 or 6 or 10=>2,_=>1};
                    for(int i=border;i<20-border;i++)
                    {
                        char ink=pixels[x+i,y+j];
                        if(ink!='V')Dot(x+i,y+j,AtlasHem(ink,i-10,j,11));
                    }
                }
                AtlasPattern(x+10,y+3);
            }
            switch(who)
            {
                case Hatate: case Futo: case Yatsuhashi: case Sumireko:
                    Art(u+1,v+2,"gwwwggwwwg","gwwwKKwwwg","gwwwKMwwwg","gwwwKKwwwg","gwwwKKwwwg","gWwwKKwwWg","gWwwwKwwWg");
                    if(who==Futo)Art(u,v+4,".KK......KK","KKMK....KMKK",".KK......KK");
                    if(who==Sumireko)Art(u+2,v+2,"rr....rr","rRRrrRRr","rRRRRRRr",".rrRRrr");
                    if(who==Yatsuhashi)Art(u+2,v+2,"jj....jj","jaajjaaj","jAaaaaAj",".jjjjjj");
                    break;
                case Sunny:
                    Art(u+1,v+2,"gwrryyrrwg","grRRyyRRrg","grRTRRTRrg","gwrrRRrrwg","gwwr..rwwg","gwwwwwwwwg","gWwwwwwwWg");break;
                case Luna: case Star:
                    Art(u+2,v+2,"gg....gg","gwwggwwg","gwwwwwwg",".ggwwgg","...ww");
                    if(who==Luna)Art(u+2,v+2,"aa....aa","aAaaaaAa","aaAaaAaa",".aaAAaa","...aa");break;
                case Kyouko:
                    Art(u+2,v+2,"KwwggwwK",".KwwwwK","..KwwK","...KK","..K.aaa",".K...a","K...aaa");break;
                case Yoshika:
                    Art(u+1,v+2,"jaaaAaaaaj","jaaaaaaaaj","jAaubuaAaj","jAaaaaaAaj","jAaubuaAaj","jAaaaaaAaj","jAaubuaAaj","jaaaaaaaaj","jjjjjjjjjj");break;
                case Seiga:
                    Art(u-1,v+2,"gwwwwwggwwwwwg",".gwwwwWWwwwwg","..ggwwwwwwgg","....ggaagg",".....aAa","......a");break;
                case Tojiko:
                    Art(u+2,v+2,"gw....wg","vww..wwv",".aWwwWa","...WW",".aW..Wa");
                    GhostFeet(Math.Min(y+9,37));break;
                case Miko:
                    Art(u+1,v+2,"jAaaKKaaAj","jAaaKMaaAj","jAaaKKaaAj","jAaaKKaaAj","jAaaaKaaAj","KyKKKKKKyK","KKKKyyKKKK");break;
                case Mamizou:
                    Art(u-2,v+2,"gwwwwggggggwwwwg",".gwwWwwwwwwWwwg","..ggWwwwwwwWgg","....gggggggg");break;
                case Kokoro:
                    Art(u,v+2,"jaAaaaAAaaAj","jaAaaRaAaaAj","jaAaayaAaaAj","jaAAAlAAAAAj","jaAaaPaAaaAj","jaAaaaaAaaAj","jjjjjjjjjjjj");break;
                case Wakasagihime:
                    FishTail(u,v);
                    Art(u+2,v+2,"ww....ww","Cww..wwC",".CwwwwC","ww.CC.ww",".ww..ww","VaaaaaaV","jyAyAAyj");break;
                case Sekibanki:
                    Art(u-1,v+2,"VvcCcccccccCvV","VvvvvcccvvvvvV",".VccccvvvvvvV",".VvccccccccvV","..VvaAAAavvV","..VvvaAavvvV");
                    Art(u+1,v+8,"KKKaAAaKKK","KKKKaaKKKK");break;
                case Kagerou: case Benben:
                    Art(u+1,v+2,"KMMKKKKMMK",".KKwyRwKK","...gwwg","...KwwK","..K.ww.K");break;
                case Seija:
                    Art(u+1,v+2,"KMMMwwMMMK",".KKMaaMKK","...KaaK","...wKKw","...KwwK","KKKKKKKKKK");break;
                case Shinmyoumaru:
                    Art(u+2,v+2,"Www..wwW",".WwwwwW","..WwwW","...WW");
                    Art(u,v+6,"KKKKKKKKKKKK","KyKyyKyyKyyK","KKyyKyyKyyKK","KKKKKKKKKKKK");break;
                case Raiko:
                    Art(u+1,v+2,"gwwKaaKwwg","gwgKaaKgwg","gwwKaaKwwg","gwwKAAKwwg","gwwwKKwwwg","KKKKggKKKK","MMMMggMMMM");break;
                case Kasen:
                    Art(u+1,v+2,"wwjaaaajww","WwjayayjwW",".wjayaajw",".wjayayjw",".wjayaajw","KKKyyyyKKK");break;
                case Seiran: Art(u+1,v+2,".ggwwwwgg",".wggwwggw","...gggg","....yy","....yy");break;
                case Ringo:
                    Art(u-2,v+2,".jaaaaaaaaaaaj",".jaAAaaaaaaAaj",".jAaaAaaaaaaaj",".jAaaaaaaaaaaj",".jaaaaaaaaaaaj",".jaaaaaaaaaaaj",".jaAAAAAAAAaaj","..jjjjjjjjjj");
                    Art(u-3,v+10,"..VwwWwwwWwwwwvV",".VvccCccccccCccvV","VvccCccccvcccCccvV","VccCcccccvcccCccvV","VvcccccCvVvccCccvV",".VvvcccvV.VvcccvV","..VvvvvV...VvvvvV","...VVV......VVV");break;
                case Doremy:
                    Art(u+1,v+2,"VcccRRcccV","VwwcRRcwwV","VwwccccwwV","gwwwwwwwwg","gwccwwccwg","gwccwwccwg","VccccccccV");break;
                case Sagume:
                    Art(u,v+2,"jaaaa88aaaaj","jaAa8ll8aAaj","jaAaa88aaAaj","jaAaaKaaaAaj","jaAaKKKaaAaj","jaAaaKaaaAaj","jaAaaKaaaAaj");break;
                case Clownpiece:
                    Art(u+1,v+2,"RRwwRccwcV","RRwwRccccV","RRwwRcwccV","RRwwRccccV","RRwwRcccwV","RRwwRccccV","RRwwRcwccV");break;
                case Junko:
                    Art(u+1,v+2,"VccyaayccV","VvcyyyycV","VccyaayccV","VccybyyccV","VccyaayccV","yyyyyyyyyy");
                    Art(x,y+9,"VvccccccyaayccccccvV","VvccvccyyaayyccvccvV","VvccvccyyaayyccvccvV","VvvccccyaaaayccccvvV",".VvvvccyaaaayccvvvV","..VVyvvyyvyyvvyvVV","....VVVVVVVVVVVV");break;
                case Hecatia:
                    Art(u+1,v+2,"VcccyycccV","VccRccRccV","VccRRRRccV","VcccRRcccV","VcwWwWwWcV","VcwWwWwWcV","VccccccccV");break;
            }
        }

        int FinSwing => Step?step.Swing/2:seat>0?SeatNod:Still?Settle:N;
        void GhostFeet(int y)
        {
            int drift=FinSwing;
            for(int i=0;i<2;i++)
            {
                int x=14+i*8, tip=x+(i==0?-6:5)+drift;
                for(int j=0;j<=43-y;j++)
                {
                    int t=j*7/(44-y), u=x+(tip-x)*t*t/49;
                    int w=t<2?2:t<5?1:0;
                    for(int k=-w;k<=w;k++)Dot(u+k,y+j,k<0?'g':k==w?'A':'w');
                }
                int at=x+(tip-x)*36/49;
                Dot(at+1,43,'A'); Dot(at-1,43,'W');
            }
        }
        void FishTail(int x,int y)
        {
            int tip=33+FinSwing;
            if(seat>0)tip+=3;
            Art(1,tip-4,"D.......D","DbD...DbD","DbuD.DbD","DbuDDubD","DbuubbD",".DbuubD","..DbbD","...DbD","...DbD");
            int joint=Math.Min(38,y+12);
            for(int j=0;j<=joint-y-7;j++)
            {
                int w=j<3?6:j<5?7:6;
                for(int k=-w;k<=w;k++)
                    Dot(x+5+k,y+7+j,Math.Abs(k)==w?'D':k< -3?'d':k>4?'H':(j+k+20)%4==0?'H':'b');
            }
            for(int j=0;j<=x+10-5;j++)
            {
                int z=5+j, top=Math.Min(37,tip+3+j)-Math.Max(0,j-8)/2;
                int bottom=Math.Min(43,tip+5+j);
                if(j>x)bottom-=(j-x);
                for(int k=top;k<=bottom;k++)
                    Dot(z,k,k==bottom?'D':k==bottom-1?'h':(k+z)%4==1?'u':'b');
            }
            Art(x-1,y+7,"jaaaaaaaaaaaj","jayaAyAyAayaj","jjjjjjjjjjjj");
        }

        void AtlasCuff(int x,int y,int tx,int ty,bool horizontal)
        {
            string? inks=who switch
            {
                Kokoro=>"jAaaj",
                Yoshika=>"jAaa",
                Sagume=>"jAaa",
                Sekibanki=>"KMMK",
                Kasen when x<18=>"gwwW",
                _=>null
            };
            if(inks!=null)
            {
                for(int i=0;i<inks.Length;i++)
                {
                    int dx=horizontal?0:i-1,dy=horizontal?i-1:0;
                    Line(x+dx,y+dy,tx+dx,ty+dy,inks[i]);
                }
                if(who is Kokoro or Kasen)
                {
                    for(int i=1;i<4;i+=2)
                    {
                        int a=x+(tx-x)*i/4,b=y+(ty-y)*i/4;
                        Line(a-(horizontal?0:1),b-(horizontal?1:0),a+(horizontal?0:2),b+(horizontal?2:0),who==Kasen?'g':'j');
                    }
                }
            }
            if(who==Kasen && x>=18)Art(tx-2,ty-2,"KgggK","KMMMK",".K.K");
            if(who==Kyouko)Art(tx-2,ty-2,"KcccK","KKKKK");
            if(who==Futo)Art(tx-2,ty-2,x<18?"8w8w8":"RwRwR",".gWg");
            if(who==Junko)Art(tx-2,ty-2,"VycyV","VycyV");
            if(who==Seija && x<18)Art(tx-2,ty-2,"tyyyt","tyyyt");
            if(who==Ringo)Art(x-1,y,"taat","tl8t",".tt");
            if(who==Benben)Art(tx-2,ty-2,"jaAaj","jjjjj");
            if(who==Shinmyoumaru)Art(tx-2,ty-2,"VayayV","VcccV");
        }

        void AtlasShoe(int x,int y,int tx,int ty)
        {
            string? inks=who switch
            {
                Hatate or Sekibanki or Raiko=>"KMM",
                Sumireko or Seiran or Kokoro=>"gww",
                Clownpiece=>x<18?"Vcc":"RwR",
                _=>null
            };
            if(inks!=null)for(int i=-1;i<=1;i++)Line(x+i,y,tx+i,ty,inks[i+1]);
            switch(who)
            {
                case Hatate: Art(tx-1,ty,"KMM","01110","02110","0..00");break;
                case Yoshika: case Seiga:
                    Art(tx-2,ty-4,"gWw","gRw","gwR","ggg");break;
                case Kokoro: Art(tx-1,ty,"gww","gwwW","gwwwg","gWggg");break;
                case Miko: Art(tx-1,ty-2,"tyy","oyp","tyy");break;
                case Raiko: Art(tx-1,ty-3,"KRR","KRM","KRR","KRM");break;
                case Kagerou: case Benben: case Yatsuhashi: case Shinmyoumaru: case Ringo: case Hecatia:
                    Art(tx-1,ty-1,"ops","ops","opss","opsss","oopoo");break;
                case Seiran: Art(tx-1,ty,"gww","gwwW","gwwwW","gWggg");break;
                case Futo: Art(tx-1,ty-1,"Vcc","VyY","Vccv","Vcccv","VVVVV");break;
                case Sekibanki: Art(tx-1,ty-2,"KMM","KRR","KMM");break;
                case Kasen: Art(tx-1,ty-1,"KMM","ops");break;
                case Sagume: Art(tx-1,ty-2,"011","0w1","01w","0w11","01110","00000");break;
                case Clownpiece:
                    if(x<18)Art(tx-1,ty-3,"cw","ccw","vcc","vcw","vccc","vcccw","vvvvv");
                    else Art(tx-1,ty,"RwR","RwRw","RwRwR","rwRwr");break;
            }
        }
    }
}
