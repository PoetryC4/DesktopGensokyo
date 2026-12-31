using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    void NightBeasts(WaveKind kind,int t)
    {
        switch(kind)
        {
            case WaveKind.Wolves: FlameHunt(t); break;
            case WaveKind.Maw: VioletTempest(t); break;
            case WaveKind.Moth: RedSwarm(t); break;
        }
    }

    static float BeastStep(int t,int start,int length)=>Math.Clamp((t-start)/(float)length,0,1);

    void BeastRay(int key,Vector2 from,Vector2 to,float radius,int age,int warn,int live,int ink,int target=-1)
    {
        var d=to-from;
        Beam(from,Atan2(d.Y,d.X),0,radius*scale,age,warn,live,length:d.Length(),ink:ink,
            emitter:key,target:target);
    }

    // 00:42.5–00:53.4. The outside hounds strike first. Each fixes a heading
    // during its own crouch. Only the last, central hound rolls in a corkscrew.
    readonly Target[] beastQuarry=new Target[4];
    void FlameHunt(int t)
    {
        var den=At(.50f,.20f);
        if(t<24)
        {
            float hop=BeastStep(t,6,13);
            var p=Vector2.Lerp(At(.28f,.34f),den,hop)-At(0,.13f*Sin(PI*hop));
            NightActor(0,MobKind.WolfPack,p,t<6?1:t<19?4:2,charging:t>=17);
            if(t==20)Ring(p,23,phase,13,Flame,8,.037f);
            return;
        }
        if(t<96)
        {
            for(int i=0;i<3;i++)
            {
                int start=i==0?40:i==1?56:75;
                int a=t-start;
                var launch=i==0?At(.88f,.30f):i==1?At(.12f,.31f):At(.5f,.13f);
                var p=Vector2.Lerp(den,launch,BeastStep(t,24,7));
                if(a==-7)
                {
                    var team=LockOn(2100+i);
                    beastQuarry[i]=team.IsEmpty ? new(-1,At(.5f,.72f)) : team[i%team.Length];
                }
                if(a>=-7)
                {
                    var aim=beastQuarry[i];
                    var delta=aim.Position-launch;
                    if(delta.LengthSquared()<1)delta=Vector2.UnitY;
                    var u=Vector2.Normalize(delta);
                    var n=new Vector2(-u.Y,u.X);
                    var end=launch+u*(delta.Length()+150*scale);
                    // The last impact is visible even if the quarry hugs an
                    // edge. Shorten the stride without bending the lock line.
                    if(i==2)
                    {
                        float x=(u.X<0?.055f:.945f)*width, y=(u.Y<0?.085f:.91f)*height;
                        float dx=Abs(u.X)<.001f?float.MaxValue:(x-launch.X)/u.X;
                        float dy=Abs(u.Y)<.001f?float.MaxValue:(y-launch.Y)/u.Y;
                        end=launch+u*Min(delta.Length()+100*scale,Min(dx,dy));
                        Mark(end,12-a,4);
                        // A hot tail hangs for two beats, then bursts into
                        // seven triples. Every fan has an open sector beside it.
                        if(a is 10 or 11)
                            Fire(end,0,0,Large,4,lifetime:1,bloom:1);
                        if(a==12)
                        {
                            Impact(end,0xff791f,112);
                            for(int ray=0;ray<7;ray++)
                            {
                                float bearing=Atan2(u.Y,u.X)+Tau*ray/7;
                                for(int k=-1;k<=1;k++)
                                    Fire(end,bearing+.105f*k,k==0?26:18,Flame,k==0?4:8,
                                        spin:k*.009f,size:k==0?4:1,lifetime:36);
                            }
                        }
                    }
                    int rush=i==2?10:8;
                    if(a<0)
                    {
                        Mark(aim.Position,-a,8);
                        BeastRay(100+i,p,end,17,a+7,7,2,8,aim.Id);
                    }
                    else if(a<=rush)
                    {
                        p=Vector2.Lerp(launch,end,a/(float)rush);
                        // A short burning wake, growing *behind* the muzzle.
                        // Sample along the stride too, so wide desktops retain a continuous trail.
                        var stride=(end-launch)/rush;
                        int count=1+(int)(stride.Length()/(27*scale));
                        for(int j=0;j<count;j++)
                        {
                            float z=a-j/(float)count;
                            if(z<0)break;
                            var q=p-stride*(j/(float)count);
                            float angle=Atan2(n.Y,n.X)+(j%2==0?0:PI);
                            Fire(q,angle,2,Flame,j%3==0?4:8,lifetime:8,size:2);
                            if(i==2)
                            {
                                float wave=Sin(z*1.72f)*scale*65;
                                Fire(q+n*wave,angle,4,Rice,4,lifetime:6);
                                Fire(q-n*wave,angle+PI,4,Flame,0,lifetime:6);
                            }
                        }
                    }
                    else
                    {
                        int departure=start+rush+(i==2?2:0);
                        float back=BeastStep(t,departure,96-departure);
                        p=Vector2.Lerp(end,den,back)+At(i==0?-.09f:.09f,-.18f)*Sin(back*PI);
                    }
                }
                bool dash=a>=0 && a<=(i==2?10:8);
                bool left=dash?beastQuarry[i].Position.X<launch.X:p.X>den.X;
                int pose=dash?2+a%2:a is >=-7 and <0?1:t<31 || a>0?4:0;
                NightActor(i+1,MobKind.Wolf,p,pose,left,dash || a is >=-7 and <0,1,dash?22:0);
            }
            return;
        }

        // Reunion spin, then the chained sword combo from 00:12–00:21.
        // Two intersecting cuts, a leap and a delayed vertical pillar.
        var hub=At(.50f,.40f);
        if(t==150)
        {
            var team=LockOn(2110);
            var landing=team.IsEmpty?new Target(-1,At(.5f,.68f)):team[0];
            beastQuarry[3]=new(landing.Id,Vector2.Clamp(landing.Position,At(.12f,.28f),At(.88f,.85f)));
        }
        var hit=t<150?new Target(-1,hub):beastQuarry[3];
        var sky=new Vector2(hit.Position.X,.10f*height);
        var hound=t<150?Vector2.Lerp(den,hub,BeastStep(t,96,9)):
            t<170?Vector2.Lerp(hub,sky,BeastStep(t,150,11)):
            Vector2.Lerp(sky,hit.Position,BeastStep(t,170,5));
        int frame=t<111?2+t%2:t<146?(t/7)%2==0?5:6:t<150?1:t<170?4:t<176?6:t<190?1:0;
        NightActor(4,MobKind.WolfPack,hound,frame,t<146?(t/7)%2==0:hit.Position.X<hub.X,
            t<110 || t is >=150 and <183,1.15f,t is >=170 and <=175?26:0);
        if(t<110)
        {
            for(int j=0;j<3;j++)
            {
                float a=Tau*j/3+.39f*(t-96);
                Fire(hound+Polar(a,54*scale),a+.75f,21,Flame,j==2?4:8,spin:.044f,size:4);
            }
        }
        for(int cut=0;cut<2;cut++)
        {
            int a=t-113-cut*13;
            if(a<0 || a>=18)continue;
            var v=At(cut==0?.39f:-.39f,.34f);
            var tip=hub+v;
            BeastRay(120+cut,hub-v,tip,15,a,7,8,8);
            if(a==8)
                for(int j=-11;j<=11;j++)
                    Fire(hub+v*(j/11f),Atan2(v.Y,v.X)+PI*(j%2==0?.5f:-.5f),8,Flame,0,lifetime:26);
        }
        if(t is >=161 and <190)
        {
            Mark(hit.Position,175-t,4);
            BeastRay(124,sky with { Y=0 },hit.Position,38,t-161,14,12,8,hit.Id);
        }
        if(t==175)Impact(hit.Position,0xff7924,159);
        if(t is 175 or 179 or 184)
        {
            Ring(hit.Position,37,phase+t*.17f,t==175?25:17,t==179?Rice:Flame,t==175?4:8,t==179?.021f:0);
        }
    }

    // 01:14–01:33. A lightning skip precedes the spherical discharge.
    // Small ground sparks become a storm only after the beast rises.
    void VioletTempest(int t)
    {
        var from=At(.25f,.34f);
        var exit=At(.72f,.29f);
        var heart=At(.5f,.39f);
        var high=At(.50f,.13f);
        Vector2 p=t switch
        {
            <16=>Vector2.Lerp(from,At(.22f,.16f),BeastStep(t,5,11)),
            <24=>Vector2.Lerp(At(.22f,.16f),exit,BeastStep(t,16,8)),
            <54=>Vector2.Lerp(exit,heart,BeastStep(t,24,30))+At(0,-.07f*Sin((t-24)*PI/15)),
            <102=>heart,
            <116=>Vector2.Lerp(heart,high,BeastStep(t,102,14)),
            <161=>high+At(.035f*Sin(.16f*(t-116)),.024f*Sin(.32f*(t-116))),
            _=>Vector2.Lerp(high,heart,BeastStep(t,161,5))
        };
        int pose=t switch
        {
            <16=>1, <24=>2, <54=>(t/3)%2, <64=>1, <76=>3,
            <96=>0, <106=>1, <161=>3+(t/3)%2, <166=>2, <181=>5, _=>0
        };
        NightActor(10,MobKind.Maw,p,pose,t>=24,t is >=12 and <24 or >=54 and <76 or >=96 and <166,
            1.16f,t is >=16 and <=24 or >=161 and <=166?24:0);
        if(t is >=9 and <27)
            BeastRay(200,At(.22f,.16f),exit,12,t-9,7,8,3);
        if(t is >=16 and <=24)
            for(int j=-1;j<=1;j++)
                Fire(p,PI*.5f+j*.48f,13,Crystal,3,spin:.025f*j,bloom:2);
        if(t is >=54 and <64)
            for(int i=0;i<5;i++)
            {
                float a=i*Tau/5+t*.34f;
                Fire(heart+Polar(a,(64-t)*14*scale),a+PI,14,Pellet,9,lifetime:64-t);
            }
        if(t is 64 or 67 or 70)
        {
            int band=(t-64)/3;
            for(int j=0;j<60;j++)
            {
                float a=phase+j*Tau/60+band*.31f;
                Fire(heart,a,29-5*band+(j%2)*1.6f,band==1?Crystal:Small,band==0?3:9,
                    spin:band==0?0:band==1?.013f:-.016f);
            }
        }
        // The forks are angular segments from cloud to floor. Each ground
        // tell is stationary, including the set placed under the visitors.
        for(int j=0;j<5;j++)
        {
            var foot=At(.10f+.80f*((j*3)%5)/4,.56f+.20f*Sin(phase+j*1.8f));
            VioletBolt(300+j*10,t-74-j*5,foot,shortArc:true);
        }
        if(t is >=108 and <161 && t%2==0)
        {
            int side=(t/2)%2==0?-1:1;
            for(int j=1;j<=7;j++)
                Fire(high+At(side*j*.06f,.035f*Sin(j*4+t*.41f)),PI*.5f,1.6f,Pellet,
                    j%3==0?3:9,lifetime:7,bloom:2);
        }
        if(t is >=115 and <159)
        {
            int round=(t-115)/11;
            var team=LockOn(2200+round);
            if(team.IsEmpty)
                VioletBolt(400+round*40,(t-115)%11,At(round%2==0?.27f:.73f,.74f));
            else
                for(int i=0;i<team.Length;i++)
                    VioletBolt(400+round*40+i*10,(t-115)%11,team[i].Position,team[i].Id);
        }
        for(int j=0;j<8;j++)
        {
            var foot=At(.5f+((j%2)*2-1)*(.18f+.07f*((j*3)%4)),.57f+.27f*Sin(j+phase));
            VioletBolt(600+10*j,t-115-j*5,foot);
        }
        if(t is >=120 and <173)
        {
            BeastRay(250,At(.5f,0),heart,t>=158?43:14,t-120,8,41,3);
            if(t%4==0)
                Ring(heart,9,phase+.09f*t,16,Crystal,9,t%8==0?-.045f:.045f);
        }
        if(t==164)Impact(heart,0xa474ff,188);
        if(t is 164 or 168 or 172)
        {
            Ring(heart,41,phase+t*.14f,29-(t-164),t==164?Medium:Rice,t==168?9:3);
        }
        // The final lightning spreads along the floor. A violet pilot line
        // precedes each section, so the gap between the two forks is readable.
        if(t>=157)
            for(int side=-1;side<=1;side+=2)
            {
                var next=heart;
                for(int j=0;j<5;j++)
                {
                    int a=t-157-2*j;
                    var prev=next;
                    next=heart+At(side*(j+1)*.079f,.044f*(j+1)+.036f*(j%2));
                    if(a is <0 or >=12) continue;
                    int key=700+(side+1)*10+j;
                    BeastRay(key,prev,next,7,a,7,4,3);
                    if(j is 2 or 4)
                        BeastRay(key+5,prev,prev+At(side*.082f,-.085f),5,a,7,4,9);
                }
            }
    }

    void VioletBolt(int key,int age,Vector2 foot,int target=-1,bool shortArc=false)
    {
        if(age is <0 or >=11)return;
        Mark(foot,6-age,3);
        var head=new Vector2(foot.X,shortArc?foot.Y-118*scale:0);
        var tip=head;
        for(int j=1;j<=5;j++)
        {
            float wobble=Sin(key+phase+j*2.5f)*(shortArc?9:25)*scale;
            var next=j==5?foot:Vector2.Lerp(head,foot,j*.2f)+new Vector2(wobble,0);
            BeastRay(key+j,tip,next,shortArc?4:7,age,6,4,3,target);
            if(j==3 && age>=6 && !shortArc)
                BeastRay(key+6,next,next+new Vector2(wobble*2,47*scale),3,age-6,0,4,9,target);
            tip=next;
        }
        if(age==6)
            for(int j=0;j<7;j++)
                Fire(foot,phase+j*Tau/7,shortArc?6:10,Small,j%2==0?3:9,lifetime:shortArc?8:15);
    }

    // 02:54–03:13. The on-screen cut from husk to possessed moth becomes
    // a short transfer. Its dust stays in the sky after the moth banks away.
    void RedSwarm(int t)
    {
        var shell=At(.23f,.58f);
        var host=At(.48f,.36f);
        if(t<=34)
        {
            NightActor(20,MobKind.Scorpion,shell,t<14?0:1,charging:t<14,target:false);
            if(t<13)
                for(int j=-1;j<=1;j++)
                {
                    var a=shell+new Vector2(0,j*11*scale);
                    var b=host;
                    Fire(a,-.8f,0,j==0?Butterfly:Pellet,0,lifetime:9,
                        path:n=>Vector2.Lerp(a,b,n/9f)-At(0,.095f*Sin(PI*n/9f)));
                }
        }
        Vector2 apex=At(.54f,.18f);
        Vector2 ground=At(.38f,.63f);
        var p=t switch
        {
            <21=>host,
            <46=>Vector2.Lerp(host,apex,BeastStep(t,21,25))+At(.18f*Sin(Tau*(t-21)/25),0),
            <86=>apex+At(.15f*Sin(Tau*(t-46)/40),.065f*Sin(PI*(t-46)/40)),
            <113=>Vector2.Lerp(apex,At(.78f,.50f),BeastStep(t,86,27))+At(-.09f*Sin(PI*(t-86)/27),0),
            <146=>Vector2.Lerp(At(.78f,.50f),At(.26f,.30f),BeastStep(t,113,33))-At(0,.15f*Sin(PI*(t-113)/33)),
            _=>Vector2.Lerp(At(.26f,.30f),ground,BeastStep(t,146,19))
        };
        int flap=(t/2)%4;
        int pose=t switch
        {
            <15=>4+flap%2, >=165=>6, >=146=>3, >=99 and <116=>3,
            _=>flap==3?1:flap
        };
        NightActor(21,MobKind.Moth,p,pose,t is >=113 and <146,t is >=9 and <162,
            1.12f,t is >=99 and <116 or >=151 and <165?17:0);
        if(t==15)Impact(host,0xff2961,99);
        if(t is >=15 and <93)
        {
            for(int i=-1;i<=1;i+=2)
                for(int j=0;j<2;j++)
                {
                    float a=-PI*.5f+i*(.53f+.37f*j+.36f*Sin(.69f*t));
                    Fire(p+new Vector2(i*29*scale,0),a,10+j*4,j==0?Pellet:Scale,j==0?7:0,
                        spin:i*.025f,lifetime:19);
                }
        }
        // Wing flashes toss two fans aloft before the ceiling begins to rain.
        if(t is 43 or 49 or 55)
            for(int side=-1;side<=1;side+=2)
                Fan(p+new Vector2(side*36*scale,0),6,-PI*.5f+side*.78f,.15f,17,Needle,7);
        // Reverse the wake of the bank: scales gather behind each wing,
        // then uncurl in opposite directions as the red rain continues.
        if(t is >=108 and <=144 && t%6==0)
            for(int side=-1;side<=1;side+=2)
                for(int j=0;j<5;j++)
                {
                    int turn=side;
                    float angle=Tau*j/5+.09f*t;
                    var center=p+new Vector2(turn*43*scale,0);
                    Vector2 Drift(int age)
                    {
                        int live=Math.Max(0,age-5);
                        return center+new Vector2(turn*7,10)*live*scale+
                            Polar(angle+turn*(.24f*age),scale*(16+2.4f*live));
                    }
                    Fire(Drift(0),angle,0,Scale,side==1?7:0,bloom:5,lifetime:24,path:Drift);
                }
        if(t is >=72 and <=164)
        {
            // Fixed cadence and wind drift. Paired needles travel along a
            // shared line and land at a fixed point, never retarget in flight.
            int beat=t-72;
            int age=beat%3==0?0:8;
            if(beat%3!=1 && beat>=age && (beat-age)/3<29)
            {
                int row=(beat-age)/3;
                for(int i=0;i<6;i++)
                {
                    float x=(i+.5f+.41f*Sin(phase+row*2.4f+i))/6;
                    float tilt=.18f*Sin(.31f*row+phase)+.22f*(x-.5f);
                    var start=At(x-tilt,.06f+.035f*Cos(row+2*i));
                    var end=At(x,.58f+.35f*(.5f+.5f*Sin(row*3.4f+i*1.8f)));
                    var stride=(end-start)/9;
                    if(age==0)
                    {
                        float angle=Atan2(stride.Y,stride.X);
                        for(int k=0;k<4;k++)
                            Fire(start-stride*(.14f*k),angle,stride.Length()/scale,Needle,k==0?7:0,
                                lifetime:9,size:k==0?2:0);
                    }
                    if(age==8)
                        for(int k=0;k<5;k++)
                            Fire(end,phase+Tau*k/5,6,Pellet,0,lifetime:5);
                }
            }
        }
    }
}
