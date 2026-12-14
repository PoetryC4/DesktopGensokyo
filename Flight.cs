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
    public int Frame => State switch
    {
        Pose.Land or Pose.Launch or Pose.Recover or Pose.Look or Pose.Shock => Math.Min(5, (int)(Age / duration * 6)),
        Pose.Nap or Pose.Rest => (int)(Age * 4) % 6,
        Pose.Swing or Pose.Fall or Pose.Toss => (int)(Age * 15) % 6,
        _ => (int)(Age * 9) % 6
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
        var sites = lines.Where(e => e.Y > area.Top + 72 && e.Y <= area.Bottom && e.Right - e.Left >= 84 && e.Right > area.Left && e.Left < area.Right).ToList();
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
        toY = area.Top + 90 + rng.Next(Math.Max(1, area.Height - 160));
        B.Direction = toX > B.X ? 1 : -1;
        Enter(Pose.Cruise, Math.Max(1.5, double.Hypot(toX - B.X, toY - B.Y) / (kind == 0 ? 135 : 245)));
    }
    public void Tick(List<Edge> lines, Rectangle area, double dt, bool friend)
    {
        Age += dt; hello -= dt;
        double t = Math.Min(Age / duration, 1), s = t * t * (3 - 2 * t);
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
                B.X = fromX + (toX - fromX) * s;
                B.Y = fromY + (toY - fromY) * s - Math.Sin(Math.PI * t) * (landing ? 36 : kind == 0 ? 22 : 60);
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
                B.Y = fromY - Math.Sin(Age * 2.8) * 6;
                if (State == Pose.Special && kind == 1)
                {
                    B.X = fromX + B.Direction * 120 * s;
                    B.Y = fromY - 36 * Math.Sin(t * Math.PI);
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
                B.Y = fromY - 78 * s;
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
        if (B.Y < area.Top + 72) { B.Y = area.Top + 72; B.Vy = Math.Max(0, B.Vy); }
        B.Y = Math.Min(B.Y, area.Bottom);
    }
}
