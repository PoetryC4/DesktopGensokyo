using System.Drawing;
using System.Numerics;

static class PlacementChecks
{
    public static void Run()
    {
        CheckRecall();
        CheckSegments();
        CheckShiveringStar();
        CheckWave();
        MotionChecks.Run();
        CheckDivineWind();
        CheckTargeting();
        CheckRecordedPatterns();
        EarlyChecks.Run();
        MiddleChecks.Run();
        LateMechanics.Verify();
        CheckResults();
        CheckHitRecovery();
        string context="";
        void Check(bool ok,string what)
        {
            if(!ok) throw new InvalidOperationException(context+" "+what);
        }
        int total=0, touched=0, peak=0, moved=0;
        var seen=new HashSet<Shot>();
        var rng=new Random(670);
        foreach(var (w,h) in new[]{(640,420),(641,421),(768,1366),(1280,720),(1920,1040),(2560,1440),(3440,1440),(5120,1440),(7680,1080)})
        {
            var anchors=new PointF[]{new(36,44),new(w-36,44),new(w-36,h-44),new(36,h-44),new(w/2,h/2)};
            bool InArea(PointF p)=>p.X>=35.99f && p.X<=w-35.99f && p.Y>=43.99f && p.Y<=h-43.99f
                && (p.Y>=107.99f || Math.Abs(p.X-w*.5f)>=259.99f);
            int seed=0;
            foreach(var card in SpellBook.All)
            {
                var origin=anchors[(seed++)%anchors.Length];
                int count = seed%3==0 ? 9 : seed%3==1 ? 1 : 5;
                var team=Enumerable.Range(1,count).Select(i=>(i+card.Owner)%90).ToArray();
                PointF[] points=team.Select(i=> seed%7==0 ? origin : new PointF(rng.Next(w),rng.Next(h))).ToArray();
                var f=new PlayField(w,h,card,team,seed,origin,points);
                context=$"{w}x{h} {card.Name}";
                Check(f.Caster==origin,"origin");
                bool dodged=false, drifted=false;
                int released=0;
                while(!f.Done)
                {
                    f.Step();
                    if(f.Tick<PlayField.Release) Check(f.Bullets.Count==0,"subtitle must precede firing");
                    if(f.Tick==PlayField.Entry) Check(f.Caster==f.StartPost && (card.Post==Post.Roving || f.Caster.X==w*.5f),"entry post");
                    if(!f.Entering)
                    {
                        Check(InArea(f.Caster) && f.Caster.Y>=158 && f.Caster.Y<=h*.5f,"caster band");
                        if(f.Caster!=f.StartPost) drifted=true;
                    }
                    for(int j=0;j<f.Runners.Count;j++)
                    {
                        var r=f.Runners[j];
                        Check(InArea(r.Center),"runner bounds");
                        if(!f.Entering) Check(Vector2.Distance(r.Pos,new(f.Caster.X,f.Caster.Y))>73.99f,"caster clearance");
                        for(int k=0;k<j;k++) Check(Vector2.Distance(r.Pos,f.Runners[k].Pos)>73.99f,"runner clearance");
                        if(Vector2.DistanceSquared(r.Pos,r.Home)>64) dodged=true;
                    }
                    foreach(var b in f.Bullets)
                    {
                        seen.Add(b.Style);
                        Check(float.IsFinite(b.Center.X+b.Center.Y) && b.ColorIndex>=0 && b.ColorIndex<f.Palette.Length,"shot");
                    }
                    foreach(var mark in f.Marks)
                        Check(mark.Center.X>=0 && mark.Center.X<=w && mark.Center.Y>=0 && mark.Center.Y<=h,"marker");
                    released=Math.Max(released,f.Bullets.Count);
                }
                Check(released>0 && f.Bullets.Count==0,"release/clean");
                if(card.Post!=Post.Roving)Check(!drifted,"stationary");
                if(drifted)moved++;
                if(dodged)touched++;
                total++;
                peak=Math.Max(peak,released);
            }
            // Include encounter-only ammunition in the atlas coverage.
            // A raid has no caster and must never enter the spell deck.
            foreach(var route in NightRaid.Singles)
            {
                var f=new PlayField(w,h,route.Card(),[0,1,7,8,18],670);
                bool ice=false;
                while(!f.Done)
                {
                    f.Step();
                    foreach(var b in f.Bullets)
                    {
                        seen.Add(b.Style);
                        ice|=b.Style==Shot.IceChunk;
                        Check(float.IsFinite(b.Center.X+b.Center.Y) && b.ColorIndex>=0 && b.ColorIndex<f.Palette.Length,"night shot "+route.Name);
                    }
                }
                Check(ice==(route.Parts[0].Kind==WaveKind.Frost),"ice chunk ownership "+route.Name);
            }
            Console.WriteLine($"{w}x{h} ok");
        }
        Check(seen.Count==Enum.GetValues<Shot>().Length,"missing shots: "+string.Join(", ",Enum.GetValues<Shot>().Except(seen)));
        Console.WriteLine($"dodged={touched}/{total}, roving={moved}, peak={peak}, shapes={seen.Count}");
    }

    static void CheckDivineWind()
    {
        static void Need(bool ok,string message)
        {
            if(!ok) throw new InvalidOperationException("Wind: "+message);
        }
        foreach(int owner in new[]{42,SpellBook.Satori})
        {
            var card=SpellBook.For(owner).Single(c=>c.Figure==Figure.DivineWind);
            var f=new PlayField(1366,768,card,[0,1,3],104);
            var start=f.Caster;
            int[] totals=new int[6];
            var seen=new HashSet<PlayBullet>();
            List<int> starts=[];
            PlayBullet[] inner=[];
            Vector2 origin=new(start.X,start.Y);
            Vector2 top=origin-new Vector2(0,48*768f/486);
            while(!f.Done)
            {
                f.Step();
                int t=f.Tick-PlayField.Release;
                if(t<0) continue;
                Need(f.Caster==start && f.Beams.Count==0,"unexpected drift or laser");
                foreach(var b in f.Bullets)
                {
                    if(!seen.Add(b)) continue;
                    Need(b.TargetId==-1 && b.Style==Shot.WindSeal && b.Forming,"wrong style or target");
                    int ink=b.ColorIndex;
                    if(ink%3==0 && totals[ink]%300==0) starts.Add(t);
                    totals[ink]++;
                }
                if(t==27)
                {
                    inner=f.Bullets.Where(b=>b.ColorIndex==0).ToArray();
                    Need(inner.Length==300 && f.Bullets.Count==700,"three complete bands");
                    Need(inner.All(b=>b.Pos==b.Path[0] && b.Live(0)),"deposited seals must hold");
                    for(int k=0;k<5;k++)
                    {
                        float a=k*MathF.Tau/5;
                        Vector2 hub=origin+new Vector2(MathF.Sin(a),-MathF.Cos(a))*(48*768f/486);
                        Need(inner.Count(b=>Math.Abs(Vector2.Distance(b.Pos,hub)-48*768f/486)<.05f)>=60,"missing petal");
                    }
                }
                if(t==38)
                    Need(inner.Count(b=>Vector2.Distance(b.Pos,top)<11)>=60,"petal does not contract separately");
                if(t==47)
                {
                    var row=inner.Take(4).ToArray();
                    Vector2 strip=row[3].Pos-row[0].Pos;
                    Vector2 outward=(row[0].Pos+row[3].Pos)*.5f-top;
                    Need(strip.Length()>20 && Math.Abs(Vector2.Dot(Vector2.Normalize(strip),Vector2.Normalize(outward)))<.001f,
                        "four-seal strip is not tangent to flight");
                }
                if(t==f.AttackTicks-1)
                    Need(f.Bullets.Any(b=>b.ColorIndex==5 && b.Velocity!=PointF.Empty),"last blue release missing");
            }
            Need(starts.SequenceEqual([0,32,63,94,123,152,180,207,233,259,284,309]),"handoff cadence");
            Need(totals.SequenceEqual([1800,1200,1200,1800,1200,1200]),"truncated cycle");
        }
        Console.WriteLine("Divine Wind: 12 waves, five hubs, six colours, tangent rows and recall OK");
    }

    static void CheckResults()
    {
        static void Require(bool ok,string text)
        {
            if (!ok) throw new InvalidOperationException(text);
        }
        foreach(var (hits,percent) in new[]{(0,0),(1,35),(2,45),(3,55),(4,65),(5,75),(6,85),(30,85)})
        {
            var moods=Enumerable.Range(0,100).Select(n=>PlayField.Reaction(hits,n)).ToArray();
            Require(moods.Count(m=>m==RoundMood.Winded)==percent &&
                moods.All(m=>(m==RoundMood.Cheer)==(hits==0)),"fatigue threshold or perfect dodge");
        }
        foreach(var card in SpellBook.All)
        {
            var ids=Enumerable.Range(1,9).Select(i=>(i+card.Owner)%90).ToArray();
            var f=new PlayField(1366,768,card,ids,407);
            while(f.Tick<f.ResultTick-1) f.Step();
            Require(f.CasterResult==RoundMood.None && f.Runners.All(r=>r.Result==RoundMood.None),"early result");
            f.Step();
            var snapshot=f.Runners.Select(r=>(r.Pos,r.Hits,r.Grazes,r.Result,r.ReactionDelay)).ToArray();
            Require(f.CasterResult==RoundMood.Winded && f.Runners.All(r=>
                (r.Hits==0 ? r.Result==RoundMood.Cheer : r.Result is RoundMood.Winded or RoundMood.Recover)
                && r.ReactionDelay is >=0 and <=PlayField.MaxDelay),"incorrect resolution");
            while(!f.Done)
            {
                f.Step();
                Require(f.Bullets.Count==0 && f.Beams.Count==0 && f.Marks.Count==0 &&
                    snapshot.SequenceEqual(f.Runners.Select(r=>(r.Pos,r.Hits,r.Grazes,r.Result,r.ReactionDelay))),
                    "new hazard, damage or reroll after scoring");
            }
        }
        Console.WriteLine("all reactions, probability thresholds and frozen results OK");
    }

    static void CheckRecordedPatterns()
    {
        static void Require(bool ok, string message)
        {
            if(!ok) throw new InvalidOperationException(message);
        }
        static PlayField At(Figure figure,int age)
        {
            var f=new PlayField(1152,684,SpellBook.All.Single(c=>c.Figure==figure),[3,6,12,14,16],104);
            while(f.Tick<PlayField.Release+age) f.Step();
            return f;
        }
        Require(SpellBook.For(8) is [{ Figure: Figure.DollKnives }] &&
            SpellBook.For(7).Select(s=>s.Figure).SequenceEqual([Figure.Selene,Figure.RoyalFlare]),"EX deck");
        var spark=At(Figure.FinalSpark,54);
        var bearings=spark.Beams.ToArray();
        Require(bearings.Length==3 && bearings.All(b=>b.WidthAt(0)==0),"aim before firing");
        for(int t=1;t<=18;t++)
        {
            spark.Step();
            Require(spark.Beams.Count==bearings.Length,"sweep lost a ray");
            for(int i=0;i<bearings.Length;i++)
            {
                var b=spark.Beams[i];
                Require(b.TargetId==bearings[i].TargetId && (b.WidthAt(0)>0)==(t>=10),"locked volley");
                float expected=bearings[i].Angle+Math.Max(0,t-10)*.020f;
                Require(Math.Abs(b.Angle-expected)<.00001f,"unexpected sweep rate or direction");
            }
        }
        var ray=spark.Beams[0] with { Origin=default,PreviousOrigin=default,Angle=0,PreviousAngle=0 };
        Require(ray.Clearance(new(320,200),new(320,-200),0)<0 &&
            ray.Clearance(new(-100,0),new(-90,0),0)>0,"beam crossing or backblast");
        var moon=At(Figure.Moonlight,7);
        var left=moon.Beams[0].Angle;
        moon.Step();
        Require(moon.Beams.Count==2 && moon.Beams[0].Angle>left && moon.Beams.All(b=>b.Moon),"moon scissors");
        foreach(var id in new[]{Figure.RoyalFlare,Figure.Selene})
        {
            var f=At(id,0);
            var shot=f.Bullets.First(b=>b.Forming);
            var at=shot.Pos;
            for(int age=1;age<=4;age++)
            {
                Require(shot.Forming && !shot.Live(0) && shot.Pos==at,"harmless haze");
                f.Step();
            }
            Require(shot.Live(0) && !shot.Forming && shot.Pos!=at,"solid shot on fifth beat");
        }
        // Watch the *same* blades turn green. Adding a second wave in
        // place of the colour change creates a different escape route.
        var firstStop=At(Figure.DollKnives,14);
        var knives=firstStop.Bullets.ToDictionary(b=>b,b=>b.Pos);
        Require(knives.Keys.All(b=>b.ColorIndex!=2),"green blades before freeze");
        for(int i=0;i<10;i++) firstStop.Step();
        Require(firstStop.Bullets.Count==knives.Count && knives.All(p=>p.Key.Pos==p.Value) &&
            knives.Keys.Any(b=>b.ColorIndex==2),"knife turn duplicated or missing");
        var shells=At(Figure.Steps,50);
        Require(shells.Bullets.Select(b=>b.ColorIndex).Distinct().Count()==3 &&
            shells.Bullets.All(b=>b.Velocity==PointF.Empty),"three shells must stop together");
        for(int i=0;i<5;i++) shells.Step();
        Require(shells.Bullets.All(b=>(b.ColorIndex==0)==(b.Velocity!=PointF.Empty)),"first shell must move alone");
        var frost=At(Figure.Freeze,32);
        Require(frost.Bullets.Any() && frost.Bullets.All(b=>b.ColorIndex==5 && b.Velocity==PointF.Empty),
            "freeze must whiten existing ice");
        Require(frost.Bullets.Any(b=>b.Style==Shot.Crystal) && At(Figure.Freeze,66).Bullets.All(b=>b.Style!=Shot.Crystal),
            "ice sparkles only during the freeze");
        var clock=At(Figure.DollKnives,58);
        var frozen=clock.Bullets.ToDictionary(b=>b,b=>b.Pos);
        for(int i=1;i<12;i++)
        {
            clock.Step();
            Require(frozen.All(p=>p.Value==p.Key.Pos),"old blade moved during time stop");
        }
        clock.Step();
        Require(frozen.All(p=>p.Value!=p.Key.Pos) && clock.ClockStop<0,"blades resume together");
        Console.WriteLine("recorded patterns: beams, warm-up, sweep, haze, time stop OK");
    }

    static void CheckRecall()
    {
        var all=SpellBook.All;
        var copies=SpellBook.For(SpellBook.Satori);
        static bool Retired(SpellCard c) => c.Tier.Equals("Normal",StringComparison.OrdinalIgnoreCase)
            || c.Name.Contains("极限火花");
        if(all.Any(Retired) || Enumerable.Range(0,90).Any(owner=>SpellBook.For(owner).Any(Retired)))
            throw new InvalidOperationException("retired Normal card in original or guest deck");
        if(!SpellBook.For(1).Select(c=>c.Figure).Order().SequenceEqual([Figure.FinalSpark,Figure.DoubleSpark]))
            throw new InvalidOperationException("Marisa must have only Final Spark and Double Spark");
        if(all.Length!=83 || all.Length!=copies.Length || all.Any(c=>c.Owner==SpellBook.Satori)
            || all.Select(c=>c.Figure).Distinct().Count()!=Enum.GetValues<Figure>().Count(f=>f!=Figure.Encounter))
            throw new InvalidOperationException("duplicate, missing or recursive template");
        foreach(var c in all)
        {
            var copy=copies.Single(s=>s.Figure==c.Figure);
            if(copy.Owner!=SpellBook.Satori || copy.RecalledFrom!=c.Owner || !copy.Name.StartsWith("想起「")
                || copy.Post!=c.Post || copy.Palette!=c.Palette)
                throw new InvalidOperationException("lost origin in recall: "+c.Name);
            var f=new PlayField(1280,720,copy,[3,6,14,22],204);
            bool fired=false;
            while(!f.Done)
            {
                f.Step();
                fired|=f.Bullets.Count>0;
                if(f.CasterId!=SpellBook.Satori || f.Bullets.Any(b=>b.TargetId==SpellBook.Satori))
                    throw new InvalidOperationException("incorrect caster on "+copy.Name);
            }
            if(!fired || !f.Scored || f.CasterResult!=RoundMood.Winded || f.Bullets.Count+f.Beams.Count!=0)
                throw new InvalidOperationException("recall did not finish: "+copy.Name);
        }
        int casters=0;
        var random=new Random(217);
        for(int owner=0;owner<90;owner++)
        {
            var deck=SpellBook.For(owner);
            if(deck.Length==0) continue;
            casters++;
            var seen=new HashSet<Figure>();
            SpellCard? last=null;
            for(int i=0;i<deck.Length*48;i++)
            {
                var current=SpellBook.Draw(owner,last,random);
                if(current.Owner!=owner || (deck.Length>1 && current.Figure==last?.Figure))
                    throw new InvalidOperationException("invalid draw for "+owner);
                seen.Add(current.Figure);
                last=current;
            }
            if(seen.Count!=deck.Length) throw new InvalidOperationException("unreachable spell for "+owner);
        }
        Console.WriteLine($"draws OK: {casters} casters, {copies.Length} recallable spells");
    }

    static void CheckShiveringStar()
    {
        foreach(int owner in new[]{88,SpellBook.Satori})
        {
            var f = new PlayField(1366,768,SpellBook.For(owner).Single(c=>c.Figure==Figure.ShiveringStar),
                [3],104,new(120,500),[new(683,683)]);
            while(f.Tick<PlayField.Release) f.Step();
            var centre=new Vector2(f.Caster.X,f.Caster.Y);
            int count=f.Bullets.Count;
            if(count<24) throw new InvalidOperationException("incomplete ring");
            var rows = new List<double[]>();
            for(int row=0;row<8;row++)
            {
                if(row>0)for(int t=0;t<3;t++) f.Step();
                var sorted=f.Bullets.TakeLast(count).Select(b=>Math.Atan2(b.Heading.Y,b.Heading.X)).Order().ToArray();
                double pitch=Math.Tau/count;
                for(int i=0;i<count;i++)
                {
                    var next=i+1==count ? sorted[0]+Math.Tau : sorted[i+1];
                    if(Math.Abs(next-sorted[i]-pitch)>.00001)
                        throw new InvalidOperationException("missing or uneven frost pearl");
                    if(row==0)continue;
                    double offset=Math.Abs(Math.IEEERemainder(sorted[i]-rows[^1][i],pitch));
                    if(Math.Abs(offset-.5*pitch)>.00001)
                        throw new InvalidOperationException("gaps must interleave by exactly half a pitch");
                }
                rows.Add(sorted);
            }
            var tracker = new List<float>();
            while(f.Tick<PlayField.Release+50)
            {
                tracker.Add(f.Runners[0].Pos.X-centre.X);
                f.Step();
            }
            int turns=tracker.Where(x=>Math.Abs(x)>3).Select(x=>Math.Sign(x))
                .Aggregate((Last:0,Count:0),(a,x)=>(x,a.Count+(x!=a.Last?1:0))).Count;
            Console.WriteLine($"Cold / {owner}: {count} pearls, {turns} side changes, hits {f.Runners[0].Hits}");
            if(turns<5 || f.Runners[0].Hits>0) throw new InvalidOperationException("failed alternating frost route");
        }
    }

    static void CheckSegments()
    {
        var f=new PlayField(1152,684,SpellBook.All.Single(c=>c.Figure==Figure.KillingLily),[3],104,positions:[new(576,510)]);
        while (f.Tick<PlayField.Release) f.Step();
        var seed=f.Bullets.Single();
        float y=f.Caster.Y;
        for (int i=0;i<10;i++)
        {
            if(i>0) f.Step();
            if(seed.Style!=Shot.Bubble || f.Beams.Count!=0 || seed.Pos.Y<=y || f.Bullets.Count!=1)
                throw new InvalidOperationException("lily before seed reaches edge");
            y=seed.Pos.Y;
        }
        if(Math.Abs(y-684)>.01f) throw new InvalidOperationException("seed missed wall");
        f.Step();
        if(f.Beams[0].Origin!=seed.Pos || f.Beams[0].WidthAt(0)!=0)
            throw new InvalidOperationException("flower must open at the impact point");
        while(f.Tick<PlayField.Release+90) f.Step();
        if(f.Beams.Count!=125 || f.Beams.Any(b=>!float.IsFinite(b.Length)) ||
            f.Beams.Count(b=>b.Origin.Y==0 && b.Axis.Y>.999f)!=3 ||
            !f.Beams.Any(b=>b.Origin.X==0 && b.Axis.X>.999f) ||
            !f.Beams.Any(b=>b.Origin.X==1152 && b.Axis.X<-.999f))
            throw new InvalidOperationException("missing crossed lily stems or petals");
        Console.WriteLine("Lily seed, edge, warning, three down and two across OK");
        var segment=f.Beams[0] with { Origin=default,PreviousOrigin=default,Axis=Vector2.UnitX,
            PreviousAxis=Vector2.UnitX, Length=80, Radius=5 };
        if(segment.Clearance(new(40,-10),new(40,10),0)>=0 ||
            segment.Clearance(new(120,-10),new(120,10),0)<30 ||
            segment.Clearance(new(83,0),new(83,0),0)>=0 ||
            segment.Clearance(new(-10,0),new(-10,0),0)<=0)
            throw new InvalidOperationException("lily: crossing, extension or round cap");
    }

    static void CheckWave()
    {
        static void Require(bool ok,string note)
        {
            if (!ok) throw new InvalidOperationException(note);
        }
        static PlayField Create(int owner,int seed) => new(1366,768,
            SpellBook.For(owner).Single(c=>c.Figure==Figure.Wave), [3,6], seed, new PointF(60,150),
            [new(370,450),new(950,470)]);
        foreach(var (owner,ways,slices) in new[]{(21,5,5),(SpellBook.Satori,7,3)})
        {
            var f=Create(owner,1);
            var replay=Create(owner,42);
            var angles=new List<double>();
            for(int i=1;i<=PlayField.Release+85;i++)
            {
                f.Step(); replay.Step();
                if(i<PlayField.Release) continue;
                var fresh=f.Bullets.TakeLast(ways*slices).ToArray();
                Require(fresh.Length==ways*slices && fresh.All(b=>b.Style==Shot.Rice),"rice volleys");
                Require(f.Bullets.Select(b=>b.Pos).SequenceEqual(replay.Bullets.Select(b=>b.Pos)),
                    "wave geometry independent of seed");
                for(int row=0;row<slices;row++)
                {
                    var v=fresh[ways*row].Heading;
                    angles.Add(Math.Atan2(v.Y,v.X));
                }
            }
            // Measure the real directions modulo the separation of two adjacent spokes.
            double pitch=Math.Tau/ways;
            double Gap(int i) => Math.IEEERemainder(angles[i+1]-angles[i],pitch);
            int wall=72*slices;
            Require(Gap(wall-1)<0 && Math.Abs(Gap(wall))<.00001 && Gap(wall+1)>0,
                "rotating emitter realigns and the apparent bend changes sign");
            Require(Math.Abs(Gap(wall/2))>pitch*.49,"grains separate halfway through");
        }
        Console.WriteLine("wave alignment and fixed pattern OK");
    }

    static void CheckHitRecovery()
    {
        // Force an early hit in a populated field. Test collision immunity,
        // the fixed anchor and the first new route after the pause.
        foreach(var id in new[]{Figure.Hell,Figure.KillingLily,Figure.DoubleSpark,Figure.LunarImpact})
        {
            var f=new PlayField(1366,768,SpellBook.All.Single(c=>c.Figure==id),[3,6,14,20,25],51);
            while(f.Tick<PlayField.Release+8) f.Step();
            var r=f.Runners[0];
            r.Hit();
            var contact=(r.Pos,r.Hits,r.Grazes);
            for(int k=1;k<PlayRunner.RestBeats;k++)
            {
                f.Step();
                if (r.HitAge!=k || r.Move!=Vector2.Zero || contact!=(r.Pos,r.Hits,r.Grazes))
                    throw new InvalidOperationException($"hit drift or stacked damage in {id} beat {k}");
            }
            for(int k=PlayRunner.EscapeBeats;k>0;k--)
            {
                f.Step();
                if(r.Resting || r.Invincible!=k || r.Hits!=contact.Hits)
                    throw new InvalidOperationException("lost immunity while escaping "+id);
            }
            bool resumed=false;
            while(f.Tick<f.ClearTick && !resumed) { f.Step(); resumed=r.Invincible==0 && r.Pos!=contact.Pos; }
            if(!resumed) throw new InvalidOperationException("no new dodge after impact "+id);
        }
        Console.WriteLine("Hit recovery: stationary, immune, then replans OK");
    }

    static void CheckTargeting()
    {
        string[] retired=["壶中","壺中","湖葬","捕梦网","捕夢網","Dream Catcher","梦我梦中"];
        int[] sizes=[1,2,3,5,9];
        int aimedCards=0, mixedCards=0;
        foreach(var card in SpellBook.All)
        {
            if(retired.Any(s=>card.Name.Contains(s,StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"retired spell: {card.Name}");

            // Sparse roster IDs catch a runner index being mistaken for an actor ID.
            int[] guests=Enumerable.Range(1,sizes.Max()).Select(i=>(card.Owner+17*i)%90).ToArray();
            var baseline=new List<(int Fixed,int Aimed)>();
            foreach(int n in sizes)
            {
                int cap=Math.Min(3,n);
                var field=new PlayField(1920,1040,card,guests[..n],670);
                var eligible=field.Runners.Select(r=>r.Id).ToHashSet();
                var targeted=new HashSet<int>();
                var perTarget=new Dictionary<int,int>();
                var previous=new HashSet<PlayBullet>(ReferenceEqualityComparer.Instance);
                int aimedBeats=0;
                void Check(bool ok,string message)
                {
                    if(!ok) throw new InvalidOperationException($"{card.Name}, runners={n}, tick={field.Tick}: {message}");
                }
                Check(eligible.Count==n && !eligible.Contains(field.CasterId),"invalid team");
                while(!field.Done)
                {
                    // Aimed shots can survive into a later volley aimed at other guests.
                    // Compare references across just this step, never the whole live field.
                    previous.Clear();
                    previous.UnionWith(field.Bullets);
                    field.Step();
                    perTarget.Clear();
                    int fixedCount=0, aimedCount=0, sharedSeeds=0;
                    foreach(var shot in field.Bullets)
                    {
                        if(previous.Contains(shot)) continue;
                        int id=shot.TargetId;
                        if(card.Figure==Figure.KillingLily && shot.Style==Shot.Bubble && id==-1) sharedSeeds++;
                        if(id==-1) { fixedCount++; continue; }
                        Check(id!=field.CasterId && eligible.Contains(id),"target outside this cast");
                        targeted.Add(id);
                        perTarget[id]=perTarget.GetValueOrDefault(id)+1;
                        aimedCount++;
                    }
                    foreach(var ray in field.Beams)
                    {
                        int id=ray.TargetId;
                        if(id==-1) { fixedCount++; continue; }
                        Check(eligible.Contains(id),"beam target outside this cast");
                        targeted.Add(id);
                        perTarget[id]=perTarget.GetValueOrDefault(id)+1;
                        aimedCount++;
                    }
                    if(n==1) baseline.Add((fixedCount,aimedCount));
                    // A moon is one persistent body per launch. Locking a
                    // different visitor changes its next wall, time and stars.
                    if (card.Figure==Figure.LunarImpact)
                    {
                        Check(perTarget.Count<=cap,"too many simultaneous moon locks");
                        if (aimedCount>0) aimedBeats++;
                        continue;
                    }
                    var expected=baseline[field.Tick-1];
                    // Each locked lily produces a bloom. Only the five shared
                    // seeds can overlap the previous bloom before beat 82.
                    int copies=card.Figure==Figure.KillingLily && (field.Tick-PlayField.Release)%116<82 ? cap : 1;
                    Check(fixedCount==(expected.Fixed-sharedSeeds)*copies+sharedSeeds,"non-aimed volley changed with crowd size");
                    Check(aimedCount==expected.Aimed*cap,"aimed volley did not scale up to three");
                    if(aimedCount==0) continue;
                    aimedBeats++;
                    Check(perTarget.Count==cap,"wrong number of distinct targets");
                    foreach(int count in perTarget.Values)
                        Check(count==expected.Aimed,"unequal volleys per target");
                }
                if(card.Figure==Figure.LunarImpact) Check(aimedBeats>1,"missing moon relocks");
                if(n>cap && aimedBeats>1)
                    Check(targeted.Count>cap,"later volleys never reached a different guest");
            }
            if(baseline.Any(b=>b.Aimed>0))
            {
                aimedCards++;
                if(baseline.Any(b=>b.Fixed>0)) mixedCards++;
            }
        }
        if(mixedCards==0) throw new InvalidOperationException("missing mixed fixed/aimed coverage");
        Console.WriteLine($"targeting OK: {SpellBook.All.Length} cards x {sizes.Length} teams, aimed={aimedCards}, mixed={mixedCards}");
    }
}
