using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    static readonly int[] jadePaint=[0xff4052,0x957bd7,0x4ae6cc,0xe2acff,0xfcc267,0xf6ffff,0x4dffad,0xff8ea2,0x07bb9b,0xb8fbbe];

    // Spin direction telegraphs the half to be cut. Give the regular
    // dodger a new goal before this attack enters its six-beat forecast.
    // This still respects allies, ordinary bullets, hit recovery and speed.
    const int JadeReturn=193,JadeBlow=116;
    Vector2 JadeRetreat(PlayRunner r)
    {
        bool back=LocalBeat>=JadeReturn;
        int age=LocalBeat-(back?JadeReturn:0);
        if(age>JadeBlow+4 || age<62)return r.Home;
        // On tall displays the crossing can take more than thirty ticks.
        // Approach the seam during the spin when the route would be too long
        // to wait for the flat blade. Preserve the normal walking speed.
        int lead=Math.Clamp((int)Ceiling(height*.48f/(18*scale))+6,30,54);
        if(age<JadeBlow-lead)return r.Home;
        float sign=back?-1:1, seam=height*(.5f+sign*.02f);
        float safe=seam-sign*Max(92*scale,height*.13f);
        float y=sign*(r.Pos.Y-seam)>-44*scale-PlayField.HitRadius
            ?safe-sign*150*scale:safe;
        return new(r.Pos.X,sign*(r.Home.Y-y)<0?r.Home.Y:y);
    }

    // 01:54.7 wind-up, 01:54.9 a fine cut through the mist, 01:55.9
    // release. The second slash inverts the plane into the upper half.
    void WineSlash(int u,bool back,Vector2 p)
    {
        float sign=back?-1:1;
        Callout=u<JadeBlow ? back?"温酒斩 · 避开上方":"温酒斩 · 避开下方"
            : back?"温酒斩 · 逆鳞":"温酒斩 · 断流";
        if(u<95)
        {
            FieldMark(Emblem.Cleave,p,111+8*(u-86),6,u,(back?.25f:3.39f)+.31f*(u-86));
            return;
        }
        int a=u-JadeBlow;
        // Opposite traversal points the normal into the threatened half.
        // This is an instantaneous cut, not a four-tick laser ignition.
        float r=.24f*height;
        var mid=p+Vector2.UnitY*(sign*r);
        Trace(Stroke.Jade,2700,mid-At(.5f*sign,0),mid+At(.5f*sign,0),
            r/scale,u-95,JadeBlow-95,5,6,instant:true);
        if(a==0)Impact(p,0x58ffcc,232);

        // Detached scales come off the seam in pairs from the centre out.
        // Stagger their openings; the half-screen hit itself ends at +4.
        if(a is <2 or >8)return;
        int cols=CountFor(19);
        for(int i=1;i<=cols;i++)
        {
            if(2+(i-1)*7/cols!=a)continue;
            float x=i*.492f/cols;
            for(int j=-1;j<=1;j+=2)
            {
                var tip=p+At(x*j,0);
                Fire(tip,sign*Down-j*sign*.55f,21,JadeArc,2,j*.016f,lifetime:31);
                if((i+(back?2:0))%5<2)continue;
                Fire(tip,-sign*Down+j*sign*(.32f+.21f*Cos(i*1.1f)),14+i%4,JadeArc,6,
                    -sign*j*.016f,bloom:2,lifetime:35);
                if(back)Fire(tip,-Down*sign,10,Rice,5,bloom:3,lifetime:34);
            }
        }
    }

    void Yuding(int t)
    {
        const float puppetSize=1.23f;
        bool back=t>=JadeReturn;
        int u=back?t-JadeReturn:t;
        int dir=back?-1:1;
        var ledge=At(.74f,.34f);
        var guard=At(.23f,.32f);
        var center=At(.50f,back?.48f:.52f);
        Vector2 p=back?guard:LerpBeat(At(1.15f,.76f),ledge,u,0,17)-At(0,.14f*Sin(PI*Part(u,0,17)));
        int pose=back?0:1;
        bool left=!back;
        float hit=0;
        if(u<62)
        {
            if(u<18)
            {
                if(back)
                {
                    Callout="回马 · 拖刀";
                    if(u is 1 or 8)
                    {
                        Impact(p,0x4efbd5,92);
                        Crest(p,.52f,1.49f,17,u==1?19:14,JadeArc,u==1?6:5,.013f,45,2);
                    }
                }
                else if(u>=9)
                {
                    FieldMark(Emblem.Cleave,p,125,6,u,1.6f+u*.13f);
                    if(u%2==1)StrokeTrail(p,At(-1,.1f),t,2,JadeArc,2,11);
                }
            }
            else
            {
                // The outward cut skims diagonally down. After changing
                // hands she hooks back up. The return pass is flatter.
                bool second=u>=40;
                int age=u-(second?40:18);
                var pivot=back?At(.82f,.48f):At(.23f,.69f);
                var start=second?pivot:back?guard:ledge;
                var finish=second?(back?At(.53f,.68f):At(.63f,.32f)):pivot;
                var axis=finish-start;
                left=axis.X<0;
                pose=age switch{<6=>2,<10=>3,<14=>4,<18=>5,_=>6};
                p=LerpBeat(start,finish,age,10,7);
                Callout=back?"拖刀 · 回身挑月":"偃月 · 两断";
                Trace(Stroke.Jade,2701+(second?1:0),start,finish,second?18:14,age,10,7,6);
                if(age is >=10 and <=17)
                {
                    hit=20;
                    FieldMark(Emblem.Cleave,p,127,2,u,AngleOf(axis)-1.14f);
                    if(age%2==0)StrokeTrail(p,axis,t,second?6:2,JadeArc,3,12);
                }
                if(age==17)
                {
                    Impact(p,0x4affb9,104);
                    Crest(p,AngleOf(-axis),2.85f,back?22:16,16,JadeArc,6,second?-.015f:.017f,30,2);
                }
            }
        }
        else if(u<86)
        {
            p=LerpBeat(back?At(.53f,.68f):At(.63f,.32f),center,u,62,16);
            Callout=back?"盘龙 · 将斩上方":"盘龙 · 将斩下方";
            // A live moving edge of the guandao, followed by its curved
            // wake. The other end of the pole can be crossed freely.
            int n=Math.Clamp(u-68,0,15);
            float turn=dir*Tau/16;
            float angle=(n-4)*turn;
            left=false;
            pose=16+(((n-4)*dir+16)%16);
            float radius=Min(width,height)*(back?.33f:.255f);
            var edge=p+Polar(angle,radius);
            Trace(Stroke.Jade,2703,p,edge,12,u-62,6,16,2,turn:turn);
            FieldMark(Emblem.Cleave,p,radius/scale,6,t,angle-(back?0:2.42f));
            if(u is >=68 and <84)
            {
                int count=back?6:4;
                for(int i=0;i<count;i++)
                    Fire(edge,angle+dir*(.35f+.099f*i),11+i*1.7f,i==0?JadeArc:Rice,i%2==0?6:5,
                        spin:dir*.014f,bloom:2,lifetime:28);
            }
        }
        else if(u<127)
        {
            p=center;
            pose=u switch { <90=>2,<93=>3,<96=>4,<100=>5,<108=>7,<113=>8,<116=>9,<121=>10,_=>6 };
            WineSlash(u,back,p);
        }
        else
        {
            // The red eye flash comes AFTER the seam. Sample the guest
            // once, then commit to the dash even if she changes direction.
            if(u==127)
            {
                var aim=AimAt(0,2730+(back?1:0),At(back?.69f:.31f,back?.68f:.35f));
                int side=aim.X< center.X?-1:1;
                pins[0]=Framed(aim+At(side*.13f,0),.14f,.285f,.70f);
            }
            var mark=pins[0];
            var raised=new Vector2(mark.X,.19f*height);
            var foot=new Vector2(mark.X,.74f*height);
            left=mark.X<center.X;
            Vector2 cut=mark-center;
            if(u<146)
            {
                Callout="回锋 · 赤眼追刀";
                pose=u switch { <133=>11,<138=>12,<142=>4,_=>5 };
                p=LerpBeat(center,mark,u,138,6);
                Trace(Stroke.Flash,2704,center,mark,21,u-127,11,7,0,recipients[0]);
                if(u<138)
                {
                    // Her forward eye moves twelve cells as she leans in.
                    float unit=NightUnit(MobKind.Yuding,new(pose,left,false,puppetSize,0));
                    int eyeX=pose==11?2:14;
                    FieldMark(Emblem.Spark,p+new Vector2(left?-eyeX:eyeX,-26)*unit,46,0,t);
                }
                else
                {
                    hit=23;
                    FieldMark(Emblem.Cleave,p,112,0,t,AngleOf(cut)-1);
                    if(u%2==0)StrokeTrail(p,cut,t,6,JadeArc,4,16);
                }
                if(u==144)Impact(mark,0xff364e,131);
            }
            else
            {
                Callout=u<166?"青龙 · 裂地":"断刃 · 归潮";
                p=u<=154?LerpBeat(mark,raised,u,146,8):LerpBeat(raised,foot,u,154,6);
                pose=u switch{<150=>3,<154=>13,<157=>14,<161=>15,<166=>5,_=>0};
                Trace(Stroke.Jade,2705,raised,new Vector2(mark.X,height),28,u-146,9,9,6);
                if(u is >=154 and <=161)
                {
                    hit=27;
                    FieldMark(Emblem.Cleave,p,144,6,t,left?1.18f:-.14f);
                }
                if(u==160)
                {
                    Impact(p,0x73ffd9,185);
                    BrokenCrown(foot,6,12,.13f,15,JadeArc,2,.016f,30,.38f);
                }
                // The slam's shock front runs along the floor in both
                // directions. On the reprise the shards fold back in.
                for(int j=0;j<12;j++)
                {
                    int a=u-160-j;
                    if(a<0 || a>7)continue;
                    foreach(int side in new[]{-1,1})
                    {
                        var point=foot+At(.081f*side*j,.13f);
                        if(point.X<0 || point.X>width || (j==0 && side<0))continue;
                        if(a==0)
                        {
                            FieldMark(Emblem.Spark,point,48,2,t);
                            for(int i=-2;i<=2;i++)
                                Fire(point,-Down+.17f*i,17+3*Abs(i),i==0?JadeArc:Rice,i%2==0?6:5,
                                    spin:back?-side*.031f:side*.017f,bloom:2,lifetime:back?26:37);
                        }
                    }
                }
                if(u>=166)
                {
                    var to=back?At(.52f,.32f):guard;
                    p=LerpBeat(foot,to,u,166,21)-At(0,.17f*Sin(PI*Part(u,166,21)));
                    left=to.X<foot.X;
                    pose=u<185?1:0;
                }
            }
        }
        NightActor(0,MobKind.Yuding,p,pose,left,size:puppetSize,hit:hit);
    }
}
