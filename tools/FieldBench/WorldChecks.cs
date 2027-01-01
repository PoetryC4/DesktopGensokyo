using System.Numerics;
using static WaveKind;

static partial class EncounterChecks
{
    // Pin the order, source and target of an attack, independent of how
    // bright the renderer makes it. All samples refer to local beats.
    static void CheckWorlds()
    {
        Check(NightRaid.Others.Parts.Length==15 && NightRaid.Marathon.Parts.Length==24);
        Check(NightRaid.Tours.Select(t=>t.Parts.Length).SequenceEqual(new[]{9,4,4,4,3}));
        Check(NightRaid.Tours.SelectMany(g=>g.Parts).SequenceEqual(NightRaid.Acts));
        foreach(var tour in NightRaid.Tours)
        {
            Check(tour.Aliases.All(s=>NightRaid.Find(s)==tour));
            Check(tour.Parts.All(p=>NightRaid.World(p.Kind)==NightRaid.World(tour.Parts[0].Kind)));
        }
        static bool Near(Vector2 a,Vector2 b)=>Vector2.DistanceSquared(a,b)<.01f;
        static StageMark Mark(PlayField f,Emblem shape)=>f.StageMarks.Single(m=>m.Shape==shape);
        static int Live(PlayField f,Stroke s)=>f.Beams.Where((b,i)=>f.Materials[i]==s && b.WidthAt(0)>0).Count();
        static Vector2 Tip(PlayBeam b)=>b.Origin+b.Axis*b.Length;

        // Body pixels stay readable beside a fixed-size visitor at high DPI.
        // Preserve the full arena scaling of beasts and the falling weapons.
        var sample=NightRaid.Find("米塔恩")!.Card();
        foreach(var (w,h) in new[]{(1280,720),(1920,1080),(3840,2160)})
        {
            var scene=new PlayField(w,h,sample,Team,Seed);
            var pose=new NightPose(0,false,false,1.18f,0);
            float original=Math.Clamp(2*scene.PixelScale*pose.Size,1,6);
            foreach(var beast in new[]{MobKind.Bayle,MobKind.Placidusax,MobKind.Frost,MobKind.Maw,MobKind.Wolf})
                Check(scene.NightUnit(beast,pose)==original);
            Check(scene.NightUnit(MobKind.Harmony,pose with {Pose=17})==original);
            foreach(var (kind,body) in new[]{(MobKind.Clea,76),(MobKind.Simon,75),(MobKind.Silk,105),
                (MobKind.Dia,95),(MobKind.Carmelita,92),(MobKind.Moyuan,85),(MobKind.Radahn,92),
                (MobKind.Firewheel,86),(MobKind.Yuding,81),(MobKind.Snowblade,90)})
            {
                float u=scene.NightUnit(kind,pose);
                Check(u<=original && u*body is >=150 and <=190);
                Check(u==scene.NightUnit(kind,pose with { Left=true, Charging=true }));
            }
        }

        var dragon=Solo(Bayle,Team);
        Check(At(dragon,0).Mobs.Single().Pos.X<0);
        Check(At(dragon,123).StageMarks.Count(m=>m.Shape==Emblem.Brand)==1);
        Check(Live(dragon,Stroke.Flame)==1);
        var cross=At(dragon,170).StageMarks.Where(m=>m.Shape==Emblem.Brand).ToArray();
        Check(cross.Length==2 && Live(dragon,Stroke.Flame)==1);
        var ray=dragon.Beams.Single();
        Check(ray.Length>H*.55f && MathF.Abs(ray.Axis.X)<.13f);
        Check(Near(Tip(ray),cross[1].Q));
        Check(At(dragon,179).Beams.All(b=>b.WidthAt(0)==0));
        var ignition=At(dragon,180).Pulses.Single(x=>x.Tick==dragon.Tick && x.Size==212).At;
        foreach(var path in cross)
            Check(PlayField.ClosestSquared(path.P-ignition,path.Q-ignition)<.01f);
        Check(Live(dragon,Stroke.Flame)==4 && dragon.Bullets.Any(x=>x.Style==Shot.RedBolt));

        var ruin=Solo(Placidusax,Team);
        Check(At(ruin,19).Mobs.Count==0 && Live(ruin,Stroke.Thunder)==3);
        Check(At(ruin,112).Materials.Count(s=>s==Stroke.Solar)==2 && Live(ruin,Stroke.Solar)==1);
        foreach(int t in new[]{119,141,187,214})
        {
            var rays=At(ruin,t).Beams.Where((b,i)=>ruin.Materials[i]==Stroke.Solar).ToArray();
            Check(rays.Length==2 && Live(ruin,Stroke.Solar)==2);
            var body=ruin.Mobs.Single().Pos;
            for(int i=0;i<2;i++)Check(Near(rays[i].Origin,ruin.RuinHead(body,i==0?-1:1,t)));
            Check(t<214 || Near(Tip(rays[0]),Tip(rays[1])));
        }

        var consort=Solo(Radahn,Team);
        Check(At(consort,101).StageMarks.Count(m=>m.Shape==Emblem.Orb)==8);
        var stones=At(consort,122).Bullets.Where(x=>x.Style==Shot.Large).ToArray();
        Check(stones.Length==8 && stones.Select(b=>b.TargetId).Distinct().Count()==1 && stones[0].TargetId>=0);
        var echoes=new HashSet<int>();
        for(int t=144;t<183;t++)
            foreach(var x in At(consort,t).Mobs.Where(m=>m.Kind==MobKind.RadahnEcho))
            {
                Check(x.Hp==0 && x.Radius>0);
                echoes.Add(x.Key);
            }
        Check(echoes.Count==4 && At(consort,184).Mobs.Single().Radius>0);
        Check(Live(At(consort,199),Stroke.Solar)==0 && Live(At(consort,202),Stroke.Solar)==15);

        var mother=Solo(Metyr,Team);
        Check(At(mother,7).Mobs.Single().Pos.Y<0);
        Check(At(mother,41).Beams.Single().WidthAt(0)==0);
        var fingerSweep=At(mother,42).Beams.Single();
        Check(fingerSweep.WidthAt(0)>0 && Tip(fingerSweep).X>W);
        Check(Tip(At(mother,79).Beams.Single()).X<0);
        static StageMark FirstStar(PlayField f)=>f.StageMarks.Single(m=>m.Shape==Emblem.Pocket && m.Angle==0);
        var pool=FirstStar(At(mother,108));
        var rising=FirstStar(At(mother,122));
        var lifted=FirstStar(At(mother,131));
        Check(Near(pool.P,pool.Q) && rising.P.Y<pool.Q.Y && lifted.P.Y<rising.P.Y);
        Check(At(mother,145).StageMarks.Count(m=>m.Shape==Emblem.Pocket)>=26);
        Check(Near(FirstStar(mother).P,lifted.P) && Live(mother,Stroke.Gravity)==0);
        var sight=mother.Beams.Single(b=>b.TargetId>=0);
        Check(sight.WidthAt(0)==0 && Live(At(mother,150),Stroke.Gravity)==0);
        Check(Live(At(mother,151),Stroke.Gravity)>0 && mother.Bullets.Any(b=>b.Style==Shot.GravityStone));
        var firing=At(mother,153).Beams.Single(b=>b.TargetId>=0);
        Check(firing.TargetId==sight.TargetId && firing.Origin==sight.Origin &&
            firing.Axis==sight.Axis && firing.WidthAt(0)>0 && Live(mother,Stroke.Gravity)>0);
        Check(At(mother,175).Beams.Count==0);
        static PlayBeam[] Jets(PlayField f)=>f.Beams.Where(b=>b.Length>2).ToArray();
        Check(Jets(At(mother,253)).Length==2 && Jets(mother).All(b=>b.WidthAt(0)==0));
        var pole=Mark(mother,Emblem.Abyss).P;
        var jetLaunch=Jets(At(mother,254))[0];
        Check(jetLaunch.WidthAt(0)>0 && mother.Bullets.Any(b=>b.Style==Shot.GravityStone && b.PositionAt!=null));
        foreach(int t in new[]{259,292,330,368,405})
        {
            var pair=Jets(At(mother,t));
            Check(pair.Length==2 && pair.All(b=>b.WidthAt(0)>0 && Near(b.Origin,pole) && b.Velocity<0));
            Check(Vector2.Dot(pair[0].Axis,pair[1].Axis)<-.9999f);
            if(t==330)Check(Vector2.Dot(jetLaunch.Axis,pair[0].Axis)<-.9999f);
            if(t==292 || t==368)Check(mother.StageMarks.Any(m=>m.Shape==Emblem.Ember));
        }
        Check(Jets(At(mother,406)).Length==0 && At(mother,433).Mobs.Single().Radius>0);

        var wheel=Solo(Firewheel,Team);
        Check(wheel.Palette.All(c=>(c>>8&255)>(c>>16&255) && (c>>8&255)>(c&255)));
        Check(At(wheel,69).Mobs.Single().Night?.Pose==4 && At(wheel,73).Mobs.Single().Night?.Pose==5);
        Check(At(wheel,82).Bullets.Any(b=>b.Style==Shot.WispFire));
        var large=wheel.WheelAxes(true);
        var small=wheel.WheelAxes(false);
        Check(large.X>1.7f*small.X && large.Y>1.6f*small.Y);
        foreach(int start in new[]{86,135,238,287})
        {
            if(start==238)
            {
                Check(At(wheel,185).Bullets.Count(x=>x.PositionAt!=null)==36);
                Check(At(wheel,206).StageMarks.Count(m=>m.Shape==Emblem.Ember)>=6);
            }
            bool outer=start is 86 or 238;
            var axes=outer?large:small;
            float Distance(Vector2 point)=>((point-wheel.WheelHub)/axes).Length();
            var high=Mark(At(wheel,start+10),Emblem.Ring);
            var hold=Mark(At(wheel,start+26),Emblem.Ring);
            var falling=Mark(At(wheel,start+30),Emblem.Ring);
            Check(Near(high.P,hold.P) && high.P.Y<falling.P.Y && falling.P.Y<wheel.WheelHub.Y);
            Check(MathF.Abs(high.Q.X-axes.X)<.1f && Live(wheel,Stroke.Flame)==0);
            for(int j=31;j<47;j++)
            {
                At(wheel,start+j);
                Check(Live(wheel,Stroke.Flame)==48 && wheel.StageMarks.All(m=>m.Shape!=Emblem.Ring));
                Check(wheel.Bullets.Count>100 && wheel.Bullets.All(b=>b.Live(0) && (Distance(b.Pos)>1)==outer));
                Check(outer?wheel.Bullets.Any(b=>Distance(b.Pos)>1.5f):wheel.Bullets.Any(b=>Distance(b.Pos)<.1f));
            }
            Check(At(wheel,start+47).Beams.Count==0 && wheel.Bullets.Count==0);
        }

        // Two green cuts, first below and then above the white seam.
        var jade=Solo(Yuding,Team);
        Check(At(jade,0).Mobs.Single().Pos.X>W);
        Check(At(jade,27).Beams.Single().WidthAt(0)==0);
        Check(At(jade,32).Beams.Single().WidthAt(0)>10);
        Check(At(jade,72).Beams.Single().Velocity>0 &&
            jade.Bullets.Any(b=>b.Style==Shot.JadeArc));
        foreach(int turn in new[]{0,193})
        {
            var plane=At(jade,turn+115).Beams.Single();
            Check(plane.Instant && plane.WidthAt(0)==0 && MathF.Abs(plane.WidthAt(1)-H*.24f)<.01f);
            Vector2 safe=new(.5f*W,(turn==0?.24f:.76f)*H);
            Vector2 danger=new(.5f*W,(turn==0?.91f:.09f)*H);
            Check(float.IsPositiveInfinity(plane.Clearance(danger,danger,0)));
            for(int i=116;i<=120;i++)
            {
                plane=At(jade,turn+i).Beams.Single();
                Check(plane.WidthAt(121-i)==0 && plane.WidthAt(120-i)==plane.WidthAt(0));
                Check(MathF.Abs(plane.Length-W)<.1f && plane.Clearance(danger,danger,0)<0 &&
                    plane.Clearance(safe,safe,0)>100 && MathF.Abs(plane.WidthAt(0)-H*.24f)<.01f);
            }
            Check(At(jade,turn+121).Beams.Count==0 && jade.Bullets.Any(b=>b.Style==Shot.JadeArc));
            var warning=At(jade,turn+127).Beams.Single();
            var surge=At(jade,turn+138).Beams.Single();
            Check(warning.TargetId>=0 && warning.WidthAt(0)==0 && surge.WidthAt(0)>0 &&
                surge.TargetId==warning.TargetId && Near(Tip(warning),Tip(surge)));
            Check(At(jade,turn+157).Beams.Single().Axis.Y>.99f);
        }

        var fist=Solo(Moyuan,Team);
        Check(At(fist,119).Mobs.Single().Night?.Pose==4);
        int previous=0;
        foreach(int t in new[]{135,153,171})
        {
            int count=At(fist,t).StageMarks.Count(m=>m.Shape==Emblem.Column);
            Check(count>previous && count==Live(fist,Stroke.Dragon));
            previous=count;
        }
        foreach(int t in new[]{219,242})
        {
            var pillar=Mark(At(fist,t),Emblem.Column);
            var sweep=fist.Beams.Single(b=>b.WidthAt(0)>0);
            Check(Near(pillar.P,fist.Mobs.Single().Pos) && Near(Tip(sweep),pillar.Q));
            Check(sweep.Velocity*(t==219?1:-1)>0);
        }

        var snow=Solo(Snowblade,Team);
        Check(At(snow,25).SnowRadius==0);
        foreach(int t in new[]{60,183})
        {
            var sphere=Mark(At(snow,t),Emblem.Snow);
            Check(Near(snow.SnowCenter,sphere.P) && MathF.Abs(snow.SnowRadius-sphere.Size)<.01f);
            Check(snow.InBlizzard(sphere.P) && !snow.InBlizzard(sphere.P+Vector2.UnitX*(sphere.Size+1)));
            Check(!snow.InBlizzard(Vector2.Zero));
            Check(Near(At(snow,t+6).SnowCenter,sphere.P));
        }
        Check(At(snow,137+101).Mobs.Single().Pos.Y<H*.28f);
        Check(At(snow,239).Mobs.Single().Delta.Length()<H*.073f);
        Check(At(snow,241).SnowRadius==0 && !snow.InBlizzard(snow.SnowCenter));
        Check(Live(At(snow,278),Stroke.Frost)==72);

        var lamp=Solo(Lampmaster,Team);
        Check(At(lamp,127).Mobs.Count(m=>m.Kind==MobKind.Brazier)==4);
        for(int j=0;j<4;j++)
        {
            int burst=142+j*33;
            Check(At(lamp,burst-1).Mobs.Count(m=>m.Kind==MobKind.Brazier && m.Night?.Pose==1)==4-j);
            Check(Mark(At(lamp,burst),Emblem.Lamp).Step==0);
            Check(lamp.Mobs.Count(m=>m.Kind==MobKind.Brazier && m.Night?.Pose==1)==3-j);
            Check(Live(At(lamp,burst+14),Stroke.Comet)==0 && Live(At(lamp,burst+15),Stroke.Comet)==1);
            Check(lamp.Beams.Single().TargetId>=0);
        }
        Check(At(lamp,285).StageMarks.All(m=>m.Shape!=Emblem.Eclipse));

        var anchor=Solo(Clea,Team);
        var still=At(anchor,18).Mobs.Single(x=>x.Kind==MobKind.Clea).Pos;
        for(int tick=19;tick<anchor.CurrentWave.Beats;tick++)
            Check(At(anchor,tick).Mobs.Single(x=>x.Kind==MobKind.Clea).Pos==still);
        var atelier=Solo(Clea,Team);
        var lancer=At(atelier,46).Mobs.Single(x=>x.Kind==MobKind.Nevron);
        Check(lancer.Hp==0 && lancer.Radius>0 && lancer.Night?.Pose==1);
        var first=At(atelier,84).Mobs.Single(x=>x.Kind==MobKind.Nevron).Pos;
        Check(At(atelier,103).Mobs.Single(x=>x.Kind==MobKind.Nevron).Pos.Y<first.Y-H*.23f);
        Check(Near(At(atelier,114).Mobs.Single(x=>x.Kind==MobKind.Nevron).Pos,first));
        foreach(int t in new[]{162,188,214})
            Check(At(atelier,t).Mobs.Any(x=>x.Kind==MobKind.Nevron && x.Night?.Pose==5));
        foreach(int t in new[]{268,312})
            Check(At(atelier,t).Mobs.Count(x=>x.Kind==MobKind.Nevron && x.Delta.X*(t==268?1:-1)>0)>=6);

        var sword=Solo(Simon,Team);
        int[] begins=[35,94,166,224,282,332];
        int[][] expected=[[5,6,4],[5,6,7,4],[5,6,4],[5,6,7],[5,7],[5]];
        int[][] offsets=[[0,5,14],[0,4,10,14],[0,5,14],[0,5,9],[0,9],[0]];
        for(int group=0;group<expected.Length;group++)
        {
            var order=expected[group];
            int launch=begins[group]+(group==5?23:14);
            var cues=At(sword,launch-1).StageMarks.Where(m=>m.Shape==Emblem.Crystal);
            Check(cues.Select(m=>m.Tint).SequenceEqual(order.Select(i=>sword.Palette[i])));
            Check(Live(sword,Stroke.Flash)==0);
            // Only white moves Simon's arm. The other blades replay the same
            // four-beat sweep while he holds his follow-through.
            var swing=new PlayBeam[4];
            (Vector2 Pos,int Pose,bool Left,Vector2 Grip,Vector2 Tip)? rest=null;
            int j=0;
            int end=group+1<begins.Length?begins[group+1]:sword.CurrentWave.Beats;
            for(int tick=launch;tick<end;tick++)
            {
                At(sword,tick);
                Check(sword.StageMarks.All(m=>m.Shape!=Emblem.Crystal));
                if(j+1<order.Length && tick==launch+offsets[group][j+1])j++;
                int k=tick-launch-offsets[group][j];
                bool cutting=k<4;
                Check(Live(sword,Stroke.Flash)==(cutting?1:0));
                if(!cutting)continue;
                var actor=sword.Mobs.Single();
                var pose=actor.Night!.Value;
                var blade=sword.Beams.Single(b=>b.WidthAt(0)>0);
                var swords=sword.StageMarks.Where(m=>m.Shape==Emblem.Greatsword);
                var visible=swords.Single(m=>m.Tint==blade.Ink);
                Check(actor.Kind==MobKind.Simon && blade.Ink==sword.Palette[order[j]]);
                Check(MathF.Abs(blade.Length-126*sword.NightUnit(actor.Kind,pose))<.01f);
                Check(Near(visible.P,blade.Origin) && Near(visible.Q,Tip(blade)));
                if(j==0)
                {
                    if(k>0)Check(!Near(Tip(swing[k-1]),Tip(blade)));
                    swing[k]=blade;
                    continue;
                }
                var white=swords.Single(m=>m.Tint==sword.Palette[5]);
                Check(MathF.Abs(Vector2.Distance(white.P,white.Q)-blade.Length)<.01f);
                rest??=(actor.Pos,pose.Pose,pose.Left,white.P,white.Q);
                Check(rest.Value==(actor.Pos,pose.Pose,pose.Left,white.P,white.Q));
                Check(blade.TargetId==swing[k].TargetId && Near(blade.Origin,swing[k].Origin) && Near(Tip(blade),Tip(swing[k])));
            }
        }
        var brush=Solo(Paintress,Team);
        var cuts=new List<(Vector2 From,Vector2 To)>();
        for(int i=0;i<3;i++)
        {
            var line=At(brush,42+30*i).Beams.Single();
            cuts.Add((line.Origin,Tip(line)));
        }
        Check(At(brush,248).StageMarks.Any(m=>m.Shape==Emblem.Root));
        for(int j=2;j>=0;j--)
        {
            var stroke=At(brush,284+(2-j)*14).Beams.Single(l=>l.WidthAt(0)>0 && l.Radius>=16*brush.PixelScale);
            Check(stroke.TargetId<0 && Near(Tip(stroke),cuts[j].From) && Near(stroke.Origin,cuts[j].To));
        }

        var loom=Solo(Silk,Team);
        Check(At(loom,20).Mobs.Count(x=>x.Kind==MobKind.Shuttle)==6);
        Check(At(loom,42).Mobs.Any(x=>x.Kind==MobKind.Shuttle && x.Delta.Y>0));
        Check(loom.Beams.Where(b=>b.WidthAt(0)>0).All(b=>b.Length<=87*loom.PixelScale));
        Check(At(loom,63).Mobs.Any(x=>x.Kind==MobKind.Shuttle && x.Delta.X!=0));
        Check(Live(At(loom,85),Stroke.Silk)==0 && Live(At(loom,86),Stroke.Silk)==11);
        Check(Live(At(loom,96),Stroke.Silk)==0);
        Check(At(loom,119).Mobs.Single(x=>x.Kind==MobKind.Silk).Radius>0);

        var tide=Solo(Dia,Team);
        Check(At(tide,84).StageMarks.Count(m=>m.Shape==Emblem.Ripples)==5 && Live(tide,Stroke.Tide)==0);
        Check(Live(At(tide,89),Stroke.Tide)==5 && tide.StageMarks.Count(m=>m.Shape==Emblem.Wave)==5);
        static float Spread(PlayField tide)
        {
            var bands=tide.Beams;
            Check(bands.Count==108);
            return Vector2.Distance(bands[0].Origin,bands[36].Origin);
        }
        Check(Spread(At(tide,108))>Spread(At(tide,126)));
        Check(At(tide,131).Bullets.Any(b=>b.Style==Shot.DewSpike));

        for(int t=162;t<=248;t++)Check(At(tide,t).Mobs.Single().Delta.Length()<W*.08f);
        var opera=Solo(Carmelita,Team);
        Check(At(opera,21).Mobs.Any(m=>m.Kind==MobKind.Chorus && m.Radius>0 && m.Hp==0));
        Check(At(opera,48).Bullets.Any(b=>b.Style==Shot.Cantabile));
        float Front(int beat)=>At(opera,beat).Beams.Where(r=>r.WidthAt(0)>0 && r.Origin.Y>=H-1).Max(r=>r.Origin.X);
        Check(Front(127)<Front(138));
        Check(At(opera,175).Mobs.Single().Night?.Pose is >=5 and <=7);
        Check(At(opera,229).Mobs.Any(m=>m.Kind==MobKind.Chorus && m.Hp==0));
        Check(Live(At(opera,315),Stroke.Song)>0);
    }
}
