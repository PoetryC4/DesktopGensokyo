using System.Drawing.Imaging;
using System.Runtime.InteropServices;

sealed partial class Colony
{
    [DllImport("user32")] static extern nint WindowFromPoint(Point point);

    internal static int TestPlay(bool samples)
    {
        var log = new List<string>();
        var world = new Colony(); // In-memory gazette, never reads or writes the user's archive.
        try
        {
            world.CheckPlay((passed, text) =>
            {
                if (!passed) throw new InvalidOperationException(text);
                log.Add("PASS " + text);
            }, samples);
            return 0;
        }
        catch (Exception e) { log.Add(e.ToString()); return 1; }
        finally { world.ExitThread(); File.WriteAllLines("play-checks.log", log); }
    }

    static IEnumerable<Control> Contents(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var c in Contents(child)) yield return c;
        }
    }

    [DllImport("user32", EntryPoint="SendMessageW")]
    static extern nint SendChar(nint window, uint message, nint character, nint data);

    void CheckConsoleFocus(Action<bool,string> check)
    {
        ToggleConsole();
        var input=Contents(console).OfType<TextBox>().Single();
        int losses=0;
        void Lost(object? sender,EventArgs e) => losses++;
        input.LostFocus+=Lost;
        try
        {
            input.Text="play cast 狐";
            input.Select(input.TextLength-1,0);
            bool Typing() => losses==0 && input.Focused;
            check(Typing(),"console shortcut focuses the command line");
            using(var p=new Pet(1))
            {
                var area=Screen.PrimaryScreen!.WorkingArea;
                p.Spawn([],new(area.Left+area.Width/2,area.Top+area.Height/2));
                p.Show();
                p.RaiseWithoutActivation();
                check(p.Light is {Visible:true} && Typing() && input.SelectionStart==10,
                    "arrival, owned light and scenery reorder preserve the insertion point");
                // WM_CHAR to this test's focused edit only. No system-wide keystrokes.
                SendChar(input.Handle,0x102,'纯',1);
                check(input.Text=="play cast 纯狐","continue typing mid-command after arrival");
                for(int i=0;i<14;i++) p.UpdatePet([],i*.1,.1,false,true,null);
                input.Select(10,2);
                p.F.Depart();
                for(int i=0;i<3;i++) p.UpdatePet([],i*.1,.1,false,true,null);
                check(p.Light is {Visible:true} && Typing(),"departure light does not interrupt typing");
            }
            check(Typing() && input.SelectedText=="纯狐","disposing a departing guest preserves the selection");
            Execute("play cast 芙兰 495");
            check(spell is {Visible:true} && Typing(),"opening a spell stage never blurs the edit");
            Execute("play cancel");
            check(spell==null && Typing() && input.SelectedText=="纯狐","restoring desktop windows keeps focus");
            // A visible console may be in the background by the user's choice.
            using var other=new Form { ShowInTaskbar=false, Size=new(96,64) };
            var editor=new TextBox();
            other.Controls.Add(editor);
            other.Show();
            editor.Focus();
            Execute("play cast 芙兰 495");
            check(spell is {Visible:true} && editor.Focused,"raising a visible console does not take focus back");
            Execute("play cancel");
            check(editor.Focused,"guest restoration respects another editor");
        }
        finally
        {
            input.LostFocus-=Lost;
            input.Clear();
            console.Hide();
        }
    }

    // The desk is fixed to one guest. Trial-only performers must never
    // take a slot or consume that guest's next spontaneous cast.
    void CheckCastCommand(Action<bool,string> check)
    {
        var guest = pets.Single();
        var home = (guest.Bounds, guest.F.State, guest.Remaining, now);
        var history = lastCard.ToArray();
        var schedule = (spellCount, previousCaster, nextSpell, lastRound);
        bool Restored() => spell==null && !playEnabled && limit==1 && fixedCast is [0] &&
            pets.Count==1 && pets[0]==guest && guest.Visible && guest.CanStartSpell &&
            (guest.Bounds, guest.F.State, guest.Remaining, now)==home &&
            (spellCount, previousCaster, nextSpell, lastRound)==schedule && lastCard.SequenceEqual(history);

        check(Roster.Ids.All(id => SpellBook.For(id).All(c =>
                SpellBook.Matches(id,c.Name) is [var match] && match == c)) &&
            SpellBook.All.All(c => SpellBook.Matches(SpellBook.Satori,c.Name) is [var memory]
                && memory.Figure == c.Figure && memory.RecalledFrom == c.Owner),
            "all card titles round-trip through original decks, sisters and Satori");
        check(SpellBook.Matches(10,"４９５") is [{Figure:Figure.Ripples}] &&
            SpellBook.Matches(88,"冻星") is [{Figure:Figure.ShiveringStar}] &&
            SpellBook.Matches(SpellBook.Satori,"冻星") is [{Figure:Figure.ShiveringStar,RecalledFrom:88}] &&
            SpellBook.Matches(13,"白符") is [{Figure:Figure.WhiteDolls}] &&
            SpellBook.Matches(88,"杀意百合") is [{Figure:Figure.KillingLily}] &&
            SpellBook.Matches(21,"境界").Length > 1 && SpellBook.Matches(1,"「」").Length == 0,
            "cast accepts IME digits and shorthand without turning punctuation into a random draw");
        Execute("play cast 芙兰");
        var random = spell ?? throw new InvalidOperationException("play cast 芙兰");
        check(random.Visible && random.Field.CasterId==10 &&
            SpellBook.For(10).Contains(random.Field.Card) && random.Field.Runners.Any(r=>r.Id==guest.Id)
            && !playEnabled && pets.Count==1, "cast draws from an absent owner's deck without enabling play");
        Execute("play cast 芙兰 495");
        var queued = spell!;
        check(random.IsDisposed && queued.Field.Card is { Owner:10, Figure:Figure.Ripples }
            && Execute("play status").Contains(queued.Field.CardName), "cast 495 replaces the trial and reports the selected card");
        foreach (string input in new[]{"play cast", "play cast 未知角色", "play cast 大妖精",
            "play cast 魔理沙 火花", "play cast 魔理沙 极限火花", "play cast 觉 极限火花", "play cast 芙兰 杀人玩偶"})
        {
            Execute(input);
            check(spell==queued && !queued.IsDisposed, $"invalid or ambiguous cast leaves the trial intact · {input}");
        }
        Execute("play cast 魔理沙 超究极火花");
        check(queued.IsDisposed && spell?.Field.Card is { Owner:1, Figure:Figure.FinalSpark },
            "named spark resolves to Marisa's sweeping beam");
        Execute("play cast 神奈子 风神之神德");
        check(spell?.Field.Card is { Owner:42, Figure:Figure.DivineWind, Tier:"Lunatic" },
            "Kanako casts Mountain of Faith from console");
        Execute("play cast 觉 风神之神德");
        check(spell?.Field.Card is { Owner:SpellBook.Satori, Figure:Figure.DivineWind, RecalledFrom:42 },
            "Satori recalls Kanako's new card");
        Execute("play cast 觉 杀意的百合");
        check(spell?.Field.Card is { Owner:SpellBook.Satori, Figure:Figure.KillingLily, RecalledFrom:88 },
            "named recall keeps Satori as caster and Junko as source");
        Execute("玩闹 试放 紫 波与粒的境界");
        check(spell?.Field.Card is { Owner:21, Figure:Figure.Wave, RecalledFrom:null },
            "Chinese cast selects Yukari's original");
        Execute("play cast 幽幽子 「反魂蝶 -八分咲-」");
        check(spell?.Field.Card is { Owner:19, Figure:Figure.Resurrection }, "cast accepts a card name with spaces");
        OpenVisitors(true);
        var finish = Contents(visitorPanel!).OfType<Button>().Single(b=>b.Visible && b.Text=="结束试放");
        finish.PerformClick();
        visitorPanel!.Hide();
        check(Restored(), "panel closes only the trial and restores the original guest, history and schedule");

        Execute("play cast 灵梦");
        var first = spell ?? throw new InvalidOperationException("play cast 灵梦");
        check(first.Field.CasterId==guest.Id && first.Field.Runners.Count>0 &&
            first.Field.Runners.All(r=>r.Id!=guest.Id) && pets.Count==1, "solo trial borrows a dodger only on stage");
        AdvanceSpell(first.Field.Duration*.1);
        check(first.IsDisposed && Restored() && Execute("play status").Contains(first.Field.CardName),
            "natural trial ending reports separately and restores solo mode without spending the visit");
        Execute("play cast 灵梦");
        check(spell?.Field.CasterId==guest.Id, "same guest can repeat a trial immediately");
        ToggleSpells();
        check(Restored(), "play shortcut dismisses a standalone trial without enabling automatic mode");
    }

    void CheckPlay(Action<bool,string> check, bool samples)
    {
        var date = new DateTime(2026, 12, 20, 12, 0, 0);
        void Run(int n)
        {
            for (int i=0; i<n; i++) { Advance(.1,date); date=date.AddSeconds(.1); }
        }
        void Until(Func<bool> ready, int n = 440)
        {
            while (!ready() && --n > 0) Run(1);
            if (!ready()) throw new Exception(Execute("status"));
        }
        check(Sprites.LoadedBodies < 100 && pets.Any(p=>p.Visible), "first visitor visible without scanning the roster");
        DisableVillage();
        modeDraw=new FixedEventDraw(0); // Pin existing spell-only scenarios.
        console.CheckCompletions(check,samples);
        foreach(var pose in new[]{Pose.Winded,Pose.Cheer})
        {
            check(Animations.Info(pose).Beats.Length==PlayField.ReactionBeats &&
                Roster.Ids.All(id=>Sprites.CelCount(id,pose)==7 && Gestures.RoundLift(id,pose,0)==0 &&
                    Gestures.RoundLift(id,pose,6)==0),$"all visitors have seven anchored {pose} frames");
            var result=pose==Pose.Cheer ? RoundMood.Cheer : RoundMood.Winded;
            for(int delay=0;delay<=PlayField.MaxDelay;delay++)
            {
                var beats=Enumerable.Range(0,PlayField.ReactionBeats+PlayField.MaxDelay)
                    .Select(t=>SpellStage.ResultPose(result,t-delay));
                check(beats.Where(b=>b.pose==pose).Select(b=>b.age).SequenceEqual(Enumerable.Range(0,PlayField.ReactionBeats)),
                    $"{pose} finishes before return with delay {delay}");
            }
        }
        check(Execute("play list").Split('\n').Length==SpellBook.All.Length+1 &&
            SpellBook.All.All(c=>c.Owner>=0 && c.Owner<Roster.Count && c.Name.Contains('「') && c.Palette.Length>=4)
            && Roster.Ids.All(id=>SpellBook.For(id).All(c=>c.Owner==id))
            && Execute("play list 觉").Split('\n').Length==SpellBook.All.Length
            && Execute("play list 觉").Contains("想起「杀意的百合」")
            && Execute("play list 纯狐").Contains("弹幕 43.1 秒")
            && Execute("play list 梅露兰").Contains("幽冥河畔")
            && Execute("play list 紫").Contains("波与粒的境界")
            && Execute("play list 大妖精").Contains("暂无符卡"), "spellbook, recall pool and shared guest list");
        var area = new Rectangle(0,0,1920,1040);
        int Edges(bool normal)
        {
            var dice = new Random(106);
            return Enumerable.Range(0,5000).Count(_=>Arrivals.Margin(area,
                Arrivals.Pick(area,[],dice,normal))<=Arrivals.Band(area));
        }
        int daily=Edges(true), roam=Edges(false);
        check(daily>4200 && roam is >1300 and <2200, $"edge arrivals default {daily}/5000 vs play {roam}/5000");
        foreach (string command in new[]{"play", "玩闹", "play list", "play status", "play stop", "play start 橙", "play start 纯狐 extra", "play start 495"})
            Execute(command);
        Run(500);
        check(!playEnabled && spell == null && lastRound==null, "no implicit start in daily schedule, help or invalid requests");
        Execute("hide");
        ShowVisitorsOnLaunch();
        check(visitorPanel is { Visible: true } && !timer.Enabled, "second launch opens visitors while hidden");
        visitorPanel!.Hide();
        Execute("play start");
        check(!playEnabled && spell == null, "cannot start while hidden");
        Execute("play cast 芙兰 495");
        check(!playEnabled && spell == null, "cannot cast while hidden");
        Execute("show");
        Execute("panel");
        var panel = visitorPanel!;
        Button Button(string name) => Contents(panel).OfType<Button>().Single(b => b.Visible && b.Text == name);
        void Click(string name) => Button(name).PerformClick();
        void Snapshot(string key)
        {
            if (!samples) return;
            using var image = new Bitmap(panel.Width, panel.Height);
            panel.DrawToBitmap(image, panel.ClientRectangle);
            image.Save(key+".png", ImageFormat.Png);
        }
        check(panel.Visible && Screen.FromControl(panel).WorkingArea.Contains(panel.Bounds), "panel fits work area");
        Snapshot("visitors");
        var search = Contents(panel).OfType<TextBox>().Single();
        search.Text = "chunhu";
        Click("纯狐");
        check(invited == 88 || pets.Any(p=>p.Id==88 && !p.Leaving), "pinyin and summon");
        Click("双人搭戏");
        search.Text = "marisa"; Click("雾雨魔理沙");
        search.Text = "灵梦"; Click("博丽灵梦");
        check(request != null && request.Order().SequenceEqual(new[]{0,1}), "pair across searches");
        Click("点播剧目"); Snapshot("shows");
        Click("八云一家");
        check(request?.Length == 3, "program menu");
        Click("桌面设置"); Snapshot("settings");
        Click("下雨"); check(climate.ManualWeather==Pose.Rain, "weather selection");
        Click("自动"); check(climate.ManualWeather==null, "random weather");
        Click("安静"); check(limit == 3, "quiet mode");
        Click("1 人"); Execute("solo"); Until(()=>pets.Count==1 && pets[0].Id==0 && pets[0].Idle);
        ToggleSpells();
        check(spell == null && !playEnabled && panel.Visible &&
            !Contents(panel).OfType<Button>().Any(b=>b.Visible && Roster.Names.Contains(b.Text)), "shortcut only browses, no caster choices");
        Click("开启玩闹");
        Run(130);
        check(playEnabled && !panel.Visible && spell==null && pets.Single().Id==0 && limit==1 && spellCount==0,
            "solo waits, no temporary guests");
        ToggleSpells();
        check(!playEnabled && limit==1, "shortcut also disables during quiet intervals");
        CheckEncounters(check,samples);
        CheckConsoleFocus(check);
        CheckCastCommand(check);

        Execute("limit 6");
        int[] invitedCast = [2,3,6,9,12,21];
        Group(invitedCast,true);
        Until(()=>pets.Count==6 && pets.All(p=>p.Idle && invitedCast.Contains(p.Id)));
        CheckRandomEncounters(check);
        ToggleSpells();
        Snapshot("cards");
        Click("开启玩闹");
        check(playEnabled && spell==null && !panel.Visible && nextSpell-now is >=2 and <=7,
            "enable once, no immediate stage");
        int ZoneSamples()
        {
            var screen=Screen.PrimaryScreen!.WorkingArea;
            return Enumerable.Range(0,600).Count(_=>Arrivals.Margin(screen,Spot(7,null))<=Arrivals.Band(screen));
        }
        int loose = ZoneSamples();
        Until(()=>spell!=null,100);
        var stage = spell!;
        var first = stage.Field;
        byte[] HomePixels()
        {
            using var canvas=new Bitmap(stage.Area.Width,stage.Area.Height,PixelFormat.Format32bppPArgb);
            using(var paint=Graphics.FromImage(canvas)) stage.DrawHomes(paint);
            using var data=new MemoryStream();
            canvas.Save(data,ImageFormat.Png);
            return data.ToArray();
        }
        var originalCels=HomePixels();
        check(stage.AtHome && originalCels.Length>2000,"first frame uses cached daily layers");
        var entry = pets.Select(p=>(p.Id,p.Location,p.Remaining,p.F.State)).ToArray();
        double start = now;
        var lead = pets.Single(p=>p.Id==first.CasterId);
        check(SpellBook.CanCast(first.CasterId) && first.Runners.Count==5 && pets.All(p=>!p.Visible)
            && first.Runners.Select(r=>r.Id).Append(first.CasterId).Order().SequenceEqual(invitedCast.Order()), "guests without a card dodge, only owners cast");
        check(Math.Abs(first.Caster.X+stage.Left-lead.Left-36)<2 &&
            Math.Abs(first.Caster.Y+stage.Top-lead.Top-44)<2, "uses current desktop position");
        stage.Update();
        var center = stage.PointToScreen(Point.Round(first.Caster));
        check(stage.Bounds == stage.Area && WindowFromPoint(center) != stage.Handle, "active work area and mouse passthrough");
        Execute("play start"); Execute("play start 495");
        Execute("play cast 芙兰 495");
        check(spell==stage && !stage.IsDisposed && spellCount==1, "trial cannot interrupt an automatic volley");
        Run(12);
        check(!stage.AtHome && first.Caster==first.StartPost && first.Caster.Y>=158 && first.Bullets.Count==0,
            "caster reaches the spell’s first firing post before declaration");
        Run(70);
        OpenVisitors();
        Snapshot("playing");
        check(Button("关闭玩闹").Enabled && Execute("play status").Contains(first.CardName), "panel shows current spell");
        panel.Hide();
        Run(first.ResultTick-first.Tick-1);
        check(!first.Scored && first.CasterResult==RoundMood.None && first.Runners.All(r=>r.Result==RoundMood.None),
            "no early celebration during dispersal");
        Run(1);
        check(first.Scored && first.CasterResult==RoundMood.Winded &&
            first.Runners.All(r=>(r.Hits==0)==(r.Result==RoundMood.Cheer)) &&
            Execute("play status").Contains("收招歇息"), "caster rests and only perfect dodges celebrate");
        Run(first.Duration-first.Tick-3);
        check(stage.AtHome && HomePixels().SequenceEqual(originalCels),"land directly on original cels and effects, without an interposed hover");
        Run(2);
        check(spell==stage && first.Tick==first.Duration-1 && now==start && spellCount==1, "no second cast within a volley");
        Run(1);
        check(playEnabled && spell==null && stage.IsDisposed && pets.All(p=>p.Visible) &&
            entry.SequenceEqual(pets.Select(p=>(p.Id,p.Location,p.Remaining,p.F.State))) &&
            nextSpell-now is >=10 and <=46 && Execute("play status").Contains("完场"),
            "end restores all visitors and schedules next cast");
        Run(60);
        check(now>start+5 && spell==null && playEnabled,"daily clock advances while armed");
        Until(()=>spell!=null,550);
        check(spellCount==2 && spell!.Field.CasterId!=first.CasterId,"second spontaneous caster, no repeat");
        int secondCaster=spell!.Field.CasterId;
        check(spell.Field.Runners.Any(r=>r.Id==first.CasterId),"used casters still dodge");
        ToggleSpells();
        check(!playEnabled && spell==null && Execute("play status").Contains("提前收场") &&
            !Execute("play status").Contains("无伤庆祝") && !Execute("play status").Contains("收招歇息"), "instant mode exit during volley");
        int biased = ZoneSamples();
        check(biased > loose + 80, $"Colony restores edge preference {loose} to {biased} of 600");
        Run(600);
        check(spellCount==2 && spell==null && !playEnabled,"no reactivation after explicit stop");
        Execute("玩闹 开启");
        Execute("hide");
        check(spell==null && playEnabled && !timer.Enabled && pets.All(p=>!p.Visible), "hide pauses the enabled mode");
        Execute("show");
        Until(()=>spell!=null);
        check(spell!.Field.CasterId!=secondCaster && spell.Field.CasterId!=first.CasterId,
            "a completed and an interrupted spell both stay spent across a mode restart");
        OpenVisitors();
        Click("关闭玩闹");
        check(!playEnabled && spell==null && Button("上局战报").Enabled, "stop control and score");
        panel.Hide();

        Group([3,6],true);
        Until(()=>pets.Count==2 && pets.All(p=>p.Id is 3 or 6 && p.Idle));
        Execute("play start");
        Run(115);
        check(playEnabled && spellCount==0 && spell==null && pets.Count==2,
            "two non-casters continue their day without a substitute");
        Group([3,21],true);
        Until(()=>spell!=null);
        var cardOne=spell!.Field.Card;
        var original=pets.Single(p=>p.Id==21);
        Run(spell.Field.Duration+560);
        check(spell==null && spellCount==1 && cardOne.Owner==21 && ReadyCasters==0 &&
            original.HasCastThisVisit && Execute("play status").Contains("尚可出招 0 人"),
            "one spell per visit even with multiple cards");
        var pending = nextSpell;
        var dailyReport = lastRound;
        var alternate = SpellBook.For(21).First(c=>c!=cardOne);
        Execute("play cast 紫 " + alternate.Name);
        check(playEnabled && spell is { } trial && trial.Field.Card==alternate && trial.Field.Runners.Single().Id==3,
            "a spent caster can rehearse a different card with her current partner");
        Execute("play cancel");
        check(playEnabled && spell==null && spellCount==1 && nextSpell==pending && previousCaster==21 &&
            lastCard[21]==cardOne && original.HasCastThisVisit && original.Visible && ReadyCasters==0 &&
            lastRound==dailyReport && Execute("play status").Contains(alternate.Name),
            "closing a trial keeps automatic mode, spent visit, card history and deadline");
        Execute("play cast 紫 波与粒的境界");
        Execute("play stop");
        check(!playEnabled && spell==null && lastRound==dailyReport, "play stop closes both trial and automatic mode");
        Execute("recall"); Group([3,21],true);
        Execute("hide"); Execute("show"); Execute("play start");
        Run(120);
        check(spellCount==0 && spell==null && pets.Contains(original) && !original.CanStartSpell,
            "recall, repositioning, hiding and switching play do not refresh a visit");
        Group([3,6],true);
        Until(()=>pets.Count==2 && pets.All(p=>p.Id is 3 or 6 && p.Idle));
        check(original.IsDisposed,"departure closes the old visit");
        Group([3,21],true);
        Until(()=>spell!=null);
        check(spellCount==1 && spell!.Field.CasterId==21 && spell.Field.Card!=cardOne &&
            spell.Field.Runners.Single().Id==3, "a new visit restores eligibility and alternates the card");
        Execute("play stop");

        Execute("limit 6"); Execute("fair demo shrine");
        Until(()=>day is FeastDay {Phase:2,Beat:>=10});
        var banquet = day!;
        Execute("play start");
        nextSpell = now;
        Run(1);
        int beat = banquet.Beat;
        check(spell?.Field.Runners.Count==9 && banquet.Visible, "all ten guests join from their own seats, backdrop remains");
        Run(122); Execute("play stop");
        check(ReferenceEquals(day,banquet) && banquet.Visible && banquet.Beat==beat && Capacity==10 && limit==6,
            "banquet resumes exact beat, retains seats");
        Until(()=>day==null);
        check(Capacity==6 && Active.Count()==6, "banquet completes and releases extra seats");

        var hitSequence=Enumerable.Range(0,PlayRunner.RestBeats).Select(SpellStage.HitPose).ToArray();
        check(hitSequence.Take(3).Select(x=>x.dim).SequenceEqual(new[]{true,false,true}) &&
            hitSequence.Skip(3).All(x=>!x.dim && x.pose==Pose.Winded) &&
            hitSequence.Skip(3).Select(x=>Animations.Frame(x.pose,x.age/10d,0)).Distinct().Count()>=5,
            "two local flashes and a planted double breath");
        using (var strip=new Bitmap(80*hitSequence.Length,192,PixelFormat.Format32bppPArgb))
        {
            using var art=Graphics.FromImage(strip);
            for(int k=0;k<hitSequence.Length;k++)
            {
                var (pose,age,dim)=hitSequence[k];
                for(int id=0;id<2;id++)
                    SpellStage.PaintActor(art,id,new(k*80+40,48+id*96),pose,age,id==1,dim);
            }
            art.Flush();
            int PeakAlpha(int k)
            {
                int alpha=0;
                for(int y=0;y<strip.Height;y++)
                for(int x=k*80;x<(k+1)*80;x++) alpha=Math.Max(alpha,strip.GetPixel(x,y).A);
                return alpha;
            }
            check(PeakAlpha(0) is >70 and <120 && PeakAlpha(1)==255 &&
                PeakAlpha(2) is >70 and <120 && PeakAlpha(3)==255,"only the struck sprite dims, never fully disappears");
            if(samples) strip.Save("recovery.png",ImageFormat.Png);
        }
        using var image = new Bitmap(1152, 684);
        using var g = Graphics.FromImage(image);
        // An exactly horizontal lock has a zero vertical slope. The beam
        // still reaches the edge, with a translucent fringe over the desktop.
        var straight = new PlayField(1152,684,SpellBook.All.Single(c=>c.Figure==Figure.FinalSpark),
            [6],105,new PointF(150,140),[new PointF(980,171)]);
        while (straight.Tick<PlayField.Release+53) straight.Step();
        straight.Runners[0].Pos=new(980,straight.Caster.Y);
        while (straight.Tick<PlayField.Release+77) straight.Step();
        g.Clear(Color.Transparent);
        PlayArt.Draw(g,straight,image.Width,image.Height);
        g.Flush();
        var beam=straight.Beams.Single();
        int axis=(int)MathF.Round(beam.Origin.Y);
        check(beam.Angle==0 && image.GetPixel(1148,axis).A>230 &&
            Enumerable.Range(axis+(int)beam.Radius,28).Any(y=>image.GetPixel(1148,y).A is >0 and <230) &&
            image.GetPixel(50,600).A==0, "horizontal laser core, translucent edge and clear background");
        var index = new List<object>();
        var variants = new List<object>();
        PlayArt.CheckLighting(check);
        if(samples)
        {
            PlayArt.WriteShotAtlas();
            Directory.CreateDirectory("transparent");
        }
        foreach (var card in SpellBook.All.Concat(SpellBook.For(SpellBook.Satori))
            .Concat(SpellBook.For(16)).Concat(SpellBook.For(17)))
        {
            int id=card.Owner;
            bool variant = card.RecalledFrom.HasValue || id is 16 or 17;
            string sampleId = (variant ? $"Guest{id}-" : "")+card.Figure;
            int[] cast = new[]{0,1,10,8,19,88}.Where(k=>k!=id).Take(5).ToArray();
            var round = new PlayField(image.Width, image.Height, card, cast, 104, new PointF(115,490),
                [new(102,175),new(259,512),new(532,393),new(890,563),new(1002,207)]);
            int peak = 0;
            bool aimed=false, shared=false;
            var track=new List<int[]>();
            int[] ticks=card.Figure switch
            {
                Figure.DivineWind => [19,58,69,85],
                Figure.FinalSpark => [19,64,109,246],
                Figure.Moonlight => [19,36,46,55],
                Figure.RisingGame => [19,38,48,89],
                Figure.DollKnives => [19,43,51,62],
                Figure.RoyalFlare => [19,47,92,138],
                Figure.Selene => [19,45,106,155],
                Figure.Recitation => [19,58,146,233],
                Figure.Resurrection => [19,52,276,677],
                Figure.Ripples => [19,61,269,472],
                Figure.Copies => [19,75,110,276],
                Figure.Hell => [19,86,279,421],
                Figure.KillingLily => [19,35,49,122],
                Figure.ShiveringStar => [19,45,68,215],
                Figure.Steps => [19,63,80,159],
                Figure.Freeze => [19,55,81,102],
                Figure.WhiteDolls => [19,41,49,91],
                Figure.KarmicSlash => [19,69,94,104],
                Figure.FireflyNight => [19,47,62,119],
                Figure.DoubleSpark => [19,51,104,146],
                Figure.LifeAndDeath => [19,141,330,537],
                Figure.DanmakuBarrier => [19,95,385,646],
                Figure.RadiantWorld => [19,60,178,249],
                Figure.TanukiChanges => [19,93,391,615],
                Figure.September => [19,49,72,128],
                Figure.PoisonMurder => [19,51,76,124],
                Figure.FullMoonHowl => [19,46,60,142],
                Figure.HarvestPromise => [19,41,55,100],
                Figure.GreatBellFire => [19,48,60,123],
                Figure.RunawayFusion => [19,53,76,139],
                Figure.LunarImpact => [19,55,225,375],
                Figure.SevenIssun => [19,74,185,289],
                Figure.Banquet => [19,71,142,211],
                Figure.ChargedYahoo => [19,59,84,128],
                Figure.SubterraneanRose => [19,107,438,672],
                Figure.HeianDream => [19,117,322,510],
                Figure.Yorimasa => [19,92,288,480],
                Figure.Fox => [19,74,112,154],
                _ => [19, PlayField.Release+round.AttackTicks/4, PlayField.Release+round.AttackTicks/2,
                    PlayField.Release+round.AttackTicks*9/10]
            };
            if (!ticks.SequenceEqual(ticks.Distinct().Order()) || ticks[^1]>=round.ClearTick)
                throw new Exception("invalid sample schedule "+card.Name);
            while (!round.Done)
            {
                round.Step();
                if(samples && round.Tick>=PlayField.Release && round.Tick<PlayField.Release+round.AttackTicks)
                    track.Add([(int)Math.Round(round.Caster.X),(int)Math.Round(round.Caster.Y)]);
                if (!aimed) aimed=round.Bullets.Any(b=>b.TargetId>=0) || round.Beams.Any(b=>b.TargetId>=0);
                if (!shared) shared=round.Bullets.Any(b=>b.TargetId<0);
                peak = Math.Max(peak,round.Bullets.Count);
                if (round.Tick<PlayField.Release && round.Bullets.Count>0) throw new Exception("early shot "+card.Name);
                bool preview=ticks.Contains(round.Tick);
                if (round.Tick==10 || (round.Tick-round.ResultTick) is 5 or 12 or 25 or 32 || preview)
                {
                    g.Clear(Color.Transparent);
                    SpellStage.DrawRound(g,round,image.Size);
                    if (id==10 && round.Tick==19)
                    {
                        // Test the actual composite, including the orientation of the cel.
                        g.Flush();
                        var cel=Sprites.Frame(id,Pose.Treasure,Animations.Frame(Pose.Treasure,round.Tick/10d,id),round.Leftward);
                        int cx=2*(int)Math.Round(round.Caster.X/2), cy=2*(int)Math.Round(round.Caster.Y/2);
                        int opaque=0, matched=0;
                        for(int y=-44;y<44;y++)
                        for(int x=-36;x<36;x++)
                        {
                            var pixel=cel.GetPixel(cel.Width/2+x,cel.Height/2+y);
                            if(pixel.A!=255) continue;
                            opaque++;
                            if(pixel.ToArgb()==image.GetPixel(cx+x,cy+y).ToArgb()) matched++;
                        }
                        check(opaque>0 && matched==opaque,"upright crystal declaration "+card.Name);
                    }
                    if (samples && preview)
                    {
                        var name=$"spell-{sampleId}-{round.Tick}.png";
                        image.Save(Path.Combine("transparent",name),ImageFormat.Png);
                        // Keep the portable stills on their original dark background.
                        using var flat=new Bitmap(image.Width,image.Height);
                        using var paper=Graphics.FromImage(flat);
                        paper.Clear(Color.FromArgb(40,48,71));
                        paper.DrawImageUnscaled(image,0,0);
                        flat.Save(name,ImageFormat.Png);
                    }
                }
            }
            check(peak>0 && round.Bullets.Count==0 && round.Marks.Count==0 && round.Beams.Count==0, $"telegraph, volleys and clear {card.Name} peak={peak}");
            if (samples) (variant ? variants : index).Add(new {
                Id=sampleId, card.Name, card.Owner, card.Tier, card.Hint, Ticks=ticks, round.AttackTicks, round.TailTicks, round.Duration, card.RecalledFrom,
                Track=track, StartTick=PlayField.Release, Post=card.Post.ToString(), Targeting=aimed ? (shared ? "混合狙击" : "全狙击") : "无狙击"
            });
        }
        if (samples)
        {
            File.WriteAllText("spell-index.json",System.Text.Json.JsonSerializer.Serialize(index));
            File.WriteAllText("spell-variants.json",System.Text.Json.JsonSerializer.Serialize(variants));
        }
        check(PlayField.ClosestSquared(new(-40,-1),new(35,-1))<=1.01f,"swept collision between two beats");
    }
}

internal static partial class PlayArt
{
    internal static void CheckLighting(Action<bool,string> check)
    {
        using var image=new Bitmap(1152,684,PixelFormat.Format32bppPArgb);
        using var g=Graphics.FromImage(image);
        using var art=new Painter(g);
        foreach(var shape in new[]{Shot.Small,Shot.Medium,Shot.Large,Shot.Bubble,Shot.SunOrb})
        {
            int radius=ShotSizes.Radius(shape);
            var shot=new PlayBullet(new(60,60),new(0,0),shape,0,radius,0,0,0,null,new(1152,684),0,0,-1,0,-1,100);
            g.Clear(Color.Transparent);
            art.Bullet(shot,0,90,Color.FromArgb(255,38,67));
            g.Flush();
            var core=image.GetPixel(60,60);
            var rim=image.GetPixel(60+radius,60);
            var halo=image.GetPixel(62+radius,60);
            check((shape==Shot.Bubble ? core.A is >0 and <200 && rim.G>230 : core.A==255 && core.G>245)
                && halo.A is >0 and <200 && halo.R>halo.G && image.GetPixel(60+2*radius,60).A==0
                && shot.Radius==radius,"projectile light and transparent fringe "+shape);
        }

        foreach(bool moon in new[]{false,true})
        {
            PlayBeam ray=new(new(100,340),0,0,100,5,0,16,0,moon,-1,new(100,340),0,
                float.PositiveInfinity,-1,new(1,0),new(1,0));
            g.Clear(Color.Transparent);
            art.Ray(ray,1152,684,5);g.Flush();
            // At 90% width the first white layer crosses back over the
            // pink/blue glow. Treating the two as nested makes it opaque.
            var shoulder=Enumerable.Range(500,200).Select(x=>image.GetPixel(x,430)).MinBy(c=>c.A);
            check(image.GetPixel(530,340).A>=254 && shoulder.A is >=240 and <=245 &&
                (moon ? shoulder.B>shoulder.R : shoulder.R>shoulder.B) && image.GetPixel(510,478).A==0,
                "composited ray keeps a translucent shoulder and clear edge "+moon);
            g.Clear(Color.Transparent);
            art.Ray(ray with { Age=18 },1152,684,18);g.Flush();
            check(image.GetPixel(530,340).A is >0 and <250 && image.GetPixel(510,406).A==0,
                "last fade contracts the ray on both palettes "+moon);
        }

        var f=new PlayField(1152,684,SpellBook.All.Single(c=>c.Figure==Figure.KillingLily),[],104);
        for(int tick=1;tick<=122;tick++)
        {
            f.Step();
            if(tick is not (40 or 49 or 60 or 122)) continue;
            g.Clear(Color.Transparent);
            art.Lily(f);
            g.Flush();
            var stem=f.Beams[0];
            int x=(int)MathF.Round(stem.Origin.X);
            if(tick==40) check(stem.WidthAt(0)==0 && image.GetPixel(x,626).A<245,"lily hairline is harmless");
            if(tick==49)
                check(image.GetPixel(x,374).G>230 && image.GetPixel(x+21,374).A is >0 and <245,
                    "white lily core and translucent red penumbra");
            if(tick==60) check(stem.WidthAt(0)==0 && image.GetPixel(x+20,374).A<40,"light retracts after pulse");
            if(tick==122)
            {
                int y=(int)MathF.Round(f.Beams.First(b=>b.Length>800 && MathF.Abs(b.Axis.X)>.99f).Origin.Y);
                var white=image.GetPixel(x,y);
                check(white.R>245 && white.G>245 && white.B>245,"crossing beams do not occlude the white core");
            }
        }
    }

    // Render the real projectile masks at double size for the offline guide.
    internal static void WriteShotAtlas()
    {
        string[] names = ["小玉","中玉","大玉","米弹","鳞弹","符札","飞刀","星弹","蝶弹","冰晶","心弹","空心光玉","点弹","花瓣","火焰","光针",
            "白垩人偶","六瓣花","蔷薇","核热","方框","月球","兽形","鸟形","纸人","箭矢","梦环","百合","神德方札","裂冰",
            "焰雷刺","青磷火","墨滴","针梭","生质晶刺","回旋歌印","熔岩块","青龙刃片","星环陨石"];
        var shapes=Enum.GetValues<Shot>();
        if(shapes.Length!=names.Length) throw new InvalidOperationException("Missing shot label");
        int rows=(shapes.Length+5)/6;
        using var image=new Bitmap(1152,(rows+1)*217);
        using var g=Graphics.FromImage(image);
        g.Clear(Rgb(0x121226));
        g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;
        using var art=new Painter(g);
        using var face=new Font("Microsoft YaHei UI",18,FontStyle.Bold,GraphicsUnit.Pixel);
        using var tiny=new Font("Consolas",15,FontStyle.Regular,GraphicsUnit.Pixel);
        using var panel=new SolidBrush(Rgb(0x22223b));
        using var light=new SolidBrush(Paper);
        using var gold=new SolidBrush(Gold);
        using var fmt=new StringFormat{Alignment=StringAlignment.Center};
        int[] tones=[0xff5176,0x837dff,0xf64f85,0x5ddddd,0xfc81b2,0xff5365,0x72caff,
            0xffc553,0xbb9bf2,0x61d1ff,0xff4d8d,0xf5808b,0x798dff,0xff91ba,0xff8138,0x71bede,
            0xacace2,0xea89b6,0x5f77ff,0xff4c47,0x6d82ff,0x998eaf,0x71ffac,0xff6345,0x74c7ec,0xff524a,0x7575ff,0xfa3855,0xf54460,0x39cfff,
            0xff6621,0xacfb29,0xffa852,0xffe4a9,0x55eaff,0xffbd7e,0xff7324,0x39ecba,0xbc8fff];
        for(int i=0;i<shapes.Length;i++)
        {
            int offset=i/6==rows-1?(rows*6-shapes.Length)*96:0;
            int x=offset+192*(i%6),y=217*(i/6);
            g.FillRectangle(panel,x+4,y+4,184,209);
            g.DrawString((i+1).ToString("D2"),tiny,gold,x+12,y+10);
            var s=shapes[i];
            var shot=new PlayBullet(new(0,0),new(1,0),s,0,ShotSizes.Radius(s),0,0,0,null,new(800,540),0,0,-1,0,-1,132);
            var state=g.Save();
            g.TranslateTransform(x+96,y+92);
            g.ScaleTransform(2,2);
            art.Bullet(shot,0,90,Rgb(tones[i]));
            g.Restore(state);
            g.DrawString(names[i],face,light,new PointF(x+96,y+176),fmt);
        }
        var wind=SpellBook.For(42).Single(c=>c.Figure==Figure.DivineWind);
        for(int layer=0;layer<wind.Palette.Length;layer++)
        {
            int x=192*layer,y=rows*217;
            g.FillRectangle(panel,x+4,y+4,184,209);
            var ink=Rgb(wind.Palette[layer]);
            using var color=new SolidBrush(Blend(ink,White,.34f));
            g.DrawString(layer<3?"第一组":"第二组",tiny,light,x+12,y+10);
            for(int j=0;j<4;j++)
            {
                var shot=new PlayBullet(new(x+45+34*j,y+94+Math.Abs(2*j-3)*3),new(1,0),Shot.WindSeal,
                    layer,18,0,0,0,null,new(image.Width,image.Height),0,0,-1,0,-1,132) { SealAngle=(j-1.5f)*.13f };
                art.Bullet(shot,0,90,ink);
            }
            g.DrawString(new[]{"内环","中环","外环"}[layer%3],face,color,new PointF(x+96,y+176),fmt);
        }
        image.Save("ShotAtlas.png",ImageFormat.Png);
    }
}
