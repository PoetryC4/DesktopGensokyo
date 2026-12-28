// Ordered by Roster. Each guest borrows a trajectory but keeps her own title and ink.
// Pattern numbers are the eight original caster IDs used by the play field and art.
internal static class SpellBook
{
    const int Paper = 0, Stars = 1, Frost = 4, Dial = 8, Crystal = 10, Waves = 18, Petals = 19, Rings = 88;

    readonly record struct Card(int Pattern, int Accent, string Title);
    static readonly Card[] Cards =
    [
        new(Paper,   0xf53a50, "博丽双重签"), // 00 博丽灵梦
        new(Stars,   0xffbf2c, "彗星快递"), // 01 雾雨魔理沙
        new(Rings,   0xc896ff, "咬掉一口的夜"), // 02 露米娅
        new(Petals,  0x71f6a6, "雏菊编成串"), // 03 大妖精
        new(Frost,   0x31cbff, "冰晶停课铃"), // 04 琪露诺
        new(Waves,   0xff6246, "虹桥推云手"), // 05 红美铃
        new(Paper,   0xff6487, "逾期的借书卡"), // 06 小恶魔
        new(Crystal, 0xd795ff, "四隅炼金术"), // 07 帕秋莉
        new(Dial,    0x83c9ea, "迟到的时针"), // 08 十六夜咲夜
        new(Dial,    0xf54068, "零点蝙蝠舞会"), // 09 蕾米莉亚
        new(Crystal, 0xff3572, "495 年的捉迷藏"), // 10 芙兰朵露

        new(Frost,   0xa1e4ff, "封存在雪里的春"), // 11 蕾蒂
        new(Waves,   0xff9448, "双尾穿堂风"), // 12 橙
        new(Crystal, 0x90baff, "提线人偶谢幕"), // 13 爱丽丝
        new(Petals,  0xffe592, "春日第一封信"), // 14 莉莉白
        new(Waves,   0xbd9cff, "弦上暮色"), // 15 露娜萨
        new(Rings,   0xffaa5c, "小号吹破了天"), // 16 梅露兰
        new(Dial,    0xf765ad, "逃跑的十二音"), // 17 莉莉卡
        new(Waves,   0x21c197, "一闪渡庭"), // 18 魂魄妖梦
        new(Petals,  0xf781bb, "樱吹雪"), // 19 西行寺幽幽子
        new(Paper,   0xffd65e, "九尾算筹阵"), // 20 八云蓝
        new(Crystal, 0xb478ff, "四角开隙"), // 21 八云紫

        new(Frost,   0xff9f53, "醉雾聚又散"), // 22 伊吹萃香
        new(Stars,   0x9eff65, "提灯萤火队"), // 23 莉格露
        new(Petals,  0xff8bd8, "夜雀落羽歌"), // 24 米斯蒂娅
        new(Paper,   0x80ceff, "被擦去的年表"), // 25 上白泽慧音
        new(Stars,   0xffa2bd, "兔子撒幸运"), // 26 因幡帝
        new(Frost,   0xf95181, "红眼错拍"), // 27 铃仙
        new(Dial,    0x7ebfff, "子午针雨"), // 28 八意永琳
        new(Frost,   0xff91df, "竹影停在今宵"), // 29 蓬莱山辉夜
        new(Petals,  0xff6039, "不死鸟落羽"), // 30 藤原妹红

        new(Petals,  0xce8fff, "铃兰微醺"), // 31 梅蒂欣·梅兰可莉
        new(Rings,   0xffd540, "葵心向日"), // 32 风见幽香
        new(Waves,   0xff554b, "号外乘风"), // 33 射命丸文
        new(Waves,   0x58d7ef, "隔岸一镰"), // 34 小野冢小町
        new(Paper,   0x5ce9b3, "判善恶"), // 35 四季映姬·亚玛萨那度

        new(Petals,  0xff824c, "红叶染山"), // 36 秋静叶
        new(Stars,   0xffb535, "天降烤红薯"), // 37 秋穰子
        new(Rings,   0x4df9b7, "流雏转厄"), // 38 键山雏
        new(Frost,   0x4fbcff, "暂停的水花"), // 39 河城荷取
        new(Waves,   0xff6653, "白狼巡山"), // 40 犬走椛
        new(Stars,   0x69f3b5, "昼间许愿星"), // 41 东风谷早苗
        new(Crystal, 0xff7196, "四柱御风"), // 42 八坂神奈子
        new(Rings,   0xffcc44, "蛙跳水纹"), // 43 洩矢诹访子

        new(Stars,   0xbe8dff, "绯云落雷"), // 44 永江衣玖
        new(Crystal, 0x67baff, "要石翻天"), // 45 比那名居天子
        new(Frost,   0x51f9de, "吊桶悬冰"), // 46 琪斯美
        new(Crystal, 0xf7be59, "四角蛛丝网"), // 47 黑谷山女
        new(Dial,    0x9fee69, "绿眼窥时"), // 48 水桥帕露西
        new(Waves,   0xff963d, "杯中不洒一滴"), // 49 星熊勇仪

        new(Rings,   0xff7cc8, "心音漏一拍"), // 50 古明地觉
        new(Stars,   0xf75e4e, "猫车撒火星"), // 51 火焰猫燐
        new(Rings,   0xffa829, "掌中小太阳"), // 52 灵乌路空
        new(Petals,  0x6de78e, "忘记开过的蔷薇"), // 53 古明地恋

        new(Dial,    0x8cc7ff, "寻宝罗盘"), // 54 娜兹玲
        new(Frost,   0x57ebff, "雨停了才吓你"), // 55 多多良小伞
        new(Crystal, 0xc287ff, "云山四面拳"), // 56 云居一轮
        new(Waves,   0x44e6e1, "船底回头浪"), // 57 村纱水蜜
        new(Stars,   0xffd453, "宝塔流金"), // 58 寅丸星
        new(Paper,   0xe293ff, "飞卷诵经"), // 59 圣白莲
        new(Crystal, 0xf56583, "四方不明光"), // 60 封兽鵺

        new(Paper,   0xce73ff, "念写连拍"), // 61 姬海棠果
        new(Stars,   0xff9542, "阳光碎一地"), // 62 桑尼·米尔克
        new(Frost,   0xffe27b, "月下休止符"), // 63 露娜·切尔德
        new(Rings,   0x69aaff, "星光探知圈"), // 64 斯塔·萨菲雅

        new(Waves,   0x7eedb6, "山那边也早安"), // 65 幽谷响子
        new(Paper,   0xfe7ca6, "额前符纸飞了"), // 66 宫古芳香
        new(Crystal, 0x49c9fe, "穿墙换影"), // 67 霍青娥
        new(Stars,   0x8affb3, "雷落旧都"), // 68 苏我屠自古
        new(Dial,    0x76d5fc, "飞盘轮转"), // 69 物部布都
        new(Rings,   0xffee7e, "十人同声"), // 70 丰聪耳神子
        new(Petals,  0xff9960, "狸猫换叶术"), // 71 二岩猯藏

        new(Dial,    0xff91b3, "面具轮舞"), // 72 秦心

        new(Petals,  0x5ce5e2, "一尾碎鳞"), // 73 若鹭姬
        new(Crystal, 0xff4561, "飞头四处串门"), // 74 赤蛮奇
        new(Waves,   0xf86c65, "满月爪痕"), // 75 今泉影狼
        new(Dial,    0xd497ff, "琵琶十二拨"), // 76 九十九弁弁
        new(Paper,   0x87efa9, "琴谱翻飞"), // 77 九十九八桥
        new(Crystal, 0xff565f, "反着走的出口"), // 78 鬼人正邪
        new(Dial,    0xf88bbd, "一寸针阵"), // 79 少名针妙丸
        new(Dial,    0xff7247, "鼓点抢拍"), // 80 堀川雷鼓

        new(Paper,   0xdd84ff, "念力扑克牌"), // 81 宇佐见堇子
        new(Petals,  0xf884b4, "仙鹤落桃林"), // 82 茨木华扇

        new(Frost,   0x79deff, "月面停火令"), // 83 清兰
        new(Rings,   0xffd66c, "团子少了一串"), // 84 铃瑚
        new(Frost,   0x94a9ff, "梦里再睡一刻"), // 85 哆来咪·苏伊特
        new(Paper,   0xc6b4ff, "写下的逆言"), // 86 稀神探女
        new(Stars,   0xff7136, "火炬点星"), // 87 克劳恩皮丝
        new(Rings,   0xfe4642, "纯粹的弹幕地狱"), // 88 纯狐
        new(Rings,   0x9281ff, "三界巡"), // 89 赫卡提亚·拉碧斯拉祖利
    ];

    internal static int Count => Cards.Length;
    internal static int Pattern(int id) => Cards[id].Pattern;
    internal static string Title(int id) => Cards[id].Title;
    internal static int Accent(int id) => Cards[id].Accent;
}
