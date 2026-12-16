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
                foreach (var expected in new[] { Pose.Special, Pose.Trick, Pose.Dash, Pose.Treasure, Pose.Skill, Pose.Flourish, Pose.Special })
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
                Check(Observe(lines => lines.Any(e => e.Id == id && e.Y > edge.Y + 60)), "live move");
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
            Check(Animations.Poses.Count() == 31 && Roster.Count == 31 && totalCels == 2887, "2887 cels");
            SpringChecks(Check);
            CostumeChecks(Check);
            foreach (var k in Roster.Ids)
            {
                var visitor = new Flight(k);
                visitor.Spawn(area); visitor.Arrive();
                visitor.Tick([floor], area, Animations.Duration(Pose.Arrive), false);
                Check(visitor.State == Pose.Idle, "arrival to idle " + Roster.Keys[k]);
                foreach (Pose act in new[] { Pose.Special, Pose.Trick, Pose.Skill, Pose.Flourish, Pose.Treasure, Pose.Rain, Pose.Snow, Pose.Sun, Pose.Breeze })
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
                Check(clip.Beats.All(b => b is >= '0' and <= '2') && clip.Beats.Distinct().Count() == 3, "exposure " + key);
            }
            var world = new Colony();
            try
            {
                Check(world.Execute("status").Contains("/6") && world.Execute("limit 7") == "limit 1–6" &&
                    world.Execute("limit 8") == "limit 1–6" && world.Execute("limit 6").Contains("3～6"), "default and hard cap six");
                Check(Roster.Find("橙")==12 && Roster.Find("蓝")==20 && Roster.Find("紫")==21 &&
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
                foreach (string action in new[] { "special", "trick", "dash", "treasure", "skill", "flourish", "snow" })
                {
                    world.Execute("act " + action);
                    Check(world.Execute("status").Contains(action, StringComparison.OrdinalIgnoreCase), "console act " + action);
                }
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
                Check(world.Pets.Any(v => v.Id == 4 && v.F.State == Pose.Treasure && v.F.OnStage), "duo answer");
                world.Execute("tea");
                for (int i = 0; i < 45 && !world.Execute("status").Contains("红魔馆下午茶"); i++) Sim(1, 3);
                Check(world.Execute("status").Contains("红魔馆下午茶") && world.Pets.Count == 3, "tea stage");
                Sim(16, 3);
                Check(world.Pets.Any(v => v.Id == 8 && v.F.State == Pose.Treasure && v.F.OnStage), "tea served");
                Sim(15, 3);
                Check(world.Pets.All(v => v.F.OnStage && v.F.Prop != Accent.None) && world.Pets.Single(v => v.Id == 8).Top < world.Pets.Single(v => v.Id == 9).Top - 80, "tea interception above sisters");
                Sim(45, 3);
                Check(world.Pets.All(v => !v.F.OnStage && v.F.Prop == Accent.None), "tea cast released");
                // Two actors already on screen can arrive in the same tick the third leaves.
                world.Execute("link 蕾米 芙兰");
                for (int i=0;i<20 && !world.Execute("status").Contains("姐妹时间");i++) Sim(1,3);
                Check(world.Execute("status").Contains("姐妹时间") && world.Pets.Count==2 &&
                    world.Pets.All(p=>!p.Leaving), "duo waits for last tea guest to leave");
                foreach (var (command, name) in new[] { ("concert","骚灵三重奏"), ("family","八云一家"),
                    ("market","萤火夜市"), ("clinic","兔子工坊") })
                {
                    world.Execute(command);
                    for (int i=0; i<55 && !world.Execute("status").Contains(name); i++) Sim(1,3);
                    Check(world.Execute("status").Contains(name) && world.Pets.Count==3 &&
                        world.Pets.All(p=>p.F.OnStage), command + " enters");
                    Sim(46,3);
                    Check(world.Pets.All(p=>p.F.OnStage && (command!="concert" || p.F.State==Pose.Special)),
                        command + " ensemble");
                    Sim(35,3);
                    Check(world.Pets.All(p=>!p.F.OnStage && p.F.Prop==Accent.None), command + " returns");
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
            }
            finally { world.ExitThread(); }
            return 0;
        }
        catch (Exception e) { log.Add(e.ToString()); return 1; }
        finally { File.WriteAllLines("checks.log", log); }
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
        int eirin=Roster.Find("Eirin"), mokou=Roster.Find("Mokou");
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
                now += .1; story.Tick(pets, now, .1, 3, climate, true, i == 0 ? manual : null);
                foreach (var p in pets) p.F.Tick([], area, .1, false, story.Playing);
            }
        }
        climate.Tick(new DateTime(2026, 12, 16, 23, 0, 0), 0);
        Tick(51); check(!story.Playing, "quiet hours suppress chases");
        climate.Tick(new DateTime(2026, 12, 16, 12, 0, 0), 0);
        Tick(39); check(!story.Playing, "wait for proximity");
        Tick(2); check(story.Playing && thief.F.OnStage && librarian.F.OnStage, "automatic pursuit");
        Tick(21);
        check(thief.B.X > x + 130 && librarian.B.X > x - 75 && thief.F.Prop == Accent.Book, "leader gets a head start");
        var stop = librarian.B.X;
        thief.F.Hold(true); Tick(1);
        check(!story.Playing && thief.F.State == Pose.Swing && !librarian.F.OnStage && librarian.B.X == stop && librarian.F.Prop == Accent.None, "grab stops moving partner in place");
        Place(thief, 0); Place(librarian, -96); Tick(50);
        check(!story.Playing, "chase cooldown");
        Tick(1, [6, 1]); check(thief.F.OnStage, "reverse order manual replay");
        Tick(65); check(!story.Playing && pets.All(v => v.Idle && v.F.Prop == Accent.None), "chase returns to idle");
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
        foreach (var score in Chase.All)
        {
            var teams = score.Parts.Select(p => p.Id).ToArray();
            check(Chase.Find(teams.Reverse()) == score && (teams.Length == 3 || Stories.Has(teams[0], teams[1])), score.Title + " reverse lookup");
            foreach (int sign in new[] { -1, 1 })
            {
                Point[] starts = teams.Select((_, i) => new Point(-600 - sign * i * 96, 600)).ToArray();
                var rows = Performance.Arrange(score, area, starts, []);
                if (rows == null || rows[0].Length != score.Length) throw new Exception("missed chase " + score.Title);
                for (int i = 0; i < teams.Length; i++)
                {
                    var actor = new Flight(teams[i], 499);
                    actor.Spawn(area);
                    for (int t = 0; t < score.Length; t++)
                    {
                        var c = rows[i][t]; actor.PlayCue(c); actor.Tick([], area, .04, false);
                        if (!actor.Busy || !actor.OnStage || actor.B.X != c.X || actor.B.Y != c.Y || actor.Frame != Animations.Frame(c.Pose, c.Beat * .1, teams[i]))
                            throw new Exception("motion drift " + score.Title);
                        var d = Stages.Sample(teams[i], c.Pose, actor.Frame, actor.Age, c.Face < 0);
                        if (c.Fx != Accent.None)
                        {
                            if (d.Overlay != null) throw new Exception("overlapping props " + score.Title);
                            if (Props.Apply(d, c.Fx, actor.Age, c.Face < 0).Overlay == null) throw new Exception("missing trail");
                        }
                    }
                    actor.EndScene();
                    if (actor.State != Pose.Idle || actor.OnStage || actor.Prop != Accent.None) throw new Exception("stale chase state");
                }
                check(rows.All(r => r.Max(c => c.X) - r.Min(c => c.X) > 180), score.Title + " chase " + sign);
                var corner = teams.Select((_, i) => new Point((sign > 0 ? -40 : -1160) - sign * i * 96, 92)).ToArray();
                var edge = Performance.Arrange(score, area, corner, []);
                check(edge != null && Performance.Safe(edge, area, []), score.Title + " corner " + sign);
                check(Performance.Arrange(score, area, starts, [starts[0]]) == null, score.Title + " blocked fallback " + sign);
            }
        }
    }
    static void IdleChecks(Rectangle area, Action<bool, string> check)
    {
        // Let the real idle timer expire, including the autonomous choice and cooldown.
        var counts = new Dictionary<Pose, (int twice, int thrice)>();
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
            if (f.State != Pose.Idle || (age != beats * 2 && age != beats * 3))
                throw new Exception($"partial idle cycle {pose} {age}/{beats}");
            var (twice, thrice) = counts.GetValueOrDefault(pose);
            counts[pose] = age == beats * 2 ? (twice + 1, thrice) : (twice, thrice + 1);
        }
        foreach (var pose in pool.Append(Pose.Think).Append(Pose.Hover))
        {
            var (twice, thrice) = counts.GetValueOrDefault(pose);
            check(twice > 0 && thrice > 0, $"idle loops {pose}: 2x={twice}, 3x={thrice}");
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

    static void StageChecks(Action<bool, string> check)
    {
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
                for (int y = 0; y < a.Height; y += 2) for (int x = 0; x < a.Width; x += 2)
                {
                    int value = a.GetPixel(x, y).ToArgb();
                    if (value != b.GetPixel(b.Width - 1 - x, y).ToArgb()) throw new Exception("bad mirror");
                    if ((value >>> 24) == 0) continue;
                    if (x == 0 || y == 0 || x >= a.Width - 2 || y >= a.Height - 2) throw new Exception($"cropped art {id} beat {i} at {x},{y}");
                    if (Math.Abs(x - right.Anchor.X) > 36 || y < right.Anchor.Y - 88 || y >= right.Anchor.Y) outgrown = true;
                }
            }
            check(outgrown && seen.Count == stage.Count, "wide cels and reflected anchors " + Roster.Keys[id]);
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
            for (int beat = 0; beat < 21; beat++)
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
        check(actor.Light!.Right == area.Right && actor.Light.Top == area.Top && actor.Right == area.Right, "crop at work area");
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
