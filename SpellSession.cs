sealed partial class Colony
{
    SpellStage? spell;
    Glass[] pausedWindows = [];
    double spellLast, beatRemainder;
    string? lastRound;
    const string SpellUsage = "玩闹仅手动开启 · play list 查看符卡 · play start [角色] 开始 · play stop 结束 · play status 战果";

    string SpellStatus()
    {
        if (spell == null) return (lastRound ?? "还没有开过一局") + "\n" + SpellUsage;
        var f = spell.Field;
        return $"{Roster.Names[f.CasterId]}「{PlayField.Title(f.CasterId)}」 · 还剩 {(f.Duration-f.Tick)/10.0:0.0} 秒 · Ctrl + Alt + P 收场\n" + Score(f);
    }
    static string Score(PlayField f) => string.Join("\n", f.Runners.Select(r =>
        $"{Roster.Names[r.Id]}　擦弹 {r.Grazes} · 中弹 {r.Hits}"));

    string SpellCommand(string[] tokens)
    {
        switch (tokens.ElementAtOrDefault(1))
        {
            case "list": case "名单":
                return string.Join("\n", PlayField.Casters.Select(id =>
                    $"{Roster.Names[id]}「{PlayField.Title(id)}」　{PlayField.Hint(id)}"));
            case "status": case "状态": return SpellStatus();
            case "stop": case "结束":
                if (spell == null) return "现在没有玩闹";
                EndSpell();
                return "已收场，恢复原来的桌面";
            case "start": case "开始":
                if (tokens.Length > 3) return SpellUsage;
                if (spell != null) return "已经开局，先用 play stop 收场";
                if (!timer.Enabled) return "桌面已隐藏，请先点击「恢复显示」或输入 show";
                if (pets.Any(p => p.Held)) return "请先松开手中的角色";
                if (Screen.PrimaryScreen?.WorkingArea is not { Width: >=640, Height: >=420 } area)
                    return "请在主屏至少留出 640 × 420 像素的工作区";
                var present = pets.Where(p => p.Free && p.Visible).Select(p => p.Id).Distinct().ToArray();
                int caster;
                if (tokens.Length == 3)
                {
                    caster = tokens[2] == "495" ? 10 : Roster.Find(tokens[2]);
                    if (!PlayField.Casters.Contains(caster)) return "这位暂时没有符卡，输入 play list 查看";
                }
                else
                {
                    var options = PlayField.Casters.Intersect(present).ToArray();
                    if (options.Length == 0) options = PlayField.Casters;
                    caster = options[Random.Shared.Next(options.Length)];
                }
                int[] runners = present.Where(id => id != caster).ToArray();
                if (runners.Length == 0) runners = [caster == 0 ? 1 : 0];
                BeginSpell(area, caster, runners);
                console.Hide();
                return $"玩闹开始 · {Roster.Names[caster]}「{PlayField.Title(caster)}」 · Ctrl + Alt + P 收场";
            default: return SpellUsage;
        }
    }

    void BeginSpell(Rectangle area, int caster, int[] runners)
    {
        var field = new PlayField(area.Width, area.Height, caster, runners, Random.Shared.Next());
        // Capture before hiding the first owner. Hiding a pet also hides
        // its light, and a suspended play can have invisible participants.
        pausedWindows = Application.OpenForms.OfType<Glass>().Where(f => f.Visible)
            .OrderBy(f => f.Owner != null).ToArray();
        spell = new SpellStage(area, field);
        try
        {
            foreach (var f in pausedWindows) f.Hide();
            spell.Show();
            beatRemainder = 0;
            spellLast = last = watch.Elapsed.TotalSeconds;
        }
        catch
        {
            EndSpell();
            throw;
        }
    }

    void AdvanceSpell(double dt)
    {
        if (spell == null) return;
        if (Screen.PrimaryScreen?.WorkingArea != spell.Area) { EndSpell(); return; }
        beatRemainder += dt;
        if (beatRemainder < .1 - 1e-9) return;
        do
        {
            beatRemainder -= .1;
            spell.Field.Step();
            if (spell.Field.Done) { EndSpell(); return; }
        } while (beatRemainder >= .1 - 1e-9);
        spell.Invalidate();
    }

    void EndSpell()
    {
        if (spell == null) return;
        var field = spell.Field;
        lastRound = $"上局 · {Roster.Names[field.CasterId]}「{PlayField.Title(field.CasterId)}」 · {(field.Done ? "完场" : "提前收场")}\n" + Score(field);
        spell.Dispose();
        spell = null;
        foreach (var f in pausedWindows)
            if (!f.IsDisposed && !f.Visible) f.Show();
        pausedWindows = [];
        // A supporting window may have moved during play. Re-scan before
        // the first normal simulation tick, without advancing by 20 seconds.
        scanTime = 0;
        last = watch.Elapsed.TotalSeconds;
    }
}

// One non-activating, click-through canvas for the whole round. Neither the
// daily state machines nor the users' windows move to the play positions.
internal sealed class SpellStage : Glass
{
    internal PlayField Field { get; }
    internal Rectangle Area { get; }

    internal SpellStage(Rectangle area, PlayField field)
    {
        Area = Bounds = area;
        Field = field;
    }
    protected override CreateParams CreateParams
    {
        get { var p = base.CreateParams; p.ExStyle |= 0x20; return p; }
    }
    protected override void OnPaint(PaintEventArgs e) => DrawRound(e.Graphics, Field, Area.Size);

    internal static void DrawRound(Graphics g, PlayField field, Size size)
    {
        PlayArt.Draw(g, field, size.Width, size.Height);
        int t = field.Tick, after = t - (field.Duration - 15);
        int who = field.CasterId;
        Pose cast = who switch
        {
            4 or 8 => Pose.Skill,
            10 => Pose.Trick,
            _ => Pose.Special
        };
        PaintActor(g, who, field.Caster, after >= 0 ? Pose.Wave : cast, after >= 0 ? after : t, false);
        foreach (var r in field.Runners)
        {
            var v = r.Velocity;
            bool moving = Math.Abs(v.X) + Math.Abs(v.Y) > .1f;
            (Pose pose, int age) = after >= 0
                ? (r.Hits == 0 ? Pose.Wave : Pose.Recover, after)
                : r.Invincible >= 8 ? (Pose.Shock, 12 - r.Invincible)
                : r.Invincible >= 4 ? (Pose.Recover, 7 - r.Invincible)
                : moving ? (Pose.Cruise, t)
                : (Pose.Hover, t + r.Id % 17);
            PaintActor(g, r.Id, r.Center, pose, age, r.FaceLeft);
        }
    }
    static void PaintActor(Graphics g, int id, PointF center, Pose pose, int age, bool left)
    {
        var frame = Sprites.Frame(id, pose, Animations.Frame(pose, age / 10d, id), left);
        int x = 2 * (int)Math.Round(center.X / 2), y = 2 * (int)Math.Round(center.Y / 2);
        PaintPixels(g, frame, new(x - frame.Width/2, y - frame.Height/2));
    }
}
