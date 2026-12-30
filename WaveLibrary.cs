using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    Vector2[]? stacks;
    void LibraryWave(WaveKind kind,int t)
    {
        if(kind==WaveKind.Fur)
        {
            // Two files of seven. Every member follows the leader's curve
            // and aims at the position at its own firing beat.
            for(int side=0;side<2;side++)
            {
                for(int i=0;i<7;i++)
                {
                    int age=t-i*3-side*7;
                    if(age is <0 or >50)continue;
                    float a=age*PI/50, x=-.035f+.52f*Sin(a);
                    var p=At(side==0?x:1-x,.13f+.38f*age/50+.08f*Sin(2*a));
                    bool volley=age is 12 or 29;
                    if(Mob(7*side+i,MobKind.Fur,p,age,1,volley) && volley)
                        Snipe(p,t+1,3,.14f,14,Rice,9);
                }
                int step=t-35-side*8;
                if(step<0)continue;
                var at=At(side==0 ? .28f:.72f,.22f-.3f*Max(0,1-step/10f)-.3f*Max(0,(t-90)/9f));
                if(Mob(20+side,MobKind.Sunflower,at,step,6,step%8<3) && step>=10 && step%8==2)
                    Ring(at,28,step*.12f,11,Medium,1);
            }
            return;
        }
        if(kind==WaveKind.Books)GreenStacks(t);
        else LaserStacks(t);
    }

    // 11:19.8-11:31 (new edition L). Green flashes mark the successive
    // anchors. The book stays at its anchor; neighbouring rings interleave.
    void GreenStacks(int t)
    {
        if(t==0)
        {
            var rng=new Random(Seed);
            int[] columns=[0,1,2,3,4,5];
            rng.Shuffle(columns);
            stacks=new Vector2[6];
            for(int i=0;i<6;i++)
                stacks[i]=At(.09f+columns[i]*.164f+.022f*(rng.NextSingle()-.5f),
                    .12f+.23f*rng.NextSingle());
        }
        for(int i=0;i<6;i++)
        {
            int age=t-7*i;
            if(age<0)continue;
            var p=stacks![i];
            if(age<4)
            {
                Mark(p,5-age,6);
                if(age==0)Fire(p,0,0,Large,6,size:6,bloom:4,lifetime:4);
                continue;
            }
            int pulse=(age-4)%18;
            Mob(i,MobKind.GreenBook,p,age,0,pulse<5);
            if(t>=106 || pulse>2)continue;
            // Dense concentric triplets with an angular offset between pages.
            float turn=phase+i*.81f+(age/18)*.171f*(i%2==0?1:-1);
            Ring(p,22,turn+.046f*pulse,12+pulse*1.75f,Small,6);
        }
    }

    // 12:01-12:22. Red volumes cast two overlapping disks. Four additional
    // emitters spool up separately, then put down stationary vertical beams.
    void LaserStacks(int t)
    {
        for(int side=0;side<2;side++)
        {
            var p=At(side==0 ? .115f:.885f,.207f);
            int a=t%95;
            if(t<193)Mob(side,MobKind.RedBook,p,t,0,a<8);
            if(t<190 && a is 1 or 3 or 5)
                Ring(p,48,.035f*side+.01f*a,13.6f,Small,1);
        }
        for(int i=0;i<4;i++)
        {
            int launch=i switch {0 or 3=>40,1=>52,_=>59};
            int age=t-launch;
            if(age<0 || age>146)continue;
            var p=At(i switch {0=>.09f,1=>.31f,2=>.69f,_=>.91f},i is 0 or 3 ? .15f:.22f);
            int a=age%72;
            Mob(i+2,MobKind.RedBook,p,age,0,a<45 && age<136);
            if(a==0 && age<136)Fire(p,0,0,Large,9,size:7,bloom:7,lifetime:10);
            if(a<18 && age<136)
            {
                float angle=(i%2==0?1:-1)*a*.156f;
                Ring(p,10,angle,13.4f,Needle,9);
            }
            if(a<57 && age<136)
                Beam(p,Down,0,16*scale,a,16,38,ink:1,emitter:i);
        }
    }
}
