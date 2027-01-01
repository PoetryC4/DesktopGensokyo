using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    internal const int DregIntro=74, DregLand=28, DregPress=45, DregDelay=5;
    internal const int DregFirst=DregIntro+214, DregPull=DregIntro+280, DregStride=22;
    internal Vector2 DregCrater=>At(.50f,.62f);
    internal Vector2 DregOrb { get; private set; }
    internal float DregCompression { get; private set; }
    internal readonly record struct Scar(Vector2 Start,Vector2 End,int Hit)
    {
        internal Vector2 Point(float progress)=>Vector2.Lerp(Start,End,Math.Clamp(progress,0,1));
    }
    internal readonly List<Scar> DregCuts=new(3);

    // Two distinct contacts, each followed by a five-tick compression.
    // The hand comes back up BETWEEN contacts. The second blow strikes
    // the same crater, with a wider ring and offset gaps.
    void DregDescent(int t)
    {
        if(t==0)DregCuts.Clear();
        var floor=DregCrater;
        float grip=NightUnit(MobKind.Dregs,new(0,false,false,1.23f,0))/2.46f;
        var brace=floor+new Vector2(92,-72)*grip;
        var apex=At(.59f,.415f);
        int pose=t switch
        {
            <23=>9,<26=>10,<28=>11,<34=>12,<37=>11,<39=>10,
            <42=>9,<44=>10,<45=>11,<54=>13,<59=>11,<63=>6,_=>8
        };
        float plunge=BeastStep(t,21,7);
        Vector2 p=t switch
        {
            <21=>HollowLeg(At(.68f,-.25f),apex,t,0,16)-At(0,.02f*Sin(PI*BeastStep(t,16,5))),
            <28=>Vector2.Lerp(apex,brace,plunge*plunge),
            <34=>brace,
            <40=>HollowLeg(brace,apex,t,34,40),
            <45=>HollowLeg(apex,brace,t,41,45),
            <54=>brace+At(0,.018f),
            _=>HollowLeg(brace+At(0,.018f),At(.2f,.30f),t,55,DregIntro)-At(0,.132f*Sin(PI*BeastStep(t,55,19)))
        };
        NightActor(0,MobKind.Dregs,p,pose,size:1.23f);
        var lifted=p+new Vector2(-94,-116)*grip;
        float press=t switch
        {
            <28=>BeastStep(t,22,6),
            <34=>1,
            <40=>1-BeastStep(t,34,6),
            _=>BeastStep(t,41,4)
        };
        DregOrb=Vector2.Lerp(lifted,floor,press);
        DregCompression=press;
        if(t<20 && t%3==0)
            for(int j=0;j<8;j++)
            {
                float a=Tau*j/8+t*.1f;
                Fire(DregOrb+Polar(a,153*scale),a+PI,16,Square,j%3==0?8:0,bloom:3,lifetime:9);
            }
        CraterPulse(t-DregLand,false);
        CraterPulse(t-DregPress,true);
    }

    void CraterPulse(int age,bool second)
    {
        if(age< -6 || age>DregDelay+8)return;
        var from=DregCrater;
        Mark(from,-age);
        if(age==0)Impact(from,0xbd233a,142);
        if(age<0)return;
        int total=second?12:8;
        float radius=(second?262:139)*scale;
        for(int j=-1;j<total;j++)
        {
            float a=Tau*(j+(second?.5f:0))/total;
            var foot=j<0?from:from+Polar(a,radius)*new Vector2(1.32f,.62f);
            if(j>=0 && j%4==1)continue;
            Beam(foot,-Down+(j<0?0:.17f*Cos(a)),0,(j<0?40:16)*scale,age,DregDelay,6,
                length:(j<0?259:115+27*(j%3))*scale,ink:0,emitter:(second?6240:6210)+j);
            if(age==DregDelay)Impact(foot,j<0?0xff394f:0xb62341,j<0?(second?346:261):84);
        }
        if(age!=DregDelay && age!=DregDelay+3)return;
        int n=HollowCount(second?74:51);
        for(int j=0;j<n;j++)
        {
            if((j+(second?4:0))%12<3)continue;
            float a=Tau*(j+.5f)/n;
            Fire(from,a,(age==DregDelay?21:13)+j%3*2,
                j%3==0?Flame:Square,j%3==0?8:0,spin:(second?-1:1)*.014f,lifetime:48);
        }
    }

    // The three scythe strokes lay down a permanent trace for this combo.
    // Each aim is sampled once. Keep the staff locked to the third root
    // until the pull, even if its original target crosses the screen.
    internal Vector2 DregRoot=>At(.5f,.37f);
    void DregReap(int t)
    {
        int delta=t-DregFirst;
        int pass=Math.Clamp((delta+12)/DregStride,0,2);
        int a=delta-pass*DregStride;
        var plant=DregRoot-new Vector2(40,29)*NightUnit(MobKind.Dregs,new(0,false,false,1.1f,0));
        int release=t-DregPull;
        int pose=release switch
        {
            >=12=>0,>=6=>2,>=0=>14,>=-5=>15,
            _=>a switch { <-6=>14,<-3=>1,<0=>3,<6=>4,_=>pass==2?4:2 }
        };
        Vector2 p=HollowLeg(At(.72f,.28f),plant,t,DregIntro+185,DregFirst-14);
        if(a<0)p-=At(0,.056f*Sin(PI*BeastStep(a,-11,11)));
        if(release>=0)p+=At(-.054f*BeastStep(release,0,5),-.09f*Sin(PI*BeastStep(release,0,14)));
        NightActor(0,MobKind.Dregs,p,pose,charging:pose is 1 or 14 or 15,size:1.10f);

        if(a==-10)
        {
            var group=LockOn(8800+pass);
            // Bias each swing toward a different sector. Aim into that
            // sector, so three targets together cannot erase the pattern.
            float x=pass switch{0=>.10f,1=>.90f,_=>.50f};
            if(!group.IsEmpty)x+=Math.Clamp(group[pass%group.Length].Position.X/width-x,-.11f,.11f);
            DregCuts.Add(new(DregRoot,At(x,pass==2?1.08f:.96f),t+10));
        }
        if(a==0)Impact(DregRoot,0xe7273d,173);
        if(release==0)Impact(DregRoot,0xff534d,349);
        for(int i=0;i<DregCuts.Count;i++)ScarletFissure(i,DregCuts[i],t);
    }

    void ScarletFissure(int i,Scar scar,int t)
    {
        int age=t-scar.Hit;
        int pull=t-DregPull;
        var v=scar.End-scar.Start;
        float angle=Atan2(v.Y,v.X);
        int key=6400+100*i;
        if(age is >=-10 and <=10)
        {
            // A rake races along the ground, then fades to an inert scar.
            float u=Math.Clamp(age/9f,0,1);
            Beam(scar.Start,angle,0,13*scale,age+10,10,11,
                length:v.Length()*(age<0?1:Max(.05f,u)),ink:8,emitter:key);
            if(age>=0)
            {
                var tip=scar.Point(u);
                if(age%2==0)Impact(tip,0xcb1031,75);
                for(int k=-1;k<=1;k+=2)
                for(int j=0;j<3;j++)
                    Fire(tip,angle+k*(1.02f+j*.19f),11+j*3,j==0?Flame:Square,
                        j%2==0?0:8,spin:k*.018f,bloom:2,lifetime:27);
            }
        }
        if(pull is < -10 or >=8)return;
        Beam(scar.Start,angle,0,22*scale,pull+10,10,8,length:v.Length(),ink:0,emitter:key+1);
        for(int j=1;j<=6;j++)
        {
            var at=scar.Point(j/6.5f);
            float lean=(i-1)*.085f;
            Beam(at,-Down+lean,0,14*scale,pull+10,10,8,length:(126+39*((i+j)%3))*scale,
                ink:j%2==0?0:8,emitter:key+2+j);
            if(pull!=0)continue;
            Impact(at,0xff2447,96);
            int n=HollowCount(11);
            for(int k=0;k<n;k++)
            {
                float arc=Tau*(k+j*.25f)/n;
                Fire(at,arc,k%3==0?19:10,k%2==0?Flame:Square,
                    k%3==0?8:0,spin:i%2==0?.021f:-.021f,bloom:3,lifetime:34);
            }
        }
    }
}
