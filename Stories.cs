// Keep the original two-cue exchange as a compact alternative for crowded spots.
sealed class Stories
{
    internal record Duo(string Name, Pose First, Pose Reply, Pose EndA, Pose EndB);
    static readonly Dictionary<(int, int), Duo> scripts = new()
    {
        [(0, 1)] = new("红白与黑白", Pose.Special, Pose.Trick, Pose.Flourish, Pose.Flourish),
        [(1, 6)] = new("防盗演习", Pose.Treasure, Pose.Skill, Pose.Trick, Pose.Special),
        [(1, 7)] = new("借书攻防", Pose.Treasure, Pose.Trick, Pose.Trick, Pose.Special),
        [(1, 10)] = new("陪玩时间", Pose.Flourish, Pose.Treasure, Pose.Trick, Pose.Trick),
        [(2, 4)] = new("笨蛋邻居", Pose.Special, Pose.Skill, Pose.Snow, Pose.Treasure),
        [(3, 4)] = new("监护人模式", Pose.Trick, Pose.Special, Pose.Special, Pose.Treasure),
        [(5, 8)] = new("摸鱼执法", Pose.Special, Pose.Skill, Pose.Skill, Pose.Treasure),
        [(6, 7)] = new("主人与使魔", Pose.Trick, Pose.Treasure, Pose.Flourish, Pose.Trick),
        [(7, 9)] = new("图书馆午后", Pose.Trick, Pose.Flourish, Pose.Flourish, Pose.Skill),
        [(8, 9)] = new("大小姐的日常", Pose.Flourish, Pose.Special, Pose.Treasure, Pose.Skill),
        [(9, 10)] = new("姐妹时间", Pose.Flourish, Pose.Treasure, Pose.Treasure, Pose.Flourish),
        [(1, 13)] = new("人偶的借书证", Pose.Treasure, Pose.Special, Pose.Trick, Pose.Flourish),
        [(3, 14)] = new("交换花环", Pose.Flourish, Pose.Trick, Pose.Wave, Pose.Flourish),
        [(4, 11)] = new("雪人的老师", Pose.Trick, Pose.Trick, Pose.Flourish, Pose.Flourish),
        [(7, 13)] = new("图书馆茶会", Pose.Trick, Pose.Trick, Pose.Flourish, Pose.Treasure),
        [(8, 18)] = new("谁先扫完", Pose.Special, Pose.Treasure, Pose.Flourish, Pose.Wave),
        [(11, 14)] = new("春追着冬跑", Pose.Skill, Pose.Treasure, Pose.Trick, Pose.Special),
        [(12, 20)] = new("梳毛大作战", Pose.Trick, Pose.Flourish, Pose.Skill, Pose.Treasure),
        [(12, 21)] = new("隙间逗猫", Pose.Flourish, Pose.Flourish, Pose.Treasure, Pose.Trick),
        [(15, 16)] = new("抢拍了", Pose.Trick, Pose.Skill, Pose.Treasure, Pose.Treasure),
        [(15, 17)] = new("弓弦与黑白键", Pose.Trick, Pose.Flourish, Pose.Special, Pose.Special),
        [(16, 17)] = new("号角滑音", Pose.Trick, Pose.Trick, Pose.Treasure, Pose.Treasure),
        [(18, 19)] = new("最后一串团子", Pose.Skill, Pose.Trick, Pose.Think, Pose.Flourish),
        [(19, 21)] = new("隙间偷樱饼", Pose.Trick, Pose.Flourish, Pose.Skill, Pose.Skill),
        [(20, 21)] = new("叫主人起床", Pose.Trick, Pose.Trick, Pose.Skill, Pose.Flourish),
        [(0, 22)] = new("神社借碗", Pose.Treasure, Pose.Trick, Pose.Skill, Pose.Special),
        [(21, 22)] = new("宴会搭档", Pose.Treasure, Pose.Special, Pose.Flourish, Pose.Trick),
        [(22, 24)] = new("深夜酒友", Pose.Trick, Pose.Special, Pose.Skill, Pose.Trick),
        [(4, 23)] = new("萤火与冰", Pose.Trick, Pose.Skill, Pose.Treasure, Pose.Special),
        [(23, 24)] = new("夜行双人组", Pose.Special, Pose.Special, Pose.Treasure, Pose.Flourish),
        [(19, 24)] = new("最后一串烤鳗", Pose.Trick, Pose.Special, Pose.Flourish, Pose.Treasure),
        [(25, 30)] = new("竹林巡夜", Pose.Trick, Pose.Treasure, Pose.Flourish, Pose.Flourish),
        [(4, 25)] = new("重做算术题", Pose.Special, Pose.Skill, Pose.Think, Pose.Flourish),
        [(26, 27)] = new("胡萝卜失踪案", Pose.Flourish, Pose.Trick, Pose.Skill, Pose.Treasure),
        [(26, 28)] = new("打工兔", Pose.Skill, Pose.Flourish, Pose.Trick, Pose.Treasure),
        [(27, 28)] = new("师徒配药", Pose.Treasure, Pose.Special, Pose.Flourish, Pose.Flourish),
        [(28, 29)] = new("公主与军师", Pose.Treasure, Pose.Trick, Pose.Flourish, Pose.Flourish),
        [(28, 30)] = new("药师的微笑", Pose.Treasure, Pose.Trick, Pose.Special, Pose.Think),
        [(29, 30)] = new("永夜追月", Pose.Special, Pose.Special, Pose.Flourish, Pose.Flourish),
        [(17, 24)] = new("即兴伴奏", Pose.Special, Pose.Trick, Pose.Flourish, Pose.Skill),
        [(12, 26)] = new("猫兔捉迷藏", Pose.Trick, Pose.Trick, Pose.Flourish, Pose.Special),
        [(31, 32)] = new("伞下的铃兰", Pose.Trick, Pose.Treasure, Pose.Special, Pose.Skill),
        [(13, 31)] = new("上海先坐下", Pose.Special, Pose.Treasure, Pose.Treasure, Pose.Trick),
        [(0, 32)] = new("一符换一花", Pose.Special, Pose.Trick, Pose.Flourish, Pose.Special),
        [(33, 40)] = new("加急跑腿", Pose.Skill, Pose.Special, Pose.Treasure, Pose.Trick),
        [(0, 33)] = new("巫女拒绝采访", Pose.Trick, Pose.Special, Pose.Special, Pose.Flourish),
        [(34, 35)] = new("灵魂先下班", Pose.Treasure, Pose.Special, Pose.Skill, Pose.Skill),
        [(18, 34)] = new("撑镰过河", Pose.Special, Pose.Trick, Pose.Skill, Pose.Treasure),
        [(0, 35)] = new("赛钱也要交税吗", Pose.Treasure, Pose.Skill, Pose.Treasure, Pose.Flourish),
        [(36, 37)] = new("最大的那一只", Pose.Special, Pose.Treasure, Pose.Trick, Pose.Special),
        [(19, 36)] = new("红枫也能吃吗", Pose.Special, Pose.Special, Pose.Special, Pose.Skill),
        [(38, 41)] = new("转一圈就好", Pose.Special, Pose.Skill, Pose.Special, Pose.Treasure),
        [(39, 41)] = new("等等，先别启动", Pose.Trick, Pose.Treasure, Pose.Special, Pose.Flourish),
        [(5, 40)] = new("门卫同盟", Pose.Special, Pose.Special, Pose.Special, Pose.Skill),
        [(0, 41)] = new("巫女业务竞赛", Pose.Treasure, Pose.Special, Pose.Trick, Pose.Skill),
        [(42, 43)] = new("御柱上的老搭档", Pose.Special, Pose.Special, Pose.Treasure, Pose.Trick),
        [(0, 42)] = new("信仰先放一边", Pose.Treasure, Pose.Trick, Pose.Special, Pose.Skill),
        [(12, 43)] = new("这一只不能吃", Pose.Trick, Pose.Trick, Pose.Trick, Pose.Special),
        [(41, 43)] = new("帽子戴正了", Pose.Trick, Pose.Special, Pose.Special, Pose.Skill),
        [(41, 42)] = new("御柱接力", Pose.Trick, Pose.Trick, Pose.Special, Pose.Flourish),
        [(33, 39)] = new("镜头进水了", Pose.Special, Pose.Special, Pose.Trick, Pose.Trick),
        [(39, 40)] = new("巡山自动机", Pose.Trick, Pose.Special, Pose.Special, Pose.Flourish),
        [(14, 32)] = new("还差一朵春天", Pose.Special, Pose.Special, Pose.Special, Pose.Flourish),
        [(22, 42)] = new("碰碗的规矩", Pose.Special, Pose.Special, Pose.Skill, Pose.Skill),
        [(44, 45)] = new("地面缝补术", Pose.Trick, Pose.Flourish, Pose.Treasure, Pose.Wave),
        [(46, 47)] = new("蛛丝摇篮", Pose.Special, Pose.Trick, Pose.Treasure, Pose.Flourish),
        [(39, 47)] = new("吊桥试载", Pose.Trick, Pose.Trick, Pose.Special, Pose.Skill),
        [(48, 49)] = new("这是我们家桥姬", Pose.Trick, Pose.Skill, Pose.Treasure, Pose.Trick),
        [(22, 48)] = new("多出来的一只碗", Pose.Flourish, Pose.Trick, Pose.Skill, Pose.Special),
        [(22, 49)] = new("先碰角，再碰碗", Pose.Special, Pose.Treasure, Pose.Special, Pose.Trick),
        [(50, 53)] = new("这次在哪边", Pose.Special, Pose.Trick, Pose.Treasure, Pose.Treasure),
        [(48, 50)] = new("读到最后一滴", Pose.Treasure, Pose.Special, Pose.Special, Pose.Skill),
        [(50, 51)] = new("今天捡到了宝贝", Pose.Trick, Pose.Skill, Pose.Treasure, Pose.Skill),
        [(51, 52)] = new("点心俯冲", Pose.Special, Pose.Special, Pose.Skill, Pose.Treasure),
        [(12, 51)] = new("四条尾巴一个点", Pose.Special, Pose.Trick, Pose.Skill, Pose.Special),
        [(50, 52)] = new("这颗太阳送给你", Pose.Special, Pose.Special, Pose.Treasure, Pose.Flourish),
        [(4, 52)] = new("热水哪里来", Pose.Special, Pose.Special, Pose.Skill, Pose.Treasure),
        [(10, 53)] = new("数到三再吓", Pose.Skill, Pose.Special, Pose.Treasure, Pose.Trick),
        [(54, 58)] = new("请抬一下这只手", Pose.Trick, Pose.Treasure, Pose.Special, Pose.Skill),
        [(12, 54)] = new("猫被包围了", Pose.Trick, Pose.Special, Pose.Trick, Pose.Trick),
        [(56, 59)] = new("也摸摸云山", Pose.Treasure, Pose.Special, Pose.Skill, Pose.Skill),
        [(57, 59)] = new("先上岸吃饭", Pose.Trick, Pose.Treasure, Pose.Trick, Pose.Skill),
        [(56, 57)] = new("云也算超载", Pose.Trick, Pose.Special, Pose.Trick, Pose.Skill),
        [(58, 59)] = new("讲到兴头上", Pose.Special, Pose.Treasure, Pose.Skill, Pose.Skill),
        [(59, 60)] = new("寺里有两个住持", Pose.Trick, Pose.Special, Pose.Trick, Pose.Skill),
        [(44, 55)] = new("舌头别伸太高", Pose.Special, Pose.Trick, Pose.Trick, Pose.Skill),
        [(0, 45)] = new("这次自己修", Pose.Trick, Pose.Treasure, Pose.Treasure, Pose.Special),
        [(46, 55)] = new("吊桶降落伞", Pose.Trick, Pose.Treasure, Pose.Trick, Pose.Skill),
        [(55, 60)] = new("吓人要有气势", Pose.Special, Pose.Skill, Pose.Trick, Pose.Special),
        [(34, 57)] = new("摆渡也要收船票", Pose.Special, Pose.Special, Pose.Special, Pose.Treasure),
        [(42, 52)] = new("今天的太阳归你管", Pose.Treasure, Pose.Special, Pose.Trick, Pose.Treasure),
        [(33, 61)] = new("头条是你", Pose.Skill, Pose.Special, Pose.Treasure, Pose.Flourish),
        [(40, 61)] = new("最后一格是肉垫", Pose.Special, Pose.Treasure, Pose.Treasure, Pose.Special),
        [(4, 62)] = new("消失的冰棍", Pose.Flourish, Pose.Skill, Pose.Special, Pose.Treasure),
        [(63, 65)] = new("山谷静音键", Pose.Treasure, Pose.Skill, Pose.Skill, Pose.Treasure),
        [(54, 64)] = new("两枚雷达", Pose.Treasure, Pose.Flourish, Pose.Special, Pose.Skill),
        [(24, 65)] = new("山谷摇滚", Pose.Skill, Pose.Treasure, Pose.Flourish, Pose.Special),
        [(59, 65)] = new("扫出一支歌", Pose.Flourish, Pose.Treasure, Pose.Skill, Pose.Treasure),
        [(16, 65)] = new("再高一点", Pose.Special, Pose.Flourish, Pose.Skill, Pose.Treasure),
        [(55, 65)] = new("惊吓回力镖", Pose.Treasure, Pose.Skill, Pose.Flourish, Pose.Treasure),
        [(60, 65)] = new("飞碟传声筒", Pose.Special, Pose.Skill, Pose.Treasure, Pose.Trick),
        [(66, 67)] = new("再藏一块", Pose.Treasure, Pose.Trick, Pose.Treasure, Pose.Treasure),
        [(67, 70)] = new("隔墙有耳", Pose.Special, Pose.Treasure, Pose.Flourish, Pose.Treasure),
        [(68, 69)] = new("闪电陀螺", Pose.Trick, Pose.Skill, Pose.Skill, Pose.Treasure),
        [(68, 70)] = new("左右都得罚", Pose.Treasure, Pose.Treasure, Pose.Trick, Pose.Special),
        [(69, 70)] = new("新盘呈上", Pose.Special, Pose.Treasure, Pose.Flourish, Pose.Treasure),
        [(59, 70)] = new("糕点法会", Pose.Treasure, Pose.Treasure, Pose.Skill, Pose.Special),
        [(56, 70)] = new("云山也想听", Pose.Trick, Pose.Skill, Pose.Treasure, Pose.Flourish),
        [(70, 71)] = new("狸猫参谋", Pose.Skill, Pose.Treasure, Pose.Special, Pose.Treasure),
        [(0, 71)] = new("尾巴露出来了", Pose.Skill, Pose.Trick, Pose.Treasure, Pose.Skill),
        [(53, 72)] = new("借我一张笑脸", Pose.Treasure, Pose.Treasure, Pose.Flourish, Pose.Special),
        [(0, 72)] = new("祭典临时搭档", Pose.Trick, Pose.Skill, Pose.Flourish, Pose.Treasure),
        [(24, 73)] = new("菜单上没有你", Pose.Flourish, Pose.Trick, Pose.Special, Pose.Treasure),
        [(55, 74)] = new("飞头接力", Pose.Treasure, Pose.Skill, Pose.Special, Pose.Treasure),
        [(25, 75)] = new("满月别针", Pose.Treasure, Pose.Skill, Pose.Treasure, Pose.Treasure),
        [(40, 75)] = new("不是同类", Pose.Skill, Pose.Flourish, Pose.Treasure, Pose.Trick),
        [(30, 75)] = new("竹林借火", Pose.Treasure, Pose.Flourish, Pose.Special, Pose.Treasure),
        [(76, 77)] = new("换件乐器试试", Pose.Skill, Pose.Flourish, Pose.Treasure, Pose.Special),
        [(78, 79)] = new("公主饶命", Pose.Skill, Pose.Treasure, Pose.Trick, Pose.Special),
        [(0, 79)] = new("捞起小公主", Pose.Treasure, Pose.Skill, Pose.Treasure, Pose.Treasure),
        [(44, 80)] = new("羽衣接地", Pose.Flourish, Pose.Treasure, Pose.Special, Pose.Trick),
        [(53, 81)] = new("空气也会鼓掌", Pose.Treasure, Pose.Treasure, Pose.Flourish, Pose.Skill),
        [(0, 82)] = new("今天喝这个", Pose.Skill, Pose.Treasure, Pose.Treasure, Pose.Trick),
        [(35, 82)] = new("说教接力", Pose.Skill, Pose.Trick, Pose.Treasure, Pose.Special),
        [(83, 84)] = new("一颗就收买了", Pose.Trick, Pose.Treasure, Pose.Special, Pose.Treasure),
        [(26, 84)] = new("好运套餐", Pose.Treasure, Pose.Skill, Pose.Treasure, Pose.Flourish),
        [(29, 85)] = new("再睡五分钟", Pose.Treasure, Pose.Flourish, Pose.Special, Pose.Treasure),
        [(27, 86)] = new("纸上的敬礼", Pose.Treasure, Pose.Treasure, Pose.Flourish, Pose.Treasure),
        [(35, 86)] = new("一言不发", Pose.Special, Pose.Flourish, Pose.Treasure, Pose.Treasure),
        [(87, 88)] = new("帽尖的小火星", Pose.Skill, Pose.Trick, Pose.Treasure, Pose.Flourish),
        [(4, 87)] = new("冰火平局", Pose.Flourish, Pose.Treasure, Pose.Special, Pose.Treasure),
        [(88, 89)] = new("送你一颗月亮", Pose.Treasure, Pose.Skill, Pose.Flourish, Pose.Trick),
        [(87, 89)] = new("地狱优秀员工", Pose.Skill, Pose.Flourish, Pose.Treasure, Pose.Skill),
    };
    static (int, int) Key(int a, int b) => (Math.Min(a, b), Math.Max(a, b));
    public static bool Has(int a,int b) => Chase.Written(a,b);
    public static string List => "任意两位不同角色可点播。★ 为定制剧情，其余为即兴。\n" +
        string.Join("　", Chase.Duets.Select(c=>"★"+string.Join("+",c.Ids.Select(i=>Roster.Names[i]))))+
        "\n群像　"+string.Join("　",Chase.Groups.Select(c=>c.Key+" "+c.Title));
    readonly Dictionary<(int, int), double> near = new(), cooldown = new();
    readonly List<(Pet actor, Pose start, Pose end)> cast = [];
    double secondCue, nextStory, nextTrio;
    internal static readonly Dictionary<string,int[]> Groups = Chase.Groups.ToDictionary(c=>c.Command,c=>c.Ids);
    internal static int MissingPartner(IEnumerable<int> available, int previous)
    {
        var present = available.ToHashSet();
        foreach (var ids in Groups.Values.Where(ids=>ids.Length==3))
        {
            var absent = ids.Where(id => !present.Contains(id)).ToArray();
            if (absent.Length == 1 && absent[0] != previous) return absent[0];
        }
        return -1;
    }
    public Action<Chase>? Finished;
    Chase? active;
    Performance? performance;
    double opening;
    int lastBeat;
    public string Name { get; private set; } = "";
    public bool Playing => performance != null || cast.Count > 0;
    public void Present() => performance?.Present();
    public bool Includes(Pet p) => p.F.OnStage || cast.Any(c => c.actor == p);
    public void Cancel()
    {
        performance?.Stop(); performance = null; active=null;
        cast.Clear(); Name = ""; near.Clear();
    }
    bool Begin(Chase script,Pet[] members, List<Pet> pets, double now)
    {
        performance = Performance.Prepare(script,members, pets);
        if (performance == null) return false;
        active=script;
        opening = now; lastBeat = 0;
        performance.Apply(0);
        return true;
    }
    void Play(Pet p, Pose start, Pose end)
    {
        p.F.PlayPair(start, p.ScreenArea);
        cast.Add((p, start, end));
    }
    void Exchange(Pet a, Pet b, double now, List<Pet> pets)
    {
        if (a.Id > b.Id) (a, b) = (b, a);
        var key = (a.Id, b.Id);
        var score=Chase.PairFor(a.Id,b.Id);
        a.B.Direction=a.B.X<b.B.X?1:-1;
        b.B.Direction=-a.B.Direction;
        Name=score.Title;
        if(!Begin(score,[a,b],pets,now))
        {
            var story=scripts.GetValueOrDefault(key) ?? new Duo(score.Title,Pose.Think,Pose.Wave,Pose.Wave,Pose.Hum);
            Play(a,story.First,story.EndA); Play(b,story.Reply,story.EndB);
        }
        cooldown[key] = now + Random.Shared.Next(90, 181);
    }
    void Group(Chase scene,Pet[] group,double now,List<Pet> pets,int limit)
    {
        Name=scene.Title;
        nextTrio=now+(limit<=3?1800:Random.Shared.Next(200,301));
        if(Begin(scene,group,pets,now))return;
        foreach(var p in group)
        {
            var (first,last)=p.Id switch {
                1 or 7 => (Pose.Treasure,Pose.Trick), 8 or 21 => (Pose.Skill,Pose.Treasure),
                18 or 20 => (Pose.Special,Pose.Wave), 26 or 12 => (Pose.Trick,Pose.Skill),
                27 => (Pose.Treasure,Pose.Wave), 31 or 36 => (Pose.Trick,Pose.Special),
                32 or 35 or 40 => (Pose.Special,Pose.Skill), 33 or 41 => (Pose.Skill,Pose.Special),
                34 or 43 => (Pose.Special,Pose.Treasure), 37 or 38 => (Pose.Special,Pose.Flourish),
                39 => (Pose.Trick,Pose.Special), 42 => (Pose.Treasure,Pose.Trick),
                44 or 47 or 57 => (Pose.Special,Pose.Flourish), 45 or 53 => (Pose.Trick,Pose.Treasure),
                46 or 55 or 60 => (Pose.Special,Pose.Skill), 48 or 51 or 54 => (Pose.Trick,Pose.Wave),
                49 or 52 or 58 => (Pose.Special,Pose.Trick), 50 or 56 or 59 => (Pose.Treasure,Pose.Skill),
                _ => (Pose.Trick,Pose.Flourish)
            };
            Play(p,first,last);
        }
    }
    internal bool CanGather(double now)=>!Playing && now>=nextTrio && now>=nextStory;
    bool TryGroup(List<Pet> pets,double now,int limit,Climate climate)
    {
        if(now<nextTrio || pets.Count<3)return false;
        var free=pets.Where(p=>p.Idle && p.F.Age>=3.8 && p.Remaining>9 &&
            (limit>3 || p.B.Y>=p.ScreenArea.Top+.75*p.ScreenArea.Height)).ToArray();
        bool Together(Pet[] g) => g.Length>=3 && g.All(p=>p.ScreenArea==g[0].ScreenArea &&
            g.All(q=>double.Hypot(p.B.X-q.B.X,p.B.Y-q.B.Y)<=300));
        bool Overheard(Pet[] group)=> pets.Any(p=>p.Free && p.Id is 9 or 19 or 28 or 29 &&
            p.ScreenArea==group[0].ScreenArea && group.Any(q=>double.Hypot(p.B.X-q.B.X,p.B.Y-q.B.Y)<160));
        // Prefer the full company over a shorter arrangement with the same leads.
        foreach(var play in Chase.Groups.OrderByDescending(c=>c.Ids.Length))
        {
            var group=free.Where(p=>play.Ids.Contains(p.Id)).ToArray();
            if(group.Length!=play.Ids.Length || !Together(group))continue;
            if(play.Key=="garden" && !climate.GardenSeason || play.Key=="rivals" && !climate.FestivalDay)continue;
            if(play.Key is "breaktime" or "staff" && Overheard(group))continue;
            if(play.Key is "supper" or "market" or "diner" && !climate.Evening)continue;
            if(play.Key=="prank" && climate.Reaction==Pose.Rain)continue;
            if(play.Key is "tea" or "manor" && !climate.TeaTime && group.Any(p=>p.F.Age<5))continue;
            if(play.Key=="tea" && Together(free.Where(p=>p.Id is >=5 and <=10).ToArray()) && free.Count(p=>p.Id is >=5 and <=10)>3)continue;
            if(play.Key=="clinic" && Together(free.Where(p=>p.Id is >=25 and <=30).ToArray()) && free.Count(p=>p.Id is >=25 and <=30)>3)continue;
            Group(play,group,now,pets,limit);
            return true;
        }
        // Seija's own flip is on the stage layer. Both partners keep their
        // actual sprites, so she can interrupt any scripted pair.
        var seija=free.FirstOrDefault(p=>p.Id==78);
        if(seija!=null && free.Length>=3)
        {
            var candidates=free.Where(p=>p!=seija).OrderBy(p=>p.Id).ToArray();
            foreach(var a in candidates)foreach(var b in candidates)
            {
                if(a.Id>=b.Id || !Chase.Written(a.Id,b.Id) || now<cooldown.GetValueOrDefault((a.Id,b.Id))
                   || !Together([a,b,seija]))continue;
                var play=Chase.Groups.Single(c=>c.Key=="reverse") with { Ids=[a.Id,b.Id,78] };
                Group(play,[a,b,seija],now,pets,limit);
                cooldown[(a.Id,b.Id)]=now+300;
                return true;
            }
        }
        // In smaller colonies the bell can ring with empty places.
        foreach(string key in Chase.VariableGroups)
        {
            var guests=free.Where(p=>Chase.Member(key,p.Id))
                           .OrderBy(p=>p.Id).ToArray();
            if(!Together(guests))continue;
            var ids=guests.Select(p=>p.Id).ToArray();
            if(!Chase.Fits(key,ids))continue;
            var play=Chase.Groups.First(c=>c.Key==key);
            Group(play with { Ids=ids },guests,now,pets,limit);
            return true;
        }
        foreach(bool tea in new[]{true,false})
        {
            var guests=free.Where(p=>tea?p.Id is >=5 and <=10:p.Id is >=25 and <=30).ToArray();
            if(!Together(guests) || (!tea && guests.Count(p=>p.Id is >=26 and <=29)<3))continue;
            if(tea && !climate.TeaTime && guests.Any(p=>p.F.Age<5))continue;
            // Cast stand-ins in the available seats, with extra guests at the wings.
            var lead=Chase.Groups.First(c=>c.Key==(tea?(guests.Length>3?"manor":"tea"):"clinic"));
            var ids=lead.Ids.Intersect(guests.Select(p=>p.Id)).Concat(guests.Select(p=>p.Id).Except(lead.Ids)).ToArray();
            Group(lead with { Ids=ids },guests,now,pets,limit);
            return true;
        }
        return false;
    }
    public void Tick(List<Pet> pets, double now, double dt, int limit, Climate climate, bool canPlay, int[]? request)
    {
        if (performance != null)
        {
            int beat = (int)((now - opening) * 10 + 1e-7);
            if (!performance.Intact) { Cancel(); return; }
            if (beat >= performance.Length)
            {
                if(active!=null)Finished?.Invoke(active);
                Cancel();return;
            }
            if (beat != lastBeat) performance.Apply(lastBeat = beat);
            return;
        }
        if (Playing)
        {
            if (cast.Any(c => !c.actor.Free || c.actor.IsDisposed || c.actor.F.State != c.start)) { Cancel(); return; }
            if (now >= secondCue)
            {
                foreach (var c in cast) c.actor.F.PlayPair(c.end, c.actor.ScreenArea);
                Cancel();
            }
            return;
        }
        if (request != null)
        {
            var group = request.Select(id => pets.First(p => p.Id == id)).ToArray();
            if (group.Length == 2) Exchange(group[0], group[1], now, pets);
            else if (Chase.Find(request) is Chase score) Group(score,group,now,pets,limit);
        }
        else
        {
            if (climate.Quiet || now < nextStory) { near.Clear(); return; }
            if(!(canPlay && (TryGroup(pets,now,limit,climate) || TryDream(pets,now)))) foreach(var duet in Chase.Duets)
            {
                var key=(duet.Ids[0],duet.Ids[1]);
                var a = pets.FirstOrDefault(p => p.Id == key.Item1);
                var b = pets.FirstOrDefault(p => p.Id == key.Item2);
                if (a == null || b == null || !a.Idle || !b.Idle || a.ScreenArea!=b.ScreenArea || Math.Min(a.Remaining, b.Remaining) < 8 ||
                    now < cooldown.GetValueOrDefault(key) || double.Hypot(a.B.X - b.B.X, a.B.Y - b.B.Y) >= 120)
                {
                    near.Remove(key);
                    continue;
                }
                near[key] = near.GetValueOrDefault(key) + dt;
                if (canPlay && near[key] >= 4) { Exchange(a, b, now, pets); break; }
            }
        }
        if (Playing) { secondCue = now + 1.55; nextStory = now + 90; near.Clear(); }
    }
    bool TryDream(List<Pet> pets,double now)
    {
        var doremy=pets.FirstOrDefault(p=>p.Id==85 && p.Idle && p.Remaining>9);
        if(doremy==null)return false;
        var sleeper=pets.FirstOrDefault(p=>p.Id!=85 && p.Free && !p.F.OnStage && p.F.State==Pose.Nap &&
            p.F.Age>=.7 && p.Remaining>9 && p.ScreenArea==doremy.ScreenArea &&
            double.Hypot(p.B.X-doremy.B.X,p.B.Y-doremy.B.Y)<210);
        if(sleeper==null)return false;
        var key=(Math.Min(85,sleeper.Id),Math.Max(85,sleeper.Id));
        if(now<cooldown.GetValueOrDefault(key))return false;
        var scene=Chase.PairFor(29,85) with {Ids=[sleeper.Id,85]};
        if(!Begin(scene,[sleeper,doremy],pets,now))return false;
        Name=scene.Title; cooldown[key]=now+180; return true;
    }
}
