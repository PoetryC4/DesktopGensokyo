// Text-only completion: never run a command to discover its arguments.
// Keep the original input and replacement range while cycling through matches.
internal static class CommandHints
{
    internal readonly record struct Item(string Word, string Note, string Alias = "", int Person = -1, string[]? Alternatives = null);
    internal sealed record Batch(string Text, int Start, int End, int Caret, Item[] Items)
    {
        public (string Line, int Cursor) Apply(int index)
        {
            string value = Items[index].Word;
            if (Items.Length == 1 && End == Text.Length && HasArguments(Text[..Start] + value))
                value += " ";
            return (Text[..Start] + value + Text[End..], Start + value.Length);
        }
    }

    static readonly Item[] roots =
    [
        new("summon","邀请来客","召唤"), new("play","持续玩闹、符卡试放与符卡簿","玩闹"), new("panel","常用操作","来客簿"),
        new("help","所有指令","帮助"), new("status","桌面状态","状态"), new("cast","查看角色名","名单"),
        new("doctor","桌面自检","自检"), new("version","版本号","版本"), new("next","随机换一位"), new("auto","恢复随机来访"),
        new("mode","来访模式"), new("limit","人数上限"), new("weather","切换天气","天气"),
        new("link","邀 2～6 位角色搭戏"), new("chat","并肩闲聊","闲聊"), new("draw","联动抽签","抽签"),
        new("cross","跨作品抽签","串场"), new("fair","节庆活动","岁时"), new("fauna","动物与草木","物候"),
        new("shop","临时摊位","市集"), new("memory","往事和连续故事","记忆"), new("incident","调查异变","异变"),
        new("ledge","窗沿互动","窗沿"), new("wonder","偶遇奇闻","奇闻"), new("trace","物品与重逢","拾遗"),
        new("news","文文。新闻","新闻"), new("site","风景和邀客","场景"), new("move","短距离侧飞"),
        new("walk","窗沿散步"), new("rest","寻找休息地点","小憩"), new("fly","一起起飞","起飞"),
        new("sit","点名或全员坐下","坐下"), new("recall","召回主屏","召回"), new("act","演一次动作"),
        new("pose","循环预览动作"), new("speed","调整显示节拍"), new("solo","固定灵梦"), new("duo","固定灵梦和魔理沙"),
        new("lines","切换碰撞线"), new("hide","隐藏并暂停"), new("show","恢复显示"),
        new("clear","仅清空调试台"), new("exit","退出程序","退出"),
        .. Chase.Groups.Select(c => new Item(c.Command, c.Title))
    ];
    static readonly Item[] switches = [new("on","开启自动触发"), new("off","关闭自动触发")];
    static readonly Item[] events = [new("demo","试映"),new("list","查看目录"),new("stop","停止当前活动"),..switches];
    static readonly Item[] village = [new("start","正式开始"),new("status","查看状态"),..events];
    static readonly Item[] guests = Roster.Ids.Select(id => Person(id)).ToArray();
    static Item Person(int id, string? note = null) => new(Roster.Names[id],note ?? Roster.Keys[id],"",id);
    static string Canonical(string name) => roots.FirstOrDefault(c => c.Alias == name).Word ?? name;
    static string[] Words(string line) => line.ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    internal static string Normalize(string line) => string.Join(' ',line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    internal static Batch Find(string text, int caret)
    {
        int start = caret, end = caret;
        while (start > 0 && !char.IsWhiteSpace(text[start-1])) start--;
        while (end < text.Length && !char.IsWhiteSpace(text[end])) end++;
        var args = Words(text[..start]);
        if (args.Length >= 3 && Casting(args))
        {
            // The final argument is a title, which can contain several words.
            // Replace it as a whole, even with the caret inside the title.
            for (int i=3; i<args.Length; i++)
            {
                while (start > 0 && char.IsWhiteSpace(text[start-1])) start--;
                while (start > 0 && !char.IsWhiteSpace(text[start-1])) start--;
            }
            int owner = SpellBook.FindCaster(args[2]);
            var cards = SpellBook.Matches(owner,text[start..caret]).Select(c =>
                new Item(c.Name, c.RecalledFrom is int from ? $"{Roster.Names[from]} · {c.Tier}" : $"{c.Tier} · {c.Hint}"));
            return new(text,start,text.Length,caret,cards.ToArray());
        }
        string term = text[start..caret].ToLowerInvariant();
        bool latin = term.Length > 0 && char.IsAsciiLetter(term[0]);
        int known = Roster.Find(term);
        bool Prefix(string s) => s.StartsWith(term,StringComparison.OrdinalIgnoreCase);
        var matches = new List<(Item Item,int Rank)>();
        foreach (var item in Options(args))
        {
            var match = item;
            int rank;
            if (item.Person >= 0)
            {
                int id=item.Person;
                string key=Roster.Keys[id];
                var aliases=Roster.Pinyin;
                if (latin)
                    match = new(key,item.Note==key ? item.Word : item.Word+" · "+item.Note);
                if (id == known && term.Length > 0) rank=0;
                else if (Prefix(item.Word) || Prefix(key)) rank=1;
                else if (item.Word.Contains(term) || latin && id<aliases.Length && aliases[id].Contains(term)) rank=2;
                else continue;
            }
            else if (term.Length>0 && item.Alias!="" && Prefix(item.Alias))
            {
                match=new(item.Alias,item.Word+" · "+item.Note);
                rank=item.Alias==term ? 0 : 1;
            }
            else if (Prefix(item.Word)) rank=item.Word.Equals(term,StringComparison.OrdinalIgnoreCase)?0:1;
            else if (item.Alternatives?.Any(Prefix)==true) rank=2;
            else if (!latin && item.Note.Contains(term)) rank=3;
            else continue;
            matches.Add((match,rank));
        }
        var items = matches.OrderBy(x=>x.Rank).Select(x=>x.Item).DistinctBy(i=>i.Word).ToArray();
        return new(text,start,end,caret,items);
    }

    static Item RouteChoice(WaveRoute route,string note,string? title=null)
    {
        string[] aliases = route.IsNight && route.Parts.Length==1
            ? [..route.Aliases, route.Place, route.Parts[0].Epithet, route.Parts[0].Epithet+route.Name]
            : route.Aliases;
        return new(title??route.Name,note,route.Aliases[^1],Alternatives:aliases);
    }

    static bool Casting(string[] args) => Canonical(args[0])=="play" && args[1] is "cast" or "试放";
    static bool HasArguments(string prefix)
    {
        var args = Words(prefix);
        if (args.Length==3 && Casting(args)) return SpellBook.CanCast(SpellBook.FindCaster(args[2]));
        return Options(args).Any();
    }

    // Use the same catalogs as the command dispatcher. Invalid combinations
    // (a duplicate actor, the wrong finder, etc.) never appear as suggestions.
    static IEnumerable<Item> Options(string[] args)
    {
        if (args.Length==0) return roots;
        string command=Canonical(args[0]);
        if (args.Length==1) return command switch
        {
            "doctor" => [new("assets","后台检查安装素材","素材")],
            "play" => [new("start","开启持续玩闹","开启"), new("stop","关闭玩闹","关闭"),
                new("boss","首领战 · 单场或连战","夜袭"), new("wave","道中遭遇 · 单次试放","道中"), new("stage","连续道中与关底符卡","连战"),
                new("cast","试放一次 · 角色名后可追加符卡名","试放"), new("cancel","只结束当前试放","收招"),
                new("list","符卡簿 · 可追加角色名","名单"), new("status","状态和战报","状态")],
            "summon" or "sit" => guests,
            "draw" => Actors(Chase.Groups.Concat(Chase.Duets).SelectMany(c=>c.Ids)),
            "cross" => [new("list","跨作品节目单"), ..Numbers(2,6,"人联动"), ..Actors(Crossroads.Bill.SelectMany(c=>c.Ids))],
            "chat" => [new("mute","自动闲聊静音"), ..switches, ..Actors(Teatime.All.SelectMany(t=>new[]{t.A,t.B}))],
            "link" => guests,
            "site" => [new("guest","邀请场景来客"),new("clear","收起场景"),..switches,
                ..Landmark.All.Select(l=>new Item(l.Title,Roster.Names[l.Host])),..Actors(Landmark.All.Select(l=>l.Host))],
            "mode" => [new("quiet","安静 · 2～3 人","安静"),new("normal","标准 · 3～6 人","标准"),new("lively","热闹 · 5～6 人","热闹")],
            "weather" => [new("auto","随季节变化","自动"),new("sun","晴天","晴天"),new("rain","下雨","雨天"),
                new("snow","下雪","雪天"),new("breeze","微风","微风")],
            "limit" => Numbers(1,6,"人上限"),
            "speed" => Numbers(4,16,"帧 / 秒"),
            "act" => Poses(true),
            "pose" => [new("auto","恢复自主行为"),..Poses(false)],
            "fair" => [new("today","今日安排"),..village,..Village(command)],
            "shop" => [new("guest","预留给一位客人"),new("ledger","查看账本"), new("restock","补货"),..village,..Village(command)],
            "fauna" => [new("book","物候手帐"),..village,..Village(command)],
            "memory" => [new("step","续写一幕"),..events,..guests],
            "incident" => [new("start","开启长篇"),new("next","推进一幕"),new("log","调查手记"),..events,..Cases()],
            "ledge" => [new("drop","抽走支撑"),new("demo","模拟窗沿"),new("stop","收起演出"),..switches,..Ledges()],
            "trace" => [new("demo","试映拾遗"),new("list","物品簿"),new("clear","收起物品"),..switches],
            "wonder" => [..Oddity.All.Select(o=>new Item(o.Key,o.Title)), ..switches],
            "news" => [new("text","最近消息"),new("clear","注意 · 清空报道与已保存的进度")],
            _ => []
        };
        var sub = args[1];
        if (command=="link") return Partners(args);
        if (command=="trace" && sub=="demo") return Trace(args);
        if (args.Length==3 && command=="play" && sub is "boss" or "夜袭" or "遭遇" && args[2] is "list" or "名单")
            return NightRaid.Tours.Select(w=>RouteChoice(w,w.Parts.Length+" 位首领",NightRaid.World(w.Parts[0].Kind)));
        if (args.Length!=2) return [];
        if (Casting(args)) return Roster.Ids.Where(SpellBook.CanCast)
            .Select(id=>Person(id,$"{Roster.Keys[id]} · {SpellBook.For(id).Length} 张符卡"));
        return (command,sub) switch
        {
            ("play","boss" or "夜袭" or "遭遇") => [new("list","首领战 · 按作品查询","名单"),..NightRaid.Menu.Select(w=>RouteChoice(w,w.Parts.Length>1?$"连战 · {w.Parts.Length} 场":w.Parts[0].Epithet+" · "+w.Place))],
            ("play","wave" or "道中") => [new("list","道中阵法一览","名单"),..WaveRoute.Singles.Select(w=>RouteChoice(w,w.Parts[0].Hint))],
            ("play","stage" or "连战") => [new("list","连续道中一览","名单"),..WaveRoute.Stages.Select(w=>RouteChoice(w,w.Hint))],
            ("play","list" or "名单") or ("shop","guest") => guests,
            ("fair" or "shop" or "fauna","demo" or "start") => Village(command),
            ("memory","demo" or "list" or "step") =>
                [..sub=="step" ? Array.Empty<Item>() : [new Item("cross","跨作品故事")],
                 ..ErrandCatalog.All.Select(e=>new Item(e.Key,e.Name)),..guests],
            ("incident","demo" or "start" or "list") => Cases(),
            ("ledge","demo") => [new("single","单窗抽签"),new("pair","双窗抽签"),..Ledges()],
            ("act",_) when Enum.TryParse<Pose>(sub,true,out var pose) && Flight.CanPerform(pose)
                && pose is not (Pose.Dash or Pose.Sit) => [new("idle","按待机节奏演 2～3 轮")],
            ("chat",_) => Conversations(Roster.Find(sub)),
            _ => []
        };
    }

    static IEnumerable<Item> Numbers(int min,int max,string unit) =>
        Enumerable.Range(min,max-min+1).Select(n=>new Item(n.ToString(),n+" "+unit));
    static IEnumerable<Item> Poses(bool acts) => Animations.Poses.Where(p=>!acts || Flight.CanPerform(p))
        .Select(p=>new Item(p.ToString().ToLowerInvariant(),Animations.Info(p).Name));
    static IEnumerable<Item> Actors(IEnumerable<int> ids) => ids.Distinct().Select(i=>guests[i]);
    static IEnumerable<Item> Village(string command) => command switch
    {
        "fair" => [..FairBook.All.Select(f=>new Item(f.Key,f.Name)),..guests],
        "shop" => [..StallBook.All.Select(s=>new Item(s.Key,s.Name+" · "+s.Goods)),..Actors(StallBook.All.Select(s=>s.Owner))],
        _ => [..FaunaBook.All.Select(a=>new Item(a.Key,a.Name)),..guests]
    };
    static IEnumerable<Item> Cases() =>
        [new("cross","跨作品接力"),..IncidentSpec.All.Select(s=>new Item(s.Key,s.Name)),..guests];
    static IEnumerable<Item> Ledges() =>
        [..LedgeAct.All.Select(a=>new Item(a.Key,a.Title)),..Actors(LedgeAct.All.Select(a=>a.Id))];
    static IEnumerable<Item> Conversations(int starter) =>
        Teatime.All.Where(t=>t.A==starter || t.B==starter).Select(t=>Person(t.A==starter?t.B:t.A,t.Title));
    static IEnumerable<Item> Partners(string[] args)
    {
        var ids=args.Skip(1).Select(Roster.Find).ToArray();
        if (ids.Contains(-1) || ids.Length>=6 || ids.Distinct().Count()!=ids.Length) return [];
        if (ids.Length==1)
            return Roster.Ids.Where(i=>i!=ids[0]).OrderByDescending(i=>Chase.Written(i,ids[0]))
                .Select(i=>Person(i,Chase.PairFor(i,ids[0]).Title));
        var scenes=Chase.Groups.Where(c=>c.Ids.Length>ids.Length && ids.All(c.Ids.Contains));
        return Actors(scenes.SelectMany(c=>c.Ids).Except(ids));
    }
    static IEnumerable<Item> Trace(string[] args)
    {
        if(args.Length==2) return LostCatalog.All.Select(item=>new Item(item.Key,item.Name));
        var item=LostCatalog.All.FirstOrDefault(i=>i.Key==args[2] || i.Name==args[2]);
        if (item == null) return [];
        if (args.Length==3) return Actors(item.Replies.Select(r=>r.Id));
        if (args.Length==4 && item.Replies.Any(r=>r.Id==Roster.Find(args[3]))) return Actors(item.Owners);
        return [];
    }
}
