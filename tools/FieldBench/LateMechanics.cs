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
            var seen=new HashSet<PlayBullet>();
            var contacts=new List<int>();
            var launches=new List<int>();
            while(moon.Tick<moon.ClearTick)
            {
                int t=moon.Tick-PlayField.Release;
                var fresh=moon.Bullets.Where(seen.Add).ToArray();
                if(fresh.Any(b=>b.Style==Shot.Moon)) launches.Add(t);
                var stars=fresh.Where(b=>b.Style==Shot.Star).ToArray();
                if(stars.Length>0)
                {
                    contacts.Add(t);
                    bool down=stars[0].Velocity.Y>0;
                    Expect(stars.Length==35 && stars.All(b=>
                        down ? b.Pos.Y<60 && b.Velocity.Y>0 : b.Pos.Y>708 && b.Velocity.Y<0),"mixed star rain");
                    Expect(moon.Bullets.Any(b=>b.Style==Shot.Moon &&
                        Math.Abs((down?768-b.Pos.Y:b.Pos.Y)-b.Radius)<.1f),"moon not on opposite edge");
                }
                moon.Step();
            }
            Expect(launches.SequenceEqual(new[]{0,90,180,270}),"four staggered moons");
            var impacts=new List<int>();
            foreach(int launch in launches)
                for(int tick=launch+24;tick<395;tick+=25) impacts.Add(tick);
            Expect(contacts.SequenceEqual(impacts.Order()),"missing moon impact: "+string.Join(',',contacts));

            var inferno=Cast(Figure.GrazeInferno);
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
                var fresh=echo.Bullets.Where(seen.Add).Where(b=>b.TargetId!=-1).ToArray();
                if(fresh.Length>0)
                {
                    bursts.Add(t);
                    bool upper=bursts.Count%2==1;
                    Expect(fresh.All(b=>upper?b.Pos.Y<210:b.Pos.Y>558),"wrong echo exit");
                }
                if(t<echo.AttackTicks && t%66<42)
                {
                    var disk=echo.EchoDisk(t/66,t%66+1);
                    Expect(echo.Bullets.Where(b=>b.TargetId==-1).All(b=>
                        Vector2.Distance(b.Pos,disk.Center)<=disk.Radius+.01f),"sound field escape");
                }
                echo.Step();
            }
            Expect(bursts.SequenceEqual(new[]{42,108,174,240}),"incomplete echo sequence");
            Console.WriteLine($"LateMechanics {owner} OK, impacts {contacts.Count}, graze freezes {freezes}, pulses {pulses}, bursts {bursts.Count}");
        }
    }
}
