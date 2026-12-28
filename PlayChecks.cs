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
        check(PlayField.Casters.Distinct().Count()==8 && Execute("play list").Split('\n').Length==8,
            "eight cards");
        foreach (string command in new[]{"play", "玩闹", "play list", "play status", "play stop", "play start 橙", "play start 纯狐 extra"})
            Execute(command);
        Run(500);
        check(spell == null && lastRound==null, "no implicit start in daily schedule, help or invalid requests");
        Execute("hide");
        Execute("play start");
        check(spell == null, "cannot start while hidden");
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
        Click("纯狐");
        check(spell == null && panel.Visible, "shortcut and selection only browse");
        Snapshot("cards");
        var snapshot = (now, pets[0].B.X, pets[0].B.Y, pets[0].Remaining, pets[0].F.State);
        Click("开始玩闹");
        check(spell is { Visible:true, Field.CasterId:88 } && !panel.Visible && !pets[0].Visible &&
            spell.Field.Runners.Single().Id==0, "temporary caster, panel yields, guests paused");
        var stage = spell!;
        stage.Update();
        var center = stage.PointToScreen(Point.Round(stage.Field.Caster));
        check(stage.Bounds == stage.Area && WindowFromPoint(center) != stage.Handle, "primary work area and mouse passthrough on caster");
        Execute("play start 495"); Execute("summon 妖梦"); Execute("link 芙兰 灵梦");
        Run(199);
        check(spell==stage && stage.Field.Tick==199 && now==snapshot.now && fixedCast?.Single()==0 && limit==1,
            "no second round or roster changes while playing");
        Run(1);
        check(spell==null && stage.IsDisposed && pets[0].Visible && snapshot==(now,pets[0].B.X,pets[0].B.Y,pets[0].Remaining,pets[0].F.State)
            && Execute("play status").Contains("完场"), "automatic end after 200 beats restores the same guest and clock");
        Execute("play start"); check(spell?.Field is {CasterId:0} f && f.Runners.Single().Id==1,
            "random prefers a present caster, temporary partner for solo");
        ToggleSpells(); check(spell==null && limit==1, "instant shortcut cancel");
        Execute("玩闹 开始 495"); OpenVisitors();
        check(spell?.Field.CasterId==10 && Button("结束玩闹").Enabled, "495 and panel interrupt");
        Click("结束玩闹");
        check(Button("上局战报").Enabled, "score available after an interruption");
        panel.Hide();
        check(spell==null && Execute("play status").Contains("提前收场"), "stop control");
        Execute("limit 6"); Execute("fair demo shrine");
        Until(()=>day is FeastDay {Phase:2,Beat:>=14});
        var banquet = day!;
        int beat = banquet.Beat;
        Execute("play start 纯狐");
        check(spell?.Field.Runners.Count==pets.Count(p=>p.Id!=88) && !banquet.Visible, "all shrine participants join");
        Run(122); Execute("play stop");
        check(ReferenceEquals(day,banquet) && banquet.Visible && banquet.Beat==beat && Capacity==10 && limit==6, "banquet resumes exact beat, retains seats");
        Execute("play start"); Execute("hide");
        check(spell==null && !timer.Enabled && pets.All(p=>!p.Visible), "hide also ends round");
        Execute("show");
        Until(()=>day==null);
        check(Capacity==6 && Active.Count()==6, "banquet completes and releases extra seats");

        using var image = new Bitmap(1152, 684);
        using var g = Graphics.FromImage(image);
        foreach (var id in PlayField.Casters)
        {
            int[] cast = new[]{0,1,10,8,19,88}.Where(k=>k!=id).Take(5).ToArray();
            var round = new PlayField(image.Width, image.Height, id, cast, 104);
            int peak = 0;
            while (!round.Done)
            {
                round.Step();
                peak = Math.Max(peak,round.Bullets.Count);
                if (round.Tick is 10 or 82 or 112 or 190)
                {
                    g.Clear(Color.FromArgb(40,48,71));
                    SpellStage.DrawRound(g,round,image.Size);
                    if (samples && round.Tick==82) image.Save("spell-"+Roster.Keys[id]+".png",ImageFormat.Png);
                }
            }
            check(peak>0 && round.Bullets.Count==0 && round.Marks.Count==0, "telegraph, volleys and clear "+Roster.Keys[id]);
        }
        check(PlayField.ClosestSquared(new(-40,-1),new(35,-1))<=1.01f,"swept collision between two beats");
    }
}
