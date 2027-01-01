using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    static readonly int[] metyrPaint=[0xe6bfff,0xb284ff,0x89cfff,0xff9ab5,0xffd17e,0xfff9ef,0xa2f0ec,0xffc0da,0xff9163,0x865cf0];
    const float MotherSize=1.21f;
    const int JetStart=254, JetPeriod=152;
    const float JetTurn=-Tau/JetPeriod;
    Vector2 Pole=>At(.5f,.452f);
    float MotherUnit=>Math.Clamp(2*MotherSize*scale,1,6);
    static float JetAxis(int t)=>.065f+JetTurn*Max(t-JetStart,0);

    // The far tip of a rotating jet travels faster than a runner. Seek an
    // orbit inside the reachable radius, split into two packs by the nearest
    // side of the axis. This is a preference, not a forced displacement.
    Vector2 MetyrLane(int index,PlayRunner runner)
    {
        if(LocalBeat<215 || LocalBeat>=JetStart+JetPeriod)return runner.Home;
        float axis=JetAxis(LocalBeat);
        var v=runner.Pos-Pole;
        float side=Vector2.Dot(v,Polar(axis+Down,1))<0?-1:1;
        float lean=((index%3)-1)*.42f;
        float orbit=Min((207+38*(index%2))*scale,Min(height*.345f,width*.36f));
        return Pole+Polar(axis+side*Down+lean+(LocalBeat<JetStart?0:6*JetTurn),orbit);
    }

    // Each joint is measured from the same pivot as the pixel cel. The
    // fingerprint is the muzzle. The orb rides between the two tail-fingers.
    internal static (int X,int Y) Fingerprint(int pose)=>pose switch
    {
        1=>(28,5), 2=>(8,-13), 3=>(25,-13), 4=>(18,-18),
        5=>(18,-10), 6=>(5,-9), 7=>(-16,-8), 8=>(24,17), _=>(16,-16)
    };
    internal static (int X,int Y) TailCup(int pose)=>pose switch
    {
        1=>(-21,-30),2=>(-9,-33),3=>(-16,-37),4=>(-10,-41),
        5 or 9 or 10=>(0,-43),6=>(-4,-36),7=>(9,-33),8=>(-23,-30),_=>(-17,-38)
    };

    void Metyr(int t)
    {
        var entrance=At(.25f,.405f);
        var perch=At(.46f,.398f);
        var landing=At(.64f,.68f);
        var floatAt=Pole+new Vector2(0,43*MotherUnit);
        var p=t switch
        {
            <20=>LerpBeat(At(.14f,-.21f),entrance,t,2,18),
            <91=>LerpBeat(entrance,perch,t,51,40),
            <178=>perch-At(0,.055f*(Part(t,94,12)-Part(t,123,14))),
            <211=>LerpBeat(perch,landing,t,178,33)-At(0,.255f*Sin(PI*Part(t,178,33))),
            <406=>LerpBeat(landing,floatAt,t,219,25),
            <433=>LerpBeat(floatAt,At(.47f,.675f),t,406,27)-At(0,.265f*Sin(PI*Part(t,406,27))),
            _=>LerpBeat(At(.47f,.675f),At(.47f,.48f),t,438,19)
        };
        bool spin=t is >=178 and <208 or >=409 and <429;
        int drift=(t-240)/7%4;
        int pose=spin?6+t/3%2:t switch
        {
            <20=>2, <25=>8, <30=>1, <80=>3, <89=>0, <98=>4, <126=>5,
            <138=>4, <178=>3, <216=>8, <225=>1, <233=>0, <240=>4,
            <409=>drift==1?9:drift==3?10:5, <438=>8, <446=>1, _=>0
        };
        bool left=spin && t%12<6;
        bool contact=t is >=8 and <=21 or >=188 and <=212 or >=420 and <=435;
        // Her fork holds the pole steady while her lower limbs sway under it.
        float suspension=(Part(t,240,14)-Part(t,392,14))*MotherUnit;
        p+=new Vector2(4*Sin((t-240)*.114f),12+2*Cos((t-240)*.183f))*suspension;
        NightActor(0,MobKind.Metyr,p,pose,left,size:MotherSize,hit:contact?32:0);
        var (fx,fy)=Fingerprint(pose);
        var (tx,ty)=TailCup(pose);
        var muzzle=p+new Vector2(fx,fy)*MotherUnit;
        var orb=t is >=240 and <406?Pole:p+new Vector2(left?-tx:tx,ty)*MotherUnit;
        Callout=t switch
        {
            <29=>"伏水 · 叩指", <83=>"指纹光束 · 横扫", <108=>"双指托星", <140=>"虚幻小宇宙 · 升起",
            <178=>"星壳破裂 · 指光追击", <219=>"回旋扑击", <254=>"引力聚合 · 靠近内圈",
            <406=>"双极喷流 · 跟随旋转", <433=>"星核收束", <452=>"指母坠地",_=>""
        };

        for(int j=0;j<3;j++)
        {
            int impact=j==0?20:j==1?211:433;
            var at=j==0?entrance:j==1?landing:At(.47f,.675f);
            int age=t-impact;
            if(age is >=-13 and <0)FieldMark(Emblem.Ring,at,69-2*age,2,age+13);
            if(age==0)
            {
                Impact(at,0xe4d4ff,178);
                BrokenCrown(at,6,11,.31f+j*.13f,16,Scale,2,-.011f,36);
            }
            if(age==6)
            {
                for(int i=0;i<CountFor(26);i++)
                    Fire(at,-Down+Sin(i*2.4f)*1.48f,13+i%7,GravityStone,i%2==0?1:7,
                        gravity:.84f,bloom:1,lifetime:41);
            }
        }
        if(spin && t%2==0)
        {
            FieldMark(Emblem.Cleave,p,91,0,t,t*.31f);
            for(int k=0;k<4;k++)Fire(p,t*.41f+k*Down,12,Star,1,spin:.028f,bloom:1,lifetime:30);
        }

        // One physical fingertip drags a ray along the water. The travelling
        // line of delayed splashes stays behind even once she lifts her head.
        if(t is >=30 and <80)
        {
            float k=Part(t,42,37);
            var toe=At(1.01f-k*1.05f,.824f+.11f*Sin(k*PI));
            Trace(Stroke.Solar,5100,muzzle,toe,11,t-30,12,38,7);
            FieldMark(Emblem.Portal,muzzle,18+Min(12,t-30)*1.55f,7,t);
            if(t>=42 && t%2==0)
            {
                Impact(toe,0xffc2d5,49);
                for(int j=-3;j<=3;j++)
                    Fire(toe,-Down+j*.235f,13+(j+3)%3*3,j==0?GravityStone:Rice,j==0?1:7,
                        waitAt:0,hold:6,gravity:.34f,bloom:6,lifetime:46);
            }
        }

        if(t>=82)
        {
            float size=16*Part(t,82,11)+63*(Part(t,234,20)-Part(t,398,10));
            // During the sweep the pole stays absolutely still as the arms
            // rotate. It uses one collision disc, separate from the body.
            FieldMark(Emblem.Abyss,orb,size,4,t,JetAxis(t));
            if(t is >=240 and <408)
                Trace(Stroke.Gravity,5110,orb,orb+Vector2.UnitX,Max(1,size-3),t-240,11,157,0);
        }
        if(t is >=107 and <178)PocketStars(t);
        if(t is >=138 and <174)
        {
            if(t==138)
            {
                AimAt(31,5101,At(.63f,.74f),pad:.08f);
                var delta=pins[31]-muzzle;
                pins[31]=muzzle+(delta.LengthSquared()<1?Vector2.UnitY:Dir(delta))*(width+height);
            }
            Trace(Stroke.Solar,5101,muzzle,pins[31],10,t-138,15,21,7,recipients[31]);
            FieldMark(Emblem.Portal,muzzle,Min(40,8+(t-138)*2),7,t);
        }
        if(t is >=241 and <406)PolarJets(t);
    }

    void PocketStars(int t)
    {
        // An irregular staggered constellation, with a path between groups.
        // Each cluster gets its own portal, rising star and delayed detonation.
        int cols=TightField?5:WideField?11:9;
        int rows=TightField?3:4;
        for(int i=0;i<cols*rows;i++)
        {
            int row=i/cols, col=i%cols;
            if((col+row*2)%cols==1 || row==0 && Abs(col+.5f-cols*.5f)<1.25f)continue;
            int age=t-107-i*7%15;
            if(age is <0 or >55)continue;
            float u=(col+.52f+.239f*Sin(i*2.138f+row*2.1f))/cols;
            float v=.23f+.605f*(row+.21f*Cos(2.4f*i))/(rows-1);
            var dest=At(u,v);
            // Avoid a hidden blast beneath the lowered head or the abdomen.
            if(Vector2.DistanceSquared(dest,At(.46f,.398f))<116*116*scale*scale)continue;
            var pit=dest+At(.012f*Sin(i*7),.128f);
            float rise=Part(age,9,15);
            var center=Vector2.Lerp(pit,dest,rise*(2-rise));
            float radius=(TightField?41:56)+9*Sin(i*6.813f);
            FieldMark(Emblem.Pocket,center,radius,4,age,i*2.4f,pit);
            // A one-pixel segment with round ends is the expanding blast.
            // The solver can see it in advance, without a live hitbox on rise.
            if(age>=24)Trace(Stroke.Gravity,5200+i,dest,dest+Vector2.UnitX,radius,age-24,20,6,4);
            if(age==44)
            {
                int n=TightField?5:11;
                for(int j=0;j<n;j++)
                {
                    float a=i*2.4f+Tau*j/n;
                    Fire(dest,a,14+j%3*1.9f,j%4==0?GravityStone:Star,j%4==0?1:4,(i%2==0?1:-1)*.018f,
                        bloom:2,lifetime:29);
                }
            }
        }
    }

    void PolarJets(int t)
    {
        int age=t-JetStart;
        float direction=JetAxis(t);
        float reach=Vector2.Distance(Pole,At(0,1));
        for(int j=0;j<2;j++)
        {
            var axis=Polar(direction+j*PI,1);
            Trace(Stroke.Gravity,5300+j,Pole,Pole+axis*reach,22,age+13,13,JetPeriod,0,
                turn:age<0?0:JetTurn);
            // When a jet scrapes the lower edge it throws up debris exactly
            // there. At other angles the beam has no secondary emitter.
            if(age<0 || axis.Y<.52f)continue;
            var foot=Pole+axis*((height-1-Pole.Y)/axis.Y);
            if(foot.X<0 || foot.X>=width)continue;
            FieldMark(Emblem.Ember,foot,91,0,t);
            if(t%3==0)
            {
                Impact(foot,0xebcdff,114);
                for(int k=-3;k<=3;k++)
                    Fire(foot,-Down+k*.27f,18+(k+3)%4*2,GravityStone,k%2==0?1:0,gravity:.5f,bloom:2,lifetime:44);
            }
        }
        // A finite cloud spirals in and is slung out by the passage of each
        // jet. All positions, including the release, are solver-predicted.
        for(int stream=0;stream<2;stream++)
        {
            int start=JetStart+stream*(JetPeriod/2);
            int row=t-start;
            if(row is <0 or >15 || row%5!=0)continue;
            int count=CountFor(13);
            for(int i=0;i<count;i++)
            {
                float a=Tau*i/count+row*.077f;
                float far=scale*(380+35*(i%5));
                float near=scale*(102+row*2);
                var root=Pole;
                Vector2 Orbit(int k)
                {
                    float d=Part(k,0,26);
                    var point=root+Polar(a-d*1.56f,far+(near-far)*d);
                    return point+Polar(a-1.96f,Max(0,k-26)*17*scale);
                }
                Fire(Orbit(0),0,0,GravityStone,i%3==0?7:1,bloom:7,lifetime:57,path:Orbit,keepForPath:true);
            }
        }
    }
}
