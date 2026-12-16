// Coordinates are relative to the lead actor's feet. One beat is 100 ms.
// A mark holds its pose and travels at a constant stride until the next mark.
using static Pose;
using static Accent;

enum Accent { None, Stars, Book, Wind, Frost, Hearts, Watch, Sugar, Alarm }

readonly record struct Mark(int At, int X, int Y, Pose Pose, int Face = 1, Accent Fx = None, bool Cut = false);
readonly record struct Cue(int X, int Y, int Face, Pose Pose, int Beat, Accent Fx);
sealed record Part(int Id, params Mark[] Marks)
{
    public Cue At(int beat)
    {
        int i = Array.FindLastIndex(Marks, m => m.At <= beat);
        var a = Marks[i];
        var b = i + 1 < Marks.Length ? Marks[i + 1] : a;
        int elapsed = beat - a.At;
        int Step(int start, int finish) => b.Cut || a.At == b.At ? start :
            start + 2 * (int)Math.Round((finish - start) * elapsed / (2.0 * (b.At - a.At)));
        return new(Step(a.X, b.X), Step(a.Y, b.Y), a.Face, a.Pose, elapsed, a.Fx);
    }
}
sealed record Chase(string Title, string Caption, int Length, params Part[] Parts)
{
    public string Command => Parts.Length == 3
        ? Parts[0].Id switch { 15 => "concert", 12 => "family", 24 => "market", 26 => "clinic", _ => "tea" }
        : "link " + string.Join(" ", Parts.Select(p => Roster.Names[p.Id]));
    public Cue[][] Frames() => Parts.Select(p => Enumerable.Range(0, Length).Select(p.At).ToArray()).ToArray();
    public static Chase? Find(IEnumerable<int> ids)
    {
        var sorted = ids.Order().ToArray();
        return All.FirstOrDefault(c => c.Parts.Select(p => p.Id).Order().SequenceEqual(sorted));
    }

    public static readonly Chase[] All = [
        new("防盗演习", "魔理沙抱书开溜，小恶魔紧追不舍。一个急转弯，追书的人冲过头了。", 64,
            new(1, new(0,0,0,Treasure,-1), new(10,0,0,Shock,-1,Alarm),
                new(14,0,0,Dash,1,Book), new(20,144,-12,Cruise,1,Book), new(24,224,-12,Cruise,1,Book),
                new(28,248,-112,Dash,-1,Book), new(36,56,-112,Cruise,-1,Book),
                new(40,8,-104,Cruise,-1,Book), new(44,-8,0,Treasure), new(52,-8,0,Trick)),
            new(6, new(0,-96,0,Think), new(9,-96,0,Shock,1,Alarm), new(17,-96,0,Dash,1,Wind),
                new(23,36,0,Cruise,1,Wind), new(32,234,0,Cruise,1,Wind),
                new(34,256,0,Shock,-1,Alarm), new(39,256,0,Dash,-1,Wind),
                new(45,112,0,Cruise,-1,Wind), new(47,88,0,Special,-1))),
        new("摸鱼执法", "美铃惊醒，拔腿就跑。咲夜一拨怀表，已经站在前面等她。", 60,
            new(5, new(0,0,0,Special,-1), new(12,0,0,Shock,-1,Alarm), new(17,0,0,Dash,1,Wind),
                new(23,120,0,Cruise,1,Wind), new(27,200,0,Cruise,1,Wind), new(29,216,0,Shock,1,Alarm),
                new(32,216,0,Cruise,-1,Wind), new(37,146,-10,Cruise,-1),new(39,136,0,Skill),
                new(49,136,0,Flourish)),
            new(8, new(0,-96,0,Skill), new(14,-96,0,Skill,1,Watch), new(21,-96,0,Skill,1,Watch),
                new(24,316,0,Skill,-1,Watch,true), new(32,316,0,Cruise,-1),
                new(39,232,0,Treasure,-1))),
        new("陪玩时间", "芙兰的红晶一亮，魔理沙就从她头顶绕了过去。芙兰转身又追。", 72,
            new(1, new(0,0,0,Flourish,-1), new(8,0,0,Shock,-1,Alarm),
                new(12,0,0,Dash,1,Stars),new(18,144,-12,Cruise,1,Stars),
                new(22,216,-28,Cruise,1,Stars),new(26,232,-128,Dash,-1,Stars),
                new(32,76,-128,Cruise,-1,Stars),new(38,-68,-128,Cruise,-1,Stars),
                new(43,-112,-8,Cruise,-1,Wind),new(45,-120,0,Shock,1,Alarm),
                new(52,-120,0,Rest)),
            new(10, new(0,-96,0,Trick),new(16,-96,0,Dash,1,Hearts),new(22,36,0,Cruise,1,Hearts),
                new(29,190,0,Look,-1),new(33,190,0,Dash,-1,Hearts),new(39,58,0,Cruise,-1,Hearts),
                new(43,-14,0,Cruise,-1,Hearts),new(45,-24,0,Wave,-1,Hearts),new(52,-24,0,Rest,-1))),
        new("监护人模式", "琪露诺刚刚算完就冻住了脚下。大妖精追着她一路滑，最后一起刹车。", 61,
            new(4, new(0,0,0,Special,-1), new(15,0,0,Treasure,-1), new(21,0,0,Shock,1,Alarm),
                new(24,0,0,Cruise,1,Frost),new(34,220,0,Shock,1,Frost),new(37,256,-42,Shock,1,Alarm),
                new(40,280,0,Cruise,1,Frost),new(42,292,0,Look,-1),new(48,292,0,Wave,-1)),
            new(3, new(0,-96,0,Trick),new(15,-96,0,Special),new(24,-96,0,Shock,1,Alarm),
                new(27,-96,0,Dash,1,Wind),new(33,36,-36,Cruise,1,Wind),new(40,176,-8,Cruise,1,Wind),
                new(42,196,0,Special))),
        new("红白与黑白", "灵梦追上扫帚，从上方超了过去。魔理沙一个急刹，帽子飞了。", 59,
            new(1, new(0,0,0,Wave,-1),new(10,0,0,Dash,1,Stars),new(16,108,0,Cruise,1,Stars),
                new(23,220,0,Cruise,1,Stars),new(26,238,0,Look),new(32,238,0,Shock,1,Alarm),
                new(37,238,0,Trick)),
            new(0, new(0,-96,0,Think), new(10,-96,0,Shock,1,Alarm),new(14,-96,0,Dash,1,Wind),
                new(20,12,-108,Cruise,1,Wind),new(31,298,-108,Cruise,1,Wind),
                new(33,338,-96,Cruise,-1),new(38,334,0,Flourish,-1))),
        new("红魔馆下午茶", "茶才端上来，芙兰已经抢走了方糖。姐姐追妹妹，咲夜抄近路把她们拦了下来。", 73,
            new(10, new(0,0,0,Treasure,-1),new(15,0,0,Wave,-1,Hearts),new(21,0,0,Dash,1,Sugar),
                new(27,120,0,Cruise,1,Sugar),new(33,228,0,Cruise,1,Sugar),new(36,246,0,Shock,1,Alarm),
                new(40,246,0,Cruise,-1,Sugar),new(43,216,0,Wave,1,Hearts),new(53,216,0,Treasure)),
            new(9, new(0,-96,0,Flourish),new(17,-96,0,Shock,1,Alarm),new(24,-96,0,Dash,1,Wind),
                new(30,36,-24,Cruise,1,Wind),new(35,126,-24,Cruise,1,Wind),new(38,138,0,Shock),
                new(41,138,0,Cruise,-1),new(43,120,0,Skill),new(54,120,0,Treasure)),
            new(8, new(0,-192,0,Special),new(15,-192,0,Treasure), new(21,-192,0,Cruise,1,Watch),
                new(25,-160,-128,Dash,1,Watch),new(31,144,-128,Cruise,1,Watch),
                new(36,346,-128,Cruise,-1,Watch),new(40,346,0,Cruise,-1),new(43,312,0,Skill,-1),
                new(53,312,0,Treasure,-1))),
        new("春追着冬跑", "莉莉白一路撒花。蕾蒂滑出一串冰晶，回头发现肩头也落了一朵春花。", 67,
            new(11, new(0,0,0,Skill,-1),new(9,0,0,Shock,-1,Alarm),
                new(14,0,0,Dash,1,Frost),new(21,154,-52,Cruise,1,Frost),new(27,276,-52,Cruise,1,Frost),
                new(31,310,0,Look,-1),new(40,310,0,Special,-1),new(61,310,0,Think,-1)),
            new(14, new(0,-96,0,Special),new(18,-96,0,Dash,1,Hearts),new(25,58,-20,Cruise,1,Hearts),
                new(32,198,0,Cruise),new(35,214,0,Flourish),new(44,214,0,Special))),
        new("梳毛大作战", "一看见梳子，橙拔腿就跑。蓝拿出了油豆腐，橙马上停下来洗脸。", 65,
            new(12,new(0,0,0,Trick,-1),new(9,0,0,Shock,-1,Alarm),new(13,0,0,Dash,1,Wind),
                new(20,168,-92,Cruise),new(24,252,0,Cruise),new(26,266,0,Look,-1),
                new(37,266,0,Cruise,-1,Hearts),new(42,198,0,Skill,-1),new(53,198,0,Treasure,-1)),
            new(20,new(0,-96,0,Treasure),new(17,-96,0,Dash,1,Wind),new(25,96,0,Cruise),
                new(27,108,0,Flourish),new(45,108,0,Treasure,1,Hearts))),
        new("骚灵三重奏", "露娜萨抬弓领拍，梅露兰抢进半拍，莉莉卡踩着键盘赶上。三条旋律在空中汇合。", 77,
            new(15,new(0,0,0,Trick,-1),new(12,0,0,Special,-1),new(29,0,0,Cruise),
                new(35,108,-94,Cruise),new(41,216,0,Special,-1),new(62,216,0,Flourish,-1),new(69,216,0,Wave,-1)),
            new(16,new(0,-96,0,Skill),new(10,-96,0,Special),new(29,-96,0,Cruise),
                new(37,48,-94,Cruise),new(41,120,-56,Special),new(62,120,-56,Hover),new(69,120,0,Wave)),
            new(17,new(0,-192,0,Trick),new(18,-192,0,Special),new(29,-192,0,Treasure),
                new(39,-12,-94,Treasure),new(41,24,0,Special),new(62,24,0,Trick),new(69,24,0,Wave))),
        new("八云一家", "橙追着逗猫棒跑，蓝在后面追橙。紫合上扇子，从队首的隙间伸出一只手。", 74,
            new(12,new(0,0,0,Flourish),new(14,0,0,Dash,1,Hearts),new(20,132,-72,Cruise),
                new(26,252,0,Shock,1,Alarm),new(31,252,0,Cruise,-1),new(35,216,0,Skill,-1),
                new(52,216,0,Treasure,-1,Hearts),new(64,216,0,Nap,-1)),
            new(20,new(0,-96,0,Think),new(15,-96,0,Shock,1,Alarm),new(18,-96,0,Dash,1,Wind),
                new(27,102,0,Cruise),new(30,120,0,Flourish),new(47,120,0,Treasure),new(62,120,0,Skill)),
            new(21,new(0,-192,0,Trick),new(12,-192,0,Special),new(24,340,0,Flourish,-1,None,true),
                new(36,340,0,Cruise,-1),new(39,312,0,Treasure,-1),new(56,312,0,Trick,-1))),
        new("永夜追月", "辉夜抛出五难题，妹红振翅追来。两人错身飞过，最后拿烤红薯换了块月饼。", 78,
            new(29,new(0,0,0,Special,-1),new(18,0,0,Skill,-1),new(24,0,0,Dash,1,Stars),
                new(34,240,0,Cruise),new(39,270,-124,Look,-1),new(42,270,-124,Cruise,-1,Stars),
                new(53,-16,-124,Cruise,-1),new(58,-42,0,Think),new(62,-42,0,Flourish)),
            new(30,new(0,-96,0,Think),new(8,-96,0,Special),new(28,-96,0,Dash,1,Wind),
                new(38,144,0,Cruise),new(43,244,0,Shock,-1,Alarm),new(48,244,0,Cruise,-1),
                new(57,64,0,Look,-1),new(62,54,0,Flourish,-1))),
        new("胡萝卜失踪案", "帝叼着胡萝卜蹦走，铃仙循着波纹追上来。帝把胡萝卜藏到背后，开始装乖。", 67,
            new(26,new(0,0,0,Flourish,-1),new(12,0,0,Dash,1,Stars),new(17,110,-92,Cruise),
                new(22,220,0,Cruise),new(25,266,-64,Cruise),new(28,296,0,Look,-1),
                new(34,296,0,Trick,-1),new(49,296,0,Skill,-1,Hearts)),
            new(27,new(0,-96,0,Treasure),new(9,-96,0,Shock,1,Alarm),new(16,-96,0,Dash,1,Wind),
                new(27,124,-50,Cruise),new(32,200,0,Special),new(53,200,0,Trick))),
        new("最后一串烤鳗", "幽幽子伸手再要一串，夜雀卷起摊布开溜。明明已经飞了半条街，客人还拿着扇子在身后等。", 71,
            new(24,new(0,0,0,Special,-1),new(16,0,0,Shock,-1,Alarm),new(21,0,0,Treasure,-1),
                new(28,0,0,Dash,1,Wind),new(37,216,-96,Cruise),new(41,282,0,Look,-1),
                new(47,282,0,Skill,-1),new(55,282,0,Flourish,-1)),
            new(19,new(0,-96,0,Trick),new(16,-96,0,Flourish),new(31,-96,0,Cruise,1,Hearts),
                new(40,120,-96,Cruise,1,Hearts),new(45,186,0,Flourish),new(55,186,0,Trick))),
        new("萤火夜市", "莉格露点起萤灯，夜雀推着小摊换个地方开张。萃香追着香味跑，差一点飞过了头。", 76,
            new(24,new(0,0,0,Trick,-1),new(13,0,0,Treasure,-1),new(21,0,0,Cruise),
                new(30,180,-46,Cruise),new(35,250,0,Special,-1),new(56,250,0,Flourish,-1)),
            new(23,new(0,-96,0,Special),new(21,-96,0,Cruise),new(30,84,-116,Cruise),
                new(35,154,-116,Special),new(56,154,-116,Hover),new(63,154,0,Treasure)),
            new(22,new(0,-192,0,Trick),new(21,-192,0,Shock,1,Alarm),new(24,-192,0,Dash,1,Wind),
                new(33,24,0,Cruise),new(37,92,0,Shock),new(41,92,0,Cruise,-1),
                new(46,58,0,Special),new(67,58,0,Trick))),
        new("兔子工坊", "永琳刚摆好药瓶，帝就把胡萝卜混了进去。铃仙追出去一圈，回来还得接着捣药。", 75,
            new(26,new(0,0,0,Flourish,-1),new(14,0,0,Dash,1,Stars),new(19,120,-84,Cruise),
                new(24,240,0,Look,-1),new(35,240,0,Skill,-1),new(54,240,0,Treasure,-1)),
            new(27,new(0,-96,0,Treasure),new(12,-96,0,Shock,1,Alarm),new(17,-96,0,Dash,1,Wind),
                new(27,144,0,Trick),new(42,144,0,Treasure),new(62,144,0,Flourish,-1)),
            new(28,new(0,-192,0,Special),new(22,-192,0,Cruise),new(32,-12,-42,Cruise),
                new(36,48,0,Treasure),new(52,48,0,Special)))
    ];
}
