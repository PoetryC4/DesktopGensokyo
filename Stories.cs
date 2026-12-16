// Keep the original two-cue exchange as a compact alternative for crowded spots.
sealed class Stories
{
    internal record Duo(string Name, Pose First, Pose Reply, Pose EndA, Pose EndB);
    static readonly Dictionary<(int, int), Duo> scripts = new()
    {
        [(0, 1)] = new("红白与黑白", Pose.Special, Pose.Trick, Pose.Flourish, Pose.Flourish),
        [(1, 6)] = new("防盗演习", Pose.Treasure, Pose.Skill, Pose.Trick, Pose.Special),
        [(1, 7)] = new("借书攻防", Pose.Treasure, Pose.Trick, Pose.Trick, Pose.Special),
        [(1, 10)] = new("陪玩时间", Pose.Flourish, Pose.Treasure, Pose.Trick, Pose.Trick),
        [(2, 4)] = new("笨蛋邻居", Pose.Special, Pose.Skill, Pose.Snow, Pose.Treasure),
        [(3, 4)] = new("监护人模式", Pose.Trick, Pose.Special, Pose.Special, Pose.Treasure),
        [(5, 8)] = new("摸鱼执法", Pose.Special, Pose.Skill, Pose.Skill, Pose.Treasure),
        [(6, 7)] = new("主人与使魔", Pose.Trick, Pose.Treasure, Pose.Flourish, Pose.Trick),
        [(7, 9)] = new("图书馆午后", Pose.Trick, Pose.Flourish, Pose.Flourish, Pose.Skill),
        [(8, 9)] = new("大小姐的日常", Pose.Flourish, Pose.Special, Pose.Treasure, Pose.Skill),
        [(9, 10)] = new("姐妹时间", Pose.Flourish, Pose.Treasure, Pose.Treasure, Pose.Flourish),
        [(1, 13)] = new("人偶的借书证", Pose.Treasure, Pose.Special, Pose.Trick, Pose.Flourish),
        [(3, 14)] = new("交换花环", Pose.Flourish, Pose.Trick, Pose.Wave, Pose.Flourish),
        [(4, 11)] = new("雪人的老师", Pose.Trick, Pose.Trick, Pose.Flourish, Pose.Flourish),
        [(7, 13)] = new("图书馆茶会", Pose.Trick, Pose.Trick, Pose.Flourish, Pose.Treasure),
        [(8, 18)] = new("谁先扫完", Pose.Special, Pose.Treasure, Pose.Flourish, Pose.Wave),
        [(11, 14)] = new("春追着冬跑", Pose.Skill, Pose.Treasure, Pose.Trick, Pose.Special),
        [(12, 20)] = new("梳毛大作战", Pose.Trick, Pose.Flourish, Pose.Skill, Pose.Treasure),
        [(12, 21)] = new("隙间逗猫", Pose.Flourish, Pose.Flourish, Pose.Treasure, Pose.Trick),
        [(15, 16)] = new("抢拍了", Pose.Trick, Pose.Skill, Pose.Treasure, Pose.Treasure),
        [(15, 17)] = new("弓弦与黑白键", Pose.Trick, Pose.Flourish, Pose.Special, Pose.Special),
        [(16, 17)] = new("号角滑音", Pose.Trick, Pose.Trick, Pose.Treasure, Pose.Treasure),
        [(18, 19)] = new("最后一串团子", Pose.Skill, Pose.Trick, Pose.Think, Pose.Flourish),
        [(19, 21)] = new("隙间偷樱饼", Pose.Trick, Pose.Flourish, Pose.Skill, Pose.Skill),
        [(20, 21)] = new("叫主人起床", Pose.Trick, Pose.Trick, Pose.Skill, Pose.Flourish),
        [(0, 22)] = new("神社借碗", Pose.Treasure, Pose.Trick, Pose.Skill, Pose.Special),
        [(21, 22)] = new("宴会搭档", Pose.Treasure, Pose.Special, Pose.Flourish, Pose.Trick),
        [(22, 24)] = new("深夜酒友", Pose.Trick, Pose.Special, Pose.Skill, Pose.Trick),
        [(4, 23)] = new("萤火与冰", Pose.Trick, Pose.Skill, Pose.Treasure, Pose.Special),
        [(23, 24)] = new("夜行双人组", Pose.Special, Pose.Special, Pose.Treasure, Pose.Flourish),
        [(19, 24)] = new("最后一串烤鳗", Pose.Trick, Pose.Special, Pose.Flourish, Pose.Treasure),
        [(25, 30)] = new("竹林巡夜", Pose.Trick, Pose.Treasure, Pose.Flourish, Pose.Flourish),
        [(4, 25)] = new("重做算术题", Pose.Special, Pose.Skill, Pose.Think, Pose.Flourish),
        [(26, 27)] = new("胡萝卜失踪案", Pose.Flourish, Pose.Trick, Pose.Skill, Pose.Treasure),
        [(26, 28)] = new("打工兔", Pose.Skill, Pose.Flourish, Pose.Trick, Pose.Treasure),
        [(27, 28)] = new("师徒配药", Pose.Treasure, Pose.Special, Pose.Flourish, Pose.Flourish),
        [(28, 29)] = new("公主与军师", Pose.Treasure, Pose.Trick, Pose.Flourish, Pose.Flourish),
        [(28, 30)] = new("药师的微笑", Pose.Treasure, Pose.Trick, Pose.Special, Pose.Think),
        [(29, 30)] = new("永夜追月", Pose.Special, Pose.Special, Pose.Flourish, Pose.Flourish),
        [(17, 24)] = new("即兴伴奏", Pose.Special, Pose.Trick, Pose.Flourish, Pose.Skill),
        [(12, 26)] = new("猫兔捉迷藏", Pose.Trick, Pose.Trick, Pose.Flourish, Pose.Special)
    };
    static (int, int) Key(int a, int b) => (Math.Min(a, b), Math.Max(a, b));
    public static bool Has(int a, int b) => scripts.ContainsKey(Key(a, b));
    public static string List => "★ 含追逐演出\n" + string.Join("　", scripts.Keys.Select(k =>
        (Chase.Find([k.Item1, k.Item2]) != null ? "★" : "") + Roster.Names[k.Item1] + "+" + Roster.Names[k.Item2]));
    readonly Dictionary<(int, int), double> near = new(), cooldown = new();
    readonly List<(Pet actor, Pose start, Pose end)> cast = [];
    double secondCue, nextTea, nextStory, nextTrio;
    static readonly int[][] Trios = Chase.All.Where(s => s.Parts.Length == 3 && s.Command != "tea")
        .Select(s => s.Parts.Select(p => p.Id).ToArray()).ToArray();
    internal static int MissingPartner(IEnumerable<int> available, int previous)
    {
        var present = available.ToHashSet();
        foreach (var ids in Trios)
        {
            var absent = ids.Where(id => !present.Contains(id)).ToArray();
            if (absent.Length == 1 && absent[0] != previous) return absent[0];
        }
        return -1;
    }
    Performance? performance;
    double opening;
    int lastBeat;
    public string Name { get; private set; } = "";
    public bool Playing => performance != null || cast.Count > 0;
    public void Cancel()
    {
        performance?.Stop(); performance = null;
        cast.Clear(); Name = ""; near.Clear();
    }
    bool Begin(Pet[] members, List<Pet> pets, double now)
    {
        performance = Performance.Prepare(members, pets);
        if (performance == null) return false;
        opening = now; lastBeat = 0;
        performance.Apply(0);
        return true;
    }
    void Play(Pet p, Pose start, Pose end)
    {
        p.Perform(start);
        cast.Add((p, start, end));
    }
    void Exchange(Pet a, Pet b, double now, List<Pet> pets)
    {
        if (a.Id > b.Id) (a, b) = (b, a);
        var key = (a.Id, b.Id);
        var story = scripts[key];
        a.B.Direction = a.B.X < b.B.X ? 1 : -1;
        b.B.Direction = -a.B.Direction;
        Name = story.Name;
        if (!Begin([a, b], pets, now))
        {
            Play(a, story.First, story.EndA); Play(b, story.Reply, story.EndB);
        }
        cooldown[key] = now + Random.Shared.Next(90, 181);
    }
    void Tea(Pet[] guests, double now, int limit, List<Pet> pets)
    {
        Name = "红魔馆下午茶";
        nextTea = now + (limit <= 3 ? 1800 : Random.Shared.Next(201, 301));
        if (Begin(guests, pets, now)) return;
        foreach (var p in guests)
        {
            var (initial, end) = p.Id switch
            {
                5 => (Pose.Special, Pose.Flourish),
                6 => (Pose.Trick, Pose.Skill),
                7 => (Pose.Trick, Pose.Flourish),
                8 => (Pose.Special, Pose.Treasure),
                9 => (Pose.Flourish, Pose.Skill),
                _ => (Pose.Treasure, Pose.Trick)
            };
            Play(p, initial, end);
        }
    }

    void Trio(Pet[] group, double now, List<Pet> pets)
    {
        Name = Chase.Find(group.Select(p => p.Id))!.Title;
        nextTrio = now + 210;
        if (Begin(group, pets, now)) return;
        foreach (var p in group)
        {
            var (start, end) = p.Id switch
            {
                12 => (Pose.Flourish, Pose.Treasure),
                20 => (Pose.Flourish, Pose.Treasure),
                21 => (Pose.Flourish, Pose.Trick),
                22 => (Pose.Trick, Pose.Special),
                23 => (Pose.Special, Pose.Treasure),
                24 => (Pose.Special, Pose.Flourish),
                26 => (Pose.Flourish, Pose.Skill),
                27 => (Pose.Trick, Pose.Treasure),
                28 => (Pose.Treasure, Pose.Special),
                _ => (Pose.Trick, Pose.Special)
            };
            Play(p, start, end);
        }
    }
    bool TryTrio(List<Pet> pets, double now)
    {
        if (now < nextTrio || pets.Count < 3) return false;
        foreach (var ids in Trios)
        {
            // Give the trio a downbeat just before the 4 s pair cue.
            var group = pets.Where(p => ids.Contains(p.Id) && p.Idle && p.F.Age >= 3.8 && p.Remaining > 10).ToArray();
            if (group.Length != 3 || group.Any(p => p.ScreenArea != group[0].ScreenArea ||
                group.Any(q => double.Hypot(p.B.X-q.B.X, p.B.Y-q.B.Y) > 300))) continue;
            Trio(group, now, pets);
            return true;
        }
        return false;
    }
    public void Tick(List<Pet> pets, double now, double dt, int limit, Climate climate, bool canPlay, int[]? request)
    {
        if (performance != null)
        {
            int beat = (int)((now - opening) * 10 + 1e-7);
            if (!performance.Intact || beat >= performance.Length) { Cancel(); return; }
            if (beat != lastBeat) performance.Apply(lastBeat = beat);
            return;
        }
        if (Playing)
        {
            if (cast.Any(c => !c.actor.Free || c.actor.IsDisposed || c.actor.F.State != c.start)) { Cancel(); return; }
            if (now >= secondCue)
            {
                foreach (var c in cast) c.actor.Perform(c.end);
                Cancel();
            }
            return;
        }
        if (request != null)
        {
            var group = request.Select(id => pets.First(p => p.Id == id)).ToArray();
            if (group.Length == 2) Exchange(group[0], group[1], now, pets);
            else if (Trios.Any(ids => ids.Order().SequenceEqual(request.Order()))) Trio(group, now, pets);
            else Tea(group, now, limit, pets);
        }
        else
        {
            if (climate.Quiet || now < nextStory) { near.Clear(); return; }
            var group = pets.Where(p => p.Id is >= 5 and <= 10 && p.Idle && p.F.Age > 5 && p.Remaining > 5 &&
                (limit > 3 || p.B.Y >= p.ScreenArea.Top + .75 * p.ScreenArea.Height)).ToArray();
            bool performing = canPlay && TryTrio(pets, now);
            if (!performing && canPlay && group.Length >= 3 && now >= nextTea && (climate.TeaTime || group.All(p => p.F.Age >= 12)))
                Tea(group, now, limit, pets);
            else if (!performing) foreach (var key in scripts.Keys)
            {
                var a = pets.FirstOrDefault(p => p.Id == key.Item1);
                var b = pets.FirstOrDefault(p => p.Id == key.Item2);
                if (a == null || b == null || !a.Idle || !b.Idle || Math.Min(a.Remaining, b.Remaining) < 5 ||
                    now < cooldown.GetValueOrDefault(key) || double.Hypot(a.B.X - b.B.X, a.B.Y - b.B.Y) >= 120)
                {
                    near.Remove(key);
                    continue;
                }
                near[key] = near.GetValueOrDefault(key) + dt;
                if (canPlay && near[key] >= 4) { Exchange(a, b, now, pets); break; }
            }
        }
        if (Playing) { secondCue = now + 1.55; nextStory = now + 90; near.Clear(); }
    }
}
