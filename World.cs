using System.Runtime.InteropServices;

record struct Edge(nint Id, int Left, int Right, int Y, bool Floor = false)
{
    public bool Holds(double x) => x >= Left && x < Right;
}

static class Desktop
{
    delegate bool Visitor(nint h, nint arg);
    [DllImport("user32")] static extern bool EnumWindows(Visitor visitor, nint arg);
    [DllImport("user32")] static extern bool IsWindowVisible(nint h);
    [DllImport("user32")] static extern bool IsIconic(nint h);
    [DllImport("user32")] static extern uint GetWindowThreadProcessId(nint h, out uint pid);
    [DllImport("user32", EntryPoint = "GetWindowLongW")] static extern int Style(nint h, int index);
    [DllImport("user32")] static extern bool GetWindowRect(nint h, out Rect r);
    [DllImport("dwmapi")] static extern int DwmGetWindowAttribute(nint h, int key, out Rect r, int size);
    [DllImport("dwmapi")] static extern int DwmGetWindowAttribute(nint h, int key, out int flag, int size);
    [StructLayout(LayoutKind.Sequential)] struct Rect { public int L, T, R, B; }

    public static IEnumerable<Edge> Clip(Edge edge, IEnumerable<Rectangle> covers)
    {
        var parts = new List<Edge> { edge };
        foreach (var c in covers)
        {
            if (c.Top > edge.Y || c.Bottom <= edge.Y) continue;
            for (int i = parts.Count - 1; i >= 0; i--)
            {
                var p = parts[i];
                if (c.Left >= p.Right || c.Right <= p.Left) continue;
                parts.RemoveAt(i);
                if (c.Left > p.Left) parts.Add(p with { Right = c.Left });
                if (c.Right < p.Right) parts.Add(p with { Left = c.Right });
            }
        }
        return parts;
    }

    public static List<Edge> Scan(nint onlyWindow = 0)
    {
        var edges = new List<Edge>();
        var covers = new List<Rectangle>();
        var screens = Screen.AllScreens.Select(s => s.WorkingArea).ToArray();
        foreach (var s in screens) edges.Add(new(0, s.Left, s.Right, s.Bottom, true));
        EnumWindows((h, _) =>
        {
            // Test fixtures can isolate the process-owned sample from unrelated topmost windows.
            if (onlyWindow != 0 && h != onlyWindow) return true;
            if (!IsWindowVisible(h) || IsIconic(h)) return true;
            GetWindowThreadProcessId(h, out var pid);
            if (pid == Environment.ProcessId || (Style(h, -20) & 0xA0) != 0) return true;
            if (DwmGetWindowAttribute(h, 14, out int hidden, 4) == 0 && hidden != 0) return true;
            if (DwmGetWindowAttribute(h, 9, out Rect r, 16) != 0 && !GetWindowRect(h, out r)) return true;
            if (r.R - r.L < 44 || r.B - r.T < 24) return true;
            foreach (var s in screens)
            {
                int l = Math.Max(s.Left, r.L), right = Math.Min(s.Right, r.R);
                if (right > l && r.T >= s.Top + 88 && r.T < s.Bottom)
                    edges.AddRange(Clip(new(h, l, right, r.T), covers).Where(e => e.Right - e.Left >= 26));
            }
            covers.Add(Rectangle.FromLTRB(r.L, r.T, r.R, r.B));
            return true;
        }, 0);
        return edges;
    }
}

class Body
{
    public double X, Y, Vx, Vy;
    public Edge? Ground;
    public int Direction = 1;
    public void Step(List<Edge> edges, double dt, double walk)
    {
        double start = Y;
        if (Ground is Edge prev)
        {
            // Follow translation but do not teleport when a platform drops away.
            Ground = null;
            foreach (var e in edges)
            {
                if (e.Id != prev.Id || (e.Floor && e.Left != prev.Left)) continue;
                int dx = e.Left - prev.Left;
                if (dx != e.Right - prev.Right || Math.Abs(dx) > 180) dx = 0;
                if (!e.Holds(X + dx) || e.Y - Y > 5) continue;
                X += dx;
                Y = e.Y;
                if (walk > 0 && !e.Holds(X + Direction * (walk * dt + 9))) Direction *= -1;
                X = Math.Clamp(X + Direction * walk * dt, e.Left, e.Right - 1);
                Ground = e;
                return;
            }
        }
        Vy += 1850 * dt;
        X += Vx * dt;
        Y += Vy * dt;
        foreach (var e in edges)
        {
            if (!e.Holds(X) || Vy < 0 || (!e.Floor && start > e.Y) || Y < e.Y) continue;
            Y = e.Y;
            Ground = e;
            Vx = Vy = 0;
        }
    }
}
