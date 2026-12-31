using System.Numerics;
using static System.MathF;

// Stage 5 L, second half. Local time is always measured from the start of
// the chapter, so a standalone preview and a complete run use the same cues.
internal sealed partial class PlayField
{
    internal static int FiveTicks(WaveKind kind) => kind switch
    {
        WaveKind.Sunflowers => 222,
        WaveKind.Crossfire => 212,
        WaveKind.Ota => 189,
        WaveKind.StarRings => 249,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    void WaveFive(WaveKind kind,int t)
    {
        switch(kind)
        {
            case WaveKind.Sunflowers: LunarSunflowers(t); break;
            case WaveKind.Crossfire: LunarCrossfire(t); break;
            case WaveKind.Ota: OtaFormation(t); break;
            case WaveKind.StarRings: LunarSquadron(t); break;
        }
    }

    // 01:53.2–02:15.4. The stage crop is 432 x 504. Keep both radii in
    // field coordinates: the openings stay in the same lanes on a wide desk.
    Vector2 LunarVector(float angle,float radius)=>
        new(width*(radius/432f)*Cos(angle),height*(radius/504f)*Sin(angle));

    int[]? plantedPairs;
    void LunarSunflowers(int t)
    {
        plantedPairs??=new int[3];
        for(int i=0;i<3;i++)
        {
            int age=t-i*63;
            if(age<0 || age>164) continue;
            bool middle=i==2;
            var hub=At(i==0?.625f:i==1?.375f:.5f,.308f);
            float entry=1-Clamp01(age/10f);
            // The surviving left fairy starts down at 02:10, still in her lane.
            var pos=hub+new Vector2(0,height*(-.35f*entry*entry+.0134f*Max(0,age-107)));
            int clock=age-10;
            bool firing=clock>=0 && age<107;
            bool alive=Mob(500+i,MobKind.Sunflower,pos,age,middle?28:24,firing);
            if(clock<0) continue;
            if(alive && firing)
            {
                // The little white stars brake almost to a stop, then fall in
                // a narrow downward fan. This continues well after planting.
                var rng=new Random(unchecked(Seed+96557*(t+233*i)));
                for(int j=0;j<4;j++)
                {
                    var spread=LunarVector(rng.NextSingle()*Tau,166+84*rng.NextSingle());
                    var rain=LunarVector(PI*.5f+.36f*(rng.NextSingle()-.5f),14+6*rng.NextSingle());
                    Fire(hub,0,0,Shot.Star,5,size:-1,lifetime:Math.Min(58,CurrentWave.Beats-t),path:n=>
                    {
                        float remain=1-Clamp01(n/13f);
                        return hub+spread*(1-remain*remain)+rain*Max(0,n-13);
                    });
                }
            }

            // One opposing pair per two video frames (30 fps). At 137.5°
            // the 72nd pair fills the last gap before the angles would repeat.
            int pairs=middle?72:26;
            for(int j=0;j<pairs;j++)
            {
                int birth=2*j/3;
                if(birth>clock) break;
                if(alive && birth==clock) plantedPairs[i]=j+1;
                if(j>=plantedPairs[i]) break;
                int n=clock-birth;
                // The side fans close in quick succession. The central
                // lights expire individually while new ones are still arriving.
                int life=middle?32:46-j/6-birth;
                if(n>=life) continue;
                float angle=(i switch{0=>135-8*j,1=>45+8*j,_=>45+137.5f*j})*(PI/180);
                for(int side=-1;side<=1;side+=2)
                {
                    var offset=side*LunarVector(angle,249);
                    var root=hub+offset;
                    const int travel=10, warning=6;
                    if(n==0)
                        Fire(hub,0,0,Shot.Large,9,size:-2,lifetime:life,path:k=>
                        {
                            float remain=1-Clamp01(k/(float)travel);
                            return hub+offset*(1-remain*remain);
                        });
                    int pulse=n+1-travel;
                    if(pulse<0 || root.X<0 || root.Y<0 || root.X>width || root.Y>height) continue;
                    float a=Atan2(offset.Y,offset.X);
                    Beam(root,a,0,3.2f*scale*Clamp01((life-n)/3f),pulse,warning,life-travel+1-warning,
                        ink:1,emitter:200*i+2*j+(side==1?1:0));
                }
            }
        }
    }

    static float Clamp01(float x)=>Math.Clamp(x,0f,1f);

    // 02:16–02:37.2. Recovered from expanding rice rings, not from
    // the player's hit flashes. Each row is a separate fairy's single cast.
    // Local beat, release centre in the 432 x 504 crop, first spoke in degrees.
    static readonly (int Beat,int X,int Y,float Phase)[] LunarCasts=
    [
        (7,401,87,6.5f), (8,46,104,-5f), (10,412,119,10.5f), (11,36,139,3f),
        (19,422,82,15f), (22,431,109,10f), (22,1,107,10f),
        (33,418,85,3.5f), (33,9,60,-9.5f), (46,6,119,3f),
        (52,0,107,6f), (53,415,133,6.5f), (72,431,94,6f), (76,430,119,5f), (79,432,119,7.5f),
        (104,414,114,16f), (113,424,133,-1.5f), (136,15,114,12.5f), (136,16,67,-11f),
        (139,32,48,12f), (143,34,106,-3f), (150,22,52,4f), (158,2,133,-5f),
        (164,16,71,-12f), (167,12,97,-7f), (171,41,122,-6f), (173,21,141,-7f),
        (178,0,88,-12f), (186,428,50,13f)
    ];

    readonly record struct LunarBolt(Vector2 Root,Vector2 Launch,Vector2 Step,int Born,int Ink,int Key)
    {
        public Vector2 Point(float age)=>Root+Launch*Clamp01(age)+Step*Max(0,age-1);
    }
    List<LunarBolt>? lunarBolts;
    void LunarCrossfire(int t)
    {
        lunarBolts??=[];
        for(int i=0;i<LunarCasts.Length;i++)
        {
            var (beat,x,y,phase)=LunarCasts[i];
            int n=t-beat;
            if(n< -4 || n>24) continue;
            int side=x<216?1:-1;
            int lead=1+Math.Min(x,432-x)/15;
            if(n< -lead) continue;
            // The recorded run shoots all the little fairies down. Continue
            // their inward/downward approach across the field if left alive.
            float vx=18+i%5, vy=5+i%4;
            var at=At((x+side*n*vx)/432f,(y+n*vy)/504f);
            if(at.X< -width*.05f || at.X>width*1.05f) continue;
            if(!Mob(510+i,MobKind.Fairy,at,n+lead,1,n==0) || n!=0) continue;

            bool green=beat>=100;
            int ways=green?12:8, ink=green?6:4;
            const int grow=12;
            for(int j=0;j<ways;j++)
            {
                float a=phase*(PI/180)+Tau*j/ways;
                var bud=LunarVector(a,74);
                var root=at+bud;
                Fire(at,a,0,Shot.Rice,ink,size:2,bloom:1,lifetime:grow,
                    path:k=>at+bud*((k-1f)/(grow-1)));
                if(root.X<0 || root.X>width || root.Y<0 || root.Y>height) continue;
                // Yellow carries straight on. Green hooks in opposite senses
                // on the two wings, turning through 45° then settling at 60°.
                var kick=green?LunarVector(a+side*PI/4,43):LunarVector(a,81);
                var step=green?LunarVector(a+side*PI/3,43):kick;
                lunarBolts.Add(new(root,kick,step,t+grow,ink,12*i+j));
            }
        }
        for(int i=lunarBolts.Count-1;i>=0;i--)
        {
            var bolt=lunarBolts[i];
            int n=t-bolt.Born;
            if(n<0) continue;
            var tip=bolt.Point(n+1);
            var tail=bolt.Point(Max(0,n+1-(bolt.Ink==4?1.75f:3f)));
            if(n>=20 || tail.X<0 || tail.Y<0 || tail.X>width || tail.Y>height)
            {
                lunarBolts.RemoveAt(i);
                continue;
            }
            var axis=tip-tail;
            float a=Atan2(axis.Y,axis.X);
            Beam(tail,a,0,4*scale,n,0,20,length:axis.Length(),ink:bolt.Ink,emitter:bolt.Key);
            if(n==0) Fire(bolt.Root,a,0,Shot.Medium,bolt.Ink,size:-2,lifetime:20,path:k=>bolt.Point(k));
        }
    }

    // Stage 5 LNN 02:38.54–02:57. One flight every second for blue,
    // then every 70/60 s for red. Use the source firing clock inside
    // each 100 ms desktop beat so the open ends of a chain stay aligned.
    static Vector2 OtaWing(float frame,float lane,bool right)
    {
        // Position relative to the entry column, sampled along the bank.
        // Finish the turn before heading off the opposite edge.
        ReadOnlySpan<Vector2> track=[
            new(0,-.10f), new(0,-.03f), new(0,.04f), new(.008f,.10f),
            new(.022f,.153f), new(.051f,.212f), new(.137f,.253f),
            new(.232f,.283f), new(.342f,.287f), new(.452f,.269f),
            new(.587f,.22f), new(.742f,.184f), new(.932f,.141f), new(1.12f,.086f)];
        float u=Math.Clamp(frame/12,0,track.Length-1);
        int k=Math.Min((int)u,track.Length-2);
        var p=Vector2.Lerp(track[k],track[k+1],u-k);
        p.X+=lane;
        if(right)p.X=1-p.X;
        return p;
    }

    // Only the gap between a real tail and the next head is a candidate.
    // The two stars still have their ordinary hitboxes and move independently.
    readonly record struct OtaGate(PlayBullet Tail,PlayBullet Head);
    PlayBullet?[]? otaTails;
    List<OtaGate>? otaGates;
    Vector2[]? otaOptions;
    void TrackOtaStar(int key,int arm,int frame,bool red)
    {
        bool beforeBreak=red ? frame is 19 or 39 or 59 : frame==19;
        bool afterBreak=red ? frame is 25 or 45 or 65 : frame==30;
        if(!beforeBreak && !afterBreak)return;
        otaTails??=new PlayBullet?[16*8];
        int slot=key*8+arm;
        if(beforeBreak)otaTails[slot]=bullets[^1];
        else if(otaTails[slot] is {} tail)
        {
            (otaGates??=[]).Add(new(tail,bullets[^1]));
            otaTails[slot]=null;
        }
    }

    static float MinGapSquared(OtaGate gate)
    {
        float gap=gate.Head.Radius+gate.Tail.Radius+2*HitRadius;
        return gap*gap;
    }

    // Test the projected opening and ordinary sidesteps against the same
    // swept hitboxes, including other chains and nearby teammates.
    int OtaChoices(PlayRunner runner)
    {
        if(otaOptions==null)
        {
            otaOptions=new Vector2[choices.Length+32];
            choices.CopyTo(otaOptions,0);
            for(int i=0;i<16;i++)
                otaOptions[choices.Length+i]=Polar(Tau*i/16,33*scale);
        }
        int count=choices.Length+16;
        if(otaGates==null)return count;
        float limit=38*scale;
        foreach(var pair in otaGates)
        {
            var a=pair.Tail.Path;
            var b=pair.Head.Path;
            var p=(a[0]+b[0])*.5f-runner.Pos;
            for(int j=1;j<=LookAhead;j++)
            {
                var q=(a[j]+b[j])*.5f-runner.Pos;
                var d=q-p;
                float u=Math.Clamp(-Vector2.Dot(p,d)/Max(1,d.LengthSquared()),0,1);
                float eta=j-1+u;
                var at=p+d*u;
                if(eta>=.5f && at.LengthSquared()<=limit*limit*eta*eta &&
                    Vector2.DistanceSquared(a[j],b[j])>MinGapSquared(pair))
                {
                    otaOptions[count++]=at/eta;
                    if(count==otaOptions.Length)return count;
                    break;
                }
                p=q;
            }
        }
        return count;
    }

    void OtaFormation(int t)
    {
        otaGates?.RemoveAll(g=>!bullets.Contains(g.Head) || !bullets.Contains(g.Tail));
        ReadOnlySpan<float> redLanes=[1f/6,1f/6,.25f,.25f,0,0,1f/6,1f/6,1f/3];
        for(int i=0;i<7+redLanes.Length;i++)
        {
            bool red=i>=7;
            int start=red?420+70*(i-7):60*i;
            int clock=t*6-start;
            if(clock+5<0)break;
            if(clock>=156)continue;
            bool right=red?(i-7)%2==1:i%2==1;
            float lane=red?redLanes[i-7]:0;
            var p=OtaWing(clock+5,lane,right);
            if(p.X is < -.05f or > 1.05f)continue;

            // A short left pass and a deep right pass, followed by shorter
            // alternating red banks. The departure of a wing doesn't remove
            // its stars. Preserve the key passages even with nine visitors.
            int stop=red?80:right?116:20;
            bool firing=false;
            for(int j=Math.Max(0,-clock);j<6;j++)
            {
                int frame=clock+j;
                if(frame>=stop)break;
                // Red: 15 shots then a five-frame rest. Blue: one break
                // between the leading bar and the long returning hook.
                if(red ? frame%20<5 : frame is >=20 and <30)continue;
                firing=true;
                OtaVolley(i,frame,j,lane,right,red,frame+1==stop || (red?frame%20==19:frame==19));
            }
            Mob(540+i,red?MobKind.RedFairy:MobKind.BlueFairy,At(p.X,p.Y),Math.Max(0,clock/6),0,firing);
        }
    }

    void OtaVolley(int key,int frame,int delay,float lane,bool right,bool red,bool end)
    {
        // At large resolutions insert stars only WITHIN a segment, never
        // across a rest. All shots have the same world-space acceleration.
        int samples=end?1:Math.Clamp((Math.Max(width,height)+1365)/1366,1,4);
        int size=Math.Clamp((int)Round(height/96f),5,12)-7;
        for(int k=0;k<samples;k++)
        {
            float sub=k/(float)samples;
            var q=OtaWing(frame+sub,lane,right);
            var origin=At(q.X,q.Y);
            float offset=(delay+sub)/60f;
            // 360/22 degrees between consecutive red packets. Each star
            // keeps its launch bearing, so the opening itself moves.
            float phase=(frame+sub)*Tau/440;
            for(int arm=0;arm<(red?8:3);arm++)
            {
                float a=phase+arm*Tau/8;
                if(right)a=PI-a;
                var v=Polar(a,.252f);
                if((q.Y<0 && v.Y<0) || (q.X<=0 && v.X<0) || (q.X>=1 && v.X>0))continue;
                var accel=At(v.X*7/6,v.Y);
                Vector2 Path(int n)
                {
                    float elapsed=n*.1f-offset;
                    return origin+accel*(elapsed*elapsed);
                }
                Fire(origin,a,0,Shot.Star,red?0:1,size:size,lifetime:25,path:Path,keepForPath:q.Y<0);
                if(k==0)TrackOtaStar(key,arm,frame,red);
            }
        }
    }

    // 02:59–03:24. The centre seam reopens around 03:06.2, 08.5,
    // 10.8, 13.2 ... At 60 Hz that is seven pairs, 20 frames apart.
    // Draw the per-fairy jitter once, independent of the order of kills.
    readonly record struct StarFlight(int Entry,float Lane,float Drift,int Release,float Angle);
    StarFlight[]? starFlights;
    StarFlight[] PlanStarFlights()
    {
        var rng=new Random(Seed ^ 0x5a77);
        var flights=new StarFlight[66*2];
        for(int i=0;i<flights.Length;i++)
        {
            int row=i/2, side=(i&1)==0?-1:1;
            int entry=(4+10*row)/3;
            float lane=.5f+side*(row%7)*.073f+(rng.NextSingle()-.5f)*.052f;
            float drift=(rng.NextSingle()-.5f)*.44f;
            // Outer fliers can leave at the side, but not before the
            // opening salvo. The launch height varies even within a pair.
            drift=Math.Clamp(drift,-lane+.012f,1-lane-.012f);
            flights[i]=new(entry,lane,drift,rng.Next(8,15),rng.NextSingle()*Tau);
        }
        return flights;
    }

    void LunarSquadron(int t)
    {
        starFlights??=PlanStarFlights();
        for(int i=0;i<starFlights.Length;i++)
        {
            var flight=starFlights[i];
            int age=t-flight.Entry;
            if(age<0)break;
            if(age>27)continue;
            int key=600+i;
            if(age<=flight.Release && JustDefeated(key,out var hit))
            {
                int first=bullets.Count;
                foreach(var target in LockOn(50000+t))
                {
                    float a=target.From(hit);
                    var axis=Polar(a,height/560f);
                    // At 03:04 an isolated counter shows eight stars.
                    // The tail catches up to the lead speed, spacing
                    // settling at ~22 px in a 560 px high playfield.
                    for(int j=0;j<8;j++)
                    {
                        float gap=22.5f*j;
                        Fire(hit,a,0,Shot.Star,9,size:5,target:target.Id,lifetime:55,
                            path:n=>hit+axis*(30*n-gap*(1-Pow(Max(0,1-n/14f),2))));
                    }
                }
                AttributeReturn(key,first);
                continue;
            }

            // In the 03:05.3 left column the same flier passes y=86,
            // 226, 366, 476 at +0.3, +0.8, +1.4 and +2.0 seconds.
            float y=(31.5f*age-.38f*age*age)/560f;
            if(y>1.055f)continue;
            var pos=At(flight.Lane+flight.Drift*y,y);
            if(!Mob(key,MobKind.Fairy,pos,age,1,age==flight.Release) || age!=flight.Release)continue;

            // The first complete pair near 03:06.2 stays centred on the
            // release point. Radii at +0.9 s ~78/98, +1.7 s ~138/222.
            for(int j=0;j<11;j++)
            {
                float a=flight.Angle+j*Tau/11;
                var gold=Polar(a,height/560f);
                var green=Polar(a+PI/11,height/560f);
                Fire(pos,a,0,Shot.Star,4,path:n=>pos+gold*(7.5f*n+10));
                Fire(pos,a+PI/11,0,Shot.Star,6,path:n=>
                {
                    float rise=Math.Clamp(n-3,0,10);
                    float extra=.46f*rise*rise+9.2f*Max(0,n-13);
                    return pos+green*(7.5f*n+10+extra);
                });
            }
        }
    }
}
