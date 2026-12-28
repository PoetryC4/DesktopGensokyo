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
        int waitAt=0, int hold=0, Vector2? then=null, int reflect=0, float gravity=0, int size=0)
    {
        int color = (ink % Palette.Length + Palette.Length) % Palette.Length;
        bullets.Add(new(at, Polar(angle,speed*scale), shape, color, SizeOf(shape)+size,
            spin, waitAt, hold, then*scale, new(width,height),reflect,gravity*scale));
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

    float Aim(Vector2 from, int index)
    {
        if (runners.Length==0) return Down;
        var d = runners[index%runners.Length].Pos-from;
        return Atan2(d.Y,d.X);
    }

    void Mark(Vector2 at, int ticks, int ink=0)
    {
        if (ticks is >=1 and <=6)
            marks.Add(new(new(at.X,at.Y),ink%Palette.Length,ticks,18));
    }
    int N(int count) => compact ? Math.Max(3,count*2/3) : count;
    // Near the end leave room for the last shot to travel and disperse.
    void Pattern(int t)
    {
        if(Card.Figure==Figure.Jar)
        {
            if(t<0) Mark(source,-t);
            GalaxyJar(t);
            return;
        }
        if (t<0) { Mark(source,-t); return; }
        if (t>132) return;
        float a=phase + .12f*t;
        int side = (t/12)%2==0 ? 1 : -1;
        int k=t/12;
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
                // The later phases add layers without dropping the original red ring.
                if (t%13==0) Ring(c,N(42),a*.27f,10,Small,0);
                if (t>=28 && t%7==0)
                    for(int j=-1;j<=1;j+=2)
                        Fan(c+new Vector2(width*.16f*j,0),N(13),Down+j*(.37f+Sin(a)*.55f),.151f,14,Small,1);
                if (t>=57 && t%18==4) Ring(c,N(36),-a*.23f,19,Small,2);
                if (t>=91 && t%6==0) Ring(c,N(16),.7f*a,16,Rice,3);
                break;
            case Figure.Copies:
                // Three satellite images and the real caster make four fans.
                for(int i=0;i<4;i++)
                {
                    var p=Mirror(i);
                    if (t%15==0)
                    {
                        Fan(p,N(11),Aim(p,t/15+i),.13f,13+i%2*3,Rice,i,(i%2==0?1:-1)*.012f);
                        Ring(p,N(10),a,8,t<15?Small:Medium,i);
                    }
                    else Mark(p,15-t%15,i);
                }
                break;
            case Figure.Barrier:
                // Two concentric squares. Different angular speeds exchange
                // their diagonals, so the gaps slide as the seals expand.
                if (t%10==0)
                    for(int j=0;j<2;j++)
                    for(int edge=0;edge<4;edge++)
                    for(int i=0;i<N(9);i++)
                    {
                        float x=2f*i/N(9)-1;
                        Fire(c,edge*PI/2+Atan(x)+(j==0?a:-a)*.31f,(10+j*4)*Sqrt(1+x*x),Talisman,j);
                    }
                break;
            case Figure.Stardust:
                for(int i=0;i<7;i++)
                {
                    float theta=Tau*i/7+.7f*Sin(t*.15f)+phase;
                    Fire(c,theta,11+4*Cos(.35f*t+i),Star,i,.012f,size:t%6==0?2:-2);
                }
                if (t%16==0) Ring(c,N(18),a,17,Star,t/16,0,size:2);
                break;
            case Figure.Galaxy:
                for (int i=0;i<3;i++)
                {
                    float limb=i*Tau/3+phase+.102f*t;
                    Fire(c,limb,11,Star,i,.013f,size:2);
                    for (int j=0;j<3;j++)
                        Fire(c,limb+.08f*Sin(i+j*t*.17f),12+2*j,Star,j,-.011f,size:-2);
                }
                break;
            case Figure.Darkness:
                if (t%11==0)
                {
                    for(int j=0;j<3;j++) Ring(c,N(17),phase+.11f*j+.06f*t,10+2*j,Small,j,.006f*(j-1));
                    Fan(c,5,Aim(c,k),.09f,19,Medium,3);
                }
                break;
            case Figure.Freeze:
                // Independent shards stop on the same beat, fresh ice keeps
                // moving, then the original field scatters with new headings.
                int shard=t%44;
                if (shard<12)
                    for(int j=0;j<N(17);j++)
                    {
                        float angle=phase+j*2.4f+shard*.53f;
                        float speed=7+(j*7+shard*5)%15;
                        Fire(c,angle,speed,Small,j,0,17-shard,10,Polar(phase+j*1.3f-shard,10+j%5));
                    }
                if (shard is 18 or 22 or 26)
                    Fan(c,N(21),Aim(c,k),.145f,17,Crystal,2);
                break;
            case Figure.Rainbow:
                if(t%3==0)
                    for(int i=0;i<7;i++)
                    {
                        float x=width*(.12f+i*.126f);
                        for(int j=-1;j<=1;j+=2)
                            Fire(new(x,82),Down+j*(.45f+.15f*Sin(.45f*a)),12+(t%4),Scale,i);
                    }
                break;
            case Figure.Agni:
                for(int i=0;i<N(7);i++)
                {
                    float angle=phase+i*Tau/N(7)+Sin(t*.111f)*.65f;
                    Fire(c,angle,12,Flame,i%3,.027f);
                    Fire(c,angle+.038f,10,Small,1,.027f);
                }
                break;
            case Figure.World: case Figure.Luna:
                ClockKnives(t,Card.Figure==Figure.World);
                break;
            case Figure.Scarlet:
                if(t%10==0)
                    for(int i=-3;i<=3;i++)
                    {
                        float angle=Aim(c,k)+i*.44f;
                        Fire(c,angle,16,Large,0);
                        for(int j=0;j<8;j++)
                            Fire(c,angle+Sin(j*2.4f)*.08f,15-j*.84f,j<3?Medium:Small,j%2,
                                waitAt:15,then:Polar(angle+Sin(j*2.4f)*.6f,12));
                    }
                break;
            case Figure.Winter:
                if (t%13==0)
                    for(int wing=-1;wing<=1;wing++)
                    for(int j=-N(7);j<=N(7);j++)
                    {
                        var v=new Vector2(18-Abs(j)*1.18f,j*1.34f);
                        Fire(c,Aim(c,t/13)+wing*.91f+Atan2(v.Y,v.X),v.Length(),Crystal,Math.Abs(j)%2);
                    }
                if (t%4==0) Ring(c,N(19),a,8,Pellet,2,.009f);
                break;
            case Figure.Dolls:
                if(t%7==0)
                    for(int j=0;j<8;j++)
                    {
                        float heading=(j<4?.3f:PI-.3f)+Sin(a+j%4)*.28f;
                        for(int m=-2;m<=2;m++)
                            Fire(Doll(j),heading+.018f*m,12,Scale,2+j%2,
                                waitAt:9,then:Polar(heading+.245f*m,13));
                    }
                break;
            case Figure.Sword:
                if(t%4==0)
                    for(int j=0;j<N(15);j++)
                        Fire(new((j+.5f)*width/N(15),height-2),-Down+Sin(j*4.1f+a)*.42f,9+j%4,Rice,1+j%2);
                if(t%9==0) Fan(c,3,Aim(c,t/9),.29f,22,Medium,0);
                break;
            case Figure.Resurrection:
                if(t%26 is 0 or 3)
                    for(int i=0;i<N(18);i++)
                    {
                        float theta=i*Tau/N(18)+phase+t/26*.22f;
                        Fire(c,theta,14,Butterfly,1+i%2);
                        for(int j=0;j<4;j++)Fire(c,theta,15+j*1.45f,Needle,2);
                    }
                if(t%26 is 12 or 15 or 18)
                    Ring(c,N(t<65?29:39),-a*.2f,11,Butterfly,t%26==15?3:0,-.024f);
                break;
            case Figure.Fox:
                if(t%14==0)
                {
                    var p=At(.5f+.29f*Sin(a),.44f+.15f*Cos(a));
                    Fan(p,N(9),Aim(p,k),.08f,14,Small,0);
                    Ring(p,N(28),a,12,Butterfly,0,.01f);
                    Ring(p,N(28),a+.09f,10,Butterfly,2,-.015f);
                }
                else Mark(At(.5f+.29f*Sin(a+.12f*(14-t%14)),.44f+.15f*Cos(a+.12f*(14-t%14))),14-t%14);
                break;
            case Figure.BlackButterfly:
                if(t%16==0)
                    for(int i=0;i<N(36);i++)
                    {
                        float b=Tau*i/N(36)+a;
                        Fire(c,b,11,Butterfly,i%2,.02f);
                        Fire(c+Polar(b,height*.46f),b+PI,9,Butterfly,2+i%2,-.008f);
                    }
                break;
            case Figure.Vision:
                if(t%18==0)
                    for(int i=0;i<N(22);i++)
                    for(int j=-1;j<=1;j+=2)
                    {
                        float b=Down+j*.35f;
                        Fire(new(width*(i+.5f)/N(22),80),b,14,Rice,j+1,0,12,5,Polar(Down-j*.53f,15));
                    }
                break;
            case Figure.Jewel:
                if(t%7==0)
                    for(int i=-N(10);i<=N(10);i++)
                        Fire(c,-Down+i*.142f,13,Abs(i)%5==0?Bubble:Small,i,gravity:.62f);
                if(t%11==0)Fan(c,5,Aim(c,k),.09f,18,Needle,3);
                break;
            case Figure.Phoenix:
                if(t%13==0)
                {
                    Fire(c,Down,20,Bubble,2);
                    for(int i=1;i<=N(17);i++)
                    for(int j=-1;j<=1;j+=2)
                    {
                        float x=(float)i/N(17);
                        float b=Down+x*j*1.15f;
                        Fire(c,b,15-4*Sin(x*Tau),Flame,i%3,-j*.013f);
                        Fire(c,b,12-4*Sin(x*Tau),Petal,0,-j*.013f);
                    }
                }
                break;

            case Figure.Leaves:
                if(t%3==0)
                    for(int i=0;i<N(11);i++)
                        Fire(At((i+.5f)/N(11),.08f),Down+.56f*Sin(t*.083f+i*.17f),14+i%3,Petal,i%3,.008f);
                if(t%13==0)Ring(c,N(28),a,11,Small,3,-.021f);
                break;
            case Figure.Sea:
                // Two water curtains open outward then close behind the gap.
                for(int j=-1;j<=1;j+=2)
                {
                    float opening=.11f+.17f*(1-Cos(t*.12f))*.5f;
                    for(int i=0;i<N(5);i++)
                        Fire(At(.5f+j*(opening+.045f*i),.08f),Down+j*.07f,12+i%2,
                            i==0?Crystal:Rice,i%3,j*.006f);
                }
                if(t%12==0)Fan(c,5,Down,.22f,17,Medium,3);
                break;
            case Figure.Virtue:
                if (t%4==0)
                    for(int j=-1;j<=1;j+=2)
                    {
                        int ink=j<0?t/16%2:2+t/16%2;
                        for(int i=0;i<N(12);i++)
                            Fire(At(.5f+j*(.09f+i*.027f),.13f),Down+j*(.38f+.23f*Sin(a)),15,Talisman,ink);
                    }
                break;
            case Figure.Hoop:
                if (t%24==0)
                    for(int i=0;i<N(22);i++)
                    for(int r=0;r<3;r++)
                    {
                        float theta=Tau*i/N(22);
                        var v=Polar(Aim(c,k),13)+Polar(theta,2+r*.88f);
                        Fire(c+Polar(theta,12+r*5),Atan2(v.Y,v.X),v.Length(),Small,r,reflect:2-r);
                    }
                break;
            case Figure.Steps:
                if(t%38 is 0 or 8 or 16)
                {
                    int step=t%38/8;
                    Ring(c,N(27+step*10),a*.46f,10+2*step,Crystal,step,step%2==0?.015f:-.015f);
                }
                if(t%38==22)Ring(c,N(19),a,19,Large,0);
                break;
            case Figure.Sun:
                if(t%3==0)
                    for(int i=0;i<N(12);i++)
                    {
                        float b=Tau*i/N(12)+a*.17f;
                        float distance=Min((width*.5f-8)/Max(.001f,Abs(Cos(b))),(height*.45f)/Max(.001f,Abs(Sin(b))));
                        Fire(c+Polar(b,distance),b+PI,10,Small,1);
                    }
                for(int j=0;j<2;j++)
                {
                    Fire(c,j*PI+a*.67f,16,Star,2,size:2);
                    Fire(c,j*PI+a*.67f+.07f,12,Pellet,3);
                }
                break;
            case Figure.Id:
                for(int i=0;i<N(6);i++)
                for(int j=-1;j<=1;j+=2)
                    Fire(c,i*Tau/N(6)+j*.52f*Sin(t*.11f),11,Heart,j<0?1:0,j*.017f);
                break;
            case Figure.Umbrella:
                if (t%4==0)
                    for(int i=0;i<N(13);i++)
                    {
                        float x=(i+.5f+.42f*Sin(phase+i*13+t))/N(13);
                        Fire(At(x,.065f),Down-.24f*drift,9+i%5,Rice,i,gravity:.18f,size:i%3==0?3:0);
                    }
                if (t%11==0)
                    for(int j=-4;j<=4;j++)
                        Fire(c,Down-.5f*drift+j*.168f,13,Bubble,1,gravity:.19f);
                break;
            case Figure.Recitation:
                if(t%10==0)
                {
                    Ring(c,N(19),a*.45f,12,Medium,0);
                    if(t%20==0)Ring(c,N(11),a*.45f+.09f,9,Large,1);
                }
                for(int i=-2;i<=2;i++)
                    Fire(c,Down+.95f*Sin(a*.54f)+i*.05f,17,Needle,i==0?3:2);
                break;
            case Figure.Constitution:
                if (t%32<12)
                    for(int i=0;i<17;i++)
                        Fire(c,i*Tau/17+phase+.20f*(t/32),18,Needle,i%2,size:2);
                if(t%16==0)Ring(c,N(30),a,11,Talisman,2,.014f);
                break;
            case Figure.Needle:
                if(t%6==0)
                {
                    float turn=phase-t*.044f;
                    for(int i=0;i<N(27);i++)
                    {
                        float b=i*Tau/N(27);
                        Fire(c,turn+Atan2(Sin(b),Cos(b)*1.85f),9+8*Abs(Cos(b)),Knife,i%2);
                    }
                    for(int j=-1;j<=1;j++) Fire(c,Aim(c,k)+j*.095f,22,Knife,2,size:3);
                }
                break;
            case Figure.Dream:
                if(t%16<9)
                    for(int i=0;i<9;i++)Fire(c,phase+t/16*.25f+i*Tau/9,17,Needle,1,reflect:2);
                if(t%16==0)Ring(c,N(25),a,10,Medium,0,.01f);
                break;
            case Figure.Flag:
                for(int i=0;i<7;i++)
                    if(i!=k%7 && t%20<15)
                        Fire(At(.01f,.17f+.118f*i),0,22,Needle,i%2,size:1);
                if(t%4==0)
                    for(int i=0;i<N(12);i++)
                        Fire(At((i+.5f)/N(12),.065f),Down+.25f*Sin(a),12+i%3,Star,2+i%2);
                break;
            case Figure.Apollo:
                if(t%22<6)
                    for(int i=0;i<12;i++)
                        Fire(c,phase+i*Tau/12+t/22*.2f,18,Star,i%2,reflect:1);
                break;
        }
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

    // A wave first selects one visitor. The circle can be lured but does
    // not chase every evasive step. All three beads share a launch vector.
    const int JarCycle=34, JarLead=6;
    readonly List<(Vector2 Position, int Color)> satellites = [];
    internal IReadOnlyList<(Vector2 Position, int Color)> Familiars => satellites;
    internal Vector2 JarCenter { get; private set; }
    void GalaxyJar(int t)
    {
        int wave=(t+JarLead)/JarCycle, age=(t+JarLead)%JarCycle;
        int count=compact?12:18;
        float radius=Min(height*.284f,width*.237f);
        if(age==0)
        {
            var target=runners.Length==0?At(.5f,.65f):runners[wave%runners.Length].Pos;
            // Keep the visible ring inside the work area when a guest is at a corner.
            var margin=new Vector2(radius+12);
            JarCenter=Vector2.Clamp(target,margin,new Vector2(width,height)-margin);
        }
        satellites.Clear();
        if(wave>=4 || age>31) return;
        float opening=Min(age/(float)JarLead,1);
        var center=Vector2.Lerp(source,JarCenter,opening);
        float turn=(wave%2==0?1:-1)*.018f;
        int volley=Math.Max(0,age-JarLead)/7;
        int beat=(age-JarLead)%7;
        float tilt=phase+wave*.39f+turn*(age-Math.Clamp(beat,0,2));
        for(int i=0;i<count;i++)
        {
            float b=tilt+Tau*i/count;
            var emitter=center+Polar(b,radius*opening);
            int ink=(i+wave)%2;
            satellites.Add((emitter,ink));
            if(age<JarLead || beat>2) continue;
            float spread=(volley%2==0?1:-1)*(.15f+.16f*Sin(i*2.4f+wave));
            Fire(emitter,b+PI+spread,12.4f,Pellet,ink);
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
            else Ring(p,N(57),i*.15f,7.5f+i%3*1.4f,Small,i,reflect:2);
        }
    }

    void ClockKnives(int t,bool world)
    {
        int age=t%40;
        if(age==0 || age==4)
            for(int j=0;j<N(36);j++)
            {
                float b=phase+j*Tau/N(36)+t*.03f;
                Fire(source,b,12,world?Flame:Rice,world?0:1,0,12-age,13);
            }
        if (age is 12 or 16 or 20)
        {
            int n=N(world?14:10);
            for(int i=0;i<n;i++)
            {
                float theta=Tau*i/n+phase+t/40*.61f+age*.026f;
                Vector2 p=At(.5f+.41f*Cos(theta),.54f+.32f*Sin(theta));
                for(int j=-1;j<=1;j++)
                {
                    float b=(world?Atan2(height*.54f-p.Y,width*.5f-p.X):Aim(p,t/40))+.19f*j;
                    Fire(p,b,16+j*2,Knife,1+(i+age/4)%2,0,0,25-age);
                }
            }
        }
    }
}
