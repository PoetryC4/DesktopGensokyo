// Shared cast cels. All drawing here runs at export time on the same 36 x 44 grid as PixelArt.
static partial class CastArt
{
    const int Rumia = 2, Dai = 3, Cirno = 4, Meiling = 5, Koakuma = 6, Patchouli = 7,
        Sakuya = 8, Remilia = 9, Flandre = 10;

    // H h d D = hair; C c v V = clothing; A a j = accent; I i = eye.
    static readonly int[][] dyes = [
        [0xfff6bf,0xffda65,0xed983b,0x995337, 0x625979,0x3c3955,0x302b46,0x201f37, 0xff9189,0xec4147,0x962039,0xe45045,0x852339],
        [0xe0fda3,0x95df68,0x41ae6d,0x236472, 0x86acff,0x4d72c7,0x39509c,0x333272, 0xfff6ac,0xffd14c,0xb1693b,0x6cce76,0x2c7361],
        [0xcafaff,0x79dafa,0x4f9be4,0x3a539e, 0x7ccefb,0x358ee5,0x4164c3,0x23397d, 0x9ca4ff,0x4559cd,0x283482,0x52cafd,0x2860ba],
        [0xffb693,0xf9654b,0xc63d40,0x7a233d, 0x84db8d,0x30a471,0x217565,0x193d4e, 0xfffabe,0xffd459,0xc88142,0x48c48d,0x235971],
        [0xffb38f,0xe64d55,0xb13051,0x6b233e, 0x7c6981,0x494360,0x35314a,0x241d36, 0xff9782,0xd13852,0x912442,0xe85870,0x8d2649],
        [0xffd1ff,0xc289e8,0x8b61c6,0x513e88, 0xffeeff,0xecd4fc,0xc6a2e7,0x7a569e, 0xff9fc8,0xda4b84,0x933965,0xae65cf,0x5a3382],
        [0xf7ffff,0xcbd2ef,0x93a0c8,0x4d5880, 0x8b9dee,0x545aae,0x403e85,0x2a295a, 0xb5ffe8,0x35c395,0x137171,0x5ccdfa,0x36519f],
        [0xd8e8ff,0x9eaff6,0x7079cc,0x3c4188, 0xfff7f4,0xffcddb,0xe798b8,0x9c506c, 0xff949c,0xe73c53,0x901843,0xf54158,0x952552],
        [0xfff5ac,0xffd352,0xee983c,0xa34a39, 0xff907b,0xf24c48,0xc82a44,0x852040, 0xfffdba,0xffd442,0xb46640,0xf53955,0x982150],
        [0xfff1ff,0xcebdff,0x9986dc,0x554587, 0xadb1fa,0x6466ba,0x444a99,0x292d6a, 0xe5fffa,0x93e1ed,0x5282be,0xb798fb,0x61429f],
        [0xe8ae77,0x9c5939,0x693640,0x391d30, 0xff8e71,0xe64644,0x9f283e,0x621635, 0x86eeaf,0x32a06b,0x125457,0xffc74d,0x8a3f22],
        [0xfffac6,0xffda6d,0xe89c42,0xa65336, 0x91d4ff,0x5383df,0x3752aa,0x2c336e, 0xffafb6,0xea475b,0x8f214b,0x78cdff,0x3b57b0],
        [0xffffbf,0xffdc70,0xeda44a,0xa86441, 0xffffff,0xfff4f1,0xded8f7,0x877eb3, 0xfcb8c3,0xef6681,0x9d3552,0x83d8ed,0x417dab],
        [0xfff8bc,0xefc568,0xbf7b3d,0x774239, 0x65678e,0x33344f,0x28243f,0x1b162d, 0xffb283,0xe96054,0x962d44,0xdb9370,0x963142],
        [0xfffeff,0xe5e3f6,0xb0adcc,0x645684, 0xffffff,0xffedf4,0xe9b2d2,0x935d91, 0x92f4ff,0x479fec,0x355393,0x80daff,0x4363b9],
        [0xffca8c,0xc37346,0x8c403c,0x51293d, 0xff958b,0xe54a5a,0xaa2d4c,0x741e3e, 0xfcfdab,0xf5b638,0xaa5426,0xcd87db,0x6c4097],
        [0xffffff,0xe2efff,0x9caec5,0x556280, 0x7ee9c7,0x32a284,0x266965,0x15394c, 0x7e7893,0x3e3857,0x201f3a,0x60e6ba,0x377765],
        [0xffecfa,0xffb3d7,0xe685b4,0x944e83, 0xc2e8ff,0x92b2f1,0x5f75c3,0x414385, 0xffc9df,0xef6aa3,0x993a7a,0xf288b6,0x96417b],
        [0xfff9c5,0xffde78,0xec9e40,0x995039, 0xf4f1fe,0xe0dcf3,0x9fa7db,0x4c518d, 0x748bed,0x435bb5,0x2f326e,0xffc44a,0xb26c32],
        [0xfffaca,0xffdb77,0xd99445,0x975337, 0xd0a3f2,0x9657be,0x633687,0x412969, 0xffb7cf,0xdc487a,0x96244d,0xd896ee,0x783690],
        [0xffe490,0xffad48,0xe17129,0x8b3432, 0xe5bafb,0x9665c0,0x5f438e,0x38244e, 0xff9c99,0xe04045,0x84274d,0xffad35,0x953527],
        [0xc9ffa1,0x65cd77,0x349165,0x175054, 0x7494b2,0x3b446a,0x282c4b,0x191931, 0xffb487,0xe84045,0x78244a,0x91e472,0x367356],
        [0xffdbed,0xff9dc6,0xce659e,0x7f3468, 0xb36ca8,0x783e85,0x502d68,0x352343, 0xffdd7d,0xff914a,0xab433a,0xff8bb2,0xa03955],
        [0xf8ffff,0xbdd7f5,0x7294d5,0x425487, 0x82c3ed,0x456bc0,0x343f89,0x252957, 0xff9393,0xe44851,0x8f2851,0x75aaff,0x4657a7],
        [0x98829b,0x52425e,0x362c45,0x201825, 0xfff6fa,0xffb5c9,0xd56f9e,0x763855, 0xffd996,0xff9237,0xae4338,0xff767c,0x9c2b4d],
        [0xfce1ff,0xc0a3f3,0x876bcb,0x4a3978, 0xa1a9da,0x424777,0x2e2958,0x1b1937, 0xffa6ac,0xe24260,0x8f2249,0xff535e,0xaf153b],
        [0xffffff,0xdbeafa,0x98b2d8,0x475786, 0x91acfe,0x4361b5,0x304180,0x25275d, 0xffaeac,0xd9455f,0x812449,0x8caaff,0x374497],
        [0x9785ab,0x483a63,0x302341,0x1e1733, 0xffe1f6,0xfb91bd,0xd14780,0x792b5d, 0xff8976,0xd7354e,0x771d43,0xd76d9b,0x822c63],
        [0xffffff,0xece6ff,0xb6b6e6,0x565887, 0xff939b,0xd64b51,0x9f2f47,0x641e3c, 0xfff9fb,0xe1deff,0x8388c1,0xff5e46,0xac2e37]
    ];

    public static Bitmap Paint(int id, Pose p, int f) =>
        id == Chen && p == Pose.Idle && f >= 3 ? new Cel(id, p, 0, f).Paint() : new Cel(id, p, f).Paint();

    sealed partial class Cel(int who, Pose pose, int frame, int tailCel = 0)
    {
        readonly char[,] pixels = new char[36, 44];
        int N => frame - 1;
        bool Step => pose == Pose.Walk;
        bool Air => pose is Pose.Cruise or Pose.Dash or Pose.Approach;
        bool Side => Step || Air;
        bool Turned => Still || Side;
        int Settle => frame == 1 ? 1 : 0;
        bool Grab => pose is Pose.Grab or Pose.Swing;
        bool Alarm => pose is Pose.Fall or Pose.Shock or Pose.Toss;
        bool Sit => pose is Pose.Land or Pose.Rest or Pose.Nap or Pose.Look;
        bool Still => pose is Pose.Idle or Pose.Stand or Pose.Think;
        bool Fairy => who is Dai or Cirno or Lily;
        bool Acting => pose is Pose.Special or Pose.Trick or Pose.Skill or Pose.Treasure or Pose.Flourish;
        int Offset => pose switch
        {
            Pose.Idle or Pose.Think or Pose.Stand => Settle,
            Pose.Walk => frame == 1 ? (Fairy || who == Flandre ? -1 : 0) : 1,
            Pose.Land => frame == 0 ? 1 : 3,
            Pose.Launch => 2 - frame,
            Pose.Rest or Pose.Nap or Pose.Look => 3,
            Pose.Grab => 1,
            Pose.Swing or Pose.Hover => frame == 1 ? 1 : 0,
            Pose.Cruise or Pose.Dash or Pose.Approach => frame == 2 ? 1 : 0,
            _ => 0
        };
        int HeadX => pose switch
        {
            Pose.Think => 1,
            Pose.Walk => 1,
            Pose.Cruise => 3,
            Pose.Dash => 4,
            Pose.Approach => 2,
            Pose.Swing => N * 2,
            Pose.Recover => N,
            Pose.Toss => -2,
            Pose.Skill when who == Suika => 2 * N,
            Pose.Treasure when who == Kaguya => 2 * N,
            Pose.Flourish when who == Yuyuko => N * 2,
            Pose.Trick when who is Rumia or Chen => 2 * N,
            _ => 0
        };
        bool Bow => (who, pose) is (Meiling, Pose.Special) or (Sakuya, Pose.Flourish)
            or (Patchouli, Pose.Treasure) or (Chen, Pose.Treasure) or (Letty, Pose.Skill)
            or (Yukari, Pose.Trick) or (Ran, Pose.Skill) or (Youmu, Pose.Trick)
            or (Keine, Pose.Treasure) or (Reisen, Pose.Trick) or (Kaguya, Pose.Treasure)
            or (Wriggle, Pose.Skill) or (Tewi, Pose.Skill);
        int HeadY => Offset + (who is Tewi or Reisen ? 2 : 0) + (pose == Pose.Look ? frame : pose == Pose.Nap ? 1 :
            Bow && frame == 1 ? 2 : who == Cirno && pose == Pose.Trick && frame == 0 ? 1 : 0);
        bool Shut => Still && (frame == 2 || pose == Pose.Idle && frame == 1 && who is Meiling or Remilia) || pose is Pose.Nap or Pose.Wave ||
            pose is Pose.Land or Pose.Sun && frame == 1 ||
            pose is Pose.Rest or Pose.Hover && frame == 2 ||
            who == Flandre && Grab || Bow && frame != 0 ||
            who == Remilia && pose == Pose.Skill && frame != 0;

        void Dot(int x, int y, char c)
        {
            if ((uint)x < 36 && (uint)y < 44) pixels[x, y] = c;
        }
        void Art(int x, int y, params string[] rows)
        {
            foreach (string row in rows)
            {
                for (int i = 0; i < row.Length; ++i)
                    if (row[i] != '.') Dot(x + i, y, row[i]);
                y++;
            }
        }
        void Line(int x, int y, int r, int b, char c)
        {
            int n = Math.Max(1, Math.Max(Math.Abs(x - r), Math.Abs(y - b)));
            for (int i = 0; i <= n; i++)
                Dot(x + (int)Math.Round((r - x) * i / (double)n),
                    y + (int)Math.Round((b - y) * i / (double)n), c);
        }

        // Local wing coordinates point from the outside of either wing towards the spine.
        void Wings(bool prisms = false)
        {
            if (who is not (Dai or Cirno or Koakuma or Remilia or Flandre)) return;
            int flap = Still ? -Settle : N * (Grab || Air ? 3 : 1);
            for (int side = 0; side < (Side ? 1 : 2); ++side)
            {
                void W(int u, int v, char ink) => Dot(side == 0 ? u : 35 - u, v + Offset, ink);
                void Fan(int x, int y, params string[] rows)
                {
                    foreach (var row in rows)
                    {
                        for (int i = 0; i < row.Length; ++i)
                            if (row[i] != '.') W(x + i, y, row[i]);
                        y++;
                    }
                }
                int h = 15 + flap;
                if (who == Flandre)
                {
                    // A curved iron branch with independently coloured hanging prisms.
                    int PrismHeight(int x) => h + (x < 3 ? 3 - x : x - 2) + (x > 8 ? 2 : 0);
                    if (!prisms) for (int x = 0; x <= 15; ++x)
                    {
                        int y = PrismHeight(x);
                        W(x, y, 'K'); W(x, y + 1, 'M'); W(x, y + 2, 'K');
                    }
                    if (prisms) for (int i = 0; i < 4; i++)
                    {
                        int x = i * 3 + 1;
                        int y = PrismHeight(x) + 3;
                        char crystal = "RtylPQbu"[side * 4 + i];
                        if (i == 3) W(x, y - 1, 'K');
                        W(x, y, 'K'); W(x, y + 1, crystal);
                        for (int k = 2; k <= 4; k++)
                        {
                            W(x - 1, y + k, crystal); W(x, y + k, k == 2 ? 'w' : crystal); W(x + 1, y + k, crystal);
                        }
                        W(x, y + 5, crystal); W(x, y + 6, crystal);
                    }
                }
                else if (who == Cirno)
                {
                    Fan(0, h, "b", "bwb", ".bwwb", ".buwwb", "..buuwwb", "...bbuuub", ".....bbwwb", "........bb");
                    Fan(0, 23 + flap / 2, ".....bbbb", "bbbbbwwwubb", ".bbuuuubb", "...bbbb");
                    Fan(3, 26 + flap / 2, "....bbb", "...bwwb", "..bwub", ".bwub", "buub", "bub", "bb");
                }
                else if (who == Dai)
                {
                    Fan(1, h - 3, ".bbb", "bwwub", "bw..ub", "bu...ub", "bu....ub", ".b...w.ub",
                        ".b.....ub", "..b.w..wub", "...b..w.ub", "....b..wub", ".....b.uwb", "......bbuwb", "........bbb");
                    Fan(2, 24, "....bbbbb", "..bb..wub", ".b..w.ub", "bu...ub", "bu..ub", ".bbb");
                }
                else
                {
                    int x = who == Koakuma ? 2 : 0;
                    Fan(x, h + (who == Koakuma ? 4 : 0),
                        ".K", ".MK", ".MMK", ".MKMMK", "KMPMMMK", "KMzzKMMMK", "KzzzzKMMMMK",
                        "KzMMMKMzzMMK", "KMKKKMKzzzMMK", "KK...KMKzzzzK", "K.....MMKzMMK",
                        "......KMMKMKK", ".......KMKK", "........K");
                }
            }
        }

        void Foot(int x, int y, int tx, int ty)
        {
            for (int i = -1; i <= 1; ++i) Line(x + i, y, tx + i, ty, i == -1 ? 'o' : i == 0 ? 'p' : 's');
            Art(tx - 1, ty - 1, "gWw", "gww", "MVMM", "KMMMK", "KKKKK");
            if (who is Remilia or Flandre) Art(tx - 1, ty + 1, "Vccv", "VvccV");
        }

        void Legs()
        {
            int y = 31 + Offset;
            if (Step)
            {
                Foot(16, y, 16 + N * 4, N == 0 ? 37 : 40);
                Foot(20, y, 20 - N * 4, 40);
            }
            else if (Air)
            {
                Foot(16, y, 9 + N, 36);
                Foot(20, y, 17 + N, 39);
            }
            else if (Sit || Still || Acting)
            {
                int tucked = pose == Pose.Idle && (Fairy || who == Flandre) ? 2 : 0;
                Foot(15, y, 15 - tucked, 40 - tucked); Foot(20, y, 20, 40);
            }
            else
            {
                int kick = Grab && who == Cirno ? 3 : 1;
                Foot(15, y, 13 - N * kick, 38 + N * kick / 2);
                Foot(20, y, 21 + N * kick, 39 - N * kick / 2);
            }
        }

        void Dress()
        {
            int y = Offset + (Sit ? 22 : 25);
            int x = Air ? 6 : Step ? 9 : 8;
            if (who is not (Wriggle or Mokou)) Art(x, y,
                ".....VvccccccvV",
                "....VvcccvccvcvV",
                "...VvccCcvccvcvvV",
                "...VvccCcvccvccvV",
                "..VvccCcvcCccvccvV",
                ".VvcccCvccCccvccvvV",
                ".VvccCcvccCccvccvvV",
                "VvccCcvcccCccvvccvvV",
                "VvvcvcvcccccccvvvcvV",
                "gVvvvvvvccvvvvvvvvVg",
                ".gWVVVVvvvvvvVVVVWg",
                "...gWgWgWgWgWgWgg");
            if (who is Remilia or Flandre)
                Art(x + 1, y + 8, "jjaaaajaaaaaajaaaj", ".gjjjjaaajjjjjjjg", "..gwWwgjjjgwWwg");
            if (who == Cirno)
                Art(x + 2, y + 7, ".w...w....w...w", "Www.Www..Www.Www", ".W...W....W...W");
            if (who == Patchouli)
                Art(x + 3, y + 3, "...v....v..v", "...v....v..v", "..v..v..v..v",
                    "..v..v..v...v", ".v...v..v...v", ".v...v..v...v", "v....v..v....v", "VvvvvvvvvvvvvV",
                    ".gWgWgwgwgWgg", "..gWgWgWgWgg");
            if (who == Meiling)
                Art(x + 5, y + 3, ".Vag.....V", ".Vag.....V", ".Va......V", "Vag......V",
                    "Vag......V", "Va........V", "Va.C......V", "Vaaccccccav", ".VaaaaaaaV", "..VVVVVVV");
            if (who == Sakuya)
            {
                Art(x + (Side ? 8 : 4), y, "...gWWwwg", "..gWwwwwwg", "..gwWWwwwWg", ".gwwwwwwwWg",
                    ".gwwwwwwwWg", ".gwwwwwwwwWg", "gwwwwwwwwwWg", ".gWWwwwwWWg", "..gwWgWgWg");
                Art(x - 2, y, "gWg", "gwwgg", ".gWwwgg", "..gWgg", ".gWg", ".gg");
            }
            if (Air && who is not (Wriggle or Mokou)) Art(2, y + 4 + N, ".....VVv", "...VVccv", ".VVcccv", "VvvvvV", "gwWVV", ".gg");
            int u = Side ? 14 : 12, v = 19 + Offset;
            Art(u, v, ".VgooSSoogV", "gWwwgWWgwwWg", "WvWWwggwWWvW", "VccvgwwgvccV",
                ".VccvvvvccV", ".VvccccccvV", ".VvccccccvV", ".VvvvvvvvvV", ".VvccccccvV");
            if (who == Meiling)
                Art(u + 2, v + 1, "vvaaaaav", "ccvcaccv", "cccaaaac", "cccaccvc", "cccaaccv", ".ccacccv", ".vvavvvv");
            else if (who == Sakuya)
                Art(u + 1, v + 2, "gwwWccWwwg", ".wWvccvWw", ".gwwwwwwg", ".gWwwwwWg", ".gWwwwwWg", "gWWWWWWWWg");
            else if (who is Remilia or Flandre)
                Art(u + 1, v + 7, "jaaaaaaaaj", "jaAjjAAaaj", ".jj..jjjj");
            if (who is Cirno or Koakuma or Flandre)
                Art(u + 4, v + 2, "jAAj", ".aa", "jaa", "jaAa", ".jj");
            else if (who != Meiling)
                Art(u + 3, v + 2, "ja..aj", "jAaaAj", "jjAAjj", "..jj");
            if (who >= Suika) NightDress(x,y,u,v);
            else if (who >= Letty) SpringDress(x,y,u,v);
            if (who == Cirno) Art(u + 4, v + 2, "rRRr", ".RR", "rRR", "rRTR", ".rr");
        }

        // Continuous hair mass behind both braids. Grow from the crown, then
        // separate the tips so a turning head cannot uncover a square join.
        void MeilingHair()
        {
            int x = 7 + HeadX, top = HeadY;
            for (int y = 6; y <= 33; ++y)
            {
                int wind = Air ? Math.Max(0, (y - 10) / 2) : 0;
                int drift = !Still && y > 22 ? N * (y - 22) / 8 : 0;
                int left = x + (y < 14 ? (14 - y) / 2 - 1 : -1 - (y - 14) / 8);
                int right = x + (Side ? 17 : 22) - Math.Max(0, 15 - y) / 2;
                if (!Side && y > 20) right += (y - 20) / 6;
                if (y > 27) right -= (y - 27) / 2;
                if (y > 29) left += (y - 29) / 2;
                for (int u = left; u <= right; ++u)
                {
                    int l = u - left, r = right - u;
                    int end = 30 + ((l / 3 + 1) % 3);
                    if (l == 1 || l == 6 || r == 2) end += 2;
                    if (y > end) continue;
                    char ink = l == 0 || r == 0 || y == end ? 'D'
                        : y >= end - 2 || r == 1 || l == 1 || l == 5 || r == 5 ? 'd'
                        : l < 5 || r < 5 ? 'h' : 'd';
                    Dot(u - wind + drift, top + y, ink);
                }
            }
        }

        void BackLocks()
        {
            if (who >= Suika) { NightBack(); return; }
            if (who >= Letty) { SpringBack(); return; }
            if (who == Meiling) { MeilingHair(); return; }
            if (who is not (Koakuma or Patchouli)) return;
            int x = 6 + HeadX;
            for (int i = 0; i < (Side ? 1 : 2); i++)
            {
                int u = x + i * 16;
                for (int y = 12; y < 31; ++y)
                {
                    int shift = Air ? -(y - 12) / 2 : i == 0 ? Math.Max(0, 16 - y) / 2 : 1 - Math.Max(0, 19 - y) / 2;
                    Art(u + shift, y + HeadY, i == 0 ? "DdhhhdddD" : "DddhhhhdD");
                }
                int n = Still ? 0 : N;
                Art(u - (Air ? 9 : 0), 29 + HeadY + n, "DdhhhdddD", "DhhddhdD", "ddDDhdD", "D..ddD", "...D");
            }
        }

        void Eye(int x, int y, bool far = false)
        {
            if (Shut)
                Art(x, y, "pss", "sss", "sss", far ? "KKs" : "sKK", "opp");
            else if (Alarm || who == Meiling && Grab)
                Art(x, y, "KKK", "www", "wKw", "www", "opp");
            else if (Turned)
            {
                // Preserve both full five-row eyes. The pupils follow the hand, not the viewer.
                Art(x, y, "KKK", "wiK", "wKi", "wIi", far ? "wpS" : "pww");
            }
            else if (pose is Pose.Look or Pose.Treasure)
                Art(x, y, "pss", "KKK", "wiK", "wIK", "opw");
            else if (far)
                Art(x, y, "KKK", "iIK", "KiW", "iIw", "wwp");
            else
                Art(x, y, "KKK", "KIi", "WiK", "wIi", "pww");
        }
        void Head()
        {
            int x = 7 + HeadX, y = 3 + HeadY;
            Art(x, y,
                ".......DDDDDDDD",
                ".....DDhhhhhhhhDD",
                "....DhhhhhhhhhhhhD",
                "...DhhhhhhhhhhhhhhD",
                "..DhhHhHhhhhHhhhHhhD",
                "..DhHhHhdhhhdhHHhHhD",
                ".DhhhhhdhhhhhhdhhhhhD",
                ".DhhhhddhhhhhhhddhhhD",
                ".DhhhdhhddhhhhdhdhhhD",
                "DhhhhddDhddhhdDhdhhhhD",
                "DhhhdhsodhhddhdoshhhhD",
                "DhhddssspdhdhpsssdhhhD",
                "DhdhdspsssdhdsspsohhdD",
                ".DhdhpssssspSSssphhdD",
                ".DdhhdssssssssssdhhdD",
                ".DdhdDopsssssspoDdhdD",
                "..DhdDDooppppooDDdhdD",
                "..DdD..DDooooDD..DdD",
                "...D...D......D...D");
            {
                if (Air && who != Yuyuko) Art(x - 5, y + 11 + N, "....Ddhhd", "..Ddhhhd", ".Ddhhdd", "DddDDD");
                // Individual fringe patterns against the same rounded cheek line.
                switch (who)
                {
                    case Mystia:
                    case Suika:
                    case Chen:
                    case Alice:
                    case Yuyuko:
                    case Rumia:
                    case Flandre:
                        Art(x + 8, y + 6, "dhhhhhhh", "hdhhhhhd", "hhddhhd", "dhhddd", "pdhhds", "spdds", "ssps");
                        break;
                    case Mokou:
                    case Eirin:
                    case Wriggle:
                    case Lunasa:
                    case Ran:
                    case Yukari:
                    case Sakuya:
                    case Meiling:
                        Art(x + 6, y + 6, "hhhdhdhhhh", "hhdhdhdhhh", "ddhdhdhdhh", "dhddpdhdhd", "ddspspdhdd", "pssssspdd", "sssssssp");
                        break;
                    case Kaguya:
                    case Tewi:
                    case Youmu:
                    case Koakuma:
                    case Patchouli:
                        Art(x + 5, y + 6, "hhhdhhhhdhhh", "hhdhhhhdhhhh", "hhdhhhdhhhhd", "ddddddhddddd", "spppppdppppp", "sssssspsssss", "ssssssssssss");
                        break;
                    case Cirno:
                        Art(x - 1, y + 10, "DhhD", "Dhd", "DhD", "dhD", "dD", "D");
                        Art(x + 19, y + 10, "dhhD", ".dhD", ".dhD", ".Dhd", "..Dd", "...D");
                        break;
                }
                if (Turned)
                {
                    // Turn the cheeks and fringe three quarters towards the object.
                    Art(x + 5, y + 10, "hhs", "hdp", "hdp", "hdp", "dhp", "Dop", "DDo");
                    Art(x + 15, y + 11, "sss", "sss", "sss", "ssp", "spD");
                }
                Eye(x + (Turned ? 8 : 6), y + 10);
                Eye(x + (Turned ? 14 : 13), y + 10, true);
                if (pose == Pose.Shock) Art(x + 10, y + 14, "rr", "RT");
                if (Grab && who == Dai) { Dot(x + 6, y + 14, 'u'); Dot(x + 15, y + 14, 'u'); }
            }
            if (who is Meiling or Sakuya)
            {
                int length = who == Meiling ? 4 : 2;
                for (int i = 0; i < (Side ? 1 : 2); ++i)
                {
                    int u = x + (Side ? 3 : i == 0 ? 2 : Turned ? 17 : 16), v = y + 14;
                    for (int k = 0; k < length; ++k)
                    {
                        Art(u, v, "DhhD", "dhHdD", ".DhdD");
                        v += 2;
                        u += Air ? -2 : 0;
                    }
                    Art(u, v, "jAAaj", ".jaj", ".dhd", ".DdD", "..D");
                }
            }
            Hat(x, y - 3);
        }

        void Hat(int x, int y)
        {
            if (who >= Suika) { NightHat(x,y); return; }
            if (who >= Letty) { SpringHat(x,y); return; }
            switch (who)
            {
                case Rumia:
                    Art(x, y + 4, ".rrr", "rRTRr...rr", "rRRRRrrrRTrr", ".rRrRRRRRRr", "..rRrRrrrRr", ".rRr..Rr.rr", ".rr....r");
                    break;
                case Dai:
                    Art(x - 5, y + 4, "...DDDDD", ".DDhhHhhDD", "DdhHhhhhhhD", "DhhhhhddhdD", "dhhhhdDdddD",
                        "dhhhdD.DD", "dhhdd", "DhdD", "DddD", ".DdD", "..DD");
                    Art(x - 2, y + 3, "..jj....jj", ".jAAjjjjAAj", ".jaaaAjaaaj", ".jajaaaajj", "..jjaaj.j", "..ja.jaj", ".jaj..jaj");
                    break;
                case Cirno:
                    Art(x - 1, y + 1, ".jjjjj............jjjjj", "jAaAAajjj......jjjaAAAaj", "jAaaaaaaajjjjjjaaaaaaaAj",
                        "jaaaaaaajaaaaaajaaaaaaaj", "jaaaaaajDDDDDDDDjaaaaaaj", "jaaaajDDhhhhhhhhDDjaaaaj", ".jjjDhhhhhHhhhHhhhDjjjj");
                    break;
                case Meiling:
                    Art(x - 1, y, "........VVVVVVVV", ".....VVVccccccccVVV", "...VVccCcCCCCcccccV", "..VccCcccccccccvcvvV",
                        ".VcccccccvcvccccvvvV", ".VvccccvvvvvvvvvvvV", "..VvvVVVVVVVVVVVvvV", "...VVhhhhhhhhhhdVV");
                    Art(x + 9, y + 1, "..a", "..A", "aaAaa", ".aAa", ".a.a");
                    break;
                case Koakuma:
                    for (int i = 0; i < 2; i++)
                    {
                        int u = x + (i == 0 ? -5 : 17);
                        if (Grab) Art(u, y + 8, "KKKKKKKKK", "KMMMMMMK", ".KKMKKK", "...K");
                        else if (i == 0) Art(u, y + 2, "K", "KMK", "KMMK", "KMMMMKKK", ".KzMMMMKK", ".KKMMzzMK", ".K..KMKK", "....K");
                        else Art(u, y + 2, "........K", "......KMK", ".....KMMK", ".KKKMMMMK", "KKMMMMzK", "KMzzMMKK", ".KKMK..K", "....K");
                    }
                    break;
                case Patchouli:
                    Art(x - 1, y, ".......VVVVVVVVV", "....VVVccCCCcccvVVV", "...VccCCccccccccccvV", "..VccCcccccccccccccvV",
                        ".VccCccccvccvcccvcccvV", "VcccvvvvccccccccvvvvcvV", "gvcccvvggwwggwwgvvcccvV", ".gWgwwWgghhhdggWgwwWgg",
                        "..gWgWghhhhhhhhhgWgWg");
                    Art(x + 4, y + 1, "..yyy", ".yY", "yY", "yY", "yY....Y", ".yY..Y", "..yyy");
                    Art(x + 16, y + 3, "jjj...jj", "jAaj.jaaj", "jaaAjaaj", "jajAajj", ".jj.jaj", ".aj..jj");
                    Art(x + 1, y + 16, "bbbb", "buub", "bbbb", "DhhD", "DhhD", "DddD");
                    if (!Side) Art(x + 17, y + 16, "jjjj", "jaaj", "jjjj", "DhhD", "DhhD", "DddD");
                    break;
                case Sakuya:
                    Art(x, y + 1,
                        ".......gg..gg", "....gggwwggwwgggg", "...gwwgwWgWwwgwwWg", "..gwWwgWWWWWWgwwWgg",
                        ".gWwwgMMKKKKKKMMgwwg", "gwwgMMhhhhhhhhhhMMgwg", "gWgMhhhhhhhhhhhhhhMgWg", ".gMhhhhhhhhhhhhhhhhMg");
                    break;
                case Remilia:
                case Flandre:
                    Art(x - 2, y, ".........gggggggg", "......gggwwwwwwwwgg", "....ggwwwwwwwwwwwwwgg", "...gwwwwwWWwwwwwwwwWwg",
                        "..gwWwwwwwwwwwwwwwwwWwg", ".gWwwWWWWWWWWWWWWWWwWWwg", ".grrrRRRRRRRRRRRRRRrrrgg", "gwwWgWWgwwWggwwWgWWgwwWwg",
                        ".gWgWggWgWghhgWgWggWgWgg");
                    if (who == Flandre)
                    {
                        Art(x - 4, y + 7, "..DDDDD", ".DhhHhdD", "DhHhhhhdD", "DhhhhhddD", ".dhhhddd", ".DhhhddD",
                            "..dhhhdD", "..Dhhhhd", "..Ddhhhd", "..Ddhhd", ".DdhhdD", ".DddD", ".DD");
                        Art(x - 5, y + 6, "rrr...rr", "rRTRrrRRr", "rRRRTRRRr", ".rrRRRrr", "..rRrRr", ".rRr..Rr");
                    }
                    else Art(x + 14, y + 2, ".rrr....rr", "rRTRrr.rRRr", "rRRRTRrRTRr", "rRRRRTRRRRr", ".rRrRrRrrr",
                        "..rrRrRr", "..rRr.rRr", ".rRr...rRr", ".rr.....rr");
                    break;
            }
        }

        void Arm(int x, int y, int tx, int ty)
        {
            bool longSleeve = who is Rumia or Koakuma or Patchouli or Letty or Lunasa or Merlin or Lyrica or Yuyuko or Ran or Yukari or Keine or Reisen or Eirin or Kaguya;
            bool horizontal = Math.Abs(tx - x) > Math.Abs(ty - y);
            string inks = longSleeve ? "Vccv" : "ops";
            for (int i = 0; i < inks.Length; ++i)
            {
                int dx = horizontal ? 0 : i - 1, dy = horizontal ? i - 1 : 0;
                Line(x + dx, y + dy, tx + dx, ty + dy, inks[i]);
            }
            if (longSleeve) Art(x - 2, y - 1, ".Vvv", "VcCcv", "Vcccv", ".Vvv");
            else Art(x - 2, y - 1, ".gWg", "gWwwg", "gwwwW", ".gWWg", "..gg");
            if (who == Meiling) Art(x - 2, y, "Vcccv", "VCCcv", ".VavV");
            if (longSleeve)
                Art(tx - 2, ty - 1, ".gWWg", "gWWWg", ".gWg");
            Art(tx - 1, ty - 1, "ops", "pss", ".po");
        }

        void QuietArms()
        {
            int y = Offset;
            if (pose == Pose.Think)
            {
                // Rest the elbow on the other forearm, palm under the chin.
                Arm(22, 22 + y, 18, 27 + y);
                Arm(16, 22 + y, 18, 26 + y);
                for (int k = -1; k <= 1; k++)
                    Line(18 + k, 26 + y, 22 + k, 21 + y, who is Patchouli or Koakuma or Rumia ? "Vvc"[k + 1] : "ops"[k + 1]);
                Art(21, 19 + y, ".pp", "pss", "ops", "gWW");
                return;
            }
            if (pose == Pose.Stand || who == Meiling)
            {
                {
                    Arm(13, 22 + y, 11, 29 + y);
                    Arm(22, 22 + y, 24, 29 + y);
                }
                if (who == Meiling && pose == Pose.Idle)
                    Art(21 + Settle, 1 + y, "...ll", ".Allj", "jaj");
                return;
            }

            void Near(int x, int v) => Arm(13, 22 + y, x, v);
            void Far(int x, int v) => Arm(22, 22 + y, x, v);
            switch (who)
            {
                case Rumia:
                    // Arms down, watching a little patch of night drift past her sleeve.
                    Near(11, 29 + y); Far(24, 29 + y);
                    Art(28 + Settle, 23 - Settle, "..MMM", ".MKKKM", "MKKKKKK", "MKwKwKK", ".MKKKM", "...MM");
                    Dot(32 + Settle, 22 - Settle, 'M');
                    break;
                case Dai:
                    Near(14, 26); Far(22 + Settle, 25);
                    Art(13, 24, "....ll..ll", "l..l..ll.l", ".ll..l..l", "...ll.ll");
                    void Daisy(int x, int v) => Art(x, v, ".w", "wyw", ".W");
                    Daisy(13, 23 + Settle); Daisy(17, 25); Daisy(20 + Settle, 22);
                    break;
                case Cirno:
                    Far(27, 26 + y); Near(21, 27 + y);
                    Art(21, 20 + y, "....b...b", "....ub.ub", "....buubu", "..bbwwwwb", ".bwwwRwwub", "bwwwwwuuub", "buwwuuuub", ".bbbbbbb");
                    Art(20, 26 + y, "ops", ".ss");
                    break;
                case Koakuma:
                    Near(12, 27); Far(23, 24 + y);
                    Art(12, 23, "VYYYYYYYYV", "VwwwwwwwwV", "VrRRrRRRrV", "VrRryyrRrV", "VrryYYyrrV", "VrRryyrRrV", "VrrrrrrrrV", "VyyyyyyyyV", "VVVVVVVVVV");
                    Art(18, 21 + Settle, "yyy", "YwY", "YgY", "YYY", "y.y");
                    Art(21, 23 + y, "sp", "sso", ".po");
                    break;
                case Patchouli:
                    Far(27, 27 + y); Near(17, 28 + y);
                    Art(15, 23 + y, ".YwwY....YwwY", "YwwwwY..YwwwwY", "YwggwwYYwwggwY", "YwwwwwwwwwwwwY", "jryrrrryyrryrj", ".jrrrrryrrrrj", "..jjjjjyjjjj");
                    if (frame == 1) Art(20, 21 + y, "...gY", "..gww", ".gwwY", "gwwY", "gY");
                    Art(16, 27 + y, "ops", "pss", ".po");
                    break;
                case Sakuya:
                    Near(19, 27 + y); Far(25, 27 + y);
                    Art(19, 22 + y, "Y....y", ".y..y", "..yy");
                    Art(21, 22 + y, "..yyy", ".ywwwy", "ywwKwwy", "ywKwwwy", "ywwwwwy", ".ywwwy", "..yyy");
                    Dot(24 + Settle, 25 + y, 'K');
                    Dot(25 + Settle, 25 + y, 'M');
                    Art(20, 26 + y, "ops", "pss", ".po");
                    break;
                case Remilia:
                    Near(16 + Settle, 25); Far(21, 27);
                    Art(14, 22 + y, ".K....K", ".KM..MK", ".KKMMKK", "KzMMMMzK", "KMpMMpMK", ".KMMMMK", "..KKKK");
                    Art(14 + Settle, 26 + y, "os", "pss", ".po");
                    break;
                case Flandre:
                    Near(14, 27); Far(22, 24 + y);
                    Art(14, 25, ".uub.Yyy", ".ubb.yyt", ".bbb.ttt", "QQP.lll", "QPP.llj", "PPz.ljj");
                    Art(17 + Settle, 22 + Settle, ".Y", "YyY", ".t");
                    Art(20, 23 + y, ".sp", "sso", ".po");
                    break;
            }
        }

        bool Book => who is Koakuma or Patchouli && (pose is Pose.Walk or Pose.Cruise);
        void Arms()
        {
            int y = Offset;
            if (who >= Suika && (pose == Pose.Idle || Acting)) { NightArms(); return; }
            if (who >= Letty && (pose == Pose.Idle || Acting)) { SpringArms(); return; }
            if (Still) { QuietArms(); return; }
            if (Side)
            {
                int hand = Step ? 18 + N * 5 : 24;
                int ht = Step ? 29 : 24 + N;
                if (who == Rumia) { hand = 31; ht = 22 + N; }
                if (who == Cirno && Air) { hand = 22; ht = 24; }
                if (who == Remilia && Step) { hand = 12; ht = 27; }
                if (Book) { hand = 21; ht = 27; }
                Arm(17, 22 + y, hand, ht + y);
            }
            else
            {
                (int l, int t, int r, int b) = pose switch
                {
                    Pose.Grab or Pose.Swing when who == Rumia => (3, 22 + N, 32, 22 - N),
                    Pose.Grab or Pose.Swing when who is Dai or Sakuya => (16, 24 + N, 20, 24 - N),
                    Pose.Grab or Pose.Swing when who == Meiling => (9, 20 + N, 26, 20 - N),
                    Pose.Grab or Pose.Swing => (7, 15 + 2 * N, 28, 15 - 2 * N),
                    Pose.Fall or Pose.Toss or Pose.Shock => (5, 18 + 2 * N, 30, 18 - 2 * N),
                    Pose.Wave => (12, 28, 30 + N, 15 + N),
                    Pose.Treasure => (12, 27, 23, 27),
                    Pose.Rest or Pose.Look or Pose.Land or Pose.Nap => (15, 25, 20, 25),
                    Pose.Approach or Pose.Launch or Pose.Recover => (9 - N, 23 + N, 26 + N, 23 + N),
                    _ when Acting => (12, 27, 26, N == 0 ? 23 : N < 0 ? 26 : 25),
                    _ when Book => (12, 27, 23, 27),
                    Pose.Hover when who == Rumia => (3, 22, 32, 22),
                    _ when who == Cirno => (14, 27, 21, 27),
                    _ when who is Dai or Sakuya or Remilia => (16, 27, 19, 27),
                    _ => (10, 28, 25, 28)
                };
                Arm(13, 22 + y, l, t + y); Arm(22, 22 + y, r, b + y);
            }
            if (Book)
            {
                int x = Side ? 21 : 12;
                if (who == Patchouli) Art(x, 24 + y, ".YwwY...YwwY", "jyyyyYwYyyyyj", "jrRrrryrrrRrj", "jrYyrryrryYrj", "jrRrrryrrrRrj", "jjjjjjyjjjjjj");
                else Art(x + 1, 23 + y, "VVVVVVVVVV", "VyyyyyyyyV", "VrrrrrrrrV", "VrrryyrrrV", "VrryYYyrrV", "VrrryyrrrV", "VrrrrrrrrV", "VyyyyyyyyV", "VVVVVVVVVV");
            }
        }
        void Marks()
        {
            if (pose == Pose.Nap) Art(27 + 2 * frame, 5 - frame * 2, "wwww", "..w", ".w", "wwww");
            if (pose == Pose.Look) Art(28, 4, ".KKK.", "KyyyK", "KyKyy", "..KyK", ".KyK", ".KK", ".KyK");
            if (pose == Pose.Shock) Art(31, 1 + frame, "KKK", "KyK", "KyK", "KyK", "KKK", "...", "KyK");
            if (pose == Pose.Wave) Art(32, 9 + N, ".y", "ywy", ".y");
            if (pose == Pose.Dash) { Line(0, 24, 4 + frame, 24, 'w'); Line(1, 26, 7 - frame, 26, 'C'); }
            if (pose == Pose.Cruise && Fairy) Art(2 + frame, 35 - frame, ".w", "uwu", ".w");
            if (pose is Pose.Fall or Pose.Toss or Pose.Swing)
                for (int i = 0; i < 3; ++i)
                {
                    int a = i == 1 ? 33 : 2 + i * 2, b = (frame * 12 + i * 7) % 32;
                    Line(a, b, a, b + 4, 'W');
                }
            if (pose is Pose.Launch or Pose.Recover)
                Art(3 + frame, 37 - frame, "ww..W", "..WW");
        }

        int Ink(char c) => c switch
        {
            'h' when Hakutaku => 0xc2f5da,
            'd' when Hakutaku => 0x60b9a0,
            'c' when Hakutaku => 0x39a77d,
            'v' when Hakutaku => 0x23705c,
            'V' when Hakutaku => 0x1c4552,
            's' => 0xffe6de,
            'o' => 0xc15d55,
            'p' or 'S' => 0xffb39c,
            'w' => 0xffffff,
            'W' => 0xd7e0f2,
            'g' => 0x8389a6,
            'K' => 0x231f35,
            'M' => 0x493d64,
            'R' => 0xf53a45,
            'T' => 0xff9884,
            'r' => 0xa02038,
            't' => 0xff924b,
            'y' => 0xffd549,
            'Y' => 0xfff9aa,
            'l' => 0x8cf459,
            'b' => 0x4cade2,
            'u' => 0x9cffff,
            'z' => 0x885ec5,
            'P' => 0xff77b5,
            'Q' => 0xc998ff,
            _ => dyes[who - 2]["HhdDCcvVAajIi".IndexOf(c)]
        };

        public Bitmap Paint()
        {
            BackLocks(); Wings(); Legs(); Dress(); Head();
            if (who == Flandre) Wings(prisms: true);
            Arms();
            if (who>=Suika) NightDetails();
            else if (who>=Letty) SpringDetails();
            Marks();
            var cel = new Bitmap(72, 88);
            for (int y = 0; y < 44; ++y) for (int x = 0; x < 36; ++x)
            {
                char c = pixels[x, y];
                if (c == '\0') continue;
                Color ink = Color.FromArgb(unchecked((int)0xff000000) | Ink(c));
                for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) cel.SetPixel(x * 2 + i, y * 2 + j, ink);
            }
            return cel;
        }
    }
}
