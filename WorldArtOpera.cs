using static System.MathF;

internal static partial class WaveArt
{
    static void PaintOpera(NightCel c,MobKind kind,int pose)
    {
        switch(kind)
        {
            case MobKind.Silk:PaintWeaver(c,pose);break;
            case MobKind.Dia:PaintTide(c,pose);break;
            case MobKind.Carmelita:case MobKind.Chorus:PaintDancer(c,kind==MobKind.Chorus,pose);break;
            case MobKind.Shuttle:
                bool vertical=pose<2,hot=pose%2==1;
                int rim=hot?0xffd176:0x815d3c,metal=hot?0xfffbed:0xddbc8d;
                void Point(int x,int y,int value){if(vertical)c.P(y,x,value);else c.P(x,y,value);}
                // One eyelet, grey when planted, white during the flight.
                for(int x=-22;x<=22;x++)
                for(int y=-4;y<=4;y++)
                {
                    int dy=Math.Abs(y);
                    if(x<-7)
                    {
                        int a=(x+15)*(x+15)+y*y*4;
                        if(a<64 && a>=19)Point(x,y,a>39?rim:metal);
                    }
                    else if(dy<=(x<0?2:x<14?1:0))Point(x,y,dy==0?metal:rim);
                }
                break;
        }
    }

    static void PaintWeaver(NightCel c,int pose)
    {
        const int ink=0x211d33,ash=0x745c61,sand=0xbf9474,gold=0xf5d299,
            pearl=0xdebfb5,ivory=0xffe8d9,silk=0xfffdf6;

        // The veil itself is drawn behind this cel. Only its locks at the
        // hairline move with the head. The charging lunge has its own profile.
        if(pose==5)
        {
            c.Curve(ash,4,1,(-8,-8),(-32,-13),(-53,10));
            c.Curve(sand,2,1,(-9,-8),(-33,-13),(-52,9));
            c.Curve(ink,4,1,(-8,-6),(-22,7),(-31,-3));
            c.Curve(gold,2,1,(-8,-6),(-22,7),(-31,-3));
            c.Oval(-8,-5,10,9,ash);c.Oval(-7,-6,9,8,pearl);
            c.Oval(-5,-7,7,6,ivory);c.Oval(-3,-9,5,4,silk);
            c.Curve(ivory,3,2,(-1,-7),(6,-3),(11,3));
            c.Curve(pearl,5,1,(23,1),(16,-16),(-33,-19));
            c.Curve(silk,7,1,(23,2),(12,-17),(-48,-15));
            c.Curve(ivory,2,1,(20,-6),(0,-25),(-35,-24));
            c.Oval(26,0,10,8,silk);
            c.Poly(silk,(18,-4),(9,-27),(29,-6));
            c.Poly(ash,(18,-5),(12,-21),(26,-8),(21,-8));
            c.Poly(ink,(24,6),(33,3),(29,11));
            c.Line(-4,13,53,13,sand,2);c.Line(0,12,53,12,silk);
            c.Wheel(-6,13,3,gold);
            c.Stroke(ink,3,(11,3),(7,9),(18,13),(21,11));
            c.Stroke(gold,1,(11,3),(7,9),(18,13));
            return;
        }

        bool web=pose==3,needle=pose==4 || pose==6;
        int lean=pose switch{0=>-2,2=>1,4=>6,6=>8,_=>0};
        int x=4+lean,y=pose==6?-19:pose==4?-24:-27;
        int knee=pose switch{0=>-4,2=>1,4=>-5,6=>-9,_=>-2};
        int tip=pose switch{0=>-2,2=>-10,4=>-18,6=>-24,_=>-13};
        int foot=pose==6?44:51;

        // A pair of sewing-needle legs meet in one joint below a pearl.
        c.Curve(ink,5,1,(knee,28),(knee,41),(tip,foot));
        c.Curve(ash,3,1,(knee,28),(knee,40),(tip,foot-1));
        c.Curve(sand,1,1,(knee-1,29),(knee-1,39),(tip+2,foot-3));
        for(int side=-1;side<=1;side+=2)
        {
            c.Curve(ink,5,2,(side*8,7),(side*9,23),(knee,27));
            c.Curve(ash,3,1,(side*8,7),(side*9,23),(knee,27));
        }
        c.Disk(knee,27,2,ink);c.Line(knee-1,26,knee+1,26,ash);
        c.Oval(0,6,10,10,ink);c.Oval(0,6,9,9,pearl);
        c.Oval(1,5,8,8,ivory);c.Oval(2,3,6,6,silk);
        c.Curve(ink,5,3,(0,-4),(-4,-7),(x-2,y+3));
        c.Curve(ivory,3,1,(0,-3),(-4,-7),(x-2,y+3));
        c.Curve(silk,2,1,(1,-1),(-3,-7),(x-1,y+3));
        c.Curve(ink,6,3,(9,5),(8,22),(knee,26));
        c.Curve(sand,3,1,(9,5),(8,22),(knee,26));
        c.Curve(gold,1,1,(10,7),(8,21),(knee+2,25));
        c.Oval(9,2,3,6,ink);c.Oval(9,2,2,5,gold);
        c.Oval(9,2,1,4,ash);c.Oval(9,2,1,3,ivory);
        c.Curve(sand,2,1,(-9,1),(-11,-8),(-6,-2));

        int wave=pose==2?4:pose==0?11:0;
        for(int d=-1;d<=1;d+=2)
        {
            c.Curve(pearl,7,1,(x+d*4,y),(x+d*18,y+16+wave),(d*44,y+20+wave));
            c.Curve(ivory,7,1,(x+d*4,y-1),(x+d*23,y+15+wave),(d*44,y+19+wave));
            c.Curve(silk,6,1,(x+d*4,y),(x+d*21,y+9+wave),(d*51,y+6+wave));
            c.Curve(silk,4,1,(x+d*6,y+1),(x+d*19,y+8+wave),(d*27,y+30+wave));
        }
        int tx=x+(web?23:pose==0?5:pose==2?18:14),ty=y+(web?-11:pose==0?-26:-24);
        c.Poly(silk,(x-6,y-6),(tx,ty),(x+8,y-2));
        c.Poly(ash,(x-5,y-6),(tx-3,ty+4),(x+5,y-4),(x+2,y-5));
        c.Poly(silk,(x+1,y-6),(tx-2,ty+4),(x+6,y-5));
        c.Oval(x,y,8,8,silk);
        c.Curve(pearl,2,1,(x-8,y+1),(x-6,y-8),(x+1,y-8));
        c.Poly(ink,(x-5,y+5),(x,y+3),(x+4,y+6),(x+2,y+10));
        c.Poly(ivory,(x-2,y+5),(x+3,y+6),(x+2,y+9));

        if(web)
        {
            for(int d=-1;d<=1;d+=2)
            {
                c.Stroke(ink,4,(x-2,y+11),(d*12,-12),(d*22,-19));
                c.Stroke(ivory,2,(x-2,y+11),(d*12,-12),(d*22,-19));
                c.Line(d*22,-19,d*28,-22,gold);
                for(int j=0;j<3;j++)c.Line(d*22,-19,d*(24+2*j),-24+3*j,ink);
            }
        }
        else if(needle)
        {
            c.Line(21,-35,21,42,sand,3);c.Line(21,-36,21,43,silk);
            c.Oval(21,-37,3,6,gold);c.Oval(21,-37,1,4,ash);
            c.Stroke(ink,4,(x-2,y+11),(11,0),(21,-6));
            c.Stroke(ivory,2,(x-2,y+11),(11,0),(21,-6));
            c.Line(19,-6,23,-6,ink,2);c.Line(6,-9,22,-17,gold,2);
        }
        else
        {
            // Crossed wrists and three dark fingers at the opposite shoulder.
            c.Stroke(ink,4,(x-3,y+10),(-6,-10),(x+4,y+11));
            c.Stroke(gold,2,(x-3,y+10),(-6,-10),(x+4,y+11));
            c.Curve(ink,4,3,(x+5,y+8),(x+6,-14),(2,-8));
            c.Curve(ivory,2,1,(x+5,y+8),(x+6,-14),(2,-8));
            c.Line(1,-9,x-6,y+13,ink,4);c.Line(1,-9,x-6,y+13,gold,2);
            for(int j=0;j<3;j++)c.Line(x-6,y+13,x-9,y+11+j*2,ink);
        }
    }

    static void PaintTide(NightCel c,int pose)
    {
        const int ink=0x0c1831,night=0x142b47,teal=0x24546d,blue=0x367796,
            glow=0x1adffe,lit=0x9cffff,white=0xeefffd;
        bool blink=pose==4,call=pose==5;
        int flap=pose switch{0=>11,1=>3,2=>-3,3=>-10,4=>17,_=>-13};
        int tail=pose switch{0=>-1,1=>-3,2=>2,3=>5,4=>-6,_=>-1};
        int core=blink?0x2294bb:call?0x57ffff:glow,rim=blink?0x5bcee3:lit;
        for(int d=-1;d<=1;d+=2)
        {
            // Each pair beats at a different angle. The reflective band is
            // transverse, just inside the tip of each translucent paddle.
            for(int i=2;i>=0;i--)
            {
                int x=d*((blink?20:39)-i*i*4);
                int y=-19+14*i+flap-i*i+(d*2);
                int mx=d*((blink?12:23)-i*4),my=-18+flap/5+i*6;
                for(int border=1;border>=0;border--)
                for(int step=0;step<=38;step++)
                {
                    float t=step/38f,u=1-t;
                    int px=(int)Round(6*d*u*u+2*mx*t*u+x*t*t);
                    int py=(int)Round(-15*u*u+2*my*t*u+y*t*t);
                    c.Disk(px,py,step/11+border,border==1 || step is 28 or 29?rim:core);
                }
                c.P(x+d,y-2,white);
            }
            // Trailing jointed legs extend well below the abdomen.
            c.Stroke(ink,2,(d*7,8),(d*8+tail,25),(d*5+tail,34));
            c.Line(d*5+tail,34,d*3+tail*2,45,night);
            c.Line(d*7+tail,28,d*7+tail*2,41,night);
        }
        c.Poly(ink,(-2,-10),(-2,-5),(-9,-2),(-6,-2),(-9,11),(-6,21),
            (tail,29),(6,21),(9,11),(6,-2),(9,-2),(2,-5),(2,-10));
        c.Poly(blue,(-7,5),(-4,11),(6,5),(6,14),(4,21),(tail,27),(-5,20));
        c.Poly(0xb7d9ed,(-6,13),(-1,19),(6,10),(4,20),(tail,27),(-4,20));
        c.Poly(white,(-3,19),(0,21),(4,17),(tail,26));
        c.Poly(night,(-5,-3),(3,-3),(6,3),(4,9),(-1,16),(-5,11),(-6,6));
        c.Line(-1,10,-1,17,ink);c.Line(-1,17,tail,27,ink);
        c.Curve(teal,2,1,(4,0),(7,6),(0,14));
        c.Oval(0,-14,9,7,ink);
        for(int d=-1;d<=1;d+=2)
        {
            c.Poly(ink,(0,-13),(d*13,-16),(d*10,-14),(d*13,-12),(d*9,-12),
                (d*11,-9),(d*7,-11),(d*8,-8));
            c.Curve(teal,3,1,(d,-21),(d*4,-30),(d*10,-20));
            c.Curve(blue,1,1,(d*2,-23),(d*5,-28),(d*8,-22));
        }

        // Three luminous nodules sit on the fluted mantle. The dark face
        // below is featureless, even when charging the triple tide.
        for(int d=-1;d<=1;d+=2)
        {
            int tilt=d*2-(call?11:pose==3?5:0);
            for(int j=2;j>=0;j--)
            {
                var a=(d,-38+j*4+(call?5:0));
                var b=(11*d,-32+tilt+j*5);
                var tip=((22-j*2)*d,-30+tilt+j*5);
                c.Curve(ink,11,5,a,b,tip);
                c.Disk(tip.Item1,tip.Item2,3,ink);
                c.Curve(j==2?night:teal,9,3,a,b,tip);
                c.Disk(tip.Item1,tip.Item2,2,j==2?night:teal);
                c.Curve(j==2?teal:blue,5,2,a,b,(tip.Item1,tip.Item2-2));
            }
            if(!call)c.Curve(ink,2,1,(0,-41),(d*7,-42+tilt),(d*13,-35+tilt));
            c.Line(d*14,-34+tilt,d*16,-33+tilt,ink);
            c.P(d*14,-33+tilt,blue);
        }
        c.Curve(ink,1,1,(-1,-42),(0,-33),(0,-27));
        for(int j=-1;j<=1;j++)
        {
            int x=j*8,y=-43+j*j*5+j+(call?10:pose==3?5:0);
            c.Oval(x,y,4,4,blue);c.Oval(x,y,3,3,core);
            c.Line(x-2,y-1,x,y-2,rim,2);c.P(x,y,white);
            if(call || pose==3)c.Line(x,y-6,x,y-3,white);
        }
    }

    static void PaintDancer(NightCel c,bool dancer,int pose)
    {
        const int ink=0x211525,berry=0x8e263b,shade=0xc32c39,red=0xf83245,
            scarlet=0xff554b,pink=0xff9b7d,peach=0xffce9e,cream=0xfff2cb;
        if(dancer)
        {
            // The Skarr dancers wear forked masks, ruffs and short breeches.
            bool high=pose==0;
            c.Stroke(ink,2,(-4,5),(-16,11),(-25,high?4:22));
            c.Stroke(ink,2,(2,5),(12,12),(high?5:16,high?20:24));
            c.Oval(-8,9,7,4,berry);c.Oval(7,9,7,4,berry);
            c.Line(-12,7,-8,6,shade,2);c.Line(5,7,11,8,shade,2);
            c.Poly(ink,(-7,0),(7,-1),(1,12),(-3,11));
            c.Poly(berry,(-5,0),(4,-1),(0,10),(-2,9));
            c.Curve(ink,3,1,(0,-3),(-18,-7),(-30,high?-23:-5));
            c.Curve(ink,3,1,(0,-3),(19,-10),(31,high?3:-14));
            if(high)c.Poly(peach,(19,-6),(28,-5),(38,4),(29,1),(26,3));
            else c.Poly(peach,(17,-9),(27,-13),(36,-23),(33,-13),(29,-9),(27,-11));
            c.Oval(0,-4,14,6,ink);
            c.Poly(0x50404f,(-16,-6),(-10,-7),(0,-4),(16,-10),(11,-4),
                (13,-4),(7,-1),(8,0),(-2,2),(-1,0),(-8,1),(-7,-1),(-15,-2),(-11,-3));
            c.Poly(peach,(-23,-25),(-13,-21),(-4,-19),(2,-22),(9,-22),(13,-18),
                (13,-12),(9,-10),(8,-5),(4,-9),(0,-9),(-5,-7),(-8,-12),(-18,-12),(-12,-15));
            c.Curve(cream,3,1,(10,-18),(3,-22),(-8,-15));
            c.Oval(6,-15,3,3,ink);c.Oval(-2,-14,1,2,ink);
            return;
        }

        // The skirt rolls over the singer during a leap. Her head and
        // streamers follow the rotation round its outside.
        if(pose is >=5 and <=7)
        {
            c.Disk(0,0,19,berry);c.Disk(2,-2,17,shade);c.Disk(2,-4,15,red);
            int d=pose==5?-1:1;
            int v=pose==7?-1:1;
            c.Curve(ink,2,1,(-d*18,v*4),(-d*4,v*15),(d*12,v*8));
            c.Curve(red,9,1,(-d*13,-v*5),(-d*7,v*17),(d*7,v*9));
            c.Curve(ink,3,1,(d*14,v*12),(d*4,v*21),(-d*7,v*17));
            c.Oval(-d*8,v*17,5,4,ink);c.Oval(-d*8,v*17,4,3,scarlet);
            c.Line(-d*11,v*17,-d*8,v*16,ink);
            c.Curve(red,4,1,(-d*4,v*17),(d*18,v*28),(d*22,-v*2));
            c.Curve(pink,3,1,(-d*4,v*17),(d*21,v*32),(d*29,v*7));
            c.Curve(peach,3,1,(-d*7,v*21),(-d*27,v*12),(-d*22,-v*7));
            c.Curve(scarlet,3,1,(-8,-12),(1,-20),(12,-11));
            return;
        }

        bool spin=pose>=8,run=pose is 3 or 4,throwing=pose==2;
        int bend=run?16:throwing?-3:spin?3:0;
        int h=run?-12:spin?-20:pose==1?-21:-23;
        int skirt=run?1:spin?5:0;
        if(run)
        {
            c.Stroke(ink,2,(-2,13),(-22,22),(-40,21+pose));
            c.Stroke(ink,2,(0,14),(13,17),(pose==3?8:-5,30));
            c.Poly(berry,(1,1),(-21,7),(-33,17),(-42,17),(-35,23),(-19,26),(3,21),(8,12));
            c.Poly(red,(0,0),(-10,2),(-25,12),(-40,14),(-32,17),(-24,17),(-26,19),(-15,22),
                (-11,21),(-13,23),(1,21),(9,13),(7,5));
            c.Curve(scarlet,3,1,(2,3),(-6,1),(-24,14));
            c.Curve(ink,1,1,(0,3),(-4,10),(-19,15));
        }
        else
        {
            int sway=spin?pose==8?6:-6:pose==1?2:0;
            c.Line(-3,26,spin?-9:-1,spin?39:46,ink);
            c.Line(2,26,spin?12:0,spin?37:46,ink);
            c.Poly(berry,(-5,3),(-11,13),(-10,28),(-16,34),(-10,37),(-5,37),(-7,38),
                (0,39),(6,38),(10,37),(9,32),(10,12),(5,4));
            c.Curve(shade,5,1,(3,26),(7,33),(2,36));
            if(spin)c.Poly(shade,(-10,13),(11,16),(25+sway,24-sway/2),
                (13+sway,30-sway/2),(0,32),(-15+sway,30+sway/2),(-25+sway,24+sway/2));
            for(int d=1;d>=-1;d-=2)
            {
                int x=(spin?26:17)*d+sway;
                int y=(spin?22:32)+(d==1?0:1)-d*sway/2;
                c.Poly(red,(0,skirt),(6*d,skirt+2),(10*d,skirt+7),(11*d,skirt+13),
                    (x-d*7,y-3),(x-d*5,y),(x-d*2,y+1),(x,y-1),(x-d,y+3),
                    (x-d*5,y+5),(x-d*10,y+4),(x-d*8,y+6),(x-d*13,y+4),(d*2,spin?30:26),(0,21));
                c.Curve(scarlet,2,1,(x-d*7,y-6),(x-d*4,y+2),(x,y-1));
            }
            c.Curve(scarlet,2,1,(1,skirt+2),(9,skirt+4),(9,skirt+15));
            c.Curve(ink,1,1,(1,skirt+3),(7,skirt+9),(5,skirt+14));
            c.Curve(ink,1,1,(5,skirt+14),(3,skirt+13),(4,skirt+15));
            c.Curve(ink,1,1,(4,skirt+15),(6,skirt+21),(2,skirt+20));
            c.Line(2,skirt+20,2,skirt+22,ink);
        }

        // Three long red streamers trail from a small, closed-eyed profile.
        int tail=pose switch{0=>-5,1=>-2,2=>6,3=>-3,4=>3,8=>4,_=>-6};
        int tip=run?-39:spin?-41:-34;
        c.Curve(shade,3,1,(bend-3,h-4),(-20,h-17),(tip+2,h-8+tail));
        c.Curve(ink,5,1,(bend-4,h-2),(-21,h-14),(tip,h-3+tail));
        c.Curve(scarlet,3,1,(bend-4,h-2),(-21,h-14),(tip,h-3+tail));
        c.Curve(ink,7,2,(tip-4,h+tail-1),(-29,h+11+tail),(bend-3,h-2));
        c.Curve(scarlet,5,1,(tip-4,h+tail-1),(-29,h+11+tail),(bend-3,h-2));
        c.Curve(pink,1,1,(tip-4,h+tail-3),(-30,h+9+tail),(bend-3,h-2));

        c.Curve(ink,5,4,(bend-2,h+2),(bend+8,h+10),(-1,skirt));
        c.Curve(red,3,2,(bend-2,h+2),(bend+8,h+10),(-1,skirt));
        c.Oval(bend,h,6,5,ink);c.Oval(bend,h,5,4,red);
        c.Line(bend,h+1,bend+4,h+2,ink);c.P(bend+5,h+1,ink);
        c.Line(bend+1,h-3,bend+3,h-2,scarlet,2);
        c.Curve(ink,1,1,(bend-1,h-3),(bend-10,h-13),(bend-21,h-13+tail));
        c.Curve(ink,1,1,(bend-1,h-4),(bend-13,h-9),(bend-15,h-18+tail));

        // The forward pair meets the cantabile launch point (18,-20).
        void Blades(int x,int y,int d)
        {
            for(int i=-1;i<=1;i+=2)
            {
                int a=i*d;
                c.Poly(peach,(x,y),(x+3*a,y-4*i),(x+2*a,y-8*i),(x+6*a,y-6*i),
                    (x+9*a,y-3*i),(x+9*a,y+2*i),(x+6*a,y-2*i),(x+4*a,y-2*i));
                c.Curve(cream,1,1,(x,y),(x+6*a,y-8*i),(x+9*a,y-2*i));
            }
        }
        void Arm(int x,int y,int d)
        {
            int ex=(x+bend)/2-2,ey=(y+h)/2+3;
            c.Stroke(ink,2,(bend-2,h+4),(ex,ey),(x,y));
            c.Line(bend-2,h+4,ex,ey,berry,2);
            Blades(x,y,d);
        }
        if(run || spin || throwing)
        {
            Arm(throwing?8:spin?-25:-23,throwing?-35:spin?-11:-8,-1);
            Arm(run?35:18,run?-10:-20,1);
            if(throwing)
            {
                c.Wheel(18,-20,11,peach,1,4,43);
                c.Wheel(8,-35,10,cream,1,32,28);
                c.Jewel(18,-20,3,pink,peach,cream);
            }
            if(spin)c.Curve(cream,3,1,(-34,-7),(0,9),(36,-14));
        }
        else
        {
            Arm(-8,h-13,-1);
            Arm(-15,h+16,1);
        }
    }
}
