using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    // The knight stands in front of the opening he just cut. Projectiles and
    // visitors still paint above him, so the crossing lanes remain legible.
    internal static void DrawSkyKnight(Graphics g,PlayField field)
    {
        foreach(var actor in field.Mobs)
            if(actor.Night is {} pose) DrawNight(g,field,actor.Kind,actor.Pos,pose,false);
    }

    // Dim trails trace the same eight-armed spiral as the live ammunition.
    // Star glints are short, so the actual head remains readable at speed.
    static void DrawSky(Graphics g,PlayField f)
    {
        int t=f.LocalBeat,a=f.SkyAge;
        if(t<16 || t>=f.CurrentWave.Beats)return;
        var hub=f.SkyCenter;
        var r=f.SkyRadius;
        float scale=f.PixelScale;
        var axis=f.SkyAxis;
        float length=axis.Length();
        var u=axis/length;
        var normal=new Vector2(-u.Y,u.X);
        static PointF Pt(Vector2 v)=>new(Round(v.X),Round(v.Y));
        float glow=Math.Clamp((t-25)/125f,0,1)*Math.Clamp((88-a)/30f,0,1);
        using var pen=new Pen(Rgb(0xa490ff,50),scale);
        using var brush=new SolidBrush(Rgb(0xb6b4ff,80));

        if(glow>0)
        {
            int turn=f.SkyOpened?Math.Min(t,t-a+38):t;
            const int spokes=8;
            // Curved light rests behind the arms, with a dark central eye.
            for(int layer=0;layer<5;layer++)
            {
                brush.Color=Rgb(layer==4?0x0e0b32:0x30265f,(int)(glow*(layer==4?136:36)));
                var q=r*(layer==4?.135f:1-layer*.18f);
                g.FillEllipse(brush,hub.X-q.X,hub.Y-q.Y,2*q.X,2*q.Y);
            }
            var trace=new PointF[24];
            for(int k=0;k<spokes;k++)
            for(int strand=0;strand<5;strand++)
            {
                float b=k*Tau/spokes+f.SkyAngle(turn)-strand*.105f;
                float offset=(k*41+strand*61+t*3)%33*.001f;
                for(int j=0;j<trace.Length;j++)
                {
                    float d=.092f+j*.038f+offset;
                    float theta=b+PlayField.SkyCurl(d);
                    trace[j]=Pt(hub+r*new Vector2(Cos(theta),Sin(theta))*d);
                }
                pen.Width=Max(1,strand==0?scale*2:scale);
                pen.Color=Rgb(strand==0?0xe1dfff:0x8a86ff,(int)(glow*(strand==0?94:62)));
                g.DrawLines(pen,trace);
            }
            for(int j=0;j<109;j++)
            {
                float d=.12f+(j*67%109)*.0088f;
                float theta=f.SkyAngle(turn)+PlayField.SkyCurl(d)+j*2.412f;
                var p=hub+r*new Vector2(Cos(theta),Sin(theta))*d;
                brush.Color=Rgb(0xd6f3ff,(int)(glow*(60+((t+j*19)%7)*14)));
                float size=Max(1,Round((j%3==0?3:1)*scale));
                g.FillRectangle(brush,Round(p.X),Round(p.Y),size,size);
            }
        }
        // Telegraph, razor-thin incision, then a luminous almond-shaped rift
        // (00:49–00:53). The brighter narrow ray is still drawn by PlayArt.
        if(a is >=29 and <=82)
        {
            float open=Math.Clamp((a-35)/12f,0,1)*Math.Clamp((83-a)/17f,0,1);
            float fade=Math.Clamp((83-a)/10f,0,1);
            float reach=length*Min(1,(a-28f)/10);
            float depth=Max(1,open*r.Y*.37f);
            var outline=new PointF[50];
            const int n=24;
            for(int layer=0;layer<6;layer++)
            {
                for(int j=0;j<=n;j++)
                {
                    float x=j/12f-1;
                    var pt=hub+u*(reach*x);
                    float y=depth*(1-x*x)*(1.2f-.162f*layer);
                    outline[j]=Pt(pt+normal*y);
                    outline[49-j]=Pt(pt-normal*y);
                }
                int tint=layer switch {0=>0x4421cd,1=>0x7c2ce4,2=>0xd065ff,3=>0x461290,4=>0x221043,_=>0x100828};
                brush.Color=Rgb(tint,(int)((layer<2?78:178)*fade));
                g.FillPolygon(brush,outline);
                if(layer==2)
                {
                    pen.Width=Max(1,Round(scale*2));
                    pen.Color=Rgb(a<49?0xffabff:0xacfcff,(int)(fade*229));
                    g.DrawPolygon(pen,outline);
                }
            }
            for(int j=0;j<86;j++)
            {
                float x=(j*37%87-43)/44f;
                float y=Sin(j*47+a*.21f)*(1-x*x)*depth*.78f;
                var p=hub+u*(x*reach)+normal*y;
                float size=Round(scale*(1+j%3));
                brush.Color=Rgb(j%2==0?0xffc7ff:0xb1ecff,(int)(fade*190));
                g.FillRectangle(brush,Round(p.X),Round(p.Y),size,size);
            }
            if(a is >=46 and <78)
            {
                float radius=Min(1,(64-a)/18f)*62*scale;
                if(radius>0)
                {
                    pen.Color=Rgb(0xd7f9ff,200);
                    pen.Width=Max(1,2*scale);
                    g.DrawEllipse(pen,f.SkyGround.X-radius,f.SkyGround.Y-radius,radius*2,radius*2);
                }
            }
        }
        if(a is >=0 and <100 && f.Mobs.Count>0)return;
        if(f.Mobs.Count!=1 || f.Mobs[0].Night is not {} pose || pose.Pose is <3 or >6)return;
        // Start the trail at the tip of PaintSky's held sword cel.
        var at=f.Mobs[0].Pos;
        float sign=pose.Left?-1:1;
        Vector2 tip=pose.Pose switch
        {
            3=>new(49,-37),4=>new(54,-5),5=>new(46,27),_=>new(19,43)
        };
        float blade=Atan2(tip.Y,sign*tip.X);
        float swordRadius=tip.Length()*f.NightUnit(MobKind.Nightlord,pose);
        for(int pass=0;pass<4;pass++)
        {
            pen.Color=Rgb(pass==0?0xdcffff:0x4dcaff,213-pass*55);
            pen.Width=Max(1,Round((2+pass)*scale));
            var prev=at;
            for(int j=0;j<24;j++)
            {
                float angle=blade-sign*j*.071f;
                var p=at+new Vector2(Cos(angle),Sin(angle))*(swordRadius*(1-(j*1.8f+pass*6)/121f));
                if(j!=0)g.DrawLine(pen,Pt(prev),Pt(p));
                prev=p;
            }
        }
    }
}
