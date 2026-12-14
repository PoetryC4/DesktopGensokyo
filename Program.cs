using System.Diagnostics;
using System.Drawing.Drawing2D;

static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Contains("--export")) { Sprites.Export(); return 0; }
        Sprites.Load();
        if (args.Contains("--fixture")) { Checks.Fixture(); return 0; }
        if (args.Contains("--test")) return Checks.Run();
        using var mutex = new Mutex(true, "DesktopGensokyo_01", out bool first);
        if (first) Application.Run(new Colony());
        return 0;
    }
}

class Glass : Form
{
    public Glass()
    {
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = DoubleBuffered = true;
        BackColor = TransparencyKey = Color.Fuchsia;
    }
    protected override bool ShowWithoutActivation => true;
    protected override CreateParams CreateParams
    {
        get { var p = base.CreateParams; p.ExStyle |= 0x08000080; return p; }
    }
}

class Guide : Glass
{
    public List<Edge> Lines = [];
    protected override CreateParams CreateParams
    {
        get { var p = base.CreateParams; p.ExStyle |= 0x20; return p; }
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        using var pen = new Pen(Color.SpringGreen, 3);
        foreach (var line in Lines)
            e.Graphics.DrawLine(pen, line.Left - Left, line.Y - Top - 1, line.Right - Left - 1, line.Y - Top - 1);
    }
}

class Pet : Glass
{
    public readonly Flight F;
    public Body B => F.B;
    readonly int kind;
    Point offset, last;
    long stamp;
    bool held, dragged;
    double vx, vy;
    Bitmap? frame;
    Rectangle Area => Screen.FromPoint(new((int)B.X, (int)B.Y - 1)).WorkingArea;
    public Pet(int id)
    {
        kind = id; F = new(id); Size = new(72, 72); Cursor = Cursors.Hand;
    }
    public void Spawn(List<Edge> lines) { F.Spawn(Screen.PrimaryScreen!.WorkingArea); Draw(); }
    public void Rest(List<Edge> lines) => F.RestOn(lines, Area);
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        Capture = held = true; dragged = false;
        last = Cursor.Position; offset = e.Location;
        stamp = Environment.TickCount64; vx = vy = 0;
        F.Hold(false);
    }
    void Track()
    {
        var p = Cursor.Position;
        long now = Environment.TickCount64;
        if (p != last)
        {
            double k = 620.0 / Math.Max(12, now - stamp);
            vx = Math.Clamp((p.X - last.X) * k, -820, 820);
            vy = Math.Clamp((p.Y - last.Y) * k, -600, 800);
            if (Math.Abs(vx) > 50) B.Direction = Math.Sign(vx);
            last = p; stamp = now; dragged = true;
        }
        if (now - stamp > 100) vx = vy = 0;
        F.Hold(Math.Abs(vx) + Math.Abs(vy) > 110);
        B.X = p.X - offset.X + 36; B.Y = p.Y - offset.Y + 72;
    }
    void Drop()
    {
        Track(); held = Capture = false;
        B.Vx = vx; B.Vy = vy; F.Release(!dragged);
    }
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (held && e.Button == MouseButtons.Left) Drop();
    }
    public void UpdatePet(List<Edge> lines, double now, double elapsed, bool friend)
    {
        if (held && (MouseButtons & MouseButtons.Left) == 0) Drop();
        if (held) Track();
        F.Tick(lines, Area, elapsed, friend);
        Draw();
    }
    void Draw()
    {
        var next = Sprites.Frame(kind, F.State, F.Frame, B.Direction < 0);
        if (frame != next) { frame = next; Invalidate(); }
        Bounds = new((int)Math.Round(B.X) - 36, (int)Math.Round(B.Y) - 72, 72, 72);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if (frame != null) e.Graphics.DrawImageUnscaled(frame, 0, 0);
    }
}
class Colony : ApplicationContext
{
    readonly List<Pet> pets = [];
    readonly Guide guide = new();
    readonly NotifyIcon tray;
    readonly System.Windows.Forms.Timer timer = new() { Interval = 15 };
    readonly Stopwatch watch = Stopwatch.StartNew();
    double last, arrival, scanTime; List<Edge> cache = [];
    int target = 2;
    readonly ContextMenuStrip menu = new();
    public Colony()
    {
        menu.Items.Add("召回空中", null, (_, _) => { var lines = Desktop.Scan(); foreach (var p in pets) p.Spawn(lines); });
        menu.Items.Add("去窗口小憩", null, (_, _) => { var lines = Desktop.Scan(); foreach (var p in pets) p.Rest(lines); });
        menu.Items.Add("一起起飞", null, (_, _) => { foreach (var p in pets) p.F.Takeoff(); });
        menu.Items.Add("显示 / 隐藏碰撞线", null, (_, _) => { guide.Bounds = SystemInformation.VirtualScreen; guide.Visible = !guide.Visible; });
        menu.Items.Add("单人 / 双人", null, (_, _) =>
        {
            target = target == 2 ? 1 : 2;
            while (pets.Count > target) { pets[^1].Dispose(); pets.RemoveAt(pets.Count - 1); }
            arrival = 0;
        });
        menu.Items.Add("隐藏 / 恢复", null, (_, _) =>
        {
            timer.Enabled = !timer.Enabled;
            guide.Hide();
            foreach (var p in pets) p.Visible = timer.Enabled;
        });
        menu.Items.Add("退出", null, (_, _) => ExitThread());
        tray = new NotifyIcon { Text = "桌上幻想乡 · 灵梦与魔理沙", Icon = SystemIcons.Information, ContextMenuStrip = menu, Visible = true };
        timer.Tick += (_, _) => Tick();
        Tick();
        timer.Start();
    }
    void Tick()
    {
        double now = watch.Elapsed.TotalSeconds;
        if (now >= scanTime) { cache = Desktop.Scan(); scanTime = now + (guide.Visible || pets.Any(p => p.B.Ground != null || p.F.State is Pose.Approach or Pose.Fall or Pose.Toss) ? .016 : .35); }
        var lines = cache;
        if (pets.Count == 0 || (pets.Count < target && now > arrival))
        {
            var p = new Pet(pets.Count) { ContextMenuStrip = menu };
            pets.Add(p); p.Spawn(lines); p.Show();
            arrival = now + Random.Shared.Next(2, 5);
        }
        foreach (var p in pets)
            p.UpdatePet(lines, now, Math.Min(.08, now - last), pets.Any(q => p != q && Math.Abs(p.B.X - q.B.X) < 84 && Math.Abs(p.B.Y - q.B.Y) < 20));
        if (guide.Visible && !guide.Lines.SequenceEqual(lines)) { guide.Lines = lines; guide.Invalidate(); }
        last = now;
    }
    protected override void ExitThreadCore()
    {
        timer.Dispose(); tray.Dispose(); guide.Dispose();
        foreach (var p in pets) p.Dispose();
        menu.Dispose(); base.ExitThreadCore();
    }
}

