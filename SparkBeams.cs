using System.Numerics;
using static System.MathF;

// A single expanding ray, shared by the renderer, the solver and replay.
// Angles are in radians. Negative clearance means inside the luminous core.
internal readonly record struct PlayBeam(Vector2 Origin, float Angle, float Velocity,
    float Radius, int Age, int Warmup, int Sustain, int Lane, bool Moon, int TargetId,
    Vector2 PreviousOrigin, float PreviousAngle, float Length, int Ink, Vector2 Axis, Vector2 PreviousAxis)
{
    // Curve segments have round ends. Work in the moving segment's local
    // frame so crossing a petal between two beats still counts. Outside
    // the bounds, the continuation of its supporting line is harmless.
    float SegmentGap(Vector2 from, Vector2 to, int ahead)
    {
        var u = ahead == 0 ? PreviousAxis : Axis;
        var a = from - (ahead == 0 ? PreviousOrigin : Origin);
        var b = to - Origin;
        float ax=Vector2.Dot(a,u), bx=Vector2.Dot(b,Axis);
        float ay=a.Y*u.X-a.X*u.Y, by=b.Y*Axis.X-b.X*Axis.Y;
        float low=Min(ax,bx), high=Max(ax,bx);
        if (low>=0 && high<=Length)
            return ay*by<=0 ? 0 : Min(Abs(ay),Abs(by));
        if (ay*by<=0 && ay!=by)
        {
            float crossing=ax+(bx-ax)*(ay/(ay-by));
            if (crossing>=0 && crossing<=Length) return 0;
        }
        Vector2 p=new(ax,ay), q=new(bx,by), tip=new(Length,0);
        float d=Min(PlayField.ClosestSquared(p,q),PlayField.ClosestSquared(p-tip,q-tip));
        if(ax>=0 && ax<=Length) d=Min(d,ay*ay);
        if(bx>=0 && bx<=Length) d=Min(d,by*by);
        return Sqrt(d);
    }

    internal float WidthAt(int ahead)
    {
        int t = Age + ahead - Warmup;
        return t<0 || t>=Sustain ? 0 : Radius * Min(1,(t+1)/(Moon ? 2f : 4f));
    }

    internal float Clearance(Vector2 from, Vector2 to, int ahead)
    {
        float width=WidthAt(ahead);
        if (width<=0) return float.PositiveInfinity;
        if (float.IsFinite(Length)) return SegmentGap(from,to,ahead)-width;
        // Test both ends of this beat in the moving frame of the beam.
        // Opposite signs mean the centre line swept across the runner.
        float angle=Angle+Velocity*ahead;
        float prior=ahead==0 ? PreviousAngle : angle-Velocity;
        Vector2 a=from-(ahead==0 ? PreviousOrigin : Origin), b=to-Origin;
        var (sa,ca)=SinCos(prior);
        var (sb,cb)=SinCos(angle);
        float along=Max(a.X*ca+a.Y*sa,b.X*cb+b.Y*sb);
        if (along<0) return float.PositiveInfinity;
        float d0=a.Y*ca-a.X*sa, d1=b.Y*cb-b.X*sb;
        float distance=d0*d1<=0 ? 0 : Min(Abs(d0),Abs(d1));
        return distance-Min(width,along*.72f+5);
    }
}

internal sealed partial class PlayField
{
    readonly List<PlayBeam> beams=new(MaxLocks);
    ulong[] beamGrazed=new ulong[MaxLocks];
    PlayBeam[] previousRays=new PlayBeam[MaxLocks];
    internal IReadOnlyList<PlayBeam> Beams => beams;
    internal float PixelScale => scale;

    void Beam(Vector2 origin, float angle, float angularSpeed, float radius, int age,
        int warmup, int sustain, bool moon=false, int target=-1,
        float length=float.PositiveInfinity, int ink=-1)
    {
        int lane=beams.Count;
        // MaxLocks bounds distinct targets, not the number of rays in a
        // spell. One petal is drawn from multiple short connected segments.
        if (lane==previousRays.Length)
        {
            Array.Resize(ref previousRays,lane*2);
            Array.Resize(ref beamGrazed,lane*2);
        }
        var prior=previousRays[lane];
        bool fresh=age==0 || prior.Age+1!=age || prior.TargetId!=target
            || float.IsFinite(prior.Length)!=float.IsFinite(length);
        if(fresh) beamGrazed[lane]=0;
        bool reset=fresh || age<=warmup;
        var axis=Polar(angle,1);
        var beam=new PlayBeam(origin,angle,angularSpeed,radius,age,warmup,sustain,lane,moon,target,
            reset ? origin : prior.Origin,reset ? angle : prior.Angle,length,ink<0 ? -1 : Palette[ink%Palette.Length],
            axis,reset ? axis : prior.Axis);
        beams.Add(beam);
        previousRays[lane]=beam;
    }

    // The first Last Word charge is visibly longer than the gaps between
    // sweeps. Use real star bullets here so the gathered ring can unwind.
    const int FinalIntro=54, FinalPeriod=69;
    void SparkPattern(int t,bool final)
    {
        // Three salvos. Each long telegraph fixes the directions of the rays.
        // Final sweeps through those bearings. Master holds them until release.
        const int warning=10, sustain=41;
        int period=final ? FinalPeriod : 68;
        if (final && t<FinalIntro)
        {
            if(t%3==0)
            {
                int row=t/3;
                for(int i=0;i<12;i++)
                {
                    float a=phase+i*Tau/12+.103f*row;
                    var p=source+Polar(a,(48+row*3.7f)*scale);
                    Fire(p,a+.58f-.087f*row,11+row*.6f,Shot.Star,row%2,
                        hold:FinalIntro-t,size:1,bloom:2);
                }
            }
            return;
        }
        int clock=final ? t-FinalIntro : t;
        int age=clock%period, volley=clock/period;
        int side=(volley%2==0 ? 1 : -1);
        if (age<warning+sustain+3)
        {
            var targets=LockOn(volley);
            float radius=(final ? 133 : 88)*scale;
            foreach (var target in targets)
            {
                float sweep=final ? side*.020f : 0;
                float angle=target.From(source)+sweep*(Math.Clamp(age-warning,0,sustain-1)-13);
                Beam(source,angle,age>=warning ? sweep : 0,radius,age,warning,sustain,target:target.Id);
            }
        }
        // The stars are one shared pattern, independent of lock count.
        if (!final)
        {
            if (t%3==0)
                for(int i=0;i<16;i++)
                    Fire(source,phase+i*Tau/16+.28f*Sin(t*.106f),13+(t/3)%3,Shot.Star,t/3,size:2);
            return;
        }

        // Alternate red and blue rows. The rings gather until the cannon
        // contracts, then unwind together into long curling star trails.
        if (age<=48 && age%3==0)
        {
            int row=age/3;
            for(int i=0;i<12;i++)
            {
                float angle=phase+i*Tau/12+side*row*.107f;
                var p=source+Polar(angle,(53+row*3.4f)*scale);
                float course=angle+side*(.57f-.088f*row);
                Fire(p,course,10+row*.71f,Shot.Star,row%2,hold:51-age,
                    size:1,bloom:2);
            }
        }
    }
}
