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
    Random? seaSky;

    void WaveSix(WaveKind kind,int t)
    {
        // Chapter Finish cancels the remaining rounds together (00:31.2,
        // 00:53.0, 01:26.9). Do not leave a live curtain in the next section.
        int cancel=kind==WaveKind.Meteor ? 319 : SixTicks(kind)-1;
        if(t>=cancel)
        {
            bullets.Clear();
            return;
        }
        if(t==0)
        {
            seaSky=new Random(Seed);
            if(kind!=WaveKind.Meteor)
            {
                seaScatter=new Vector2[SpiritCount*4];
                for(int i=0;i<seaScatter.Length;i++)
                    seaScatter[i]=new(seaSky.NextSingle(),seaSky.NextSingle());
            }
            if(kind==WaveKind.Crossing) crossingPosts=new Vector2[4][];
        }
        if(kind==WaveKind.Meteor) MeteorShower(t,seaSky!);
        else if(kind==WaveKind.Crossing) SpiritCrossing(t,seaSky!);
        else SpiritRevenge(t);
    }

    // Preserve the travel time across the original portrait playfield even
    // on a wide desktop. All emitters on this beat share at most three locks.
    void SeaSnipe(Vector2 p,int t,float speed,Shot style,int ink,int size,float delay=0)
    {
        foreach(var target in LockOn(t+1))
        {
            var d=target.Position-p;
            float distance=new Vector2(d.X*400/(510*width),d.Y/height).Length();
            float units=distance>.00001f ? d.Length()/distance : height;
            float angle=target.From(p);
            float full=speed*units/scale;
            // Several stars may enter on one 100 ms beat. They fly on
            // staggered sub-frames, then keep their individual bearings.
            Fire(p,angle,full*(1-delay),style,ink,size:size,target:target.Id,
                waitAt:1,then:delay>0 ? Polar(angle,full) : null);
        }
    }

    // 00:02.7–19.8. Each row spends over four seconds bobbing in the
    // upper band before peeling off almost vertically, in arrival order.
    // The recording holds fire here. Keep the desktop return fan on kills only.
    void SpiritRevenge(int t)
    {
        ReadOnlySpan<int> starts=[0,47,93];
        for(int row=0;row<starts.Length;row++)
        for(int i=0;i<SpiritCount;i++)
        {
            int key=row*SpiritCount+i;
            int age=t-starts[row]-i/2;
            if(age<0 || age>62) continue;
            if(JustDefeated(key,out var hit))
            {
                int first=bullets.Count;
                Snipe(hit,1+t,3,.15f,.036f*height/scale,Rice,7);
                AttributeReturn(key,first);
                continue;
            }
            var j=seaScatter![key];
            float drift=Tau*j.X+age*.16f;
            float leave=Max(0,(age-44)/16f);
            float x=.075f+.85f*(i+j.X)/SpiritCount+.032f*Sin(drift)-.028f*leave*leave;
            float y=.18f+.17f*j.Y+.028f*Cos(drift)-.44f*leave*leave;
            if(y<-.04f) continue;
            Mob(key,MobKind.Spirit,At(row==1?1-x:x,y),age,hp:1);
        }

        // 00:23.6–31.2. Only the blank stage-title interval is compressed.
        // Right then left: climb slightly, round the far shoulder at about
        // 22% / 78% width, then curl back under. Pink shots already appear
        // at the entry and re-aim down the bend, even upwards after a dodge.
        for(int side=0;side<2;side++)
        for(int i=0;i<SpiritCount;i++)
        {
            int frame=6*(t-175-side*25)-i*4;
            if(frame<0 || frame>=270) continue;
            var j=seaScatter![side*SpiritCount+i];
            float a=-1.01f-.014f*frame-.13f*Sin(PI*Min(1,frame/150f));
            float x=.736f+(.515f+.035f*(j.X-.5f))*Cos(a);
            float y=.607f+(.409f+.045f*(j.Y-.5f))*Sin(a);
            if(x>1.04f || y>1.04f) continue;
            var p=At(side==0?x:1-x,y);
            // Stagger the firing phase across the train, not just the
            // spawn time. Otherwise every shot leaves from the same point.
            int shot=frame-(i==0 ? 6 : 9+(int)(j.Y*65));
            bool fire=shot>=0 && shot%72<6;
            int key=(3+side)*SpiritCount+i;
            if(Mob(key,MobKind.Spirit,p,frame/6,hp:1,firing:fire) && fire)
                SeaSnipe(p,t,.079f,Medium,7,Math.Clamp((int)Round(height*.026f),11,26)-9);
        }
    }

    // 00:33.3–53.0. A wave drifts towards a single snapshot. It barely
    // moves at first, then accelerates through that point. Switching sides
    // draws the next wave, never the scales already falling from the last.
    void SpiritCrossing(int t,Random sky)
    {
        ReadOnlySpan<int> starts=[0,45,91,136];
        for(int row=0;row<starts.Length;row++)
        {
            int beat=t-starts[row];
            if(beat<0 || beat>82) continue;
            if(beat==0)
            {
                var targets=LockOn(row+1);
                var posts=new Vector2[Math.Max(1,targets.Length)];
                if(targets.IsEmpty) posts[0]=new(row%2==0?.025f:.975f,.06f);
                for(int i=0;i<targets.Length;i++)
                    posts[i]=targets[i].Position/new Vector2(width,height);
                crossingPosts![row]=posts;
            }
            var locked=crossingPosts![row];
            for(int i=0;i<SpiritCount;i++)
            {
                int frame=beat*6-i*3;
                if(frame<0 || frame>=390) continue;
                int key=row*SpiritCount+i;
                var j=seaScatter![key];
                float x=.075f+.85f*(i+j.X)/SpiritCount;
                var start=new Vector2(row%2==0 ? x : 1-x,.15f+.17f*j.Y);
                var d=locked[i%locked.Length]-start;
                var dir=d.LengthSquared()<.000001f ? Vector2.UnitY : Vector2.Normalize(d);
                float age=frame/6f;
                float run=(.0014f*age+Pow(age/58f,3.4f))*(.8f+.35f*d.Length());
                var v=start+dir*run+
                    new Vector2(.013f*Sin(age*.23f+j.X*Tau),.014f*Sin(age*.19f+j.Y*Tau));
                if(v.X is < -.025f or >1.025f || v.Y is < -.025f or >1.025f) continue;
                var p=At(v.X,v.Y);
                // First scale after about 0.5 s, then one every ten game
                // frames. Sample even for a killed spirit so the next lane
                // stays deterministic. The spread is always around down.
                bool fire=frame>=30 && (frame-30)%10<6;
                float tilt=fire ? (sky.NextSingle()-.5f)*.68f : 0;
                if(!Mob(key,MobKind.Spirit,p,frame/6,hp:1,firing:fire) || !fire) continue;
                var velocity=At(.0425f*Sin(tilt),.0333f*Cos(tilt));
                Fire(p,Atan2(velocity.Y,velocity.X),velocity.Length()/scale,Scale,9);
            }
        }
    }

    // 00:55.0–01:26.9. Blue rice falls in straight, eleven-bead columns.
    // A column enters tip first, takes two beats to unfold and advances
    // about 27.5 / 510 per beat. Its tail starts above the screen.
    void MeteorShower(int t,Random sky)
    {
        static int Columns(int n)=>n<=16 ? (n+3)/4 : n<70 ? n*n/70+1 : 2*n-69;
        int rain=Columns(t+1)-Columns(t);
        for(int i=0;i<rain;i++)
        {
            float x=sky.NextSingle();
            float dy=.051f+.006f*sky.NextSingle();
            float head=dy*(i+.5f)/rain;
            float pitch=Min(.0086f,11f/height);
            int size=Math.Clamp((int)Round(pitch*height*.55f)-4,0,3);
            for(int j=10;j>=0;j--)
            {
                var start=At(x,head-pitch*j-dy);
                var delta=At(0,dy);
                int life=(int)Ceiling((height+24-start.Y)/delta.Y);
                Fire(start,Down,dy*height/scale,Rice,9,size:size,bloom:j==0?1:0,
                    lifetime:life,path:n=>start+delta*n,keepForPath:true);
            }
        }

        // The red stars begin at 01:04. Their rate rises from roughly
        // 5 to 30/s, but their tracks stay straight at about 37 / 510.
        int k=t-90;
        if(k<0) return;
        static int Stars(int n)=>n<140 ? (n*(n+56)+111)/112 : 245+3*(n-140);
        int count=Stars(k+1)-Stars(k);
        for(int i=0;i<count;i++)
            SeaSnipe(At(sky.NextSingle(),0),t,.073f,Star,0,0,i/(float)count);
    }
}
