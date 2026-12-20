// Hand-placed cels on a 56 × 48 grid. (28,32) is the hand-off point.
// Frames 0..3 carry the action. Frames 4 and 5 allow the result to settle.
internal static partial class ErrandArt
{
    public static Bitmap Paint(string key,int act,int f)
    {
        if((uint)act>=3)throw new ArgumentOutOfRangeException(nameof(act));
        if((uint)f>=6)throw new ArgumentOutOfRangeException(nameof(f));
        var sheet=new Tile(act,f);
        sheet.Draw(key);
        return sheet.Bitmap();
    }

    sealed partial class Tile(int act,int f)
    {
        readonly char[,] pixels=new char[56,48];
        static Color Ink(char c)=>Color.FromArgb(unchecked((int)0xff000000) | (c switch {
            'k'=>0x302140,'n'=>0x42395f,'b'=>0x68739f,'h'=>0xb9c6e1,'w'=>0xfffbec,
            'd'=>0x3b4ab1,'s'=>0x5288ef,'i'=>0x72dffa,'a'=>0xb9fffd,
            'm'=>0x7c233f,'r'=>0xe44159,'p'=>0xff8993,'l'=>0xffced2,
            't'=>0x6b3540,'u'=>0xad5f3b,'c'=>0xd68a4f,'e'=>0xfbc586,
            'o'=>0xf88424,'g'=>0xffca39,'y'=>0xfff887,
            'v'=>0x763baf,'q'=>0xbe79ef,'j'=>0xf1baff,
            'f'=>0x1e5a5d,'z'=>0x249880,'x'=>0x76de87,'+'=>0xcff686,
            _=>throw new ArgumentOutOfRangeException(nameof(c))
        }));

        internal Bitmap Bitmap()
        {
            var pic=new Bitmap(112,96);
            for(int y=0;y<48;y++) for(int x=0;x<56;x++)
            {
                char code=pixels[x,y];
                if(code=='\0')continue;
                var fill=Ink(code);
                pic.SetPixel(2*x,2*y,fill);pic.SetPixel(2*x+1,2*y,fill);
                pic.SetPixel(2*x,2*y+1,fill);pic.SetPixel(2*x+1,2*y+1,fill);
            }
            return pic;
        }
        int At(int a,int b,int c,int d,int e,int end)=>f switch {0=>a,1=>b,2=>c,3=>d,4=>e,_=>end};
        int Hop=>At(1,0,-2,-1,0,0);
        void Dot(int x,int y,char c)=>pixels[28+x,32+y]=c;
        void Stamp(int x,int y,params string[] rows)
        {
            for(int i=0;i<rows.Length;i++)for(int j=0;j<rows[i].Length;j++)
                if(rows[i][j]!='.')Dot(x+j,y+i,rows[i][j]);
        }
        void Line(int x,int y,int a,int b,char c)
        {
            int n=Math.Max(Math.Abs(a-x),Math.Abs(b-y));
            if(n==0){Dot(x,y,c);return;}
            for(int i=0;i<=n;i++)Dot(x+(int)Math.Round(i*(a-x)/(double)n),y+(int)Math.Round(i*(b-y)/(double)n),c);
        }
        void Box(int x,int y,int width,int height,char c)
        {
            for(int j=0;j<height;j++)for(int i=0;i<width;i++)Dot(x+i,y+j,c);
        }
        void Gleam(int x,int y,char hue='y')
        {
            Dot(x,y,'w');Dot(x-1,y,hue);Dot(x+1,y,hue);Dot(x,y-1,hue);Dot(x,y+1,hue);
        }
        void Spark(int x,int y)
        {
            Stamp(x-3,y-3,"...o...","..ogo..","oogagoo",".gawag.","..gag..",".ggoag.","oo...oo");
        }
        void Heart(int x,int y)=>Stamp(x-3,y-3,".mm.mm.","mrpmrrm","mlppprm",".mrrrm.","..mrm..","...m...");
        void Bow(int x,int y)=>Stamp(x-4,y-2,"mm.....mm","mpmm.mmrm","mprmgmrpm","mmmrrrmmm","..mr.rm..");
        void Music(int x,int y,char color)
        {
            Stamp(x-2,y-4,"..kkk","..k.k","..k..","..k..","kkk..","kkk..");
            Line(x,y-4,x,y,color);Dot(x+1,y-3,color);Dot(x-1,y,color);
        }
        void Leaf(int x,int y)=>Stamp(x-2,y-2,"...ff",".ff+f","f+xxf","fxzf.","fff..");
        public void Draw(string key)
        {
            switch(key)
            {
                case "mushroom":Mushroom();break;
                case "shrine":Shrine();break;
                case "watch":Alarm();break;
                case "mochi":Mochi();break;
                case "chime":Chime();break;
                case "phone":Phone();break;
                case "moon":Moon();break;
                case "camera":Camera();break;
                case "pagoda":Pagoda();break;
                case "echo":Echo();break;
                case "boat":Boat();break;
                case "planet":Planet();break;
                default:
                    if(!DrawDawn(key) && !DrawDusk(key) && !DrawStars(key))
                        throw new ArgumentOutOfRangeException(nameof(key));
                    break;
            }
        }

        void Mushroom()
        {
            if(act==0)
            {
                int y=Hop;
                Stamp(-8,y-7,".....kkkkkk.....","...kksiaaaskk...","..ksaaaiiidssk..",
                    ".kswwiissssddsk.",".kswwissadwwddk.","ksiiisdssswwdddk","kssdddssssdddvdk",
                    "knnnnnnkkknnnnnk",".kkkkkeyyekkkkk.",".....kewwek.....",".....kewwek.....",
                    ".....keyyek.....","....keyyyyek....","....kkkkkkkk....");
                if(f>=1)Spark(At(0,6,9,9,10,12),At(0,-3,-6,-10,-13,-14));
                if(f>=2)Gleam(-8,-4-f,'i');
                if(f<3)Leaf(-7,5);
                return;
            }
            Stamp(-8,-6,".....kkkkkk.....",".....khaahk.....","....khiiiihk....",
                "...khwnnnnbhk...","..khwnvvvvvbhk..",".khwnvvqqvvvbhk.",".kwwnvqjjqvvbhk.",
                ".kahnvvvvvvvbhk.",".khinnvvvvvnbhk.",".khanbbbbbbnhhk.",".kbhhaaaaaahhbk.",
                "..kkbbbbbbbbkk..","....kkkkkkkk....");
            if(act==1)
            {
                int y=At(-10,-7,-4,-2,-1,0);
                Stamp(-4,y-3,"..ddddd..",".dswiisd.","dwwisddsd","ddddvdddd","...eyy...","...eye...");
                if(f>=3)Gleam(At(0,0,0,5,8,9),3-f);
            }
            else
            {
                Stamp(-4,-9,".kkkkkk.","kceeecck","kuccccuk",".kttttk.");
                Bow(-4,-5);Spark(0,Hop);
                if(f>=2)Stamp(5,2+Hop,"tttttt","twwwet","twuuet","twwwet","twuuet","teeeet","tttttt");
                Gleam(At(7,8,9,10,10,11),At(-5,-6,-7,-7,-9,-10));
            }
        }

        void Shrine()
        {
            if(act==2)
            {
                Stamp(-8,-3,".kkkkkkkkkkkkkk.","khaa+++++xxzzhhk","kwhhhhhhhhhhhwak",
                    ".kwwwwrmmrwwwhk.",".kwwhrwrrwrwwhk.","..khwwrmmrwwhk..",
                    "..khhwwwwwwhhk..","...kkhhhhhhkk...",".....kkkkkk.....");
                int x=At(5,4,3,1,0,0);
                Line(0,-2,x,-6,'f');Line(1,-2,x+1,-6,'x');
                if(f>=3)Gleam(-1,-8,'y');
                for(int i=0;i<5;i++)Dot(-5+((i+f)/2)%2,-6-i-f/3,'w');
                return;
            }
            void Slip(int x,int y,bool rest)
            {
                Box(x-4,y,9,13,'t');Box(x-3,y+1,7,11,'y');Line(x+3,y+1,x+3,y+11,'e');
                Stamp(x-3,y+2,rest ?
                    ["..mmm..","..m.m..","..mmm..","..m.m..","..mmm..",".......",".m.m.m.","m.mmm.m"] :
                    ["..m.m..",".m..m..","mm.mmmm",".m..m..",".m.mmm.",".m.mmm.",".mm.m.m",".m..m.."]);
            }
            if(act==0)
            {
                int y=At(-5,-8,-10,-13,-11,-12);Slip(0,y,false);
                Stamp(-7,-4,"kkkkkkkkkkkkkkk","kggggggggggggek","kprrrrrrrrrrrmk",
                    "kprrrrrrrrrrrmk","kprrggyyyggrrmk","kprrgeoooogrrmk","kprrggyyyggrrmk",
                    "kprrrrrrrrrrrmk","kprrrrrrrrrrrmk","kgeeeeeeeeeeguk","kkkkkkkkkkkkkkk");
            }
            else
            {
                Slip(-5,Hop-6,false);Slip(At(10,9,7,5,5,5),At(-11,-9,-6,-5,-6,-6),true);
                if(f>=3)Gleam(At(0,0,0,-9,-11,-12),1-f,'y');
            }
        }

        void Alarm()
        {
            int y=Hop;
            if(act==2)y=-3;
            Stamp(-10,y-9,"..kkkkk......kkkkk..",".krppprk....krppprk.","krrrmmmk.kk.kmmmrrrk",
                ".kkkkkkkkggkkkkkkkk.","....kmrpppprrmk.....","...krpwwwwwwpprk....","..krpwwewwewwhprk...",
                "..krwwwwwwwwwwhrk...","..kmewwwwwwwwherk...","..kmwwwwwwwwwwhrk...",
                "..kmewwwwwwwwwerk...","..kmhwwwwwwwwwhrk...","...kmhwewwewwhrk....",
                "....kmhhhwhhhrk.....",".....kmmrrmmmk......","....ktkkkkkkktk.....",
                "...kkk........kkk...");
            int minute=act switch { 0=>At(-3,-2,-1,0,1,2), 1=>At(-4,-2,3,0,0,0), _=>0 };
            int hour=act==0?-2:act==1?At(-2,0,1,3,3,3):3;
            Line(0,y,minute,y+(act==1?At(0,3,1,-3,-3,-3):-3),'n');
            Line(0,y,hour,y+(hour>=2?0:-2),'k');Dot(0,y,'m');
            if(act==1)
            {
                if(f<=3)Gleam(-6+5*f,y-9,'i');
                else Music(10,y-4-(f-4)*2,'g');
            }
            if(act==2)
            {
                int h=At(1,3,5,6,6,6);
                Box(-8,2,16,h+2,'k');Box(-7,3,14,h,'u');
                if(f>0)for(int i=-1;i<=1;i+=2)
                {
                    int x=i*3;
                    Stamp(x-3,h-2,".tttt.","teggct","tguect","tgegut","tccect",".tttt.");
                }
                if(f>=3)Heart(8,-5-f);
            }
        }

        void Mochi()
        {
            if(act==2)
            {
                Stamp(-8,Hop-5,".......ff.......",".....ffx+ff.....","...ffx++xxzff...",".ffx++xxxxxzzff.",
                    "f+xxxxxxxzzzzzzf","fxzzxxxxzzzzzzzf","fzxxzzxzzzxxxzzf","fzzzzxzzzxxxxxxf",
                    ".ffzzzzxxxxxxff.","...ffzzxxxxff...",".....ffffff.....");
                Line(-6,Hop-3,5,Hop+4,'e');Line(5,Hop-3,-6,Hop+4,'y');
                Bow(0,Hop);
                if(f>=2)Stamp(4,Hop-6,"tttttt","twwwwt","twmrwt","twrmwt","twwwwt","tttttt");
                if(f>=3)Heart(-7,-5-f);
                return;
            }
            Stamp(-11,3,".nnnnnnnnnnnnnnnnnnnn.","kwhhhhhhhhhhhhhhhhhhwk",".khaaaaaaaaaaaaaaahhk.","...kkkkkkkkkkkkkkkk...");
            int d=act==1?At(0,0,0,1,2,2):0;
            for(int s=-1;s<=1;s+=2)
            {
                int x=s*(d+3);
                Stamp(x-3,Hop-5,"..mmm..",".mlllm.","mlwwllm","mlpplpm","fpppppf","fzppzxf",".fxxzf.","..fff..");
                if(d>0)Stamp(x-s*2-1,Hop-3,".m.","mtm","mtm",".m.");
            }
            if(act==0)
            {
                Stamp(-1,Hop-4,"mllm","mlpm","pppp","pppp","xppz","zzzz","xffz");
                Gleam(At(8,8,7,5,4,4),At(-2,-4,-6,-8,-8,-7),'p');
            }
            else if(f<=3)
            {
                int y=-10+3*f;
                Line(-4,y+4,5,y-5,'d');Line(-3,y+4,6,y-5,'a');
                Gleam(1,y,'i');
            }
            else if(f==4) { Dot(0,1,'p');Dot(-1,-2,'l');Dot(2,-5,'r'); }
        }

        void Chime()
        {
            if(act==2)
            {
                Stamp(-7,1,"kkkkkkkkkkkkkkk","keeeeeeeeeeecck","ktuuuuuuuuuuutk",".kceccccccccuk.",
                    "..kecccccccuk..","..kccccccccuk..","...ktttttttk...","....kkkkkkk....");
                int h=At(0,1,3,5,6,6); Line(0,0,0,-h,'x');
                if(f>=2)Leaf(2,-2);
                if(f>=3)Stamp(-4,-h-3,"...ddd...",".ddsisd..","dsiaaisd.","diawgaaid",
                    ".siagais.","dsisaaidd",".ddsssd..","...ddd...");
                if(f<4)Stamp(-5,-12+f*3,".s.","sis","sws",".s.");
                if(f==5)Gleam(-7,-8,'i');
                return;
            }
            int x=At(0,1,2,0,-1,0);
            Line(0,-13,x,-6,'d');
            Stamp(x-7,-8,".....ddddd.....","...dsiiwiisd...","..dsiaaaaiisd..",".disawisaaiisd.",
                ".dsawssssaaisd.","diaaissdissaisd","dsaisdsssdssisd","daaaiaaaiaaaaid",".ddddddddddddd.");
            int tail=act==0 ? x:At(0,2,6,4,-3,0);
            Line(x,0,tail,3,act==0?'i':'g');Dot(tail,3,act==0?'w':'o');
            if(act==1)
            {
                Stamp(tail-2,4,"fffff","f+xzf","f+xzf","fxzzf","f+xxf","fffff");
                if(f>=2)Music(-8,-2-f,'g');
            }
            else Gleam(-8+f,-4-f,'a');
        }

        void Phone()
        {
            void Cup(int x,int y,bool left)
            {
                var str=left?"dsi":"mrp";
                string[] cup=["aaaaaaa","abwbbca",".abcca.",".abcca.",".abcca.",".abcca.","..aaa.."];
                for(int i=0;i<cup.Length;i++)for(int j=0;j<7;j++)
                {
                    char c=cup[i][j];
                    if(c!='.')Dot(x+j-3,y+i-3,c=='w'?'w':str[c-'a']);
                }
            }
            if(act==2)
            {
                Line(2,4,9,5,'y');Line(9,5,9,1,'r');Line(9,1,4,1,'y');
                Cup(0,Hop+2,false);
                Cup(0,At(-9,-7,-4,-3,-2,-2),true);
                if(f>=2)Heart(-5,-5-f);
            }
            else
            {
                int slack=act==0?At(1,3,5,4,3,2):At(5,3,1,0,0,0);
                Line(-8,3,0,3+slack,'y');Line(0,3+slack,9,3,'y');
                Cup(-8,Hop,true);
                if(act==0)Gleam(9,At(2,0,-1,1,3,3),'l');
                else
                {
                    Cup(9,-Hop,false);
                    if(f>=2)Music(-4+(f-2)*2,-2-Hop,'l');
                }
            }
        }

        void Moon()
        {
            int y=Hop;
            Stamp(-9,y-7,"......kkkkkk......","......khaahk......",".....kkwwwakk.....",
                "....kwnnnnnbhk....","...kwnvvvvvvbhk...","..kwnvvvvvvvvbhk..",
                "..khnvvvvvvvvbhk..",".khnvvqvvvvqvvbhk.",".khvvqqqqqqqqvvhk.",
                ".kbbqjjjjjjjjqsbk.","..kbqqjjjjjjqqbk..","...knbqqqqqqbnk...",
                "....knbbssbbnk....",".....kkkkkkkk.....");
            if(act==1 && f<=2)
                for(int i=f;i<=2;i++)Stamp(-5+i*4,y-8-(i-f)*3,".d.","did","dwd",".d.");
            if(act==0 || act==1 && f<3)
                Stamp(-4,y-3,"..yyy.",".ywy..","ywy...","yyy...","ygy..y",".ygoyy","..yy..");
            else
            {
                Stamp(-4,y-3,"..gggg..",".gyyyyg.","gywwyyyo","gywyyyyg","gyyyyyyg",".gyyyyg.","..gooo..");
                if(act==2)
                {
                    Stamp(-4,y-11,".tttttt.","tgeeeect","tcceccut",".tttttt.");
                    Line(-2,y,-1,y,'t');Line(1,y,2,y,'t');
                    if(f>0)Stamp(5,y-6-f,"hhhh","..h.",".h..","hhhh");
                }
            }
            if(act!=2 || f==0)Gleam(At(5,7,9,10,8,7),-1-f,'y');
        }

        void Camera()
        {
            if(act==2)
            {
                Stamp(-9,Hop-7,"kkkkkkkkkkkkkkkkkkk","kwwwwwwwwwwwwwwwwwk","kwssssssaassssssswk",
                    "kwssiaaaiaaaaiiidwk","kwssaaiiaaisssiidwk","kwssiawsssssffiaiwk","kwffiawaffzzzzfiwwk",
                    "kwxfiawiizxxxxzffwk","kwxxiawaazzzxxxxzwk","kwzxissaaizzzzzzfwk","kwdddddsssssssssswk","kwwwwwwwwwwwwwwwwwk",
                    "kwwwwwwwwwwwwwwwwwk","kwwwwwwwwwwwwwwwwwk","kkkkkkkkkkkkkkkkkkk");
                if(f>=1)
                {
                    for(int i=0;i<At(0,3,7,11,14,14);i++)
                    {
                        int x=i-6,y=Hop+2-i/2;
                        Line(x,y-2,x,y+2,'f');Line(x,y-1,x,y+1,'z');Dot(x,y-1,'x');
                        if(i%3==0)Dot(x,y,'+');
                    }
                }
                if(f>=4)Gleam(9,-f-2,'i');
                return;
            }
            int a=Hop;
            Stamp(-10,a-5,"...kkk.....kkkkk....","..krprk...kghgggk...",
                "kkkkkkkkkkkkkkkkkkkk","khwwwwwwwwwwwwwwwhhk","kfzzzzzkkkkkzzzzzxfk","kfzzzzknbhhnkzzzxxfk",
                "kfxxzknddaabnkzxxxfk","kxxxzknswwidnkxxxzzk","kxzzzkndissdnkzzzffk","kzzzzzknndnnkzzzzffk",
                "khhhhhbkkkkkbhhhhhhk","kkkkkkkkkkkkkkkkkkkk");
            if(act==0)
            {
                int h=At(0,1,2,4,5,5);
                Line(-6,a-4,-6,a-4-h,'x');
                if(f>=1)Leaf(-4,a-4-h);
                if(f>=3)Leaf(-9,a-3-h);
                if(f==5)Gleam(-1,-11,'y');
            }
            else
            {
                if(f<4)Spark(4,a-6);
                if(f is 1 or 2) {Gleam(10,a-8);Gleam(2,a-11);Gleam(11,a-2);}
                if(f>=3)Box(-6,7,12,f-2,'w');
            }
        }

        void Pagoda()
        {
            if(act==1)
            {
                int y=Hop;
                Stamp(-10,y-11,".........o.........","........ogo........",".........y.........",
                    ".......ttgtt.......",".....ttgyyygtt.....","....toooogoooot....","......tguwugt......",
                    "....ttggywyggtt....","..tggyyygggyyyggt..",".tooooooogooooooot.",".....ugygggygu.....",
                    ".....tgugggugt.....","...ttggywywyggtt...","tggyyyygggggyyyyggt",
                    "tuuuuuuuuuuuuuuuuut","....ugggmmmgggu....","....ugggmpmgggu....",
                    "...tgeeeugueeegt...","..ttttttttttttttt..");
                Gleam(At(-8,-5,0,4,7,8),At(-5,-8,-11,-8,-6,-5),'y');
                return;
            }
            int delta=act==0?At(0,-3,-5,-2,2,4):0;
            for(int side=-1;side<=1;side+=2)
            {
                int x=side*6;
                int tx=x+delta-side*4;
                Line(x,6,x,-2,'n');Line(x+1,6,x+1,-2,'h');
                Line(x,-2,tx,-7,'b');Line(x+1,-2,tx+1,-7,'w');
                Box(x-1,2,4,5,'t');Box(x,2,2,4,'c');
            }
            if(act==0)
            {
                Gleam(At(1,-4,-6,-4,2,6),-10,'i');
                Line(-8,8,7,8,'b');Line(6,7,8,8,'h');
            }
            else
            {
                int d=At(3,1,-2,-3,-1,0);
                Line(-6+d,-4,6+d,-4,'r');Line(d,-4,d,2,'r');
                Stamp(d-4,-1,"...ttt...","..tooot..",".toygggt.","tgyyyggot","tggguugot",
                    "ttttttttt",".tgguggt.","..ttutt..","....t....");
                if(f is >=1 and <=4)Music(9,-f,'y');
            }
        }

        void Echo()
        {
            int y=Hop;
            Stamp(-7,y-8,"....mmmmmmm....","..mmlllllllmm..",".mlwwwwwwwwwlm.",
                ".mwwwwwwwwwwwm.","mwwwwwwwwwwwwwm","mlwwwwwwwwwwwlm","mllwppwwwppwllm",
                "mllwppwwwppwllm",".mlwwwwwwwwwlm.",".mllwwwwwwwllm.","..mlwwwwwwwlm..",
                "...mlwwwwwlm...","....mlllllm....",".....mmmmm.....");
            if(act==0)
            {
                int b=f==2?0:2;
                Line(-3,y-4,-3,y-4+b,'n');Line(3,y-4,3,y-4+b,'n');
                Gleam(-8-f/3,-6+f,'l');
            }
            else
            {
                for(int i=-1;i<=1;i+=2)
                {
                    Line(3*i-1,y-4,3*i+1,y-4,'n');
                    Dot(3*i-2,y-3,'n');Dot(3*i+2,y-3,'n');
                    if(act==1)
                    {
                        int x=i*At(7,9,11,8,11,12);
                        Line(x,y-4,x,y,'g');Dot(x-i,y-5,'y');Dot(x-i,y+1,'y');
                    }
                }
                if(f>=2 || act==2) Stamp(-2,y,"m...m",".mrm.","..m..");
                if(act==2)
                {
                    Music(10,-5+At(2,1,0,-1,-2,-3),'p');
                    if(f>=2)Heart(-8,-f-3);
                }
            }
        }

        void Boat()
        {
            int y=Hop;
            bool inverted=act==1 && f is >=2 and <=4;
            int k=inverted?-1:1;
            void Stripe(int x,int v,int z,int u,char c)=>Line(x,y+k*v,z,y+k*u,c);
            if(act!=0)
            {
                Stripe(-11,6,-6,6,'i');Stripe(-6,6,-4,5,'i');Stripe(-4,5,4,6,'a');
                Stripe(6,6,10,6,'s');
            }
            if(act==1 && f==1)
            {
                Box(-8,y-2,17,4,'n');Box(-8,y-1,16,2,'w');
                return;
            }
            for(int r=0;r<5;r++)Stripe(r-10,r,10-r,r,r==4?'b':'w');
            Stripe(-10,0,-5,4,'b');Stripe(10,0,5,4,'b');
            Stripe(0,-4,-5,4,'h');Stripe(0,-4,5,4,'n');
            for(int r=0;r<4;r++)Stripe(-r,-3+r,r,-3+r,'h');
            Stripe(-1,0,-1,-8,'n');
            int flag=act==0?At(1,3,4,6,7,7):7;
            for(int j=0;j<flag;j++)Stripe(j,-8,j,-4-j/2,j==0?'m':'r');
            Stripe(0,-8,flag-1,-8,'p');
            if(act==0){if(f>2)Gleam(8,-7+(f-3)*2);}
            else if(act==1)
            {
                if(f is >=2 and <=4)Stamp(1+f,-10,"..wwww..",".wwwwww.","whhwwhhw","..hhhh..");
                else Gleam(-10,y-2,'i');
            }
            else
            {
                Spark(5,At(-9,-8,-6,-4,-3,-3));
                if(f>=2)Gleam(-7,2-f);
                if(f>=3)Gleam(1+f,1);
            }
        }

        void Planet()
        {
            int y=Hop;
            if(act==2)
            {
                Line(-4,-4,-4,-9,'o');Line(-4,-9,4,-9,'g');Line(4,-9,4,-4,'o');
                for(int i=-1;i<=1;i++)Line(i*2,7,i*9,10,i==0?'v':'b');
            }
            Stamp(-4,y-6,".ttttttt.","tgeeeeegt",".tgggggt.",".tyyryyt.",".tyroryt.",
                ".tgroogt.",".tgowogt.",".tgyyygt.",".tgyyygt.","tgggggggt",".ttttttt.");
            Line(-2,y+5,2,y+5,'o');
            void Orb(int i,char hi,char mid,char lo)
            {
                ReadOnlySpan<int> orbitX=[-9,-8,-5,0,6,9,9,8,5,0,-6,-9];
                ReadOnlySpan<int> orbitY=[2,-2,-5,-7,-6,-3,1,4,6,7,6,4];
                int j=(i*4+f+2*act)%12;
                int x=orbitX[j],v=orbitY[j];
                Box(x-2,v-1,5,3,lo);Box(x-1,v-2,3,5,lo);
                Box(x-1,v-1,3,3,mid);Dot(x-1,v-1,'w');Dot(x,v-1,hi);Dot(x-1,v,hi);
            }
            Orb(0,'i','s','d');
            if(act>0)
            {
                if(act==2 || f>=1)Orb(1,'l','p','m');
                if(act==2 || f>=2)Orb(2,'j','q','v');
            }
            else if(f>=2)Gleam(-9,-f);
        }
    }
}
