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
