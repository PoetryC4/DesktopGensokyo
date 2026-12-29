using System.Numerics;

static class LateMechanics
{
    static void Expect(bool condition,string what)
    {
        if(!condition) throw new Exception(what);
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
            var expected=new[]{16,34,47,52,65,70,78,83,88,96,101,106,109,114,119,124,127,132};
            var contacts=new List<int>();
            var seen=new HashSet<PlayBullet>();
            for(int i=0;i<=132;i++)
            {
                var stars=moon.Bullets.Where(b=>seen.Add(b) && b.Style==Shot.Star).ToArray();
                if(stars.Any())
                {
                    contacts.Add(i);
                    Expect(stars.Length==35 && stars.All(b=>b.Pos.Y<=60)==stars.All(b=>b.Velocity.Y>0),"mixed star rain");
                    Expect(moon.Bullets.Any(b=>b.Style==Shot.Moon && Math.Abs((stars[0].Velocity.Y>0?768-b.Pos.Y:b.Pos.Y)-b.Radius)<.1f),"moon not on opposite edge");
                }
                moon.Step();
            }
            Expect(contacts.SequenceEqual(expected),string.Join(',',contacts));
            var inferno=Cast(Figure.GrazeInferno);
            int freezes=0;
            while(inferno.Tick<PlayField.ClearTick)
            {
                freezes=Math.Max(freezes,inferno.Bullets.Count(b=>b.Touched!=0 && b.Velocity.X==0 && b.Velocity.Y==0));
                inferno.Step();
            }
            Expect(freezes>0,"no graze freezes");
            var heads=Cast(Figure.NinthHead);
            for(int i=0;i<10;i++)heads.Step();
            Expect(heads.Beams.Count==54 && heads.Beams.Select(r=>r.Origin).Distinct().Count()==9,"heads and beams");
            Expect(heads.Beams.All(b=>b.WidthAt(0)==0),"missing warning");
            var echo=Cast(Figure.ChargedYahoo);
            for(int age=1;age<=25;age++)
            {
                var disk=echo.EchoDisk(0,age);
                Expect(echo.Bullets.All(b=>Vector2.Distance(b.Pos,disk.Center)<=disk.Radius+.01f),"sound field escape");
                echo.Step();
            }
            Console.WriteLine($"LateMechanics {owner} OK, graze freezes {freezes}");
        }
    }
}
