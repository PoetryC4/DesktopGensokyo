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

enum Section { Scarlet, Spring, Night, Guests, Ensemble, Improvised, Mountain, Lotus }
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
        foreach(var key in new[]{"palace","sutra"})
            if(Fits(key,ids))return Groups.Single(c=>c.Key==key) with { Ids=ids };
        return null;
    }
    internal static bool Fits(string key,int[] ids) =>
        ids.Length is >=3 and <=6 && ids.SequenceEqual(ids.Distinct().Order()) &&
        (key=="palace" && ids[0]>=50 && ids[^1]<=53 ||
         key=="sutra" && ids[0]>=54 && ids[^1]<=60 && ids.Contains(59));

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
    static string PathOf(string key) => Path.Combine("Sprites","Link",key + ".json");
    // A cast of six including Nue is different from the six on the poster.
    // Rehearse only alternate casts and retain the last one per venue so a
    // blocked performance can be retried without re-encoding its PNGs.
    static readonly Dictionary<string,(int[] Cast,LinkTape Tape)> alternates=new();
    public static LinkTape Read(Chase play, bool preview=false)
    {
        if(play.Key is "palace" or "sutra")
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
        if (tape==null || tape.Tracks.Any(t=>t.Length!=Chase.Beats)
            || tape.Art.Length!=Chase.Beats) throw new InvalidDataException(path);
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
        // Both variable ensembles draw their props from the absolute beat.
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
        return new { c.Key,c.Title,c.Command,c.Caption, Length=Chase.Beats, ids=c.Ids, tape.Art,
            tracks=tape.Tracks.Select((row,index)=>row.Select(p=>new { p.X,p.Y,p.Face,key=p.Pose.ToString(),frame=p.Frame(c.Ids[index]),p.Hide })) };
    }
}
