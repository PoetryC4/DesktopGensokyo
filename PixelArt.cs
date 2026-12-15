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

    public static Bitmap Paint(bool marisa, Pose pose, int frame) => new Cel(marisa, pose, frame).Bake();

    sealed class Cel(bool m, Pose p, int f)
    {
        readonly char[,] pixels = new char[36, 44];
        bool Sit => p is Pose.Land or Pose.Rest or Pose.Nap or Pose.Look;
        bool Shock => p is Pose.Shock or Pose.Fall or Pose.Toss;
        bool Grab => p is Pose.Grab or Pose.Swing;
        bool Rush => p == Pose.Dash && f != 2;
        int N => f - 1;
        int X => p switch
        {
            Pose.Dash => f == 2 ? -1 : 2,
            Pose.Swing => 2 * N,
            Pose.Toss => -2,
            Pose.Cruise => 1,
            Pose.Wave => -1,
            Pose.Nap => 1,
            Pose.Special => m && f == 2 ? -2 : !m && f == 2 ? 1 : 0,
            Pose.Recover => N,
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
            Pose.Special => f == 1 ? 0 : 1,
            Pose.Hover => f == 1 ? 1 : 0,
            Pose.Dash => Rush ? 1 : 0,
            Pose.Treasure => 1,
            _ => 0
        };
        int HeadY => Y + (p == Pose.Look ? f : p == Pose.Nap ? 1 : m && p == Pose.Trick && f == 1 ? 2 : 0);
        bool Blink => Quiet && f == 2 || p == Pose.Nap || p == Pose.Wave || p == Pose.Hover && f == 2 ||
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
            // Anchor is the upper-left of the entire 36-cell head.
            if (Blink)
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
            Eyes(X, a);
            Hat();
        }

        void Hat()
        {
            // A full-width floppy crown, scalloped lace and a honey-coloured bow.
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
                "......fFJJTTTTTLLLTTTTJff",
                "...ffffTJLLaaLLLLLLLLTTJffff",
                "..fFFFFFMffffTTTTTTfffffFFFFff",
                ".fFMMmMMFFFFfffffffFFFFMMmmMFFff",
                "fFMmmMMFGGWwwwwwwwwwwGGFFFmmmMFFf",
                "fFMMFFGWwWGggggggggggGWwwGFFMMMFf",
                ".fFFGWgghhhh........hhhggWwGFFFFf",
                "..fWgghh...............hhggWWff",
                "...ff......................ff");
            Art(4 + left, top + 5,
                ".JJ............",
                "JaaJJ....JJJ...",
                "JjAAaJJ.JaajJ..",
                "JjaaajTTjaajJ..",
                "JjajjTaTjjJJ...",
                ".JJJ.TTJjJ.....",
                "....Jjj.JJ.....",
                "...JJJ.........");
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
            if (Sit)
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
        void Broom()
        {
            int v = Y + (Shock ? 34 : 30) + N;
            Art(0, v - 4, ".qqq", "..TLTTq", "qLbbLLTq", "..TTbbLT", "qLbbLLTT", "..TTbLLq", "qLLbLLT", ".TTLTT", ".Tqq");
            Line(7, v, 34, v - 4, 'q'); Line(7, v + 1, 34, v - 3, 't');
            Row(32, v - 4, "tbb"); Art(7, v - 2, "ff", "fmf", "fMf", "ff", "f");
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
                Art(0, 27, ".qqq", "..TLTTq", "qLbbLLTq", "..TTbbLT", "qLbbLLTT", "..TTbLLq", "qLLbLLT", ".TTLTT", ".Tqq");
                Line(7, 31, 34, 28, 'q'); Line(7, 32, 34, 29, 't');
                Art(7, 29, "ff", "fmf", "fMf", "ff", "f");
            }

            // A still profile has its own eyelids and loose arms. Keep the feet on the same row.
            int lean = m ? 3 : 1;
            ProfileHead(lean, nod, true);
            int eyeX = lean + (m ? 18 : 20), eyeY = nod + (m ? 15 : 13);
            if (Blink) Art(eyeX, eyeY, "Sss", "sss", "sss", "snn", "Spp");
            else if (m) Art(eyeX, eyeY, "pss", "XXn", "GfX", "Wjm", "Spw");
            else Art(eyeX, eyeY, "pss", "XXn", "Wlh", "wnX", "Spw");
            if (p == Pose.Stand)
            {
                Arm(-1, 14, 29 + lift);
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

        // A new right-facing silhouette. Only whole baked frames are mirrored at runtime.
        void ProfileHead(int x, int y, bool walking)
        {
            if (!m)
            {
                Art(x + 3, y,
                    "....gCCCC........CCCg",
                    "...WrRRRRCCrrrrCCRRrW",
                    "...grRRRRRRrRRrRRRRrg",
                    "...WrRRRRCddddddddCrW",
                    "...grRRRddhhhhhhhhddg",
                    "...WrRddhhhhhhhhhhhhd",
                    "....gDhlhhhdhlhhhlhhhd",
                    ".....dhhhllhhldlldhhlhd",
                    ".....dhhhhhdhhlllhhhdhd",
                    "....rdhhhhhdhhhhhhhdhhd",
                    "...rrdhhhhhdhhhhhhndhhd",
                    "..rrRnhhhhdndhhhhnSndhd",
                    ".rrRnhhhhdnWgnhhdnpSnhn",
                    "rRRrnhhhdnRrnnhdnXXnSn",
                    ".WrnhhhdnnRrnsdspXlhs",
                    "..nhhhdnnnRrnpsssGnXs",
                    ".nhhhdnnnnRrnpsssWRhss",
                    "..nddnnnnnWgSpsssSwws",
                    "...nnnBnnnBBBoopssssp",
                    "......BnnnBBBBoSppSo",
                    "........nnBBBggggg");
                Row(x + 17, y + 18, "o");
                if (!walking)
                {
                    Art(x, y + 11 + N, ".gWrRRrrr", "gWrRRrr.", ".Rr");
                    Art(x + 1, y + 16 - N, "..dhhhdn", ".dhdnnn", "dnnn");
                }
            }
            else
            {
                Art(x + 5, y + 10,
                    "......JJJajJJJjJJ",
                    "....JjaaaaaaaaajjJJ",
                    "...jaAaajAaaajAaaAaj",
                    "..JjaAajJJaaajJaaaajJ",
                    ".JajaajJjaaaajJjaajJ",
                    ".JajaaJjjaajJXXnjJ",
                    "JjaaaJjJjaajpXMjs",
                    "JajaaJjjjaJssGfXs",
                    "jaajaJjJaJsssWjmss",
                    "JajajaJjJpsssSwws",
                    "JaJajJjaJopsssssp",
                    ".JJjaJaJ.JoSppSo",
                    "..JJaJJ...goog");
                Art(x + 11, y + 18, ".jaJ", "JAj", "hjJ", ".r", ".aj", "jJ");
                if (!walking) Art(x, y + 17 + N, ".....JJjaaJ", "..JjaaAAj", "JjaajJJ", "JJJ");
                Art(x - 2, y,
                    "...............ffffffff",
                    "............fffMMMMMMMMff",
                    "..........ffMMMMmmmmmMMFFff",
                    ".........fFMmmmmmmmmmmFFfFFff",
                    "........fFMmmmmmmmmmmFFf.fffFf",
                    ".......fFMmmmmmmmmmmFFf.....ff",
                    "......fFFMMMMmmmmmmFFfff",
                    "......fFJJTTTTTLLLTTTTJff",
                    "...ffffTJLLaaLLLLLLLLTTJffff",
                    "..fFFFFFMffffTTTTTTfffffFFFFff",
                    ".fFMMmMMFFFFfffffffFFFFMMmmMFFff",
                    "fFMmmMMFGGWwwwwwwwwwwGGFFFmmmMFFf",
                    "fFMMFFGWwWGggggggggggGWwwGFFMMMFf",
                    ".fFFGWgghhhh........hhhggWwGFFFFf",
                    "..fWgghh...............hhggWWff");
                Art(x + 4, y + 6, ".JJ......", "JaaJJ....JJJ", "JjAAaJJ.JaajJ", "JjaaajTTjaajJ", "JjajjTaTjjJJ", ".JJJ.TTJjJ", "....Jjj.JJ", "...JJJ");
            }
        }
        void Profile()
        {
            bool walk = p == Pose.Walk;
            int bob = walk ? (f == 1 ? 0 : 1) : f == 2 ? 1 : 0;
            int lean = walk ? 1 : p == Pose.Dash ? 4 : p == Pose.Approach ? 2 : 3;
            if (walk)
            {
                // Contact, passing foot, opposite contact. Both contacts touch the platform.
                Foot(17, 31, 17 + 4 * N, f == 1 ? 38 : 40);
                Foot(19, 31, 19 - 4 * N, 40);
                if (f == 1) Art(13, 38, "gWg", "hhg", "BBn"); else Row(16 + 4 * N, 42, "nnn");
            }
            else if (m)
            {
                Foot(17, 32, 12 + N, 38);
                Foot(21, 31, 26 + N, 36);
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
            ProfileHead(lean, bob, walk);
            int hand = walk ? 19 + N * 4 : m ? 23 : 24;
            int h = (walk ? 28 : m ? 28 + N : 25 + N) + bob;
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
            if (p == Pose.Dash) { Row(0, 23, "www"); Row(1, 26, m ? "aa" : "RR"); Star(3, 36, m ? 'a' : 'R'); }
        }

        public Bitmap Bake()
        {
            if (Quiet) Still();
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
