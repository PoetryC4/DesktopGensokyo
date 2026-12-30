using System.Numerics;
using static System.MathF;
using static Shot;

// Desktop arrangements. Distances are in screen pixels and time is in tenths
// of a second. Spawn trajectories once. The same predictor drives both what
// is drawn and how the other guests read the next six beats.
internal sealed partial class PlayField
{
    void Fire(Vector2 at, float angle, float speed, Shot shape, int ink, float spin=0,
        int waitAt=0, int hold=0, Vector2? then=null, int reflect=0, float gravity=0, int size=0, int target=-1,
        int bloom=0, int releaseInk=-1, int lifetime=132, Func<int,Vector2>? path=null, bool keepForPath=false)
    {
        int color = (ink % Palette.Length + Palette.Length) % Palette.Length;
        bullets.Add(new(at, Polar(angle,speed*scale), shape, color, ShotSizes.Radius(shape)+size,
            spin, waitAt, hold, then*scale, new(width,height),reflect,gravity*scale,target,bloom,releaseInk,lifetime) { PositionAt=path, KeepForPath=keepForPath });
    }

    void Ring(Vector2 at, int count, float offset, float speed, Shot shape, int ink,
        float spin=0, int reflect=0, int size=0)
    {
        for (int i=0;i<count;i++)
            Fire(at, offset+Tau*i/count, speed, shape, ink, spin, reflect:reflect, size:size);
    }

    void Fan(Vector2 at, int n, float angle, float gap, float speed, Shot shape, int ink, float spin=0)
    {
        for (int i=0;i<n;i++) Fire(at,angle+(i-(n-1)*.5f)*gap,speed,shape,ink,spin);
    }

    readonly record struct Target(int Id, Vector2 Position)
    {
        public float From(Vector2 origin) => Atan2(Position.Y-origin.Y,Position.X-origin.X);
    }
    const int MaxLocks = 3;
    readonly Target[] locks = new Target[MaxLocks];
    int lockedVolley = -1, cursor, lockCount;

    // All emitters in a salvo share the same snapshots. Advance a rotating
    // queue once at the start of the next salvo, never for individual pellets.
    ReadOnlySpan<Target> LockOn(int volley)
    {
        if (lockedVolley!=volley)
        {
            if (lockedVolley<0 && runners.Length>0) cursor=(int)((uint)Seed%(uint)runners.Length);
            lockedVolley=volley;
            lockCount=Math.Min(runners.Length,MaxLocks);
            for(int i=0;i<lockCount;i++)
            {
                var r=runners[cursor];
                locks[i]=new(r.Id,r.Pos);
                cursor=(cursor+1)%runners.Length;
            }
        }
        return locks.AsSpan(0,lockCount);
    }

    void Snipe(Vector2 at,int volley,int count,float gap,float speed,Shot shape,int ink,int size=0)
    {
        foreach(var target in LockOn(volley))
            for(int j=0;j<count;j++)
                Fire(at,target.From(at)+(j-(count-1)*.5f)*gap,speed,shape,ink,size:size,target:target.Id);
    }

    void Mark(Vector2 at, int ticks, int ink=0)
    {
        if (ticks is >=1 and <=6)
            marks.Add(new(new(at.X,at.Y),ink%Palette.Length,ticks,18));
    }
    // Near the end leave room for the last shot to travel and disperse.
    void Pattern(int t)
    {
        if (t<0) { Mark(source,-t); return; }
        if (t>=AttackTicks)
        {
            if (Card.Figure==Figure.Barrier) Duplex(t);
            return;
        }
        var c=source;
        switch (Card.Figure)
        {
            case Figure.Wave:
                Waves(t,Card.RecalledFrom.HasValue);
                break;
            case Figure.Ripples:
                TunedRipples(t);
                break;
            case Figure.Hell:
                PureHell(t);
                break;
            case Figure.Copies:
                FourOfAKind(t);
                break;
            case Figure.Barrier:
                Duplex(t);
                break;
            case Figure.FinalSpark:
                SparkPattern(t);
                break;
            case Figure.Moonlight:
                Midboss(t);
                break;
            case Figure.Freeze:
                PerfectFreeze(t);
                break;
            case Figure.Rainbow:
                TunedRainbow(t);
                break;
            case Figure.Selene:
                SilentSelene(t);
                break;
            case Figure.RoyalFlare:
                RoyalFlare(t);
                break;
            case Figure.DollKnives:
                KillingDoll(t);
                break;
            case Figure.Scarlet:
                int sweep=t/26, age=t%26; // three pairs of clockwise and counter-clockwise sweeps
                int lead=sweep%2==0?5:3;
                if(age<lead*2 && age%2==0)
                    foreach(var target in LockOn(sweep))
                        ScarletShot(target.From(c),target.Id);
                else if(age>=lead*2 && age<lead*2+16)
                    ScarletShot(Down+(age-lead*2)*Tau/16*(lead==5?1:-1),-1);
                break;
            case Figure.Resurrection:
                TunedResurrection(t);
                break;
            case Figure.Fox:
                TwelveGenerals(t);
                break;
            case Figure.Phoenix:
                PhoenixDive(t);
                break;
            case Figure.Steps:
                ThreeSteps(t);
                break;
            case Figure.Recitation:
                TunedRecitation(t);
                break;
            case Figure.Constitution:
                SeventeenArticles(t);
                break;
            case Figure.ScarletGensokyo or Figure.FragileWing or Figure.BarrageHeart or Figure.TableTurning or
                 Figure.GuardianDance or Figure.WhiteDolls or Figure.Stygian or Figure.KarmicSlash or
                 Figure.LifeAndDeath or Figure.DanmakuBarrier or Figure.FireflyNight or Figure.OwlCry or
                 Figure.GensokyoLegend or Figure.DragonSeal or Figure.DoubleSpark or Figure.RisingGame or
                 Figure.BuddhistDiamond or Figure.RadiantWorld or Figure.ReturningBridge:
                EarlyPattern(t);
                break;
            case Figure.HarvestPromise or Figure.GreatBellFire or Figure.KappaFalls or Figure.PeerlessWind or
                 Figure.RadiantNation or Figure.FamilySecret or Figure.YamatoTorus or Figure.DivineWind or Figure.ShrineRitual or
                 Figure.RainFrog or Figure.MiasmaFever or Figure.ShiroAsh or Figure.AncientNeedles or
                 Figure.RunawayFusion or Figure.UnconsciousGene or Figure.SubterraneanRose or Figure.GoldScanner or
                 Figure.NightTrain or Figure.UmbrellaFlash or Figure.FlawlessVajra or Figure.Superhuman or
                 Figure.HeianDream or Figure.Yorimasa:
                MiddlePattern(t);
                break;
            case Figure.CherrySnow or Figure.ChargedYahoo or Figure.PoisonMurder or Figure.Gagouji or
                 Figure.Banquet or Figure.TanukiChanges or Figure.TidalScale or Figure.NinthHead or
                 Figure.FullMoonHowl or Figure.KotoRequiem or Figure.ReverseBow or Figure.SevenIssun or
                 Figure.SpiritDrum or Figure.Sticking or Figure.EagleShot or Figure.September or
                 Figure.IndigoDream or Figure.Egret or Figure.GrazeInferno or Figure.KillingLily or
                 Figure.ShiveringStar or Figure.LunarImpact:
                LatePattern(t);
                break;
            default: throw new InvalidOperationException($"No emitter for {Card.Figure}");
        }
    }

    void ScarletShot(float angle,int target)
    {
        Fire(source,angle,22,Bubble,0,size:6,target:target);
        for(int j=0;j<13;j++)
        {
            float bend=Sin(j*2.4f+Tick*.79f);
            Fire(source,angle+bend*.1f,19-j*.69f,j<3?Medium:Small,j%2,
                waitAt:11,then:Polar(angle+bend*.6f,12),target:target);
        }
    }

    // Ran's six pairs fan out in sequence. Once posted, their crosses
    // stay on the field when Ran flies to the right and back.
    internal int EmitterCount => Card.Figure==Figure.Fox && Tick>=Release
        ? Math.Clamp(2+2*((Tick-Release)/7),2,12) : 0;
    internal Vector2 Emitter(int i)
    {
        ReadOnlySpan<Vector2> posts=[new(.42f,.825f),new(.395f,.75f),new(.455f,.565f),
            new(.36f,.49f),new(.12f,.37f),new(.16f,.23f)];
        int pair=i/2;
        var p=posts[pair];
        float u=Math.Clamp((Tick-Release-pair*7)/28f,0,1);
        return Vector2.Lerp(perch,At(.5f+((i&1)==0 ? -p.X : p.X),p.Y),u);
    }

    Vector2 At(float x, float y) => new(width*x,height*y);
    internal Vector2 Mirror(int i)
    {
        if(i==0) return source;
        float jump=Max(0,Min(1,(Tick-Entry)/14f));
        // The three copies take short hops between bursts. Both the
        // visible clone and the emission point read this exact position.
        ReadOnlySpan<Vector2> pads=i switch
        {
            1 => [new(.19f,.27f),new(.29f,.31f),new(.18f,.22f),new(.31f,.27f)],
            2 => [new(.81f,.24f),new(.76f,.33f),new(.88f,.27f),new(.78f,.21f)],
            _ => [new(.52f,.40f),new(.43f,.38f),new(.58f,.43f),new(.39f,.42f)]
        };
        int t=Math.Clamp(Tick-Release-4*i,0,AttackTicks-1);
        int j=t/38;
        float u=Math.Clamp((t%38-25)/12f,0,1);
        var pad=Vector2.Lerp(pads[j%4],pads[(j+1)%4],u);
        return Vector2.Lerp(source,At(pad.X,pad.Y),jump);
    }

    // Constant angular acceleration of the emitter, never of a flying grain.
    // At a multiple of the spoke spacing the next volley lines up with the
    // previous one, although the emitter has never stopped or reversed.
    void Waves(int t, bool memory)
    {
        int ways=memory?7:5, slices=memory?3:5;
        int period=memory?216:360;
        double pitch=Math.Tau/ways;
        float speed=memory?14:17;
        for(int sub=0;sub<slices;sub++)
        {
            int n=t*slices+sub;
            int triangular=n*(n-1)/2;
            double angle=Math.PI/2+pitch*(triangular%period)/period;
            for(int j=0;j<ways;j++)
            {
                float b=(float)(angle+j*pitch);
                // AdvanceBullets moves a whole beat. Stagger the launch so
                // multiple bursts in a 100 ms frame stay radially separated.
                Fire(source-Polar(b,sub*speed*scale/slices),b,speed,Rice,memory?1:0);
            }
        }
    }
}
