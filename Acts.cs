// Foreground cels for the five personal actions. Coordinates are on the same 36 × 44
// grid as the characters. These marks are baked into the PNGs at export time.
static class Acts
{
    static readonly string[][] Titles = [
        ["御币祓除", "颠阴阳玉", "赛钱入箱", "御币扫尘", "灵感一现"],
        ["八卦炉试运转", "帽子飞了", "偷读魔导书", "蘑菇鉴定", "星屑涂鸦"],
        ["宵暗领域", "是这样吗", "黑幕吞糖果", "夜路滑翔", "红眼眨眨"],
        ["妖精急救", "冰棍外交", "躲树后", "透明翅膀", "暖手茶"],
        ["最强算术", "冻青蛙", "桌面结霜", "冰晶回旋", "冰雕展览"],
        ["门卫瞌睡", "太极推手", "彩光莲华掌", "应激立正", "提神茶"],
        ["图书上架", "七曜搬运", "摸鱼漫画", "恶魔应援", "递书"],
        ["七曜轮盘", "不动读书", "咳嗽找药", "贤者之石", "卷轴整理"],
        ["时停清扫", "银色花", "完美红茶", "怀表一瞥", "潇洒行礼"],
        ["洋伞遮阳", "命运丝线", "倒吊吓人", "血之红茶", "威严修复"],
        ["四重存在", "破坏一指", "水晶万华镜", "莱瓦汀", "倒吊贴脸"],
        ["暴风雪华尔兹","哈气成霜","霜点雪花","冬眠前奏","雪人打盹"],
        ["式神瞬移","追尾巴","猫饼摊","洗爪子","扑逗猫棒"],
        ["上海人偶队","人偶茶会","人形缝补","诅咒人偶","丝线缠绕"],
        ["报春啦","花瓣旋舞","叫醒冬眠者","被无视了","雏菊花环"],
        ["安魂小夜曲","乐团指挥","长女威严","雷雨躲避","松香擦弓"],
        ["起床号","精神独奏","缺氧头晕","抢拍","彩旗号角"],
        ["像素音阶","毒舌吐槽","键盘滑板","讨价还价","倒弹音阶"],
        ["斩落花瓣","半灵枕头","庭院打扫","团子时刻","半灵追逐"],
        ["西行樱吹雪","无底胃袋","蝶之邀","饿到透明","装傻歪头"],
        ["式神列阵","九尾键盘","橙的梳毛时间","过劳小憩","油豆腐便当"],
        ["隙间列车","午睡结界","境界折叠","年龄微笑","隙间之手"],
        ["宴会召集","无尽葫芦","掌心小鬼","醉步摇摆","雾化消失"],
        ["萤火提灯","虫群搬运","斗虫观察","被拍就逃","叶片小舟"],
        ["八目鳗摊","夜雀之歌","收摊打包","羽毛蓬松","刷上秘酱"],
        ["历史吞噬","白泽形态","头槌授课","历史讲堂","红笔圈错"],
        ["幸运陷阱","兔耳雷达","好运护身符","装乖","胡萝卜把戏"],
        ["狂气之瞳","垂耳叹气","捣药时间","月都登月舱","波长调谐"],
        ["药剂调配","星线结网","试药微笑","月都敬礼","药箱点数"],
        ["五难题","游戏宅模式","竹取小憩","掩扇挑衅","月下点心"],
        ["凤凰展翅","余火重生","竹林向导","纸符燃尽","烤红薯"],
        ["毒花粉","铃兰花园","想要朋友","人偶关节","铃兰摇篮曲"],
        ["花海绽放","魔炮警告","日光浴","修剪花枝","花冠巡游"],
        ["偷拍快门","团扇起风","超高速取材","截稿地狱","号外撒满天"],
        ["三途摆渡","收割落叶","摸鱼被抓","船费结算","河灯夜航"],
        ["悔悟棒说教","净玻璃之镜","小个子威严","阎魔茶会","善恶天平"],
        ["红叶吹雪","角落发呆","姐妹红薯","存在感稀薄","枫叶书签"],
        ["烤红薯摊","丰收之舞","红薯筐搬运","被说胖","金穗风车"],
        ["转转转","吸走厄运","自身倒霉","想靠近","厄流千灯"],
        ["河童推进器","拆解研究","黄瓜时间","光学迷彩","河童潜艇"],
        ["千里眼哨戒","嗅到入侵者","摸鱼被抓","尾巴摇摆","白狼将棋"],
        ["奇迹召唤","御柱搬运","非想天则","传教时间","星蛙许愿池"],
        ["御柱天降","豪爽大笑","神社施工","酒碗交错","山顶鸣雷"],
        ["青蛙跳跃","铁轮转圈","腹黑微笑","池边垂钓","星莲荷塘"],
        ["羽衣电击","静电体质","礼仪讲座","天气观测","龙宫舞会"],
        ["要下雨了","绯想之剑","啃桃","天人架子","要石冲浪"],
        ["桶中探头","空桶滚落","钓走小星星","吓人反被吓","井底星空"],
        ["结网拉花","蜘蛛秋千","土木施工","被躲开了","蛛丝竖琴"],
        ["嫉妒监视","吃醋","桥姬的诅咒","独饮闷酒","水镜双生"],
        ["怪力开桌","豪饮","三步必杀","掰手腕邀请","酒碗走钢丝"],
        ["读心气泡","宠物集合","被讨厌了","地灵殿茶会","心音留声机"],
        ["猫车巡游","收集掉落物","猫又喷火","蹭蹭请求","怨灵小火车"],
        ["迷你太阳","制御棒掉落","鸟脑袋歪头","黑烟滚滚","日食观测"],
        ["无意识出现","倒立漂浮","玫瑰与帽子","无意识经过","心形迷宫"],
        ["寻宝雷达","老鼠搬运队","打工人叹气","钻地寻宝","奶酪金库"],
        ["哇！吓人","雨中散步","伞面遮羞","舔伞沿","虹色水车"],
        ["云山重拳","云山托举","合掌佛光","云山散开","云上相扑"],
        ["抛锚","幽灵船航行","水花恶作剧","船头远眺","瓶中星舟"],
        ["宝塔激光","老虎打坐","找宝塔","神兽威严","七色折光"],
        ["南无三诵经","魔法卷轴","飞仓冲刺","摸头慈爱","千瓣莲台"],
        ["正体不明","触手吓人","UFO 绑架","被摸头就老实","飞碟套圈"],
        .. FinaleTitles.Actions
    ];
    public static string Name(int id, Pose p) => p switch
    {
        Pose.Special => Titles[id][0],
        Pose.Trick => Titles[id][1],
        Pose.Treasure => Titles[id][2],
        Pose.Skill => Titles[id][3],
        Pose.Flourish => Titles[id][4],
        _ => ""
    };

    public static void Draw(Bitmap b, int id, Pose p, int f)
    {
        var cel = new Layer(b, p, f);
        switch (id)
        {
            // The original leads have their first three actions in PixelArt.
            case 0: cel.Reimu(); break;
            case 1: cel.Marisa(); break;
            case 2: cel.Rumia(); break;
            case 3: cel.Daiyousei(); break;
            case 4: cel.Cirno(); break;
            case 5: cel.Meiling(); break;
            case 6: cel.Koakuma(); break;
            case 7: cel.Patchouli(); break;
            case 8: cel.Sakuya(); break;
            case 9: cel.Remilia(); break;
            case 10: cel.Flandre(); break;
        }
    }

    sealed class Layer(Bitmap b, Pose p, int f)
    {
        const string Spectrum = "Roygcbv";
        int Hand => Pick(26, 23, 25);
        int Pick(int a, int middle, int end) => f == 0 ? a : f == 1 ? middle : end;

        static int Ink(char c) => c switch
        {
            'n' => 0x272441,
            'd' => 0x4e5772,
            's' => 0x8e9abc,
            'W' => 0xcfd6de,
            'w' => 0xfffefa,
            'k' => 0x653748,
            't' => 0x9b593f,
            'T' => 0xd99c60,
            'a' => 0xffe6ba,
            'u' => 0xffb39c,
            'R' => 0x9b1d33,
            'r' => 0xee4651,
            'p' => 0xff95ad,
            'P' => 0xec568e,
            'o' => 0xff8c43,
            'O' => 0xc47725,
            'y' => 0xffd554,
            'Y' => 0xfff6a7,
            'G' => 0x27635c,
            'g' => 0x50bc88,
            'L' => 0x438046,
            'l' => 0x8dd557,
            'm' => 0xc6f787,
            'C' => 0x368bb5,
            'c' => 0x78e4f7,
            'i' => 0xc9feff,
            'B' => 0x414c96,
            'b' => 0x6e92ed,
            'V' => 0x563882,
            'v' => 0xb079e8,
            'h' => 0xefd2ff,
            'x' => 0x181326,
            'D' => 0x382549,
            _ => throw new InvalidDataException("Unmapped prop ink " + c)
        };
        void Dot(int x, int y, char ink)
        {
            if ((uint)x >= 36 || (uint)y >= 44) return;
            var color = Color.FromArgb(255, Color.FromArgb(Ink(ink)));
            for (int dx = 0; dx < 2; dx++)
                for (int dy = 0; dy < 2; dy++) b.SetPixel(x * 2 + dx, y * 2 + dy, color);
        }
        void Art(int x, int y, params string[] rows)
        {
            foreach (string row in rows)
            {
                for (int i = 0; i < row.Length; i++)
                    if (row[i] != '.') Dot(x + i, y, row[i]);
                y++;
            }
        }
        void Line(int x, int y, int u, int v, char ink)
        {
            int n = Math.Max(1, Math.Max(Math.Abs(u - x), Math.Abs(v - y)));
            for (int i = 0; i <= n; i++)
                Dot(x + (int)Math.Round((u - x) * i / (double)n), y + (int)Math.Round((v - y) * i / (double)n), ink);
        }
        void Spark(int x, int y, char ink = 'y', int tall = 1)
        {
            Line(x, y - tall, x, y + tall, ink);
            Line(x - 1, y, x + 1, y, ink);
            Dot(x, y, 'w');
        }
        void Exclaim(int x, int y) => Art(x, y, ".nn.", "nYyn", "nYyn", "noyn", ".yn", ".n", ".yn", ".nn");
        void Orb(int x, int y, char ink)
        {
            Art(x - 2, y - 2, ".ddd", "dwY.d", "dY..d", "d..nd", ".dnn");
            Dot(x + 1, y - 1, ink);
            Line(x - 1, y + 1, x + 1, y - 1, ink);
            Dot(x, y + 1, ink); Dot(x + 1, y, ink);
        }
        void Leaf(int x, int y, bool gold = false)
        {
            if (gold) Art(x, y, "..oyy", ".oyyO", "oOt", "t");
            else Art(x, y, "..lmm", ".glml", "gGL", "G");
        }
        void Tea(int x, int y, bool steam = true)
        {
            Art(x, y, ".ddddd", "dToooTd", "swwwwWds", ".WiicWsW", ".scccs", "WwwwwwwW", ".dssssd");
            if (steam) Art(x + 2 + f % 2, y - 4, ".W", "w", "W", ".w");
        }
        void Book(int x, int y, char cover)
        {
            Art(x, y, ".nnnnnnn", "dWWwwwan", "naaaaTtn", ".nnnnnnn");
            Line(x + 1, y, x + 6, y, cover);
            Line(x + 1, y + 3, x + 6, y + 3, cover);
            Dot(x, y + 2, cover); Dot(x + 5, y + 2, 'R');
        }
        void Bat(int x, int y)
        {
            if (f == 1) Art(x, y, "nn.....nn", ".Dn.n.nD", ".nnnnnnn", "...rnr", "....n");
            else Art(x, y, "..n...n", ".nDnrnDn", "n.nnnnn.n", "....n");
        }

        public void Reimu()
        {
            if (p == Pose.Skill)
            {
                int x = Pick(14, 23, 31), y = Pick(36, 38, 35);
                Line(24, 25 + f, x, y, 't'); Line(25, 25 + f, x + 1, y, 'T');
                Art(23, 24 + f, "tu", "uau", ".ut");
                Art(x - 2, y - 1, "..Rr", ".swwW", ".Www", "swwW", "WwW", ".Ww");
                if (f > 0) Art(x - 12, 41 - f, ".W.....WWWww", "...wwWW");
                Leaf(21 + 5 * f, 39 - 3 * f, true);
                Dot(25 + 4 * f, 42 - 3 * f, 'T'); Dot(22 + 5 * f, 40, 'W');
            }
            else if (p == Pose.Flourish)
            {
                if (f == 0) Spark(31, 8);
                else Exclaim(30, f == 1 ? 2 : 0);
                if (f == 2)
                {
                    Art(0, 21, "....y", "..oyy", "oyyyyyy", "..oyy", "....y");
                    Spark(5, 16, 'r'); Spark(9, 30);
                }
            }
        }

        public void Marisa()
        {
            if (p == Pose.Skill)
            {
                int x = Pick(23, 26, 22), y = Pick(20, 15, 19);
                Line(23, 27 + f, x + 4, y + 8, 'W');
                Line(24, 27 + f, x + 5, y + 8, 'w');
                Art(x, y, "...RRR", ".RRrwrrR", ".RrrwrrR", "RrwwrrwrrR", "RrrrrrrwrR", ".RttaaatR",
                    "...TwaT", "...TwaT", "...ktTk", "...uau");
                if (f == 1) { Spark(25, 15); Spark(34, 16, 'y', 2); }
                if (f == 2)
                {
                    Art(12, 19, ".llm....mll", "...mmmmmm", "....lmlg");
                    Art(5, 15, "..C", ".CiC", "CiwcC", ".CcC", "..C");
                }
            }
            else if (p == Pose.Flourish)
            {
                Art(23, 14, "......y", ".....Yy", ".....yyO", "....Y..o", "yyyy....oyyyy");
                if (f > 0) Art(23, 19, ".Yy.......oy", "...y.....o", "...o.....y", "..oy..Y..oy");
                if (f == 2) Art(25, 23, "y..oyo..o", "oy.....Yo");
                Spark(Pick(34, 26, 29), Pick(18, 22, 14), 'Y', 2);
                if (f == 2) { Spark(22, 22); Spark(33, 26, 'c'); }
            }
        }

        public void Rumia()
        {
            switch (p)
            {
                case Pose.Special:
                    if (f == 0) Orb(28, 22, 'v');
                    else
                    {
                        int radius = f == 1 ? 12 : 17;
                        for (int y = -radius; y <= radius; y++)
                            for (int x = -radius; x <= radius; x++)
                            {
                                int d = radius * radius - x * x - y * y;
                                if (d >= 0) Dot(x + 17, y + 20, d < radius ? 'V' : d < radius * 4 ? 'D' : 'x');
                            }
                        Art(13, 15, "prR....Rrp", "RrR....RrR", ".r......r");
                        Spark(26, 25, 'v'); Dot(9, 23, 'v'); Dot(7, 22, 'V');
                    }
                    Spark(4, 23 - f * 7, 'v'); Spark(30, 18 + f * 8, 'v');
                    break;
                case Pose.Trick:
                    Art(27 + f, 4 - f, ".nnnn", "nhwwvn", "nn.vwn", "...vwn", "..vwn", "..vn", "..n", "..wn", "..nn");
                    if (f == 1) Art(3, 11, ".v..v", "..vv", "vv");
                    break;
                case Pose.Treasure:
                    if (f != 2) Art(12, 22, "...RRRR", "P.RrwpprR.P", "pPRrppprRPp", "P.RrrrrrR.P", "...RRRRR");
                    if (f == 1) Art(11, 21, ".DD.......DD", "VxxD.....DxxV", "DxxxD...DxxxD",
                        "DxxxxxxxxxxxD", "DxxxxxxxxxxxD", ".DxxxxxxxxxD", "..DDxxxxxDD", "....DDDDD");
                    if (f == 2) { Art(16, 28, "p....p", ".rprp", "p...rp"); Spark(21, 24, 'p'); }
                    break;
                case Pose.Skill:
                    for (int i = 0; i < 3; i++)
                    {
                        int start = (i * 2 + f * 3) % 6;
                        Line(start, 22 + i * 4, 11 - i, 21 + i * 4, i == 1 ? 'D' : 'v');
                        Dot(start, 24 + i * 4, 'V');
                    }
                    Bat(1 + f, 13 - f * 3);
                    break;
                case Pose.Flourish:
                    Art(12, 13, "DnnnD..DnnnD", "DrprD..DrprD", ".RrR....RrR", ".DrD....DrD");
                    if (f == 1) Art(19, 13, "DnnnD", "DxxxD", ".rrr", ".DDD");
                    else Spark(24, 14, 'r');
                    Bat(26 - 2 * f, 5 - 2 * f);
                    break;
            }
        }

        public void Daiyousei()
        {
            switch (p)
            {
                case Pose.Special:
                    int y = 22 - f * 5;
                    Art(26, y, "..GGG", "..GmG", "GGmwmgG", "GmwYwmG", "GGmwmGG", "..GmG", "..GGG");
                    Spark(24, y + 2, 'y'); Spark(33, y + 8, 'm', 2);
                    for (int i = 0; i < 5; i++) Dot(23 + i * 2, y + 10 - (i + f) % 3, 'y');
                    break;
                case Pose.Trick:
                    Art(8, 20 - f, ".OOO", "oYaao", "oYaao", "oaaao", "ooooo", "ooyoO", "..T", "..t");
                    Art(24 + f, Hand - 7, ".CCC", "CwicC", "CwicC", "CiicC", "CiccC", "CcccC", "..T", "..t");
                    Spark(31 + f, Hand - 5, 'c');
                    if (f == 2) Spark(7, 17);
                    break;
                case Pose.Treasure:
                    int x = Pick(2, 9, 12);
                    for (int j = 9; j <= 42; j++) Art(x, j, j % 8 < 3 ? "ktTttTtkk" : "ktTTttktk");
                    Art(x - 3, 40, "..kttTttTttkk", ".kttTTtttktkk", "ktTktktTtkkttk");
                    Art(x - 5, 2, ".....LLLLLL...LL", "...LLlmmlllLLLmlL", "..LllmllllLllmllgL",
                        ".LmmllllllggllgggL", "LlllglLggggglgggggG", "LglggggggGGggggggGG", ".GGGGggGG..GggGGG", ".....GG.....GG");
                    Leaf(x - 3, 15); Leaf(x + 7, 33);
                    break;
                case Pose.Skill:
                    foreach (int sign in new[] { -1, 1 })
                    {
                        int a = sign < 0 ? 9 : 26;
                        int q = a + sign * Pick(5, 8, 6);
                        Line(a, 24, q, Hand - 7, 'w'); Line(q, Hand - 7, q + sign, Hand - 2, 'i');
                        Line(q + sign, Hand - 2, a, 26, 'c'); Spark(q, Hand - 6, 'c', 2);
                        Line(a, 26, q, 29 + f, 'w'); Line(q, 29 + f, a, 27, 'i');
                        Spark(a + sign * 3, 31 + 3 * f, 'i');
                    }
                    break;
                case Pose.Flourish:
                    Tea(21, Hand - 4);
                    if (f == 1) Art(27, 12, ".p.p", "pwrpr", ".prr", "..r");
                    break;
            }
        }

        public void Cirno()
        {
            switch (p)
            {
                case Pose.Special:
                    Art(25, 0, "...BBBBB", "..BwwwwwB", ".BwwwwwwwB", "BwwwwwwwwwB", "BwwwwwwwwwB",
                        "BwwwwwwwwwB", "BwwwwwwwwwB", "BwwwwwwwwwB", ".BwwwwwwwB", "..BwwwwwB", "...BBBBB");
                    if (f == 0) Art(28, 2, "..BB", ".bBB", "..BB", "..BB", "..BB", "..BB", ".BBBB");
                    else if (f == 1) Art(28, 2, "BBBBB", "...BB", "...BB", ".BBBB", "BB", "BB", "BBBBB");
                    else
                    {
                        Art(28, 2, ".RRR", "Rr.rR", "Rr.rR", ".RRRR", "...rr", "..rR", ".RR");
                        Spark(24, 4, 'y'); Spark(32, 12, 'y', 2);
                    }
                    break;
                case Pose.Trick:
                    int y = Pick(33, 23, 20);
                    if (f > 0) Art(22, y - 2, ".CiiiiiiiiiC", "CiwiiiiiicccC", "CwiiiiiiicccC", "CiiiiiiiccccC",
                        "CiiiiiicccccC", "CiiiiiccccccC", "CiiiccccccccC", "CicccccccccbC", "CccccccccbbbC", ".CCCCCCCCCCC");
                    Art(24, y, ".GG...GG", "GwxlGlxwG", "GlllllllG", ".GmGGGmG", ".glmmmlg", "GlmwwwwlG", "GG.GGG.GG");
                    if (f > 0) { Line(24, y + 5, 29, y, 'i'); Spark(33, y - 1, 'c', 2); }
                    break;
                case Pose.Treasure:
                    for (int j = 0; j < 3 + f * 2; j++)
                    {
                        int h = 2 + (j * 3 + f) % 5;
                        int a = 31 - j * 5;
                        Line(a, 42 - h, a, 42, 'C'); Line(a + 1, 43 - h, a + 1, 42, 'i');
                        Line(a + 2, 45 - h, a + 2, 42, 'c'); Line(a - 2, 42, a + 2, 42, 'b');
                        Line(a - 2, 41, a + 1, 41, 'w');
                    }
                    Art(26, 29 - f * 2, "...C", "c..i..c", ".i.i.i", "..iwi", "cwiwicw", "..iwi", ".i.i.i", "c..i..c", "...C");
                    break;
                case Pose.Skill:
                    for (int j = 0; j < 6; j++)
                    {
                        double a = (j + f / 3.0) * Math.PI / 3;
                        int u = 17 + (int)Math.Round(15 * Math.Cos(a));
                        int v = 23 + (int)Math.Round(15 * Math.Sin(a));
                        Art(u - 2, v - 4, "..C", ".CiC", "CiwcC", "Cwicc", ".ccC", "..C", "..b");
                        Dot(u + 1, v - 4, 'w');
                    }
                    break;
                case Pose.Flourish:
                    Art(22, 35, "..CCCCCC", ".CwiiiccC", "CwiicccccC", ".CicccccC", "CwiiccccbC", "CccccbbbbC", "CCCCCCCCCC");
                    if (f > 0) Art(22, 27, "CiiC.CiiC", ".CCCCCCC", "CwiiiicccC", "CiiciicccC", "CiiBiBiccC", ".CiiicccC", "..CicccC", "...CccC");
                    if (f == 2)
                    {
                        Line(29, 20, 29, 31, 'B');
                        Art(30, 20, "rrrrr", "rYYrrr", "rrYrr", "rYYr", "rrr");
                        Spark(21, 30, 'i', 2);
                    }
                    break;
            }
        }
        public void Meiling()
        {
            switch (p)
            {
                case Pose.Special:
                    Art(25 + f * 2, 8 - f * 3, "ddddd", "wwwwWd", "...wd", "..wd", ".wd", "wwwwWd", ".dddd");
                    if (f > 0) Art(25, 10, "WWW", ".w", "www");
                    if (f == 2) Art(29, 16, "iii", ".i", "iii");
                    break;
                case Pose.Trick:
                    Leaf(23 + f * 4, 24 - f * 5);
                    Leaf(7 - f * 3, 27 + f * 4, true);
                    Art(20 + f * 2, Hand + 1, "........g", ".......mi", "......iw", "...gii", "gmm");
                    Art(3 + f, 20, "..mgg", ".wm", "ig", "g");
                    break;
                case Pose.Treasure:
                    int x = Pick(18, 21, 29);
                    if (f > 0)
                    {
                        Art(x - 5, 19, "...rrroo", ".PpYYYYoy", ".pYwwwwYyg", "vpYwwwwwYg", "vhwwwwwwic",
                            "bhiwwwwicc", ".bhiwwicC", ".Bbbcccb", "...BBbb");
                        for (int i = 0; i < 7; i++)
                            Line(12 + (i % 3) * 3, 26 + i, x, 22 + i, Spectrum[i]);
                    }
                    Orb(x, 23, f == 0 ? 'o' : 'Y');
                    Spark(x + 4, 18, 'y'); Spark(x - 5, 22 + f, 'g');
                    break;
                case Pose.Skill:
                    if (f == 0) Art(3, 6, "www", ".w", "www");
                    if (f == 1) { Exclaim(28, 1); Art(2, 6, "w..w", ".w.w", "..ww"); }
                    if (f == 2) { Art(28, 10, "..C", ".CwC", "CwicC", ".CcC"); Spark(5, 7, 'c'); }
                    Line(31, 35 - 4 * f, 31, 41 - f * 4, 'W');
                    Line(4, 32 - 4 * f, 4, 38 - f * 4, 'W');
                    break;
                case Pose.Flourish:
                    Tea(21, Hand - 5);
                    Leaf(27 + f, Hand - 9);
                    Leaf(6 - f, 25 + 5 * f, true);
                    break;
            }
        }

        public void Koakuma()
        {
            switch (p)
            {
                case Pose.Special:
                    for (int i = 0; i <= 5; i++)
                    {
                        int a = 22 + i * (f - 1);
                        if (f == 2 && i == 5) a = 28;
                        Book(a, 25 - i * 4, Spectrum[i]);
                    }
                    if (f == 1) Spark(30, 5);
                    else Art(31, 12, ".C", "Cwc", ".c");
                    break;
                case Pose.Trick:
                    Line(24, Hand + 2, 29, Hand - 8, 'T');
                    Spark(29, Hand - 8, 'y', 2);
                    for (int i = 0; i < 3; i++)
                    {
                        int a = 1 + i * 10 + f * 3;
                        Book(a, 32 - (i + f) % 3 * 2, Spectrum[i * 2]);
                        Dot(a - 1, 36, 'v');
                    }
                    break;
                case Pose.Treasure:
                    if (f != 2)
                    {
                        Art(12, 21 + f, ".wwWW..WWww", "RPpPPhpPPppR", "RPwwPPPPwwPR", "RPywpPVppyPR",
                            "RPwwPPypYpPR", "RPPvPPpppPPR", "RRRRRkkRRRRR");
                        Bat(25, 13 - f);
                    }
                    else
                    {
                        Book(14, 26, 'V'); Book(12, 22, 'P'); Book(15, 18, 'R');
                        Exclaim(28, 2);
                    }
                    break;
                case Pose.Skill:
                    Line(26, Hand + 2, 26, Hand - 13, 't');
                    Art(27, Hand - 13, "RRRRR", "rrpprrr", "rpwwprrrr", "rpwwprr", "rrppr", "RRR");
                    for (int i = 0; i < 7; i++)
                    {
                        int u = (i * 5 + f) % 35, v = (i * 3) % 7 + f * 5;
                        Dot(u, v, Spectrum[i]); Dot(u + 1, v + 1, Spectrum[i]);
                    }
                    break;
                case Pose.Flourish:
                    Book(21 + f * 3, Hand - 4, 'V');
                    Spark(27 + f * 3, Hand - 6);
                    if (f == 2) Art(23, 24, "ww", "..ii", "ww");
                    break;
            }
        }

        public void Patchouli()
        {
            switch (p)
            {
                case Pose.Special:
                    for (int i = 0; i < 7; i++)
                    {
                        double angle = i * 2 * Math.PI / 7 + f * .3;
                        int x = 17 + (int)Math.Round(15 * Math.Sin(angle));
                        int y = 21 + (int)Math.Round(17 * Math.Cos(angle));
                        Orb(x, y, Spectrum[i]);
                        if (i % 3 == f) Spark(x, y, Spectrum[i], 2);
                    }
                    break;
                case Pose.Trick:
                    Art(10, 23, "Taaaww.....wwaaaT", "kttttaawwtaattttk", "kVyVVVtkVkVVVyVVk", "kVyhyVtkVkVyhyVVk",
                        "kVyyVVtkVkVVyyVVk", "kVVVVVtkVkVVVVVVk", "ktttttkktkktttttk", ".......Rr");
                    if (f == 1) Art(18, 19, "....aa", "...awa", "..awaa", ".awaa", "awaa", "aaa");
                    if (f == 2) Art(12, 21, ".aa", ".awwaa", "...awwa", ".....aa");
                    break;
                case Pose.Treasure:
                    Art(15 + 3 * f, 19 + Math.Abs(f - 1) * 3, ".ddd", "..d", ".sWs", "swiis", "scggs", "sgGgs", ".ddd");
                    if (f < 2) Art(23 + 3 * f, 17 - f, "..WW", ".WwwW", "WwwwwW", "..WW..W");
                    else { Spark(5, 9, 'm'); Spark(30, 6, 'y', 2); }
                    break;
                case Pose.Skill:
                    int radius = Pick(3, 6, 8);
                    int y0 = Hand + 1;
                    for (int i = 0; i < 6; i++)
                    {
                        double a = i * Math.PI / 3;
                        int dx = (int)Math.Round(radius * Math.Sin(a)), dy = (int)Math.Round(radius * Math.Cos(a));
                        Line(24 + dx, y0 + dy, 24 - dx, y0 + dy, 'v');
                        Line(24 + dx, y0 + dy, 24, y0 - Math.Sign(dy) * radius, 'h');
                        Dot(24 + dx, y0 + dy, Spectrum[i]);
                    }
                    if (f == 2)
                    {
                        Line(24, 5, 24, 40, 'h'); Line(25, 7, 25, 37, 'V');
                        Spark(24, 5, 'v', 2); Spark(24, 40);
                    }
                    Orb(24, y0, 'P');
                    break;
                case Pose.Flourish:
                    for (int i = 0; i < 4; i++)
                    {
                        int a = 4 + i * 7, y = 29 + (i * 3 % 4) * (2 - f);
                        Art(a, y, "tTTTTt", "TwawaT", "TawaaT", "TaaaTT", "TwaaaT", "tTTTTt");
                        Line(a + 1, y + 3, a + 4, y + 3, Spectrum[i * 2]);
                    }
                    if (f == 2) Spark(31, 29);
                    break;
            }
        }
        void Watch(int x, int y)
        {
            Art(x, y, "...OtO", ".tOyyyOt", ".OywwwyO", "OywwdwwyO", "OywwdwwyO", "OywwdwwyO", ".OywwwyO", ".tOyyyOt", "...OOO");
            Line(x + 4, y + 4, x + 4 + Pick(2, 0, -2), y + Pick(4, 6, 3), 'n');
        }
        public void Sakuya()
        {
            switch (p)
            {
                case Pose.Special:
                    if (f == 1)
                    {
                        const string metal = "nddsWWiw";
                        for (int v = 0; v < 44; v++)
                            for (int u = 0; u < 36; u++)
                            {
                                var c = b.GetPixel(2 * u, 2 * v);
                                if (c.A > 0) Dot(u, v, metal[(c.R + c.G + c.B) / 96]);
                            }
                        Art(4, 4, "CiiC.CiiC", "CiwC.CiwC", "CiwC.CiwC", "CiwC.CiwC", "CiwC.CiwC", "CiiC.CiiC");
                    }
                    Watch(23, Hand - 8);
                    for (int i = 0; i < 5; i++)
                    {
                        int x = f == 2 ? 25 + i * 2 : i * 6 + 2;
                        int y = f == 2 ? 40 : 29 + (i * 5 + f) % 12;
                        Art(x, y, "wW", ".s");
                    }
                    break;
                case Pose.Trick:
                    int reach = Pick(2, 4, 6);
                    for (int i = 0; i < 6; i++)
                    {
                        double angle = i * Math.PI / 3;
                        int dx = (int)Math.Round(reach * Math.Sin(angle)), dy = (int)Math.Round(reach * Math.Cos(angle));
                        Line(28, 20, 28 + dx, 20 + dy, 'B');
                        Line(29, 20, 29 + dx, 20 + dy, 'W');
                        Dot(28 + dx, 20 + dy, 'i');
                    }
                    Spark(28, 20);
                    if (f == 2) { Spark(22, 17, 'c'); Spark(34, 23, 'c'); }
                    break;
                case Pose.Treasure:
                    Art(10, 27, ".ddssssssssssssd", "..WWiwwwwwwwwWW", "....ddddddddd");
                    Tea(14, 22, f == 2);
                    int a = Pick(24, 23, 25), h = Pick(22, 15, 19);
                    Art(a - 3, h, "......d", "....sWWs", ".s..dsssd", ".WsswwwwWsdd", "..swiwwwcWsW", "...sciiccCs", "....dsssd");
                    if (f == 1) Art(18, 18, "..tT", ".ot", "o", "t", "o");
                    if (f == 2) Spark(11, 23);
                    break;
                case Pose.Skill:
                    Watch(22, Hand - 8);
                    Art(25, Hand, "....O", "O..y", ".yy");
                    if (f == 2) Exclaim(29, 1);
                    else Spark(30, Hand - 9);
                    break;
                case Pose.Flourish:
                    for (int i = 0; i < 3; i++)
                    {
                        int u = 26 + i * 2 - 4 * f;
                        Line(u, Hand, u + i * 2, Hand - 7 + 2 * f, 'c');
                        Line(u + 1, Hand, u + 1 + i * 2, Hand - 7 + 2 * f, 'w');
                    }
                    Spark(30 - f * 5, Hand - 6, 'i');
                    if (f == 2) Art(2, 30, "w", ".ii", "...ccw");
                    break;
            }
        }

        public void Remilia()
        {
            switch (p)
            {
                case Pose.Special:
                    int y = Pick(3, 0, 1);
                    Line(26, Hand, 23, y + 3, 'k'); Line(27, Hand, 24, y + 3, 'T');
                    Art(7, y, "..............k", "............RrprR", ".........RrppwprrrR", "......RrpppppprpprrrR",
                        "....RrppprpppprpprprrrR", "...RprppprpppprpprpprrrR", "..RppprpprpppprpprppprrrR", ".RrpprppprpppprpprppprprrR",
                        "RwRRRwwRRRwwRRRwwRRRwwRRRwwR", ".Ws.WWs.WWs.WWs.WWs.WWs.WW");
                    break;
                case Pose.Trick:
                    Tea(1, 27 + f, false);
                    int h = Pick(34, 25, 19);
                    Line(7, 29, 12, h, 'R'); Line(12, h, 19, h + 1, 'r'); Line(19, h + 1, 26, Hand, 'r');
                    Art(25, Hand - 2, ".r..rr", "rprr.r", ".rrrR", ".r.r", "r...r");
                    Spark(14, h, 'p');
                    break;
                case Pose.Treasure:
                    b.RotateFlip(RotateFlipType.Rotate180FlipNone);
                    Bat(27 - f, 14 - 4 * f); Bat(1, 9 + f * 3);
                    if (f == 1) Exclaim(29, 26);
                    break;
                case Pose.Skill:
                    Art(21 - f * 2, Hand - 6, "sWiiiWs", "swwwwWs", "sRrrprC", ".sRrrC", "..sRC", "...W", "...s", "...W", ".sWWWs");
                    if (f == 1) Spark(19, 17);
                    break;
                case Pose.Flourish:
                    Art(Pick(24, 13, 12), Pick(34, 2, 0), "O....O....O", "yo..oyO..oy", "YyOOyyYOOyy", ".yyyrryyyy", ".oyypRyyyo", ".OyyyyyyyO", ".OOOOOOOOO");
                    if (f != 0) { Spark(10, 3, 'y'); Spark(25, 4, 'y', 2); }
                    break;
            }
        }
        public void Flandre()
        {
            switch (p)
            {

                case Pose.Trick:
                    if (f == 0) Art(26, 16, ".RRRRRRR", "RrpwrrrrR", "RrpwrwwrR", "RrrrwrwrR", "RrrrwwrrR", "RrrrrrrrR", "RrrrrrrrR", ".RRRRRRR");
                    else
                    {
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4;
                            int u = 28 + (int)Math.Round(Math.Sin(a) * (4 + f));
                            int v = 20 + (int)Math.Round(Math.Cos(a) * (3 + 2 * f)) + 3 * f;
                            Art(u, v, i % 2 == 0 ? "pr" : "Ro", ".r");
                        }
                        Spark(28, 21, 'y', 2);
                    }
                    break;
                case Pose.Treasure:
                    for (int i = 0; i < 7; i++)
                    {
                        int u = 3 + 5 * i, v = 27 + (i + f * 2) % 4 * 3;
                        Spark(u, v, Spectrum[i], 2);
                        Dot(u - 1, v + 1, Spectrum[i]); Dot(u + 1, v - 1, Spectrum[i]);
                    }
                    if (f == 0) Spark(6, 12, 'p', 2);
                    else if (f == 1) Bat(26, 12);
                    else Art(2, 14, ".rwr", "rwrrr", ".awa", ".ttt");
                    break;
                case Pose.Skill:
                    if (f == 0)
                    {
                        Art(22, 13, ".....r", "....ro", "..r.ro", "..royo.r", ".roYYorr", ".royYyrr", ".roYwyo", "..royor", "...roy", "....o");
                    }
                    else if (f == 1)
                    {
                        Art(25, 9, ".r..r", "..ro.r", "...yoor", "..rYyor", "...yYyor", "...royyo", "..roYwyo", "..rYwYyo",
                            "..oywYor", "...yYyor", "...oyor", "..ror", ".oyr");
                    }
                    else
                    {
                        Art(14, 24, "..................r", ".................oy", "...............roYr", "...........rrooyYor",
                            "....r...rooyyYYyor", ".r..rooyyYYYyoor", "..rooyyyyoorr", ".oorroorr");
                        Spark(31, 22, 'o'); Spark(18, 28, 'y');
                    }
                    Spark(26, Hand, 'r', 2);
                    break;
                case Pose.Flourish:
                    b.RotateFlip(RotateFlipType.Rotate180FlipNone);
                    if (f == 0) Bat(1, 12);
                    else if (f == 1) { Exclaim(2, 23); Exclaim(29, 23); }
                    else { Spark(4, 26, 'p', 2); Spark(31, 31, 'y', 2); }
                    break;
            }
        }
    }
}
