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

// Pose names map directly to per-character asset folders.
enum Pose { Cruise, Hover, Special, Wave, Approach, Land, Rest, Nap, Launch, Grab, Swing, Look, Shock, Fall, Toss, Recover, Trick, Dash, Treasure }

sealed class Flight(int kind, int? seed = null)
{
    readonly Random rng = seed.HasValue ? new Random(seed.Value) : Random.Shared;
    public readonly Body B = new();
    public Pose State { get; private set; }
    public double Age { get; private set; }
    double duration, air, hello, fromX, fromY, toX, toY;
    Edge? destination;
    static readonly int[] Bob = [0, 0, -2, -4, -6, -6, -6, -4, -2, 0, 0, 2, 4, 4, 4, 2];
    static readonly int[] Rise = [0, 0, -8, -30, -58, -82, -78];
    static readonly Pose[] Acts = [Pose.Special, Pose.Trick, Pose.Dash, Pose.Treasure];
    int clickIndex;
    Rectangle screen;
    double dashRemaining;
    int brakeBeat;
    public int Frame => Animations.Frame(State, Age);

    public void Perform(Pose pose, Rectangle area)
    {
        screen = area;
        if (pose is Pose.Trick or Pose.Special or Pose.Treasure)
        {
            Enter(pose, Animations.Duration(pose));
        }
        else if (pose == Pose.Dash)
        {
            Enter(Pose.Dash);
            double right = area.Right - 36 - B.X, left = B.X - area.Left - 36;
            double range = kind == 0 ? 192 : 276;
            if ((B.Direction > 0 ? right : left) < range)
                B.Direction = right >= left ? 1 : -1;
            dashRemaining = Math.Min(range, Math.Max(0, B.Direction > 0 ? right : left));
            brakeBeat = 0;
        }
        else throw new ArgumentOutOfRangeException(nameof(pose));
        air = Math.Max(air, 5);
    }

    void Dash(double dt)
    {
        // Each normal step travels at the same speed. Split only the final
        // remaining stride across two display beats, with no windup or rebound.
        double stride = (kind == 0 ? 320 : 460) * dt;
        if (brakeBeat == 0 && dashRemaining > stride + 1e-7)
        {
            B.X += B.Direction * stride;
            dashRemaining -= stride;
            return;
        }
        if (brakeBeat++ == 0)
        {
            double dashStride = dashRemaining * .7;
            B.X += B.Direction * dashStride;
            dashRemaining -= dashStride;
        }
        else
        {
            B.X += B.Direction * dashRemaining;
            Enter(Pose.Hover, 1);
        }
    }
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
        clickIndex = 0; Perform(Pose.Special, area);
    }
    public void Hold(bool moving)
    {
        var state = moving ? Pose.Swing : Pose.Grab;
        if (State != state) Enter(state);
    }
    public void Release(bool tap)
    {
        if (tap) { Perform(Acts[clickIndex], screen); clickIndex = (clickIndex + 1) % Acts.Length; }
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
        Enter(Pose.Approach, Math.Max(.001, double.Hypot(toX - B.X, toY - B.Y) / 420));
    }
    void Fly(Rectangle area)
    {
        toX = area.Left + 48 + rng.Next(Math.Max(1, area.Width - 96));
        toY = area.Top + 114 + rng.Next(Math.Max(1, area.Height - 184));
        B.Direction = toX > B.X ? 1 : -1;
        Enter(Pose.Cruise, Math.Max(.001, double.Hypot(toX - B.X, toY - B.Y) / (kind == 0 ? 140 : 240)));
    }
    public void Tick(List<Edge> lines, Rectangle area, double dt, bool friend)
    {
        screen = area; Age += dt; hello -= dt;
        double t = Math.Min(Age / duration, 1);
        if (State is Pose.Cruise or Pose.Hover or Pose.Wave)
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
                B.X = fromX + (toX - fromX) * t;
                B.Y = fromY + (toY - fromY) * t;
                if (t >= 1)
                {
                    if (landing) { B.Ground = destination; Enter(Pose.Land, .34); }
                    else if (rng.Next(2) == 0) Perform(Acts[rng.Next(Acts.Length)], area);
                    else Enter(Pose.Hover, rng.Next(2, 5));
                }
                break;
            case Pose.Dash:
                Dash(dt);
                break;
            case Pose.Hover:
            case Pose.Wave:
                B.Y = fromY + Bob[(int)(Age * 10) % Bob.Length];
                if (t >= 1) Fly(area);
                break;
            case Pose.Special:
            case Pose.Treasure:
            case Pose.Trick:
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
                B.Y = fromY + Rise[(int)(t * (Rise.Length - 1))];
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
