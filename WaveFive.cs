using System.Numerics;
using static System.MathF;

// Stage 5 L, second half. Local time is always measured from the start of
// the chapter, so a standalone preview and a complete run use the same cues.
internal sealed partial class PlayField
{
    internal static int FiveTicks(WaveKind kind) => kind switch
    {
        WaveKind.Sunflowers => 211,
        WaveKind.Crossfire => 212,
        WaveKind.StarChains => 189,
        WaveKind.Ota => 249,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    void WaveFive(WaveKind kind,int t)
    {
        switch(kind)
        {
            case WaveKind.Sunflowers: LunarSunflowers(t); break;
            case WaveKind.Crossfire: LunarCrossfire(t); break;
            case WaveKind.StarChains: LunarWindings(t); break;
            case WaveKind.Ota: LunarSquadron(t); break;
        }
    }

    // 01:53–02:14. The fairy and her planted orbs have separate lifetimes.
    // Only orbs that have left her hands survive an early defeat.
    int[]? plantedPairs;
    void LunarSunflowers(int t)
    {
        plantedPairs??=new int[3];
        ReadOnlySpan<int> arrivals=[0,63,122];
        for(int i=0;i<3;i++)
        {
            int age=t-arrivals[i];
            if(age<0 || age>116) continue;
            float x=i==0?.625f:i==1?.375f:.5f;
            var hub=At(x,.308f);
            float entry=1-Clamp01(age/10f);
            float exit=Clamp01((age-(i==2?57:84))/32f);
            var pos=hub+new Vector2((x-.5f)*width*exit,-.35f*height*entry*entry+.76f*height*exit*exit);
            int clock=age-10;
            bool firing=clock>=0 && clock<(i==2?47:54);
            bool alive=Mob(500+i,MobKind.Sunflower,pos,age,i==2?28:24,firing);
            if(clock<0) continue;
            if(alive && firing)
            {
                // Irregular star spray continues long after the final pair.
                var rnd=new Random(unchecked(Seed+96557*(t+233*i)));
                for(int k=0;k<7;k++)
                    Fire(pos,rnd.NextSingle()*Tau,9+11*rnd.NextSingle(),Shot.Star,9,size:-1);
            }

            // The two side fairies sweep in opposite directions, about
            // 8 degrees per pair. The middle fairy skips 137.5 degrees,
            // filling the large gaps first instead of unrolling a spiral.
            int reach=i==2?13:10;
            int shutdown=i==2?67:43;
            if(clock>=shutdown+3) continue;
            int count=i==2?45:30;
            for(int j=0;j<count;j++)
            {
                int birth=i==2?j*5/6:j*2/3;
                if(clock<birth) break;
                if(birth==clock && alive) plantedPairs[i]=j+1;
                if(j>=plantedPairs[i]) break;
                int pulse=clock-birth-reach;
                const int warning=5;
                int sustain=shutdown-birth-reach-warning;
                float angle=(i switch{0=>135-8*j,1=>45+8*j,_=>45+137.5f*j})*(PI/180);
                for(int side=-1;side<=1;side+=2)
                {
                    // Expand the ring horizontally on widescreen displays.
                    var offset=side*new Vector2(Cos(angle)*Math.Clamp(.49f*height,.34f*width,.575f*width),
                                                Sin(angle)*.49f*height);
                    var root=hub+offset;
                    float a=Atan2(offset.Y,offset.X);
                    if(clock==birth)
                        Fire(hub,a,0,Shot.Large,9,size:-2,lifetime:shutdown-birth,
                            path:n=>hub+offset*(1-Pow(1-Clamp01(n/(float)reach),2)));
                    if(pulse<0 || root.X<0 || root.Y<0 || root.X>width || root.Y>height) continue;
                    Beam(root,a,0,3.2f*scale,pulse,warning,sustain,ink:1,emitter:100*i+2*j+(side==1?1:0));
                }
            }
        }
    }

    static float Clamp01(float x)=>Math.Clamp(x,0f,1f);

    // 02:16–02:36. Rice-shaped buds leave the two wings. Each blooms
    // into a detached short laser. Its tail travels too, so a dodger can
    // pass behind the shaft before the next volley crosses the screen.
    readonly record struct LunarBolt(Vector2 At,Vector2 Delta,int Born,int Ink,int Key);
    int boltSerial;
    List<LunarBolt>? lunarBolts;
    void LunarCrossfire(int t)
    {
        lunarBolts??=[];
        for(int wing=0;wing<2;wing++)
        {
            bool green=wing==1;
            int ink=green?6:4;
            for(int row=0;row<5;row++)
            for(int side=0;side<2;side++)
            {
                int age=t-(wing*98+row*18+side*2);
                if(age<0 || age>=26) continue;
                float u=age/25f;
                float x=.105f*Sin(PI*u)-.026f;
                var at=At(side==0?1-x:x,.11f+.16f*u+.03f*Sin(row*1.7f));
                bool shot=age==6 || age==11;
                if(!Mob(510+wing*10+row*2+side,MobKind.BlueFairy,at,age,3,shot) || !shot) continue;
                int ways=green?12:8;
                float spin=(row*.139f+side*.103f+(age==6?0:PI/ways))*(side==1?1:-1);
                for(int j=0;j<ways;j++)
                {
                    float a=spin+Tau*j/ways;
                    var delta=Polar(a,.064f*height);
                    delta.X*=Math.Clamp(width/(height*1.05f),.8f,2.1f);
                    if((at+delta*2).X<=0 || (at+delta*2).X>=width || (at+delta*2).Y<0) continue;
                    var start=at+delta*2;
                    float dir=Atan2(delta.Y,delta.X);
                    Fire(at,dir,delta.Length()*.4f/scale,Shot.Rice,ink,size:2,lifetime:5);
                    lunarBolts.Add(new(start,delta,t+5,ink,boltSerial++));
                }
            }
        }
        for(int i=lunarBolts.Count-1;i>=0;i--)
        {
            var bolt=lunarBolts[i];
            int n=t-bolt.Born;
            if(n<0) continue;
            var tip=bolt.At+bolt.Delta*(n+1);
            var tail=bolt.At+bolt.Delta*Max(0,n-4);
            if(n>23 || tail.X<0 || tail.Y<0 || tail.X>width || tail.Y>height)
            {
                lunarBolts.RemoveAt(i);
                continue;
            }
            float a=Atan2(bolt.Delta.Y,bolt.Delta.X);
            Beam(tail,a,0,4*scale,n,0,24,length:(tip-tail).Length(),ink:bolt.Ink,emitter:bolt.Key);
            if(n==0) Fire(bolt.At,a,bolt.Delta.Length()/scale,Shot.Medium,bolt.Ink,size:-2,lifetime:24,
                path:k=>bolt.At+bolt.Delta*k);
        }
    }
    // 02:38–02:56. The same wings dive in from alternating sides and
    // bank across the upper third. The entry lane changes in the red part.
    static Vector2 WinderWing(float age,float entry,bool right)
    {
        float u=Clamp01(age/10);
        float v=Clamp01((age-10)/11);
        float pivot=entry+.23f;
        float x=entry+.23f*u*u*u+(1.057f-pivot)*v;
        float y=.3f-.34f*Pow(1-u,1.6f)-.14f*v*v*(3-2*v);
        return new(right?1-x:x,y);
    }

    void LunarWindings(int t)
    {
        ReadOnlySpan<float> lanes=[0,0,0,0,0,0,0,.15f,.15f,.25f,.25f,.04f,.04f,.15f,.15f,.31f];
        for(int i=0;i<lanes.Length;i++)
        {
            bool red=i>=7, right=(i&1)!=0;
            int age=t-(red?70+(i-7)*12:i*10);
            if(age<0 || age>21) continue;
            float lane=lanes[i];
            var point=WinderWing(age,lane,right);
            bool firing=age is >=1 and <=18 && (!red || (age-1)%9<3);
            if(!Mob(540+i,red?MobKind.RedFairy:MobKind.BlueFairy,At(point.X,point.Y),age,1,firing) || !firing) continue;
            // Sample the flight between display beats. Each star keeps its
            // own launch tangent. They first trail behind the fairy, then
            // accelerate out of that cusp. Losing the topmost stars to the
            // screen clip here would remove the leading ends of the chains.
            const int slices=5;
            for(int sample=0;sample<slices;sample++)
            {
                float delay=sample/(float)slices;
                var q=WinderWing(age+delay,lane,right);
                var loc=At(q.X,q.Y);
                var heading=WinderWing(age+delay+.1f,lane,right)-q;
                float a=Atan2(heading.Y,heading.X);
                var back=-Polar(a,1);
                float bend=.85f-1.7f*Clamp01((age+delay-1)/5f)+.42f*Clamp01((age+delay-9)/7f);
                int ways=red?14:3;
                for(int ray=0;ray<ways;ray++)
                {
                    float dir=red ? Tau*ray/ways+.12f*i+.15f*((age-1)/9)
                                  : a+(right?1:-1)*bend+(ray-1)*.52f;
                    var launch=Polar(dir,1);
                    Vector2 Path(int n)
                    {
                        float seconds=(n-delay)*.1f;
                        // Blue ribbons are continuous. Red packets separate
                        // into a radial fan after a short, shared trail.
                        var travel=red
                            ? back*(.085f*Min(1,seconds*3)) + launch*(.79f*Pow(Max(0,seconds-.22f),2))
                            : launch*(.5f*seconds*(seconds-.6f));
                        return loc+At(travel.X,travel.Y);
                    }
                    Fire(loc,dir,0,Shot.Star,red?0:1,lifetime:red?17:20,path:Path,keepForPath:true);
                }
            }
        }
    }

    // 02:59–03:24. The narrow blue chains are counterfire. A fairy
    // destroyed before releasing her two offset eleven-star rings leaves
    // one fast train per target. An ordinary exit never triggers a train.
    void LunarSquadron(int t)
    {
        for(int row=0;row<68;row++)
        {
            int birth=row<14 ? row*4 : 56+(row-14)*3;
            int age=t-birth;
            if(age<0) break;
            if(age>33) continue;
            for(int side=0;side<2;side++)
            {
                int key=600+row*2+side;
                int release=13+(row+side)%4;
                if(age<=release && JustDefeated(key,out var hit))
                {
                    int first=bullets.Count;
                    foreach(var target in LockOn(50000+t))
                    {
                        float a=target.From(hit);
                        for(int j=0;j<7;j++)
                            Fire(hit,a,((.039f+.0046f*j)*height)/scale,Shot.Star,9,
                                size:5,target:target.Id,lifetime:44);
                    }
                    AttributeReturn(key,first);
                    continue;
                }
                // The columns separate from the central seam, meet again,
                // and flood the playfield in successively closer pairs.
                float phase=(row<14 ? row*.51f : row*.337f)+side*.08f;
                float x=.5f+(side==0?-1:1)*.438f*Sin(phase+.023f*age);
                float y=-.045f+age*.033f;
                var pos=At(x,y);
                if(!Mob(key,MobKind.Fairy,pos,age,1,age==release) || age!=release) continue;
                float angle=phase+.2f*Sin(row*2.1f+Seed);
                Ring(pos,11,angle,.021f*height/scale,Shot.Star,4);
                Ring(pos,11,angle+PI/11,.024f*height/scale,Shot.Star,6);
            }
        }
    }
}
