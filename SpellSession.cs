using System.Drawing.Imaging;

sealed partial class Colony
{
    // The mode persists across volleys. The stage exists only while somebody
    // is casting. Only an explicit start command may turn the mode on.
    bool playEnabled;
    int spellCount, previousCaster = -1;
    readonly Dictionary<int,SpellCard> lastCard = [];
    double nextSpell, spellLast, beatRemainder;
    readonly Random spellRandom = new();
    SpellStage? spell;
    Glass[] pausedWindows = [];
    string? lastRound, displayWarning;
    string? LatestReport => displayWarning == null ? trialReport ?? lastRound :
        displayWarning + ((trialReport ?? lastRound) is null ? "" : "\n" + (trialReport ?? lastRound));
    const string SpellUsage = "play start 开启持续玩闹 · play stop 关闭 · play status 状态 · play list 符卡簿\nplay cast 角色 [符卡名] 单次试放 · play boss list 首领战 · play wave list 道中 · play stage list 连战 · play cancel 收招";

    string SpellStatus()
    {
        string state = !playEnabled ? "玩闹已关闭" : !timer.Enabled ? "玩闹已暂停" : $"玩闹已开启 · 符卡 {spellCount} 次 · 遭遇 {waveCount} 次";
        if (spell == null)
        {
            if (playEnabled && timer.Enabled)
                state += $" · 本次来访尚可出招 {ReadyCasters} 人";
            var report = trialReport == null ? lastRound : trialReport + (lastRound == null ? "" : "\n" + lastRound);
            if (displayWarning != null) state += "\n" + displayWarning;
            return $"{state}\n{report ?? "还没有发动过符卡"}\n{SpellUsage}";
        }
        if (TryingCard) state = playEnabled ? "试放中 · 自动玩闹暂停" : "试放中";
        var f = spell.Field;
        return $"{state} · {PlayTitle(f)} · 本次还剩 {(f.Duration-f.Tick)/10.0:0.0} 秒\n" + Score(f);
    }
    static string Score(PlayField f)
    {
        string lead = f.IsNight ? $"迎击命中 {f.NightTotal} 次 · 反击成功 {f.NightWins}/{f.Card.Route!.Parts.Length} 场\n" : f.IsWave ? $"迎击 {f.Fired} 次 · 击破 {f.Defeated} 体\n" : f.CasterResult==RoundMood.Winded ? $"施法者 {Roster.Names[f.CasterId]}　收招歇息\n" : "";
        return lead + string.Join("\n",f.Runners.Select(r =>
        {
            string result=r.Result switch
            {
                RoundMood.Cheer=>" · 无伤庆祝", RoundMood.Winded=>" · 累坏了",
                RoundMood.Recover=>" · 恢复", _=>""
            };
            return $"{Roster.Names[r.Id]}　擦弹 {r.Grazes} · 中弹 {r.Hits}{result}";
        }));
    }

    string SpellCommand(string[] tokens)
    {
        if (tokens.Length>=2 && tokens[1] is "boss" or "夜袭" or "遭遇")return WaveCommand(tokens,false,true);
        if (tokens.Length>=2 && tokens[1] is "wave" or "道中")return WaveCommand(tokens,false);
        if (tokens.Length>=2 && tokens[1] is "stage" or "连战")return WaveCommand(tokens,true);
        if (tokens.Length >= 2 && tokens[1] is "cast" or "试放") return CastOnce(tokens);
        if (tokens.Length is 2 or 3 && tokens[1] is "list" or "名单")
        {
            int id = tokens.Length==3 ? SpellBook.FindCaster(tokens[2]) : -1;
            if (tokens.Length==3 && id<0) return "没找到这位来客，请输入 cast 查看名单";
            if (id>=0 && !SpellBook.CanCast(id)) return Roster.Names[id]+" 暂无符卡，可以参与躲避";
            var catalog = id<0 ? SpellBook.All : SpellBook.For(id);
            var list = string.Join("\n", catalog.Select(c =>
            {
                string who = c.RecalledFrom is int from ? $"古明地觉（{Roster.Names[from]}）"
                    : id<0 && c.Figure==Figure.Stygian ? "普莉兹姆利巴三姐妹" : Roster.Names[c.Owner];
                var timing=SpellTiming.For(c.Figure);
                return $"{who}　{c.Name}　[{c.Tier}]　弹幕 {(timing.AttackTicks+timing.TailTicks)/10.0:0.0} 秒　{c.Hint}";
            }));
            return id>=0 ? list : list + $"\n古明地觉　想起 · 随机再现以上 {catalog.Length} 张中的一张";
        }
        if (tokens.Length != 2) return SpellUsage;
        switch (tokens[1])
        {
            case "status": case "状态": return SpellStatus();
            case "cancel": case "收招": return CancelTrial();
            case "stop": case "off": case "结束": case "关闭":
                DisablePlay();
                return "玩闹已关闭，来客恢复日常出场方式";
            case "start": case "on": case "开始": case "开启":
                if (playEnabled) return SpellStatus();
                if (!timer.Enabled) return "桌面已隐藏，请先点击「恢复显示」或输入 show";
                if (!Screen.AllScreens.Any(s => s.WorkingArea is { Width: >=640, Height: >=420 }))
                    return "请至少留出 640 × 420 像素的工作区";
                displayWarning = null;
                playEnabled = true;
                previousCaster = -1;
                spellCount = waveCount = 0;
                nextSpell = now + 2 + 5 * spellRandom.NextDouble();
                tray.Text = Program.Edition + " · 玩闹中 · 单击来客簿 · Ctrl + Alt + P 关闭";
                return "玩闹已开启 · 同屏至少两人，每位来客每次出场最多出招一次 · Ctrl + Alt + P 关闭";
            default: return SpellUsage;
        }
    }

    void DisablePlay()
    {
        playEnabled = false;
        EndSpell();
        tray.Text = Program.Edition + " · 单击来客簿 · 双击调试台";
    }

    int ReadyCasters => pets.Count(p => p.Free && !p.F.HiddenCue && p.CanStartSpell);

    void TrySpell()
    {
        // No special invitations. If the cast is changing, take a fresh
        // snapshot shortly instead of reserving someone who may be gone.
        nextSpell = now + .5 + spellRandom.NextDouble();
        if (!timer.Enabled || preview!=null || pets.Any(p=>p.Held)) return;
        var groups = pets.Where(p => p.Visible && !p.F.HiddenCue)
            .GroupBy(p=>p.ScreenArea)
            .Where(g=>g.Key is { Width: >=640, Height: >=420 } && g.Count() >= 2 &&
                g.All(p=>p.Free && p.F.State is not (Pose.Arrive or Pose.Toss or Pose.Fall)))
            .ToArray();
        if (groups.Length == 0) return;
        if(TryEncounter(groups))return;
        var choices = groups.SelectMany(g=>g).Where(p=>p.CanStartSpell).ToList();
        if (choices.Count == 0)
        {
            // Don't reroll a missing caster every frame until a wave wins.
            nextSpell=now+10+5*spellRandom.NextDouble();
            return;
        }
        if (choices.Count > 1) choices.RemoveAll(p=>p.Id==previousCaster);
        var caster = choices[spellRandom.Next(choices.Count)];
        var group = groups.Single(g=>g.Contains(caster));
        var card = SpellBook.Draw(caster.Id, lastCard.GetValueOrDefault(caster.Id), spellRandom);
        if (!BeginSpell(group.Key, card, group.ToArray())) return;
        caster.HasCastThisVisit = true;
        lastCard[caster.Id] = card;
        previousCaster = caster.Id;
        spellCount++;
    }

    bool BeginSpell(Rectangle area, SpellCard card, Pet[] group, bool trial = false, bool guestBoss = false)
    {
        // Use the visible body centres, including authored offsets. Never
        // transfer a guest from another monitor or rearrange the daily cast.
        var homes = group.ToDictionary(p=>p.Id,
            p=>new PointF(p.Left + p.Width/2 - area.Left, p.Top + p.Height/2 - area.Top));
        if ((trial || guestBoss) && card.Route==null)
        {
            // Temporary actors only exist inside the click-through canvas.
            // Keep regular visitors, their timeouts and any reserved seats intact.
            homes.TryAdd(card.Owner, new PointF(40, area.Height * .32f));
            if (homes.Count == 1)
            {
                int guest = Roster.Ids.First(id => id != card.Owner && pets.All(p => p.Id != id));
                homes.Add(guest, new PointF(area.Width - 40, area.Height * .75f));
            }
        }
        var runners = homes.Keys.Where(id=>id!=card.Owner).ToArray();
        var field = new PlayField(area.Width, area.Height, card, runners, (trial ? trialRandom : spellRandom).Next(),
            card.Route==null ? homes[card.Owner] : null, runners.Select(id=>homes[id]).ToArray());
        // Keep the scenery and other screens in place. Capture each light
        // before hiding its owner because the owner hides its light as well.
        var windows = group.Cast<Glass>().Concat(group.Select(p=>p.Light).OfType<LightWindow>()
            .Where(w=>w.Visible)).ToArray();
        try
        {
            spell = new SpellStage(area, field, homes, trial, windows);
            // Present a matching frame before withdrawing the small windows.
            spell.Show();
            spell.Present();
            pausedWindows = windows;
            foreach (var f in pausedWindows) f.Hide();
            if (visitorPanel is {Visible:true}) visitorPanel.RaiseWithoutActivation();
            if (console.Visible) console.RaiseWithoutActivation();
            beatRemainder = 0;
            spellLast = last = watch.Elapsed.TotalSeconds;
            displayWarning = null;
            return true;
        }
        catch (System.Runtime.InteropServices.ExternalException e)
        {
            // The first frame never opened. Keep the last real score and
            // do not consume the visitor's cast, the encounter or a trial.
            DisplayFailure(e, opening:true);
            return false;
        }
        catch
        {
            RestoreDaily();
            throw;
        }
    }

    void DisplayFailure(System.Runtime.InteropServices.ExternalException error, bool opening)
    {
        // DIB creation or UpdateLayeredWindow can fail on desktop changes.
        // Do not retry on every tick with all the ordinary windows hidden.
        if (opening) RestoreDaily();
        DisablePlay();
        int code = error is System.ComponentModel.Win32Exception win ? win.NativeErrorCode : error.ErrorCode;
        displayWarning = $"弹幕层显示失败（{code}），已恢复桌面。显示器就绪后可重新试放或输入 play start。";
    }

    void AdvanceSpell(double dt)
    {
        if (spell == null) return;
        beatRemainder += dt;
        if (beatRemainder < .1 - 1e-9) return;
        if (Screen.FromRectangle(spell.Area).WorkingArea != spell.Area) { EndSpell(); return; }
        do
        {
            beatRemainder -= .1;
            spell.Field.Step();
            if (spell.Field.Done) { FinishPerformance(); return; }
        } while (beatRemainder >= .1 - 1e-9);
        try { spell.Present(); }
        catch (System.Runtime.InteropServices.ExternalException e) { DisplayFailure(e, opening:false); }
    }

    // A chapter passes its unlabelled text to the finale. Prefix only the
    // stored entry so both parts share a single trial / automatic heading.
    string? EndSpell()
    {
        if (spell == null) return null;
        var field = spell.Field;
        bool trial = TryingCard;
        string report = $"{PlayTitle(field)} · {(field.Scored ? "完场" : "提前收场")}\n" + Score(field);
        if(spell.Prelude is string earlier) report=earlier+"\n\n"+report;
        if (trial) trialReport = "上次试放 · " + report;
        else { lastRound = "上局 · " + report; trialReport = null; }
        RestoreDaily();
        if (playEnabled && !trial) nextSpell = now + 10 + 36 * spellRandom.NextDouble();
        return report;
    }

    void RestoreDaily()
    {
        if (spell == null) return;
        // Paint restored windows synchronously while the last matching
        // stage frame still covers them. This also handles early cancellation.
        var old = spell;
        spell = null;
        try
        {
            foreach (var f in pausedWindows)
            {
                if (f.IsDisposed) continue;
                if (!f.Visible) f.Show();
                f.Refresh();
            }
        }
        finally
        {
            pausedWindows = [];
            old.Dispose();
        }
        // A supporting window may have moved during play. Re-scan before
        // the first normal simulation tick, without advancing the daily clock.
        scanTime = 0;
        last = watch.Elapsed.TotalSeconds;
    }
}

// One non-activating, click-through canvas for the whole round. Neither the
// daily state machines nor the users' windows move to the play positions.
internal sealed class SpellStage : PassiveWindow
{
    internal bool Trial { get; }
    internal string? Prelude;
    internal PlayField Field { get; }
    internal Rectangle Area { get; }
    readonly IReadOnlyDictionary<int, PointF> homes;
    readonly Glass[] daily;
    const int TravelBack = 12;
    internal bool AtHome => Field.Tick==0 || Field.Tick>=Field.ReturnTick+TravelBack;
    SpellSurface? surface;

    internal SpellStage(Rectangle area, PlayField field, IReadOnlyDictionary<int, PointF> homes, bool trial, Glass[] daily)
    {
        Area = Bounds = area;
        Field = field;
        Trial = trial;
        this.homes = homes;
        this.daily = daily;
    }
    protected override CreateParams CreateParams
    {
        get { var p = base.CreateParams; p.ExStyle |= 0x00080020; return p; } // layered, pass through
    }
    internal void Present()
    {
        if (!Visible) return;
        if (AtHome) { PresentHomes(); return; }
        surface ??= new SpellSurface(Area.Size);
        var g=surface.Canvas;
        g.Clear(Color.Transparent);
        DrawRound(g,Field,Area.Size,homes);
        surface.Show(Handle,Area);
    }
    internal void DrawHomes(Graphics g)
    {
        g.Clear(Color.Transparent);
        foreach (var window in daily) window.PaintLayer(g,Area);
    }
    internal void PresentHomes()
    {
        surface ??= new SpellSurface(Area.Size);
        DrawHomes(surface.Canvas);
        surface.Show(Handle,Area);
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) { surface?.Dispose(); surface=null; }
        base.Dispose(disposing);
    }

    internal static void DrawRound(Graphics g, PlayField field, Size size, IReadOnlyDictionary<int, PointF>? homes = null)
    {
        PlayArt.Draw(g, field, size.Width, size.Height);
        if(field.IsWave && WaveArt.Aftermath(g,field,size))return;
        int t = field.Tick, after = t - field.ReturnTick;
        int who = field.CasterId;
        if (field.Card.Figure==Figure.Copies && !field.Entering && !field.Scored)
            for(int i=1;i<=3;i++)
            {
                var clone=field.Mirror(i);
                PaintActor(g,who,new(clone.X,clone.Y),Pose.Cruise,t+i*2,i==2);
            }
        Pose cast = who switch
        {
            4 or 8 => Pose.Skill,
            10 => Pose.Trick,
            _ => Pose.Special
        };
        // Flandre's everyday Flourish hangs upside down. Declare upright.
        Pose declaration = who==10 ? Pose.Treasure : Pose.Flourish;
        Pose lead = field.Entering || field.CasterMoving ? Pose.Cruise : t<PlayField.Release ? declaration : cast;
        if(!field.IsWave)Actor(who, field.Caster, lead, t, field.Leftward,field.CasterResult,0);
        foreach (var r in field.Runners)
        {
            var v = r.Velocity;
            bool moving = Math.Abs(v.X) + Math.Abs(v.Y) > .1f;
            if (r.Resting)
            {
                var (reaction,age,dim) = HitPose(r.HitAge);
                PaintActor(g,r.Id,r.Center,reaction,age,r.FaceLeft,dim);
                continue;
            }
            bool finish=field.IsNight && field.NightBroken && field.NightLead==r.Id &&
                field.LocalBeat-field.CurrentWave.Beats is >=0 and <7;
            var pose=finish || field.FiringNow(r.Id) ? Pose.Special : moving ? Pose.Cruise :
                field.IsWave && field.CurrentWave.Kind==WaveKind.Meteor && r.Id==88 ? Pose.Think : Pose.Hover;
            Actor(r.Id, r.Center, pose, moving ? t : t+r.Id%17,
                r.FaceLeft, r.Result, r.ReactionDelay);
        }
        PlayArt.Announce(g, field, size.Width, size.Height);

        // Move only guests who need clearance, then step everyone back to
        // their exact original locations after hit detection has stopped.
        void Actor(int id, PointF center, Pose pose, int age, bool left,RoundMood result,int delay)
        {
            if (field.Scored)
            {
                int elapsed=t-field.ResultTick-delay;
                (pose,age)=ResultPose(result,elapsed);
                if (pose is Pose.Cheer or Pose.Winded)
                {
                    int cel=Animations.Frame(pose,age/10d,id);
                    int lift=Gestures.RoundLift(id,pose,cel);
                    center.Y=Math.Clamp(center.Y+lift,44,size.Height-44);
                }
            }
            if (homes != null && ((id!=who && t < 7) || after >= 0))
            {
                var home = homes[id];
                float dx = home.X - center.X, dy = home.Y - center.Y;
                float fraction = t < 7 ? (7-t)/7f : Math.Min(1, after/(float)TravelBack);
                center = new(center.X + dx*fraction, center.Y + dy*fraction);
                if (dx*dx + dy*dy > 12*12 && after < TravelBack)
                {
                    pose = Pose.Cruise;
                    if (Math.Abs(dx)>2) left = t < 7 ? dx>0 : dx<0;
                }
            }
            PaintActor(g, id, center, pose, age, left);
        }
    }
    internal static (Pose pose,int age) ResultPose(RoundMood result,int elapsed)
    {
        if(elapsed<0 || elapsed>=PlayField.ReactionBeats) return (Pose.Hover,0);
        return result switch
        {
            RoundMood.Cheer => (Pose.Cheer,elapsed),
            RoundMood.Winded => (Pose.Winded,elapsed),
            RoundMood.Recover when elapsed<6 => (Pose.Recover,elapsed),
            _ => (Pose.Hover,Math.Max(0,elapsed-6))
        };
    }
    internal static (Pose pose,int age,bool dim) HitPose(int beat)
    {
        if (beat<PlayRunner.FlashBeats) return (Pose.Shock,beat,beat is 0 or 2);
        // Condense the character's two breaths into nine hand-drawn holds.
        // No round-end lift here: both the body anchor and hit point stay put.
        ReadOnlySpan<int> breath = [2,4,8,10,14,16,18,20,22];
        return (Pose.Winded,breath[beat-PlayRunner.FlashBeats],false);
    }
    internal static void PaintActor(Graphics g, int id, PointF center, Pose pose, int age, bool left, bool dim=false)
    {
        var frame = Sprites.Frame(id, pose, Animations.Frame(pose, age / 10d, id), left);
        int x = 2 * (int)Math.Round(center.X / 2), y = 2 * (int)Math.Round(center.Y / 2);
        Point offset = new(x-frame.Width/2,y-frame.Height/2);
        if (!dim) { Glass.PaintPixels(g,frame,offset); return; }
        // Change only this sprite's alpha. Shared cels and the transparent
        // desktop, including enemies and shots behind the visitor, stay intact.
        using var tint = new ImageAttributes();
        tint.SetColorMatrix(new ColorMatrix { Matrix33=.36f });
        g.DrawImage(frame,new Rectangle(offset,frame.Size),0,0,frame.Width,frame.Height,GraphicsUnit.Pixel,tint);
    }
}
