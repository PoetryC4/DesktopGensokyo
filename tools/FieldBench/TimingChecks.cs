// Fixed-seed full rounds. Keep testing through the tail and reactions, not
// just the first time the pattern changes. Also run each recalled variant.
static class TimingChecks
{
    static void Check(bool ok, SpellCard c, string reason)
    {
        if(!ok) throw new InvalidOperationException($"{c.Name}: {reason}");
    }

    public static void Run()
    {
        var lengths = new Dictionary<Figure,int>();
        int count=0, longestEmpty=0, longestTailGap=0;
        foreach(var c in SpellBook.All.Concat(SpellBook.For(SpellBook.Satori))
            .Concat(SpellBook.For(16)).Concat(SpellBook.For(17)))
        {
            var f=new PlayField(1366,768,c,[3,6,22],104);
            if(!lengths.TryAdd(c.Figure,f.Duration))
                Check(f.Duration==lengths[c.Figure],c,"variant has a different timeline");
            Check(f.AttackTicks>0 && f.TailTicks>0 && f.ClearTick==PlayField.Release+f.AttackTicks+f.TailTicks
                && f.ResultTick==f.ClearTick+5 && f.ReturnTick==f.ResultTick+27 && f.Duration==f.ReturnTick+15,
                c,"invalid phase boundaries");
            int gap=0, activeGap=0, totalGap=0, cross=0, frost=0, waves=0, sweeps=0;
            bool crossing=false, laser=false;
            int[]? hits=null;
            for(int tick=1;tick<=f.Duration;tick++)
            {
                f.Step();
                int age=tick-PlayField.Release;
                Check(f.Tick==tick && f.Done==(tick==f.Duration) && f.Scored==(tick>=f.ResultTick),c,"clock ended early");
                if(age<0) continue;
                if(tick>=f.ClearTick)
                {
                    hits ??= f.Runners.Select(r=>r.Hits).ToArray();
                    Check(hits.SequenceEqual(f.Runners.Select(r=>r.Hits)) && f.Beams.Count==0,c,"damage during fade");
                    if(f.Scored) Check(f.Bullets.Count==0 && f.CasterResult==RoundMood.Winded,c,"score before clear");
                    continue;
                }

                gap=(f.Bullets.Count+f.Beams.Count+f.Marks.Count)==0 ? gap+1 : 0;
                totalGap=Math.Max(totalGap,gap);
                if(age==f.AttackTicks-1) Check(f.Beams.All(b=>b.Age+1>=b.Warmup+b.Sustain),c,"cut off beam before expiry");
                if(age<f.AttackTicks) activeGap=Math.Max(activeGap,gap);
                else Check(f.Beams.Count==0 && f.Marks.Count==0,c,"new warning or laser in tail");
                switch(c.Figure)
                {
                    case Figure.KillingLily:
                        bool crossed=f.Beams.Count==125;
                        if(crossed && !crossing) cross++;
                        crossing=crossed;
                        break;
                    case Figure.ShiveringStar:
                        if(f.Bullets.Any(b=>System.Numerics.Vector2.DistanceSquared(b.Pos,
                            new(f.Caster.X,f.Caster.Y))<400)) frost++;
                        break;
                    case Figure.Hell:
                        if(age==103) Check(f.Bullets.All(b=>b.ColorIndex==0),c,"red phase shortened");
                        if(age==153) Check(f.Bullets.Any(b=>b.ColorIndex==1) && f.Bullets.All(b=>b.ColorIndex<=1),c,"purple phase");
                        if(age==252) Check(f.Bullets.Any(b=>b.ColorIndex==2),c,"blue phase");
                        if(age==398) Check(f.Bullets.Any(b=>b.Style==Shot.Rice),c,"final needles");
                        break;
                    case Figure.Resurrection:
                        if(f.Beams.Any(b=>b.Age==0)) waves++;
                        if(age==650) Check(f.Beams.Count==24 && f.Beams.All(b=>b.WidthAt(0)>0),c,"final ring");
                        break;
                    case Figure.FinalSpark:
                        bool beam=f.Beams.Any(b=>b.WidthAt(0)>0);
                        if(beam && !laser) sweeps++;
                        laser=beam;
                        break;
                }
            }
            switch(c.Figure)
            {
                case Figure.KillingLily: Check(cross==2,c,"missing last five-way bloom"); break;
                case Figure.ShiveringStar: Check(frost==64,c,"partial last group"); break;
                case Figure.Resurrection: Check(waves==10,c,"missing blue finale"); break;
                case Figure.FinalSpark: Check(sweeps==3,c,"missing sweep"); break;
                case Figure.Hell: Check(f.AttackTicks>398,c,"truncated last phase"); break;
            }
            Check(activeGap<=5 && totalGap<=14,c,$"empty beats: active={activeGap} overall={totalGap}");
            longestEmpty=Math.Max(longestEmpty,activeGap);
            longestTailGap=Math.Max(longestTailGap,totalGap);
            count++;
        }
        if(lengths.Count!=Enum.GetValues<Figure>().Length) throw new InvalidOperationException("missing period");
        Console.WriteLine($"Timing: {count} casts, {lengths.Count} originals, total {lengths.Values.Min()}..{lengths.Values.Max()} beats, longest empty {longestEmpty} active / {longestTailGap} incl. tail");
    }
}
