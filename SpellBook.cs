// Only guests with a researched card can start a volley. Everyone may dodge.
// Owner is the stable Roster index. The formation is separate from the localized name.
internal enum Post { High, Center, Roving }
internal enum Figure
{
    Barrier, Stardust, Galaxy, Darkness, Freeze, Rainbow, Agni, World, Luna, Scarlet, Ripples, Copies,
    Winter, Dolls, Sword, Resurrection, Fox, Wave, BlackButterfly, Vision, Jar, Jewel, Phoenix,
    Leaves, Sea, Virtue, Hoop, Steps, Memory, Sun, Id, Umbrella, Recitation, Constitution, Needle, Dream, Flag, Hell, Apollo
}
internal sealed record SpellCard(int Owner, Figure Figure, string Name, Post Post, string Hint, int[] Palette);

internal static class SpellBook
{
    // Bright centres and dark outlines come from the pixel masks. The four
    // colours here describe the actual components of a given formation.
    const int Red=0xff334e, Rose=0xff559f, Purple=0xb25dff, Blue=0x4877ff,
        Sky=0x36cdff, Aqua=0x43f3dd, Green=0x57e474, Yellow=0xffdb38, Amber=0xff8c28, White=0xcbdfff;

    internal static readonly SpellCard[] All =
    [
        new(0,Figure.Barrier,"梦符「二重结界」",Post.High,"交错扩张的双重札阵",[Red,Amber,Rose,White]),
        new(1,Figure.Stardust,"魔符「星尘幻想」",Post.Roving,"多色星尘的旋臂",[Yellow,Sky,Rose,Green,Red,Purple,Amber]),
        new(1,Figure.Galaxy,"魔符「银河」",Post.Center,"大小星团错速回旋",[Sky,Yellow,Purple,White]),
        new(2,Figure.Darkness,"暗符「边界线」",Post.High,"三色交错环间穿出定向弹",[Red,Blue,Green,Purple]),
        new(4,Figure.Freeze,"冻符「完美冻结」",Post.High,"冻结、穿插、再解冻",[Sky,White,Blue,Aqua]),
        new(5,Figure.Rainbow,"彩符「彩雨」",Post.Roving,"七彩扇雨交替倾落",[Red,Amber,Yellow,Green,Sky,Blue,Purple]),
        new(7,Figure.Agni,"火符「火神之光」",Post.High,"火焰带沿弧线铺开",[Red,Amber,Yellow,Rose]),
        new(8,Figure.World,"幻世「The World」",Post.High,"火焰停表，数排飞刀齐发",[Red,Sky,Aqua,Amber]),
        new(8,Figure.Luna,"幻象「月神之钟」",Post.Roving,"米弹环与银刀分拍齐射",[Sky,Blue,White,Red]),
        new(9,Figure.Scarlet,"红符「绯红之击」",Post.Roving,"大玉领着红色尾迹散开",[Red,Rose,Amber,Purple]),
        new(10,Figure.Ripples,"QED「495年的波纹」",Post.High,"偏心波纹相叠，遇壁折返",[Red,Blue,Rose,Sky]),
        new(10,Figure.Copies,"禁忌「四重存在」",Post.High,"本体和三处分身同时起手",[Red,Yellow,Sky,Green]),
        new(11,Figure.Winter,"寒符「延长的冬日」",Post.Roving,"雁形冰晶穿过雪雾",[Sky,White,Blue,Purple]),
        new(13,Figure.Dolls,"苍符「博爱的法兰西人偶」",Post.High,"两排蓝衣人偶射出分岔的红鳞弹",[Blue,Sky,Red,Rose]),
        new(18,Figure.Sword,"人界剑「悟入幻想」",Post.High,"逆飞米弹与三路红玉",[Red,Aqua,White,Blue]),
        new(19,Figure.Resurrection,"「反魂蝶 -八分咲-」",Post.High,"蓝紫直蝶与绯色弧蝶交替",[Rose,Blue,Purple,Red]),
        new(20,Figure.Fox,"式辉「天狐公主 -幻象-」",Post.Roving,"闪现的狐火与层叠弹环",[Yellow,Amber,Purple,Blue]),
        new(21,Figure.Wave,"境符「波与粒的境界」",Post.Center,"五路加速旋转，米弹散开再叠成墙",[0xff4eb4,0xf088fc,0xff589f,0xc285ff]),
        new(21,Figure.BlackButterfly,"魍魉「二重黑死蝶」",Post.Center,"蝶群一重向外，一重向内",[Purple,Rose,Blue,Red]),
        new(27,Figure.Vision,"狂符「幻视调律」",Post.High,"交叉弹列停顿后错位",[Red,Purple,Rose,Blue]),
        new(28,Figure.Jar,"药符「壶中的大银河」",Post.High,"使魔逐波围住来客，红蓝粒弹三连发",[Red,Blue,Aqua,White]),
        new(29,Figure.Jewel,"难题「龙颈之玉 -五色的弹丸-」",Post.High,"五色弹丸拱起珠帘",[Red,Green,Sky,Yellow,Purple]),
        new(30,Figure.Phoenix,"不死「火鸟 -凤翼天翔-」",Post.Roving,"两翼展开，火羽向下俯冲",[Red,Amber,Yellow,Rose]),
        new(33,Figure.Leaves,"风神「风神木叶隐身术」",Post.Roving,"倾斜叶雨中穿插逆风弹",[Amber,Red,Green,Yellow]),
        new(41,Figure.Sea,"开海「摩西之奇迹」",Post.High,"双侧浪墙分开，中央露出水路",[Blue,Sky,Aqua,White]),
        new(42,Figure.Virtue,"「风神之神德」",Post.High,"冷暖札束沿两侧交替倾泻",[Red,Purple,Sky,Green]),
        new(43,Figure.Hoop,"神具「洩矢的铁轮」",Post.High,"三重铁轮弹向墙面",[Yellow,Sky,Green,Purple]),
        new(49,Figure.Steps,"四天王奥义「三步必杀」",Post.Center,"三段结晶之后，大玉迸发",[Red,Blue,Yellow,White]),
        new(50,Figure.Memory,"回忆「波与粒的境界」",Post.Center,"间隔较长的七路回旋米弹",[Rose,0xe877fd,Rose,Blue]),
        new(52,Figure.Sun,"「地狱的人造太阳」",Post.Center,"赤珠内吸，双束星点向外喷发",[Amber,Red,Yellow,White]),
        new(53,Figure.Id,"本能「本我的解放」",Post.Center,"粉红与朱红心弹双向摇摆",[Rose,Red,Purple,Amber]),
        new(55,Figure.Umbrella,"伞符「大颗的泪雨」",Post.Roving,"硕大雨滴间落下细雨",[Sky,Blue,Purple,Aqua]),
        new(59,Figure.Recitation,"大魔法「魔神复诵」",Post.High,"紫色光带左右扫过大玉阵",[Purple,Rose,Blue,White]),
        new(70,Figure.Constitution,"眼光「十七条的光芒」",Post.Center,"十七束针状光芒转动",[Yellow,White,Amber,Purple]),
        new(79,Figure.Needle,"妖剑「辉针剑」",Post.High,"椭圆刀阵逆转，三路大刀穿阵",[Rose,Red,White,Blue]),
        new(85,Figure.Dream,"梦符「苍蓝色的捕梦网」",Post.High,"青蓝色梦网织出结点",[Blue,Sky,Purple,White]),
        new(87,Figure.Flag,"狱符「星与条纹」",Post.Roving,"条纹的空隙里穿过星群",[Red,White,Blue,Yellow]),
        new(88,Figure.Hell,"纯符「纯粹的弹幕地狱」",Post.High,"红珠、紫束、蓝环和长弹逐层叠加",[Red,Purple,Blue,Rose]),
        new(89,Figure.Apollo,"月「阿波罗反射镜」",Post.Center,"金色光线碰壁反射",[Yellow,Amber,Blue,White])
    ];
    static readonly Dictionary<int,SpellCard[]> Decks = All.GroupBy(c=>c.Owner).ToDictionary(g=>g.Key,g=>g.ToArray());
    internal static bool CanCast(int id) => Decks.ContainsKey(id);
    internal static SpellCard[] For(int id) => Decks.GetValueOrDefault(id) ?? [];
}
