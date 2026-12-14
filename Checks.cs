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
            for (int k = 0; k < 2; k++)
            {
                var actor = new Flight(k, 47);
                actor.Spawn(area);
                void RunTicks(int n, params Edge[] edges)
                {
                    for (int i = 0; i < n; i++) actor.Tick([.. edges], area, .01, false);
                }
                actor.RestOn([mid, floor], area);
                RunTicks(330, mid, floor);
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
                int flying = 0;
                for (int i = 0; i < 18000; i++)
                {
                    RunTicks(1, mid, floor);
                    if (actor.B.Ground == null) flying++;
                    if (actor.Frame < 0 || actor.Frame >= 6) throw new Exception("frame");
                }
                Check(flying > 14400 && flying < 18000, "airtime " + k + " = " + flying / 180.0 + "%");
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
                var edge = Desktop.Scan().First(e => e.Id == id);
                Check(edge.Right > edge.Left, "live DWM edge");
                Thread.Sleep(900);
                Check(Desktop.Scan().Any(e => e.Id == id && e.Y > edge.Y + 60), "live move");
                Thread.Sleep(900);
                Check(!Desktop.Scan().Any(e => e.Id == id), "live minimize");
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
            foreach (var pose in Enum.GetValues<Pose>()) for (int k = 0; k < 2; k++) for (int i = 0; i < 6; i++)
                if (Sprites.Frame(k, pose, i, false).Size != new Size(72, 88)) throw new Exception("cel size");
            Check(true, "192 cels");
            var world = new Colony();
            try
            {
                Check(world.Execute("speed 8").Contains("8") && world.Execute("speed 99").Contains("4"), "speed");
                Check(world.Execute("pose shock").Contains("Shock") && world.Execute("status").Contains("Shock"), "pose command");
                world.Execute("pose auto");
                world.Execute("hide"); world.Execute("show");
                world.Execute("rest"); world.Execute("fly");
                Check(world.Execute("status").Contains("Launch"), "fly command");
                log.Add(world.KeyAvailable ? "PASS hotkey registered" : "INFO hotkey already in use");
                world.Panel.Toggle(); Application.DoEvents();
                Check(world.Panel.Visible, "console opens");
                using var snapshot = new Bitmap(world.Panel.Width, world.Panel.Height);
                world.Panel.DrawToBitmap(snapshot, world.Panel.ClientRectangle);
                snapshot.Save(Path.Combine(AppContext.BaseDirectory, "panel-test.png"), System.Drawing.Imaging.ImageFormat.Png);
                world.Panel.Toggle(); Check(!world.Panel.Visible, "console hides");
            }
            finally { world.ExitThread(); }
            return 0;
        }
        catch (Exception e) { log.Add(e.ToString()); return 1; }
        finally { File.WriteAllLines("checks.log", log); }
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




