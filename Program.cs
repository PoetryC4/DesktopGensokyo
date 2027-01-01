using System.Diagnostics;


static class Program
{
    internal static readonly string Edition="桌上幻想乡 "+typeof(Program).Assembly.GetName().Version!.ToString(3);

    [STAThread]
    static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Contains("--village")) { TaleCels.Export(villageOnly:true); return 0; }
        if (args.Contains("--objects")) { ObjectCels.Export(); TaleCels.Export(); return 0; }
        if (args.Contains("--tales")) { Tales.Export(); return 0; }
        if (args.Contains("--gallery")) { LostGallery.Export(); return 0; }
        if (args.Contains("--preview")) { Sprites.Preview(); LostGallery.Export(); Tales.Export(); return 0; }
        if (args.Contains("--export")) { Sprites.Export(); ObjectCels.Export(); TaleCels.Export(); return 0; }
        if (args.Contains("--seats")) { Sprites.Export(seatsOnly: true); return 0; }
        if (args.Contains("--export-reactions")) { Sprites.Export(reactionsOnly: true); return 0; }
        if (args.Contains("--links")) { LinkTape.Export(); return 0; }
        if (args.Contains("--places")) { Landmark.Export(); return 0; }
        if (args.Contains("--fixture")) { Checks.Fixture(); return 0; }
        if (args.Contains("--test-assets"))
        {
            var audit = AssetAudit.Scan(AppContext.BaseDirectory);
            Console.WriteLine(audit);
            return audit.Errors == 0 ? 0 : 1;
        }
        if (args.Contains("--test-play")) return Colony.TestPlay(args.Contains("--samples"));
        if (args.Contains("--test-village")) return Colony.TestVillage();
        if (args.Contains("--test-journeys")) return Colony.TestJourneys();
        if (args.Contains("--test-traces")) return Colony.TestTraces();
        if (args.Contains("--test")) { Sprites.Load(); return Checks.Run(); }

        // Tests and exporters above do not join or wake a desktop session.
        // Keep the old mutex name so an installed earlier version also wins.
        using var wake = new EventWaitHandle(false, EventResetMode.AutoReset, "DesktopGensokyo_ShowVisitors_01");
        using var mutex = new Mutex(false, "DesktopGensokyo_01", out bool first);
        if (!first)
        {
            wake.Set();
            return 0;
        }
        if (!Directory.Exists(Path.Combine(AppContext.BaseDirectory,"Sprites")))
        {
            MessageBox.Show("找不到贴图文件夹。请完整解压发布包，保留程序旁的 Sprites 文件夹。",
                Edition, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return 1;
        }
        Sprites.AllowRecovery = true;
        using var colony = new Colony(Gazette.LocalPath);
        // This must stay live even when 'hide' has paused the simulation timer.
        using var launches = new System.Windows.Forms.Timer { Interval = 250 };
        launches.Tick += (_, _) => { if (wake.WaitOne(0)) colony.ShowVisitorsOnLaunch(); };
        launches.Start();
        Application.Run(colony);
        return 0;
    }
}

// A WinForms TopMost form explicitly focuses itself when shown, even with
// ShowWithoutActivation. Keep these layers topmost via their native style
// so a new visitor, its owned effects or a spell can never interrupt typing.
abstract class PassiveWindow : Form
{
    protected PassiveWindow()
    {
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
    }
    protected override bool ShowWithoutActivation => true;
    protected override CreateParams CreateParams
    {
        get
        {
            const int WS_EX_TOPMOST = 0x8, WS_EX_TOOLWINDOW = 0x80, WS_EX_NOACTIVATE = 0x08000000;
            var p = base.CreateParams;
            p.ExStyle |= WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
            return p;
        }
    }
}

class Glass : PassiveWindow
{
    // A PNG exported at 150% desktop scaling can carry 144 DPI. Explicit pixel
    // rectangles keep both layers on the same grid on any monitor.
    internal static void PaintPixels(Graphics g, Bitmap source, Point offset)
    {
        g.DrawImage(source, new Rectangle(offset, source.Size), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel);
    }
    // Render the exact cached daily cel, including the owner's clipped FX,
    // without advancing its clock, resampling a pose or taking a screenshot.
    internal void PaintLayer(Graphics canvas, Rectangle area)
    {
        if (IsDisposed || !Bounds.IntersectsWith(area)) return;
        var state = canvas.Save();
        try
        {
            canvas.TranslateTransform(Left-area.Left, Top-area.Top);
            canvas.SetClip(ClientRectangle);
            using var args = new PaintEventArgs(canvas, ClientRectangle);
            OnPaint(args);
        }
        finally { canvas.Restore(state); }
    }
    public Glass()
    {
        DoubleBuffered = true;
        BackColor = TransparencyKey = Color.Fuchsia;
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
    public int Id => kind;
    public bool Held => held;
    public bool Leaving => F.State == Pose.Depart;
    internal double Remaining;
    // A Pet lasts one visit. Spawn() may also be used to reposition the same
    // visitor for a recall or a scene, so that must not replenish the spell.
    internal bool HasCastThisVisit;
    internal bool CanStartSpell => !HasCastThisVisit && SpellBook.CanCast(Id);
    public bool Free => !held && !Leaving;
    public bool Idle => Free && !F.OnStage && !F.Seated && F.State is Pose.Idle or Pose.Think;
    public void Perform(Pose pose, bool fromIdle = false) => F.Perform(pose, Area, fromIdle);
    Point offset, last, origin;
    long stamp;
    bool held, dragged, displayedOnStage;
    double vx, vy;
    Bitmap? frame;
    internal bool Holds(Bitmap bitmap) => frame == bitmap;
    internal LightWindow? Light { get; private set; }
    Rectangle Area => Screen.FromPoint(new((int)B.X, (int)B.Y - 1)).WorkingArea;
    public Rectangle ScreenArea => Area;
    public Pet(int id)
    {
        kind = id; F = new(id); Size = new(72, 88); Cursor = Cursors.Hand;
    }
    public void Spawn(List<Edge> lines, Point? where = null)
    {
        var area = Screen.PrimaryScreen!.WorkingArea;
        F.Spawn(area);
        if (where is Point pt)
        {
            B.X = pt.X; B.Y = pt.Y;
            B.Direction = B.X < area.Left + area.Width / 2 ? 1 : -1;
            if (Math.Min(pt.X - area.Left, area.Right - pt.X) - 36 < Math.Abs(Stages.HorizontalReach(kind, Pose.Arrive)))
                B.Direction *= -1;
            F.Arrive();
        }
        Draw();
    }
    public void Rest(List<Edge> lines, bool walk = false) => F.RestOn(lines, Area, walk);
    public void Cruise() => F.Cruise(Area);
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left || Leaving) return;
        Capture = held = true; dragged = false;
        // A rider can be picked up before reaching her reserved destination.
        B.X = Left + 36; B.Y = Bottom;
        Light?.Hide();
        origin = last = Cursor.Position; offset = e.Location;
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
            last = p; stamp = now; dragged |= Math.Abs(p.X - origin.X) > 3 || Math.Abs(p.Y - origin.Y) > 3;
        }
        if (now - stamp > 100) vx = vy = 0;
        F.Hold(Math.Abs(vx) + Math.Abs(vy) > 110);
        B.X = p.X - offset.X + 36; B.Y = p.Y - offset.Y + 88;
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
    public void UpdatePet(List<Edge> lines, double now, double elapsed, bool friend, bool render, Pose? preview, int fps = 10, bool busy = false)
    {
        if (held && (MouseButtons & MouseButtons.Left) == 0) Drop();
        if (held) Track();
        // Integrate straight travel exactly once per display beat. Keep contact physics live.
        if (preview == null || held || Leaving)
        {
            bool travel = F.State is Pose.Approach or Pose.Cruise or Pose.Dash;
            if (!travel || render) F.Tick(lines, Area, travel ? 1.0 / fps : elapsed, friend, busy);
        }
        // As soon as the stage closes, clear its last hidden cel or prop pose.
        if (!render && !(displayedOnStage && !F.OnStage)) return;
        Draw(held || Leaving ? null : preview, now);
    }
    void Draw(Pose? preview = null, double previewTime = 0)
    {
        displayedOnStage = F.OnStage;
        var pose = preview ?? F.DisplayPose;
        double age = preview.HasValue ? previewTime % Animations.Duration(pose) : F.DisplayAge;
        int x = 2 * (int)Math.Round(B.X / 2);
        int y = B.Ground?.Y ?? 2 * (int)Math.Round(B.Y / 2);
        bool flip = B.Direction < 0;
        var area = Area;
        if (pose is Pose.Arrive or Pose.Depart)
        {
            // Move away from the closest edge when the intended path doesn't fit.
            int travel = Stages.HorizontalReach(kind, pose);
            int left = x - 36 - area.Left, right = area.Right - (x + 36);
            bool goesLeft = (travel < 0) != flip;
            if (Math.Abs(travel) > (goesLeft ? left : right) && goesLeft == (left < right)) flip = !flip;
        }
        var drawing = Stages.Sample(kind, pose, preview.HasValue ? Animations.Frame(pose, age, kind) : F.DisplayFrame,
            age, flip, shared: !preview.HasValue && F.SharedCue);
        if (!preview.HasValue && F.HiddenCue)
            drawing = new(Stages.Empty, null, default);
        if (frame != drawing.Body) { frame = drawing.Body; Invalidate(); }
        if (drawing.Shift != Point.Empty)
        {
            x = Math.Clamp(x + drawing.Shift.X, area.Left + 36, area.Right - 36);
            y = Math.Clamp(y + drawing.Shift.Y, area.Top + 88, area.Bottom);
        }
        if (Animations.Solo(pose) && drawing.Overlay != null)
        {
            var feet = drawing.FitSolo(new Point(x,y),area,Animations.Beat(pose,age),Animations.Info(pose).Beats.Length);
            x=feet.X; y=feet.Y;
        }
        Bounds = new(x - 36, y - 88, 72, 88);
        if (drawing.Overlay != null && Visible)
            (Light ??= new LightWindow()).Display(this, drawing, new(x, y), area);
        else if (Light?.Visible == true) Light.Hide();
    }
    protected override void OnVisibleChanged(EventArgs e)
    {
        if (!Visible) Light?.Hide();
        base.OnVisibleChanged(e);
        if (Visible && F.State == Pose.Arrive) Draw();
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) Light?.Dispose();
        base.Dispose(disposing);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if (frame != null) PaintPixels(e.Graphics, frame, Point.Empty);
    }
}
