using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    static void PaintBeasts(NightCel c,MobKind kind,int pose)
    {
        switch(kind)
        {
            case MobKind.Wolf:
            case MobKind.WolfPack: PaintHound(c,pose,kind==MobKind.WolfPack); break;
            case MobKind.Maw: PaintMaw(c,pose); break;
            case MobKind.Scorpion: PaintShell(c,pose); break;
            case MobKind.Moth: PaintMoth(c,pose); break;
        }
    }

    // Ivory masks, hot seams in the fur and a chain with alternating links.
    // Each stance has its own paw plants and tail curve.
    static void PaintHound(NightCel c,int pose,bool pack)
    {
        const int black=0x26182d, ash=0x4c2635, coal=0x893139, red=0xe44428,
            hot=0xff8c37, gold=0xffda76, bone=0xffefd4, shade=0xe7996b;
        bool run=pose is 2 or 3, low=pose==1, air=pose==4;
        int neck=air?-8:low?5:run?1:pose==5?-6:0;
        int tail=run?0:low?-17:air?8:-10;
        c.Poly(ash,(-11,0),(-23,tail+3),(-34,tail+3),(-40,tail-3),(-32,tail-1),
            (-36,tail-5),(-26,tail-3),(-19,tail-2),(-10,-4));
        c.Poly(black,(-13,-1),(-24,tail),(-32,tail),(-36,tail-1),(-33,tail+3),(-24,tail+4));
        c.Line(-31,tail-2,-21,tail-1,coal,2);
        c.Line(-27,tail-2,-23,tail-2,hot);
        if(run)
        {
            for(int i=0;i<4;i++)
            {
                int end=-43+(i%3)*4, y=-10+i*5, f=pose==2?i%2*4-3:(i+1)%2*4-3;
                c.Poly(red,(-6,y+3),(end+17,y+2),(end+9,y+f),(end,y+f-3),
                    (end+15,y-1),(end+9,y-4),(-8,y));
                c.Line(end+10,y+f,end+21,y,hot,2);
                c.Line(end+21,y,-8,y+2,hot,2);
                c.Line(-19,y,-9,y+2,gold);
                c.P(end-1,y+1,gold);
            }
        }
        void Paw(int x,int y,int knee,int bend,int foot,int floor,bool back)
        {
            int baseColor=back?black:ash;
            c.Line(x,y,knee,bend,baseColor,5);
            c.Line(knee,bend,foot,floor,baseColor,3);
            c.Box(foot-1,floor-1,6,3,baseColor);
            c.Line(foot,floor-1,foot+3,floor-1,back?coal:red);
            c.P(foot+4,floor,back?red:gold);
            if(back)return;
            c.Line(x+1,y,knee+1,bend,coal,2);
            c.Line(knee+1,bend,foot,floor-2,red);
            c.P(foot+2,floor,hot);
        }
        int ground=low?12:air?14:16;
        Paw(-9,1,-9,7,run?-17:air?-15:-7,run?8:ground-2,true);
        Paw(8,neck+2,12,neck+7,run?18:air?10:13,run?7:air?4:ground-2,true);
        c.Poly(black,(-18,2),(-14,-5),(-6,-6),(1,neck-7),(10,neck-10),(15,neck-3),
            (12,neck+7),(4,neck+8),(-5,4),(-13,6));
        c.Poly(ash,(-16,-1),(-11,-7),(-1,neck-6),(-5,neck-10),(7,neck-9),
            (12,neck-5),(8,neck+3),(-1,0),(-4,2),(-12,0));
        c.Poly(coal,(-14,-4),(-11,-7),(1,neck-6),(-3,neck-2),(-5,neck-4));
        Paw(-11,0,run?-14:-16,run?5:8,run?(pose==2?-26:-20):air?-19:low?-19:-14,
            run?(pose==2?7:11):ground,false);
        Paw(8,neck+1,run?16:low?7:5,neck+7,run?(pose==2?24:19):low?15:air?9:7,
            run?(pose==2?4:11):air?6:ground,false);
        for(int i=0;i<4;i++)
        {
            int x=-11+5*i,y=neck*i/4-4;
            c.Line(x-3,y-1,x+2,y+1,red);
            c.P(x+1,y,hot);
            c.P(x+2,y+2,coal);
        }
        void Mask(int x,int y,bool near)
        {
            c.Poly(black,(x-8,y-9),(x-4,y-8),(x+4,y-5),(x+8,y),(x+13,y+2),
                (x+9,y+6),(x+3,y+5),(x-2,y+9),(x-1,y+5),(x-8,y+3),(x-4,y));
            c.Poly(coal,(x-10,y-6),(x+3,y-5),(x+7,y-1),(x+1,y+2),(x-7,y-1),(x-3,y-1));
            c.Poly(shade,(x-10,y-12),(x-2,y-8),(x+3,y-4),(x+5,y-6),(x+9,y),(x+13,y+2),
                (x+10,y+4),(x+2,y+1),(x-6,y-5),(x,y-3));
            int edge=near?bone:0xffbd88;
            c.Line(x-6,y-9,x+8,y,edge,2);
            c.Line(x+5,y-4,x+10,y+2,edge);
            c.Line(x+9,y+2,x+12,y+2,bone);
            c.Line(x-9,y-4,x-3,y-1,shade);
            c.Line(x+1,y-1,x+6,y+2,black,3);
            c.Line(x+1,y-1,x+5,y+1,red,2);
            c.P(x+4,y+1,gold);
            c.P(x+5,y+1,0xfff8c0);
            c.P(x+12,y+2,black);
            c.P(x+8,y+4,bone);
            c.P(x+10,y+4,bone);
            c.Line(x-3,y+4,x+4,y+3,coal);
            c.Line(x-6,y-11,x-11,y-16,near?gold:red);
        }
        if(pack)
        {
            c.Poly(ash,(4,neck+4),(1,neck-13),(17,neck-8),(19,neck+4));
            Mask(6,neck-13,false);
            Mask(20,neck-6,false);
        }
        Mask(pack?10:14,pack?neck+3:neck,true);
        if(pack)
        {
            int x=19,y=neck+8;
            for(int i=0;i<6;i++)
            {
                int u=x-i*3, v=y+Math.Min(i,6-i);
                c.Box(u-1,v-1,3,2,0x997358);
                c.P(u,v-1,bone);
                c.P(u,v,black);
            }
            int tip=pose switch {5=>-22,6=>19,4=>-16,_=>-4};
            c.Line(x,y,x+4,y+tip/6,black,3);
            c.Line(x+5,y+tip/5-3,x+7,y+tip/5+3,hot,2);
            c.Poly(red,(x+6,y+tip/5-3),(x+30,y+tip-2),(x+34,y+tip),
                (x+30,y+tip+2),(x+6,y+tip/5+3));
            c.Line(x+7,y+tip/5,x+31,y+tip,hot,3);
            c.Line(x+8,y+tip/5,x+32,y+tip,bone);
        }
    }

    // The jaws hinge along the left/right edges. The exposed inner teeth,
    // the purple crystalline mane and the torn flight membranes are separate
    // pixel shapes, so opening the jaws never stretches a closed-mouth frame.
    static void PaintMaw(NightCel c,int pose)
    {
        const int night=0x161229,coal=0x241d3c,rock=0x382856,facet=0x553980,
            slate=0x7866a1,edge=0xb69ad1,shard=0x5538a9,vein=0x9e46e5,
            glow=0xde71ff,hot=0xffc5ff,ivory=0xffebc5,shadow=0xae8097;
        bool racing=pose is 2 or 9;
        bool flying=pose is 2 or 3 or 4 or 6 or 7 or 9;
        bool spark=pose is 1 or 3 or 4 or 6 or 7 or 8;
        int wing=pose switch { 1 or 6=>-41, 3 or 8=>-34, 4=>-15, 2 or 7=>-6, 9=>2, _=>-19 };
        int spread=pose switch { 2 or 9=>40, 0 or 5=>45, _=>54 };
        int jaw=pose switch { 1=>8, 2=>5, 3 or 4=>13, 5 or 9=>3, 6=>10, 7 or 8=>16, _=>6 };
        int nod=pose switch { 0=>2, 1 or 6=>-8, 2=>6, 3=>-5, 7 or 9=>8, 8=>-11, 5=>9,_=>0 };
        int neck=racing?6:pose is 0 or 5?3:0;
        // Each wing has a hooked thumb, a heavy leading edge, dark webbing
        // and free, ragged tips. The wing roots never leave the shoulders.
        for(int side=-1;side<=1;side+=2)
        {
            (int X,int Y) V(int x,int y)=>(side*x,y);
            int w=spread, h=wing+(side<0?2:0);
            int a=w-18;
            c.Poly(night,V(4,-10),V(15,-16),V(a,h),V(w,h+4),
                V(w-3,h+11),V(w-1,h+20),V(w,h+30),V(w-6,h+24),V(w-6,h+29),
                V(w-14,h+27),V(w-15,h+36),V(w-19,h+28),V(a-7,h+26),V(a-6,h+34),
                V(10,9),V(6,-1));
            c.Poly(rock,V(10,-7),V(a,h+2),V(w-1,h+5),V(w-4,h+23),
                V(w-9,h+17),V(w-14,h+23),V(a-9,h+23),V(14,0));
            c.Poly(coal,V(11,-3),V(a+1,h+9),V(a+7,h+23),V(a+3,h+30),
                V(a-1,h+22),V(a-8,h+21),V(a-6,h+26),V(12,4));
            c.Poly(facet,V(a+1,h+3),V(w-1,h+5),V(w-6,h+13));
            c.Poly(coal,V(a+5,h+6),V(w-6,h+10),V(w-3,h+20));
            c.Poly(slate,V(8,-11),V(15,-17),V(a-1,h-2),V(w,h+4),
                V(a+1,h+1),V(17,-13),V(9,-7));
            c.Poly(rock,V(9,-9),V(17,-15),V(a,h),V(w,h+4),V(a+1,h+6),V(16,-8),V(9,-5));
            c.Line(side*(a-1),h-2,side*(w-5),h+2,edge);
            c.Line(side*a,h+2,side*(w-3),h+6,facet);
            c.Poly(shadow,V(a-5,h+2),V(a-2,h-6),V(a+3,h-8),V(a+6,h-5),V(a+1,h-5),V(a,h+2));
            c.Line(side*(a-2),h-6,side*(a+2),h-8,ivory);
            c.Poly(night,V(a+1,h+5),V(w-4,h+24),V(a+7,h+21));
            c.Line(side*(a+1),h+4,side*(w-4),h+23,facet);
            c.Line(side*(a-2),h+4,side*(w-14),h+28,facet);
            c.Line(side*(a-4),h+5,side*(a-7),h+22,facet);
            c.Line(side*14,-12,side*(a-5),h+7,vein);
            c.Line(side*(a-5),h+7,side*(a-6),h+12,vein);
            c.Line(side*(a-6),h+12,side*(w-11),h+(spark?4:7),spark?glow:vein);
            if(spark)
            {
                c.Line(side*(w-11),h+4,side*(w-9),h+12,hot);
                c.Line(side*(w-9),h+12,side*(w-4),h+10,vein);
                c.Line(side*(w-17),h+9,side*(w-15),h+20,vein);
                c.Line(side*(w-17),h+9,side*(w-13),h+7,hot);
            }
            c.Line(side*(w-1),h+26,side*(w-1),h+30,slate);
            c.Line(side*(w-4),h+11,side*(w-1),h+22,slate);
            c.Line(side*(a-4),h+6,side*(a-7),h+19,0x8759c7);
            c.Line(side*(a+2),h+8,side*(a+7),h+20,0x805dcc);
            c.Line(side*a,h+14,side*(a+2),h+20,vein);
            c.P(side*(a+2),h+20,glow);
            // Heavy hind claws and a small pair of hooked forelegs.
            int knee=flying?9:13,heel=flying?19:27, foot=racing?26:22;
            c.Poly(coal,V(3,-7),V(19,-6),V(25,1),V(26,knee),V(foot-2,heel-7),
                V(foot+1,heel-3),V(foot+5,heel-2),V(foot+5,heel+3),V(foot-4,heel+4),V(16,heel-3),V(12,knee));
            c.Poly(facet,V(15,0),V(20,-4),V(25,1),V(24,knee),V(19,knee-2));
            c.Line(side*22,1,side*24,knee-2,slate);
            c.Line(side*25,knee-2,side*19,knee+2,vein);
            c.Line(side*19,knee+2,side*21,heel-5,glow);
            for(int j=0;j<3;j++)
            {
                int toe=foot-3+j*4;
                c.Line(side*toe,heel,side*(toe+1),heel+4,rock,4);
                c.Line(side*toe,heel+1,side*(toe+2),heel+4,shadow,2);
                c.P(side*(toe+2),heel+5,ivory);
            }
            c.Line(side*14,-8,side*24,-4,rock,6);
            c.Line(side*24,-4,side*28,3,facet,4);
            c.Poly(shadow,V(26,3),V(30,1),V(31,5),V(27,10),V(29,6));
            c.Line(side*29,2,side*31,5,ivory);
        }
        c.Oval(0,-5,18,17,coal);
        c.Oval(0,-6,14,15,rock);
        for(int i=-2;i<=2;i++)
        {
            int x=6*i,h=-31+4*Math.Abs(i);
            c.Poly(shard,(x-5,-10),(x+i*3,h),(x+4,-12));
            c.Line(x+i*3,h,x-3,-12,slate);
            c.Line(x-3,-13,x,-18,vein);
        }
        // Vertical gullet. The tips actually part at maximum gape.
        int top=nod-15, chin=nod+20;
        (int X,int Y) Q(int x,int y)=>(neck+x,y);
        c.Poly(night,Q(-4,top),Q(-jaw-3,nod),Q(-jaw-3,chin),Q(-jaw+3,chin-1),
            Q(-jaw+4,nod+6),Q(0,top+9),Q(jaw-4,nod+6),Q(jaw-3,chin-1),
            Q(jaw+3,chin),Q(jaw+3,nod),Q(4,top));
        c.Poly(0x410e36,Q(-jaw-1,nod),Q(-4,top),Q(4,top),Q(jaw+1,nod),
            Q(jaw-2,chin-5),Q(0,nod+3),Q(-jaw+2,chin-5));
        c.Poly(0x210d30,Q(-jaw+2,nod),Q(0,top+5),Q(jaw-2,nod),
            Q(jaw-4,chin-9),Q(0,nod+2),Q(-jaw+4,chin-9));
        if(spark)
        {
            c.Disk(neck,nod-3,6,shard);c.Disk(neck,nod-3,4,vein);
            c.Disk(neck,nod-3,2,hot);
            c.Line(neck-2,nod-5,neck+2,nod-1,ivory);
            c.Line(neck+2,nod-1,neck-2,nod+3,hot);
            c.Line(neck-2,nod+3,neck+1,nod+6,glow);
        }
        for(int side=-1;side<=1;side+=2)
        {
            int X(int x)=>neck+side*x;
            (int X,int Y) V(int x,int y)=>(X(x),y);
            c.Poly(coal,V(0,top-4),V(7,top-2),V(jaw+7,nod-3),V(jaw+6,chin),
                V(jaw-2,chin+2),V(jaw-1,nod+2),V(1,top+5));
            c.Poly(facet,V(1,top-2),V(6,top),V(jaw+5,nod-4),V(jaw,nod+5),V(jaw-3,nod-4));
            c.Line(X(1),top,X(jaw),nod-7,slate,2);
            c.Line(X(jaw+2),nod-6,X(jaw),nod+3,vein,2);
            for(int i=0;i<5;i++)
            {
                int y=nod-8+6*i, x=jaw+(i<1?1:4), reach=5+(i%2)*3;
                c.Poly(night,V(x-4,y+1),V(x+reach,y-6),V(x+4,y+3),V(x-3,y+7));
                c.Poly(shard,V(x,y+1),V(x+reach,y-6),V(x+3,y+2));
                c.Line(X(x),y+1,X(x+reach),y-6,i%2==0?edge:vein);
                c.P(X(x+reach),y-6,glow);
            }
            c.Line(X(jaw),nod-5,X(jaw+3),chin-4,0x8d4560,5);
            c.Line(X(jaw+3),nod-3,X(jaw+4),nod+3,0xce7898,2);
            c.Line(X(jaw+4),nod+8,X(jaw+4),chin-3,0xb85689,2);
            for(int i=0;i<7;i++)
            {
                int y=nod-7+4*i, x=jaw+(i==0?-3:i<4?-1:i==6?2:0);
                int len=Math.Min(jaw+1,i==1 || i==4?7:i==6?6:4);
                c.Oval(X(x),y,3,2,i%2==0?0xae5c75:0x853f68);
                c.Poly(shadow,V(x+1,y-2),V(x-len,y+1),V(x-2,y+2),V(x+1,y+1));
                c.Line(X(x),y-1,X(x-len),y+1,ivory);
            }
            c.Poly(shadow,V(jaw-2,chin-3),V(jaw+2,chin-2),V(jaw+2,chin+1),V(jaw-4,chin+4));
            c.Line(X(jaw+1),chin-2,X(jaw-4),chin+4,ivory);
            c.Line(X(jaw+5),nod+1,X(jaw+7),nod+7,vein,2);
            c.Line(X(jaw+7),nod+7,X(jaw+4),nod+11,glow);
            if(spark)c.P(X(jaw+6),nod+8,hot);
        }
    }

    // A low-contrast cloud deck under the real strikes. The fractured
    // filaments attach to an active beam, never to an unmarked target.
    static void DrawStorm(Graphics g,PlayField field)
    {
        int t=field.LocalBeat;
        if(t<58 || t>241 || field.Mobs.Count!=1)return;
        float s=field.PixelScale;
        var hub=field.StormHub;
        var beast=field.Mobs[0].Pos;
        float swell=Math.Clamp((t-58)/10f,0,1)*Math.Clamp((241-t)/17f,0,1);
        var eye=t<101?beast:t<164?new Vector2(hub.X,hub.Y*.27f):hub;
        int count=t<100?6:13;
        float pitch=t<101?.79f:t<164?.23f:.69f;
        float span=t<101?225*s:t<164?Min(hub.X,680*s):Min(hub.X*1.2f,730*s);
        float size=t<101?.6f:t<164?Math.Clamp((t-96)/18f,.3f,1):Math.Clamp((t-162)/24f,.45f,1);
        // Broken pixel ribbons evoke the black spiral around the arena.
        using var ribbon=new Pen(Rgb(0x392264,48),1);
        using var haze=new SolidBrush(Rgb(0x6f40bc,29));
        for(int i=0;i<count;i++)
        {
            float r=span*size*(.45f+.53f*(i%4)/3);
            float a=Tau*i/count+t*.046f;
            PointF Swirl(int n)
            {
                float b=a+.077f*n;
                float d=r*(.62f+.037f*n);
                return new(eye.X+Cos(b)*d,eye.Y+Sin(b)*d*pitch);
            }
            var prev=Swirl(0);
            for(int j=1;j<=14;j++)
            {
                var next=Swirl(j);
                int w=Math.Min(15-j,j+1);
                int tint=i%3==0?0x5225a2:i%3==1?0x221846:0x337cb3;
                ribbon.Color=Rgb(tint,(int)(swell*(i%3==1?108:63)));
                ribbon.Width=Max(1,w*s*(i%3==2?1:4));
                g.DrawLine(ribbon,prev,next);
                if((j+i)%3==0)
                {
                    float k=(13+j%4*6)*s;
                    haze.Color=Rgb(i%2==0?0x7b36ac:0x341851,(int)(swell*48));
                    g.FillRectangle(haze,next.X-k*2,next.Y-k*.16f,k*4,k*.42f);
                    g.FillRectangle(haze,next.X-k,next.Y-k*.37f,k*2.5f,k*.48f);
                    g.FillRectangle(haze,next.X-k*2.65f,next.Y+k*.16f,k*1.4f,k*.17f);
                }
                prev=next;
            }
        }
        if(t is >=106 and <165)
        {
            // Fine veins inside the crown, beneath the live strikes.
            for(int sign=-1;sign<=1;sign+=2)
                for(int k=0;k<3;k++)
                {
                    var last=new Vector2(beast.X,eye.Y);
                    for(int j=1;j<=17;j++)
                    {
                        float offset=Sin(j*1.9f+k*7f+t*.61f)*11+Sin(k*1.2f+j*.45f)*23;
                        var q=eye+new Vector2(sign*span*j/18,offset*s);
                        ribbon.Color=Rgb(0xcd56ff,56);
                        ribbon.Width=Max(2,10*s);
                        g.DrawLine(ribbon,last.X,last.Y,q.X,q.Y);
                        ribbon.Color=Rgb(k==0?0xfdacff:0xb771ff,128);
                        ribbon.Width=Max(1,s*2);
                        g.DrawLine(ribbon,last.X,last.Y,q.X,q.Y);
                        last=q;
                    }
                }
        }
        foreach(var b in field.Beams)
        {
            if(b.WidthAt(0)<=0 || !float.IsFinite(b.Length))continue;
            var d=b.Axis*b.Length;
            var n=new Vector2(-b.Axis.Y,b.Axis.X);
            float mult=b.Radius>10*s?2:1;
            ribbon.Width=Max(2,s*23*mult);
            ribbon.Color=Rgb(0xd45bff,76);
            g.DrawLine(ribbon,b.Origin.X,b.Origin.Y,b.Origin.X+d.X,b.Origin.Y+d.Y);
            var last=b.Origin;
            if(t>=175 && b.Lane%3==1)
            {
                // Short, jagged filaments hug the active arm; do not
                // extend the filaments past a segment or across a gate.
                float side=b.Lane%2==0?-1:1;
                var tip=b.Origin;
                for(int j=1;j<=6;j++)
                {
                    var fork=b.Origin+d*(j/6f)+n*(j==6?0:side*(10+8*Sin(t*.34f+b.Lane+j*2f))*s);
                    ribbon.Width=Max(1,3*s);
                    ribbon.Color=Rgb(0xbe4cff,154);
                    g.DrawLine(ribbon,tip.X,tip.Y,fork.X,fork.Y);
                    tip=fork;
                }
            }
            for(int i=1;i<=5;i++)
            {
                var q=b.Origin+d*(i*.2f)+n*(i==5?0:Sin(b.Lane*2.15f+t*.9f+i*2.13f)*10*s*mult);
                ribbon.Width=Max(1,s*1.6f);
                ribbon.Color=Rgb(0xfe97ff,176);
                g.DrawLine(ribbon,last.X,last.Y,q.X,q.Y);
                last=q;
            }
        }
    }

    static void PaintShell(NightCel c,int pose)
    {
        const int coal=0x323249, slate=0x595a71, shell=0x86889e, rim=0xb4b7c9, light=0xe2def0;
        int y=pose==0?0:5;
        c.Oval(-3,y,25,12,coal);
        for(int j=0;j<6;j++)
        {
            int x=j*7-23, crest=y-7-j%2*2;
            c.Poly(slate,(x-6,y+2),(x,crest-1),(x+4,crest-4),
                (x+8,crest),(x+6,y+5),(x,y+8));
            c.Poly(shell,(x-4,y+1),(x,crest),(x+4,crest-4),(x+4,crest),(x+2,y+2));
            c.Line(x,crest,x+4,crest-4,rim,2);
            c.Line(x-1,y-2,x+5,y+2,coal);
        }
        c.Poly(shell,(11,y+1),(18,y-10),(23,y-8),(31,y+3),(26,y+8),(15,y+9));
        c.Poly(slate,(16,y+2),(26,y-3),(30,y+3),(23,y+8));
        c.Line(23,y,28,y+3,coal,2);
        c.Line(26,y+1,28,y+3,pose==0?0xff5864:rim);
        c.Poly(slate,(22,y+5),(29,y+6),(35,y+7),(39,y+5),(36,y+9),(28,y+9));
        c.Poly(rim,(22,y+6),(37,y+10),(32,y+12),(21,y+10));
        for(int i=0;i<4;i++)
        {
            int kneeX=-27+12*i,x=-17+10*i,foot=-31+15*i;
            int high=y-(pose==0?16:8)+2*i;
            c.Line(x,y+7,kneeX,high,coal,6);
            c.Line(kneeX,high,foot,14,coal,5);
            c.Line(kneeX,high,foot-1,12,slate,4);
            c.Line(x,y+6,kneeX,high,shell,4);
            c.Line(kneeX-1,high,foot-2,11,rim);
            c.Line(x+1,y+3,kneeX+1,high,rim);
            c.Disk(kneeX,high,3,shell);
            c.Line(kneeX-2,high-1,kneeX,high-2,light,2);
            c.P(foot,13,light);
        }
    }

    // Wing beats are separate silhouettes. The last cel is the red husk
    // spread flat on the sand, antennae still lifted above the thorax.
    static void PaintMoth(NightCel c,int pose)
    {
        bool cold=pose is 4 or 5, down=pose==6;
        int deep=cold?0x353375:0x671d40, shade=cold?0x485abc:0xa32652,
            vein=cold?0x5186e2:0xd84261, silk=cold?0x95d6fc:0xf98a90,
            edge=cold?0xc3ffff:0xffc6ad, light=0xfff2cf;
        int phase=cold?pose-4:pose;
        for(int side=-1;side<=1;side+=2)
        {
            // Tips bank independently while sweeping past the visitors.
            int span=phase switch {0=>23,1=>37,2=>19,3=>side==-1?35:14,_=>40};
            int y=phase switch {0=>-30,1=>-17,2=>8,3=>side==-1?-24:13,_=>1};
            int depth=phase switch {0=>12,1=>19,2=>29,3=>side==-1?15:22,_=>8};
            int s=side;
            int x=s*span;
            int tip=s*(span-3);
            int h=down?3:7;
            c.Poly(shade,(0,0),(x/2,y/2+2),(tip,y+h),(tip-s*3,y+h+6),
                (tip-s*6,y+h+5),(tip-s*5,depth-7),(tip-s*9,depth-2),
                (x/2+s*3,depth-4),(x/2,depth+2),(x/2-s*2,depth-2),
                (x/3,depth+4),(s*4,depth-3),(s*2,7));
            c.Poly(vein,(s*3,3),(x/2,y/2+2),(tip-s*7,depth-7),
                (x/2,depth-3),(s*6,depth-1),(s*7,depth-4));
            if(!down)
            {
                c.Line(s*3,0,tip-s*8,depth-4,silk,2);
                c.Line(s*3,1,x/3,depth+1,silk);
                c.Line(x/2,depth-2,x/3,depth+1,edge);
                c.P(tip,depth,edge);
                int petalX=x/2, petalY=depth/2;
                c.Oval(petalX,petalY,3,4,shade);
                c.Oval(petalX,petalY,2,3,deep);
                c.Line(petalX-1,petalY+1,petalX+1,petalY-1,edge);
                c.P(petalX+1,petalY,light);
                c.P(x/3+s,depth+3,edge);
            }
            int curve=down?3:phase==2?14:9;
            c.Poly(vein,(s*2,2),(s*4,-5),(x/2,y/2-curve),(x-s*4,y-3),
                (x,y),(x-s,y+h),(x-s*4,y+h+3),(x-s*7,y+h+2),(x/2,y/2+h),(s*4,4));
            c.Poly(silk,(s*4,-4),(x/2,y/2-curve),(x-s*4,y-3),(x,y),
                (x-s*4,y+h-2),(x/2,y/2+2));
            c.Poly(shade,(s*4,-1),(x/2,y/2-curve+4),(x-s*4,y),(x-s*7,y+h-3),(x/2,y/2+2));
            c.Line(s*3,-4,x/2,y/2-curve,edge,2);
            c.Line(x/2,y/2-curve,x-s*4,y-3,edge,2);
            c.Line(s*4,-2,x-s*2,y,vein);
            c.Line(s*4,-2,x/2,y/2-curve+3,silk);
            c.Line(s*4,-1,x/2,y/2+4,edge);
            if(!down)
            {
                int xx=x*2/3, yy=y*2/3-2;
                c.Oval(xx,yy,4,3,vein);
                c.Oval(xx,yy,3,2,deep);
                c.Box(xx-1,yy,3,2,silk);
                c.P(xx+1,yy,light);
                for(int i=0;i<4;i++)c.P(x-s*(i*2+1),y+i+2,edge);
                c.P(x+s*2,y-3,edge);
                c.P(x-s*4,y-7,silk);
            }
        }
        for(int j=0;j<5;j++)
        {
            int x=down?-j*2:0,y=down?3:3*j+2;
            c.Oval(x,y,4-j/2,2,deep);
            c.Line(x-2,y,x+1,y,vein);
            c.P(x,y,silk);
        }
        c.Oval(0,-1,5,7,shade);
        c.Oval(0,-2,4,6,silk);
        c.Oval(0,-4,2,4,edge);
        c.Line(0,-7,0,-2,light);
        for(int s=-1;s<=1;s+=2)
        {
            c.Line(s,-5,s*8,-12,edge);
            c.Line(s*8,-12,s*10,-18,silk);
            for(int j=0;j<4;j++)
                c.Line(s*(3+2*j),-8-j*2,s*(2+j*2),-11-j*2,edge);
            c.P(s*11,-18,light);
            c.P(s*2,-4,deep);
            if(!cold && !down)
            {
                c.P(s*12,-24,edge);
                c.P(s*7,-27,vein);
                c.P(s*14,-19,silk);
            }
        }
    }
}
