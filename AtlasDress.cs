static partial class CastArt
{
    sealed partial class Cel
    {
        // The same cloth patterns follow the pleats as the character settles onto a sill.
        char AtlasHem(char c,int i,int v,int h)
        {
            int r=Math.Abs(i);
            bool shade=c=='v';
            // Rows refer to the moving waist or hem, never the desktop. A sitting
            // figure has a shorter skirt but keeps the same motifs and trim.
            int left=h-v;
            return who switch
            {
                Hatate => ((i+18)/3+v/3)%2==0 ? shade?'K':'V' : shade?'c':'C',
                Sunny when left==2 => 'w',
                Sunny when v<h-3 && r<6+v/3 => r==0?'W':'w',
                Luna when left<=2 => left==2?'q':'a',
                Star when left==1 => 'W',
                Kyouko when left==1 => 'K',
                Kyouko when left==2 => 'w',
                Kyouko when i==1 => 'V',
                Yoshika when left<=2 => c=='C'?'M':'K',
                Tojiko when (v+r)%7==1 => shade?'v':'c',
                Futo when r<6-v/5 && v<h-2 => shade?'W':'w',
                Futo when r%3==1 => 'v',
                Miko when left==1 => r%2==0?'K':'W',
                Miko when v<h-3 => r<2?'c':shade?'j':'a',
                Mamizou when v<h-4 && r<=5 => shade?'a':'A',
                Kokoro when left==1 => 'V',
                Sekibanki when left>3 && r>=v/2 => r==v/2?'r':'K',
                Kagerou when left<=2 => r%4==0?'M':'K',
                Kagerou when i<4-v/2 && i> -9 && left>3 => shade?'B':'W',
                Benben when left==1 => 'j',
                Yatsuhashi when left==2-r%2 => 'a',
                Seija when left==1 => 'K',
                Seija when left==2 => 'r',
                Raiko when v<h-3 && r<Math.Min(4,1+v/2) => c=='v'?'K':'M',
                Sumireko when (i+v+36)%6==0 || (i-v+36)%6==0 => (i+v)%3==0?'C':'E',
                Sumireko when ((i+v+36)/6+(i-v+36)/6)%2==0 => shade?'V':'v',
                Kasen when r<=2 => r==2?'j':'a',
                Kasen when left==2 && r%4<3 => 'a',
                Seiran when left<=2 => left==1?'j':'a',
                Ringo when r==0 => 'v',
                Ringo when (i-v+32)%4==0 => 'w',
                Doremy when v<h/2 => shade?'E':'e',
                Clownpiece when i<0 => v%4<2?'R':'w',
                Clownpiece when i%4==v%4 => 'w',
                Junko when left==1 => r%3==1?'q':'V',
                Junko when r<5 && v<h-4 => 'a',
                Hecatia when (r+2)%4==0 || v%3==1 => 'V',
                Hecatia when v%3==2 => i< -3?'G':i>3?'f':'r',
                Hecatia => i< -3?'8':i>3?'z':'R',
                _=>c
            };
        }

        void AtlasLap(int top) => AtlasPattern(17,top);
        void AtlasPattern(int x,int y)
        {
            switch(who)
            {
                case Sunny:
                    Art(x-6,y+1,"...W..W..W","..W...W...W",".W...W.....W","wWwwwWwwwwwWw","gWggWgWgWggWg");break;
                case Luna:
                    Art(x-2,y,"aa.aa","aAaaA",".aaa");
                    Art(x-7,y+3,".q..y..yy..y..q","q...y.yYYy.y...q","qq.yy..yy..yy.qq");break;
                case Star:
                    Art(x-7,y,"w............w",".www......www","....ww..ww","..a..wwww..a","....w.a..w","..ww.aYa..ww",".w....a..a..w");break;
                case Kyouko:
                    Art(x-5,y,".jj","aAaj","..j","jaj","Aaj");break;
                case Yoshika:
                    Art(x-7,y,"E.............E","eEE.........EEe","...EeE...EeE","...E..EeE..E","....EeE.EeE","..EeE.....EeE","EeE.........EeE");break;
                case Seiga:
                    Art(x-6,y,".......w.Lq","......qLw","....LwL....L","..qLw.....wCw","LwL........L");break;
                case Tojiko:
                    Art(x-8,y+1,"aaaa..........aaa","awwA..aaa.....awa",".aaa..awa....Aawa","...aaaAwa.aaa.aaa",
                        "...awwAaa.awwa","....aaa....aaa");break;
                case Futo:
                    Art(x-5,y+2,".g.....rwbq","..W...r.wbq","...W.rr.Wbq","....gggggb");break;
                case Miko:
                    Art(x-5,y,".cc...KKKK",".ca....yyK",".cc....KyK",".ca....KKK",".cc...ayy","c.c.c..a");break;
                case Mamizou:
                    Art(x-5,y,"gwww..gggg","gWww.gwMwwg","gwWw.gwMMwg","gwww..gwwg",".ggg...gg");
                    Art(x-8,y+4,".q.....q......qq","qq.q...qqq...q.q","..qq....qqq...q");break;
                case Kokoro:
                    Art(x-7,y+1,"K..K.......K..K",".KK.........KK",".....KK.KK","K..K..K.K..K..K",".KK..K...K..KK","......KKK");break;
                case Kagerou:
                    if(seat>=2)Art(x-8,y+5,"..WWWW..........","cccccvcCcccccvc","KMKKKMKKKMKKKMKK");break;
                case Seija:
                    foreach(int j in new[]{-7,-1,5})Art(x+j,y+1,".M","MMM",".M",".K","KKK",".K");
                    foreach(int j in new[]{-4,2})Art(x+j,y+2,".R",".R","RRR",".R");break;
                case Shinmyoumaru:
                    Art(x-7,y+1,"..q......T..y",".yYy.T..TeT..q","..q......T..y","....TtT..q","..q..T..yYy..T");break;
                case Kasen: Art(x-1,y,"q.q","qyq",".y.","q.q","qyq",".y.");break;
                case Seiran:
                    Art(x-7,y+1,".Y.....Y.....Y","YY....YYY....YY","Y.Y..YYYYY..Y.Y",".YY..Y...Y..YY");
                    Art(x-7,y+6,".y..y..y..y..y");break;
                case Doremy:
                    Art(x-6,y,".VV..VV..VV",".Vc..Vc..Vc",".............","ee..ee..ee..ee","eE..eE..eE..eE");break;
                case Sagume:
                    Art(x-8,y+4,"V..v..V..v...V","MV.V.MV..V..MMV","..V..V..V..V..VV");break;
                case Junko:
                    Art(x-4,y-1,"yyyyaaaaq","yyaayyyya","qyyaaaayb","ayqyyybaa","yaqbaayyy","aaaayyyaa");
                    break;
            }
        }

        // Tailored lower edges replace the default petticoat. Keep the outer
        // ink inside the moving body, so walk and cruise share the waist origin.
        void AtlasTrain(int x,int y)
        {
            switch(who)
            {
                case Sunny:
                    Art(x-1,y+9,".VccWwwwwWwwwwwwWccV",".VvvcWwwWwwWwwwWcvvV",
                        ".VcccccWWWWWWccccccV","..VVcccvccccvcccvVV","...gwwWWwwWWwwWwwg","....gg..gg..gg.gg");
                    break;
                case Luna:
                    Art(x-1,y+9,".VvcccqccqqccqcccvvV",".VcccccqqccqqccccccV",
                        ".VaaaaaaaaaaaaaaaaaV","..VvccccccccccccvvV","...gwwWWwwWWwwWwwg","....gg..gg..gg.gg");
                    break;
                case Star:
                    Art(x-1,y+10,"..VccWccyyccWccccvV","...VWccccccccWccvV","...VwwwwwwwwwwwwV","....VVVVVVVVVVVV");
                    break;
                case Kagerou:
                    Art(x-1,y+9,".VvWWWWWWccCcvcCccvV",".VvcWWWWcccCcvccccvV",
                        "VvccWWWccccccvccCccvV","VvcWWccvccccvccccccvV","KKKKKKKKKKKKKKKKKKKKK",
                        ".KMKMKKMKMKKMKMKKMKMK","..KKKKKKKKKKKKKKKKK");
                    break;
                case Hecatia: case Hatate: case Sekibanki: case Kyouko:
                case Shinmyoumaru: case Yoshika: case Mamizou: case Clownpiece:
                    for(int i=0;i<20;i++)
                        Dot(x+i,y+9+(i is 0 or 19?0:i is <3 or >16?1:2),'V');
                    break;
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
                if(seat<2)AtlasTrain(x,y);
                AtlasPattern(x+10,y+3);
            }
            switch(who)
            {
                case Hatate:
                    Art(u+1,v+2,"eweeKKeewe","ewewKMwewe","weeeKKeeew","WweeKKeeew","WeeeKMeeew","eeeeKKeeee","WweeKeeeew");
                    break;
                case Futo:
                    Art(u,v+2,"gwwwVVwwwwwg","gwVVwwVVwwwg","wwwwKKwwwwww","WWWKMKKwwwwW","WwwwKKwwwwwW","WwwwKwwwwwWW","gWwKKwwwwWgg");break;
                case Yatsuhashi:
                    Art(u+1,v+2,"wwAjjaaAww","wwwjAajwww","wwwAjjAwww","wwwwjjwwww","wwwjjwwwww","wwjjwwwwww","wjjwwwwwww");break;
                case Sumireko:
                    Art(u+1,v+2,"VcCqyyqCcV","VCcvKqqcCV","vccCKvCccv","CcvvCyvvcC","cCvvKvvvCc","vcCvKyvCcv","VvvCKvCvvV");
                    break;
                case Sunny:
                    Art(u+1,v+2,"wVVVyyVVVw","wVccyyccVw","wwvcYYcvww","wwVcqqcVww","wwVcVccVww","wwwVccVwww","wwwWWWWwww");break;
                case Luna:
                    Art(u+1,v+2,"aajwwwwjaa","aAajjjjaAa","aaaAaaAaaa",".jaaaaaaj.","..aajjaa..","..a.ww.a..");break;
                case Star:
                    Art(u+1,v+2,"wwwwwcwwww","wWwVVVvWww","wWvVcVvwwW","WccVccVccW","WccVccVccW","WccVccVccW","WvccccccvW");break;
                case Kyouko:
                    Art(u+2,v+2,"KwwggwwK",".KwwwwK","..KwwK","..ajK","..jaK","...K","...K");break;
                case Yoshika:
                    Art(u+1,v+2,"jKKKKKKKKj","jAKKKKKAAj","jAaaKaaaaj","jAjjaaaAaj","jAajaaaAaj","jAa6y6aAaj","jA67a76Aaj","jaaaaaaaaj","jjjjjjjjjj");break;
                case Seiga:
                    Art(u,v+2,"eehWwccwWhee","eeheccccdhee","eeheccccdhee","eeheccccdhee","eehdccccdhee","eedccccccdEe","eDhccccchDEe","dDhhGTyGhhdD","ddhd8aY8dhdd");break;
                case Tojiko:
                    Art(u+2,v+2,"VwWwwWwV","vvWWWvvv","vccAcAcv","vcvcAccv","vvcAcAvv","vccvvvvv");
                    GhostFeet(Math.Min(y+9,37));break;
                case Miko:
                    Art(u+1,v+2,"KKKccKKKKK","jAvccvaAaj","jAaccaaAaj","jAavcaAAaj","jAaaaKaaaj","KyyKKKyKKK","KyKyyKyKyK");break;
                case Mamizou:
                    Art(u-1,v+2,"mmWWwggggwWWmm",".mmWaaaaaaWmm","..WwaAaaAawW","..gWaaaaaaWg","..gwaaAaaawg","..gwwaaaawwg","..gWVVKKVVWg");break;
                case Kokoro:
                    Art(u,v+2,"ja4eeEeeE4aj","j4aEeeEeEa4j","ja4aaRaa4aaj","j4jjj4jjj44j","jaa4aya4aaaj","j4a4a4a4a4aj","jjjjaLajjjjj","j4a4a4a4aa4j");break;
                case Wakasagihime:
                    FishTail(u,v);
                    Art(u,v+2,"wWcccLccvcWw","wWccLcccLcWw","wWvLccvcccWw",".wWccvcLcwW","..wWWccccWw","..VaaaaaaV","..jyAyAAyj");break;
                case Sekibanki:
                    Art(u-1,v+2,"VvcCcccccccCvV","VvvvvcccvvvvvV",".VccccccvvvvV",".VVKKKKrKKKVV","..KKKKKrKKKK","..KMKKKRKKMK","..KMKKKrKKMK","..KMKKKRKKMK");
                    break;
                case Kagerou:
                    Art(u,v+2,"KKMMMMMMMMKK","KMMKKyyKKMMK",".KMMyrRyMMK","..KKKyyKKK","..WKKWWKKW","..WKKWWKKW","..BWgWgBWW");break;
                case Benben:
                    Art(u+1,v+2,"wAAAAAAAww","CCKyyyKKCC","CcKKKKKKcC","ccKccKKccC","cKcccKKccC","cKcccccKcC");break;
                case Seija:
                    Art(u+1,v+2,"RrRrRrRrRr","rRrwwwwrRr","KeKwwwwKeK","wKwwwwwwKw","wWwwwwwwWw","5566zz6655","n5zn66nz5n","w5z5WW5z5w");break;
                case Shinmyoumaru:
                    Art(u+2,v+2,"Kec..ceK",".KecceK","..KeeK","...KK");
                    Art(u,v+6,"KKKKKKKKKKKK","KyKyyKyyKyyK","KKyyKyyKyyKK","KKKKKKKKKKKK");break;
                case Raiko:
                    Art(u+1,v+2,"gWwKaaKwWg","gwwgAAgwwg","gwWgaagWwg","gwwgaagwwg","gwwKaaKwwg","gwwKAKKwwg","gwwKKKKwwg","gwKggwgKwg","gwKKKKKKwg","wWKMKKMKWw");break;
                case Kasen:
                    Art(u,v+2,"G8GEEETE8G8G","wwaETTEEEaww","WwjayqaaajwW",".wjaayqajw",".wjaqyaajw",".KKaKKKKKK","wWjaqqaaajWw","WwjaayayajwW");break;
                case Seiran:
                    Art(u+1,v+2,"jajajaajaj",".jajaaajj","..jaajaj","...cccc","..cccCcc",".CcCccCcc","vcccvcccvv");break;
                case Ringo:
                    Art(u-2,v+2,".jaaaaaaaaaaaj",".jaAAaaaaaaAaj",".jAaaAaaaaaaaj",".jAaaaaaaaaaaj",".jAaaaajajjaaj",".jaajajaajaaaj",".jaaaajjjAAaaj","..jjjjjjjjjj");
                    Art(u-3,v+10,"..VwwWwwwWwwwwvV",".VvwccCcwcccwCcvV","VvccwccCcwcccwCcvV","VccwcwcccvwcccwcvV","VvccwcccwVvwcccwvV",".VvwcccvV.VvwccvV","..VvvvvV...VvvvvV","...VVV......VVV");break;
                case Doremy:
                    Art(u,v+2,"VccceeeecccV","VvccccccccvV","VccccccccccV","VeecceecceeV","VeEcceEcceEV","VccccccccccV","VeeeeeeeeeeV","VccceeccceeV");break;
                case Sagume:
                    Art(u,v+2,"jaac8yy8caaj","jaAccKKccAaj","jaacccvccaaj","jaacccvccaaj","jaacccvccaaj","jaacccvccaaj","jaacccvccaaj","jAaacvvcaAAj");break;
                case Clownpiece:
                    Art(u+1,v+2,"wwwwwwwwww","RwwRRRwwRw","RRRRRccwcV","wwwwwccccV","wwwwwcwccV","RRRRRccccV","RRRRRcccwV");break;
                case Junko:
                    Art(u+1,v+2,"VcyyyyyycV","VyaqyaaqyV","VcqyaqaycV","Vca5qyyacV","VcyaaaaycV","VyyyyyyyyV","VVrrVVrrVV");
                    if(seat<2)for(int k=0;k<8;k++){
                        int w=7+(k>5?1:0);
                        for(int i=-w;i<=w;i++)
                            Dot(x+10+i,y+9+k,Math.Abs(i)==w?'V':k==7?((i+10)%3==1?'q':'V'):Math.Abs(i)%5==2?'v':'c');
                    }
                    break;
                case Hecatia:
                    Art(u+1,v+2,"VccyccyccV","VcccyycccV","VcccccRRcV","VwwwccRRcV","VcWwwwwccV","VccwcwwcwV","VccccccccV");
                    break;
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
            Art(1,tip-4,"d.......d","dBd...dBd","dBWd.dWBd","dBWddWBd","dBWWBBd",".dBWWBd","..dBBd","...dBd","...dBd");
            int joint=Math.Min(38,y+12);
            for(int j=0;j<=joint-y-7;j++)
            {
                int w=j<3?6:j<5?7:6;
                for(int k=-w;k<=w;k++)
                    Dot(x+5+k,y+7+j,Math.Abs(k)==w?'D':k< -3?'d':k>4?'H':(j+k+20)%4==0?'W':'B');
            }
            for(int j=0;j<=x+10-5;j++)
            {
                int z=5+j, top=Math.Min(37,tip+3+j)-Math.Max(0,j-8)/2;
                int bottom=Math.Min(43,tip+5+j);
                if(j>x)bottom-=(j-x);
                for(int k=top;k<=bottom;k++)
                    Dot(z,k,k==bottom?'D':k==bottom-1?'h':(k+z)%4==1?'W':'B');
            }
            Art(x-1,y+7,"jaaaaaaaaaaaj","jaAaaAAaaAacj","jjjjjjjjjjjj","VCvcvCcccvccV","VcvCccvcCCccV","gWgWgWgWgWgWg");
        }

        void AtlasCuff(int x,int y,int tx,int ty,bool horizontal)
        {
            string? inks=who switch
            {
                Kokoro=>"j4aaj",
                Kagerou=>"nBBg",
                Tojiko=>"Kvvv",
                Mamizou=>"ops",
                Seiran=>"ops",
                Clownpiece=>"RwwR",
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
            if(who==Kagerou)Art(tx-2,ty-1,"KMMMK","KMMMK");
            if(who==Tojiko)Art(tx-2,ty-1,"gweeW","WeweW");
            if(who==Seiran)Art(x-2,y-1,".vvv","vCCcv","vcCcv","jaajj");
            if(who==Sagume)Art(x-2,y-1,".KKK","KAAKj","AKaaK","aAKKa");
            if(who==Doremy)Art(x-2,y-1,".Vcc","VcccV","VcecV","VeEcv",".VVV");
            if(who==Clownpiece)Art(x-2,y-1,".gwww","wRRRw","wwwWW","rRRRr");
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
                Doremy or Sagume=>"gWe",
                Sumireko or Seiran or Kokoro=>"gww",
                Clownpiece=>x<18?"Vcc":"RwR",
                _=>null
            };
            if(inks!=null)for(int i=-1;i<=1;i++)Line(x+i,y,tx+i,ty,inks[i+1]);
            switch(who)
            {
                case Hatate: Art(tx-1,ty-4,"KcM","cMc","KcM","cMc","KMM","01110","02110","0..00");break;
                case Yoshika: case Seiga:
                    Art(tx-2,ty-4,"gWw","gRw","gwR","ggg");break;
                case Kokoro: Art(tx-1,ty,"gww","gwwW","gwwwg","gWggg");break;
                case Miko: Art(tx-1,ty-2,"tyy","oyp","tyy");break;
                case Raiko: Art(tx-1,ty-3,"KRR","KRM","KRR","KRM");break;
                case Kagerou: case Benben: case Yatsuhashi: case Shinmyoumaru: case Ringo: case Hecatia:
                    Art(tx-1,ty-1,"ops","ops","opss","opsss","oopoo");break;
                case Seiran: case Doremy: Art(tx-1,ty,"mwe","meeE","mweeE","mEmmm");break;
                case Seija: Art(tx-1,ty-1,"ops","ops","zzs","zszps","nnnnn");break;
                case Futo: Art(tx-1,ty-1,"Vcc","VyY","Vccv","Vcccv","VVVVV");break;
                case Sekibanki: Art(tx-1,ty-2,"KMM","KRR","KMM");break;
                case Kasen: Art(tx-1,ty-1,"KMM","ops");break;
                case Sagume: Art(tx-1,ty-2,"011","0w1","01w","0w11","01110","00000");break;
                case Clownpiece:
                    if(x<18)Art(tx-1,ty-3,"cw","ccw","vcc","vcw","vccc","vcccw","vvvvv");
                    else Art(tx-1,ty-3,"RRR","www","RRR","www","RRRR","wwwww","RRRRR");break;
            }
        }
    }
}
