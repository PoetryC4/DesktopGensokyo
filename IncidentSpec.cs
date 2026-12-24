using static Pose;

sealed record IncidentPart(string Name,string Text,Pose First,Pose Last,
    Pose Partner=Treasure,Pose Reply=Wave,string? Brief=null);

// Each relay has six distinct roles. The second visitor carries the first
// clue into act two, and the fifth visitor stays for the final repair.
readonly record struct Investigators(int Lead,int Partner)
{
    public bool Includes(int id)=>id==Lead || id==Partner;
    public int[] Both=>[Lead,Partner];
    public string Names=>Roster.Names[Lead]+" × "+Roster.Names[Partner];
}

sealed record IncidentSpec(string Key,string Name,int Source,int Solver,int[] Cast,IncidentPart[] Parts)
{
    public bool Relay {get;}
    public Pose Reaction {get;}=Key switch{"spring"=>Snow,"night"=>Yawn,"frog"=>Hum,_=>Breeze};
    public IncidentSpec(string key,string name,int[] cast,IncidentPart[] parts,Pose reaction)
        :this(key,name,cast[0],cast[5],cast,parts)
    {
        Relay=true; Reaction=reaction;
    }
    public Investigators Team(int phase)
    {
        if(!Relay)return phase<2?new(Source,Solver):new(Solver,Source);
        return phase switch
        {
            0=>new(Cast[0],Cast[1]),1=>new(Cast[2],Cast[1]),
            2=>new(Cast[3],Cast[4]),3=>new(Cast[5],Cast[4]),
            _=>throw new ArgumentOutOfRangeException(nameof(phase))
        };
    }
    public int Left(int phase)=>Relay?Team(phase).Lead:Source;
    public int[] OnStage(int phase,int limit)=>limit==1?[Relay?Team(phase).Lead:Solver]:
        Relay?Team(phase).Both:[Source,Solver];
    public static readonly IncidentSpec[] Cross=[..IncidentDawn.All,..IncidentDusk.All,..IncidentStars.All];
    public static readonly IncidentSpec[] All=[
        new("mist","红雾异变",9,0,[9,0,1,8,7,6,5,10],[
            new("钟楼漏了一缕红","红魔馆的钟声响了。雾沿着钟楼的砖缝溜出来，还没走远就露出一对小翅膀。",Look,Hum),
            new("红云压过塔尖","屋檐和月亮都染上了红色。几只蝙蝠逆着雾飞，像是在给谁带路。",Hover,Wave),
            new("跟着小蝙蝠","蝙蝠绕了三圈，停在钟面上。雾的源头藏在分针背面。",Think,Look),
            new("把清晨拨回来","钟面上的红雾被封进符纸，钟楼又敲了一下。天亮了。",Special,Wave)]),
        new("spring","春雪异变",19,18,[19,18,11,14,0,1,8,21],[
            new("樱树结霜","一片不肯融的雪花停在枝头。花苞缩回去了。",Look,Shiver),
            new("白玉楼的迟春","积雪一层层覆上花枝，冰里却有一粒粉红的光。",Shiver,Think),
            new("数一数花瓣","每颗冰晶都少了一个角。把缺口拼起来，正好是一朵樱花。",Treasure,Shock),
            new("这一刀，春分","冰壳裂开，春度沿树枝一路跑到梢头。雪落下来的时候已经成了花。",Skill,Hum)]),
        new("night","永夜异变",29,1,[29,1,0,27,28,30,21,8],[
            new("月亮慢了一拍","檐角下的星星眨了两次眼，月亮还在原来的位置。",Look,Think),
            new("三更又三更","夜露落完了，月亮依然没有西沉。窗下打盹的人又做了一轮梦。",Yawn,Stretch),
            new("找回缺掉的一角","一片弯弯的月光卡在屋檐上。细看才发现，天上的月轮也缺了同样的一角。",Think,Treasure),
            new("替夜空补一笔","那一小片光回到了月轮上。星星熄了几盏，檐下终于有了晨色。",Flourish,Wave)]),
        new("frog","青蛙异变",43,41,[43,41,4,3,39,42],[
            new("荷塘响了一声","荷叶底下多了一双眼睛。刚数到一，旁边又冒出来一双。",Look,Hum),
            new("一池子指挥家","青蛙越聚越多，谁也不肯唱第二声部，连浮萍都跟着一起抖。",Shock,Hover),
            new("领唱藏在哪儿","一只小青蛙跳上荷叶。它向左一歪头，整座池塘都安静了。",Look,Trick),
            new("散场也得排队","领唱一挥前爪，大家排队跳回水里。荷叶上只剩一串水珠。",Wave,Hum)]),
        ..Cross
    ];
    public static IncidentSpec? Find(string key)
    {
        var direct=All.FirstOrDefault(s=>s.Key==key || s.Name==key);
        if(direct!=null)return direct;
        int id=Roster.Find(key);
        return Cross.FirstOrDefault(s=>s.Cast.Contains(id));
    }
}
