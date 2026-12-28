using System.Drawing;
using System.Numerics;

static class PlacementChecks
{
    public static void Run()
    {
        CheckWaveAndJar();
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
                    foreach(var (p,ink) in f.Familiars)
                        Check(p.X>=0 && p.X<=w && p.Y>=0 && p.Y<=h && ink is 0 or 1,"familiar");
                    released=Math.Max(released,f.Bullets.Count);
                }
                Check(released>0 && f.Bullets.Count==0 && f.Familiars.Count==0,"release/clean");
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

    static void CheckWaveAndJar()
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
        var jar=Create(Figure.Jar,42);
        while(jar.Tick<PlayField.Release) jar.Step();
        int count=jar.Familiars.Count;
        Require(count>0 && jar.JarCenter==new Vector2(370,450),"first target");
        for(int i=0;i<3;i++)
        {
            Require(jar.Bullets.Count==count*(i+1) && jar.Bullets.All(b=>b.Style==Shot.Pellet),"three beads per familiar");
            for(int j=0;j<count;j++)
                Require(jar.Bullets[count*i+j].Heading==jar.Bullets[j].Heading,"aligned triplet");
            jar.Step();
        }
        Require(jar.Bullets.Count==count*3,"gap after triplet");
        while(jar.Tick<PlayField.Release+27) jar.Step();
        var target=jar.Runners[1].Pos;
        jar.Step();
        Require(Vector2.Distance(jar.JarCenter,target)<1,"next circle tracks new target");
        Console.WriteLine("wave alignment, fixed pattern, guided circle and triplets OK");
    }
}
