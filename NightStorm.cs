using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // The wall is an ellipse in screen coordinates. Gate bearings, navigation,
    // bolt origins and the spiralling lightning all use the same unit circle.
    // Outer approach points sit 12% beyond the gates. Reserve space
    // above the top pair for the lettering even at 640×420.
    internal Vector2 StormRadius=>new(Min(.425f*width,(width*.5f-40)/1.12f),
        Min(.395f*height,(height-161)/1.94f));
    internal Vector2 StormHub=>new(width*.5f,Max(.53f*height,113+.97f*StormRadius.Y));
    internal const int StormGateCount=6, StormLock=96, StormEnd=310;
    internal const int StormImpact=18, StormWall=40, StormWarning=StormLock-10;
    internal Vector2 StormPoint(float a,float r)=>StormHub+Polar(a,r)*StormRadius;
    bool SmallEye=>height<560;

    void ThunderWall(int t)
    {
        // Fracture the contour between gates. Keep the exact centre and both
        // ends of every gate fixed when the last lightning forks connect.
        Vector2 Corner(int j)
        {
            float d=j%10 is 0 or 2 or 5 or 8 ? 0 : (j%2==0?-1:1)*.022f;
            return StormPoint(j*Tau/(StormGateCount*10),1+d);
        }
        // Ten 6° segments per sector. Leave four open around each
        // approach (two before, two after), then show their closing tells.
        for(int j=0;j<StormGateCount*10;j++)
        {
            bool gate=j%10 is <2 or >=8;
            int on=gate?StormLock:StormWall;
            if(gate && t<StormWarning)continue;
            BeastRay(3000+j,Corner(j),Corner(j+1),3.6f,t-on+10,10,StormEnd-on,3);
        }
    }

    // Stop discharged fragments at the wind wall. A curved row can meet
    // the ellipse well before a horizontal row at the same speed.
    void StormShot(Vector2 p,float a,float speed,Shot style,int ink,float turn=0,int life=44,int bloom=0)
    {
        // Spread the same wing fans across an ultrawide eye. Retain the
        // true launch points, adjusting only the initial horizontal stride.
        if(WideField)
        {
            var axis=Polar(a,1);
            axis.X*=Math.Clamp(width/(1370*scale),1,2.25f);
            a=Atan2(axis.Y,axis.X);
            speed*=1.12f*axis.Length();
        }
        var pos=(p-StormHub)/StormRadius;
        var v=Polar(a,speed*scale);
        var rotation=Matrix3x2.CreateRotation(turn);
        int span=0;
        while(span<life)
        {
            pos+=v/StormRadius;
            if(pos.LengthSquared()>1)break;
            span++;
            v=Vector2.TransformNormal(v,rotation);
        }
        if(span>bloom)Fire(p,a,speed,style,ink,turn,waitAt:180,lifetime:span,bloom:bloom);
    }

    Target mawPrey;
    void VioletTempest(int t)
    {
        var hub=StormHub;
        var left=hub+StormRadius*new Vector2(-.61f,-.33f);
        var right=hub+StormRadius*new Vector2(.61f,-.43f);
        var high=hub-StormRadius*new Vector2(0,.58f);
        if(t is >=StormWall and <StormEnd)ThunderWall(t);
        if(t==StormLock)OutsideSquall(hub,StormRadius,StormEnd-StormLock,true);
        if(t==265)
        {
            var group=LockOn(2260);
            var aim=group.IsEmpty ? new Target(-1,At(.60f,.71f)) : group[0];
            var v=(aim.Position-hub)/StormRadius;
            // Keep the lunge, including the jaw at its tip, in the eye.
            mawPrey=new(aim.Id,hub+StormRadius*v*Min(1,.79f/Max(.01f,v.Length())));
        }

        // Drop from above, spread the wings on contact and sit low as the
        // impact front catches up with the edge. Only the wall can hurt on entry.
        float fall=BeastStep(t,0,StormImpact);
        Vector2 p=t switch
        {
            <StormImpact=>Vector2.Lerp(At(.44f,-.21f),hub,fall*fall),
            <40=>hub,
            <86=>Vector2.Lerp(hub,left,BeastStep(t,45,41))-StormRadius*new Vector2(0,.31f*Sin(PI*BeastStep(t,45,41))),
            <100=>left,
            <109=>Vector2.Lerp(left,right,BeastStep(t,100,9)),
            <133=>Vector2.Lerp(right,hub,BeastStep(t,109,24))-StormRadius*new Vector2(0,.31f*Sin(PI*(t-109)/24)),
            <160=>hub,
            <173=>Vector2.Lerp(hub,high,BeastStep(t,160,13)),
            <198=>high+StormRadius*new Vector2(.10f*Sin(Tau*(t-173)/25),.056f*Sin(2*Tau*(t-173)/25)),
            <204=>Vector2.Lerp(high,hub,BeastStep(t,198,6)),
            <256=>hub,
            <275=>Vector2.Lerp(hub,high,BeastStep(t,256,9)),
            <291=>Vector2.Lerp(high,mawPrey.Position,BeastStep(t,275,8)),
            _=>Vector2.Lerp(mawPrey.Position,hub,BeastStep(t,291,19))
        };
        int pose=t switch
        {
            <9=>6, <18=>7, <23=>5, <33=>8, <40=>4, <46=>0,
            <86=>3+(t/4)%2, <100=>1, <109=>2, <133=>3+(t/3)%2,
            <143=>1, <153=>8, <160=>0, <165=>6, <198=>3+(t/3)%2,
            <204=>7, <212=>5, <256=>(t/3)%2==0?6:4, <275=>6,
            <284=>7, <290=>9, <301=>8, _=>0
        };
        bool rush=t is >=100 and <=109 or >=199 and <=204 or >=276 and <=283;
        bool charge=t is <18 or >=23 and <33 or >=86 and <109 or >=133 and <153
            or >=160 and <204 or >=217 and <=283;
        float size=pose is 7 or 8 ? 1.72f : pose==5 ? 1.59f : 1.39f;
        NightActor(10,MobKind.Maw,p,pose,t>=109,charge,SmallEye?size*.82f:size,rush?29:0);
        if(t==StormImpact)Impact(hub,0xe38bff,252);
        if(t<90)return;

        // 01:15.5–01:18. A horizontal claw of lightning runs under Adel.
        // Warn the complete line, then light only the wake behind each wing.
        for(int j=0;j<9;j++)
        {
            int age=t-90;
            if(t>=107+j)continue;
            var a=Vector2.Lerp(left,right,j/9f);
            var b=Vector2.Lerp(left,right,(j+1)/9f);
            BeastRay(200+j,a,b,11,age,11+j,6,3);
        }
        if(t is >=101 and <=109)
            for(int j=-2;j<=2;j+=SmallEye?2:1)
                StormShot(p,Down+j*.37f,13,Crystal,3,j*.017f,bloom:2);
        if(t is >=110 and <133 && t%(TightField?5:WideField?2:3)==1)
            for(int sign=-1;sign<=1;sign+=2)
            {
                var wing=p+new Vector2(sign*115,-24)*scale;
                float a=Down+sign*(.81f+.38f*Sin(t*.25f));
                for(int k=-3;k<=3;k+=SmallEye?2:1)
                    StormShot(wing,a+k*.32f,k%2==0?12:17,k%2==0?Rice:Scale,k%2==0?9:3,sign*.008f);
            }

        // 01:20.5. Electricity draws into the upright jaws. The first burst
        // is straight, then two nested shock fronts twist in opposite directions.
        if(t is >=133 and <143)
            for(int i=0;i<9;i++)
            {
                float a=i*Tau/9+t*.34f;
                Fire(hub+Polar(a,(143-t)*14*scale),a+PI,14,Pellet,9,lifetime:143-t);
            }
        if(t is 143 or 146 or 149)
        {
            if(t==143)Impact(hub,0xf196ff,175);
            int layer=(t-143)/3, count=SmallEye?20:TightField?32:WideField?80:52;
            for(int j=0;j<count;j++)
            {
                if(j%8==0)continue;
                float a=phase+j*Tau/count+layer*.31f;
                StormShot(hub,a,29-5*layer+(j%2)*1.6f,layer==1?Crystal:Small,layer==0?3:9,
                    layer==0?0:layer==1?.013f:-.016f);
            }
        }
        for(int j=0;j<5;j++)
            VioletBolt(300+j*10,t-145-j*4,StormPoint(.32f+.59f*((j*3)%5),.74f),shortArc:true);

        // 01:23–01:31. The wings wind up the clouds. Lightning forks out
        // of the rim to the last known positions; the main column catches
        // the crown, then follows the body down and splits over the ground.
        if(t is >=163 and <203)
        {
            int round=(t-163)/10;
            var team=LockOn(2200+round);
            if(team.IsEmpty)
                VioletBolt(400+round*40,(t-163)%10,At(round%2==0?.27f:.73f,.74f));
            else
                for(int i=0;i<team.Length;i++)
                    VioletBolt(400+round*40+i*10,(t-163)%10,team[i].Position,team[i].Id);
            if(t%(TightField?5:WideField?2:3)==0)
                for(int side=-1;side<=1;side+=2)
                    for(int k=-4;k<=4;k+=SmallEye?2:1)
                    {
                        float a=Down+side*(.55f+.20f*k+.40f*Sin(.19f*t));
                        StormShot(p+new Vector2(103*side,-18)*scale,a,k%2==0?16:11,
                            k%2==0?Scale:Rice,k%2==0?5:9,side*.012f);
                    }
        }
        if(t is >=160 and <208)
            BeastRay(250,new(p.X,0),p-new Vector2(0,60*scale),t>=198?43:14,t-160,8,40,3);
        if(t==204)Impact(hub,0xa474ff,228);
        if(t is 204 or 208 or 212)
        {
            int count=SmallEye?16:TightField?25:WideField?59:41;
            for(int i=0;i<count;i++)
                StormShot(hub,phase+t*.14f+i*Tau/count,29-(t-204),t==204?Medium:Rice,t==208?9:3);
        }
        if(t is >=197 and <217)
            for(int side=-1;side<=1;side+=2)
            {
                var next=hub;
                for(int j=0;j<5;j++)
                {
                    int a=t-197-2*j;
                    var prev=next;
                    next=hub+StormRadius*new Vector2(side*(j+1)*.16f,.10f*(j+1)+.086f*(j%2));
                    if(a is <0 or >=12)continue;
                    int key=700+(side+1)*10+j;
                    BeastRay(key,prev,next,7,a,7,4,3);
                    if(j is 2 or 4)
                        BeastRay(key+5,prev,prev+At(side*.082f,-.085f),5,a,7,4,9);
                }
            }

        // 01:33–01:40. Three rotating, broken lightning arms turn the eye
        // inside out. The last debris is still airborne as the jaws lunge.
        if(t is >=213 and <271)StormEye(t-213);
        if(t is >=265 and <275)
        {
            Mark(mawPrey.Position,275-t,3);
            BeastRay(880,high,mawPrey.Position,27,t-265,10,1,3,mawPrey.Id);
        }
        if(t is >=276 and <=283)
        {
            float bearing=mawPrey.From(high);
            for(int side=-1;side<=1;side+=2)
                for(int j=0;j<5;j+=SmallEye?2:1)
                    StormShot(p,bearing+side*(1.54f+j*.13f),9+j*2,Scale,j%2==0?9:3,side*.035f,25);
        }
        if(t==284)Impact(p,0xdb68ff,161);
        if(t is 284 or 289 or 294)
            for(int i=0;i<48;i++)
            {
                if(i%8==0 || TightField && i%2==1)continue;
                float a=phase+Tau*i/48+.032f*(t-284);
                StormShot(p,a,t==284?22:16,i%2==0?Rice:Medium,t==289?5:3,t==294?.012f:0,StormEnd-t-1);
            }
    }

    void StormEye(int age)
    {
        for(int arm=0;arm<3;arm++)
        {
            int gap=5+4*arm;
            float stem=Tau*arm/3+age*.028f+phase;
            int a=age-arm*2;
            if(a<0 || a>=53)continue;
            var tip=StormPoint(stem,.16f);
            for(int j=1;j<=22;j++)
            {
                float angle=stem+.084f*j+.029f*Sin(j*8+arm*3);
                var next=StormPoint(angle,.16f+j*.036f);
                if(j<gap || j>=gap+(SmallEye?6:4))
                    BeastRay(760+arm*30+j,tip,next,SmallEye?3.5f:5,a,10,40,3);
                tip=next;
            }
        }
        if(age<=37 && age%(SmallEye?5:WideField?2:3)==0)
            for(int j=0;j<21;j++)
            {
                if((j+age/15)%7<2 || TightField && j%2==0)continue;
                float a=phase+j*Tau/21-age*.046f;
                StormShot(StormPoint(a,.12f),a,11,j%3==0?Crystal:Rice,j%3==0?5:9,-.016f);
            }
        if(age is 9 or 24 or 39)
            for(int j=0;j<32;j++)
            {
                if(SmallEye ? j%3!=0 : TightField && j%2==0)continue;
                float a=phase+j*Tau/32-age*.012f;
                Vector2 Pull(int n)=>StormPoint(a+.018f*n,.955f-.031f*n);
                Fire(Pull(0),a,0,Square,3,bloom:4,lifetime:26,path:Pull,keepForPath:true);
            }
    }

    void VioletBolt(int key,int age,Vector2 foot,int target=-1,bool shortArc=false)
    {
        if(age is <0 or >=10)return;
        Mark(foot,6-age,3);
        float x=Math.Clamp((foot.X-StormHub.X)/StormRadius.X,-.98f,.98f);
        var head=shortArc ? foot-new Vector2(0,112*scale) : StormPoint(-Acos(x),1);
        var tip=head;
        for(int j=1;j<=5;j++)
        {
            float wobble=Sin(key+phase+j*2.5f)*(shortArc?9:25)*scale;
            var next=j==5?foot:Vector2.Lerp(head,foot,j*.2f)+new Vector2(wobble,0);
            BeastRay(key+j,tip,next,shortArc?4:7,age,6,4,3,target);
            if(j==3 && !shortArc)
                BeastRay(key+6,next,next+new Vector2(wobble*2,47*scale),3,age,6,4,9,target);
            tip=next;
        }
        if(age==6)
            for(int j=0;j<7;j++)
                StormShot(foot,phase+j*Tau/7,shortArc?6:10,Small,j%2==0?3:9,life:shortArc?8:15);
    }
}
