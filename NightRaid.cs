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
        Act(Wolves,214,"格拉狄乌斯","黑夜野兽","分身火神冲刺","从第三道尾焰的七簇火苗间穿过","王三狼","三头野兽","三狼","狗","火神冲刺","gladius","wolf","wolves"),
        Act(Maw,330,"艾德雷","黑夜之爵","紫雷风暴","迎着缺口进风眼，留在雷墙内躲开巨颚","王大嘴","大嘴","亚德尔","黑夜男爵","碎身巨颚","雷风暴","风暴","adel","maw"),
        Act(Moth,370,"格诺斯塔","黑夜之智","赤甲裂地与附身蛾雨","绕过三次钳击的侧爆，提防附身后的鳞雨","甲虫","红甲虫","附身蛾子狂暴","王虫","虫","蛾子","慧心虫","虫王","gnoster","moth"),
        Act(Charger,294,"弗格尔","黑夜光骑士","马车与核爆","留意疾驰留下的金矛，给核爆留路","王马","暗中飞驰的猎人","人马","马车","核爆","弗尔格尔","fulghor","horse"),
        Act(Scales,250,"利普拉","黑夜之魔","十字光墙与光阵","越过光墙缺口，别让橙弹在身边裂开","王羊","平衡律法的魔物","羊","天秤","利布拉","光墙","libra"),
        Act(Frost,321,"卡莉果","黑夜雾霾","飞天龙车","避开两次俯冲和向上反弹的碎冰","王冰","雾中裂缝","冰龙","龙车","caligo","ice"),
        Act(Nightlord,306,"布德奇冥","黑夜王","星旋开天斩","月光剑痕聚成星旋，提防斜裂后的下贯","不得其名","不得其明","布德其冥","黑夜化形者","黑夜轮廓","开天","开天斩","开天斩击","月光大剑","sky","heolstor"),
        Act(Harmony,470,"哈尔莫妮亚","继承英雄武器的众女孩","分身突击与天降神兵","白影先后突击，金痕炸开后仰望光门","众女孩","安定者们","继承英雄武器的众女孩们","普通哈耳摩尼亚","普通哈尔莫妮亚","哈耳摩尼亚","哈耳","神兵","天降神兵","飞天连招","harmonia"),
        Act(Dregs,396,"史柴格斯","废弃物之王","猩红镰刀与拔杖地爆","记住三道红痕，拔杖时所有裂痕一起炸开","猩红镰刀","拔杖","地球大灌篮","灌篮","垃圾王","蓄杖砸地与延迟爆炸","废王","废弃物","反叛的史柴格斯","straghess","dreglord")
    ];
    internal static readonly WaveRoute[] Singles=Acts.Select(a=>new WaveRoute(a.Name,[a],null,a.Aliases)).ToArray();
    internal static readonly WaveRoute Marathon=new("黑夜连战",Acts,null,"连战","全部","all");
    internal static readonly WaveRoute[] Menu=[..Singles,Marathon];
    internal static string Caption(WaveRoute r)=>r==Marathon?"全部连战":r.Parts[0].Epithet+" "+r.Name;
    internal static WaveRoute? Find(string word)
    {
        var term=string.Concat(word.Where(c=>!char.IsWhiteSpace(c) && !"「」“”·".Contains(c))).ToLowerInvariant();
        return Menu.FirstOrDefault(r=>r.Name==term || r.Aliases.Contains(term) || r!=Marathon &&
            (r.Place==term || r.Parts[0].Epithet==term || r.Parts[0].Epithet+r.Name==term));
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
    internal string NightStatus=>LocalBeat>=CurrentWave.Beats ? (NightBroken?"反击成功":"躲过夜袭")
        : CurrentWave.Kind==Maw && LocalBeat is >=18 and <StormLock ? (LocalBeat<40?"冲击扩散":$"穿过风墙 · {(StormLock-LocalBeat+9)/10}秒")
        : CurrentWave.Kind==Dregs && LocalBeat is >=DregFirst and <DregPull ? $"猩红镰刀 · {Math.Min(3,1+(LocalBeat-DregFirst)/DregStride)}/3"
        : CurrentWave.Kind==Nightlord && !SkyOpened ? $"星轨 {SkyCount}/{SkyNeed}"
        : NightBroken?"已破势 · 等待收招":$"破势 {NightStrikes}/{NightGoal}";

    // Visual size and vulnerable area need not match. A hovering boss can
    // receive friendly fire without hurting visitors standing underneath.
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
            default: throw new ArgumentOutOfRangeException(nameof(k));
        }
    }
}
