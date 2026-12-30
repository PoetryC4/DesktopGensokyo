using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using static WaveKind;

static class EncounterChecks
{
    const int W=1366, H=768, Seed=104;
    static readonly int[] Team=[0,1,3,4,8,10,13,16,18];

    static void Check(bool ok, [CallerArgumentExpression(nameof(ok))] string? expression=null)
    {
        if(!ok) throw new InvalidOperationException($"Encounter invariant failed: {expression}");
    }

    static PlayField Solo(WaveKind kind,params int[] team)=>
        new(W,H,WaveRoute.Singles.Single(r=>r.Parts[0].Kind==kind).Card(),team,Seed);

    static PlayField At(PlayField f,int beat)
    {
        int tick=PlayField.Release+beat;
        Check(tick>=f.Tick && tick<f.Duration);
        while(f.Tick<tick) f.Step();
        return f;
    }

    static void Library()
    {
        var f=Solo(Fur);
        Check(At(f,25).Mobs.Count(m=>m.Kind==MobKind.Fur)==14);
        Check(At(f,45).Bullets.Count(b=>b.Style==Shot.Medium)==28);

        f=Solo(Books,0);
        var mark=At(f,3).Marks.Single().Center;
        var r=f.Runners[0];
        r.Pos=new(mark.X,mark.Y);
        At(f,4);
        Check(f.Mobs.Single().Pos==new Vector2(mark.X,mark.Y) && f.Bullets.Count(b=>b.Style==Shot.Small)==22);
        Check(r.Hits==1 && r.Resting);
        var stopped=r.Pos;
        At(f,6);
        Check(r.Hits==1 && r.Pos==stopped && f.Bullets.Count(b=>b.Style==Shot.Small)==66);
        var books=At(f,39).Mobs.Select(m=>m.Pos).ToArray();
        Check(books.Length==6 && At(f,60).Mobs.Select(m=>m.Pos).SequenceEqual(books) && f.Fired==0);

        f=Solo(Lasers);
        Check(At(f,1).Bullets.Count==96);
        Check(At(f,40).Beams.Count==2 && f.Beams.All(b=>b.WidthAt(0)==0));
        // The left inner volume enters ahead of the active right beam.
        // The new list slot must retain the right beam's own prior origin.
        Check(At(f,52).Beams.All(b=>b.Origin==b.PreviousOrigin));
        Check(At(f,59).Beams.All(b=>b.Origin==b.PreviousOrigin));
        Check(At(f,75).Beams.Count==4 && f.Beams.All(b=>b.Axis.Y>.999f && b.WidthAt(0)>0));
        Check(At(f,112).Beams.Count(b=>b.Age==0)==2);
    }

    static void Moon()
    {
        // With nobody firing back, each pattern must complete its full choreography.
        var f=Solo(Sunflowers);
        At(f,10);
        Check(f.Mobs.Single().Pos==new Vector2(.625f*W,.308f*H));
        Check(f.Bullets.Count(b=>b.Style==Shot.Large)==4 && f.Bullets.Count(b=>b.Style==Shot.Star)==7);
        Check(At(f,20).Beams.Count>0 && f.Beams.All(b=>b.WidthAt(0)==0));
        Check(At(f,25).Beams.Any(b=>b.WidthAt(0)>0));
        Check(At(f,73).Mobs.Single(m=>m.Key==501).Pos.X==.375f*W);
        Check(At(f,132).Mobs.Single(m=>m.Key==502).Pos.X==.5f*W);

        f=Solo(Crossfire);
        foreach(var (beat,color) in new[]{(6,4),(104,6)})
        {
            Check(At(f,beat).Bullets.Any(b=>b.Style==Shot.Rice && b.ColorIndex==color));
            var buds=At(f,beat+4).Bullets.Where(b=>b.Style==Shot.Rice).Select(b=>b.Pos).ToArray();
            var rays=At(f,beat+5).Beams.Where(b=>b.Age==0).ToArray();
            Check(rays.Length>0 && rays.All(b=>b.Ink==f.Palette[color] && float.IsFinite(b.Length) &&
                buds.Any(p=>Vector2.DistanceSquared(p,b.Origin)<.01f)));
            Check(At(f,beat+10).Beams.Any(b=>b.Age==5 && rays.Any(p=>p.Origin==b.PreviousOrigin &&
                Vector2.DistanceSquared(b.Origin,p.Origin+p.Axis*p.Length)<.01f)));
        }

        OtaPassages();

        f=Solo(StarRings);
        Check(At(f,12).Bullets.Count==0);
        Check(At(f,13).Bullets.Count(b=>b.ColorIndex==4)==11 && f.Bullets.Count(b=>b.ColorIndex==6)==11);
        Check(At(f,14).Bullets.Count==44);
        Counter(StarRings,8,7);
        Counter(StarRings,16,0);
    }

    static void OtaPassages()
    {
        var route=WaveRoute.Find(false,"ota")!;
        foreach(var (w,h) in new[]{(640,420),(864,1008),(1366,768),(1920,1040),(3840,2160)})
        {
            var f=new PlayField(w,h,route.Card(),[],Seed);
            var crowd=new PlayField(w,h,route.Card(),Team,Seed);
            // Check a complete 100 ms sweep, not just the rendered endpoints.
            // Both sides of the moving aperture must be dangerous, so an
            // empty screen or a sparse fan cannot satisfy the test.
            bool Blocked(float x,float y)
            {
                var p=new Vector2(x*w,y*h);
                foreach(var b in f.Bullets)
                {
                    float radius=PlayField.HitRadius+b.Radius;
                    if(PlayField.ClosestSquared(p-b.Path[0],p-b.Pos)<=radius*radius)return true;
                }
                return false;
            }
            At(f,29); // 02:41.5, the blue hook
            Check(f.Bullets.All(b=>b.Style==Shot.Star && b.ColorIndex==1 && b.TargetId<0));
            Check(Blocked(.55f,.58f) && !Blocked(.69f,.58f) && Blocked(.80f,.58f));
            Check(At(f,69).Bullets.Any(b=>b.ColorIndex==1) && f.Bullets.All(b=>b.ColorIndex!=0));
            Check(At(f,70).Bullets.Any(b=>b.ColorIndex==0));
            At(f,103); // 02:48.94, red gate is travelling down and left
            Check(Blocked(.28f,.76f) && !Blocked(.395f,.76f) && Blocked(.48f,.76f));
            At(crowd,103);
            Check(crowd.Fired==0 && crowd.Defeated==0 && f.Bullets.All(b=>b.TargetId<0) &&
                f.Bullets.Select(b=>b.Pos).SequenceEqual(crowd.Bullets.Select(b=>b.Pos)));
            At(f,104);
            Check(!Blocked(.345f,.85f) && Blocked(.28f,.85f) && Blocked(.45f,.85f));
        }
    }

    // Hold a homing defender at rest until a single point-blank volley.
    static void Counter(WaveKind kind,int beat,int count)
    {
        var f=At(Solo(kind,0),-1);
        var r=f.Runners[0];
        for(int t=0;t<beat;t++){ r.Hit(); f.Step(); }
        Check(f.Fired==0);
        r.ClearReaction();
        r.Pos=f.Mobs[0].Pos+new Vector2(0,65);
        f.Step();
        Check(f.Fired==1 && f.Defeated==1 && f.FiringNow(0) && f.Bursts.Single().Age==0);
        Check(f.Bullets.All(b=>b.TargetId<0));
        r.Pos=new(W*.5f,H*.85f);
        r.Hit();
        f.Step();
        var aimed=f.Bullets.Where(b=>b.TargetId==0).ToArray();
        Check(aimed.Length==count && aimed.All(b=>b.Path[0]==f.Bursts.Single().Pos));
        if(kind==StarRings)
            Check(aimed.All(b=>b.Style==Shot.Star && b.ColorIndex==9) &&
                  aimed.Select(b=>b.Velocity).Distinct().Count()==count);
        else Check(aimed.All(b=>b.Style==Shot.Rice));
    }

    static void Sea()
    {
        Counter(Revenge,8,3);
        var f=Solo(Revenge);
        // No return fire yet. Contact alone must trigger a single hit and rest.
        var collision=At(Solo(Revenge,1),-1);
        var guest=collision.Runners[0];
        guest.Pos=At(f,0).Mobs[0].Pos;
        collision.Step();
        Check(guest.Hits==1 && guest.Resting && collision.Bullets.Count==0);
        var still=guest.Pos;
        At(collision,6);
        Check(guest.Hits==1 && guest.Pos==still && collision.Fired==0);
        for(int i=0;i<3;i++) Check(At(f,i*47).Mobs.Any(m=>m.Key==i*36 && m.Age==0));
        Check(At(f,174).Mobs.Count==0 && f.Bullets.Count==0);
        Check(At(f,183).Mobs.Any(m=>m.Firing && m.Age==8));

        // Move away after the lead spirit locks. A later spirit must charge the same post.
        f=At(Solo(Crossing,0),-1);
        var r=f.Runners[0];
        int[] starts=[0,45,91,136];
        for(int i=0;i<starts.Length;i++)
        {
            var post=new Vector2(i%2==0?.1f:.9f,.82f);
            var screen=new Vector2(W,H);
            Vector2 start=default;
            for(int t=f.LocalBeat+1;t<=starts[i]+40;t++)
            {
                r.Pos=(t==starts[i]?post:Vector2.One-post)*screen;
                r.Hit();
                f.Step();
                Check(f.Bullets.All(b=>b.Style==Shot.Scale && b.TargetId<0 && b.Pos.Y>b.Path[0].Y));
                if(t==starts[i]+20) start=f.Mobs.Single(m=>m.Key==36*i+9).Pos/screen;
            }
            var end=f.Mobs.Single(m=>m.Key==36*i+9).Pos/screen;
            Check(f.Bullets.Count>0 && Vector2.Dot(Vector2.Normalize(end-start),Vector2.Normalize(post-start))>.98f);
        }

        f=Solo(Meteor,Team);
        Check(At(f,0).Bullets.Count==11 && f.Bullets.Select(b=>b.Pos.X).Distinct().Count()==1);
        Check(At(f,88).Bullets.All(b=>b.Style==Shot.Rice && b.TargetId<0));
        var posts=f.Runners.ToDictionary(p=>p.Id,p=>p.Pos);
        var stars=At(f,89).Bullets.Where(b=>b.Style==Shot.Star).ToArray();
        Check(stars.Length==3 && stars.Select(b=>b.TargetId).Distinct().Count()==3);
        var next=new Vector2[stars.Length];
        for(int i=0;i<stars.Length;i++)
        {
            var b=stars[i];
            var delta=b.Pos-b.Path[0];
            Check(Vector2.Dot(Vector2.Normalize(delta),Vector2.Normalize(posts[b.TargetId]-b.Path[0]))>.9999f);
            next[i]=b.Pos+delta;
        }
        foreach(var p in f.Runners) p.Pos=new Vector2(W*.08f,H*.3f);
        f.Step();
        for(int i=0;i<stars.Length;i++) Check(Vector2.DistanceSquared(stars[i].Pos,next[i])<.01f);
    }

    // Compare live values on each beat. Lists share mutable objects within
    // a field, so keeping references to yesterday's mobs would mask errors.
    static void Replay(PlayField f,PlayField g)
    {
        Check(f.Section==g.Section && f.Defeated==g.Defeated && f.Fired==g.Fired);
        Check(f.Beams.SequenceEqual(g.Beams) && f.Marks.SequenceEqual(g.Marks));
        Check(f.Bursts.SequenceEqual(g.Bursts) && f.Volley.SequenceEqual(g.Volley));
        Check(f.Mobs.Count==g.Mobs.Count && f.Bullets.Count==g.Bullets.Count);
        for(int i=0;i<f.Mobs.Count;i++)
        {
            var a=f.Mobs[i];
            var b=g.Mobs[i];
            Check(a.Key==b.Key && a.Pos==b.Pos && a.Hp==b.Hp && a.Firing==b.Firing && a.Flash==b.Flash);
        }
        for(int i=0;i<f.Runners.Count;i++)
        {
            var a=f.Runners[i];
            var b=g.Runners[i];
            Check(a.Pos==b.Pos && a.Hits==b.Hits && a.Grazes==b.Grazes && a.Result==b.Result);
        }
        for(int i=0;i<f.Bullets.Count;i++)
        {
            var a=f.Bullets[i];
            var b=g.Bullets[i];
            Check(a.Pos==b.Pos && a.TargetId==b.TargetId && a.Style==b.Style && a.ColorIndex==b.ColorIndex);
        }
    }

    static bool Finite(Vector2 p)=>float.IsFinite(p.X) && float.IsFinite(p.Y);

    static void Run(WaveRoute route,int w,int h,int[] team,List<double> times,ref int peak)
    {
        var f=new PlayField(w,h,route.Card(),team,Seed);
        var g=new PlayField(w,h,route.Card(),team,Seed);
        int section=0, start=PlayField.Release;
        var keys=new HashSet<int>();
        var targets=new HashSet<int>();
        var previous=new HashSet<PlayBullet>();
        var current=new HashSet<PlayBullet>();
        Check(f.IsWave && f.CasterId<0 && f.AttackTicks==route.Beats && f.TailTicks==40);
        try
        {
            for(int tick=1;tick<=f.Duration;tick++)
            {
                int before=f.Defeated, launched=f.Fired;
                long begin=Stopwatch.GetTimestamp();
                f.Step();
                times.Add(Stopwatch.GetElapsedTime(begin).TotalMicroseconds);
                g.Step();
                Replay(f,g);
                if(tick==start+route.Parts[section].Beats+WaveRoute.Interval && section+1<route.Parts.Length)
                {
                    start=tick;
                    section++;
                }
                var part=route.Parts[section];
                Check(f.Tick==tick && f.Section==section && f.LocalBeat==tick-start && f.CurrentWave==part);
                if(tick==start)
                {
                    int expected=part.Kind is Meteor or Ota?0:Math.Min(team.Length,2);
                    Check(team.Count(f.Defender)==expected);
                    if(part.Kind==Meteor) Check(f.Volley.Count==0);
                }
                if(tick<start || tick>=start+part.Beats || part.Kind==Meteor)
                    Check(f.Mobs.Count==0 && f.Beams.Count==0 && f.Fired==launched);
                Check(f.Defeated-before==f.Bursts.Count(b=>b.Age==0) && f.Defeated<=f.Fired);
                Check(f.Fired>=launched && f.Volley.All(s=>f.Defender(s.Owner) && s.Age is >0 and <=33 && Finite(s.Pos)));
                keys.Clear();
                foreach(var m in f.Mobs)
                    Check(keys.Add(m.Key) && m.LastTick==tick && m.KilledAt<0 && m.Hp>=0 && m.Age>=0 && Finite(m.Pos));
                foreach(var r in f.Runners)
                    Check(Finite(r.Pos) && r.Pos.X>=0 && r.Pos.X<w && r.Pos.Y>=0 && r.Pos.Y<h && (!r.Resting || r.Move==Vector2.Zero));

                // Different aimed volleys can coexist. Limit only new targets.
                current.Clear();
                targets.Clear();
                foreach(var b in f.Bullets)
                {
                    Check(Finite(b.Pos) && b.Radius>0 && b.ColorIndex>=0 && b.ColorIndex<f.Palette.Length);
                    if(b.TargetId<0) continue;
                    current.Add(b);
                    if(!previous.Contains(b)) targets.Add(b.TargetId);
                }
                Check(targets.Count<=3 && targets.All(team.Contains));
                (current,previous)=(previous,current);
                peak=Math.Max(peak,f.Bullets.Count);
                Check(f.Bullets.Count<5000 && f.Beams.Count<256 && f.Mobs.Count<128);
                if(f.Scored) Check(f.Bullets.Count+f.Volley.Count+f.Bursts.Count==0);
            }
            Check(f.Done && f.CasterResult==RoundMood.None && section==route.Parts.Length-1);
            Check(f.Runners.All(r=>r.Result!=RoundMood.None && (r.Hits==0)==(r.Result==RoundMood.Cheer)));
            if(team.Length==0) Check(f.Fired==0 && f.Defeated==0);
        }
        catch(Exception e)
        {
            throw new InvalidOperationException($"{route.Name} {w}x{h} n={team.Length} tick={f.Tick}",e);
        }
    }

    public static void Verify()
    {
        Check(WaveRoute.Singles.SelectMany(s=>s.Parts).Select(p=>p.Kind).SequenceEqual(Enum.GetValues<WaveKind>()));
        Check(WaveRoute.Stages.SelectMany(s=>s.Parts).SequenceEqual(WaveRoute.Waves));
        Library();
        Moon();
        Sea();
        int runs=0,steps=0;
        foreach(var route in WaveRoute.Singles.Concat(WaveRoute.Stages))
        {
            Check(WaveRoute.Find(route.Finale.HasValue,route.Name)==route);
            List<double> times=[];
            int peak=0;
            foreach(var (w,h) in new[]{(640,420),(768,1366),(1920,1040)})
            foreach(int n in new[]{0,1,5,9})
            {
                Run(route,w,h,Team[..n],times,ref peak);
                runs++;
            }
            steps+=times.Count;
            times.Sort();
            double p99=times[times.Count*99/100];
            Console.WriteLine($"{route.Name} peak={peak} p99={p99:0} us max={times[^1]:0} us");
            // One step has 100 ms. Tolerate occasional OS/GC pauses.
            Check(p99<100_000);
        }
        Console.WriteLine($"Passed {runs} encounter runs and replays ({steps} beats).");
    }
}
