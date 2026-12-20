sealed class DebugConsole : Form
{
    static readonly Color Night = Color.FromArgb(26, 23, 43);
    static readonly Color Plum = Color.FromArgb(49, 38, 64);
    static readonly Color Pink = Color.FromArgb(255, 155, 166);
    static readonly Color Gold = Color.FromArgb(255, 214, 149);
    static readonly Color Paper = Color.FromArgb(247, 234, 216);
    readonly RichTextBox log = new();
    readonly TextBox input = new();
    readonly List<string> history = [];
    readonly Func<string, string> execute;
    int index;
    string draft = "";
    Point? drag;

    public DebugConsole(Func<string, string> execute)
    {
        this.execute = execute;
        Text = "桌上幻想乡 · 博丽神社调试台";
        FormBorderStyle = FormBorderStyle.None;
        TopMost = DoubleBuffered = KeyPreview = true;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;

        BackColor = Night;
        ForeColor = Paper;
        Font = new Font("Microsoft YaHei UI", 10);
        ClientSize = new Size(628, 374);

        log.SetBounds(22, 80, 584, 202);
        log.BackColor = Night;
        log.ForeColor = Paper;
        log.BorderStyle = BorderStyle.None;
        log.ReadOnly = true;
        log.TabStop = log.DetectUrls = false;
        log.ScrollBars = RichTextBoxScrollBars.Vertical;
        input.SetBounds(53, 302, 544, 25);
        input.ForeColor = Gold;
        input.BackColor = Plum;
        input.BorderStyle = BorderStyle.None;
        input.MaxLength = 200;
        input.KeyDown += CommandKey;
        var close = new Button
        {
            Text = "×",
            FlatStyle = FlatStyle.Flat,
            TabStop = false,
            BackColor = Plum,
            ForeColor = Pink,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 15)
        };
        close.SetBounds(578, 12, 36, 36);
        close.FlatAppearance.BorderSize = 0;
        close.Click += (_, _) => Hide();
        Controls.AddRange([log, input, close]);
        void LayoutPanel()
        {
            int Px(int x) => (int)Math.Round(x * DeviceDpi / 96.0);
            ClientSize = new Size(Px(628), Px(374));
            log.SetBounds(Px(22), Px(80), Px(584), Px(202));
            input.SetBounds(Px(53), Px(302), Px(544), Px(25));
            close.SetBounds(Px(578), Px(12), Px(36), Px(36));
        }
        HandleCreated += (_, _) => LayoutPanel();
        Shown += (_, _) => LayoutPanel();
        DpiChanged += (_, _) => BeginInvoke((Action)LayoutPanel);
        Print("博丽神社　memory 往事　incident 异变　ledge 窗沿　help 指令", Gold);
        Print("cast    ·    summon 芙兰    ·    act encore    ·    bookclub    ·    breaktime    ·    status\n", Pink);
        FormClosing += (_, e) =>
        {
            if (e.CloseReason != CloseReason.UserClosing) return;
            e.Cancel = true;
            Hide();
        };
        KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Escape) return;
            e.SuppressKeyPress = true;
            Hide();
        };
        MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && e.Y < 62 * DeviceDpi / 96) drag = e.Location;
        };
        MouseMove += (_, e) =>
        {
            if (drag is Point offset && e.Button == MouseButtons.Left)
                Location = Cursor.Position - new Size(offset);
        };
        MouseUp += (_, _) => drag = null;
    }

    public void Toggle()
    {
        if (Visible) { Hide(); return; }
        _ = Handle;
        var area = Screen.FromPoint(Cursor.Position).WorkingArea;
        Location = new Point(area.Left + Math.Max(0, (area.Width - Width) / 2),
            area.Top + Math.Max(0, (area.Height - Height) / 3));
        Show();
        Activate();
        input.Focus();
        input.SelectAll();
    }

    void Print(string text, Color color)
    {
        if (log.TextLength > 32000)
        {
            log.Select(0, 16000);
            log.SelectedText = "";
        }
        log.Select(log.TextLength, 0);
        log.SelectionColor = color;
        log.AppendText(text + "\n");
        log.ScrollToCaret();
    }

    void CommandKey(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is not (Keys.Up or Keys.Down or Keys.Enter)) return;
        e.SuppressKeyPress = true;
        if (e.KeyCode != Keys.Enter)
        {
            if (index == history.Count) draft = input.Text;
            index = Math.Clamp(index + (e.KeyCode == Keys.Up ? -1 : 1), 0, history.Count);
            input.Text = index == history.Count ? draft : history[index];
            input.SelectionStart = input.TextLength;
            return;
        }
        var cmd = input.Text.Trim();
        if (cmd.Length == 0) return;
        if (history.Count == 0 || history[^1] != cmd) history.Add(cmd);
        if (history.Count > 100) history.RemoveAt(0);
        index = history.Count;
        input.Clear();
        if (cmd.Equals("clear", StringComparison.OrdinalIgnoreCase)) { log.Clear(); return; }
        Print("❯  " + cmd, Pink);
        try
        {
            var answer = execute(cmd);
            if (!IsDisposed && !string.IsNullOrEmpty(answer)) Print(answer, Paper);
        }
        catch (Exception ex) when (!IsDisposed) { Print(ex.Message, Gold); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        float scale = DeviceDpi / 96f;
        g.ScaleTransform(scale, scale);
        using var plum = new SolidBrush(Plum);
        using var pink = new SolidBrush(Pink);
        using var gold = new SolidBrush(Gold);
        using var paper = new SolidBrush(Paper);
        using var rim = new Pen(Pink);
        using var title = new Font("Microsoft YaHei UI", 18, FontStyle.Bold, GraphicsUnit.Pixel);
        using var note = new Font("Microsoft YaHei UI", 12, GraphicsUnit.Pixel);
        g.FillRectangle(plum, 0, 0, 628, 62);
        g.FillRectangle(plum, 18, 292, 592, 40);
        g.DrawRectangle(rim, 0, 0, 627, 373);
        // Pixel torii and votive plaque.
        g.FillRectangle(gold, 18, 14, 40, 3);
        g.FillRectangle(pink, 21, 17, 34, 4);
        g.FillRectangle(pink, 22, 29, 32, 3);
        foreach (int x in new[] { 26, 46 })
        {
            g.FillRectangle(pink, x, 21, 4, 26);
            g.FillRectangle(gold, x - 1, 45, 6, 3);
        }
        g.FillRectangle(gold, 36, 21, 4, 8);
        g.DrawString("博丽神社", title, paper, 72, 18);
        g.DrawString("桌上幻想乡   /   调试台", note, gold, 174, 24);
        g.DrawString("Ctrl + Alt + G", note, pink, 480, 24);
        g.DrawString("›", title, pink, 28, 298);
        g.DrawString("Enter  执行       ↑ ↓  历史指令       Esc  收起", note, paper, 20, 343);
        g.DrawString("幻想乡结界内", note, pink, 531, 343);
    }
}
