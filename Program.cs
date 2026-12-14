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
    public Body B = new();
    public int Kind;
    double next, rest, cheer;
    Point origin, offset, last;
    long stamp;
    bool held;
    Bitmap? frame;
    public Pet(int kind)
    {
        Kind = kind;
        Size = new Size(96, 96);
        Cursor = Cursors.Hand;
        B.Direction = kind == 1 ? -1 : 1;
    }
    public void Spawn(List<Edge> lines)
    {
        var platforms = lines.Where(l => !l.Floor && l.Right - l.Left > 96 && l.Y - Screen.FromPoint(new(l.Left, l.Y)).WorkingArea.Top >= 100).ToArray();
        var edge = platforms.Length > 0 ? platforms[Kind % platforms.Length] : lines.First(l => l.Floor && l.Left == Screen.PrimaryScreen!.WorkingArea.Left);
        B.X = edge.Left + (edge.Right - edge.Left) * (0.28 + Kind * 0.22);
        B.Y = Math.Max(Screen.FromPoint(new((int)B.X, edge.Y - 1)).WorkingArea.Top + 96, edge.Y - 220);
        B.Ground = null;
        B.Vx = B.Vy = 0;
        Draw(2, 0);
    }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        Capture = held = true;
        last = origin = Cursor.Position;
        offset = e.Location;
        stamp = Environment.TickCount64;
        B.Ground = null;
        B.Vx = B.Vy = 0;
    }
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (!held) return;
        held = Capture = false;
        if (Math.Abs(origin.X - last.X) + Math.Abs(origin.Y - last.Y) < 5)
        {
            B.Vy = -420; B.Vx = 0;
        }
        else if (Environment.TickCount64 - stamp > 90) B.Vx = B.Vy = 0;
    }
    public void UpdatePet(List<Edge> lines, double now, double elapsed, bool friend)
    {
        if (held && (MouseButtons & MouseButtons.Left) == 0) held = false;
        if (held)
        {
            var p = Cursor.Position;
            long t = Environment.TickCount64;
            if (last != p)
            {
                double k = 700.0 / Math.Max(10, t - stamp);
                B.Vx = Math.Clamp((p.X - last.X) * k, -800, 800);
                B.Vy = Math.Clamp((p.Y - last.Y) * k, -650, 900);
                last = p; stamp = t;
            }
            B.X = p.X - offset.X + 48;
            B.Y = p.Y - offset.Y + 96;
        }
        else
        {
            if (now > next && B.Ground != null)
            {
                next = now + Random.Shared.Next(4, 10);
                rest = now + Random.Shared.Next(1, 4);
                if (Random.Shared.Next(2) == 0) B.Direction *= -1;
                if (Kind == 0) cheer = now + 1;
                if (Kind == 2) { B.Vy = -320; B.Ground = null; }
            }
            if (friend && now > cheer + 5) cheer = now + 1;
            while (elapsed > 0)
            {
                double dt = Math.Min(elapsed, 1.0 / 120);
                B.Step(lines, dt, now < rest ? 0 : Kind == 1 ? 84 : 52);
                elapsed -= dt;
            }
            var area = Screen.FromPoint(new((int)B.X, (int)B.Y - 1)).WorkingArea;
            B.X = Math.Clamp(B.X, area.Left + 24, area.Right - 24);
            if (B.Y < area.Top + 72) { B.Y = area.Top + 72; B.Vy = 0; }
            if (B.Y > area.Bottom) { B.Y = area.Bottom; B.Vy = 0; }
        }
        Draw(held ? 3 : B.Ground == null ? 2 : now < cheer ? 4 : now < rest ? 0 : 1, (int)(now * 9) % 4);
    }
    void Draw(int pose, int phase)
    {
        var nextFrame = Sprites.Frame(Kind, pose, phase, B.Direction < 0);
        if (frame != nextFrame) { frame = nextFrame; Invalidate(); }
        Bounds = new Rectangle((int)Math.Round(B.X) - 48, (int)Math.Round(B.Y) - 96, 96, 96);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
        if (frame != null) e.Graphics.DrawImage(frame, ClientRectangle);
    }
}

class Colony : ApplicationContext
{
    readonly List<Pet> pets = [];
    readonly Guide guide = new();
    readonly NotifyIcon tray;
    readonly System.Windows.Forms.Timer timer = new() { Interval = 15 };
    readonly Stopwatch watch = Stopwatch.StartNew();
    double last, arrival = 7;
    int target = 3;
    readonly ContextMenuStrip menu = new();
    public Colony()
    {
        menu.Items.Add("召回到窗口上方", null, (_, _) => { var lines = Desktop.Scan(); foreach (var p in pets) p.Spawn(lines); });
        menu.Items.Add("显示 / 隐藏碰撞线", null, (_, _) => { guide.Bounds = SystemInformation.VirtualScreen; guide.Visible = !guide.Visible; });
        menu.Items.Add("单人 / 三人", null, (_, _) =>
        {
            target = target == 3 ? 1 : 3;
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
        tray = new NotifyIcon { Text = "桌上幻想乡 · 物理实验场", Icon = SystemIcons.Information, ContextMenuStrip = menu, Visible = true };
        timer.Tick += (_, _) => Tick();
        Tick();
        timer.Start();
    }
    void Tick()
    {
        double now = watch.Elapsed.TotalSeconds;
        var lines = Desktop.Scan();
        if (pets.Count == 0 || (pets.Count < target && now > arrival))
        {
            var p = new Pet(pets.Count) { ContextMenuStrip = menu };
            pets.Add(p); p.Spawn(lines); p.Show();
            arrival = now + Random.Shared.Next(5, 13);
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
