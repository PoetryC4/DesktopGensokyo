static class Roster
{
    public static readonly string[] Keys = ["Reimu", "Marisa", "Rumia", "Daiyousei", "Cirno", "Meiling", "Koakuma", "Patchouli", "Sakuya", "Remilia", "Flandre",
        "Letty", "Chen", "Alice", "LilyWhite", "Lunasa", "Merlin", "Lyrica", "Youmu", "Yuyuko", "Ran", "Yukari",
        "Suika", "Wriggle", "Mystia", "Keine", "Tewi", "Reisen", "Eirin", "Kaguya", "Mokou",
        "Medicine", "Yuuka", "Aya", "Komachi", "Eiki",
        "Shizuha", "Minoriko", "Hina", "Nitori", "Momiji", "Sanae", "Kanako", "Suwako",
        "Iku", "Tenshi", "Kisume", "Yamame", "Parsee", "Yuugi",
        "Satori", "Orin", "Utsuho", "Koishi",
        "Nazrin", "Kogasa", "Ichirin", "Murasa", "Shou", "Byakuren", "Nue",
        "Hatate", "Sunny", "Luna", "Star",
        "Kyouko", "Yoshika", "Seiga", "Tojiko", "Futo", "Miko", "Mamizou",
        "Kokoro",
        "Wakasagihime", "Sekibanki", "Kagerou", "Benben", "Yatsuhashi", "Seija", "Shinmyoumaru", "Raiko",
        "Sumireko", "Kasen",
        "Seiran", "Ringo", "Doremy", "Sagume", "Clownpiece", "Junko", "Hecatia"];
    public static readonly string[] Names = ["博丽灵梦", "雾雨魔理沙", "露米娅", "大妖精", "琪露诺", "红美铃", "小恶魔", "帕秋莉", "十六夜咲夜", "蕾米莉亚", "芙兰朵露",
        "蕾蒂", "橙", "爱丽丝", "莉莉白", "露娜萨", "梅露兰", "莉莉卡", "魂魄妖梦", "西行寺幽幽子", "八云蓝", "八云紫",
        "伊吹萃香", "莉格露", "米斯蒂娅", "上白泽慧音", "因幡帝", "铃仙", "八意永琳", "蓬莱山辉夜", "藤原妹红",
        "梅蒂欣·梅兰可莉", "风见幽香", "射命丸文", "小野冢小町", "四季映姬·亚玛萨那度",
        "秋静叶", "秋穰子", "键山雏", "河城荷取", "犬走椛", "东风谷早苗", "八坂神奈子", "洩矢诹访子",
        "永江衣玖", "比那名居天子", "琪斯美", "黑谷山女", "水桥帕露西", "星熊勇仪",
        "古明地觉", "火焰猫燐", "灵乌路空", "古明地恋",
        "娜兹玲", "多多良小伞", "云居一轮", "村纱水蜜", "寅丸星", "圣白莲", "封兽鵺",
        "姬海棠果", "桑尼·米尔克", "露娜·切尔德", "斯塔·萨菲雅",
        "幽谷响子", "宫古芳香", "霍青娥", "苏我屠自古", "物部布都", "丰聪耳神子", "二岩猯藏",
        "秦心",
        "若鹭姬", "赤蛮奇", "今泉影狼", "九十九弁弁", "九十九八桥", "鬼人正邪", "少名针妙丸", "堀川雷鼓",
        "宇佐见堇子", "茨木华扇",
        "清兰", "铃瑚", "哆来咪·苏伊特", "稀神探女", "克劳恩皮丝", "纯狐", "赫卡提亚·拉碧斯拉祖利"];
    public static int Count => Keys.Length;
    static readonly string[] Hobbies = ["捧茶看热气", "瓶中的星屑", "逗小黑团", "串雏菊", "捏冰兔", "落叶与瞌睡", "夹好书签", "翻一页书", "校准怀表", "哄睡小蝙蝠", "搭水晶积木",
        "掌心白雾", "舔爪洗脸", "整理人偶丝带", "数花瓣", "调弦", "擦拭号嘴", "试一个和弦", "抱住半灵", "端详樱饼", "核对算筹", "扇后小憩",
        "抱着葫芦打盹", "指尖的萤火", "数竹签", "批改作业", "藏好一根胡萝卜", "整理兔耳", "比对药瓶", "掌机存档", "捧一簇暖火",
        "捧着铃兰", "给向日葵浇水", "叼笔拟标题", "背镰小憩", "翻阅善恶簿",
        "接住枫叶", "咬烤红薯", "折纸雏", "拧紧螺丝", "举手瞭望", "查看信仰记录", "叉腰看天", "逗小青蛙",
        "察看云气", "啃着桃子", "藏在桶沿下", "编一角蛛网", "偷偷张望", "举碗小酌",
        "听宠物心声", "追着双尾", "歪头发呆", "晃着脚尖",
        "听寻宝器", "偷看路人", "云山作伴", "望向远方", "竖耳打坐", "合掌诵经", "假扮盆栽",
        "刷新念写相机", "对镜练鬼脸", "仰头看云", "擦亮蓝宝石",
        "握帚练嗓", "垂涎三尺", "细看道符", "抱臂漏电", "指尖转盘", "执笏沉思", "烟圈看戏",
        "面具眨眼",
        "梳理鬓发", "低头小睡", "望月理尾", "拧轴调弦", "伏琴叹气", "藏起逆箭", "举针远眺", "轻点鼓棒",
        "翻看怪谈", "闭目养气",
        "倚杵站岗", "数串团子", "抱枕吐泡", "低头笔谈", "盯着火苗", "掌心望月", "指尖托星"];
    public static IEnumerable<int> Ids => Enumerable.Range(0, Count);
    // Shared by the visitor panel, command completion and direct commands.
    internal static readonly string[] Pinyin = """
        bolilingmeng wuyumolisha lumiya dayaojing qilunuo hongmeiling xiaoemo paqiuli shiliuyexiaoye leimiliya fulanduolu
        leidi cheng ailisi lilibai lunasa meilulan lilika hunpoyaomeng xixingsiyouyouzi bayunlan bayunzi
        yichuicuixiang ligelu misidiya shangbaizehuiyin yinfandi lingxian bayiyonglin penglaishanhuiye tengyuanmeihong
        meidixinmeilankeli fengjianyouxiang shemingwanwen xiaoyezhongxiaoting sijiyingjiyamasanadu
        qiujingye qiurangzi jianshanchu hechenghequ quanzouhua dongfengguzaomiao babanshennaizi xieshizoufangzi
        yongjiangyijiu binamingjutianzi qisimei heigushannv shuiqiaopaluxi xingxiongyongyi
        gumingdijue huoyanmaolin lingwulukong gumingdilian
        naziling duoduoliangxiaosan yunjuyilun cunshashuimi yinwanxing shengbailian fengshouye
        jihaitangguo sangnimierke lunaqieerde sitasafeiya
        youguxiangzi gonggufangxiang huoqinge suwotuzigu wububudu fengcongershenzi eryantuanzang
        qinxin
        ruoluji chimanqi jinquanyinglang jiushijiubianbian jiushijiubaqiao guirenzhengxie shaomingzhenmiaowan kuchuanleigu
        yuzuojianjinzi cimuhuashan
        qinglan linghu duolaimisuyite xishentannv kelaoenpisi chunhu hekatiyalabisilazuli
        """.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    public static int Find(string arg)
    {
        int exact = Array.IndexOf(Names, arg);
        if (exact >= 0) return exact;
        if (arg is "梅蒂" or "梅蒂欣" or "梅迪欣" or "梅蒂馨" or "梅蒂欣·梅兰可莉") return 31;
        if (arg is "幽香" or "风见幽香" or "花妈" or "yuuka" or "yuka") return 32;
        if (arg is "文" or "文文" or "射命丸") return 33;
        if (arg is "映姬" or "四季大人" or "四季映姬" or "阎魔" or "shiki") return 35;
        if (arg is "静叶" or "秋姊" or "秋姐姐") return 36;
        if (arg is "穰子" or "秋穣子" or "秋穰" or "秋妹妹") return 37;
        if (arg is "雏" or "转转") return 38;
        if (arg is "荷取" or "河童") return 39;
        if (arg is "椛" or "犬走" or "白狼") return 40;
        if (arg is "诹访子" or "泄矢诹访子" or "青蛙子") return 43;
        if (arg is "衣玖姐" or "龙宫使者") return 44;
        if (arg is "天子" or "天人") return 45;
        if (arg is "琪斯梅" or "桶子") return 46;
        if (arg is "帕露西" or "桥姬" or "帕露茜") return 48;
        if (arg is "勇仪" or "勇儀" or "星熊勇儀") return 49;
        if (arg is "觉" or "觉大人" or "古明地覺") return 50;
        if (arg is "燐" or "阿燐" or "阿磷" or "火焰猫磷" or "rin") return 51;
        if (arg is "空" or "阿空" or "灵乌路空（阿空）" or "okuu") return 52;
        if (arg is "恋" or "恋恋" or "古明地戀") return 53;
        if (arg is "娜兹琳" or "娜兹" or "纳兹玲") return 54;
        if (arg is "小伞" or "小傘") return 55;
        if (arg is "云山" or "一轮" or "一轮与云山" or "云居一轮与云山" or "unzan") return 56;
        if (arg is "水蜜" or "村纱" or "船长" or "minamitsu") return 57;
        if (arg is "星" or "星大人" or "寅丸" or "sho") return 58;
        if (arg is "圣" or "白莲" or "住持") return 59;
        if (arg is "鵺" or "阿鵺") return 60;
        if (arg is "果" or "羽立" or "姬海棠羽立" or "果果") return 61;
        if (arg is "桑妮" or "桑尼" or "桑尼米尔克") return 62;
        if (arg is "露娜" or "露娜切尔德") return 63;
        if (arg is "斯塔" or "斯塔萨菲雅") return 64;
        if (arg is "响子" or "響子" or "kyoko") return 65;
        if (arg is "娘娘" or "青娥娘娘") return 67;
        if (arg is "屠自古" or "屠自古娘娘") return 68;
        if (arg is "太子" or "神子大人") return 70;
        if (arg is "猯藏" or "狸猫" or "二岩" or "二岩貒藏" or "二岩猯蔵") return 71;
        if (arg is "心" or "心酱" or "面灵气") return 72;
        if (arg is "若鹭" or "人鱼" or "若鷺姫") return 73;
        if (arg is "蛮奇" or "赤蛮奇头") return 74;
        if (arg is "弁弁" or "弁々") return 76;
        if (arg is "八桥" or "八橋") return 77;
        if (arg is "小人" or "小碗" or "针妙丸" or "針妙丸" or "shinmyomaru") return 79;
        if (arg is "堇子" or "宇佐見菫子" or "菫子") return 81;
        if (arg is "华扇" or "仙人" or "茨木華扇") return 82;
        if (arg is "哆来咪" or "哆来咪苏伊特") return 85;
        if (arg is "皮丝" or "小丑" or "克劳恩皮斯") return 87;
        if (arg is "赫卡" or "赫卡提亚" or "赫卡提娅" or "赫卡提亚拉碧斯拉祖利") return 89;
        if (arg == "帝") return 26;
        if (arg is "铃仙·优昙华院·因幡" or "优昙华" or "udonge") return 27;
        if (arg is "米斯蒂娅·萝蕾拉" or "夜雀" or "小碎骨") return 24;
        if (arg == "莉格露·奈特巴格") return 23;
        if (arg == "蓝") return 20;
        if (arg == "紫") return 21;
        if (arg == "lily") return 14;
        if (arg.Length < 2) return -1;
        int known = Ids.FirstOrDefault(k => Keys[k].Equals(arg, StringComparison.OrdinalIgnoreCase) || Names[k].Contains(arg), -1);
        if (known >= 0 || !arg.All(char.IsAsciiLetter)) return known;

        // Cheng is an exact name even though it also occurs in Hecheng Hequ.
        // For fragments, leave ambiguous names to the candidate list.
        int found = -1;
        for (int i=0; i<Pinyin.Length; i++)
        {
            if (Pinyin[i].Equals(arg,StringComparison.OrdinalIgnoreCase)) return i;
            if (!Pinyin[i].Contains(arg,StringComparison.OrdinalIgnoreCase)) continue;
            found = found == -1 ? i : -2;
        }
        return Math.Max(-1,found);
    }
    public static string Title(int id, Pose pose)
    {
        if (pose == Pose.Idle) return Hobbies[id];
        if (pose == Pose.Encore) return Encore.Titles[id];
        if (pose is Pose.Arrive or Pose.Depart && Visits.TryGetValue(id, out var visit))
            return pose == Pose.Arrive ? visit.arrive : visit.depart;
        string name = Acts.Name(id, pose);
        if (!string.IsNullOrEmpty(name)) return name;
        var clip = Animations.Info(pose);
        return id switch { 0 when clip.Reimu.Length != 0 => clip.Reimu, 1 when clip.Marisa.Length != 0 => clip.Marisa, _ => clip.Name };
    }
    public static readonly Dictionary<int, (string arrive, string depart)> Visits = new()
    {
        [0] = ("阴阳玉开道", "化符归社"),
        [1] = ("扫帚急停", "逐星远行"),
        [2] = ("黑团探头", "熄灯啦"),
        [3] = ("雏菊初绽", "花瓣合拢"), [5] = ("踏莲入阵", "收拳归山"),
        [6] = ("书签引路", "归还借书卡"), [7] = ("新月书扉", "月沉书海"),
        [10] = ("折光棱镜", "七色余晖"),
        [4] = ("破冰而出", "碎冰乘风"),
        [8] = ("拨动时针", "偷走一秒"),
        [9] = ("月下小蝙蝠", "化蝠归巢"),
        [11] = ("雪绒落肩", "随雪归眠"), [12] = ("猫掌一跃", "两尾一闪"),
        [13] = ("提线登场", "人偶谢幕"), [14] = ("春风送信", "花间远行"),
        [15] = ("弱起小节", "余韵"), [16] = ("金色前奏", "休止符"), [17] = ("踏键而来", "琶音消散"),
        [18] = ("半灵引路", "追上半灵"), [19] = ("蝶影成形", "归于樱海"),
        [20] = ("九尾结印", "符纸归阵"), [21] = ("隙间探身", "合上隙间"),
        [22] = ("雾中酒香", "散成一团雾"), [23] = ("循光而来", "萤火归林"),
        [24] = ("提灯开张", "卷帘打烊"), [25] = ("翻开旧卷", "合上书页"),
        [26] = ("幸运一跳", "钻进兔洞"), [27] = ("月兔着陆", "折返信号"),
        [28] = ("星盘显影", "星尘入瓶"), [29] = ("竹中月华", "月门合拢"),
        [30] = ("余烬重生", "化作火羽"),
        [31] = ("铃兰摇醒", "藏进花铃"), [32] = ("花轮开伞", "伞收夕照"),
        [33] = ("破风送报", "黑羽截稿"), [34] = ("灯舟渡岸", "摇橹入雾"),
        [35] = ("镜开两仪", "落印闭庭"), [36] = ("枫旋落肩", "随叶归山"),
        [37] = ("稻穗迎秋", "满筐而归"), [38] = ("纸雏出水", "厄随水逝"),
        [39] = ("水轮着陆", "潜航泡影"), [40] = ("越涧巡哨", "循迹入林"),
        [41] = ("蛇风引路", "乘星归社"), [42] = ("御柱列阵", "绳结封山"),
        [43] = ("荷叶三跳", "铁轮沉波"),
        [44] = ("雷云织羽", "羽衣引电"), [45] = ("乘石破云", "桃花归天"),
        [46] = ("吊桶探井", "收绳回井"), [47] = ("垂丝入场", "沿网攀回"),
        [48] = ("桥下青灯", "沉入绿波"), [49] = ("酒碗开道", "大步归宴"),
        [50] = ("心声开锁", "轻阖心扉"), [51] = ("猫车急停", "双尾追火"),
        [52] = ("日轮点火", "黑羽余温"), [53] = ("忽然在场", "留下蔷薇"),
        [54] = ("循声出土", "尾尖入洞"), [55] = ("伞降水洼", "收伞弹走"),
        [56] = ("云掌相迎", "乘云归去"), [57] = ("落锚靠岸", "起锚远航"),
        [58] = ("金轮引塔", "循光归寺"), [59] = ("莲台开卷", "合卷乘风"),
        [60] = ("飞碟信号", "正体不明")
    };
    static Roster()
    {
        for (int i=0;i<FinaleTitles.Visits.Length;i++) Visits.Add(61+i,FinaleTitles.Visits[i]);
    }
}

// This is an export-time cel compositor. No shader, interpolation or runtime resampling.
static class Effects
{
    internal static readonly int[] Accent = [0xfa6459, 0xffc457, 0xad7aed, 0x84e591, 0x63d7ff, 0x43d9a8, 0xf66585, 0xe799f8, 0x98b6fa, 0xef629d, 0xff8e4f,
        0xa5ddff,0xff7861,0x86caff,0xffc8e0,0xfdd98a,0x9beeff,0xff94a9,0xb5ffdf,0xffb8e4,0xffdd78,0xc694ff,
        0xffac51,0xb3fc64,0xffaccd,0x95d6ff,0xff96ae,0xef8efa,0x80efeb,0xffb3df,0xff7147,
        0xdc81f9,0xffc44e,0xfa6951,0x9ce9f5,0x5ce8b9,0xff844f,0xf6ca56,0xe477b5,
        0x74d7ff,0xff8978,0x94f8c7,0xe49cff,0xffdd79,
        0x8fcaff,0xff936f,0x7ee2a6,0xf2c053,0x8ad975,0xff966b,0xf497bf,0x69dec4,0xffb240,
        0x92f0b9,0xd4c1fa,0x62deff,0xe4a7d7,0x65c6ed,0xffdb71,0xdeafee,0xf37a93,
        0xc08aff, 0xff9d59, 0xffedb0, 0x759bff,
        0x8eebbf, 0x70cacc, 0x89dbff, 0x9cef98, 0xfff5cd, 0xecb0ff, 0xc79566,
        0xff87b6,
        0x54cce9, 0xff6a57, 0xcc7a81, 0xc598e2, 0xeca6bb, 0xfc6977, 0xeb92ee, 0xff7762,
        0xb787df, 0xfba8b2,
        0x6bbfff, 0xf3cc56, 0xff93bc, 0xe6ecff, 0xffa34d, 0xff7336, 0x75ccff];
    public static Bitmap Paint(int id, Pose p, int f)
    {
        if (p is Pose.Arrive or Pose.Depart && Roster.Visits.ContainsKey(id))
            return StageArt.VisitBody(id, p, f);
        if (Gestures.Uses(p)) return Gestures.Paint(id, p, f, Accent[id]);
        if (id == 10 && p == Pose.Special) return CastArt.QuartetLead(f);
        var b = id < 2 ? PixelArt.Paint(id == 1, p, f) : CastArt.Paint(id, p, f);
        if (Animations.Solo(p) && (id > 10 || StageArt.ScarletUsesAct(id, p)))
            Acts.Draw(b, id, p, f);
        return b;
    }
}
