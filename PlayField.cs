using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;

internal sealed class PlayRunner(int id, Vector2 home)
{
    public int Id { get; } = id;
    public PointF Center => new(Pos.X, Pos.Y);
    public PointF Velocity => new(Move.X, Move.Y);
    public bool FaceLeft { get; internal set; }
    public int Hits { get; internal set; }
    public int Grazes { get; internal set; }
    public int Invincible { get; internal set; }
    public int GrazeFlash { get; internal set; }
    internal readonly Vector2 Home = home;
    internal Vector2 Pos = home, Move;
}

internal readonly record struct PlayMark(PointF Center, int ColorIndex, int Ticks, float Radius);

internal sealed class PlayBullet(Vector2 origin, Vector2 speed, int style, int color,
    float radius, float spin, int stopAge, int pause)
{
    public int Style { get; } = style;
    public int ColorIndex { get; } = color;
    public float Radius { get; } = radius;
    public PointF Center => new(Pos.X, Pos.Y);
    public PointF Velocity => new(delta.X, delta.Y);
    public PointF Heading => new(direction.X, direction.Y);
    internal Vector2 Pos = origin;
    internal readonly Vector2[] Path = new Vector2[PlayField.LookAhead + 1];
    internal ulong Touched;
    private int age;
    private Vector2 delta = speed, direction = speed;
    private readonly Vector2 turn = new(MathF.Cos(spin), MathF.Sin(spin));

    // 冰晶暂停、纸符转向都由这同一段轨迹推演，所有人共享，走完只提交第一拍。
    internal void Predict()
    {
        Vector2 v = direction;
        Path[0] = Pos;
        for (int step = 1; step < Path.Length; step++)
        {
            int t = age + step - 1;
            bool stopped = t >= stopAge && t < stopAge + pause;
            Path[step] = stopped ? Path[step - 1] : Path[step - 1] + v;
            if (!stopped && spin != 0)
                v = new(v.X * turn.X - v.Y * turn.Y, v.Y * turn.X + v.X * turn.Y);
            if (step == 1) direction = v;
        }
    }

    internal bool Advance(int width, int height)
    {
        delta = Path[1] - Pos;
        Pos = Path[1];
        age++;
        return age > 120 || Pos.X < -20 || Pos.X > width + 20 || Pos.Y < -20 || Pos.Y > height + 20;
    }
}

// 纯逻辑，单位是屏幕像素，每拍 100 ms。相同尺寸、阵容、种子可重放。
internal sealed class PlayField
{
    internal static readonly int[] Casters = [88, 10, 0, 1, 4, 8, 18, 19];
    static int Pattern(int id) => (uint)id < SpellBook.Count ? SpellBook.Pattern(id) : -1;
    internal static string Title(int id) => (uint)id < SpellBook.Count ? SpellBook.Title(id) : "";
    internal static string Hint(int id) => Pattern(id) switch
    {
        88 => "沿着圆环的缺口换位", 10 => "四处藏身，九枚先发、五枚追击",
        0 => "穿过两束纸符的交叉口", 1 => "避开斜向掠过的星列",
        4 => "趁冰晶静止时换位", 8 => "留神表盘里慢一拍的飞刀",
        18 => "看准左右交替的斩波空隙", 19 => "循着花瓣弯转的方向躲闪", _ => ""
    };

    public int CasterId { get; }
    public int PatternId { get; }
    public int Seed { get; }
    public int Tick { get; private set; }
    public int Duration => 200;
    public bool Done => Tick >= Duration;
    public PointF Caster => new(source.X, source.Y);
    public IReadOnlyList<PlayRunner> Runners => runners;
    public IReadOnlyList<PlayBullet> Bullets => bullets;
    public IReadOnlyList<PlayMark> Marks => marks;

    internal const int LookAhead = 6;
    internal const float HitRadius = 13;
    private const float Down = MathF.PI / 2;
    private readonly int width, height;
    private readonly float scale, phase;
    private readonly float ringSpeed = 12, ringStart;
    private readonly int ringArc;
    private readonly bool compact, onDesktop;
    private readonly Vector2 source, min, max;
    private readonly PlayRunner[] runners;
    private readonly Vector2[] choices = new Vector2[17];
    private readonly List<PlayMark> marks = new(24);
    private readonly List<PlayBullet> bullets = new(256), nearby = new(48);

    public PlayField(int width, int height, int casterId, int[] dodgerIds, int seed,
        PointF? origin = null, PointF[]? positions = null)
    {
        PatternId = Pattern(casterId);
        if (Array.IndexOf(Casters, PatternId) < 0) throw new ArgumentOutOfRangeException(nameof(casterId));
        if (dodgerIds.Length > 64) throw new ArgumentOutOfRangeException(nameof(dodgerIds));
        if (positions != null && positions.Length != dodgerIds.Length)
            throw new ArgumentException("每个躲避者需要一个起点", nameof(positions));
        this.width = width;
        this.height = height;
        CasterId = casterId;
        Seed = seed;
        phase = new Random(seed).NextSingle() * MathF.Tau;
        compact = height < 620 || width < 1000;
        scale = Math.Clamp(Math.Min(width / 1370f, height / 790f), .64f, 2.5f);
        onDesktop = origin.HasValue || positions != null;
        min = onDesktop ? new(36, 44) : new(40, 113);
        max = Vector2.Max(min, onDesktop ? new(width - 36, height - 44) : new(width - 40, height - 48));
        source = origin is PointF p ? Bound(new(p.X,p.Y)) : new(width / 2f, Math.Max(118, height * .21f));
        runners = new PlayRunner[dodgerIds.Length];
        // 先保留原位，再处理落在边界和战报下的人，最后挪开重叠的人。
        for (int pass = 0; pass < (onDesktop ? 3 : 1); pass++)
        for (int i = 0; i < runners.Length; i++)
        {
            if (runners[i] != null) continue;
            float x = width * ((i + .9f) / (runners.Length + .8f));
            float y = height * ((i % 2 == 0 ? .73f : .53f) + .04f * MathF.Sin(phase + i));
            Vector2 requested = positions == null ? new(x, y) : new(positions[i].X, positions[i].Y);
            Vector2 at = Bound(requested);
            if (onDesktop && pass == 0 && at != requested) continue;
            if (onDesktop && !Vacant(at))
            {
                if (pass < 2) continue;
                at = NearestSlot(at);
            }
            runners[i] = new(dodgerIds[i], at) { FaceLeft = at.X > source.X };
        }
        ringArc = compact ? 12 : 18;
        if (onDesktop && PatternId == 88 && runners.Length != 0)
        {
            // 第一圈的一颗珠子从施术者原位朝同伴所在的方向发出。
            // 按实际间距补足射程，超宽屏两角的同伴也能等到数次珠环。
            float far = 0;
            foreach (var r in runners) far = Math.Max(far, Vector2.Distance(source, r.Home));
            ringSpeed = Math.Max(ringSpeed, far / (88 * scale));
            ringArc = Math.Clamp((int)(far / 84), ringArc, 42);
            Vector2 ray = runners[(int)((uint)seed % (uint)runners.Length)].Home - source;
            ringStart = MathF.Atan2(ray.Y, ray.X) - (ringArc / 2) * MathF.Tau / (3 * ringArc) - phase * .31f;
        }
        for (int i = 0; i < 16; i++)
            choices[i + 1] = Polar(i * MathF.PI / 4, (i < 8 ? 8f : 18f) * scale);
    }

    private Vector2 Bound(Vector2 v)
    {
        v = Vector2.Clamp(v, min, max);
        // 只有顶部中央的战报需要留白。两侧仍允许角色贴着屏幕上沿躲闪。
        if (!onDesktop || v.Y >= 108) return v;
        float dx = v.X - width * .5f;
        float margin = 236 - Math.Abs(dx);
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

    public void Step()
    {
        if (Done) return;
        Tick++;
        marks.Clear();
        if (Tick >= Duration - 20)
        {
            // 最后五拍碎星不再造成判定，之后留十五拍显示结算。
            if (Tick >= Duration - 15) bullets.Clear();
            else
            {
                foreach (var b in bullets) b.Predict();
                AdvanceBullets();
            }
            foreach (var r in runners)
            {
                r.Move = Vector2.Zero;
                r.Invincible = r.GrazeFlash = 0;
            }
            return;
        }

        int period = PatternId switch { 10 => 24, 1 => 10, 4 => 20, 8 => 21, 18 => 17, _ => 14 };
        if (compact && PatternId != 18) period += PatternId == 10 ? 10 : 4;
        for (int t = 14, wave = 0; t <= 155; t += period, wave++)
        {
            int delay = t - Tick;
            if (delay is >= 0 and <= 6) Volley(wave, delay, false);
            if (PatternId == 10 && delay is >= -8 and <= -2) Volley(wave, delay + 8, true);
        }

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

    private void Volley(int k, int delay, bool echo)
    {
        float a = phase + k * .71f;
        int side = (k & 1) == 0 ? 1 : -1;
        bool Warn(Vector2 p, int shade)
        {
            if (delay == 0) return false;
            marks.Add(new(new(p.X, p.Y), shade & 3, delay, 16));
            return true;
        }
        void Fire(Vector2 p, float angle, float speed, int style, int shade, float radius,
            float spin = 0, int stop = 0, int pause = 0)
        {
            bullets.Add(new(p, Polar(angle, speed * scale), style, shade & 3, radius, spin, stop, pause));
        }
        switch (PatternId)
        {
            case 88: // 缺口沿着下一圈移动，晚一拍也能从珠间钻过。
                if (Warn(source, k)) break;
                int arc = ringArc;
                for (int j = 0; j < 3 * arc; j++)
                    if (j % arc >= 3)
                        Fire(source, ringStart + a * .31f + j * MathF.Tau / (3 * arc), ringSpeed, 0, k + j / arc, j % 3 == 0 ? 8 : 5);
                break;
            case 10: // 四方棱镜分别扇射九枚、逆旋五枚。
                for (int j = 0; j < 4; j++)
                {
                    Vector2 p = new(width * (j % 2 == 0 ? .06f : .94f), height * (j < 2 ? .25f : .9f));
                    if (Warn(p, j)) continue;
                    float aim = MathF.Atan2(height * .57f - p.Y, width / 2f - p.X);
                    for (int n = -4; n <= 4; n += echo ? 2 : 1)
                        Fire(p, aim + n * .16f + .08f * MathF.Sin(a + j), echo ? 17 : 12, 1, j, 6, (echo ? -.008f : .005f) * side);
                }
                break;
            case 0:
                // 符签在施术者两侧起手。靠边时把发射点收回工作区，
                // 靠下时翻转弹道，在中间时上下轮换，避免朝屏外放空。
                float half = width * .225f;
                float mid = onDesktop ? Math.Clamp(source.X, half + 18, width - half - 18) : source.X;
                int flip = onDesktop && (source.Y > height * .68f || source.Y > height * .32f && side < 0) ? -1 : 1;
                for (int j = -1; j <= 1; j += 2)
                {
                    Vector2 p = new(mid + j * half, source.Y);
                    if (onDesktop) p = Bound(p);
                    if (Warn(p, j + 1)) continue;
                    int spread = compact ? 5 : 8;
                    for (int n = -spread; n <= spread; n++)
                        Fire(p, flip * (Down + j * (.39f + n * 1.17f / spread + .22f * MathF.Sin(a))), 13, 2, j + 1, 6, -.012f * j * flip);
                }
                break;
            case 1:
                for (int j = 0; j < 7; j++)
                {
                    Vector2 p = new(width * (j + .5f + .35f * MathF.Sin(a)) / 7, 76);
                    if (Warn(p, k + j)) continue;
                    for (int n = 0; n < 3; n++)
                        Fire(p, Down + (.29f + n * .052f) * side, 15 + 3 * n, 3, k + j + n, 5 + n * 2);
                }
                break;
            case 4:
                for (int j = -1; j <= 1; j += 2)
                {
                    Vector2 p = new(width * (.5f + j * .24f), height * .32f);
                    if (Warn(p, k)) continue;
                    for (int n = 0; n < 24; n++)
                        Fire(p, a + n * MathF.Tau / 24, 14 + n % 2 * 3, 4, n, 6, 0, 9, 6);
                }
                break;
            case 8:
                Vector2 dial = new(width * .5f, height * .54f);
                for (int j = 0; j < 12; j++)
                {
                    float angle = a / 3 + j * MathF.Tau / 12;
                    Vector2 p = dial + Polar(angle, 1) * new Vector2(width * .43f, height * .36f);
                    if (Warn(p, j)) continue;
                    float aim = MathF.Atan2(dial.Y - p.Y, dial.X - p.X);
                    for (int n = -1; n <= 1; n++)
                        Fire(p, aim + n * .25f + .13f * side, 17, 5, j + n, 5, 0, 6, n == 0 ? 6 : 0);
                }
                break;
            case 18:
                int rows = Math.Clamp((height - 100) / 60, 5, 20);
                for (int j = 0; j < rows; j++)
                {
                    if ((j + k * 3 + Seed % 6 + 6) % 6 == 0) continue;
                    Vector2 p = new(side > 0 ? 18 : width - 18, 84 + (height - 100) * (j + .5f) / rows);
                    if (Warn(p, k)) continue;
                    for (int n = 0; n < 2; n++)
                        Fire(p, (side < 0 ? MathF.PI : 0) + MathF.Sin(a) * .072f, 21 + n * 4, 7, n + k, 8);
                }
                break;
            case 19:
                for (int j = 0; j < 4; j++)
                {
                    Vector2 p = new(width * (j + .5f) / 4, 89);
                    if (Warn(p, j)) continue;
                    for (int n = -4; n <= 4; n += compact ? 2 : 1)
                        Fire(p, Down + n * .18f + .37f * MathF.Sin(a + j), 11 + (n & 1), 6, n + j, 6, .017f * side);
                }
                break;
        }
    }

    // 候选为停、八方向小步和八方向冲刺。第一拍按已选队友预留位置，后续假定队友停下。
    private void Steer(int index)
    {
        PlayRunner r = runners[index];
        // 每人隔两至三拍换一次步法，错开反应拍；撞上队友或中弹时立即重算。
        if (r.Invincible < 12 && (Tick + r.Id) % (2 + r.Id % 2) != 0)
        {
            Vector2 keep = Bound(r.Pos + r.Move);
            bool free = Vector2.DistanceSquared(keep, source) >= 90 * 90;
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
        int horizon = !compact && (Tick / 30 + r.Id + Seed % 3) % 3 == 0 ? 2 : LookAhead;
        float range = (Math.Max(25, ringSpeed) + 18) * scale * horizon + 80;
        foreach (var b in bullets)
            if (Vector2.DistanceSquared(b.Pos, r.Pos) < range * range) nearby.Add(b);

        Vector2 best = Vector2.Zero;
        float bestCost = float.MaxValue;
        foreach (Vector2 v in choices)
        {
            Vector2 end = Bound(r.Pos + v * LookAhead);
            float cost = (Vector2.DistanceSquared(end, r.Home) * .00055f
                + v.LengthSquared() * .026f + Vector2.DistanceSquared(v, r.Move) * .018f) / (scale * scale);
            Vector2 old = r.Pos;
            for (int t = 1; t <= horizon && cost < bestCost; t++)
            {
                Vector2 next = Bound(old + v);
                float weight = LookAhead + 1 - t;
                float casterDistance = Vector2.DistanceSquared(next, source);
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
                foreach (var b in nearby)
                {
                    float d = ClosestSquared(old - b.Path[t - 1], next - b.Path[t]);
                    float radius = b.Radius + HitRadius;
                    float safe = radius + 15 * Math.Clamp(scale, 1, 1.4f) + 3 * (r.Id % 3);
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
        if (Math.Abs(r.Move.X) > .1f) r.FaceLeft = r.Move.X < 0;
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
        if (r.Invincible > 0) r.Invincible--;
        if (r.GrazeFlash > 0) r.GrazeFlash--;
        Vector2 end = r.Pos + r.Move;
        ulong bit = 1UL << index;
        foreach (var b in bullets)
        {
            Vector2 a = r.Pos - b.Pos, z = end - b.Path[1];
            float d = ClosestSquared(a, z);
            float radius = HitRadius + b.Radius;
            float near = radius + Math.Clamp(scale * 22, 22, 32);
            if (d <= radius * radius)
            {
                b.Touched |= bit;
                if (r.Invincible > 0) continue;
                r.Hits++;
                r.Invincible = 12;
            }
            else if (r.Invincible == 0 && (b.Touched & bit) == 0 &&
                     d < near * near && Vector2.Dot(z, z - a) > 0)
            {
                b.Touched |= bit;
                r.Grazes++;
                r.GrazeFlash = 5;
            }
        }
        r.Pos = end;
    }
}
