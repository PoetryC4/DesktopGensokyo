// One exchange at a time. A second cue only runs while everyone is still playing the first.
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
        [(9, 10)] = new("姐妹时间", Pose.Flourish, Pose.Treasure, Pose.Treasure, Pose.Flourish)
    };
    static (int, int) Key(int a, int b) => (Math.Min(a, b), Math.Max(a, b));
    public static bool Has(int a, int b) => scripts.ContainsKey(Key(a, b));
    public static string List => string.Join("　", scripts.Keys.Select(k => Roster.Names[k.Item1] + "+" + Roster.Names[k.Item2]));
    readonly Dictionary<(int, int), double> near = new(), cooldown = new();
    readonly List<(Pet actor, Pose start, Pose end)> cast = [];
    double secondCue, nextTea, nextStory;
    public string Name { get; private set; } = "";
    public bool Playing => cast.Count > 0;
    public void Cancel() { cast.Clear(); Name = ""; near.Clear(); }
    void Play(Pet p, Pose start, Pose end)
    {
        p.Perform(start);
        cast.Add((p, start, end));
    }
    void Exchange(Pet a, Pet b, double now)
    {
        if (a.Id > b.Id) (a, b) = (b, a);
        var key = (a.Id, b.Id);
        var story = scripts[key];
        a.B.Direction = a.B.X < b.B.X ? 1 : -1;
        b.B.Direction = -a.B.Direction;
        Name = story.Name;
        Play(a, story.First, story.EndA); Play(b, story.Reply, story.EndB);
        cooldown[key] = now + Random.Shared.Next(90, 181);
    }
    void Tea(IEnumerable<Pet> guests, double now, int limit)
    {
        Name = "红魔馆下午茶";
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
        nextTea = now + (limit <= 3 ? 1800 : Random.Shared.Next(201, 301));
    }

    public void Tick(List<Pet> pets, double now, double dt, int limit, Climate climate, bool canPlay, int[]? request)
    {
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
            if (group.Length == 2) Exchange(group[0], group[1], now);
            else Tea(group, now, limit);
        }
        else
        {
            if (climate.Quiet || now < nextStory) { near.Clear(); return; }
            var group = pets.Where(p => p.Id >= 5 && p.Idle && p.F.Age > 5 && p.Remaining > 5 &&
                (limit > 3 || p.B.Y >= p.ScreenArea.Top + .75 * p.ScreenArea.Height)).ToArray();
            if (canPlay && group.Length >= 3 && now >= nextTea && (climate.TeaTime || group.All(p => p.F.Age >= 12)))
                Tea(group, now, limit);
            else foreach (var key in scripts.Keys)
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
                if (canPlay && near[key] >= 4) { Exchange(a, b, now); break; }
            }
        }
        if (Playing) { secondCue = now + 1.55; nextStory = now + 90; near.Clear(); }
    }
}
