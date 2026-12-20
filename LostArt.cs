// Draw on a 56 × 48 grid, with the centre of the keepsake at (28,36).
// The first three cels drop and bounce. 3..5 are held, 6..9 tell a
// little story and 10..11 take the colours of the object back into dust.
internal static class LostArt
{
    internal static Bitmap Paint(string key, int frame)
    {
        if ((uint)frame >= 12) throw new ArgumentOutOfRangeException(nameof(frame));
        var sprite = new Tile(frame);
        sprite.Draw(key);
        return sprite.Bake();
    }

    sealed class Tile(int frame)
    {
        readonly int[,] ink = new int[56,48];
        readonly int baseline = 36 + (frame switch { 0 => -11, 1 => 1, 2 => -3, _ => 0 });
        int Act => frame - 6;
        static int Ink(char c) => c switch
        {
            'k'=>0x302440, 'x'=>0x48415e, 'n'=>0x3b4175, 'b'=>0x667ab9,
            's'=>0x439dde, 'c'=>0x63ddf9, 'i'=>0xc0f5ff, 'w'=>0xfffafe,
            'd'=>0x60378f, 'v'=>0x9762cd, 'l'=>0xd9b6fa,
            'u'=>0xa22550, 'r'=>0xf4495e, 'p'=>0xff859f, 'h'=>0xffcad0,
            'q'=>0x853e3c, 't'=>0xc15e37, 'o'=>0xfd9643, 'g'=>0xffcf55,
            'a'=>0xffefae, 'y'=>0xe5b783, 'e'=>0xb87a51,
            'f'=>0x277159, 'm'=>0x6ace85, 'j'=>0xcfeb66,
            _=>throw new ArgumentOutOfRangeException(nameof(c))
        };

        public Bitmap Bake()
        {
            var image = new Bitmap(112,96);
            for (int y=0;y<48;y++) for (int x=0;x<56;x++)
            {
                int rgb=ink[x,y];
                if (rgb==0) continue;
                var color=Color.FromArgb(unchecked((int)0xff000000) | rgb);
                image.SetPixel(x*2,y*2,color); image.SetPixel(x*2+1,y*2,color);
                image.SetPixel(x*2,y*2+1,color); image.SetPixel(x*2+1,y*2+1,color);
            }
            return image;
        }

        void Dot(int x,int y,char c) => ink[x+28,baseline+y]=Ink(c);

        void Stamp(int x,int y,params string[] rows)
        {
            for(int i=0;i<rows.Length;i++) for(int j=0;j<rows[i].Length;j++)
                if (rows[i][j]!='.') Dot(x+j,y+i,rows[i][j]);
        }

        void Line(int x,int y,int u,int v,char c)
        {
            int n=Math.Max(Math.Abs(x-u),Math.Abs(y-v));
            for(int i=0;i<=n;i++)
                Dot(x+(int)Math.Round((u-x)*i/(double)Math.Max(1,n)),
                    y+(int)Math.Round((v-y)*i/(double)Math.Max(1,n)),c);
        }

        void Shine(int x,int y,char c)
        {
            Dot(x-1,y,c); Dot(x+1,y,c); Dot(x,y-1,c); Dot(x,y+1,c);
            Dot(x,y,'w');
        }

        void Heart(int x,int y) => Stamp(x-3,y-3,
            ".uu.uu.","urhurru","uhpppru",".uprru.","..uru..","...u...");

        void Note(int x,int y,char c)
        {
            Stamp(x-2,y-6,"..kkk","..k.k","..k..","..k..","kkk..","kkk..");
            Line(x,y-6,x,y-2,c); Line(x,y-6,x+2,y-5,c);
            Dot(x-1,y-1,c); Dot(x-2,y-2,c);
        }

        void Spark(int x,int y) => Stamp(x-3,y-3,
            "...o...","..ogo..","oogagoo",".gawag.","..gag..",".ggoag.","oo...oo");

        public void Draw(string key)
        {
            char color=key switch
            {
                "book"=>'l', "ice"=>'c', "skewer"=>'a', "parasol"=>'r',
                "gourd"=>'o', "rose"=>'p', "gear"=>'m', "thread"=>'r',
                "coin"=>'g', "carrot"=>'o', "leaf"=>'r', "feather"=>'b',
                "mask"=>'h', "star"=>'g', "bell"=>'g', "letter"=>'h',
                _=>throw new ArgumentOutOfRangeException(nameof(key))
            };
            if(frame>=10)
            {
                if(frame==10)
                {
                    Shine(-5,-3,color); Shine(4,2,color);
                    Line(-1,3,0,2,'w'); Dot(7,-5,color); Dot(-9,1,color);
                }
                else
                {
                    Dot(-7,-6,color); Dot(6,-1,'w'); Dot(1,-4,color);
                }
                return;
            }
            switch(key)
            {
                case "book": Book(); break;
                case "ice": Ice(); break;
                case "skewer": Skewer(); break;
                case "parasol": Parasol(); break;
                case "gourd": Gourd(); break;
                case "rose": Rose(); break;
                case "gear": Gear(); break;
                case "thread": Thread(); break;
                case "coin": Coin(); break;
                case "carrot": Carrot(); break;
                case "leaf": Leaf(); break;
                case "feather": Feather(); break;
                case "mask": Mask(); break;
                case "star": Star(); break;
                case "bell": Bell(); break;
                case "letter": Letter(); break;
            }
        }

        void Book()
        {
            if(Act<0)
            {
                Stamp(-7,-7,
                    ".kkkkkkkkkkkkk",
                    "kgaggvvvvvgagk",
                    "kdgddddddddggk",
                    "klvdvvvggvvdvk",
                    "kdvdvvgwvvvdvk",
                    "kdvdvvagvvgdvk",
                    "kgvdvvgaggvdgk",
                    "kdvdvvvggvvdvk",
                    "klgdvvvvvvdggk",
                    "kdggdddddddggk",
                    "kxdkkkkkkkkkdk",
                    "kdyaaaaurawwkk",
                    "kxeeeeeuryeek.",
                    ".kkkkkkkurkkk.",
                    "........u.r...");
                if(frame==4) Dot(1,-4,'w');
                if(frame==5) Shine(2,-5,'a');
                return;
            }
            Stamp(-10,-4,
                ".kkkkkkkk...kkkkkkkk.",
                "kdwwwwwwyk.kwwwwwwwdk",
                "kvwaaaaawykwwaaaawyvk",
                "kvwaeeeeaykwaeeeayyvk",
                "kvwaaaawwykwaaaaayyvk",
                "kvwaeeaawykwaeeeaayvk",
                "kvwaaaaawykwaaaaayyvk",
                "kvwwwwwwwykywwwwwwyvk",
                "kadkkkkkkkykkkkkkkdak",
                ".kkdddddkkukkdddddkk.",
                "...kkkkkkkurkkkkkk...");
            int y=Act switch {0=>-6,1=>-12,_=>-15};
            Stamp(-4,y,
                ".kkkkkkk.","kawwwwwak","kwakkkaak","kwwwwwwwk","kwaeeeaak",
                "kwawwwwwk","kwaeeauuk","kwawwaurk","kawwwwwak",".kkkkkkk.");
            if(Act==2) Shine(7,-11,'g');
            if(Act==3) Stamp(7,-18,".uu.","urru","uhru","urru",".ru.",".u..","....",".ru.");
        }

        void Ice()
        {
            if(Act<2)
            {
                Stamp(-8,-8,
                    ".......nnn.......",
                    "......nwicn......",
                    ".....nwiicsn.....",
                    ".....nicicsn..nn.",
                    ".nn..nciicsn.nwn.",
                    ".nwn.nciwcsnnicn.",
                    ".niwnnciwcsnwisn.",
                    ".nciwnciicswicsn.",
                    "..nciwwcicwicsn..",
                    "..nbciwwiwicsbn..",
                    ".nnbsciwwicsbncn.",
                    "nwiibsiiccsbsiisn",
                    ".ncccsciwcsssccn.",
                    "..nnsssccssbbnn..",
                    "....nnnnnnnnn....");
                if(frame==4) Dot(2,-5,'w');
                if(frame==5) Shine(3,-6,'i');
                if(Act>=0) Stamp(-1,-8,".n.",".n.","n..",".n.","..n",".n.",".n.");
                if(Act==1)
                {
                    Stamp(-4,-2,"....n..","..nn...","nn.n...","....n..","...n.n.","..n...n");
                    Line(-10,1,-12,-1,'i'); Line(10,-3,12,-5,'c');
                }
                return;
            }
            Stamp(-8,3,
                "...ssssssssss....",
                ".ssicccciiiccss..",
                "siiwwiccwwiicccs.",
                ".sscciicccccssscs",
                "...sssssssss..ss.");
            if(Act==2)
            {
                Stamp(-5,-1,".nn..nnn.n.","niinnwciniin",".ncsnsicnsn","..nbcicsbn.","...nnnnnn..");
                Shine(-8,-5,'c'); Shine(6,-8,'i');
            }
            else Stamp(-2,-4,"..s..",".sis.","siwcs","scccs",".sss.");
        }

        void Skewer()
        {
            Stamp(-9,0,
                "..kkkkkkkkkkkkk..",
                ".kwiiiiiiiiiiiwk.",
                "kwiwyywwywiyiiiwk",
                "kwwiwwwwwwwwiiiwk",
                ".kbiiiiiiiiiisbk.",
                "..knsssssssssnn..",
                "....kkkkkkkkk....");
            if(Act<0)
            {
                Line(-6,3,7,-7,'q'); Line(-6,2,7,-8,'y');
                Stamp(3,-7,".uk","pru",".u.");
                if(frame==4) Dot(-5,4,'w');
                if(frame==5) Dot(-4,4,'w');
                return;
            }
            int x=-5+Act*4;
            if(Act<2) { Line(-7+Act*4,3,1+Act*4,-8,'q'); Line(-8+Act*4,3,Act*4,-8,'y'); }
            else { Line(-6,3,5,3,'q'); Line(-6,2,5,2,'y'); }
            if(Act<3)
            {
                Line(x+2,-3,x+8,-10,'k'); Line(x+2,-4,x+8,-11,'f');
                Stamp(x-3,-5,"....kk..","...kmfk.","..kjmfk.",".kgggyk.","kyaygyk.","kgegegk.","kk.k.kk.");
                Dot(x-4,0,'y'); Dot(x-5,-2,'t');
            }
            else { Shine(-4,-2,'i'); Shine(4,-5,'i'); }
        }

        void Parasol()
        {
            if(Act<0)
            {
                Stamp(-7,-10,
                    "...........kkk.",
                    "..........kgygk",
                    "..........kq.ek",
                    "..........ky.kk",
                    "........kkqk...",
                    "......kkhkk....",
                    "....kkwprrk....",
                    "...kwpprurk....",
                    "..krwurrrwk....",
                    "..kurhwupwk....",
                    "..kprupwhk.....",
                    "...krhrruk.....",
                    "..kpprurk......",
                    ".kphrruk.......",
                    ".krruuk........",
                    "..kuuk.........",
                    ".kqkk..........",
                    ".kgk...........",
                    ".kk............");
                Stamp(-7,-2,".uu.ru.","uhrurpu",".rruru.",".r..r..","u....u.");
                if(frame is 4 or 5) Stamp(-6,frame==4?2:1,".h","u.");
                return;
            }
            int size=Act switch {0=>6,1=>10,_=>12};
            int y=Act==0?-11:-9;
            Line(0,y-2,0,6,'k'); Line(-1,y+2,-1,5,'e');
            Stamp(-4,5,"kk.yk","kygyk",".kkk.");
            for(int x=-size;x<=size;x++)
            {
                int top=y+Math.Abs(x)*Math.Abs(x)*6/(size*size);
                int end=y+9-(Math.Abs(x)+2)%4/2;
                Line(x,top,x,end,'k');
                Line(x,top+1,x,end-2,Math.Abs(x)%5==0?'u':x<0?'p':'r');
                Dot(x,end-1,x%2==0?'w':'h');
            }
            Stamp(-1,y-2,".k.","kgk","kqk");
            if(Act==2) { Shine(9,-7,'h'); Shine(-12,-4,'a'); }
            if(Act==3) Heart(8,-13);
        }

        void Gourd()
        {
            int y=Act switch {0=>-1,1=>1,2=>-3,_=>0};
            Stamp(-6,y-9,
                "....kkkkk....",
                "....kyegk....",
                "...kqgggqk...",
                "...koaaogk...",
                "..koawagook..",
                "..kgaagotok..",
                "...kogotqk...",
                "....ktttk....",
                "...kldvdlk...",
                "..ktggoootk..",
                ".koawaggootk.",
                "koaawaggoottk",
                "kgaaggooottqk",
                "kgggooootttqk",
                ".kogootttqqk.",
                "..kttttqqqk..",
                "...kkkkkkk...");
            int tail=frame==4?1:frame==5?-1:0;
            Stamp(1,y-2,".ddd..dd","dlvvdvld",".ddvddd.",".v..v...");
            Stamp(6+tail,y+2,".d.","dvd","dld","dlv",".d.");
            if(Act==1) Stamp(-8,-12,"c.","ic",".s");
            if(Act==2) { Line(-8,-3,-10,-5,'g'); Line(8,-7,10,-9,'g'); }
            if(Act==3) Stamp(-3,-20,".kkkk.","kgawgk","kg.ktk",".kktk.","..ok..","..k...","......","..g...");
        }

        void Rose()
        {
            Stamp(-6,-1,
                "......fk...fff",
                "......kf..fjjf",
                "......kf.fmmf.",
                ".fff..kffmf...",
                "fjjmffkff.....",
                ".fmjmfkf......",
                "..ffffkf......",
                ".....fk.......",
                "....fk........",
                "...kf.........");
            if(Act>=1)
            {
                Stamp(-9,-10,
                    "....uuuuu...uuuu..",
                    "..uurpppruurphhru.",
                    ".urphhhppprhhhrpru",
                    ".uhhhhppppppprhpru",
                    "uhhhpppppppprphru.",
                    "urhppppppppppprru.",
                    ".urrrrrrrrrrrrru..",
                    "..urruuuuuuurru...");
            }
            Stamp(-6,-8,
                "..uuuu.uuuuu.",
                ".uhhphuphhpru",
                "uhwwhprprrpru",
                "uhhprruuhpuru",
                "upprphprrprru",
                ".uhrpuruprru.",
                ".urppuurrruu.",
                "..urrrrrruu..",
                "...uurruu....",
                "....ffmf.....");
            if(frame==4) Dot(3,-6,'w');
            if(frame==5) Dot(4,-5,'w');
            if(Act==0) Shine(5,-10,'h');
            if(Act>=1)
            {
                Stamp(-7-Act*2,-11+Act*3,".rp","phu","ur.");
                Stamp(5+Act*2,-14+Act*2,"hr.","phr",".u.");
                if(Act>=2) Heart(1,-11-Act*2);
            }
        }

        void Gear()
        {
            int hop=Act is 1 or 3?-2:0;
            Stamp(-8,hop-5,
                "...kkkkkkkkkk...",
                "..kjmiimmmmmfk..",
                ".kmkkkkkkkkkkfk.",
                "kmfkbnxxxxnbkffk",
                "kmfkxnnnnnnxkffk",
                "kifkxnnnnnnxkmfk",
                "kmfkxxxxxxxxkffk",
                ".kfkkkkkkkkkkfk.",
                ".kmmffffffmmffk.",
                "..kkkkkkkkkkkk..",
                "...kbk....kbk...",
                "..kxxk....kxxk..",
                "..kkkk....kkkk..");
            if(Act<2)
            {
                Stamp(-3,hop-1,"c...c","i...i");
                Dot(5,hop+3,frame==4?'g':'r');
            }
            else Stamp(-3,hop-1,"r.r.r.r",".r...r.","r.r.r.r");
            string[] key=frame is 4 or 6 or 8
                ? ["..kkk..","..kgk..","..kok..","..kek.."]
                : [".kk.kk.","kgokgok",".kgggk.","...q..."];
            Stamp(-4,hop-9,key);
            if(frame==5) Dot(-3,-8,'a');
            if(Act==0) Stamp(8,-8,"..g.",".ag.","gggo",".g..","g...");
            if(Act>=1)
            {
                Stamp(6+Act,-6-Act*3,"..bbb..",".bwiib.","bwwwwib",".biiib.","..bb...");
                Stamp(5,-5-Act,"biib",".bb.");
            }
            if(Act>=2) Stamp(-10,-2-Act*4,"..bbb.",".biwib","bwwwwb","biiib.",".bbb..");
            if(Act==3)
            {
                Line(-4,-18,-7,-23,'b'); Line(5,-20,7,-24,'b');
                Stamp(-3,-22,"..g..","..g..","ggwgg","..g..","..g..");
            }
        }

        void Thread()
        {
            for(int sign=-1;sign<=1;sign+=2)
            {
                int x=sign*7;
                Stamp(x-2,-5,
                    ".kkk.","kgyek","kyeyk",".kyk.",".kek.",".kyk.",".kek.",
                    ".kek.",".kqk.","kgmfk","kkkkk");
                Stamp(x-2,-2,".uu.","urpru",".uru.");
            }
            int rise=Act switch { 0=>-2, 1=>-3, _=>1 };
            if(Act<2)
            {
                Line(-6,-1,0,rise,'k'); Line(0,rise,6,-1,'k');
                Line(-6,-2,0,rise-1,'r'); Line(0,rise-1,6,-2,'r');
                Stamp(-2,rise-1,".k.k.","krurk","kgygk",".kkk.");
                if(frame==4) Dot(1,1,'a');
                if(frame==5) Dot(-1,1,'a');
                if(Act==1) { Line(-2,-7,-3,-9,'g'); Line(2,-7,3,-9,'g'); }
                return;
            }
            int gap=Act==2?2:5;
            Line(-6,-1,-gap,3,'u'); Line(6,-1,gap,2,'u');
            Line(-6,-2,-gap+1,3,'r'); Line(6,-2,gap-1,2,'r');
            Stamp(-1,3,".k.","kgk","ktk",".k.");
            if(Act==2) { Shine(1,-4,'g'); Shine(-4,-7,'a'); }
            else
            {
                Stamp(-12,-8,"..mm",".mjf","ff.."); Stamp(11,-6,"fj.","mf.");
                Dot(-2,-9,'j'); Dot(5,-11,'j');
            }
        }

        void Coin()
        {
            int y=Act switch {0=>-4,1=>-10,2=>-7,_=>0};
            if(Act==1)
            {
                Stamp(-2,y-7,
                    ".kkk.","koagk","kagoq","kwgoq","kegoq","kagoq","kegoq","kagoq",
                    "kegoq","kagoq","kegoq","kagoq","kooqk",".kkk.");
                Line(-6,-6,-6,-2,'g'); Line(6,-8,6,-3,'o');
                return;
            }
            Stamp(-7,y-7,
                "....kkkkkk....",
                "..kkgaaaagkk..",
                ".kgawwwaggggk.",
                ".kaattoooogok.",
                "kawotggggtogok",
                "kagoggqqggogtk",
                "kagggq..qggotk",
                "kggogq..qgootk",
                "kagaogqqgggotk",
                "koggggooogoqqk",
                ".kogooggggttk.",
                ".ktoggggottqk.",
                "..kkootttqkk..",
                "....kkkkkk....");
            if(frame==4) Dot(-4,-4,'w');
            if(frame==5) Shine(-5,-5,'a');
            if(Act==2) { Shine(7,-16,'a'); Shine(-8,-7,'g'); }
            if(Act==3) { Line(-9,4,-12,1,'o'); Line(9,4,12,1,'o'); Line(-10,6,-13,6,'a'); Line(10,6,13,6,'a'); }
        }

        void Carrot()
        {
            Stamp(1,-9,
                ".ff..ff..",
                ".fjffjf..",
                ".fmjjmfff",
                ".ffmmfmjf",
                "...fmjff.",
                "..fff....");
            Stamp(-3,-5,
                "....kkk..",
                "...kagok.",
                "..kawggok",
                ".kgaggook",
                "kggttgotk");
            if(Act<2)
            {
                Stamp(-6,0,"..kgaggootk.",".kgoogoottk.","kgggoottkk..","kagttotk....");
                if(Act<1) Stamp(-8,4,".kgoottk","kgootkk.","kotkk...","kkk.....");
                else Stamp(-6,4,".ktktk","..k...");
            }
            else Stamp(-3,0,"kogottok",".kkk.kk.");
            if(frame==4) Dot(6,-8,'a');
            if(frame==5) Dot(5,-7,'a');
            if(Act>=0)
            {
                Dot(-8-Act,3,'o'); Dot(-6,7-Act,'g'); Dot(-9,7,'o');
                if(Act==1) { Line(-6,0,-8,-2,'g'); Line(-9,3,-12,2,'o'); }
                if(Act==3) Heart(-6,-9);
            }
        }

        void Leaf()
        {
            int x=Act switch { 0=>-2,1=>3,2=>-4,3=>-7,_=>0 };
            int y=Act switch { 0=>-1,1=>-4,2=>-6,3=>-10,_=>0 };
            Stamp(x-9,y-8,
                ".........q.........",
                "........qgq........",
                "........qoq........",
                "...q...qggoq...q...",
                "...qq..qgogq..qq...",
                "...qgoqqgtrqqogq...",
                "....qggrotrrogq....",
                "qqq.qrogotrgooqqqqq",
                ".qogqrrgtrgtrqgooq.",
                "..qrggorrrooggorq..",
                "...qqrrgtggtrrqq...",
                "....qroqgtqooq.....",
                "...qrqq..t.qqrq....",
                "...qq....o...qq....",
                ".........qq........",
                "..........q........");
            if(frame==4) Dot(0,-7,'a');
            if(frame==5) Dot(0,-6,'g');
            if(Act>=0)
            {
                Line(-9,-4,5,-2,'a'); Line(5,-2,11,-3,'y');
                Line(-4,1,9,1,'o'); Line(9,1,11,-1,'o');
                if(Act>=1) Stamp(4+Act*2,-6-Act*2,"..g.","rogo",".rr.",".q..");
                if(Act>=2) Stamp(Act,-16+Act*5,".g..","org.",".rtq","..q.");
            }
        }

        void Feather()
        {
            int x=Act<0?0:Act*3-4;
            int y=Act<0?0:Act==3?-5:-2;
            Stamp(x-8,y-9,
                "............kkkk",
                "..........kknbbk",
                "........kkbnvbnk",
                ".......kblvbnxnk",
                "......kvvbbnxnkk",
                "......kxnbnxnbk.",
                ".....knbknxnkk..",
                "....knbnxnvk....",
                "...knnnxnbbkk...",
                "...kbbxnvnkk....",
                "..knkxnbkk......",
                "..kkxnnnk.......",
                "..kxnnkk........",
                "..kkkk..........");
            Line(x-7,y+7,x+5,y-7,'x');
            Line(x-7,y+6,x+5,y-7,'l');
            Dot(x-8,y+8,'k');
            if (Act==3) Stamp(1,4,".kk","kk.");
            if(frame==4) Dot(3,-7,'i');
            if(frame==5) Dot(2,-6,'l');
            if(Act>=0)
            {
                Line(-12,6,-12+3*Act,5,'k');
                Line(-12,7,-12+3*Act,6,'b');
                if(Act>=2) Line(-8,5,-6,7,'k');
                if(Act==3)
                {
                    Line(-4,6,1,4,'n'); Dot(-1,7,'k');
                    Stamp(-14,-1,".n.","nln","nnn",".n.");
                    Shine(5,-3,'i');
                }
            }
        }

        void Mask()
        {
            int y=Act switch {0=>1, 2=>-2, _=>0};
            Stamp(-8,y-8,
                ".kk..........kk.",
                ".kwk........kwk.",
                ".krwk.kkkk.kwrk.",
                ".kprwwwwwwwwrpk.",
                ".kwwwwprrpwwwik.",
                ".kiwwwwppwwwwik.",
                ".kuwpwwwwwwpwuk.",
                ".kirrwwwwwwrrik.",
                ".kpwwwwwwwwwwpk.",
                ".krwwwwwwwwwwrk.",
                ".kipwwwwwwwwpik.",
                "..kiwwwwwwwwik..",
                "...kiwwwwwwik...",
                "....kiwwwwik....",
                ".....kiiilk.....",
                "......kkkk......");
            if(Act==0 || frame==5)
                Stamp(-5,y,"kkk....kkk");
            else if(Act is 1 or 2)
                Stamp(-5,y-1,".k......k.","k.k....k.k");
            else Stamp(-5,y-1,"kk......kk",".kk....kk.",".kk....kk.");
            if(Act==1) { Stamp(-2,y+2,"kuurk",".rru."); Stamp(-6,y+1,"ppp......ppp"); }
            else if(Act==2)
            {
                Stamp(-2,y+2,".k.k.","k...k");
                Stamp(-5,y+1,".c......c.","ci......ic","s........s");
                Dot(-7,y+4,'c'); Dot(6,y+4,'c');
            }
            else Stamp(-1,y+2,frame==4||Act==3?"krk":"uru");
            if(Act==3) Heart(8,-8);
        }

        void Star()
        {
            if (Act<1)
                Stamp(-3,-9,".kkkk.","kyegek",".kqtk.");
            else
                Stamp(2+Act,-11-2*Act,".kkk.","kygek",".ktek.","..kk.");
            Stamp(-7,-7,
                "....kkkkkk....",
                "....kiwcik....",
                "....kiccbk....",
                "...kwwiickk...",
                "..kwisccssbk..",
                ".kwisbbbsbdbk.",
                "kwisbbbvbbvdvk",
                "kwcbsvvvvvlvvk",
                "kicvvdvvvvlvvk",
                "kcvvvvvlvvvdvk",
                "kbvvlvvvvvvdvk",
                ".kbdvvvvvdbbk.",
                "..kbcciiccbk..",
                "...kkkkkkkk...");
            Stamp(-3,-5,"uggggu","..r..r",".....r");
            if(Act<0)
            {
                Spark(0,1);
                if(frame==4) Dot(-4,-1,'w');
                if(frame==5) Dot(-1,0,'w');
            }
            else
            {
                Spark(0,-3-Act*5);
                if(Act>0) Shine(2-Act*3,-Act*3,'g');
                if(Act>=2) Shine(Act*3,2-Act*4,'i');
                if(Act==3) { Shine(-8,-18,'l'); Shine(7,-23,'a'); }
            }
        }

        void Bell()
        {
            int y=Act switch { 1=>-2,2=>-1,_=>0 };
            Stamp(-7,y-8,
                "..kkk....kkk..",
                ".kprrkkkkrrhk.",
                ".khrurppurrrk.",
                "..kuurrrruuk..",
                ".krrkgagakrrk.",
                "krrkgaooggkrrk",
                "kkkgaaaaaggkkk",
                "..kawgggggok..",
                "..kagggogook..",
                ".kagggggoootk.",
                ".kggoooooottk.",
                "kqaggagggggoqk",
                "kogotttttttotk",
                ".kkqqkggkqqkk.",
                ".....kttk.....",
                "......kk......");
            if(frame==4) Dot(-3,0,'w');
            if(frame==5) Dot(-2,-1,'w');
            if(Act is 0 or 2)
            {
                Stamp(-10,-2,".g","g.","g.",".g");
                Stamp(8,-2,"g.",".g",".g","g.");
            }
            if(Act>=1) Note(5+2*Act,-5-3*Act,'g');
            if(Act>=2) Note(-4-2*Act,1-3*Act,'p');
        }

        void Letter()
        {
            if(Act>=0)
            {
                Stamp(-8,-10,
                    ".......kk.......","......kyyk......","....kkyyyekk....",
                    "..kkyyyyyyeekk..",".kyyyyyyyyyeeek.","kyyyyyyyyyyyyeek");
                int y=-8-3*Act;
                Stamp(-6,y,
                    ".kkkkkkkkkk.","kwaaaaaaaawk","kwawwwwawwak","kwbeeeebeewk",
                    "kwawwwawwwak","kwbeeeewwwak","kwawwwwwwwak","kwwaaaaaaawk",
                    "kwwwwwwwwwwk",".kkkkkkkkkk.");
                if(Act>=2) Heart(2,y+3);
            }
            Stamp(-9,-5,
                "kkkkkkkkkkkkkkkkkk",
                "kywwwwwwwwwwwwwwyk",
                "kweeawwwwwwwwwyewk",
                "kwaweyawwwwwyewwak",
                "kwawwweywwyewwwwak",
                "kwawwwwwyyawwwwwak",
                "kwwwwyewwwwewwwwak",
                "kwwyewwwwwwweywwak",
                "kwewwwwwwwwwwweyak",
                "kyaaaaaaaaaaaaaayk",
                "kkkkkkkkkkkkkkkkkk");
            if(Act<0)
            {
                Stamp(-3,-2,".uuuu.","urhrru","uhggru","urgguu",".uruu.",".u..u.");
                if(frame==4) Dot(-2,-1,'w');
                if(frame==5) Dot(-1,-1,'w');
            }
            else Stamp(-2,0,".rr.","upru",".uu.");
            if(Act==3) {Shine(-11,-10,'h'); Shine(10,-15,'g');}
        }
    }
}
