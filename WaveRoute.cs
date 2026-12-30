using System.Numerics;

// Encounters use the spell surface and dodging clock but have no owner or deck.
internal enum WaveKind { Fur, Books, Lasers, Sunflowers, Crossfire, Ota, StarRings, Revenge, Crossing, Meteor }
internal enum MobKind { Fur, GreenBook, RedBook, Sunflower, BlueFairy, RedFairy, Fairy, Spirit }
internal sealed record WaveSpec(WaveKind Kind,string Name,string Place,string Hint,params string[] Aliases)
{
    public int Beats => Kind switch
    {
        WaveKind.Fur=>100, WaveKind.Books=>114, WaveKind.Lasers=>205,
        WaveKind.Sunflowers or WaveKind.Crossfire or WaveKind.Ota or WaveKind.StarRings=>PlayField.FiveTicks(Kind),
        _=>PlayField.SixTicks(Kind)
    };
}

internal sealed record WaveRoute(string Name,WaveSpec[] Parts,Figure? Finale,params string[] Aliases)
{
    internal const int Interval=13;
    internal int Beats=>Parts.Sum(p=>p.Beats)+(Parts.Length-1)*Interval;
    internal SpellCard Card()=>new(-1,Figure.Encounter,Name,Post.High,Parts[0].Hint,
        [0xff3c54,0x5465ff,0x48cbff,0xb064ff,0xffd345,0xe4f2ff,0x39ef78,0xff80c2,0xff822e,0x6850ed]) { Route=this };
    internal string Place=>Finale.HasValue?Name:Parts[0].Place;
    internal string Hint=>string.Join(" → ",Parts.Select(s=>s.Name));
    internal static readonly WaveSpec[] Waves=[
        new(WaveKind.Fur,"毛玉列队","红魔馆大图书馆","左右两列沿弧线穿行，轮番点射","毛玉","fur"),
        new(WaveKind.Books,"魔法书","红魔馆大图书馆","六处书阵依次翻开，绿色环弹相互穿插","绿书","魔法书阵","books"),
        new(WaveKind.Lasers,"魔法书激光阵","红魔馆大图书馆","双书弹环，随后四束纵向魔炮交错","红书","激光书","lasers"),
        new(WaveKind.Sunflowers,"向日葵激光阵","地狱的月面","右、左、中三轮放出环形激光阵","向日葵","向日葵妖精激光阵","三向日葵","sunflowers"),
        new(WaveKind.Crossfire,"交叉激光阵","地狱的月面","黄绿短激光从两翼交叉扫过","交叉激光","crossfire"),
        new(WaveKind.Ota,"太田飞行阵","地狱的月面","红蓝星链弯成弧，钻过移动的缺口","太行飞行阵","太田","飞行阵","红蓝星链","星链","蓝红星链","chains","ota"),
        new(WaveKind.StarRings,"妖精星环阵","地狱的月面","妖精群穿过月面，黄绿星环与击破狙交错","黄绿星环","星环击返","星环","rings"),
        new(WaveKind.Revenge,"怨灵击返","静谧之海","怨灵聚散，随后左右两列沿弧线发射中玉","怨灵","revenge"),
        new(WaveKind.Crossing,"过马路","静谧之海","四批怨灵倾泻蓝鳞，向先头入场时的位置冲锋","过街","crossing"),
        new(WaveKind.Meteor,"流星雨","静谧之海","蓝色雨柱先行，再加入加速的红星狙","流星","meteor")
    ];
    internal static readonly WaveRoute[] Singles=Waves.Select(w=>new WaveRoute(w.Name,[w],null,w.Aliases)).ToArray();
    internal static readonly WaveRoute[] Stages=[
        new("红魔馆",Waves[..3],Figure.RoyalFlare,"大图书馆","红魔馆大图书馆","红魔乡","library"),
        new("地狱的月面",Waves[3..7],Figure.GrazeInferno,"月面","绀五","绀5","绀珠传五面","moon"),
        new("静谧之海",Waves[7..],Figure.Hell,"静海","绀六","绀6","绀珠传六面","sea")
    ];
    internal static WaveRoute? Find(bool stage,string query)=>
        (stage?Stages:Singles).FirstOrDefault(r=>r.Name==query || r.Aliases.Contains(query));
}

internal sealed class WaveMob(int key,MobKind kind,Vector2 at,int hp)
{
    internal readonly int Key=key;
    internal readonly MobKind Kind=kind;
    internal Vector2 Pos=at, Delta;
    internal int Age, Hp=hp, FellTo=-1, KilledAt=-1, LastTick=-1;
    internal bool Firing, Flash;
    internal float Radius=>Kind switch { MobKind.Fur=>9, MobKind.Spirit=>10, MobKind.Sunflower=>17, _=>14 };
}
internal readonly record struct WaveBurst(MobKind Kind,Vector2 Pos,int Age);
internal readonly record struct FriendlyShot(int Owner,Vector2 Pos,Vector2 Delta,int Age,int Target);
