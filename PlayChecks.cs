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
        DisableVillage();
        console.CheckCompletions(check,samples);
        foreach(var pose in new[]{Pose.Winded,Pose.Cheer})
        {
            check(Animations.Info(pose).Beats.Length==PlayField.ReactionBeats &&
                Roster.Ids.All(id=>Sprites.CelCount(id,pose)==7 && Gestures.RoundLift(id,pose,0)==0 &&
                    Gestures.RoundLift(id,pose,6)==0),$"all visitors have seven anchored {pose} frames");
            var result=pose==Pose.Cheer ? RoundMood.Cheer : RoundMood.Winded;
            for(int delay=0;delay<=PlayField.MaxDelay;delay++)
            {
                var beats=Enumerable.Range(PlayField.ResultTick,PlayField.ReturnTick-PlayField.ResultTick)
                    .Select(t=>SpellStage.ResultPose(result,t-PlayField.ResultTick-delay));
                check(beats.Where(b=>b.pose==pose).Select(b=>b.age).SequenceEqual(Enumerable.Range(0,PlayField.ReactionBeats)),
                    $"{pose} finishes before return with delay {delay}");
            }
        }
        check(Execute("play list").Split('\n').Length==SpellBook.All.Length &&
            SpellBook.All.All(c=>c.Owner>=0 && c.Owner<Roster.Count && c.Name.Contains('「') && c.Palette.Length>=4)
            && Roster.Ids.All(id=>SpellBook.For(id).Length<=2)
            && Execute("play list 紫").Contains("波与粒的境界")
            && Execute("play list 大妖精").Contains("暂无符卡"), "0-2 researched spells per guest, list filter");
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
        Execute("play start");
        check(!playEnabled && spell == null, "cannot start while hidden");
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

        Execute("limit 6");
        int[] invitedCast = [2,3,6,9,12,21];
        Group(invitedCast,true);
        Until(()=>pets.Count==6 && pets.All(p=>p.Idle && invitedCast.Contains(p.Id)));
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
        Run(12);
        check(first.Caster.X==stage.Width/2f && first.Caster.Y>=158 && first.Bullets.Count==0,
            "caster arrives at centre before declaration");
        Run(70);
        OpenVisitors();
        Snapshot("playing");
        check(Button("关闭玩闹").Enabled && Execute("play status").Contains(first.CardName), "panel shows current spell");
        panel.Hide();
        Run(PlayField.ResultTick-first.Tick-1);
        check(!first.Scored && first.CasterResult==RoundMood.None && first.Runners.All(r=>r.Result==RoundMood.None),
            "no early celebration during dispersal");
        Run(1);
        check(first.Scored && first.CasterResult==RoundMood.Winded &&
            first.Runners.All(r=>(r.Hits==0)==(r.Result==RoundMood.Cheer)) &&
            Execute("play status").Contains("收招歇息"), "caster rests and only perfect dodges celebrate");
        Run(first.Duration-first.Tick-1);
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
            "one spell per visitor even when two cards are available");
        Execute("play stop"); Execute("recall"); Group([3,21],true);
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

        using var image = new Bitmap(1152, 684);
        using var g = Graphics.FromImage(image);
        // An exactly horizontal lock has a zero vertical slope. The beam
        // still reaches the edge, with a translucent fringe over the desktop.
        var straight = new PlayField(1152,684,SpellBook.All.Single(c=>c.Figure==Figure.MasterSpark),
            [6],105,new PointF(150,140),[new PointF(980,171)]);
        while (straight.Tick<PlayField.Release+13) straight.Step();
        g.Clear(Color.Transparent);
        PlayArt.Draw(g,straight,image.Width,image.Height);
        g.Flush();
        check(straight.Beams.Single().Angle==0 && image.GetPixel(1148,171).A>230 &&
            Enumerable.Range(245,28).Any(y=>image.GetPixel(1148,y).A is >0 and <230) &&
            image.GetPixel(50,600).A==0, "horizontal laser core, translucent edge and clear background");
        var index = new List<object>();
        foreach (var card in SpellBook.All)
        {
            int id=card.Owner;
            int[] cast = new[]{0,1,10,8,19,88}.Where(k=>k!=id).Take(5).ToArray();
            var round = new PlayField(image.Width, image.Height, card, cast, 104, new PointF(115,490),
                [new(102,175),new(259,512),new(532,393),new(890,563),new(1002,207)]);
            int peak = 0;
            bool aimed=false, shared=false;
            int[] ticks=card.Figure switch
            {
                Figure.MasterSpark => [19,39,48,69],
                Figure.FinalSpark => [19,45,58,81],
                Figure.Moonlight => [19,36,46,55],
                Figure.DollKnives => [19,43,51,62],
                Figure.RoyalFlare => [19,47,92,138],
                Figure.Selene => [19,45,82,119],
                _ => [19,82,112,138]
            };
            while (!round.Done)
            {
                round.Step();
                if (!aimed) aimed=round.Bullets.Any(b=>b.TargetId>=0) || round.Beams.Any(b=>b.TargetId>=0);
                if (!shared) shared=round.Bullets.Any(b=>b.TargetId<0);
                peak = Math.Max(peak,round.Bullets.Count);
                if (round.Tick<PlayField.Release && round.Bullets.Count>0) throw new Exception("early shot "+card.Name);
                bool preview=ticks.Contains(round.Tick);
                if (round.Tick is 10 or 190 or 197 or 210 or 217 || preview)
                {
                    g.Clear(Color.FromArgb(40,48,71));
                    SpellStage.DrawRound(g,round,image.Size);
                    if (samples && preview)
                        image.Save($"spell-{card.Figure}-{round.Tick}.png",ImageFormat.Png);
                }
            }
            check(peak>0 && round.Bullets.Count==0 && round.Marks.Count==0 && round.Beams.Count==0, $"telegraph, volleys and clear {card.Name} peak={peak}");
            if (samples) index.Add(new {
                Id=card.Figure.ToString(), card.Name, card.Owner, card.Tier, card.Hint, Ticks=ticks,
                Post=card.Post.ToString(), Targeting=aimed ? (shared ? "混合狙击" : "全狙击") : "无狙击"
            });
        }
        if (samples) File.WriteAllText("spell-index.json",System.Text.Json.JsonSerializer.Serialize(index));
        check(PlayField.ClosestSquared(new(-40,-1),new(35,-1))<=1.01f,"swept collision between two beats");
    }
}
