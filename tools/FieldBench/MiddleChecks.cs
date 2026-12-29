using System.Numerics;
using static Figure;
using static Shot;

internal static class MiddleChecks
{
    internal static void Run()
    {
        static PlayField At(Figure spell,int age)
        {
            var card=SpellBook.All.Single(c=>c.Figure==spell);
            var f=new PlayField(1366,768,card,[2,3,4,5,6],41);
            if(age>=f.AttackTicks+f.TailTicks) throw new InvalidOperationException($"{spell} was truncated before beat {age}");
            while(f.Tick<PlayField.Release+age) f.Step();
            return f;
        }
        static void Require(bool ok,Figure spell)
        {
            if(!ok) throw new InvalidOperationException("unexpected phase in "+spell);
        }

        Require(At(HarvestPromise,3).Beams.Count>20 && At(HarvestPromise,11).Bullets.Any(b=>b.Style==Rice),HarvestPromise);
        Require(At(GreatBellFire,13).Bullets.Count(b=>b.Style==Bubble)==8,GreatBellFire);
        Require(!At(KappaFalls,13).Bullets.Any(b=>b.ColorIndex<2) && At(KappaFalls,33).Bullets.Any(b=>b.ColorIndex<2),KappaFalls);
        Require(!At(PeerlessWind,40).Beams.Any() && At(PeerlessWind,65).Beams.Any(),PeerlessWind);
        Require(At(RadiantNation,1).Bullets.Count(b=>b.Style==Scale)==54 && At(RadiantNation,9).Bullets.Any(b=>b.Style==Small),RadiantNation);
        Require(At(FamilySecret,15).Bullets.Select(b=>b.ColorIndex).Distinct().Count()==2,FamilySecret);
        Require(At(YamatoTorus,0).Bullets.Count==3 && At(YamatoTorus,10).Bullets.Any(b=>b.Velocity.X>0),YamatoTorus);
        Require(At(ShrineRitual,16).Bullets.Where(b=>b.TargetId>=0).Select(b=>b.TargetId).Distinct().Count()==3,ShrineRitual);
        Require(At(RainFrog,8).Bullets.All(b=>b.Style==Small) && At(RainFrog,25).Bullets.Any(b=>b.Style==Rice),RainFrog);
        Require(At(MiasmaFever,2).Bullets[0].ColorIndex!=At(MiasmaFever,63).Bullets.Last(b=>b.PositionAt!=null).ColorIndex,MiasmaFever);
        Require(At(ShiroAsh,0).Bullets.Count==1 && At(ShiroAsh,4).Bullets.Count(b=>b.Style==Bubble)==6
            && At(ShiroAsh,43).Bullets.Any(b=>b.Style==Blossom && b.ColorIndex==2)
            && At(ShiroAsh,58).Bullets.Any(b=>b.Style==Small) && At(ShiroAsh,178).Bullets.Count>0,ShiroAsh);
        Require(!At(AncientNeedles,6).Bullets.Any(b=>b.Style==Needle) && At(AncientNeedles,9).Bullets.Any(b=>b.Style==Needle),AncientNeedles);
        Require(At(RunawayFusion,5).Bullets.All(b=>b.Style==SunOrb) && At(RunawayFusion,23).Bullets.Any(b=>b.Style==Small),RunawayFusion);
        Require(At(UnconsciousGene,24).Bullets.Any(b=>b.Velocity!=System.Drawing.PointF.Empty),UnconsciousGene);
        var rose=At(SubterraneanRose,12);
        float r=Vector2.Distance(rose.Bullets[0].Pos,new(rose.Caster.X,rose.Caster.Y));
        Require(rose.Bullets.Any(b=>b.Style==Rosette) &&
            rose.Bullets.All(b=>Math.Abs(r-Vector2.Distance(b.Pos,new(rose.Caster.X,rose.Caster.Y)))<.1f),SubterraneanRose);
        Require(At(SubterraneanRose,584).Bullets.Any(b=>b.Style==Rosette && b.ColorIndex==3 &&
            Vector2.Distance(b.Pos,new(rose.Caster.X,rose.Caster.Y))<18),SubterraneanRose);
        Require(At(GoldScanner,0).Beams.Count==6 && !At(GoldScanner,2).Bullets.Any(b=>b.Style==Rice)
            && At(GoldScanner,10).Bullets.Any(b=>b.Style==Rice),GoldScanner);
        Require(At(NightTrain,3).Bullets.Where(b=>b.ColorIndex==1).All(b=>b.Pos.X<683)
            && At(NightTrain,10).Bullets.Any(b=>b.ColorIndex==1 && b.Pos.X>683),NightTrain);
        Require(At(UmbrellaFlash,17).Bullets.All(b=>b.Velocity==System.Drawing.PointF.Empty)
            && At(UmbrellaFlash,17).Beams.All(b=>b.WidthAt(0)>0)
            && At(UmbrellaFlash,256).Beams.Any(b=>b.WidthAt(0)>0),UmbrellaFlash);
        Require(At(FlawlessVajra,3).Beams.Count==2 && At(FlawlessVajra,18).Beams.Count==4
            && At(FlawlessVajra,85).Beams.Select(b=>b.Origin).Distinct().Count()==2,FlawlessVajra);
        Require(At(Superhuman,36).Beams.Count>8 && At(Superhuman,41).Bullets.Any(b=>b.PositionAt!=null)
            && At(Superhuman,204).Bullets.Any(b=>b.PositionAt!=null),Superhuman);
        Require(At(HeianDream,2).Beams.Count==6 && At(HeianDream,14).Bullets.Any(b=>b.PositionAt!=null)
            && At(HeianDream,188).Beams.Count==7 && At(HeianDream,404).Beams.Count==13 && At(HeianDream,680).Beams.Count(b=>b.WidthAt(0)>0)==13,HeianDream);
        Require(At(Yorimasa,17).Beams.Any(b=>b.Origin.Y==0) && At(Yorimasa,24).Bullets.Any(b=>b.Style==Rice)
            && At(Yorimasa,515).Beams.Where(b=>b.Origin.Y==0).Select(b=>b.Ink).Distinct().Count()==2,Yorimasa);
        Console.WriteLine("22 middle-deck phase checks passed");
    }
}
