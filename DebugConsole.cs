sealed class DebugConsole : Form
{
    static readonly Color Night = Color.FromArgb(26, 23, 43);
    static readonly Color Plum = Color.FromArgb(49, 38, 64);
    static readonly Color Pink = Color.FromArgb(255, 155, 166);
    static readonly Color Gold = Color.FromArgb(255, 214, 149);
    static readonly Color Paper = Color.FromArgb(247, 234, 216);
    readonly RichTextBox log = new();
    readonly CommandBox input = new();
    readonly List<string> history = [];
    readonly Func<string, string> execute;
    int index;
    string draft = "";
    Point? drag;

    // Let the IME own its composition, including Tab, Enter and Escape.
    sealed class CommandBox : TextBox
    {
        internal bool Composing { get; private set; }
        internal Action? Committed;
        protected override void WndProc(ref Message m)
        {
            const int StartComposition = 0x10D, EndComposition = 0x10E;
            if (m.Msg == StartComposition) Composing = true;
            base.WndProc(ref m);
            if (m.Msg == EndComposition)
            {
                Composing = false;
                Committed?.Invoke();
            }
        }
    }

    CommandHints.Batch? batch;
    int chosen = -1, hovered = -1;
    bool editing;
    const int Rows = 3, RowHeight = 26;
    int Page => Math.Max(0,chosen)/Rows*Rows;
    int VisibleRows => batch == null ? 0 : Math.Min(Rows,batch.Items.Length-Page);
    int HintTop => 284 - VisibleRows*RowHeight;
    int Px(int n) => (int)Math.Round(n*DeviceDpi/96d);

    public DebugConsole(Func<string, string> execute)
    {
        this.execute = execute;
        Text = Program.Edition+" · 博丽神社调试台";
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
        input.AccessibleName = "指令输入框，Tab 补全，Shift 加 Tab 上一项";
        input.TextChanged += (_,_) => RefreshHints();
        input.Committed = () => RefreshHints();
        input.KeyUp += (_,e) =>
        {
            if (e.KeyCode is Keys.Left or Keys.Right or Keys.Home or Keys.End) RefreshHints();
        };
        input.MouseUp += (_,_) => RefreshHints();
        VisibleChanged += (_,_) => { if (!Visible) Dismiss(); };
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
            ClientSize = new Size(Px(628), Px(374));
            log.SetBounds(Px(22), Px(80), Px(584), Px(HintTop-82));
            input.SetBounds(Px(53), Px(302), Px(544), Px(25));
            close.SetBounds(Px(578), Px(12), Px(36), Px(36));
            Invalidate();
        }
        HandleCreated += (_, _) => LayoutPanel();
        Shown += (_, _) => LayoutPanel();
        DpiChanged += (_, _) => BeginInvoke((Action)LayoutPanel);
        Print("博丽神社　memory 往事　incident 异变　ledge 窗沿　help 指令", Gold);
        Print("panel 来客簿　play start 开启玩闹　play stop 关闭　试放示例 play cast 芙兰 495\n", Pink);
        FormClosing += (_, e) =>
        {
            if (e.CloseReason != CloseReason.UserClosing) return;
            e.Cancel = true;
            Hide();
        };
        KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Escape || input.Composing) return;
            e.SuppressKeyPress = true;
            EscapeHints();
        };
        MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && e.Y < 62 * DeviceDpi / 96) drag = e.Location;
            else if (e.Button == MouseButtons.Left && HintAt(e.Location) is int row)
                Complete(row, clicked:true);
        };
        MouseMove += (_, e) =>
        {
            if (drag is Point offset && e.Button == MouseButtons.Left)
                Location = Cursor.Position - new Size(offset);
            else Hover(HintAt(e.Location) ?? -1);
        };
        MouseLeave += (_,_) => Hover(-1);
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

    internal void ShowReport(string report) => Print(report, Paper);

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

// Complete locally rather than using a global shortcut or a second, focusable window.
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (input.Focused && !input.Composing && (keyData == Keys.Tab || keyData == (Keys.Shift|Keys.Tab)))
        {
            Cycle(keyData.HasFlag(Keys.Shift) ? -1 : 1);
            return true;
        }
        return base.ProcessCmdKey(ref msg,keyData);
    }

    void SetLine(string text,int caret)
    {
        editing=true;
        try
        {
            input.Text=text;
            input.Select(caret,0);
            input.ScrollToCaret();
        }
        finally { editing=false; }
    }

    void RefreshHints(bool explicitTab=false)
    {
        if (editing || input.Composing) return;
        var text=input.Text;
        int cursor=input.SelectionStart + input.SelectionLength;
        var next=string.IsNullOrWhiteSpace(text) && !explicitTab ? null : CommandHints.Find(text,cursor);
        batch=next is { Items.Length: >0 } ? next : null;
        chosen=-1;
        LayoutHints();
    }

    void Dismiss(bool restore=false)
    {
        if (batch==null) return;
        if (restore && chosen>=0) SetLine(batch.Text,batch.Caret);
        batch=null;
        chosen=-1;
        LayoutHints();
    }

    void EscapeHints()
    {
        if (batch != null) Dismiss(restore:true);
        else Hide();
    }

    void Cycle(int direction)
    {
        if (batch==null || chosen<0 && batch.Caret!=input.SelectionStart+input.SelectionLength)
            RefreshHints(explicitTab:true);
        if (batch==null) return;
        int count=batch.Items.Length;
        int next=chosen<0 ? (direction<0 ? count-1 : 0) : (chosen+direction+count)%count;
        Complete(next,clicked:false);
    }

    void Complete(int row,bool clicked)
    {
        if (batch==null || input.Composing) return;
        var (text,caret)=batch.Apply(row);
        if (text.Length>input.MaxLength) return;
        input.Focus();
        SetLine(text,caret);
        if (clicked || batch.Items.Length==1)
        {
            Dismiss();
            if (caret>0 && text[caret-1]==' ') RefreshHints();
            return;
        }
        chosen=row;
        LayoutHints();
    }

    void LayoutHints()
    {
        hovered=-1;
        Cursor=Cursors.Default;
        // Shrink the log rather than covering its most recent replies.
        int h=Px(HintTop-82);
        if (log.Height!=h)
        {
            log.Height=h;
            if (log.SelectionStart+log.SelectionLength==log.TextLength) log.ScrollToCaret();
        }
        Invalidate();
    }

    int? HintAt(Point p)
    {
        if (batch==null || p.X<Px(19) || p.X>=Px(609) || p.Y<Px(HintTop) || p.Y>=Px(284)) return null;
        for(int i=0;i<VisibleRows;i++)
            if (p.Y<Px(HintTop+(i+1)*RowHeight)) return Page+i;
        return null;
    }

    void Hover(int row)
    {
        if (hovered==row) return;
        hovered=row;
        Cursor=hovered>=0 ? Cursors.Hand : Cursors.Default;
        Invalidate();
    }

    void DrawHints(Graphics g,Font note)
    {
        if (batch==null) return;
        using var active=new SolidBrush(Color.FromArgb(86,53,88));
        using var normal=new SolidBrush(Color.FromArgb(39,32,57));
        using var gold=new SolidBrush(Gold);
        using var pink=new SolidBrush(Pink);
        using var paper=new SolidBrush(Paper);
        using var word=new Font("Microsoft YaHei UI",13,FontStyle.Bold,GraphicsUnit.Pixel);
        using var format=new StringFormat { LineAlignment=StringAlignment.Center, FormatFlags=StringFormatFlags.NoWrap,
            Trimming=StringTrimming.EllipsisCharacter };
        for(int i=0;i<VisibleRows;i++)
        {
            int n=Page+i, y=HintTop+i*RowHeight;
            var item=batch.Items[n];
            bool lit=n==chosen || n==hovered;
            g.FillRectangle(lit?active:normal,19,y,590,RowHeight-1);
            if (lit) g.FillRectangle(gold,19,y,3,RowHeight-1);
            g.DrawString(n==chosen?"▶":(n+1).ToString(),note,lit?gold:pink,new RectangleF(27,y,28,RowHeight),format);
            g.DrawString(item.Word,word,gold,new RectangleF(55,y,181,RowHeight),format);
            g.DrawString(item.Note,note,paper,new RectangleF(244,y,353,RowHeight),format);
        }
    }

    void CommandKey(object? sender, KeyEventArgs e)
    {
        if (input.Composing || e.KeyCode is not (Keys.Up or Keys.Down or Keys.Enter)) return;
        e.SuppressKeyPress = true;
        Dismiss();
        if (e.KeyCode != Keys.Enter)
        {
            if (index == history.Count) draft = input.Text;
            index = Math.Clamp(index + (e.KeyCode == Keys.Up ? -1 : 1), 0, history.Count);
            var line = index == history.Count ? draft : history[index];
            SetLine(line,line.Length);
            return;
        }
        var cmd = CommandHints.Normalize(input.Text);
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

// --test-play: isolate the input history and never send a live command.
    internal void CheckCompletions(Action<bool,string> check,bool samples=false)
    {
        static CommandHints.Item[] Choices(string line) => CommandHints.Find(line,line.Length).Items;
        check(Roster.Pinyin.Length==Roster.Count && Roster.Ids.All(id=>Roster.Find(Roster.Pinyin[id])==id &&
            Roster.Find(Roster.Keys[id].ToLowerInvariant())==id && Roster.Find(Roster.Names[id])==id) &&
            Roster.Find("lingmeng")==0 && Roster.Find("molisha")==1 && Roster.Find("ling")==-1,
            "visitor panel, direct commands and completion agree on names and unique pinyin");
        check(Choices("play wave 红书").Any(x=>x.Word=="魔法书激光阵") &&
            Choices("play wave 太行").Any(x=>x.Word=="太田飞行阵") &&
            Choices("play stage 绀六").Any(x=>x.Word=="静谧之海"), "alternate wave and chapter names complete");
        const string emoji="play cast 觉 🍄";
        check(CommandHints.Find(emoji,emoji.Length-1).Items.Length==0 &&
            SpellBook.Matches(50,"\udfff").Length==0, "split surrogate never interrupts typing");
        check(Choices("doct").Single().Word=="doctor" && Choices("自检 素").Single().Word=="素材" &&
            Choices("doctor ").Single().Word=="assets", "installation check completes in both languages");
        check(Chase.Groups.All(c=>Choices("").Any(i=>i.Word==c.Command)), "group names from live catalog");
        check(Choices("summon ").Length==Roster.Count && Choices("召唤 lingmeng").First().Word=="Reimu"
            && Choices("play list 紫").First().Word=="八云紫" && Choices("summon 花妈").First().Word=="风见幽香",
            "console English keys, pinyin, Chinese and aliases");
        check(Choices("trace demo book ").All(i=>LostCatalog.All.Single(x=>x.Key=="book").Replies.Any(r=>r.Id==i.Person))
            && Choices("trace demo book 帕秋莉 ").Single().Person==1 &&
            Choices("chat 灵梦 ").All(i=>Teatime.Find(0,i.Person)!=null) &&
            Choices("link 灵梦 ").Length==Roster.Count-1, "valid partners only");
        check(Choices("play start ").Length==0 && Choices("fair demo shr").Single().Word=="shrine"
            && Choices("act special ").Single().Word=="idle" && Choices("unknown ").Length==0,
            "contextual subcommands and no caster selection for automatic play");
        check(Choices("play cas").Single().Word=="cast" && Choices("玩闹 收").Single().Word=="收招"
            && Choices("play cancel ").Length==0 && Choices("play cast ").Select(i=>i.Person)
                .SequenceEqual(Roster.Ids.Where(SpellBook.CanCast)) && Choices("play cast 大妖精 ").Length==0,
            "manual casting suggests only eligible guests and supports cancellation");
        check(Choices("play cast 芙兰 495").Single().Word=="QED「495年的波纹」"
            && Choices("play cast molisha 火花").Length==2
            && Choices("play cast 神奈子 神德").Single().Word=="「风神之神德」"
            && Choices("play cast 觉 神德").Single().Word=="想起「风神之神德」"
            && Choices("玩闹 试放 觉 杀意").Single() is { Word:"想起「杀意的百合」" } lily && lily.Note.Contains("纯狐")
            && Choices("play cast 觉 ").Length==SpellBook.All.Length,
            "manual casting matches short names, pinyin, ambiguous keywords and recalled spells");
        const string multi = "play cast  雷鼓　Alternate Sti";
        check(CommandHints.Find(multi,multi.Length).Apply(0).Line=="play cast  雷鼓　六鼓「Alternate Sticking」"
            && CommandHints.Find(multi,multi.IndexOf(" Sti",StringComparison.Ordinal)).Apply(0).Line
                =="play cast  雷鼓　六鼓「Alternate Sticking」",
            "multiword spell completion replaces the whole title and preserves spaces before it");
        check(CommandHints.Find("link rei  咲夜",8).Apply(0).Line=="link Reimu  咲夜" &&
            CommandHints.Normalize(" 召唤　 灵梦  ")=="召唤 灵梦", "caret replacement preserves suffix and accepts IME spaces");

        var sent=new List<string>();
        using var test=new DebugConsole(command=>{sent.Add(command);return "OK";});
        test.Toggle();
        void Type(string line)
        {
            test.SetLine(line,line.Length);
            test.RefreshHints();
        }
        Type("su");
        test.Cycle(1);
        check(test.input.Text=="summon", "Tab fills first command");
        test.Cycle(1);test.Cycle(-1);
        test.EscapeHints();
        check(test.Visible && test.input.Text=="su" && test.batch==null, "Tab and Shift+Tab cycle, Escape restores draft");
        Type("summo");test.Cycle(1);
        check(test.input.Text=="summon " && test.batch?.Items.Length==Roster.Count, "unique command opens next argument");
        Type("play cast 芙兰");test.Cycle(1);
        check(test.input.Text=="play cast 芙兰朵露 " && test.batch?.Items.Length==SpellBook.For(10).Length
            && sent.Count==0, "Tab opens the guest's deck without casting");
        Type("chat 灵梦 ");test.Cycle(1);
        if(samples)
        {
            using var image=new Bitmap(test.Width,test.Height);
            test.DrawToBitmap(image,test.ClientRectangle);
            image.Save("console-hints.png",System.Drawing.Imaging.ImageFormat.Png);
        }
        check(sent.Count==0 && test.log.Bottom<test.Px(test.HintTop), "suggestions stay outside log and never execute");
        test.CommandKey(null,new KeyEventArgs(Keys.Enter));
        Type("play");
        test.CommandKey(null,new KeyEventArgs(Keys.Up));
        check(sent.Single()==test.input.Text && test.batch==null, "Enter executes exact command once, Up recalls it");
        test.CommandKey(null,new KeyEventArgs(Keys.Down));
        check(test.input.Text=="play", "Down returns to draft");
        test.EscapeHints();
        check(!test.Visible, "Escape closes after suggestions are dismissed");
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
        DrawHints(g,note);
        g.DrawString("Tab  补全    Shift+Tab  上一项    Enter  执行    ↑ ↓  历史    Esc  " +
            (batch==null ? "收起" : "取消候选"),note,paper,20,343);
        string info = batch == null ? "幻想乡结界内" : chosen < 0 ? $"候选 {batch.Items.Length}" : $"{chosen+1} / {batch.Items.Length}";
        g.DrawString(info,note,pink,606-g.MeasureString(info,note).Width,343);
    }
}
