// Shared cast cels. All drawing here runs at export time on the same 36 x 44 grid as PixelArt.
static partial class CastArt
{
    const int Rumia = 2, Dai = 3, Cirno = 4, Meiling = 5, Koakuma = 6, Patchouli = 7,
        Sakuya = 8, Remilia = 9, Flandre = 10;

    // H h d D = hair; C c v V = clothing; A a j = accent; I i = eye.
    static readonly int[][] dyes = [
        [0xfff6bf,0xffda65,0xed983b,0x995337, 0x625979,0x3c3955,0x302b46,0x201f37, 0xff9189,0xec4147,0x962039,0xe45045,0x852339],
        [0xe0fda3,0x95df68,0x41ae6d,0x236472, 0x86acff,0x4d72c7,0x39509c,0x333272, 0xfff6ac,0xffd14c,0xb1693b,0x68befc,0x30488e],
        [0xcafaff,0x79dafa,0x4f9be4,0x3a539e, 0x7ccefb,0x358ee5,0x4164c3,0x23397d, 0x9ca4ff,0x4559cd,0x283482,0x52cafd,0x2860ba],
        [0xffb693,0xf9654b,0xc63d40,0x7a233d, 0x97d48a,0x469459,0x26644c,0x193d3d, 0xfffabe,0xffd459,0xc88142,0x60b7ef,0x275382],
        [0xffb38f,0xe64d55,0xb13051,0x6b233e, 0x7c6981,0x494360,0x35314a,0x241d36, 0xff9782,0xd13852,0x912442,0xe85870,0x8d2649],
        [0xffd1ff,0xc289e8,0x8b61c6,0x513e88, 0xffeeff,0xecd4fc,0xc6a2e7,0x7a569e, 0xff9fc8,0xda4b84,0x933965,0xae65cf,0x5a3382],
        [0xf7ffff,0xcbd2ef,0x93a0c8,0x4d5880, 0x8b9dee,0x545aae,0x403e85,0x2a295a, 0xb5ffe8,0x35c395,0x137171,0x5ccdfa,0x36519f],
        [0xd8e8ff,0x9eaff6,0x7079cc,0x3c4188, 0xffffff,0xfff5f8,0xf6c9d9,0x9c627e, 0xff949c,0xe73c53,0x901843,0xf54158,0x952552],
        [0xfff5ac,0xffd352,0xee983c,0xa34a39, 0xff907b,0xf24c48,0xc82a44,0x852040, 0xfffdba,0xffd442,0xb46640,0xf53955,0x982150],
        [0xffefff,0xe2c8ff,0xb9a1e2,0x735591, 0xadb1fa,0x6466ba,0x444a99,0x292d6a, 0xe5fffa,0x93e1ed,0x5282be,0x789ae8,0x4f509e],
        [0xe8ae77,0x9c5939,0x693640,0x391d30, 0xff8e71,0xe64644,0x9f283e,0x621635, 0x86eeaf,0x32a06b,0x125457,0xa5694b,0x602f2f],
        [0xfffac6,0xffda6d,0xe89c42,0xa65336, 0x91d4ff,0x5383df,0x3752aa,0x2c336e, 0xffafb6,0xea475b,0x8f214b,0x78cdff,0x3b57b0],
        [0xffffbf,0xffdc70,0xeda44a,0xa86441, 0xffffff,0xfff4f1,0xded8f7,0x877eb3, 0xfcb8c3,0xef6681,0x9d3552,0x83d8ed,0x417dab],
        [0xfff8bc,0xefc568,0xbf7b3d,0x774239, 0x65678e,0x33344f,0x28243f,0x1b162d, 0xffb283,0xe96054,0x962d44,0xfbc84c,0x90551d],
        [0xf8faff,0xb9ccf6,0x859aca,0x545a96, 0xfffaff,0xffe5ef,0xf3b6d3,0x935d91, 0x92f4ff,0x387cd0,0x324098,0x80daff,0x4363b9],
        [0xffe8c8,0xe9b788,0xbf795c,0x834439, 0xff958b,0xe54a5a,0xaa2d4c,0x741e3e, 0xa5ff98,0x3fcc79,0x197153,0xa57052,0x62372e],
        [0xffffff,0xe2efff,0x9caec5,0x556280, 0x7ee9c7,0x32a284,0x266965,0x15394c, 0x7e7893,0x3e3857,0x201f3a,0x60e6ba,0x377765],
        [0xffecfa,0xffb3d7,0xe685b4,0x944e83, 0xc2e8ff,0x92b2f1,0x5f75c3,0x414385, 0xffc9df,0xef6aa3,0x993a7a,0xf288b6,0x96417b],
        [0xfff9c5,0xffde78,0xec9e40,0x995039, 0xffffff,0xfff7ff,0xdcd5f1,0x605691, 0x748bed,0x3649a6,0x252765,0xffc44a,0xb26c32],
        [0xfffaca,0xffdb77,0xd99445,0x975337, 0xd0a3f2,0x9657be,0x633687,0x412969, 0xffb7cf,0xdc487a,0x96244d,0xd896ee,0x783690],
        [0xffdaa0,0xf09757,0xc15839,0x803036, 0xe5bafb,0x9665c0,0x5f438e,0x38244e, 0xff9c99,0xe04045,0x84274d,0xe58642,0x8f442e],
        [0x9dfadd,0x40b9a4,0x237887,0x1d3651, 0x555372,0x323451,0x24243c,0x191931, 0xffb487,0xe84045,0x78244a,0x66dbc9,0x24546c],
        [0xffd8e1,0xf89ab9,0xc85b89,0x7f3468, 0xc76a80,0x933955,0x67253e,0x391a36, 0xffeaf8,0xffbadb,0x973f72,0x7a5a72,0x38233f],
        [0xf8ffff,0xcfe0fd,0x8b9ed8,0x50548a, 0x6784de,0x384ba4,0x302d76,0x201e50, 0xff9393,0xe44851,0x8f2851,0xcf505c,0x82253d],
        [0x98829b,0x52425e,0x362c45,0x201825, 0xfff6fa,0xffb5c9,0xd56f9e,0x763855, 0xffd996,0xff9237,0xae4338,0xff767c,0x9c2b4d],
        [0xfce1ff,0xc0a3f3,0x876bcb,0x4a3978, 0x767598,0x393550,0x292543,0x19172e, 0xffa6ac,0xe24260,0x8f2249,0xff535e,0xaf153b],
        [0xffffff,0xe8efff,0xadbada,0x57648d, 0x617bde,0x283e90,0x192764,0x121539, 0xff686a,0xd43148,0x831933,0x75708a,0x342a49],
        [0x85779d,0x403553,0x302341,0x1e1733, 0xffe1f6,0xfb91bd,0xd14780,0x792b5d, 0xec5360,0xa7213f,0x631831,0xb47b64,0x572f42],
        [0xffffff,0xece6ff,0xb6b6e6,0x565887, 0xee5050,0xc8223e,0x971631,0x581932, 0xfff9fb,0xe1deff,0x8388c1,0xff5e46,0xac2e37],
        // TH09 · hair, fabric, contrasting fabric or accessory, iris.
        [0xfff9d1,0xffd875,0xe99054,0x963d54, 0x7d658b,0x3a304b,0x28213c,0x1b1932, 0xff8f98,0xd92c4a,0x841634,0x75bdff,0x444292],
        [0xd7ffac,0x70cb69,0x30925f,0x205052, 0xff7773,0xd33852,0x912238,0x601837, 0xfff6b7,0xf5c555,0xba5e39,0xfb595d,0xb12138],
        [0x665679,0x383148,0x27243a,0x17182b, 0x686285,0x373346,0x252137,0x15152c, 0xff7362,0xe62337,0x911236,0xff5636,0xbf1537],
        [0xffaa96,0xf2585f,0xc52451,0x762445, 0x8ac6ea,0x4989c2,0x354f90,0x282950, 0xffeb91,0xe9ac44,0x994339,0xf47369,0xb02a50],
        [0xb1fabb,0x52bf92,0x2c7a78,0x22455b, 0x5573b3,0x2c366b,0x242349,0x161535, 0xfff6af,0xf7cd60,0xb0673c,0x66e1cb,0x28817c],
        // TH10
        [0xfffeb3,0xffdc65,0xe99542,0x96403c, 0xff9953,0xbc3b30,0x812438,0x4b1b30, 0xffef9e,0xffcb58,0xd97832,0xf9915c,0xc9502d],
        [0xffef9a,0xffb94d,0xe67235,0x953638, 0xff7862,0xc43534,0x852336,0x501f34, 0xffc569,0xd17f39,0x773238,0xffbf4c,0xae4b2d],
        [0x8df9cb,0x279979,0x14616a,0x19354a, 0xff7d8b,0xe23b5b,0x98264b,0x561c3d, 0xffb3cb,0xf1779e,0x732c56,0x51e8c5,0x148675],
        [0xc5f5ff,0x659fe1,0x3365b2,0x2a386d, 0xbfeafe,0x6494d7,0x4964ac,0x273061, 0xb7e785,0x57975d,0x2a504e,0x80dffc,0x3071ce],
        [0xffffff,0xf4f3ff,0xbac1e6,0x62608a, 0x6d6d88,0x37344f,0x242340,0x1c1736, 0xff8b72,0xe43044,0x8d1d3e,0xff6a4b,0xc72038],
        [0xbfffa0,0x72da86,0x29a485,0x276273, 0x85dbff,0x4287db,0x3358b7,0x202e7a, 0xa9ec64,0x65bd4a,0x358447,0x44e3c9,0x228579],
        [0xb7a4f8,0x7060bb,0x443a88,0x2b2355, 0x90c7ec,0x5082b3,0x345080,0x212454, 0xff7262,0xda3452,0x84203d,0xff6660,0xb42847],
        [0xfffcd2,0xffe483,0xeeb653,0xb46546, 0x948eea,0x5a52aa,0x3f337b,0x242058, 0xfff6bf,0xeebf67,0xa66044,0xd1a5ff,0x6b47aa],
        // TH10.5 · Iku's silk and Tenshi's apricot skies
        [0xdba9ff,0x9658c5,0x613993,0x35255f, 0xff7193,0xc72453,0x89163d,0x441636, 0x9881af,0x524264,0x28223e,0xff6060,0xa01e42],
        [0x98f6ff,0x449bef,0x3163c4,0x222f7c, 0xa7e9ff,0x47a4e0,0x2155b5,0x222a63, 0xffef7f,0xff698c,0xb82654,0xf8415b,0xb51a44],
        // TH11
        [0xaffce6,0x51c9ae,0x178279,0x154157, 0xf4c477,0xc68144,0x965338,0x5a353a, 0xffd3e1,0xf56483,0x982137,0xff707b,0xa41d49],
        [0xfff7b9,0xffcc63,0xde8a39,0x86433b, 0xc28a53,0x935037,0x602e31,0x391e32, 0xffeda1,0xffbc32,0x9b491f,0xde7431,0x802933],
        [0xfff5b9,0xf5cb77,0xc98652,0x6c3d36, 0x95d5d8,0x458692,0x285286,0x282844, 0xd3b2ff,0x9254be,0x603475,0x87ff94,0x159356],
        [0xffffc1,0xffde6b,0xed953e,0x9f4336, 0xb6f8ff,0x6dc8ee,0x5488cd,0x36518e, 0xff906b,0xed302d,0x991537,0xff6853,0xa91422],
        [0xffd6e6,0xff89b1,0xea4f94,0x8a2e65, 0xfff6ad,0xfcc55d,0xe1884c,0x8d3c59, 0xcbeaff,0x91b9f7,0x4d5493,0xd662b6,0x783574],
        [0xffaa76,0xe83e36,0xb21e31,0x6a1d3d, 0x44708b,0x24425c,0x182942,0x161830, 0xa6fef1,0x39d4c9,0x256476,0xf45449,0x9f1939],
        [0x71759c,0x3b3b59,0x27253e,0x171529, 0xb5ef6d,0x66b751,0x267e52,0x19433b, 0xffdc69,0xe78931,0x99412c,0xff5947,0xb71226],
        [0xd6ffe0,0x89dcb2,0x57a492,0x304f69, 0x9ad759,0x53b04e,0x2e774f,0x1c4345, 0xfff99c,0xffce38,0xb26732,0x7ce8a3,0x247e68],
        // TH12 · Treasure Ship
        [0xe3e7f5,0xa9a7b5,0x696579,0x40374e, 0xaba7b2,0x6e6474,0x484052,0x2d283b, 0xfa9491,0xa73947,0x611f3b,0xf25143,0x9b122f],
        [0xacf9ff,0x39ccd4,0x158ab4,0x24527e, 0x87f7ee,0x31c4c4,0x1a859e,0x233d70, 0xffae99,0xfd524e,0xa52045,0x7bd6ff,0x2486d4],
        [0xbbadff,0x786dd7,0x5446a2,0x33265f, 0xa8beff,0x547fc9,0x384d9a,0x232760, 0xfffab6,0xe5aa40,0x875236,0xd0874a,0x864034],
        [0x83a0bc,0x3f5069,0x27324d,0x171e38, 0xffffff,0xe7f4fe,0xabc9df,0x31517b, 0x7ee685,0x268869,0x125451,0x76e1b4,0x2d8c7b],
        [0xfff3ad,0xffbf55,0xed733a,0x923334, 0xffdf82,0xf89736,0xbd4726,0x542738, 0xffefa8,0xd53037,0x842534,0xff7642,0xc7242a],
        [0xe9c2ff,0xb182e6,0x844aae,0x48296f, 0x79769a,0x433c60,0x2e253d,0x1a1528, 0xffefa7,0xffb854,0xbe5528,0xffb060,0x9c3b60],
        [0x7587af,0x464972,0x29294e,0x16152b, 0x615a80,0x363356,0x26213d,0x151326, 0xff9d87,0xe82436,0x991739,0xff5345,0xa51c38]
    ];

    public static Bitmap Paint(int id, Pose p, int f) => Body(id,p,f).Paint();

    static Cel Body(int id,Pose p,int f) => p switch
    {
        Pose.Walk => new Cel(id,p,Stride.At(f).Key,step:Stride.At(f)),
        Pose.Sit when f == 0 => new Cel(id,Pose.Stand,0),
        Pose.Sit => new Cel(id,p,f is 6 or 8 ? 2 : f is 2 or 5 or 7 ? 1 : 0,seat:f),
        Pose.Idle when id==Chen && f>=3 => new Cel(id,p,0,f),
        _ => new Cel(id,p,f)
    };

    public static Bitmap Perform(int id, Pose p, Gesture gesture) => new Cel(id, p, gesture.Wind, motion: gesture).Paint();

    sealed partial class Cel(int who, Pose pose, int frame, int tailCel = 0, Gesture? motion = null, Stride step = default,
        int prism = -1, bool back = false, int seat = 0)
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
        bool Still => pose is Pose.Idle or Pose.Stand or Pose.Think or Pose.Sit;
        bool Fairy => who is Dai or Cirno or Lily or Sunny or Luna or Star;
        bool Acting => pose is Pose.Special or Pose.Trick or Pose.Skill or Pose.Treasure or Pose.Flourish;
        int Offset => pose switch
        {
            Pose.Sit => seat switch { 1=>1, 2=>4, 3=>6, 9=>7, _=>8 },
            Pose.Idle or Pose.Think or Pose.Stand => Settle,
            Pose.Walk when who==Yoshika => step.Key==1 ? -2 : 1,
            Pose.Walk => step.Dip == 0 && (Fairy || who is Flandre or Tewi or Ringo or Seiran) ? -1 : step.Dip,
            Pose.Land => frame == 0 ? 1 : 3,
            Pose.Launch => 2 - frame,
            Pose.Rest or Pose.Nap or Pose.Look => 3,
            Pose.Grab => 1,
            Pose.Swing or Pose.Hover => frame == 1 ? 1 : 0,
            Pose.Cruise or Pose.Dash or Pose.Approach => frame == 2 ? 1 : 0,
            _ => 0
        };
        int HeadX => motion?.Lean ?? pose switch
        {
            Pose.Sit => seat is 2 or 9 ? 2 : seat is 1 or 3 or 7 or 10 or 11 or 13 ? 1 : 0,
            Pose.Think => 1,
            Pose.Walk when who==Yuuka => 0,
            Pose.Cruise or Pose.Dash or Pose.Approach when who==Yuuka => 1,
            Pose.Walk when who==Sekibanki => 4+step.Swing/2,
            Pose.Cruise or Pose.Dash or Pose.Approach when who==Sekibanki => 7,
            Pose.Walk => 1,
            Pose.Cruise => 3,
            Pose.Dash => 4,
            Pose.Approach => 2,
            Pose.Swing => N * 2,
            Pose.Recover => N,
            Pose.Grab or Pose.Swing when who is Utsuho => N*2,
            Pose.Special when who is Iku or Yuugi or Ichirin or Murasa => 2*N,
            Pose.Trick when who is Tenshi or Parsee or Orin or Nazrin or Koishi => -2*N,
            Pose.Treasure when who is Yamame or Shou or Byakuren or Nue => N,
            Pose.Special when who is Sunny or Hatate or Yoshika or Kagerou or Raiko or Ringo => 2*N,
            Pose.Trick when who is Kyouko or Sekibanki or Kokoro or Shinmyoumaru or Sumireko or Doremy => -2*N,
            Pose.Treasure when who>=Hatate => -N,
            Pose.Flourish or Pose.Skill when who>=Hatate => N,
            Pose.Toss => -2,
            Pose.Skill when who == Suika => 2 * N,
            Pose.Treasure when who == Kaguya => 2 * N,
            Pose.Special when who is Hina or Medicine or Aya or Shizuha => 2*N,
            Pose.Trick when who is Momiji or Yuuka or Nitori or Minoriko => frame==0?-2:2,
            Pose.Skill when who is Komachi or Momiji or Hina => N,
            Pose.Flourish when who is Kanako or Suwako or Nitori or Eiki => -N,
            Pose.Flourish when who == Yuyuko => N * 2,
            Pose.Trick when who is Rumia or Chen => 2 * N,
            _ => 0
        };
        bool Bow => (who, pose) is (Meiling, Pose.Special) or (Sakuya, Pose.Flourish)
            or (Patchouli, Pose.Treasure) or (Chen, Pose.Treasure) or (Letty, Pose.Skill)
            or (Yukari, Pose.Trick) or (Ran, Pose.Skill) or (Youmu, Pose.Trick)
            or (Keine, Pose.Treasure) or (Reisen, Pose.Trick) or (Kaguya, Pose.Treasure)
            or (Wriggle, Pose.Skill) or (Tewi, Pose.Skill)
            or (Yuuka, Pose.Treasure) or (Komachi, Pose.Treasure) or (Shizuha, Pose.Trick)
            or (Minoriko, Pose.Skill) or (Momiji, Pose.Treasure) or (Kanako, Pose.Trick) or (Suwako, Pose.Treasure)
            or (Iku,Pose.Treasure) or (Parsee,Pose.Trick) or (Utsuho,Pose.Skill)
            or (Satori,Pose.Treasure) or (Kogasa,Pose.Treasure) or (Byakuren,Pose.Special)
            or (Ichirin,Pose.Treasure) or (Shou,Pose.Trick) or (Nue,Pose.Skill);
        int HeadY => Offset + (who is Tewi or Reisen or Seiran or Tojiko or Futo or Junko or Hecatia ? 2 :
            who==Sekibanki && Side ? -3 : 0) + (motion?.Nod ?? (pose == Pose.Sit ? SeatNod :
            pose == Pose.Look ? frame : pose == Pose.Nap ? 1 :
            Bow && frame == 1 ? 2 : who == Cirno && pose == Pose.Trick && frame == 0 ? 1 : 0));
        bool Shut => Still && (frame == 2 || pose == Pose.Idle && frame == 1 && who is Meiling or Remilia) || pose is Pose.Nap or Pose.Wave ||
            pose is Pose.Land or Pose.Sun && frame == 1 ||
            pose is Pose.Rest or Pose.Hover && frame == 2 ||
            who == Flandre && Grab || Bow && frame != 0 ||
            who == Remilia && pose == Pose.Skill && frame != 0 ||
            who is Kasen or Sekibanki or Doremy && pose == Pose.Idle && frame != 2 ||
            who is Sunny or Kasen or Seiran or Kagerou or Doremy && Grab && frame!=1;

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
            if (pose == Pose.Encore && who == Flandre && motion != Gestures.At(who,pose,0)) return;
            int flap = Still ? -Settle : N * (Grab || Air ? 3 : 1);
            for (int side = 0; side < (Side ? 1 : 2); ++side)
            {
                void W(int u, int v, char ink)
                {
                    if (who==Dai) ink = ink switch { 'b'=>'a','u'=>'Y',_=>ink };
                    if (who==Remilia) ink = ink switch { 'P'=>'w','z'=>'W',_=>ink };
                    Dot(side == 0 ? u : 35 - u, v + Offset, ink);
                }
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
                    // Keep inner pendants behind the dress. Only the three outer facets
                    // cross the hair. The wide stage carries the fully extended branches.
                    int Stem(int u) => h-2+(u<3 ? 3-u : (u-2)*2/3)+(u>=9 ? 1 : 0);
                    if (!prisms) for(int u=0;u<=15;u++)
                    {
                        int y=Stem(u);
                        W(u,y,'K'); W(u,y+1,u<5?'g':'M'); W(u,y+2,'K');
                    }
                    for(int i=0;i<5;i++)
                    {
                        if (prisms != (i<3)) continue;
                        int u=1+i*3, y=Stem(u)+3;
                        char bright="ulyPz"[i], shade="b8trM"[i];
                        int drop = i==2 ? 2 : i%2;
                        for(int j=0;j<=drop;j++) W(u,y+j,'K');
                        y+=drop;
                        W(u,y+1,bright);
                        W(u-1,y+2,bright); W(u,y+2,'w'); W(u+1,y+2,shade);
                        W(u-1,y+3,bright); W(u,y+3,bright); W(u+1,y+3,shade);
                        W(u,y+4,bright); W(u,y+5,shade);
                    }
                }
                else if (who == Cirno)
                {
                    Fan(0,h-2,"b","bwb","buwb",".buwwb",".buuwwb","..dbuuwb","...dbbuwwb",".....dbbbuub",".......ddbb");
                    Fan(0,22+flap/2,"......bbbb","...bbbuwwwbb","bbuwwwwuub","dbbuuubbb","..ddbb");
                    Fan(2,27+flap/2,".....dbbb","....dbuwb","...dbuwb","..dbuwb",".dbuwb","dbuwb","bub","bb");
                }
                else if (who == Dai)
                {
                    Fan(0,h-3,".jbb","jwYYbj","jY...Yb","b.w...Yb","b..w...Yb","jb..w...Yb",
                        ".bY..w...Yb","..bY..w..Yb","...bY..w.Yb","....jbY.wYb","......bbYbb","........bb");
                    Fan(1,24+flap/2,".....bbb","..bbbYYb",".bY..wYb","bY..wYb","b..wYb","bwwYb",".bbj");
                }
                else if (who == Remilia)
                {
                    // Hooked tips, three scallops and dark spars visible past the bob.
                    Fan(0,h-1,"K","KMK","KMMK","KMwMK","KMwWMK","KMwwWMKK",
                        "KMWKMwwMMKK","KWwKMwwwWMMKK","KwwKMwwwWKMMKK","KWMKMWwWKMwWMKK",
                        "KMKKMWWKMwwWKMK","KK.KMWKMwwWKMKK","K..KMKKWKMMKK",
                        "...KK..KKKK","...K");
                }
                else
                {
                    Fan(0,h+1,".K",".KMK",".KMMK","KMMMMKK","KMzKMMMK","KMzPKMMMK",
                        "KzPPKMzzMK","KzPzKMzPzMK","KMzKMzzPzMMK","KMKKMzzzKMzMK","KK.KMzzKMzzKK",
                        "K..KMKKMzzKK","...KK..KKK");
                }
            }
        }

        Point leftFoot, rightFoot;
        void Foot(int x, int y, int tx, int ty)
        {
            if (x < 18) leftFoot = new(tx,ty);
            else rightFoot = new(tx,ty);
            // The long gathered pants replace the bare calf right down to the shoe.
            if (who == Mokou) { Art(tx-1,ty,"vwvv","cwwc","vcCcv","VVVVV"); return; }
            for (int i = -1; i <= 1; ++i) Line(x + i, y, tx + i, ty, i == -1 ? 'o' : i == 0 ? 'p' : 's');
            Art(tx - 1, ty - 1, "gWw", "gww", "MVMM", "KMMMK", "KKKKK");
            if (who>=Hatate) AtlasShoe(x,y,tx,ty);
            else if (who>=Iku) JourneyShoe(tx,ty);
            else if (who>=Medicine) FestivalShoe(tx,ty);
            if (who is Remilia or Flandre) Art(tx - 1, ty + 1, "Vccv", "VvccV");
            if (who == Wriggle) Art(tx-1,ty+1,"rRRr","rRTRr","rrrrr");
            if (who == Mystia)
            {
                for (int i=-1;i<=1;i++) Line(x+i,y+1,tx+i,ty,i<0?'v':'c');
                Art(tx-2,ty-1,"Www.Ww",".a..a");
            }
            if (who == Keine) Art(tx-1,ty+1,"rRRr","RrrRr","KKKKK");
        }

        void Legs()
        {
            if (who is Wakasagihime or Tojiko) return;
            int y = 31 + Offset;
            if (Step)
            {
                int lift = Fairy || who is Tewi or Flandre ? 1-step.Dip : 0;
                int stride = who is Remilia or Kaguya or Patchouli or Iku or Satori or Koishi or Nazrin or Ichirin
                    ? step.Step*3/4 : who is Yuugi or Orin ? step.Step*5/4 : step.Step;
                if(who==Kogasa)lift+=Math.Abs(step.Step)/2;
                if(who is Koishi or Nue or Parsee)lift++;
                if (who == Patchouli) lift += 1;
                if (who==Seija) stride = -stride;
                if (who==Yoshika)
                {
                    Foot(16,y,17,40+Offset-1); Foot(20,y,21,40+Offset-1); return;
                }
                Foot(20, y, 20-stride,40-step.FarLift-lift);
                Foot(16, y, 16+stride,40-step.NearLift-lift);
            }
            else if (Air)
            {
                Foot(16, y, 9 + N, 36);
                Foot(20, y, 17 + N, 39);
            }
            else if (Sit || Still || Acting || motion.HasValue)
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
            if (who is not (Wriggle or Mokou or Wakasagihime or Ringo)) Art(x, y,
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
            if (who == Remilia)
                Art(x + 1, y + 8, "a.aa.aa.aa.aa.aa.a", ".gwwwwwwwwwwwwwwg", "..gwWwgwwwgwWwg");
            if (who == Flandre)
                Art(x + 1, y + 8, "vccvccCcvccCccvccv", ".gvvccccccccccvvg", "..gwWwgwwwgwWwg");
            if (who == Koakuma)
                Art(x + 1,y + 7,".WWWWWWWWWWWWWWWW.","vvvvvvvvvvvvvvvvvv",".WWWWWWWWWWWWWWWW.");
            if (who == Dai)
                Art(x+2,y+7,".w..w..w..w..w..","w.ww.ww.ww.ww.ww","WWWWWWWWWWWWWWWW");
            if (who == Cirno)
                Art(x+1,y+7,"..w...w...w...w..",".www.www.www.www.","wwwwwwwwwwwwwwwww",".WwwWwwWwwWwwWwwW");
            if (who == Patchouli)
                Art(x + 3, y + 3, "...v....v..v", "...v....v..v", "..v..v..v..v",
                    "..v..v..v...v", ".v...v..v...v", ".v...v..v...v", "v....v..v....v", "VvvvvvvvvvvvvV",
                    ".gWgWgwgwgWgg", "..gWgWgWgWgg");
            if (who == Meiling)
                Art(x+10,y+3,"..Wg","..Wg","...Wg","...Wg","....Wg","....Wg",".....Wg");
            if (who == Sakuya)
            {
                Art(x + (Side ? 8 : 4), y, "...gWWwwg", "..gWwwwwwg", "..gwWWwwwWg", ".gwwwwwwwWg",
                    ".gwwwwwwwWg", ".gwwwwwwwwWg", "gwwwwwwwwwWg", ".gWWwwwwWWg", "..gwWgWgWg");
                Art(x - 2, y, "gWg", "gwwgg", ".gWwwgg", "..gWgg", ".gWg", ".gg");
            }
            if (Air && who is not (Wriggle or Mokou or Wakasagihime or Ringo))
            {
                if (who is Hatate or Kyouko or Yoshika or Mamizou or Sekibanki or Kagerou or Shinmyoumaru or Clownpiece or Junko or Hecatia)
                    Art(2, y+4+N,".....VVv","...VVccv",".VVcccv","VvvvvV","VVVVV",".V");
                else Art(2, y + 4 + N, ".....VVv", "...VVccv", ".VVcccv", "VvvvvV", "gwWVV", ".gg");
            }
            int u = Side && !HasParasol ? 14 : 12, v = 19 + Offset;
            Art(u, v, ".VgooSSoogV", "gWwwgWWgwwWg", "WvWWwggwWWvW", "VccvgwwgvccV",
                ".VccvvvvccV", ".VvccccccvV", ".VvccccccvV", ".VvvvvvvvvV", ".VvccccccvV");
            if (who == Meiling)
                Art(u + 2, v + 1, "wwWggWww", "cwKKKKwc", "ccKwwKcc", "cccWcccc", "ccWWWccc", "cccWcccc", "wwWwwWww");
            else if (who == Sakuya)
                Art(u + 1, v + 2, "gwwWccWwwg", ".wWvccvWw", ".gwwwwwwg", ".gWwwwwWg", ".gWwwwwWg", "gWWWWWWWWg");
            else if (who == Remilia)
                Art(u + 1, v + 7, "jaaaaaaaaj", "jaAjjAAaaj", ".jj..jjjj");
            else if (who == Flandre)
                Art(u+1,v+7,"wWWwwwwWWw","VcccvvcccV");
            if (who is Cirno or Koakuma or Rumia or Flandre)
                Art(u + 4, v + 2, "jAAj", ".aa", "jaa", "jaAa", ".jj");
            else if (who != Meiling)
                Art(u + 3, v + 2, "ja..aj", "jAaaAj", "jjAAjj", "..jj");
            if (who < Letty) ScarletDress(x,y,u,v);
            if (who >= Hatate) AtlasDress(x,y,u,v);
            else if (who >= Iku) JourneyDress(x,y,u,v);
            else if (who >= Medicine) FestivalDress(x,y,u,v);
            else if (who >= Suika) NightDress(x,y,u,v);
            else if (who >= Letty) SpringDress(x,y,u,v);
            if (who == Cirno) Art(u + 2, v + 2, "rrr..rrr","rTRrrRTr","rRRRRRRr",".rrRRrr","..rrrr","..r..r");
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
            if (who >= Hatate) { AtlasBack(); return; }
            if (who >= Iku) { JourneyBack(); return; }
            if (who >= Medicine) { FestivalBack(); return; }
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
            if (seat==12) Art(x,y,"pss","sss","sKs","KsK","ppp");
            else if (Shut || motion is { Closed: true } || prism == 0 && far && frame == 2)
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
            if(HasParasol)
            {
                // Flatten the top curls just under the canopy. No change to
                // the eyes, cheeks or the neck-and-shoulder anchors.
                Art(x,y+2,".......DDDDDDDD","....DDDhhhhhhhhDDD","...DhhhHhhhhhhHhhhD");
            }
            else Art(x,y,
                ".......DDDDDDDD",
                ".....DDhhhhhhhhDD",
                "....DhhhhhhhhhhhhD",
                "...DhhhhhhhhhhhhhhD",
                "..DhhHhHhhhhHhhhHhhD");
            Art(x,y+5,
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
                    case Sunny: case Kyouko: case Tojiko: case Raiko: case Kasen: case Seiran: case Kagerou:
                    case Yuugi: case Kisume: case Parsee: case Koishi: case Kogasa: case Shou:
                    case Medicine:
                    case Komachi:
                    case Minoriko:
                    case Nitori:
                    case Suwako:
                    case Mystia:
                    case Suika:
                    case Chen:
                    case Alice:
                    case Yuyuko:
                    case Rumia:
                    case Flandre:
                        Art(x + 8, y + 6, "dhhhhhhh", "hdhhhhhd", "hhddhhd", "dhhddd", "pdhhds", "spdds", "ssps");
                        break;
                    case Futo: case Miko: case Mamizou: case Benben: case Yatsuhashi: case Ringo:
                    case Doremy: case Sagume: case Clownpiece: case Junko: case Seiga: case Wakasagihime:
                    case Iku: case Yamame: case Satori: case Utsuho: case Nazrin: case Murasa: case Nue:
                    case Yuuka:
                    case Aya:
                    case Shizuha:
                    case Momiji:
                    case Kanako:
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
                    case Hatate: case Luna: case Star: case Yoshika: case Kokoro: case Sekibanki:
                    case Seija: case Shinmyoumaru: case Sumireko: case Hecatia:
                    case Tenshi: case Orin: case Ichirin: case Byakuren:
                    case Hina:
                    case Sanae:
                    case Eiki:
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
                if (who < Letty) ScarletHair(x,y);
                if (Turned)
                {
                    // Reserve a cell of skin on each side of each eye. Taper the
                    // middle lock *between* the lashes, including during blinks.
                    Art(x + 5, y + 10, "hpsss", "dpsss", "dssss", "dpsss", "hppss", "Dopss", "DDopp");
                    Art(x + 13, y + 10, "sssph", "ssspd", "ssssd", "ssspd", "ssppd", "sspD", "ppoD");
                    if (who is Sakuya or Remilia or Flandre or Rumia)
                        Art(x+10,y+10,"dhd","pds","sps");
                }
                Eye(x + (Turned ? 7 : 6), y + 10);
                Eye(x + 13, y + 10, true);
                if(who==Kogasa && !Shut && !Alarm && motion is not {Closed:true} && seat!=12)
                    for(int k=0;k<3;k++)for(int j=1;j<=4;j++)
                    {
                        int u=x+13+k,v=y+10+j;
                        if(pixels[u,v]=='i')Dot(u,v,'j');
                        else if(pixels[u,v]=='I')Dot(u,v,'a');
                    }
                if (pose == Pose.Shock) Art(x + 10, y + 14, "rr", "RT");
                if (motion is { Mouth: true } || seat is 11 or 12) Art(x+10, y+14, "rr", "TP");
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
                    if(who==Meiling) Art(u,v,"KMMKK",".KKK",".dhd",".DdD","..D");
                    else Art(u, v, "jAAaj", ".jaj", ".dhd", ".DdD", "..D");
                }
            }
            Hat(x, y - 3);
        }

        void Hat(int x, int y)
        {
            if (who >= Hatate) { AtlasHat(x,y); return; }
            if (who >= Iku) { JourneyHat(x,y); return; }
            if (who >= Medicine) { FestivalHat(x,y); return; }
            if (who >= Suika) { NightHat(x,y); return; }
            if (who >= Letty) { SpringHat(x,y); return; }
            switch (who)
            {
                case Rumia:
                    Art(x+15,y+4,".rrr....rr","rRTRr..rRTr","rRRRRrrRTr",".rRrRTRRr","..rrRrrr","..rRr.rRr",".rRr...rr",".rr");
                    break;
                case Dai:
                    int pony = Air ? N*2 : -Settle;
                    Art(x - 6, y + 4+pony,"....DDDD","..DDhHHhDD",".DhhHhhhhhD","DhHhhhddhhdD","DhhhdD.DddD",
                        "DhhdD...DD","DhhD","DdhD","DdhhD",".DdhhDD",".DdhdD","..DdD","..DD");
                    Art(x - 3, y + 3, "..jj.....jj", ".jYAjj.jjAYj", ".jAaaaAjaaaj", ".jaajjaaajj", "..jjajjaaj", "..ja.jjjaj", ".jaj...jaj",".jj.....jj");
                    break;
                case Cirno:
                    Art(x - 1, y + 1, ".jjjjj............jjjjj", "jAaAAajjj......jjjaAAAaj", "jAaaaaaaajjjjjjaaaaaaaAj",
                        "jaaaaaaajaaaaaajaaaaaaaj", "jaaaaaajDDDDDDDDjaaaaaaj", "jaaaajDDhhhhhhhhDDjaaaaj", ".jjjDhhhhhHhhhHhhhDjjjj");
                    break;
                case Meiling:
                    Art(x - 1, y, "........VVVVVVVV", ".....VVVccccccccVVV", "...VVccCcCCCCcccccV", "..VccCcccccccccvcvvV",
                        ".VcccccccvcvccccvvvV", ".VvccccvvvvvvvvvvvV", "..VvvVVVVVVVVVVVvvV", "...VVhhhhhhhhhhdVV");
                    Art(x + 8, y + 1, "...a","..aAa","aaaAaaa",".aataA","..aAa",".aa.aa");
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
                    Art(x + 8, y + 1, "...yyyj", ".....YYy", "......Yyj", "......Yyj", "j....YYyj", ".yYYYyyj", "..jyyjj");
                    Art(x-2,y+3,"..bb","bbuub","bubb",".bb","..b");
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

        bool WhiteSleeve => who is Rumia or Koakuma or Letty or Chen or Lunasa or Lyrica or Wriggle or Mystia or Mokou
            or Sunny or Luna or Star or Futo or Benben or Yatsuhashi or Raiko or Sumireko or Kasen
            or Yuuka or Komachi or Momiji or Sanae or Suwako or Iku or Tenshi or Kisume or Yuugi or Utsuho or Murasa or Shou or Byakuren;
        bool LongSleeve => WhiteSleeve || who is Patchouli or Lily or Merlin or Yuyuko or Ran or Reisen or Kaguya
            or Kagerou or Kyouko or Tojiko or Mamizou or Kokoro or Wakasagihime or Sekibanki or Shinmyoumaru or Sagume or Junko
            or Medicine or Eiki or Nitori or Kanako or Satori or Orin or Koishi or Ichirin;

        void Arm(int x, int y, int tx, int ty)
        {
            bool horizontal = Math.Abs(tx - x) > Math.Abs(ty - y);
            string inks = WhiteSleeve ? "gwwW" : who is Satori or Koishi ? "jAAa" : LongSleeve ? "Vccv" : "ops";
            for (int i = 0; i < inks.Length; ++i)
            {
                int dx = horizontal ? 0 : i - 1, dy = horizontal ? i - 1 : 0;
                Line(x + dx, y + dy, tx + dx, ty + dy, inks[i]);
            }
            if (who == Eirin)
                Art(x-2,y-1,x<18?".jaa":".Vcc",x<18?"jaAaj":"VcCcv",x<18?"jaaaj":"Vcccv",".gWg");
            else if (LongSleeve && !WhiteSleeve) Art(x - 2, y - 1, ".Vvv", "VcCcv", "Vcccv", ".Vvv");
            else Art(x - 2, y - 1, ".gWg", "gWwwg", "gwwwW", ".gWWg", "..gg");
            if (who == Mokou) Art(x-2,y+1,"rRRRr");
            if (who == Mystia) Art(x-2,y+1,"MgggM");
            if (who == Meiling) Art(x - 2, y, "gwwwg", "gwwWg", ".gWg");
            if (who == Suika) Art(tx-2,ty-2,"KgggK","KMMMK");
            if (LongSleeve)
                Art(tx - 2, ty - 1, ".gWWg", "gWWWg", ".gWg");
            if (who>=Hatate) AtlasCuff(x,y,tx,ty,horizontal);
            else if (who>=Iku) JourneyCuff(x,y,tx,ty,horizontal);
            else if (who>=Medicine) FestivalCuff(x,y,tx,ty,horizontal);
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
                string sleeve = WhiteSleeve ? "gWw" : LongSleeve ? "Vvc" : "ops";
                for (int k = -1; k <= 1; k++)
                    Line(18 + k, 26 + y, 22 + k, 21 + y, sleeve[k+1]);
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
            if (motion is Gesture g)
            {
                if(HasParasol)Arm(13,22,11,25);
                else Arm(13,22,g.L,g.Ly);
                Arm(22,22,g.R,g.Ry);
                return;
            }
            if (who>=Hatate ? AtlasArms() : who>=Iku ? JourneyArms() : who>=Medicine && FestivalArms()) return;
            if (who is >= Suika and <= Mokou && (pose == Pose.Idle || Acting || Grab && who == Suika)) { NightArms(); return; }
            if (who is >= Letty and <= Yukari && SpringTravelArms()) return;
            if (who is >= Letty and <= Yukari && (pose == Pose.Idle || Acting)) { SpringArms(); return; }
            if (Still) { QuietArms(); return; }
            if (Side)
            {
                int hand = Step ? 18-step.Swing : 24;
                int ht = Step ? 29 : 24 + N;
                if (who == Rumia)
                {
                    Arm(15,22+y,3,22+y+N*2);
                    Arm(23,22+y,32,22+y-N*2);
                    return;
                }
                if (who == Meiling)
                {
                    Arm(21,22+y,28+N,22+y-N);
                    Arm(15,22+y,Air ? 9 : 18-N*2,26+y+N);
                    return;
                }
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
            if (Grab && who == Sakuya)
                Art(15,21+y,"..yy",".yWWy","ywKwwy","ywwKwy",".yWwy","..yy");
            if (Grab && who == Koakuma)
                for(int j=0;j<2;j++) Art(3+22*j,30+N*4+j*2,".VVVVVVV","VywwwwyV","VrrrrrrV","VryyyyrV","VVVVVVVV");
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
            // Small fabric accents that must not recolour eyes, hair or skin.
            'm' when who>=Hatate => 0x9c678f,
            'e' when who>=Hatate => 0xffdeec,
            'E' when who>=Hatate => 0xe7a2bb,
            'n' when who>=Hatate => 0x252654,
            'B' when who>=Hatate => 0xb4c6e4,
            'q' when who>=Hatate => 0xbc8743,
            'L' when who>=Hatate => 0x87bdad,
            'G' when who>=Hatate => 0x206053,
            'F' when who>=Hatate => 0x9965a0,
            'f' when who>=Hatate => 0x604076,
            // Timber, fur, and the deep teal of Kokoro's blouse.
            '0' when who>=Hatate => 0x55293c,
            '1' when who>=Hatate => 0x9c5945,
            '2' when who>=Hatate => 0xe6a365,
            '3' when who>=Hatate => 0x8ce4d4,
            '4' when who>=Hatate => 0x338c91,
            '0' when who==Yuuka => 0x543969,
            '1' when who==Yuuka => 0x8b68a6,
            '2' when who==Yuuka => 0xb290cb,
            '3' when who==Yuuka => 0xd9bff1,
            '4' when who==Yuuka => 0xf3e4ff,
            '0' when who==Byakuren => 0xd99abe,
            '1' when who==Byakuren => 0xb56189,
            '2' when who==Byakuren => 0xf9b98b,
            '3' when who==Byakuren => 0xdc8158,
            '4' when who==Byakuren => 0x984975,
            'h' when Hakutaku => 0xc2f5da,
            'd' when Hakutaku => 0x60b9a0,
            'c' when Hakutaku => 0x39a77d,
            'v' when Hakutaku => 0x23705c,
            'V' when Hakutaku => 0x1c4552,
            'I' when Hakutaku => 0xff4056,
            'i' when Hakutaku => 0xbc1431,
            '8' => 0x3ba67e,
            '5' => 0x394985, // Blue breeches, independent of Wriggle's dark cape.
            '6' => 0x5a77bb,
            '7' => 0x91a8e7,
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
            _ => (who>=Hatate ? atlasDyes[who-Hatate] : dyes[who - 2])["HhdDCcvVAajIi".IndexOf(c)]
        };

        public Bitmap Paint()
        {
            BackLocks(); Wings();
            if (pose == Pose.Sit) SeatBody();
            else { Legs(); Dress(); }
            Head();
            if (who == Flandre) Wings(prisms: true);
            if (who is Satori or Koishi) HeartCords();
            if (pose == Pose.Sit) SeatArms();
            else Arms();
            if (back) TurnAway();
            if (who>=Hatate) AtlasDetails();
            else if (who>=Iku) JourneyDetails();
            else if (who>=Medicine) FestivalDetails();
            else if (who>=Suika) NightDetails();
            else if (who>=Letty) SpringDetails();
            Marks();
            if (who==Seija && Air || who==Clownpiece && pose==Pose.Dash)
                for(int y=0;y<22;y++) for(int x=0;x<36;x++)
                    (pixels[x,y],pixels[x,43-y])=(pixels[x,43-y],pixels[x,y]);
            else if (who is >=Iku and <Hatate) JourneyFinish();
            var cel = new Bitmap(72, 88);
            for (int y = 0; y < 44; ++y) for (int x = 0; x < 36; ++x)
            {
                char c = pixels[x, y];
                if (c == '\0') continue;
                Color ink = Color.FromArgb(unchecked((int)0xff000000) | (prism > 0 ? PrismInk(c,prism) : Ink(c)));
                for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) cel.SetPixel(x * 2 + i, y * 2 + j, ink);
            }
            return cel;
        }
    }
}
