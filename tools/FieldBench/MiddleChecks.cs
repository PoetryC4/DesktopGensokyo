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
        Require(!At(ShrineRitual,23).Bullets.Any(b=>b.TargetId>=0) &&
            At(ShrineRitual,24).Bullets.Where(b=>b.TargetId>=0).Select(b=>b.TargetId).Distinct().Count()==3,ShrineRitual);
        Require(At(RainFrog,8).Bullets.All(b=>b.Style==Small) && At(RainFrog,25).Bullets.Any(b=>b.Style==Rice),RainFrog);
        Require(At(MiasmaFever,2).Bullets[0].ColorIndex!=At(MiasmaFever,63).Bullets.Last(b=>b.PositionAt!=null).ColorIndex,MiasmaFever);
        Require(At(ShiroAsh,0).Bullets.Count==1 && At(ShiroAsh,4).Bullets.Count(b=>b.Style==Bubble)==6
            && At(ShiroAsh,43).Bullets.Any(b=>b.Style==Blossom && b.ColorIndex==2)
            && At(ShiroAsh,58).Bullets.Any(b=>b.Style==Small) && At(ShiroAsh,178).Bullets.Count>0,ShiroAsh);
        Require(!At(AncientNeedles,6).Bullets.Any(b=>b.Style==Needle) && At(AncientNeedles,9).Bullets.Any(b=>b.Style==Needle),AncientNeedles);
        var front=At(RunawayFusion,5).Bullets;
        Require(front.Count==10 && front.All(b=>b.Style==SunOrb && b.Radius>=125) &&
            At(RunawayFusion,23).Bullets.Any(b=>b.Style==Small),RunawayFusion);
        Require(At(UnconsciousGene,24).Bullets.Any(b=>b.Velocity!=System.Drawing.PointF.Empty),UnconsciousGene);
        var rose=At(SubterraneanRose,12);
        var hub=new Vector2(rose.Caster.X,rose.Caster.Y);
        float r=Vector2.Distance(rose.Bullets[0].Pos,hub);
        Require(rose.Bullets.Count(b=>b.Style==Rosette)==7 && rose.Bullets.Count(b=>b.Style==Small)==64 &&
            rose.Bullets.All(b=>Math.Abs(r-Vector2.Distance(b.Pos,hub))<.1f),SubterraneanRose);
        var faster=At(SubterraneanRose,205);
        Require(faster.Bullets.Count(b=>b.Style==Small)==48 && faster.Bullets.Count(b=>b.Style==Rosette)==5 &&
            Vector2.Distance(faster.Bullets[0].Pos,hub)>r/13*1.45f,SubterraneanRose);
        Require(At(SubterraneanRose,380).Bullets.Count(b=>b.Style==Rosette)==32,SubterraneanRose);
        var rows=At(SubterraneanRose,581).Bullets.Where(b=>b.Style==Rosette).ToArray();
        Require(rows.Length==16 && rows.Count(b=>b.ColorIndex==3)==8 &&
            Vector2.Dot(Vector2.Normalize(rows[0].Pos-hub),Vector2.Normalize(rows[8].Pos-hub))>.9999f,SubterraneanRose);
        var outside=At(SubterraneanRose,39);
        var travelling=outside.Bullets.First(b=>b.Style==Rosette);
        Require(travelling.Pos.Y<0,SubterraneanRose);
        for(int i=0;i<9;i++) outside.Step();
        Require(outside.Bullets.Contains(travelling) && travelling.Pos.Y>0,SubterraneanRose);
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
        // Test the snapshots against actual guest positions before this beat,
        // rather than assuming that assigning a TargetId is enough to aim.
        CheckAim(ShrineRitual,24,27,64);
        CheckAim(NightTrain,0,3,15);
        Require(At(HarvestPromise,30).Caster.X<At(HarvestPromise,20).Caster.X,HarvestPromise);
        Require(At(UnconsciousGene,28).Caster.X<370 && At(UnconsciousGene,112).Caster.X>990,UnconsciousGene);
        Require(At(Superhuman,8).Caster.X>1000 && At(Superhuman,41).Caster.X<360,Superhuman);
        Console.WriteLine("22 middle-deck phase checks passed");

        static void CheckAim(Figure spell,int first,int repeat,int next)
        {
            var f=At(spell,first-1);
            var saved=new Dictionary<int,Vector2>();
            for(int t=first;t<=next;t++)
            {
                var before=f.Runners.ToDictionary(r=>r.Id,r=>r.Pos);
                var old=f.Bullets.ToHashSet();
                f.Step();
                var fresh=f.Bullets.Where(b=>!old.Contains(b)).ToArray();
                var aimed=fresh.Where(b=>b.TargetId>=0).GroupBy(b=>b.TargetId).ToArray();
                Require(f.Beams.All(b=>b.TargetId<0),spell);
                if(t!=first && t!=repeat && t!=next)
                {
                    if(spell==ShrineRitual || t>repeat) Require(aimed.Length==0,spell);
                    continue;
                }
                Require(aimed.Length==3,spell);
                if(t==next) Require(aimed.Any(g=>!saved.ContainsKey(g.Key)),spell);
                foreach(var g in aimed)
                {
                    if(t==first) saved[g.Key]=before[g.Key];
                    if(t==repeat) Require(saved.ContainsKey(g.Key),spell);
                    var goal=t==repeat?saved[g.Key]:before[g.Key];
                    var aim=Vector2.Normalize(goal-new Vector2(f.Caster.X,f.Caster.Y));
                    Require(g.Count()==(spell==NightTrain?16:14),spell);
                    Require(g.All(b=>spell==NightTrain?b.Style==Rice:b.Style is Bubble or Small),spell);
                    Require(g.Any(b=>Vector2.Dot(aim,Vector2.Normalize(new(b.Velocity.X,b.Velocity.Y)))>.99999f),spell);
                }
            }
        }
    }
}
