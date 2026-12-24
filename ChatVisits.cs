sealed partial class Colony
{
    SeatVisit? visit;
    Teatime? requestedChat;
    readonly Dictionary<Teatime,double> reunions=new();
    double nextVisit;
    bool autoVisit=true,silent;
    internal SeatVisit? Chat => visit;
    string ChatStatus => visit!=null ? "并肩闲聊 · "+visit.Script.Title :
        requestedChat!=null ? "准备并坐 · "+requestedChat.Title : !autoVisit?"自动并坐已关闭":silent?"无对白并坐":"";
    void CancelVisit()
    {
        visit?.Stop();visit=null;requestedChat=null;
    }
    void BeginVisit(Teatime script,Pet host,Pet guest,bool requested)
    {
        visit=new SeatVisit(script,host,guest,now,requested,requested || !silent && !climate.Quiet);
        requestedChat=null;
        reunions[script]=now+100;
        nextVisit=now+28;
        nextShow=Math.Max(nextShow,now+24);
        arrival=Math.Max(arrival,now+4);
    }
    // Each sit gives at most one invitation. A short window lets a companion
    // finish a yawn before the roll. Never reroll a refusal on the next tick.
    internal bool TryVisit(Random roll)
    {
        if(!autoVisit || now<nextVisit || stories.Playing || request!=null || visit!=null ||
           preview!=null || pets.Count<2 || pets.Any(p=>p.F.OnStage))return false;
        foreach(var host in pets)
        {
            if(!host.Free || !host.F.CanInvite || host.Remaining<=0)continue;
            Pet? friend=null;
            Teatime? choice=null;
            double best=double.NegativeInfinity;
            foreach(var g in pets)
            {
                if(g==host || g.Remaining<=0 || !g.F.CanJoin)continue;
                var duo=Teatime.Find(host.Id,g.Id);
                if(duo==null || now<reunions.GetValueOrDefault(duo) || !SeatVisit.Clear(host,g,pets))continue;
                double rank=duo.Chance-double.Hypot(g.B.X-host.B.X,g.B.Y-host.B.Y)/6;
                if(rank<=best)continue;
                best=rank;friend=g;choice=duo;
            }
            if(choice==null || friend==null)continue;
            host.F.OfferSeat();
            if(roll.Next(100)>=choice.Chance)continue;
            BeginVisit(choice,host,friend,false);
            return true;
        }
        return false;
    }
    bool UpdateVisits(bool ready)
    {
        if(visit!=null)
        {
            if(!visit.Advance(now,cache))
            {
                var line=visit.Script;
                if(visit.Completed && visit.Captions)
                    gazette.Record(new(localTime,"闲话",line.Title,$"{People(line.A)}说「{line.First}」{People(line.B)}答「{line.Reply}」",[line.A,line.B]));
                visit=null;
            }
            return true;
        }
        if(ready && requestedChat!=null && request!=null)
        {
            var host=pets.Single(p=>p.Id==request[0]);
            var guest=pets.Single(p=>p.Id==request[1]);
            BeginVisit(requestedChat,host,guest,true);
            request=null;target=RollCrowd();
            return true;
        }
        return TryVisit(rng);
    }
    string ChatCommand(string[] tokens)
    {
        string arg=tokens.ElementAtOrDefault(1)??"";
        switch(arg)
        {
            case "on": autoVisit=true;silent=false;return "已开启自动并坐，夜间只做动作";
            case "off": autoVisit=false;return "已关闭自动并坐，仍可点播";
            case "mute": autoVisit=silent=true;return "自动并坐只做动作，点播仍有对白";
        }
        int a=Roster.Find(arg),b=Roster.Find(tokens.ElementAtOrDefault(2)??"");
        if(tokens.Length==3 && Teatime.Find(a,b) is Teatime script)
        {
            if(limit<2 || pets.Any(p=>p.Held))return limit<2?"请先输入 limit 2":"请先松开手中的角色";
            Group([a,b],chat:script);
            return $"并肩闲聊 · {script.Title}　{Roster.Names[a]}先坐下，{Roster.Names[b]}来作伴";
        }
        if(tokens.Length>2)return "这两位没有约定的闲聊。输入 chat 查看搭档。";
        return "chat 灵梦 魔理沙　先写先坐的角色。chat on / mute / off　自动 / 只做动作 / 关闭自动\n"+
            string.Join("\n",Teatime.All.Where(s=>a<0 || a==s.A || a==s.B)
              .Select(s=>$"{Roster.Names[s.A]} + {Roster.Names[s.B]}　{s.Title}　{s.Chance}%"));
    }
}
