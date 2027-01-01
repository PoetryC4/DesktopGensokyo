// A scene has a single stage clock. The cast uses native pets, while all the
// flying objects, sets and hand-offs share one transparent foreground.
using System.Text.Json;
using System.Text.Json.Serialization;

enum Accent
{
    None, Stars, Book, Wind, Frost, Hearts, Watch, Sugar, Alarm,
    Notes, Stow, Fetch, Retrieve, HandBack, Fluster, Seal, Leaves,
    TeaTray, Sip, BatThought, ButterflyThought, PotionThought, Sigh, Smile
}

readonly record struct Cue(int X, int Y, int Face, Pose Pose, int Beat = 0, int Cel = -1, bool Hide = false)
{
    public int Frame(int id) => Cel >= 0 ? Cel : Animations.CueFrame(Pose, Beat * .1, id);
}

enum Section { Scarlet, Spring, Night, Guests, Ensemble, Improvised, Mountain, Lotus, Gallery, Crossroads }
sealed record Chase(string Key, string Title, string Caption, Section Section, params int[] Ids)
{
    public const int Beats = 64;
    public string Command => Ids.Length == 2 ? "link " + string.Join(" ", Ids.Select(i => Roster.Names[i])) : Key;
    public static readonly Chase[] All = Catalog().ToArray();
    public static readonly Chase[] Groups = All.Where(c => c.Ids.Length > 2).ToArray();
    public static readonly Chase[] Duets = All.Where(c => c.Ids.Length == 2 && c.Section != Section.Improvised).ToArray();
    public static readonly Chase[] Jam = All.Where(c => c.Section == Section.Improvised).ToArray();
    static readonly Dictionary<(int,int),Chase> pairs = Duets.ToDictionary(c => (c.Ids[0],c.Ids[1]));
    public static bool Written(int a,int b) => pairs.ContainsKey((Math.Min(a,b),Math.Max(a,b)));
    public static Chase PairFor(int a,int b)
    {
        if (a>b) (a,b)=(b,a);
        if (a<0 || b>=Roster.Count || a==b) throw new ArgumentOutOfRangeException(nameof(a));
        if (pairs.TryGetValue((a,b),out var scripted)) return scripted;
        return Jam[(a*31+b)%Jam.Length] with { Ids=[a,b] };
    }
    public static Chase? Find(IEnumerable<int> cast)
    {
        var ids=cast.Order().ToArray();
        if (ids.Length==2 && ids[0]!=ids[1]) return PairFor(ids[0],ids[1]);
        var exact=Groups.FirstOrDefault(c=>c.Ids.Order().SequenceEqual(ids));
        if(exact!=null)return exact;
        foreach(var key in VariableGroups)
            if(Fits(key,ids))return Groups.Single(c=>c.Key==key) with { Ids=ids };
        return null;
    }
    internal static readonly string[] VariableGroups=["palace","dawn","sutra","council","fairies","moon"];
    internal static bool Member(string key,int id)=>key switch{
        "palace"=>id is >=50 and <=53,
        "sutra"=>id is >=54 and <=60,
        "dawn"=>id is >=54 and <=60 or 65,
        "council"=>id is >=66 and <=70,
        "fairies"=>id is 3 or 4 or 62 or 63 or 64 or 87,
        "moon"=>id is 27 or 83 or 84 or 86 or 87 or 88 or 89,
        _=>false
    };
    internal static bool Fits(string key,int[] ids) =>
        ids.Length is >=3 and <=6 && ids.SequenceEqual(ids.Distinct().Order()) &&
        ids.All(id=>Member(key,id)) && key switch{
            "palace"=>true,
            "sutra"=>ids.Contains(59),
            "dawn"=>ids.Contains(59) && ids.Contains(65),
            "council"=>ids.Contains(70),
            "fairies"=>ids.Length>=4,
            "moon"=>ids.Contains(88) && ids[0]<87,
            _=>false
        };

    static IEnumerable<Chase> Catalog()
    {
        static Chase Pair(int a,int b,Section s,(string title,string caption) name) =>
            new($"duet{a:00}x{b:00}",name.title,name.caption,s,a,b);
        foreach (var (a,b) in new (int,int)[] { (0,1), (1,6), (1,7), (1,10), (2,4), (3,4), (5,8), (6,7), (7,9), (8,9), (9,10), (5,12), (1,8), (3,10) })
            yield return Pair(a,b,Section.Scarlet,StageArt.ScarletLabel(a,b));
        foreach (var (a,b) in new (int,int)[] { (1,13), (3,14), (4,11), (7,13), (8,18), (11,14), (12,20), (12,21), (15,16), (15,17), (16,17), (18,19), (19,21), (20,21), (14,19), (15,19), (0,20) })
            yield return Pair(a,b,Section.Spring,StageArt.SpringLabel(a,b));
        foreach (var (a,b) in new (int,int)[] { (0,22), (21,22), (22,24), (4,23), (23,24), (19,24), (25,30), (4,25), (26,27), (26,28), (27,28), (28,29), (28,30), (29,30), (17,24), (12,26), (2,24), (18,27) })
            yield return Pair(a,b,Section.Night,StageArt.NightLabel(a,b));
        yield return Pair(0,21,Section.Guests,("贤者与巫女","隙间先递来一杯茶，又递出一张罚单。灵梦拿御币戳了回去，另一端却开在紫头上。"));
        yield return Pair(8,27,Section.Guests,("耳朵也要休假","咲夜让茶滴停在半空。铃仙用耳朵接住漏网的那一滴，两人同时松了口气。"));
        yield return new("tea","红魔馆下午茶","咲夜按停时间，布好茶桌。芙兰把方糖垒成尖塔，一指弹飞。姐姐的茶杯差点落地。",Section.Ensemble,8,9,10);
        yield return new("concert","骚灵三重奏","大姐提弓，二姐抢拍，莉莉卡翻着白眼救场。三条各跑各的旋律居然合拍了，连幽灵都来安可。",Section.Ensemble,15,16,17);
        yield return new("family","八云一家","蓝一边拨算盘一边哄橙入睡。躺椅上的紫悄悄开了一道隙间，伸手捏了捏猫耳。",Section.Ensemble,12,20,21);
        yield return new("market","萤火夜市","莉格露点起灯，萃香踩着夜雀的歌声端碗。酒葫芦一晃，萤火也跟着打起拍子。",Section.Ensemble,22,23,24);
        yield return new("clinic","兔子工坊","帝往药罐里塞了胡萝卜，还想躲到永琳背后。铃仙刚告完状，两只兔子就一人分到一根药杵。",Section.Ensemble,26,27,28);
        yield return new("bookclub","魔法使读书会","魔理沙把书往帽子里一塞。帕秋莉只咳了一声，上海人偶已把书从帽檐底下拖了出来。",Section.Ensemble,1,7,13);
        yield return new("breaktime","从者劳模茶会","妖梦一边比划一边诉苦，铃仙捂住耳朵，咲夜默默续茶。三个人一起回头、叹气，又一起笑出来。",Section.Ensemble,8,18,27);
        yield return new("feast","宴会蹭饭","萃香和幽幽子盯上最后一串烤肉。妖梦拔刀劝架，一刀切出三份，连半灵也来分一口。",Section.Ensemble,18,19,22);
        yield return new("game","永远亭日常","公主拉两只兔子打游戏，输家去捣药。帝偷偷扯动摇杆，铃仙追着萝卜满场跑。",Section.Ensemble,26,27,29);
        yield return new("manor","红魔馆全席","美铃靠着桌沿睡着，小恶魔抱壶飞奔，帕秋莉合书躲太阳。方糖塔炸开，咲夜时停救回整桌红茶。",Section.Ensemble,5,6,7,8,9,10);
        yield return new("medical","永远亭诊疗所","慧音拉妹红复查，辉夜在候诊椅上打游戏。帝碰翻神秘药瓶，诊室里的六个人都换了颜色。",Section.Ensemble,25,26,27,28,29,30);
        yield return new("orchestra","白玉楼联合公演","幽幽子在樱花雨里挥扇点曲，骚灵三姐妹把五线谱搭到半空，幽灵听众一排排升起。",Section.Ensemble,15,16,17,19);
        yield return new("supper","夜雀食堂","萤火虫点灯，萃香碰杯，幽幽子循香飘来。米斯蒂娅越烤越快，钱箱里却只剩竹签。",Section.Ensemble,19,22,23,24);
        yield return new("library","图书馆防盗警报","小恶魔封住书架，帕秋莉锁上魔法阵。爱丽丝的人偶在帽子里翻出了最后一本书。",Section.Ensemble,1,6,7,13);
        yield return new("staff","下班以后","蓝和小恶魔匆匆赶到。五位从者互换工作，把茶点沿着长桌传了一圈，才想起今天放假。",Section.Ensemble,6,8,18,20,27);
        yield return new("arcade","永远亭裁判席","帝的作弊机关被永琳抓个正着。裁判一亮红牌，三位玩家全被派去捣药。",Section.Ensemble,26,27,28,29);
        yield return Pair(31,32,Section.Mountain,("伞下的铃兰","风把铃兰吹弯了。幽香把伞留在花田，放下热茶退开几步，铃兰后伸出一双小手。"));
        yield return Pair(13,31,Section.Mountain,("上海先坐下","梅蒂欣没敢接花。爱丽丝剪断一根细线，让上海人偶落下来，坐在她身边等花开。"));
        yield return Pair(0,32,Section.Mountain,("一符换一花","御币抢先，阳伞接招。一张符札沿着伞沿兜遍整圈，回到灵梦手中时已变成向日葵。"));
        yield return Pair(33,40,Section.Mountain,("加急跑腿","一声哨响，椛跳下岗楼。文把整沓任务塞进她怀里，人却借着交接的劲飞了出去。"));
        yield return Pair(0,33,Section.Mountain,("巫女拒绝采访","文贴地掠过，急转身抢拍。灵梦连甩三张符札，第四张飞回来的居然是当天的号外。"));
        yield return Pair(34,35,Section.Mountain,("灵魂先下班","小町点头点到魂都溜走了。映姬追上去举棒一敲，差点跌进小船，小町赶紧接住她递上茶。"));
        yield return Pair(18,34,Section.Mountain,("撑镰过河","小町拿长镰当撑杆，妖梦拔鞘招架。两人交换河岸，谁也不打了，坐下吃一串团子。"));
        yield return Pair(0,35,Section.Mountain,("赛钱也要交税吗","映姬展开长长的税单，灵梦把赛钱箱翻过来。唯一一枚铜板在天平两端跳个不停。"));
        yield return Pair(36,37,Section.Mountain,("最大的那一只","穰子的薯筐一路漏，静叶一路捡。到了摊前，穰子回身把最大、最烫的一只塞给姐姐。"));
        yield return Pair(19,36,Section.Mountain,("红枫也能吃吗","幽幽子把红叶当成点心，静叶卷起整片枫毯。看她失望的样子，又挑了最红的一片送过去。"));
        yield return Pair(38,41,Section.Mountain,("转一圈就好","早苗捧着供品上山。雏高兴得转了一圈，早苗跟着转了十圈，两人坐在台阶上一起数星星。"));
        yield return Pair(39,41,Section.Mountain,("等等，先别启动","荷取才接好一根线，早苗就按下开关。非想天则一拳冲天，蒸汽散去还多了两颗螺丝。"));
        yield return Pair(5,40,Section.Mountain,("门卫同盟","美铃和椛隔着门柱点头，背靠背睡着了。怀表和快门同时响起，两人弹起来立正。"));
        yield return Pair(0,41,Section.Mountain,("巫女业务竞赛","灵梦摇铃，早苗撒传单，信仰条一路顶到头。萃香闯进来，一手一个拉去喝酒。"));
        yield return Pair(42,43,Section.Mountain,("御柱上的老搭档","争完神社预算，诹访子跳到柱顶戳神奈子的脸。早苗扫地经过，两位神明立刻装乖。"));
        yield return Pair(0,42,Section.Mountain,("信仰先放一边","神奈子搬来整座讲台，灵梦当场打了个哈欠。换成一大碗酒，她倒是抢先伸出了手。"));
        yield return Pair(12,43,Section.Mountain,("这一只不能吃","橙扑向荷叶，青蛙已经跳到诹访子手中。一条鱼干划过，两条尾巴立刻掉头。"));
        yield return Pair(41,43,Section.Mountain,("帽子戴正了","早苗蹲下给诹访子系好围巾。帽子眨眨眼，指向山的那一头，早苗只好跑去买第二条。"));
        yield return Pair(41,42,Section.Mountain,("御柱接力","早苗用足力气举起御柱。神奈子单手接住，一扭一插，给她搭出了一座新鸟居。"));
        yield return Pair(33,39,Section.Mountain,("镜头进水了","文追拍荷取的喷水背包。镜头里先有一道彩虹，下一秒，整台相机都在冒水泡。"));
        yield return Pair(39,40,Section.Mountain,("巡山自动机","荷取教机关哨兵敬礼，椛跟着验收。发条转过头，机器追着自己射出的黄瓜跑。"));
        yield return Pair(14,32,Section.Mountain,("还差一朵春天","莉莉白追赶花期，幽香举起阳伞，唤醒最后一株向日葵。春告精灵摘走一颗种子。"));
        yield return Pair(22,42,Section.Mountain,("碰碗的规矩","萃香拿酒葫芦碰上神奈子的大碗，一圈酒花震得御柱歪倒，神奈子一脚踢回原位。"));
        yield return new("harvest","丰收宴","穰子刚烤好一筐红薯，幽幽子已经吃到倒数第二只。萃香眼疾手快，用酒碗扣住最后一只。",Section.Ensemble,19,22,37);
        yield return new("misfortune","厄运交接","雏把纸人放上渡船，船身越压越低。小町刚想卸货，映姬已经举起了棒，三人只好一起拉。",Section.Ensemble,34,35,38);
        yield return new("mountain","妖怪山同事","荷取推销会拍照的喷水背包，文按下快门，椛举盾救场。三个人蹲在路边，一人一根黄瓜。",Section.Ensemble,33,39,40);
        yield return new("moriya","守矢一家","早苗跑前跑后发传单，诹访子骑蛙拆台。两位神明把早苗拉回正中间，五张传单飞进了全家福。",Section.Ensemble,41,42,43);
        yield return new("garden","花田与毒人偶","莉莉白撒下春樱，静叶铺好枫径。梅蒂欣探出头时，幽香忽然站了起来。是谁踩了她的花？",Section.Ensemble,14,31,32,36);
        yield return new("press","记者也会上头条","文俯冲追问灵梦，荷取卖起防偷拍斗篷。椛举盾一挡，飞回来的相机正好拍下了记者。",Section.Ensemble,0,33,39,40);
        yield return new("rivals","巫女大赛颁奖照","信仰条还没分出高下，萃香已经扛走了两位巫女。紫打开隙间，给三个人拍了张颁奖照。",Section.Ensemble,0,21,22,41);
        yield return new("repair","借书机的漏洞","魔理沙把书递给荷取的新发明。帕秋莉轻咳，小恶魔把门一关，上海人偶已经把赃物吊了回来。",Section.Ensemble,1,6,7,13,39);
        yield return new("patrol","双岗突击检查","文拎着相机，咲夜按下怀表。美铃和椛一个闪身换了岗，却没来得及藏好枕头。",Section.Ensemble,5,8,33,40);
        yield return new("festival","山顶的丰收祭","秋姐妹带来一筐新薯，雏转着纸人领舞。早苗的传单乘风而来，诹访子的青蛙驮着红薯跑了。",Section.Ensemble,36,37,38,41,42,43);
        yield return Pair(44,45,Section.Lotus,("地面缝补术","要石砸穿了地板，衣玖路过一拦，牵起电光来缝地缝。天子把帽子上的桃子递过去。"));
        yield return Pair(46,47,Section.Lotus,("蛛丝摇篮","吊桶撞进蛛网，琪斯美探头戳破一格。山女拆了重织，给桶系上一圈会发光的蝴蝶结。"));
        yield return Pair(39,47,Section.Lotus,("吊桥试载","山女用一根蛛丝托住整台发动机。荷取开到最大，桥面弹飞，回程多捞上一条鱼。"));
        yield return Pair(48,49,Section.Lotus,("这是我们家桥姬","勇仪把帕露西搂到跟前，拍得人直咳嗽。桥姬嘴上冒酸泡，脚下全是爱心。"));
        yield return Pair(22,48,Section.Lotus,("多出来的一只碗","帕露西一杯苦水还没倒完，萃香把酒坛搬来挨着她坐。第二只碗碰过来，绿泡泡全红了。"));
        yield return Pair(22,49,Section.Lotus,("先碰角，再碰碗","鬼角相撞，两个酒碗飞上天。两人趁空掰了场手腕，接住碗时桌子已经裂了。"));
        yield return Pair(50,53,Section.Lotus,("这次在哪边","恋从椅背后冒头，又换到另一边。姐姐闭着眼伸出手，正好摸到那顶帽子。"));
        yield return Pair(48,50,Section.Lotus,("读到最后一滴","第三只眼看穿一串酸溜溜的念头，觉推来空杯。帕露西停了一下，替两个人斟满。"));
        yield return Pair(50,51,Section.Lotus,("今天捡到了宝贝","阿燐推着宝贝来邀功。觉端起碟子，缺的茶杯恰好就在车上。猫尾巴赶紧把它擦亮。"));
        yield return Pair(51,52,Section.Lotus,("点心俯冲","猫骑着鸟冲向闪闪发亮的点心。阿空一急烤焦了它，两人挨了一敲，坐下来分半块。"));
        yield return Pair(12,51,Section.Lotus,("四条尾巴一个点","两只猫闻闻鼻尖，追同一颗红点绕了一大圈。撞进一团毛里，干脆互相洗脸。"));
        yield return Pair(50,52,Section.Lotus,("这颗太阳送给你","阿空递来一整轮太阳，觉指指她的嘴。太阳咕噜一声下去了，嗝里还带着日珥。"));
        yield return Pair(4,52,Section.Lotus,("热水哪里来","冰柱和太阳顶在一起，水汽一路涨上天。两人还在比划谁赢了，头顶下起热水雨。"));
        yield return Pair(10,53,Section.Lotus,("数到三再吓","一人躲一角，芙兰数到二就跳出来。恋绕到她背后数了三，两人吓得一起消失。"));
        yield return Pair(54,58,Section.Lotus,("请抬一下这只手","星里里外外翻了个遍。两根探棒却齐齐指向她的袖口，一抖，宝塔掉进娜兹玲手里。"));
        yield return Pair(12,54,Section.Lotus,("猫被包围了","橙扑了个空。娜兹玲一吹哨，两支老鼠队包抄回来，给大猫系了一只铃铛。"));
        yield return Pair(56,59,Section.Lotus,("也摸摸云山","一轮跟着白莲合掌，云山悄悄低头。白莲伸手一摸，老爷子的胡子里冒出一串小云。"));
        yield return Pair(57,59,Section.Lotus,("先上岸吃饭","船长又在偷偷沉船。白莲伸手把船拽上岸，替她理好领子，揭开一碗冒着热气的饭。"));
        yield return Pair(56,57,Section.Lotus,("云也算超载","云山想搭个便船。才坐下一半，甲板就沉到了水底。水蜜笑得直冒泡。"));
        yield return Pair(58,59,Section.Lotus,("讲到兴头上","星端着宝塔听经。白莲讲到精彩处一拍肩，宝塔翻过经卷，险险落在两只手上。"));
        yield return Pair(59,60,Section.Lotus,("寺里有两个住持","鵺变出第二个白莲，一举一动都学得像。真住持绕到背后一拍肩，牵走了一团黑雾。"));
        yield return Pair(44,55,Section.Lotus,("舌头别伸太高","小伞一吐舌，雷就追着伞跑。衣玖甩开羽衣引走闪电，在伞上挂了一串星灯。"));
        yield return Pair(0,45,Section.Lotus,("这次自己修","天子一脚踩歪鸟居，灵梦递来一把锤子。要石打下两根新柱，赛钱箱也被钉牢了。"));
        yield return Pair(46,55,Section.Lotus,("吊桶降落伞","吊绳忽然断了，小伞冲上去撑开大伞。桶落了地，舌头还挂在绳上。"));
        yield return Pair(55,60,Section.Lotus,("吓人要有气势","鵺给唐伞配了一张吞天大嘴。小伞回头看了一眼，立刻连人带伞跳回鵺怀里。"));
        yield return Pair(34,57,Section.Lotus,("摆渡也要收船票","两船相向，水蜜丢锚把渡船勾来。小町伸出手，一排幽灵挨个交了船钱。"));
        yield return Pair(42,52,Section.Lotus,("今天的太阳归你管","神奈子把日轮交给阿空。第一圈就脱了轨，绕着两人跑了一圈才稳稳落回炮口。"));
        yield return new("toast","修御柱的秘诀","三只大碗一碰，御柱斜了。神奈子登台讲解，两个鬼早已拿碗把柱脚给垫平了。",Section.Ensemble,22,42,49);
        yield return new("peach","鬼宴的不速之客","天子捧桃混进酒席，连干三碗，踩上要石开始演讲。两位鬼一人一边把她按了回去。",Section.Ensemble,22,45,49);
        yield return new("scare","吓人研究会","桶里探头，伞下吐舌，鵺在背后添了一头巨兽。最先被吓跑的是自己人，回来还得扫院子。",Section.Ensemble,46,55,60);
        yield return new("pets","两只花脸","阿燐推来一车新战利品，阿空拖着一尾黑烟。觉叫她们站好，一手摸头，一手擦脸。",Section.Ensemble,50,51,52);
        yield return new("palace","地灵殿的点名时间","觉在椅子上训话，身后多出一顶帽子。阿燐忙着倒茶，阿空一个嗝，把刚擦好的脸又熏黑了。",Section.Ensemble,50,51,52,53);
        yield return new("sutra","多出来的蒲团","钟声一响，众人合掌。找宝塔的、玩纸船的都坐好了，怎么还有一只蒲团在逃点名？",Section.Ensemble,54,55,56,57,58,59);
        yield return new("bridge","旧地狱的末班吊车","帕露西守桥，山女铺线，勇仪转动绞盘。吊桶开到终点，捎回来一坛酒。",Section.Ensemble,46,47,48,49);
        yield return new("thunder","雷阵雨特写","文想拍一道闪电，天子干脆把雷引了下来。衣玖张开羽衣，小伞接住雨水，冲出一张彩虹照片。",Section.Ensemble,33,44,45,55);
        yield return new("sunrise","守矢第一发电站","神奈子发令，阿空升起太阳，荷取合闸送电。早苗一拉开关，山顶亮起一只巨大的青蛙。",Section.Ensemble,39,41,42,43,52);
        yield return new("treasurehunt","宝塔委托单","帝在地图上画了个叉。猫车载着两只猫追到尽头，掘出一筐萝卜，宝塔却在车底下。",Section.Ensemble,12,26,51,54,58);
        yield return Pair(33,61,Section.Gallery,("头条是你","两台相机追着同一张号外绕圈，咔嚓两声。明天报纸上登的是对方摔了个跟头。"));
        yield return Pair(40,61,Section.Gallery,("最后一格是肉垫","偷偷靠近，椛的耳朵稍一动，镜头就被爪子堵得严严实实。"));
        yield return Pair(4,62,Section.Gallery,("消失的冰棍","冰棍忽然隐身，连着小偷一起逃跑。琪露诺沿着融水追过去，终点多出一根冰棍。"));
        yield return Pair(63,65,Section.Gallery,("山谷静音键","响子对着山谷试音，露娜把回声一圈圈收进瓶子。瓶塞飞了，两人一起捂耳朵。"));
        yield return Pair(54,64,Section.Gallery,("两枚雷达","罗盘和星光指向同一处。两人挖出了玻璃珠，互相推让，最后合力磨成一颗星。"));
        yield return Pair(24,65,Section.Gallery,("山谷摇滚","夜雀弹出第一小节，响子把尾音接成长长一排。唱到最后，连灯笼也跳起来。"));
        yield return Pair(59,65,Section.Gallery,("扫出一支歌","白莲递来一把扫帚。落叶聚成高音谱号，响子的小声哼唱还是把树叶吹上了天。"));
        yield return Pair(16,65,Section.Gallery,("再高一点","小号一响，回声拉着音符爬上高音谱表。两人都挺胸吸气，吹出一只小气泡。"));
        yield return Pair(55,65,Section.Gallery,("惊吓回力镖","伞舌先扑出去，吓人的声音却沿着回声折回来，小伞一头钻进自己的伞里。"));
        yield return Pair(60,65,Section.Gallery,("飞碟传声筒","响子朝飞碟打招呼，飞碟绕一圈把声音还给她。原来是鵺在里面偷笑。"));
        yield return Pair(66,67,Section.Gallery,("再藏一块","青娥贴好符，僵尸追着点心一蹦一蹦。最后一块刚被吃掉，袖子里又落下一块。"));
        yield return Pair(67,70,Section.Gallery,("隔墙有耳","青娥隔着墙塞纸条，神子把墙转了过来。背面密密麻麻，写满了歪点子。"));
        yield return Pair(68,69,Section.Gallery,("闪电陀螺","雷光一接通，盘子在天上滚出一串火花。布都来回抢救，最终用脑袋接住它。"));
        yield return Pair(68,70,Section.Gallery,("左右都得罚","神子把怨气和偏心分别放上天平。屠自古走出去又回头，秤上多了块点心。"));
        yield return Pair(69,70,Section.Gallery,("新盘呈上","布都摆下一排风水盘，神子伸手一点，盘子叠成一朵盛开的花。"));
        yield return Pair(59,70,Section.Gallery,("糕点法会","茶桌两端经卷越堆越高，两个掌门踮起脚，越过书山交换点心。"));
        yield return Pair(56,70,Section.Gallery,("云山也想听","神子展开讲义，一轮合掌。听完一页，云山的大手忽然伸来把书翻过了头。"));
        yield return Pair(70,71,Section.Gallery,("狸猫参谋","第一张图纸是宫殿，第二张是游乐场。神子犹豫片刻，偷偷在第二张上盖印。"));
        yield return Pair(0,71,Section.Gallery,("尾巴露出来了","狸猫变出另一位巫女，灵梦一眼认出尾巴。烟散之后，地上多了赔礼的酒。"));
        yield return Pair(53,72,Section.Gallery,("借我一张笑脸","恋捧起喜面，转了半天还是戴歪。秦心帮她扶正，自己也选了一张笑脸。"));
        yield return Pair(0,72,Section.Gallery,("祭典临时搭档","灵梦总慢半拍，秦心把舞步画成一圈小花。两人踏着花瓣同时定格。"));
        yield return Pair(24,73,Section.Gallery,("菜单上没有你","烤鱼刚出摊，人鱼就潜进水底。夜雀收起竹签，换了朵花，水面终于冒出眼睛。"));
        yield return Pair(55,74,Section.Gallery,("飞头接力","脑袋飞起来，伞面接住又把它弹回去。这次身体提前等在了落点。"));
        yield return Pair(25,75,Section.Gallery,("满月别针","慧音想藏好角，影狼想藏好耳朵。一阵风吹走两条头巾，月光下谁也没藏住。"));
        yield return Pair(40,75,Section.Gallery,("不是同类","鼻尖碰鼻尖，两人同时转过身。月亮出来了，尾巴倒是很有默契。"));
        yield return Pair(30,75,Section.Gallery,("竹林借火","影狼一个喷嚏就吹灭了篝火。妹红替她披上外衣，火星在树梢重新点亮。"));
        yield return Pair(76,77,Section.Gallery,("换件乐器试试","琴和琵琶交换位置，姐妹各错一个音，目光相撞后接成一小段合奏。"));
        yield return Pair(78,79,Section.Gallery,("公主饶命","万宝槌敲下，地面翻了过来。正邪拔腿就跑，针妙丸坐着碗追上天花板。"));
        yield return Pair(0,79,Section.Gallery,("捞起小公主","灵梦捞起打转的小碗，放在矮桌上。针妙丸低头道歉，灵梦添上半块饼干。"));
        yield return Pair(44,80,Section.Gallery,("羽衣接地","衣玖的羽衣搭上鼓面，静电顺着绸缎打出一个漂亮的反拍。"));
        yield return Pair(53,81,Section.Gallery,("空气也会鼓掌","堇子高高举起卡牌，台下空空荡荡。一顶帽子浮起来，掌声比自己还响。"));
        yield return Pair(0,82,Section.Gallery,("今天喝这个","华扇把饮食清单一直铺到门口。灵梦躲进茶杯，杯底多了一包花草茶。"));
        yield return Pair(35,82,Section.Gallery,("说教接力","映姬与华扇相谈甚欢，两边卷轴一路展开。讲到最后，只剩一只兔子在做笔记。"));
        yield return Pair(83,84,Section.Gallery,("一颗就收买了","清兰抱着杵来回站岗，铃瑚推来一串团子。先摇头，再转身，手已经伸出去了。"));
        yield return Pair(26,84,Section.Gallery,("好运套餐","幸运符和团子互相砍价，柜台一合，新的招牌升了起来。"));
        yield return Pair(29,85,Section.Gallery,("再睡五分钟","噩梦从掌机里冒出来，哆来咪吞下黑气，给辉夜盖好被子，梦里开出一朵月花。"));
        yield return Pair(27,86,Section.Gallery,("纸上的敬礼","探女递来一叠公文，夹着一颗小小的心。铃仙接住它，站得比刚才还直。"));
        yield return Pair(35,86,Section.Gallery,("一言不发","映姬的卷轴越拉越长，探女的笔记越写越短。最后一页只有一个勾。"));
        yield return Pair(87,88,Section.Gallery,("帽尖的小火星","皮丝冲得太快，帽子上蹿出一团火。纯狐替她擦脸扶帽，火苗又乖乖落回手里。"));
        yield return Pair(4,87,Section.Gallery,("冰火平局","冰晶与火球擦肩而过，追着两人绕了一整圈。白汽散去，两人坐下分冰棍。"));
        yield return Pair(88,89,Section.Gallery,("送你一颗月亮","赫卡提亚把最大的一颗月亮推过茶桌。纯狐一碰，裂缝里钻出一只兔子。"));
        yield return Pair(87,89,Section.Gallery,("地狱优秀员工","皮丝举火炬冲来交差。三个星球在头上排成奖章，女神顺手揉乱了她的帽子。"));
        yield return new("masque","会变脸的碗","心借出面具，针妙丸借出碗。猯藏吹过一片叶子，碗有了表情，还长出尾巴，蹦起来谢幕。",Section.Gallery,71,72,79);
        yield return new("prank","三妖精的甜点作战","星图锁定糖果，露娜消去脚步声，桑尼变透明。得手后三只忙着叠罗汉，一颗糖从最上面滚了下来。",Section.Gallery,62,63,64);
        yield return new("petals","追回春天","三妖精偷走花篮，莉莉白一路追。回头望去，逃跑的路线已经开满花。",Section.Gallery,14,62,63,64);
        yield return new("flowerraid","花田里的影子","花篮里刚多一朵向日葵，白伞的阴影就压了下来。五个人最后排队把花种回去。",Section.Gallery,14,32,62,63,64);
        yield return new("dawn","会唱歌的蒲团","响子把早课唱成摇滚，云山打起哈欠，一只伪装成蒲团的鵺开始跟唱。",Section.Gallery,55,56,58,59,60,65);
        yield return new("council","十人份的意见","雷和盘子吵翻天，青娥递纸条，芳香追供果。笏板一挥，大家定格一秒，只有果子还在滚。",Section.Gallery,66,67,68,69,70);
        yield return new("band","第九十九拍","琵琶和琴各唱各的，雷鼓一脚踩下底鼓。散开的音符忽然对齐，长成一道彩色音浪。",Section.Gallery,76,77,80);
        yield return new("picnic","月下对策会议","歌声引来一颗头，影狼把它还给主人。三人坐成一排，决定先吃点心再变强。",Section.Gallery,73,74,75);
        yield return new("moon","月都今日休战","两队狭路相逢，探女竖起路牌，月兔开始兜售团子。纯狐只是路过。紧张的一边全坐到了地上。",Section.Gallery,83,84,86,87,88,89);
        yield return new("oni","仙人的第三只碗","华扇把酒碗推远，萃香与勇仪一人推回一半。三碗齐碰，桌上的花生都跳了起来。",Section.Gallery,22,49,82);
        yield return new("ghosts","头一个被吓到","黑影张嘴，桶和伞一起发力。飞出去的脑袋反而吓了一跳，急忙原路返回。",Section.Gallery,46,55,60,74);
        yield return new("diner","回声夜宵摊","萤火照亮招牌，响子领唱，夜雀翻串。幽幽子每听一个回声就举一次空盘。",Section.Gallery,19,22,23,24,65);
        yield return new("scoop","天狗头版","镜头刚对上，白狼一跃而起，追着两位记者跑了一整圈。最后照片里只有尾巴。",Section.Gallery,33,40,61);
        yield return new("summit","三教下午茶","守矢的御币、命莲寺的莲花、神灵庙的笏板在茶桌上空相遇，合力切开一块大蛋糕。",Section.Gallery,41,59,70);
        yield return new("storm","雷雨演唱会","第一声雷意外卡在反拍上。全场愣了一秒，衣玖引电，屠自古落雷，雷鼓接住整场暴雨。",Section.Gallery,44,68,80);
        yield return new("dream","梦境值班","探女批公文，纯狐和赫卡提亚讨论计划，哆来咪翻了个身，三个人的声音全变成了泡泡。",Section.Gallery,85,86,88,89);
        yield return new("reverse","反过来追","正邪挑拨巫女和魔法使，头顶问号接连亮起。两人突然同时掉头，追着正邪跑上了天花板。",Section.Gallery,0,1,78);
        yield return new("fairies","最后一根冰棍","大妖精忙着指挥，三妖精沿彩虹抄近路，冰与火在空中相撞。收场时一人一根冰棍。",Section.Gallery,3,4,62,63,64,87);
        yield return new("crossover","电琴初体验","莉莉卡把键盘接到琴弦上。八桥先跟着踩拍，弁弁听了一会儿也按下和弦。",Section.Gallery,17,76,77);
        yield return new("selfie","结界外的见面礼","堇子演示都市传说，魔理沙翻她的披风，灵梦摸向零食。手机的倒计时正好归零。",Section.Gallery,0,1,81);
        yield return new("rabbits","前辈也来摆摊","铃仙摆出前辈架势。两只月兔抬出药箱、团子和围裙，熟练地把前辈也摆进摊位。",Section.Gallery,27,83,84);
        yield return new("underworld","地狱下班铃","映姬刚准备汇报，地狱女神就拉起一支乐队。小町偷偷放下船桨，给她竖了个拇指。",Section.Gallery,34,35,89);
        yield return new("liberty","四份恶作剧","皮丝挥起火把，三妖精合力把火光折成彩虹，四个小家伙在星旗底下接力起飞。",Section.Gallery,62,63,64,87);
        foreach(var show in Crossroads.Bill) yield return show;
        yield return new("jam0","星球接力","两人把一颗小星星传得越来越高。它落回掌心时，已分成一对流星。",Section.Improvised,0,1);
        yield return new("jam1","镜面练习","一面魔镜升起来。两人轮流模仿对方的绝活，镜子碎成花瓣，彼此鞠躬谢幕。",Section.Improvised,0,1);
        yield return new("jam2","云上追逐","两个人追着一条风筝尾巴起飞，交错绕场，再并肩落在云朵上。",Section.Improvised,0,1);
        yield return new("jam3","礼物开箱","礼物盒被推来推去，缎带自己解开，一对小兔子从盒底蹦了出来。",Section.Improvised,0,1);
        yield return new("jam4","烟花对决","两人各点一支花火，火星在空中相遇，合成一朵双色大花。",Section.Improvised,0,1);
        yield return new("jam5","花伞避雨","骤雨落下，两人挤进一把伞。雨停了，伞沿落下的水滴竟开出花来。",Section.Improvised,0,1);
    }
}

// A tape is self-contained and loaded only for the selected cast. Both clients
// use the same PNG exposures and local actor marks. Units here are physical pixels.
sealed record LinkTape(Cue[][] Tracks, string[] Art)
{
    internal static readonly JsonSerializerOptions Options = new() { Converters={new JsonStringEnumConverter<Pose>()} };
    internal static string PathOf(string key) => Path.Combine("Sprites","Link",key + ".json");
    // A cast of six including Nue is different from the six on the poster.
    // Rehearse only alternate casts and retain the last one per venue so a
    // blocked performance can be retried without re-encoding its PNGs.
    static readonly Dictionary<string,(int[] Cast,LinkTape Tape)> alternates=new();
    internal void Validate(Chase play,string path)
    {
        int[] ids=play.Key is "manor" or "clinic" ? Chase.Groups.Single(c=>c.Key==play.Key).Ids : play.Ids;
        if(Tracks==null || Tracks.Length!=ids.Length || Art is not {Length:Chase.Beats} ||
           Art.Any(string.IsNullOrWhiteSpace))throw new InvalidDataException(path);
        var stage=StageArt.Playhouse;
        for(int i=0;i<ids.Length;i++)
        {
            if(Tracks[i] is not {Length:Chase.Beats})throw new InvalidDataException(path);
            foreach(var cue in Tracks[i])
                if(cue.X < -stage.AnchorX || cue.X >= stage.Width-stage.AnchorX ||
                   cue.Y < -stage.AnchorY || cue.Y >= stage.Height-stage.AnchorY ||
                   cue.Face is not (1 or -1) || !Enum.IsDefined(cue.Pose) || cue.Beat<0 ||
                   cue.Cel < -1 || cue.Cel>=0 && cue.Cel>=Sprites.CelCount(ids[i],cue.Pose))
                    throw new InvalidDataException(path);
        }
    }
    public static LinkTape Read(Chase play, bool preview=false)
    {
        if(Chase.VariableGroups.Contains(play.Key))
        {
            if(!Chase.Fits(play.Key,play.Ids))throw new InvalidDataException(play.Key);
            if(!play.Ids.SequenceEqual(Chase.Groups.Single(c=>c.Key==play.Key).Ids))
            {
                if(!alternates.TryGetValue(play.Key,out var previous) || !play.Ids.SequenceEqual(previous.Cast))
                    alternates[play.Key]=previous=(play.Ids.ToArray(),Rehearse(play,live:true));
                return previous.Tape;
            }
        }
        string path=PathOf(play.Key);
        if (!preview) path=Path.Combine(AppContext.BaseDirectory,path);
        var tape=JsonSerializer.Deserialize<LinkTape>(File.ReadAllText(path),Options);
        if (tape==null) throw new InvalidDataException(path);
        tape.Validate(play,path);
        if (tape.Tracks.Length==play.Ids.Length) return tape;
        if (play.Key=="manor")
        {
            var seats=Chase.Groups.Single(c=>c.Key=="manor").Ids;
            return tape with { Tracks=play.Ids.Select(id=>tape.Tracks[Array.IndexOf(seats,id)]).ToArray() };
        }
        if (play.Key!="clinic" || play.Ids.Length is <4 or >5) throw new InvalidDataException(path);
        var guests=Enumerable.Range(3,play.Ids.Length-3).Select(i=>
            Enumerable.Range(0,Chase.Beats).Select(t=>new Cue(i==3?-184:184,i==3?20:64,
                i==3?1:-1,t<25?Pose.Think:t<44?Pose.Shock:Pose.Wave,t)).ToArray());
        return tape with { Tracks=tape.Tracks.Concat(guests).ToArray() };
    }
    static LinkTape Rehearse(Chase play,bool live=false)
    {
        Cue[][] Blank()=>play.Ids.Select(_=>new Cue[Chase.Beats]).ToArray();
        var tracks=Blank();
        string[] art=new string[Chase.Beats];
        void Draw(int f,Cue[][] rows)
        {
            using var image=StageArt.Rehearse(play,rows,f);
            using var stream=new MemoryStream();
            image.Save(stream,System.Drawing.Imaging.ImageFormat.Png);
            art[f]=Convert.ToBase64String(stream.ToArray());
        }
        if(!live)
        {
            for(int f=0;f<Chase.Beats;f++)Draw(f,tracks);
            return new(tracks,art);
        }
        // Resolve GDI+'s PNG encoder on this thread before the first
        // concurrent Save. The desktop can start a small cast before any
        // other code has encoded a PNG.
        Draw(0,tracks);
        // Variable ensembles draw their props from the absolute beat.
        // Render isolated tracks concurrently, then restore the continuous
        // pose ages across frames before handing the score to the players.
        Parallel.For(1,Chase.Beats,new ParallelOptions { MaxDegreeOfParallelism=8 },
            Blank,(f,_,rows)=>{
                Draw(f,rows);
                for(int i=0;i<rows.Length;i++)tracks[i][f]=rows[i][f];
                return rows;
            },_=>{});
        foreach(var row in tracks)for(int f=1;f<row.Length;f++)
            row[f]=row[f] with { Beat=row[f].Pose==row[f-1].Pose?row[f-1].Beat+1:0 };
        return new(tracks,art);
    }
    public static void Export()
    {
        Directory.CreateDirectory(Path.Combine("Sprites","Link"));
        foreach (var play in Chase.All)
            File.WriteAllText(PathOf(play.Key),JsonSerializer.Serialize(Rehearse(play),Options));
    }
    public static object Preview(Chase c)
    {
        var tape=Read(c,true);
        return new { c.Key,c.Title,c.Command,c.Caption, Cross=c.Section==Section.Crossroads, Length=Chase.Beats, ids=c.Ids, tape.Art,
            tracks=tape.Tracks.Select((row,index)=>row.Select(p=>new { p.X,p.Y,p.Face,key=p.Pose.ToString(),frame=p.Frame(c.Ids[index]),p.Hide })) };
    }
}
