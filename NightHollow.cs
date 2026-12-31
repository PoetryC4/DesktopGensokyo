using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // The hit discs stay pixel-sized. Vary the number of lanes as a
    // desktop narrows or widens, keeping the attack times unchanged.
    int HollowCount(int standard)
    {
        float measure=Math.Clamp(Min(width/1152f,height/660f),.56f,1);
        float wide=Math.Clamp(width/1450f,1,1.85f);
        return (int)Round(standard*measure*wide);
    }

    Target[] hollowMarks=[];
    Vector2 hollowPivot;

    void NightHollow(WaveKind kind,int t)
    {
        if(t==0) { hollowMarks=[]; hollowPivot=At(.5f,.63f); }
        if(kind==WaveKind.Dregs)
        {
            if(t<DregIntro)DregDescent(t);
            else if(t<DregIntro+185)DregSlam(t-DregIntro);
            else DregReap(t);
        }
        else if(t<200)HarmoniaAscension(t);
        else HarmonyFlight(t-200);
    }

    // Targets are snapshots. Neither a delayed eruption nor the second half
    // of an aerial slash follows someone who has already dodged the tell.
    void HollowLock(int t)
    {
        hollowMarks=LockOn(75000+t).ToArray();
        if(hollowMarks.Length==0) hollowMarks=[new(-1,At(.5f,.67f))];
    }

    static Vector2 HollowLeg(Vector2 start,Vector2 end,int t,int from,int to)
        => Vector2.Lerp(start,end,Math.Clamp((t-from)/(float)(to-from),0,1));

    // 09:42–10:05 in the Hollow recording. Five silver spear bearers
    // answer the pink leader. They leave a scar, then take to the sky
    // again. The pink leader remains the only target for return fire.
    Vector2[] sisterCuts=[];
    void HarmoniaAscension(int t)
    {
        if(t==0)sisterCuts=new Vector2[5];
        var start=At(.5f,.39f);
        var rise=At(.5f,.23f);
        var leader=t<12?HollowLeg(At(.37f,-.18f),start,t,0,11):t<48?HollowLeg(start,rise,t,12,45):
            t<178?rise:HollowLeg(rise,At(.38f,.61f),t,182,199);
        int pose=t<12?0:t<26?1:t is >=134 and <155?6:t/4%2==0?2:8;
        NightActor(0,MobKind.Harmony,leader,pose,charging:t<20 || t is >=134 and <156,size:1.12f);

        if(t is >=6 and <14)
        {
            for(int j=0;j<5;j++)
            {
                float a=t*.48f+j*Tau/5;
                var q=leader+Polar(a,118*scale);
                Fire(q,a+PI,12,Petal,j%2==0?4:7,bloom:2,lifetime:10);
            }
        }
        if(t==14)Impact(leader,0xffcbe3,174);
        int petals=4*HollowCount(14);
        if(t is 14 or 20 or 26)
            for(int j=0;j<petals;j++)
            {
                if(j%(petals/4)<2)continue;
                Fire(leader,j*Tau/petals+t*.018f,18-(t-14)*.5f,j%2==0?Star:Petal,
                    j%2==0?4:7,spin:t==20?-.019f:.012f,bloom:2,lifetime:64);
            }

        // Launch in an outside-in sequence. Assign each clone a distinct
        // emitter and retain its one aim until the last ground flash.
        for(int i=0;i<5;i++)HarmoniaSister(i,t);
        if(t is >=49 and <=134 && (t-49)%3==0)
        {
            int row=(t-49)/3;
            int lanes=HollowCount(7);
            for(int j=-lanes;j<=lanes;j++)
            {
                if((j+2*lanes+row/2)%lanes<2)continue;
                float a=Down+j*1.2f/lanes+Sin(row*.4f)*.19f;
                Fire(leader+Polar(a,68*scale),a,12+(j&1)*4,j%3==0?Petal:Rice,
                    (j&1)==0?7:4,spin:(row&1)==0?.009f:-.009f,bloom:3,lifetime:56);
            }
        }
        if(t>=129)
        {
            // Two falling fronts. The second row drops blades into some
            // of the first row's open lanes. All portals appear in advance.
            int n=Math.Clamp((int)Round(width/(116*scale)),7,22);
            for(int row=0;row<2;row++)
            for(int j=0;j<n;j++)
            {
                if((j+2*row)%5==1)continue;
                float x=(j+.5f+(row==0?-.14f:.14f))/n;
                int fall=149+row*17+(int)Round(9*Abs(x-.5f));
                HarmoniaArms(t-fall,At(x,.31f+.03f*(j%2)),j+row*24,(j+row)%4);
            }
        }
    }

    void HarmoniaSister(int i,int t)
    {
        int order=i<3?2*i:2*(4-i)+1;
        int id=10+i;
        bool left=i>=3;
        var rank=At(.5f+(i-2)*.19f,.48f-.03f*Abs(i-2));
        var sky=At(.5f+(i-2)*.204f,i==2?.39f:.19f+.045f*Abs(i-2));
        int age=t-60-14*order;
        if(t<18+order*2)return;
        if(t<53)
        {
            var at=HollowLeg(HollowLeg(At(.5f,.39f),At(.5f,.23f),t,12,45),rank,t,18+order*2,34);
            at=HollowLeg(at,sky,t,43,52);
            NightActor(id,MobKind.Harmony,at,t<35?0:9,left,t is >=37 and <43,.90f,target:false);
            if(t==40)
                for(int j=-2;j<=2;j++)
                    Fire(at,-Down+.05f*j,12+Abs(j)*3,Needle,4,bloom:3,lifetime:15);
            return;
        }
        if(age< -7)
        {
            NightActor(id,MobKind.Harmony,sky,9,left,size:.87f,target:false);
            return;
        }
        if(age==-7)
        {
            var group=LockOn(78000+i);
            var aim=group.IsEmpty?At(.50f,.8f):group[order%group.Length].Position;
            var delta=aim-sky;
            if(delta.Length()<34*scale)delta=At(.5f,.80f)-sky;
            var u=Vector2.Normalize(delta);
            // Follow through the visitor, even when the lock was made
            // close to the top edge and this particular pass points up.
            static float Edge(float at,float v,float span)=>Abs(v)<.0001f?float.PositiveInfinity:
                (v<0?-at:span-at)/v;
            float run=Min(Edge(sky.X,u.X,width),Edge(sky.Y,u.Y,height));
            sisterCuts[i]=sky+u*(run+52*scale);
        }
        if(age<=23)
        {
            var delta=sisterCuts[i]-sky;
            left=delta.X<0;
            float a=Atan2(delta.Y,delta.X);
            if(age<=8)
            {
                var p=HollowLeg(sky,sisterCuts[i],age,0,8);
                int cel=age<0?10:Abs(delta.Y)>Abs(delta.X)?delta.Y>0?12:13:11;
                NightActor(id,MobKind.Harmony,p,cel,left,age<0,1,age>=0?22:0,target:false);
                if(age>=0)
                {
                    for(int j=-1;j<=1;j+=2)
                        Fire(p,a+j*Down,7,Scale,5,spin:j*.026f,bloom:2,lifetime:26);
                }
            }
            // The telegraph carries through the swipe. Delayed white-hot
            // teeth break the ground starting at the end closest to the sky.
            if(age<19)
                Beam(sky,a,0,7*scale,age+7,19,6,length:delta.Length(),ink:4,emitter:610+i);
            if(age is >=12 and <=18)
            {
                var cut=sky+delta*((age-11)/8f);
                if(age%2==0)Impact(cut,0xffdf71,67);
                for(int j=-2;j<=2;j++)
                    Fire(cut,-Down+.19f*j,21-2*Abs(j),j==0?Arrow:Needle,j==0?5:4,
                        gravity:1.82f,lifetime:18);
            }
        }
        // After rushing offscreen the sisters regroup behind the portals.
        // No contact damage is carried across this discontinuity.
        if(t is >=131 and <=184)
        {
            var p=HollowLeg(new(sky.X,-height*.08f),new(sky.X,height*(i==2?.39f:.16f)),t,131,141);
            p=HollowLeg(p,At(.50f,.23f),t,176,184);
            NightActor(id,MobKind.Harmony,p,9,i>2,size:.74f,target:false);
        }
    }

    void HarmoniaArms(int age,Vector2 gate,int i,int weapon)
    {
        if(age< -14 || age>17)return;
        int id=30+i;
        var foot=new Vector2(gate.X,height*.92f);
        if(age<9)
            NightActor(id,MobKind.Harmony,gate,age< -10?14:15+(age+10)%2,size:.95f,target:false);
        float u=Math.Clamp(age/7f,0,1);
        var tip=Vector2.Lerp(gate,foot,u*u);
        // Show the complete potential lane first. Once a weapon starts
        // falling only the space behind its tip can deal damage.
        if(age>=-10 && age<12)
            Beam(gate,Down,0,6*scale,age+10,10,11,
                length:(age<0?foot:tip).Y-gate.Y,ink:4,emitter:680+i);
        if(age>=-5 && age<=12)
        {
            // The tip and the glint arrive at the same floor point. Each
            // giant weapon has its own sprite, independent of the beam.
            float size=1.03f;
            var center=tip-new Vector2(0,92*size*scale);
            NightActor(id+60,MobKind.Harmony,center,17+weapon,size:size,target:false);
        }
        if(age!=7)return;
        Impact(foot,0xffe284,117);
        for(int k=-4;k<=4;k++)
            if(k!=0)
                Fire(foot,-Down+.27f*k,17+Abs(k)*2,Abs(k)%2==0?Scale:Small,k<0?4:5,
                    spin:k<0?-.009f:.009f,bloom:1,lifetime:37);
    }

    // Weapon-Bequeathed Harmonia. The gold volleys and pink aerial melee are
    // two excerpts of the normal DLC battle, joined on the wing unfurl.
    void HarmonyFlight(int t)
    {
        if(t is 26 or 49 or 99 or 159 or 212 or 242) HollowLock(t);
        if(t is 99 or 159 or 212)
            hollowPivot=Vector2.Clamp(hollowMarks[0].Position,At(.21f,.42f),At(.79f,.77f));

        Vector2 p=HarmoniaPosition(t);
        int pose=t switch
        {
            <5=>8, <15=>1, >=27 and <36 or >=50 and <59=>3,
            >=100 and <106 or >=118 and <131 or >=161 and <169 or >=211 and <218=>6,
            >=106 and <111 or >=218 and <224=>5,
            >=111 and <118 or >=224 and <232=>7,
            >=169 and <178 or >=187 and <197 or >=200 and <208=>4,
            _=>t/4%2==0?2:8
        };
        bool left=t is >=90 and <147 or >=182 and <197 || t is >=212 and <242 && hollowPivot.X<width*.5f;
        bool thrust=t is >=106 and <=111 or >=169 and <177 or >=189 and <196 or >=201 and <208 or >=218 and <225;
        NightActor(0,MobKind.Harmony,p,pose,left,pose is 6 or 3,size:1.04f,hit:thrust?22:0);

        if(t==5 || t==150)
            for(int i=0;i<18;i++)
                Fire(p,Tau*i/18,6+i%3,i%3==0?Star:Petal,t==5?4:7,.035f,bloom:3,lifetime:18);

        // The outer silk shears cross behind the two aimed cuts. A
        // staggered comb leaves routes to either side of each spear mark.
        if(t is >=10 and <=70 && (t-10)%4==0)
        {
            int row=(t-10)/4;
            int n=HollowCount(12);
            for(int j=-n;j<=n;j++)
            {
                if((j+30+row)%6<2)continue;
                float a=Down+j*1.37f/n-.39f;
                Fire(p+Polar(a,62*scale),a,14+Abs(j)%3,Petal,row%2==0?7:5,
                    spin:(row%2==0?1:-1)*.012f,bloom:2,lifetime:53);
            }
        }

        // 10:30.6 and 10:32.9. Two crossing cuts touch down successively.
        if(t is >=26 and <42 or >=49 and <65)
        {
            int a=t<42?t-26:t-49, side=t<42?1:-1;
            for(int i=0;i<hollowMarks.Length;i++)
            {
                var aim=hollowMarks[i];
                var dir=Polar(Down+.59f*side,1);
                Mark(aim.Position,9-a,4);
                Beam(aim.Position-dir*(293*scale),Down+.59f*side,0,14*scale,a,9,6,
                    target:aim.Id,length:365*scale,ink:5,emitter:100+i);
                // Luminous teeth run forward along the floor in the wake of the blade.
                if(a is >=9 and <15)
                {
                    Vector2 q=aim.Position+dir*((a-9)*39*scale);
                    for(int j=-1;j<=1;j++)
                        Fire(q,-Down+.39f*j,19-Abs(j)*4,Knife,j==0?5:4,gravity:1.45f,target:aim.Id,lifetime:13);
                }
            }
        }

        // 10:35.5. Oblique rain sweeps across the arena. Leave a moving
        // opening between bundles instead of drawing one solid curtain.
        if(t is >=74 and <=107 && (t-74)%2==0)
        {
            int row=(t-74)/2;
            int n=HollowCount(17);
            for(int j=0;j<n;j++)
            {
                if((j+9-row%10)%9 is 0 or 1) continue;
                // Each bundle peels off a wing as the leader crosses the field.
                float k=(j+.5f)/n-.5f;
                var at=p+new Vector2(k*202,-56+Abs(k)*76)*scale;
                float tilt=.51f+k*1.45f-.52f*Sin(row*.22f);
                Fire(at,Down+tilt,29+j%4*2,j%3==1?Needle:Knife,(j+row)%3==0?4:5,bloom:3,lifetime:39);
            }
        }
        if(t is >=100 and <=112 or >=212 and <=225)
        {
            int impact=t<=112?111:224, ink=t<=112?4:7;
            if(t==impact)Impact(hollowPivot,ink==7?0xff84bb:0xffd56a,114);
            Mark(hollowPivot,impact-t,ink);
            if(t==impact)
                for(int i=-7;i<=7;i++)
                {
                    var q=hollowPivot+new Vector2(23*i,8*Abs(i))*scale;
                    Fire(q,-Down+.07f*i,30-2*Abs(i),i%2==0?Knife:Needle,ink,gravity:1.2f,lifetime:17);
                }
        }
        // 10:40. The overhead flare condenses into a crown of light,
        // descends on the locked point, then spills past it in two waves.
        if(t is >=118 and <=135)
        {
            int age=t-118;
            for(int i=-3;i<=3;i++)
            {
                float a=Down+.24f*i;
                var start=hollowPivot-Polar(a,369*scale);
                Beam(start,a,0,(i==0?23:8)*scale,age,12,6,length:396*scale,
                    ink:i%2==0?4:5,emitter:130+i);
            }
            if(t==130)Impact(hollowPivot,0xffec99,167);
            if(t is 130 or 134)
                for(int i=0;i<60;i++)
                    if(i%15>1) Fire(hollowPivot,Tau*(i+(t-130)*.5f)/60,t==130?18:13,
                        t==130?Scale:Rice,t==130?5:4,bloom:1,lifetime:41);
        }

        // 10:53. Coil, drive through at waist height, cut back and carry
        // the momentum upwards, turn at the apex, then stake the floor.
        if(t is >=163 and <177 or >=183 and <208 or >=212 and <225)
        {
            int start=t<177?169:t<195?189:t<208?201:218;
            int end=start switch {169=>176,189=>195,201=>207,_=>224};
            Vector2 origin=HarmoniaPosition(start), delta=HarmoniaPosition(end)-origin;
            Beam(origin,Atan2(delta.Y,delta.X),0,8*scale,t-start+6,6,end-start+1,
                length:delta.Length(),ink:7,emitter:200+start);
            if(t>=start)
                for(int i=-1;i<=1;i+=2)
                    Fire(p,Atan2(delta.Y,delta.X)+i*Down,9,Petal,7,i*.051f,bloom:1,lifetime:19);
        }
        // Turn the two wing trails into a delayed crossing. The outbound
        // pass combs the upper row. The returning pass fills its gaps.
        if(t is >=169 and <=176 or >=189 and <=195)
        {
            bool upper=t<180;
            float dir=upper?1:-1;
            float lane=(hollowPivot.Y+.61f*height)/2;
            Vector2 rest=new(p.X,lane-dir*.19f*height);
            int hold=201-t;
            for(int k=-1;k<=1;k+=2)
            {
                var end=rest+new Vector2(k*10,dir*5)*scale;
                var velocity=new Vector2(k*6,dir*16)*scale;
                Fire(p,dir*Down,0,Knife,upper?7:5,bloom:5,lifetime:hold+24,
                    path:n=>n<=hold?Vector2.Lerp(p,end,Min(1,n/5f)):end+velocity*(n-hold));
            }
        }
        // Petals peel off the crossing slashes, then curve back from the
        // actual ends of those passes. No invisible guns on the screen edges.
        if(t is 176 or 195 or 207 or 224)
        {
            float a=t switch{176=>PI,195=>0,207=>Down,_=>-Down};
            int n=HollowCount(16);
            for(int j=-n;j<=n;j++)
            {
                if((j+2*n)%8<2)continue;
                float angle=a+j*1.52f/n;
                Fire(p,angle,10+Abs(j)%3*4,Petal,t==176||t==207?7:5,
                    spin:j*.024f/n,bloom:3,lifetime:51);
            }
        }
        if(t is >=242 and <259)
        {
            for(int i=0;i<hollowMarks.Length;i++)
            for(int slot=-2;slot<=2;slot++)
            {
                var aim=hollowMarks[i];
                int age=t-242, warm=8+Math.Abs(slot);
                Vector2 foot=aim.Position+new Vector2(slot*76,81)*scale;
                Beam(foot,-Down,0,10*scale,age,warm,6,target:aim.Id,
                    length:(275-36*Abs(slot))*scale,ink:4,emitter:480+i*5+slot);
                if(age==warm) Fire(foot,-Down,39,Knife,5,target:aim.Id,lifetime:11);
                if(slot==0 && age==14)
                    for(int k=-3;k<=3;k++)
                        Fire(foot,-Down+k*.32f,21,k==0?Star:Needle,4,bloom:2,target:aim.Id,lifetime:23);
            }
        }
    }

    Vector2 HarmoniaPosition(int t)
    {
        var high=At(.5f,.18f);
        var first=At(.22f,.23f);
        var right=At(.82f,.22f);
        var launch=At(.16f,.27f);
        var near=At(.13f,.63f);
        var far=At(.87f,.61f);
        float y=hollowPivot.Y;
        var pass=new Vector2(near.X,y);
        var exit=new Vector2(far.X,y);
        return t switch
        {
            <15=>HollowLeg(At(.38f,.61f),first,t,5,15),
            <74=>HollowLeg(first,At(.30f,.16f),t,15,74),
            <100=>HollowLeg(At(.30f,.16f),right,t,74,99),
            <118=>HollowLeg(right,hollowPivot,t,105,111),
            <147=>HollowLeg(hollowPivot,high,t,118,126),
            <160=>HollowLeg(high,launch,t,147,159),
            <169=>HollowLeg(launch,pass,t,163,169),
            <177=>HollowLeg(pass,exit,t,169,176),
            <189=>HollowLeg(exit,far,t,177,188),
            <201=>HollowLeg(far,near,t,189,195),
            <212=>HollowLeg(near,high,t,201,207),
            <232=>HollowLeg(high,hollowPivot,t,218,224),
            _=>HollowLeg(hollowPivot,high,t,232,249)
        };
    }

    // 00:58. A sideways rake before the vertical hammer. The staff is
    // grounded for 1.5 s. The delayed stain stays put after the arm lifts.
    void DregSlam(int t)
    {
        if(t==0)
        {
            HollowLock(t);
            hollowPivot=Vector2.Clamp(hollowMarks[0].Position,At(.24f,.38f),At(.86f,.78f));
        }
        var entry=At(.20f,.30f);
        var planted=hollowPivot-new Vector2(88,52)*scale;
        var retreat=At(.72f,.28f);
        Vector2 p=t switch
        {
            <59=>HollowLeg(entry,planted,t,12,27),
            <104=>HollowLeg(planted,At(.42f,.53f),t,59,95),
            <135=>HollowLeg(At(.42f,.53f),At(.55f,.40f),t,104,116),
            _=>HollowLeg(At(.55f,.40f),retreat,t,135,148)
        };
        int pose=t switch
        {
            <7=>0, <16=>1, <20=>2, <25=>1, <27=>3, <43=>4, <49=>3,
            >=106 and <115=>5, >=115 and <139=>6, >=139 and <179=>7,
            _=>t/5%2==0?0:8
        };
        NightActor(0,MobKind.Dregs,p,pose,t>=104,pose is 1 or 5 or 7,size:1.10f);

        if(t is >=10 and <=20)
        {
            int age=t-10;
            Beam(p,-.96f+Max(0,age-6)*.43f,age<6?0:.43f,13*scale,age,6,5,
                length:195*scale,ink:8,emitter:500);
            if(age>=6)
                for(int j=0;j<5;j++) Fire(p,-.96f+(age-6)*.43f+j*.075f,20-j,Scale,j==1?0:8,lifetime:22);
        }
        if(t is >=20 and <=31)
            Beam(hollowPivot-new Vector2(0,256)*scale,Down,0,19*scale,t-20,7,5,
                length:274*scale,ink:8,emitter:501);
        if(t==27)
        {
            for(int i=0;i<26;i++)
                Fire(hollowPivot,PI+PI*i/25,14+(i*11)%13,Square,i%3==0?0:8,gravity:1.36f,lifetime:32);
        }
        DregPool(t-27,hollowPivot,16,510,hollowMarks[0].Id,true);
        if(t is >=43 and <=70)
        {
            DregBubble(t-43,-1,20);
            DregBubble(t-43,1,27);
        }

        // Splinters split off the freshly disturbed ground in three short
        // arcs. Every projectile starts at the impact or a bursting globe.
        if(t is 32 or 37 or 42)
        {
            int n=HollowCount(29);
            for(int j=0;j<n;j++)
            {
                if((j+t)%9<2)continue;
                Fire(hollowPivot,PI+.12f+2.9f*j/n,19+j%5*2,j%4==1?Flame:Small,
                    j%4==1?8:0,bloom:2,gravity:1.32f,lifetime:48);
            }
        }
        if(t is 78 or 84 or 90)
        {
            int wave=(t-78)/6;
            int n=4*HollowCount(16);
            for(int j=0;j<n;j++)
            {
                if((j+wave)%(n/4)<3)continue;
                Fire(hollowPivot,Tau*j/n,13+wave*2,j%3==0?Flame:Square,
                    wave==1?3:0,spin:wave==1?.024f:-.016f,bloom:2,lifetime:49);
            }
        }

        // 01:09–01:17. The other hand ignites. A short shock wave,
        // withdrawal, then two separately locked eruptions underfoot.
        if(t is >=106 and <=113 or >=133 and <=148)
        {
            if(t%2==0)
                for(int i=0;i<4;i++)
                {
                    var a=i*Down+t*.32f;
                    Fire(p+Polar(a,124*scale),a+PI,14,Small,i%2==0?0:3,bloom:3,lifetime:8);
                }
        }
        int burst=HollowCount(53);
        if(t is 115 or 119 or 124 or 130)
            for(int i=0;i<burst;i++)
                if((i+t/3)%11!=0) Fire(p,Tau*(i+t*.07f)/burst,16+(i%2)*4,
                    t==119 || t==130?Rice:Flame,i%4==0?3:0,
                    spin:t==119 || t==130?-.021f:.013f,lifetime:47);
        if(t is 145 or 165) HollowLock(t);
        if(t>=145)
        {
            int age=t<165?t-145:t-165;
            for(int i=0;i<hollowMarks.Length;i++)
            {
                var mark=hollowMarks[i];
                DregPool(age,mark.Position,11,530+10*i+(t<165?0:40),mark.Id,false);
            }
        }
    }

    // Two globules escape along the floor and stop inside the arena.
    // The first pressure wave is already moving when the second one pops.
    void DregBubble(int age,int side,int delay)
    {
        if(age>delay) return;
        var start=hollowPivot;
        float span=Min(width*.27f,side<0?start.X-width*.08f:width*.92f-start.X);
        var stop=start+new Vector2(side*span,-38*scale);
        if(age==0)
            Fire(start,0,0,Bubble,3,bloom:3,lifetime:delay,releaseInk:0,waitAt:delay-6,
                path:n=>Vector2.Lerp(start,stop,Min(1,n/12f))
                    -Vector2.UnitY*(n>=12?0:52*scale*Sin(PI*n/12)));
        Mark(stop,delay-age,0);
        if(age>=12 && age<delay && age%2==0)
            Fire(stop+new Vector2((age%6-2)*9,5)*scale,-Down,5,Pellet,0,bloom:2,lifetime:6);
        if(age!=delay) return;
        for(int i=0;i<24;i++)
        {
            if(i%12<2) continue;
            float a=Tau*i/24+side*.35f;
            Fire(stop,a,i%2==0?14:10,i%2==0?Square:Flame,i%2==0?0:3,
                spin:side*.021f,bloom:1,lifetime:35);
        }
    }

    void DregPool(int age,Vector2 at,int delay,int emitter,int id,bool heavy)
    {
        if(age<0 || age>delay+7) return;
        if(age==delay)Impact(at,0xd3234e,heavy?168:88);
        Mark(at,delay-age,0);
        if(age==0)
        {
            // A brand, visible but harmless as it gathers. It never tracks
            // the player after the eruption point has been chosen.
            for(int i=0;i<16;i++)
            {
                float a=Tau*i/16;
                Vector2 v=Polar(a,1)*new Vector2(69,29)*scale;
                Fire(at+v,a,0,Small,i%4==0?3:0,target:id,bloom:delay,lifetime:delay+3,
                    path:n=>at+v*(1-.5f*n/delay));
            }
        }
        for(int j=-2;j<=2;j++)
        {
            var foot=at+new Vector2(j*29,20)*scale;
            int warm=delay+Math.Abs(j);
            Beam(foot,-Down+.11f*j,0,(heavy?13:9)*scale,age,warm,5,target:id,
                length:(heavy?241:167)*scale*(1-.23f*Abs(j)),ink:j%2==0?0:7,emitter:emitter+j);
        }
        if(age!=delay) return;
        int n=HollowCount(heavy?66:36);
        for(int i=0;i<n;i++)
        {
            float a=Tau*(i+.5f)/n;
            Fire(at,a,i%2==0?10:14,i%3==0?Flame:Rice,i%2==0?0:3,
                spin:i%2==0?.018f:-.018f,target:id,lifetime:32);
        }
        // Violet residue, with two breaks through which to escape.
        for(int i=0;i<24;i++)
        {
            if(i%12<3) continue;
            Vector2 v=Polar(Tau*i/24,1)*new Vector2(116,52)*scale;
            Fire(at,0,0,Medium,i%2==0?0:3,target:id,bloom:4,lifetime:25,
                path:n=>at+v*Min(1,n/8f));
        }
    }
}
