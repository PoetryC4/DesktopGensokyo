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
    public string Command => Parts.Length == 3 ? "tea" : "link " + string.Join(" ", Parts.Select(p => Roster.Names[p.Id]));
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
                new(53,312,0,Treasure,-1)))
    ];
}
