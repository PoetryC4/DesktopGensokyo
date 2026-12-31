using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // All positions are stage-local. Start each section from scratch so it
    // can play alone or immediately after a different Nightlord.
    Vector2 crownAt, crownFrom, crownTo, crownFlash;
    List<(Vector2 Base,int Planted)>? crownStakes;
    List<(Vector2 At,int Beat,float Axis)>? crownImpacts;

    void NightCrown(WaveKind kind,int t)
    {
        switch(kind)
        {
            case WaveKind.Charger: CrownHorse(t); break;
            case WaveKind.Scales: CrownScales(t); break;
            case WaveKind.Frost: CrownFrost(t); break;
        }
    }

    // Dashes and the Sun Lance commit to ONE runner. The arrow rain and
    // Libra's floor seals use the entire salvo of up to three runners.
    Target CrownFocus(int key,int index)
    {
        var group=LockOn(key);
        return group.Length==0 ? new(-1,At(.50f,.67f)) : group[index%group.Length];
    }

    // Aim once at the beginning of the tell. Continue through the target
    // to the far edge of the arena, then pull up instead of teleporting.
    void CrownCommit(Target target)
    {
        crownFrom=crownAt;
        var v=target.Position-crownFrom;
        if(v.Length()<40*scale) v=At(.50f,.5f)-crownFrom;
        if(v.LengthSquared()<1) v=Vector2.UnitX;
        static float Limit(float x,float d,float size) =>
            Abs(d)<.001f ? float.PositiveInfinity : ((d>0 ? .94f : .06f)*size-x)/d;
        var reach=Min(Limit(crownFrom.X,v.X,width),Limit(crownFrom.Y,v.Y,height));
        if(reach*v.Length()<Min(width,height)*.18f)
        {
            // A runner may be even closer to the edge than our pull-up
            // margin. Bank towards the interior before showing the tell.
            v=At(.50f,.5f)-crownFrom;
            reach=Min(Limit(crownFrom.X,v.X,width),Limit(crownFrom.Y,v.Y,height));
        }
        crownTo=crownFrom+v*reach;
    }

    // A lint-thin line on the ground is only a warning. The moving body,
    // not an instantaneous beam along its whole course, owns the hit box.
    void CrownRush(int age,int tell,int travel,int ink)
    {
        var d=crownTo-crownFrom;
        if(age<tell)
            Beam(crownFrom,Atan2(d.Y,d.X),0,2*scale,age,tell,1,
                length:d.Length(),ink:ink,emitter:11);
        else crownAt=Vector2.Lerp(crownFrom,crownTo,Min(1,(age-tell+1f)/travel));
    }

    // Fulghor: sword points skyward, staggered stakes chase the party.
    // Two broad sweeps feed directly into a gallop, return and plunge.
    void CrownHorse(int t)
    {
        if(t==0)
        {
            crownAt=At(.28f,.32f);
            (crownStakes??=[]).Clear();
        }
        int pose=0;
        bool left=false, light=false;
        float hit=0;
        if(t<38)
        {
            pose=t is >=3 and <18 ? 1 : 0;
            light=t is >=7 and <21;
            if(t>=9)
            {
                var targets=LockOn(2100);
                for(int i=0; i<Max(1,targets.Length); i++)
                {
                    var aim=targets.Length==0 ? new Target(-1,At(.61f,.71f)) : targets[i];
                    for(int j=0;j<11;j++)
                    {
                        int age=t-9-2*j;
                        if(age<0 || age>=9) continue;
                        var end=Vector2.Lerp(crownAt,aim.Position,(j+1)/10f);
                        end.X+=(j%2==0 ? 11 : -11)*scale;
                        float h=scale*(62+j%3*8);
                        Beam(end-new Vector2(0,h),PI/2,0,6*scale,age,4,4,
                            target:aim.Id,length:h,ink:4,emitter:100+16*i+j);
                        if(age==4) Fire(end,PI/2,1,Arrow,5,target:aim.Id,lifetime:4);
                    }
                }
            }
        }
        else if(t<99)
        {
            int lap=t<69 ? 0 : 1;
            int age=t-(lap==0?38:69);
            int wind=lap==0?16:10;
            if(age==0) CrownCommit(CrownFocus(2101+lap,lap));
            left=crownTo.X<crownFrom.X;
            CrownRush(age,wind,11,4);
            light=age<wind+11;
            if(age<wind)
            {
                int a=age%8;
                pose=2+a/2;
                float sign=left?-1:1;
                float bearing=(left?PI:0)+sign*(-1.2f+.34f*a);
                // A double-ended sword, not a stationary ring emitter.
                for(int tip=0;tip<2;tip++)
                {
                    float angle=bearing+tip*PI;
                    Beam(crownAt,angle,.34f*sign,9*scale,a,2,6,length:117*scale,ink:4,emitter:20+tip);
                    if(a>=2)
                        Fire(crownAt+Polar(angle,103*scale),angle,9,Scale,4,sign*.024f,lifetime:33);
                }
            }
            else if(age<wind+11)
            {
                hit=31;
                pose=6+age%2;
                if(age-wind is 2 or 5 or 8) crownStakes!.Add((crownAt,t));
                float back=Atan2(crownFrom.Y-crownTo.Y,crownFrom.X-crownTo.X);
                for(int side=-1;side<=1;side+=2)
                    Fire(crownAt,back+side*1.03f,7,Petal,age%2==0 ? 4 : 5,side*.02f,lifetime:26);
            }
        }
        else if(t<118)
        {
            if(t==99)
            {
                crownFrom=crownAt;
                crownTo=Vector2.Clamp(CrownFocus(2103,2).Position,At(.12f,.18f),At(.88f,.8f));
            }
            left=crownTo.X<crownFrom.X;
            float u=Min(1,(t-99)/13f);
            crownAt=Vector2.Lerp(crownFrom,crownTo,u)-At(0,.18f*Sin(PI*u));
            pose=t<109 ? 1 : 8;
            light=t<=113;
            Mark(crownTo,112-t,4);
            if(t==112)
            {
                Ring(crownTo,28,0,11,Scale,4);
                Ring(crownTo,14,PI/14,7,Large,8);
            }
        }
        else if(t<214)
        {
            if(t==118)
            {
                crownFrom=crownAt;
                crownTo=At(crownAt.X<width*.5f?.77f:.23f,.2f);
            }
            left=crownTo.X>width*.5f;
            pose=t<143?9:10;
            light=t>=125 && t<=192;
            float u=Min(1,(t-118)/29f);
            crownAt=Vector2.Lerp(crownFrom,crownTo,u)-At(0,.12f*Sin(PI*u));
            if(t<147)
            {
                Fire(crownAt,PI*.5f+.36f*Sin(t),4,Petal,4,.021f,lifetime:24);
                if(t%3==0) Fire(crownAt,PI*.5f,2,Pellet,5,lifetime:17);
            }
            else CrownSun(t-147,left);
        }
        else
        {
            if(t==214) CrownCommit(CrownFocus(2105,0));
            left=crownTo.X<crownFrom.X;
            CrownRush(t-214,12,13,4);
            light=t<239;
            pose=t<226 ? 1 : t<239 ? 6+t%2 : 0;
            if(t is >=226 and <239)
            {
                hit=31;
                if(t%3==0) Ring(crownAt,8,t*.13f,7,Scale,4);
            }
        }
        NightActor(0,MobKind.Charger,crownAt,pose,left,light,1,hit);
        CrownLances(t);
    }

    // The two gallops plant three harmless, hollow gold lances each.
    // After impact the Sun Lance ignites them in order of distance from
    // the actual blast, not necessarily the order they were planted.
    void CrownLances(int t)
    {
        for(int i=0;i<crownStakes!.Count;i++)
        {
            var (p,planted)=crownStakes[i];
            float d=Vector2.Distance(p,crownFlash)/At(1,1).Length();
            int ignite=t<191?300:191+(int)Ceiling(36*d);
            if(t>=ignite+6) continue;
            int id=500+i*3;
            var top=p-new Vector2(0,36*scale);
            Beam(top,PI/2,0,7*scale,t-planted,ignite-planted,4,length:36*scale,ink:4,emitter:id);
            for(int s=0;s<2;s++)
                Beam(top,s==0?PI/3:2*PI/3,0,4*scale,t-planted,ignite-planted,4,
                    length:11*scale,ink:4,emitter:id+s+1);
            Mark(p,ignite-t,8);
            if(t!=ignite) continue;
            float a=Atan2(p.Y-crownFlash.Y,p.X-crownFlash.X);
            for(int j=0;j<6;j++)
                Fire(p,a+j*PI/3,11,Star,j%2==0?4:8,lifetime:26);
        }
    }

    void CrownSun(int age,bool left)
    {
        var star=crownAt+new Vector2(left?-58:58,-16)*scale;
        if(age<39)
        {
            // Contracting sparks and four diffraction spikes on the lance.
            float angle=age*.39f;
            for(int i=0;i<3;i++)
            {
                float a=angle+Tau*i/3;
                var start=star+Polar(a,scale*122);
                Fire(start,a+PI,12,Pellet,i==1?5:4,lifetime:10);
            }
            for(int i=0;i<4;i++)
                Beam(star,PI*i/2+.18f,0,3*scale,age,39,1,
                    length:(20+age*1.8f)*scale,ink:4,emitter:30+i);
            if(age==0) Fire(star,0,0,SunOrb,4,bloom:25,lifetime:39);
        }
        if(age<25) return;
        var aim=CrownFocus(2104,0);
        var p=aim.Position;
        int impact=age-44;
        if(impact<0)
        {
            marks.Add(new(new(p.X,p.Y),4,-impact,scale*(34-impact*3)));
            if(age==39) Fire(star,aim.From(star),0,SunOrb,4,target:aim.Id,lifetime:5,
                path:n=>Vector2.Lerp(star,p,n/5f));
            return;
        }
        // One detonation. The inner flash dies quickly; the outer shocks
        // separate into alternating hot and cool lobes with routes between.
        if(impact==0)
        {
            crownFlash=p;
            Impact(p,0xffce39,316);
            Fire(p,0,0,SunOrb,5,size:14,lifetime:7);
            for(int i=0;i<9;i++)
                Fire(p,i*Tau/9,8,SunOrb,4,lifetime:7);
        }
        if(impact is 0 or 4 or 9 or 15)
        {
            for(int i=0;i<12;i++)
            {
                float a=i*Tau/12+impact*.024f;
                Fire(p,a,16-impact*.28f,Large,impact<9 ? 4 : 8,lifetime:42);
                for(int side=-1;side<=1;side+=2)
                    Fire(p,a+side*.095f,14-impact*.27f,Flame,impact<9 ? 8 : 0,
                        side*.006f,lifetime:38);
            }
        }
    }

    // Libra: the staff drops at the crossing, then the radiant walls stay
    // put while new seals form beneath the runners. Each arm has one gate.
    void CrownScales(int t)
    {
        if(t==0) (crownImpacts??=[]).Clear();
        var hub=At(.5f,.49f);
        int pose=t switch
        {
            <12=>0, <32=>1, <41=>2,
            >=77 and <99 or >=140 and <156=>3,
            >=49 and <65 or >=111 and <127 or >=163 and <179=>4,
            _=>0
        };
        var goat=hub-At(0,t<32 ? .14f*Sin(PI*t/32) : .006f*Sin(t*.19f));
        NightActor(0,MobKind.Scales,goat,pose,charging:pose!=0,size:1.08f);
        if(t is >=11 and <30 && t%2==0)
            Ring(goat,8,t*.17f,3,Petal,4,.05f);
        if(t is >=20 and <201)
        {
            int age=t-20;
            for(int i=0;i<4;i++)
            {
                float a=PI*i/2;
                var (end,mid,gap)=CrownGate(i);
                Beam(hub,a,0,10*scale,age,12,166,length:mid-gap,ink:4,emitter:50+i*2);
                Beam(hub+Polar(a,mid+gap),a,0,10*scale,age,12,166,
                    length:end-mid-gap,ink:4,emitter:51+i*2);
                // Bright flecks climbing along the live wall leave the
                // traversable gap completely clear.
                if(t is >=32 and <195 && t%3==0)
                {
                    float f=((t*23+i*13)%100)*.01f;
                    float radius=f<.5f ? 2*f*(mid-gap) : mid+gap+(2*f-1)*(end-mid-gap);
                    Fire(hub+Polar(a,radius),a,0,Star,5,lifetime:4);
                }
            }
        }
        if(t==32)Impact(hub,0xffe672,156);
        if(t==32) Ring(hub,32,PI/32,13,Arrow,4);
        if(t is >=49 and <73) CrownSeals(0,t-49);
        if(t is >=111 and <135) CrownSeals(1,t-111);
        if(t is >=163 and <187) CrownSeals(2,t-163);
        for(int i=crownImpacts!.Count-1;i>=0;i--)
        {
            var (p,beat,axis)=crownImpacts[i];
            Mark(p,beat-t,4);
            if(t!=beat) continue;
            crownImpacts.RemoveAt(i);
            Impact(p,0xffcf4e,50);
            for(int j=0;j<4;j++)
                Fire(p,axis+PI/4+j*PI/2,10,Petal,j%2==0?4:8,
                    j%2==0?.013f:-.013f,lifetime:21);
        }
        // A travelling trio of narrow, parallel bolts punctuates the
        // intervals between floor judgements.
        if(t is >=79 and <=95 or >=140 and <=156)
        {
            int age=t>=140 ? t-140 : t-79;
            var aim=CrownFocus(t>=140?2204:2203,t>=140?1:0);
            float a=aim.From(hub);
            var staff=hub+new Vector2(37,-42)*scale;
            if(age%4==0)
                for(int i=-1;i<=1;i++)
                    Fire(staff+Polar(a+PI/2,i*29*scale),aim.From(staff),20,Arrow,4,
                        target:aim.Id,lifetime:48);
        }
    }

    void CrownSeals(int round,int age)
    {
        var salvo=LockOn(2200+round);
        for(int i=0;i<Max(1,salvo.Length);i++)
        {
            var aim=salvo.Length==0 ? new Target(-1,At(round==1?.76f:.25f,.72f)) : salvo[i];
            var p=aim.Position;
            int key=200+round*100+i*25;
            float r=scale*66;
            // Outer circle, inscribed double triangle and central point.
            // The fine lines do no damage until all three shapes flash.
            if(age<21)
            {
                for(int j=0;j<18;j++)
                {
                    int n=j<12?12:6;
                    float a=Tau*j/n+PI/2;
                    float b=a+(j<12?PI/6:Tau/3);
                    var q=p+Polar(a,r);
                    var d=p+Polar(b,r)-q;
                    Beam(q,Atan2(d.Y,d.X),0,5*scale,age,16,4,
                        target:aim.Id,length:d.Length(),ink:4,emitter:key+j);
                }
                Mark(p,16-age,4);
            }
            if(age==16)
            {
                Fire(p,0,0,SunOrb,4,target:aim.Id,lifetime:4);
                for(int j=0;j<12;j++)
                    Fire(p,j*PI/6,12,Arrow,4,target:aim.Id,lifetime:7);
            }
            if(age==20)
                for(int j=0;j<6;j++)
                    CrownShard(p,j*PI/3+PI/6,aim.Id);
        }
    }

    (float End,float Mid,float Gap) CrownGate(int arm)
    {
        float end=arm%2==0 ? width*.51f : height*.52f;
        return (end,end*(arm<2?.58f:.68f),Min(end*.17f,54*scale));
    }

    // The orange fragments can fly through either gate. Only a collision
    // with a lit segment flowers into four diagonal petals. End the original
    // trajectory exactly on the wall so no shot continues through the split.
    void CrownShard(Vector2 p,float a,int target)
    {
        var hub=At(.5f,.49f);
        var u=Polar(a,1);
        float range=28*10*scale;
        int wall=-1;
        for(int j=0;j<2;j++)
        {
            float n=j==0?u.Y:u.X;
            if(Abs(n)<.001f) continue;
            float len=(j==0?hub.Y-p.Y:hub.X-p.X)/n;
            if(len<=0 || len>=range) continue;
            var q=p+u*len-hub;
            float along=j==0?q.X:q.Y;
            int arm=along<0?j+2:j;
            var (end,mid,gap)=CrownGate(arm);
            if(Abs(along)>end || Abs(Abs(along)-mid)<gap) continue;
            int beat=LocalBeat+(int)Ceiling(len/(10*scale));
            if(beat>=198) continue;
            range=len;
            wall=arm;
        }
        int life=wall<0?28:(int)Ceiling(range/(10*scale));
        Fire(p,a,range/(scale*life),Scale,8,target:target,lifetime:life);
        if(wall>=0) crownImpacts!.Add((p+u*range,LocalBeat+life,wall*PI/2));
    }

    // Caligo: cast under one wing, climb, dive twice, then hover at a
    // distance and send the same curled winds out without a third charge.
    void CrownFrost(int t)
    {
        int pose=0;
        bool left=false, light=false;
        float hit=0,size=1.12f;
        if(t==0) (crownImpacts??=[]).Clear();
        if(t<70)
        {
            if(t==0) crownAt=At(.35f,.36f);
            if(t<32)
            {
                pose=t<8?0:1;
                light=t>=6;
                var target=CrownFocus(2300,0);
                left=target.Position.X<crownAt.X;
                if(t is >=10 and <=27 && t%3==1)
                {
                    var jaw=crownAt+new Vector2(left?-56:56,5)*scale;
                    for(int i=-4;i<=4;i++)
                        Fire(jaw,target.From(jaw)+i*.094f+(t%2)*.047f,9+Abs(i),
                            i%2==0?Crystal:Needle,i%2==0?2:5,waitAt:200,target:target.Id,lifetime:54);
                }
            }
            else
            {
                float u=(t-32)/38f;
                crownAt=Vector2.Lerp(At(.35f,.36f),At(.12f,.14f),u);
                size=1.12f-.39f*u;
                pose=2+(t/3)%3;
                if(t%6==0) Ring(crownAt,8,t*.1f,6,Petal,2,.046f);
            }
        }
        else if(t<162)
        {
            int lap=t<116 ? 0 : 1;
            int age=t-70-lap*46;
            if(age==0) CrownCommit(CrownFocus(2301+lap,lap));
            left=crownTo.X<crownFrom.X;
            float a=Atan2(crownTo.Y-crownFrom.Y,crownTo.X-crownFrom.X);
            CrownRush(age,15,14,2);
            light=age<29;
            if(age<15)
            {
                pose=2+age/5;
                size=.73f+age*.021f;
                if(age is 5 or 11) CrownGale(crownAt,a,lap*2+age/6,7);
            }
            else if(age<29)
            {
                pose=5+age%2;
                hit=34; size=1.20f;
                if(age is 16 or 20 or 24) CrownIce(t,crownAt,age==20?-1:1);
                // Ice chunks break outward from BOTH sides of the wake,
                // perpendicular to the actual, already-committed course.
                for(int side=-1;side<=1;side+=2)
                {
                    float b=a+side*(PI/2+.23f);
                    Fire(crownAt,b,10,Crystal,2,side*.018f,waitAt:200,lifetime:40);
                    Fire(crownAt,b+.11f,6,Needle,5,side*.015f,lifetime:36);
                    if(age%2==1)
                        Fire(crownAt,b-.15f,8,Large,1,side*.011f,lifetime:24);
                }
            }
            else
            {
                // The last beats pull up in an arc. Keep a single mob id;
                // no offscreen jump, no phantom contact during the turn.
                float u=(age-29)/16f;
                crownAt=Vector2.Lerp(crownTo,At(crownTo.X>width*.5f?.88f:.12f,.18f),u);
                pose=2+(age/3)%3;
                size=1.2f-.47f*u;
                if(age>=37) left=crownAt.X>width*.5f;
            }
        }
        else if(t<229)
        {
            if(t==162) crownFrom=crownAt;
            crownAt=Vector2.Lerp(crownFrom,At(.50f,.17f),Min(1,(t-162)/21f));
            size=.73f+.2f*Min(1,(t-162)/21f);
            light=t>=179;
            left=crownFrom.X>width*.5f;
            pose=2+t/3%3;
            if(t is >=181 and <=213 && (t-181)%8==0)
            {
                int n=(t-181)/8;
                float a=CrownFocus(2303+n,n).From(crownAt);
                CrownGale(crownAt,a,n,12);
                CrownIce(t,crownAt,n%2==0?1:-1);
                for(int i=-3;i<=3;i++)
                    Fire(crownAt,a+.12f*i,10,Crystal,2,waitAt:200,lifetime:53);
            }
        }
        else
        {
            float u=Min(1,(t-229)/26f);
            crownAt=Vector2.Lerp(At(.50f,.17f),At(.57f,.48f),u*u);
            left=true;
            pose=u<1?2+t/4%3:0;
            size=.93f+.19f*u;
            Mark(At(.57f,.48f),255-t,2);
            if(t==255)
            {
                Impact(crownAt,0x74dbff,166);
                Ring(crownAt,40,PI/40,11,Scale,2);
                Ring(crownAt,20,0,7,Large,1);
            }
        }
        NightActor(0,MobKind.Frost,crownAt,pose,left,light,size,hit);
        for(int i=crownImpacts!.Count-1;i>=0;i--)
        {
            var (p,beat,tilt)=crownImpacts[i];
            Mark(p,beat-t,2);
            if(beat!=t) continue;
            crownImpacts.RemoveAt(i);
            Impact(p,0x75eaff,58);
            // The parent has just touched the bottom with its lower facet.
            // Split around the reflected normal, leaving the middle open.
            for(int j=-3;j<=3;j+=2)
                Fire(p,-PI/2+tilt+.22f*j,Abs(j)>1?13:16,IceChunk,Abs(j)>1?1:2,
                    gravity:.18f,size:-1,lifetime:Math.Min(49,284-t));
            Fire(p,0,0,Crystal,5,waitAt:200,lifetime:3);
        }
    }

    void CrownIce(int t,Vector2 start,int side)
    {
        int radius=Math.Max(13,(int)Round(19*scale));
        float y=height-radius;
        float x=Math.Clamp(start.X+side*120*scale,radius,width-radius);
        var bottom=new Vector2(x,y);
        var v=bottom-start;
        int beats=Math.Clamp((int)Ceiling(v.Y/(22*scale)),7,39);
        Vector2 Fall(int n)
        {
            float u=n/(float)beats;
            return start+new Vector2(v.X*u,v.Y*u*(.36f+.64f*u));
        }
        Fire(start,0,0,IceChunk,1,size:radius-8,bloom:3,lifetime:beats,path:Fall);
        crownImpacts!.Add((bottom,t+beats,Math.Clamp(v.X/Max(1,v.Y)*.3f,-.16f,.16f)));
    }

    // A star draws a curl of five small blades. Its moving centre drifts
    // downrange while the curl opens; the solver samples this exact path.
    void CrownGale(Vector2 root,float axis,int wave,float speed)
    {
        for(int j=-2;j<=2;j++)
        {
            float a=axis+j*.26f;
            int sign=(j+wave)%2==0 ? 1 : -1;
            var origin=root+Polar(axis+PI/2,j*28*scale);
            var drift=Polar(a,speed*scale);
            Fire(origin,a,speed,Star,5,lifetime:43);
            for(int i=0;i<5;i++)
            {
                float phi=axis+i*.39f*sign;
                float radius=(15+i*4)*scale;
                Vector2 Curve(int n)=>origin+drift*n+Polar(phi+sign*n*.25f,radius*(1+n*.014f));
                Fire(Curve(0),a,0,i==4?Petal:Needle,i%2==0 ? 2 : 1,
                    lifetime:43,path:Curve,keepForPath:true);
            }
        }
    }
}
