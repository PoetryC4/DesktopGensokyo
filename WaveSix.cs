using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // 10 Hz, relative to the start of this encounter, not the whole medley.
    internal static int SixTicks(WaveKind kind) => kind switch
    {
        WaveKind.Revenge => 253,
        WaveKind.Crossing => 198,
        WaveKind.Meteor => 321,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    const int SpiritCount=36;
    Vector2[]? seaScatter;
    Vector2[][]? crossingPosts;
    Random? meteorSky;

    void WaveSix(WaveKind kind,int t)
    {
        if(kind==WaveKind.Meteor)
        {
            if(t==0) meteorSky=new Random(Seed);
            MeteorShower(t,meteorSky!);
            return;
        }
        if(t==0)
        {
            // Decide every spawn position in advance. Destroying one spirit
            // must not shift the rest of the formation or its firing times.
            var rng=new Random(Seed);
            seaScatter=new Vector2[SpiritCount*4];
            for(int i=0;i<seaScatter.Length;i++)
                seaScatter[i]=new(rng.NextSingle(),rng.NextSingle());
            if(kind==WaveKind.Crossing) crossingPosts=new Vector2[4][];
        }
        if(kind==WaveKind.Crossing) SpiritCrossing(t);
        else SpiritRevenge(t);
    }

    // 00:02.7–19.8. Three staggered sweeps materialise over the sea.
    // The player holds fire here. We use a small aimed return fan only
    // on destruction, never on a timeout or a natural exit.
    void SpiritRevenge(int t)
    {
        for(int row=0;row<3;row++)
        {
            int beat=t-47*row;
            if(beat<0 || beat>74) continue;
            for(int i=0;i<SpiritCount;i++)
            {
                int key=row*SpiritCount+i;
                int age=beat-i*17/SpiritCount;
                if(age<0 || age>58) continue;
                if(JustDefeated(key,out var hit))
                {
                    int first=bullets.Count;
                    Snipe(hit,1+t,3,.15f,.036f*height/scale,Rice,7);
                    AttributeReturn(key,first);
                    continue;
                }
                var jitter=seaScatter![key];
                float phase=Tau*jitter.X;
                float leave=Max(0,(age-29)/27f);
                float x=.065f+.87f*(i+jitter.X)/SpiritCount+.018f*Sin(phase+age*.21f)-.32f*leave*leave;
                float y=.18f+.17f*jitter.Y+.032f*Sin(age*.17f+phase)-.48f*leave*leave;
                if(y<-.04f || x<-.04f) continue;
                Mob(key,MobKind.Spirit,At(row==1?1-x:x,y),age,hp:1);
            }
        }

        // 00:23.6–31.3. Keep the two mirror-image hooks and their overlap,
        // shortening only the empty chapter-title interval. These magenta
        // rounds come from living spirits as they go round the bend.
        for(int side=0;side<2;side++)
        for(int i=0;i<24;i++)
        {
            int age=t-175-side*23-i*20/24;
            if(age<0 || age>35) continue;
            int key=3*SpiritCount+side*24+i;
            var j=seaScatter![i];
            float a=-1.98f+age*.104f;
            float x=.21f+(.54f+.078f*(j.X-.5f))*Cos(a);
            float y=.624f+(.407f+.085f*(j.Y-.5f))*Sin(a);
            var p=At(side==0?1-x:x,y);
            bool fire=age is 8 or 22;
            if(Mob(key,MobKind.Spirit,p,age,hp:1,firing:fire) && fire)
                Snipe(p,1+t,1,0,.033f*height/scale,Medium,7,size:3);
        }
    }

    // 00:33.3–53.1. The first member of each sweep chooses the charge
    // destination. Later members inherit the same snapshot even when their
    // target has already crossed the screen. The scales travel downwards.
    void SpiritCrossing(int t)
    {
        ReadOnlySpan<int> starts=[0,45,91,136];
        for(int row=0;row<starts.Length;row++)
        {
            int beat=t-starts[row];
            if(beat<0 || beat>69) continue;
            if(beat==0)
            {
                var targets=LockOn(row+1);
                var posts=new Vector2[Math.Max(1,targets.Length)];
                if(targets.IsEmpty) posts[0]=new(.5f,.85f);
                for(int i=0;i<targets.Length;i++)
                    posts[i]=targets[i].Position/new Vector2(width,height);
                crossingPosts![row]=posts;
            }
            var locked=crossingPosts![row];
            for(int i=0;i<SpiritCount;i++)
            {
                int age=beat-i*17/SpiritCount;
                if(age<0 || age>53) continue;
                int key=row*SpiritCount+i;
                var j=seaScatter![key];
                float x=.065f+.87f*(i+j.X)/SpiritCount;
                var start=new Vector2(row%2==0 ? x : 1-x,.14f+.19f*j.Y);
                var d=locked[i%locked.Length]-start;
                var dir=d.LengthSquared()<.000001f ? Vector2.UnitY : Vector2.Normalize(d);
                float run=Max(0,age-16)/36f;
                var v=start+dir*(1.44f*run*run)+
                    new Vector2(.009f*Sin(age*.32f+j.X*Tau),.016f*Sin(age*.24f+j.Y*Tau));
                if(v.X is < -.025f or >1.025f || v.Y is < -.025f or >1.025f) continue;
                var p=At(v.X,v.Y);
                bool fire=age>=5 && (2*age+i)%5<2;
                if(!Mob(key,MobKind.Spirit,p,age,hp:1,firing:fire) || !fire) continue;
                float angle=Down+.27f*Sin(phase+key*3.89f+age*1.73f);
                Fire(p,angle,(.031f+.008f*j.X)*height/scale,Scale,9);
            }
        }
    }

    // 00:55.1–87.2. No enemies. A shower is made from short, straight
    // columns, not beams. Every bead has its own swept collision. One blue
    // column traverses about 5–6% of the captured field per 100 ms.
    void MeteorShower(int t,Random sky)
    {
        // Accumulated rate differences keep sub-beat volleys deterministic.
        // The rain builds over seven seconds. The stars begin at 01:04
        // and gradually fill the gaps between columns.
        static int Count(int n,int rise,int rate)
            => n<=0?0:n<rise?n*n*rate/(2*rise):(2*n-rise)*rate/2;
        int rain=Count(t+1,70,3)-Count(t,70,3);
        if(t==0) rain=1;
        for(int i=0;i<rain;i++)
        {
            float x=sky.NextSingle();
            float dy=.052f+.012f*sky.NextSingle();
            float head=.046f+.047f*sky.NextSingle();
            float pitch=Min(.0085f,11f/height);
            int size=Math.Clamp((int)Round(pitch*height*.55f)-4,0,3);
            for(int j=10;j>=0;j--)
                Fire(At(x,head-pitch*j),Down,dy*height/scale,Rice,9,size:size,bloom:j==0?1:0);
        }
        int k=t-89;
        if(k<0) return;
        int count=Count(k+1,140,3)-Count(k,140,3);
        if(k%6==0 && k<24) count++;
        if(count==0) return;
        var targets=LockOn(1+t);
        for(int i=0;i<count;i++)
        {
            var p=At(sky.NextSingle(),sky.NextSingle()*.072f);
            float speed=(.070f+.004f*Min(1,k/120f))*height/scale;
            foreach(var target in targets)
                Fire(p,target.From(p),speed,Star,0,target:target.Id);
        }
    }
}
