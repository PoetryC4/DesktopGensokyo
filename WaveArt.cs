using System.Drawing.Imaging;
using System.Numerics;

// Authored on the same two-screen-pixel grid as the visitors. Every moving
// piece has discrete cels. No interpolation between faces, wings or pages.
internal static partial class WaveArt
{
    const int Ink=0x352641, Ivory=0xfff7e6, Mint=0x82efd8, Peach=0xffe2cd;
    static Color Rgb(int rgb, int alpha=255) => Color.FromArgb(alpha,rgb>>16,(rgb>>8)&255,rgb&255);
    static readonly Dictionary<(MobKind Kind,int Phase,bool Firing,bool Flash,bool Flip,bool Crossing),Bitmap> figures=[];
    static readonly Dictionary<(MobKind,int),Bitmap> bursts=[];
    static readonly Dictionary<(int,int),Bitmap> friendly=[];
    static readonly Dictionary<(MobKind,int),Bitmap> seals=[];

    // Local, centred pixel stamps. Outline the joined silhouette only once
    // so the wing roots, sleeves and feet never have doubled borders.
    sealed class Cel
    {
        const int R=17, N=R*2+1;
        readonly int[,] pixels=new int[N,N];
        public void P(int x,int y,int rgb) => pixels[x+R,y+R]=rgb;
        public void Rows(int x,int y,string[] lines,Func<char,int> color)
        {
            foreach(var row in lines)
            {
                for(int i=0;i<row.Length;i++)
                    if(row[i]!='.') P(x+i,y,color(row[i]));
                y++;
            }
        }
        public Bitmap Bake(bool flip=false,bool flash=false,int opacity=255)
        {
            var image=new Bitmap(2*N,2*N,PixelFormat.Format32bppPArgb);
            for(int i=1;i<N-1;i++)
            for(int j=1;j<N-1;j++)
            {
                int rgb=pixels[i,j];
                if(rgb==0)
                {
                    if((pixels[i-1,j]|pixels[i+1,j]|pixels[i,j-1]|pixels[i,j+1])==0)continue;
                    rgb=Ink;
                }
                else if(flash && rgb!=Ink)
                    rgb=((rgb&0xfcfcfc)>>2)+0xbeb7b3;
                var color=Rgb(rgb,opacity);
                int x=(flip?N-1-i:i)*2,y=j*2;
                image.SetPixel(x,y,color);
                image.SetPixel(x+1,y,color);
                image.SetPixel(x,y+1,color);
                image.SetPixel(x+1,y+1,color);
            }
            return image;
        }
    }

    // The three large fliers share silver hair, dark bodices and red
    // butterfly wings. The two star formations carry different ribbon gems.
    static void Fairy(Cel c,MobKind kind,int f,bool fire)
    {
        bool small=kind==MobKind.Fairy, sun=kind==MobKind.Sunflower;
        int gem=kind switch { MobKind.BlueFairy=>0x5bbeff,MobKind.RedFairy=>0xff546f,_=>0xffb026 };
        int wing=f==3?1:f;
        string[] fan=wing switch
        {
            0=>[
                "ddddd.......",
                "dRrrrdd.....",
                ".rLddrrdd...",
                ".drrrdrRrd..",
                "..drrrdrRrd.",
                "..dRddrrdrrd",
                "...drRrrdrdd",
                "....ddrrrd..",
                "......drdr..",
                ".....drRRd..",
                "....dRrdrd..",
                "....drdrd...",
                ".....drd....",
                ".....d......"
            ],
            1=>[
                "ddddd......",
                ".rRrrdd....",
                ".dLrrdrdd..",
                "..drrrdRrd.",
                "...drRrrdrd",
                ".....ddddrd",
                "....drRrrd.",
                "...dRrddrd.",
                "...drdrdd..",
                "...drrd....",
                "...dd......"
            ],
            _=>[
                "dddddd...",
                "dRrdrRdd.",
                ".dLrrdrdd",
                "..drRrdd.",
                "....drd..",
                "..drRrd..",
                ".dRrdrd..",
                ".drdrd...",
                ".drdd....",
                ".d......."
            ]
        };
        if(small) fan=wing switch
        {
            0=>["dd......","dRrd....",".rLrd...",".drRrd..","..drddd.","...drdd.","..dRrd..","..drd..."],
            1=>["ddd....","dRLrd..",".drRrd.","..ddrdd",".drRrd.",".drd..."],
            _=>["dddd..","dRLrdd",".dddd.",".dRrd.","..dd.."]
        };
        int wx=fan[0].Length+(small?1:2), wy=(small?-6:-10)+wing*(small?2:3);
        for(int y=0;y<fan.Length;y++)
        for(int x=0;x<fan[y].Length;x++)
        {
            char ch=fan[y][x];
            if(ch=='.')continue;
            int rgb=ch switch
            {
                'd'=>small?0x58438a:0x732246, 'r'=>small?0x9261d2:0xc32c47,
                'R'=>small?0xe499f8:0xff5f66, _=>0xffdfc7
            };
            c.P(x-wx,wy+y,rgb);c.P(wx-x,wy+y,rgb);
        }
        int Skin(char ch)=>ch switch
        {
            'x'=>Ink,'s'=>Peach,'p'=>0xfc9d96,'w'=>Ivory,'b'=>0xb0abc9,'g'=>gem,
            'h'=>small?0xde436c:0xd6d9f2,'H'=>small?0xff91a1:0xfffdfa,'a'=>small?0x862c53:0x78749d,
            'd'=>small?0x235067:0x332a43,'l'=>small?0x49b79d:0x625975,'e'=>small?0x16998a:0x7a5ba9,
            _=>throw new InvalidOperationException("Fairy pigment "+ch)
        };
        if(small)
        {
            c.Rows(-4,-7,[
                "..ahhha..",
                ".ahHHhha.",
                "ahHhhhhhh",
                "ahhhaaaha",
                "ahxxssxxa",
                ".hxesexsh",
                ".apssspa.",
                "..axbbxa.",
                "..wlglw..",
                ".swldlws.",
                "..dldld..",
                ".dldlldd.",
                "wbwwbwwbw",
                "..b...b..",
                "..x...x.."
            ],Skin);
            if(fire) c.Rows(-2,1,["swwws",".sgs."],Skin);
            return;
        }

        // The bow, fringe and feet move on held poses; the eyes do not smear.
        int lift=f==2?-1:0;
        c.Rows(-6,-10+lift,[
            "....ahhhha...",
            "..ahHHHHhha..",
            ".ahHHhhhHhha.",
            ".ahhhahhhhhh.",
            "ahhahsahhahha",
            "ahaxxspsxxaha",
            "ahaxwssswxaha",
            "ahaxesssexaha",
            ".ahppsssppha.",
            ".aahasssahaa.",
            ".ahadwbwddha.",
            ".aadwgggwdha.",
            "..wldxgxdww..",
            "..bbddlddbb..",
            "...ddlbldd...",
            "..dlldbddld..",
            ".ddlddwbddld.",
            ".dlddbwwbdld.",
            "dddbbwwwwbddd",
            "bwbwwbwwbwwbw"
        ],Skin);
        c.Rows(-3,10+lift,f<=1?[".b...b.",".p...p.",".xx...x"]:["..b.b..","..p.p..",".xx.xx."],Skin);
        if(sun)
        {
            c.Rows(-6,-12+lift,["..g.g..","g.ggg.g",".gdddg.","ggdldgg",".gdddg.","g.ggg.g","..g.g.."],Skin);
            c.P(-5,-10+lift,0xffec71);c.P(-3,-11+lift,0xffec71);
        }
        else c.Rows(-5,-11+lift,["gg...gg",".ggwgg.",".dgxgd."],Skin);
        if(fire)
        {
            c.Rows(-8,lift,["ssww.........wwss",".bwwb.......bwwb.","...bd.......db..."],Skin);
            c.P(-9,lift-1,gem);c.P(9,lift-1,gem);
            c.P(-9,lift-2,Ivory);c.P(9,lift-2,Ivory);
        }
        else c.Rows(-6,lift+2,[".ww.......ww.",".bw.......wb.","ss.........ss"],Skin);
    }

    static void Book(Cel c,bool red,int f,bool fire)
    {
        int Pigment(char ch)=>ch switch
        {
            'x'=>Ink,'o'=>0x9c593c,'g'=>0xf6b748,'G'=>0xffeb96,'w'=>Ivory,'t'=>0xdfb68b,
            's'=>0xa3827b,'r'=>red?0xb0264a:0x20645c,'d'=>red?0x571538:0x153946,
            'L'=>red?0xfd5564:0x38be92,'A'=>red?0xffada3:0x95ffba,
            _=>throw new InvalidOperationException("Book pigment "+ch)
        };
        c.Rows(-8,-9,[
            "..ggggggggggggggg",
            ".gtwwwwwwwwwwwttx",
            "gGtttttttttttttxt",
            "gggGgrrrrrrrgGgdt",
            "gLxggoooooooggxdt",
            "grxgorrdddrrogxdt",
            "grxorrddgddrroxdt",
            "grxorddgxgddroxdt",
            "gGxordgxAxgdroxdt",
            "grxorgxAwAxgroxdt",
            "grxordgxAxgdroxdt",
            "grxorddgxgddroxdt",
            "grxorrddgddrroxdt",
            "grxgorrdddrrogxdt",
            "gLxggoooooooggxdt",
            "gggGgrrrrrrrgGgdx",
            ".ooddddddddddddx."
        ],Pigment);
        c.Rows(2,8, f<2?["rLr","rLr","r.r"]:["rLr",".rLr",".r.r"],Pigment);
        if(!fire) { c.P(f+4,-6,Ivory); return; }
        // Unfurl outwards while keeping the centre crease at the shot origin.
        c.Rows(-12,-6,[
            ".ogggoooo.......oooogggo.",
            "ogwwwwwwwtttstttwwwwwwwgo",
            "grwgtttwwwwtswwwwtttttwrg",
            "grwtwwwttwwtswwttwwwttwrg",
            "grwwttwwwwttsttwwwttwwwrg",
            "grwwwwgwwwttsttwwgwwwwwrg",
            "grwwwgAgwwttsttwgAgwwwwrg",
            "grwwwwgwwwttsttwwgwwwwwrg",
            "grwtwwwwttwtstwttwwwttwrg",
            "grwwttttwwwtswwwwttttwwrg",
            "grwttwwwttwtstwttwwwwtwrg",
            "grwtggttttttstttttggttwrg",
            "ggggggoooootstooooogggggg",
            ".ddddddddddogodddddddddd."
        ],Pigment);
        c.Rows(-1,6,["oGo","rLr","rLr","r.r"],Pigment);
        int x=f switch {0=>5,1=>2,2=>-3,_=>-8};
        // One fresh leaf crosses the gutter in four distinct drawings.
        for(int j=0;j<10;j++)
        {
            int y=j-7;
            int edge=x-j*x/16;
            for(int a=Math.Min(0,edge);a<=Math.Max(0,edge);a++)
                c.P(a,y,a==edge?0xca8555:(j%3==0 && Math.Abs(a)>1?0xffcc7d:0xfffde6));
        }
    }

    static void Wisp(Cel c,int f,bool crossing,bool fire)
    {
        bool red=crossing && !fire, purple=crossing && fire;
        int Light(char a)=>a switch
        {
            'd'=>red?0xc34376:(purple?0x7763dd:0x4a79c6),
            'm'=>red?0xff96bc:(purple?0xc3a2ff:0x88c9ff),
            'l'=>red?0xffd5cd:(purple?0xe8d4ff:0xc1eeff),
            _=>0xfffdfb
        };
        string[] plume=f switch
        {
            0=>["...m....","..md....","..lm....","...ll...","...llm..","....wlm.","...lwlm."],
            1=>[".....m..","........","...ld...","..lwl...","..mwl...","..llwl..","...lwwm."],
            2=>["....l...","......m.",".....dl.","....ll..","...mwl..","..mlwl..",".mlwwl.."],
            _=>[".m......","...l....","....m...","....ll..","..dmlw..","..mlwl..","..lwwlm."]
        };
        c.Rows(-4,-12,plume,Light);
        c.Rows(-6,-5,[
            "...dmlllmd...",
            "..dmllwwlmd..",
            ".dmllwwwwlmd.",
            "dmllwwwwwwlmd",
            "dmlwwwwwwwlmd",
            "dmlwwwwwwwlmd",
            ".dmlwwwwwlmd.",
            "..dmllwwlmd..",
            "...dmmllmd...",
            "....ddddd...."
        ],Light);
    }

    static void Fur(Cel c,int f,bool fire)
    {
        int Pigment(char a)=>a switch
        {
            'x'=>Ink,'p'=>0x64577e,'l'=>0xa599c9,'w'=>0xe4e6ff,'s'=>Ivory,'g'=>0xffc854,
            _=>fire?0xff3e60:0x97edff
        };
        c.Rows(-7,-6,[
            "...w..ss...w...",
            "..swlwwwwlws...",
            ".swwwwsswwwww..",
            "wwllssssssllww.",
            ".wlpxxxxxxplw..",
            "wwpxrrxxrrxplww",
            ".wlxrrxxrrxlww.",
            "wwlpxxxxxxplww.",
            ".llwwsswwwlll..",
            ".wplwwwwllplw..",
            "..lppllllpp....",
            "....pllpl......"
        ],Pigment);
        int lift=f==1?-2:f==3?1:0;
        c.Rows(-11,-3+lift,["s...","wsl.",".www","..ll"],Pigment);
        c.Rows(7,-3+lift,["...s",".lsw","www.","ll.."],Pigment);
        if(fire)c.Rows(-1,4,[".g.","gsg",".g."],Pigment);
    }

    // The auxiliary laser seals have no book. Leave the eye open until
    // ignition and counter-rotate a second set of points inside the seal.
    static void Glyph(Cel c,int phase,bool fire)
    {
        for(int i=0;i<8;i++)
        {
            float a=i*MathF.PI/4-phase*MathF.PI/16;
            int r=i%2==0?11:8;
            int x=(int)MathF.Round(r*MathF.Cos(a)),y=(int)MathF.Round(r*MathF.Sin(a));
            for(int j=-2;j<=2;j++)
            {
                c.P(x,y+j,0x7872ef);
                c.P(x+j,y,0xb8bbff);
            }
            c.P(x,y,Ivory);
        }
        int inner=fire?8:4;
        for(int y=-inner;y<=inner;y++)
        for(int x=-inner;x<=inner;x++)
        {
            int d=x*x+y*y;
            if(d<=inner*inner && d>(inner-2)*(inner-2))c.P(x,y,0x9b9aff);
            if(fire && d<=(inner-2)*(inner-2))c.P(x,y,d<28?0xffffff:0xe0e9ff);
        }
    }

    static Bitmap MakeMob(MobKind kind,int f,bool fire,bool hit,bool flip,bool crossing)
    {
        var c=new Cel();
        switch(kind)
        {
            case MobKind.Glyph: Glyph(c,f,fire); break;
            case MobKind.GreenBook:
            case MobKind.RedBook: Book(c,kind==MobKind.RedBook,f,fire); break;
            case MobKind.Spirit: Wisp(c,f,crossing,fire); break;
            case MobKind.Fur: Fur(c,f,fire); break;
            default: Fairy(c,kind,f,fire); break;
        }
        return c.Bake(flip,hit);
    }

    // Cold, hollow mint trails always travel with friendly fire. Their
    // contrast stays below the solid bright hostile projectiles.
    static Bitmap Friendly(int owner,int turn)
    {
        string[] mask=owner switch
        {
            0=>[
                "rrrrrrrrrrrrr",
                "rwwwrrwwwrwwr",
                "rwrwrwrrrrrwr",
                "rwrrrwrwwrwwr",
                "rwrwrwrrrrrwr",
                "rwwwrrwwwrwwr",
                "rrrrrrrrrrrrr"
            ],
            1=>[
                "....................tt..",
                "........tttgggggggggWWg.",
                "ttttttttwwwwwwwwwwwwwwww",
                "........tttgggggggggWWg.",
                "....................tt.."
            ],
            8=>[
                "....g..........",
                "....g..WWWW....",
                "ggbggwwwwwwwwwW",
                "....gbbbbbbb...",
                "....g.........."
            ],
            13=>[
                ".rr...rr.",
                ".grrrrg..",
                "gggGGggg.",
                "gggggggg.",
                "ggxssxgg.",
                ".gssssg..",
                ".wrrrw...",
                ".wbbbw...",
                "sbbwbbs..",
                "wbwwwbw..",
                ".s...s..."
            ],
            18=>[
                "tt.......",
                "..tt.....",
                "....W....",
                "....tW...",
                ".....tW..",
                ".....tww.",
                ".....tww.",
                "......tww",
                ".....tww.",
                ".....tww.",
                ".....tW..",
                "....tW...",
                "....W....",
                "..tt.....",
                "tt......."
            ],
            _=>["......W...", "....WttW..", "..Wtt.wtW.", "ttt...wwtt", "..Wtt.wtW.", "....WttW..", "......W..."]
        };
        // Quantise orientation before sampling to retain a hard pixel edge.
        var c=new Cel();
        float a=turn*MathF.Tau/16,cos=MathF.Cos(a),sin=MathF.Sin(a);
        for(int y=-14;y<=14;y++)
        for(int x=-14;x<=14;x++)
        {
            int v=(int)MathF.Round(y*cos-x*sin)+mask.Length/2;
            if((uint)v>=(uint)mask.Length) continue;
            int u=(int)MathF.Round(x*cos+y*sin)+mask[v].Length/2;
            if((uint)u>=(uint)mask[v].Length || mask[v][u]=='.') continue;
            c.P(x,y,mask[v][u] switch
            {
                'r'=>0xd4435a,'b'=>0x6173af,'s'=>Peach,'w'=>Ivory,'g'=>0xfabb47,
                'G'=>0xfff599,'W'=>0xc6fff3,'x'=>Ink,_=>Mint
            });
        }
        return c.Bake(opacity:203);
    }

    static Bitmap Seal(MobKind kind,int f)
    {
        var img=new Bitmap(96,96,PixelFormat.Format32bppPArgb);
        using var g=Graphics.FromImage(img);
        bool glyph=kind==MobKind.Glyph;
        if(glyph)
        {
            using var halo=new SolidBrush(Rgb(0x7862ff,32));
            for(int r=38;r>=18;r-=5)g.FillEllipse(halo,48-r,48-r,2*r,2*r);
        }
        int tint=kind switch { MobKind.GreenBook=>0x81ffd2, MobKind.RedBook=>0xff888d, _=>0xc0baff };
        using var circle=new Pen(Rgb(tint,170),1);
        using var ray=new Pen(Rgb(glyph?0xc8dcff:0xffdfcd,155),1);
        using var light=new SolidBrush(Rgb(0xffedc4,195));
        using var shadow=new Pen(Rgb(Ink,102),3);
        g.DrawEllipse(shadow,5,5,86,86);
        g.DrawEllipse(circle,5,5,86,86);
        g.DrawEllipse(ray,8,8,80,80);
        g.DrawEllipse(ray,17,17,62,62);
        Span<Point> pts=stackalloc Point[4];
        for(int i=0;i<2;i++)
        {
            for(int j=0;j<4;j++)
            {
                float a=j*MathF.PI/2+i*MathF.PI/4+f*MathF.PI/32;
                var p=pts[j]=new(48+(int)MathF.Round(40*MathF.Cos(a)),48+(int)MathF.Round(40*MathF.Sin(a)));
                g.FillRectangle(light,p.X-1,p.Y-1,3,3);
            }
            g.DrawPolygon(ray,pts);
        }
        return img;
    }

    static Bitmap Burst(MobKind kind,int age)
    {
        bool book=kind is MobKind.RedBook or MobKind.GreenBook;
        int tint=kind switch
        {
            MobKind.GreenBook=>0x91ffcc,MobKind.RedBook or MobKind.Glyph=>0xff8880,
            MobKind.Spirit=>0xb7d6ff,MobKind.Fairy=>0xff9fdf,_=>0xffcb67
        };
        var c=new Cel();
        if(age<3)
        {
            for(int i=-4;i<=4;i++)
            {
                int size=(4-Math.Abs(i))*(3-age)/3;
                for(int j=-size;j<=size;j++) c.P(i,j,Math.Abs(i)+Math.Abs(j)<3?Ivory:tint);
            }
        }
        // Unbound pages from the grimoires, flecks of light from the others.
        for(int j=0;j<8;j++)
        {
            float a=j*MathF.PI/4+.13f*age;
            float r=4+age*(j%2==0?2.1f:1.5f);
            int x=(int)MathF.Round(r*MathF.Cos(a)),y=(int)MathF.Round(r*MathF.Sin(a));
            c.P(x,y,Ivory);
            if(age>3 && j%2==1)continue;
            c.P(x+1,y,tint);c.P(x,y+1,tint);
            if(book && (j&1)==0){ c.P(x+1,y+1,Ivory);c.P(x+age%2,y-1,0xffce75); }
            else { c.P(x-1,y,tint);c.P(x,y-1,tint); }
        }
        return c.Bake(opacity:Math.Max(38,245-40*age));
    }

    static void Print(Graphics g,Bitmap image,Vector2 p)
    {
        int x=(int)MathF.Round(p.X)-image.Width/2, y=(int)MathF.Round(p.Y)-image.Height/2;
        g.DrawImage(image,new Rectangle(x,y,image.Width,image.Height),0,0,image.Width,image.Height,GraphicsUnit.Pixel);
    }

    internal static void Draw(Graphics g,PlayField f)
    {
        if(f.IsNight){NightEffects(g,f);NightExit(g,f);}
        if(f.Volley.Count==0 && f.Mobs.Count==0 && f.Bursts.Count==0) return;
        using var wake=new Pen(Rgb(Mint,100),2);
        foreach(var shot in f.Volley)
        {
            int owner=shot.Owner is 0 or 1 or 8 or 13 or 18?shot.Owner:-1;
            int heading=owner==13?0:(int)MathF.Round(8*MathF.Atan2(shot.Delta.Y,shot.Delta.X)/MathF.PI)&15;
            if(!friendly.TryGetValue((owner,heading),out var sprite))
                friendly[(owner,heading)]=sprite=Friendly(owner,heading);
            if(shot.Delta.LengthSquared()>1)
            {
                var back=shot.Pos-Vector2.Normalize(shot.Delta)*MathF.Min(42,shot.Delta.Length()+8);
                g.DrawLine(wake,shot.Pos.X,shot.Pos.Y,back.X,back.Y);
            }
            Print(g,sprite,shot.Pos);
        }
        if(f.IsWorld && f.CurrentWave.Kind==WaveKind.Clea)DrawCleaThreads(g,f);
        foreach(var mob in f.Mobs)
        {
            if(mob.Night is {} pose)
            {
                if(mob.Kind==MobKind.Simon)DrawSimonBlades(g,f,held:false);
                if(mob.Kind!=MobKind.Nightlord)DrawNight(g,f,mob.Kind,mob.Pos,pose,false);
                if(mob.Kind==MobKind.Simon)DrawSimonBlades(g,f,held:true);
                continue;
            }
            bool book=mob.Kind is MobKind.RedBook or MobKind.GreenBook or MobKind.Glyph;
            if(book)
            {
                var ring=(mob.Kind,Phase:(f.Tick+mob.Key)&7);
                if(!seals.TryGetValue(ring,out var seal))
                    seals[ring]=seal=Seal(ring.Kind,ring.Phase);
                Print(g,seal,mob.Pos);
            }
            int phase=(mob.Age/2+mob.Key)&3;
            bool flip=!book && mob.Delta.X<0;
            bool crossing=mob.Kind==MobKind.Spirit && f.CurrentWave.Kind==WaveKind.Crossing;
            // Once a crossing spirit has begun its firing run, hold the
            // lavender rim between shots instead of strobing pink.
            bool cast=mob.Firing || (crossing && mob.Age>=7);
            var key=(mob.Kind,phase,cast,mob.Flash,flip,crossing);
            if(!figures.TryGetValue(key,out var sprite))
                figures[key]=sprite=MakeMob(mob.Kind,phase,cast,mob.Flash,flip,crossing);
            Print(g,sprite,mob.Pos);
        }
        foreach(var b in f.Bursts)
        {
            var key=(b.Kind,b.Age);
            if(!bursts.TryGetValue(key,out var image))
                bursts[key]=image=Burst(b.Kind,b.Age);
            Print(g,image,b.Pos);
        }
    }
}
