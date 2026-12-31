using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // Heolstor. Four sweeps leave the actual stars used by the vortex.
    // A star can cross the edge during its orbit. Keep it until it disperses.
    const int SkyBursts=4, Gather=42;
    // A visitor's hit disc stays 13 pixels wide in radius on every display.
    // Keep eight arms, with enough room between the turns for that disc.
    int SkyDepth=>((long)width*height) switch
    {
        <430000=>2, <740000=>4, <3000000=>6, _=>8
    };
    bool NarrowSky=>SkyDepth<6;
    int StarsPerSweep=>SkyDepth*8;
    internal int SkyNeed=>StarsPerSweep*SkyBursts;
    readonly record struct SkySeed(PlayBullet Star,int Birth);
    List<SkySeed>? skySeeds;
    internal int SkyCount {get;private set;}
    int skyRise=-1;
    internal bool SkyOpened=>skyRise>=0;
    internal int SkyAge=>SkyOpened?LocalBeat-skyRise:-1;
    internal Vector2 SkyCenter=>At(.50f,.435f);
    internal Vector2 SkyAxis=>At(.55f,-.244f);
    internal Vector2 SkyGround {get;private set;}
    internal Vector2 SkyRadius=>At(.457f,.38f);
    internal float SkyAngle(int t)=>phase*.38f+t*.023f+Max(0,t-92)*.009f;
    internal static float SkyCurl(float r)=>r*4.08f;
    Vector2 skyOrigin;
    Target[] skyTargets=[];

    Vector2 SkyAnchor(int sweep)=>sweep switch
    {
        0=>At(.28f,.28f),1=>At(.72f,.34f),2=>At(.23f,.45f),_=>At(.69f,.245f)
    };

    void SplitSky(int t)
    {
        if(t==0)
        {
            (skySeeds??=[]).Clear();
            skyRise=-1;
            SkyCount=0;
            SkyGround=At(.5f,.74f);
        }
        // Measure completed orbits, not just the time since the first cut.
        if(!SkyOpened)
        {
            foreach(var seed in skySeeds!)
                if(t-seed.Birth==Gather && bullets.Contains(seed.Star)) SkyCount++;
            if(SkyCount>=SkyNeed) skyRise=t;
        }
        if(!SkyOpened) MoonBlade(t);
        else OpenFirmament(SkyAge);
    }

    void SkyLock(int volley)
    {
        skyTargets=LockOn(8100+volley).ToArray();
        if(skyTargets.Length==0)skyTargets=[new(-1,At(.50f,.68f))];
    }

    // The second half of the clip shows a star tunnel, a thin incision
    // widening along its long axis, an overhead plunge, then delayed geysers.
    void MoonBlade(int t)
    {
        int sweep=Math.Min(3,t/30),a=t-sweep*30;
        bool left=(sweep&1)!=0;
        float sign=left?-1:1;
        var anchor=SkyAnchor(sweep);
        var prior=sweep==0?At(-.15f,.47f):SkyAnchor(sweep-1);
        var p=Vector2.Lerp(prior,anchor,Min(1,a/8f))-At(0,a<8?.065f*Sin(PI*a/8):0);
        if(t==8)Impact(anchor,0x8173ff,138);
        int pose=a switch { <8=>1, <14=>2, <17=>3, <19=>4, <22=>5, <25=>6, _=>0 };
        NightActor(0,MobKind.Nightlord,p,pose,left,a is >=8 and <=16,1.17f);
        if(a==9)SkyLock(sweep);
        if(a is >=9 and <22)
        {
            float angle=(left?PI:0)+sign*(-1.12f+.39f*Max(0,a-14));
            Beam(p,angle,a<14?0:sign*.39f,12*scale,a-9,5,8,
                length:119*scale,ink:2,emitter:810+sweep);
        }
        if(a==16)
        {
            for(int j=0;j<StarsPerSweep;j++) SkyResidue(t,sweep,j,p);
            // Two open, staggered crescents follow the sword through the party.
            for(int j=-24;j<=24;j++)
            {
                if(NarrowSky && j%2!=0 || Abs(j+sweep*2-3)%13<2)continue;
                float b=PI*.5f+sign*j*.066f;
                var q=p+Polar(b,46*scale);
                Fire(q,b,17+Abs(j)*.29f,Scale,2,sign*.007f,lifetime:59);
                if(!NarrowSky || j%4==0) Fire(q,b+.035f,12+Abs(j)*.25f,Rice,5,-sign*.009f,lifetime:68);
            }
            Impact(p,0x7debff,112);
        }
        if(a is 19 or 22 or 25)
            foreach(var aim in skyTargets)
            {
                var q=p+new Vector2(54*sign,-30+(a-19)*11)*scale;
                for(int j=-2;j<=2;j+=NarrowSky?2:1)
                    Fire(q,aim.From(q)+j*.15f+(a-22)*.021f,22,Needle,j==0?5:9,target:aim.Id,lifetime:52);
            }
        if(a==26 || (a>=30 && a%5==0))
            Ring(p,NarrowSky?16:28,t*.073f,10,Petal,(a%2==0)?1:3,.016f*sign);
    }

    void SkyResidue(int birth,int sweep,int j,Vector2 start)
    {
        int arm=j%8, index=j/8+SkyDepth*sweep;
        float r=.105f+.887f*index/(SkyDepth*SkyBursts-1);
        float theta=arm*Tau/8+SkyCurl(r);
        var frozen=start+At(.21f,.25f)*Polar((j+.5f)*Tau/StarsPerSweep,1)*(j%2==0?.69f:1);
        frozen=Vector2.Clamp(frozen,At(.05f,.12f),At(.95f,.92f));
        Vector2 Path(int age)
        {
            if(age<=9)return Vector2.Lerp(start,frozen,age/9f);
            if(age<=18)return frozen;
            int clock=birth+age;
            int split=SkyOpened?Math.Max(0,clock-skyRise-38):0;
            float a=theta+SkyAngle(clock-split);
            // The same stars are peeled apart by the slash. Two transparent
            // lanes open along the lips before the fragments rain back in.
            var orbit=SkyCenter+SkyRadius*Polar(a,r);
            if(split>0)
            {
                float side=Vector2.Dot(orbit-SkyCenter,new Vector2(-SkyAxis.Y,SkyAxis.X))<0?-1:1;
                float stretch=Min(1,split/16f);
                orbit+=At(.012f,.095f)*side*stretch+Polar(a,split*scale*1.7f);
                orbit+=At(0,.00057f)*Pow(Max(0,split-21),2);
            }
            return Vector2.Lerp(frozen,orbit,Min(1,(age-18f)/(Gather-18)));
        }
        Fire(start,0,0,j%3==0?Star:Pellet,((arm+sweep)%3) switch { 0=>5,1=>2,_=>3 },
            size:(j%3==0?0:1)+(NarrowSky?-1:SkyDepth==8?3:0),bloom:4,lifetime:249-birth,path:Path,keepForPath:true);
        skySeeds!.Add(new(bullets[^1],birth));
    }

    void OpenFirmament(int a)
    {
        Vector2 hub=SkyCenter,axis=SkyAxis;
        float angle=Atan2(axis.Y,axis.X);
        if(a==0)skyOrigin=SkyAnchor(3);
        if(a==46)
        {
            SkyLock(6);
            SkyGround=Vector2.Clamp(skyTargets[0].Position,At(.30f,.55f),At(.70f,.82f));
        }
        Vector2 peak=hub-At(0,.15f);
        var p=a switch
        {
            <13=>Vector2.Lerp(skyOrigin,peak,a/13f),
            <32=>peak,
            <38=>Vector2.Lerp(peak,hub,(a-32)/6f),
            <64=>hub,
            <69=>Vector2.Lerp(hub,SkyGround,(a-64)/5f),
            <100=>SkyGround,
            <112=>Vector2.Lerp(SkyGround,At(.20f,.30f),(a-100)/12f),
            <134=>At(.20f,.30f),
            _=>Vector2.Lerp(At(.20f,.30f),At(.48f,.37f),Min(1,(a-134)/16f))
        };
        var pose=a switch
        {
            <13=>1,<30=>7,<35=>2,<37=>3,<40=>4,<57=>5,<64=>7,<69=>8,<78=>6,
            <100=>0,<112=>1,<124=>2,<126=>3,<128=>4,<132=>5,<136=>6,_=>0
        };
        NightActor(0,MobKind.Nightlord,p,pose,a<13,a is >=13 and <35 or >=55 and <64 or >=115 and <125,
            a<64?.94f:1.19f,a is >=65 and <=69?28:0);

        if(a is >=0 and <=28 && a%(NarrowSky?7:4)==0)
            for(int j=0;j<36;j++)
            {
                if((j+a/4)%9<2)continue;
                float b=Tau*j/36+a*.036f;
                Fire(hub,b,11+a*.22f,Rice,j%2==0?1:5,.011f,lifetime:48);
            }
        if(a is >=27 and <61)
        {
            // The long diagonal has the exact same endpoints in drawing and physics.
            Beam(hub-axis,angle,0,18*scale,a-27,11,20,length:axis.Length()*2,ink:3,emitter:901);
            if(a is 38 or 45 or 52)
            {
                int pass=(a-38)/7;
                for(int i=-25;i<=25;i++)
                {
                    // Keep each opening wide enough to cross the three
                    // rows, shifting just one column on the final wave.
                    if(NarrowSky && i%2!=0 || (i+30+pass/2)%9<3)continue;
                    var pt=hub+axis*(i/27f);
                    for(int side=-1;side<=1;side+=2)
                        Fire(pt,angle+side*PI/2+pass*.11f,14+2*pass,pass==1?Knife:Scale,
                            pass==0?3:2,side*.002f,lifetime:54);
                }
            }
        }
        if(a is >=46 and <=78)
        {
            var v=SkyGround-hub;
            Beam(hub,Atan2(v.Y,v.X),0,31*scale,a-46,18,12,length:v.Length(),ink:2,emitter:902);
            Mark(SkyGround,64-a,2);
        }
        if(a is 69 or 74 or 80)
        {
            if(a==69) Impact(SkyGround,0x8adeff,267);
            for(int j=0;j<84;j+=NarrowSky?2:1)
            {
                if((j+(a-69)/5)%14<4)continue;
                Fire(SkyGround,phase+j*Tau/84,22-(a-69)*.65f,j%4==0?Medium:Rice,
                    j%2==0?5:2,a==74?-.012f:.009f,lifetime:58);
            }
        }
        // The blue variant leaves several ice vents. Each set is locked
        // only once, telegraphed on the ground, then showers both sides.
        if(a is >=81 and <117)
        {
            int round=(a-81)/12,age=(a-81)%12;
            if(age==0)SkyLock(7+round);
            for(int i=0;i<skyTargets.Length;i++)
            {
                var target=skyTargets[i];
                var spot=target.Position;
                Mark(spot,7-age,2);
                Beam(spot,-PI*.5f,0,13*scale,age,7,5,target:target.Id,length:135*scale,
                    ink:2,emitter:910+round*3+i);
                if(age==7)
                {
                    Impact(spot,0x94daff,78);
                    for(int j=-8;j<=8;j++)
                        if(Abs(j)>1 && (!NarrowSky||j%2==0))Fire(spot,-PI*.5f+j*.19f,14+Abs(j),Needle,5,gravity:.71f,
                            target:target.Id,lifetime:50);
                }
            }
        }
        // Return stroke, followed by the white frost canopy breaking up.
        if(a is 117 or 123 or 129)
            for(int j=0;j<48;j++)
            {
                if(NarrowSky && j%2!=0 || (j+a/3)%12<3)continue;
                // The return stroke reuses the actual split in the sky.
                var from=hub+axis*((j-23.5f)/27f)+At(0,.036f*((a-117)/6-1));
                Fire(from,PI*.5f+.31f*Sin(j*.2f+a*.14f),17+(a-117)*.43f,
                    j%4==0?Star:Knife,5,bloom:4,lifetime:65);
            }
        if(a==126)
        {
            Impact(p,0x8261ff,125);
            Ring(p,NarrowSky?28:56,.13f,18,Scale,3,-.014f);
            Ring(p,NarrowSky?21:42,0,13,Star,2,.016f);
        }
    }
}
