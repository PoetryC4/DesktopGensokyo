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
enum Pose { Cruise, Hover, Special, Wave, Approach, Land, Rest, Nap, Launch, Grab, Swing, Look, Shock, Fall, Toss, Recover, Trick, Dash, Treasure, Idle, Think, Stand, Walk, Skill, Flourish, Rain, Snow, Sun, Breeze, Arrive, Depart, Encore, Yawn, Stretch, Hum, Shiver, Fan, Sit, Winded, Cheer }

sealed class Flight(int kind, int? seed = null)
{
    readonly Random rng = seed.HasValue ? new Random(seed.Value) : Random.Shared;
    readonly Random seatRandom = seed.HasValue ? new Random(seed.Value ^ 0x53741) : new Random();
    public readonly Body B = new();
    public Pose State { get; private set; }
    public double Age { get; private set; }
    double duration, untilLanding, hello, untilShow, fromX, fromY, toX, toY;
    bool walked, walkOnArrival;
    public bool OnStage { get; private set; }
    int overrideCel = -1;
    public bool HiddenCue { get; private set; }
    public bool SharedCue { get; private set; }
    public bool Busy => OnStage || State is not (Pose.Idle or Pose.Think or Pose.Hover or Pose.Stand or Pose.Rest or Pose.Nap);
    public bool Gone => State == Pose.Depart && Age >= duration;
    public Func<Pose>? ChooseAction;
    // A short gesture can replace the resting artwork without resetting travel,
    // the platform lock, the social timer or the long idle decision clock.
    public Func<Pose?, Pose>? ChooseGesture;
    Pose? gesture, lastGesture;
    double nextGesture, gestureStart;
    double seatAt = double.PositiveInfinity, sitCooldown;
    public bool Seated => gesture == Pose.Sit || OnStage && State==Pose.Sit;
    bool offeredSeat;
    internal bool CanInvite => gesture==Pose.Sit && !offeredSeat && DisplayAge>=.8 && DisplayAge<4.5;
    internal void OfferSeat() => offeredSeat=true;
    internal bool CanJoin => !OnStage && gesture==null && sitCooldown<=0 && State is Pose.Idle or Pose.Stand or Pose.Think;
    public Pose DisplayPose => gesture ?? State;
    public double DisplayAge => gesture.HasValue ? Age - gestureStart : Age;
    public int DisplayFrame => gesture is Pose g ? Animations.Frame(g, DisplayAge, kind) : Frame;

    // A local greeting never locks an actor in place or changes her idle timer.
    public void Welcome(int host)
    {
        if (gesture!=null || State!=Pose.Idle || ChooseGesture==null) return;
        gesture=host is 14 or 19 or 24 or 45 or 59 ? Pose.Hum : Pose.Wave;
        gestureStart=Age;
        nextGesture=Math.Max(nextGesture,Age+4);
    }

    // Keep the resting state and its support. Even a short stay on a ledge
    // must allow the entire get-up and a moment on both feet afterwards.
    void SitDown()
    {
        gesture = Pose.Sit;
        offeredSeat = false;
        gestureStart = Age;
        seatAt = double.PositiveInfinity;
        sitCooldown = 40;
        nextGesture = Age + Animations.Duration(Pose.Sit) + 1.2;
        duration = Math.Max(duration, nextGesture);
    }

    void RestingGesture()
    {
        if (gesture is Pose current && DisplayAge+1e-9 >= Animations.Duration(current)) gesture = null;
        if (gesture != null || Age+1e-9 >= duration) return;
        if (Age >= seatAt) { SitDown(); return; }
        if (ChooseGesture == null || Age < nextGesture || duration - Age < 2.5) return;
        gesture = lastGesture = ChooseGesture(lastGesture);
        gestureStart = Age;
        nextGesture = Age + rng.Next(40, 101) * .1;
    }
    // Queried once per decision, never per frame. A visit has a fixed endpoint even if a friend moves.
    internal int Identity=>kind;
    internal Func<Flight,double>? Preference;
    public Func<Flight[]> Company = () => [];
    const int PersonalSpace = 98;
    const int VisitChance = 85;
    const int MaxFlightX = 256, MaxFlightY = 72, MaxWalk = 160;
    const int LandingRange = 312, MaxLandingStep = 240;
    int faceOnArrival;
    bool HasDestination => !OnStage && State is Pose.Cruise or Pose.Approach or Pose.Walk;
    internal (double x, double y) MeetingPoint => HasDestination ? (toX, toY) : (B.X, B.Y);
    double quietPhase;
    public double LandingSlot { get; set; } = kind == 0 ? .34 : .66;
    public void Arrive() => Enter(Pose.Arrive, Animations.Duration(Pose.Arrive));
    public void Depart() => Enter(Pose.Depart, Animations.Duration(Pose.Depart));
    Edge? destination;
    // A diagnostic drop can leave the real window exactly where it was.
    // Only its old top edge is absent, and only for this fall.
    internal Edge? DroppedEdge {get;set;}
    static readonly int[] Bob = [0, 0, -2, -4, -6, -6, -6, -4, -2, 0, 0, 2, 4, 4, 4, 2];
    static readonly int[] Rise = [0, 0, -8, -30, -58, -82, -78];
    static readonly Pose[] Acts = [Pose.Special, Pose.Trick, Pose.Dash, Pose.Treasure, Pose.Skill, Pose.Flourish, Pose.Encore];
    public static bool CanPerform(Pose pose) => pose == Pose.Sit || Acts.Contains(pose) || Gestures.Uses(pose);
    int clickIndex;
    Rectangle screen;
    double dashRemaining;
    int brakeBeat;
    public int Frame => overrideCel>=0 ? overrideCel : SharedCue ? Animations.CueFrame(State, Age, kind)
        : Animations.Frame(State, Age + (State is Pose.Idle or Pose.Stand ? quietPhase : 0), kind);

    public void PlayPair(Pose pose, Rectangle area)
    {
        Perform(pose, area);
        if (!Animations.Solo(pose))
        {
            // A nod or wave must last until the next exchange, even at a low tick rate.
            duration = Math.Max(duration, 1.9);
            return;
        }
        duration = Animations.Cue(pose).Length * .1;
        SharedCue = true;
    }

    public void PlayCue(Cue cue)
    {
        Enter(cue.Pose);
        B.Ground = null; // A stage walk is not attached to the previous window.
        B.X = cue.X; B.Y = cue.Y; B.Direction = cue.Face;
        Age = cue.Beat * .1;
        OnStage = SharedCue = true; overrideCel=cue.Cel; HiddenCue=cue.Hide;
        untilShow = 70;
    }
    public void EndScene() { if (OnStage) Idle(); }

    // Unlike a stage play, the conversation can be attached to a live window.
    internal void ChatFrame(ChatScore.Actor cel,int beat,int direction, double x,double y,Edge? edge)
    {
        State=cel.Pose; Age=beat*.1;
        gesture=null; OnStage=SharedCue=true; HiddenCue=false; overrideCel=cel.Cel;
        B.Ground=edge; B.Direction=direction*cel.Face;
        B.X=x; B.Y=y; B.Vx=B.Vy=0;
    }
    internal void EndChat(bool lostSupport)
    {
        if(!OnStage)return;
        bool rise=State==Pose.Sit && overrideCel is >=4 and not 9;
        sitCooldown=40;
        if(lostSupport && B.Ground!=null) { Enter(Pose.Look,.30); return; }
        if(B.Ground!=null) Stand(); else Idle();
        if(rise)
        {
            // A departing friend leaves the other a beat to get back up.
            SitDown(); gestureStart=-6.8; nextGesture=2.4; offeredSeat=true;
        }
    }

    // Select the pace once at departure, keeping the line and the stride constant.
    double TravelTime(double distance, double baseSpeed)
    {
        double speed = baseSpeed * (2.0 / 3) * (.8 + .4 * rng.NextDouble());
        return Math.Max(.001, distance / speed);
    }

    void IdleAction(Pose pose) => Enter(pose, Animations.Duration(pose) * rng.Next(2, 4));

    public void Perform(Pose pose, Rectangle area, bool fromIdle = false)
    {
        screen = area;
        if (pose == Pose.Sit)
        {
            if (B.Ground != null) Stand(); else Idle();
            SitDown();
            return;
        }
        if ((CanPerform(pose) && pose != Pose.Dash) || pose is Pose.Think or Pose.Wave)
        {
            if (fromIdle) IdleAction(pose);
            else Enter(pose, Animations.Duration(pose));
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
        untilShow = rng.Next(70, 116);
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
            Idle();
        }
    }
    void Enter(Pose state, double seconds = 1)
    {
        OnStage = SharedCue = false; overrideCel=-1; HiddenCue=false; gesture = null;
        if(state is not (Pose.Look or Pose.Shock or Pose.Fall))DroppedEdge=null;
        if (ChooseGesture != null && state is Pose.Idle or Pose.Stand)
            nextGesture = rng.Next(40, 101) * .1;
        // Roll just once per uninterrupted rest, never once per display frame.
        seatAt = double.PositiveInfinity;
        if (sitCooldown<=0)
        {
            if (state==Pose.Idle && seconds>=16 && seatRandom.Next(100)<55)
                seatAt = Math.Min(seconds-.4, seatRandom.Next(120,171)*.1);
            if (state==Pose.Stand && seconds>=6 && seatRandom.Next(100)<45)
                seatAt = Math.Min(seconds-.4, seatRandom.Next(55,81)*.1);
        }
        State = state; Age = 0; duration = seconds;
        fromX = B.X; fromY = B.Y;
        if (state is not (Pose.Land or Pose.Rest or Pose.Nap or Pose.Stand or Pose.Walk)) B.Ground = null;
        if (state != Pose.Toss) B.Vx = B.Vy = 0;
    }
    public void Spawn(Rectangle area)
    {
        B.X = area.Left + area.Width * (kind == 0 ? .32 : .68);
        B.Y = area.Top + area.Height * (kind == 0 ? .36 : .56);
        B.Direction = kind == 0 ? 1 : -1;
        screen = area; untilLanding = rng.Next(38, 90); hello = 45; untilShow = rng.Next(15, 26);
        quietPhase = kind * .59; // Desynchronise breathing even on a simultaneous recall.
        clickIndex = 0; sitCooldown = 0; Idle();
    }
    public void Hold(bool moving)
    {
        var state = moving ? Pose.Swing : Pose.Grab;
        if (State != state || OnStage) Enter(state);
    }
    public void Release(bool tap)
    {
        if (tap) { Perform(Acts[clickIndex], screen); clickIndex = (clickIndex + 1) % Acts.Length; }
        else if (Math.Abs(B.Vx) + Math.Abs(B.Vy) > 120) Enter(Pose.Toss);
        else Enter(Pose.Look, .30);
    }
    void Idle() => Enter(Pose.Idle, rng.Next(16, 31));
    void Stand() => Enter(Pose.Stand, rng.Next(6, 12));
    public void Takeoff() { untilLanding = rng.Next(110, 181); Enter(Pose.Launch, .55); }

    // Manual commands can summon a pet from anywhere. Autonomous visits are local.
    public void RestOn(List<Edge> lines, Rectangle area, bool walk = false)
    {
        if (walk && B.Ground != null)
        {
            if (!StartWalk()) Stand();
            return;
        }
        if (!Approach(lines, area, false, walk)) Idle();
    }
    // Manual group landings reserve each destination immediately. The closest
    // free point is either the preferred slot or the edge of an occupied span.
    static double FreeSeat(Edge edge, double preferred, Flight[] friends)
    {
        var occupied = friends.Select(p => p.MeetingPoint).Where(p => Math.Abs(p.y - edge.Y) < 96)
            .Select(p => p.x).ToArray();
        return occupied.SelectMany(x => new[] { x - 80, x + 80 }).Prepend(preferred)
            .Where(x => x >= edge.Left + 40 && x <= edge.Right - 40 && occupied.All(u => Math.Abs(u - x) >= 80 - 1e-7))
            .OrderBy(x => Math.Abs(x - preferred)).FirstOrDefault(double.NaN);
    }

    bool Approach(List<Edge> lines, Rectangle area, bool local, bool walk)
    {
        var friends = Company();
        var sites = lines.Where(e => e.Y >= area.Top + 88 && e.Y <= area.Bottom && e.Right - e.Left >= 92 &&
            e.Left >= area.Left && e.Right <= area.Right).Select(e =>
            {
                double x = local ? Math.Clamp(B.X + (kind % 2 == 0 ? -32 : 32), e.Left + 40, e.Right - 40)
                             : Math.Clamp(e.Left + (e.Right - e.Left) * LandingSlot, e.Left + 40, e.Right - 40);
                if (!local) x = FreeSeat(e, x, friends);
                var companion = local ? friends.Where(q => q.B.Ground == e).MinBy(q => Math.Abs(q.B.X - B.X)) : null;
                if (companion != null)
                {
                    double seat = companion.B.X + (B.X < companion.B.X ? -PersonalSpace : PersonalSpace);
                    if (seat >= e.Left + 40 && seat <= e.Right - 40) x = seat;
                }
                return (edge: e, x, d: double.Hypot(x - B.X, e.Y - B.Y), shared: companion != null);
            }).Where(s => double.IsFinite(s.x) && (!local || s.d > LandingRange || PathClear(s.x, s.edge.Y, friends)))
            .OrderBy(s => local && s.d > LandingRange).ThenByDescending(s => s.shared).ThenBy(s => s.edge.Floor).ThenBy(s => s.d).ToList();
        if (sites.Count == 0) return false;
        var site = sites[0];
        destination = site.edge; toX = site.x; toY = site.edge.Y;
        reservedX = toX; reservedY = toY;
        if (local && site.d > LandingRange)
        {
            if (friends.Length != 0) { Cruise(area); return true; }
            // A distant window is only a hint for the next short trip. Always pause again.
            double amount = rng.Next(72, MaxLandingStep + 1) / site.d;
            toX = B.X + (toX - B.X) * amount;
            toY = B.Y + (toY - B.Y) * amount;
            BeginCruise();
            return true;
        }
        B.Direction = toX > B.X ? 1 : -1;
        walked = false; walkOnArrival = walk;
        Enter(Pose.Approach, TravelTime(site.d, local ? 120 : 420));
        return true;
    }

    double reservedX, reservedY;

    // Keep the reserved seat when an unrelated corner is obscured. Never
    // chase a departing window, jump to another display or change the beat
    // of the approach. Once landed, Body.Follow owns the surprise and fall.
    bool TrackLanding(List<Edge> lines, Rectangle area)
    {
        if (destination is not Edge previous) return false;
        if (lines.Contains(previous)) return true;
        if (previous.Floor) return false;
        foreach (var edge in lines)
        {
            if (edge.Floor || edge.Id != previous.Id || edge.Left < area.Left || edge.Right > area.Right ||
                edge.Y < area.Top + 88 || edge.Y > area.Bottom) continue;
            int dx = edge.TranslationFrom(previous, lines);
            double x = toX + dx;
            if (Math.Abs(dx) > 24 || Math.Abs(edge.Y - toY) > 12 ||
                Math.Abs(x - reservedX) > 64 || Math.Abs(edge.Y - reservedY) > 40 ||
                x < edge.Left + 40 || x > edge.Right - 40) continue;
            destination = edge;
            toX = x; toY = edge.Y;
            return true;
        }
        return false;
    }

    bool StartWalk()
    {
        if (B.Ground is not Edge edge) return false;
        double left = B.X - edge.Left - 26, right = edge.Right - B.X - 26;
        if (Math.Max(left, right) < 28) return false;
        var friends = Company();
        var nearest = friends.Where(q => q.B.Ground == edge).MinBy(q => Math.Abs(q.B.X - B.X));
        bool visit = nearest != null && rng.Next(100) < VisitChance;
        B.Direction = visit ? (nearest!.MeetingPoint.x < B.X ? -1 : 1)
            : left >= 68 && right >= 68 ? rng.Next(2) * 2 - 1 : (left > right ? -1 : 1);
        double distance = Math.Min(B.Direction == 1 ? right : left, rng.Next(10, MaxWalk / 4 + 1) * 4);
        if (visit) distance = Math.Min(distance, Math.Abs(nearest!.MeetingPoint.x - B.X) - PersonalSpace);
        while (distance >= 12 && !PathClear(B.X + B.Direction * distance, B.Y, friends)) distance -= 4;
        if (distance < 12) return false;
        toX = B.X + distance * B.Direction; toY = B.Y;
        walked = true; walkOnArrival = false;
        Enter(Pose.Walk, TravelTime(distance, 40));
        return true;
    }

    // Leave a margin around each 72x88 cel, including the destination of another trip.
    bool PathClear(double x, double y, Flight[] friends)
    {
        foreach (var q in friends)
        {
            bool Blocked(double u, double v)
            {
                static double Gap(double dx, double dy) => Math.Max(Math.Abs(dx) / 80, Math.Abs(dy) / 96);
                // If a drag left the pair overlapping, allow a clean escape.
                double start = Gap(B.X - u, B.Y - v);
                if (start < 1) return Gap(x - u, y - v) < 1;
                for (int i = 1; i <= 20; i++)
                    if (Gap(B.X + (x - B.X) * i / 20 - u, B.Y + (y - B.Y) * i / 20 - v) < 1) return true;
                return false;
            }
            if (Blocked(q.B.X, q.B.Y)) return false;
            if (q.HasDestination && Blocked(q.toX, q.toY)) return false;
        }
        return true;
    }

    public void Cruise(Rectangle area)
    {
        var friends = Company();
        if (friends.Length != 0 && rng.Next(100) < VisitChance)
        {
            foreach (var q in friends.OrderBy(p => double.Hypot(p.B.X - B.X, p.B.Y - B.Y) - (Preference?.Invoke(p) ?? 0)))
            {
                var (friendX, friendY) = q.MeetingPoint;
                int facing = friendX >= B.X ? 1 : -1;
                if (Math.Abs(friendX - B.X) is >= 80 and <= 112 && Math.Abs(friendY - B.Y) <= 30)
                {
                    B.Direction = facing; Idle(); return;
                }
                foreach (int side in new[] { -facing, facing })
                {
                    double seat = friendX + side * PersonalSpace;
                    if (seat < area.Left + 36 || seat > area.Right - 36) continue;
                    double x = B.X + Math.Clamp(seat - B.X, -MaxFlightX, MaxFlightX);
                    double y = B.Y + Math.Clamp(friendY - B.Y, -MaxFlightY, MaxFlightY);
                    if (!PathClear(x, y, friends)) continue;
                    toX = x; toY = y;
                    BeginCruise(x < friendX ? 1 : -1);
                    if (x == B.X) B.Direction = facing;
                    return;
                }
            }
        }
        for (int attempt = 0; attempt < 8; attempt++)
        {
            double dx = rng.Next(32, MaxFlightX / 2 + 1) * 2 * (rng.Next(2) == 0 ? -1 : 1);
            double dy = rng.Next(-MaxFlightY / 2, MaxFlightY / 2 + 1) * 2;
            if (B.X + dx < area.Left + 36 || B.X + dx > area.Right - 36) dx = -dx;
            if (B.Y + dy < area.Top + 88 || B.Y + dy > area.Bottom) dy = -dy;
            toX = Math.Clamp(B.X + dx, area.Left + 36, area.Right - 36);
            toY = Math.Clamp(B.Y + dy, area.Top + 88, area.Bottom);
            if (!PathClear(toX, toY, friends)) continue;
            BeginCruise();
            return;
        }
        Idle();
    }
    void BeginCruise(int arrivalDirection = 0)
    {
        faceOnArrival = arrivalDirection;
        B.Direction = toX > B.X ? 1 : -1;
        Enter(Pose.Cruise, TravelTime(double.Hypot(toX - B.X, toY - B.Y), kind == 0 ? 100 : 140));
    }

    void Decide(List<Edge> lines, Rectangle area, bool friend, bool busy)
    {
        if (busy) { Enter(Pose.Idle, rng.Next(4, 9)); return; }
        if (untilLanding <= 0)
        {
            untilLanding = rng.Next(30, 55);
            if (Approach(lines, area, true, false)) return;
        }
        int roll = rng.Next(100);
        if (roll < 32) { Cruise(area); return; }
        if (roll < 54) { IdleAction(Pose.Think); return; }
        if (roll < 90 && untilShow <= 0)
        {
            if (friend && hello <= 0) { hello = 100; untilShow = 70; IdleAction(Pose.Wave); }
            else
            {
                var action = ChooseAction?.Invoke() ?? (roll < 65 ? Pose.Special : roll < 78 ? Pose.Trick : Pose.Treasure);
                Perform(action, area, fromIdle: !Animations.Solo(action));
            }
            return;
        }
        if (roll >= 95) IdleAction(Pose.Hover);
        else Idle();
    }
    public void Tick(List<Edge> lines, Rectangle area, double dt, bool friend, bool busy = false)
    {
        if (OnStage) return; // The shared beat owns movement, including the dash and the pause.
        screen = area; Age += dt; hello -= dt; untilShow -= dt; sitCooldown -= dt;
        if (B.Ground == null) untilLanding -= dt;
        double t = Age + 1e-9 >= duration ? 1 : Age / duration;
        if (State is Pose.Idle or Pose.Stand) RestingGesture();
        switch (State)
        {
            case Pose.Depart: case Pose.Grab: case Pose.Swing: return;
            case Pose.Arrive:
                if (t >= 1) Idle();
                break;
            case Pose.Idle:
                if (t >= 1) Decide(lines, area, friend, busy);
                break;
            case Pose.Cruise:
            case Pose.Approach:
                bool landing = State == Pose.Approach;
                if (landing && !TrackLanding(lines, area)) { Idle(); break; }
                B.X = fromX + (toX - fromX) * t;
                B.Y = fromY + (toY - fromY) * t;
                if (t >= 1)
                {
                    if (landing) { B.Ground = destination; Enter(Pose.Land, .34); }
                    else
                    {
                        if (faceOnArrival != 0) B.Direction = faceOnArrival;
                        Idle();
                    }
                }
                break;
            case Pose.Dash: Dash(dt); break;
            case Pose.Hover:
            case Pose.Wave:
                B.Y = fromY + Bob[(int)(Age * 10) % Bob.Length];
                if (t >= 1) { B.Y = fromY; Idle(); }
                break;
            case Pose.Encore:
            case Pose.Winded:
            case Pose.Cheer:
            case Pose.Yawn:
            case Pose.Stretch:
            case Pose.Hum:
            case Pose.Shiver:
            case Pose.Fan:
            case Pose.Think:
            case Pose.Skill:
            case Pose.Flourish:
            case Pose.Rain:
            case Pose.Snow:
            case Pose.Sun:
            case Pose.Breeze:
            case Pose.Special:
            case Pose.Treasure:
            case Pose.Trick:
                if (t >= 1) Idle();
                break;
            case Pose.Land:
            case Pose.Rest:
            case Pose.Nap:
            case Pose.Stand:
            case Pose.Walk:
                double x = B.X;
                if (!B.Follow(lines) || B.Ground is not Edge ground) { Enter(Pose.Look, .30); break; }
                if (State == Pose.Walk)
                {
                    // Translate the reserved endpoint with the window as well.
                    fromX += B.X - x; toX += B.X - x; toY = ground.Y;
                    double step = Math.Abs(toX - fromX) / duration * Math.Clamp(duration - Age + dt, 0, dt);
                    double ahead = B.X + B.Direction * step;
                    if (ahead < ground.Left + 20 || ahead > ground.Right - 20) { Stand(); break; }
                    B.X = ahead;
                }
                if (t < 1) break;
                if (State == Pose.Land)
                {
                    if (walkOnArrival) { walkOnArrival = false; if (!StartWalk()) Stand(); }
                    else Enter(Pose.Rest, rng.Next(4, 7));
                }
                else if (State is Pose.Rest or Pose.Walk) Stand();
                else if (busy) Enter(Pose.Stand, rng.Next(3, 7));
                else if (State == Pose.Stand && !walked && rng.Next(4) != 0 && StartWalk()) break;
                else if (State == Pose.Stand && rng.Next(4) == 0) Enter(Pose.Nap, 5);
                else Takeoff();
                break;
            case Pose.Launch:
            case Pose.Recover:
                B.Y = fromY + Rise[(int)(t * (Rise.Length - 1))];
                if (t >= 1) Idle();
                break;
            case Pose.Look: if (t >= 1) Enter(Pose.Shock, .52); break;
            case Pose.Shock: if (t >= 1) Enter(Pose.Fall); break;
            case Pose.Fall:
            case Pose.Toss:
                for (double left = dt; left > 0 && B.Ground == null; left -= 1.0 / 120)
                    B.Step(lines, Math.Min(left, 1.0 / 120), 0, DroppedEdge);
                if (B.Ground != null) { walked = walkOnArrival = false; Enter(Pose.Land, .34); }
                else if (Age > (State == Pose.Toss ? .55 : .64)) { untilLanding = 90; Enter(Pose.Recover, .6); }
                break;
        }
        B.X = Math.Clamp(B.X, area.Left + 36, area.Right - 36);
        if (B.Y < area.Top + 88) { B.Y = area.Top + 88; B.Vy = Math.Max(0, B.Vy); }
        B.Y = Math.Min(B.Y, area.Bottom);
    }
}
