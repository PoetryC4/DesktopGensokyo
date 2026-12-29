using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    void TunedRainbow(int t)
    {
        int wave=t/25, age=t%25;
        if(age>=14)return;
        // Compress the angular gaps on one flank of the rotating flower.
        // The skew alternates, leaving both a wide fan and a close tail.
        int hand=wave%2==0?1:-1;
        float focus=(hand==1?0:PI)+.24f*Sin(phase+wave);
        if(age is 0 or 7)
            Fire(source,0,0,Large,age==0?2:4,hold:7,bloom:2,lifetime:7);
        for(int i=0;i<18;i++)
        {
            float theta=phase+i*Tau/18+hand*.081f*age;
            float a=theta-.64f*Sin(theta-focus);
            Fire(source,a,15+2.8f*Cos(theta-focus),Rice,age/2,
                spin:-hand*.008f,size:1);
        }
    }

    void TunedResurrection(int t)
    {
        int wave=t/45, age=t%45;
        int rays=6+4*wave;
        // A pair of concentric curtains follows each set of radial lights.
        // The lights multiply on each cycle, leaving a gap straight down.
        if(age<24)
            for(int i=0;i<rays;i++)
            {
                float a=Down+(i+.5f)*Tau/rays;
                var p=source+Polar(a,62*scale);
                if(age==0)Fire(p,a,0,Medium,i%2==0?0:2,hold:21,bloom:5,lifetime:21);
                Beam(p,a,0,3.5f*scale,age,8,13,ink:i%2==0?0:2);
            }
        int lanes=30+4*wave;
        if(age<10 && age%2==0)
            Ring(source,lanes,phase+.12f*wave,16-age*.31f,Small,1);
        if(age is >=14 and <=24 && age%2==0)
        {
            for(int i=0;i<lanes;i++)
            {
                float a=phase+(i+.5f)*Tau/lanes-.21f*wave;
                float scatter=Sin(i*3.7f+age*2.38f+phase);
                Fire(source,a,16,Small,3,waitAt:12,
                    then:Polar(a+.17f*scatter,14+3*scatter));
            }
        }
        if(age==28)
            Ring(source,20+wave*2,phase-.18f*wave,15,Bubble,3,size:3);
    }

    void TunedRecitation(int t)
    {
        int age=t%48;
        // The two pairs lie at different heights. Each keeps its lane from
        // the first warning through the last fading frame of the beam.
        for(int side=-1;side<=1;side+=2)
        for(int row=0;row<2;row++)
        {
            var p=At(.5f+side*(.142f+.109f*row),.21f+.21f*row);
            if(age==0)Fire(p,Down,0,Large,1,hold:25,bloom:6,lifetime:25);
            if(age<28)Beam(p,Down,0,11*scale,age,9+row*2,14,ink:1);
            if(t<9)continue;
            float tilt=.54f*Sin(.115f*t+.67f*row);
            Fire(p,Down+side*(tilt+.26f),15,Scale,0,-side*.011f);
            if(t%2==0)Fire(p,Down-side*(tilt+.32f),14,Scale,2,side*.009f);
        }
        if(t>=12 && t%12==0)Snipe(source,t/12,3,.49f,15,Bubble,1,3);
        if(t>=32 && t%6==2)
            Ring(source,13,phase+.19f*t,12,Medium,3);
    }

    void TunedRipples(int t)
    {
        // The first ripple starts at the caster. Later rings originate at
        // small, unpredictable offsets and overlap as the intervals shrink.
        ReadOnlySpan<int> beats=[0,20,37,52,65,77,88,98,107,115,122,129];
        for(int i=0;i<beats.Length;i++)
        {
            int delay=beats[i]-t;
            if(delay<0 || delay>6)continue;
            float angle=phase+i*2.4f;
            Vector2 p=i==0?source:At(.5f+.17f*Cos(angle),.25f+.11f*Sin(2*angle));
            if(delay>0)Mark(p,delay,0);
            else Ring(p,58,angle,9+i%3*1.15f,Rice,i%2,reflect:2);
        }
    }
}
