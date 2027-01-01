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

    // Hit discs are in device pixels. Thin the auxiliary rows on small
    // screens, and fill a second layer on high resolution work areas.
    bool TightField=>width<900 || height<560;
    bool WideField=>width>=1500 && height>=850;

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
        if(t>=190){ SwordQuakes(t); return; }
        var den=At(.50f,.20f);
        if(t<24)
        {
            float hop=BeastStep(t,6,7);
            var crouch=At(.22f,.44f);
            var p=t<6 ? Vector2.Lerp(new(-121*scale,crouch.Y),crouch,t/6f)
                : Vector2.Lerp(crouch,den,hop)-At(0,.17f*Sin(PI*hop));
            NightActor(0,MobKind.WolfPack,p,t<6?2+t%2:t<13?4:t<17?1:5,charging:t>=17);
            if(t==13)Impact(p,0xff8640,144);
            if(t==20)Ring(p,23,phase,13,Flame,8,.037f);
            // The landing scatters the first embers. The three heads
            // answer from their separate muzzles, one breath each.
            if(t is 10 or 13 or 16 or 19)
            {
                var mouth=p+new Vector2(t==13?0:t==16?54:31,t==10?-32:t==16?-14:12)*scale;
                for(int j=-12;j<=12;j+=TightField?2:1)
                {
                    float a=Down+j*.116f+(t-13)*.021f;
                    Fire(mouth,a,j%3==0?17:13,j%3==0?Flame:Scale,j%3==0?4:0,
                        spin:j<0?.006f:-.006f,lifetime:54);
                }
            }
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
                        // Each sprint peels a fan off either shoulder.
                        // Resting hounds do not fire over the running one.
                        if(a is 1 or 4 or 7)
                            for(int side=-1;side<=1;side+=2)
                                for(int k=-4;k<=4;k+=TightField?2:1)
                                    Fire(p,Atan2(u.Y,u.X)+side*(1.46f+k*.16f),12+Abs(k)*1.9f,
                                        k==0?Flame:Rice,k==0?4:8,spin:side*.009f,lifetime:51);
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
        int frame=t<111?2+t%2:t<146?(t/7)%2==0?5:6:t<150?1:t<170?4:t<176?6:1;
        NightActor(4,MobKind.WolfPack,hound,frame,t<146?(t/7)%2==0:hit.Position.X<hub.X,
            t<110 || t is >=150 and <183,1.15f,t is >=170 and <=175?26:0);
        if(t<110)
        {
            for(int j=0;j<3;j++)
            {
                float a=Tau*j/3+.39f*(t-96);
                Fire(hound+Polar(a,54*scale),a+.75f,21,Flame,j==2?4:8,spin:.044f,size:4);
                for(int k=-1;k<=1;k++)
                    Fire(hound+Polar(a,52*scale),a+.33f*k+1.47f,12+2*k,
                        k==0?Flame:Scale,k==0?4:0,spin:.024f,lifetime:46);
            }
        }
        for(int cut=0;cut<2;cut++)
        {
            int a=t-113-cut*13;
            if(a<0 || a>=18)continue;
            var v=At(cut==0?.39f:-.39f,.34f);
            var tip=hub+v;
            BeastRay(120+cut,hub-v,tip,15,a,7,8,8);
            // The glowing score of each cleave throws perpendicular
            // tongues. A skipped tooth remains open through all three rows.
            if(a is 8 or 14 || (a==11 && !TightField))
                for(int j=-18;j<=18;j++)
                {
                    if((j+35)%7==cut || TightField && (j&1)!=0)continue;
                    var q=hub+v*(j/18f);
                    for(int side=-1;side<=1;side+=2)
                        Fire(q,Atan2(v.Y,v.X)+Down*side,a==8?14:10,
                            a==8?Flame:Rice,a==8?4:8,spin:side*.005f,lifetime:45);
                }
        }
        if(t>=161)
        {
            Mark(hit.Position,175-t,4);
            BeastRay(124,sky with { Y=0 },hit.Position,38,t-161,14,12,8,hit.Id);
        }
        if(t is 150 or 154 or 158)
            for(int j=-8;j<=8;j++)
                Fire(hound,Down+j*.19f+t*.014f-2.2f,13,Scale,0,lifetime:45);
        if(t==175)Impact(hit.Position,0xff7924,159);
        if(t is 175 or 179 or 184)
        {
            Ring(hit.Position,52,phase+t*.17f,t==175?25:17,t==179?Rice:Flame,t==175?4:8,t==179?.021f:0);
            if(!TightField)Ring(hit.Position,26,phase+t*.17f+.06f,11,Scale,0,-.014f);
        }
    }

    // Seven Nightlords 00:55–01:09. Backstep, bite down on the hilt,
    // dig in and lever the floor up three times, then bound through the ash.
    // The edge of a slab (not its airborne debris) is the damaging surface.
    static readonly int[] embedAt=[218,251,284], pryAt=[240,270,302];
    const float WolfSize=1.28f;
    internal string WolfStatus=>LocalBeat switch {
        <218=>"后撤 · 扬剑", <240=>"插剑蓄力 · 一", <251=>"掀地 · 一",
        <270=>"插剑蓄力 · 二", <284=>"掀地 · 二", <302=>"插剑蓄力 · 三",
        <316=>"掀地 · 三", <329=>"穿烟追斩", _=>NightBroken?"破势 · 等待反击":"收剑"
    };
    int wolfFace;
    readonly Target[] wolfLocks=new Target[4];
    int WolfSide(int i)=>i==0?wolfFace:-wolfFace;
    Vector2 SwordFoot(int i)=>At(.50f+wolfFace*(i==0?-.058f:i==1?.058f:.025f),i==2?.34f:.39f);
    internal (Vector2 Tip,int Age,int Remaining) WolfGround
    {
        get
        {
            int i=LocalBeat<244?0:LocalBeat<276?1:2;
            return (SwordFoot(i),LocalBeat-embedAt[i],pryAt[i]-LocalBeat);
        }
    }
    // The cel uses the same 38,16 anchor for BOTH low jaw poses.
    Vector2 WolfStance(int i)=>SwordFoot(i)-new Vector2(38*WolfSide(i),16)*(scale*2*WolfSize);

    void SwordQuakes(int t)
    {
        if(t==190)wolfFace=beastQuarry[3].Position.X<width*.5f?1:-1;
        int i=t<244?0:t<276?1:2;
        int side=WolfSide(i), start=i==0?190:i==1?244:276;
        int dig=t-embedAt[i], pull=t-pryAt[i];
        var before=i==0?beastQuarry[3].Position:WolfStance(i-1);
        float hop=BeastStep(t,start,i==0?13:i==1?5:6);
        var pos=Vector2.Lerp(before,WolfStance(i),hop)-At(0,(i==0?.16f:.06f)*Sin(PI*hop));
        int pose=hop<1?4:dig< -10?7:dig< -3?8:dig<0?9:pull< -4?10:pull<0?11:pull<2?12:pull<7?13:14;
        bool left=side<0;
        if(t>=316)
        {
            if(t==316)
            {
                var team=LockOn(2150);
                var aim=team.IsEmpty?new Target(-1,At(.5f,.66f)):team[0];
                wolfLocks[3]=new(aim.Id,Vector2.Clamp(aim.Position,At(.18f,.34f),At(.82f,.83f)));
            }
            var lockOn=wolfLocks[3];
            var p=lockOn.Position;
            left=p.X<pos.X;
            var blade=new Vector2(left?-1:1,0.24f)*(Math.Min(width*.18f,235*scale));
            float spring=BeastStep(t,317,12);
            pos=Vector2.Lerp(pos,p-blade*.37f,spring)-At(0,.15f*Sin(PI*spring));
            pose=t<321?13:t<327?8:t<329?9:t<332?6:t<338?1:0;
            if(t is >=319 and <335)
            {
                if(t<329)Mark(p,329-t,8);
                BeastRay(2399,p-blade,p+blade,23,t-319,10,6,4,lockOn.Id);
            }
            if(t==329)
            {
                Impact(p,0xffac46,182);
                for(int j=-9;j<=9;j++)
                {
                    if(j%5==0)continue;
                    var point=p+blade*(j/9f);
                    for(int k=-1;k<=1;k+=2)
                        Fire(point,k*Down+.21f,j%2==0?23:16,j%2==0?Flame:Rice,j%2==0?4:8,lifetime:26);
                }
            }
        }
        NightActor(4,MobKind.WolfPack,pos,pose,left,t<316 && dig>=-9 && pull<0,
            WolfSize,t is >=325 and <=329?24:0);
        for(int wave=0;wave<3;wave++)
        {
            int a=t-embedAt[wave], b=t-pryAt[wave];
            if(a< -6 || b>24)continue;
            var root=SwordFoot(wave);
            if(a<4)
                BeastRay(2160+wave,root-new Vector2(15*WolfSide(wave),26)*(scale*2*WolfSize),
                    root,18,a+6,6,4,8);
            if(a==0)
            {
                var team=LockOn(2120+wave);
                wolfLocks[wave]=team.IsEmpty?new Target(-1,At(.50f,.76f)):team[wave%team.Length];
                Impact(root,0xff9e32,96);
            }
            if(a is 0 or 2)
            {
                for(int j=-7;j<=7;j++)
                {
                    if((j%3==0)!=(a==0))continue;
                    Fire(root,-Down+j*.18f,12+Abs(j),j%3==0?CinderRock:Flame,8,
                        gravity:1.8f,lifetime:20);
                }
            }
            if(a<0)continue;
            if(b==0)
            {
                Impact(root,0xffb337,145+wave*24);
                // The backswing cuts a second, smaller spray above the hound.
                for(int j=-15;j<=15;j++)
                {
                    if(j%6==0)continue;
                    Fire(root,-Down+j*.11f,20+wave*2,j%3==0?CinderRock:Flame,
                        j%3==0?8:4,gravity:j%3==0?1.7f:0,lifetime:34);
                }
            }
            HeaveFront(wave,root,b);
        }
    }

    // A fan cracks out from the embedded tip, one row at a time. The
    // second front forks around a broad centre lane. The third closes that
    // lane, spreads the furthest and leaves four smaller diagonal exits.
    void HeaveFront(int i,Vector2 root,int age)
    {
        var aim=wolfLocks[i];
        var v=(aim.Position-root)/At(.71f,.72f);
        float yaw=Math.Clamp(Atan2(v.X,Max(.32f,v.Y)),-.51f,.51f);
        int count=5+i*2;
        int rows=7+i;
        int prep=i==0?14:11;
        for(int row=0;row<rows;row++)
        {
            int k=age-2*row;
            if(k< -prep || k>=8)continue;
            float reach=(row+1.5f)/(rows+.3f);
            float step=(1.08f+.29f*i)/(count+.5f);
            Vector2 Edge(float tooth)
            {
                float a=yaw+tooth*step;
                return root+At(.72f*Sin(a),.71f*Cos(a))*reach;
            }
            for(int j=-count;j<=count;j++)
            {
                int tooth=Math.Abs(j);
                if(i==0?tooth==3:i==1?tooth<=1 || tooth==5:tooth is 2 or 6)continue;
                var p=Edge(j-.48f);
                var q=Edge(j+.48f);
                BeastRay(2400+200*i+row*20+j+count,p,q,15+3*i,k+prep,prep,5,8,aim.Id);
                if(k!=1 || TightField && (j+row)%2!=0)continue;
                var center=(p+q)*.5f;
                if((j+row)%2==0 || WideField)
                {
                    float offset=((j+row)%2==0?0:.29f)*(j>=0?1:-1);
                    Fire(center,-Down+j*.105f+offset,22+(row*3+tooth)%10,CinderRock,8,
                        gravity:offset==0?1.84f:1.36f,bloom:1,lifetime:40);
                }
                if(i==2 || (j+row)%2!=0)
                    Fire(center,Atan2(center.Y-root.Y,center.X-root.X),16+row,j%2==0?Flame:Rice,
                        j%2==0?4:8,lifetime:28);
            }
        }
    }

    // 02:28–02:53. The cold moth first sends pairs of blue comets over
    // the raised pincers. Each slam opens a fault towards a snapshot of
    // one guest, then detonates it again, outwards from the centre line.
    const int Transfer=180;
    void RedCarapace(int t,Vector2 shell,Vector2 host)
    {
        var first=At(.29f,.40f);
        var second=At(.71f,.35f);
        var from=t<61?new Vector2(-140*scale,first.Y):t<106?first:second;
        var to=t<61?first:t<106?second:shell;
        int step=t<61?t:t<106?t-61:t-106;
        int stomp=t<61?46:t<106?92:137;
        int age=t-stomp;
        var p=Vector2.Lerp(from,to,BeastStep(step,0,13));
        bool rushing=step<13 && t>=61;
        bool raised=age is >=-13 and <0;
        int pose=step<13?2+(step/2)%2:age switch
        {
            < -13=>4, < -9=>5, < -2=>6, <0=>5, <8=>7,
            _ when t<152=>4, _=>8
        };
        NightActor(20,MobKind.Scorpion,p,pose,t is >=74 and <119,raised,1.42f,
            rushing?24:0,target:t<152);

        for(int i=0;i<2;i++)
        {
            int a=t-(61+i*45);
            if(a is < -7 or >=13)continue;
            var origin=i==0?first:second;
            var goal=i==0?second:shell;
            if(a<0)BeastRay(2010+i,origin,goal,24,a+7,7,1,0);
            // Each stride rips up the ground. The two scuffed rows
            // brighten in place, then spray apart across the path.
            if(a>=0 && a%2==0)
            {
                var d=goal-origin;
                for(int side=-1;side<=1;side+=2)
                    for(int k=-2;k<=2;k++)
                    {
                        float bearing=Atan2(d.Y,d.X)+side*(Down+k*.17f);
                        Fire(p,bearing,0,k==0?Flame:Scale,k==0?7:0,
                            waitAt:5,then:Polar(bearing,15+2*Abs(k)),
                            bloom:4,lifetime:40);
                    }
            }
        }
        ScarletFault(t-46,first,0);
        ScarletFault(t-92,second,1);
        ScarletFault(t-137,shell,2);

        // The blue companion enters from the far edge, banks over each
        // slam, and is already in place to receive the red spirit.
        Vector2 Bank(int n)=>At(.51f+.29f*Cos(Tau*n/90),.186f-.052f*Sin(Tau*n/45));
        var wing=t<20?Vector2.Lerp(At(1,.20f)+new Vector2(103*scale,0),Bank(0),t/20f):
            t<154?Bank(t-20):Vector2.Lerp(Bank(134),host,(t-154)/26f);
        NightActor(21,MobKind.Moth,wing,4+(t/2)%2,t<66 || t>=111 && t<154,size:1.12f);
        if(t is 21 or 67 or 112)
        {
            var team=LockOn(2320+t);
            for(int j=0;j<Math.Max(1,team.Length);j++)
            {
                var target=team.IsEmpty?new Target(-1,At(.52f,.78f)):team[j];
                for(int side=-1;side<=1;side+=2)
                {
                    var root=wing+new Vector2(side*38,-14)*scale;
                    var peak=root+new Vector2(side*(75+j*28),-82+j*17)*scale;
                    var delta=target.Position-peak;
                    var v=delta/14;
                    for(int k=0;k<6;k++)
                    {
                        int delay=k;
                        Vector2 Comet(int n)
                        {
                            float h=BeastStep(n,delay,7);
                            return n<=7+delay?Vector2.Lerp(root,peak,h)-At(0,.04f*Sin(h*PI))
                                : peak+v*(n-delay-7);
                        }
                        Fire(root,0,0,k==0?Crystal:Pellet,k==0?2:1,target:target.Id,
                            waitAt:50,bloom:7+k,lifetime:38+k,path:Comet,keepForPath:true);
                    }
                }
            }
        }
    }

    void ScarletFault(int age,Vector2 p,int hit)
    {
        if(age is < -10 or >35)return;
        if(age==-10)
        {
            var list=LockOn(2330+hit);
            beastQuarry[hit]=list.IsEmpty?new(-1,At(.54f,.89f)):list[hit%list.Length];
        }
        var aim=beastQuarry[hit];
        var delta=aim.Position-p;
        var axis=delta.LengthSquared()>1?Vector2.Normalize(delta):Vector2.UnitY;
        var normal=new Vector2(-axis.Y,axis.X);
        float length=Min(width/Max(.001f,Abs(axis.X))*(axis.X>0?1-p.X/width:p.X/width),
                         height/Max(.001f,Abs(axis.Y))*(axis.Y>0?1-p.Y/height:p.Y/height));
        Mark(aim.Position,-age,0);
        if(age==0)
        {
            Impact(p,0xff1f40,175);
            for(int i=0;i<36;i++)
                Fire(p,phase+i*Tau/36,18+2*(i%3),i%2==0?Flame:Scale,i%2==0?0:7,
                    spin:hit==1?.014f:-.014f,lifetime:36);
        }
        int segments=Math.Clamp((int)Ceiling(length/(59*scale)),5,24);
        Vector2 Knot(int j)=>p+axis*(length*j/segments)
            +normal*(j==0 || j==segments?0:9*Sin(phase+hit*8+j*4)*scale);
        for(int j=0;j<segments;j++)
        {
            int onset=j*11/segments;
            int a=age-onset;
            var u=Knot(j);
            var v=Knot(j+1);
            int key=2040+hit*64+j;
            if(a<8) BeastRay(key,u,v,23,age+10,onset+10,8,0,aim.Id);
            if(a is >=8 and <19)
                BeastRay(key+32,u,v,31,a-8,5,6,7,aim.Id);
            // Cambered banks erupt in sequence rather than firing a
            // second free-standing emitter. Neighbouring rows share gates.
            if(a is not (0 or 13))continue;
            if(a==13 && j%3==0)Impact(u,0xed1740,86);
            if((j+hit)%6==2 || TightField && j%2!=0)continue;
            for(int side=-1;side<=1;side+=2)
            {
                float direction=Atan2(normal.Y,normal.X)+(side<0?PI:0);
                for(int k=-1;k<=1;k++)
                {
                    float bearing=direction+k*.103f+(a==0?-.27f:.11f);
                    Fire((u+v)/2,bearing,(a==0?11:19)+2*k,a==0?Rice:k==0?Flame:Scale,
                        k==0?7:0,spin:side*.008f,size:a==13 && k==0?4:0,lifetime:41);
                }
            }
        }
    }

    // 02:54–03:13. The on-screen cut from husk to possessed moth becomes
    // a short transfer. Its dust stays in the sky after the moth banks away.
    void RedSwarm(int t)
    {
        var shell=At(.23f,.58f);
        var host=At(.48f,.36f);
        if(t<Transfer){RedCarapace(t,shell,host);return;}
        t-=Transfer;
        if(t<=34)
        {
            NightActor(20,MobKind.Scorpion,shell,1,charging:t<11,size:1.42f*(1-BeastStep(t,26,10)),target:false);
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
        // Long ribbons shed from both wings, drifting into each other's
        // gaps. The next row is offset by exactly half a tooth.
        if(t is >=17 and <93 && t%(TightField?6:WideField?3:4)==1)
            for(int side=-1;side<=1;side+=2)
            {
                float flutter=Sin(t*.24f)*.29f;
                var wing=p+new Vector2(side*50*scale,0);
                for(int j=0;j<11;j+=TightField?2:1)
                {
                    float a=Down+side*(.16f*j+flutter+(t/4%2)*.08f);
                    Fire(wing,a,11+j%3*1.5f,j%3==0?Butterfly:Rice,j%3==0?7:0,
                        spin:side*.008f,lifetime:63);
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
        // The dust forming above the field is shed by the flapping wings.
        // Every mote drifts up, then turns into one falling dart. The
        // shared endpoint keeps the handoff exact, including on ultrawide.
        if(t is >=22 and <=78 && t%2==0)
        {
            int row=(t-22)/2;
            int span=72+3*row-t;
            for(int i=0;i<6;i++)
            {
                var origin=p+new Vector2(i<3?-44:44,-11)*scale;
                var cloud=RainLine(row,i).Start;
                float wind=phase+row*2.4f+i;
                Vector2 Dust(int n)
                {
                    float f=n/(float)span;
                    var lift=Sin(PI*f);
                    return Vector2.Lerp(origin,cloud,f)
                        +At(.034f*Sin(wind+Tau*f)*lift,-.085f*lift*lift);
                }
                Fire(origin,0,0,Pellet,7,bloom:span,lifetime:span,path:Dust,keepForPath:true);
            }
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
                    var (start,end)=RainLine(row,i);
                    var stride=(end-start)/9;
                    if(age==0)
                    {
                        float angle=Atan2(stride.Y,stride.X);
                        for(int k=0;k<4;k++)
                            Fire(start-stride*(.14f*k),angle,stride.Length()/scale,Needle,k==0?7:0,
                                lifetime:9,size:k==0?2:0);
                    }
                    if(age==8)
                    {
                        for(int k=0;k<5;k++)
                            Fire(end,phase+Tau*k/5,6,Pellet,0,lifetime:5);
                        // Every second needle leaves a delayed returning
                        // fan. The gaps alternate with the next rain row.
                        if((i+row)%(TightField?3:WideField?1:2)==0)
                            for(int k=-2;k<=2;k+=TightField?2:1)
                                Fire(end,-Down+k*.48f,10,k==0?Butterfly:Rice,
                                    k==0?7:0,spin:k*.018f,bloom:4,lifetime:20);
                    }
                }
            }
        }
    }

    (Vector2 Start,Vector2 End) RainLine(int row,int i)
    {
        float x=(i+.5f+.41f*Sin(phase+row*2.4f+i))/6;
        float tilt=.14f*Sin(.31f*row+phase)+.34f*(x-.5f);
        return (At(x-tilt,.082f+.031f*Cos(row+2*i)),
            At(x,.58f+.35f*(.5f+.5f*Sin(row*3.4f+i*1.8f))));
    }
}
