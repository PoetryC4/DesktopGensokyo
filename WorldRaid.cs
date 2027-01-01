using System.Numerics;
using static System.MathF;
using static Shot;

// A line always has a finite start and end in the simulation. Material
// selects how that hitbox is painted, without creating an extra hazard.
internal enum Stroke { Flame, Solar, Thunder, Claw, Flash, Chain, Frost, Dragon, Brush, Silk, Song, Tide, Spear, Comet, Jade, Gravity }
internal enum Emblem { Wing, Orb, Brand, Eclipse, Ripples, Portal, Ember, Aura, Snow, Lamp, Dial, Column, Ribbon, Pool, Spark, Cleave, Crystal, Gem, Wave, Drop, Ring, Root, Veil, Pocket, Abyss, Greatsword }
internal readonly record struct StageMark(Emblem Shape,Vector2 P,Vector2 Q,float Size,int Tint,int Step,float Angle);

internal sealed partial class PlayField
{
    internal bool IsWorld=>IsNight && CurrentWave.Kind>=WaveKind.Bayle;
    // Dark violet, vermilion and gold use different ramps per scene. Long
    // routes switch palette only after the previous wave is completely gone.
    static readonly int[] dragonPaint=[0xff4c27,0x9671f7,0x7abfff,0xe398fe,0xffcd46,0xfff1bf,0x9bffd4,0xff96a1,0xff8226,0x7359f7];
    static readonly int[] inkPaint=[0xff374b,0x6171ed,0x64e5f6,0xac75ef,0xffc950,0xe3faff,0xb1ed2d,0xff7695,0xff8422,0x9b61e4];
    static readonly int[] canvasPaint=[0xff4329,0x807cff,0xb8eaff,0xcf68ff,0xffbe37,0xfff4e2,0xc5ffcc,0xff73a2,0xff8932,0x994cff];
    static readonly int[] lacePaint=[0xff3c54,0x6c94ff,0x40f7ff,0xce9afb,0xffd469,0xfff6e5,0x63ffd2,0xff78a4,0xff9957,0xa570ff];
    static int[] WorldPalette(WaveKind k)=>k switch
    {
        WaveKind.Yuding=>jadePaint,WaveKind.Metyr=>metyrPaint,
        WaveKind.Firewheel=>ghostPaint,
        >=WaveKind.Silk=>lacePaint,>=WaveKind.Lampmaster=>canvasPaint,>=WaveKind.Firewheel=>inkPaint,_=>dragonPaint
    };
    internal string Callout { get; private set; }="";
    internal readonly List<Stroke> Materials=[];
    internal readonly List<StageMark> StageMarks=[];
    internal Vector2 SnowCenter {get;private set;}
    internal float SnowRadius {get;private set;}
    internal bool InBlizzard(Vector2 p)=>SnowRadius>0 && Vector2.DistanceSquared(p,SnowCenter)<SnowRadius*SnowRadius;
    // A single sampled position can define a moving slash, the contact and
    // its aftershock. These slots are local to one boss, never to the party.
    readonly Vector2[] pins=new Vector2[40];
    readonly int[] recipients=new int[40];

    void ClearWorldFrame()
    {
        Callout="";
        SnowRadius=0;
        StageMarks.Clear();
        Materials.Clear();
    }

    void WorldStep(WaveKind k,int t)
    {
        if(t==0){Array.Clear(pins); Array.Fill(recipients,-1);}
        switch(k)
        {
            case WaveKind.Bayle: FlameCross(t);break;
            case WaveKind.Placidusax: DragonRuin(t);break;
            case WaveKind.Radahn: Consort(t);break;
            case WaveKind.Metyr: Metyr(t);break;
            case WaveKind.Yuding: Yuding(t);break;
            case WaveKind.Firewheel: Firewheels(t);break;
            case WaveKind.Moyuan: RedDragon(t);break;
            case WaveKind.Snowblade: SnowDuel(t);break;
            case WaveKind.Lampmaster: Lamps(t);break;
            case WaveKind.Clea: Atelier(t);break;
            case WaveKind.Simon: StarSword(t);break;
            case WaveKind.Paintress: Canvas(t);break;
            case WaveKind.Silk: LastLoom(t);break;
            case WaveKind.Dia: BlueTide(t);break;
            case WaveKind.Carmelita: AntOpera(t);break;
            default: throw new ArgumentOutOfRangeException(nameof(k));
        }
    }

    static float Part(int t,int start,int length)=>Math.Clamp((t-start)/(float)length,0,1);
    static Vector2 LerpBeat(Vector2 a,Vector2 b,int t,int start,int duration)=>Vector2.Lerp(a,b,Part(t,start,duration));
    static Vector2 Perp(Vector2 v)=>new(-v.Y,v.X);
    static Vector2 Dir(Vector2 v)=>v.LengthSquared()<.0001f?Vector2.UnitY:Vector2.Normalize(v);
    static float AngleOf(Vector2 v)=>Atan2(v.Y,v.X);
    // The height of the desktop determines timing. Horizontal attacks get
    // slightly faster on very wide displays so their far edges stay relevant.
    float Reach=>Math.Clamp(width/(height*1.72f),1,2.2f);
    int CountFor(int n)=>Math.Max(2,(int)Round(n*(TightField?.68f:WideField?1.22f:1)*Sqrt(Reach)));
    Vector2 Framed(Vector2 p,float side=.12f,float top=.23f,float bottom=.87f)
        =>Vector2.Clamp(p,At(side,top),At(1-side,bottom));
    Vector2 AimAt(int slot,int volley,Vector2 fallback,int pick=0,float pad=.12f)
    {
        var targets=LockOn(volley);
        var target=targets.IsEmpty?new Target(-1,fallback):targets[pick%targets.Length];
        recipients[slot]=target.Id;
        return pins[slot]=Framed(target.Position,pad);
    }
    void Trace(Stroke style,int key,Vector2 a,Vector2 b,float thickness,int age,int wait,int length,int ink,int target=-1,float turn=0,bool instant=false)
    {
        if(age<0 || age>=wait+length)return;
        Vector2 d=b-a;
        if(d.LengthSquared()<.01f)return;
        Beam(a,AngleOf(d),turn,thickness*scale,age,wait,length,target:target,length:d.Length(),ink:ink,emitter:key,instant:instant);
        Materials.Add(style);
    }
    void FieldMark(Emblem shape,Vector2 o,float size,int col,int step,float angle=0,Vector2 to=default)
        =>StageMarks.Add(new(shape,o,to,size*scale,Palette[col],step,angle));

    // Broadcast a finite ring that opens in a fixed number of sectors.
    // Gaps move with the origin rather than staying at an arbitrary edge.
    void BrokenCrown(Vector2 o,int sectors,int per,float offset,float speed,Shot shot,int col,
        float curve=0,int life=49,float hole=.22f,int delay=1)
    {
        int n=CountFor(per);
        for(int k=0;k<sectors;k++)
        for(int i=0;i<n;i++)
        {
            float a=offset+Tau*(k+hole*.5f+(1-hole)*(i+.5f)/n)/sectors;
            Fire(o,a,speed,shot,col,curve,waitAt:shot==Crystal?180:0,bloom:delay,lifetime:life);
        }
    }

    // A short arc of projectiles with a deliberately preserved opening.
    void Crest(Vector2 o,float a,float span,int count,float speed,Shot shape,int col,float turn=0,int life=53,int hole=0)
    {
        int n=CountFor(count);
        for(int i=-n;i<=n;i++)
        {
            if(Abs(i)<hole)continue;
            Fire(o,a+i*span/(2*n),speed+(i&1)*1.8f,shape,col,turn,bloom:1,lifetime:life);
        }
    }

    // A sharply travelling cut. The warning is a sampled line, with no
    // last-tick tracking. The blade can shed shards on either side.
    void StrokeTrail(Vector2 p,Vector2 axis,int step,int ink,Shot style=Rice,int packets=3,float speed=12)
    {
        float a=AngleOf(axis)+((step&1)==0?-.027f:.027f);
        for(int side=-1;side<=1;side+=2)
        for(int j=0;j<packets;j++)
            Fire(p,a+side*(1.37f+j*.24f),speed+j*2,style,ink,spin:side*.014f,waitAt:style==Crystal?180:0,bloom:2,lifetime:30);
    }
}
