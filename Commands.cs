sealed partial class Colony
{
    IEnumerable<Pet> Active => pets.Where(p => p.Free);
    void Resume()
    {
        preview = null;
        stories.Cancel();
        request = null;
    }
    void Automatic()
    {
        Resume();
        fixedCast = null;
        arrival = now;
        target = RollCrowd();
        invited = -1;
    }
    string Group(int[] ids, bool pin = false)
    {
        if (ids.Length > limit) return $"当前上限 {limit}，请先输入 limit {ids.Length}";
        if (pets.Any(p => p.Held)) return "请先松开手中的角色";
        Automatic();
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
    internal string Execute(string input)
    {
        var tokens = input.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string arg = tokens.ElementAtOrDefault(1) ?? "";
        switch (tokens.FirstOrDefault())
        {
            case "help": case "帮助": return """
                cast  名单    summon 琪露诺  点名    next  换一位    status  状态
                mode quiet / normal / lively    limit 1–6    auto  恢复随机
                weather auto / sun / rain / snow / breeze    切换天气
                link  双人列表    link 魔理沙 小恶魔  追书    tea  追方糖
                concert  骚灵三重奏    family  八云一家
                market  萤火夜市    clinic  兔子工坊    link 辉夜 妹红  永夜追月
                move  短飞    walk  散步    rest  小憩    fly  起飞    recall  召回
                solo / duo  固定阵容    lines  碰撞线    hide / show  隐藏或恢复
                act special / trick / treasure / skill / flourish / dash  演一次
                act special idle  按待机节奏演 2～3 轮
                speed 4–16  帧率    pose  列表    pose auto  停止预览
                exit  退出桌宠    Esc  收起调试台
                """;
            case "cast":
            case "名单":
                return string.Join("\n", Roster.Ids.Select(i => $"{Roster.Names[i]}  {Roster.Keys[i]}   {Acts.Name(i, Pose.Special)} · {Acts.Name(i, Pose.Skill)}"));
            case "status":
            case "状态":
                return $"{clock.Fps} fps · {(timer.Enabled ? "运行" : "隐藏")} · 同屏 {pets.Count}/{limit} · {(fixedCast == null ? "随机来访" : "固定阵容")} {stories.Name}\n{climate.Status}\n" +
                    string.Join("\n", pets.Select(p => $"{Roster.Names[p.Id]}  {(p.Leaving ? p.F.State : preview ?? p.F.State)} · {Roster.Title(p.Id, p.Leaving ? p.F.State : preview ?? p.F.State)}  ({p.B.X:0}, {p.B.Y:0})" +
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
                int id = tokens[0] == "next" ? climate.Pick(Roster.Ids.Where(i => pets.All(p => p.Id != i)), rng) : Roster.Find(arg);
                if (id < 0) return "输入 cast 查看名单，例如 summon 琪露诺";
                if (pets.Any(p => p.Id == id && !p.Leaving)) return Roster.Names[id] + " 已经在场";
                Automatic();
                invited = id;
                return "下一位 · " + Roster.Names[id];
            case "auto": Automatic(); return "恢复随机来访";
            case "solo": return Group([0], true);
            case "duo": return Group([0, 1], true);
            case "concert": return Group([15, 16, 17]);
            case "family": return Group([12, 20, 21]);
            case "market": return Group([24, 23, 22]);
            case "clinic": return Group([26, 27, 28]);
            case "tea": return Group([8, 9, 10]);
            case "link":
                int a = Roster.Find(arg), b = Roster.Find(tokens.ElementAtOrDefault(2) ?? "");
                return Stories.Has(a, b) ? Group([a, b]) : "用法 link 大妖精 琪露诺\n" + Stories.List;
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
                guide.Hide(); timer.Enabled = visible; last = watch.Elapsed.TotalSeconds;
                foreach (var p in pets) p.Visible = visible;
                return visible ? "已恢复" : "已隐藏，输入 show 恢复";
            case "speed":
                if (!int.TryParse(arg, out int fps) || fps < 4 || fps > 16) return "用法 speed 4–16，默认 10";
                clock.Fps = fps; return $"显示节拍 {fps} fps";
            case "act":
                if (!Enum.TryParse<Pose>(arg, true, out var action) || !Flight.CanPerform(action)) return "act special / trick / dash / treasure / skill / flourish / rain / snow / sun / breeze";
                Resume();
                bool fromIdle = action != Pose.Dash && tokens.ElementAtOrDefault(2) == "idle";
                foreach (var p in Active) p.Perform(action, fromIdle);
                return (fromIdle ? "待机演出 2～3 轮　" : "表演 ") + string.Join("　", Active.Select(p => Roster.Title(p.Id, action)));
            case "pose":
                if (arg == "auto") { preview = null; return "恢复自主行为"; }
                if (!Enum.TryParse<Pose>(arg, true, out var pose) || !Enum.IsDefined(pose)) return "pose " + string.Join(" / ", Enum.GetNames<Pose>()) + " / auto";
                Resume(); previewStart = now; preview = pose; return $"循环预览 {pose}，输入 pose auto 恢复";
            case "exit": case "退出": console.BeginInvoke((Action)ExitThread); return "再会";
            default: return "未知指令，输入 help 查看命令";
        }
    }
}
