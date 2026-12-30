using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // Red rings originate at the core. The violet spirals, side rings and
    // final bright needles join in that order without replacing the base.
    void PureHell(int t)
    {
        if(t%7==0) Ring(source,32,phase+t*.017f,11,Small,0);
        if(t>=115 && t%2==0)
            for(int k=0;k<6;k++)
            {
                float a=phase+k*Tau/6-.089f*t;
                Fire(source+Polar(a,34*scale),a,14,Small,1,.013f);
            }
        if(t>=216 && (t-216)%13==0)
            for(int side=-1;side<=1;side+=2)
            {
                var p=source+new Vector2(side*Min(.35f*width,.51f*height),.05f*height);
                Ring(p,42,side*t*.03f,18,Small,2);
            }
        if(t>=338 && (t-338)%4==0) Ring(source,24,Down+PI/24,19,Rice,3);
    }

    // A common red rice phase, then yellow spokes, a green fan and a blue
    // ring from different sisters. The rice resumes between coloured bursts.
    void FourOfAKind(int t)
    {
        int age=(t+8)%76, cycle=(t+8)/76;
        if((cycle==0 || age>=32) && t%8==0)
            for(int i=0;i<4;i++)
                Ring(Mirror(i),32,phase+.21f*i+.012f*age,11,Rice,0);
        if(age is >=0 and <8 && cycle>0)
        {
            var from=Mirror(1+cycle%3);
            for(int j=0;j<7;j++) Fire(from,j*Tau/7+Down,20,Medium,1);
        }
        if(cycle>0 && age is 10 or 13 or 16)
        {
            var from=Mirror(1+(cycle+1)%3);
            Fan(from,13,Down,.149f,15,Medium,3);
        }
        if(cycle>0 && age is 20 or 22 or 24)
            Ring(Mirror(1+(cycle+2)%3),38,phase+.045f*age,16,Medium,2);
    }

    void PerfectFreeze(int t)
    {
        int age=t%102;
        if(age<30)
            for(int j=0;j<11;j++)
            {
                float angle=phase+j*2.4f+age*.53f;
                float speed=9+(j*7+age*5)%16;
                Fire(source,angle,speed,Small,(j+age)%5,waitAt:32-age,hold:33,
                    then:Polar(phase+j*1.3f-age,9+j%6));
            }
        if(age==32)
            foreach(var b in bullets) b.Recolor(5);
        if(age is 40 or 46 or 52)
            foreach(var target in LockOn(t))
                for(int line=0;line<(age==46?10:11);line++)
                    for(int depth=0;depth<3;depth++)
                        Fire(source,target.From(source)+(line-(age==46?4.5f:5))*.18f,
                            17+depth*2,Small,2,target:target.Id);
    }

    void TwelveGenerals(int t)
    {
        for(int i=0;i<EmitterCount;i++)
        {
            int pair=i/2, age=t-pair*7, hand=(i&1)==0 ? -1 : 1;
            var p=Emitter(i);
            if(age<28)
            {
                if(age%2==0)
                    Fire(p,Down-hand*1.02f,10,Scale,pair<3?0:3,spin:hand*.028f);
                continue;
            }
            // The violet lines keep fixed axes. The cyan and blue
            // chains on the other circles wind in opposite directions.
            if((pair&1)!=0)
            {
                if(t%2==0)
                    for(int j=0;j<4;j++) Fire(p,j*Down,12,Scale,3);
            }
            else
            {
                float angle=Down+hand*(age-28)*.13f;
                Fire(p,angle,12,Scale,pair<4?1:2,spin:-hand*.025f);
            }
        }
        if(t<40 && t%2==0) Fan(source,5,Down,.45f,14,Scale,0);
        if(t>=40 && t%5==0) Fan(source,7,Down,.22f,13,Butterfly,2);
        if(t>=75 && t%11==0) Ring(source,18,phase+t*.02f,11,Small,2);
    }

    Vector2 diveOrigin;
    // One radial wave followed by a diving bird. Feather trails peel off
    // from both wings, at their current positions, after the head has passed.
    void PhoenixDive(int t)
    {
        // Each dive is followed by two more closely spaced wing beats.
        int lap=t%94, wing=lap<40 ? 0 : lap<62 ? 1 : 2;
        int age=lap-(wing==0 ? 0 : wing==1 ? 40 : 62), volley=3*(t/94)+wing;
        if(age==0) Ring(source,36,phase+volley*.23f,15,Scale,1,size:2);
        if(age<3 || age>16) return;
        if(age==3) diveOrigin=source;
        foreach(var target in LockOn(volley))
        {
            float dir=target.From(diveOrigin);
            if(age==3)
            {
                Fire(source,dir,22,Flame,2,size:7,target:target.Id);
                for(int side=-1;side<=1;side+=2)
                for(int i=1;i<=12;i++)
                {
                    float u=i/12f;
                    Fire(source,dir+side*u*.71f,21-7*Sin(PI*u),Flame,0,
                        spin:side*.011f,target:target.Id);
                }
            }
            if(age%2==0)
            {
                int elapsed=age-3;
                for(int side=-1;side<=1;side+=2)
                for(int j=1;j<=4;j++)
                {
                    float u=j/4f;
                    var p=diveOrigin;
                    for(int step=1;step<=elapsed;step++)
                        p+=Polar(dir+side*(u*.71f+step*.011f),(21-7*Sin(PI*u))*scale);
                    Fire(p,dir+side*(.4f+.78f*u),9+j,Petal,j%2,
                        spin:side*.019f,target:target.Id);
                }
            }
        }
    }

    // The three coloured shells come to a halt at increasing radii. The
    // innermost shell is the first to leave its ring, then the other two.
    void ThreeSteps(int t)
    {
        int age=t%80;
        if(age is not (0 or 13 or 34)) return;
        int step=age==0 ? 0 : age==13 ? 1 : 2;
        bool alternate=t>=80;
        int lanes=step switch { 0=>38, 1=>47, _=>alternate?28:43 };
        int depth=step==2 ? 3 : 5;
        var style=step<2 ? Crystal : alternate ? Large : Medium;
        int ink=step==2 ? 2 : alternate ? 3-step : step;
        for(int i=0;i<lanes;i++)
        for(int j=0;j<depth;j++)
        {
            float theta=phase+(i+.39f*Sin(i*4.1f+j*2.3f))*Tau/lanes;
            float end=(step+1)*height*.159f+(j-2)*7*scale+4*Sin(i*2.3f+j);
            int travel=6+step*2;
            Fire(source,theta,end/(travel*scale),style,ink,
                waitAt:travel,hold:53+step*7-age-travel,
                then:Polar(theta,12+j*.8f+step*2));
        }
    }

    // Straight light first, then adjacent paths bend away. A second wave
    // of multicoloured charms fills the intervals between successive rays.
    void SeventeenArticles(int t)
    {
        int age=t%36, cycle=t/36;
        int hand=(cycle&1)==0 ? 1:-1;
        for(int i=0;i<17;i++)
        {
            float a=Down+(i+.5f)*Tau/17+cycle*.087f;
            if(age<23) Beam(source,a,0,3.5f*scale,age,8,12,ink:i%2);
            if(age==0) Fire(source,a,17,Needle,i%2,bloom:4);
            if(age is >=6 and <=20 && age%2==0)
            {
                float bend=.049f*Sin((age-6)*.65f);
                for(int side=-1;side<=1;side+=2)
                    Fire(source,a+side*bend,19,Needle,i%2,spin:-side*.003f);
            }
            if(age>=10 && age%3==1)
                Fire(source,a+hand*(age-9)*.023f,12+(i%4),Square,(i+age/3)%4,
                    waitAt:10,then:Polar(a+hand*(.52f+.07f*(i%3)),13));
        }
    }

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
        // 9 complete exchanges, then only the blue ring and the final light.
        int wave=t/69, age=t%69;
        int rays=6+2*wave;
        // A pair of concentric curtains follows each set of radial lights.
        // The lights multiply on each cycle, leaving a gap straight down.
        if(age<36)
            for(int i=0;i<rays;i++)
            {
                float a=Down+(i+.5f)*Tau/rays;
                var p=source+Polar(a,62*scale);
                if(age==0)Fire(p,a,0,Medium,i%2==0?0:2,hold:33,bloom:5,lifetime:33);
                Beam(p,a,0,3.5f*scale,age,12,21,ink:i%2==0?0:2);
            }
        int lanes=30+2*wave;
        if(age<10 && age%2==0)
            Ring(source,lanes,phase+.12f*wave,16-age*.31f,Small,1);
        if(wave==9) return;
        if(age is >=26 and <=36 && age%2==0)
        {
            for(int i=0;i<lanes;i++)
            {
                float a=phase+(i+.5f)*Tau/lanes-.21f*wave;
                float scatter=Sin(i*3.7f+age*2.38f+phase);
                Fire(source,a,16,Small,3,waitAt:12,
                    then:Polar(a+.17f*scatter,14+3*scatter));
            }
        }
        if(age is 53 or 56)
            Ring(source,24+wave*2,phase-.18f*wave+(age-53)*.052f,16,Bubble,3,size:4);
    }

    void TunedRecitation(int t)
    {
        bool reprise=t>=162;
        int age=reprise ? t-162 : t;
        int sustain=reprise ? 88 : 12;
        // The two pairs lie at different heights. Each keeps its lane from
        // the first warning through the last fading frame of the beam.
        for(int side=-1;side<=1;side+=2)
        for(int row=0;row<2;row++)
        {
            var p=At(.5f+side*(.142f+.109f*row),.21f+.21f*row);
            if(age==0)Fire(p,Down,0,Large,1,hold:sustain+21,bloom:6,lifetime:sustain+21);
            int warning=(reprise ? 10 : 23)+row*2;
            if(age<warning+sustain+3)Beam(p,Down,0,11*scale,age,warning,sustain,ink:1);
            if(t<30)continue;
            float tilt=.59f*Sin(.122f*t+.69f*row);
            Fire(p,Down+side*(tilt+.21f),15,Scale,2,-side*.011f);
            if(t%2==0)Fire(p,Down-side*(tilt+.32f),14,Scale,0,side*.009f);
        }
        if(t>=37 && (t-37)%13==0)Snipe(source,(t-37)/13,3,.55f,16,Bubble,1,8);
        if(t>=86 && t%6==2)
            Ring(source,13,phase+.19f*t,12,Medium,3);
    }

    void TunedRipples(int t)
    {
        // The first ripple starts at the caster. Later rings originate at
        // small, unpredictable offsets and overlap as the intervals shrink.
        ReadOnlySpan<int> beats=[0,44,82,116,147,174,199,222,244,264,283,301,318,
            334,349,363,376,388,399,409,418,426,433,440,446];
        for(int i=0;i<beats.Length;i++)
        {
            int delay=beats[i]-t;
            if(delay<0 || delay>6)continue;
            float angle=phase+i*2.4f;
            Vector2 p=i==0?source:At(.5f+.17f*Cos(angle),.25f+.11f*Sin(2*angle));
            if(delay>0)Mark(p,delay,0);
            else Ring(p,compact?72:96,angle,11+i%3*1.15f,Rice,i%2,reflect:2);
        }
    }
}
