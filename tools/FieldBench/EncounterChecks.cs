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
        new(W,H,WaveRoute.Singles.Concat(NightRaid.Singles).Single(r=>r.Parts[0].Kind==kind).Card(),team,Seed);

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

    static void CheckBeasts()
    {
        var wolves=Solo(Wolves,Team);
        Check(At(wolves,23).Mobs.Single().Kind==MobKind.WolfPack);
        Check(At(wolves,31).Mobs.Count(m=>m.Kind==MobKind.Wolf)==3);
        foreach(var (dash,key) in new[]{(40,1),(56,2),(75,3)})
        {
            var sight=At(wolves,dash-7).Beams.Single();
            Check(sight.TargetId>=0 && sight.WidthAt(0)==0);
            var last=At(wolves,dash-1).Beams.Single();
            Check(sight.Origin==last.Origin && sight.Angle==last.Angle && sight.TargetId==last.TargetId);
            var dog=At(wolves,dash+3).Mobs.Single(m=>m.Radius>0);
            Check(dog.Key==key && Vector2.Dot(dog.Delta,sight.Axis)>0);
            Check(MathF.Abs(dog.Delta.X*sight.Axis.Y-dog.Delta.Y*sight.Axis.X)<.001f);
        }
        var impact=At(wolves,85).Mobs.Single(m=>m.Key==3).Pos;
        Check(impact.X>0 && impact.X<W && impact.Y>0 && impact.Y<H);
        Check(At(wolves,86).Mobs.Single(m=>m.Key==3).Pos==impact);
        var petals=At(wolves,87).Bullets.Where(b=>b.Path[0]==impact && b.Style==Shot.Flame).ToArray();
        Check(petals.Length==21 && petals.Count(b=>b.ColorIndex==4)==7);
        Check(At(wolves,96).Mobs.Single().Kind==MobKind.WolfPack);
        Check(At(wolves,145).Bullets.Count>310);
        Check(At(wolves,174).Beams.Single().WidthAt(0)==0);
        Check(At(wolves,178).Beams.Single().WidthAt(0)>30);

        var maw=Solo(Maw,Team);
        Check(At(maw,64).Bullets.Count(b=>b.Style==Shot.Small && b.ColorIndex==3 && b.Path[0]==maw.Mobs.Single().Pos)==60);
        Check(At(maw,78).Beams.All(b=>b.TargetId<0));
        float ground=maw.Mobs.Single().Pos.Y;
        var tells=At(maw,115).Beams.Where(b=>b.TargetId>=0).ToArray();
        Check(tells.Select(b=>b.TargetId).Distinct().Count()==3 && tells.All(b=>b.WidthAt(0)==0));
        Check(At(maw,121).Mobs.Single().Pos.Y<ground);
        Check(tells.All(t=>maw.Beams.Any(b=>t.TargetId==b.TargetId && t.Origin==b.Origin && b.WidthAt(0)>0)));
        Check(At(maw,164).Beams.Any(b=>b.WidthAt(0)>40));
        Check(At(maw,167).Beams.Count(b=>b.WidthAt(0)==0 && b.Axis.Y<0)==4);
        Check(At(maw,169).Beams.Count(b=>b.WidthAt(0)>0 && b.Axis.Y<0)==2);
        var spiral=At(maw,181).Beams;
        Check(spiral.Count==54 && spiral.All(b=>b.WidthAt(0)==0));
        Check(At(maw,189).Beams.All(b=>b.WidthAt(0)>0));
        var eye=maw.StormHub;
        var points=maw.Beams.Select(b=>b.Origin-eye).ToArray();
        for(int arm=0;arm<3;arm++)
        {
            // Three paths of 18 segments, one opening in each path, each
            // displaced radially by a further four segment lengths.
            var radial=points.Skip(arm*18).Take(18).Select(v=>v.Length()/maw.PixelScale).ToArray();
            int opening=4+4*arm;
            Check(radial[opening]-radial[opening-1]>125);
            Check(radial.Zip(radial.Skip(1)).Count(v=>v.Second-v.First>80)==1);
        }
        Check(At(maw,204).Beams.Count==54 && maw.Bullets.Any(b=>b.Style==Shot.Square && b.KeepForPath));
        Check(maw.Beams.Zip(points).All(v=>Vector2.Distance(v.First.Origin-eye,v.Second)>20));
        var warning=At(maw,226).Beams.Single(b=>b.TargetId>=0);
        Check(warning.WidthAt(0)==0 && At(maw,235).Beams.Count==1);
        var jaw=At(maw,244).Mobs.Single();
        Check(jaw.Night?.Pose==7 && jaw.Radius>0 && Vector2.Distance(jaw.Pos,warning.Origin+warning.Axis*warning.Length)<.1f);
        Check(At(maw,245).Mobs.Single().Night?.Pose==9);
        Check(At(maw,283).Mobs.Single().Radius==0 && maw.Beams.Count==0);

        var moth=Solo(Moth,Team);
        Check(At(moth,8).Mobs.Any(m=>m.Kind==MobKind.Scorpion && m.Hp==0));
        Check(At(moth,14).Mobs.Single(m=>m.Kind==MobKind.Moth).Night?.Pose is 4 or 5);
        Check(At(moth,35).Mobs.Single().Night?.Pose is <=2);
        Check(At(moth,71).Bullets.All(b=>b.Style!=Shot.Needle || b.Velocity.Y<=0));
        Check(At(moth,72).Bullets.Count(b=>b.Style==Shot.Needle && b.Velocity.Y>0)==24);
        Check(At(moth,102).Mobs.Single().Radius>0 && moth.Bullets.Count>320);
        var wake=At(moth,108).Bullets.Where(b=>b.Style==Shot.Scale && b.Forming).ToArray();
        Check(wake.Length==10);
        float gap=wake[5].Pos.X-wake[0].Pos.X;
        At(moth,117);
        Check(wake.All(b=>!b.Forming) && wake[5].Pos.X-wake[0].Pos.X>gap);
        var spent=At(moth,165).Mobs.Single();
        Check(spent.Radius==0 && spent.Night?.Pose==6);
        var rest=spent.Pos;
        Check(At(moth,185).Mobs.Single().Pos==rest && moth.Bullets.Count==0);
    }

    static void CheckCrown()
    {
        var edge=Solo(Charger,0);
        At(edge,37).Runners.Single().Pos=new(W-36,H*.40f);
        var slash=At(edge,40).Beams.First(b=>b.Velocity!=0);
        float angle=slash.Angle+1.5f*slash.Velocity;
        var crossing=slash.Origin+new Vector2(MathF.Cos(angle),MathF.Sin(angle))*(slash.Length*.91f);
        Check(slash.Clearance(crossing,crossing,0)>0 && slash.Clearance(crossing,crossing,2)<0);
        At(edge,68).Runners.Single().Pos=new(W-36,H*.5f);
        var origin=At(edge,69).Mobs.Single().Pos;
        Check(Vector2.Distance(origin,At(edge,90).Mobs.Single().Pos)>=H*.18f);
        var f=Solo(Charger,Team);
        Check(At(f,9).Beams.Select(b=>b.TargetId).Distinct().Count()==3);
        // Every other ground lance opens sideways in three-shot pairs.
        Check(At(f,13).Bullets.Count(b=>b.Style==Shot.Arrow && b.TargetId<0 && b.Forming)==6);
        Check(At(f,54).Mobs.Single().Radius>0 && At(f,65).Mobs.Single().Radius==0);
        Check(At(f,79).Mobs.Single().Radius>0);
        // Golden ribbons must still be returning to the sword during
        // the wind-up. The detonation happens later, at the snapshot.
        Check(At(f,162).Bullets.Count(b=>b.PositionAt!=null && b.Style==Shot.Needle)>30);
        var sun=At(f,186).Bullets.Single(b=>b.Style==Shot.SunOrb && b.TargetId>=0);
        At(f,190);
        var blast=sun.Pos;
        Check(At(f,191).Bullets.Count(b=>b.Style==Shot.SunOrb)==10);
        Check(f.Bullets.Count(b=>b.Style==Shot.Rice && b.Path[0]==blast)>44);
        // Six stakes must light once each, from near to far.
        int count=0;
        float last=0;
        for(int t=191;t<=228;t++)
            foreach(var b in At(f,t).Beams.Where(b=>b.Age==b.Warmup &&
                Math.Abs(b.Length-36*f.PixelScale)<.01f))
            {
                var p=b.Origin+b.Axis*b.Length;
                float d=Vector2.Distance(p,blast);
                Check(d+.01f>=last);
                Check(f.Bullets.Count(s=>s.Style==Shot.Star && Vector2.Distance(s.Path[0],p)<.1f)>=6);
                last=d;
                count++;
            }
        Check(count==6);

        f=Solo(Scales,Team);
        Check(At(f,20).Beams.Count==8 && f.Beams.All(b=>b.WidthAt(0)==0));
        Check(At(f,32).Beams.All(b=>b.WidthAt(0)>0));
        // Three ranks leave each arm, keeping the same traversable
        // gate. The second set runs at right angles to the first.
        for(int i=0;i<3;i++)
        {
            var front=At(f,34+i*3).Bullets.Where(b=>b.Forming).ToArray();
            Check(front.Length>=24 && front.All(b=>Math.Abs(b.Velocity.X)<.01f && Math.Abs(b.Velocity.Y)>1));
            Check(front.All(b=>f.Beams.Take(8).Any(ray=>ray.Clearance(b.Path[0],b.Path[0],0)<=0)));
        }
        Check(At(f,49).Beams.Count==8+3*18 && f.Beams.Count(b=>b.WidthAt(0)>0)==8);
        var cross=At(f,50).Bullets.Where(b=>b.Forming).ToArray();
        Check(cross.Length>=12 && cross.All(b=>Math.Abs(b.Velocity.X)>1 && Math.Abs(b.Velocity.Y)<.01f));
        Check(At(f,65).Beams.All(b=>b.WidthAt(0)>0));
        Check(f.Bullets.Count(b=>b.Style==Shot.Scale && b.Forming)==3*6);
        var petals=new HashSet<PlayBullet>();
        for(int t=69;t<198;t++)
            foreach(var b in At(f,t).Bullets.Where(b=>b.Style==Shot.Petal && b.ColorIndex==8 && petals.Add(b)))
                Check(f.Beams.Take(8).Any(ray=>ray.Clearance(b.Path[0],b.Path[0],0)<=0));
        Check(petals.Count>=2 && petals.Count%2==0);
        Check(At(f,201).Beams.Count==0);

        f=Solo(Frost,Team);
        var breath=At(f,10).Bullets.Where(b=>b.Style==Shot.Scale).ToArray();
        Check(breath.Length==28);
        At(f,23);
        Check(breath.All(b=>b.Velocity==System.Drawing.PointF.Empty));
        At(f,28);
        Check(breath.All(b=>b.ColorIndex==5 && b.Velocity!=System.Drawing.PointF.Empty));
        var snow=At(f,54).Bullets.Where(b=>b.Style==Shot.Crystal && b.KeepForPath)
            .Select(b=>b.Pos.X).Order().ToArray();
        Check(snow.Length>=20 && snow.Zip(snow.Skip(1)).Any(pair=>pair.Second-pair.First>120));
        PlayBullet[] ridges=[];
        var chips=new HashSet<PlayBullet>();
        Vector2[] contacts=[];
        int impacts=0,dives=0;
        for(int t=70;t<=284;t++)
        {
            At(f,t);
            if(t==85)
            {
                ridges=f.Bullets.Where(b=>b.Style==Shot.Scale && b.Forming && b.Velocity==System.Drawing.PointF.Empty).ToArray();
                Check(ridges.Length==2);
            }
            if(t==91)Check(ridges.All(b=>!b.Forming && b.Velocity!=System.Drawing.PointF.Empty));
            if(f.Mobs.Single().Radius>0) dives++;
            var chunks=f.Bullets.Where(b=>b.Style==Shot.IceChunk);
            var fresh=chunks.Where(b=>b.Radius<8 && chips.Add(b)).ToArray();
            Check(fresh.Length==contacts.Length*4);
            foreach(var chip in fresh)
                Check(chip.Velocity.Y<0 && contacts.Any(p=>Vector2.Distance(p,chip.Path[0])<.1f));
            contacts=chunks.Where(b=>b.Radius>8 && Math.Abs(b.Pos.Y+b.Radius-H)<.1f)
                .Select(b=>b.Pos).ToArray();
            impacts+=contacts.Length;
        }
        Check(dives==28 && impacts==11 && chips.Count==44);
    }

    static void CheckHollow()
    {
        var h=Solo(Harmony,Team);
        Check(h.CurrentWave.Beats==470 && At(h,0).Mobs.Single().Night?.Pose==0);
        var levy=At(h,39);
        Check(levy.Mobs.Count==6 && levy.Mobs.Count(m=>m.Night?.Pose==9 && m.Hp==0)==5);
        Check(levy.Mobs.Count(m=>m.Hp>0)==1);
        int i=0;
        for(int launch=60;launch<=116;launch+=14)
        {
            Vector2 origin=At(h,launch-7).Beams.Single(b=>b.Age==0).Origin;
            var guide=At(h,launch).Beams.First(b=>b.Origin==origin);
            Check(guide.WidthAt(0)==0 && guide.Length>0);
            var clone=At(h,launch+4).Mobs.Single(m=>m.Radius>0);
            Check(clone.Hp==0 && clone.Night?.Pose is 11 or 12 or 13);
            Check(Vector2.Distance(clone.Pos,origin+guide.Axis*guide.Length*.5f)<.1f);
            if(launch==116)Check(At(h,launch+12).Beams.Any(b=>b.Origin==origin && b.WidthAt(0)>0));
            i++;
        }
        Check(i==5);
        Check(At(h,142).Mobs.Count(m=>m.Night?.Pose is 14 or 15 or 16)>=8);
        Check(h.Mobs.Count(m=>m.Night?.Pose==9 && m.Pos.X>=0 && m.Pos.X<W && m.Pos.Y>=0 && m.Pos.Y<H)==5);
        var overhead=At(h,148).Mobs.Where(m=>m.Night?.Pose>=17).ToDictionary(m=>m.Key,m=>m.Pos);
        Check(overhead.Count>=8 && h.Beams.All(b=>b.WidthAt(0)==0));
        var moving=At(h,153).Beams.First(b=>b.WidthAt(0)>0 && b.Length>0);
        Check(moving.Length<H*.5f && moving.Clearance(moving.Origin+new Vector2(0,H*.55f),moving.Origin+new Vector2(0,H*.55f),0)>0);
        Check(At(h,155).Mobs.Where(m=>overhead.ContainsKey(m.Key)).All(m=>m.Pos.Y>overhead[m.Key].Y && m.Hp==0));
        var weapons=At(h,157).Mobs.Where(m=>overhead.ContainsKey(m.Key)).ToArray();
        Check(weapons.Length==overhead.Count && weapons.Select(m=>m.Night?.Pose).Distinct().Count()==4);
        Check(At(h,173).Mobs.Count(m=>m.Night?.Pose>=17)>=8 && h.Beams.Any(b=>b.WidthAt(0)>0));
        Check(At(h,199).Mobs.Count==1);
        Check(At(h,200).Mobs.Single().Night?.Pose==8);
        Check(At(h,215).Mobs.Single().Pos.Y<.27f*H);
        var first=At(h,226).Beams.ToArray();
        Check(first.Length==3 && first.All(b=>b.WidthAt(0)==0));
        Check(At(h,235).Beams.Zip(first).All(x=>x.First.WidthAt(0)>0 && x.First.Origin==x.Second.Origin));
        Check(At(h,258).Beams.Single(b=>b.Lane==0).Axis.X*first[0].Axis.X<0);
        Check(At(h,289).Bullets.Count(b=>b.Style is Shot.Knife or Shot.Needle && b.Velocity.X<0)>45);
        Check(At(h,329).Beams.Count==7 && h.Beams.All(b=>b.WidthAt(0)==0));
        Check(At(h,330).Beams.All(b=>b.WidthAt(0)>0));
        Check(At(h,369).Mobs.Single().Pos.X<.20f*W && h.Mobs[0].Night?.Contact>0);
        Check(At(h,376).Mobs.Single().Pos.X>.80f*W);
        Check(At(h,395).Mobs.Single().Pos.X<.20f*W);
        var blades=At(h,400).Bullets.Where(b=>b.Style==Shot.Knife).ToArray();
        Check(blades.Length==30 && blades.Count(b=>b.ColorIndex==7)==16);
        Check(blades.All(b=>b.Velocity.Y==0));
        At(h,401);
        Check(blades.All(b=>b.ColorIndex==7?b.Velocity.Y>0:b.Velocity.Y<0));
        Check(At(h,407).Mobs.Single().Pos.Y<.20f*H);
        var dive=At(h,412).Beams.Single();
        Check(Vector2.Distance(At(h,424).Mobs.Single().Pos,dive.Origin+dive.Axis*dive.Length)<.01f);
        Check(At(h,450).Beams.Count==15 && h.Beams.Count(b=>b.WidthAt(0)>0)==3);
        Check(At(h,456).Bullets.Count(b=>b.Style==Shot.Needle && b.TargetId>=0)==18);
        var d=Solo(Dregs,Team);
        Check(At(d,16).Mobs.Single().Night?.Pose==2);
        var staff=At(d,27).Mobs.Single().Pos;
        Check(d.Bullets.Count(b=>b.Style==Shot.Square)==26);
        Check(At(d,42).Mobs.Single().Pos==staff && d.Beams.All(b=>b.WidthAt(0)==0));
        Check(At(d,43).Beams.Count(b=>b.WidthAt(0)>0)==1);
        Check(At(d,45).Beams.Count(b=>b.WidthAt(0)>0)==5);
        var globes=At(d,61).Bullets.Where(b=>b.Style==Shot.Bubble).OrderBy(b=>b.Pos.X).ToArray();
        Check(globes.Length==2 && globes[0].ColorIndex==0 && globes[1].ColorIndex==3);
        Check(At(d,63).Bullets.Count(b=>b.Style==Shot.Bubble)==1);
        Check(d.Bullets.Count(b=>b.Style==Shot.Square && b.Path[0]==globes[0].Pos)==10);
        Check(At(d,70).Bullets.Count(b=>b.Style==Shot.Square && b.Path[0]==globes[1].Pos)==10);
        Check(d.Bullets.All(b=>b.Style!=Shot.Bubble));
        var pool=At(d,145).Beams.Select(b=>b.Origin).ToArray();
        Check(pool.Length==15 && d.Beams.All(b=>b.WidthAt(0)==0));
        Check(At(d,156).Beams.Select(b=>b.Origin).SequenceEqual(pool));
        Check(d.Beams.Count(b=>b.WidthAt(0)>0)==3);
        Check(!At(d,165).Beams.Select(b=>b.Origin).SequenceEqual(pool));
        Check(At(d,178).Beams.Count(b=>b.WidthAt(0)>0)==15);
        Check(At(d,209).Bullets.Count==0 && d.Beams.Count==0);
    }

    static void CheckSky()
    {
        foreach(var (w,h,quota) in new[]{(640,420,64),(1000,640,128),(1366,768,192),(3840,2160,256)})
        {
            var adaptive=new PlayField(w,h,NightRaid.Find("开天")!.Card(),[0,1],Seed);
            Check(!At(adaptive,147).SkyOpened && At(adaptive,148).SkyCount==quota &&
                adaptive.SkyNeed==quota && adaptive.SkyOpened);
        }
        var f=Solo(Nightlord,Team);
        // The stars outlive the sword stroke. Verify identity, the hold,
        // curl and the frame opening the rift, not just projectile counts.
        var seed=At(f,16).Bullets.Where(b=>b.KeepForPath).ToArray();
        Check(seed.Length==48 && seed.All(b=>b.Forming));
        At(f,25);
        var first=seed.Select(b=>b.Pos).ToArray();
        Check(At(f,32).Bullets.Intersect(seed).Count()==48 && seed.Select(b=>b.Pos).SequenceEqual(first));
        Check(At(f,57).SkyCount==0 && !seed.Select(b=>b.Pos).SequenceEqual(first));
        for(int n=1;n<=4;n++)
        {
            At(f,58+(n-1)*30);
            Check(f.SkyCount==n*48 && f.SkyOpened==(n==4));
        }
        Check(f.SkyAge==0 && f.Bullets.Count(b=>b.KeepForPath)==f.SkyNeed);
        Check(At(f,178).Beams.Single().WidthAt(0)==0);
        var cut=At(f,186).Beams.Single();
        Check(cut.WidthAt(0)>0 && cut.Axis.X>0 && cut.Axis.Y<0 && cut.Length>W);
        var landing=At(f,194).SkyGround;
        Check(At(f,212).SkyGround==landing && f.Beams.Single().WidthAt(0)>0);
        Check(At(f,217).Mobs.Single().Pos==landing && f.Pulses.Any(p=>p.At==landing && p.Size>200));
        Check(At(f,230).Beams.Count==3 && f.Beams.All(b=>b.WidthAt(0)==0));
        Check(At(f,236).Beams.All(b=>b.WidthAt(0)>0) && f.Bullets.Intersect(seed).Count()==48);
        Check(!At(f,250).Bullets.Any(b=>b.KeepForPath));
        Check(NightRaid.Find("开天")==NightRaid.Find("黑夜王 布德奇冥"));
    }

    static void Replay(PlayField f,PlayField g)
    {
        Check(f.Pulses.SequenceEqual(g.Pulses));
        Check(f.NightTotal==g.NightTotal && f.NightWins==g.NightWins && f.NightLast==g.NightLast);
        Check(f.Section==g.Section && f.Defeated==g.Defeated && f.Fired==g.Fired);
        Check(f.Beams.SequenceEqual(g.Beams) && f.Marks.SequenceEqual(g.Marks));
        Check(f.Bursts.SequenceEqual(g.Bursts) && f.Volley.SequenceEqual(g.Volley));
        Check(f.Mobs.Count==g.Mobs.Count && f.Bullets.Count==g.Bullets.Count);
        for(int i=0;i<f.Mobs.Count;i++)
        {
            var a=f.Mobs[i];
            var b=g.Mobs[i];
            Check(a.Night==b.Night && a.Radius==b.Radius && a.Key==b.Key && a.Pos==b.Pos && a.Hp==b.Hp && a.Firing==b.Firing && a.Flash==b.Flash);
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
                int before=f.Defeated, launched=f.Fired, counters=f.NightTotal;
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
                    if(route.IsNight)Check(f.NightStrikes==f.NightTotal-counters && (f.NightStrikes==0)==(f.NightLead==-1));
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
            if(route.IsNight)Check(f.NightWins<=route.Parts.Length && f.NightTotal<=f.Fired && f.Defeated==0);
            if(team.Length==0) Check(f.NightTotal==0 && f.NightWins==0 && f.Fired==0 && f.Defeated==0);
        }
        catch(Exception e)
        {
            throw new InvalidOperationException($"{route.Name} {w}x{h} n={team.Length} tick={f.Tick}",e);
        }
    }

    public static void Verify()
    {
        Check(WaveRoute.Singles.Concat(NightRaid.Singles).SelectMany(s=>s.Parts).Select(p=>p.Kind).SequenceEqual(Enum.GetValues<WaveKind>()));
        Check(WaveRoute.Stages.SelectMany(s=>s.Parts).SequenceEqual(WaveRoute.Waves));
        Check(NightRaid.Marathon.Parts.SequenceEqual(NightRaid.Acts));
        foreach(var r in NightRaid.Singles)
        {
            Check(NightRaid.Find(r.Parts[0].Epithet)==r && NightRaid.Find(NightRaid.Caption(r))==r && NightRaid.Find(r.Place)==r);
            Check(r.IsNight && r.Finale==null && r.Aliases.All(a=>NightRaid.Find(a)==r));
            var solo=Solo(r.Parts[0].Kind,0);
            At(solo,r.Beats);
            Check(solo.NightTotal>0 && solo.NightTotal<=solo.Fired && solo.NightLast!=null && solo.NightLead==0);
            Check(solo.NightWins==(solo.NightBroken?1:0) && solo.Defeated==0);
        }
        CheckBeasts();
        CheckCrown();
        CheckHollow();
        CheckSky();
        Library();
        Moon();
        Sea();
        int runs=0,steps=0;
        foreach(var route in WaveRoute.Singles.Concat(WaveRoute.Stages).Concat(NightRaid.Menu))
        {
            Check((route.IsNight?NightRaid.Find(route.Name):WaveRoute.Find(route.Finale.HasValue,route.Name))==route);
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
