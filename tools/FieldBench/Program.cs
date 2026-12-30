using System.Diagnostics;
using System.Numerics;
using System.Text;
using System.Runtime.CompilerServices;

Console.OutputEncoding = Encoding.UTF8;
if (args.Contains("--waves")) { EncounterChecks.Verify(); return; }
if (args.Contains("--timing")) { TimingChecks.Run(); return; }
if (args.Contains("--roam")) { PlacementChecks.Run(); return; }

static void Check(bool ok, [CallerArgumentExpression(nameof(ok))] string? expression = null)
{
    if (!ok) throw new InvalidOperationException($"PlayField invariant failed: {expression}");
}

Check(PlayField.ClosestSquared(new(-40, -1), new(35, -1)) <= 1.01f);
int[] team = [ 3,6,12,14,15,16,17,22,23,24 ];
int count = args.Length > 0 ? int.Parse(args[0]) : 12;
int n = args.Length > 1 ? int.Parse(args[1]) : 5;
// Warm up tiered JIT before the measured pass.
for (int i = 0; i < 4; i++)
    foreach (var caster in SpellBook.All)
    {
        var field = new PlayField(1366,768,caster,team[..n],9);
        while (!field.Done) field.Step();
    }
foreach (var (w,h) in new[] { (1366,768), (1920,1040), (800,540), (3840,2112), (640,420) })
{
    Console.WriteLine($"{w}x{h}, {count} seeds, {n} dodgers. Time excludes rendering, baseline, setup and assertions.");
    Console.WriteLine("id  flips peak   still hits graze  moved overlap   median/p95(us)    title");
    int allHits = 0, allStill = 0, allGrazes = 0;
    List<double> totalTimes = [];
    foreach (var caster in SpellBook.All)
    {
        int peak = 0, hits = 0, grazes = 0, moved = 0, overlap = 0, flips = 0, still = 0;
        List<double> times = [];
        for (int seed = 0; seed < count; seed++)
        {
            var f = new PlayField(w, h, caster, team[..n], seed);
            var replay = seed == 0 ? new PlayField(w,h,caster,team[..n],seed) : null;
            int[] ready = new int[n];
            var homes = f.Runners.Select(r => r.Pos).ToArray();
            var vx = new float[n];
            var pinned = new (Vector2 pos,int hits,int grazes)[n];
            var left = f.Runners.Select(r => r.FaceLeft).ToArray();
            Check(f.Tick == 0 && !f.Done);
            while (!f.Done)
            {
                long t = Stopwatch.GetTimestamp();
                f.Step();
                times.Add(Stopwatch.GetElapsedTime(t).TotalMicroseconds);
                replay?.Step();
                peak = Math.Max(peak, f.Bullets.Count);
                Check(f.Tick <= f.Duration);
                if (f.Tick == PlayField.Release-6) Check(f.Marks.Count > 0);
                if (f.Tick == PlayField.Release) Check(f.Bullets.Count > 0);
                if (f.Scored) Check(f.Bullets.Count == 0);
                foreach (var b in f.Bullets)
                {
                    Check(Enum.IsDefined(b.Style) && (uint)b.ColorIndex < caster.Palette.Length);
                    if (!b.Live(0)) continue;
                    // Same swept shots + cooldown, no steering.
                    for (int i = 0; i < n; i++)
                    {
                        if (f.Tick >= f.ClearTick || f.Tick < ready[i]) continue;
                        float d = PlayField.ClosestSquared(homes[i] - b.Path[0], homes[i] - b.Pos);
                        if (d <= MathF.Pow(PlayField.HitRadius + b.Radius,2))
                        {
                            still++;
                            ready[i] = f.Tick + PlayRunner.Protection;
                        }
                    }
                }
                foreach (var ray in f.Beams)
                    for(int i=0;i<n;i++)
                        if (f.Tick >= ready[i] && ray.Clearance(homes[i],homes[i],0)<=PlayField.HitRadius)
                        {
                            still++;
                            ready[i]=f.Tick+PlayRunner.Protection;
                        }
                foreach (var m in f.Marks) Check(m.Ticks >= 1 && m.Ticks <= 6);
                for (int i = 0; i < n; i++)
                {
                    var r = f.Runners[i];
                    if (replay != null)
                    {
                        var copy = replay.Runners[i];
                        Check(copy.Pos == r.Pos && copy.Hits == r.Hits && copy.Grazes == r.Grazes);
                    }
                    Check((MathF.Abs(r.Move.X) > .1f ? r.Move.X < 0 : left[i]) == r.FaceLeft);
                    left[i] = r.FaceLeft;
                    Check(r.Pos.X >= 39 && r.Pos.X <= w - 39 && r.Pos.Y >= 110 && r.Pos.Y <= h - 46);
                    Check(Vector2.DistanceSquared(r.Pos,new(f.Caster.X,f.Caster.Y)) >= 73 * 73);
                    Check(r.Invincible is >= 0 and <= PlayRunner.Protection && r.GrazeFlash is >= 0 and <= 5);
                    if(r.Resting)
                    {
                        if(r.HitAge==0) pinned[i]=(r.Pos,r.Hits,r.Grazes);
                        Check(pinned[i]==(r.Pos,r.Hits,r.Grazes) && r.Move==Vector2.Zero && r.GrazeFlash==0);
                    }
                    if (r.Move.LengthSquared() > 0.01f) moved++;
                    if (vx[i] * r.Move.X < -1) flips++;
                    vx[i] = r.Move.X;
                    for (int j = 0; j < i; j++)
                        if (Vector2.DistanceSquared(r.Pos, f.Runners[j].Pos) < 73 * 73) overlap++;
                }
            }
            Check(f.Bullets.Count == 0 && f.Marks.Count == 0);
            f.Step();
            Check(f.Tick == f.Duration);
            hits += f.Runners.Sum(r => r.Hits);
            grazes += f.Runners.Sum(r => r.Grazes);
        }
        times.Sort();
        allHits += hits;
        allStill += still;
        allGrazes += grazes;
        totalTimes.AddRange(times);
        Check(overlap == 0);
        Console.WriteLine($"{caster.Owner,2} {flips/count,5} {peak,4}  {still,6} {hits,4} {grazes,5} {100*moved/(n*times.Count),4}% {overlap,6}    {times[times.Count/2],6:F1} /{times[times.Count*95/100],6:F1}   {caster.Name}");
    }
    totalTimes.Sort();
    Console.WriteLine($"Overall stationary={allStill} dodge={allHits} graze={allGrazes} p95={totalTimes[totalTimes.Count*95/100]:F1} us");
    Check(allHits < allStill);
}
