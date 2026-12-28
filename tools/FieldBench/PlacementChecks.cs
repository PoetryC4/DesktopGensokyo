using System.Drawing;
using System.Numerics;
using System.Runtime.CompilerServices;

static class PlacementChecks
{
    public static void Run()
    {
        string context = "";
        void Check(bool ok,[CallerArgumentExpression(nameof(ok))]string? what=null)
        {
            if(!ok)throw new Exception(context+" "+what);
        }
        int total=0, arrivals=0, threatened=0, marked=0, moved=0, stayed=0, sampled=0;
        var rng = new Random(670);
        foreach(var (w,h) in new[]{(640,420),(641,421),(768,1366),(1280,720),(1920,1040),(2560,1440),(3440,1440),(5120,1440),(7680,1080)})
        {
            var anchors = new PointF[]{new(36,44),new(w-36,44),new(w-36,h-44),new(36,h-44),new(w/2,h/2)};
            bool OutsideHud(PointF p)=>p.Y>=107.99f || Math.Abs(p.X-w*.5f)>=235.99f;
            bool InArea(PointF p)=>p.X>=35.99f && p.X<=w-35.99f && p.Y>=43.99f && p.Y<=h-43.99f && OutsideHud(p);
            for(int seed=0;seed<SpellBook.Count;seed++)
            {
                int caster = seed;
                var origin=anchors[seed % 5];
                int count = seed % 3==0 ? 10 : seed % 3==1?1:5;
                int[] team=Enumerable.Range(1,count).Select(i=>(i+seed)%SpellBook.Count).ToArray();
                PointF[] points=team.Select(i=> seed%7==0 ? origin : new PointF(rng.Next(w),rng.Next(h))).ToArray();
                var f=new PlayField(w,h,caster,team,seed,origin,points);
                context=$"{w}x{h} id={seed} phase=start";
                Check(f.Caster==origin);
                Check(f.CasterId==seed && Array.IndexOf(PlayField.Casters,f.PatternId)>=0);
                Check(PlayField.Title(seed).Length>0 && PlayField.Hint(seed).Length>0);
                Check(f.Runners.Select(p=>p.Id).SequenceEqual(team));
                for(int i=0;i<count;i++)
                {
                    var p=points[i]; var runner=f.Runners[i];
                    if (InArea(p) && Vector2.Distance(runner.Pos,new(origin.X,origin.Y))>=74 &&
                        points.Where((_,k)=>k!=i).All(q=>Vector2.Distance(new(p.X,p.Y),new(q.X,q.Y))>=74) &&
                        Vector2.Distance(new(p.X,p.Y),new(origin.X,origin.Y))>=74)
                    {
                        sampled++;
                        if (p==runner.Center)stayed++;
                    }
                }
                bool any=false;
                for(;;)
                {
                    context=$"{w}x{h} id={seed} tick={f.Tick}";
                    for(int j=0;j<f.Runners.Count;j++)
                    {
                        var r=f.Runners[j];
                        Check(InArea(r.Center));
                        Check(Vector2.Distance(r.Pos,new(origin.X,origin.Y))>73.99f);
                        for(int k=0;k<j;k++) Check(Vector2.Distance(r.Pos,f.Runners[k].Pos)>73.99f);
                        if(Vector2.DistanceSquared(r.Pos,r.Home)>64) any=true;
                    }
                    foreach(var mark in f.Marks)
                    {
                        Check(mark.Center.X>=0 && mark.Center.X<=w && mark.Center.Y>=0 && mark.Center.Y<=h);
                        Check(mark.Ticks is >=1 and <=6);
                        marked++;
                    }
                    if(f.Done)break;
                    f.Step();
                }
                if(any)moved++; else Console.WriteLine($"{context} pattern={f.PatternId}, at={f.Caster} target={f.Runners[0].Center}");
                total++;
            }
            for(int side=0;side<4;side++)
            {
                PointF origin=anchors[side], target=anchors[(side+2)%4];
                context=$"{w}x{h} Junko side={side}";
                var f=new PlayField(w,h,88,[1],side,origin,[target]);
                var aim=new Vector2(target.X,target.Y);
                bool near=false;
                while (!f.Done)
                {
                    f.Step();
                    if(f.Tick==8)Check(f.Marks.Single().Center==origin);
                    if(f.Tick==14)Check(f.Bullets.All(b=>b.Path[0]==new Vector2(origin.X,origin.Y)));
                    if(f.Bullets.Any(b=>PlayField.ClosestSquared(b.Path[0]-aim,b.Pos-aim)<4))near=true;
                }
                if(near)arrivals++;
                if(f.Runners[0].Hits+f.Runners[0].Grazes>0)threatened++;
                Check(near);
            }
            Console.WriteLine($"{w}x{h} ok");
        }
        Check(stayed==sampled && sampled>0 && moved>0);
        Console.WriteLine($"moved={moved}/{total}, stayed={stayed}/{sampled}, warnings={marked}, Junko opposite corners reached={arrivals} graze/hit={threatened}.");
    }
}
