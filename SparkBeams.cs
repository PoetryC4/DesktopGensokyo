using System.Numerics;
using static System.MathF;

// A single expanding ray, shared by the renderer, the solver and replay.
// Angles are in radians. Negative clearance means inside the luminous core.
internal readonly record struct PlayBeam(Vector2 Origin, float Angle, float Velocity,
    float Radius, int Age, int Warmup, int Sustain, int Lane, bool Moon, int TargetId,
    Vector2 PreviousOrigin, float PreviousAngle)
{
    internal float WidthAt(int ahead)
    {
        int t = Age + ahead - Warmup;
        return t<0 || t>=Sustain ? 0 : Radius * Min(1,(t+1)/(Moon ? 2f : 4f));
    }

    internal float Clearance(Vector2 from, Vector2 to, int ahead)
    {
        float width=WidthAt(ahead);
        if (width<=0) return float.PositiveInfinity;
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
    readonly ulong[] beamGrazed=new ulong[MaxLocks];
    readonly PlayBeam[] previousRays=new PlayBeam[MaxLocks];
    internal IReadOnlyList<PlayBeam> Beams => beams;
    internal float PixelScale => scale;

    void Beam(Vector2 origin, float angle, float angularSpeed, float radius, int age,
        int warmup, int sustain, bool moon=false, int target=-1)
    {
        int lane=beams.Count;
        if (age==0) beamGrazed[lane]=0;
        var prior=previousRays[lane];
        var beam=new PlayBeam(origin,angle,angularSpeed,radius,age,warmup,sustain,lane,moon,target,
            age<=warmup ? origin : prior.Origin,age<=warmup ? angle : prior.Angle);
        beams.Add(beam);
        previousRays[lane]=beam;
    }

    void SparkPattern(int t,bool final)
    {
        // Three salvos. Each long telegraph fixes the directions of the rays.
        // Final sweeps through those bearings. Master holds them until release.
        const int period=46, warning=10, sustain=26;
        int age=t%period, volley=t/period;
        int side=(volley%2==0 ? 1 : -1);
        if (age<warning+sustain+3)
        {
            var targets=LockOn(volley);
            float radius=(final ? 133 : 88)*scale;
            foreach (var target in targets)
            {
                float sweep=final ? side*.031f : 0;
                float angle=target.From(source)+sweep*(Math.Clamp(age-warning,0,sustain-1)-8);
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
        if (age<=32 && age%2==0)
        {
            int row=age/2;
            for(int i=0;i<12;i++)
            {
                float angle=phase+i*Tau/12+side*row*.107f;
                var p=source+Polar(angle,(53+row*3.4f)*scale);
                float course=angle+side*(.57f-.088f*row);
                Fire(p,course,10+row*.71f,Shot.Star,row%2,hold:36-age,
                    size:1,bloom:2);
            }
        }
    }
}
