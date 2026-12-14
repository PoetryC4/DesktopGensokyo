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

sealed class Colony : ApplicationContext
{
    readonly List<Pet> pets = [];
    readonly Guide guide = new();
    readonly NotifyIcon tray;
    readonly DebugConsole console;
    readonly ConsoleKeyWindow shortcut;
    readonly PixelClock clock = new();
    readonly System.Windows.Forms.Timer timer = new() { Interval = 15 };
    readonly Stopwatch watch = Stopwatch.StartNew();
    double last, arrival, scanTime, previewStart;
    List<Edge> cache = [];
    int target = 2;
    Pose? preview;
    internal bool KeyAvailable => shortcut.Registered;
    internal DebugConsole Panel => console;

    public Colony()
    {
        console = new(Execute);
        shortcut = new(console.Toggle);
        tray = new NotifyIcon { Text = "桌上幻想乡 · 双击打开调试台", Icon = SystemIcons.Information, Visible = true };
        tray.DoubleClick += (_, _) => console.Toggle();
        if (!shortcut.Registered) tray.ShowBalloonTip(4000, "快捷键已占用", "双击托盘图标可打开调试台。", ToolTipIcon.Info);
        timer.Tick += (_, _) => Tick();
        Tick();
        timer.Start();
    }
    internal string Execute(string input)
    {
        var tokens = input.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string arg = tokens.ElementAtOrDefault(1) ?? "";
        switch (tokens.FirstOrDefault())
        {
            case "help": case "帮助": return "status  状态    move  短飞    walk  散步\nrest  小憩    fly  起飞    recall  召回\nsolo / duo  单人或双人    lines  碰撞线    hide / show  隐藏或恢复\nact special / trick / dash / treasure  表演一次\nspeed 4–16  显示帧率    pose  动作列表    pose auto  恢复自主行为\nexit  退出桌宠    Esc  收起调试台";
            case "status": case "状态": return $"{clock.Fps} fps · {(timer.Enabled ? "运行" : "隐藏")} · {(shortcut.Registered ? "Ctrl+Alt+G" : "双击托盘图标")}\n" + string.Join("\n", pets.Select((p, i) => $"{(i == 0 ? "灵梦" : "魔理沙")}  {preview ?? p.F.State}  ({p.B.X:0}, {p.B.Y:0})"));
            case "move": preview = null; foreach (var p in pets) p.Cruise(); return "短距离侧飞";
            case "walk": preview = null; cache = Desktop.Scan(); scanTime = 0; foreach (var p in pets) p.Rest(cache, true); return "寻找落脚点并散步";
            case "rest":
            case "小憩":
                preview = null; cache = Desktop.Scan(); scanTime = 0;
                foreach (var p in pets) p.Rest(cache);
                return "已寻找休息地点";
            case "fly": case "起飞": preview = null; foreach (var p in pets) p.F.Takeoff(); return "一起起飞";
            case "recall": case "召回": preview = null; foreach (var p in pets) p.Spawn(cache); return "已召回主屏";
            case "solo":
            case "duo":
                target = tokens[0] == "solo" ? 1 : 2;
                while (pets.Count > target) { pets[^1].Dispose(); pets.RemoveAt(pets.Count - 1); }
                arrival = 0;
                return target == 1 ? "灵梦独行" : "双人同行";
            case "lines": guide.Bounds = SystemInformation.VirtualScreen; guide.Visible = !guide.Visible; scanTime = 0; return guide.Visible ? "碰撞线开启" : "碰撞线关闭";
            case "hide":
            case "show":
                bool visible = tokens[0] == "show";
                guide.Hide(); timer.Enabled = visible; last = watch.Elapsed.TotalSeconds;
                foreach (var p in pets) p.Visible = visible;
                return visible ? "已恢复" : "已隐藏，输入 show 恢复";
            case "speed":
                if (!int.TryParse(arg, out int fps) || fps < 4 || fps > 16) return "用法 speed 4–16，默认 10";
                clock.Fps = fps; return $"显示节拍 {fps} fps";
            case "act":
                if (!Enum.TryParse<Pose>(arg, true, out var action) || action is not (Pose.Special or Pose.Trick or Pose.Dash or Pose.Treasure)) return "act special / trick / dash / treasure";
                preview = null;
                foreach (var p in pets) p.Perform(action);
                return "表演 " + action;
            case "pose":
                if (arg == "auto") { preview = null; return "恢复自主行为"; }
                if (!Enum.TryParse<Pose>(arg, true, out var pose) || !Enum.IsDefined(pose)) return "pose " + string.Join(" / ", Enum.GetNames<Pose>()) + " / auto";
                previewStart = watch.Elapsed.TotalSeconds; preview = pose; return $"循环预览 {pose}，输入 pose auto 恢复";
            case "exit": case "退出": console.BeginInvoke((Action)ExitThread); return "再会";
            default: return "未知指令，输入 help 查看命令";
        }
    }
    void Tick()
    {
        double now = watch.Elapsed.TotalSeconds;
        double elapsed = Math.Min(.08, now - last);
        if (now >= scanTime)
        {
            cache = Desktop.Scan();
            bool active = guide.Visible || pets.Any(p => p.B.Ground != null || p.F.State is Pose.Approach or Pose.Fall or Pose.Toss);
            scanTime = now + (active ? .016 : .35);
        }
        if (pets.Count == 0 || (pets.Count < target && now > arrival))
        {
            var p = new Pet(pets.Count);
            pets.Add(p); p.Spawn(cache); p.Show();
            arrival = now + Random.Shared.Next(2, 5);
        }
        bool render = clock.Advance(elapsed);
        foreach (var p in pets)
            p.UpdatePet(cache, now - previewStart, elapsed, pets.Any(q => p != q && Math.Abs(p.B.X - q.B.X) < 84 && Math.Abs(p.B.Y - q.B.Y) < 20), render, preview, clock.Fps, pets.Any(q => q != p && q.F.Busy));
        if (guide.Visible && !guide.Lines.SequenceEqual(cache)) { guide.Lines = cache; guide.Invalidate(); }
        last = now;
    }
    protected override void ExitThreadCore()
    {
        timer.Dispose(); shortcut.Dispose(); tray.Dispose(); guide.Dispose(); console.Dispose();
        foreach (var p in pets) p.Dispose();
        base.ExitThreadCore();
    }
}
