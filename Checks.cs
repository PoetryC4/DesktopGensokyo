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
            Check(pet.Visible && pet.Width == 96, "sprite window");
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
