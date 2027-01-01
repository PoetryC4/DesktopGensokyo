using System.Numerics;
using static WaveKind;

// A raid has no roster owner. Its tells, hit tests, return fire and render
// positions all run on the same ten-beat clock as regular encounters.
internal readonly record struct NightPose(int Pose,bool Left,bool Charging,float Size,float Contact);

internal static class NightRaid
{
    static WaveSpec Act(WaveKind kind,int ticks,string name,string title,string skill,string hint,params string[] aliases)
        =>new(kind,name,skill,hint,aliases){NightBeats=ticks,Epithet=title};
    internal static readonly WaveSpec[] Acts=[
        Act(Wolves,350,"格拉狄乌斯","黑夜野兽","分身火神冲刺与三连掀地","穿过第三道尾焰，盯住大剑落点，连续避开三次翻起的岩层","王三狼","三头野兽","三狼","狗","火神冲刺","分身火神冲刺","永夜三狼","三连掀地","三连掀地板","掀地板","插剑","gladius","wolf","wolves"),
        Act(Maw,330,"艾德雷","黑夜之爵","紫雷风暴","迎着缺口进风眼，留在雷墙内躲开巨颚","王大嘴","大嘴","亚德尔","黑夜男爵","碎身巨颚","雷风暴","风暴","adel","maw"),
        Act(Moth,370,"格诺斯塔","黑夜之智","赤甲裂地与附身蛾雨","绕过三次钳击的侧爆，提防附身后的鳞雨","甲虫","红甲虫","附身蛾子狂暴","王虫","虫","蛾子","慧心虫","虫王","gnoster","moth"),
        Act(Charger,294,"弗格尔","黑夜光骑士","马车与核爆","留意疾驰留下的金矛，给核爆留路","王马","暗中飞驰的猎人","人马","马车","核爆","弗尔格尔","fulghor","horse"),
        Act(Scales,250,"利普拉","黑夜之魔","十字光墙与光阵","越过光墙缺口，别让橙弹在身边裂开","王羊","平衡律法的魔物","羊","天秤","利布拉","光墙","libra"),
        Act(Frost,321,"卡莉果","黑夜雾霾","飞天龙车","避开两次俯冲和向上反弹的碎冰","王冰","雾中裂缝","冰龙","龙车","caligo","ice"),
        Act(Nightlord,306,"布德奇冥","黑夜王","星旋开天斩","月光剑痕聚成星旋，提防斜裂后的下贯","不得其名","不得其明","布德其冥","黑夜化形者","黑夜轮廓","开天","开天斩","开天斩击","月光大剑","sky","heolstor"),
        Act(Harmony,470,"哈尔莫妮亚","继承英雄武器的众女孩","分身突击与天降神兵","白影先后突击，金痕炸开后仰望光门","众女孩","安定者们","继承英雄武器的众女孩们","普通哈耳摩尼亚","普通哈尔莫妮亚","哈耳摩尼亚","哈耳","神兵","天降神兵","飞天连招","harmonia"),
        Act(Dregs,396,"史柴格斯","废弃物之王","猩红镰刀与拔杖地爆","记住三道红痕，拔杖时所有裂痕一起炸开","猩红镰刀","拔杖","地球大灌篮","灌篮","垃圾王","蓄杖砸地与延迟爆炸","废王","废弃物","反叛的史柴格斯","straghess","dreglord"),
        Act(Bayle,294,"贝勒","狂龙","焰雷交叉吐息","横扫过后别急着回头，第二道火线要切穿旧痕","狂龙贝勒","十字喷火","焰雷","bayle"),
        Act(Placidusax,288,"普拉顿桑克斯","龙王","龙王的凋亡","离开红雷落点，观察两只龙头接下来的扫向","龙王","普拉顿","凋亡","双头龙","placidusax"),
        Act(Radahn,312,"拉塔恩","米凯拉的王","重力陨星与分身斩","让开陨石，四道残影后还有本体和圣光","米塔恩","约定之王","分身斩","拉塔恩二阶段","radahn"),
        Act(Metyr,462,"梅蒂尔","指头之母","虚幻小宇宙与双极星流","金边小球升空后才爆开，提防黑洞两端扫来的星流","指母","梅蒂爾","指头之母","虚幻小宇宙","小宇宙","黑洞","双极星流","环绕扫射","metyr"),
        Act(Firewheel,340,"火流星","鬼差队长","内外双火轮","看火轮升起，大圈压下往里收，小圈压下往外退","火流星","火轮","内外火圈","firewheel"),
        Act(Moyuan,336,"魔渊","暗魔天堡之主","赤龙起柱","红线锁定后让过拳锋，别折回即将腾起的龙柱","叶师傅","龙柱","魔淵","moyuan"),
        Act(Snowblade,310,"风雪刀客","雪中独行","封雪连斩","霜域内行动变慢，趁收刀时跳出风雪","刀客","风雪","范围减速","snowblade"),
        Act(Yuding,384,"玉鼎","偃月刀偶","青龙偃月刀与温酒斩","看清刀光蓄势的半场，避过温酒斩后还要让开追刀","刀偶","玉鼎刀偶","青龙偃月刀","偃月刀","温酒","温酒斩","yuding"),
        Act(Lampmaster,319,"源色司灯","无尽楼灯影","光明爆炸","点灯后先穿白色光爆，再让开迟到的橙色火线","司灯","光爆","lampmaster"),
        Act(Clea,366,"觉醒的克莱雅","无尽楼画师","强大经怪连招","顺着金线辨认她操控的经怪，避开地面的笔迹","克莱雅","觉醒克莱雅","经怪","clea"),
        Act(Simon,397,"西蒙","异途的星","光柱连击","数一数亮起的光柱，每一柱对应一次出剑","星西蒙","异途的星西蒙","西蒙连击","simon"),
        Act(Paintress,352,"绘母","巨石碑下","画笔与墨潮","避开近身挥击，记住空中最后一笔的方向","绘母","画母","paintress"),
        Act(Silk,326,"圣母灵丝","苍白之母","织针与丝网","避开突进，趁织针归位时从线间穿过","灵丝圣母","丝母","崇高圣母灵丝","灵丝","silk"),
        Act(Dia,324,"生质迪娅","深海之光","共鸣潮汐","追踪光泡的位置，避开相交的波纹和垂落的光束","迪娅","生质迪亚","生质蒂娅","迪亚","dia"),
        Act(Carmelita,341,"卡梅莉塔","斯卡尔歌后","蚁群舞曲","避开伴舞的长矛，等歌后落地再穿裙摆","蚁后","歌后","歌后卡梅莉塔","卡梅丽塔","carmelita")
    ];
    internal static readonly WaveRoute[] Singles=Acts.Select(a=>new WaveRoute(a.Name,[a],null,a.Aliases)).ToArray();
    internal static string World(WaveKind kind)=>kind switch
    {
        >=Silk=>"丝之歌", >=Lampmaster=>"33号远征队", >=Firewheel=>"影之刃零", >=Bayle=>"艾尔登法环", _=>"黑夜君临"
    };
    internal static string Badge(WaveKind kind)=>kind switch
    {
        >=Silk=>"空洞骑士", >=Lampmaster=>"光影远征", >=Firewheel=>"影之刃零", >=Bayle=>"交界之地", _=>"黑夜君临"
    };
    static WaveRoute Series(WaveKind member,params string[] names)=>
        new(World(member)+"连战",Acts.Where(a=>World(a.Kind)==World(member)).ToArray(),null,[World(member),..names]);
    internal static readonly WaveRoute[] Tours=[
        Series(Wolves,"黑夜连战","黑夜","night"),
        Series(Bayle,"法环","交界地","elden"),
        Series(Firewheel,"影之刃","影零","影之刃0","blade"),
        Series(Lampmaster,"光与影","远征队","33","33号","光影远征","expedition"),
        Series(Silk,"丝歌","纺织者","silksong")
    ];
    internal static readonly WaveRoute Others=new("异界连战",Acts.Where(a=>a.Kind>=Bayle).ToArray(),null,"异界","worlds");
    internal static readonly WaveRoute Marathon=new("全首领连战",Acts,null,"连战","全部","all");
    internal static readonly WaveRoute[] Menu=[..Singles,..Tours,Others,Marathon];
    internal static string Caption(WaveRoute r)=>r.Parts.Length>1?r.Name:r.Parts[0].Epithet+" "+r.Name;

    internal static WaveRoute? Find(string word)
    {
        var term=string.Concat(word.Where(c=>!char.IsWhiteSpace(c) && !"「」“”·《》".Contains(c))).ToLowerInvariant();
        return Menu.FirstOrDefault(r=>r.Name==term || r.Aliases.Contains(term) || r.Parts.Length==1 &&
            (r.Place==term || r.Parts[0].Epithet==term || r.Parts[0].Epithet+r.Name==term));
    }
    internal static string Listing(string filter="")
    {
        var tour=Find(filter);
        if(filter.Length>0 && tour==null)return "没有找到首领。输入 play boss list 查看全部。";
        var entries=tour?.Parts??Acts;
        var lines=new List<string>{"首领战 · play boss 名称　/　play boss 异界　/　play boss all"};
        foreach(var group in entries.GroupBy(s=>World(s.Kind)))
        {
            lines.Add("【"+group.Key+"】  play boss "+group.Key);
            foreach(var s in group)
                lines.Add($"  {s.Name}{(s.Aliases[0]==s.Name?"":"（"+s.Aliases[0]+"）")}　{s.Place}　{s.Aliases[^1]}");
        }
        return string.Join("\n",lines);
    }
}

internal sealed partial class PlayField
{
    internal bool IsNight=>Card.Route?.IsNight==true;
    internal int NightStrikes {get;private set;}
    internal int NightTotal {get;private set;}
    internal int NightWins {get;private set;}
    internal int NightGoal=>Math.Max(3,CurrentWave.Beats*3/20)*Math.Max(1,encounter!.Squad.Count);
    internal bool NightBroken=>NightStrikes>=NightGoal;
    internal (MobKind Kind,Vector2 At,NightPose Pose)? NightLast {get;private set;}
    // Transient impact and movement cues take their coordinates from this
    // tick's simulation. Repainting a frame never advances them.
    internal readonly record struct NightPulse(Vector2 At,int Tick,int Tint,int Size);
    internal readonly List<NightPulse> Pulses=[];
    void Impact(Vector2 at,int rgb,int size)=>Pulses.Add(new(at,Tick,rgb,size));

    internal int NightLead {get;private set;}=-1;
    internal string NightLabel=>CurrentWave.Name+" · "+CurrentWave.Place;
    internal string NightStatus=>LocalBeat>=CurrentWave.Beats ? (NightBroken?"反击成功":"躲过攻势")
        : IsWorld && Callout.Length>0?Callout
        : CurrentWave.Kind==Wolves && LocalBeat>=190 ? WolfStatus
        : CurrentWave.Kind==Maw && LocalBeat is >=18 and <StormLock ? (LocalBeat<40?"冲击扩散":$"穿过风墙 · {(StormLock-LocalBeat+9)/10}秒")
        : CurrentWave.Kind==Dregs && LocalBeat is >=DregFirst and <DregPull ? $"猩红镰刀 · {Math.Min(3,1+(LocalBeat-DregFirst)/DregStride)}/3"
        : CurrentWave.Kind==Nightlord && !SkyOpened ? $"星轨 {SkyCount}/{SkyNeed}"
        : NightBroken?"已破势 · 等待收招":$"破势 {NightStrikes}/{NightGoal}";

    // Visual size and vulnerable area need not match. A hovering boss can
    // receive friendly fire without hurting visitors standing underneath.
    // A hovering Reimu is 86 opaque pixels high, independent of desktop
    // resolution. Cap the *body* around two Reimus; allow blades, ribbons
    // and crests to overhang. Use the very same unit for hand-tied effects.
    internal float NightUnit(MobKind kind,NightPose pose)
    {
        float original=Math.Clamp(2*scale*pose.Size,1,6);
        float limit=kind switch
        {
            MobKind.Nightlord=>2.10f, MobKind.Scales=>2.45f,
            MobKind.Dregs=>2.12f, MobKind.Lampmaster=>2.15f,
            MobKind.Harmony when pose.Pose<14=>2.55f*pose.Size/1.12f,
            MobKind.Radahn=>1.90f, MobKind.RadahnEcho=>1.67f,
            MobKind.Firewheel=>WheelUnit, MobKind.Moyuan=>2f, MobKind.Snowblade=>2f,
            MobKind.Yuding=>2f, MobKind.Clea or MobKind.Simon=>2.18f,
            MobKind.Paintress=>1.85f, MobKind.Silk=>1.64f,
            MobKind.Dia or MobKind.Carmelita=>1.80f, MobKind.Chorus=>1.55f,
            _=>original
        };
        return Math.Min(original,limit);
    }

    void NightActor(int id,MobKind kind,Vector2 at,int pose=0,bool left=false,bool charging=false,
        float size=1f,float hit=0,bool target=true)
    {
        var e=encounter!;
        if(e.Registry.TryGetValue(id,out var old) && old.Kind!=kind)
            e.Registry.Remove(id);
        Mob(id,kind,at,LocalBeat,target?int.MaxValue:0,charging);
        var actor=e.Live[^1];
        actor.Hp=target?int.MaxValue:0;
        var frame=new NightPose(pose,left,charging,size,hit*scale);
        actor.Night=frame;
        if(target && at.X>0 && at.X<width && at.Y>0 && at.Y<height)
            NightLast=(kind,at,frame);
    }

    // The descent throws everyone out. Route each runner back through a
    // real opening. Stagger pairs sharing a gate, then give steering back
    // before the warning so dodging, friendly shots and hits remain live.
    readonly record struct Passage(Vector2 From, float Bearing, int Delay, float Drift);
    Passage[] stormPassages=[];
    void PlanPassages()
    {
        stormPassages=new Passage[runners.Length];
        Span<int> used=stackalloc int[StormGateCount];
        used.Clear();
        const float arc=MathF.Tau/StormGateCount;
        for(int i=0;i<runners.Length;i++)
        {
            var from=runners[i].Pos;
            var v=(from-StormHub)/StormRadius;
            int gate=0;
            float best=float.MaxValue;
            for(int j=0;j<StormGateCount;j++)
            {
                float score=Vector2.DistanceSquared(v,Polar(j*arc,1))+.59f*used[j]+(used[j]>=2?12:0);
                if(score<best){ best=score; gate=j; }
            }
            int rank=used[gate]++;
            stormPassages[i]=new(from,gate*arc,rank*10+gate%3*4,rank==0?1:-1);
        }
    }

    bool RideGust(int index)
    {
        int t=LocalBeat;
        var r=runners[index];
        var lane=stormPassages[index];
        int enter=StormWall+4+lane.Delay;
        if(t>enter+20)return false;
        float u=Math.Clamp((t-StormImpact+1f)/(StormWall-StormImpact),0,1);
        float v=Math.Clamp((t-enter)/20f,0,1);
        // Leave room for both sprites outside, converge on the gate,
        // and fan apart again on the inside.
        float angle=lane.Bearing+lane.Drift*(.115f*MathF.Max(0,1-4*v)+.4f*MathF.Max(v-.47f,0));
        var aim=StormPoint(angle,1.115f-.52f*v);
        r.Move=Bound(Vector2.Lerp(lane.From,aim,u*(2-u)))-r.Pos;
        return true;
    }

    void NightStep(int t)
    {
        if(t==0){NightLast=null;NightLead=-1;NightStrikes=0;Pulses.Clear();}
        var k=CurrentWave.Kind;
        if(k==Maw && t==StormImpact)PlanPassages();
        switch(k)
        {
            case Wolves: case Maw: case Moth: NightBeasts(k,t);break;
            case Charger: case Scales: case Frost: NightCrown(k,t);break;
            case Nightlord: SplitSky(t);break;
            case Harmony: case Dregs: NightHollow(k,t);break;
            default: WorldStep(k,t); break;
        }
    }
}
