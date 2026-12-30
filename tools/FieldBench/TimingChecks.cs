// Fixed-seed full rounds. Keep testing through the tail and reactions, not
// just the first time the pattern changes. Also run each recalled variant.
static class TimingChecks
{
    static void Check(bool ok, SpellCard c, string reason)
    {
        if(!ok) throw new InvalidOperationException($"{c.Name}: {reason}");
    }

    static void CheckCurtain(PlayField f,int age, SpellCard c)
    {
        var center=new System.Numerics.Vector2(f.Caster.X,f.Caster.Y);
        if(age is 0 or 4 or 7)
        {
            var ring=f.Bullets.TakeLast(28).ToArray();
            var offset=ring[0].Path[0]-center;
            Check(ring.Length==28 && ring.All(b=>b.Path[0]==ring[0].Path[0]) &&
                offset.Length() is >54 and <56 && (offset.X>0)==(age==4),c,"red ring source or side");
            if(age==7) Check(f.Bullets.Count==84,c,"three red rings per second");
        }
        if(age is 115 or 120 or 216)
        {
            bool blue=age==216;
            int count=blue ? 52 : 10;
            var rings=f.Bullets.Where(b=>b.ColorIndex==(blue?2:1)).TakeLast(count*2).ToArray();
            Check(rings.Length==2*count,c,"two side rings");
            foreach(int side in new[]{-1,1})
            {
                var shots=rings.Skip(side<0 ? 0 : count).Take(count);
                var origin=shots.First().Path[0];
                Check(shots.All(b=>b.Path[0]==origin) && (origin.X-center.X)*side>(blue?300:100),
                    c,"side ring launch drifted to the middle");
            }
            if(age==120)
            {
                var previous=f.Bullets.First(b=>b.ColorIndex==1);
                var earlierOrigin=previous.Pos-6*new System.Numerics.Vector2(previous.Heading.X,previous.Heading.Y);
                Check((earlierOrigin-rings[0].Path[0]).Length()>.001f,c,"purple source did not shift");
            }
        }
        if(age is >=338 and <=347)
        {
            var rice=f.Bullets.Where(b=>b.Style==Shot.Rice && b.Path[0]==center).ToArray();
            bool fired=age is 338 or 340 or 342 or 343 or 345 or 347;
            Check(rice.Length==(fired ? 24 : 0),c,"six 24-way rice volleys per second");
            foreach(var shot in rice)
            {
                float a=MathF.Atan2(shot.Heading.Y,shot.Heading.X);
                Check(MathF.Abs(MathF.Cos(12*a))<.001f,c,"rice should hold fixed lanes");
            }
        }
    }

    static void CheckShells(PlayField f,SpellCard c)
    {
        var center=new System.Numerics.Vector2(f.Caster.X,f.Caster.Y);
        for(int i=0;i<3;i++)
        {
            var shell=f.Bullets.Where(b=>b.ColorIndex==i).ToArray();
            float[] radii=shell.Select(b=>(b.Pos-center).Length()/768).ToArray();
            float edge=i switch {0=>.21f,1=>.40f,_=>.59f};
            Check(radii.Length>150 && radii.Max()>edge && radii.Max()-radii.Min()>.14f &&
                shell.All(b=>b.Velocity==System.Drawing.PointF.Empty &&
                    b.Style==(i<2 ? Shot.Rice : Shot.Medium)),c,"frozen radial band "+i);
        }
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
                    case Figure.Steps:
                        if(age==50) CheckShells(f,c);
                        break;
                    case Figure.Phoenix:
                        if(age is 0 or 22 or 44 or 47 or 50 or 53 or 56)
                            Check(f.Bullets.Count(b=>b.Style==Shot.Rice && b.Path[0].X==f.Caster.X &&
                                b.Path[0].Y==f.Caster.Y)==36,c,"missing phoenix rim");
                        break;
                    case Figure.Copies:
                        if(age==68) Check(f.Bullets.Count(b=>b.ColorIndex==1)==8,c,"eight golden spokes");
                        break;
                    case Figure.Hell:
                        CheckCurtain(f,age,c);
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
        if(lengths.Count!=Enum.GetValues<Figure>().Count(f=>f!=Figure.Encounter)) throw new InvalidOperationException("missing period");
        Console.WriteLine($"Timing: {count} casts, {lengths.Count} originals, total {lengths.Values.Min()}..{lengths.Values.Max()} beats, longest empty {longestEmpty} active / {longestTailGap} incl. tail");
    }
}
