using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    static readonly int[] ghostPaint=[0x83ff45,0x38bc54,0x73ff9a,0x53d982,0x69ed38,0xcaffbb,0x98ff48,0x5dfa9d,0x48d838,0x59f56d];

    // Both storms fill the four corners. Walk the perimeter of the screen,
    // project onto the ellipse and steer each stream between these two rails.
    // No offscreen or returning particle cuts a chord across the safe zone.
    void OutsideSquall(Vector2 hub,Vector2 axes,int life,bool lightning)
    {
        int count=Math.Clamp((width+height)/17,72,210);
        int layers=Math.Clamp((int)(axes.Length()*.017f),7,16);
        var screen=new Vector2(width,height);
        float speed=Min(.010f,scale*14/Max(width,height));
        for(int j=0;j<layers;j++)
        for(int i=0;i<count;i++)
        {
            float u=(i+j*.42f)/count;
            float band=(j+.5f)/layers;
            // Thunder follows the eye; flames surge away from the hot rim.
            float flow=speed*(lightning?.55f+.43f*band:-.26f);
            Vector2 Track(int n)
            {
                // The outward ripples are staggered; spacing is most dense
                // near the charged wall. Bullets persist for the whole cast.
                float a=(u+n*flow)*4;
                a-=4*Floor(a/4);
                Vector2 edge=a switch
                {
                    <1=>new(a,0), <2=>new(1,a-1), <3=>new(3-a,1), _=>new(0,4-a)
                };
                var span=edge*screen-hub;
                float rim=1/(span/axes).Length();
                float r=lightning
                    ?band+.38f/layers*Sin(n*.62f+u*Tau*9-band*9)
                    :band+.68f*band*(1-band)*Sin(n*.52f+u*Tau*7-band*5);
                return hub+span*(rim+(1-rim)*r);
            }
            var kind=lightning?Rice:WispFire;
            int tint=lightning?(j%3==1?9:3):(j%3==1?2:6);
            Fire(Track(0),0,0,kind,tint,lifetime:life,path:Track,keepForPath:true);
        }
    }

    // Clip 05:30–05:35 / 06:33–06:39: cast upward, suspend one ring, hammer
    // its footprint into the ground. Big burns outside; small burns inside.
    internal const int WheelFirst=86, WheelSecond=238, WheelStride=49;
    internal const int WheelLift=10, WheelDrop=27, WheelHit=31, WheelEnd=47;
    internal float WheelUnit=>Min(2*scale*1.18f,1.85f);
    internal Vector2 WheelHub=>At(.50f,.54f);
    internal Vector2 WheelAxes(bool outer)=>outer?At(.38f,.37f):At(.204f,.217f);
    internal static int WheelTime(int t,out bool outer)
    {
        int turn=t-(t<WheelSecond?WheelFirst:WheelSecond);
        outer=turn<WheelStride;
        return outer?turn:turn-WheelStride;
    }

    // Follow the safe side from the wind-up, when the first stroke is visible.
    // Visitors still choose movement and resolve contact in the normal solver.
    Vector2 WheelRetreat(int index,PlayRunner r)
    {
        int turn=WheelTime(LocalBeat,out bool outer);
        if(turn is <0 or >=WheelEnd)return r.Home;
        var bearing=(r.Home-WheelHub)/WheelAxes(outer);
        var radial=bearing.Length()>.1f?Dir(bearing):Polar(Tau*index/Max(1,runners.Length),1);
        return WheelHub+WheelAxes(outer)*radial*(outer?.41f:1.78f);
    }

    void WheelStrike(int turn,bool outer,Vector2 p)
    {
        var span=WheelAxes(outer);
        var hub=WheelHub;
        Callout=outer?"大火轮 · 圈外焚场":"小火轮 · 圈内冲天";
        // Ground trace and hit test always share the same closed perimeter.
        BrokenLoop(Stroke.Flame,440,hub,span,1,48,0,0,7,turn,WheelHit,WheelEnd-WheelHit,6);
        if(turn<WheelHit)
        {
            float rise=Part(turn,0,WheelLift);
            float drop=Part(turn,WheelDrop,WheelHit-WheelDrop);
            var top=Vector2.Lerp(p,hub-At(0,.31f),rise);
            var center=Vector2.Lerp(top,hub,drop*drop);
            var radius=span*new Vector2(.12f+.88f*rise,.08f+.13f*rise+.79f*drop*drop);
            FieldMark(Emblem.Ring,center,1,6,turn,to:radius);
            for(int j=0;j<2;j++)
            {
                var ball=center+radius*Polar(turn*.43f+PI*j,1);
                FieldMark(Emblem.Gem,ball,12,6,turn);
                if(turn<WheelLift)FieldMark(Emblem.Ribbon,p,3,6,turn,to:ball);
            }
        }
        if(turn!=WheelHit)return;
        const int life=WheelEnd-WheelHit;
        for(int j=0;j<12;j++)Impact(hub+span*Polar(Tau*j/12,1),0x7aff4b,68);
        if(outer)
        {
            OutsideSquall(hub,span,life,false);
            return;
        }
        // The small ring has a solid core and rising curls of ghost fire.
        // Every orbit remains inside the cast instead of spilling over the rim.
        Fire(hub,0,0,Large,6,lifetime:life);
        int bands=Math.Clamp((int)(span.Length()/33),5,13);
        for(int j=1;j<=bands;j++)
        {
            int count=j*7;
            for(int i=0;i<count;i++)
            {
                float a=Tau*i/count+.31f*j;
                float r=(j-.38f)/bands;
                Vector2 Curl(int n)=>hub+span*Polar(a+n*(.105f-.045f*r),r+.33f/bands*Sin(4*a+n*.63f-r*6));
                Fire(Curl(0),0,0,WispFire,j%2==0?2:6,lifetime:life,path:Curl,keepForPath:true);
            }
        }
    }
}
