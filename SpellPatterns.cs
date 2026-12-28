using System.Numerics;
using static System.MathF;
using static Shot;

// Desktop arrangements. Distances are in screen pixels and time is in tenths
// of a second. Spawn trajectories once. The same predictor drives both what
// is drawn and how the other guests read the next six beats.
internal sealed partial class PlayField
{
    static float SizeOf(Shot type) => type switch
    {
        Small or Scale or Talisman or Knife or Petal => 5,
        Medium => 9, Large => 15, Bubble => 12,
        Rice or Needle => 4, Crystal or Flame => 6, Pellet => 3,
        _ => 7
    };

    void Fire(Vector2 at, float angle, float speed, Shot shape, int ink, float spin=0,
        int waitAt=0, int hold=0, Vector2? then=null, int reflect=0, float gravity=0, int size=0, int target=-1)
    {
        int color = (ink % Palette.Length + Palette.Length) % Palette.Length;
        bullets.Add(new(at, Polar(angle,speed*scale), shape, color, SizeOf(shape)+size,
            spin, waitAt, hold, then*scale, new(width,height),reflect,gravity*scale,target));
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
            case Figure.Wave: case Figure.Memory:
                Waves(t,Card.Figure==Figure.Memory);
                break;
            case Figure.Ripples:
                Ripples(t);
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
                if(t%7==0)
                {
                    for(int layer=0;layer<2;layer++)
                    for(int i=0;i<16;i++)
                    {
                        float b=phase+(i+layer*.5f)*Tau/16+.41f*Sin(i*1.72f+t*.49f);
                        for(int j=0;j<3;j++)
                            Fire(c,b+j*.019f,10+layer*3+j*1.1f,Talisman,layer);
                    }
                    Snipe(c,t/7,5,.096f,19,Talisman,2);
                }
                break;
            case Figure.Horizon:
                // Ten independent sources plant stars, then release them together.
                if(t%22<10)
                    for(int i=0;i<EmitterCount;i++)
                    {
                        float b=Down+.54f*Sin(i*3.4f+a);
                        Fire(Emitter(i),b,12+i%5,Star,(i+t)%7,hold:12-t%22,size:i%3==0?1:-1);
                    }
                break;
            case Figure.Asteroid:
                if(t%4==0)
                    Ring(c,21,phase+1.7f*Sin(phase+t*1.31f),14,Star,(t/4)%3);
                if(t%3==0)
                    for(int j=-1;j<=1;j+=2)
                        for(int i=-1;i<=1;i++)
                            Fire(c+new Vector2(j*72,-20),Down+j*(.87f+.42f*Cos(t*.08f))+i*.33f,11,Star,1,size:3);
                break;
            case Figure.Darkness:
                if(t%16==0)
                    for(int j=0;j<3;j++)
                    for(int k=0;k<2;k++)
                        Ring(c,19,phase+.11f*j+.06f*t+k*.035f,10+2*j+k,Small,j,.006f*(j-1));
                if(t%16 is 5 or 7 or 9 or 11) Snipe(c,t/16,3,.09f,19,Medium,3);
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
                if(t%3==0)
                    for(int i=0;i<7;i++)
                    {
                        float x=width*(.12f+i*.126f);
                        for(int j=-1;j<=1;j+=2)
                            Fire(new(x,82),Down+j*(.45f+.15f*Sin(.45f*a)),12+(t%4),Scale,i);
                        if(i>=3) Fire(new(x+14,82),Down+.62f,15,Scale,(i+2)%7);
                    }
                break;
            case Figure.Agni:
                for(int i=0;i<8;i++)
                {
                    float angle=phase+i*Tau/8+Sin(t*.111f)*.65f;
                    Fire(c,angle,12,Flame,i%3,.027f);
                    Fire(c,angle+.038f,10,Small,1,.027f);
                }
                if(t%7==0) Ring(c,7,a+Sin(t*1.1f),14,Large,0);
                break;
            case Figure.World: case Figure.DollKnives:
                ClockKnives(t,Card.Figure==Figure.World);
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
            case Figure.Winter:
                if(t%13==0)
                    foreach(var target in LockOn(t/13))
                        for(int wing=-1;wing<=1;wing++)
                        for(int j=-6;j<=6;j++)
                        {
                            var v=new Vector2(18-Abs(j)*1.18f,j*1.34f);
                            Fire(c,target.From(c)+wing*.91f+Atan2(v.Y,v.X),v.Length(),Crystal,Math.Abs(j)%2,target:target.Id);
                        }
                if(t%4==0) Ring(c,24,a,8,Pellet,2,.009f);
                break;
            case Figure.Dolls:
                if(t%9==0)
                    for(int j=0;j<8;j++)
                    {
                        int wave=t/9%3;
                        float delta=Sin(phase+(j%4)+t/27*1.7f)*.24f+(wave-1)*.19f;
                        float heading=j<4?.32f+delta:PI-.32f+(wave==1?-delta:delta);
                        for(int m=-7;m<=7;m++)
                            Fire(Doll(j),heading+.006f*m,12,Scale,2,
                                waitAt:8,then:Polar(heading+.119f*m,12+(m+7)%4));
                    }
                break;
            case Figure.Sword:
                if(t%4==0)
                {
                    int lanes=14+t/14;
                    for(int j=0;j<lanes;j++)
                        Fire(new((j+.5f)*width/lanes,height-2),-Down+Sin(j*4.1f+a)*.42f,9+j%4,Rice,1+j%2);
                }
                if(t%7==0) Snipe(c,t/7,3,.245f,11,Medium,0);
                break;
            case Figure.Resurrection:
                if(t%26 is 0 or 3)
                {
                    int ways=16+3*(t/26);
                    for(int i=0;i<ways;i++)
                    {
                        float theta=i*Tau/ways+phase+t/26*.22f;
                        Fire(c,theta,14,Butterfly,1+i%2);
                        for(int j=0;j<4;j++) Fire(c,theta,15+j*1.45f,Needle,2);
                    }
                }
                if(t%26 is 12 or 15 or 18)
                    for(int layer=0;layer<2;layer++)
                        Ring(c,28+t/26*2,-a*.2f,10+3*layer,Butterfly,layer==0?3:0,-.024f);
                break;
            case Figure.Fox:
                if(t%4==0)
                    for(int i=0;i<EmitterCount;i++)
                        Fan(Emitter(i),3,Down+.68f*Sin(a*.4f+i*.67f),.12f,12,Scale,i%2);
                if(t%11==0) Snipe(c,t/11,7,.165f,16,Butterfly,2);
                break;
            case Figure.BlackButterfly:
                if(t%13==0)
                {
                    Ring(c,42,a,11,Butterfly,0,.02f);
                    for(int j=-1;j<=1;j+=2)
                        Fan(At(j<0?.04f:.96f,.28f),25,j<0?.39f:PI-.39f,.07f,13,Butterfly,j<0?1:2,.009f*j);
                    Ring(c,24,-a,17,Knife,3);
                }
                break;
            case Figure.Vision:
                if(t%18==0)
                    for(int i=0;i<26;i++)
                    for(int j=-1;j<=1;j+=2)
                    {
                        float x=width*(i+.5f+.3f*Sin(phase+i+t))/26;
                        Fire(new(x,80),Down+j*.35f,14,Rice,j+1,0,12,5,Polar(Down-j*.53f,15));
                    }
                if(t%10==0) Ring(c,21,a,7,Small,1);
                break;
            case Figure.Apollo13:
                // Two 15-way sets fan apart after the same short pause.
                if(t%11==0)
                    for(int set=0;set<2;set++)
                    for(int j=0;j<15;j++)
                    {
                        float theta=phase+Tau*j/15+1.4f*Sin(t*.31f+set*4.21f);
                        for(int n=-2;n<=2;n++)
                            Fire(c,theta,13,Math.Abs(n)==2?Small:Rice,set,waitAt:6,hold:4,
                                then:Polar(theta+n*.053f,12+1.7f*n));
                    }
                break;
            case Figure.Jewel:
                if(t%6==0)
                    for(int i=-13;i<=13;i++)
                        Fire(c,-Down+i*.111f,13,Math.Abs(i)%5==0?Bubble:Small,i,gravity:.62f);
                if(t%15<6)
                    foreach(var target in LockOn(t/15))
                    for(int j=-1;j<=1;j+=2)
                    {
                        var origin=c+Polar(target.From(c)+PI/2,j*78*scale);
                        Fire(origin,target.From(origin),21,Needle,3,size:2,target:target.Id);
                    }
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
            case Figure.Leaves:
                if(t%3==0)
                    for(int i=0;i<28;i++)
                    {
                        float wind=(i%2==0?1:-1)*(.38f+.2f*Sin(a*.45f));
                        Fire(At((i+.5f)/28,.08f),Down+wind,15+i%3,Petal,i%3,i%2==0?.005f:-.005f);
                    }
                break;
            case Figure.Sea:
                // Fixed water curtains and vertical rain stay single, even at a banquet.
                for(int j=-1;j<=1;j+=2)
                {
                    float opening=.12f+.17f*(1-Cos(t*.12f))*.5f;
                    for(int i=0;i<5;i++)
                        Fire(At(.5f+j*(opening+.045f*i),.08f),Down+j*.07f,12+i%2,
                            i==0?Crystal:Rice,i%3,j*.006f);
                }
                if(t%8==0) Fan(c,5,Down,.22f,17,Medium,3);
                if(t%14<3+t/29) Snipe(c,t/14,1,0,18,Small,1);
                break;
            case Figure.Virtue:
                if(t%3==0)
                    for(int j=-1;j<=1;j+=2)
                    {
                        int ink=j<0?t/16%2:2+t/16%2;
                        for(int i=0;i<14;i++)
                            Fire(At(.5f+j*(.09f+i*.024f),.13f),Down+j*(.38f+.23f*Sin(a)),12+t*.068f,Talisman,ink);
                    }
                break;
            case Figure.Hoop:
                if(t%22==0)
                    foreach(var target in LockOn(t/22))
                    for(int i=0;i<24;i++)
                    for(int r=0;r<3;r++)
                    {
                        float theta=Tau*i/24;
                        var v=Polar(target.From(c),13)+Polar(theta,2+r*.88f);
                        Fire(c+Polar(theta,12+r*5),Atan2(v.Y,v.X),v.Length(),Small,r,reflect:2-r,target:target.Id);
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
            case Figure.Sun:
                if(t%3==0)
                    for(int i=0;i<20;i++)
                    {
                        float b=Tau*i/20+a*.17f;
                        float distance=Min((width*.5f-8)/Max(.001f,Abs(Cos(b))),(height*.45f)/Max(.001f,Abs(Sin(b))));
                        Fire(c+Polar(b,distance),b+PI,10+t*.026f,Small,1);
                    }
                if(t>=20)
                    for(int j=0;j<2;j++)
                    {
                        float aim=j*PI+phase+.068f*t+.00049f*t*t;
                        Fire(c,aim,16,Pellet,2);
                        Fire(c,aim+.035f,12,Pellet,3);
                    }
                break;
            case Figure.Id:
                for(int i=0;i<6;i++)
                for(int j=-1;j<=1;j+=2)
                    Fire(c,i*Tau/6+t*.016f+j*.52f*Sin(t*.11f),11,Heart,j<0?1:0,j*.017f);
                break;
            case Figure.Umbrella:
                if(t%4==0)
                    for(int i=0;i<13;i++)
                    {
                        float x=(i+.5f+.42f*Sin(phase+i*13+t))/13;
                        Fire(At(x,.065f),Down-.24f*drift,9+i%5,Rice,i,gravity:.18f,size:i%3==0?3:0);
                    }
                if(t%8==0)
                    for(int j=-4;j<=4;j++)
                        Fire(c,Down-.5f*drift+j*.168f,13,Rice,1,gravity:.19f,size:3);
                break;
            case Figure.Recitation:
                if(t%12==0)
                {
                    Snipe(c,t/12,3,.25f,13,Large,1);
                    Snipe(c,t/12,5,.32f,11,Medium,0);
                    Snipe(c,t/12,1,0,19,Medium,2);
                    if(t>=72) Ring(c,18,a,14,Medium,1);
                }
                for(int i=-2;i<=2;i++)
                    Fire(c,Down+.95f*Sin(a*.54f)+i*.05f,17,Needle,i==0?3:2);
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
            case Figure.Needle:
                if(t%5==0)
                {
                    float turn=phase-t*.044f;
                    for(int i=0;i<34;i++)
                    {
                        float b=i*Tau/34;
                        var blade=new Vector2(17*Cos(b),9*Sin(b));
                        Fire(c,turn+Atan2(blade.Y,blade.X),blade.Length(),Knife,i%2);
                    }
                    Snipe(c,t/5,3,.095f,22,Knife,2,size:3);
                }
                break;
            case Figure.Sorrow:
                // A pair of open arcs, three waves per set. No guest is the
                // centre of a safe zone or the origin of somebody else's shot.
                if(t%38 is 0 or 10 or 20)
                    for(int wing=-1;wing<=1;wing+=2)
                    for(int i=-13;i<=13;i++)
                    {
                        float b=i*.108f;
                        float tilt=(t%38/10-1)*.19f;
                        var p=At(.5f+wing*(.315f-.19f*Cos(b)),.2f+.142f*Sin(b));
                        Fire(p,Down+tilt,12,Small,wing==1?0:1,waitAt:0,hold:4);
                        Fire(p,Down+tilt,14,Rice,2,waitAt:0,hold:6);
                    }
                break;
            case Figure.Flag:
                for(int i=0;i<7;i++)
                    if(i!=t/20%7 && t%20<15)
                        Fire(At(.01f,.12f+.115f*i+.005f*(t%20)),.044f,22,Needle,i%2,size:1);
                if(t%3==0)
                    for(int i=0;i<13;i++)
                        Fire(At((i+.5f+.39f*Sin(i*2.1f+phase+t)) /13,.065f),
                            Down+.29f*Sin(a+i*4.69f+t),12+i%3,Star,2+i%2,size:1);
                break;
            case Figure.Apollo:
                if(t%23<4)
                    for(int i=0;i<48;i++)
                        Fire(c,phase+i*Tau/48+t/23*.2f,18,Star,i%2,reflect:1);
                break;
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

    internal int EmitterCount => Card.Figure switch { Figure.Horizon=>10, Figure.Fox=>12, _=>0 };
    internal Vector2 Emitter(int i)
    {
        float b=phase+Tau*i/EmitterCount;
        int t=Tick-Release;
        if(Card.Figure==Figure.Horizon)
        {
            b+=t*.041f;
            return source+new Vector2(width*.245f*Cos(b),height*.14f*Sin(b));
        }
        return At((i+.7f)/12.4f+.014f*Cos(b+t*.07f),.19f+.075f*Sin(2*b+t*.067f));
    }

    Vector2 At(float x, float y) => new(width*x,height*y);
    internal Vector2 Doll(int i) => At(i<4?.14f:.86f,.23f+.12f*(i%4));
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

    void Ripples(int t)
    {
        // Uneven cadence and centres make the rings overtake each other.
        ReadOnlySpan<int> beats=[0,20,37,52,65,77,88,98,107,115,122,129];
        for(int i=0;i<beats.Length;i++)
        {
            int delay=beats[i]-t;
            if (delay<0 || delay>6) continue;
            float theta=phase+i*2.4f;
            Vector2 p=At(.5f+.275f*Cos(theta),.42f+.19f*Sin(theta));
            if(delay>0) Mark(p,delay,i);
            else Ring(p,57,i*.15f,7.5f+i%3*1.4f,Small,i,reflect:2);
        }
    }

    void ClockKnives(int t,bool world)
    {
        int age=t%40, volley=t/40;
        if(world)
        {
            if(age is 0 or 4)
                for(int i=0,ways=age==0?12:14;i<ways;i++)
                {
                    float b=phase+i*Tau/ways+t*.046f;
                    Fire(source,b,13,Flame,0,0,12-age,13,Polar(b+(i%2==0?.38f:0),13));
                }
            if(age is 12 or 16 or 20)
                for(int i=0;i<12;i++)
                {
                    float theta=Tau*i/12+phase+volley*.61f+age*.026f;
                    Vector2 p=At(.5f+.4f*Cos(theta),.54f+.32f*Sin(theta));
                    foreach(var target in LockOn(volley))
                        Fire(p,target.From(p),17,Knife,1,hold:25-age,target:target.Id);
                    Fire(p,theta+PI+Sin(i+age)*.92f,16,Knife,2,hold:25-age);
                }
            return;
        }

        // Blue three-deep salvos follow the selected bearings. The red fan
        // and scatter of green knives are shared by the whole party.
        if(age is 0 or 5)
        {
            foreach(var target in LockOn(volley))
                for(int i=0;i<15;i++)
                for(int j=0;j<3;j++)
                    Fire(source,target.From(source)+i*Tau/15,12+2*j,Knife,0,
                        waitAt:13-age,hold:11,target:target.Id);
            for(int i=-3;i<=3;i++)
            for(int j=0;j<4;j++)
                Fire(source,Down+i*.21f+.34f*Sin(phase+volley),11+j*2,Knife,1,waitAt:13-age,hold:11);
        }
        if(age is 15 or 19)
            for(int i=0;i<28;i++)
            {
                float b=phase+i*Tau/28+age*.05f;
                Fire(source+Polar(b,105*scale),b+.43f*Sin(b*5),17,Knife,2,hold:24-age,reflect:i%2);
            }
    }
}
