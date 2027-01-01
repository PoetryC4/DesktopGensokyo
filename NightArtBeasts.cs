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
        bool run=pose is 2 or 3, low=pose is 1 or 10 or 11, air=pose is 4 or 12 or 13 or 14;
        int neck=pose switch {7=>-4,8=>-13,9=>-3,10=>1,11=>5,12=>-11,13=>-17,14=>-13,
            _=>air?-8:low?5:run?1:pose==5?-6:0};
        int tail=pose switch {7 or 8=>-18,10=>-10,11=>-24,12 or 13=>5,14=>-2,
            _=>run?0:low?-17:air?8:-10};
        if(pose>=7)WolfMane(c,neck,tail,pose);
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
        int ground=pose>=7?16:low?12:air?14:16;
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
            if(pose>=7)
            {
                c.Poly(black,(x-8,y-5),(x-7,y-15),(x-2,y-9),(x+2,y-11),(x+1,y-4));
                c.Line(x-6,y-12,x-6,y-9,hot);
                c.Line(x-3,y-8,x+1,y-10,red);
            }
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
            if(pose>=7)
            {
                c.Line(x+2,y-1,x+5,y+1,hot,2);
                c.Line(x+4,y,x+5,y+1,bone);
                c.P(x+9,y+5,edge);
            }
        }
        if(pose>=7)
        {
            c.Poly(ash,(0,neck+4),(0,neck-19),(14,neck-20),(20,neck-3),(15,neck+4));
            c.Curve(coal,4,1,(14,neck-20),(4,neck-29),(-12,neck-25));
            c.Curve(hot,2,1,(11,neck-22),(-2,neck-30),(-13,neck-27));
            Mask(pose is 8 or 13?10:15,neck-20,false);
            Mask(10,neck-8,true);
            Mask(low?8:4,neck+3,false);
            PaintWolfBlade(c,pose,neck);
            return;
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

    // Paint behind the real projectiles. The fire curves over its own
    // stride; it cannot detach from a hound waiting for its turn.
    static void DrawHunt(Graphics g,PlayField field)
    {
        int t=field.LocalBeat;
        if(t>=190){DrawWolfGround(g,field);return;}
        if(t<0 || t>=189)return;
        float s=field.PixelScale;
        using var fire=new Pen(Rgb(0xff4320,130),s*3);
        using var mote=new SolidBrush(Rgb(0xffca64,153));
        foreach(var wolf in field.Mobs)
        {
            if(wolf.Delta.LengthSquared()<4 || (wolf.Radius==0 && t>=13))continue;
            var u=Vector2.Normalize(wolf.Delta);
            var n=new Vector2(-u.Y,u.X);
            bool drill=wolf.Key==3;
            for(int k=0;k<(drill?4:3);k++)
            {
                Vector2 Curl(int j)
                {
                    float a=k*PI*.5f-j*.54f+t*1.52f;
                    float r=(drill?60:22)*s;
                    return wolf.Pos-u*(11*j*s)+n*(Sin(a)*r);
                }
                var prev=Curl(0);
                for(int j=1;j<=19;j++)
                {
                    var q=Curl(j);
                    if(drill || j<11)
                    {
                        fire.Width=Max(1,(20-j)*s*(drill?1.1f:.7f));
                        fire.Color=Rgb(0xf2310e,93);
                        g.DrawLine(fire,prev.X,prev.Y,q.X,q.Y);
                        fire.Width=Max(1,(20-j)*s*.30f);
                        fire.Color=Rgb(k%2==0?0xff9339:0xffdda3,184);
                        g.DrawLine(fire,prev.X,prev.Y,q.X,q.Y);
                    }
                    if(j%4==0)g.FillRectangle(mote,q.X,q.Y,5*s,3*s);
                    prev=q;
                }
            }
        }
        if(t is >=96 and <111 && field.Mobs.Count==1)
        {
            var center=field.Mobs[0].Pos;
            for(int i=0;i<3;i++)
            {
                float a=Tau*i/3+.39f*(t-96);
                var prev=center;
                for(int j=1;j<=13;j++)
                {
                    float b=a-.089f*(13-j),r=j*4.2f*s;
                    var p=center+new Vector2(Cos(b),Sin(b))*r;
                    fire.Color=Rgb(j%2==0?0xff8b22:0xf8db98,219);
                    fire.Width=Max(1,s*(j%2==0?4:2));
                    g.DrawLine(fire,prev.X,prev.Y,p.X,p.Y);
                    prev=p;
                }
            }
        }
        if(t<113)return;
        foreach(var b in field.Beams)
        {
            if(b.WidthAt(0)<=0)continue;
            var u=b.Axis;
            var n=new Vector2(-u.Y,u.X);
            for(int j=0;j<26;j++)
            {
                float angle=7*j+t*.57f;
                var p=b.Origin+u*(b.Length*j/26);
                var q=p+n*(s*(39+18*Sin(angle))*(j%2==0?1:-1))+u*(Cos(angle)*12*s);
                fire.Color=Rgb(0xff5213,111);
                fire.Width=12*s;
                g.DrawLine(fire,p.X,p.Y,q.X,q.Y);
                fire.Color=Rgb(0xffb032,194);
                fire.Width=4*s;
                g.DrawLine(fire,p.X,p.Y,q.X,q.Y);
                g.FillRectangle(mote,q.X,q.Y-11*s,4*s,4*s);
            }
        }
    }

    // 02:36–02:50. The rock blackens, the first red shock runs forward,
    // then the scar re-opens. Only draw on the real segmented fault so
    // breaks, direction and the two fronts agree with collision prediction.
    static void DrawScarletFaults(Graphics g,PlayField field)
    {
        int t=field.LocalBeat;
        if(t<0 || t>=195)return;
        float s=field.PixelScale;
        using var vein=new Pen(Rgb(0x5a091e,180),2*s);
        using var mist=new SolidBrush(Rgb(0xa9172c,80));
        foreach(var m in field.Mobs)
        {
            if(m.Kind!=MobKind.Scorpion || m.Night?.Pose==1)continue;
            bool raised=m.Night?.Pose is 5 or 6;
            var eye=m.Pos-new Vector2(0,(raised?42:14)*s);
            if(raised)
                for(int i=0;i<8;i++)
                {
                    float size=(126+i%3*14)*s;
                    vein.Width=(i%2==0?3:6)*s;
                    vein.Color=Rgb(0xd21530,76);
                    g.DrawArc(vein,eye.X-size,eye.Y-size,size*2,size*2,i*45+4*t,28);
                }
            for(int j=0;j<28;j++)
            {
                float a=j*1.734f+t*.21f;
                float drift=(t*7+j*17)%115;
                float px=eye.X+Cos(a)*(drift*.24f+20)*s;
                float py=eye.Y+(Sin(a)*13-drift-30)*s;
                float size=s*(7-j%5);
                mist.Color=Rgb(j%3==0?0xff8398:0xd50c36,(int)(204-1.6f*drift));
                g.FillRectangle(mist,px,py,size,size);
            }
        }
        foreach(var b in field.Beams)
        {
            if(b.Sustain==1)continue; // ordinary rush tell, drawn by PlayArt
            int age=b.Age-b.Warmup;
            bool echo=b.Sustain==6;
            var normal=new Vector2(-b.Axis.Y,b.Axis.X);
            var tip=b.Origin+b.Axis*b.Length;
            if(age<0)
            {
                // Both hits get a readable seam before collision starts.
                // The return flash follows the same broken ground.
                vein.Width=Max(3,s*(echo?12:7));
                vein.Color=Rgb(0x390f23,160);
                g.DrawLine(vein,b.Origin.X,b.Origin.Y,tip.X,tip.Y);
                vein.Width=Max(1,s*(age< -5?2:3));
                vein.Color=Rgb(echo?0xff4992:0xff313e,age< -5?143:219);
                g.DrawLine(vein,b.Origin.X,b.Origin.Y,tip.X,tip.Y);
                var leading=b.Origin+b.Axis*(b.Length*((t%4)*.24f));
                mist.Color=Rgb(0xffd59f,195);
                g.FillRectangle(mist,leading.X-s,leading.Y-s,3*s,3*s);
                if(age< -5)continue;
            }
            for(int side=-1;side<=1;side+=2)
            {
                var p=b.Origin+b.Axis*b.Length*(side<0?.18f:.64f);
                float seed=p.X*.043f+p.Y*.013f;
                // Hairline forks do not signal a wider live beam.
                for(int j=1;j<=5;j++)
                {
                    var q=p+normal*(side*s*(echo?16:11))+b.Axis*(s*Sin(seed+2*j)*14);
                    vein.Width=Max(1,(7-j)*s);
                    vein.Color=Rgb(0x2a0e1b,152);
                    g.DrawLine(vein,p.X,p.Y,q.X,q.Y);
                    vein.Width=Max(1,(6-j)*s*.53f);
                    vein.Color=Rgb(age<0?0xb41a2e:0xfd214e,183);
                    g.DrawLine(vein,p.X,p.Y,q.X,q.Y);
                    p=q;
                }
            }
            if(age<0)continue;
            float radius=b.WidthAt(0);
            vein.Width=radius*2;
            vein.Color=Rgb(0x8e0c2a,245);
            g.DrawLine(vein,b.Origin.X,b.Origin.Y,tip.X,tip.Y);
            for(int j=0;j<4;j++)
            {
                var p=b.Origin+b.Axis*b.Length*((j+.5f)*.25f);
                float wobble=Sin(p.X*.29f+p.Y*.12f+age);
                float rise=s*(echo?15:9)*(age+1)*(1+.34f*wobble);
                float r=(echo?35:26)*s*(1+.40f*wobble);
                mist.Color=Rgb(0x360920,88);
                g.FillEllipse(mist,p.X-r*1.4f,p.Y-rise-r,2.8f*r,2*r);
                mist.Color=Rgb(0xc7092a,110);
                g.FillEllipse(mist,p.X-r,p.Y-rise*.82f-r,2*r,2*r);
                mist.Color=Rgb(0xff2c34,154);
                g.FillEllipse(mist,p.X-.7f*r,p.Y-rise*.66f-r*.76f,r*1.4f,r*1.6f);
                // Ejected rubble and columns stay dimmer than the edge.
                mist.Color=Rgb(0xff9e8c,144);
                g.FillRectangle(mist,p.X+wobble*18*s,p.Y-rise-r*1.45f,4*s,6*s);
                vein.Color=Rgb(j%2==0?0xf7213a:0x4a0d1f,161);
                vein.Width=Max(1,(j+2)*s);
                g.DrawLine(vein,p.X,p.Y,p.X+wobble*18*s,p.Y-rise*.85f);
            }
            // Draw the two bright lips at exactly the simulated half width.
            // A thinner, jagged hot line runs between them.
            for(int side=-1;side<=1;side+=2)
            {
                var offset=normal*(side*radius);
                var left=b.Origin+offset;
                var right=tip+offset;
                vein.Width=Max(1,s*3);
                vein.Color=Rgb(echo?0xff99b6:0xff6848,231);
                g.DrawLine(vein,left.X,left.Y,right.X,right.Y);
            }
            var prev=b.Origin;
            for(int j=1;j<=6;j++)
            {
                var q=b.Origin+b.Axis*(b.Length*j/6)
                    +normal*(j==6?0:Sin(b.Origin.X+t*.3f+j*2)*radius*.37f);
                vein.Width=Max(1,radius*.79f);
                vein.Color=Rgb(0xff2644,235);
                g.DrawLine(vein,prev.X,prev.Y,q.X,q.Y);
                vein.Width=Max(1,s*3);
                vein.Color=Rgb(0xffdec0,238);
                g.DrawLine(vein,prev.X,prev.Y,q.X,q.Y);
                prev=q;
            }
        }
    }

    // The front legs and the pincers leave the ground together. When
    // the host fails, the spirit is the last bit of red in the carapace.
    static void PaintShell(NightCel c,int pose)
    {
        bool grey=pose<=1, running=pose is 2 or 3, fallen=pose is 1 or 8;
        int coal=grey?0x323249:0x301829, slate=grey?0x595a71:0x631733,
            shell=grey?0x86889e:0x9b2739, rim=grey?0xb4b7c9:0xe64c50,
            light=grey?0xe2def0:0xffb48f, hot=grey?rim:0xff1739;
        void Pincer(int x,int y,int side,int gap)
        {
            (int,int) V(int u,int v)=>(x+side*u,y+v);
            c.Poly(coal,V(-7,-1),V(-6,-7),V(-2,-11),V(4,-12),V(11,-6),
                V(13,1),V(5,9),V(-5,7),V(-9,3));
            c.Poly(slate,V(-5,-1),V(3,-7),V(10,-6),V(12,0),V(6,6),V(-3,5));
            c.Poly(shell,V(-4,3),V(-3,-5),V(0,-9),V(6,-8),V(11,-3),
                V(5,-5),V(0,-2),V(-1,2));
            c.Line(x-5*side,y-5,x+side,y-10,rim,2);
            c.Line(x+side,y-10,x+8*side,y-7,light);
            c.Poly(coal,V(1,1),V(4,-3),V(13,-6-gap),V(18,-5-gap),V(10,0),V(14,5+gap),V(5,6));
            c.Poly(rim,V(2,1),V(6,-3),V(17,-5-gap),V(10,-2),V(6,1));
            c.Poly(shell,V(3,3),V(10,1),V(15,5+gap),V(9,4+gap),V(4,5));
            c.Line(x+5*side,y+3,x+10*side,y+1,light);
            c.Line(x+6*side,y-3,x+15*side,y-5-gap,light);
            c.P(x+side,y+5,hot);
        }
        void Spirit(int x,int y)
        {
            c.Poly(shell,(x-8,y+2),(x-3,y-4),(x-6,y-11),(x,y-7),
                (x+3,y-16),(x+6,y-11),(x+4,y-5),(x+7,y-1),(x+6,y+3));
            c.Poly(hot,(x-5,y+1),(x-1,y-3),(x-2,y-7),(x+2,y-5),(x+4,y-12),(x+5,y+1));
            c.Line(x,y-2,x+1,y-5,light,2);
            c.P(x-6,y-15,rim);
            c.Line(x+8,y-18,x+9,y-21,hot);
        }
        if(pose is 5 or 6)
        {
            bool high=pose==6;
            int neck=high?-19:-7;
            c.Oval(0,3,15,16,coal);
            c.Oval(0,neck+4,13,15,slate);
            for(int j=0;j<4;j++)
            {
                int y0=neck+6+5*j;
                c.Oval(0,y0,10-j,5,shell);
                c.Line(-9+j,y0,0,y0+3,coal,2);
                c.Line(0,y0+3,9-j,y0,coal,2);
                c.Line(-4,y0-1,0,y0+1,hot,2);
                c.Line(0,y0+1,5,y0-1,rim);
            }
            Spirit(0,neck-9);
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<3;j++)
                {
                    int highKnee=(high?-14:-6)+j*6, x=s*(28-j*4);
                    int ankle=s*(33-j*5), heel=18-j*5+(high && j==0?-16:0);
                    c.Line(s*7,7-j*4,x,highKnee,coal,8);
                    c.Line(x,highKnee,ankle,heel,coal,5);
                    c.Line(s*7,6-j*4,x,highKnee,shell,5);
                    c.Line(x,highKnee,ankle,heel-1,slate,3);
                    c.Line(x-s,highKnee-1,ankle-s,heel-3,rim);
                    c.Line(x,highKnee-2,x-s*6,highKnee+1,rim,2);
                    c.P(x,highKnee-3,light);
                    c.P(ankle,heel,hot);
                }
                int elbow=s*(high?17:24), hand=s*(high?21:29), height=high?-33:-16;
                c.Line(s*7,neck+5,elbow,neck,coal,9);
                c.Line(elbow,neck,hand,height,coal,8);
                c.Line(elbow,neck,hand,height,shell,5);
                c.Line(s*8,neck+2,elbow,neck,rim,2);
                c.Line(elbow,neck,hand,height,hot);
                Pincer(hand,height,s,high?5:1);
                c.Poly(slate,(s,neck-9),(s*11,neck-6),(s*14,neck+2),(s*6,neck+8),(s,neck+3));
                c.Line(s*2,neck-8,s*9,neck-5,rim,3);
                c.Line(s*3,neck-4,s*10,neck-3,shell);
                c.Line(s*4,neck+2,s*10,neck-1,hot,3);
                c.Line(s*5,neck+2,s*8,neck,light);
                c.Poly(rim,(s*9,neck+4),(s*6,neck+11),(s*2,neck+14),(s*5,neck+5));
                c.Line(s*8,neck+6,s*3,neck+13,light);
            }
            return;
        }
        int y=fallen || pose==7?5:running?1:-3;
        if(!grey)Spirit(-5,y-11);
        if(!fallen)Pincer(28,pose==7?7:-6,1,2);
        c.Oval(-3,y,25,12,coal);
        for(int j=0;j<6;j++)
        {
            int x=j*7-23, crest=y-7-j%2*2;
            c.Poly(slate,(x-6,y+2),(x,crest-1),(x+4,crest-4),
                (x+8,crest),(x+6,y+5),(x,y+8));
            c.Poly(shell,(x-4,y+1),(x,crest),(x+4,crest-4),(x+4,crest),(x+2,y+2));
            c.Line(x,crest,x+4,crest-4,rim,2);
            c.Line(x-1,y-2,x+5,y+2,coal);
            c.Line(x+2,y-7,x+4,y-4,hot,2);
            c.P(x+4,y-8,light);
        }
        c.Poly(shell,(11,y+1),(18,y-10),(23,y-8),(31,y+3),(26,y+8),(15,y+9));
        c.Poly(slate,(16,y+2),(26,y-3),(30,y+3),(23,y+8));
        c.Line(23,y,28,y+3,coal,2);
        c.Line(26,y+1,28,y+3,fallen?rim:light);
        c.Poly(slate,(22,y+5),(29,y+6),(35,y+7),(39,y+5),(36,y+9),(28,y+9));
        c.Poly(rim,(22,y+6),(37,y+10),(32,y+12),(21,y+10));
        for(int i=0;i<4;i++)
        {
            int kneeX=-27+12*i,x=-17+10*i,foot=-31+15*i;
            bool stride=running && (pose+i)%2==0;
            if(running)foot+=stride?7:-5;
            int floor=stride?8:14;
            int high=y-(fallen?8:16)+2*i;
            c.Line(x,y+7,kneeX,high,coal,6);
            c.Line(kneeX,high,foot,floor,coal,5);
            c.Line(kneeX,high,foot-1,floor-2,slate,4);
            c.Line(x,y+6,kneeX,high,shell,4);
            c.Line(kneeX-1,high,foot-2,floor-3,rim);
            c.Line(x+1,y+3,kneeX+1,high,rim);
            c.Disk(kneeX,high,3,shell);
            c.Line(kneeX-2,high-1,kneeX,high-2,light,2);
            c.P(foot,floor-1,light);
        }
        int claw=pose==7?14:fallen?13:running?4:8;
        c.Line(7,y+7,26,claw,coal,8);
        c.Line(7,y+5,26,claw-1,rim,3);
        Pincer(27,claw,1,fallen?0:pose==7?2:4);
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
