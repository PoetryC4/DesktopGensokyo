// Pixel masters, indexed in logical pixels. The desktop only loads the exported PNGs.
// The user's broom reference has a 3x grid; its actual ink occupies 31 x 42 cells.
// Keep the reference colours and head silhouette intact. No resampling between poses.
static class PixelArt
{
    const string Keys = ".RhbdnWrgtCskpwoBlDSXYyG" + "aAjJufFmMHqTLzZcvV";
    static readonly int[] Palette = [
        0,0xec4a36,0x6b779a,0xdfcba8,0x4e5772,0x343f4f,0xcfd6de,0xaa0000,
        0x858599,0xb09165,0xcb251b,0xffe6de,0x8e6853,0xffb39c,0xffffff,0xca594b,
        0x072144,0x8e9abc,0x670404,0xe8877c,0x1a1a1a,0xfcec34,0xd4cd0a,0xaab6c5,
        0xffd554,0xffee98,0xe69a38,0x96502f,0xfff6bd,0x242338,0x35344a,0x4e526b,
        0x727790,0x492e3d,0x9c662d,0xc18944,0x865232,0x4a969e,0x91e2d3,0x88edff,
        0xe18447,0xffb866
    ];

    // Broom pose from the supplied screenshot. The same face is used throughout.
    static readonly string[] Reference = [
        "........gCCC............CCCg........",
        ".......WrRRRCC..rrrr..CCRRRrW.......",
        ".......grRRRRRCrRRRRrCRRRRRrg.......",
        ".......WrRRRRCddddddddCRRRRrW.......",
        ".......grRRRddhhhhhhhhddCRRrg.......",
        ".......WrRRdhhhhhhhhhhhhdRRrW.......",
        ".......grRdhlhhdhhhdhhhlhdRrg.......",
        "........WRdhhldlhhhldllhhdRW........",
        ".........dhhhhdhlllhdhhhhhd.........",
        "........rdhhhhdhhhhhdhhhhhdr........",
        ".......rrdhhhhndhhhdndhhhhdrr.......",
        "...b...rnhdhndnnhhhdSndhhdhnr.......",
        "...kb.rRnhnWgnnSdhhdpSngWnhnRr......",
        "....kbrRndnRrXXnpddpnXXrRndnRrW.....",
        "....ktrRndnRrXlhspdshlXrRndnRrg.....",
        ".....kbrndnRrGnXsspsXnGrRndnrrW.....",
        "......kbndnRrWRhsssshRWrRndnWg......",
        ".......kbnnWgSwwsssswwSgWnn.........",
        ".......ktn.nBBpsssssspBBn.n.........",
        "........kb.nnBBoSppSoBBnn...........",
        ".........kb.nBBWgoogWBBn............",
        "..........kb.opRWRRWRo..............",
        "..........ktWwwgRYYRRpo.............",
        "..........gsSowWRYYRRWWg............",
        "..........gssbWgryyr.Wwg............",
        "..........gsspbRCCCRWwwg............",
        "..........gppktRCRWWwwwg............",
        "...........ggRkbRpssWwWg............",
        "............rRRkbossWwWg............",
        "...........DRRRRkossgWgRD...........",
        "...........DRRRRktopgWRRD...........",
        "..........DCRRRRRkbWWgRRCD..........",
        "..........DRRRRRRRkbWRRRRD..........",
        "..........DRRCRRRCRkbtCRRD..........",
        "..........WDCCRRRCRRkbkbtg..........",
        "...........gWCCRCCCRRkbbbbbt........",
        ".............gWgWgWgWttbbbbbbbbbbt..",
        "...............oSooSoktbbbbbbttt....",
        "...............gW..Wg.ktbbbbbbbb....",
        "...............hhddhh..ktbbbtbbtt...",
        "...............nhnnhn...kttbbtt.....",
        "...............Bn..nB....ktttbbbb...",
        "...........................kkttt....",
    ];

    public static Bitmap Paint(bool marisa, Pose pose, int frame) => pose switch
    {
        Pose.Sit when frame==0 => new Cel(marisa, Pose.Stand, 0).Bake(),
        Pose.Walk => new Cel(marisa,pose,Stride.At(frame).Key,step:Stride.At(frame)).Bake(),
        _ => new Cel(marisa,pose,frame).Bake()
    };
    public static Bitmap Ride(bool brake) => new Cel(true, Pose.Cruise, brake ? 0 : 2, true).Bake();
    public static Bitmap BareMarisa(int f) => new Cel(true, Pose.Trick, f, bare: true).Bake();

    public static Bitmap Perform(bool marisa, Pose pose, Gesture key) => new Cel(marisa, pose, key.Wind, motion: key).Bake();

    sealed class Cel(bool m, Pose p, int f, bool riding = false, Gesture? motion = null, Stride step = default, bool bare = false)
    {
        readonly char[,] pixels = new char[36, 44];
        bool Sit => p is Pose.Land or Pose.Rest or Pose.Nap or Pose.Look;
        bool Shock => p is Pose.Shock or Pose.Fall or Pose.Toss;
        bool Grab => p is Pose.Grab or Pose.Swing;
        bool Rush => p == Pose.Dash && f != 2;
        int N => p == Pose.Sit ? f switch { 1 or 4 or 7 => -1, 3 or 8 => 1, _ => 0 } : f - 1;
        int X => motion?.Lean ?? p switch
        {
            Pose.Dash => f == 2 ? -1 : 2,
            Pose.Swing => 2 * N,
            Pose.Toss => -2,
            Pose.Cruise => 1,
            Pose.Wave => -1,
            Pose.Nap => 1,
            Pose.Recover => N,
            Pose.Sit => f switch { 1 => 1, 2 or 9 => 2, 4 or 5 or 6 => -1, _ => 0 },
            _ => 0
        };
        int Y => p switch
        {
            Pose.Land => new[] { 1, 4, 3 }[f],
            Pose.Launch => new[] { 3, 1, 0 }[f],
            Pose.Rest or Pose.Nap or Pose.Look => 3,
            Pose.Grab => 1,
            Pose.Swing => 1 - Math.Abs(N),
            Pose.Approach => 1,
            Pose.Hover => f == 1 ? 1 : 0,
            Pose.Dash => Rush ? 1 : 0,
            Pose.Treasure => 1,
            Pose.Sit => f switch { 1 => 1, 2 => 3, 3 => 6, 5 or 6 or 9 or 13 => 7, 8 => 9, _ => 8 },
            _ => 0
        };
        bool Turned => Quiet || p is Pose.Cruise or Pose.Walk or Pose.Dash or Pose.Approach or Pose.Sit;
        int HeadY => motion?.Nod ?? (p == Pose.Sit ? Y : p == Pose.Walk ? step.Dip : Turned ? (Quiet ? (f == 1 ? 1 : 0) : f == 2 ? 1 : 0) : Y + (p == Pose.Look ? f : p == Pose.Nap ? 1 : m && p == Pose.Trick && f == 1 ? 2 : 0));
        bool Blink => p == Pose.Sit && f is 6 or 8 || Quiet && f == 2 || p == Pose.Nap || p == Pose.Wave || p == Pose.Hover && f == 2 ||
            p == Pose.Rest && f == 2 || p == Pose.Land && f == 1 || m && p == Pose.Special && f == 2;

        void Dot(int x, int y, char c)
        {
            if ((uint)x < 36 && (uint)y < 44) pixels[x, y] = c;
        }
        void Row(int x, int y, string row)
        {
            for (int i = 0; i < row.Length; i++) if (row[i] != '.') Dot(x + i, y, row[i]);
        }
        void Art(int x, int y, params string[] rows)
        {
            foreach (var row in rows) Row(x, y++, row);
        }
        void Line(int x, int y, int u, int v, char c)
        {
            int steps = Math.Max(Math.Abs(u - x), Math.Abs(v - y));
            if (steps == 0) { Dot(x, y, c); return; }
            for (int i = 0; i <= steps; i++)
            {
                Dot(x + (int)Math.Round((u - x) * i / (double)steps), y + (int)Math.Round((v - y) * i / (double)steps), c);
            }
        }
        void Star(int x, int y, char c = 'a')
        {
            Dot(x, y - 1, c); Dot(x, y + 1, c); Dot(x - 1, y, c); Dot(x + 1, y, c); Dot(x, y, 'w');
        }

        void Eyes(int x, int y)
        {
            if (Turned)
            {
                // Open a continuous cheek between the side locks, then set both eyes
                // one cell inside it. Keep the ribbon outside the far cheek.
                Art(x + 12, y + 13,
                    m ? "JpssspjjpssspaJ" : "rpssspddpsssprR",
                    m ? "JpsssspjsssspaJ" : "rpsssspdssssprR",
                    m ? "JsssssspsssssjJ" : "rsssssspsssssrR",
                    m ? "JpsssssssssspjJ" : "rpssssssssssprR",
                    m ? "JppssssssssppjJ" : "gppssssssssppgW",
                    m ? "hhpsssssssspJh" : "BBpsssssssspBB",
                    m ? "hhhoSppppSohh" : "BBBoSppppSoBB");
                for (int i = 0; i < 2; i++)
                {
                    int u = x + 14 + i * 6;
                    if (p == Pose.Sit && f==12) Art(u,y+13,"pss","sss","sns","nsn","ppp");
                    else if (Blink) Art(u, y + 13, "pss", "sss", "sss", i == 0 ? "snn" : "nns", i == 0 ? "pps" : "spp");
                    else if (m) Art(u, y + 13, "XXn", "wMX", "wfX", "Wjm", i == 0 ? "pww" : "wwp");
                    else Art(u, y + 13, "XXn", "whX", "wnX", "Wlh", i == 0 ? "pww" : "wwp");
                }
                if (p == Pose.Sit && f is 11 or 12) Art(x+18, y+17, "DD", "Ro");
                return;
            }
            if (motion is { Mouth: true }) Art(x + 17, y + 17, "DD", "Ro");
            if (Blink || motion is { Closed: true })
            {
                Art(x + 13, y + 13, "Sss....ssS", "sss....sss", "nss....ssn", "snns..snns", "Spps..sppS");
            }
            else if (Shock)
            {
                Art(x + 13, y + 13, "nnn....nnn", "www....www", "wXw....wXw", "www....www", "Spp....ppS");
                if (p == Pose.Shock) Art(x + 17, y + 17, "DD", "Ro");
            }
            else if (p == Pose.Look || p == Pose.Treasure)
            {
                Art(x + 13, y + 13, "Sps....spS", "XXn....nXX", "Wlh....hlW", "wnX....Xnw", "Spw....wpS");
            }
            else if (m)
            {
                Art(x + 13, y + 13, "XXn....nXX", "XMj....jMX", "GfX....XfG", "Wjm....mjW", "Sww....wwS");
                if (p == Pose.Trick && f == 2) Art(x + 13, y + 13, "Sss", "sss", "nss", "snn", "Spp");
            }
        }

        void ShrineHead()
        {
            int top = HeadY;
            for (int j = 0; j <= 20; j++)
            {
                var row = Reference[j];
                for (int i = 0; i < row.Length; i++)
                {
                    char c = row[i];
                    if (c is '.' or 'k' or 't' or 'b') continue;
                    int wind = i >= 28 && j >= 12 ? (Rush ? -1 : N) : 0;
                    Dot(X + i, top + j + wind, c);
                }
            }
            // Rebuild the ribbon that was behind the broom.
            if (p == Pose.Cruise || Rush)
            {
                Art(1 + X, top + 10 + N, ".rRrRrr", "rR...r", "W");
            }
            else
            {
                Row(5 + X, top + 15, "gr");
                Row(5 + X, top + 16, "Wr");
                Row(6 + X, top + 17, "g");
            }
            // White stitched trim on the two loops, with a free tail on the windward side.
            Art(8+X,top,"gWgW","Wrr","gR","WR","gC","Wr","gR","W");
            Art(24+X,top,"WgWg",".rrW","..Rg","..RW","..Cg","..rW","..Rg","...W");
            if (p is Pose.Cruise or Pose.Dash or Pose.Approach)
                Art(1,top+9+N,"...rrRRrr","rRRRr..r","gRr","W");
            Eyes(X, top);
        }

        void WitchHead()
        {
            int top = HeadY;
            int a = top + 2;
            // Gold hair, cheek shading and eyes sit on the shrine maiden's face grid.
            Art(5 + X, a + 7,
                ".......JJJJJJJJJJ",
                "....JJjaaaaaaaajjJJ",
                "...JjaaAAaaaAAaaaajJ",
                "...jaAaajAaaajAaaAajJ",
                "..JjaAajJJaaajJaaaajJ",
                "..JajJJaJJSjaapSJaajaJ",
                "..jaJjaJXXnpddpnXXajaJ",
                ".JajJjaJXlhspdshlXjaaj",
                ".JajJjaJGnXsspsXnGjaAjJ",
                ".jaJjaaJWRhsssshRWjaajJ",
                "JajJjaaJSwwsssswwSjaajJ",
                "jaJjaaJhhpsssssspJhjaajJ",
                ".JJjajJhhhoSppSohhJjjJJ",
                "..jajJJ.hhwgoogwhh.JJjJ",
                ".JajJ...............JJ",
                "JJ");
            // Preserve the lock between the eyes while warming its colour.
            Row(16 + X, a + 13, "pjjp"); Dot(18 + X, a + 14, 'j');
            int tail = top + 18 + N;
            if (p == Pose.Dash || p == Pose.Cruise || p == Pose.Toss)
            {
                Art(0, tail, "....JJjaaJ", "..JjaaAAj", "JjaajJJ", "JJJ");
            }
            Art(8 + X, a + 18, ".jaJ", "JAj", "hjJ", ".r", ".aj", "jJ");
            // A loose braid woven in front of the darker back locks.
            int braid = 8+X;
            for(int i=0;i<3;i++)
            {
                Art(braid,a+16+i*2,"JjaJ","jAaaj",".jaJ");
                if(p is Pose.Cruise or Pose.Dash or Pose.Approach) braid-=2;
            }
            Art(braid-1,a+22,"fFf.Ff",".fFFFf","..jaJ","..jJ","..J");
            Eyes(X, a);
            if (!bare) Hat();
            else Art(8 + X, a + 3, "........JjJ", ".........jaJ", ".....JJJJjaJJJJ", "...JJjaaaaaaajjJJ",
                "..JjaaaAAaaaaaaajJ", ".JjaauAaaaajaaAAajJ", ".jjaaAaaaajaaaAaajJ");
        }

        void Hat()
        {
            // A full-width floppy crown with a white hatband and bow.
            int left = Math.Clamp(X, -1, 1);
            int top = p == Pose.Trick ? new[] { 1, 0, 0 }[f] : HeadY;
            if (p == Pose.Trick && f == 1) left = 0;
            Art(left, top,
                "...............ffffffff",
                "............fffMMMMMMMMff",
                "..........ffMMMMmmmmmMMFFff",
                ".........fFMmmmmmmmmmmFFfFFff",
                "........fFMmmmmmmmmmmFFf.fffFf",
                ".......fFMmmmmmmmmmmFFf.....ff",
                "......fFFMMMMmmmmmmFFfff",
                "......fFgWWwwwwwwwwwwwWff",
                "...ffffgWWwwwwwwwwwWWWWgffff",
                "..fFFFFFMffffggggggfffffFFFFff",
                ".fFMMmMMFFFFfffffffFFFFMMmmMFFff",
                "fFMmmMMFGGWwwwwwwwwwwGGFFFmmmMFFf",
                "fFMMFFGWwWGggggggggggGWwwGFFMMMFf",
                ".fFFGWgghhhh........hhhggWwGFFFFf",
                "..fWgghh...............hhggWWff",
                "...ff......................ff");
            Art(4 + left, top + 5,
                ".gg............",
                "gwwgg....ggg...",
                "gWwwwgg.gwwWg..",
                "gWwwwWGGWwwWg..",
                "gWwWWGwGWWgg...",
                ".ggg.GGgWg.....",
                "....gWW.gg.....",
                "...ggg.........");
        }


        void ShrineIdle()
        {
            // Keep the first still on the exact grid of the supplied pose.
            int shift = f == 1 ? 1 : 0;
            for (int j = 0; j < Reference.Length; j++)
            {
                int sway = j >= 35 && f == 2 ? 1 : 0;
                Row(sway, j + shift, Reference[j]);
            }
            Eyes(0, shift);
        }
        void Foot(int u, int v, int a, int b)
        {
            for (int j = -1; j <= 1; j++) Line(u + j, v, a + j, b, j == -1 ? 'o' : j == 0 ? 'S' : 's');
            if (m) Art(a - 1, b, "gWW", "MMmf", "fMFFf", "fffff");
            else Art(a - 1, b, "gWg", "hdh", "nnhn", "BBnB");
        }
        void Legs()
        {
            int a = Y + 31;
            if (p == Pose.Special)
            {
                Foot(15, a, 15, 40); Foot(20, a, 20, 40);
            }
            else if (Sit)
            {
                int b = p == Pose.Land ? 39 : 40;
                Foot(15, a - 2, 15 + N, b); Foot(20, a - 2, 21 - N, b);
            }
            else if (p == Pose.Approach)
            {
                Foot(15, a, 15 + N, 39); Foot(20, a, 21, 40);
            }
            else if (m && !Grab && !Shock)
            {
                Foot(14, a, 14 - N - (Rush ? 4 : 0), 38);
                Foot(21, a - 1, 27 + N, 36);
            }
            else
            {
                int d = N;
                Foot(15, a, 13 - d - (Rush ? 5 : 0), Rush ? 34 : 38);
                Foot(21, a, 21 + d, Rush ? 37 : 39);
            }
        }
        void Skirt()
        {
            int top = Y + (Sit ? 22 : 25);
            int wind = Rush ? 4 : p == Pose.Cruise ? 2 : 0;
            if (m)
            {
                Art(7, top,
                    ".......ffFFFFFff",
                    "......fFFMwwwWFff",
                    ".....fFFMgWWWwgFff",
                    "....fMMFMgWwwwwgFMf",
                    "...fMMFFgWWwwwwWgFMf",
                    "..fFMFFgWwwwwwwwWgFFf",
                    ".fFFMFFgWwwwwwwwwgFMFf",
                    "fFMFFFgWWwwwwwwwWgFFFf",
                    "fffFMFgWGWwwwwwGWgFFFf",
                    ".gWffFMWgWWGWGWWMfffWg",
                    "...gGWfffMMMMMfffWGg",
                    ".....gWgWgWgWgWgg");
                if (wind > 0) Art(4, top + 5 - N, "...fFf", "..fMMf", ".fMFFf", "fFFFf", ".gWg");
                else Art(5, top + 6 + N, "..ff", ".fMF", "ffFf", ".gW");
            }
            else
            {
                Art(8, top,
                    "......rCCRrrr",
                    ".....rRCCRCCRr",
                    "....DRRRRCRRRCr",
                    "...DRRRRCRRRRRCr",
                    "...DRRRRCRRCRRRrD",
                    "..DRRCRRCRRRCRRRCD",
                    "..DCRRRCCRRRCRRRCD",
                    ".DRRRRRCCRRRRCRRRCD",
                    ".DRRCRRRCRRRRCRRCCD",
                    ".WDCCRRRCRRRRCCRCDW",
                    "..gWCCRCCCRRCCCCWg",
                    "....gWgWgWgWgWgg");
                if (wind > 0) Art(6 - wind, top + 5 - N, "....rrr", "..rrRRr", "DrRRRRC", ".DCRRRC", "..gWCCr", "....gW");
                else if (!Sit) Art(7 + N, top + 7, "...D", "..DR", ".DCR", ".gWC", "..gWg");
            }
        }
        void Bodice()
        {
            int t = Y + 19;
            if (m)
            {
                Art(12, t + 2,
                    ".gWWoSSogWWg",
                    "gWwgwWWwgWwWg",
                    "gWwgRrrRgWwWg",
                    ".gWfCCRCfWWg",
                    "..fMfwWfFMf",
                    "..fFMfFMFff",
                    ".fWwwwwwwWf",
                    "..fWWWWWgf");
            }
            else
            {
                Art(12, t,
                    ".nBBoSppSoBB",
                    ".BBWgoogWBBn",
                    ".opRWRRWRo.",
                    ".sWRRYYRRp.",
                    ".gWRRYYRRWg",
                    "..gryyrRrg",
                    "..RCCCRRRr",
                    ".rRRRRRCCRr",
                    ".Wwwwwwwwwg",
                    ".rCCCCCCCCr");
            }
        }
        void Broom(int? height = null)
        {
            int v = height ?? Y + (Shock ? 34 : 30) + N;
            Bristles(v);
            Line(7, v, 34, v - 4, 'q'); Line(7, v + 1, 34, v - 3, 't');
            Row(32,v-4,"Tbb");
            Art(6,v-2,".Jq","qajq","qaJq","qajq",".Jq");
        }
        void Bristles(int v)
        {
            Art(0,v-4,".JJJ","..LTTJ","qTLbbTL","JLTbbTLq",".qbbLbTq","qTbbTLJq","JLbTLJJ",".qTJJ","qJJ");
        }
        void Hand(int u, int v)
        {
            Art(u - 1, v - 1, "op.", "psS", ".po");
        }
        void Arm(int side, int a, int b)
        {
            int u = side < 0 ? 13 : 22, v = m ? 24 : 22;
            v += Y; b += Y;
            bool up = b < v;
            bool horizontal = Math.Abs(a - u) > Math.Abs(b - v);
            int tip = b + (up ? 2 : 0);
            for (int i = -1; i <= 1; i++)
            {
                int dx = horizontal ? 0 : i, dy = horizontal ? i : 0;
                Line(u + dx, v + dy, a + dx, tip + dy, i == -1 ? 'g' : i == 1 ? 'W' : 'w');
            }
            if (m)
            {
                Art(u - 2, v - 1, ".gWg.", "gWwwg", "gWwwW", ".WwWg");
                Art(a - 2, b + (up ? 1 : -1), "gWwwg", ".gWg");
            }
            else
            {
                Art(u - 1, v - 1, "oSp", "pso", "rRr");
                if ((up || horizontal) && !Sit && p != Pose.Treasure)
                    Art(a - 3, b + 1, ".gWWg.", "gWwwwg", "gwwwwWg", "gWwwwWg", ".gWwwWg", ".gWwWg", "..gRrg", "...gg");
                else
                    Art(a - 3, b - 3, "..gWg.", ".gWwwW", ".gwwwWg", "gWwwwWg", ".gWwWg", ".gRRCg", "..gWg");
            }
            Hand(a, b);
        }
        void Gohei(int a, int b, int u, int v)
        {
            AtPole(a, b, u, v);
            int side = u > 30 ? -1 : 1;
            for (int j = 0; j < 4; j++)
            {
                int dx = j % 2 == 1 ? side * 2 : 0;
                Art(u - 1 + dx, v + j * 2, "gWw", "Www", "gW");
            }
            Row(u - 1, v, "CR");
            Hand(a, b);
        }
        void AtPole(int a, int b, int u, int v)
        {
            int backX = a - (u - a) / 3, backY = b - (v - b) / 3;
            Line(backX, backY, u, v, 'k');
            if (Math.Abs(a - u) > Math.Abs(b - v)) Line(backX, backY + 1, u, v + 1, 'b');
            else Line(backX + 1, backY, u + 1, v, 'b');
        }
        void Arms()
        {
            int left = 11, lh = 27, right = 24, rh = 26 + N;
            if (m) { left = 15; lh = 29 + N; right = 23; rh = 28 + N; }
            if (Grab || Shock)
            {
                left = 6; lh = 18 + 2 * N; right = 29; rh = 18 - 2 * N;
                if (p == Pose.Grab) { lh = 14 + N; rh = 14 - N; }
            }
            else if (p == Pose.Wave) { right = 30 + N; rh = 16 + N; }
            else if (p == Pose.Special)
            {
                if (m) { right = 25; rh = 25; }
                else { right = new[] { 23, 28, 28 }[f]; rh = new[] { 26, 20, 28 }[f]; }
            }
            else if (p == Pose.Trick) { right = m ? 31 : 27; rh = m ? 15 + N : 24; }
            else if (p == Pose.Treasure) { left = 13; lh = 27; right = 24; rh = 27; }
            else if (Sit)
            {
                if (m) { left = 14; lh = 29; right = 25 + N * 2; rh = 27; }
                else { left = 15; lh = 25 - f; right = 21; rh = 25 - f; }
            }
            else if (Rush) { left = 9; lh = 25; right = 25; rh = m ? 27 : 25; }
            Arm(-1, left, lh); Arm(1, right, rh);
            if (!m && !Sit && !Grab && !Shock && p is not (Pose.Trick or Pose.Special or Pose.Treasure or Pose.Wave or Pose.Skill))
            {
                Gohei(right, rh + Y, 31, rh - 10 + Y);
            }
        }
        void Props()
        {
            if (p == Pose.Special)
            {
                if (m)
                {
                    int a = 26, b = 21 + Y - (f == 1 ? 1 : 0);
                    Art(a - 3, b - 3, "..qqq..", ".qTaTq.", "qTfffTq", "qafRfaq", "qTfffTq", ".qTaTq.", "..qqq..");
                    if (f == 1)
                    {
                        Art(a - 1, b - 1, "cwc", "www", "cwc"); Star(30, 16, 'c'); Star(33, 23);
                        Line(29, 20, 34, 19, 'w');
                    }
                    if (f == 2)
                    {
                        Art(26, 15, "...ggg", "..gWWWg", ".gWwwwwg", "gwwwwwwwg", "gWwwwwWg", ".gWGWgg", "..gg");
                        Row(21, 19, "nkn"); Star(30, 11); Dot(33, 13, 'W');
                    }
                }
                else
                {
                    if (f == 0) Gohei(23, 26 + Y, 9, 24 + Y);
                    if (f == 1)
                    {
                        Gohei(28, 20 + Y, 32, 8 + Y); Star(30, 5);
                        Art(22, 1, ".wwW.", "...wwW", ".....Www", ".......Ww");
                    }
                    if (f == 2)
                    {
                        Gohei(28, 28 + Y, 34, 30 + Y);
                        Art(30, 19, "....W", ".....w", ".....w", ".....w", "....W", "...w", "..W");
                        Star(31, 31); Art(4, 19, ".Rw", "www", "wRw", "Rw.", "wW."); Star(3, 27, 'R');
                    }
                }
            }
            else if (p == Pose.Trick)
            {
                if (m)
                {
                    if (f == 1) { Star(3, 19); Row(31, 15, "WW"); Row(32, 17, ".WW"); }
                }
                else
                {
                    int v = new[] { 16, 3, 10 }[f];
                    Art(f == 1 ? 28 : 27, v, "..rrr..", ".rRRRW.", "rRWRRww", "rRRRwww", "rRwwRww", ".rwwwW.", "..gWg..");
                    if (f == 1) { Star(27, 4); Line(33, 11, 33, 14, 'W'); Line(31, 12, 31, 15, 'w'); }
                    if (f == 2) Star(34, 16);
                }
            }
            else if (p == Pose.Treasure)
            {
                if (m)
                {
                    Art(12, 24, ".bwwb...bwwb.", "TqqbbwkwbbqqT", "qDDDDTqDDDDDq", "qDYaDTqDDaYDq", "qDDDDTqDDDDDq", "TqqqqTqqqqqqT", "....qTq");
                    if (f == 1) Art(18, 21, "...bb", ".bwwt", "bwwwt", "bwwt", "bwt", "bt");
                    if (f == 2) Star(28, 22);
                }
                else
                {
                    Art(11, 25, "kkkkkkkkkkkkkk", "bttkXXXXkttttb", "kTLLrwwrLLLLTk", "kTLrwwwwrLLLTk", "kTLLrwwrLLLLTk", "kkkkkkkkkkkkkk");
                    if (f != 2)
                    {
                        int a = f == 0 ? 26 : 22, b = f == 0 ? 17 : 20;
                        Art(a, b, ".TT.", "TaAT", "TaTa", ".TT."); Star(a + 5, b - 1);
                    }
                    else { Star(22, 23); Star(13, 21, 'w'); }
                }
            }
            else if (p == Pose.Rest)
            {
                if (m) { Art(22 + N * 2, 30, "WwwwW", "WwwWg"); Star(30, 27 + N); }
                else
                {
                    Art(15, 26 - f, ".ggggg.", "gwwwwwg", "zZZZZZz", "zZZZZZz", ".zzzzz.");
                    Row(21, 23 - f, "W"); Dot(20, 22 - f, 'w');
                }
            }
            else if (p == Pose.Nap)
            {
                int a = 27 + 2 * f, b = 6 - f * 2;
                Art(a, b, "wwww", "..w.", ".w..", "wwww");
            }
            else if (p == Pose.Look) Art(28, 5, ".BBB.", "BaaaB", "BaBaa", "..BaB", ".BaB.", ".BB..", ".BaB.");
            else if (p == Pose.Shock) Art(31, 1 + f, "BBB", "BaB", "BaB", "BaB", "BBB", "...", "BaB", "BBB");
            else if (p == Pose.Wave) Star(33, 12 + N, 'R');
            else if (p == Pose.Cruise && m) Star(3 + f, 24 + N, 'a');
            else if (p == Pose.Dash)
            {
                Line(0, 21, 5 + f, 21, 'w'); Line(1, 24, 8 - f, 24, m ? 'a' : 'R');
                Star(3 + 2 * f, 35, m ? 'a' : 'R');
            }
            else if (p is Pose.Fall or Pose.Toss or Pose.Swing)
            {
                for (int i = 0; i < 3; i++)
                {
                    int a = i == 1 ? 33 : 2 + i * 2, b = (f * 12 + i * 7) % 32;
                    Line(a, b, a, b + 4, 'W');
                }
            }
            else if (p is Pose.Recover or Pose.Launch)
            {
                Star(7 + f, 39 - f); Star(29 + N, 37 + f, 'w'); Row(3, 35 + f, ".Www"); Row(27, 36 + f, "wW");
            }
        }

        bool Quiet => p is Pose.Idle or Pose.Think or Pose.Stand;
        void Still()
        {
            int nod = f == 1 ? 1 : 0;
            int lift = p == Pose.Stand ? 0 : nod;
            Foot(15, 31, 15, 40);
            Foot(20, 31, 20, 40);
            Skirt(); Bodice();
            if (m && p != Pose.Stand)
            {
                Broom(31);
            }

            if (m) WitchHead(); else ShrineHead();
            if (p == Pose.Stand)
            {
                Arm(-1, 12, 29 + lift); Arm(1, 24, 29 + lift);
                return;
            }
            if (p == Pose.Think)
            {
                Arm(1, 18, 27);
                Arm(-1, 21, (m ? 22 : 20) + nod);
                return;
            }
            if (!m)
            {
                Arm(1, 26, 26);
                Arm(-1, 19, 26);
                Art(19, 23, "gggggggg", "wZZZZZZw", "WwwwwwwW", "gzzzzzzg", ".gzzzzg", "..gggg");
                Art(21 + nod, 20 - nod, ".W", "w", ".W");
                Hand(19, 26); Hand(26, 26);
            }
            else
            {
                Arm(-1, 16, 29);
                Arm(1, 26, 27);
                // A corked bottle with one tiny star slowly settling in it.
                Art(24, 20 + nod, "..TtT", "..gWg", ".gWwWg", "gWwvvvg", "gWvvvvB", "gvvvvvB", ".gBBBb");
                Art(26, 23 + nod, ".a", "aYa", ".a");
                Hand(25, 27);
            }
        }

        void Profile()
        {
            bool walk = p == Pose.Walk;
            int bob = walk ? step.Dip : f == 2 ? 1 : 0;
            if (walk)
            {
                int stride = m ? step.Step : step.Step*3/4;
                Foot(20,31,20-stride,40-step.FarLift);
                Foot(16,31,16+stride,40-step.NearLift);
            }
            else if (m)
            {
                Foot(17, 32, riding ? (f == 0 ? 20 : 9) : 12 + N, riding ? 36 : 38);
                Foot(21, 31, riding ? (f == 0 ? 29 : 14) : 26 + N, riding ? (f == 0 ? 35 : 39) : 36);
            }
            else
            {
                Foot(16, 30, 10 + N, 36);
                Foot(20, 31, 17 + N, 39);
            }
            int a = walk ? 10 : 8;
            int b = 25 + bob;
            if (!walk)
            {
                if (m) Art(4, b + 3 + N, "...fFff", "..fMMMff", ".fMFFFf", "fFFFf", ".gWg");
                else Art(4, b + 3 + N, ".....rrr", "..rrRRrr", "DrRRRRRC", "gDCRRRRC", ".gWgCCr", "...gWg");
            }
            if (m)
            {
                Art(a, b,
                    ".....fFMFFFFf", "....ffMFFMWgf", "...fMMMFFFWwgf", "..fMMFFFMGwwgf",
                    "..fMFFFFFWwwwg", ".fMMFFFFgWwwwWg", "ffMFFFFgWwwwwWg", "fMFFFMgWwwwwwWg",
                    "fFFFFFgGwwwwWWg", ".gWfffMWgWWWgf", "...gWgfffffWg", "......gWgWg");
                Art(14, b - 5, "..gWggWWg", "..gwwwwwwg", "..fWgwRCg", ".fffMMMfg", "fMFFMffg", "fWWWWWWg");
                if (!walk) Broom();
                else
                {
                    Bristles(38);
                    Line(6,38,24,25,'q'); Line(7,38,25,25,'t');
                    Art(5,36,".qq","qaJq",".JaJ","..q");
                }
            }
            else
            {
                Art(a, b,
                    "......rCCRr", ".....rRCCRRr", "....DRRRCRRRr", "...DRRRCRRRRr", "..DRRRRCRRRRr",
                    ".DRRCRRCRRRRCD", ".DCRRRCCRRRRCD", "DRRRRRCCRRRRCD", "DRRCRRRCRRRCCD",
                    "WDCCRRRCRRRCDW", ".gWCCRCCCRRWg", "...gWgWgWgWg");
                Art(14, b - 7, "..nBBgogg", "..gWgospp", "..pRWWRRWR", "..pRRRRYYR",
                    ".rRRRRRYYR", ".rRRRRRyr", "rRRRRRRRr", "rRRRRRRRr", "gWwwwwwwg");
            }
            if (m) WitchHead(); else ShrineHead();
            int hand = walk ? m ? 19 + N : 19 - step.Swing : m ? 23 : 24;
            int h = (walk ? m ? 28-N : 28 : m ? 28 + N : 25 + N) + bob;
            if (!m)
            {
                Art(hand - 4, h - 4, ".gWwwW", ".WwwwWg", "gWwwwWg", "gWwwwWg", "gWwwwwg", ".gWwwwg", ".gRRCg", "..ggg");
                Line(18, 23 + bob, hand - 1, h - 1, 'W');
                Line(17, 23 + bob, hand - 2, h - 1, 'w');
                if (!walk) Gohei(hand, h, 31, h - 9);
            }
            else
            {
                for (int j = -1; j <= 1; j++) Line(18 + j, 24 + bob, hand + j, h, j == -1 ? 'g' : 'W');
                Art(16, 22 + bob, ".gWg.", "gWwwg", "gWwwW", ".WwWg");
            }
            Hand(hand, h);
            if (riding)
            {
                // A second grip on the handle and hair blown back under the brim.
                Line(22, 24, 27, h - 1, 'g'); Line(22, 23, 27, h - 2, 'w');
                Hand(27, h - 1);
                Art(1, 17 + bob, "....Jjaj", ".jjjauj", "Jjaaj", "..Jj");
                Art(0, 24 + bob, "....ggg", "..gwwWg", "gWWggg");
            }
            if (p == Pose.Dash) { Row(0, 23, "www"); Row(1, 26, m ? "aa" : "RR"); Star(3, 36, m ? 'a' : 'R'); }
        }

        // The standing figure keeps its original face grid. The skirt and
        // shoes below are drawn for each change in weight, with soles at 43.
        void FloorSeat()
        {
            if (f is 1 or 2)
            {
                if (f == 1)
                {
                    Foot(17,33,15,40); Foot(22,33,21,40);
                    Skirt();
                }
                else
                {
                    Foot(20,33,16,40); Foot(25,32,23,40);
                    if (m)
                        Art(5,28,
                            "........ffFFFFFff",
                            "......ffMMfffWgffFff",
                            ".....fMFFgWWwwwWgFFMf",
                            "....fMFFgWwwwwwwwWgFMf",
                            "...fMFFgWwwwwwwwWwwgFFf",
                            "..fMFMFgGWwwwwwwWWwgFMFf",
                            ".fFFMFFgWGWwwwwwGWgMFFMFf",
                            "fMMFFFMFgWGWGWGWggFMFFFFf",
                            "gWffMFFFFgMMMMMMMfffffWg",
                            ".gWWfffffFFFFffffWgWgWg",
                            "...gWgWWgfffgWgWgg",
                            "......ggWgWgg");
                    else
                        Art(5,28,
                            ".........rCCRrrr",
                            ".......rRRCCRCCrrr",
                            "......DRRRCCRRRCCRr",
                            ".....DrRRRCRRRRRCRRCr",
                            "....DRCRRCRRRCRRRRCRCr",
                            "...DRRCRRCRRRCRRRCCCRCD",
                            "..DRRCRRCCRRRCRRCCRCCrD",
                            ".DRRCRRRCCRRCRRRCCRrrDg",
                            "DCRRCCRRCRRCCRRCCCrrDg",
                            "gWCCCCrrCCCRCCrrrDWg",
                            ".ggWgWgDrrrDDgWgWg",
                            ".......gWgWgWg");
                }
                Bodice();
                if (m) WitchHead(); else ShrineHead();
                Arm(-1, f==1 ? 12 : 10, f==1 ? 30 : 32);
                Arm(1, f==1 ? 25 : 27, 29);
                return;
            }

            Bodice();
            if (m) WitchHead(); else ShrineHead();
            if (f==8) Art(15+X,Y+(m?18:16), "nn....nn", "pp....pp");
            if (m) WitchLap(); else ShrineLap();
            if (f==9 && m) Art(17,30,"RrrR","CCRC","fwWf");

            // One palm braces on the ground. Before rising the feet draw
            // nearer the hips and the opposite hand presses the forward knee.
            if (f is 3 or 9)
            {
                SeatArm(-1,f==3?8:9,36,6,42);
                SeatArm(1,26,34,24,36);
            }
            else if (f>=10)
            {
                SeatArm(-1,12,35,f==12?16:14,35);
                SeatArm(1,26,34,f is 10 or 11?26:22, f==13?30:32);
            }
            else if (m)
            {
                SeatArm(-1,12,35,f==7?18:15,35);
                SeatArm(1,24,34,f==7?21:23,35);
                if (f==7) Art(18,27,".o.","SoS");
            }
            else
            {
                SeatArm(1,25,34,23,35);
                SeatArm(-1,12,35,f==7?21:18,f==7?33:36);
            }
        }

        void SeatArm(int side,int elbowX,int elbowY,int x,int y)
        {
            int a=(side<0 ? 13 : 22)+X,b=Y+(m?24:22);
            bool brace=y==42;
            // Sleeves get their own elbow bend. Hands and cuffs are painted
            // after the skirt so they rest on its folds.
            for(int j=-2;j<=2;j++)
            {
                char ink=j==-2||j==2?'g':j==1?'W':'w';
                Line(a+j,b+1,elbowX+j,elbowY,ink);
                int dx=brace?j:0,dy=brace?0:j;
                Line(elbowX+dx,elbowY+dy,x+dx,y+dy,ink);
            }
            if(m)
            {
                Art(a-2,b-1,".gWg.","gWwwg","gWwwW",".WwWg");
                Art(elbowX-2,elbowY-2,".Www.","WwwwW","gWwwW",".gWg");
            }
            else
            {
                Art(a-2,b-1,".oSp.",".pso.","gRrRg","gWwwW");
                if (brace)
                    Art(elbowX-4,elbowY-2,
                        "...gWwwW","..gWwwwW","..gwwwwWg",".gWwwwwWg","gWwwwwWg",
                        "gWwwwWWg","gRCRRrg",".gWgWg");
                else if(side<0)
                    Art(elbowX-4,elbowY-2,
                        "..gWwwW","..WwwwwW",".gWwwwwWg","gWwwwwWWg","gWwwwWWg",
                        ".gRCRRrg","..gWgWg");
                else
                    Art(elbowX-2,elbowY-2,
                        "WWwwWg","WwwwwWg","gWwwwWg","gWwwWWg",".gRRrg","..gWg");
            }
            if(brace)
                Art(x-2,y-1,".ops.",".pssp","opspo");
            else
                Art(x-1,y-1,".op.","pssp",".Spo");
        }

        void ShrineLap()
        {
            bool tucked=f is 3 or 9;
            // Soft red folds spill to the left as both knees swing right.
            Art(3,tucked?31:33,
                "..........rCCrrr..rrr",
                "........rRCCRRCrrRRCrDr",
                "......DrRRCRRRRCRRRCCrD",
                ".....DCRRCRRRCRRRRRRCCrD",
                "...DrCRRCRRRCRRRRCCRCRrD",
                "..DRRRCRRRRCRRRCCRRCCrDg",
                ".DCRRCRRRCCRCRRRRRCCrDg",
                "DRCRRCRRCCRRRCCCCrrDgWg",
                "gDCCRRRRCCCCCrrrDgWgWg",
                ".gWgCCrrrCrrrDgWgWgg",
                "....gWgWgWgWgWg");
            // Two low-heeled shoes. The cuff turns with the ankle.
            if (tucked)
            {
                Art(23,37,"..opsgWg","..SpoWdh","..ogWhnh","...gWnnhn","....BBnnB");
                Art(17,38,".opssg",".SpssWg","..gWWdh","..ghdhh",".nhhhhn",".BBnnBB");
            }
            else
            {
                Art(24,36,
                    "..pssgWhn","...psWdlhn","....gWhnhB",".....gnnhB","......BnB");
                int dy=f==7?-2:0;
                Art(19,38+dy,
                    "....opssgWg","...SpsssWdh","..ossssgWhn","..opsWgnhlh",
                    "...ogWdnhhn",".....BBnnBB");
            }
        }

        void WitchLap()
        {
            bool tucked=f is 3 or 9;
            // A dark skirt pools behind the split white apron. Marisa sits
            // with her boots apart, heels down and one toe tapping.
            Art(3,tucked?31:33,
                "..........fFFFFFff",
                "........ffMMffffFMff",
                ".....ffMMMggWWwwwgMFFff",
                "....fMFFMgWwwwwwwwgFMFMf",
                "...fMFFMgWwwwwwwwwwgFMFFf",
                "..fMFFMgWWwwwwwwwwwWgMMFFf",
                ".fMFFFMgWGWwwwwwwwWWgFFFMFf",
                "fFFMFFFMgWGWGWGWGWGgFMFFFFFf",
                "gfffFMFFFFmmmmmmmmMFFFFMffWg",
                ".gWgfffffMMFFFFFMMfffffWgWg",
                "....gWgWgWgWgWgWgWgWgWg");
            if(tucked)
            {
                Art(22,37,".opssg",".SpssWg","..gWWMF","..gMMmF",".fMqaMMf",".fMFFFFf","..fffff");
                Art(10,38,"...gsso","..gWWsp",".fMmMWg","fMMaqFg","fMFFFFf",".fffff");
            }
            else
            {
                Art(7,37,
                    ".......ops","....ggWssp","..ffMWssp",".fMqaGWpo","fMmmMFGg",
                    "fMFFFff",".fffff");
                if(f==7)
                    Art(22,34,"......fff",".....fMmMf","....gWqaMF","...pgWFFFf","..ssWgfff",".ossWg",".Sopg");
                else
                    Art(21,37,".spoo",".ssWggg","..psWMMff","..osGWaqMf","...gGFMmmMf",
                        "....ffFFFMf",".....fffff");
            }
        }

        public Bitmap Bake()
        {
            if (motion is Gesture g)
            {
                Foot(15, 31, 15, 40); Foot(20, 31, 20, 40);
                Skirt(); Bodice();
                if (m) WitchHead(); else ShrineHead();
                Arm(-1, g.L, g.Ly); Arm(1, g.R, g.Ry);
            }
            else if (p == Pose.Sit) FloorSeat();
            else if (Quiet) Still();
            else if (p is Pose.Walk or Pose.Cruise or Pose.Approach or Pose.Dash) Profile();
            else if (!m && p == Pose.Hover) ShrineIdle();
            else
            {
                Legs(); Skirt(); Bodice(); if (m) Broom();
                if (m) WitchHead(); else ShrineHead();
                Arms(); Props();
            }
            var output = new Bitmap(72, 88);
            for (int j = 0; j < 44; j++) for (int i = 0; i < 36; i++)
            {
                char c = pixels[i, j]; if (c == '\0' || c == '.') continue;
                int index = Keys.IndexOf(c);
                if (index < 0) throw new InvalidDataException("Unknown ink " + c);
                var color = Color.FromArgb(unchecked((int)0xff000000) | Palette[index]);
                for (int a = 0; a < 2; a++) for (int b = 0; b < 2; b++) output.SetPixel(i * 2 + a, j * 2 + b, color);
            }
            return output;
        }
    }
}
