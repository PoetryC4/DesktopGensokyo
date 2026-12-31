sealed partial class Colony
{
    Random modeDraw=new();
    int waveCount;
    string? priorWave;

    string WaveCommand(string[] tokens,bool stage,bool night=false)
    {
        var rows=night?NightRaid.Menu:stage?WaveRoute.Stages:WaveRoute.Singles;
        if(tokens.Length==2 || tokens[2] is "list" or "名单")
        {
            if(night)return "黑夜君临 · play boss 开天  /  play boss all 全部连战\n"+
                string.Join("\n",NightRaid.Singles.Select(r=>NightRaid.Caption(r)+"（"+r.Aliases[0]+"）　"+r.Place+"　"+r.Aliases[^1]));
            var intro=stage?"连续道中 · play stage 红魔馆":"道中遭遇 · play wave 流星雨";
            return intro+"\n"+string.Join("\n",rows.Select(r=>r.Name+"　"+(stage?r.Hint+" → "+
                Roster.Names[SpellBook.All.Single(c=>c.Figure==r.Finale).Owner]:r.Parts[0].Hint)));
        }
        var query=string.Concat(tokens.Skip(2));
        var route=night?NightRaid.Find(query):WaveRoute.Find(stage,query);
        if(night && route==null)return "找不到夜袭，请输入 play boss list。";
        if(route==null)return stage?"找不到章节，请输入 play stage list。":"找不到阵法，请输入 play wave list。";
        if(!timer.Enabled)return "桌面已隐藏，输入 show 恢复后再试放。";
        if(spell is {Trial:false})return "正在自动玩闹，等本局结束或输入 play stop。";
        if(pets.Any(p=>p.Held))return "请先松开手中的角色。";
        var party=pets.Where(p=>!p.F.HiddenCue && !p.Leaving && (p.Visible || pausedWindows.Contains(p)))
            .GroupBy(p=>p.ScreenArea)
            .Where(g=>g.Key is {Width:>=640,Height:>=420})
            .OrderByDescending(g=>g.Count()).ThenByDescending(g=>g.Key==Screen.PrimaryScreen!.WorkingArea)
            .FirstOrDefault();
        if(party==null)return "等一位来客在至少 640 × 420 的工作区落脚后再试。";
        var group=party.ToArray();
        if(TryingCard)EndSpell();
        BeginSpell(party.Key,route.Card(),group,trial:true);
        if(night)return $"黑夜君临 · {route.Name}　{(route==NightRaid.Marathon?route.Hint:route.Place)}\nplay cancel 或 Ctrl + Alt + P 结束试放。";
        return $"道中试放 · {route.Place} · {route.Hint}\nplay cancel 或 Ctrl + Alt + P 结束整场。";
    }

    static string PlayTitle(PlayField f)=> f.IsNight ? $"黑夜君临 · {f.NightLabel}" : f.IsWave
        ? $"道中 · {f.Card.Route!.Place}　{f.SectionName}"
        : $"{Roster.Names[f.CasterId]} {f.CardName}";

    // Draw once per scheduled event, never on every animation frame.
    bool TryEncounter(IGrouping<Rectangle,Pet>[] groups)
    {
        int roll=modeDraw.Next(100);
        if(roll<70 || groups.Length==0)return false;
        var party=groups[spellRandom.Next(groups.Length)];
        var rows=roll<90?WaveRoute.Singles:roll<95?NightRaid.Singles:WaveRoute.Stages;
        var pool=rows.Where(r=>r.Name!=priorWave && (r.Finale==null ||
            !pets.Any(p=>p.Id==SpellBook.All.Single(c=>c.Figure==r.Finale).Owner &&
                (!p.CanStartSpell || !party.Contains(p))))).ToArray();
        if(pool.Length==0)pool=WaveRoute.Singles;
        var route=pool[spellRandom.Next(pool.Length)];
        BeginSpell(party.Key,route.Card(),party.ToArray());
        priorWave=route.Name;
        waveCount++;
        return true;
    }

    // Only a natural end can enter the finale. Cancellation, screen changes
    // and explicit replacement never leave a queued boss behind.
    void FinishPerformance()
    {
        var stage=spell!;
        if(stage.Field.Card.Route?.Finale is not Figure finale){EndSpell();return;}
        var card=SpellBook.All.Single(c=>c.Figure==finale);
        var group=pausedWindows.OfType<Pet>().ToArray();
        var owner=group.FirstOrDefault(p=>p.Id==card.Owner);
        EndSpell();
        if(!stage.Trial && (owner is {CanStartSpell:false} || !playEnabled))return;
        string? report=stage.Trial?trialReport:lastRound;
        BeginSpell(stage.Area,card,group,stage.Trial,guestBoss:true);
        spell!.Prelude=report;
        if(!stage.Trial)
        {
            if(owner!=null)owner.HasCastThisVisit=true;
            lastCard[card.Owner]=card;
            previousCaster=card.Owner;
            spellCount++;
        }
    }
}
