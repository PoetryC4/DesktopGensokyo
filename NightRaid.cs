using System.Numerics;
using static WaveKind;

// A raid has no roster owner. Its tells, hit tests, return fire and render
// positions all run on the same ten-beat clock as regular encounters.
internal readonly record struct NightPose(int Pose,bool Left,bool Charging,float Size,float Contact);

internal static class NightRaid
{
    static WaveSpec Act(WaveKind kind,int ticks,string name,string skill,string hint,params string[] aliases)
        =>new(kind,name,skill,hint,aliases){NightBeats=ticks};
    internal static readonly WaveSpec[] Acts=[
        Act(Wolves,214,"王三狼","分身火神冲刺","认准蓄火的狼头，穿过交错的冲锋线","三狼","狗","格拉狄乌斯","gladius","wolf","wolves"),
        Act(Maw,192,"王大嘴","紫雷风暴","留心脚下的追雷和风暴中心的最后一爆","大嘴","亚德尔","adel","maw"),
        Act(Moth,190,"王虫","附身蛾子狂暴","追踪附身后的蛾翼，避开洒落的红鳞","虫","蛾子","虫王","gnoster","moth"),
        Act(Charger,262,"王马","马车与核爆","引开人马的冲锋，给蓄星后的爆发留路","人马","马车","弗尔格尔","fulghor","horse"),
        Act(Scales,222,"王羊","十字光墙与光阵","先看杖落在何处，再避开脚下的金印","羊","天秤","利布拉","libra"),
        Act(Frost,285,"王冰","飞天龙车","避开冰息，观察飞龙折返的方向","冰龙","卡莉果","caligo","ice"),
        Act(Harmony,270,"哈耳摩尼亚","飞天连招","留意双翼升起和落地的间隙","普通哈耳摩尼亚","哈耳","harmonia"),
        Act(Dregs,210,"废弃物之王","蓄杖砸地与延迟爆炸","躲过重砸后，还要提防地面的余爆","废弃物","废王","dreglord")
    ];
    internal static readonly WaveRoute[] Singles=Acts.Select(a=>new WaveRoute(a.Name,[a],null,a.Aliases)).ToArray();
    internal static readonly WaveRoute Marathon=new("黑夜连战",Acts,null,"连战","全部","all");
    internal static readonly WaveRoute[] Menu=[..Singles,Marathon];
    internal static WaveRoute? Find(string word)=>Menu.FirstOrDefault(r=>r.Name==word || r.Place==word || r.Aliases.Contains(word));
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

    void NightStep(int t)
    {
        if(t==0){NightLast=null;NightLead=-1;NightStrikes=0;Pulses.Clear();}
        var k=CurrentWave.Kind;
        switch(k)
        {
            case Wolves: case Maw: case Moth: NightBeasts(k,t);break;
            case Charger: case Scales: case Frost: NightCrown(k,t);break;
            case Harmony: case Dregs: NightHollow(k,t);break;
            default: throw new ArgumentOutOfRangeException(nameof(k));
        }
    }
}
