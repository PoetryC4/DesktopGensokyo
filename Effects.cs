static class Roster
{
    public static readonly string[] Keys = ["Reimu", "Marisa", "Rumia", "Daiyousei", "Cirno", "Meiling", "Koakuma", "Patchouli", "Sakuya", "Remilia", "Flandre",
        "Letty", "Chen", "Alice", "LilyWhite", "Lunasa", "Merlin", "Lyrica", "Youmu", "Yuyuko", "Ran", "Yukari",
        "Suika", "Wriggle", "Mystia", "Keine", "Tewi", "Reisen", "Eirin", "Kaguya", "Mokou"];
    public static readonly string[] Names = ["博丽灵梦", "雾雨魔理沙", "露米娅", "大妖精", "琪露诺", "红美铃", "小恶魔", "帕秋莉", "十六夜咲夜", "蕾米莉亚", "芙兰朵露",
        "蕾蒂", "橙", "爱丽丝", "莉莉白", "露娜萨", "梅露兰", "莉莉卡", "魂魄妖梦", "西行寺幽幽子", "八云蓝", "八云紫",
        "伊吹萃香", "莉格露", "米斯蒂娅", "上白泽慧音", "因幡帝", "铃仙", "八意永琳", "蓬莱山辉夜", "藤原妹红"];
    public static int Count => Keys.Length;
    static readonly string[] Hobbies = ["捧茶看热气", "瓶中的星屑", "逗小黑团", "串雏菊", "捏冰兔", "落叶与瞌睡", "夹好书签", "翻一页书", "校准怀表", "哄睡小蝙蝠", "搭水晶积木",
        "掌心白雾", "舔爪洗脸", "整理人偶丝带", "数花瓣", "调弦", "擦拭号嘴", "试一个和弦", "抱住半灵", "端详樱饼", "核对算筹", "扇后小憩",
        "抱着葫芦打盹", "指尖的萤火", "数竹签", "批改作业", "藏好一根胡萝卜", "整理兔耳", "比对药瓶", "掌机存档", "捧一簇暖火"];
    public static IEnumerable<int> Ids => Enumerable.Range(0, Count);
    public static int Find(string arg)
    {
        int exact = Array.IndexOf(Names, arg);
        if (exact >= 0) return exact;
        if (arg == "帝") return 26;
        if (arg is "铃仙·优昙华院·因幡" or "优昙华" or "udonge") return 27;
        if (arg is "米斯蒂娅·萝蕾拉" or "夜雀" or "小碎骨") return 24;
        if (arg == "莉格露·奈特巴格") return 23;
        if (arg == "蓝") return 20;
        if (arg == "紫") return 21;
        if (arg == "lily") return 14;
        if (arg.Length < 2) return -1;
        return Ids.FirstOrDefault(k => Keys[k].Equals(arg, StringComparison.OrdinalIgnoreCase) || Names[k].Contains(arg), -1);
    }
    public static string Title(int id, Pose pose)
    {
        if (pose == Pose.Idle) return Hobbies[id];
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
        [30] = ("余烬重生", "化作火羽")
    };
}

// This is an export-time cel compositor. No shader, interpolation or runtime resampling.
static class Effects
{
    static readonly int[] Accent = [0xfa6459, 0xffc457, 0xad7aed, 0x84e591, 0x63d7ff, 0x43d9a8, 0xf66585, 0xe799f8, 0x98b6fa, 0xef629d, 0xff8e4f,
        0xa5ddff,0xff7861,0x86caff,0xffc8e0,0xfdd98a,0x9beeff,0xff94a9,0xb5ffdf,0xffb8e4,0xffdd78,0xc694ff,
        0xffac51,0xb3fc64,0xffaccd,0x95d6ff,0xff96ae,0xef8efa,0x80efeb,0xffb3df,0xff7147];
    public static Bitmap Paint(int id, Pose p, int f)
    {
        if (p is Pose.Arrive or Pose.Depart && Roster.Visits.ContainsKey(id))
            return StageArt.VisitBody(id, p, f);
        var basePose = p switch
        {
            Pose.Rain or Pose.Sun => Pose.Think,
            Pose.Snow or Pose.Breeze or Pose.Arrive or Pose.Depart => Pose.Idle,
            _ => p
        };
        var index = p is Pose.Arrive or Pose.Depart ? 0 : f;
        var b = id < 2 ? PixelArt.Paint(id == 1, basePose, index) : CastArt.Paint(id, basePose, index);
        if (p is Pose.Special or Pose.Trick or Pose.Treasure or Pose.Skill or Pose.Flourish)
            Acts.Draw(b, id, p, f);
        if (basePose == p) return b;

        const int white = 0xfffbea;
        int accent = Accent[id];
        void Dot(int x, int y, int rgb)
        {
            if ((uint)x >= 36 || (uint)y >= 44) return;
            var color = rgb < 0 ? Color.Transparent : Color.FromArgb(255, Color.FromArgb(rgb));
            for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) b.SetPixel(2 * x + i, 2 * y + j, color);
        }
        void Spark(int x, int y, int color, int span = 1)
        {
            for (int i = 1; i <= span; i++)
            {
                Dot(x, y - i, color); Dot(x, y + i, color);
                if (i == 1) { Dot(x - 1, y, color); Dot(x + 1, y, color); }
            }
            Dot(x, y, white);
        }
        if (p is Pose.Arrive or Pose.Depart)
        {
            // Two distinct silhouettes. Appear out of a seal, then scatter upwards like fireflies.
            bool inward = p == Pose.Arrive;
            int phase = inward ? f : 2 - f;
            for (int y = 0; y < 44; y++) for (int x = 0; x < 36; x++)
            {
                if (b.GetPixel(x * 2, y * 2).A == 0) continue;
                int jitter = (x * 17 + y * 11 + id * 7 + x * y) % 7;
                int d = (inward ? 43 - y : y) + jitter;
                int end = phase switch { 0 => 0, 1 => 28, _ => 52 };
                if (d >= end) Dot(x, y, -1);
                else if (d >= end - 3) Dot(x, y, jitter < 3 ? white : accent);
            }
            if (inward)
            {
                int radius = f == 0 ? 9 : 15;
                for (int x = -radius; x <= radius; x++)
                {
                    int y = Math.Abs(x) * 4 / radius;
                    Dot(18 + x, 43 - y, (x + f) % 5 == 0 ? white : accent);
                    if (f == 0 || Math.Abs(x) > 10) Dot(18 + x, 35 + y, accent);
                }
                if (f < 2) Spark(18, 30 - f * 18, accent, 2);
                Spark(8 - 2 * f, 31 - 10 * f, accent, f == 1 ? 2 : 1);
                Spark(27 + 2 * f, 27 - 8 * f, accent, 2);
            }
            else
            {
                for (int j = 0; j < 7; j++)
                {
                    int x = 3 + (id * 11 + j * 9 + 2 * f) % 30, y = 39 - j * 4 - f * 6;
                    if (j % 2 == 0) Spark(x, y, accent, j == 2 ? 2 : 1);
                    else { Dot(x, y, white); Dot(x + 1, y, accent); }
                }
            }
        }
        else if (p == Pose.Rain)
        {
            for (int i = 0; i < 8; i++)
            {
                int x = (i % 2 == 0 ? 2 : 31) + (i * 3) % 5 - f, y = (i * 13 + 5 * f) % 38;
                Dot(x + 1, y, 0x6f94cd); Dot(x, y + 1, 0x88cdfa); Dot(x, y + 2, 0xc7ecff);
            }
            for (int j = -f; j <= f; j++) { Dot(5 + j, 42, 0x8ecefb); Dot(30 + j, 40, 0xabcff6); }
        }
        else if (p == Pose.Snow)
        {
            for (int i = 0; i < 7; i++)
            {
                int x = (i % 2 == 0 ? 2 : 29) + (i * 7 + f) % 5, y = 2 + (i * 19 + 4 * f) % 39;
                if (i % 3 == 0) Spark(x, y, 0xbdeaff);
                else { Dot(x, y, white); Dot(x + 1, y, 0x99d2ec); }
            }
        }
        else if (p == Pose.Sun)
        {
            for (int i = 0; i < 3; i++)
            {
                int x = i == 0 ? 3 : i == 1 ? 8 : 32;
                int y = i == 0 ? 9 : i == 1 ? 4 : 23;
                if (i == f) Spark(x, y, 0xffc74c, 2);
                else { Dot(x, y, 0xffd585); Dot(x + 1, y - 1, white); }
            }
        }
        else
        {
            for (int i = 0; i < 3; i++)
            {
                int x = 2 + (i * 13 + f * 8) % 30, y = i == 0 ? 2 : i == 1 ? 32 - f : 40 + f;
                for (int j = 2; j <= 5; j++) Dot(x - j, y + 1, 0xb4e9e6);
                Dot(x, y, 0x619c67); Dot(x + 1, y - 1, 0x80c773); Dot(x + 2, y - 1, 0xdcf082); Dot(x + 1, y, 0x418968);
            }
        }
        return b;
    }
}
