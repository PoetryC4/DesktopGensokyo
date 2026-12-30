using System.Numerics;

static class LateMechanics
{
    static void Expect(bool condition,string what)
    {
        if(!condition) throw new Exception(what);
    }

    static void CheckLilyAims(SpellCard card)
    {
        var f=new PlayField(1366,768,card,[1,3,4,8,9],104);
        Vector2[] guests=[new(54,201),new(661,52),new(1300,218),new(651,712),new(823,677)];
        var walls=new HashSet<Vector2>();
        int turn=0;
        foreach(int launch in new[]{0,16,32,48,116,132,148,164})
        {
            while(f.Tick<PlayField.Release+launch-1) f.Step();
            foreach(var r in f.Runners) r.Pos=guests[turn++%5];
            var snapshots=f.Runners.ToDictionary(r=>r.Id,r=>r.Pos);
            f.Step();
            var balls=f.Bullets.Where(b=>b.Style==Shot.Bubble).ToArray();
            Expect(balls.Length==3 && balls.Select(b=>b.TargetId).Distinct().Count()==3,"lily lock count");
            var origin=new Vector2(f.Caster.X,f.Caster.Y);
            foreach(var r in f.Runners) r.Pos=new(1366-r.Pos.X,768-r.Pos.Y);
            for(int beat=1;beat<=10;beat++)
            {
                if(beat>1) f.Step();
                foreach(var b in balls)
                {
                    var line=Vector2.Normalize(snapshots[b.TargetId]-origin);
                    Expect(Vector2.Dot(line,Vector2.Normalize(b.Pos-origin))>.99999f,"lily missed launch snapshot");
                    Expect(beat==10 || b.Pos.X is >0 and <1366 && b.Pos.Y is >0 and <768,"lily hit early");
                }
            }
            var roots=balls.Select(b=>b.Pos).ToArray();
            f.Step();
            var bloom=f.Beams.Where(b=>b.Age==0).ToArray();
            Expect(bloom.Length==75,"missing simultaneous lilies");
            foreach(var root in roots)
            {
                var inward=root.X==0 ? Vector2.UnitX : root.X==1366 ? -Vector2.UnitX :
                    root.Y==0 ? Vector2.UnitY : root.Y==768 ? -Vector2.UnitY : Vector2.Zero;
                Expect(bloom.Any(b=>b.Origin==root && Vector2.Dot(inward,b.Axis)>.99999f),"lily wall normal");
                walls.Add(inward);
            }
            turn++;
        }
        Expect(walls.Count==4,"missing wall coverage");
    }

    public static void Verify()
    {
        foreach(int owner in new[]{0,SpellBook.Satori})
        {
            PlayField Cast(Figure fig)
            {
                var card=(owner==SpellBook.Satori?SpellBook.For(owner):SpellBook.All).Single(c=>c.Figure==fig);
                var f=new PlayField(1366,768,card,[1,3,4,8,9],104);
                while(f.Tick<PlayField.Release) f.Step();
                return f;
            }

            var moon=Cast(Figure.LunarImpact);
            var seen=new HashSet<PlayBullet>();
            var launches=new List<int>();
            var targets=new HashSet<int>();
            var parked=new Dictionary<PlayBullet,int>();
            int contacts=0,sideHits=0;
            var snapshots=new Dictionary<int,Vector2>();
            while(moon.Tick<moon.ClearTick)
            {
                int t=moon.Tick-PlayField.Release;
                var fresh=moon.Bullets.Where(seen.Add).ToArray();
                var bodies=moon.Bullets.Where(b=>b.Style==Shot.Moon).ToArray();
                Expect(bodies.Length<=4 && bodies.Where(b=>b.TargetId>=0).Select(b=>b.TargetId)
                    .Distinct().Count()<=3,"duplicated moon or too many locks");
                int arrivals=0,topRows=0;
                foreach(var b in bodies)
                {
                    var v=b.Pos-b.Path[0];
                    if(fresh.Contains(b))
                    {
                        if(b.TargetId<0)
                        {
                            launches.Add(t);
                            Expect(b.Path[0]==new Vector2(moon.Caster.X,moon.Caster.Y) &&
                                Math.Abs(v.X)<.01f && v.Y>0,"initial descent left caster");
                        }
                        else
                        {
                            targets.Add(b.TargetId);
                            var previous=parked.Keys.FirstOrDefault(p=>p.Pos==b.Path[0] &&
                                parked[p]==t-8 && !bodies.Contains(p));
                            Expect(previous!=null,"relaunch requires seven motionless beats");
                            parked.Remove(previous!);
                            var aim=snapshots[b.TargetId]-b.Path[0];
                            Expect(Vector2.Dot(Vector2.Normalize(v),Vector2.Normalize(aim))>.99999f,
                                "lock must use current, not old or future runner position");
                        }
                    }
                    if(parked.ContainsKey(b))
                    {
                        Expect(v==Vector2.Zero,"drift at edge");
                        continue;
                    }
                    Expect(v.LengthSquared()>1,"motionless before wall");
                    if(Vector2.DistanceSquared(b.Path[2],b.Path[1])>0)
                        Expect(Vector2.DistanceSquared(v,b.Path[2]-b.Path[1])<.0001f,"curved moon");
                    bool side=b.Pos.X==0 || b.Pos.X==1366;
                    if(!side && b.Pos.Y!=0 && b.Pos.Y!=768) continue;
                    parked.Add(b,t);
                    if(side) sideHits++;
                    if(v.Y>=0) topRows++;
                    arrivals++;
                }
                var stars=fresh.Where(b=>b.Style==Shot.Star).ToArray();
                Expect(stars.Length==arrivals*35 && stars.All(b=>b.TargetId==-1),"star row without impact");
                Expect(stars.Count(b=>b.Pos.Y<60 && b.Velocity.Y>0)==topRows*35 &&
                    stars.Count(b=>b.Pos.Y>708 && b.Velocity.Y<0)==(arrivals-topRows)*35,
                    "wrong star rain direction");
                contacts+=arrivals;
                foreach(var r in moon.Runners) snapshots[r.Id]=r.Pos;
                moon.Step();
            }
            Expect(launches.SequenceEqual(new[]{0,84,168,252}),"four staggered moons");
            Expect(contacts>=32 && targets.Count==5 && sideHits>0,"moon lock rotation or side impact missing");

            var claws=Cast(Figure.PoisonMurder);
            while(claws.Tick<PlayField.Release+21) claws.Step();
            foreach(int band in new[]{0,1})
            {
                var teeth=claws.Bullets.Where(b=>b.ColorIndex==band).ToArray();
                Expect(teeth.Length>300 && teeth.All(b=>b.Style==Shot.Scale) &&
                    teeth.Max(b=>b.Pos.X)-teeth.Min(b=>b.Pos.X)>720,"missing serrated jaw");
                Expect((teeth.Average(b=>b.Pos.Y)>claws.Caster.Y)==(band==1),"jaw orientation");
            }

            var howl=Cast(Figure.FullMoonHowl);
            while(howl.Tick<PlayField.Release+16) howl.Step();
            Expect(howl.Bullets.Count(b=>b.Style==Shot.Large)>100 &&
                howl.Bullets.All(b=>b.Style!=Shot.Small || b.Forming),"red pearls emerged too early");
            while(howl.Tick<PlayField.Release+29) howl.Step();
            Expect(howl.Bullets.Count>120 && howl.Bullets.All(b=>b.Style==Shot.Small && !b.Forming),
                "mist failed to dissolve");

            var petals=Cast(Figure.September);
            Expect(petals.Bullets.Count==720 && petals.Bullets.GroupBy(b=>b.ColorIndex)
                .Count(c=>c.Count()==120)==6,"six-color September rings");

            var inferno=Cast(Figure.GrazeInferno);
            Expect(inferno.Bullets.Count(b=>b.Style==Shot.Small)>=280 &&
                inferno.Bullets.Count(b=>b.Style==Shot.Medium)==32,"broken front or wrong inner ring");
            int freezes=0, waves=0;
            seen.Clear();
            while(inferno.Tick<inferno.ClearTick)
            {
                if(inferno.Bullets.Where(seen.Add).Count(b=>b.Style==Shot.Small)>0) waves++;
                freezes=Math.Max(freezes,inferno.Bullets.Count(b=>b.Touched!=0 && b.Velocity.X==0 && b.Velocity.Y==0));
                inferno.Step();
            }
            Expect(waves==9 && freezes>0,"nine rings with graze freezes");

            var heads=Cast(Figure.NinthHead);
            int pulses=0;
            while(heads.Tick<heads.ClearTick)
            {
                int t=heads.Tick-PlayField.Release;
                int beat=(t-16)%20;
                if(t<16 || beat>=18 || t>=134)
                    Expect(heads.Beams.Count==0,"unfinished or early pulse");
                else
                {
                    Expect(heads.Beams.Count==54,"nine pairs per locked guest");
                    Expect(heads.Beams.All(b=>(b.WidthAt(0)>0)==(beat>=4)),"missing warning or beam");
                    if(beat==0)
                    {
                        pulses++;
                        Expect(heads.Beams.Select(r=>r.Origin).Distinct().Count()==9,"head formation");
                    }
                }
                heads.Step();
            }
            Expect(pulses==6,"incomplete head sequence");

            var echo=Cast(Figure.ChargedYahoo);
            seen.Clear();
            var bursts=new List<int>();
            while(echo.Tick<echo.ClearTick)
            {
                int t=echo.Tick-PlayField.Release;
                var fresh=echo.Bullets.Where(seen.Add).ToArray();
                Expect(fresh.All(b=>b.TargetId==-1),"echo must spread without locking");
                if(t%66==42)
                {
                    bursts.Add(t);
                    var p=echo.EchoDisk(t/66,42).Center;
                    Expect(fresh.Length==96 && fresh.All(b=>Vector2.Distance(b.Pos,p)<60),
                        "wrong echo exit");
                    Expect(fresh.Select(b=>(b.Velocity.X>0,b.Velocity.Y>0)).Distinct().Count()==4,
                        "echo must burst to all four quadrants");
                }
                if(t<echo.AttackTicks && t%66==33)
                {
                    var caster=new Vector2(echo.Caster.X,echo.Caster.Y);
                    Expect(fresh.Length==24 && fresh.All(b=>Vector2.Distance(b.Pos,caster)<16),
                        "lost independent caster ring");
                }
                if(t<echo.AttackTicks && t%66<42)
                {
                    var disk=echo.EchoDisk(t/66,t%66+1);
                    Expect(echo.Bullets.Where(b=>b.PositionAt!=null).All(b=>
                        Vector2.Distance(b.Pos,disk.Center)<=disk.Radius+.01f),"sound field escape");
                }
                echo.Step();
            }
            Expect(bursts.SequenceEqual(new[]{42,108,174,240}),"incomplete echo sequence");

            var egret=Cast(Figure.Egret);
            int lights=0;
            while(egret.Tick<egret.ClearTick)
            {
                var emitters=egret.Beams.Where(b=>b.Age==0).ToArray();
                if(emitters.Length>0)
                {
                    var p=new Vector2(egret.Caster.X,egret.Caster.Y);
                    Expect(emitters.Length==6 && emitters.All(b=>b.Origin==p),"egret light detached from wing");
                    lights++;
                }
                egret.Step();
            }
            Expect(lights==8*13,"incomplete egret passes");

            var lily=Cast(Figure.KillingLily);
            CheckLilyAims(lily.Card);
            foreach(int launch in new[]{72,188})
            {
                while(lily.Tick<PlayField.Release+launch) lily.Step();
                float x=lily.Caster.X;
                for(int i=0;i<18;i++) lily.Step();
                var roots=lily.Beams.Where(b=>b.Origin.Y==0 && b.Axis.Y>.999f)
                    .Select(b=>b.Origin.X).Order().ToArray();
                Expect(roots.Length==3 && Math.Abs(roots[1]-x)<.01f,"lily moved after launch");
            }
            Console.WriteLine($"LateMechanics {owner} OK, impacts {contacts}, graze freezes {freezes}, pulses {pulses}, bursts {bursts.Count}");
        }
    }
}
