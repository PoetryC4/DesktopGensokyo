using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // Bayle. One continuous sweep across the arena, then a separate
    // longitudinal pass through its cooling scar. The two flames never
    // appear simultaneously as a free-floating cross.
    Vector2 BayleAt(int t)
    {
        var landing=At(.33f,.44f);
        var launch=At(.82f,.255f);
        var turn=At(.24f,.22f);
        var dive=At(.50f,.222f);
        var ground=At(.56f,.73f);
        if(t<20)return LerpBeat(At(-.15f,-.14f),landing,t,0,20);
        if(t<42)return landing;
        if(t<98)
        {
            float u=Part(t,42,56);
            return LerpBeat(landing,launch,t,42,56)+At(-.18f*Sin(Tau*u),-.15f*Sin(PI*u));
        }
        if(t<138)return LerpBeat(launch,turn,t,107,31)-At(0,.044f*Sin(PI*Part(t,107,31)));
        if(t<155)return LerpBeat(turn,dive,t,138,17);
        if(t<178)return LerpBeat(dive,ground,t,171,7);
        if(t<207)return ground;
        if(t<230)return LerpBeat(ground,At(.81f,.28f),t,207,19)-At(0,.136f*Sin(PI*Part(t,207,19)));
        return LerpBeat(At(.81f,.28f),At(.29f,.55f),t,237,12);
    }
    void FlameCross(int t)
    {
        var p=BayleAt(t);
        bool left=t is >=70 and <138 or >=204;
        int pose=t switch
        {
            <20=>1, <28=>0, <43=>2, >=97 and <110 or >=144 and <159=>5,
            >=110 and <137 or >=159 and <178=>6, >=178 and <198=>7, >=225 and <249=>1,
            >=249=>t<258?7:0, _=>3+t/4%2
        };
        NightActor(0,MobKind.Bayle,p,pose,left,size:1.30f,hit:t is >=238 and <250?27:0);
        if(t is >=33 and <=184 or >=208 and <=231)
        {
            float extent=t<200?Part(t,33,13)*(1-Part(t,175,9)):1-Part(t,222,9);
            FieldMark(Emblem.Wing,p,198*extent,8,t,pose);
        }
        var jaw=p+new Vector2((left?-1:1)*31,39)*scale;
        if(t==20 || t==178 || t==249)
        {
            Impact(p,0xff4d23,182);
            BrokenCrown(p,6,8,.12f,17,RedBolt,8,.014f);
        }
        if(t is >=25 and <=41)
        {
            FieldMark(Emblem.Aura,p,72+(t-25)*4,8,t);
            if(t is 30 or 39)
                BrokenCrown(p,5,10,(t-25)*.039f,13,Scale,4,-.009f);
        }
        // The wing wakes seed the descending lightning. Each shot starts
        // at a wing joint, peels away and detonates where its point fell.
        for(int j=0;j<9;j++)
        {
            int launch=46+5*j,a=t-launch;
            if(a is <0 or >22)continue;
            var origin=BayleAt(launch)+new Vector2((j%2==0?-1:1)*72,-31)*scale;
            if(a==0)
            {
                float x=.09f+.82f*j/8;
                pins[j]=At(x,.66f+.18f*Sin(j*2.31f));
                var stop=pins[j];
                Fire(origin,0,0,Large,8,bloom:3,lifetime:13,keepForPath:true,
                    path:n=>Vector2.Lerp(origin,stop,n/13f)-At(0,.13f*Sin(PI*n/13)));
            }
            var dest=pins[j];
            Trace(Stroke.Thunder,100+j,new(dest.X,-8),dest,11,a-5,8,5,0);
            if(a==13)
            {
                Impact(dest,0xff9436,71);
                Crest(dest,-Down,2.86f,5,13,Flame,8,life:31);
            }
        }
        var west=At(.045f,.665f);var east=At(.955f,.595f);
        var north=At(.508f,.139f);var south=At(.55f,1.04f);
        if(t is >=96 and <137 or >=143 and <178)
        {
            bool across=t<137;
            int start=across?109:157;
            var tip=across?LerpBeat(west,east,t,start,27):LerpBeat(north,south,t,start,14);
            int age=t-start;
            if(age<0)
            {
                Callout=across?"焰雷 · 横扫":"焰雷 · 纵贯";
                FieldMark(Emblem.Orb,jaw,19+22*Part(age,-14,14),4,t);
            }
            else if(age%2==0)
            {
                FieldMark(Emblem.Ember,tip,29,0,t);
                StrokeTrail(tip,across?east-west:south-north,t,8,Flame,2,10);
            }
            Trace(Stroke.Flame,120,jaw,tip,across?20:25,age+12,12,across?28:21,8);
        }
        if(t is >=109 and <=194)FieldMark(Emblem.Brand,west,14,0,t,to:LerpBeat(west,east,t,109,27));
        if(t is >=157 and <=194)FieldMark(Emblem.Brand,north,17,8,t,to:LerpBeat(north,south,t,157,14));
        // Crossing ignites both scars outwards from their intersection.
        var normal=Perp(east-west);
        var cross=north+(south-north)*(Vector2.Dot(west-north,normal)/Vector2.Dot(south-north,normal));
        if(t is >=169 and <195)
        {
            float lit=Min(Part(t,169,9),1-Part(t,190,5));
            FieldMark(Emblem.Spark,cross,127*lit,4,t);
            for(int i=0;i<4;i++)
            {
                var far=i switch{0=>west,1=>east,2=>north,_=>south};
                int hot=t-176;
                for(int j=0;j<8;j++)
                {
                    float k=j/8f;
                    if(k>Part(hot,-6,13) || Part(hot,7,13)>k+.09f)continue;
                    FieldMark(Emblem.Ember,Vector2.Lerp(cross,far,k),15+7*lit,8,t+j);
                }
            }
        }
        if(t==180)Impact(cross,0xffad35,212);
        for(int arm=0;arm<4;arm++)
        for(int j=0;j<5;j++)
        {
            int age=t-180-3*j;
            if(age is < -7 or >8)continue;
            Vector2 far=arm switch{0=>west,1=>east,2=>north,_=>south};
            var foot=Vector2.Lerp(cross,far,.1f+j*.21f);
            Trace(Stroke.Flame,150+arm*6+j,foot+Vector2.UnitY*11*scale,
                foot-Vector2.UnitY*(66+j%2*31)*scale,14,age+7,7,5,0);
            if(age==0)
            {
                Impact(foot,0xff5827,75);
                for(int k=0;k<8;k++)
                    Fire(foot,k*Tau/8+arm*.22f,k%2==0?8:14,k%2==0?Rice:RedBolt,arm%2==0?4:8,bloom:2,lifetime:31);
            }
            if(age>=0)FieldMark(Emblem.Ember,foot,37-age*3,8,age);
        }
        if(t is >=225 and <=249)
        {
            var from=BayleAt(225);var end=BayleAt(249);
            Trace(Stroke.Claw,181,from,end,13,t-225,12,1,0);
            if(t>=237)StrokeTrail(p,end-from,t,4,Scale,2,13);
        }
        if(t is 254 or 260)BrokenCrown(p,5,13,.05f+(t-254)*.044f,19,RedBolt,t==254?8:0,t==254?-.019f:.019f,30);
    }

    // Placidusax. The red strike marks precede the body. The dragon
    // reappears from a storm front, lands and fires from two distinct necks.
    static int RuinPose(int t)=>t switch
    {
        <67=>3,<96=>0,<187=>4+((t-96)/8)%7,<226=>2,_=>0
    };
    internal static (int X,int Y) DragonJaw(int sign,int pose)
    {
        // Opposite heads recoil out of phase. The joint used in the art
        // is also the start of the beam, even on very high DPI desktops.
        int sway=pose>=4?(int)Round(6*Sin((pose-4)*Tau/7)) : 0;
        int height=pose>=4?(int)Round(7*Cos((pose-4)*Tau/7)):0;
        return (sign*(pose==2?21:pose==3?35:28)+sway,-22+sign*(height+5)+(pose==3?25:pose==2?-4:0));
    }
    internal Vector2 RuinHead(Vector2 p,int sign,int t)
    {
        var (x,y)=DragonJaw(sign,RuinPose(t));
        return p+new Vector2(x,y)*Min(6,2.72f*scale);
    }
    void DragonRuin(int t)
    {
        var land=At(.51f,.356f);
        var from=At(1.13f,.12f);
        var p=t<67?LerpBeat(from,land,t,49,18):LerpBeat(land,At(.48f,.41f),t,224,50);
        if(t<49)
        {
            var cloud=LerpBeat(At(.25f,-.21f),At(.89f,.18f),t,4,43);
            for(int j=0;j<11;j++)
            {
                var point=cloud+Polar(j*2.4f+t*.034f,(43+j*9)*scale)*new Vector2(1,.42f);
                FieldMark(Emblem.Drop,point,28+j*4,j%2==0?0:9,t);
                if(j%4==1)FieldMark(Emblem.Spark,point,23,0,t);
            }
        }
        if(t>=49)
            NightActor(0,MobKind.Placidusax,p,RuinPose(t),
                size:1.36f,hit:t<67?29:0);
        if(t<68)
        {
            Trace(Stroke.Claw,201,from,land,23,t-38,11,1,0);
            if(t>=49)StrokeTrail(p,land-from,t,0,Needle,3,12);
        }
        if(t==67)
        {
            Impact(land,0xd83935,158);
            BrokenCrown(land,6,11,.19f,15,Square,0,.02f,49);
        }
        // A salvo owns a snapshot for its full wind-up. Avoid a second,
        // independent aim behind a player's back while the first is live.
        for(int volley=0;volley<8;volley++)
        {
            int a=t-6-28*volley;
            if(a is <0 or >=21)continue;
            if(a==0)
            {
                var targets=LockOn(1800+volley);
                for(int j=0;j<3;j++)
                {
                    var hit=targets.Length>j?targets[j]:new Target(-1,At(.14f+.36f*j,.59f+.21f*Sin(j+volley)));
                    pins[j]=Framed(hit.Position,.06f);
                    recipients[j]=hit.Id;
                }
            }
            for(int j=0;j<3;j++)
            {
                var foot=pins[j];
                FieldMark(Emblem.Drop,foot,35+3*(a%3),0,a);
                Trace(Stroke.Thunder,220+j,new(foot.X,0),foot,12,a,13,6,0,recipients[j]);
                if(a==13)
                {
                    Impact(foot,0xff5746,88);
                    BrokenCrown(foot,3,5,j*.35f,12,Square,0,-.021f,26);
                }
            }
        }
        if(t is >=83 and <226)
        for(int sign=-1;sign<=1;sign+=2)
        {
            int fire=sign==1?112:101;
            var head=RuinHead(p,sign,t);
            if(t<fire)
            {
                FieldMark(Emblem.Orb,head,24,4,t);
                continue;
            }
            float k=Part(t,fire,74);
            // First sweep the far side, cross, double back and rake the
            // ground in front. Both beams end on the moving flame fronts.
            float spread=t<187?.94f*Cos(k*Tau*1.42f):.72f*(1-Part(t,187,25));
            var tip=At(.51f+sign*spread*.52f,.92f-.23f*Abs(spread));
            if(t>=211)tip=LerpBeat(At(.51f,.92f),At(.51f,.06f),t,211,14);
            int key=sign==1?241:240;
            Trace(Stroke.Solar,key,head,tip,9,t-fire,6,230,4);
            if(t<fire+6)continue;
            FieldMark(Emblem.Ember,tip,32,4,t);
            if(t%3==(sign==1?0:1))
            {
                Crest(tip,-Down,2.47f,4,12,Flame,4,sign*.012f,31);
                Fire(tip,0,0,Medium,8,bloom:6,lifetime:13);
            }
        }
        if(t==225)Impact(p,0xffd877,231);
        if(t is 226 or 232 or 238 or 244)
        {
            int n=(t-226)/6;
            BrokenCrown(p,8,7,n*.085f,12+n*3,n%2==0?Scale:Star,n%2==0?4:0,
                n%2==0?-.023f:.02f,41);
        }
    }

    // Radahn's meteors are a single gravity sling. The four holy
    // afterimages retrace a short lane in succession, ending with a much
    // slower fifth strike and the delayed forest of light.
    void Consort(int t)
    {
        Vector2 start=At(-.14f,.16f),first=At(.64f,.48f),peak=At(.46f,.238f);
        if(t==0)pins[0]=At(.53f,.71f);
        if(t==100)AimAt(0,3370,At(.5f,.75f));
        if(t==143)
        {
            var foot=AimAt(1,3371,At(.5f,.69f));
            pins[1]=Vector2.Clamp(foot,At(.20f,.51f),At(.80f,.83f));
        }
        if(t==236)AimAt(2,3372,At(.57f,.66f),pad:.22f);
        var real=pins[1];
        var shot=At(1.07f,-.13f);
        var p=t switch
        {
            <27=>LerpBeat(start,first,t,12,15)-At(0,.10f*Sin(PI*Part(t,12,15))),
            <76=>first+At(-.26f*Part(t,37,32),.05f*Sin(Tau*Part(t,37,32))),
            <183=>LerpBeat(At(.38f,.48f),peak,t,87,15),
            <218=>LerpBeat(peak,real,t,183,6),
            <236=>LerpBeat(real,At(.51f,-.3f),t,218,11),
            <265=>LerpBeat(shot,pins[2],t,250,15),
            _=>LerpBeat(pins[2],At(.58f,.41f),t,282,25)
        };
        int pose=t switch
        {
            <27=>t/3%2+2, <34=>5, >=38 and <50 or >=60 and <72=>4,
            >=79 and <106=>1, >=143 and <183 or >=211 and <236=>6,
            >=183 and <189 or >=250 and <265=>3,>=189 and <202 or >=265 and <279=>5,_=>0
        };
        if(t<229 || t>=250)
            NightActor(0,MobKind.Radahn,p,pose,t is >=29 and <92 or >=239,size:1.17f,hit:t is >=13 and <=27 or >=183 and <=189 or >=251 and <=265?28:0);

        if(t<=27)
        {
            Trace(Stroke.Comet,301,start,first,18,t,12,1,3);
            FieldMark(Emblem.Portal,p,92,3,t);
            if(t>=12)StrokeTrail(p,first-start,t,3,Crystal,3,13);
        }
        if(t==27)
        {
            Impact(p,0xab5eff,174);
            BrokenCrown(p,7,10,.05f,15,Crystal,3,.012f,46);
        }
        for(int swing=0;swing<2;swing++)
        {
            int a=t-38-swing*20;
            if(a is < -7 or >19)continue;
            float sign=swing==0?-1:1;
            float direction=Down+sign*(-1.53f+3.08f*Part(a,0,8));
            Trace(Stroke.Flash,310+swing,p,p+Polar(direction,168*scale),15,a+7,7,9,5,
                turn:a<0?0:sign*.385f);
            if(a is >=0 and <=8)
            {
                FieldMark(Emblem.Cleave,p,164,4,a,direction-1.4f);
                for(int j=0;j<5;j++)Fire(p+Polar(direction,66*scale),direction+j*.062f,14+j*2,Scale,j%2==0?4:5,lifetime:45);
            }
            for(int i=0;i<5;i++)
            {
                var foot=At((swing==0?.25f:.11f)+i*.157f,.72f+Sin(i*PI*.25f)*.09f);
                Trace(Stroke.Solar,320+10*swing+i,foot-At(0,.44f),foot,10,a-i,8,5,4);
                if(a==8+i)Impact(foot,0xffc86c,58);
            }
        }
        if(t is >=76 and <118)
        {
            FieldMark(Emblem.Aura,p,117,3,t);
            if(t<88)Callout="重力牵引";
            if(t==78)
            {
                for(int j=0;j<42;j++)
                {
                    float theta=j*Tau/42;
                    var origin=p+Polar(theta,241*scale);
                    Fire(origin,theta+PI,11,Square,3,bloom:3,lifetime:19);
                }
            }
        }
        for(int j=0;j<8;j++)
        {
            int launch=119+j%3;
            if(t<86 || t>launch+16)continue;
            float theta=Tau*j/8;
            var orbit=peak+Polar(theta+Min(t-86,launch-86)*.049f,147*scale)*new Vector2(1,.70f);
            var rock=LerpBeat(first+Polar(theta,68*scale),orbit,t,86,14);
            if(t<launch)
            {
                FieldMark(Emblem.Orb,rock,20,3,t+j);
                FieldMark(Emblem.Ribbon,p,1,3,t,to:rock);
            }
            else
            {
                int a=t-launch;
                if(a==0)
                {
                    // Converge on the same earlier aim, then fan out with
                    // enough separation that the impact lanes stay legible.
                    var foot=Framed(pins[0]+At((j-3.5f)*.083f,.088f*Cos(theta)),.05f);
                    pins[4+j]=foot;
                    Fire(rock,0,0,Large,3,bloom:2,keepForPath:true,target:recipients[0],
                        lifetime:16,path:n=>Vector2.Lerp(rock,foot,n/16f)+At(.055f*Cos(theta),-.11f)*Sin(PI*n/16));
                }
                FieldMark(Emblem.Drop,pins[4+j],20,3,t);
                if(a==16)
                {
                    Impact(pins[4+j],0xae73ff,93);
                    BrokenCrown(pins[4+j],3,5,theta,12,Crystal,3,.019f,32);
                }
            }
        }
        for(int i=0;i<5;i++)
        {
            int startAt=i==4?183:154+i*6;
            int a=t-startAt,len=i==4?6:5;
            if(a< -8 || a>len+4)continue;
            var foot=real+At(i==4?0:(i%2==0?-.082f:.082f)*(1-i*.11f),0);
            var source=peak+At(i==4?0:(i%2==0?.105f:-.105f),0);
            var ghost=LerpBeat(source,foot,a,0,len);
            Trace(Stroke.Flash,350+i,source,foot,i==4?21:9,a+8,8,1,i==4?4:5,recipients[1]);
            if(i<4 && a>=0 && a<=len+1)
                NightActor(5+i,MobKind.RadahnEcho,ghost,a<4?3:5,i%2==0,size:1.03f,hit:16,target:false);
            if(a is >=0 && a<len)
            {
                Callout=i==4?"本体 · 下砸":$"残影 · {i+1}/4";
                FieldMark(Emblem.Ribbon,source,i==4?32:14,4,t,to:ghost);
            }
            if(a!=len)continue;
            Impact(foot,0xffdc8d,i==4?216:100);
            if(i<4)
            {
                for(int k=-1;k<=1;k+=2)Crest(foot,k<0?PI:0,1.4f,5,13,Needle,5,k*.011f,31);
            }
            else BrokenCrown(real,7,12,.12f,15,Star,4,-.019f,46);
        }
        if(t is >=189 and <=211)
        {
            // A glint at the exact point of each coming column.
            for(int j=0;j<18;j++)
            {
                if(j%6==1)continue;
                var foot=real+Polar(j*Tau/18,221*scale)*new Vector2(1.26f,.58f);
                int a=t-189-j%3;
                Trace(Stroke.Solar,370+j,foot-At(0,.41f),foot,11,a,11,7,4);
                if(a==11)Impact(foot,0xffe593,60);
            }
        }
        if(t is >=229 and <265)
        {
            if(t>=236)
            {
                FieldMark(Emblem.Ring,pins[2],85+(265-t)*2,4,t);
                Trace(Stroke.Comet,399,shot,pins[2],26,t-236,14,1,4);
            }
            FieldMark(Emblem.Spark,t<250?At(.88f,.23f):p,52+(t-229)*2,4,t);
            if(t>=250)StrokeTrail(p,pins[2]-shot,t,4,Star,4,12);
        }
        if(t is 265 or 270 or 275 or 280)
        {
            if(t==265)Impact(p,0xffc75a,320);
            BrokenCrown(p,8,11,.15f+(t-265)*.016f,19-(t-265)*.43f,
                t%2==0?Star:Rice,t%2==0?5:4,t%2==0?.018f:-.018f,30);
        }
    }
}
