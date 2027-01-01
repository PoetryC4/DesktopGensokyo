using System.Diagnostics;

static class Checks
{
    public static int Run()
    {
        var log = new List<string>();
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception(name);
            log.Add("PASS " + name);
        }
        try
        {
            Climate.Check(Check);
            ArrivalChecks(Check);
            PlaceChecks(Check);
            FaceChecks(Check);
            StageChecks(Check);
            ChaseChecks(Check);
            StoryChecks(Check);
            Edge a = new(11, 100, 500, 220);
            var parts = Desktop.Clip(a, [new Rectangle(210, 100, 90, 180)]).ToArray();
            Check(parts.Length == 2 && !parts.Any(e => e.Holds(240)), "overlap");
            var b = new Body { X = 180, Y = 120 };
            void Advance(List<Edge> lines, int n = 1)
            {
                for (int i = 0; i < n; i++) b.Step(lines, 1.0 / 120, 0);
            }
            Advance([a], 60);
            Check(b.Ground == a, "land");
            a = a with { Left = 120, Right = 520, Y = 200 };
            Advance([a]);
            Check(b.X == 200 && b.Y == 200, "carry");
            a = a with { Y = 600 };
            Advance([a]);
            Check(b.Ground == null && b.Y > 200 && b.Y < 201, "detach");
            Edge mid = new(22, 100, 300, 360);
            Advance([a, mid], 90);
            Check(b.Ground == mid, "intercept");
            Advance([a], 90);
            Check(b.Ground == a, "removed support");
            var area = new Rectangle(0, 0, 1200, 900);
            Edge floor = new(0, 0, 1200, 900, true);
            SupportChecks(area, floor, Check);
            IdleChecks(area, Check);
            TravelChecks(area, floor, Check);
            for (int k = 0; k < 2; k++)
            {
                var actor = new Flight(k, 47);
                actor.Spawn(area);
                void RunTicks(int n, params Edge[] edges)
                {
                    for (int i = 0; i < n; i++) actor.Tick([.. edges], area, .01, false);
                }
                actor.Perform(Pose.Dash, area);
                double stride = k == 0 ? 32 : 46;
                var steps = new List<double>();
                for (int i = 0; i < 7; i++)
                {
                    double old = actor.B.X, y = actor.B.Y;
                    actor.Tick([floor], area, .1, false);
                    steps.Add(Math.Abs(actor.B.X - old));
                    if (actor.B.Y != y) throw new Exception("dash height");
                }
                Check(steps.Take(5).All(d => Math.Abs(d - stride) < 1e-6) && Math.Abs(steps[5] - .7 * stride) < 1e-6 && Math.Abs(steps[6] - .3 * stride) < 1e-6 && actor.State == Pose.Idle, "dash brake " + k);
                actor.Spawn(area);
                Check(actor.State == Pose.Idle, "quiet spawn " + k);
                double startX = actor.B.X, startY = actor.B.Y;
                RunTicks(1500, floor);
                Check(actor.State == Pose.Idle && actor.B.X == startX && actor.B.Y == startY, "idle fixed " + k);
                actor.Cruise(area);
                int measured = 0;
                double? heading = null, flightStep = null;
                while (actor.State == Pose.Cruise && measured < 100)
                {
                    double x = actor.B.X, y = actor.B.Y;
                    actor.Tick([floor], area, .1, false);
                    if (actor.State != Pose.Cruise) break;
                    var dx = actor.B.X - x; var dy = actor.B.Y - y;
                    heading ??= Math.Atan2(dy, dx);
                    flightStep ??= double.Hypot(dx, dy);
                    if (Math.Abs(Math.Atan2(dy, dx) - heading.Value) > 1e-6 || Math.Abs(double.Hypot(dx, dy) - flightStep.Value) > 1e-6) throw new Exception("cruise spacing");
                    measured++;
                }
                Check(measured >= 2, "linear cruise " + k + " frames=" + measured);
                actor.Spawn(area);
                foreach (var expected in new[] { Pose.Special, Pose.Trick, Pose.Dash, Pose.Treasure, Pose.Skill, Pose.Flourish, Pose.Encore, Pose.Special })
                {
                    actor.Hold(false); actor.Release(true);
                    Check(actor.State == expected, "tap " + k + " " + expected);
                }
                actor.RestOn([floor], area);
                double? approachStep = null;
                for (int i = 0; i < 5; i++)
                {
                    double x = actor.B.X, y = actor.B.Y;
                    actor.Tick([floor], area, .1, false);
                    double travelled = double.Hypot(actor.B.X - x, actor.B.Y - y);
                    approachStep ??= travelled;
                    if (travelled is < 22.4 or > 33.6 || Math.Abs(travelled - approachStep.Value) > 1e-6) throw new Exception("approach spacing");
                }
                Check(true, "linear approach " + k);
                actor.Spawn(area);
                actor.RestOn([mid, floor], area);
                for (int i = 0; i < 500 && actor.State != Pose.Rest; i++) RunTicks(1, mid, floor);
                Check(actor.State == Pose.Rest && actor.B.Ground == mid, "rest " + k);
                RunTicks(20, floor);
                Check(actor.State == Pose.Look && actor.B.Y == 360, "look down " + k);
                RunTicks(50, floor);
                Check(actor.State == Pose.Shock && actor.B.Y == 360, "freeze " + k);
                RunTicks(25, floor);
                Check(actor.State == Pose.Fall && actor.B.Y > 360, "delayed fall " + k);
                actor.Hold(false); RunTicks(5, floor); actor.Hold(true);
                Check(actor.State == Pose.Swing, "drag " + k);
                actor.B.Vx = 500; actor.Release(false);
                Check(actor.State == Pose.Toss, "throw " + k);
                actor.Spawn(area);
                Edge rail = new(91, 130, 960, 400);
                actor.RestOn([rail, floor], area, true);
                for (int i = 0; i < 100 && actor.State != Pose.Walk; i++) actor.Tick([rail, floor], area, .05, false);
                Check(actor.State == Pose.Walk && actor.B.Ground == rail, "touchdown to walk " + k);
                double oldX = actor.B.X;
                int direction = actor.B.Direction;
                rail = rail with { Left = 140, Right = 970 };
                actor.Tick([rail, floor], area, .1, false);
                double walkStep = (actor.B.X - oldX - 10) * direction;
                Check(walkStep is >= 2.13 and <= 3.2 && actor.B.Y == 400, "walk follows window " + k);
                actor.Tick([floor], area, .01, false);
                Check(actor.State == Pose.Look && actor.B.Y == 400, "walk loses support " + k);
                actor.Spawn(area);
                actor.RestOn([rail, floor], area, true);
                for (int i = 0; i < 1200 && actor.State != Pose.Stand; i++) RunTicks(1, rail, floor);
                Check(actor.State == Pose.Stand && actor.B.Ground == rail, "walk returns to stand " + k);
                actor.RestOn([rail, floor], area, true);
                var narrow = rail with { Left = (int)actor.B.X - 15, Right = (int)actor.B.X + 15 };
                actor.Tick([narrow, floor], area, .01, false);
                Check(actor.State == Pose.Stand && narrow.Holds(actor.B.X), "walk stops on shrink " + k);
            }
            SocialChecks(area, floor, Check);
            var pair = new[] { new Flight(0, 107), new Flight(1, 221) };
            var scene = new List<Edge> { new(77, 40, 1130, 398), new(78, 120, 1150, 580), floor };
            foreach (var petSim in pair) petSim.Spawn(area);
            pair[0].Company = () => [pair[1]];
            pair[1].Company = () => [pair[0]];
            int[] idle = [0, 0], still = [0, 0], show = [0, 0], walks = [0, 0], flights = [0, 0];
            const int seconds = 3600;
            const int ticks = seconds * 10;
            double longest = 0;
            double[] sx = new double[2], sy = new double[2];
            for (int i = 0; i < ticks; i++) for (int k = 0; k < 2; k++)
            {
                var aSim = pair[k]; var other = pair[1 - k];
                var state = aSim.State; double x = aSim.B.X, y = aSim.B.Y;
                bool near = Math.Abs(x - other.B.X) < 84 && Math.Abs(y - other.B.Y) < 20;
                aSim.Tick(scene, area, .1, near, other.Busy);
                var current = aSim.State;
                if (current == Pose.Dash) throw new Exception("automatic dash");
                if (current is Pose.Idle or Pose.Think or Pose.Stand) idle[k]++;
                if (current is Pose.Special or Pose.Wave or Pose.Trick or Pose.Treasure) show[k]++;
                if (x == aSim.B.X && y == aSim.B.Y) still[k]++;
                if (current == Pose.Walk && state != Pose.Walk) walks[k]++;
                if (current == Pose.Cruise && state != Pose.Cruise) { sx[k] = x; sy[k] = y; flights[k]++; }
                if (state == Pose.Cruise) longest = Math.Max(longest, double.Hypot(aSim.B.X - sx[k], aSim.B.Y - sy[k]));
                if (aSim.Frame < 0 || aSim.Frame >= Sprites.CelCount(k, aSim.State)) throw new Exception("bad frame");
                if (other.Busy && aSim.Busy) throw new Exception("simultaneous autonomous actions");
            }
            Check(longest <= double.Hypot(256, 72) + 1e-6, "max cruise " + longest.ToString("F2"));
            for (int k = 0; k < 2; k++)
            {
                Check(idle[k] > .80 * ticks && still[k] > .85 * ticks && show[k] < .05 * ticks && walks[k] > 0 && flights[k] > 0,
                    $"hour {k} idle={idle[k] * 100.0 / ticks:F2}% no displacement={still[k] * 100.0 / ticks:F2}% shows={show[k] * 100.0 / ticks:F2}% walks={walks[k]} flights={flights[k]}");
            }
            using var p = Process.Start(new ProcessStartInfo(Environment.ProcessPath!, "--fixture") { UseShellExecute = false })!;
            try
            {
                for (int i = 0; i < 100 && !p.HasExited && p.MainWindowHandle == 0; i++)
                {
                    Thread.Sleep(20); p.Refresh();
                }
                nint id = p.MainWindowHandle;
                Check(id != 0, "fixture");
                bool isolated = !Desktop.Scan().Any(e => e.Id == id);
                if (isolated) log.Add("INFO fixture edge absent from desktop composite, sampling this window in isolation");
                // Win32 can publish a handle a little before DWM has composed its first frame.
                bool Observe(Func<List<Edge>, bool> matches)
                {
                    for (int i = 0; i < 80 && !p.HasExited; i++)
                    {
                        if (matches(Desktop.Scan(isolated ? id : 0))) return true;
                        Thread.Sleep(20);
                    }
                    return false;
                }
                Edge edge = default;
                Check(Observe(lines =>
                {
                    edge = lines.FirstOrDefault(e => e.Id == id);
                    return edge.Id == id && edge.Right > edge.Left;
                }), "live DWM edge");
                var fishing=LedgeAct.All.First(a=>a.Key=="fish");
                var perch=LedgeRoute.Choose(fishing,Screen.PrimaryScreen!.WorkingArea,[edge],
                    new((edge.Left+edge.Right)/2,edge.Y),[]);
                Check(perch is {Model:false},"real window fishing perch");
                using var angler=new Pet(fishing.Id);
                angler.F.Spawn(perch!.Area);
                angler.B.X=perch.A.X;angler.B.Y=edge.Y;
                var fishingScene=new LedgeScene(angler,perch,false);
                fishingScene.Step(1.4,[edge]);
                List<Edge> movedLines=[];
                Check(Observe(lines => {
                    if(!lines.Any(e => e.Id == id && e.Y > edge.Y + 60))return false;
                    movedLines=lines;return true;
                }), "live move");
                bool lostSupport=!fishingScene.Step(.04,movedLines);
                fishingScene.Close(lostSupport);
                Check(lostSupport && angler.F.State==Pose.Look && angler.B.Y==edge.Y &&
                    fishingScene.Overlay.IsDisposed,"live DWM drop interrupts fishing before gravity");
                Check(Observe(lines => !lines.Any(e => e.Id == id)) && !p.HasExited, "live minimize");
            }
            finally { p.WaitForExit(4000); }
            using var pet = new Pet(0);
            pet.Spawn(Desktop.Scan()); pet.Show(); pet.Refresh();
            Check(pet.Visible && pet.Width == 72 && pet.Height == 88, "sprite window");
            Check(pet.ContextMenuStrip == null, "no pet menu");
            var pulse = new PixelClock();
            int changes = 0;
            for (int i = 0; i < 1000; i++)
            {
                var prev = pet.Bounds;
                bool render = pulse.Advance(.01);
                pet.UpdatePet([floor], i * .01, .01, false, render, null);
                if (!render && pet.Bounds != prev) throw new Exception("position outside beat");
                if (render) changes++;
            }
            Check(changes is >= 99 and <= 101, "10 fps hold " + changes);
            int totalCels = 0;
            foreach (var pose in Animations.Poses) foreach (int k in Roster.Ids)
            {
                int count = Sprites.CelCount(k, pose);
                totalCels += count;
                if (Animations.Sequence(k,pose).Length != Animations.Info(pose).Beats.Length) throw new Exception("clip timing");
                for (int i = 0; i < count; i++)
                    if (Sprites.Frame(k, pose, i, false).Size != new Size(72, 88)) throw new Exception("cel size");
            }
            Check(Animations.Poses.Count() == 40 && Roster.Count == 90 && totalCels == 15934, "15934 cels");
            Check(Sprites.Decoded <= Sprites.Budget && Sprites.Frame(0, Pose.Idle, 0, true).Size == new Size(72,88),
                "body cache eviction and mirror reload");
            SittingChecks(area,floor,Check);
            GestureChecks(area, floor, Check);
            SpringChecks(Check);
            CostumeChecks(Check);
            foreach (var k in Roster.Ids)
            {
                var visitor = new Flight(k);
                visitor.Spawn(area); visitor.Arrive();
                visitor.Tick([floor], area, Animations.Duration(Pose.Arrive), false);
                Check(visitor.State == Pose.Idle, "arrival to idle " + Roster.Keys[k]);
                foreach (Pose act in Animations.Poses.Where(p=>Flight.CanPerform(p) && p!=Pose.Dash))
                {
                    visitor.Perform(act, area);
                    visitor.Tick([floor], area, Animations.Duration(act) + .02, false);
                    if (visitor.State != Pose.Idle) throw new Exception("stuck in " + act);
                }
                visitor.Depart(); visitor.Tick([floor], area, .6, false);
                Check(!visitor.Gone && visitor.Frame == 1, "mid exit " + Roster.Keys[k]);
                visitor.Tick([floor], area, .61, false);
                Check(visitor.Gone && visitor.Frame == 2, "finished exit " + Roster.Keys[k]);
            }
            foreach (var key in Animations.Poses)
            {
                var clip = Animations.Info(key);
                int count = key switch { Pose.Sit=>10, Pose.Encore=>9, Pose.Walk=>8, Pose.Winded or Pose.Cheer=>7, _ when Gestures.Uses(key)=>6, _=>3 };
                Check(clip.Beats.All(b => b >= '0' && b < '0'+count) && clip.Beats.Distinct().Count()==count, "exposure " + key);
            }
            var world = new Colony();
            world.DisableVillage();
            world.Execute("memory off"); world.Execute("ledge off"); world.Execute("incident off");
            try
            {
                Check(world.Execute("status").Contains("/6") && world.Execute("limit 7") == "limit 1–6" &&
                    world.Execute("limit 8") == "limit 1–6" && world.Execute("limit 6").Contains("3～6"), "default and hard cap six");
                Check(world.Execute("draw 不存在").Contains("没有找到"), "invalid lottery guest");
                world.Execute("limit 1");
                Check(world.Execute("draw").Contains("至少"), "lottery obeys cap");
                Check(world.Execute("cross 6").Contains("limit 6") && world.Execute("cross").Contains("至少"),"crossroads obeys cap");
                world.Execute("limit 2");
                Check(world.Execute("抽签 正邪").Contains("link 鬼人正邪 少名针妙丸"), "personal ticket");
                world.Execute("limit 6");
                Check(world.Execute("cross list").Split('\n').Length==32 &&
                    world.Execute("cross 6").Contains("签上写着") && world.Execute("cross 响子").Contains("响子") &&
                    world.Execute("cross 7").Contains("2～6") && world.Execute("cross 不存在").Contains("没有找到"),"select by guest or cast size");
                Check(world.Execute("link 正邪 咲夜 琪露诺").Contains("即将联动") &&
                    world.Execute("link 正邪 正邪 琪露诺").Contains("不同角色"),"cast lookup in arbitrary order");
                world.Execute("auto");
                Check(Roster.Find("橙")==12 && Roster.Find("蓝")==20 && Roster.Find("紫")==21 &&
                    Roster.Find("阿燐")==51 && Roster.Find("阿空")==52 && Roster.Find("恋恋")==53 &&
                    Roster.Find("云山")==56 && Roster.Find("白莲")==59 &&
                    Roster.Find("露娜")==63 && Roster.Find("小碗")==79 && Roster.Find("赫卡")==89 &&
                    Roster.Ids.All(k => Roster.Find(Roster.Keys[k]) == k && Roster.Find(Roster.Names[k]) == k), "all names and aliases");
                Check(world.Execute("speed 8").Contains("8") && world.Execute("speed 99").Contains("4"), "speed");
                Check(world.Execute("pose shock").Contains("Shock") && world.Execute("status").Contains("Shock"), "pose command");
                world.Execute("pose auto");
                world.Execute("act special idle");
                var previewActor = world.Pets.First().F;
                previewActor.Tick([floor], area, Animations.Duration(Pose.Special) + .01, false);
                Check(previewActor.State == Pose.Special, "console idle action repeats");
                previewActor.Hold(false);
                Check(previewActor.State == Pose.Grab, "can interrupt idle loop");
                previewActor.Release(false);
                foreach (string action in new[] { "special", "trick", "dash", "treasure", "skill", "flourish", "snow", "encore", "hum", "fan", "stretch", "shiver", "yawn" })
                {
                    world.Execute("act " + action);
                    Check(world.Execute("status").Contains(action, StringComparison.OrdinalIgnoreCase), "console act " + action);
                }
                world.Execute("sit");
                Check(world.Pets.Any(p=>p.F.Seated) && world.Execute("status").Contains("席地小憩"),"sit command");
                Check(world.Execute("pose Sit").Contains("Sit") && world.Execute("pose auto").Contains("恢复"),"sit preview");
                world.Execute("hide"); world.Execute("show");
                world.Execute("move"); Check(world.Execute("status").Contains("Cruise"), "move command");
                world.Execute("walk"); Check(world.Execute("status").Contains("Approach"), "walk command");
                world.Execute("rest"); world.Execute("fly");
                Check(world.Execute("status").Contains("Launch"), "fly command");
                log.Add(world.KeyAvailable ? "PASS hotkey registered" : "INFO hotkey already in use");
                world.Panel.Toggle(); Application.DoEvents();
                Check(world.Panel.Visible, "console opens");
                using var snapshot = new Bitmap(world.Panel.Width, world.Panel.Height);
                world.Panel.DrawToBitmap(snapshot, world.Panel.ClientRectangle);
                snapshot.Save(Path.Combine(AppContext.BaseDirectory, "panel-test.png"), System.Drawing.Imaging.ImageFormat.Png);
                world.Panel.Toggle(); Check(!world.Panel.Visible, "console hides");
                // Drive the real visit scheduler and invocations with a simulated wall clock.
                var daytime = new DateTime(2026, 6, 4, 12, 0, 0);
                void Sim(int frames, int cap = 6)
                {
                    for (int i = 0; i < frames; i++)
                    {
                        world.Advance(.1, daytime);
                        daytime = daytime.AddSeconds(.1);
                        if (world.Pets.Count > cap || world.Pets.Select(v => v.Id).Distinct().Count() != world.Pets.Count)
                            throw new Exception("duplicate or over capacity");
                    }
                }
                Check(world.Execute("weather snow").Contains("雪") && world.Execute("weather auto").Contains("随机"), "manual weather");
                world.Execute("mode quiet");
                world.Execute("link 大妖精 琪露诺");
                for (int i = 0; i < 40 && !world.Execute("status").Contains("监护人模式"); i++) Sim(1, 3);
                Check(world.Execute("status").Contains("监护人模式") && world.Pets.Count == 2, "duo stage");
                Sim(16, 3);
                Check(world.Pets.All(v=>v.F.OnStage) && world.Pets.Select(v=>v.B.X).Distinct().Count()==2, "duo answer");
                world.Execute("tea");
                for (int i = 0; i < 45 && !world.Execute("status").Contains("红魔馆下午茶"); i++) Sim(1, 3);
                Check(world.Execute("status").Contains("红魔馆下午茶") && world.Pets.Count == 3, "tea stage");
                Sim(16, 3);
                Check(world.Pets.Any(v => v.Id == 8 && v.F.State == Pose.Treasure && v.F.OnStage), "tea served");
                Sim(15, 3);
                Check(world.Pets.All(v=>v.F.OnStage) && world.Pets.Select(v=>v.B.X).Distinct().Count()==3, "tea around one table");
                Sim(45, 3);
                Check(world.Pets.All(v => !v.F.OnStage && !v.F.HiddenCue), "tea cast released");
                // Two actors already on screen can arrive in the same tick the third leaves.
                world.Execute("link 蕾米 芙兰");
                for (int i=0;i<20 && !world.Execute("status").Contains("姐妹时间");i++) Sim(1,3);
                Check(world.Execute("status").Contains("姐妹时间") && world.Pets.Count==2 &&
                    world.Pets.All(p=>!p.Leaving), "duo waits for last tea guest to leave");
                foreach (var (command, name) in new[] { ("concert","骚灵三重奏"), ("family","八云一家"),
                    ("market","萤火夜市"), ("clinic","兔子工坊"), ("bookclub","魔法使读书会"), ("breaktime","从者劳模茶会") })
                {
                    world.Execute(command);
                    for (int i=0; i<55 && !world.Execute("status").Contains(name); i++) Sim(1,3);
                    Check(world.Execute("status").Contains(name) && world.Pets.Count==3 &&
                        world.Pets.All(p=>p.F.OnStage), command + " enters");
                    Sim(46,3);
                    Check(world.Pets.All(p=>p.F.OnStage && p.F.SharedCue),
                        command + " ensemble");
                    Sim(35,3);
                    Check(world.Pets.All(p=>!p.F.OnStage && !p.F.HiddenCue), command + " returns");
                }
                world.Execute("limit 1"); Sim(14);
                world.Execute("summon cirno"); Sim(65, 1); // Wait out the 2–4s arrival spacing before forcing expiry.
                Check(world.Pets.Count == 1 && world.Pets[0].Id == 4, "summon at capacity");
                var old = world.Pets[0];
                old.Remaining = 0; Sim(1, 1);
                Check(old.Leaving && !old.IsDisposed, "departure counted until last cel");
                Sim(65, 1);
                Check(old.IsDisposed && world.Pets.Count == 1 && world.Pets[0].Id != 4, "visitor replaced");
                world.Execute("mode lively");
                for (int i = 0; i < 235 && world.Pets.Count(v => !v.Leaving) < 5; i++) Sim(1);
                Check(world.Pets.Count is >= 5 and <= 6, "lively crowd");
                int sixth = Roster.Ids.First(id => world.Pets.All(p => p.Id != id));
                world.Execute("summon " + Roster.Keys[sixth]);
                for (int i=0; i<80 && !world.Pets.Any(p=>p.Id==sixth); i++) Sim(1);
                Check(world.Pets.Count==6 && world.Pets.Any(p=>p.Id==sixth), "six simultaneous visitors");
                int seventh = Roster.Ids.First(id => world.Pets.All(p => p.Id != id));
                world.Execute("summon " + Roster.Keys[seventh]);
                Sim(1);
                Check(world.Pets.Count==6 && world.Pets.Any(p=>p.Leaving) && world.Pets.All(p=>p.Id!=seventh),
                    "seventh visitor waits for departure");
                Sim(16);
                Check(world.Pets.Count==6 && world.Pets.Any(p=>p.Id==seventh), "six after invitation");
                world.Execute("mode quiet"); Sim(14);
                Check(world.Pets.Count <= 3, "lower cap with exits");
                world.Execute("duo"); Sim(42, 3);
                world.Execute("pose idle"); Sim(930, 3);
                Check(world.Pets.Count == 2 && world.Pets.All(v => v.Id <= 1), "pinned & preview");
                world.Execute("auto");
                Sim(1800, 3);
                Check(world.Pets.Count <= 3, "rotation at quiet cap");
                world.Execute("mode normal");
                // Count active guests between visits. The cap also applies during staggered exits.
                for (int i = 0; i < 170 && world.Pets.Count(v => !v.Leaving) < 3; i++) Sim(1, 6);
                Check(world.Pets.Count(v => !v.Leaving) >= 3 && world.Pets.Count <= 6, "standard crowd");
                world.Execute("link 美铃 咲夜");
                for (int i = 0; i < 35 && !world.Execute("status").Contains("摸鱼执法"); i++) Sim(1, 6);
                Check(world.Execute("status").Contains("摸鱼执法"), "linked first cue");
                var guard = world.Pets.Single(v => v.Id == 5);
                guard.F.Hold(true); Sim(20, 6);
                Check(guard.F.State == Pose.Swing && !world.Execute("status").Contains("摸鱼执法"), "grab interrupts linked cue");
                guard.F.Release(false);
                foreach(var production in Chase.Groups.Where(s=>s.Ids.Length>3 || s.Section==Section.Crossroads)
                    .Append(Chase.PairFor(3,30)).Append(Chase.PairFor(29,30)))
                {
                    world.Execute(production.Command);
                    for(int i=0; i<90 && !world.Pets.Any(p=>p.F.OnStage); i++) Sim(1);
                    Check(world.Pets.Select(p=>p.Id).Order().SequenceEqual(production.Ids.Order()) &&
                        world.Pets.All(p=>p.F.OnStage),production.Key+" assembled on desktop");
                    Sim(52);
                    Check(world.Pets.All(p=>p.F.OnStage),production.Key+" full company playing");
                    Sim(34);
                    Check(world.Pets.All(p=>!p.F.OnStage && !p.F.HiddenCue),production.Key+" released");
                }
                world.Execute("site off");world.Execute("limit 1");Sim(32);
                Check(world.Pets.Count==1 && world.Site==null,"disable automatic backdrops");
                Check(world.Execute("site 琪露诺").Contains("部分角色") && world.Site==null,"only landmark hosts");
                world.Execute("site on");world.Execute("site 蕾米");Sim(42,1);
                var manor=world.Site ?? throw new Exception("missing mansion");
                var anchor=manor.Window.Bounds;
                Check(manor.Window.Visible && manor.Place.Host==9 && world.Pets.Single().Id==9 &&
                      world.Execute("status").Contains("红魔馆"),"mansion follows a single invitation");
                world.Execute("hide");Check(!manor.Window.Visible,"hide the background");
                world.Execute("show");Check(manor.Window.Visible && manor.Window.Bounds==anchor,"resume the same place");
                world.Execute("site guest");
                for(int i=0;i<65 && manor.Greetings==0;i++)Sim(1,1);
                var guest=world.Pets.Single();
                Check(manor==world.Site && manor.Window.Bounds==anchor && manor.Place.Welcomes(guest.Id)
                    && manor.Near(new Point((int)guest.B.X,(int)guest.B.Y)) && manor.Greetings==1,
                    "host has left, guest has arrived near stationary house");
                Check(guest.F.DisplayPose==Pose.Wave && guest.F.State==Pose.Idle,"greet without interrupting idle");
                Sim(881,1);
                Check(world.Site==null && manor.Window.IsDisposed,"expired location released at full capacity");
                world.Execute("site 春告樱"); Sim(40,1);
                Check(world.Site?.Place.Host==14,"manual blossom bypasses cooldown");
                world.Execute("site clear");
                Check(world.Site==null,"remove scenery on request");
                ChatChecks(world,Check);
                world.CheckTraces(Check);
                world.CheckJourneys(Check);
                world.CheckVillage(Check);
            }
            finally { world.ExitThread(); }
            return 0;
        }
        catch (Exception e) { log.Add(e.ToString()); return 1; }
        finally { File.WriteAllLines("checks.log", log); }
    }
    sealed class FixedRoll(int value) : Random
    {
        public int Tries;
        public override int Next(int upper) { Tries++;return value; }
    }
    static void ChatChecks(Colony world, Action<bool,string> check)
    {
        var all=Teatime.All;
        check(all.Length==126 && all.Select(t=>(Math.Min(t.A,t.B),Math.Max(t.A,t.B))).Distinct().Count()==all.Length
            && Roster.Ids.All(i=>all.Any(t=>t.A==i || t.B==i)), "126 friendships cover all 90 people");
        foreach(var t in all)
        {
            if(!Stories.Has(t.A,t.B) || t!=Teatime.Find(t.B,t.A) || t.Chance is <40 or >85 ||
                new[]{t.First,t.Reply,t.End}.Any(s=>s.Length is <3 or >9))throw new Exception(t.Title+" script");
            foreach(bool aFirst in new[]{true,false})
            {
                var score=new ChatScore(aFirst);
                bool stepped=false;
                var speeches=new HashSet<int>();
                int prev=132;
                for(int beat=0;beat<score.Length;beat++)
                {
                    var f=score.At(beat,t.Motif);
                    var host=aFirst?f.A:f.B;var guest=aFirst?f.B:f.A;
                    if(Math.Abs(guest.X)<36 || Math.Abs(guest.X)>prev || prev-Math.Abs(guest.X)>4 ||
                       host.X!=36*score.HostSide || f.B.X-f.A.X<72 || f.A.Face!=1 || f.B.Face!=-1 ||
                       f.A.Cel>=Sprites.CelCount(t.A,f.A.Pose) || f.B.Cel>=Sprites.CelCount(t.B,f.B.Pose))
                        throw new Exception(t.Title+" walking");
                    prev=Math.Abs(guest.X);
                    stepped|=guest.Pose==Pose.Walk;
                    if(f.Line>=0)speeches.Add(f.Line);
                    if(f.Prop>=0 && (host.Pose!=Pose.Sit || guest.Pose!=Pose.Sit || prev!=36 || f.Prop>=36))
                        throw new Exception(t.Title+" seats");
                }
                var end=score.At(score.Length-1,t.Motif);
                check(stepped && score.Length==140 && speeches.SetEquals([0,1,2]) &&
                    end.A.Cel==0 && end.B.Cel==0 && end.Line<0 && end.Prop<0,"both return "+t.Title+" "+aFirst);
            }
        }
        foreach(string motif in all.Select(t=>t.Motif).Distinct())
        {
            var unique=new HashSet<string>();
            for(int k=0;k<36;k++)
            {
                using var png=StageArt.ChatProp(motif,k);
                if(png.Size!=new Size(160,124))throw new Exception(motif+" prop size");
                bool visible=false;
                for(int y=0;y<124;y+=2)for(int x=0;x<160;x+=2)
                {
                    if(png.GetPixel(x,y).A==0)continue;
                    if(y<32)throw new Exception(motif+" in speech area");
                    visible=true;
                }
                if(!visible)throw new Exception(motif+" invisible "+k);
                using var ms=new MemoryStream();png.Save(ms,System.Drawing.Imaging.ImageFormat.Png);
                unique.Add(Convert.ToBase64String(ms.ToArray()));
            }
            check(unique.Count>=12,"animated conversation "+motif);
        }
        DesktopChatChecks(world,check);
    }
    static void DesktopChatChecks(Colony world,Action<bool,string> check)
    {
        var area=Screen.PrimaryScreen!.WorkingArea;
        int x=area.Left+area.Width/2,y=area.Top+area.Height/2;
        using var host=new Pet(0);using var guest=new Pet(1);using var other=new Pet(3);
        void Place(Pet p,int dx,int dy=0)
        {
            p.F.Spawn(area);p.B.X=x+dx;p.B.Y=y+dy;
        }
        Place(host,0);Place(guest,168);Place(other,116);
        check(!SeatVisit.Clear(host,guest,[host,guest,other]),"no walking through bystanders");
        Place(guest,270);check(!SeatVisit.Clear(host,guest,[host,guest]),"no distant invitation");
        Place(guest,120,82);check(!SeatVisit.Clear(host,guest,[host,guest]),"limit height difference");
        Place(guest,-120,-32);check(SeatVisit.Clear(host,guest,[host,guest]),"visitor above and to the left");
        var t0=Teatime.Find(0,1)!;
        foreach(int direction in new[]{-1,1})
        {
            using var layer=new ChatWindow(t0,direction);
            layer.Display(x,y,area,15,1);
            using var panel=new Bitmap(layer.Width,layer.Height);
            layer.DrawToBitmap(panel,layer.ClientRectangle);
            int count=0;
            for(int yy=0;yy<31;yy++)for(int xx=0;xx<160;xx++)
                if(panel.GetPixel(xx,yy).G>180)count++;
            check(count>800,"paint a legible dialogue bubble "+direction);
        }
        var visit=new SeatVisit(t0,host,guest,0,true,true);
        visit.Advance(1.9,[]);
        check(guest.F.State==Pose.Approach && guest.B.Y>y-32 && guest.B.Y<y,"alight before walking");
        visit.Advance(5,[]);
        check(guest.B.X==x-72 && guest.B.Y==y && host.B.Direction==-1 && guest.B.Direction==1,"sit facing left friend");
        guest.F.Hold(true);
        check(!visit.Advance(5.1,[]) && !host.F.OnStage && guest.F.State==Pose.Swing && host.F.Seated,"grab guest, host rises");
        host.F.Tick([],area,1.3,false);
        check(!host.F.Seated && host.F.State==Pose.Idle,"remaining friend gets up");
        Place(host,0);Place(guest,168);
        var rail=new Edge(293,x-160,x+220,y);
        host.B.Ground=guest.B.Ground=rail;
        host.Show();
        var railVisit=new SeatVisit(t0,host,guest,0,true,true);
        Edge shifted=rail with{Left=rail.Left+30,Right=rail.Right+30,Y=y+2};
        check(railVisit.Advance(6,[shifted]) && host.B.Ground==shifted && guest.B.Ground==shifted &&
            host.B.X==x+30 && guest.B.X==x+102 && guest.B.Y==y+2,"moving window carries both seats");
        check(host.OwnedForms.OfType<ChatWindow>().Count()==0,"chat art waits for the body display beat");
        railVisit.Present();
        check(host.OwnedForms.OfType<ChatWindow>().Any(),"chat art follows the body display beat");
        check(!railVisit.Advance(6.1,[]) && guest.F.State==Pose.Look && host.F.State==Pose.Look,"missing ledge interrupts both");

        var day=new DateTime(2026,6,4,13,0,0);
        void Run(int steps){for(int i=0;i<steps;i++)world.Advance(.1,day);}
        world.Execute("limit 2");
        check(world.Execute("chat 灵梦 妹红").Contains("没有") && world.Execute("chat").Contains("竹林暖手炉"),"friendly pairs only");
        world.Execute("duo"); Run(47);
        var reimu=world.Pets.Single(p=>p.Id==0);var marisa=world.Pets.Single(p=>p.Id==1);
        void Seat()
        {
            Place(reimu,0);Place(marisa,150);
            world.Execute("sit 灵梦");
            if(!reimu.F.Seated || marisa.F.Seated)throw new Exception("single sitter");
            reimu.F.Tick([],area,1,false);
        }
        Seat();
        var decline=new FixedRoll(t0.Chance);
        for(int i=0;i<80;i++)world.TryVisit(decline);
        check(decline.Tries==1 && world.Chat==null,"one chance per sit, never per frame");
        Seat();world.Execute("chat off");var yes=new FixedRoll(t0.Chance-1);
        check(!world.TryVisit(yes) && yes.Tries==0,"no automatic visits when disabled");
        world.Execute("chat mute");
        check(world.TryVisit(yes) && world.Chat is { Beat:8,Captions:false } && reimu.B.X==x,"natural visit preserves host");
        Run(22);check(marisa.F.State==Pose.Walk && marisa.B.X<x+150 && marisa.B.X>x+72,"watch the guest approach");
        Run(30);check(world.Pets.All(p=>p.F.Seated) && world.Chat!=null,"both seated in the colony");
        using (var observer = new Pet(7)) world.PickUp(observer);
        check(world.Chat != null && reimu.F.OnStage && marisa.F.OnStage,"dragging an observer keeps the conversation");
        Run(94);check(world.Chat==null && world.Pets.All(p=>!p.F.OnStage),"both released");
        Seat();world.Execute("chat on");
        check(!world.TryVisit(yes) && yes.Tries==1,"cooldown blocks repeated visits");
        world.Execute("chat 灵梦 魔理沙");
        for(int i=0;i<50 && world.Chat==null;i++)Run(1);
        Run(54);
        check(world.Chat is { Captions:true } && world.Execute("status").Contains(t0.Title) &&
            world.Pets.All(p=>p.F.Seated),"requested pair speaking");
        world.Execute("hide");world.Execute("show");
        check(world.Chat==null && world.Pets.All(p=>!p.F.OnStage),"hide clears conversation");
        world.Execute("闲聊 芙兰 蕾米");
        for(int i=0;i<60 && world.Chat==null;i++)Run(1);
        Run(20);
        check(world.Chat!=null && world.Pets.Single(p=>p.Id==10).F.Seated && world.Pets.Single(p=>p.Id==9).F.State==Pose.Walk,"first name sits first");
        Run(122);
        check(world.Chat==null && world.Pets.All(p=>!p.F.OnStage),"requested visit finishes");
        world.Execute("auto");
    }
    static void ArrivalChecks(Action<bool,string> check)
    {
        var random = new Random(795);
        foreach (Rectangle area in new Rectangle[] { new(0,0,1920,1040), new(-1366,-68,1366,728), new(28,0,900,1500) })
        {
            int band = Arrivals.Band(area), edges=0, middle=0;
            int[] sides = new int[4];
            const int trials=10000;
            for(int i=0;i<trials;i++)
            {
                var p=Arrivals.Pick(area,[],random);
                int[] d=[p.X-36-area.Left,area.Right-p.X-36,p.Y-88-area.Top,area.Bottom-p.Y];
                if(d.Min()<0) throw new Exception("spawn outside work area");
                if(d.Min()<=band) { edges++; sides[Array.IndexOf(d,d.Min())]++; }
                if(Math.Abs(p.X-area.Left-area.Width/2)<area.Width/4 &&
                    Math.Abs(p.Y-44-area.Top-area.Height/2)<area.Height/4) middle++;
            }
            check(edges is >8700 and <9750 && middle is >100 and <700 && sides.All(n=>n>1400),
                $"edges {area.Width}x{area.Height}: {edges}/{trials}, middle {middle}, LRTB {string.Join('/',sides)}");
            int social=0, near=0;
            for(int k=0;k<400;k++)
            {
                List<Arrivals.Visitor> crowd=[new(new(area.Left+area.Width/2,area.Top+area.Height/2),true,true)];
                for(int j=1;j<6;j++)
                {
                    var p=Arrivals.Pick(area,crowd.ToArray(),random);
                    if(Arrivals.Margin(area,p)<0 || crowd.Any(v=>Math.Abs(v.Feet.X-p.X)<84 && Math.Abs(v.Feet.Y-p.Y)<96))
                        throw new Exception("blocked visitor");
                    if(Arrivals.Margin(area,p)<=band) social++;
                    if(crowd.Any(v=>double.Hypot(v.Feet.X-p.X,v.Feet.Y-p.Y)<120)) near++;
                    crowd.Add(new(p,true,true));
                }
            }
            check(social>1680 && near>150,$"six visitors {area.Width}: {social}/2000 edges, {near} near");
        }
    }

    static void SittingChecks(Rectangle area, Edge floor, Action<bool,string> check)
    {
        const Pose pose=Pose.Sit;
        string sequence=Animations.Info(pose).Beats;
        check(sequence.Length==80 && sequence.StartsWith("00") && sequence.EndsWith("00"),"entire seated cycle");
        static int Crown(Bitmap image)
        {
            for(int y=0;y<88;y+=2)
                for(int x=0;x<72;x+=2)
                    if(image.GetPixel(x,y).A!=0)return y;
            return 88;
        }
        foreach(int id in Roster.Ids)
        {
            string name=Roster.Keys[id];
            var still=Sprites.Frame(id,Pose.Stand,0,false);
            var frames=Enumerable.Range(0,Sprites.CelCount(id,pose)).Select(i=>Sprites.Frame(id,pose,i,false)).ToArray();
            var seen=new HashSet<string>();
            for(int i=0;i<frames.Length;i++)
            {
                var px=frames[i];var mirror=Sprites.Frame(id,pose,i,true);
                if(!Enumerable.Range(0,72).Any(x=>px.GetPixel(x,87).A!=0))
                    throw new Exception($"above floor {name} {i}");
                using var stream=new MemoryStream();
                px.Save(stream,System.Drawing.Imaging.ImageFormat.Png);
                if(!seen.Add(Convert.ToBase64String(stream.ToArray())))throw new Exception($"duplicate sit {name} {i}");
                for(int y=0;y<88;y+=2)for(int x=0;x<72;x+=2)
                    if(px.GetPixel(x,y)!=mirror.GetPixel(71-x,y) || i==0 && px.GetPixel(x,y)!=still.GetPixel(x,y))
                        throw new Exception($"sit seam {name} {i}");
            }
            check(Crown(frames[4])-Crown(still)>=10,"lowered and grounded "+name);
            var actor=new Flight(id,id+1346) { ChooseGesture=_=>Pose.Hum };
            actor.Spawn(area);
            var origin=(actor.B.X,actor.B.Y);
            actor.Perform(pose,area);
            for(int k=0;k<sequence.Length;k++)
            {
                if(!actor.Seated || actor.Busy || actor.DisplayFrame!=sequence[k]-'0' || (actor.B.X,actor.B.Y)!=origin)
                    throw new Exception($"seat drift {name} {k}");
                actor.Tick([floor],area,.1,false);
            }
            check(actor.DisplayPose==Pose.Idle && actor.B.Ground==null && (actor.B.X,actor.B.Y)==origin,"gets up "+name);
            bool natural=false;
            for(int seed=0;seed<40 && !natural;seed++)
            {
                var idle=new Flight(id,seed+id*41){ChooseGesture=_=>Pose.Yawn};
                idle.Spawn(area);
                for(int k=1;k<240 && idle.State==Pose.Idle;k++)
                {
                    idle.Tick([floor],area,.1,false);
                    if(!idle.Seated)continue;
                    if(k<120) throw new Exception("premature sit");
                    for(int t=0;t<80;t++)idle.Tick([floor],area,.1,false);
                    natural=idle.DisplayPose==Pose.Idle && (idle.B.X,idle.B.Y)==origin;
                    break;
                }
            }
            check(natural,"natural full-length idle seat "+name);
        }
        var rail=new Edge(121,100,1060,350);
        Flight? sitting=null;
        for(int seed=0;seed<60 && sitting==null;seed++)
        {
            var a=new Flight(9,seed){ChooseGesture=_=>Pose.Hum};
            a.Spawn(area);a.RestOn([rail,floor],area);
            for(int i=0;i<270 && a.B.Ground!=floor;i++)
            {
                a.Tick([rail,floor],area,.1,false);
                if(a.Seated && a.State==Pose.Stand && a.B.Ground==rail){sitting=a;break;}
            }
        }
        var ledge=sitting??throw new Exception("no natural ledge sit");
        double start=ledge.B.X;
        rail=rail with {Left=112, Right=1072, Y=354};
        ledge.Tick([rail,floor],area,.1,false);
        check(ledge.Seated && ledge.B.X==start+12 && ledge.B.Y==354,"seated follows window");
        for(int t=1;t<80;t++)ledge.Tick([rail,floor],area,.1,false);
        check(ledge.DisplayPose==Pose.Stand && ledge.B.Ground==rail,"stand up on window");
        ledge.Perform(pose,area);ledge.Tick([floor],area,.1,false);
        check(ledge.DisplayPose==Pose.Look && ledge.B.Ground==null,"lost support interrupts sit");
        ledge.Perform(pose,area);ledge.Hold(false);
        check(!ledge.Seated && ledge.DisplayPose==Pose.Grab,"grab interrupts sit");
        ledge.Perform(pose,area);ledge.PlayCue(new Cue(220,310,-1,Pose.Skill));
        check(!ledge.Seated && ledge.DisplayPose==Pose.Skill && ledge.OnStage,"scene interrupts sit");
    }

    static void GestureChecks(Rectangle area, Edge floor, Action<bool,string> check)
    {
        check(Roster.Visits.Count==Roster.Count && Encore.Titles.Distinct().Count()==Roster.Count, "individual entrance, exit and encore");
        foreach(int id in Roster.Ids)
        {
            var actor=new Flight(id,37+id) { ChooseGesture = last => last==Pose.Stretch ? Pose.Yawn : Pose.Stretch };
            actor.Spawn(area);
            var origin=(actor.B.X,actor.B.Y);
            for(int beat=0;beat<104 && actor.DisplayPose==Pose.Idle;beat++) actor.Tick([floor],area,.1,false);
            check(actor.State==Pose.Idle && actor.DisplayPose==Pose.Stretch && actor.DisplayAge==0 &&
                actor.DisplayFrame==0 && (actor.B.X,actor.B.Y)==origin && !actor.Busy, "ambient stretch "+Roster.Keys[id]);
            actor.Hold(false);
            if(actor.DisplayPose!=Pose.Grab || actor.DisplayAge!=0) throw new Exception("gesture held");
            actor.Perform(Pose.Encore,area);
            for(int i=0;i<Animations.Info(Pose.Encore).Beats.Length;i++)
            {
                if(actor.DisplayPose!=Pose.Encore || actor.DisplayFrame!=Animations.Frame(Pose.Encore,.1*i,id))
                    throw new Exception("encore drift");
                actor.Tick([floor],area,.1,false);
            }
            check(actor.DisplayPose==Pose.Idle && actor.Age==0,"encore releases "+Roster.Keys[id]);
        }
        check(Animations.Sequence(30,Pose.Trick).Distinct().SequenceEqual("012") &&
            Animations.Sequence(30,Pose.Trick).EndsWith("2222"),"phoenix stays alight");
        var rail=new Edge(107,150,1100,360);
        var walker=new Flight(1,38) { ChooseGesture=_=>Pose.Hum };
        walker.Spawn(area); walker.RestOn([rail,floor],area,true);
        for(int i=0;i<400 && walker.DisplayPose!=Pose.Hum;i++) walker.Tick([rail,floor],area,.1,false,true);
        check(walker.DisplayPose==Pose.Hum && walker.B.Ground==rail,"gesture on a real support");
        walker.Tick([floor],area,.01,false);
        check(walker.DisplayPose==Pose.Look && walker.B.Ground==null,"losing support cancels gesture");
    }

    static void CostumeChecks(Action<bool,string> check)
    {
        // Read the actual exported cels in logical (2 x 2) pixels.
        static int Rgb(Bitmap b,int x,int y) => b.GetPixel(2*x,2*y).ToArgb() & 0xffffff;
        static int Count(Bitmap b,int rgb,int top,int bottom,int left=0,int right=36)
        {
            int count=0;
            for(int y=top;y<bottom;y++) for(int x=left;x<right;x++)
                if(Rgb(b,x,y)==rgb) count++;
            return count;
        }
        // Read the result after export. A palette change must reach the alternate
        // poses, but the colours of the three worlds must stay distinct.
        Bitmap Cel(string key,Pose pose,int f=0)=>Sprites.Frame(Roster.Find(key),pose,f,false);
        foreach(var p in new[]{Pose.Stand,Pose.Idle,Pose.Cruise,Pose.Sit})
        {
            int f=p==Pose.Sit ? 4 : 0;
            var bow=Cel("Sekibanki",p,f);
            check(Count(bow,0x5759bd,0,18)+Count(bow,0x282367,0,18)>14,$"Sekibanki blue hair bow {p}");
            var checks=Cel("Sumireko",p,f);
            check(Count(checks,0xd9acd5,26,44)>4 && Count(checks,0x633f7d,26,44)>4,$"Sumireko plaid {p}");
            var tights=Cel("Clownpiece",p,f);
            check(Count(tights,0xf53a45,36,44)>1 && Count(tights,0x3885c3,36,44)>1,$"Clownpiece mismatched tights {p}");
        }
        using(var trio=new Bitmap(Path.Combine(AppContext.BaseDirectory,"Sprites","Hecatia","Special","fx","07.png")))
            foreach(int hair in new[]{0x3969d4,0xf4bd3f,0xbb2533})
                check(Count(trio,hair,0,trio.Height/2,0,trio.Width/2)>12,$"Hecatia world hair {hair:x6}");
        int eirin=Roster.Find("Eirin"), mokou=Roster.Find("Mokou");
        foreach(string name in new[]{"Satori","Koishi"})
        {
            int id=Roster.Find(name);
            int shine=name=="Satori"?0xff9884:0x9cffff, cord=name=="Satori"?0xf53a45:0x4cade2;
            foreach(var p in new[]{Pose.Stand,Pose.Idle,Pose.Think,Pose.Walk,Pose.Sit})
            for(int f=0;f<Sprites.CelCount(id,p);f++)
            {
                var b=Sprites.Frame(id,p,f,false);
                // Check both pairs of lobes and the notch between them.
                bool Heart(int x,int halfWidth)=>Enumerable.Range(6,22).Any(y=>
                    Rgb(b,x-halfWidth,y)==shine && Rgb(b,x+halfWidth-1,y)==shine &&
                    Rgb(b,x,y)!=cord && Rgb(b,x,y+2)==cord);
                check(Heart(5,3) && Heart(31,3) && Count(b,0xfff9aa,27,42,10,17)>=1,
                      $"{name} two heart loops and gold clasp {p} {f}");
            }
        }
        int yuuka=Roster.Find("Yuuka");
        foreach(var p in new[]{Pose.Stand,Pose.Idle,Pose.Think,Pose.Walk,Pose.Cruise,Pose.Hover,Pose.Sit,
                              Pose.Approach,Pose.Dash,Pose.Sun,Pose.Rain,Pose.Breeze,Pose.Snow,Pose.Rest})
        for(int f=0;f<Sprites.CelCount(yuuka,p);f++)
        {
            var b=Sprites.Frame(yuuka,p,f,false);
            // Both edges of the lining must be visible beyond the hair.
            // The hook follows the left wrist as she lowers herself.
            check(Count(b,0x8b68a6,6,26,0,7)>=3 && Count(b,0x8b68a6,10,33,31,35)>=6 &&
                  Count(b,0x543969,26,40,4,10)>=3 && Count(b,0xffffff,0,18,4,30)>=10,
                  $"Yuuka open parasol and hook {p} {f}");
        }
        // The two hands straddle a short length of exposed shaft. A stride
        // moves the whole assembly vertically without swinging either wrist.
        var standing=Sprites.Frame(yuuka,Pose.Stand,0,false);
        check(Rgb(standing,14,22)==0xffe6de && Rgb(standing,12,25)==0xffe6de &&
              Rgb(standing,14,23)==0xd9bff1, "Yuuka two hands around the shaft");
        for(int f=0;f<Sprites.CelCount(yuuka,Pose.Walk);f++)
        {
            var walking=Sprites.Frame(yuuka,Pose.Walk,f,false);
            int dip=Stride.At(f).Dip;
            bool steady=true;
            for(int y=0;y<=30;y++)
            for(int x=0;x<36;x++)
            {
                int ink=Rgb(standing,x,y);
                bool parasol=ink is 0x543969 or 0x8b68a6 or 0xb290cb or 0xd9bff1 or 0xf3e4ff;
                if(parasol || (y is >=20 and <=25 && x is >=10 and <=23))
                    steady &= Rgb(walking,x,y+dip)==ink;
            }
            check(steady,$"Yuuka steady grip and canopy {f}");
        }
        int ferry=Roster.Find("Komachi");
        foreach(var p in new[]{Pose.Idle,Pose.Stand,Pose.Think,Pose.Walk,Pose.Sit,Pose.Hover})
        for(int f=0;f<Sprites.CelCount(ferry,p);f++)
        {
            var b=Sprites.Frame(ferry,p,f,false);
            // Silver crescent above the far shoulder, capped haft by the other hip.
            check(Count(b,0xffffff,0,20,0,11)+Count(b,0xd7e0f2,0,20,0,11)>=12 &&
                  Count(b,0xe9ac44,26,40,29,35)>=1 && Count(b,0x9cffff,36,44,29,36)==0,
                $"Komachi carries one scythe {p} {f}");
        }
        foreach (var p in new[]{Pose.Idle,Pose.Stand,Pose.Cruise,Pose.Walk,Pose.Grab,Pose.Rest})
        {
            for(int f=0;f<Sprites.CelCount(eirin,p);f++)
            {
                var b=Sprites.Frame(eirin,p,f,false);
                check(Count(b,0x283e90,0,12)>30 && Count(b,0xf53a45,0,12)>=16 &&
                    Count(b,0xffffff,0,12)>=4, $"navy cap, cross and stars {p} {f}");
                b=Sprites.Frame(mokou,p,f,false);
                int seals=0;
                for(int y=28;y<40;y++) for(int x=6;x<30;x++)
                    if(Rgb(b,x,y) is 0xa02038 or 0xf53a45 &&
                        Rgb(b,x-1,y)==0xffffff && Rgb(b,x+1,y)==0xffffff) seals++;
                check(seals >= 2, $"red marks on white seals {p} {f}");
            }
        }
        // On the resting keys the red cloth should widen at the knee, then
        // gather independently above each shoe. Count only the cloth palette.
        foreach(var pose in new[]{Pose.Stand,Pose.Idle})
        for(int f=0;f<3;f++)
        {
            var b=Sprites.Frame(mokou,pose,f,false);
            bool Cloth(int x,int y)=>Rgb(b,x,y) is 0xee5050 or 0xc8223e or 0x971631 or 0x581932;
            int Width(int y)
            {
                // Measure the outline, including the paper patches inside it.
                var row=Enumerable.Range(0,36).Where(x=>Cloth(x,y)).ToArray();
                return row.Length==0?0:row[^1]-row[0]+1;
            }
            check(Width(33)>Width(28) && Width(33)>Width(36) && Width(36)>Width(37) &&
                Width(37)>Width(38) && Width(38)>Width(39) &&
                Enumerable.Range(0,36).All(x=>Cloth(x,39)==(x is >=14 and <=16 or >=19 and <=21)),
                $"gathered red cuffs {pose} {f}");
        }
        var outfit=Sprites.Frame(eirin,Pose.Stand,0,false);
        check(Count(outfit,0xd43148,21,27,10,18)>4 && Count(outfit,0x283e90,21,27,18,26)>4 &&
              Count(outfit,0x283e90,28,33,9,18)>4 && Count(outfit,0xd43148,28,33,18,27)>4,
              "Eirin reverses colors at waist");
        foreach (var (key,color) in new[]{("Lunasa",0xf53a45),("Merlin",0x387cd0),("Lyrica",0x3fcc79)})
            check(Count(Sprites.Frame(Roster.Find(key),Pose.Idle,0,false),color,0,6)>=4,key+" hat emblem");
    }

    static void SpringChecks(Action<bool,string> check)
    {
        var idle = Animations.Info(Pose.Idle).Beats;
        var tails = Animations.Sequence(CastArt.Chen, Pose.Idle);
        check(tails.Distinct().Count()==7 && tails.Select(c=>c>'2'?'0':c).SequenceEqual(idle),
            "tail holds preserve breathing and blink");
        var rest = Sprites.Frame(CastArt.Chen, Pose.Idle, 0, false);
        for (int n=3; n<=6; n++)
        {
            var cel = Sprites.Frame(CastArt.Chen, Pose.Idle, n, false);
            bool left=false, right=false;
            for (int x=0;x<36;x++) for (int y=0;y<44;y++)
            {
                if (cel.GetPixel(2*x,2*y)==rest.GetPixel(2*x,2*y)) continue;
                if (y<18 || y>27 || x is >=8 and <=27) throw new Exception("idle body moved with tails");
                if (x<8) left=true; else right=true;
            }
            check(left && right, "independent tail cel " + n);
        }
        foreach (var pose in new[]{Pose.Idle, Pose.Cruise, Pose.Walk, Pose.Swing, Pose.Flourish})
        {
            for (int n=0; n<3; n++)
            {
                var hair = Sprites.Frame(19, pose, n, false);
                for (int y=12;y<=23;y++) for (int x=10;x<=22;x++)
                    if (hair.GetPixel(2*x,2*y).A==0) throw new Exception($"hair gap {pose} {n} at {x},{y}");
            }
            check(true, "continuous back hair " + pose);
        }
        for(int beat=0;beat<Animations.Info(Pose.Special).Beats.Length;beat++)
        {
            var d = Stages.Sample(18, Pose.Special, 0, beat*.1, false);
            if (d.Overlay == null) throw new Exception("missing extended cel " + beat);
            for (int x=18; x<=40; x++)
                if (!Enumerable.Range(0,d.Overlay.Height/2).Any(y=>d.Overlay.GetPixel(d.Anchor.X+2*x,2*y).A>0))
                    throw new Exception($"incomplete arc {beat} at {x}");
        }
        check(true, "full reach on all held frames");
    }

    static void PlaceChecks(Action<bool,string> check)
    {
        var area=new Rectangle(-1600,-420,1280,800);
        var random=new Random(327);
        check(Landmark.All.Length==21 && Landmark.All.Select(p=>p.Host).Distinct().Count()==21 &&
            Landmark.For(4)==null,"21 distinct hosts");
        foreach(var l in Landmark.All)
        {
            check(l.Guests.Length>=3 && !l.Guests.Contains(l.Host) && l.Guests.All(Roster.Ids.Contains)
                && Enumerable.Range(0,100).Count(i=>Colony.CanOpen(l,i,false,true,true))==l.Chance
                && !Colony.CanOpen(l,0,true,true,true) && !Colony.CanOpen(l,0,false,false,true)
                && !Colony.CanOpen(l,0,false,true,false),l.Title+" eligible visitors and automatic gates");
            var frames=new HashSet<string>();
            for(int i=0;i<Landmark.Frames;i++)
            {
                string path=Path.Combine(AppContext.BaseDirectory,l.FileName(i));
                using var image=new Bitmap(path);
                if(image.Size!=new Size(288,192))throw new Exception(path);
                if(i<32)frames.Add(Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(path))));
                for(int x=0;x<288;x+=2)if(image.GetPixel(x,0).A!=0||image.GetPixel(x,190).A!=0)throw new Exception("vertical trim "+path);
                for(int y=0;y<192;y+=2)if(image.GetPixel(0,y).A!=0||image.GetPixel(286,y).A!=0)throw new Exception("horizontal trim "+path);
            }
            check(frames.Count==32,l.Title+" distinct weather and guest frames, no cut edges");
        }
        foreach(int x in new[]{area.Left+36,area.Right-36,area.Left+268})
        foreach(int y in new[]{area.Top+88,area.Bottom,area.Top+416})
        {
            var p=Landmark.Seat(area,new Point(x,y),[]);
            var stage=Landmark.Bounds(area,p);
            var q=Landmark.Nearby(area,p,[p],random);
            check(area.Contains(stage) && stage.Contains(p) && q is Point guest &&
                Arrivals.Margin(area,guest)>=8 && double.Hypot(p.X-guest.X,p.Y-guest.Y)<=PlaceVisit.Radius &&
                (Math.Abs(guest.X-p.X)>=84 || Math.Abs(guest.Y-p.Y)>=96),"landmark seats "+x+" "+y);
        }
        check(!Landmark.Fits(new Rectangle(0,0,240,120)) && Landmark.Fits(new Rectangle(0,0,300,204)),"skip tiny work areas");
        var climate=new Climate();
        int[] set=[4,5,6,7,8,10,11,12,13,17,22,23,29,30];
        var manor=Landmark.For(9)!;
        int baseline=0,closer=0;
        for(int t=0;t<5000;t++)
        {
            if(manor.Welcomes(climate.Pick(set,random)))baseline++;
            if(manor.Welcomes(climate.Pick(set,random,manor)))closer++;
        }
        check(closer>baseline+800 && closer<4900 && climate.Pick([],random,manor)==-1,
            "visitors weighted without forcing extra guests");
        using var visit=new PlaceVisit(manor,new Point(-1200,0),area,0);
        check(!visit.Arrive(0,visit.Origin,2) && !visit.Arrive(5,new Point(-980,0),2) &&
            visit.Arrive(5,visit.Origin,2) && !visit.Arrive(5,visit.Origin,3) && visit.Frame(3)==21 &&
            visit.Frame(6)<16 && visit.Frame(89.8)>=32,"one welcome per local guest and a closing curtain");
    }

    static void StoryChecks(Action<bool, string> check)
    {
        var area = Screen.PrimaryScreen!.WorkingArea;
        int x = area.Left + area.Width / 2 - 72, y = area.Top + area.Height / 2 + 52;
        using var thief = new Pet(1);
        using var librarian = new Pet(6);
        using var obstacle = new Pet(3);
        var climate = new Climate();
        var story = new Stories();
        List<Pet> pets = [thief, librarian];
        void Place(Pet p, int dx)
        {
            p.Spawn([]); p.B.X = x + dx; p.B.Y = y; p.Remaining = 30;
        }
        Place(thief, 0); Place(librarian, -96);
        double now = 0;
        void Tick(int count, int[]? manual = null)
        {
            for (int i = 0; i < count; i++)
            {
                now += .1; story.Tick(pets, now, .1, 6, climate, true, i == 0 ? manual : null);
                foreach (var p in pets) p.F.Tick([], area, .1, false, story.Playing);
            }
        }
        climate.Tick(new DateTime(2026, 12, 16, 23, 0, 0), 0);
        Tick(51); check(!story.Playing, "quiet hours suppress chases");
        climate.Tick(new DateTime(2026, 12, 16, 12, 0, 0), 0);
        Tick(39); check(!story.Playing, "wait for proximity");
        Tick(2); check(story.Playing && thief.F.OnStage && librarian.F.OnStage, "automatic pursuit");
        thief.Show(); librarian.Show();
        Tick(21);
        check(thief.OwnedForms.Length == 0, "story art waits for the display beat");
        story.Present();
        check(thief.OwnedForms.Length == 1 && story.Includes(thief) && !story.Includes(obstacle),
            "only participants share the stage");
        check(thief.F.OnStage && librarian.F.OnStage && (thief.B.X!=x || librarian.B.X!=x-96),"theft scene starts moving");
        var stop = librarian.B.X;
        thief.F.Hold(true); Tick(1);
        check(thief.OwnedForms.Length == 0, "scene interruption clears foreground");
        thief.Hide(); librarian.Hide();
        check(!story.Playing && thief.F.State == Pose.Swing && !librarian.F.OnStage && librarian.B.X == stop && !librarian.F.HiddenCue, "grab stops moving partner in place");
        Place(thief, 0); Place(librarian, -96); Tick(50);
        check(!story.Playing, "chase cooldown");
        Tick(1, [6, 1]); check(thief.F.OnStage, "reverse order manual replay");
        Tick(87); check(!story.Playing && pets.All(v => v.Idle && !v.F.HiddenCue), "chase returns to idle");
        Place(thief, 0); Place(librarian, -96); Place(obstacle, 0); pets.Add(obstacle);
        Tick(1, [1, 6]); check(story.Playing && !thief.F.OnStage && thief.F.State == Pose.Treasure, "blocked route uses compact story");
        Tick(16); check(!story.Playing && thief.F.State == Pose.Trick, "compact second cue");

        check(Stories.MissingPartner([12,21],-1)==20 && Stories.MissingPartner([17,16],-1)==15 &&
            Stories.MissingPartner([17,16],15)==-1 && Stories.MissingPartner([11,12,17],-1)==-1, "complete a trio without repeats");
        using var violin = new Pet(15);
        using var brass = new Pet(16);
        using var keys = new Pet(17);
        story = new Stories();
        pets = [keys, violin, brass];
        Place(violin,96); Place(brass,0); Place(keys,-96);
        Tick(43);
        check(story.Name=="骚灵三重奏" && pets.All(p=>p.F.OnStage), "natural concert before duo or tea");
        keys.F.Hold(true); Tick(1);
        check(!story.Playing && !brass.F.OnStage && !violin.F.OnStage, "concert interrupted");

        using var ice=new Pet(4);
        using var maid=new Pet(8);
        using var reverse=new Pet(78);
        pets=[reverse,ice,maid];story=new Stories();
        Place(ice,-96); Place(maid,0); Place(reverse,96);
        Tick(44);
        check(story.Name=="冰球不肯落地" && pets.All(p=>p.F.OnStage),"natural crossover before a pair");
        reverse.F.Hold(true); Tick(1);
        check(!story.Playing && pets.All(p=>!p.F.OnStage && !p.F.HiddenCue),"interrupt crossover without stale sprites");

        // Force every compact scene, even pairs that normally use a chase.
        foreach (int a in Roster.Ids) foreach (int b in Roster.Ids.Where(b => b > a && Stories.Has(a,b)))
        {
            using var first = new Pet(a);
            using var second = new Pet(b);
            pets = [first, second, obstacle];
            story = new Stories();
            Place(first, 0); Place(second, -96); Place(obstacle, 0);
            Tick(1, [a,b]);
            if (!story.Playing || first.F.OnStage || second.F.OnStage)
                throw new Exception($"expected compact story {a}/{b}");
            Tick(16);
            if (story.Playing || first.F.Age > .2 || second.F.Age > .2) throw new Exception($"missing second cue {a}/{b}");
            Tick(50);
            check(first.F.State == Pose.Idle && second.F.State == Pose.Idle, $"compact cast returns {a}/{b}");
        }
    }

    static void ChaseChecks(Action<bool, string> check)
    {
        var area = new Rectangle(-1200, 0, 1200, 900);
        var safe = Rectangle.Inflate(area,-8,-8);
        check(Enumerable.Range(61,29).All(id=>Chase.Duets.Any(p=>p.Ids.Contains(id)) &&
            Chase.Groups.Any(p=>p.Ids.Contains(id)) && Landmark.All.Any(l=>l.Welcomes(id) || l.Host==id)),
            "a scripted duet, an ensemble and a landmark for every debut");
        check(Chase.Duets.Length==151 && Chase.Groups.Length==83 && Chase.Jam.Length==6,"complete play catalogue");
        var newShows=Crossroads.Bill;
        check(newShows.Length==32 && newShows.All(s=>s.Section==Section.Crossroads && s.Ids.Distinct().Count()==s.Ids.Length) &&
            newShows.Where(s=>s.Ids.Length>2).SelectMany(s=>s.Ids).Distinct().Order().SequenceEqual(Roster.Ids),
            "all 90 in a new ensemble");
        check(Enumerable.Range(2,5).Select(n=>newShows.Count(s=>s.Ids.Length==n)).SequenceEqual(new[]{8,8,6,6,4}),
            "crossroads counts by stage size");
        check(Colony.GatherOptions([4],-1,3,null).Any(s=>s.Key=="iceball") &&
            !Colony.GatherOptions([4],8,3,null).Any(s=>s.Key=="iceball") &&
            !Colony.GatherOptions([4],-1,3,"iceball").Any(s=>s.Key=="iceball") &&
            Colony.GatherOptions([4,1],-1,2,null).Length==0 &&
            Colony.GatherOptions([4,8],-1,3,null).All(s=>s.Ids.Length<=3),
            "arrival plans respect capacity, departures and the previous play");
        foreach(var cornerFeet in new[]{new Point(-1150,104),new Point(-56,886)})
        {
            List<Point> feet=[cornerFeet];
            var rng=new Random(701);
            for(int k=1;k<6;k++)
            {
                Point p=Colony.GatherSpot(area,feet.ToArray(),[],rng)??throw new Exception("no room for gathering "+k);
                if(!safe.Contains(new Rectangle(p.X-36,p.Y-88,72,88)) ||
                    feet.Any(q=>double.Hypot(q.X-p.X,q.Y-p.Y)>300 || Math.Abs(q.X-p.X)<84 && Math.Abs(q.Y-p.Y)<96))
                    throw new Exception("crowded arrival "+k);
                feet.Add(p);
            }
            check(true,"six free arrival slots at "+cornerFeet);
        }
        int count=0;
        var tapes=Chase.All.ToDictionary(s=>s.Key,s=>LinkTape.Read(s));
        var teaTape=tapes["tea"];
        bool Rejects(LinkTape bad)
        {
            try { bad.Validate(Chase.Groups.Single(c=>c.Key=="tea"),"fixture"); return false; }
            catch(InvalidDataException) { return true; }
        }
        var badRow=teaTape.Tracks[0].ToArray();
        badRow[0]=badRow[0] with { Cel=9999 };
        check(Rejects(teaTape with {Tracks=null!}) && Rejects(teaTape with {Art=null!}) &&
              Rejects(teaTape with {Tracks=[null!,..teaTape.Tracks[1..]]}) &&
              Rejects(teaTape with {Tracks=[badRow,..teaTape.Tracks[1..]]}) &&
              Rejects(teaTape with {Tracks=teaTape.Tracks[1..]}),"malformed link tracks rejected before staging");
        using(var restored=Performance.Decode(teaTape.Art[0],true))
            check(Performance.Decode("?",false)==null && Performance.Decode("AAAA",true)==null && restored!=null,
                "broken foreground drops one exposure only");
        foreach(int a in Roster.Ids) foreach(int b in Roster.Ids.Where(b=>b>a))
        {
            var c=Chase.PairFor(b,a);
            if (!c.Ids.SequenceEqual(new[]{a,b}) || c.Key!=Chase.PairFor(a,b).Key)
                throw new Exception($"invalid pair {a} {b}");
            foreach(var (row,index) in tapes[c.Key].Tracks.Select((r,i)=>(r,i)))
                if(row.Any(q=>q.Frame(c.Ids[index])>=Sprites.CelCount(c.Ids[index],q.Pose)))
                    throw new Exception($"missing cel {a} {b}");
            count++;
        }
        check(count==4005,"all 4005 duets including improvised scores");
        // The six-person class with Nue present needs different cues from the
        // full poster cast of six. A missing host must not open the temple.
        check(!Chase.Fits("sutra",[54,55,60]) && !Chase.Fits("palace",[50,51,51]),
            "temple host and unique guest rules");
        var dreamPoster=Chase.PairFor(29,85);
        var guestDream=Colony.PlayCaption(dreamPoster with { Ids=[0,85] });
        check(guestDream.Contains(Roster.Names[0]) && !guestDream.Contains("辉夜") &&
              Chase.All.All(c=>Colony.PlayCaption(c)==c.Caption),"news follows the sleeper and preserves poster captions");
        foreach(int[] guests in new int[][]{[51,52,53],[50,51,53],[50,52,53],[54,59,60],[55,56,58,59],[54,55,56,57,59,60],
            [54,59,65],[66,67,70],[3,62,63,64],[27,84,88,89]})
        {
            var variant=Chase.Find(guests.Reverse()) ?? throw new Exception("missing alternate cast");
            var report=Colony.PlayCaption(variant);
            check(report!=variant.Caption,"news covers alternate cast "+variant.Key);
            if(variant.Key=="palace")
                check(report.Contains("觉")==guests.Contains(50) && report.Contains("阿燐")==guests.Contains(51) &&
                      report.Contains("阿空")==guests.Contains(52) && report.Contains("恋")==guests.Contains(53),
                      "palace news names only the actors present");
            var tape=LinkTape.Read(variant);
            var starts=guests.Select((_,i)=>new Point(-600+(2*i-guests.Length+1)*48,600)).ToArray();
            check(variant.Ids.SequenceEqual(guests) && tape.Tracks.Length==guests.Length &&
                  tape.Art.Distinct().Count()>=12 && tape.Tracks.Select((track,i)=>track.Length==Chase.Beats &&
                  track.All(q=>q.Frame(guests[i])<Sprites.CelCount(guests[i],q.Pose))).All(ok=>ok) &&
                  Performance.Arrange(tape.Tracks,area,starts,[])!=null,"alternate cast "+string.Join(",",guests));
        }
        foreach (var score in Chase.All)
        {
            var ids=score.Ids;
            var tape=tapes[score.Key];
            if(score.Section==Section.Crossroads || score.Key is "petals" or "flowerraid" or "duet02x24" or "duet68x69")
            {
                int overlap=0;
                for(int i=0;i<Chase.Beats;i++)
                {
                    var marks=tape.Tracks.Select(r=>r[i]).Where(c=>!c.Hide).ToArray();
                    bool close=marks.SelectMany((p,j)=>marks.Skip(j+1).Select(q=>
                        Math.Abs(p.X-q.X)<42 && Math.Abs(p.Y-q.Y)<50)).Any(b=>b);
                    overlap=close?overlap+1:0;
                    if(overlap>1)throw new Exception($"overlap {score.Key} at {i}");
                }
                check(tape.Tracks.All(row=>!row[^1].Hide && row.Select(q=>q.Pose).Distinct().Count()>=3),
                    "independent cast and clear finish "+score.Key);
            }
            if(score.Key is "duet31x32" or "duet00x32" or "duet14x32")
            {
                // The parasol is a prop. During the hand-off Yuuka's face
                // is on the stage image itself, under the usual eye mask.
                var stage=StageArt.Playhouse;
                for(int t=0;t<Chase.Beats;t++)
                {
                    var cue=tape.Tracks[1][t];
                    if(!CastArt.YuukaCarries(cue.Pose))continue;
                    using var stream=new MemoryStream(Convert.FromBase64String(tape.Art[t]));
                    using var layer=new Bitmap(stream);
                    check(cue.Hide && layer.GetPixel(stage.AnchorX+cue.X,stage.AnchorY+cue.Y-44-14).A==255,
                          $"Yuuka visible under separate parasol {score.Key} {t}");
                }
            }
            if(score.Section!=Section.Improvised) check(Chase.Find(ids.Reverse())==score,score.Title+" reverse lookup");
            check(tape.Art.Distinct().Count()>=12 && tape.Tracks.All(r=>r.Select(c=>c.Pose).Distinct().Count()>=2),
                score.Key+" distinct props and acting");
            foreach(int sign in new[]{-1,1})
            {
                Point[] starts=ids.Select((_,i)=>new Point(-600+sign*(2*i-ids.Length+1)*48,600)).ToArray();
                var layout=Performance.Arrange(tape.Tracks,area,starts,[]) ?? throw new Exception("missed scene "+score.Key);
                if(!safe.Contains(layout.Stage)) throw new Exception("stage bounds "+score.Key);
                for (int i=0;i<ids.Length;i++)
                {
                    var actor=new Flight(ids[i],499);actor.Spawn(area);
                    for(int t=0;t<layout.Tracks[i].Length;t++)
                    {
                        var c=layout.Tracks[i][t];actor.PlayCue(c);actor.Tick([],area,.04,false);
                        if(!actor.Busy || !actor.OnStage || actor.B.X!=c.X || actor.B.Y!=c.Y || actor.Frame!=c.Frame(ids[i]) || actor.HiddenCue!=c.Hide)
                            throw new Exception("cue drift "+score.Key);
                        var drawing=Stages.Sample(ids[i],c.Pose,actor.Frame,actor.Age,c.Face<0,shared:actor.SharedCue);
                        if(drawing.Overlay!=null)throw new Exception("solo over scene");
                        if(t<layout.LeadIn)continue;
                        var local=tape.Tracks[i][t-layout.LeadIn];
                        int dir=layout.Flip?-1:1;
                        if(c.Face!=local.Face*dir || c.X!=layout.Stage.Left+240+dir*local.X || c.Y!=layout.Stage.Top+188+local.Y)
                            throw new Exception("lost prop anchor "+score.Key);
                        if(!safe.Contains(new Rectangle(c.X-36,c.Y-88,72,88)))throw new Exception("outside stage "+score.Key);
                    }
                    actor.EndScene();
                    if(actor.State!=Pose.Idle || actor.OnStage || actor.HiddenCue) throw new Exception("stale scene");
                }
                var corner=ids.Select((_,i)=>new Point((sign>0?-40:-1160)-sign*i*96,92)).ToArray();
                var edge=Performance.Arrange(tape.Tracks,area,corner,[]);
                check(edge!=null && safe.Contains(edge.Stage),score.Key+" corner "+sign);
                check(Performance.Arrange(tape.Tracks,area,starts,[starts[0]])==null,score.Key+" clear bystander "+sign);
            }
        }
    }
    static void SupportChecks(Rectangle area, Edge floor, Action<bool, string> check)
    {
        Edge rail = new(71, 80, 300, 360);
        var parts = Desktop.Clip(rail, [new Rectangle(180, 340, 20, 100)]).ToList();
        var rider = new Body { X = 250, Y = rail.Y, Ground = parts[1] };
        check(rider.Follow(parts) && rider.X == 250, "equal ledge fragments never carry a stationary sitter");
        var moved = Desktop.Clip(rail with { Left = 100, Right = 320 }, [new Rectangle(190, 340, 40, 100)]).ToList();
        check(rider.Follow(moved) && rider.X == 270, "follow the window, not the changing mask");
        check(!rider.Follow([moved[0]]) && rider.X == 270 && rider.Ground == null, "occlusion breaks support");

        var landing = new Edge(72,120,680,456) { WindowLeft=120, WindowRight=680 };
        Flight ApproachRail(Func<int,Edge> sample)
        {
            var flyer=new Flight(1,99){LandingSlot=.5};
            flyer.Spawn(area); flyer.B.X=300; flyer.B.Y=192;
            flyer.RestOn([landing],area);
            for(int t=0;t<100 && flyer.State==Pose.Approach;t++)
                flyer.Tick([t==0 ? landing : sample(t)],area,.1,false);
            return flyer;
        }
        var clipped=ApproachRail(_=>landing with { Left=264 });
        check(clipped.State==Pose.Land && clipped.B.X==400 && clipped.B.Ground?.Left==264,
            "approach survives unrelated clipping");
        var resized=ApproachRail(_=>landing with { Right=628, WindowRight=628 });
        check(resized.State==Pose.Land && resized.B.X==400, "resize keeps the reserved seat");
        var carried=ApproachRail(t=>landing with { Left=120+t, Right=680+t, WindowLeft=120+t, WindowRight=680+t, Y=456+t });
        check(carried.State==Pose.Land && carried.B.X>400 && carried.B.X-400==carried.B.Y-456,
            "approach tracks a small translation until touchdown");
        check(ApproachRail(_=>landing with { Left=432 }).State==Pose.Idle &&
              ApproachRail(_=>landing with { Id=77 }).State==Pose.Idle &&
              ApproachRail(_=>landing with { Y=584 }).State==Pose.Idle,
            "blocked, closed or distant landing never steals another edge");

        var below = floor with { Y = 1800 };
        var falling = new Body { X = 280, Y = 1200, Vy = 100 };
        falling.Step([floor, below], .008, 0);
        check(falling.Ground == null && falling.Y > 1200, "never land on upper display from below");
        falling.Y = 1799;
        falling.Step([floor, below], .02, 0);
        check(falling.Ground == below && falling.Follow([floor, below]) && falling.Y == 1800, "stacked displays keep distinct floors");

        Edge narrow = new(75, 200, 300, 360);
        var guests = Enumerable.Range(0, 6).Select(i => new Flight(i, i)).ToArray();
        for (int i = 0; i < guests.Length; i++)
        {
            var p = guests[i];
            p.Spawn(area); p.B.X = 100 + i * 170; p.B.Y = 180;
            p.Company = () => guests.Where(q => q != p).ToArray();
            p.LandingSlot = (i + 1.0) / 7;
        }
        foreach (bool walk in new[] { false, true })
        {
            foreach (var p in guests) p.RestOn([narrow, floor], area, walk);
            var seats = guests.Select(p => p.MeetingPoint).ToArray();
            check(guests.All(p => p.State == Pose.Approach) && seats.Count(p => p.y == narrow.Y) == 1 &&
                seats.SelectMany((p,i) => seats.Skip(i+1).Select(q => Math.Abs(p.x-q.x) >= 80 || Math.Abs(p.y-q.y) >= 96)).All(v => v),
                "six separate reservations for a narrow window " + (walk ? "walk" : "rest"));
        }
        var actor = new Flight(0, 57);
        actor.Spawn(area); actor.RestOn([narrow], area);
        for (int i = 0; i < 300 && actor.B.Ground == null; i++) actor.Tick([narrow], area, .02, false);
        actor.Tick([narrow with { Y = 367 }], area, .08, false);
        check(actor.State == Pose.Look && actor.B.Y == 360 && actor.B.Ground == null, "a slow tick cannot skip the surprise");
        actor.Tick([], area, .30, false);
        check(actor.State == Pose.Shock && actor.B.Y == 360, "freeze before the fall");
        actor.Tick([], area, .52, false); actor.Tick([], area, .05, false);
        check(actor.State == Pose.Fall && actor.B.Y > 360, "fall only after the full reaction");

        actor.B.Ground = narrow;
        actor.PlayCue(new Cue(300, 440, 1, Pose.Walk));
        check(actor.B.Ground == null && actor.B.Y == 440, "stage walking frees the previous support");
        actor.PlayCue(new Cue(300, 440, 1, Pose.Grab, Hide:true));
        actor.Hold(false);
        check(actor.State == Pose.Grab && !actor.OnStage && !actor.HiddenCue, "grab a matching cue safely");
    }
    static void IdleChecks(Rectangle area, Action<bool, string> check)
    {
        // Let the real idle timer expire, including the autonomous choice and cooldown.
        var counts = new Dictionary<Pose, (int twice, int thrice)>();
        var singles = new HashSet<Pose>();
        Pose[] pool = [Pose.Special, Pose.Trick, Pose.Treasure, Pose.Skill, Pose.Flourish,
            Pose.Rain, Pose.Snow, Pose.Sun, Pose.Breeze];
        for (int i = 0; i < 900; i++)
        {
            var f = new Flight(i % Roster.Count, i) { ChooseAction = () => pool[i % pool.Length] };
            f.Spawn(area);
            f.Tick([], area, 30, false);
            var pose = f.State;
            if (!pool.Contains(pose) && pose is not (Pose.Think or Pose.Hover)) continue;
            int beats = Animations.Info(pose).Beats.Length, age = 0;
            while (f.State == pose && age < beats * 3)
            {
                if (f.Frame != Animations.Frame(pose, (age % beats) * .1, i % Roster.Count)) throw new Exception("idle phase " + pose);
                f.Tick([], area, .1, false);
                age++;
            }
            if (Animations.Solo(pose))
            {
                if (f.State!=Pose.Idle || age!=beats) throw new Exception($"solo played {age}/{beats} beats");
                singles.Add(pose);
                continue;
            }
            if (f.State != Pose.Idle || (age != beats * 2 && age != beats * 3))
                throw new Exception($"partial idle cycle {pose} {age}/{beats}");
            var (twice, thrice) = counts.GetValueOrDefault(pose);
            counts[pose] = age == beats * 2 ? (twice + 1, thrice) : (twice, thrice + 1);
        }
        foreach (var pose in pool.Append(Pose.Think).Append(Pose.Hover))
        {
            var (twice, thrice) = counts.GetValueOrDefault(pose);
            if (Animations.Solo(pose)) check(singles.Contains(pose), $"single complete performance {pose}");
            else check(twice > 0 && thrice > 0, $"idle loops {pose}: 2x={twice}, 3x={thrice}");
        }
    }

    static void TravelChecks(Rectangle area, Edge floor, Action<bool, string> check)
    {
        var lines = new List<Edge> { floor };
        foreach (var (pose, kind, original) in new[] { (Pose.Cruise, 0, 100), (Pose.Cruise, 1, 140),
                     (Pose.Walk, 0, 40), (Pose.Approach, 0, 420) })
        {
            var actor = new Flight(kind, 2109);
            const int samples = 2000;
            double total = 0, min = double.MaxValue, max = 0, farX = 0, farY = 0;
            for (int i = 0; i < samples; i++)
            {
                actor.Spawn(area);
                actor.B.X = 600;
                if (pose == Pose.Cruise) actor.Cruise(area);
                else if (pose == Pose.Approach) actor.RestOn(lines, area);
                else
                {
                    actor.B.Ground = floor; actor.B.Y = floor.Y;
                    actor.RestOn(lines, area, true);
                }
                double startY = actor.B.Y;
                if (actor.State != pose) throw new Exception("missed travel " + pose);
                double speed = 0;
                for (int j = 0; actor.State == pose && j < 100; j++)
                {
                    double x = actor.B.X, y = actor.B.Y;
                    actor.Tick(lines, area, .1, false);
                    double v = double.Hypot(actor.B.X - x, actor.B.Y - y) * 10;
                    if (j == 0) speed = v;
                    if (v > speed + 1e-6 || (actor.State == pose && Math.Abs(v - speed) > 1e-6))
                        throw new Exception("changed pace within trip " + pose);
                }
                if (actor.State == pose) throw new Exception("travel timeout " + pose);
                total += speed; min = Math.Min(min, speed); max = Math.Max(max, speed);
                double dx = Math.Abs(actor.B.X - 600), dy = Math.Abs(actor.B.Y - startY);
                if (pose == Pose.Cruise && (dx < 64 || dx > 256 || dy > 72)) throw new Exception("flight range");
                if (pose == Pose.Walk && (dx < 39.999 || dx > 160.001 || dy != 0)) throw new Exception("walk range");
                farX = Math.Max(farX, dx); farY = Math.Max(farY, dy);
            }
            double expected = original * 2.0 / 3;
            check(Math.Abs(total / samples - expected) < expected * .01 && min >= expected * .8 && max <= expected * 1.2 &&
                max - min > expected * .37, $"pace {pose} {kind} mean={total / samples:F2} target={expected:F2} range={min:F2}..{max:F2}");
            if (pose == Pose.Cruise) check(farX == 256 && farY == 72, "flight reaches 256 x 72 limits " + kind);
            if (pose == Pose.Walk) check(Math.Abs(farX - 160) < 1e-6, "walk reaches 160");
        }

        // Automatic landing offsets the target by 32px. These two heights straddle 312px.
        double landingSpeed = 0, farthest = 0;
        var f = new Flight(0, 714);
        for (int i = 0; i < 2000; i++)
        {
            f.Spawn(area);
            f.B.Y = floor.Y - 310;
            f.Tick(lines, area, 90, false);
            if (f.State != Pose.Approach) throw new Exception("missed nearby landing");
            double x = f.B.X, y = f.B.Y;
            f.Tick(lines, area, .1, false);
            landingSpeed += double.Hypot(f.B.X - x, f.B.Y - y) * 10;

            f.Spawn(area);
            f.B.Y = floor.Y - 311;
            f.Tick(lines, area, 90, false);
            if (f.State != Pose.Cruise) throw new Exception("distant landing needs a stop");
            x = f.B.X; y = f.B.Y;
            f.Tick(lines, area, 5, false);
            double distance = double.Hypot(f.B.X - x, f.B.Y - y);
            if (distance is < 71.999 or > 240.001 || f.State != Pose.Idle) throw new Exception("landing step");
            farthest = Math.Max(farthest, distance);
        }
        check(Math.Abs(landingSpeed / 2000 - 80) < .8 && farthest > 239.99,
            $"automatic landing mean={landingSpeed / 2000:F2} and distant step={farthest:F2}");
    }

    static void FaceChecks(Action<bool, string> check)
    {
        foreach (int id in Roster.Ids)
        {
            foreach (var pose in new[] { Pose.Stand, Pose.Idle, Pose.Think })
            for (int f=0; f<Sprites.CelCount(id,pose); f++)
            foreach (bool flip in new[] { false, true })
            {
                var sprite = Sprites.Frame(id,pose,f,flip);
                int Rgb(int x,int y) => sprite.GetPixel(2*(flip?35-x:x),2*y).ToArgb() & 0xffffff;
                int dx = pose == Pose.Think && id>=2 ? 1 : 0;
                int y = 13 + (id is 1 or 26 or 27 or 68 or 69 or 83 or 88 or 89 ? 2 : 0) + (f==1?1:0);
                bool closed = f==2 || pose==Pose.Idle && ((f==1 && id is 5 or 9) || id is 74 or 82 or 85);
                string label = $"{Roster.Keys[id]} {pose} frame {f} flip={flip}";
                // There must be cheek on the outer side of both lashes and pupils.
                foreach (int edge in new[]{13+dx,23+dx})
                    for (int row=0;row<4;row++)
                        if (Rgb(edge,y+row) is not (0xffe6de or 0xffb39c or 0xe8877c))
                            throw new Exception($"face edge {label} {edge},{y+row}");
                foreach (int x in new[]{14+dx,20+dx})
                {
                    if (closed)
                    {
                        if (Rgb(x+1,y+3) != (id<2 ? 0x343f4f : 0x231f35))
                            throw new Exception("missing closed lash "+label);
                        continue;
                    }
                    for (int j=0;j<3;j++)
                    {
                        int expected = id>=2 ? 0x231f35 : j<2 ? 0x1a1a1a : 0x343f4f;
                        if (Rgb(x+j,y)!=expected || Rgb(x,y+1)!=0xffffff)
                            throw new Exception($"covered eye {label} {x+j},{y}");
                    }
                }
            }
            check(true, "both eyes inside cheeks " + Roster.Keys[id]);
        }
    }

    static void StageChecks(Action<bool, string> check)
    {
        int[] pixels = [], mirror = [];
        var standard=StageArt.Tracks[(1,Pose.Arrive)];
        bool Reject(Stage candidate)
        {
            try { candidate.Validate(1,Pose.Arrive,"fx.json"); return false; }
            catch (InvalidDataException) { return true; }
        }
        check(Reject(standard with { X=[int.MinValue, ..standard.X!.Skip(1)] }) &&
            Reject(standard with { Y=[int.MaxValue, ..standard.Y!.Skip(1)] }) &&
            Reject(standard with { Width=int.MaxValue }) && !Reject(standard),
            "bad effect offsets and oversized canvases fail before rendering");
        static void ReadPixels(Bitmap cel, ref int[] dest)
        {
            var data = cel.LockBits(new Rectangle(Point.Empty,cel.Size), System.Drawing.Imaging.ImageLockMode.ReadOnly,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            try
            {
                int count = cel.Width*cel.Height;
                if (dest.Length<count) dest=new int[count];
                if (data.Stride!=cel.Width*4) throw new Exception("unexpected bitmap layout");
                System.Runtime.InteropServices.Marshal.Copy(data.Scan0, dest, 0, count);
            }
            finally { cel.UnlockBits(data); }
        }
        check(Roster.Ids.All(k => Animations.Solos.All(p => StageArt.Tracks.TryGetValue((k,p),out var t) &&
            t.Count==16 && t.Light.Distinct().SequenceEqual(Stage.Indices))), "450 complete solo scores");
        foreach (var ((id, pose), stage) in StageArt.Tracks)
        {
            if (pose is Pose.Arrive or Pose.Depart)
            {
                int seam = pose == Pose.Arrive ? stage.Body.Length - 1 : 0;
                var resting = Stages.Sample(id, pose, 0, seam * .1, false);
                var idle = Sprites.Frame(id, Pose.Idle, 0, false);
                if (resting.Shift != Point.Empty || resting.Overlay != null) throw new Exception("misaligned idle seam");
                for (int y = 0; y < 88; y += 2) for (int x = 0; x < 72; x += 2)
                    if (resting.Body.GetPixel(x, y) != idle.GetPixel(x, y)) throw new Exception("visit does not match idle");
                check(stage.Body.Distinct().Count() >= 3 && stage.Count == 10, $"visit seam {Roster.Keys[id]} {pose}");
            }
            HashSet<Bitmap> seen = [];
            HashSet<string> distinct = [];
            bool outgrown = false;
            for (int i = 0; i < stage.Light.Length; i++)
            {
                var right = Stages.Sample(id, pose, 0, i * .1, false);
                var left = Stages.Sample(id, pose, 0, i * .1, true);
                if (left.Shift.X != -right.Shift.X || left.Shift.Y != right.Shift.Y ||
                    right.Shift.X % 2 != 0 || right.Shift.Y % 2 != 0) throw new Exception("off-grid or unmirrored visit");
                for (int loop = 1; loop <= 2 && pose is not (Pose.Arrive or Pose.Depart); loop++)
                {
                    double age = i * .1 + loop * Animations.Duration(pose);
                    if (right != Stages.Sample(id, pose, 0, age, false) || left != Stages.Sample(id, pose, 0, age, true))
                        throw new Exception($"effect/body mismatch in loop {loop + 1}, {id} {pose} beat {i}");
                }
                if (right.Body.Size != new Size(72, 88) || left.Body.Size != right.Body.Size) throw new Exception("body resized");
                if (stage.Light[i] == '-')
                {
                    if (right.Overlay != null || left.Overlay != null) throw new Exception("effect lingered");
                    continue;
                }
                var a = right.Overlay!; var b = left.Overlay!;
                if (!seen.Add(a)) continue;
                var feet = new Point(813, 491);
                var rc = right.Canvas(feet); var lc = left.Canvas(feet);
                if (rc.Left + lc.Right != 2 * feet.X || rc.Top != lc.Top || rc.Top + right.Anchor.Y != feet.Y)
                    throw new Exception("misaligned effect " + id);
                ReadPixels(a,ref pixels); ReadPixels(b,ref mirror);
                int w=a.Width, h=a.Height, occupied=0;
                if (Animations.Solo(pose))
                {
                    var bytes = System.Runtime.InteropServices.MemoryMarshal.AsBytes(pixels.AsSpan(0,w*h));
                    string hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));
                    if (!distinct.Add(hash)) throw new Exception($"duplicate solo {id} {pose} beat {i}");
                }
                for (int y = 0; y < h; y += 2) for (int x = 0; x < w; x += 2)
                {
                    int offset=y*w+x, value=pixels[offset];
                    if (value!=mirror[y*w+w-1-x]) throw new Exception("bad mirror");
                    if ((value >>> 24) == 0) continue;
                    if (x == 0 || y == 0 || x >= w - 2 || y >= h - 2) throw new Exception($"cropped art {id} {pose} beat {i} at {x},{y}");
                    if (value != pixels[offset+1] || value != pixels[offset+w] || value != pixels[offset+w+1])
                        throw new Exception($"split pixel {id} {pose} beat {i} at {x},{y}");
                    if (Math.Abs(x - right.Anchor.X) > 36 || y < right.Anchor.Y - 88 || y >= right.Anchor.Y) outgrown = true;
                    occupied++;
                }
                if (occupied==0 && Animations.Solo(pose)) throw new Exception($"empty effect {id} {pose} beat {i}");
            }
            check(outgrown && seen.Count == stage.Count, $"wide cels and reflected anchors {Roster.Keys[id]} {pose}");
        }
        using (var source = new Bitmap(72, 88))
        using (var target = new Bitmap(112, 136))
        {
            source.SetResolution(144, 144); target.SetResolution(96, 96);
            source.SetPixel(71, 87, Color.Coral);
            using (var g = Graphics.FromImage(target)) Glass.PaintPixels(g, source, new(8, 10));
            check(target.GetPixel(79, 97).ToArgb() == Color.Coral.ToArgb(), "144 to 96 DPI pixels stay on grid");
        }

        using var actor = new Pet(1);
        actor.Spawn([]); actor.Show();
        var area = actor.ScreenArea;
        actor.B.X = area.Left + area.Width / 2; actor.B.Y = area.Top + area.Height / 2;
        actor.UpdatePet([], 0, 0, false, true, Pose.Idle);
        var original = actor.Bounds;
        foreach (int side in new[] { -1, 1 })
        {
            actor.B.Direction = side;
            actor.F.Arrive();
            for (int i = 0; i < 12; i++)
            {
                actor.UpdatePet([], 0, i == 0 ? 0 : .1, false, true, null);
                var shift = StageArt.Tracks[(1, Pose.Arrive)].Shift(i, side < 0);
                if (actor.Left != original.Left + shift.X || actor.Top != original.Top + shift.Y)
                    throw new Exception("rider missed step " + i);
                if (i < 11 && (actor.Light == null || !actor.Light.Visible)) throw new Exception("missing comet");
            }
            actor.UpdatePet([], 0, .1, false, true, null);
            check(actor.Bounds == original && actor.F.State == Pose.Idle && actor.Light?.Visible == false, "brake to idle " + side);
            actor.Perform(Pose.Special);
            for (int beat = 0; beat < Animations.Info(Pose.Special).Beats.Length; beat++)
            {
                actor.UpdatePet([], 0, .1, false, true, null);
                if (actor.Bounds != original) throw new Exception("figure moved during wide effect");
                if (beat == 9)
                {
                    var anchor = StageArt.Tracks[(1, Pose.Special)].Anchor(side < 0);
                    check(actor.Light is { Visible: true, ClickThrough: true } layer &&
                        layer.Left + anchor.X == actor.Left + 36 && layer.Top + anchor.Y == actor.Bottom, "matching live foot anchors " + side);
                }
            }
            check(actor.Light?.Visible == false, "end hides layer " + side);
        }
        actor.B.X = area.Right - 36; actor.B.Y = area.Top + 88;
        actor.B.Direction = 1;
        actor.UpdatePet([], .9, 0, false, true, Pose.Depart);
        check(actor.Right == area.Right - 96 && actor.Top == area.Top && actor.B.X == area.Right - 36, "edge turns broom inward");
        actor.UpdatePet([], .3, 0, false, true, Pose.Arrive);
        actor.F.Hold(false);
        actor.UpdatePet([], 0, 0, false, true, null);
        check(actor.F.State == Pose.Grab && actor.Light?.Visible == false, "grab cancels arrival");
        actor.UpdatePet([], 1, 0, false, true, Pose.Special);
        check(Math.Abs(actor.Light!.Right-area.Right)<=1 && Math.Abs(actor.Light.Top-area.Top)<=1 &&
            actor.Right < area.Right && actor.B.X == area.Right-36 && actor.B.Y == area.Top+88,
            "room for the complete solo near a corner");
        actor.UpdatePet([], 0, 0, false, true, Pose.Special);
        check(actor.Light.Right == area.Right && actor.Light.Top == area.Top && actor.Right == area.Right,
            "crop at work area on the opening beat");
        actor.Hide();
        check(!actor.Light.Visible, "hide also hides effect");
        actor.Show(); actor.UpdatePet([], 1, 0, false, true, Pose.Special);
        actor.F.Hold(false); actor.UpdatePet([], 0, 0, false, true, null);
        check(!actor.Light.Visible, "grab cancels effect");
    }

    static void SocialChecks(Rectangle area, Edge floor, Action<bool, string> check)
    {
        int approached = 0, seated = 0, walkedOver = 0, met = 0;
        const int trials = 500;
        for (int i = 0; i < trials; i++)
        {
            int side = i % 2 == 0 ? 1 : -1;
            var visitor = new Flight(i % Roster.Count, i);
            var neighbor = new Flight((i + 1) % Roster.Count, i);
            visitor.Spawn(area); neighbor.Spawn(area);
            visitor.Company = () => [neighbor];
            visitor.B.X = 600; visitor.B.Y = 380;
            neighbor.B.X = 600 + side * 210; neighbor.B.Y = 400;
            visitor.Cruise(area);
            while (visitor.State == Pose.Cruise)
            {
                visitor.Tick([floor], area, .1, false);
                if (Math.Abs(visitor.B.X - neighbor.B.X) < 78 || Math.Abs(visitor.B.X - 600) > 256.001 || Math.Abs(visitor.B.Y - 380) > 72.001)
                    throw new Exception("social flight spacing or step out of bounds");
            }
            if ((visitor.B.X - 600) * side > 0) approached++;
            if (Math.Abs(visitor.B.X - neighbor.B.X) == 98 && visitor.B.Y == neighbor.B.Y) seated++;

            visitor.B.X = neighbor.B.X - 98 * side;
            visitor.B.Y = neighbor.B.Y;
            visitor.Cruise(area);
            while (visitor.State == Pose.Cruise)
            {
                visitor.Tick([floor], area, .1, false);
                if ((neighbor.B.X - visitor.B.X) * side < 78) throw new Exception("crossed companion");
            }

            visitor.B.X = 600; visitor.B.Y = neighbor.B.Y = floor.Y;
            visitor.B.Ground = neighbor.B.Ground = floor;
            neighbor.B.X = 600 + side * 143;
            visitor.RestOn([floor], area, true);
            while (visitor.State == Pose.Walk) visitor.Tick([floor], area, .1, false);
            if ((visitor.B.X - 600) * side > 0) walkedOver++;
            if (Math.Abs(visitor.B.X - neighbor.B.X) < 79) throw new Exception("walk overlapped");

            visitor.Spawn(area); neighbor.Spawn(area);
            visitor.B.X = 600; neighbor.B.X = 600 + 200 * side;
            visitor.B.Y = neighbor.B.Y = 400;
            neighbor.Company = () => [visitor];
            visitor.Cruise(area); neighbor.Cruise(area);
            while (visitor.State == Pose.Cruise || neighbor.State == Pose.Cruise)
            {
                visitor.Tick([floor], area, .1, false);
                neighbor.Tick([floor], area, .1, false);
                if (Math.Abs(visitor.B.X - neighbor.B.X) < 78) throw new Exception("simultaneous travel overlap");
            }
            if (Math.Abs(visitor.B.X - neighbor.B.X) == 98 && visitor.B.Direction == side && neighbor.B.Direction == -side) met++;
        }
        check(met > 300, $"simultaneous move meets facing each other {met}/{trials}");
        check(approached > 400 && seated > 380 && seated < trials, $"social flight {approached}/{trials}, exact 98px gap {seated}");
        check(walkedOver > 400 && walkedOver < trials, $"social walking {walkedOver}/{trials}");
        foreach (int k in Roster.Ids)
        {
            var idle = Sprites.Frame(k, Pose.Idle, 0, false);
            var nod = Sprites.Frame(k, Pose.Idle, 1, false);
            int changed = 0, detached = 0;
            for (int y = 0; y < 88; y += 2) for (int x = 0; x < 72; x += 2)
            {
                if (idle.GetPixel(x, y) != nod.GetPixel(x, y)) changed++;
                if (nod.GetPixel(x, y).A > 0 && idle.GetPixel(x, y).A == 0)
                {
                    bool adjacent = false;
                    for (int j = Math.Max(0, y - 4); j <= Math.Min(86, y + 4); j += 2)
                        for (int i = Math.Max(0, x - 4); i <= Math.Min(70, x + 4); i += 2)
                            adjacent |= idle.GetPixel(i, j).A > 0;
                    if (!adjacent) detached++;
                }
            }
            check(changed > 0 && detached == 0, "quiet silhouette " + Roster.Keys[k]);
        }
    }

    public static void Fixture()
    {
        var area = Screen.PrimaryScreen!.WorkingArea;
        using var f = new Form { Text = "桌上幻想乡 · 窗口测试", StartPosition = FormStartPosition.Manual, Bounds = new Rectangle(area.Left + 120, area.Top + 150, 380, 180), TopMost = true };
        using var timer = new System.Windows.Forms.Timer { Interval = 700 };
        int n = 0;
        timer.Tick += (_, _) => { if (++n == 1) f.Top += 100; else if (n == 2) f.WindowState = FormWindowState.Minimized; else f.Close(); };
        timer.Start();
        Application.Run(f);
    }
}
