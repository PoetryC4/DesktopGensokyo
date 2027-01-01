using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    // Ground strikes are rendered below the actors using the same beam
    // segments. Only actual rays use the standard glowing laser material.
    internal static bool GroundStrike(PlayField f,PlayBeam b)=>f.CurrentWave.Kind switch
    {
        WaveKind.Wolves=>f.LocalBeat>=190,
        WaveKind.Moth=>b.Sustain!=1,
        WaveKind.Dregs=>f.LocalBeat<PlayField.DregIntro ||
            (f.LocalBeat>=PlayField.DregFirst-10 && b.WidthAt(0)>0),
        _=>false
    };

    static void DrawDregRift(Graphics g,PlayField f)
    {
        int t=f.LocalBeat;
        if(t<0 || t>=f.CurrentWave.Beats)return;
        float s=f.PixelScale;
        using var pen=new Pen(Color.White);
        using var brush=new SolidBrush(Color.White);
        void Stroke(Vector2 a,Vector2 b,int color,int opacity,float width)
        {
            pen.Color=Rgb(color,Math.Clamp(opacity,0,255));
            pen.Width=Max(1,Round(width*s));
            g.DrawLine(pen,Round(a.X),Round(a.Y),Round(b.X),Round(b.Y));
        }
        void Disc(Vector2 point,float x,float y,int color,int alpha)
        {
            brush.Color=Rgb(color,Math.Clamp(alpha,0,255));
            g.FillEllipse(brush,Round(point.X-x),Round(point.Y-y),Max(1,Round(2*x)),Max(1,Round(2*y)));
        }
        Vector2 V(float a)=>new(Cos(a),Sin(a));

        // Rust flakes become weightless before the pull. At the release
        // they fly upward with fragments of the floor, then rain back down.
        void Debris(Vector2 foot,int key,int age,int n,float force)
        {
            if(age is < -9 or >18)return;
            for(int j=0;j<n;j++)
            {
                int h=(j*179+key*53)%151;
                float u=Max(0,age),vy=10+h%17,dx=h%13-6;
                float lift=age<0?(age+9)*(h%4+1):9*(h%4+1)+u*vy-u*u*1.52f;
                if(lift<=0)continue;
                var at=foot+new Vector2(h%67-33+u*dx,-lift)*s*force;
                var edge=V(h+t*.48f)*(3+h%9)*s;
                Stroke(at-edge,at+edge,0x180f22,231,h%6+4);
                Stroke(at+edge,at,0xb75143,233,h%3+2);
                Stroke(at-edge,at-edge*.27f,0xffac71,215,1);
            }
        }

        // Flare the same shafts that collision uses. Frayed edges frame the
        // pale hit cores, with thin falling cinders after the hit has ended.
        void Pillars(int age)
        {
            if(age is < -5 or >7)return;
            foreach(var b in f.Beams)
            {
                if(b.Axis.Y>-.97f)continue;
                Vector2 foot=b.Origin;
                float h=age<0?(.08f+.023f*(5+age)):Min(1,(age+2)*.42f)*Min(1,(8-age)*.24f);
                float r=b.Radius;
                Disc(foot,r*2.6f,r*.61f,0xff324f,age<0?50+10*(age+5):141);
                if(age<0)
                {
                    // Tell the full footprint, including the taller centre.
                    Stroke(foot,foot+b.Axis*b.Length,0xff522e,160,3);
                    Stroke(foot,foot+b.Axis*b.Length,0xffde94,225,1);
                    continue;
                }
                float live=b.WidthAt(0);
                Vector2 point=foot+b.Axis*b.Length;
                Vector2 side=new(-b.Axis.Y,b.Axis.X);
                Stroke(foot,point,0xff4027,101,live*2/s);
                for(int k=0;k<8;k++)
                {
                    float turn=Sin(k*7.71f+t*1.42f+foot.X);
                    Vector2 start=point+b.Axis*b.Length*(-.25f+k*.02f)+side*(k-4)*r*.29f;
                    var tip=point+b.Axis*(turn*.16f*b.Length)+side*(k-4+turn)*r*.41f;
                    var mid=Vector2.Lerp(start,tip,.68f);
                    Stroke(start,mid,0xc41230,169,8);
                    Stroke(mid,tip,0xff7a48,212,3);
                }
                Stroke(foot,point,0xffd995,190,Max(2,live/s));
                // The rim breaks up into tapered tongues. The lighter
                // strip between them stays as wide as the live hit test.
                for(int k=-4;k<=4;k++)
                {
                    float off=k*.25f;
                    float chop=.81f+.19f*Sin(k*12.7f+age*2.45f+foot.X);
                    Vector2 bottom=foot+side*off*(live+.34f*r);
                    Vector2 tip=bottom+b.Axis*b.Length*chop*h+side*(r*.27f*Sin(11*k+age*2.79f));
                    for(int part=0;part<5;part++)
                    {
                        float z=part*.2f;
                        var a=Vector2.Lerp(bottom,tip,z);
                        var b2=Vector2.Lerp(bottom,tip,z+.21f);
                        Stroke(a,b2,Abs(k)>2?0xff233a:0xff713f,202,(1-z)*r*.82f/s);
                        if(Abs(k)<=2)Stroke(a,b2,k==0?0xfffce3:0xffce8e,209,(1-z)*r*.5f/s);
                    }
                }
                for(int band=0;band<6;band++)
                {
                    float z=band/6f;
                    Stroke(Vector2.Lerp(foot,point,z),Vector2.Lerp(foot,point,z+.18f),
                        0xf91047,51-band*7,(4-3*z)*r/s);
                }
                for(int j=-3;j<=3;j++)
                {
                    int phase=(age*5+j*7+42)%13;
                    Vector2 low=foot+new Vector2(r*j*.45f,0);
                    Vector2 high=point+new Vector2(r*j*.38f,(phase-5)*s*5);
                    Stroke(low,high,j%2==0?0xff2040:0xfb685c,135,5);
                    if(j%2==0)
                    {
                        var mid=Vector2.Lerp(low,high,.41f)+new Vector2(j*r*.34f,0);
                        Stroke(mid,high,0x410d23,184,8);
                        Stroke(low,mid,0x5c1525,161,4);
                    }
                }
                Stroke(foot,point,0xffedc5,224,Max(3,live*.44f/s));
            }
        }

        if(t<PlayField.DregIntro)
        {
            int land=t<37?PlayField.DregLand:PlayField.DregPress;
            int age=t-land;
            int burst=age-PlayField.DregDelay;
            var floor=f.DregCrater;
            float u=f.DregCompression;
            float radius=s*(70+Min(15,t)*2)*(1+.03f*Sin(t*1.3f));
            if(t>45)radius*=Max(0,(52-t)/7f);
            float w=radius*(1+u*.31f),h=radius*(1-.66f*u);
            var ball=f.DregOrb;
            if(t<51)
            {
                // Ragged miniature eclipse cupped by the left claw. The
                // black centre survives the first impact and is raised again.
                for(int i=5;i>=1;i--)Disc(ball,w+i*8*s,h+i*7*s,0xff142b,9+3*(6-i));
                Disc(ball,w,h,0xa3132a,246);
                Disc(ball,w*.91f,h*.91f,0x240d21,255);
                Disc(ball,w*.77f,h*.77f,0x100d19,255);
                Vector2 Rim(float a,float r)=>ball+new Vector2(Cos(a)*w,Sin(a)*h)*r;
                for(int j=0;j<96;j++)
                {
                    float a=Tau*j/96+t*.12f;
                    float k=.85f+.07f*Sin(13*a+t*.51f)+.04f*Cos(21*a);
                    float spoke=(j*97+t*3)%17/17f;
                    var inner=Rim(a,k);
                    var crest=Rim(a+.094f,k+.14f+spoke*.095f);
                    var tip=Rim(a+.23f,k+.15f+spoke*.36f);
                    Stroke(inner,crest,0xff2335,211,6);
                    Stroke(crest,tip,0xd71139,179,4);
                    if(j%3==0)Stroke(inner,Rim(a+.1f,k+.1f),0xffb17e,236,3);
                    if(j%4==0)Stroke(Rim(a-.23f,k*.7f),inner,0xc43341,170,2);
                    if(j%5==0)Stroke(tip,tip+V(a+.76f)*7*s,0xff974b,212,3);
                }
                var glint=Rim(-.62f,.86f);
                Stroke(glint-new Vector2(70*s,0),glint+new Vector2(70*s,0),0xff6740,182,3);
                Stroke(glint-new Vector2(0,19*s),glint+new Vector2(0,19*s),0xfff1be,235,3);
                Disc(glint,7*s,4*s,0xfff6d9,251);
            }
            // The ground sinks visibly for five frames before each release.
            if(age is >=-10 and <=11)
            {
                float extent=(t<37?139:262)*s;
                for(int j=0;j<28;j++)
                {
                    float a=Tau*j/28;
                    var off=V(a)*new Vector2(1.32f,.62f)*extent;
                    var edge=floor+off*(1.0f+Max(0,burst)*.08f);
                    Stroke(edge,edge+new Vector2(-off.Y,off.X)*.07f,0xff633c,159,4);
                    if(age<0)continue;
                    var crack=floor+off*(.50f+.07f*Sin(j*3));
                    Stroke(floor,crack,0x540c26,211,6);
                    Stroke(crack,edge,0xfe4b2e,172,3);
                }
            }
            Debris(floor,7,burst,34,1.35f);
            Pillars(t-PlayField.DregLand-PlayField.DregDelay);
            Pillars(t-PlayField.DregPress-PlayField.DregDelay);
            return;
        }
        if(t<PlayField.DregFirst-10)return;
        int pull=t-PlayField.DregPull;
        int index=0;
        foreach(var scar in f.DregCuts)
        {
            int age=t-scar.Hit;
            if(age<0 || pull>20)continue;
            var axis=Vector2.Normalize(scar.End-scar.Start);
            var side=new Vector2(-axis.Y,axis.X);
            var end=scar.Point(age/9f);
            float heat=pull<0?Max(0,1+pull/12f):Max(0,1-pull/16f);
            int alpha=pull<=7?251:Math.Max(0,251-(pull-7)*20);
            var last=scar.Start;
            for(int j=1;j<=36;j++)
            {
                int h=(j*71+index*97)%113;
                var p=Vector2.Lerp(scar.Start,end,j/36f)+side*((h%15-7)*s);
                var branch=p+side*((h%2==0?1:-1)*(12+h%37)*s)+axis*(32*s);
                Stroke(last,p,0xff1a3e,(int)(alpha*(.21f+.13f*heat)),40+heat*28);
                Stroke(last,p,0x290d1e,alpha,19);
                Stroke(last,p,0xb41733,alpha,11);
                Stroke(last,p,heat>.47f?0xffefad:0xff724c,alpha,3+5*heat);
                if(j%2==1)
                {
                    Stroke(p,branch,0x530e24,alpha,5);
                    Stroke(p,branch,0xff6448,alpha,2);
                    var mote=p+side*(h%26-13)*s-new Vector2(0,(t*5+h)%41)*s;
                    Stroke(mote,mote-new Vector2(0,6*s),0xffba68,alpha,3);
                }
                last=p;
            }
            if(pull is >=0 and <8)
            {
                Stroke(scar.Start,scar.End,0xff203d,148,44);
                Stroke(scar.Start,scar.End,0xffbd79,217,18);
                Stroke(scar.Start,scar.End,0xfffae6,235,7);
            }
            if(age is >=0 and <=9)
            {
                // A moving red cutting edge, never a second stationary source.
                for(int i=0;i<2;i++)
                    for(int j=-11;j<11;j++)
                    {
                        Vector2 Edge(int k)=>end+side*k*(6*s)-axis*((k*k*.79f+i*13)*s);
                        Stroke(Edge(j),Edge(j+1),i==0?0xffeed1:0xf62a35,217,i==0?5:3);
                    }
            }
            for(int j=1;j<=6;j++)Debris(scar.Point(j/6.5f),j+index*9,pull,6,1);
            index++;
        }
        Pillars(pull);
    }
}
