using System.Numerics;
using static System.MathF;

// Nightlord masters. Coordinates are pixel cells around the collision
// origin, positive X facing forward. Each pose has its own silhouette.
internal static partial class WaveArt
{
    // Effects below the sprite follow the simulated pose and its real
    // velocity. They never create a second projectile or advance the clock.
    static void DrawCrown(Graphics g,PlayField f)
    {
        if(f.Mobs.Count==0 || f.Mobs[0].Night is not {} pose)return;
        var m=f.Mobs[0];
        switch(m.Kind)
        {
            case MobKind.Charger: DrawLance(g,f,m,pose);break;
            case MobKind.Scales: DrawJudgement(g,f);break;
            case MobKind.Frost: DrawRime(g,f,m,pose);break;
        }
    }

    static void DrawLance(Graphics g,PlayField f,WaveMob m,NightPose pose)
    {
        var p=m.Pos;
        float s=f.PixelScale;
        int t=f.CrownBeat;
        if(m.Radius>0 && m.Delta.LengthSquared()>1)
        {
            var axis=Vector2.Normalize(m.Delta);
            var normal=new Vector2(-axis.Y,axis.X);
            using var ray=new Pen(Rgb(0xffc439,162),2*s);
            using var haze=new Pen(Rgb(0xff8d26,48),8*s);
            for(int side=-1;side<=1;side+=2)
            {
                var hoof=p+normal*(side*37*s);
                for(int k=0;k<3;k++)
                {
                    float reach=(174+(t+k+3)%3*32-40*k)*s;
                    var start=hoof-axis*(k*17*s);
                    var end=start-axis*reach+normal*(side*(13+k*8)*s);
                    g.DrawLine(haze,start.X,start.Y,end.X,end.Y);
                    g.DrawLine(ray,start.X,start.Y,end.X,end.Y);
                }
            }
        }
        // Follow the actual moving edge of the two-ended blade.
        using var halo=new Pen(Rgb(0xffae2c,65),20*s);
        using var rim=new Pen(Rgb(0xfff1aa,188),2*s);
        void Slash(float angle,float sweep,float radius)
        {
            g.DrawArc(halo,p.X-radius,p.Y-radius,radius*2,radius*2,angle,sweep);
            g.DrawArc(rim,p.X-radius,p.Y-radius,radius*2,radius*2,angle,sweep);
        }
        if(t is >=-9 and <=-3)
        {
            float sweep=61-(t+9)*18;
            Slash(sweep,75,(91+(t+9)*4)*s);
            Slash(sweep+4,52,(76+(t+9)*4)*s);
        }
        foreach(var beam in f.Beams)
            if(beam.Velocity!=0 && beam.WidthAt(0)>0)
                Slash(beam.Angle*180/PI,-Sign(beam.Velocity)*54,beam.Length*.93f);
        if(t is <147 or >185)return;
        var tip=p+new Vector2(pose.Left?-58:58,-16)*s;
        float r=(135-(t-147)*2.5f)*s;
        for(int i=0;i<4;i++)
        {
            float theta=90*i+6*t;
            g.DrawArc(rim,tip.X-r,tip.Y-r,r*2,r*2,theta,37);
            float angle=(i*PI/2+.18f);
            var v=new Vector2(Cos(angle),Sin(angle));
            var flare=tip+v*(176*s-r);
            g.DrawLine(rim,tip.X,tip.Y,flare.X,flare.Y);
        }
    }

    static void DrawJudgement(Graphics g,PlayField f)
    {
        float s=f.PixelScale;
        int t=f.CrownBeat;
        using var rim=new Pen(Rgb(0xffc340,180),Max(1,2*s));
        using var glow=new Pen(Rgb(0xffab27,49),7*s);
        void Seal(Vector2 centre,float radius,float angle)
        {
            g.DrawEllipse(glow,centre.X-radius,centre.Y-radius,2*radius,2*radius);
            for(int i=0;i<6;i++)
            {
                float a=i*PI/3+angle;
                var x=centre+new Vector2(Cos(a),Sin(a))*radius;
                float b=a+2*PI/3;
                var y=centre+new Vector2(Cos(b),Sin(b))*radius;
                g.DrawLine(rim,x.X,x.Y,y.X,y.Y);
                float h=4*s;
                g.DrawArc(rim,x.X-h,x.Y-h,2*h,2*h,0,360);
                g.DrawArc(rim,centre.X-radius,centre.Y-radius,2*radius,2*radius,a*180/PI+6,48);
            }
        }

        var hub=f.CrownHub;
        if(t<0)
        {
            float u=Min(1,f.LocalBeat/18f);
            Seal(hub,(20+54*u)*s,-PI/2+PI*(1-u));
            float r=(190-96*u)*s;
            for(int k=0;k<4;k++)
                g.DrawArc(rim,hub.X-r,hub.Y-r,2*r,2*r,k*90-5*t,59);
        }
        else if(t is >=187 and <205)
            Seal(hub,(76+Abs(198-t)*4)*s,-PI/2+.086f*(t-198));

        // Draw the lattice along the same eight segments as the live
        // walls. Do not fill the gap, even with non-damaging ornaments.
        if(t is >=32 and <198)
        {
            int age=f.CrownPulseAge;
            for(int i=0;i<8;i++)
            {
                var wall=f.Beams[i];
                var a=wall.Origin;
                var b=a+wall.Axis*wall.Length;
                int pulse=age is >=0 and <=6 && i/2%2==f.CrownPulse%2?7-age:0;
                glow.Width=(26+pulse)*s;
                glow.Color=Rgb(0xff8e24,45+9*pulse);
                g.DrawLine(glow,a.X,a.Y,b.X,b.Y);
                var n=new Vector2(-wall.Axis.Y,wall.Axis.X);
                for(float along=12*s;along<wall.Length-8*s;along+=34*s)
                {
                    var mid=a+wall.Axis*along;
                    float h=(15+4*Sin(.42f*t+along)+pulse*2)*s;
                    g.DrawLine(rim,mid.X-n.X*h,mid.Y-n.Y*h,mid.X+n.X*h,mid.Y+n.Y*h);
                }
            }
        }
        // The moment of judgement comes from the locked floor symbols.
        foreach(var b in f.Beams)
        {
            if(b.TargetId<0 || b.Age<13 || b.Lane<8 || (b.Lane-8)%18!=0)continue;
            var point=b.Origin-Vector2.UnitY*66*s;
            float ray=(b.Age<16?(b.Age-12)*25:185-22*(b.Age-16))*s;
            for(int k=-2;k<=2;k++)
            {
                float x=point.X+27*k*s;
                glow.Width=(b.Age<16?4:16)*s;
                glow.Color=Rgb(0xffb02e,b.Age<16?65:104);
                g.DrawLine(glow,x,point.Y,x,point.Y-ray*(1-.17f*Abs(k)));
            }
        }
    }

    static void DrawRime(Graphics g,PlayField f,WaveMob m,NightPose pose)
    {
        float s=f.PixelScale;
        using var mist=new Pen(Rgb(0x67a9ff,52),12*s);
        using var edge=new Pen(Rgb(0xb9faff,148),Max(1,2*s));
        if(m.Delta.LengthSquared()>100*s*s)
        {
            var v=Vector2.Normalize(m.Delta);
            var n=new Vector2(-v.Y,v.X);
            for(int side=-1;side<=1;side+=2)
                for(int j=0;j<3;j++)
                {
                    var p=m.Pos+n*(side*(37+13*j)*s*pose.Size);
                    var q=p-v*((104-13*j)*s)+n*(side*(12+6*j)*s);
                    var end=q-v*((74-7*j)*s)+n*(side*(28+4*j)*s);
                    var tip=end-v*(42*s)-n*(side*(11+3*j)*s);
                    g.DrawBezier(mist,p.X,p.Y,q.X,q.Y,end.X,end.Y,tip.X,tip.Y);
                    g.DrawBezier(edge,p.X,p.Y,q.X,q.Y,end.X,end.Y,tip.X,tip.Y);
                }
        }
        // Trace the small moving cores of the vortex groups. White stars
        // mark the actual centres, the blue needles curl around each one.
        foreach(var b in f.Bullets)
        {
            if(b.Style!=Shot.Star || b.ColorIndex!=5)continue;
            float a=f.LocalBeat*16+b.Pos.X*.14f;
            float r=(26+6*Sin(.21f*f.LocalBeat))*s;
            g.DrawArc(mist,b.Pos.X-r,b.Pos.Y-r,2*r,2*r,a,125);
            g.DrawArc(edge,b.Pos.X-r,b.Pos.Y-r,2*r,2*r,a,139);
            r*=.64f;
            g.DrawArc(edge,b.Pos.X-r,b.Pos.Y-r,2*r,2*r,a+172,98);
        }
    }

    static void PaintCrown(NightCel c,MobKind kind,int pose)
    {
        switch(kind)
        {
            case MobKind.Charger: PaintFulghor(c,pose); break;
            case MobKind.Scales: PaintLibra(c,pose); break;
            case MobKind.Frost: PaintCaligo(c,pose); break;
        }
    }

    static void CrownGlint(NightCel c,int x,int y,int n,int edge)
    {
        c.Line(x-n,y,x+n,y,edge);
        c.Line(x,y-n,x,y+n,edge);
        c.Disk(x,y,n/3,0xfffbe7);
        c.P(x,y,0xffffff);
    }

    static void PaintFulghor(NightCel c,int pose)
    {
        const int ink=0x302036,night=0x39304b,steel=0x58516a,ash=0x93848c,
            hide=0x955538,umber=0x69383a,fur=0xd6803c,mane=0xffbc57,
            bronze=0x9d5730,gold=0xe59a35,sun=0xffdc78,ivory=0xfff6cd;
        bool gallop=pose is 6 or 7, leap=pose is 1 or 9 or 10 or 11, tucked=pose is 7 or 9 or 11;
        int bob=tucked?-2:0;
        // The tufted tail and far legs sit behind the caparison.
        int lift=gallop?9:leap?5:0;
        c.Poly(umber,(-21,4),(-30,3),(-36,10-lift),(-44,10-lift),(-39,14-lift),
            (-44,16-lift),(-34,17-lift),(-28,11-lift),(-25,10));
        c.Poly(fur,(-23,4),(-30,4),(-36,10-lift),(-43,10-lift),(-37,13-lift),(-31,11-lift));
        c.Line(-41,11-lift,-34,11-lift,mane);
        c.Line(-34,11-lift,-30,5,mane);
        void Leg(int hip,bool back,bool far,int knee,int toe,int y)
        {
            int k=back?17:16;
            int color=far?night:umber;
            c.Line(hip,9,knee,k,color,back?6:5);
            c.Line(knee,k,toe-1,y-2,color,4);
            c.Line(toe-1,y-2,toe,y,ink,4);
            c.Box(toe-2,y,6,3,ink);
            c.Line(toe-1,y,toe+2,y,far?fur:gold);
            if(far){c.Line(knee+1,k,toe,y-3,steel);return;}
            c.Line(hip+2,10,knee+1,k,hide,2);
            c.Line(knee+1,k,toe,y-4,hide);
            c.Line(knee-2,k+1,knee+1,k+2,bronze,2);
            c.Line(knee,k+1,knee+2,k+1,sun);
            c.P(toe+3,y+1,ash);
        }
        Leg(-12,true,true,gallop?-14:-12,-8,gallop?19:24);
        Leg(4,false,true,leap?14:7,leap?8:2,leap?17:24);
        Leg(-19,true,false,tucked?-15:gallop?-25:-22,tucked?-22:gallop?-34:-20,tucked?20:gallop?22:26);
        Leg(10,false,false,leap||gallop?20:13,tucked?10:gallop?29:leap?14:17,leap?18:gallop?21:26);
        // Horse barrel, rump and the plated skirt.
        c.Oval(-6,7+bob,20,9,umber);
        c.Oval(-17,5+bob,10,9,hide);
        c.Oval(-4,5+bob,16,7,hide);
        c.Oval(-19,3+bob,6,4,fur);
        c.Line(-21,1+bob,-17,0+bob,mane);
        c.Line(-19,7+bob,-16,10+bob,umber);
        c.Line(-10,13+bob,0,14+bob,ink);
        c.Poly(night,(-13,0+bob),(11,-4+bob),(15,8+bob),(8,13+bob),(-8,9+bob));
        for(int j=0;j<5;j++)
        {
            int x=-14+j*5,y=(j<3?0:-1)+bob;
            c.Poly(bronze,(x,y),(x+4,y),(x+3,y+7),(x+1,y+9),(x,y+7));
            c.Box(x,y,4,3,gold);
            c.Line(x,y,x+2,y-1,sun);
            c.Box(x+1,y+3,2,3,umber);
            c.Line(x+1,y+7,x+3,y+6,sun);
        }
        // Cuirass pitches forward into a run. The face stays under the
        // crest while the upper body leans into the locked direction.
        int dx=gallop?6:leap?-3:0;
        int xh=9+dx, yh=-19+(gallop?6:pose==8?3:0)+bob;
        c.Poly(steel,(0,0),(xh-8,yh+6),(xh+7,yh+6),(14,2),(11,8));
        c.Poly(night,(xh-7,yh+8),(xh+6,yh+8),(11,1),(4,0));
        for(int j=0;j<3;j++)
        {
            int x=8+dx*(3-j)/3,y=yh+9+j*3;
            c.Line(x-5,y-2,x,y+1,steel,2);
            c.Line(x,y+1,x+5,y-2,ash);
            c.P(x+1,y+1,sun);
        }
        c.Poly(bronze,(1,0),(15,1),(14,5),(7,6),(1,4));
        c.Line(2,1,13,2,sun);
        c.Disk(9,3,2,gold); c.P(9,3,ivory);
        for(int i=0;i<3;i++)
        {
            int x=3+i*4;
            c.Poly(ink,(x,5),(x+3,5),(x+3,14),(x+1,16),(x,14));
            c.Line(x+1,6,x+1,13,bronze);
            c.Line(x+1,13,x+2,13,sun);
        }
        // Split flame-shaped shoulder pelt and swept helmet plume.
        c.Poly(hide,(xh-3,yh+3),(xh-17,yh-3),(xh-14,yh+3),(xh-20,yh+2),
            (xh-14,yh+8),(xh-17,yh+10),(xh-6,yh+11));
        c.Poly(fur,(xh-3,yh+5),(xh-17,yh-3),(xh-12,yh+4),(xh-17,yh+4),(xh-9,yh+9));
        c.Line(xh-13,yh,xh-6,yh+5,mane);
        c.Poly(bronze,(xh-4,yh-3),(xh-11,yh-12),(xh-8,yh-13),
            (xh-14,yh-16),(xh-4,yh-15),(xh+2,yh-10),(xh+2,yh-5));
        c.Poly(mane,(xh-9,yh-12),(xh-3,yh-13),(xh+1,yh-9),(xh-2,yh-6));
        c.Line(xh-4,yh-13,xh-1,yh-10,ivory);
        c.Oval(xh,yh,7,8,bronze);
        c.Oval(xh+1,yh,6,6,gold);
        c.Poly(night,(xh-2,yh-3),(xh+7,yh-3),(xh+6,yh+5),(xh+3,yh+8),(xh,yh+5));
        c.Line(xh-3,yh-6,xh+4,yh-6,sun,2);
        c.Line(xh-3,yh-4,xh+7,yh-3,ivory);
        c.Line(xh+1,yh-1,xh+6,yh-1,fur);
        c.Line(xh+4,yh-1,xh+5,yh-1,ivory);
        c.Line(xh,yh+1,xh+1,yh+5,bronze);
        c.Line(xh+3,yh+1,xh+3,yh+6,sun);
        c.Line(xh+5,yh+1,xh+5,yh+4,gold);
        c.Poly(sun,(xh-5,yh-4),(xh-10,yh-10),(xh-7,yh-1),(xh-3,yh+3));
        c.Disk(xh-4,yh+1,2,bronze);
        c.P(xh-4,yh+1,ivory);
        // Distinct weapon silhouettes for the wind-up, twin sweeps, dash,
        // ground stab and the star held on the forward tip.
        (int hx,int hy,int u,int v)=pose switch
        {
            1=>(12,-30,30,-3), 2=>(17,-9,10,-29), 3=>(19,-9,27,-13),
            4=>(19,-7,30,4), 5=>(18,-6,18,23), 6 or 7=>(15,-4,36,-2),
            8=>(17,1,4,31), 9=>(15,-13,23,-17), 10=>(9,-8,20,0),
            11=>(16,-3,26,17),
            _=>(16,-5,23,-21)
        };
        c.Line(xh-6,yh+8,hx-5,hy+5,umber,6);
        c.Line(xh-6,yh+7,hx-4,hy+4,fur,3);
        c.Disk(xh-6,yh+7,4,bronze);
        c.Line(xh-9,yh+5,xh-4,yh+4,sun,2);
        c.Line(hx-5,hy+5,hx,hy,hide,5);
        bool lit=pose is >=1 and <=7 or 10 or 11;
        if(gallop)
        {
            c.Poly(gold,(hx,hy),(hx+u,hy+v),(hx+5,hy-5),(hx+16,hy+v));
            c.Line(hx+12,hy-2,hx+u,hy+v,sun);
            c.Line(-54,hy+v-1,-37,hy+v,sun);
            c.Line(-45,hy+v,-28,hy+v,ivory);
            c.Line(-49,5+bob,-35,4+bob,fur);
            CrownGlint(c,hx+u-2,hy+v,4,sun);
        }
        c.Line(hx-u,hy-v,hx+u,hy+v,bronze,3);
        c.Line(hx-u,hy-v,hx+u,hy+v,lit?ivory:gold);
        for(int sign=-1;sign<=1;sign+=2)
        {
            int a=hx+sign*u/3,b=hy+sign*v/3;
            c.Poly(lit?sun:gold,(a,b),(a-v/9,b+u/9),(hx+sign*u,hy+sign*v),(a+v/9,b-u/9));
            c.Line(a,b,hx+sign*u,hy+sign*v,lit?0xffffff:sun);
            c.Disk(a,b,2,bronze); c.P(a,b,ivory);
            if(lit) CrownGlint(c,a,b,3,sun);
        }
        c.Disk(hx,hy,3,umber); c.Line(hx-1,hy-1,hx+1,hy+1,gold,2);
        if(pose==10) CrownGlint(c,29,-8,9,0xffcf4b);
    }

    static void PaintLibra(NightCel c,int pose)
    {
        const int ink=0x2c1d33, wool=0x493346,shade=0x78535a,ash=0x976d63,
            cream=0xd79d78,bone=0xffdb9d,gilt=0xfab944,fire=0xff742c,spark=0xfff8b4;
        int y=pose switch { 1=>-4, 2=>4, 5=>-2, 6=>2, _=>0 };
        // Floating haunches, cloven feet and a long lion's tail.
        c.Line(-5,9,-17,15,wool,3);
        c.Line(-17,15,-27,14,wool,2);
        c.Line(-27,14,-33,8+y,wool,2);
        c.Poly(shade,(-31,10+y),(-36,11+y),(-40,6+y),(-43,7+y),(-40,3+y),(-34,4+y));
        c.Line(-40,4+y,-36,5+y,cream);
        for(int s=-1;s<=1;s+=2)
        {
            int tx=s*11,ty=pose==5?15:s>0?21:23-y;
            c.Oval(s*6,11,6,6,shade);
            c.Line(s*7,9,tx,14,ash,4);
            c.Line(tx,14,s*6,ty,shade,4);
            c.Line(tx,14,s*6,ty,cream);
            c.Box(s*6-2,ty,5,4,ink);
            c.Line(s*6-1,ty,s*6,ty+2,ash);
            c.Line(s*5,ty+4,s*8,ty+4,ink);
        }
        // The off-hand gestures outwards as the ground seals open.
        int palm=pose==4?-27:pose==5?-11:-19, py=pose==4?-9:pose is 1 or 5?-4:11+y;
        c.Line(-6,-8+y,-14,1+y,wool,6);
        c.Line(-14,1+y,palm,py,shade,4);
        c.Line(-14,1+y,palm,py,ash);
        c.Disk(palm,py,3,shade);
        for(int i=0;i<3;i++)
            c.Line(palm-2+i*2,py,palm-4+i*2,py+(pose==4?-6:6),cream);
        if(pose==4) CrownGlint(c,palm-2,py-9,6,gilt);
        // Ragged fleece, visible copper breast, hanging black beard.
        c.Poly(wool,(-11,-10+y),(10,-10+y),(12,-2),(7,8),(9,15),(3,11),
            (1,22),(-1,19),(-3,24),(-6,11),(-10,16),(-9,4),(-14,7));
        for(int j=-2;j<=2;j++)
        {
            int x=j*4;
            c.Poly(shade,(x,-8+y),(x+3,2),(x,11-2*Math.Abs(j)),(x-2,3));
            c.Line(x-1,2,x,7-Math.Abs(j),ash);
        }
        c.Poly(cream,(-7,-7+y),(7,-7+y),(4,4),(0,9),(-4,4));
        c.Line(-5,-5+y,1,3,wool);
        c.Line(5,-5+y,-1,3,wool);
        c.Line(-2,2,0,7,shade); c.Line(0,7,2,2,shade);
        c.Line(-8,-8+y,0,-4+y,gilt,2);
        c.Line(0,-4+y,8,-8+y,gilt,2);
        c.Disk(0,-4+y,3,ink);
        CrownGlint(c,0,-4+y,3,0x97ceff);
        for(int i=-2;i<=2;i++)
        {
            int x=i*3;
            c.Poly(i%2==0?fire:gilt,(x-2,10),(x,5+Math.Abs(i)),(x+2,10),(x,12));
            c.P(x,9,bone);
        }
        // Both curled horns contain a slit-pupil eye.
        int h=-19+y;
        for(int s=-1;s<=1;s+=2)
        {
            c.Line(s*2,h-5,s*11,h-10,shade,5);
            c.Line(s*5,h-8,s*11,h-11,cream);
            int x=s*13;
            c.Oval(x,h-3,9,9,ink);
            c.Oval(x,h-4,9,8,ash);
            c.Oval(x,h-3,8,7,shade);
            c.Line(x-5,h-9,x,h-11,cream);
            c.Line(x,h-11,x+5,h-9,cream);
            for(int j=0;j<3;j++)
                c.Line(x+s*(3+j*2),h-10+j*2,x+s*(2+j*2),h-8+j*2,wool);
            c.Oval(x,h-2,7,6,wool);
            c.Oval(x,h-2,6,5,pose==2?fire:cream);
            c.Oval(x,h-2,5,4,pose==2?gilt:bone);
            c.Oval(x,h-2,5,1,ink);
            c.Line(x-1,h-4,x+1,h-4,spark);
            c.P(x+2,h-3,0xffffff);
            if(pose==5)
            {
                c.Oval(x,h-2,6,5,shade);
                c.Line(x-5,h-2,x+5,h-2,ink,2);
                c.Line(x-4,h-2,x+4,h-2,gilt);
            }
            if(pose==6)CrownGlint(c,x,h-3,5,fire);
        }
        c.Poly(ink,(-5,h+2),(5,h+2),(3,h+8),(0,h+13),(-4,h+8));
        c.Poly(ash,(-5,h-6),(1,h-9),(6,h-5),(4,h+3),(1,h+7),(-3,h+3));
        c.Poly(cream,(0,h-7),(4,h-4),(3,h+4),(0,h+4));
        for(int i=0;i<3;i++)
            c.Line(-2,h-6+i*3,3,h-5+i*3,wool);
        c.Line(0,h+4,3,h+4,ink,2);
        c.Line(0,h+6,2,h+6,bone);
        // Delayed staff drop, tilted outward to throw the triple bolts.
        int sx=pose==3?29:26,sy=pose switch { 1=>-10, 2=>7, 5=>-7, 6=>4, _=>0 };
        int dx=pose switch { 3=>7, 5=>-8, 6=>4, _=>0 };
        c.Line(8,-7+y,sx,-6+sy,shade,5);
        c.Line(10,-8+y,sx,-7+sy,cream,2);
        c.Line(sx-dx,24+sy,sx+dx,-26+sy,ink,4);
        c.Line(sx+1-dx,24+sy,sx+1+dx,-26+sy,ash);
        for(int i=-2;i<=2;i++)
        {
            int ax=sx-dx*i/3,ay=sy+9*i;
            c.Box(ax-3,ay-1,7,3,wool);
            c.Line(ax-2,ay-1,ax+2,ay-1,cream);
        }
        c.Oval(sx,sy-5,4,3,shade);
        c.Line(sx-2,sy-6,sx+2,sy-6,bone);
        int ux=sx+dx,uy=sy-26;
        c.Poly(wool,(ux-3,uy+4),(ux-6,uy-3),(ux,uy-2),(ux+6,uy-3),(ux+2,uy+5));
        c.Line(ux-4,uy-1,ux+4,uy-1,gilt);
        c.Poly(pose==0?0x91bde2:gilt,(ux-3,uy-6),(ux,uy-14),(ux+3,uy-6),(ux,uy-2));
        c.Line(ux,uy-11,ux,uy-4,0xffffff);
        if(pose!=0) CrownGlint(c,ux,uy-7,6,gilt);
        if(pose is 2 or 6) CrownGlint(c,sx-dx,24+sy,9,fire);
    }

    static void PaintCaligo(NightCel c,int pose)
    {
        const int ink=0x251e42,deep=0x353560,shade=0x474c81,blue=0x656fa8,
            silver=0xa0afe2,ice=0x83dff7,white=0xe6fbff;
        bool diving=pose is 5 or 6,open=pose==1;
        int lift=pose switch { 0=>-20,1=>-26,2=>-38,3=>-21,4=>-3,5=>-14,7=>-42,8=>-11,_=>-6 };
        // Ragged membranes. The digits and their icicles change elevation
        // together when the elbow unfolds for a downstroke.
        void Wing(int x,int y,bool far)
        {
            int b=far?deep:shade,k=far?shade:blue,tip=far?blue:silver;
            c.Poly(b,(x,y),(x-15,y+3),(x-27,y+10),(x-34,y+20),
                (x-25,y+15),(x-23,y+24),(x-17,y+18),(x-12,y+19),(x-12,y+29),
                (x-6,y+23),(x+1,y+27),(x+2,y+33),(x+7,y+25),(x+11,y+30),
                (x+15,y+17),(x+9,y+5));
            c.Poly(ink,(x-26,y+13),(x-8,y+5),(x-22,y+20),(x-24,y+14));
            c.Poly(ink,(x-16,y+17),(x-4,y+6),(x-11,y+25),(x-12,y+17));
            c.Poly(deep,(x-8,y+21),(x+1,y+5),(x+2,y+26));
            c.Line(x,y,x-16,y+4,k,3);
            c.Line(x-16,y+4,x-29,y+13,k,2);
            c.Line(x-15,y+3,x,y-1,tip);
            c.Line(x-15,y+3,x-30,y+13,tip);
            c.Line(x,y,x-22,y+21,k);
            c.Line(x,y,x-12,y+27,k);
            c.Line(x,y,x+2,y+31,k);
            c.Line(x,y,x+12,y+21,k);
            c.Line(x,y,x+11,y+10,b,5);
            c.Line(x+11,y+10,3,0,b,6);
            c.Line(x,y-1,x+12,y+10,tip,2);
            c.Line(x+12,y+10,3,-1,k,2);
            c.Poly(tip,(x-1,y-1),(x+4,y-6),(x+3,y+2));
            c.Line(x-23,y+21,x-23,y+24,tip);
            c.P(x-12,y+28,ice); c.P(x+2,y+32,ice);
            if(!far) c.Line(x-11,y+2,x,y-1,white);
        }
        Wing(13,pose==7?-7:Math.Min(-17,lift+3),true);
        // Spiked tail curves in the opposite direction to the neck.
        int ty=diving?-2:pose==4?13:pose==7?27:18;
        c.Poly(deep,(-8,0),(-23,6),(-31,ty-2),(-42,ty-3),(-51,ty-9),(-46,ty-1),
            (-37,ty+3),(-27,ty+4),(-16,12),(-8,10));
        c.Line(-11,2,-29,ty-1,blue,3);
        c.Line(-29,ty-2,-40,ty-2,silver,2);
        c.Line(-40,ty-2,-49,ty-7,blue);
        for(int i=0;i<4;i++)
        {
            int x=-40+6*i,y=ty-2-Math.Max(0,i-2)*(ty-8)/2;
            c.Poly(blue,(x-2,y),(x-5,y-7),(x+2,y));
            c.Line(x-5,y-7,x-1,y,ice);
        }
        c.Oval(-3,5,17,9,deep); c.Oval(-6,5,12,6,shade);
        for(int i=-1;i<=1;i+=2)
        {
            int x=i*10,dx=diving?-11:pose==8?i*10:i*4;
            c.Line(x,7,x+dx,14,shade,6);
            c.Line(x+1,9,x+dx+1,14,blue,2);
            c.Line(x+dx,14,x+dx-2,19,shade,4);
            c.Line(x+dx+1,14,x+dx-1,19,silver);
            c.Line(x+dx-2,18,x+dx+3,19,blue,3);
            c.Line(x+dx-2,13,x+dx+1,15,blue);
            for(int j=0;j<3;j++)
                c.Line(x+dx+j*2-2,19,x+dx+j*2,21,ice);
        }
        Wing(-13,lift,false);
        int h=diving?1:open?4:pose==7?-13:pose==8?3:-7;
        c.Poly(deep,(0,8),(8,-6),(20,h-6),(29,h-3),(21,h+6),(12,12),(6,13));
        c.Line(7,10,22,h+3,blue,3);
        c.Line(8,11,21,h+5,silver);
        c.Line(9,12,22,h+6,shade);
        for(int i=0;i<4;i++)
        {
            int x=9+i*3,y=-3+(h-3)*i/4;
            c.Poly(blue,(x-2,y),(x-6,y-8),(x+2,y));
            c.Line(x-6,y-8,x,y,ice);
            c.Line(x,y+8,x+4,y+10,silver);
        }
        // Long ivory horns, two short brow spurs and a separate lower jaw.
        c.Poly(blue,(18,h),(21,h-7),(28,h-9),(34,h-4),(42,h-2),(39,h+2),(28,h+3));
        c.Poly(shade,(19,h-3),(11,h-16),(25,h-8),(22,h-16),(31,h-7));
        c.Line(12,h-15,23,h-8,silver,2);
        c.Line(23,h-15,29,h-8,white);
        c.Line(24,h-8,33,h-5,ice,2);
        c.Line(25,h-4,32,h-2,ink,3);
        c.Line(27,h-4,31,h-3,0x48ffff);
        c.P(30,h-3,white);
        c.P(39,h-2,ink);
        c.Line(27,h+1,39,h+2,ink,2);
        for(int i=0;i<4;i++) c.Line(30+i*3,h+1,31+i*3,h+3,white);
        c.Line(23,h+2,37,h+(open?9:4),blue,3);
        c.Line(27,h+4,37,h+(open?10:5),silver);
        if(open) CrownGlint(c,39,h+5,7,ice);
        if(diving) CrownGlint(c,21,h-8,4,ice);
        if(pose is 4 or 7 or 8)
        {
            for(int i=0;i<4;i++)
            {
                int x=-38+i*7,y=lift+17-i*4;
                c.Poly(ice,(x,y),(x-4,y+9),(x+4,y-2));
                c.Line(x-4,y+9,x+2,y-2,white);
            }
            CrownGlint(c,-27,lift+9,5,ice);
        }
    }
}
