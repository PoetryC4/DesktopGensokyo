// Sample only the latest drawing after a stall. Keep the fractional beat to avoid drift.
sealed class PixelClock
{
    int fps = 10;
    double phase;
    public int Fps
    {
        get => fps;
        set => fps = Math.Clamp(value, 1, 60);
    }
    public bool Advance(double dt)
    {
        phase += dt * fps;
        if (phase < 1 - 1e-9) return false;
        phase = Math.Max(0, phase - Math.Floor(phase + 1e-9));
        return true;
    }
}

// Stable sprite row order. Append new states at the end.
enum Pose { Cruise, Hover, Special, Wave, Approach, Land, Rest, Nap, Launch, Grab, Swing, Look, Shock, Fall, Toss, Recover }

sealed class Flight(int kind, int? seed = null)
{
    readonly Random rng = seed.HasValue ? new Random(seed.Value) : Random.Shared;
    public readonly Body B = new();
    public Pose State { get; private set; }
    public double Age { get; private set; }
    double duration, air, hello, fromX, fromY, toX, toY;
    Edge? destination;
    // Exposure sheets. Repeated numbers hold the same drawing for multiple beats.
    static readonly int[] Idle = [0, 0, 0, 1, 2, 2, 3, 3, 4, 5];
    static readonly int[] Drift = [0, 0, 1, 2, 2, 3, 4, 5, 5, 0];
    static readonly int[] Bob = [0, 0, -2, -4, -6, -6, -6, -4, -2, 0, 0, 2, 4, 4, 4, 2];
    static readonly int[] DashX = [0, -4, -8, -8, 4, 28, 62, 96, 116, 124, 124, 120, 120];
    static readonly int[] DashY = [0, 2, 4, 4, 0, -12, -28, -36, -36, -30, -16, -6, 0];
    static readonly int[] Rise = [0, 0, -8, -30, -58, -82, -78];
    static readonly int[] Shrine = [0, 4, 13, 27, 45, 62, 77, 88, 95, 100, 100];
    static readonly int[] Broom = [0, 0, 6, 21, 43, 67, 84, 94, 100, 100, 100];
    int Beat => (int)(Age * 10);
    // Piecewise spacing applies only to world coordinates. Artwork always uses intact cels.
    static double Spacing(int[] marks, double fraction)
    {
        double index = fraction * (marks.Length - 1);
        int i = Math.Min((int)index, marks.Length - 2);
        return marks[i] + (marks[i + 1] - marks[i]) * (index - i);
    }
    double Travel(double t)
    {
        // Long crossings alternate little surges and held glides instead of one long tween.
        int sections = Math.Max(1, (int)Math.Round(duration / (kind == 0 ? 1.65 : 1.2)));
        double segment = t * sections;
        int i = Math.Min((int)segment, sections - 1);
        return (i + Spacing(kind == 0 ? Shrine : Broom, segment - i) / 100) / sections;
    }
    public int Frame => State switch
    {
        Pose.Land or Pose.Launch or Pose.Recover or Pose.Look or Pose.Shock => Math.Min(5, (int)(Age / duration * 6)),
        Pose.Nap or Pose.Rest => (int)(Age * 4) % 6,
        Pose.Hover or Pose.Grab => Idle[Beat % Idle.Length],
        Pose.Cruise or Pose.Approach => Drift[Beat % Drift.Length],
        _ => Beat % 6
    };
    void Enter(Pose state, double seconds = 1)
    {
        State = state; Age = 0; duration = seconds;
        fromX = B.X; fromY = B.Y;
        if (state is not (Pose.Land or Pose.Rest or Pose.Nap)) B.Ground = null;
        if (state != Pose.Toss) B.Vx = B.Vy = 0;
    }
    public void Spawn(Rectangle area)
    {
        B.X = area.Left + area.Width * (kind == 0 ? .32 : .68);
        B.Y = area.Top + area.Height * (kind == 0 ? .36 : .56);
        B.Direction = kind == 0 ? 1 : -1;
        air = kind == 0 ? 34 : 46; hello = 0;
        Enter(Pose.Special, 1.4);
    }
    public void Hold(bool moving)
    {
        var state = moving ? Pose.Swing : Pose.Grab;
        if (State != state) Enter(state);
    }
    public void Release(bool tap)
    {
        if (tap) { air = Math.Max(air, 5); Enter(Pose.Special, 1.3); }
        else if (Math.Abs(B.Vx) + Math.Abs(B.Vy) > 120) Enter(Pose.Toss);
        else Enter(Pose.Look, .30);
    }
    public void Takeoff() { air = rng.Next(32, 56); Enter(Pose.Launch, .55); }
    public void RestOn(List<Edge> lines, Rectangle area)
    {
        var sites = lines.Where(e => e.Y >= area.Top + 88 && e.Y <= area.Bottom && e.Right - e.Left >= 84 && e.Right > area.Left && e.Left < area.Right).ToList();
        if (sites.Any(e => !e.Floor)) sites.RemoveAll(e => e.Floor);
        if (sites.Count == 0) { Takeoff(); return; }
        var edge = sites[rng.Next(sites.Count)];
        destination = edge;
        toX = edge.Left + (edge.Right - edge.Left) * (kind == 0 ? .34 : .66);
        toY = edge.Y;
        B.Direction = toX > B.X ? 1 : -1;
        Enter(Pose.Approach, Math.Clamp(double.Hypot(toX - B.X, toY - B.Y) / 420, .7, 2.8));
    }
    void Fly(Rectangle area)
    {
        toX = area.Left + 48 + rng.Next(Math.Max(1, area.Width - 96));
        toY = area.Top + 114 + rng.Next(Math.Max(1, area.Height - 184));
        B.Direction = toX > B.X ? 1 : -1;
        Enter(Pose.Cruise, Math.Max(1.5, double.Hypot(toX - B.X, toY - B.Y) / (kind == 0 ? 135 : 245)));
    }
    public void Tick(List<Edge> lines, Rectangle area, double dt, bool friend)
    {
        Age += dt; hello -= dt;
        double t = Math.Min(Age / duration, 1);
        if (State is Pose.Cruise or Pose.Hover or Pose.Special or Pose.Wave)
        {
            air -= dt;
            if (air <= 0) { RestOn(lines, area); return; }
            if (friend && hello <= 0) { hello = 14; Enter(Pose.Wave, 1.25); return; }
        }
        switch (State)
        {
            case Pose.Grab: case Pose.Swing: return;
            case Pose.Cruise:
            case Pose.Approach:
                bool landing = State == Pose.Approach;
                if (landing && !lines.Contains(destination!.Value)) { Enter(Pose.Hover, 1); break; }
                double s = landing ? Spacing(Shrine, t) / 100 : Travel(t);
                B.X = fromX + (toX - fromX) * s;
                B.Y = fromY + (toY - fromY) * s - 4 * s * (1 - s) * (landing ? 36 : kind == 0 ? 22 : 60);
                if (t >= 1)
                {
                    if (landing) { B.Ground = destination; Enter(Pose.Land, .34); }
                    else if (rng.Next(3) == 0) Enter(Pose.Special, 1.65);
                    else Enter(Pose.Hover, rng.Next(2, 5));
                }
                break;
            case Pose.Hover:
            case Pose.Special:
            case Pose.Wave:
                B.Y = fromY + Bob[Beat % Bob.Length];
                if (State == Pose.Special && kind == 1)
                {
                    B.X = fromX + B.Direction * Spacing(DashX, t);
                    B.Y = fromY + Spacing(DashY, t);
                }
                if (t >= 1) Fly(area);
                break;
            case Pose.Land:
            case Pose.Rest:
            case Pose.Nap:
                double x = B.X, y = B.Y;
                B.Step(lines, dt, 0);
                if (B.Ground == null) { B.X = x; B.Y = y; Enter(Pose.Look, .30); break; }
                if (t >= 1)
                {
                    if (State == Pose.Land) Enter(Pose.Rest, rng.Next(3, 6));
                    else if (State == Pose.Rest && rng.Next(2) == 0) Enter(Pose.Nap, 4);
                    else Takeoff();
                }
                break;
            case Pose.Launch:
            case Pose.Recover:
                B.Y = fromY + Spacing(Rise, t);
                if (t >= 1) Fly(area);
                break;
            case Pose.Look: if (t >= 1) Enter(Pose.Shock, .52); break;
            case Pose.Shock: if (t >= 1) Enter(Pose.Fall); break;
            case Pose.Fall:
            case Pose.Toss:
                for (double left = dt; left > 0 && B.Ground == null; left -= 1.0 / 120)
                    B.Step(lines, Math.Min(left, 1.0 / 120), 0);
                if (B.Ground != null) Enter(Pose.Land, .34);
                else if (Age > (State == Pose.Toss ? .55 : .64)) { air = 30; Enter(Pose.Recover, .6); }
                break;
        }
        B.X = Math.Clamp(B.X, area.Left + 36, area.Right - 36);
        if (B.Y < area.Top + 88) { B.Y = area.Top + 88; B.Vy = Math.Max(0, B.Vy); }
        B.Y = Math.Min(B.Y, area.Bottom);
    }
}
