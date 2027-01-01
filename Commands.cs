sealed partial class Colony
{
    IEnumerable<Pet> Active => pets.Where(p => p.Free);
    void Resume(Pet? keep=null)
    {
        StopDay(keep:keep); StopLedges(); StopErrand(); PauseIncident();
        EndDemo(); StopFinding(); StopWonder();
        preview = null;
        gathering = null;
        stories.Cancel(); CancelVisit();
        request = null;
    }
    void Automatic()
    {
        Resume();
        fixedCast = null;
        arrival = now;
        target = RollCrowd();
        invited = -1; promised=null;
    }
    string Group(int[] ids, bool pin = false, Teatime? chat=null)
    {
        if (ids.Length > limit) return $"当前上限 {limit}，请先输入 limit {ids.Length}";
        if (pets.Any(p => p.Held)) return "请先松开手中的角色";
        Automatic();
        requestedChat=chat;
        if (pin) fixedCast = ids;
        else request = ids;
        foreach (var p in Active.Where(p => ids.Contains(p.Id)))
        {
            p.Spawn(cache, Spot(p.Id, ids));
            p.Remaining = rng.Next(25, 91);
        }
        return (pin ? "固定阵容 · " : "即将联动 · ") + string.Join("　", ids.Select(k => Roster.Names[k]));
    }
    string SetLimit(int value, bool active = false)
    {
        Automatic();
        limit = value;
        lively = active;
        target = RollCrowd();
        return $"随机来访 · {MinCrowd}～{limit} 人，上限 {limit} · 多余角色将在离场动画后退下";
    }
    string? previousTicket;
    string DrawPlay(string name,bool cross=false)
    {
        int size=0;
        if(cross && int.TryParse(name,out size))
        {
            if(size<2 || size>6)return "跨作品联动支持 2～6 人";
            if(size>limit)return $"当前上限 {limit}，请先输入 limit {size}";
            name="";
        }
        int id = name.Length == 0 ? -1 : Roster.Find(name);
        if (name.Length != 0 && id < 0) return "没有找到她，输入 cast 查看名单";
        if (limit < 2) return "联动至少需要两位演员，可先输入 limit 2";
        if (pets.Any(p => p.Held)) return "请先松开手中的角色";
        var pool=cross ? Crossroads.Bill : Chase.Groups.Concat(Chase.Duets);
        var options = pool.Where(c => c.Ids.Length <= limit && (size==0 || size==c.Ids.Length) &&
            (id<0 || c.Ids.Contains(id))).ToArray();
        if (options.Length == 0) return "这个人数下没有合适的剧目";
        var fresh = options.Where(c => c.Key != previousTicket).ToArray();
        var eligible = fresh.Length == 0 ? options : fresh;
        var groups = eligible.Where(c => c.Ids.Length > 2).ToArray();
        if (groups.Length > 0 && rng.Next(2) == 0) eligible = groups;
        var play = eligible[rng.Next(eligible.Length)];
        previousTicket = play.Key;
        return $"签上写着《{play.Title}》　{play.Command}\n" + Group(play.Ids);
    }
    internal string Execute(string input)
    {
        var tokens = input.Trim().ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        string arg = tokens.ElementAtOrDefault(1) ?? "";
        var command = tokens.FirstOrDefault();
        if (command is "panel" or "来客簿") { OpenVisitors(); return "来客簿 · Ctrl + Alt + H"; }
        if (command is "doctor" or "自检") return Diagnose(arg);
        if (command is "play" or "玩闹") return SpellCommand(tokens);
        if (spell != null)
        {
            if (command is "hide" or "auto") EndSpell();
            else if (command is not ("help" or "帮助" or "version" or "版本" or "status" or "状态" or "cast" or "名单" or "exit" or "退出"))
                return "玩闹进行中，等本次结束，或按 Ctrl + Alt + P 关闭玩闹";
        }
        if (tokens.Length > 0 && Stories.Groups.TryGetValue(tokens[0], out var members)) return Group(members);
        switch (tokens.FirstOrDefault())
        {
            case "help": case "帮助": return """
                doctor  桌面自检    doctor assets  后台检查安装素材
                panel  来客簿    play start  开启持续玩闹    play stop  关闭玩闹    play status  状态    play list  符卡簿
                play boss list  首领名单    play boss 贝勒 / 33 / 异界  试放    play boss all  全连战
                play wave 流星雨  道中试放    play stage 红魔馆  连续道中    play wave list  阵法表
                play cast 芙兰 495  单次试放（可省略卡名）    play cancel  结束试放
                fair demo shrine  周末品酒宴    fair today  今日活动    fair list  岁时历
                fauna demo cat  铃铛三花    fauna book  物候手帐    fauna list  出没偏好
                shop start dango  摆摊    shop guest 灵梦  预留    shop restock  补货    shop ledger  账本
                memory demo 文  按搭档试映    memory demo cross  跨作抽签    memory list  故事簿
                memory step shrine  续一幕    memory list 橙  角色查篇
                incident demo cross  六人接力    incident demo 橙  按角色试映    incident list  异变簿
                incident start harbor  长篇    incident next  推进    incident log  调查手记
                ledge  窗沿目录    ledge 橙  点播    ledge demo pair  双窗抽签    ledge drop  抽走支撑
                wonder clock / nine / dream  奇闻试映    wonder off / on  自然奇闻开关
                trace demo book  遗失的魔导书    trace list  物品簿    memory  往事
                news  文文。新闻    news text  最近见闻    clear  仅清调试台文字
                news clear  清空报道、往事、故事进度、手帐、节庆记录和账本
                cross  跨作品抽签    cross 6  六人戏    cross 琪露诺  指名    cross list  新节目单
                milkyway  银河末班车    stitch  绣出一只逃犯    whale  今天钓到一片云
                draw  抽一场联动    draw 正邪  指名抽签    auto  恢复随机
                prank  三妖精    band  第九十九拍    moon  月都休战    reverse  反过来追
                site 针妙丸  辉针城    site 哆来咪  梦境通道    chat 正邪 针妙丸  碗底朝天
                cast  名单    summon 琪露诺  点名    next  换一位    status  状态    version  版本
                mode quiet / normal / lively    limit 1–6    auto  恢复随机
                weather auto / sun / rain / snow / breeze    切换天气
                site 蕾米  红魔馆    site guest  邀客    site  目录与场景开关
                link  剧目列表    link 灵梦 紫  任意两人搭戏    tea  方糖塔
                manor  红魔馆全席    medical  永远亭诊疗所    feast  宴会蹭饭
                supper  夜雀食堂    orchestra  白玉楼公演    library  防盗警报
                game  永远亭日常    arcade  裁判席    staff  五人休息室
                concert  骚灵三重奏    family  八云一家
                market  萤火夜市    clinic  兔子工坊    link 辉夜 妹红  永夜追月
                bookclub  魔法使读书会    breaktime  从者劳模茶会
                harvest  秋收    misfortune  厄运    mountain  妖怪山    moriya  守矢一家
                garden  花园    press  取材    rivals  神社    repair  修理    patrol  巡逻    festival  山祭
                peach  天人赴宴    toast  鬼族碰杯    scare  吓人小队    pets  宠物集合    palace  地灵殿
                bridge  地底桥梁    thunder  雷雨    sunrise  日出    sutra  命莲寺早课    treasurehunt  寻宝
                move  短飞    walk  散步    rest  小憩    fly  起飞    recall  召回
                solo / duo  固定阵容    lines  碰撞线    hide / show  隐藏或恢复
                act special / trick / treasure / skill / flourish / encore / dash  演一次
                chat 灵梦 魔理沙  并肩闲聊    chat  名单    chat on / mute / off
                sit  全员坐下    sit 灵梦  一人先坐    pose Sit  循环    pose auto  恢复
                act yawn / stretch / hum / shiver / fan  微动作
                act winded  累坏了    act cheer  无伤庆祝
                act special idle  按待机节奏演 2～3 轮
                speed 4–16  帧率    pose  列表    pose auto  停止预览
                exit  退出程序    Esc  收起调试台
                """;
            case "fair": case "岁时": return VillageCommand("fair",tokens);
            case "fauna": case "物候": return VillageCommand("fauna",tokens);
            case "shop": case "市集": return VillageCommand("shop",tokens);
            case "wonder": case "奇闻": return WonderCommand(arg);
            case "trace": case "拾遗": return TraceCommand(tokens);
            case "memory": case "记忆": return MemoryCommand(tokens);
            case "incident": case "异变": return IncidentCommand(tokens);
            case "ledge": case "窗沿": return LedgeCommand(tokens);
            case "news": case "新闻": return NewsCommand(arg);
            case "cross": case "串场":
                if(arg=="list")return string.Join("\n",Crossroads.Bill.Select(s=>$"{s.Ids.Length}人　{s.Command}　{s.Title}"));
                return DrawPlay(arg,true);
            case "draw": case "抽签": return DrawPlay(arg);
            case "chat": case "闲聊": return ChatCommand(tokens);
            case "site": case "场景": return PlaceCommand(arg);
            case "cast":
            case "名单":
                return string.Join("\n", Roster.Ids.Select(i => $"{Roster.Names[i]}  {Roster.Keys[i]}   {Acts.Name(i, Pose.Special)} · {Acts.Name(i, Pose.Skill)}"));
            case "version": case "版本": return Program.Edition;
            case "status":
            case "状态":
                if (spell != null) return SpellStatus();
                return (playEnabled ? $"玩闹已开启 · 已出招 {spellCount} 次\n" : "") +
                    $"{Program.Edition} · {clock.Fps} fps · {(timer.Enabled ? "运行" : "隐藏")} · 同屏 {pets.Count}/{Capacity} · {(fixedCast == null ? "随机来访" : "固定阵容")} {stories.Name}{ChatStatus}\n{climate.Status}\n{VillageStatus()}\n{PlaceStatus()}\n{IncidentStatus()}　{LedgeStatus()}\n{TraceStatus()}　新闻 {gazette.Issues.Count} 条{gazette.Warning}\n" +
                    string.Join("\n", pets.Select(p => $"{Roster.Names[p.Id]}  {(p.Leaving ? p.F.State : preview ?? p.F.DisplayPose)} · {Roster.Title(p.Id, p.Leaving ? p.F.State : preview ?? p.F.DisplayPose)}  ({p.B.X:0}, {p.B.Y:0})" +
                        (fixedCast == null && !p.Leaving ? $"  余 {Math.Max(0, p.Remaining):0} 秒" : "")));
            case "mode":
                return arg switch
                {
                    "quiet" or "安静" => SetLimit(3),
                    "normal" or "标准" => SetLimit(MaxVisitors),
                    "lively" or "热闹" => SetLimit(MaxVisitors, true),
                    _ => "mode quiet / normal / lively"
                };
            case "limit":
                return int.TryParse(arg, out var value) && value >= 1 && value <= MaxVisitors ? SetLimit(value) : "limit 1–6";
            case "weather":
            case "天气":
                if (arg.Length == 0) return climate.Status;
                var response = climate.SetWeather(arg);
                if (arg is not ("auto" or "自动" or "随机") && response == climate.Status && climate.Reaction is Pose reaction)
                {
                    Resume();
                    Active.FirstOrDefault(p => p.Idle)?.Perform(reaction, fromIdle: true);
                }
                return response;
            case "next":
            case "summon":
            case "召唤":
                int id = tokens[0] == "next" ? climate.Pick(Roster.Ids.Where(i => pets.All(p => p.Id != i)), rng, LocalAttraction) : Roster.Find(arg);
                if (id < 0 && tokens[0]!="next" && NightRaid.Find(string.Concat(tokens.Skip(1))) is {} enemy && enemy.Parts.Length==1)
                    return $"{enemy.Name} 只在弹幕战中作为敌人出现。输入 play boss {enemy.Name} 开战。";
                if (id < 0) return "输入 cast 查看名单，例如 summon 琪露诺";
                if (pets.Any(p => p.Id == id && !p.Leaving)) return Roster.Names[id] + " 已经在场";
                Automatic();
                invited = id;
                return "下一位 · " + Roster.Names[id];
            case "auto": Automatic(); return "恢复随机来访";
            case "solo": return Group([0], true);
            case "duo": return Group([0, 1], true);

            case "link":
                if(tokens.Length>=4)
                {
                    var ids=tokens.Skip(1).Select(Roster.Find).ToArray();
                    if(ids.Length>6 || ids.Contains(-1) || ids.Distinct().Count()!=ids.Length)
                        return "请给出 3～6 位不同角色的名字，用空格分开";
                    return Chase.Find(ids) is Chase scene ? Group(scene.Ids) : "这组人还没有合演的剧目，输入 cross list 看跨作品节目单";
                }
                int a = Roster.Find(arg), b = Roster.Find(tokens.ElementAtOrDefault(2) ?? "");
                return a>=0 && b>=0 && a!=b ? Group(Chase.PairFor(a,b).Ids) : "用法 link 大妖精 琪露诺\n" + Stories.List;
            case "move": Resume(); foreach (var p in Active) p.Cruise(); return "短距离侧飞";
            case "walk":
            case "rest":
            case "小憩":
                Resume(); cache = Desktop.Scan(); scanTime = 0;
                var row = Active.OrderBy(p => p.B.X).ToList();
                for (int i = 0; i < row.Count; i++)
                {
                    row[i].F.LandingSlot = (i + 1.0) / (row.Count + 1);
                    row[i].Rest(cache, tokens[0] == "walk");
                }
                return tokens[0] == "walk" ? "寻找落脚点并散步" : "已寻找休息地点";
            case "fly": case "起飞": Resume(); foreach (var p in Active) p.F.Takeoff(); return "一起起飞";
            case "recall":
            case "召回":
                Resume(); var slots = Active.Select(p => p.Id).ToArray();
                foreach (var p in Active) p.Spawn(cache, Spot(p.Id, slots));
                return "已召回主屏";
            case "lines": guide.Bounds = SystemInformation.VirtualScreen; guide.Visible = !guide.Visible; scanTime = 0; return guide.Visible ? "碰撞线开启" : "碰撞线关闭";
            case "hide":
            case "show":
                bool visible = tokens[0] == "show";
                if (!visible) { day?.Hide(); HideLedges(); work?.Scene?.Hide(); incident?.Hide(); stories.Cancel(); visit?.Stop(); visit=null; Site?.Window.Hide(); dropped?.Window.Hide(); wonder?.Hide(); paper?.Hide(); }
                guide.Hide(); timer.Enabled = visible; last = watch.Elapsed.TotalSeconds;
                foreach (var p in pets) p.Visible = visible;
                if(visible){RefreshSite();DisplayItem();day?.Present();}
                return visible ? "已恢复" : "已隐藏，输入 show 恢复";
            case "speed":
                if (!int.TryParse(arg, out int fps) || fps < 4 || fps > 16) return "用法 speed 4–16，默认 10";
                clock.Fps = fps; return $"显示节拍 {fps} fps";
            case "sit": case "坐下":
                if(arg=="")return Execute("act sit");
                int who=Roster.Find(arg);
                if(who<0)return "用法 sit 灵梦";
                var sitter=Active.FirstOrDefault(p=>p.Id==who);
                if(sitter==null)return Roster.Names[who]+" 现在不在场或正在被拖动";
                Resume(keep:sitter);
                sitter.Perform(Pose.Sit);
                return Roster.Names[who]+" 先坐下休息";
            case "act":
                if (!Enum.TryParse<Pose>(arg, true, out var action) || !Flight.CanPerform(action))
                    return "act " + string.Join(" / ", Animations.Poses.Where(Flight.CanPerform).Select(p => p.ToString().ToLowerInvariant()));
                Resume();
                bool fromIdle = action is not (Pose.Dash or Pose.Sit) && tokens.ElementAtOrDefault(2) == "idle";
                foreach (var p in Active) p.Perform(action, fromIdle);
                return (fromIdle ? "待机演出 2～3 轮　" : "表演 ") + string.Join("　", Active.Select(p => Roster.Title(p.Id, action)));
            case "pose":
                if (arg == "auto") { preview = null; return "恢复自主行为"; }
                if (!Enum.TryParse<Pose>(arg, true, out var pose) || !Enum.IsDefined(pose)) return "pose " + string.Join(" / ", Enum.GetNames<Pose>()) + " / auto";
                Resume(); previewStart = now; preview = pose; return $"循环预览 {pose}，输入 pose auto 恢复";
            case "exit": case "退出":
                // The visitor panel can be the very first window opened.
                if (console.IsHandleCreated) console.BeginInvoke((Action)ExitThread);
                else if (visitorPanel is { IsHandleCreated:true }) visitorPanel.BeginInvoke((Action)ExitThread);
                else ExitThread();
                return "再会";
            default: return "未知指令，输入 help 查看命令";
        }
    }
}
