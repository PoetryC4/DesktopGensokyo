// Lay out a whole chase before starting it. World coordinates are the foot
// positions used by the flight state machine, never temporary window offsets.
sealed class Performance(Pet[] actors, Cue[][] tracks, Rectangle area)
{
    public int Length => tracks[0].Length;
    public bool Intact => actors.All(p => !p.IsDisposed && p.Free && p.F.OnStage && p.ScreenArea == area);
    public void Apply(int beat)
    {
        for (int i = 0; i < actors.Length; i++) actors[i].F.PlayCue(tracks[i][beat]);
    }
    public void Stop()
    {
        foreach (var p in actors) if (!p.IsDisposed) p.F.EndScene();
    }

    public static Performance? Prepare(Pet[] cast, List<Pet> all)
    {
        var score = Chase.Find(cast.Select(p => p.Id));
        if (score == null) return null;
        var actors = score.Parts.Select(part => cast.Single(p => p.Id == part.Id)).ToArray();
        Rectangle area = actors[0].ScreenArea;
        if (actors.Any(p => p.ScreenArea != area)) return null;
        Point Feet(Pet p) => new((int)Math.Round(p.B.X), (int)Math.Round(p.B.Y));
        var starts = actors.Select(Feet).ToArray();
        var others = all.Except(actors).Where(p => p.ScreenArea == area).Select(Feet).ToArray();
        var tracks = Arrange(score, area, starts, others);
        return tracks == null ? null : new(actors, tracks, area);
    }

    static bool Touch(int dx, int dy) => Math.Abs(dx) < 76 && Math.Abs(dy) < 90;
    static int Grid(double x) => 2 * (int)Math.Round(x / 2);

    internal static Cue[][]? Arrange(Chase score, Rectangle area, Point[] starts, Point[] others)
    {
        var local = score.Frames();
        var points = local.SelectMany(x => x).ToArray();
        int dir = starts[0].X >= starts[1].X ? 1 : -1;
        int left = area.Left + 40 - points.Min(c => dir * c.X), right = area.Right - 40 - points.Max(c => dir * c.X);
        if (left > right) return null;
        // Keep the leader in front. Lift the passing lane above the pair if
        // possible, below them near the top of the desktop.
        int rise = -points.Min(c => c.Y);
        int preferred = starts[0].Y - rise >= area.Top + 90 ? 1 : -1;
        foreach (int vertical in new[] { preferred, -preferred })
        {
            int top = area.Top + 90 - points.Min(c => vertical * c.Y), bottom = area.Bottom - 2 - points.Max(c => vertical * c.Y);
            if (top > bottom) continue;
            // Try a small shift around a bystander before choosing the quiet scene.
            foreach (int shift in new[] { 0, 100, -100, 200, -200 })
            {
                int x = Grid(Math.Clamp(starts[0].X + shift, left, right));
                int y = Grid(Math.Clamp(starts[0].Y, top, bottom));
                var target = local.Select(row => new Point(x + dir * row[0].X, y + vertical * row[0].Y)).ToArray();
                double approach = starts.Select((s, i) => double.Hypot(s.X - target[i].X, s.Y - target[i].Y)).Max();
                if (approach > 360) continue; // At most two seconds to gather at the starting marks.
                int leadIn = approach < 4 ? 0 : (int)Math.Ceiling(approach / 18);
                var rows = local.Select((row, i) =>
                {
                    var start = starts[i]; var end = target[i];
                    int face = Math.Sign(end.X - start.X);
                    var prelude = Enumerable.Range(0, leadIn).Select(t => new Cue(
                        Grid(start.X + (end.X - start.X) * t / (double)leadIn),
                        Grid(start.Y + (end.Y - start.Y) * t / (double)leadIn),
                        face != 0 ? face : dir * row[0].Face, start == end ? Pose.Idle : Pose.Cruise, t, Accent.None));
                    return prelude.Concat(row.Select(c => c with { X = x + dir * c.X, Y = y + vertical * c.Y, Face = dir * c.Face })).ToArray();
                }).ToArray();
                if (Safe(rows, area, others)) return rows;
            }
        }
        return null;
    }

    internal static bool Safe(Cue[][] rows, Rectangle area, Point[] others)
    {
        for (int i = 0; i < rows.Length; i++) for (int t = 0; t < rows[i].Length; t++)
        {
            var p = rows[i][t];
            if (p.X < area.Left + 36 || p.X > area.Right - 36 || p.Y < area.Top + 88 || p.Y > area.Bottom) return false;
            foreach (var other in others) if (Touch(p.X - other.X, p.Y - other.Y)) return false;
            for (int j = 0; j < i; j++) if (Touch(p.X - rows[j][t].X, p.Y - rows[j][t].Y)) return false;
        }
        return true;
    }
}
