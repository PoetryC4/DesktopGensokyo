// Roster IDs identify the caster. The figure and its difficulty travel with the spell.
internal enum Post { High, Center, Roving }
internal enum Figure
{
    Barrier, FinalSpark, MasterSpark, Moonlight, Freeze, Rainbow, Selene,
    RoyalFlare, DollKnives, Scarlet, Ripples, Copies, Resurrection, Fox,
    Wave, Phoenix, Steps, Recitation, Constitution, Hell, ScarletGensokyo,
    FragileWing, BarrageHeart, TableTurning, GuardianDance, WhiteDolls, Stygian, KarmicSlash,
    LifeAndDeath, DanmakuBarrier, FireflyNight, OwlCry, GensokyoLegend, DragonSeal, DoubleSpark,
    RisingGame, BuddhistDiamond, RadiantWorld, ReturningBridge, HarvestPromise, GreatBellFire, KappaFalls,
    PeerlessWind, RadiantNation, FamilySecret, YamatoTorus, ShrineRitual, RainFrog, MiasmaFever,
    ShiroAsh, AncientNeedles, RunawayFusion, UnconsciousGene, SubterraneanRose, GoldScanner, NightTrain,
    UmbrellaFlash, FlawlessVajra, Superhuman, HeianDream, Yorimasa, CherrySnow, ChargedYahoo,
    PoisonMurder, Gagouji, Banquet, TanukiChanges, TidalScale, NinthHead, FullMoonHowl,
    KotoRequiem, ReverseBow, SevenIssun, SpiritDrum, Sticking, EagleShot, September,
    IndigoDream, Egret, GrazeInferno, KillingLily, ShiveringStar, LunarImpact
}
internal sealed record SpellCard(int Owner, Figure Figure, string Name, Post Post, string Hint, int[] Palette)
{
    internal int? RecalledFrom { get; init; }
    internal string Tier => Figure switch
    {
        Figure.Selene or Figure.RoyalFlare or Figure.Ripples or Figure.Copies or
        Figure.Fox or Figure.Phoenix or Figure.ReturningBridge or Figure.ShrineRitual or
        Figure.RainFrog or Figure.UnconsciousGene or Figure.SubterraneanRose or Figure.UmbrellaFlash or
        Figure.HeianDream or Figure.Yorimasa or Figure.TanukiChanges or Figure.SpiritDrum or
        Figure.Sticking or Figure.LunarImpact => "Extra",
        Figure.Barrier or Figure.LifeAndDeath or Figure.DanmakuBarrier => "Phantasm",
        Figure.FragileWing or Figure.BarrageHeart => "Extra Phantom",
        Figure.MasterSpark => "Normal",
        Figure.Wave => RecalledFrom.HasValue ? "Lunatic" : "文花帖 EX",
        _ => "Lunatic"
    };
}

internal static partial class SpellBook
{
    internal const int Satori = 50;
    // Bright centres and dark outlines come from the pixel masks. The four
    // colours here describe the actual components of a given formation.
    const int Red=0xff334e, Rose=0xff559f, Purple=0xb25dff, Blue=0x4877ff,
        Sky=0x36cdff, Aqua=0x43f3dd, Green=0x57e474, Yellow=0xffdb38, Amber=0xff8c28, White=0xcbdfff;

    // One row per source spell. Shared performers and Satori do not inflate
    // the list or give a shared spell extra weight in the recall pool.
    static SpellCard[] Originals() =>
    [
        new(0,Figure.Barrier,"梦境「二重大结界」",Post.Center,"红白札穿过两重方阵折返，蓝札成环穿过结界",[Red,White,Blue,Rose]),
        new(1,Figure.FinalSpark,"魔炮「超究极火花」",Post.Roving,"红蓝星环蓄积后绽成旋臂，宽幅光炮沿锁定方向横扫",[Red,Blue,Rose,White]),
        new(1,Figure.MasterSpark,"恋符「极限火花」",Post.Roving,"七色星弹交错散开，蓄力后沿预告方向直射光炮",[Rose,Sky,Yellow,Green,Red,Purple,Amber]),
        new(2,Figure.Moonlight,"月符「月光」",Post.High,"蓝白双束向下合拢，白色小玉自月心一圈圈扩散",[Blue,White,Sky,Purple]),
        new(4,Figure.Freeze,"冻符「完美冻结」",Post.Roving,"彩珠同时冻白，蓝色奇偶扇逐扇瞄准穿过冰阵，白珠解冻改向",[Sky,Green,Blue,Yellow,Rose,White]),
        new(5,Figure.Rainbow,"彩符「彩光乱舞」",Post.Roving,"七色米弹从虹心旋开，偏向一侧的长尾随移位交替",[Red,Amber,Yellow,Green,Sky,Blue,Purple]),
        new(7,Figure.Selene,"月符「沉静的月神」",Post.Roving,"青白米弹逐渐展开，靛紫虚影凝成直落的米雨",[0x67f5ed,0x6859ff,White,Aqua]),
        new(7,Figure.RoyalFlare,"日符「皇家烈焰」",Post.High,"场中央的光臂由三增至四、五再回到三，红色虚影凝成白芯红玉",[Red,Rose,White,Amber]),
        new(8,Figure.DollKnives,"女仆秘技「杀人玩偶」",Post.Roving,"蓝刀旋成风车，红刀铺扇，停表时原地转绿改向，再一起散开",[Blue,Red,Green,White]),
        new(9,Figure.Scarlet,"红符「绯红之主」",Post.Roving,"五连狙后顺时针扫射，三连狙后反向",[Red,Rose,Amber,Purple]),
        new(10,Figure.Ripples,"QED「495年的波纹」",Post.High,"第一圈从本体展开，后续密环在偏心位置起波，加速叠上反射波",[0xa5bcff,0x8390ff,White,Sky]),
        new(10,Figure.Copies,"禁忌「四重存在」",Post.Roving,"本体与分身分段移位，红米轮射后依次打出黄弹列、绿扇与蓝环",[Red,Yellow,Sky,Green]),
        new(19,Figure.Resurrection,"「反魂蝶 -八分咲-」",Post.High,"蓝珠同心扩散，红蓝光芒穿过大玉，散作绯色雨幕",[Rose,0x8a81ff,Sky,Red]),
        new(20,Figure.Fox,"式神「十二神将之宴」",Post.Roving,"十二副机分六对停驻，鳞弹交织成网，蓝另行移位发射蓝白弹",[Red,Aqua,Sky,Purple]),
        new(21,Figure.Wave,"境符「波与粒的境界」",Post.Center,"五路加速旋转，米弹散开再叠成墙",[0xff4eb4,0xf088fc,0xff589f,0xc285ff]),
        new(30,Figure.Phoenix,"不死「火鸟 -凤翼天翔-」",Post.Roving,"外圈先展开，朱雀俯冲，羽弹从飞行中的两翼散开",[Red,Amber,Yellow,Rose]),
        new(49,Figure.Steps,"四天王奥义「三步必杀」",Post.Center,"三层弹壳由内向外停住，再依次解冻扩散",[Blue,Sky,Red,Purple]),
        new(59,Figure.Recitation,"大魔法「魔神复诵」",Post.High,"四束赤光退去，蓝链、三路大玉和白珠依次加入，光柱再现",[Purple,Red,Sky,White]),
        new(70,Figure.Constitution,"神光「无忤为宗」",Post.High,"十七道光线预告后亮起，沿线分叉，彩色方符填隙",[Yellow,White,Amber,Purple]),
        new(88,Figure.Hell,"纯符「纯粹的弹幕地狱」",Post.High,"红色同心环先行，再叠加紫色旋流、两侧蓝环与末段长弹",[Red,Purple,Blue,Rose]),
        .. EarlyCards(),
        .. MiddleCards(),
        .. LateCards(),
    ];

    internal static readonly SpellCard[] All = Originals().OrderBy(c => c.Owner).ToArray();
    static readonly Dictionary<int,SpellCard[]> Decks = BuildDecks();

    static Dictionary<int,SpellCard[]> BuildDecks()
    {
        var decks = All.GroupBy(c=>c.Owner).ToDictionary(g=>g.Key,g=>g.ToArray());
        var concert = All.Single(c=>c.Figure==Figure.Stygian);
        foreach (int sister in new[]{16,17})
            decks[sister] = [concert with { Owner = sister }];
        decks[Satori] = All.Select(c=>c with
        {
            Owner = Satori, RecalledFrom = c.Owner,
            Name = "想起" + c.Name[c.Name.IndexOf('「')..],
            Hint = c.Figure == Figure.Wave ? "七路米弹交替汇成波墙，间隔比紫的五路更长" : c.Hint
        }).ToArray();
        return decks;
    }

    internal static bool CanCast(int id) => Decks.ContainsKey(id);
    internal static SpellCard[] For(int id) => Decks.GetValueOrDefault(id) ?? [];

    // Uniform over all eligible cards, including decks larger than two.
    internal static SpellCard Draw(int owner, SpellCard? previous, Random random)
    {
        var deck = Decks[owner];
        if (deck.Length == 1) return deck[0];
        int skip = Array.FindIndex(deck,c=>c.Figure==previous?.Figure);
        int i = random.Next(deck.Length - (skip<0 ? 0 : 1));
        return deck[skip>=0 && i>=skip ? i+1 : i];
    }
}
