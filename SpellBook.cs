// Only guests with a researched card can start a volley. Everyone may dodge.
// Owner is the stable Roster index. The formation is separate from the localized name.
internal enum Post { High, Center, Roving }
internal enum Figure
{
    Barrier, FinalSpark, MasterSpark, Moonlight, Freeze, Rainbow, Selene, RoyalFlare, DollKnives, Scarlet, Ripples, Copies,
    Winter, Dolls, Sword, Resurrection, Fox, Wave, BlackButterfly, Vision, Apollo13, Jewel, Phoenix,
    Leaves, Sea, Virtue, Hoop, Steps, Memory, Sun, Id, Umbrella, Recitation, Constitution, Needle, Sorrow, Flag, Hell, Apollo
}
internal sealed record SpellCard(int Owner, Figure Figure, string Name, Post Post, string Hint, int[] Palette)
{
    // Only story cards have selectable difficulty. Preserve the other releases' own modes.
    internal string Tier => Figure switch
    {
        Figure.Selene or Figure.RoyalFlare or Figure.Ripples or Figure.Copies or Figure.Fox or Figure.Phoenix or Figure.Hoop
            or Figure.Id or Figure.Umbrella or Figure.Apollo => "Extra",
        Figure.Barrier or Figure.BlackButterfly => "Phantasm",
        Figure.MasterSpark => "Normal",
        Figure.Wave => "文花帖 EX",
        _ => "Lunatic"
    };
}

internal static class SpellBook
{
    // Bright centres and dark outlines come from the pixel masks. The four
    // colours here describe the actual components of a given formation.
    const int Red=0xff334e, Rose=0xff559f, Purple=0xb25dff, Blue=0x4877ff,
        Sky=0x36cdff, Aqua=0x43f3dd, Green=0x57e474, Yellow=0xffdb38, Amber=0xff8c28, White=0xcbdfff;

    internal static readonly SpellCard[] All =
    [
        new(0,Figure.Barrier,"梦境「二重大结界」",Post.Center,"红白札穿过两重方阵折返，蓝札成环穿过结界",[Red,White,Blue,Rose]),
        new(1,Figure.FinalSpark,"魔炮「超究极火花」",Post.High,"红蓝星环蓄积后绽成旋臂，宽幅光炮沿锁定方向横扫",[Red,Blue,Rose,White]),
        new(1,Figure.MasterSpark,"恋符「极限火花」",Post.High,"七色星弹交错散开，蓄力后沿预告方向直射光炮",[Rose,Sky,Yellow,Green,Red,Purple,Amber]),
        new(2,Figure.Moonlight,"月符「月光」",Post.Roving,"蓝白双束向下合拢，白色小玉自月心一圈圈扩散",[Blue,White,Sky,Purple]),
        new(4,Figure.Freeze,"冻符「完美冻结」",Post.High,"冻结的冰粒间穿插奇偶扇射，解冻改向",[Sky,White,Blue,Aqua]),
        new(5,Figure.Rainbow,"彩符「彩光乱舞」",Post.Roving,"疏密不对称的七色斜雨",[Red,Amber,Yellow,Green,Sky,Blue,Purple]),
        new(7,Figure.Selene,"月符「沉静的月神」",Post.Roving,"青白米弹逐渐展开，靛紫虚影凝成直落的米雨",[0x67f5ed,0x6859ff,White,Aqua]),
        new(7,Figure.RoyalFlare,"日符「皇家烈焰」",Post.Center,"三至六条光臂逐轮绽开，红色虚影凝成白芯红玉",[Red,Rose,White,Amber]),
        new(8,Figure.DollKnives,"女仆秘技「杀人玩偶」",Post.Roving,"蓝刀旋成风车，红刀铺扇，停表后绿刀四散",[Blue,Red,Green,White]),
        new(9,Figure.Scarlet,"红符「绯红之主」",Post.Roving,"五连狙后顺时针扫射，三连狙后反向",[Red,Rose,Amber,Purple]),
        new(10,Figure.Ripples,"QED「495年的波纹」",Post.High,"偏心波纹相叠，遇壁折返",[Red,Blue,Rose,Sky]),
        new(10,Figure.Copies,"禁忌「四重存在」",Post.High,"本体和分身交织米弹，青绿中玉分头瞄准",[Red,Yellow,Sky,Green]),
        new(11,Figure.Winter,"寒符「延长的冬日」",Post.Roving,"雁形冰晶飞向来客，细雪沿冷雾扩散",[Sky,White,Blue,Purple]),
        new(13,Figure.Dolls,"苍符「博爱的奥尔良人偶」",Post.High,"八个人偶分三波射出分裂绿鳞弹",[Blue,Sky,Green,Aqua]),
        new(18,Figure.Sword,"人神剑「俗谛常住」",Post.High,"逆飞米弹逐渐增多，三路红玉缓速狙击",[Red,Aqua,White,Blue]),
        new(19,Figure.Resurrection,"「反魂蝶 -八分咲-」",Post.High,"直蝶逐轮增列，双层红蝶错速展开",[Rose,Blue,Purple,Red]),
        new(20,Figure.Fox,"式神「十二神将之宴」",Post.High,"十二副机铺开鳞弹，本体以蝶弹狙击",[Purple,Sky,Yellow,Amber]),
        new(21,Figure.Wave,"境符「波与粒的境界」",Post.Center,"五路加速旋转，米弹散开再叠成墙",[0xff4eb4,0xf088fc,0xff589f,0xc285ff]),
        new(21,Figure.BlackButterfly,"魍魉「二重黑死蝶」",Post.Center,"上方和两翼的蝶群交错，飞刀穿隙",[Purple,Rose,Blue,Red]),
        new(27,Figure.Vision,"狂视「狂视调律」",Post.High,"错位弹网明灭，慢弹穿行其中",[Red,Purple,Rose,Blue]),
        new(28,Figure.Apollo13,"天咒「阿波罗13号」",Post.High,"两组十五路弹列暂停后交错展开",[Red,Blue,Rose,Sky]),
        new(29,Figure.Jewel,"神宝「耀眼的龙玉」",Post.High,"五彩珠帘抛落，交叉光束穿过旧位置",[Red,Green,Sky,Yellow,Purple]),
        new(30,Figure.Phoenix,"不死「火鸟 -凤翼天翔-」",Post.Roving,"朱雀展翅俯冲，火羽沿翼尖散开",[Red,Amber,Yellow,Rose]),
        new(33,Figure.Leaves,"风神「二百十日」",Post.Roving,"二十八路倾斜叶雨交错穿行",[Amber,Red,Green,Yellow]),
        new(41,Figure.Sea,"开海「摩西之奇迹」",Post.High,"浪墙开合，狙击弹列逐渐加长",[Blue,Sky,Aqua,White]),
        new(42,Figure.Virtue,"「风神之神德」",Post.High,"冷暖两色札束逐渐加速",[Red,Purple,Sky,Green]),
        new(43,Figure.Hoop,"神具「洩矢的铁轮」",Post.High,"三重铁轮弹向墙面",[Yellow,Sky,Green,Purple]),
        new(49,Figure.Steps,"四天王奥义「三步必杀」",Post.Center,"两道结晶先行，第三击交替放出红中玉与大玉",[Blue,Sky,Red,Purple]),
        new(50,Figure.Memory,"回忆「波与粒的境界」",Post.Center,"间隔较长的七路回旋米弹",[Rose,0xe877fd,Rose,Blue]),
        new(52,Figure.Sun,"「地底太阳」",Post.Center,"二十路赤珠内吸，双臂星点加速向外喷发",[Amber,Red,Yellow,White]),
        new(53,Figure.Id,"本能「本我的解放」",Post.Center,"红粉双心交织，发射角逐渐错开",[Rose,Red,Purple,Amber]),
        new(55,Figure.Umbrella,"伞符「大颗的泪雨」",Post.Roving,"九路大雨滴随移动方向洒落",[Sky,Blue,Purple,Aqua]),
        new(59,Figure.Recitation,"大魔法「魔神复诵」",Post.High,"紫青定向弹与三路大玉穿过摆动光带",[Purple,Red,Sky,White]),
        new(70,Figure.Constitution,"神光「无忤为宗」",Post.Center,"十七道光连续三波顺逆交错，沿线放出符札",[Yellow,White,Amber,Purple]),
        new(79,Figure.Needle,"妖剑「辉针剑」",Post.High,"椭圆刀阵逆转，三路大刀穿阵",[Rose,Red,White,Blue]),
        new(85,Figure.Sorrow,"梦符「愁永远之梦」",Post.High,"两侧蓝色弧幕连降三波，留出左右通道",[Blue,Sky,Purple,White]),
        new(87,Figure.Flag,"狱符「星与条纹」",Post.Roving,"横向光带逐层下压，随机星雨落下",[Red,White,Blue,Yellow]),
        new(88,Figure.Hell,"纯符「纯粹的弹幕地狱」",Post.High,"红珠、两侧紫束和蓝环叠加，长弹留出正下缺口",[Red,Purple,Blue,Rose]),
        new(89,Figure.Apollo,"月「阿波罗反射镜」",Post.Center,"四十八路金色星弹撞上边壁折为光束",[Yellow,Amber,Blue,White])
    ];
    static readonly Dictionary<int,SpellCard[]> Decks = All.GroupBy(c=>c.Owner).ToDictionary(g=>g.Key,g=>g.ToArray());
    internal static bool CanCast(int id) => Decks.ContainsKey(id);
    internal static SpellCard[] For(int id) => Decks.GetValueOrDefault(id) ?? [];
}
