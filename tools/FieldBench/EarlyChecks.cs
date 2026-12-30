using System.Numerics;
using static Figure;
using static Shot;

internal static class EarlyChecks
{
    internal static void Run()
    {
        static PlayField At(Figure figure,int age,bool recalled=false)
        {
            var pool=recalled ? SpellBook.For(SpellBook.Satori) : SpellBook.All;
            var f=new PlayField(1366,768,pool.Single(c=>c.Figure==figure),[3,6,7,14,16],104);
            Require(age<f.AttackTicks,figure,"scheduled phase missing from attack");
            while(f.Tick<PlayField.Release+age) f.Step();
            return f;
        }
        static void Require(bool ok,Figure figure,string detail)
        {
            if(!ok) throw new InvalidOperationException($"{figure}: {detail}");
        }
        static Vector2 Center(PlayField f)=>new(f.Caster.X,f.Caster.Y);
        static bool Close(Vector2 a,Vector2 b)=>Vector2.DistanceSquared(a,b)<.01f;

        var red=At(ScarletGensokyo,5);
        Require(red.Bullets.All(b=>b.TargetId<0) &&
            red.Bullets.Where(b=>b.Style==Bubble).Min(b=>Vector2.Distance(b.Pos,Center(red)))>
            red.Bullets.Where(b=>b.Style==Small).Max(b=>Vector2.Distance(b.Pos,Center(red))),
            ScarletGensokyo,"the purple front must outrun the red knot");

        var wing=At(FragileWing,0);
        var goals=wing.Runners.ToDictionary(r=>r.Id,r=>r.Pos-r.Move);
        for(int i=0;i<20;i++) wing.Step();
        var heads=wing.Bullets.Where(b=>b.Style==Medium).ToArray();
        Require(heads.Length==3 && heads.All(b=>Close(b.Pos,goals[b.TargetId])),
            FragileWing,"ribbon heads must end on their original snapshots");

        var heart=At(BarrageHeart,6);
        Require(heart.Bullets.Count(b=>b.Style==Heart)==12 &&
            heart.Bullets.Any(b=>b.Style==Rice && b.PositionAt!=null),BarrageHeart,"paired curved chains");
        var frost=At(TableTurning,0);
        Require(frost.Bullets.Select(b=>b.Path[0]).Distinct().Count()==6 &&
            frost.Bullets.All(b=>b.Style==Scale),TableTurning,"displaced pivots");
        var dance=At(GuardianDance,26);
        Require(dance.Bullets.Where(b=>b.ColorIndex==1).Any(b=>
            Vector2.Distance(b.Path[0],Center(dance))<16),GuardianDance,"emit from Chen herself");

        foreach(bool recall in new[]{false,true})
        {
            var white=At(WhiteDolls,14,recall);
            Require(white.Bullets.All(b=>b.Style==Doll) && white.Bullets.Any(b=>b.Pos!=b.Path[0]),
                WhiteDolls,"moving puppets before any petals");
            var first=white.Bullets[0].Pos;
            white.Step();
            var petals=white.Bullets.Where(b=>b.Style==Rice).ToArray();
            Require(petals.Length==18 && petals.All(b=>Close(b.Path[0],first) && b.TargetId<0),
                WhiteDolls,"six three-grain petals must originate at first puppet");
            while(white.Tick<PlayField.Release+57 && !white.Done) white.Step();
            Require(white.Bullets.Any(b=>b.Style==Rice && b.ColorIndex==1),WhiteDolls,"second colour");
        }

        var music=At(Stygian,9);
        Require(music.Bullets.Where(b=>b.Style==Needle).Select(b=>b.Path[0]).Distinct().Count()==2,
            Stygian,"two accompanying musicians");
        Require(music.Musician(-1,0).X<music.Musician(1,0).X &&
            music.Musician(-1,55).X>music.Musician(1,55).X,Stygian,"sisters exchange sides");
        var slash=At(KarmicSlash,64);
        var balls=slash.Bullets.Select(b=>b.Pos).ToHashSet();
        slash.Step();
        Require(balls.Count>0 && slash.Bullets.All(b=>b.Style==Small && balls.Contains(b.Path[0])) &&
            slash.Bullets.Select(b=>b.Path[0]).Distinct().Count()==balls.Count,
            KarmicSlash,"break the surviving spheres at their actual positions");
        var secondArc=At(KarmicSlash,70);
        Require(secondArc.Bullets.Any(b=>b.Style==Bubble && b.Path[0].X>1366*.65f),
            KarmicSlash,"second blue arc still enters from the upper right");
        Require(At(LifeAndDeath,500).Bullets.Select(b=>b.ColorIndex).Distinct().Count()==6,
            LifeAndDeath,"all six layers survive into the finale");
        var gate=At(DanmakuBarrier,4);
        Require(gate.Bullets.All(b=>Vector2.Distance(b.Pos,Center(gate))<Vector2.Distance(b.Path[0],Center(gate))),
            DanmakuBarrier,"inward walls");
        var glow=At(FireflyNight,29);
        var chain=glow.Bullets.Select(b=>b.Pos).ToHashSet();
        glow.Step();
        var flies=glow.Bullets.Where(b=>b.Style==Rice).ToArray();
        Require(flies.Length>0 && flies.All(b=>chain.Contains(b.Path[0])) &&
            At(FireflyNight,39).Bullets.All(b=>b.Style!=Pellet),FireflyNight,"breakup on the white arc");
        Require(At(OwlCry,8).Bullets.All(b=>b.ColorIndex==0) && At(OwlCry,21).Bullets.Any(b=>b.ColorIndex==2),
            OwlCry,"blue overtakes red");
        var cry=At(OwlCry,33);
        var newborn=cry.Bullets.Where(b=>b.Pos==b.Path[0]).ToArray();
        Require(newborn.Length==16 && newborn.All(b=>b.Pos.X<Center(cry).X &&
            MathF.Abs(b.Pos.Y-Center(cry).Y)<60),OwlCry,"second arc starts beside current singer");
        var lattice=At(GensokyoLegend,10);
        Require(lattice.Beams.Select(b=>b.Origin).Distinct().Count()==3 &&
            lattice.Bullets.All(b=>b.Style!=Small) && At(GensokyoLegend,24).Bullets.Any(b=>b.Style==Small),
            GensokyoLegend,"laser lattice precedes red rings");
        Require(At(DragonSeal,39).Bullets.All(b=>b.Style==Talisman) && At(DragonSeal,40).Bullets.Any(b=>b.Style==Small),
            DragonSeal,"white chase ring delayed");
        var cannon=At(DoubleSpark,12);
        Require(cannon.Beams.Count==2 && cannon.Beams.All(b=>b.WidthAt(0)>0 && b.TargetId<0) &&
            cannon.Beams[0].Angle<cannon.Beams[1].Angle && At(DoubleSpark,67).Bullets.Any(b=>b.Style==Star),
            DoubleSpark,"simultaneous diverging rays and trailing stars");
        Require(At(RisingGame,40).Bullets.Any(b=>b.ColorIndex<2 && b.Pos==b.Path[0]) &&
            At(RisingGame,40).Bullets.Any(b=>b.Style==Bubble),RisingGame,"lattice survives red spiral");
        var fan=At(BuddhistDiamond,21);
        Require(fan.Beams.Count==22 && fan.Bullets.All(b=>b.Style==Medium) &&
            At(BuddhistDiamond,37).Bullets.Any(b=>b.Style==Small),BuddhistDiamond,"two pearl fans first");
        Require(At(RadiantWorld,215).Bullets.Select(b=>b.ColorIndex).Distinct().Count()==6,
            RadiantWorld,"six-colour finale");
        var bridge=At(ReturningBridge,9);
        Require(bridge.Bullets.All(b=>b.PositionAt!=null),ReturningBridge,"curved opening ribbons");
        HashSet<PlayBullet> observed=[];
        for(int tick=10;tick<=153;tick++)
        {
            bridge.Step();
            var orbs=bridge.Bullets.Where(b=>b.TargetId>=0 && observed.Add(b)).ToArray();
            Require(orbs.Length==(tick is 70 or 106 or 142 ? 3 : 0) &&
                orbs.All(b=>b.Style==Bubble && Close(b.Path[0],Center(bridge))),
                ReturningBridge,"one orb per guest from the current caster on each dense flower");
        }
        // Check the far ends explicitly. The old 13-second cutoff
        // stopped these spells before the last passage could be played.
        Require(At(GuardianDance,175).Bullets.Any(b=>b.ColorIndex==3),GuardianDance,"return trip");
        Require(At(WhiteDolls,145,true).Bullets.Any(b=>b.Style==Doll && b.ColorIndex==1),
            WhiteDolls,"recalled second red passage");
        Require(At(Stygian,205).Bullets.Any(b=>b.ColorIndex==7),Stygian,"pink finale");
        Require(At(KarmicSlash,205).Bullets.All(b=>b.Style!=Bubble),KarmicSlash,"third cut");
        var lastGate=At(DanmakuBarrier,613);
        Require(lastGate.Bullets.Count>=7*108 &&
            lastGate.AttackTicks+lastGate.TailTicks>613+65,DanmakuBarrier,"last closure can finish");
        // The first pair is fixed. Each later telegraph freezes a separate
        // pair on each of at most three guests. Stars stay shared.
        var fire=At(DoubleSpark,79);
        HashSet<int> selected=[];
        foreach(int start in new[]{80,160})
        {
            while(fire.Tick<PlayField.Release+start-1) fire.Step();
            var before=fire.Runners.ToDictionary(r=>r.Id,r=>r.Pos);
            fire.Step();
            var telegraph=fire.Beams.ToArray();
            Require(telegraph.Length==6 && telegraph.All(b=>b.WidthAt(0)==0 && before.ContainsKey(b.TargetId)) &&
                telegraph.Select(b=>b.TargetId).Distinct().Count()==3,DoubleSpark,"one pair per locked guest");
            foreach(var pair in telegraph.GroupBy(b=>b.TargetId))
            {
                selected.Add(pair.Key);
                var d=before[pair.Key]-Center(fire);
                float a=MathF.Atan2(d.Y,d.X);
                Require(pair.Count()==2 && MathF.Abs(pair.Min(b=>b.Angle)-a+.175f)<.001f &&
                    MathF.Abs(pair.Max(b=>b.Angle)-a-.175f)<.001f,DoubleSpark,"bracket warning snapshot");
            }
            for(int i=0;i<13;i++) fire.Step();
            Require(fire.Beams.Count==6 && fire.Beams.Zip(telegraph).All(pair=>
                pair.First.WidthAt(0)>0 && pair.First.Angle==pair.Second.Angle &&
                pair.First.TargetId==pair.Second.TargetId && pair.First.Origin==pair.Second.Origin) &&
                fire.Bullets.All(b=>b.TargetId<0),DoubleSpark,"do not retarget or multiply stars");
        }
        Require(selected.Count==5,DoubleSpark,"next salvo rotates to new guests");
        Require(At(BuddhistDiamond,143).Beams.All(b=>b.WidthAt(0)>0),BuddhistDiamond,"fifth flash");
        Require(At(ReturningBridge,153).Bullets.Any(b=>b.TargetId>=0 && b.Style==Bubble),
            ReturningBridge,"final aimed orb");

        Console.WriteLine("19 early-deck patterns and recalled puppet origins OK");
    }
}
