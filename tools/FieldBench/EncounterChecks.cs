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
        static Vector2 P(float x,float y)=>new(W*(x/384),H*(y/448));
        static bool Near(Vector2 a,Vector2 b)=>Vector2.DistanceSquared(a,b)<.01f;
        static int Speeds(IEnumerable<PlayBullet> bullets)=>bullets
            .Select(b=>(int)MathF.Round((b.Pos-b.Path[0]).Length()*448/H*10)).Distinct().Count();

        var f=Solo(Fur);
        Check(Near(At(f,5).Mobs.Single(m=>m.Key==0).Pos,P(276,168)));
        Check(Near(At(f,8).Mobs.Single(m=>m.Key==0).Pos,P(228,116)));
        Check(Near(At(f,13).Mobs.Single(m=>m.Key==0).Pos,P(301,25)));
        Check(At(f,41).Mobs.All(m=>m.Key>=8));
        Check(Near(At(f,46).Mobs.Single(m=>m.Key==8).Pos,P(283,31)));
        Check(Near(At(f,51).Mobs.Single(m=>m.Key==8).Pos,P(212,125)));
        Check(Near(At(f,54).Mobs.Single(m=>m.Key==8).Pos,P(173,80)));
        Check(At(f,95).Bullets.Count==0);
        Check(At(f,96).Bullets.Count==2*9*3 && Speeds(f.Bullets)==3);
        Check(At(f,100).Mobs.Count(m=>m.Kind==MobKind.Sunflower)==4);
        Check(f.Bullets.Count(b=>Near(b.Path[0],P(76,96)))==3*3);

        // Hold defenders still so the lead member survives to fire at three
        // independent targets. Its eight pairs must straddle each target.
        f=At(Solo(Fur,Team),-1);
        foreach(var r in f.Runners)r.Hit();
        At(f,3);
        var fans=f.Bullets.GroupBy(b=>b.TargetId).ToArray();
        Check(fans.Length==3 && fans.All(fan=>fan.Count()==16 && Speeds(fan)==2));
        foreach(var fan in fans)
        {
            var p=fan.First().Path[0];
            var sum=fan.Aggregate(Vector2.Zero,(v,b)=>v+(b.Pos-p));
            var aim=f.Runners.Single(r=>r.Id==fan.Key).Pos-p;
            Check(Vector2.Dot(Vector2.Normalize(sum),Vector2.Normalize(aim))>.9999f);
        }

        f=Solo(Books);
        var mark=At(f,3).Marks.Single().Center;
        Check(Near(new(mark.X,mark.Y),P(116,31)));
        Check(At(f,4).Bullets.Count==15*2*2 && Speeds(f.Bullets)==2);
        Check(f.Bullets.All(b=>b.Style==Shot.Small && b.ColorIndex==6 && b.TargetId<0));
        Check(At(f,12).Mobs.Single(m=>m.Key==0).Firing);
        Check(!At(f,20).Mobs.Single(m=>m.Key==0).Firing && At(f,21).Mobs.Single(m=>m.Key==0).Firing);
        var books=At(f,40).Mobs.Select(m=>m.Pos).ToArray();
        Check(books.Length==6 && books.All(p=>p.X<W*.54f));
        Check(At(f,60).Mobs.Select(m=>m.Pos).SequenceEqual(books));

        f=Solo(Lasers);
        Check(At(f,6).Bullets.Count==2*32*3 && Speeds(f.Bullets)==3);
        Check(At(f,23).Mobs.Count(m=>m.Kind==MobKind.Glyph && m.Hp==0)==2);
        Check(At(f,34).Mobs.Count(m=>m.Kind==MobKind.Glyph)==6);
        Check(f.Mobs.Single(m=>m.Key==10).Pos.X>P(32,60).X);
        foreach(var (drop,x,y) in new[]{(23,32,60),(28,64,76),(34,128,96),
            (122,48,60),(127,128,76),(133,160,96),(166,24,60),(171,96,76),(176,144,96)})
        {
            At(f,drop+20);
            var rays=f.Beams.Where(b=>b.Age==0).ToArray();
            Check(rays.Length==2 && rays.All(b=>b.Axis.Y>.999f && b.WidthAt(0)==0 &&
                b.WidthAt(10)>0 && b.WidthAt(36)==0));
            foreach(int col in new[]{x,384-x})
            {
                var p=P(col,y);
                Check(rays.Any(b=>Near(b.Origin,p)));
                var arrows=f.Bullets.Where(b=>b.Style==Shot.Arrow && Near(b.Path[0],p)).ToArray();
                Check(arrows.Length==64 && Speeds(arrows)==2);
            }
            Check(f.Beams.All(b=>b.Origin==b.PreviousOrigin));
        }
        Check(At(f,214).Beams.Count(b=>b.WidthAt(0)>0)==6 && f.Mobs.All(m=>m.Kind==MobKind.Glyph));
        Check(At(f,232).Beams.Count==0);

        // Isolate the last hit: stopping a guard cancels the current field,
        // while a book leaves all previously emitted rings in flight.
        foreach(var (kind,shot,key) in new[]{(Fur,100,20),(Books,8,0)})
        {
            f=At(Solo(kind,0),-1);
            var r=f.Runners[0];
            for(int i=0;i<shot;i++){r.Hit();f.Step();}
            var target=f.Mobs.Single(m=>m.Key==key);
            Check(target.Hp>0 && f.Bullets.Count>0);
            target.Hp=1;
            r.ClearReaction();
            r.Pos=target.Pos+new Vector2(0,40);
            f.Step();
            Check(f.Defeated==1 && f.Bursts.Single().Kind==target.Kind);
            Check((f.Bullets.Count==0)==(kind==Fur));
            r.Hit();
            Check(At(f,shot+4).Mobs.All(m=>m.Key!=key) && f.Bullets.Count>0);
        }

        // Killing a carrier before the drop suppresses its lane. Once the
        // glyph exists, shooting the departing fairy cannot revoke it.
        foreach(int shot in new[]{20,24})
        {
            f=At(Solo(Lasers,0),-1);
            var r=f.Runners[0];
            for(int i=0;i<shot;i++){r.Hit();f.Step();}
            r.ClearReaction();
            var carrier=f.Mobs.Single(m=>m.Key==10);
            carrier.Hp=1;
            r.Pos=carrier.Pos+new Vector2(0,45);
            f.Step();
            Check(f.Defeated==1 && f.Bursts.Single().Kind==MobKind.Fairy);
            while(f.LocalBeat<43){r.Hit();f.Step();}
            Check(f.Beams.Count==(shot==20?1:2));
        }

        // A normal pair of defenders used to erase the entire last
        // wave. Exercise the actual five-guest gallery run, without
        // overriding HP, resting the team or disabling their shots.
        var route=WaveRoute.Find(false,"lasers")!;
        f=new PlayField(1152,684,route.Card(),[0,1,7,8,18],121);
        foreach(int t in new[]{66,164,210})
            Check(At(f,t).Beams.Count(r=>r.WidthAt(0)>0)>=3 && f.Fired>0);
    }

    static void Moon()
    {
        var f=Solo(Sunflowers);
        At(f,10);
        var right=new Vector2(.625f*W,.308f*H);
        Check(f.Mobs.Single().Pos==right);
        Check(f.Bullets.Count(b=>b.Style==Shot.Large)==4 && f.Bullets.Count(b=>b.Style==Shot.Star)==4);
        var star=f.Bullets.First(b=>b.Style==Shot.Star);
        float first=Vector2.Distance(right,star.Pos);
        Check(At(f,19).Beams.Count>0 && f.Beams.All(b=>b.WidthAt(0)==0));
        At(f,22);
        Check(Vector2.Distance(star.Pos,star.Path[0])<first*.1f);
        At(f,23);
        Check(star.Velocity.Y>0 && MathF.Abs(star.Velocity.X)<star.Velocity.Y*.4f);
        Check(At(f,25).Beams.Any(b=>b.WidthAt(0)>0));
        Check(At(f,56).Beams.Count==0);
        Check(At(f,73).Mobs.Single(m=>m.Key==501).Pos.X==.375f*W);
        var middle=new Vector2(.5f*W,.308f*H);
        Check(At(f,136).Mobs.Single(m=>m.Key==502).Pos==middle);
        int orbs=0;
        for(int t=136;t<=184;t++)
            orbs+=At(f,t).Bullets.Count(b=>b.Style==Shot.Large && b.Path[0]==middle);
        Check(orbs==144 && f.Beams.Any(b=>b.Age==0) && f.Beams.Any(b=>b.WidthAt(0)>0));
        var leaving=f.Mobs.Single(m=>m.Key==501);
        Check(leaving.Pos.X==.375f*W && leaving.Pos.Y>.48f*H && leaving.Delta.X==0 && leaving.Delta.Y>0);
        Check(At(f,216).Beams.Count==0);

        // Check the two wings in original field coordinates. The green shafts
        // turn in opposite senses; yellow is faster and stays radial.
        foreach(var (w,h) in new[]{(864,1008),(W,H)})
        {
            Vector2 Crop(Vector2 p)=>new(p.X*432/w,p.Y*504/h);
            var route=WaveRoute.Singles.Single(r=>r.Parts[0].Kind==Crossfire);
            f=new PlayField(w,h,route.Card(),[],Seed);
            foreach(var (beat,ink,turn) in new[]{(7,4,0),(104,6,-1),(136,6,1)})
            {
                At(f,beat);
                var sources=f.Mobs.Where(m=>m.Firing).ToArray();
                Check(sources.Length>0 && sources.All(m=>m.Kind==MobKind.Fairy && m.Delta.Y>0));
                var centres=sources.Select(m=>m.Pos).ToArray();
                var seeds=f.Bullets.Where(b=>b.Style==Shot.Rice && b.ColorIndex==ink && b.Forming).ToArray();
                Check(seeds.Length==sources.Length*(ink==4?8:12));
                At(f,beat+11);
                var rays=At(f,beat+12).Beams.Where(b=>b.Age==0).ToArray();
                Check(rays.Length>=3 && rays.All(b=>b.Ink==f.Palette[ink] && float.IsFinite(b.Length) &&
                    seeds.Any(s=>Vector2.DistanceSquared(s.Pos,b.Origin)<.01f)));
                foreach(var ray in rays)
                {
                    var radial=centres.Select(p=>Crop(ray.Origin-p))
                        .OrderBy(v=>MathF.Abs(v.Length()-74)).First();
                    Check(MathF.Abs(radial.Length()-74)<.1f);
                    var head=Crop(ray.Axis*ray.Length);
                    Check(MathF.Abs(head.Length()-(ink==4?81:43))<.1f);
                    float cross=(radial.X*head.Y-radial.Y*head.X)/(radial.Length()*head.Length());
                    Check(MathF.Abs(cross-turn*.7071f)<.01f);
                }
                Check(At(f,beat+16).Beams.Any(b=>b.Age==4 && b.Origin!=b.PreviousOrigin));
            }
        }
        // Shooting down a fairy after it fires must not disarm its seeds.
        f=At(Solo(Crossfire,0),7);
        var fairy=f.Mobs.Single(m=>m.Firing);
        f.Runners[0].Pos=fairy.Pos;
        At(f,8);
        Check(fairy.KilledAt==f.Tick && At(f,19).Beams.Any(b=>b.Age==0));

        OtaPassages();

        // The pair entering the centre on 03:06.2 is still in shot
        // when the next one arrives. Compare the flier, not the ring.
        f=Solo(StarRings);
        Check(At(f,8).Bullets.Count==0);
        var flier=At(f,9).Mobs.Single(m=>m.Key==600);
        Check(Math.Abs(flier.Pos.Y/H-.4066f)<.003f);
        while(f.Bullets.Count==0 && f.LocalBeat<15)f.Step();
        int launch=f.LocalBeat;
        Check(f.Bullets.Count is 22 or 44);
        var gold=f.Bullets[0];
        var green=f.Bullets[1];
        var center=gold.Path[0];
        Check(gold.ColorIndex==4 && green.ColorIndex==6 && center==green.Path[0]);
        Check(f.Mobs.Any(m=>m.Firing && m.Pos==center));
        float Radius(PlayBullet b)=>Vector2.Distance(center,b.Pos)*560/H;
        At(f,launch+8);
        Check(Math.Abs(Radius(gold)-78)<2 && Math.Abs(Radius(green)-98)<8);
        At(f,launch+16);
        Check(Math.Abs(Radius(gold)-138)<2 && Math.Abs(Radius(green)-222)<6);
        Check(!f.Mobs.Any(m=>m.Pos==center));
        for(int i=2;i<10;i++)
        {
            int entry=(4+70*i)/3;
            var pair=At(f,entry).Mobs.Where(m=>m.Age==0).ToArray();
            Check(pair.Length==2 && pair.All(m=>Math.Abs(m.Pos.X/W-.5f)<.027f));
            var wing=At(f,entry+20).Mobs.Where(m=>m.Age==0).ToArray();
            Check(wing.Length==(i==9?0:2) && wing.All(m=>Math.Abs(m.Pos.X/W-.5f)>.41f));
        }
        Check(At(f,247).Mobs.Count==0 && f.Bullets.All(b=>b.TargetId<0));
        Counter(StarRings,8,8);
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
        {
            Check(aimed.All(b=>b.Style==Shot.Star && b.ColorIndex==9) &&
                  aimed.Select(b=>b.Velocity).Distinct().Count()==count);
            if(count==0)return;
            float Pitch(int n)=>Vector2.Distance(aimed[0].PositionAt!(n),aimed[1].PositionAt!(n))*560/H;
            Check(Pitch(1)<Pitch(7) && Pitch(7)<Pitch(14));
            Check(Math.Abs(Pitch(14)-22.5f)<.1f && Math.Abs(Pitch(19)-Pitch(14))<.1f);
        }
        else Check(aimed.All(b=>b.Style==Shot.Rice));
    }

    static void Sea()
    {
        // Speeds measured on the 400 by 510 recording crop per 100 ms.
        static float Travel(PlayBullet b)=>((b.Pos-b.Path[0])*new Vector2(400f/W,510f/H)).Length();

        Counter(Revenge,8,3);
        var f=Solo(Revenge);
        var collision=At(Solo(Revenge,1),-1);
        var guest=collision.Runners[0];
        guest.Pos=At(f,0).Mobs[0].Pos;
        collision.Step();
        Check(guest.Hits==1 && guest.Resting && collision.Bullets.Count==0);
        var still=guest.Pos;
        At(collision,6);
        Check(guest.Hits==1 && guest.Pos==still && collision.Fired==0);

        // First row lingers until the next sweep, then peels off upwards.
        Check(At(f,42).Mobs.Count==36 && f.Mobs.All(m=>m.Pos.Y>.14f*H));
        Check(At(f,47).Mobs.Any(m=>m.Key==36 && m.Age==0));
        Check(At(f,54).Mobs.Any(m=>m.Key<36 && m.Delta.Y<-.02f*H));
        Check(At(f,93).Mobs.Any(m=>m.Key==72 && m.Age==0));
        Check(At(f,174).Mobs.Count==0 && f.Bullets.Count==0);

        // The right train turns down and back in. The mirrored train
        // begins while the first is still on screen.
        Check(At(f,175).Mobs.Single().Pos.X>.95f*W);
        Check(At(f,181).Mobs[0].Pos.Y<.24f*H);
        Check(At(f,200).Mobs.Any(m=>m.Key==108 && m.Pos.X<.27f*W && m.Pos.Y>.53f*H));
        Check(f.Mobs.Any(m=>m.Key==144 && m.Pos.X<.05f*W));
        Check(At(f,210).Mobs.Any(m=>m.Key==108 && m.Delta.X>0 && m.Pos.Y>.84f*H));
        Check(f.Bullets.Count==0);

        f=At(Solo(Revenge,0),-1);
        var r=f.Runners[0];
        bool upward=false;
        for(int t=0;t<=252;t++)
        {
            r.Pos=t<231 ? new(W*.72f,H*.93f) : new(W*.04f,H*.06f);
            r.Hit();
            f.Step();
            if(t==176) Check(f.Bullets.Count==1 && f.Mobs.Any(m=>m.Firing && m.Pos==f.Bullets[0].Path[0]));
            Check(f.Bullets.All(b=>b.Style==Shot.Medium && b.TargetId==0 && Travel(b) is >39 and <41));
            upward|=t>=231 && f.Bullets.Any(b=>b.Velocity.Y<0);
        }
        Check(upward && f.Mobs.Count+f.Bullets.Count==0);

        // Moving away after the lead spirit locks must not redirect the
        // followers, nor pull a single falling scale towards the guest.
        f=At(Solo(Crossing,0),-1);
        r=f.Runners[0];
        int[] starts=[0,45,91,136];
        for(int i=0;i<starts.Length;i++)
        {
            var post=new Vector2(i%2==0?.025f:.975f,.06f);
            var screen=new Vector2(W,H);
            Vector2 entry=default,drift=default;
            for(int t=f.LocalBeat+1;t<=starts[i]+40;t++)
            {
                r.Pos=(t==starts[i]?post:Vector2.One-post)*screen;
                r.Hit();
                f.Step();
                Check(f.Bullets.All(b=>b.Style==Shot.Scale && b.TargetId<0 &&
                      b.Pos.Y>b.Path[0].Y && Travel(b) is >16 and <18));
                if(t==4)Check(f.Bullets.Count==0);
                if(t==5)Check(f.Bullets.Count==1);
                if(t==starts[i]+5)entry=f.Mobs.Single(m=>m.Key==36*i+9).Pos/screen;
                if(t==starts[i]+20)drift=f.Mobs.Single(m=>m.Key==36*i+9).Pos/screen;
            }
            var end=f.Mobs.Single(m=>m.Key==36*i+9).Pos/screen;
            Check(f.Bullets.Count>200 && Vector2.Distance(entry,drift)<.08f && Vector2.Distance(end,drift)>.12f);
            Check(Vector2.Dot(Vector2.Normalize(end-drift),Vector2.Normalize(post-drift))>.95f);
        }
        Check(At(f,197).Bullets.Count+f.Mobs.Count==0);

        f=Solo(Meteor,Team);
        Check(At(f,0).Bullets.Count==11 && f.Bullets.Select(b=>b.Pos.X).Distinct().Count()==1);
        Check(f.Bullets.Any(b=>b.Pos.Y<0) && f.Bullets.Any(b=>b.Pos.Y>0));
        Check(At(f,2).Bullets.All(b=>b.Pos.Y>0 && Travel(b) is >25 and <30));
        Check(At(f,4).Bullets.Count==22);
        Check(At(f,89).Bullets.All(b=>b.Style==Shot.Rice && b.TargetId<0));
        var posts=f.Runners.ToDictionary(p=>p.Id,p=>p.Pos);
        var stars=At(f,90).Bullets.Where(b=>b.Style==Shot.Star).ToArray();
        Check(stars.Length==3 && stars.Select(b=>b.TargetId).Distinct().Count()==3);
        var next=new Vector2[stars.Length];
        for(int i=0;i<stars.Length;i++)
        {
            var b=stars[i];
            var delta=b.Pos-b.Path[0];
            Check(Travel(b) is >36 and <38);
            Check(Vector2.Dot(Vector2.Normalize(delta),Vector2.Normalize(posts[b.TargetId]-b.Path[0]))>.9999f);
            next[i]=b.Pos+delta;
        }
        foreach(var p in f.Runners)p.Pos=new Vector2(W*.08f,H*.3f);
        f.Step();
        for(int i=0;i<stars.Length;i++)Check(Vector2.DistanceSquared(stars[i].Pos,next[i])<.01f);
        Check(At(f,230).Bullets.Count(b=>b.Style==Shot.Rice && b.Forming)==2);
        Check(f.Bullets.Count(b=>b.Style==Shot.Star && b.Path[0].Y==0)==9);
        Check(At(f,319).Bullets.Count==0);
    }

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
                var outgoing=tick==start+route.Parts[section].Beats+WaveRoute.Interval
                    ? f.Bullets.ToArray() : null;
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
                    if(f.Section>0) Check(outgoing!=null && !f.Bullets.Intersect(outgoing).Any() && f.Volley.All(s=>s.Age==1));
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
