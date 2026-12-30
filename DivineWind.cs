using System.Numerics;
using static System.MathF;

internal sealed partial class PlayField
{
    // The recording accelerates into a steady five-second cycle.
    // The last boundary stops new emissions, not the petals already drawn.
    internal const int WindBeats=366;
    static ReadOnlySpan<int> WindStarts => [0,32,63,94,123,152,180,207,233,259,284,309,334];

    // The recording turns the whole flower between handoffs. Only the
    // middle band has the extra half-petal offset within a single wave.
    static ReadOnlySpan<int> WindAngles => [0,42,30,43,42,66,51,33,33,14,22,16];

    void WindRitual(int t)
    {
        var starts=WindStarts;
        int wave=0;
        while(wave+1<starts.Length && t>=starts[wave+1]) wave++;
        if(wave>=starts.Length-1) return;
        int beat=t-starts[wave];
        if(beat>=24) return;
        int band=beat<10 ? 0 : beat<17 ? 1 : 2;
        int delay=band==0 ? 0 : band==1 ? 10 : 17;
        int span=band==0 ? 10 : 7;
        int count=band==0 ? 60 : 40;
        int start=(beat-delay)*count/span, end=(beat-delay+1)*count/span;
        // Only the interval between new waves shortens. Older rings
        // keep their own clock and coexist with the incoming ones.
        int shrink=31+delay-beat;
        // A circle in the original playfield must remain a circle on a
        // wide desktop. Fit its outer lobes, not the surrounding HUD.
        float unit=Min(width/410f,height/486f);
        float offset=unit*(band==0 ? 48 : band==1 ? 80 : 109);
        float radius=unit*(band==0 ? 48 : band==1 ? 55 : 79);
        float half=band==0 ? PI*.80f : PI*.5f;
        int color=band+3*(wave%2);
        int hand=wave%2==0 ? 1 : -1;
        int size=Math.Clamp((int)Round(5.4f*unit),6,15);

        for(int arm=0;arm<5;arm++)
        {
            float axis=-Down+arm*Tau/5+(band%2)*PI/5+WindAngles[wave]*PI/180;
            var centre=source+Polar(axis,offset);
            for(int i=start;i<end;i++)
            {
                float angle=axis+hand*half*(2f*i/(count-1)-1);
                var arc=Polar(angle,radius);
                var initial=centre+arc;
                // Neighbours on the same arc pack into groups of four.
                // Their common radial velocity keeps each row tangent.
                int row=i/4;
                float lane=i%4-1.5f;
                float bearing=axis+hand*(band==0
                    ? (54+row*21.4f)*PI/180
                    : (81+row*22f)*PI/180);
                var direction=Polar(bearing,unit);
                var across=new Vector2(-direction.Y,direction.X);
                int release=shrink+8;
                Vector2 Position(int age)
                {
                    if(age<=shrink) return initial;
                    if(age<release)
                    {
                        float u=(age-shrink)/8f;
                        return centre+arc*(1-u)+direction*(6*u);
                    }
                    int dt=age-release;
                    return centre+direction*(6+14.2f*dt)+across*(lane*Min(9.5f,1+dt*.65f));
                }
                bullets.Add(new(initial,Vector2.Zero,Shot.WindSeal,color,size,0,0,0,null,
                    new(width,height),0,0,-1,1,-1,release+55)
                {
                    PositionAt=Position, SealAngle=angle, ExitAngle=bearing,
                    TurnAge=release
                });
            }
        }
    }
}
