using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;

internal enum RoundMood { None, Winded, Cheer, Recover }

internal sealed class PlayRunner(int id, Vector2 home)
{
    public RoundMood Result { get; internal set; }
    public int ReactionDelay { get; internal set; }
    public int Id { get; } = id;
    public PointF Center => new(Pos.X, Pos.Y);
    public PointF Velocity => new(Move.X, Move.Y);
    public bool FaceLeft { get; internal set; }
    public int Hits { get; internal set; }
    public int Grazes { get; internal set; }
    // Two quick flashes followed by a short, planted breathing cycle.
    // The contact frame counts as beat zero. Plan a fresh escape on expiry.
    internal const int FlashBeats = 3, RestBeats = 12, EscapeBeats = 3, Protection = RestBeats+EscapeBeats;
    internal bool Resting => Invincible>EscapeBeats;
    public int Invincible { get; private set; }
    internal int HitAge => Protection - Invincible;
    internal void Hit()
    {
        Hits++;
        Invincible = Protection;
        GrazeFlash = 0;
        Move = Vector2.Zero;
    }
    internal void CoolDown()
    {
        if (Invincible > 0) Invincible--;
        if (GrazeFlash > 0) GrazeFlash--;
    }
    internal void ClearReaction() => Invincible = GrazeFlash = 0;
    public int GrazeFlash { get; internal set; }
    internal readonly Vector2 Home = home;
    internal Vector2 Pos = home, Move;
}

internal readonly record struct PlayMark(PointF Center, int ColorIndex, int Ticks, float Radius);

internal enum Shot { Small, Medium, Large, Rice, Scale, Talisman, Knife, Star, Butterfly, Crystal, Heart, Bubble, Pellet, Petal, Flame, Needle,
    Doll, Blossom, Rosette, SunOrb, Square, Moon, Beast, Bird, PaperMan, Arrow, Dream, Lily, WindSeal, IceChunk,
    RedBolt, WispFire, BrushDrop, LoomPin, DewSpike, Cantabile, CinderRock, JadeArc, GravityStone }

// The painted pixel masters and collision discs share their nominal size.
internal static class ShotSizes
{
    internal static int Radius(Shot type) => type switch
    {
        Shot.Pellet => 3,
        Shot.Rice or Shot.Needle or Shot.Arrow => 4,
        Shot.JadeArc or Shot.RedBolt or Shot.WispFire or Shot.BrushDrop or Shot.Crystal or Shot.Flame or Shot.Square or Shot.Dream => 6,
        Shot.CinderRock or Shot.Star or Shot.Butterfly or Shot.Heart or Shot.WindSeal => 7,
        Shot.Blossom or Shot.Beast or Shot.Bird or Shot.PaperMan or Shot.IceChunk or Shot.Cantabile => 8,
        Shot.GravityStone or Shot.Medium or Shot.Doll => 9,
        Shot.Rosette => 10, Shot.Bubble => 12, Shot.Large => 15,
        Shot.SunOrb => 25, Shot.Moon => 38,
        _ => 5
    };
}

internal sealed class PlayBullet(Vector2 origin, Vector2 speed, Shot style, int color,
    float radius, float spin, int stopAge, int pause, Vector2? release,
    Vector2 walls, int bounce, float gravity, int targetId, int bloom, int releaseInk, int lifetime)
{
    // A snapshot of the intended recipient, not a homing instruction.
    public int TargetId { get; } = targetId;
    public Shot Style { get; private set; } = style;
    public int ColorIndex { get; private set; } = color;
    internal bool Forming => bloom>0 && age<=bloom;
    internal float Focus => bloom==0 ? 1f : Math.Clamp((age-1f)/bloom,0,1);
    internal bool Live(int step) => age+step>bloom && age+step<=lifetime;
    public float Radius { get; } = radius;
    public PointF Center => new(Pos.X, Pos.Y);
    public PointF Velocity => new(delta.X, delta.Y);
    public PointF Heading => new(direction.X, direction.Y);
    internal Vector2 Pos = origin;
    internal readonly Vector2[] Path = new Vector2[PlayField.LookAhead + 1];
    // Absolute position after n active beats. Cache the overlapping predictions:
    // a curved shot needs only one new sample per beat after launch.
    internal int ReturnedBy=-1;
    internal bool KeepForPath { get; init; }
    internal Func<int,Vector2>? PositionAt { get; init; }
    internal float SealAngle { get; init; }
    internal float ExitAngle { get; init; }
    internal int TurnAge { get; init; }=int.MaxValue;
    internal float StampAngle => age>=TurnAge ? ExitAngle : SealAngle;
    int cachedAge=-1;
    internal ulong Touched;
    private int age;
    private int extraPause;
    internal void FreezeWhite(bool glint)
    {
        ColorIndex=5;
        // A few white points catch the light. No extra projectile or hitbox.
        if (glint && Style==Shot.Small && pause>0 && age<stopAge+pause) Style=Shot.Crystal;
    }
    internal void RevealKnifeTurn()
    {
        if (Style!=Shot.Knife || releaseInk<0 || release is not Vector2 next) return;
        // Rotate the frozen blade in place, not a duplicate at another radius.
        direction=next;
        ColorIndex=releaseInk;
    }
    internal void HoldOlderThan(int elapsed,int beats)
    {
        if (age>elapsed) extraPause=beats;
    }
    private int reflections = bounce;
    private Vector2 delta = speed, direction = speed;
    private readonly Vector2 turn = new(MathF.Cos(spin), MathF.Sin(spin));

    // 冰晶暂停、纸符转向都由这同一段轨迹推演，所有人共享，走完只提交第一拍。
    internal void Predict()
    {
        if (PositionAt is { } curve)
        {
            if (extraPause>0 || cachedAge!=age-1 || age==0)
            {
                Path[0]=Pos;
                for (int i=1;i<Path.Length;i++)
                    Path[i]=i<=extraPause ? Pos : curve(Math.Min(age+i-extraPause,lifetime));
            }
            else
            {
                Array.Copy(Path,1,Path,0,Path.Length-1);
                Path[^1]=curve(Math.Min(age+Path.Length-1,lifetime));
            }
            cachedAge=extraPause>0 ? -1 : age;
            direction=Path[1]-Path[0];
            return;
        }
        Vector2 v = direction;
        int left = reflections;
        Path[0] = Pos;
        for (int step = 1; step < Path.Length; step++)
        {
            int t = age + Math.Max(0,step-1-extraPause);
            if (release is Vector2 changed && t == stopAge + pause) v = changed;
            bool stopped = step<=extraPause || (t >= stopAge && t < stopAge + pause);
            Path[step] = stopped ? Path[step - 1] : Path[step - 1] + v;
            if (!stopped && left > 0)
            {
                ref Vector2 pt = ref Path[step];
                if (pt.X<0 || pt.X>walls.X)
                {
                    pt.X = pt.X<0 ? -pt.X : 2*walls.X-pt.X;
                    v.X = -v.X;
                    left--;
                }
                if (pt.Y<0)
                {
                    pt.Y = -pt.Y;
                    v.Y = -v.Y;
                    left--;
                }
            }
            if (!stopped) v.Y += gravity;
            if (!stopped && spin != 0)
                v = new(v.X * turn.X - v.Y * turn.Y, v.Y * turn.X + v.X * turn.Y);
            if (step == 1)
            {
                if (left<reflections && Style==Shot.Star) Style=Shot.Needle;
                direction = v; reflections = left;
            }
        }
    }

    internal bool Advance(int width, int height)
    {
        delta = Path[1] - Pos;
        Pos = Path[1];
        if (extraPause>0) { extraPause--; return false; }
        if (Style==Shot.Crystal && age==stopAge+pause) Style=Shot.Small;
        if (releaseInk>=0 && age==stopAge+pause) ColorIndex=releaseInk;
        age++;
        // An orbit can cross the upper edge and curl back. Its authored
        // lifetime, rather than the first exit, ends this flower.
        if ((Style==Shot.Rosette || KeepForPath) && PositionAt!=null) return age>lifetime;
        float margin=MathF.Max(24,Radius+2);
        return age > lifetime || Pos.X < -margin || Pos.X > width + margin || Pos.Y < -margin || Pos.Y > height + margin;
    }
}

// 纯逻辑，单位是屏幕像素，每拍 100 ms。相同尺寸、阵容、种子可重放。
internal sealed partial class PlayField
{
    public SpellCard Card { get; }
    public int CasterId => Card.Owner;
    public string CardName => Card.Name;
    public int[] Palette => IsWorld ? WorldPalette(CurrentWave.Kind) : Card.Palette;
    public int Accent => Palette[0];
    public const int Entry = 12, Release = 30;
    public bool Entering => Tick < Entry;
    public bool Leftward => Entering ? start.X > perch.X : facingLeft;
    internal PointF StartPost => new(perch.X,perch.Y);
    internal bool CasterMoving { get; private set; }
    public int Seed { get; }
    public int Tick { get; private set; }
    // The spell owns its attack and travel time. Only entrance, fade,
    // reactions and the return home share a clock across all cards.
    private readonly SpellTiming timing;
    internal const int FadeBeats=5, ReactionBeats=24, MaxDelay=3, ReturnBeats=15;
    internal int AttackTicks => timing.AttackTicks;
    internal int TailTicks => timing.TailTicks;
    internal int ClearTick => Release + AttackTicks + TailTicks;
    internal int ResultTick => ClearTick + FadeBeats;
    internal int CodaTick => ResultTick + ReactionBeats + MaxDelay;
    internal int ReturnTick => CodaTick+ExtraBeats;
    public int Duration => ReturnTick+ReturnBeats;
    public RoundMood CasterResult { get; private set; }
    public bool Scored => Tick>=ResultTick;
    public bool Done => Tick >= Duration;
    public PointF Caster
    {
        get
        {
            Vector2 p = Entering && start!=perch ? Vector2.Lerp(start, perch, Tick / (float)Entry) : source;
            return new(p.X,p.Y);
        }
    }
    public IReadOnlyList<PlayRunner> Runners => runners;
    public IReadOnlyList<PlayBullet> Bullets => bullets;
    public IReadOnlyList<PlayMark> Marks => marks;

    internal const int LookAhead = 6;
    internal const float HitRadius = 13;
    private const float Down = MathF.PI / 2;
    private readonly int width, height;
    private readonly float scale, phase;
    private readonly bool compact, onDesktop;
    private readonly Vector2 start, perch, min, max;
    private Vector2 source;
    private bool facingLeft;
    private readonly Vector2[]? course;
    private readonly PlayRunner[] runners;
    private readonly Vector2[] choices = new Vector2[17];
    private readonly List<PlayMark> marks = new(24);
    private readonly List<PlayBullet> bullets = new(256), nearby = new(48);

    public PlayField(int width, int height, SpellCard card, int[] dodgerIds, int seed,
        PointF? origin = null, PointF[]? positions = null)
    {
        Card = card;
        if(card.Route is { } route)
        {
            encounter=new();
            ExtraBeats=HasCoda(route.Parts[^1].Kind,dodgerIds)?24:0;
            timing=new(route.Beats,40);
        }
        else timing=SpellTiming.For(card.Figure);
        if (dodgerIds.Length > 64) throw new ArgumentOutOfRangeException(nameof(dodgerIds));
        if (positions != null && positions.Length != dodgerIds.Length)
            throw new ArgumentException("每个躲避者需要一个起点", nameof(positions));
        this.width = width;
        this.height = height;
        Seed = seed;
        phase = new Random(seed).NextSingle() * MathF.Tau;
        compact = height < 620 || width < 1000;
        scale = Math.Clamp(Math.Min(width / 1370f, height / 790f), .64f, 2.5f);
        onDesktop = origin.HasValue || positions != null;
        min = onDesktop ? new(36, 44) : new(40, 113);
        max = Vector2.Max(min, onDesktop ? new(width - 36, height - 44) : new(width - 40, height - 48));
        course = IsWave ? null : BuildCourse();
        float elevation=card.Figure==Figure.DivineWind ? .378f : card.Post==Post.Center ? .48f : .25f;
        source = perch = IsWave ? new(-4096,-4096) : course?[0] ?? new(width / 2f, Math.Max(158, height*elevation));
        start = origin is PointF p ? Vector2.Clamp(new(p.X,p.Y), min, max) : perch;
        facingLeft = start.X > perch.X;
        runners = new PlayRunner[dodgerIds.Length];
        // 先保留原位，再处理落在边界和战报下的人，最后挪开重叠的人。
        for (int pass = 0; pass < 3; pass++)
        for (int i = 0; i < runners.Length; i++)
        {
            if (runners[i] != null) continue;
            float x = width * ((i + .9f) / (runners.Length + .8f));
            float y = height * ((i % 2 == 0 ? .73f : .53f) + .04f * MathF.Sin(phase + i));
            Vector2 requested = positions == null ? new(x, y) : new(positions[i].X, positions[i].Y);
            Vector2 at = Bound(requested);
            if (onDesktop && pass == 0 && at != requested) continue;
            if (!Vacant(at))
            {
                if (pass < 2) continue;
                at = NearestSlot(at);
            }
            runners[i] = new(dodgerIds[i], at) { FaceLeft = at.X > source.X };
        }
        // Two step sizes in each cardinal and diagonal direction.
        for (int i = 0; i < 16; i++)
            choices[i + 1] = Polar(i * MathF.PI / 4, (i < 8 ? 8f : 18f) * scale);
    }

    private Vector2 Bound(Vector2 v)
    {
        v = Vector2.Clamp(v, min, max);
        // 只有顶部中央的战报需要留白。两侧仍允许角色贴着屏幕上沿躲闪。
        if (!onDesktop || v.Y >= 108) return v;
        float dx = v.X - width * .5f;
        float margin = 260 - Math.Abs(dx);
        if (margin > 0)
        {
            if (margin < 108 - v.Y) v.X += MathF.CopySign(margin, dx);
            else v.Y = 108;
        }
        return v;
    }

    private bool Vacant(Vector2 p)
    {
        if (Vector2.DistanceSquared(p, source) < 74 * 74) return false;
        foreach (var r in runners)
            if (r != null && Vector2.DistanceSquared(p, r.Pos) < 74 * 74) return false;
        return true;
    }

    private Vector2 NearestSlot(Vector2 start)
    {
        // 由近向外试探。即使几位来客都在同一扇窄窗边，也不重排整队。
        for (int radius = 2; radius <= width + height; radius += 4)
        {
            int steps = 8 + radius / 2;
            for (int i = 0; i < steps; i++)
            {
                Vector2 v = Bound(start + Polar(MathF.Tau * i / steps, radius));
                if (Vacant(v)) return v;
            }
        }
        return start;
    }

    internal static RoundMood Reaction(int hits,int roll)
    {
        if(hits==0) return RoundMood.Cheer;
        int chance=35+10*Math.Min(hits-1,5);
        return roll<chance ? RoundMood.Winded : RoundMood.Recover;
    }

    void FinishRound()
    {
        if(!IsWave) CasterResult=RoundMood.Winded;
        // Draw once per guest, independently of rendering, frame skips and
        // who else joined this spell. A replay repeats the same reactions.
        foreach (var r in runners)
        {
            var rng=new Random(unchecked(Seed ^ ((r.Id+1)*0x5bd1e995)));
            r.Result=Reaction(r.Hits,rng.Next(100));
            r.ReactionDelay=rng.Next(MaxDelay+1);
        }
    }

    public void Step()
    {
        if (Done) return;
        Tick++;
        CasterMoving=false;
        marks.Clear();
        beams.Clear();
        if(IsNight)ClearWorldFrame();
        if (Tick >= ClearTick)
        {
            if (Scored)
            {
                if(Tick==ResultTick)
                {
                    bullets.Clear();
                    foreach (var r in runners) r.ClearReaction();
                    FinishRound();
                }
                return;
            }
            foreach (var b in bullets) b.Predict();
            AdvanceBullets();
            foreach (var r in runners)
            {
                r.Move = Vector2.Zero;
                r.CoolDown();
            }
            return;
        }

        if(IsWave)StepWave();
        else
        {
            MoveCaster(Tick-Release);
            if (Tick >= Release - 6) Pattern(Tick-Release);
        }
        if (Entering) return;
        foreach (var b in bullets) b.Predict();
        // 先做全部选路，再提交位置，避免同一对角色被看成相隔两拍。
        for (int i = 0; i < runners.Length; i++) Steer(i);
        for (int i = 0; i < runners.Length; i++) Resolve(i);
        AdvanceBullets();
    }

    private void AdvanceBullets()
    {
        for (int i = bullets.Count - 1; i >= 0; i--)
            if (bullets[i].Advance(width, height)) bullets.RemoveAt(i);
    }

    private static Vector2 Polar(float angle, float speed) => new(MathF.Cos(angle) * speed, MathF.Sin(angle) * speed);

    // Pattern() is defined separately so the solver and the drawing code
    // never need to know which spell is active.

    // 候选为停、八方向小步和八方向冲刺。第一拍按已选队友预留位置，后续假定队友停下。
    private void Steer(int index)
    {
        PlayRunner r = runners[index];
        if (r.Invincible > PlayRunner.EscapeBeats+1) { r.Move = Vector2.Zero; return; }
        bool storm=IsWave && CurrentWave.Kind==WaveKind.Maw && LocalBeat is >=StormImpact and <StormEnd;
        if(storm && LocalBeat<StormLock && RideGust(index))return;
        // 喘气结束的第一拍立即选路，不沿用中弹前的惯性。
        bool winter=Card.Figure==Figure.ShiveringStar;
        bool chains=IsWave && CurrentWave.Kind==WaveKind.Ota && LocalBeat<CurrentWave.Beats;
        if (!winter && !IsWave && beams.Count==0 && r.Invincible == 0 && (Tick + r.Id) % (2 + r.Id % 2) != 0)
        {
            Vector2 keep = Bound(r.Pos + r.Move);
            bool free = Vector2.DistanceSquared(keep, source) >= 90 * 90 &&
                (course==null || ClosestSquared(keep-source,keep-Upcoming(3)) >= 100*100);
            for (int i = 0; i < runners.Length && free; i++)
            {
                if (i == index) continue;
                free = Vector2.DistanceSquared(keep, Reserved(i, index)) >= 74 * 74;
            }
            if (free)
            {
                r.Move = keep - r.Pos;
                return;
            }
        }
        nearby.Clear();
        // 轮流贴近弹幕擦身；狭小工作区则始终预判完整的六拍。
        int horizon = !IsWave && beams.Count==0 && !compact && (Tick / 30 + r.Id + Seed % 3) % 3 == 0 ? 2 : LookAhead;
        Vector2 weave=default;
        bool sidestep=winter && ColdStepFor(r,out weave,out horizon);
        int optionCount=chains?OtaChoices(r):choices.Length;
        var options=chains?otaOptions!:choices;
        float range = (32 + (chains?38:18)) * scale * horizon + 80;
        foreach (var b in bullets)
            if (Vector2.DistanceSquared(b.Pos, r.Pos) < range * range ||
                b.PositionAt!=null && Vector2.DistanceSquared(b.Pos,b.Path[1])>32*32*scale*scale) nearby.Add(b);

        float pace=InBlizzard(r.Pos)?.54f:1f;
        // Only the desired destination changes. Nearby shots, moving blades and
        // other runners still take precedence in the ordinary path search.
        Vector2 goal=IsWorld ? CurrentWave.Kind switch
        {
            WaveKind.Firewheel=>WheelRetreat(index,r),
            WaveKind.Yuding=>JadeRetreat(r),
            WaveKind.Metyr=>MetyrLane(index,r),
            _=>r.Home
        } : r.Home;
        if(storm)
        {
            var aim=(goal-StormHub)/StormRadius;
            goal=StormHub+aim*StormRadius*MathF.Min(1,.67f/MathF.Max(.01f,aim.Length()));
        }
        Vector2 best = Vector2.Zero;
        float bestCost = float.MaxValue;
        for (int choice=sidestep ? -1 : 0; choice<optionCount; choice++)
        {
            Vector2 v=choice<0 ? weave : options[choice]*pace;
            Vector2 end = Bound(r.Pos + v * LookAhead);
            float cost = (Vector2.DistanceSquared(end, goal) * .00055f
                + v.LengthSquared() * .026f + Vector2.DistanceSquared(v, r.Move) * .018f) / (scale * scale);
            if(sidestep) cost+=Vector2.DistanceSquared(v,weave)*1.4f;
            Vector2 old = r.Pos;
            for (int t = 1; t <= horizon && cost < bestCost; t++)
            {
                Vector2 next = Bound(old + v);
                if(storm && ((next-StormHub)/StormRadius).LengthSquared()>.94f*.94f)
                {
                    cost=float.MaxValue;
                    break;
                }
                float weight = LookAhead + 1 - t;
                float casterDistance = Vector2.DistanceSquared(next, source);
                if (course!=null && Vector2.DistanceSquared(next,Upcoming(t)) < 105 * 105)
                    cost += 160 * weight;
                if (casterDistance < 90 * 90) cost += 80 * weight;
                if (t == 1 && casterDistance < 74 * 74) cost = float.MaxValue;
                for (int i = 0; i < runners.Length; i++)
                {
                    if (i == index) continue;
                    float d = Vector2.DistanceSquared(next, Reserved(i, index));
                    if (d < 104 * 104) cost += (104 * 104 - d) * weight * .002f;
                    if (t == 1 && d < 74 * 74) cost = float.MaxValue;
                }
                foreach (var m in marks)
                    if (t == m.Ticks && Vector2.DistanceSquared(next, new(m.Center.X, m.Center.Y)) < 62 * 62)
                        cost += weight * 80;
                if(encounter!=null)
                    foreach(var mob in encounter.Live)
                    {
                        if(mob.Radius<=0)continue;
                        var center=mob.Pos+mob.Delta*(t-1);
                        float d=ClosestSquared(old-center+mob.Delta,next-center);
                        float pad=mob.Radius+HitRadius;
                        if(d<(pad+25)*(pad+25))
                            cost+=weight*(d<pad*pad && t>=r.Invincible?360:24);
                    }
                foreach (var beam in beams)
                {
                    float clearance = beam.Clearance(old,next,t-1) - HitRadius;
                    if (clearance < 24)
                        cost += weight * ((24-clearance)*1.85f + (clearance<=0 && t>=r.Invincible ? 320 : 0));
                }
                foreach (var b in nearby)
                {
                    if (!b.Live(t)) continue;
                    float d = ClosestSquared(old - b.Path[t - 1], next - b.Path[t]);
                    float radius = b.Radius + HitRadius;
                    float safe = sidestep || chains ? radius+3 : radius + 15 * Math.Clamp(scale, 1, 1.4f) + 3 * (r.Id % 3);
                    if (d >= safe * safe) continue;
                    cost += weight * ((safe * safe - d) * .015f + (d <= radius * radius && t >= r.Invincible ? 300 : 0));
                }
                old = next;
            }
            if (cost < bestCost)
            {
                best = v;
                bestCost = cost;
            }
        }
        r.Move = Bound(r.Pos + best) - r.Pos;
    }

    private Vector2 Reserved(int other, int index) =>
        runners[other].Pos + (other < index ? runners[other].Move : Vector2.Zero);

    // 在相对坐标系里求原点到线段的最近距离，急速相向移动也不会穿过判定点。
    internal static float ClosestSquared(Vector2 a, Vector2 b)
    {
        Vector2 span = b - a;
        float sq = span.LengthSquared();
        if (sq < .00001f) return a.LengthSquared();
        return (a + span * Math.Clamp(-Vector2.Dot(a, span) / sq, 0, 1)).LengthSquared();
    }

    private void Resolve(int index)
    {
        PlayRunner r = runners[index];
        r.CoolDown();
        Vector2 end = r.Pos + r.Move;
        if(encounter!=null)
            foreach(var m in encounter.Live)
            {
                if(r.Invincible>0)break;
                if(m.Radius<=0)continue;
                float d=ClosestSquared(r.Pos-m.Pos+m.Delta,end-m.Pos);
                float radius=HitRadius+m.Radius;
                if(d<=radius*radius)r.Hit();
            }
        ulong bit = 1UL << index;
        foreach (var beam in beams)
        {
            float gap = beam.Clearance(r.Pos,end,0)-HitRadius;
            if (gap>22 || r.Invincible>0) continue;
            if (gap<=0) r.Hit();
            else if ((beamGrazed[beam.Lane]&bit)==0) { r.Grazes++; r.GrazeFlash=5; }
            beamGrazed[beam.Lane]|=bit;
        }
        foreach (var b in bullets)
        {
            if (!b.Live(1)) continue;
            Vector2 a = r.Pos - b.Pos, z = end - b.Path[1];
            float d = ClosestSquared(a, z);
            float radius = HitRadius + b.Radius;
            float near = radius + Math.Clamp(scale * 22, 22, 32);
            if (d <= radius * radius)
            {
                b.Touched |= bit;
                if (r.Invincible > 0) continue;
                if(r.Id==0 && b.ReturnedBy==1)Blame=true;
                r.Hit();
            }
            else if (r.Invincible == 0 && (b.Touched & bit) == 0 &&
                     d < near * near && Vector2.Dot(z, z - a) > 0)
            {
                b.Touched |= bit;
                if (Card.Figure==Figure.GrazeInferno) b.HoldOlderThan(0,ClearTick-Tick);
                r.Grazes++;
                r.GrazeFlash = 5;
            }
        }
        r.Pos = end;
        if (Math.Abs(r.Move.X) > .1f) r.FaceLeft = r.Move.X < 0;
    }
}
