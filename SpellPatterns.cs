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
        int bloom=0, int releaseInk=-1, int lifetime=132)
    {
        int color = (ink % Palette.Length + Palette.Length) % Palette.Length;
        bullets.Add(new(at, Polar(angle,speed*scale), shape, color, ShotSizes.Radius(shape)+size,
            spin, waitAt, hold, then*scale, new(width,height),reflect,gravity*scale,target,bloom,releaseInk,lifetime));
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
        if (t>132) return;
        float a=phase + .12f*t;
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
                // All four layers are independent of visitor positions.
                if(t%9==0) Ring(At(.5f+.16f*Cos(phase+t*1.21f),.24f+.08f*Sin(t*2.07f)),28,a*.27f,11,Small,0);
                if(t>=28 && t%5==0)
                    for(int j=-1;j<=1;j+=2)
                        Fan(c+new Vector2(width*.16f*j,0),10,Down+j*(.37f+Sin(a)*.55f),.151f,14,Small,1);
                if(t>=57 && t%15==0)
                    for(int j=-1;j<=1;j+=2)
                        Ring(c+new Vector2(width*.22f*j,0),52,-a*.23f,19,Small,2);
                if(t>=91 && t%5==0) Ring(c,24,Down+PI/24,16,Rice,3);
                break;
            case Figure.Copies:
                for(int i=0;i<4;i++)
                {
                    var p=Mirror(i);
                    if(t%15==0)
                    {
                        Ring(p,16,a,10,Rice,i,i%2==0?.012f:-.012f);
                        if(i<2) Ring(p,12,-a,9,Medium,i);
                        else Snipe(p,t/15,5,.125f,14,Medium,i);
                    }
                    else Mark(p,15-t%15,i);
                }
                break;
            case Figure.Barrier:
                Duplex(t);
                break;
            case Figure.FinalSpark: case Figure.MasterSpark:
                SparkPattern(t,Card.Figure==Figure.FinalSpark);
                break;
            case Figure.Moonlight:
                Midboss(t);
                break;
            case Figure.Freeze:
                int shard=t%42;
                if(shard<12)
                    for(int j=0;j<22;j++)
                    {
                        float angle=phase+j*2.4f+shard*.53f;
                        float speed=7+(j*7+shard*5)%15;
                        Fire(c,angle,speed,Small,j,0,17-shard,10,Polar(phase+j*1.3f-shard,10+j%5));
                    }
                if(shard is 18 or 22 or 26)
                    Snipe(c,t/42,shard==22?11:12,.115f,18,Crystal,2);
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
                int sweep=t/31, age=t%31;
                int lead=sweep%2==0?5:3;
                if(age<lead*2 && age%2==0)
                    foreach(var target in LockOn(sweep))
                        ScarletShot(target.From(c),target.Id);
                else if(age>=lead*2 && age<lead*2+17)
                    ScarletShot(Down+(age-lead*2)*Tau/17*(lead==5?1:-1),-1);
                break;
            case Figure.Resurrection:
                TunedResurrection(t);
                break;
            case Figure.Fox:
                if(t%4==0)
                    for(int i=0;i<EmitterCount;i++)
                        Fan(Emitter(i),3,Down+.68f*Sin(a*.4f+i*.67f),.12f,12,Scale,i%2);
                if(t%11==0) Snipe(c,t/11,7,.165f,16,Butterfly,2);
                break;
            case Figure.Phoenix:
                if(t%15==0)
                {
                    Ring(c,31,a,11,Small,1);
                    foreach(var target in LockOn(t/15))
                    {
                        float dir=target.From(c);
                        Fire(c,dir,19,Bubble,2,target:target.Id);
                        for(int i=1;i<=12;i++)
                        for(int j=-1;j<=1;j+=2)
                        {
                            float x=i/12f;
                            float b=dir+x*j*1.07f;
                            Fire(c,b,15-4*Sin(x*Tau),Flame,i%3,-j*.013f,target:target.Id);
                            Fire(c,b,12-4*Sin(x*Tau),Petal,0,-j*.013f,target:target.Id);
                        }
                    }
                }
                break;
            case Figure.Steps:
                if(t%34 is 0 or 8 or 16)
                {
                    int step=t%34/8;
                    bool even=t/34%2!=0;
                    if(step<2)
                        Ring(c,38+step*12,a*.46f,11+2*step,Crystal,(even?2:0)+step,step==0?.015f:-.015f);
                    else Ring(c,even?27:42,a,18,even?Large:Medium,2);
                }
                break;
            case Figure.Recitation:
                TunedRecitation(t);
                break;
            case Figure.Constitution:
                int rays=t%45;
                if(rays%15<10)
                    for(int i=0;i<17;i++)
                    {
                        float heading=i*Tau/17+phase+(rays/15==1?-1:1)*.013f*(rays%15);
                        Fire(c,heading,18,Needle,i%2,size:2);
                        if(rays%15 is 4 or 8)
                            Fire(c,heading,13,Talisman,2,waitAt:8,then:Polar(heading+.84f,12));
                    }
                break;
            case Figure.ScarletGensokyo or Figure.FragileWing or Figure.BarrageHeart or Figure.TableTurning or
                 Figure.GuardianDance or Figure.WhiteDolls or Figure.Stygian or Figure.KarmicSlash or
                 Figure.LifeAndDeath or Figure.DanmakuBarrier or Figure.FireflyNight or Figure.OwlCry or
                 Figure.GensokyoLegend or Figure.DragonSeal or Figure.DoubleSpark or Figure.RisingGame or
                 Figure.BuddhistDiamond or Figure.RadiantWorld or Figure.ReturningBridge:
                EarlyPattern(t);
                break;
            case Figure.HarvestPromise or Figure.GreatBellFire or Figure.KappaFalls or Figure.PeerlessWind or
                 Figure.RadiantNation or Figure.FamilySecret or Figure.YamatoTorus or Figure.ShrineRitual or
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
        Fire(source,angle,18,Large,0,target:target);
        for(int j=0;j<7;j++)
        {
            float bend=Sin(j*2.4f);
            Fire(source,angle+bend*.08f,16-j*.84f,j<3?Medium:Small,j%2,
                waitAt:11,then:Polar(angle+bend*.6f,12),target:target);
        }
    }

    internal int EmitterCount => Card.Figure switch { Figure.Fox=>12, _=>0 };
    internal Vector2 Emitter(int i)
    {
        float b=phase+Tau*i/EmitterCount;
        int t=Tick-Release;
        return At((i+.7f)/12.4f+.014f*Cos(b+t*.07f),.19f+.075f*Sin(2*b+t*.067f));
    }

    Vector2 At(float x, float y) => new(width*x,height*y);
    internal Vector2 Mirror(int i)
    {
        if(i==0) return source;
        float jump=Max(0,Min(1,(Tick-Entry)/14f));
        return Vector2.Lerp(source,At(i switch {1=>.2f,2=>.8f,_=>.5f},i==3?.53f:.37f),jump);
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
