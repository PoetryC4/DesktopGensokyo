using System.Numerics;
using static System.MathF;

internal sealed partial class PlayField
{
    // Both the painted frame and the collision paths use these two squares.
    internal float BarrierHalf(bool outer) => Min(width,height) * (outer ? .39f : .176f);

    readonly record struct SealReturn(Vector2 Start, float Angle, float Speed, int Ink, int Lifetime);
    List<SealReturn>?[]? sealReturns;

    void Duplex(int t)
    {
        var pending=sealReturns ??= new List<SealReturn>?[AttackTicks + TailTicks];
        if (pending[t] is { } arrivals)
        {
            foreach (var seal in arrivals)
                Fire(seal.Start,seal.Angle,seal.Speed,Shot.Talisman,seal.Ink,lifetime:seal.Lifetime);
            pending[t]=null;
        }

        // No fresh volley during the tail. Complete both jumps of every seal.
        if (t>=AttackTicks) return;

        // One turn in two seconds. Subdivide each beat so the two opposing
        // arms read as continuous strings of paper, even near the corners.
        const int cycle=20, count=48;
        for (int i=(t*count+cycle-1)/cycle; i*cycle<(t+1)*count; i++)
        {
            float angle=-Tau*(i+.5f)/count;
            int ink=(i+3)%8<5 ? 0 : 1;
            float delay=i*cycle/(float)count-t;
            Seal(angle,ink,.037f,delay);
            Seal(angle+PI,ink,.037f,delay);
        }

        // The blue ring is slower than the spiral. A burst of eight white
        // spokes passes through it halfway between two successive rings.
        if (t%48==24)
            for (int i=0;i<48;i++) Seal(Tau*(i+.5f)/48,2,.021f,0);
        if (t>=48 && t%48<4)
            for (int i=0;i<8;i++) Seal(Tau*i/8+(t/48-1)*PI/36,1,.061f,0);

        void Seal(float angle,int ink,float pace,float delay)
        {
            Vector2 ray=Polar(angle,1);
            float normal=Max(Abs(ray.X),Abs(ray.Y));
            float inner=BarrierHalf(false)/normal, outer=BarrierHalf(true)/normal;
            float step=BarrierHalf(true)*pace, speed=step/scale;
            int first=(int)(inner/step+delay), second=(int)(outer/step+delay);
            Fire(source-ray*(step*delay),angle,speed,Shot.Talisman,ink,lifetime:first);

            // The first crossing reappears on the outer square heading in.
            // On the second, it emerges travelling out. Separate segments
            // keep the instantaneous jump out of swept collision tests.
            Schedule(first,-1,second-first);
            Schedule(second,1,132);

            void Schedule(int age,int sign,int lifetime)
            {
                int beat=t+age;
                if (beat>=pending.Length) return;
                float crossing=sign<0 ? inner : outer;
                float remainder=crossing-(age-delay)*step;
                var start=source+ray*(outer-sign*remainder);
                (pending[beat] ??= new()).Add(new(start,sign<0 ? angle+PI : angle,speed,ink,lifetime));
            }
        }
    }
}
