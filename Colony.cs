using System.Diagnostics;
using System.Runtime.InteropServices;

sealed class ConsoleKeyWindow : NativeWindow, IDisposable
{
    [DllImport("user32")] static extern bool RegisterHotKey(nint hwnd, int id, uint modifiers, uint key);
    [DllImport("user32")] static extern bool UnregisterHotKey(nint hwnd, int id);
    readonly Action toggle;
    public bool Registered { get; }
    public ConsoleKeyWindow(Action toggle)
    {
        this.toggle = toggle;
        CreateHandle(new CreateParams { Parent = (nint)(-3) });
        Registered = RegisterHotKey(Handle, 1, 0x4003, (uint)Keys.G);
    }
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x312 && m.WParam == 1) toggle();
        else base.WndProc(ref m);
    }
    public void Dispose() { if (Registered) UnregisterHotKey(Handle, 1); DestroyHandle(); }
}

sealed partial class Colony : ApplicationContext
{
    readonly List<Pet> pets = [];
    readonly Guide guide = new();
    readonly NotifyIcon tray;
    readonly DebugConsole console;
    readonly ConsoleKeyWindow shortcut;
    readonly PixelClock clock = new();
    readonly Climate climate = new();
    readonly Stories stories = new();
    readonly Random rng = new();
    readonly System.Windows.Forms.Timer timer = new() { Interval = 15 };
    readonly Stopwatch watch = Stopwatch.StartNew();
    double last, now, arrival, scanTime, previewStart, nextShow;
    List<Edge> cache = [];
    const int MaxVisitors = 6;
    bool lively;
    int target, limit = MaxVisitors, previous = -1, invited = -1;
    int[]? fixedCast, request;
    Pose? preview;
    internal bool KeyAvailable => shortcut.Registered;
    internal DebugConsole Panel => console;
    internal IReadOnlyList<Pet> Pets => pets;

    public Colony()
    {
        console = new(Execute);
        shortcut = new(console.Toggle);
        tray = new NotifyIcon { Text = "桌上幻想乡 · 双击打开调试台", Icon = SystemIcons.Information, Visible = true };
        tray.DoubleClick += (_, _) => console.Toggle();
        if (!shortcut.Registered) tray.ShowBalloonTip(4000, "快捷键已占用", "双击托盘图标可打开调试台。", ToolTipIcon.Info);
        timer.Tick += (_, _) => Tick();
        target = RollCrowd();
        Tick();
        timer.Start();
    }
    int MinCrowd => lively ? 5 : limit switch { <= 2 => limit, 3 => 2, _ => 3 };
    int RollCrowd() => rng.Next(MinCrowd, limit + 1);

    Point Spot(int id, int[]? group)
    {
        var a = Screen.PrimaryScreen!.WorkingArea;
        if (group != null)
        {
            int index = Array.IndexOf(group, id);
            int step = Math.Min(96, (a.Width - 72) / Math.Max(1, group.Length - 1));
            return new Point(a.Left + a.Width / 2 + (2 * index - group.Length + 1) * step / 2, a.Top + (int)(a.Height * .81));
        }
        // A new visitor can arrive a short flight away, close enough to meet this visit.
        var company = pets.Where(p => p.Idle && p.ScreenArea == a).OrderBy(_ => rng.Next()).ToArray();
        foreach (var friend in company)
        {
            bool pair = Stories.Has(id, friend.Id);
            if (rng.Next(100) >= (pair ? 70 : 42)) continue;
            int distance = pair && rng.Next(2) == 0 ? 98 : rng.Next(166, 221);
            int direction = friend.B.X > a.Left + a.Width / 2 ? -1 : 1;
            foreach (int sign in new[] { direction, -direction })
            {
                int x = (int)friend.B.X + sign * distance;
                int y = Math.Clamp((int)friend.B.Y + (distance == 98 ? 0 : rng.Next(-32, 33)), a.Top + 88, a.Bottom);
                if (x >= a.Left + 36 && x <= a.Right - 36 && pets.All(p => Math.Abs(p.B.X - x) >= 84 || Math.Abs(p.B.Y - y) >= 96))
                    return new(x, y);
            }
        }
        var point = Point.Empty;
        double best = -1;
        for (int i = 0; i < 32; i++)
        {
            int x = rng.Next(a.Left + 50, a.Right - 50);
            int y = rng.Next(a.Top + 100, a.Bottom - 24);
            if (Math.Abs(x - (a.Left + a.Width / 2)) < a.Width * .27 && y < a.Top + a.Height * .75)
                y = a.Bottom - rng.Next(26, Math.Max(27, a.Height / 4));
            double nearest = pets.Select(p => double.Hypot(p.B.X - x, p.B.Y - y)).DefaultIfEmpty(500).Min();
            if (nearest > best) { point = new(x, y); best = nearest; }
            if (best > 164) break;
        }
        return point;
    }
    void Add(int id, int[]? group)
    {
        var where = Spot(id, group);
        var p = new Pet(id) { Remaining = rng.Next(25, 91) };
        p.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left && !p.Leaving) Resume(); };
        p.F.Company = () =>
        {
            var screen = p.ScreenArea;
            return pets.Where(q => q != p && q.Free && q.ScreenArea == screen)
                .Select(q => q.F).ToArray();
        };
        p.F.ChooseAction = () =>
        {
            var pose = climate.PickAction(id, rng);
            if (pose is Pose.Rain or Pose.Snow or Pose.Breeze or Pose.Sun) return pose;
            if (now < nextShow) return climate.Reaction ?? Pose.Think;
            nextShow = now + ShowInterval;
            return pose;
        };
        pets.Add(p);
        p.Spawn(cache, where); p.Show();
        arrival = now + (group != null ? .35 : rng.Next(2, 5));
    }
    int ShowInterval => lively ? 6 : limit <= 3 ? 60 : 30;
    void Rotate(double dt)
    {
        foreach (var p in pets.Where(p => p.F.Gone).ToArray())
        {
            previous = p.Id;
            pets.Remove(p);
            p.Dispose();
        }
        var group = request ?? fixedCast;
        if (group != null)
        {
            foreach (var p in pets.Where(p => p.Free && !group.Contains(p.Id))) p.F.Depart();
            if (pets.Count < limit && now >= arrival)
            {
                int id = group.FirstOrDefault(k => pets.All(p => p.Id != k), -1);
                if (id >= 0) Add(id, group);
            }
            return;
        }
        foreach (var p in pets)
            if (p.Free) p.Remaining -= dt;
        int present = pets.Count(p => !p.Leaving);
        if (present > limit)
        {
            foreach (var p in pets.Where(p => p.Free && p.Id != invited).OrderBy(p => p.Remaining).Take(present - limit))
                p.F.Depart();
            return;
        }
        if (pets.Any(p => p.Leaving)) return;
        bool replace = invited >= 0 && pets.Count >= limit;
        var oldest = pets.Where(p => p.Free && (replace || !p.F.Busy)).MinBy(p => p.Remaining);
        if (oldest != null && (replace || present >= MinCrowd && oldest.Remaining <= 0 && now >= arrival))
        {
            oldest.F.Depart();
            target = RollCrowd();
            arrival = now + (replace ? .1 : rng.Next(2, 6));
            return;
        }
        if (stories.Playing || pets.Count >= limit || pets.Count >= target && invited < 0 || now < arrival) return;
        int next = invited;
        if (next < 0 && !climate.Quiet && pets.Count >= 2 && rng.Next(4) == 0)
            next = Stories.MissingPartner(pets.Select(p => p.Id), previous);
        if (next < 0) next = climate.Pick(Roster.Ids.Where(k => k != previous && pets.All(p => p.Id != k)), rng);
        if (next >= 0 && pets.All(p => p.Id != next)) Add(next, null);
        invited = -1;
    }
    void Tick()
    {
        double elapsed = watch.Elapsed.TotalSeconds;
        double dt = Math.Clamp(elapsed - last, 0, .08);
        last = elapsed;
        if (now >= scanTime)
        {
            cache = Desktop.Scan();
            bool active = guide.Visible || pets.Any(p => p.B.Ground != null || p.F.State is Pose.Approach or Pose.Fall or Pose.Toss);
            scanTime = now + (active ? .016 : .35);
        }
        Advance(dt, DateTime.Now);
        if (guide.Visible && !guide.Lines.SequenceEqual(cache)) { guide.Lines = cache; guide.Invalidate(); }
    }
    internal void Advance(double dt, DateTime local)
    {
        now += dt;
        Pose? weather = climate.Reaction;
        climate.Tick(local, dt);
        if (preview == null)
        {
            Rotate(dt);
            if (weather != climate.Reaction && climate.Reaction is Pose cue && request == null && pets.All(p => !p.F.Busy))
                pets.FirstOrDefault(p => p.Idle && p.Remaining > 4)?.Perform(cue, fromIdle: true);
            bool ready = request != null && request.All(k => pets.Any(p => p.Id == k && p.Idle));
            if (ready || request == null)
            {
                bool playing = stories.Playing;
                stories.Tick(pets, now, dt, limit, climate, now >= nextShow && pets.All(p => !p.F.Busy), request);
                if (!playing && stories.Playing)
                {
                    nextShow = now + ShowInterval;
                    arrival = Math.Max(arrival, now + 4.2);
                }
                if (ready) { request = null; target = RollCrowd(); }
            }
        }
        bool render = clock.Advance(dt);
        foreach (var p in pets)
        {
            bool neighbor = !climate.Quiet && pets.Any(q => q != p && q.Idle && Math.Abs(p.B.X - q.B.X) < 100 && Math.Abs(p.B.Y - q.B.Y) < 28);
            p.UpdatePet(cache, now - previewStart, dt, neighbor, render, preview, clock.Fps, stories.Playing || pets.Any(q => q != p && q.F.Busy));
        }
    }
    protected override void ExitThreadCore()
    {
        timer.Dispose(); shortcut.Dispose(); tray.Dispose(); guide.Dispose(); console.Dispose();
        foreach (var p in pets) p.Dispose();
        base.ExitThreadCore();
    }
}
