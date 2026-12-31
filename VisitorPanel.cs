using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;

// A second front end to the same commands as the console. The porch only
// reflects the live cast. Opening the page never enables the mode.
internal sealed class VisitorPanel : Form
{
    const int W = 700, H = 580;
    static readonly Color Plum = Color.FromArgb(46, 34, 63), Violet = Color.FromArgb(76, 57, 94),
        Gold = Color.FromArgb(247, 203, 123), Paper = Color.FromArgb(251, 241, 222),
        Card = Color.FromArgb(255, 251, 240), Muted = Color.FromArgb(114, 85, 86),
        Rule = Color.FromArgb(219, 195, 159), Red = Color.FromArgb(167, 49, 54);

    enum Style { Card, Action, Menu, Tab }
    sealed class Tile : Button
    {
        internal Style Look;
        internal bool Chosen;
        internal int Avatar = -1;
        internal bool Present;
        bool over, pressed;
        public Tile()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            UseMnemonic = false;
        }
        protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { over = pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            int p = Math.Max(1, (int)Math.Round(Font.Size / 14f));
            bool hot = Enabled && (over || pressed);
            var bg = Look switch
            {
                Style.Action => hot ? Color.FromArgb(196, 62, 61) : Red,
                Style.Menu => hot ? Color.FromArgb(104, 77, 121) : Violet,
                Style.Tab => Chosen ? Paper : hot ? Violet : Plum,
                _ => Chosen ? Color.FromArgb(255, 224, 186) : hot ? Color.FromArgb(255, 238, 202) : Card
            };
            var fg = Look switch
            {
                Style.Menu or Style.Action => Card,
                Style.Tab when !Chosen => Paper,
                _ => Chosen || hot ? Red : Plum
            };
            if (!Enabled) (bg, fg) = (Color.FromArgb(233, 219, 201), Muted);
            g.Clear(bg);
            if (Look == Style.Tab)
            {
                if (Chosen) Fill(g, Red, 0, 0, Width, 3*p);
            }
            else
            {
                var edge = Look switch
                {
                    Style.Menu => Color.FromArgb(129, 100, 139),
                    Style.Action => Color.FromArgb(125, 40, 46),
                    _ => Chosen || hot ? Red : Rule
                };
                using var pen = new Pen(edge, Chosen ? 3*p : p);
                g.DrawRectangle(pen, 0, 0, Width-1, Height-1);
                if (Look == Style.Action) Fill(g, Gold, 6*p, 5*p, 3*p, 3*p);
            }
            int shift = pressed ? p : 0;
            var caption = new Rectangle(2*p, shift, Width-4*p, Height);
            if (Avatar >= 0)
            {
                int h = Height - Font.Height - 7*p;
                int w = h*72/88;
                // Borrow only for this paint. The shared sprite LRU owns the bitmap.
                var sprite = Sprites.Frame(Avatar, Pose.Stand, 0, false);
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(sprite, new Rectangle((Width-w)/2, 2*p+shift, w, h), 0, 0, 72, 88, GraphicsUnit.Pixel);
                if (Present)
                {
                    int d = Math.Max(4, Height/16);
                    Fill(g, Color.FromArgb(39, 128, 105), Width-2*d, d, d, d);
                }
                caption.Y += h + 2*p;
                caption.Height = Font.Height + 2*p;
            }
            TextRenderer.DrawText(g, Text, Font, caption, fg, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine |
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            if (Focused && ShowFocusCues)
                ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -3*p, -3*p), fg, bg);
        }
    }

    readonly Func<string,string> run;
    internal readonly record struct State(int Limit, bool Lively, Pose? Weather, bool Visible,
        int? Caster, int[] Present, string? LastRound, bool Enabled, int Rounds, string? Card, int ReadyCasters, int[]? TrialActors, WaveRoute? Route=null);
    readonly Func<State> read;
    readonly Dictionary<string, Tile> settings = [];
    readonly Tile hideGuests, showGuests;
    readonly Action openConsole;
    readonly ToolTip tips = new();
    readonly System.Windows.Forms.Timer refresh = new() { Interval = 500 };
    readonly List<(Control Control, Rectangle Box, int Px, bool Bold)> layout = [];
    readonly Dictionary<(int,bool),Font> fonts = [];
    readonly Panel[] pages = new Panel[5];
    readonly Tile[] tabs = new Tile[4];
    readonly Label notice;
    readonly Tile help;
    int page, lastPage;
    Point? drag;
    float scale;

    internal VisitorPanel(Func<string,string> run, Func<State> read, Action openConsole)
    {
        this.run = run;
        this.read = read;
        this.openConsole = openConsole;
        Text = "桌上幻想乡 · 来客簿";
        FormBorderStyle = FormBorderStyle.None;
        AutoScaleMode = AutoScaleMode.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = DoubleBuffered = true;
        BackColor = Plum;
        SuspendLayout();
        var name = Note(this, "桌上幻想乡", 67, 8, 129, 39, 22, Card, true);
        var title = Note(this, "来 客 簿", 199, 11, 106, 35, 15, Gold, true);
        foreach (Control surface in new Control[] {this, name, title})
        {
            surface.MouseDown += (_,e) => { if (e.Button == MouseButtons.Left) drag = PointToClient(Cursor.Position); };
            surface.MouseMove += (_,e) => {
                if (drag is Point d && e.Button == MouseButtons.Left)
                    Location = Cursor.Position - new Size(d);
            };
            surface.MouseUp += (_,_) => drag = null;
        }
        help = ButtonAt(this, "帮助", 513, 12, 74, 31, () => Switch(page == 4 ? lastPage : 4), Style.Menu);
        ButtonAt(this, "收起 ×", 596, 12, 85, 31, Hide, Style.Menu);
        string[] names = ["邀请来客", "点播剧目", "符卡玩闹", "桌面设置"];
        for (int i = 0; i < pages.Length; i++)
        {
            int index = i;
            if (i < names.Length)
                tabs[i] = ButtonAt(this, names[i], 10+i*170, 55, 170, 43, () => Switch(index), Style.Tab, 16);
            pages[i] = Put(this, new Panel { BackColor = Paper, Visible = false }, 10, 98, 680, 428);
        }
        notice = Note(this, "", 23, 531, 463, 40, 14, Gold);
        notice.AutoEllipsis = true;
        hideGuests = ButtonAt(this, "隐藏角色", 496, 535, 88, 33, () => Issue("hide"), Style.Menu);
        showGuests = ButtonAt(this, "恢复显示", 593, 535, 88, 33, () => Issue("show"), Style.Menu);
        BuildGuests(pages[0]);
        BuildShows(pages[1]);
        BuildPlay(pages[2]);
        BuildSettings(pages[3]);
        BuildHelp(pages[4]);
        Switch(0);
        refresh.Tick += (_,_) => Sync();
        VisibleChanged += (_,_) => refresh.Enabled = Visible;
        ResumeLayout(false);
    }

    T Put<T>(Control host, T control, int x, int y, int width, int height, int px=14, bool bold=false) where T : Control
    {
        layout.Add((control, new(x, y, width, height), px, bold));
        host.Controls.Add(control);
        return control;
    }
    Label Note(Control host, string text, int x, int y, int width, int height, int px=14, Color? color=null, bool bold=false)
        => Put(host, new Label { Text = text, TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false,
            ForeColor = color ?? Plum }, x, y, width, height, px, bold);
    Tile ButtonAt(Control host, string text, int x, int y, int width, int height, Action action, Style style=Style.Card, int px=14)
    {
        var tile = Put(host, new Tile { Text = text, Look = style }, x, y, width, height, px, style!=Style.Card);
        tile.Click += (_,_) => action();
        return tile;
    }
    static void Mark(Tile tile, bool value)
    {
        if (tile.Chosen==value) return;
        tile.Chosen = value;
        tile.Invalidate();
    }
    static void Fill(Graphics g, Color color, int x, int y, int w, int h)
    {
        using var b = new SolidBrush(color);
        g.FillRectangle(b, x, y, w, h);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (scale <= 0) return;
        var g = e.Graphics;
        g.ScaleTransform(scale, scale);
        using var edge = new Pen(Gold);
        g.DrawRectangle(edge, 3, 3, W-7, H-7);
        // Pixel torii and votive tablet in the title bar.
        Fill(g, Gold, 19, 13, 38, 3);
        Fill(g, Gold, 16, 11, 4, 3);
        Fill(g, Gold, 56, 11, 4, 3);
        var lacquer = Color.FromArgb(240, 109, 88);
        Fill(g, lacquer, 21, 17, 34, 3);
        Fill(g, lacquer, 18, 26, 40, 3);
        foreach (int x in new[] {25,47}) Fill(g, lacquer, x, 19, 4, 25);
        Fill(g, Gold, 35, 20, 6, 9);
    }

    int Scaled(int n) => (int)Math.Round(n * scale);
    void Fit(Rectangle area, int dpi, bool place)
    {
        float factor = Math.Min(dpi/96f, Math.Min((area.Width-16f)/W, (area.Height-16f)/H));
        if (scale != factor)
        {
            scale = factor;
            SuspendLayout();
            ClientSize = new(Scaled(W), Scaled(H));
            foreach (var (c, r, px, bold) in layout)
            {
                var key = (Math.Max(9, Scaled(px)), bold);
                if (!fonts.TryGetValue(key, out var font))
                    fonts[key] = font = new Font("Microsoft YaHei UI", key.Item1, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
                c.Font = font;
                c.Bounds = Rectangle.FromLTRB(Scaled(r.Left), Scaled(r.Top), Scaled(r.Right), Scaled(r.Bottom));
            }
            ResumeLayout(false);
            Invalidate(true);
        }
        if (place)
            Location = new(area.Right-Width-Scaled(8), area.Bottom-Height-Scaled(8));
    }
    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        scale = 0;
        Fit(Screen.FromRectangle(e.SuggestedRectangle).WorkingArea, e.DeviceDpiNew, false);
    }
    internal void Open(bool playTab=false)
    {
        if (!Visible)
        {
            var area = Screen.FromPoint(Cursor.Position).WorkingArea;
            Location = area.Location;
            Fit(area, DeviceDpi, true);
            Show();
            Fit(area, DeviceDpi, true);
        }
        Switch(playTab || read().Caster.HasValue ? 2 : page == 4 ? lastPage : page);
        Activate();
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); }
        base.OnFormClosing(e);
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys key)
    {
        if (key == Keys.Escape) { Hide(); return true; }
        if (key == (Keys.Control | Keys.F)) { Switch(0); search.SelectAll(); return true; }
        if (page == 0 && key is Keys.PageUp or Keys.PageDown)
        {
            ChangeSheet(key == Keys.PageUp ? -1 : 1);
            return true;
        }
        return base.ProcessCmdKey(ref msg, key);
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) { refresh.Dispose(); tips.Dispose(); }
        base.Dispose(disposing);
        if (disposing) { foreach (var f in fonts.Values) f.Dispose(); fonts.Clear(); }
    }

    void Switch(int target)
    {
        if (target != 4) lastPage = target;
        page = target;
        for (int i = 0; i < pages.Length; i++) pages[i].Visible = i == page;
        for (int i = 0; i < tabs.Length; i++) Mark(tabs[i], page == i);
        help.Text = page == 4 ? "返回" : "帮助";
        if (Visible && page == 0) search.Focus();
        Report(page switch
        {
            0 => "绿点表示已在场。输入中文、拼音或英文名查找。",
            1 => "点选节目即可演出，节庆允许临时扩席。",
            2 => "收起来客簿后仍会玩闹。隐藏角色可暂停，恢复后继续。",
            3 => "点选立即生效。调整人数会恢复随机来访。",
            _ => "Esc 收起来客簿，桌面上的故事仍会继续。"
        });
        Sync();
    }
    void Report(string text)
    {
        notice.Text = text.Split('\n')[0].Trim();
        tips.SetToolTip(notice, text);
    }
    void Issue(string command)
    {
        string response = run(command);
        if (command is "draw" or "cross" or "cross 2" && response.Contains('》'))
            response = response[..(response.IndexOf('》')+1)];
        response = Regex.Replace(response, @"(?:可|请)先输入 limit (\d+)", "请在桌面设置中将人数上限调至 $1 人")
            .Replace("输入 show 恢复", "点击「恢复显示」继续")
            .Replace("请先 show 恢复桌面", "请先恢复显示")
            .Replace("或输入 play stop", "或点「关闭玩闹」");
        Report(response);
        Sync();
    }

    // Optional search aliases, in Roster order. Exact nicknames use the same
    // resolver as the console, and Chinese names and English keys always work.
    internal static readonly string[] pinyin = """
        bolilingmeng wuyumolisha lumiya dayaojing qilunuo hongmeiling xiaoemo paqiuli shiliuyexiaoye leimiliya fulanduolu
        leidi cheng ailisi lilibai lunasa meilulan lilika hunpoyaomeng xixingsiyouyouzi bayunlan bayunzi
        yichuicuixiang ligelu misidiya shangbaizehuiyin yinfandi lingxian bayiyonglin penglaishanhuiye tengyuanmeihong
        meidixinmeilankeli fengjianyouxiang shemingwanwen xiaoyezhongxiaoting sijiyingjiyamasanadu
        qiujingye qiurangzi jianshanchu hechenghequ quanzouhua dongfengguzaomiao babanshennaizi xieshizoufangzi
        yongjiangyijiu binamingjutianzi qisimei heigushannv shuiqiaopaluxi xingxiongyongyi
        gumingdijue huoyanmaolin lingwulukong gumingdilian
        naziling duoduoliangxiaosan yunjuyilun cunshashuimi yinwanxing shengbailian fengshouye
        jihaitangguo sangnimierke lunaqieerde sitasafeiya
        youguxiangzi gonggufangxiang huoqinge suwotuzigu wububudu fengcongershenzi eryantuanzang
        qinxin
        ruoluji chimanqi jinquanyinglang jiushijiubianbian jiushijiubaqiao guirenzhengxie shaomingzhenmiaowan kuchuanleigu
        yuzuojianjinzi cimuhuashan
        qinglan linghu duolaimisuyite xishentannv kelaoenpisi chunhu hekatiyalabisilazuli
        """.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    readonly TextBox search = new() { PlaceholderText = "中文名、拼音或英文名", BorderStyle = BorderStyle.None,
        BackColor = Card, ForeColor = Plum, MaxLength = 60, AccessibleName = "查找来客" };
    readonly Tile[] guests = new Tile[18];
    Tile summon = null!, pair = null!, back = null!, forward = null!;
    Label count = null!, pager = null!;
    bool pairing;
    int first = -1, sheet;
    int[] matches = [];
    int SheetCount => Math.Max(1, (matches.Length+guests.Length-1)/guests.Length);
    void BuildGuests(Panel p)
    {
        var field = Put(p, new Panel { BackColor = Card }, 18, 16, 258, 35);
        Note(field, "搜索", 9, 0, 42, 35, 14, Muted, true);
        Put(field, search, 54, 7, 196, 24, 15);
        ButtonAt(p, "清空", 282, 16, 57, 35, () => { search.Clear(); search.Focus(); });
        summon = ButtonAt(p, "点名召唤", 369, 16, 100, 35, () => SelectMode(false));
        pair = ButtonAt(p, "双人搭戏", 476, 16, 100, 35, () => SelectMode(true));
        ButtonAt(p, "随机", 583, 16, 79, 35, () => {
            if (!pairing) Issue("next");
            else if (first < 0) Issue("cross 2");
            else
            {
                int other = Random.Shared.Next(Roster.Keys.Length-1);
                Pick(other >= first ? other+1 : other);
            }
        }, Style.Action);
        var empty = Note(p, "没有找到来客，试试名字中的一两个字。", 115, 174, 496, 52, 17, Muted);
        empty.TextAlign = ContentAlignment.MiddleCenter;
        for (int i = 0; i < guests.Length; i++)
        {
            int index = i;
            guests[i] = ButtonAt(p, "", 18+i%6*109, 65+i/6*102, 99, 94, () => Pick(guests[index].Avatar), px:13);
        }
        count = Note(p, "", 18, 374, 347, 41, 14, Muted);
        back = ButtonAt(p, "上一页", 402, 378, 79, 34, () => ChangeSheet(-1));
        pager = Note(p, "", 482, 378, 100, 34, 15, Red, true);
        pager.TextAlign = ContentAlignment.MiddleCenter;
        forward = ButtonAt(p, "下一页", 583, 378, 79, 34, () => ChangeSheet(1));
        search.TextChanged += (_,_) => Filter();
        search.KeyDown += (_,e) => {
            if (e.KeyCode != Keys.Enter || matches.Length == 0) return;
            e.SuppressKeyPress = true;
            Pick(matches[sheet*guests.Length]);
        };
        MouseWheel += (_,e) => { if (page == 0) ChangeSheet(-Math.Sign(e.Delta)); };
        void Filter()
        {
            string term = search.Text.Trim().ToLowerInvariant().Replace(" ", "");
            matches = SearchGuests(term);
            empty.Visible = matches.Length == 0;
            sheet = 0;
            ChangeSheet(0);
        }
        SelectMode(false);
        Filter();
    }
    internal static int[] SearchGuests(string term)
    {
        int alias=Roster.Find(term);
        return Roster.Ids.Where(k=>k==alias || Roster.Names[k].Contains(term) ||
            Roster.Keys[k].Contains(term,StringComparison.OrdinalIgnoreCase) ||
            (k<pinyin.Length && pinyin[k].Contains(term))).OrderBy(k=>k!=alias).ToArray();
    }

    void SelectMode(bool two)
    {
        pairing = two;
        first = -1;
        Mark(summon, !two);
        Mark(pair, two);
        ChangeSheet(0);
        Report(two ? "依次点击两位来客即可搭戏，能跨页或搜索选择。" : "点击头像即可召唤。");
    }
    void ChangeSheet(int delta)
    {
        sheet = Math.Clamp(sheet+delta, 0, SheetCount-1);
        back.Enabled = sheet > 0;
        forward.Enabled = sheet+1 < SheetCount;
        pager.Text = $"{sheet+1} / {SheetCount}";
        count.Text = first >= 0 ? $"已选 {Roster.Names[first]}　再选一位或点随机" :
            pairing ? "请依次点击两位来客，或点「双人搭戏」重选" : $"共 {matches.Length} 位来客　·　滚轮翻页";
        for (int i = 0; i < guests.Length; i++)
        {
            int index = sheet*guests.Length+i;
            var b = guests[i];
            b.Visible = index < matches.Length;
            if (index >= matches.Length) continue;
            int id = matches[index];
            b.Avatar = id;
            b.Invalidate();
            b.Text = Roster.Names[id].Split('·')[0];
            tips.SetToolTip(b, $"{Roster.Names[id]} · {Roster.Keys[id]}");
            Mark(b, id == first);
        }
        if (Visible) MarkGuests(read());
    }
    void Pick(int id)
    {
        if (id < 0) return;
        if (!pairing) { Issue("summon "+Roster.Keys[id]); return; }
        if (first == id) { SelectMode(true); return; }
        if (first < 0)
        {
            first = id;
            Report($"已选 {Roster.Names[id]}，请再选一位搭档。");
            search.Clear();
            search.Focus();
        }
        else
        {
            Issue($"link {Roster.Keys[first]} {Roster.Keys[id]}");
            first = -1;
        }
        ChangeSheet(0);
    }

    void BuildShows(Panel p)
    {
        Note(p, "今日戏单", 18, 13, 110, 38, 18, Red, true);
        ButtonAt(p, "随机抽签", 251, 15, 131, 35, () => Issue("draw"), Style.Action);
        ButtonAt(p, "跨作品抽签", 391, 15, 131, 35, () => Issue("cross"), Style.Action);
        ButtonAt(p, "恢复随机来访", 531, 15, 131, 35, () => Issue("auto"));
        (string name,string command)[] shows = [
            ("三妖精恶作剧","prank"), ("八云一家","family"), ("骚灵三重奏","concert"), ("萤火夜市","market"),
            ("银河末班车","milkyway"), ("魔法使读书会","bookclub"), ("永远亭诊疗所","medical"), ("红魔馆全席","manor"),
            ("跨作故事","memory demo cross"), ("异变调查","incident demo cross"), ("铃铛三花","fauna demo cat"), ("团子摊","shop demo dango")
        ];
        for (int i = 0; i < shows.Length; i++)
        {
            var item = shows[i];
            ButtonAt(p, item.name, 18+i%4*163, 63+i/4*41, 155, 35, () => Issue(item.command));
        }
        Note(p, "岁时历", 18, 189, 93, 34, 17, Red, true);
        Note(p, "随时试映，散席后恢复人数上限", 111, 189, 400, 34, 14, Muted);
        for (int i = 0; i < FairBook.All.Length; i++)
        {
            var item = FairBook.All[i];
            var b = ButtonAt(p, item.Name, 18+i%3*217, 228+i/3*38, 210, 32, () => Issue("fair demo "+item.Key));
            tips.SetToolTip(b, item.When+"  ·  "+item.Cast.Length+" 人");
        }
        ButtonAt(p, "今日节庆", 452, 380, 210, 32, () => Issue("fair demo"), Style.Action);
    }

    // A single read-only scene. No portrait in this view has a click target.
    sealed class Porch : Control
    {
        int[] cast = [];
        int? speaker;
        public Porch()
        {
            DoubleBuffered = true;
            BackColor = Plum;
            TabStop = false;
            SetStyle(ControlStyles.Selectable, false);
            SetStyle(ControlStyles.ResizeRedraw, true);
        }
        public void UpdateCast(int[] ids, int? caster)
        {
            if (speaker == caster && cast.AsSpan().SequenceEqual(ids)) return;
            cast = ids;
            speaker = caster;
            AccessibleName = "在场来客 · " + string.Join("、", ids.Select(id => Roster.Names[id]));
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.ScaleTransform(Width/644f, Height/155f);
            // Moonlit veranda, kept on the same pixel grid as the visitors.
            var sky = Color.FromArgb(63, 49, 90);
            Fill(g, sky, 0, 73, 644, 59);
            Fill(g, Violet, 0, 101, 644, 31);
            foreach (var (x, y) in new[] { (34, 56), (137, 24), (237, 47), (415, 29), (516, 61), (620, 83) })
            {
                Fill(g, Gold, x-1, y-4, 2, 8);
                Fill(g, Gold, x-4, y-1, 8, 2);
            }
            for (int x = 21; x < 635; x += 41)
                Fill(g, Paper, x, 12 + x*17 % 51, 2, 2);
            Fill(g, Gold, 562, 18, 32, 44);
            Fill(g, Gold, 556, 24, 44, 32);
            Fill(g, Gold, 552, 31, 52, 18);
            Fill(g, Plum, 579, 15, 24, 32);
            Fill(g, Plum, 572, 12, 25, 29);
            Fill(g, Plum, 588, 42, 18, 12);
            Fill(g, Plum, 0, 126, 644, 29);
            Fill(g, Red, 0, 126, 644, 5);
            Fill(g, Gold, 0, 126, 644, 2);
            for (int x = 12; x < 644; x += 77)
                Fill(g, Violet, x, 133, 4, 22);
            int step = Math.Min(98, 610 / Math.Max(1, cast.Length));
            int w = Math.Min(72, step-3), h = w*88/72;
            for (int i = 0; i < cast.Length; i++)
            {
                int x = 322 + (2*i + 1 - cast.Length)*step/2;
                bool casting = speaker == cast[i];
                if (casting)
                {
                    Fill(g, Gold, x-3, 121-h-12, 6, 13);
                    Fill(g, Gold, x-7, 121-h-8, 14, 5);
                    Fill(g, Paper, x-2, 121-h-7, 4, 3);
                    Fill(g, Gold, x-19, 134, 38, 3);
                }
                var sprite = Sprites.Frame(cast[i], casting ? Pose.Special : Pose.Stand, casting ? 2 : 0, x > 322);
                g.DrawImage(sprite, new Rectangle(x-w/2, 126-h, w, h), 0, 0, 72, 88, GraphicsUnit.Pixel);
            }
        }
    }

    Tile toggle = null!, scores = null!;
    Label status = null!, nowPlaying = null!, totals = null!;
    Porch porch = null!;
    bool showingEnabled, showingTrial;
    static string PlayGroup(WaveRoute route)=>!route.IsNight ? route.Finale==null?"道中阵法":"连续关卡" :
        route==NightRaid.Marathon || route==NightRaid.Others ? "跨作品连战" : NightRaid.World(route.Parts[0].Kind);
    static readonly Dictionary<string,WaveRoute[]> shelves=WaveRoute.Singles.Concat(WaveRoute.Stages).Concat(NightRaid.Menu)
        .GroupBy(PlayGroup).ToDictionary(g=>g.Key,g=>g.ToArray());
    ComboBox collection=null!,selector=null!;
    WaveRoute[] routes=[];
    void ShowChoices()
    {
        routes=shelves[(string)collection.SelectedItem!];
        selector.BeginUpdate();
        try
        {
            selector.Items.Clear();
            foreach(var r in routes)
            {
                var caption=r.IsNight ? r.Parts.Length>1 ? $"{r.Name}（{r.Parts.Length} 场）" : $"{r.Name}　·　{r.Place}" :
                    r.Finale==null ? $"{r.Place}　·　{r.Name}" : $"{r.Name}　·　{r.Parts.Length} 波＋关底";
                selector.Items.Add(caption);
            }
            selector.SelectedIndex=0;
        }
        finally{selector.EndUpdate();}
    }
    WaveRoute? displayedRoute;
    void BuildPlay(Panel p)
    {
        Note(p, "玩闹模式", 18, 10, 94, 36, 19, Red, true);
        status = Note(p, "", 115, 10, 332, 36, 15, Muted);
        totals = Note(p, "", 447, 10, 214, 36, 14, Muted);
        totals.TextAlign = ContentAlignment.MiddleRight;
        porch = Put(p, new Porch(), 18, 54, 644, 155);
        nowPlaying = Note(p, "", 18, 217, 644, 42, 18, Red, true);
        Note(p, "首领仅在弹幕战中作为敌人出现。来客一起躲弹，迎击手负责破势和反击。", 18, 261, 644, 30, 15);
        Note(p, "每位来客一次出场最多出招一次。用过符卡仍能躲弹，离场再来才可出招。", 18, 292, 644, 30, 15);
        ComboBox Picker(string name)=>new(){ DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,
            BackColor=Card,ForeColor=Plum,AccessibleName=name,MaxDropDownItems=10 };
        collection=Put(p,Picker("选择作品或道中分类"),18,322,139,31,15);
        selector=Put(p,Picker("选择道中、连续关卡或首领战"),165,322,291,31,15);
        selector.DropDownWidth=Math.Max(selector.Width,440*DeviceDpi/96);
        foreach(var label in shelves.Keys)collection.Items.Add(label);
        collection.SelectedIndexChanged+=(_,_)=>{if(collection.SelectedIndex>=0)ShowChoices();};
        collection.SelectedIndex=0;
        ButtonAt(p,"试放所选",477,319,185,33,()=>{
            if(selector.SelectedIndex<0)return;
            var r=routes[selector.SelectedIndex];
            Issue("play "+(r.IsNight?"boss ":r.Finale==null?"wave ":"stage ")+r.Name);
            if(read().TrialActors!=null)Hide();
        });
        Note(p, "Ctrl + Alt + P　开启后随时关闭", 18, 358, 298, 46, 14, Muted);
        scores = ButtonAt(p, "上局战报", 343, 358, 123, 46, () =>
            MessageBox.Show(this, read().LastRound, "上局战报", MessageBoxButtons.OK, MessageBoxIcon.None));
        toggle = ButtonAt(p, "开启玩闹", 477, 358, 185, 46, () => {
            // The hotkey may have changed the mode since the last UI update.
            var previous = read();
            if (previous.Enabled != showingEnabled || (previous.TrialActors != null) != showingTrial) { Sync(); return; }
            if (showingTrial) { Issue("play cancel"); return; }
            Issue(previous.Enabled ? "play stop" : "play start");
            if (!previous.Enabled && read().Enabled) Hide();
        }, Style.Action, 16);
    }

    void SyncPlay(State s)
    {
        if(displayedRoute!=s.Route && !selector.DroppedDown && !collection.DroppedDown)
        {
            displayedRoute=s.Route;
            if(s.Route!=null)
            {
                collection.SelectedItem=PlayGroup(s.Route);
                int index=Array.IndexOf(routes,s.Route);
                if(index>=0)selector.SelectedIndex=index;
            }
        }
        showingEnabled = s.Enabled;
        showingTrial = s.TrialActors != null;
        toggle.Text = showingTrial ? "结束试放" : s.Enabled ? "关闭玩闹" : "开启玩闹";
        toggle.Enabled = s.Enabled || s.Visible;
        scores.Enabled = s.LastRound != null;
        tabs[2].Text = showingTrial ? "符卡玩闹 · 试放" : s.Enabled ? "符卡玩闹 · 已开" : "符卡玩闹";
        int[] present = s.Visible ? s.TrialActors ?? s.Present : [];
        porch.UpdateCast(present, s.Caster);
        status.Text = showingTrial ? (s.Enabled ? "试放中 · 自动玩闹暂停" : "试放中 · 单次演出") :
            !s.Enabled ? "未开启" : !s.Visible ? "已开启 · 暂停中" :
            s.Caster != null ? "已开启 · 符卡发动中" : s.Route?.IsNight==true ? "已开启 · 首领战" : s.Card!=null ? "已开启 · 道中遭遇" : "已开启 · 自由活动";
        status.ForeColor = showingTrial || s.Enabled ? Color.FromArgb(30, 106, 90) : Muted;
        totals.Text = $"在场 {present.Length} 人" + (s.Enabled ? $"　·　已开场 {s.Rounds} 次" : "");
        nowPlaying.Text = !s.Visible ? "角色已隐藏，点击「恢复显示」继续" :
            s.Caster is int id ? $"{Roster.Names[id]}　{s.Card}" : s.Route?.IsNight==true ? $"首领战　{s.Card}" : s.Card!=null ? $"道中遭遇　{s.Card}" :
            !s.Enabled ? "开启后，来客会自己决定何时出招" :
            present.Length < 2 ? "等同屏凑齐两位来客，就能一起玩了" :
            !present.Any(SpellBook.CanCast) ? "大家都能参加道中，留意下一批小怪" :
            s.ReadyCasters == 0 ? "大家都出过招了，接下来还能一起挑战道中" :
            "这会儿风平浪静，下一张符卡会是谁的？";
    }
    void MarkGuests(State state)
    {
        foreach (var b in guests)
        {
            bool here = state.Visible && state.Present.Contains(b.Avatar);
            if (b.Present == here) continue;
            b.Present = here;
            b.Invalidate();
        }
    }
    void Sync()
    {
        var s = read();
        MarkGuests(s);
        SyncPlay(s);
        hideGuests.Enabled = s.Visible;
        showGuests.Enabled = !s.Visible;
        string mode = s.Lively ? "lively" : s.Limit switch { 3 => "quiet", 6 => "normal", _ => "" };
        string sky = s.Weather?.ToString().ToLowerInvariant() ?? "auto";
        foreach (var (key, tile) in settings)
            Mark(tile, key == "mode "+mode || key == "limit "+s.Limit || key == "weather "+sky);
    }

    void BuildSettings(Panel p)
    {
        void Row(int y, string title, params (string name,string command)[] items)
        {
            Note(p, title, 19, y, 100, 42, 15, Red, true);
            for (int i = 0; i < items.Length; i++)
            {
                var item = items[i];
                int left = 115+i*555/items.Length;
                var option = ButtonAt(p, item.name, left, y, 115+(i+1)*555/items.Length-left-8, 42, () => Issue(item.command));
                if (item.command.Split(' ')[0] is "mode" or "limit" or "weather") settings.Add(item.command, option);
            }
        }
        Row(20, "来访模式", ("安静","mode quiet"), ("标准","mode normal"), ("热闹","mode lively"));
        Row(75, "人数上限", Enumerable.Range(1,6).Select(k => ($"{k} 人", $"limit {k}")).ToArray());
        Note(p, "选择预设会一并调整人数上限。节庆开席时可以临时多来几位。", 115, 119, 549, 37, 14, Muted);
        Row(167, "天气", ("自动","weather auto"), ("晴天","weather sun"), ("微风","weather breeze"),
            ("下雨","weather rain"), ("下雪","weather snow"));
        Row(222, "集体动作", ("短飞","move"), ("窗沿散步","walk"), ("小憩","rest"), ("起飞","fly"));
        Row(277, "即兴表演", ("拿手好戏","act skill"), ("小把戏","act trick"), ("宝物","act treasure"), ("特别篇","act encore"));
        Row(332, "桌面", ("召回主屏","recall"), ("恢复随机来访","auto"), ("文文。新闻","news"));
        Note(p, "隐藏角色将暂停桌面活动，点击下方「恢复显示」继续。", 115, 378, 547, 35, 14, Muted);
    }
    void BuildHelp(Panel p)
    {
        (string name,string tip)[] guide = [
            ("来客簿", "单击托盘图标或按 Ctrl + Alt + H 打开。拖动标题栏可移动，按 Esc 收起。"),
            ("邀请来客", "按 Ctrl + F 搜索，回车邀请首位匹配者。滚轮或 Page Up / Down 翻页。"),
            ("双人搭戏", "依次选择两位来客即可联动。可跨页选择，重复点击首位取消选择。"),
            ("点播剧目", "联动需要足够的席位。可前往桌面设置调整人数，或选择随机抽签。"),
            ("符卡玩闹", "按 Ctrl + Alt + P 打开玩闹页，点一次开启。再按快捷键即可关闭。"),
            ("恢复日常", "点击「恢复随机来访」结束点播。「恢复显示」用于解除隐藏。")
        ];
        for (int i = 0; i < guide.Length; i++)
        {
            Note(p, guide[i].name, 21, 13+i*55, 96, 51, 15, Red, true);
            Note(p, guide[i].tip, 118, 13+i*55, 541, 51, 14);
        }
        ButtonAt(p, "打开指令台", 462, 359, 195, 43, () => { Hide(); openConsole(); }, Style.Action);
        ButtonAt(p, "退出程序", 21, 359, 132, 43, () =>
        {
            if (MessageBox.Show(this, "结束本次桌上幻想乡？", "退出程序",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                run("exit");
        });
        Note(p, "更多功能可在指令台查看。", 171, 359, 280, 43, 14, Muted);
    }
}
