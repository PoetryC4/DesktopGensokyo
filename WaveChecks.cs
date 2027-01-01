using System.Drawing.Imaging;
using System.Text.Json;

sealed partial class Colony
{
    sealed class FixedEventDraw(int value):Random
    {
        public override int Next(int maxValue)=>value;
    }

    // Use the real console, stage and return-to-desktop path, on the solo
    // fixture. A trial may not spend the visitor, change the schedule or
    // implicitly enable random encounters.
    void CheckEncounters(Action<bool,string> check,bool samples)
    {
        var visitor=pets.Single();
        var b=visitor.Bounds;
        var saved=(lastRound,trialReport,nextSpell,spellCount,previousCaster);
        check(Execute("play wave list").Contains("太田飞行阵") &&
            Execute("play stage list").Contains("红魔馆") &&
            CommandHints.Find("play wave ",10).Items.Length==WaveRoute.Waves.Length+1 &&
            CommandHints.Find("玩闹 连战 ",6).Items.Length==WaveRoute.Stages.Length+1,
            "wave and chapter completions share the live catalogue");
        check(new[]{"红蓝星链","太田飞行阵","太行飞行阵","ota","chains"}.All(alias=>
            WaveRoute.Find(false,alias)?.Parts[0].Kind==WaveKind.Ota) &&
            WaveRoute.Find(false,"妖精星环阵")?.Parts[0].Kind==WaveKind.StarRings &&
            WaveRoute.Find(true,"绀五")!.Parts.Select(p=>p.Kind).SequenceEqual(
                new[]{WaveKind.Sunflowers,WaveKind.Crossfire,WaveKind.Ota,WaveKind.StarRings}),
            "Ota chains precede the counterfire fairies in stage five");
        Execute("play wave 太行飞行阵");
        var prior=spell;
        Execute("play wave 未知");
        check(prior!=null && prior==spell && prior.Field.CurrentWave.Kind==WaveKind.Ota,"unknown title preserves the current wave");
        Execute("play wave 流星雨");
        var rain=spell!;
        check(prior!.IsDisposed && rain.Field.IsWave && !playEnabled &&
            rain.Field.Runners.Single().Id==visitor.Id && rain.Field.CasterId==-1,"all guests dodge, no caster");
        AdvanceSpell(14);
        check(rain.Field.Mobs.Count==0 && rain.Field.Volley.Count==0 &&
            rain.Field.Bullets.Any(x=>x.TargetId==visitor.Id) && Execute("play status").Contains("流星雨"),
            "meteor columns plus delayed star locks without enemies");
        OpenVisitors(true);
        check(VisitorState().Caster==null && VisitorState().TrialActors is [0],"wave panel has no phantom actor");
        if(samples)
        {
            using var page=new Bitmap(visitorPanel!.Width,visitorPanel.Height);
            visitorPanel.DrawToBitmap(page,visitorPanel.ClientRectangle);
            page.Save("waves-panel.png",ImageFormat.Png);
        }
        visitorPanel!.Hide();
        Execute("play cancel");
        check(rain.IsDisposed && visitor.Visible && visitor.Bounds==b && visitor.CanStartSpell &&
            (lastRound,nextSpell,spellCount,previousCaster)==(saved.lastRound,saved.nextSpell,saved.spellCount,saved.previousCaster),
            "cancel encounter restores location and visit");
        var invitation=invited;
        foreach(var raid in NightRaid.Singles)
        {
            check(Roster.Find(raid.Name)<0 && !Roster.Ids.Any(i=>Roster.Names[i]==raid.Name) &&
                VisitorPanel.SearchGuests(raid.Name).Length==0 && VisitorPanel.SearchGuests(raid.Parts[0].Epithet).Length==0 &&
                raid.Card().Owner==-1 && !SpellBook.All.Any(c=>c.Figure==Figure.Encounter) &&
                Execute("summon "+raid.Name).Contains("只在弹幕战中作为敌人出现") && invitation==invited &&
                pets.Single()==visitor && spell==null,"enemy only, never a guest "+raid.Name);
        }
        check(Execute("play boss list").Contains("王三狼") && CommandHints.Find("play boss ",10).Items.Length==NightRaid.Menu.Length+1 &&
            CommandHints.Find("玩闹 夜袭 ",6).Items.Length==NightRaid.Menu.Length+1,"night catalogue, menu and completion");
        foreach(var (command,kind) in new[]{("不得其名",WaveKind.Nightlord),("不得其明",WaveKind.Nightlord),("布德奇冥",WaveKind.Nightlord),
            ("三连掀地板",WaveKind.Wolves),("温酒斩",WaveKind.Yuding),("玉鼎刀偶",WaveKind.Yuding),
            ("指母",WaveKind.Metyr),("虚幻小宇宙",WaveKind.Metyr),("黑夜之爵",WaveKind.Maw),("艾德雷",WaveKind.Maw),("神兵",WaveKind.Harmony),("哈耳摩尼亚",WaveKind.Harmony)})
            check(NightRaid.Find(command)?.Parts[0].Kind==kind && CommandHints.Find("play boss "+command,10+command.Length).Items.Length>0,
                "boss aliases and completion "+command);
        check(!Execute("play boss list 法环").Contains("格拉狄乌斯") && Execute("play boss list 法环").Contains("普拉顿桑克斯") &&
            Execute("玩闹 遭遇 名单 33").Contains("克莱雅") && CommandHints.Find("play boss list ",15).Items.Length==5,
            "filtered worlds and completion");
        foreach(var raid in NightRaid.Others.Parts)
        {
            var command="play boss "+raid.Aliases[0];
            Execute(command);
            check(spell is {Trial:true,Field.CasterId:-1} && spell.Field.CurrentWave==raid && !playEnabled &&
                spell.Field.Runners.Count==1 && CommandHints.Find(command,command.Length).Items.Length>0,
                "single world raid by alias "+raid.Name);
        }
        foreach(var (command,kind,beat) in new[]{
            ("三连掀地",WaveKind.Wolves,245),("温酒斩",WaveKind.Yuding,117),
            ("指母",WaveKind.Metyr,150),("黑洞",WaveKind.Metyr,272)})
        {
            Execute("play boss "+command);
            var active=spell!;
            AdvanceSpell((PlayField.Release+beat)*.1);
            check(active.Field.CurrentWave.Kind==kind && active.Field.LocalBeat==beat &&
                active.Field.Beams.Count>0 && !playEnabled && !visitor.Visible,"live encounter "+command);
            Execute("play cancel");
            check(active.IsDisposed && spell==null && visitor.Bounds==b && visitor.Visible &&
                visitor.CanStartSpell && invited==invitation,"restore during attack "+command);
        }
        Execute("play boss 星西蒙");
        OpenVisitors(true);
        static IEnumerable<Control> AllControls(Control host)
        {
            foreach(Control child in host.Controls)
            {
                yield return child;
                foreach(var nested in AllControls(child))yield return nested;
            }
        }
        var menus=AllControls(visitorPanel!).OfType<ComboBox>().ToArray();
        var shelf=menus.Single(x=>x.AccessibleName=="选择作品或道中分类");
        var choice=menus.Single(x=>x.AccessibleName=="选择道中、连续关卡或首领战");
        check(shelf.Text=="33号远征队" && choice.Text.Contains("西蒙") && choice.Items.Count==5,"selected raid and collection on play panel");
        foreach(var tour in NightRaid.Tours)
        {
            shelf.SelectedItem=NightRaid.World(tour.Parts[0].Kind);
            check(choice.Items.Count==tour.Parts.Length+1 && choice.Items.Cast<string>().Last().Contains("连战"),"campaign menu "+tour.Name);
        }
        shelf.SelectedItem="跨作品连战";
        check(choice.Items.Count==2 && choice.Text.Contains($"{NightRaid.Others.Parts.Length} 场") && !playEnabled && spell!.Field.CurrentWave.Kind==WaveKind.Simon,
            "choosing a different world does not interrupt trial");
        visitorPanel!.Hide();
        Execute("play boss 异界");
        var worlds=spell!;
        AdvanceSpell((PlayField.Release+NightRaid.Others.Parts[0].Beats+WaveRoute.Interval+10)*.1);
        check(worlds.Field.CurrentWave.Kind==WaveKind.Placidusax && worlds.Field.Card.Route==NightRaid.Others &&
            worlds.Field.CasterId==-1 && visitor.CanStartSpell,"worlds continue with same roster");
        Execute("play cancel");
        check(worlds.IsDisposed && !playEnabled && visitor.Visible && visitor.Bounds==b && invited==invitation,
            "worlds cancellation returns the same visitor");
        Execute("play boss 开天");
        var sky=spell!;
        AdvanceSpell(19);
        check(sky.Field.SkyCount==sky.Field.SkyNeed && sky.Field.SkyOpened && Execute("play status").Contains("布德奇冥"),
            "sky opens by charge in desktop trial");
        Execute("play boss 天降神兵");
        check(sky.IsDisposed && spell?.Field.CurrentWave.Kind==WaveKind.Harmony,"transition by attack name");
        Execute("play boss 风暴");
        check(spell?.Field.CurrentWave.Kind==WaveKind.Maw,"storm by attack name");
        Execute("play boss 灌篮");
        check(spell?.Field.CurrentWave.Kind==WaveKind.Dregs,"orb descent by attack name");
        Execute("play boss 红甲虫");
        check(spell?.Field.CurrentWave.Kind==WaveKind.Moth,"scarlet beetle by phase name");
        Execute("play boss wolf");
        var night=spell!;
        Execute("play boss 未知");
        check(night==spell && night.Field.IsNight && night.Field.CurrentWave.Kind==WaveKind.Wolves &&
            !playEnabled && VisitorState().Route==NightRaid.Singles[0],"unknown nightlord keeps current raid");
        AdvanceSpell(8);
        check(night.Field.Mobs.Count==3 && Execute("play status").Contains("分身火神冲刺"),"three wolves on the actual spell surface");
        Execute("玩闹 夜袭 全部");
        var marathon=spell!;
        check(night.IsDisposed && marathon.Field.Card.Route==NightRaid.Marathon,"replace single with night marathon");
        AdvanceSpell((PlayField.Release+NightRaid.Acts[0].Beats+WaveRoute.Interval+10)*.1);
        check(marathon.Field.Section==1 && VisitorState().Caster==null && VisitorState().TrialActors is [0] &&
            marathon.Field.CurrentWave.Kind==WaveKind.Maw,"night transition keeps visitors and has no caster");
        Execute("play cancel");
        check(marathon.IsDisposed && spell==null && visitor.Visible && visitor.Bounds==b && !playEnabled &&
            visitor.CanStartSpell && (nextSpell,spellCount,previousCaster)==(saved.nextSpell,saved.spellCount,saved.previousCaster),
            "night cancellation restores desktop and spell allowance");
        Execute("play boss 废弃物之王");
        AdvanceSpell(spell!.Field.Duration*.1);
        check(spell==null && trialReport!.Contains("反击成功") && visitor.CanStartSpell && invitation==invited && pets.Single()==visitor && visitor.Bounds==b,"night score and return without finale");
        foreach(var route in WaveRoute.Stages)
        {
            Execute("play stage "+route.Name);
            var show=spell!;
            AdvanceSpell(show.Field.Duration*.1);
            check(show.IsDisposed && show.Field.Section==route.Parts.Length-1 && spell is {Trial:true} &&
                spell.Field.Card.Figure==route.Finale && spell.Prelude?.Contains("完场")==true && !playEnabled,
                "complete route reaches single finale "+route.Name);
            ToggleSpells();
            check(spell==null && visitor.Visible && visitor.CanStartSpell && trialReport!.Contains(route.Name) &&
                trialReport.Split("上次试放 · ").Length==2 && trialReport.Contains("提前收场") &&
                VisitorState().LastRound==trialReport, "combined report has a single heading "+route.Name);
        }
        Execute("玩闹 连战 绀六");
        AdvanceSpell(3);
        Execute("play cancel");
        check(spell==null && visitor.Visible && !playEnabled && visitor.CanStartSpell,"no finale after cancelling a chapter");
        trialReport=saved.trialReport;
        WaveSamples(check,samples);
    }

    void CheckRandomEncounters(Action<bool,string> check)
    {
        int[] starts=pets.Select(p=>p.Id).ToArray();
        foreach(int roll in new[]{70,89,90,94,95,99})
        {
            modeDraw=new FixedEventDraw(roll);
            Execute("play start");
            TrySpell();
            var wave=spell ?? throw new Exception("automatic encounter did not open");
            check(!wave.Trial && wave.Field.IsWave && wave.Field.Runners.Count==starts.Length &&
                waveCount==1 && spellCount==0 && wave.Field.IsNight==(roll is >=90 and <95) && (wave.Field.Card.Route!.Finale!=null)==(roll>=95),
                "automatic encounter boundary "+roll);
            if(roll==95)
            {
                AdvanceSpell(wave.Field.Duration*.1);
                check(spell is {Trial:false,Field.IsWave:false} && spellCount==1 &&
                    spell.Field.Card.Figure==wave.Field.Card.Route!.Finale && spell.Prelude!=null,"automatic chapter reaches boss");
            }
            Execute("play stop");
            if(roll==95)check(lastRound!.Split("上局 · ").Length==2 && lastRound.Contains("完场") &&
                lastRound.Contains("提前收场"),"automatic chapter has one heading for both parts");
            check(spell==null && !playEnabled && pets.All(p=>p.Visible && !p.HasCastThisVisit) &&
                pets.Select(p=>p.Id).SequenceEqual(starts),"no visitor slot or cast spent by mobs");
        }
        modeDraw=new FixedEventDraw(0);
    }

    static void WaveSamples(Action<bool,string> check,bool samples)
    {
        using var canvas=new Bitmap(1152,684,PixelFormat.Format32bppPArgb);
        using var g=Graphics.FromImage(canvas);
        var index=new List<object>();
        foreach(var route in WaveRoute.Singles.Concat(NightRaid.Singles))
        {
            int[] cast=route.Parts[0].Kind switch
            {
                WaveKind.Books or WaveKind.Lasers=>[0,1,6,7,18],
                WaveKind.StarRings=>[0,4,7,8,18],
                WaveKind.Meteor=>[0,1,7,8,88],
                WaveKind.Crossing=>[0,1,7,8,21],
                _=>[0,1,7,8,18]
            };
            var field=new PlayField(1152,684,route.Card(),cast,121);
            int[] frames=field.CurrentWave.Kind switch
            {
                WaveKind.Wolves=>[45,92,223,244,276,309],
                WaveKind.Maw=>[18,80,114,153,227,284],
                WaveKind.Moth=>[35,54,102,143,193,280],
                WaveKind.Charger=>[13,26,93,194,223,239],
                WaveKind.Scales=>[17,60,82,93,108,152],
                WaveKind.Frost=>[17,46,91,130,172,249],
                WaveKind.Nightlord=>[16,94,163,194,218,246],
                WaveKind.Harmony=>[39,64,91,156,164,404],
                WaveKind.Dregs=>[18,36,53,329,342,357],
                WaveKind.Bayle=>[42,75,123,170,185,249],
                WaveKind.Placidusax=>[39,61,122,152,183,211],
                WaveKind.Radahn=>[45,102,126,164,187,204],
                WaveKind.Metyr=>[55,120,149,163,278,322],
                WaveKind.Firewheel=>[34,104,120,155,173,225],
                WaveKind.Moyuan=>[38,115,153,174,223,246],
                WaveKind.Snowblade=>[44,55,105,164,216,278],
                WaveKind.Yuding=>[32,72,109,117,157,310],
                WaveKind.Lampmaster=>[47,88,132,146,224,287],
                WaveKind.Clea=>[46,92,113,161,221,283],
                WaveKind.Simon=>[54,102,113,119,124,356],
                WaveKind.Paintress=>[46,78,163,254,299,315],
                WaveKind.Silk=>[23,58,91,121,185,252],
                WaveKind.Dia=>[39,88,119,171,202,292],
                WaveKind.Carmelita=>[38,75,133,177,213,282],
                WaveKind.Fur=>[12,26,55,70,103,124],
                WaveKind.Books=>[10,19,31,51,72,95],
                WaveKind.Lasers=>[17,43,65,128,167,213],
                WaveKind.Sunflowers=>[17,41,84,103,150,180],
                WaveKind.Crossfire=>[16,23,47,115,152,180],
                WaveKind.Ota=>[29,34,99,103,127,153],
                WaveKind.StarRings=>[22,49,90,119,166,212],
                WaveKind.Revenge=>[18,65,119,195,211,230],
                WaveKind.Crossing=>[19,38,65,107,154,172],
                _=>[36,82,116,165,223,279]
            };
            var prefix=route.IsNight?"boss":"wave";
            int peak=0;
            while(!field.Done)
            {
                field.Step();
                peak=Math.Max(peak,field.Bullets.Count);
                bool selected=frames.Contains(field.LocalBeat);
                int coda=field.Tick-field.CodaTick;
                bool after=coda>=0 && coda<field.ExtraBeats;
                if(field.Tick!=19 && !(field.IsNight && field.LocalBeat==route.Beats+4) && !selected && field.Tick!=field.ResultTick+10 && !after)continue;
                g.Clear(Color.FromArgb(36,40,64));
                SpellStage.DrawRound(g,field,canvas.Size);
                if(samples && after && coda==13)
                    canvas.Save($"curtain-{field.CurrentWave.Kind}.png",ImageFormat.Png);
                if(samples && selected)
                    canvas.Save($"{prefix}-{field.CurrentWave.Kind}-{field.LocalBeat}.png",ImageFormat.Png);
            }
            check(field.Bullets.Count+field.Beams.Count+field.Volley.Count+field.Mobs.Count==0 &&
                field.CasterResult==RoundMood.None && peak>0,"wave preview, score and clear "+route.Name+" peak="+peak);
            if(field.IsNight)
            {
                check(field.NightLast!=null && field.NightTotal>0 && field.Defeated==0,"night response "+route.Name);
                continue;
            }
            index.Add(new{route.Name,route.Place,route.Parts[0].Hint,route.Beats,Key=field.CurrentWave.Kind.ToString(),Frames=frames,peak,field.Defeated});
        }
        if(samples)File.WriteAllText("waves.json",JsonSerializer.Serialize(index));
    }
}
