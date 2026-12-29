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
        var dance=At(GuardianDance,17);
        Require(dance.Bullets.Where(b=>b.ColorIndex==1).Any(b=>
            Vector2.Distance(b.Path[0],dance.DancePoint(17))<16),GuardianDance,"moving emitter");

        foreach(bool recall in new[]{false,true})
        {
            var white=At(WhiteDolls,9,recall);
            Require(white.Bullets.All(b=>b.Style==Doll) && white.Bullets.Any(b=>b.Pos!=b.Path[0]),
                WhiteDolls,"moving puppets before any petals");
            var first=white.Bullets[0].Pos;
            white.Step();
            var petals=white.Bullets.Where(b=>b.Style==Rice).ToArray();
            Require(petals.Length==18 && petals.All(b=>Close(b.Path[0],first) && b.TargetId<0),
                WhiteDolls,"six three-grain petals must originate at first puppet");
            while(white.Tick<PlayField.Release+35) white.Step();
            Require(white.Bullets.Any(b=>b.Style==Rice && b.ColorIndex==1),WhiteDolls,"second colour");
        }

        var music=At(Stygian,9);
        Require(music.Bullets.Where(b=>b.Style==Needle).Select(b=>b.Path[0]).Distinct().Count()==2,
            Stygian,"two accompanying musicians");
        var slash=At(KarmicSlash,22);
        var balls=slash.Bullets.Select(b=>b.Pos).ToHashSet();
        slash.Step();
        Require(balls.Count>0 && slash.Bullets.All(b=>b.Style==Small && balls.Contains(b.Path[0])) &&
            slash.Bullets.Select(b=>b.Path[0]).Distinct().Count()==balls.Count,
            KarmicSlash,"break the surviving spheres at their actual positions");
        Require(At(LifeAndDeath,100).Bullets.Select(b=>b.ColorIndex).Distinct().Count()==5,
            LifeAndDeath,"five concurrent colours");
        var gate=At(DanmakuBarrier,4);
        Require(gate.Bullets.All(b=>Vector2.Distance(b.Pos,Center(gate))<Vector2.Distance(b.Path[0],Center(gate))),
            DanmakuBarrier,"inward walls");
        var glow=At(FireflyNight,22);
        var chain=glow.Bullets.Select(b=>b.Pos).ToHashSet();
        glow.Step();
        var flies=glow.Bullets.Where(b=>b.Style==Rice).ToArray();
        Require(flies.Length>0 && flies.All(b=>chain.Contains(b.Path[0])) &&
            At(FireflyNight,31).Bullets.All(b=>b.Style!=Pellet),FireflyNight,"breakup on the white arc");
        Require(At(OwlCry,8).Bullets.All(b=>b.ColorIndex==0) && At(OwlCry,16).Bullets.Any(b=>b.ColorIndex==2),
            OwlCry,"blue overtakes red");
        var lattice=At(GensokyoLegend,10);
        Require(lattice.Beams.Select(b=>b.Origin).Distinct().Count()==3 &&
            lattice.Bullets.All(b=>b.Style!=Small) && At(GensokyoLegend,18).Bullets.Any(b=>b.Style==Small),
            GensokyoLegend,"laser lattice precedes red rings");
        Require(At(DragonSeal,12).Bullets.All(b=>b.Style==Talisman) && At(DragonSeal,13).Bullets.Any(b=>b.Style==Small),
            DragonSeal,"white chase ring delayed");
        var cannon=At(DoubleSpark,12);
        Require(cannon.Beams.Count==2 && cannon.Beams.All(b=>b.WidthAt(0)>0 && b.TargetId<0) &&
            cannon.Beams[0].Angle<cannon.Beams[1].Angle && At(DoubleSpark,36).Bullets.Any(b=>b.Style==Star),
            DoubleSpark,"simultaneous diverging rays and trailing stars");
        Require(At(RisingGame,30).Bullets.Any(b=>b.ColorIndex<2 && b.Pos==b.Path[0]) &&
            At(RisingGame,30).Bullets.Any(b=>b.Style==Bubble),RisingGame,"lattice survives red spiral");
        var fan=At(BuddhistDiamond,14);
        Require(fan.Beams.Count==22 && fan.Bullets.All(b=>b.Style==Medium) &&
            At(BuddhistDiamond,22).Bullets.Any(b=>b.Style==Small),BuddhistDiamond,"two pearl fans first");
        Require(At(RadiantWorld,110).Bullets.Select(b=>b.ColorIndex).Distinct().Count()==6,
            RadiantWorld,"six-colour finale");
        var bridge=At(ReturningBridge,9);
        Require(bridge.Bullets.All(b=>b.PositionAt!=null) && At(ReturningBridge,54).Bullets.Any(b=>b.TargetId>=0),
            ReturningBridge,"curved ribbons then aimed orbs");
        Console.WriteLine("19 early-deck patterns and recalled puppet origins OK");
    }
}
