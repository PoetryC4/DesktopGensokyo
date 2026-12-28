using System.Drawing;
using System.Numerics;

static class PlacementChecks
{
    public static void Run()
    {
        CheckWave();
        CheckTargeting();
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
                    if(f.Tick==PlayField.Entry) Check(Math.Abs(f.Caster.X-w*.5f)<.01f,"centre");
                    if(!f.Entering)
                    {
                        Check(InArea(f.Caster) && f.Caster.Y>=158 && f.Caster.Y<=h*.5f,"caster band");
                        if(Math.Abs(f.Caster.X-w*.5f)>.01f) drifted=true;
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
            Console.WriteLine($"{w}x{h} ok");
        }
        Check(seen.Count==Enum.GetValues<Shot>().Length,"shot coverage");
        Console.WriteLine($"dodged={touched}/{total}, roving={moved}, peak={peak}, shapes={seen.Count}");
    }

    static void CheckWave()
    {
        static void Require(bool ok,string note)
        {
            if (!ok) throw new InvalidOperationException(note);
        }
        static PlayField Create(Figure shape,int seed) => new(1366,768,
            SpellBook.All.Single(c=>c.Figure==shape), [3,6], seed, new PointF(60,150),
            [new(370,450),new(950,470)]);
        foreach(var (shape,ways,slices) in new[]{(Figure.Wave,5,5),(Figure.Memory,7,3)})
        {
            var f=Create(shape,1);
            var replay=Create(shape,42);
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
                    int fixedCount=0, aimedCount=0;
                    foreach(var shot in field.Bullets)
                    {
                        if(previous.Contains(shot)) continue;
                        int id=shot.TargetId;
                        if(id==-1) { fixedCount++; continue; }
                        Check(id!=field.CasterId && eligible.Contains(id),"target outside this cast");
                        targeted.Add(id);
                        perTarget[id]=perTarget.GetValueOrDefault(id)+1;
                        aimedCount++;
                    }
                    if(n==1) baseline.Add((fixedCount,aimedCount));
                    var expected=baseline[field.Tick-1];
                    Check(fixedCount==expected.Fixed,"non-aimed volley changed with crowd size");
                    Check(aimedCount==expected.Aimed*cap,"aimed volley did not scale up to three");
                    if(aimedCount==0) continue;
                    aimedBeats++;
                    Check(perTarget.Count==cap,"wrong number of distinct targets");
                    foreach(int count in perTarget.Values)
                        Check(count==expected.Aimed,"unequal volleys per target");
                }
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
