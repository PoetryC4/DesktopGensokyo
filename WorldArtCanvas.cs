using static System.MathF;

internal static partial class WaveArt
{
    static void PaintExpedition(NightCel c,MobKind k,int pose)
    {
        switch(k)
        {
            case MobKind.Lampmaster:PaintKeeper(c,pose);break;
            case MobKind.Brazier:PaintLantern(c,0,0,pose==1,false);break;
            case MobKind.Clea:PaintPainter(c,pose,false);break;
            case MobKind.Nevron:PaintNevron(c,pose);break;
            case MobKind.Simon:PaintSimon(c,pose);break;
            case MobKind.Paintress:PaintPainter(c,pose,true);break;
        }
    }

    static void PaintLantern(NightCel c,int x,int y,bool lit,bool violet)
    {
        const int metal=0x332234,bronze=0x93603b,gold=0xebbb67;
        int glass=lit?(violet?0xb951ef:0xf96222):0x533c63;
        int light=lit?(violet?0xffbcfa:0xffcf43):0x776694;
        int core=lit?0xfff8cf:0x9883b0;
        c.Poly(metal,(x-7,y-7),(x+7,y-7),(x+4,y+7),(x-4,y+7));
        c.Poly(glass,(x-6,y-6),(x+6,y-6),(x+3,y+5),(x-3,y+5));
        c.Oval(x,y,3,5,light);
        c.Jewel(x,y,3,light,core,core);
        for(int i=-1;i<=1;i+=2)c.Line(x+i*4,y-6,x+i*2,y+5,metal);
        c.Poly(bronze,(x,y-13),(x+8,y-7),(x-8,y-7));
        c.Line(x-8,y-7,x+8,y-7,gold,2);
        c.Line(x-4,y+6,x+4,y+6,bronze,2);
        c.Line(x,y+7,x,y+10,gold);
        c.Jewel(x,y+11,2,bronze,light,core);
        c.Wheel(x,y-13,2,gold);
    }

    static void PaintKeeper(NightCel c,int pose)
    {
        const int onyx=0x21182f,wine=0x532036,crimson=0xa63850,orange=0xff742f,ivory=0xffecd4,
            gold=0xe39941,bone=0xad9a9f,clay=0x5b4355,purple=0x722f94,rose=0xd477f6;
        int tilt=pose==2?9:pose==1?-4:0;
        int lift=pose switch{0=>2,1=>7,2=>11,3=>5,4=>-3,5=>-10,6=>-6,_=>0};
        // An eight-limbed silhouette. The rear purple arms end in tiny lights,
        // two forward ivory pairs bear the scythe, torch, and claw fingers.
        for(int side=-1;side<=1;side+=2)
        {
            int sign=side*lift;
            for(int j=0;j<2;j++)
            {
                int x=side*(j==0?34:42),y=j==0?-21+sign:10-sign/2;
                int elbow=(j==0?20:27)*side;
                int h=j==0?-31+sign:3-sign;
                c.Stroke(onyx,6,(0,4),(elbow,h),(x,y));
                c.Stroke(purple,4,(0,4),(elbow,h),(x,y));
                c.Stroke(rose,1,(0,2),(elbow,h-2),(x,y-1));
                c.Disk(elbow,h,4,wine);
                c.Jewel(elbow,h,3,gold,crimson,ivory);
                if(j==0 && side==1)continue;
                PaintLantern(c,x,y,pose!=5,j==0 || side>0);
            }
            int knee=side*17;
            c.Stroke(onyx,8,(2*side,4),(knee,17-side*lift/2),(side*9,32));
            c.Stroke(clay,5,(2*side,4),(knee,17-side*lift/2),(side*9,32));
            c.Stroke(bone,2,(2*side,4),(knee+1,16-side*lift/2),(side*9,32));
            c.Jewel(knee,17-side*lift/2,4,onyx,bone,ivory);
            c.Stroke(wine,4,(side*9,30),(side*14,37),(side*21,39));
            c.Line(side*10,32,side*17,38,orange);
        }
        for(int j=0;j<8;j++)
        {
            int x=j*5-18;
            c.Poly(j%2==0?wine:purple,(0,-9),(x-5,0),(x+lift,23+j%3*4),(x+4,0));
            c.Line(x-2,0,x+lift,19+j%3*4,crimson);
        }
        c.Poly(onyx,(-11,-10),(10,-13),(8,3),(2,13),(-7,6));
        for(int i=0;i<4;i++)
            c.Stroke(i%2==0?clay:bone,2,(-9+i,-8+4*i),(1,-5+4*i),(10-i,-9+4*i));
        for(int side=-1;side<=1;side+=2)
        {
            int bend=side>0?lift:-lift;
            int x=side*28,y=side>0?bend-3:9+bend;
            int h=-13-bend/3;
            c.Stroke(onyx,9,(side*9,-6),(side*21,h),(x,y));
            c.Stroke(clay,7,(side*9,-6),(side*21,h),(x,y));
            c.Stroke(bone,4,(side*9,-7),(side*21,h-1),(x,y));
            c.Stroke(ivory,2,(side*10,-8),(side*20,h-3),(x,y));
            c.Jewel(side*21,h,4,wine,crimson,ivory);
            if(side>0)
            {
                int end=pose==2?y+28:y-26;
                c.Stroke(onyx,5,(23,2*y-end-12*Math.Sign(y-end)),(x,y),(37,end));
                c.Stroke(gold,2,(23,2*y-end-12*Math.Sign(y-end)),(x,y),(37,end));
                if(pose==2)
                {
                    c.Curve(gold,8,1,(37,end),(53,16),(51,-20));
                    c.Curve(ivory,3,1,(39,end),(55,16),(51,-20));
                }
                else
                {
                    c.Curve(gold,8,1,(37,end),(22,-47),(-22,-39));
                    c.Curve(ivory,3,1,(39,end-1),(22,-50),(-22,-39));
                }
            }
            else
            {
                c.Line(x-13,y-11,x+10,y+11,gold,3);
                c.Disk(x-13,y-11,6,wine);
                c.Jewel(x-13,y-11,6,orange,0xffb533,ivory);
            }
            c.Disk(x,y,4,clay);
            for(int i=-1;i<=1;i++)
                c.Line(x+i*2-1,y-1,x+i*2+2,y+3,bone,2);
        }
        c.Oval(tilt,-16,11,11,onyx);
        for(int j=-2;j<=2;j++)
        {
            c.Line(tilt+j*3,-19,tilt+j*8,-40+j*j*3,gold,2);
            c.Line(tilt+j*3,-21,tilt+j*8,-40+j*j*3,ivory);
        }
        c.Poly(clay,(tilt-10,-18),(tilt,-25),(tilt+11,-20),(tilt+7,-10),(tilt+1,-4),(tilt-6,-10));
        c.Stroke(bone,3,(tilt-9,-18),(tilt+1,-22),(tilt+10,-18));
        c.Stroke(gold,2,(tilt-9,-18),(tilt+1,-13),(tilt+10,-18));
        c.Jewel(tilt+1,-16,5,onyx,orange,ivory);
        c.Oval(tilt+1,-16,2,2,ivory);
        c.Jewel(tilt+1,-7,3,onyx,bone,ivory);
    }

    static int BrushAngle(int pose)=>pose switch{0=>0,1=>-8,2=>17,3=>-21,4=>10,5=>-17,6=>4,_=>-6};
    static (int X,int Y) CleaHand(int pose,int side)=>(27*side,-10+BrushAngle(pose));

    static void PaintPainter(NightCel c,int pose,bool mother)
    {
        const int ink=0x191421,mid=0x373042,gold=0xcb853e,leaf=0xf9c669,light=0xfff2c2,
            cool=0xa4b8ce,white=0xfffaf5,pitch=0x120f19;
        int sweep=pose is 2 or 3?12:pose==5?-7:0;
        int angle=BrushAngle(pose);
        // The hem breaks into individual drops of ink. Clea's white hair
        // hangs down. The Paintress has a high, windblown plume and palette.
        for(int i=-4;i<=4;i++)
        {
            int k=(13*i+pose*3+100)%11;
            int x=i*4-sweep,y=31+k-Math.Abs(i)*3;
            c.Curve(i%2==0?mid:pitch,7,1,(0,5),(3*i,23),(x,y));
            if(i%3==0)c.Line(x,y+3,x-1,y+5,ink,2);
        }
        c.Poly(ink,(-5,1),(7,4),(13,23),(5,30),(-8,22),(-11,30));
        c.Curve(gold,2,1,(-4,0),(7,3),(9,27));
        if(!mother)
        {
            c.Poly(mid,(-8,-27),(-16,-6),(-25,12),(-4,4),(18,11),(10,-14),(9,-25));
            c.Curve(cool,7,1,(-7,-25),(-17,-9),(-24,2));
            c.Curve(cool,6,1,(6,-25),(11,-10),(19,5));
        }
        c.Poly(pitch,(-11,-14),(-4,-19),(7,-18),(11,-13),(4,-1),(8,6),(-1,12),(-8,5),(-5,-2));
        c.Poly(mid,(-4,-13),(4,-14),(4,2),(0,8),(-3,2));
        c.Stroke(gold,2,(-8,-12),(1,-8),(7,-15));
        c.Stroke(leaf,1,(-9,-7),(3,-1),(-3,4),(5,8));
        c.Jewel(0,-8,3,leaf,mother?ink:0xe95225,light);
        for(int i=-1;i<=1;i+=2)
        {
            int elbowX=18*i,elbowY=-5+angle*(mother?i:1)/3;
            var (x,y)=mother?(27*i,-10+angle*i):CleaHand(pose,i);
            c.Stroke(pitch,5,(7*i,-14),(elbowX,elbowY),(x,y));
            c.Stroke(mid,3,(7*i,-13),(elbowX,elbowY),(x,y));
            c.Stroke(gold,1,(8*i,-15),(elbowX,elbowY-2),(x,y-2));
            c.Jewel(8*i,-14,4,gold,mid,leaf);
            if(mother && i<0)
            {
                c.Oval(x,y-3,10,5,gold);c.Oval(x,y-4,9,4,leaf);
                c.Oval(x+3,y-4,3,2,ink);
                c.Disk(x-4,y-6,2,white);c.Disk(x-6,y-3,1,ink);
            }
            else if(mother)
            {
                int u=x+17,v=y+angle;
                c.Line(x-7,y-angle/2,u,v,pitch,4);
                c.Line(x-7,y-angle/2,u,v,leaf,2);
                c.Line(u-4,v-angle/4,u,v,gold,5);
                c.Curve(white,6,1,(u,v),(u+5,v),(u+9,v+angle/3));
            }
            else
            {
                c.Curve(leaf,2,1,(x,y),(x+12*i,y+19),(x-11*i,20));
                c.Wheel(x+3*i,y,7,leaf,1,pose*9,53);
                c.Jewel(x+6*i,y,3,gold,leaf,light);
            }
            c.Disk(x,y,3,ink);c.Line(x-2,y-1,x+2,y-2,leaf);
        }
        c.Oval(0,-22,7,9,pitch);
        c.Stroke(gold,1,(-5,-23),(1,-17),(6,-23));
        c.Line(-3,-22,-1,-21,light);c.Line(4,-21,6,-22,light);
        for(int i=-5;i<=5;i++)
        {
            int line=i%2==0?white:cool;
            if(mother)
            {
                int shift=pose==3?10:pose==2?-7:2;
                int h=-53+(i*i*13+8*pose+99)%8+Math.Abs(i);
                var tip=(i*5+shift,h);
                c.Curve(cool,6,1,(i,-26),(i*3-6,-34),tip);
                c.Curve(line,4,1,(i,-25),(i*3-3,-32),tip);
            }
            else
            {
                int d=i is -5 or 5?16:i is -4 or 4?6:-4+(i*i+pose)%4;
                c.Curve(cool,6,1,(0,-30),(3*i,-31),(i*2,-21+d));
                c.Curve(line,3,1,(0,-31),(3*i,-31),(i*2,-21+d));
            }
        }
        if(mother)c.Stroke(leaf,2,(-8,-26),(0,-24),(8,-27));
    }

    static void PaintSimon(NightCel c,int pose)
    {
        const int ink=0x121524,black=0x212333,iron=0x4c5364,steel=0x8e9da9,
            white=0xf6ffff,pale=0xb7c0cd,teal=0x36b8d3;
        int lean=pose is 2 or 5 or 9?8:pose is 6 or 8?-4:2;
        int drop=pose is 3 or 6 or 8?-5:pose is 7 or 10?6:0;
        // Heavy black shoulder wrap with loose charcoal cloth strips.
        int trail=pose is 2 or 9?-12:pose is 7 or 10?12:0;
        for(int j=0;j<6;j++)
        {
            int end=-23-5*j;
            c.Curve(j%2==0?ink:iron,10,1,(lean-6,drop-12),(-13-j*3,12+j), (end,trail+20-j*5));
            c.Curve(steel,1,1,(lean-6,drop-15),(-19-j*3,14+j), (end,trail+21-j*5));
        }
        for(int side=-1;side<=1;side+=2)
        {
            int footX=side*(pose==1?17:11),footY=side<0?31+drop:33;
            c.Stroke(ink,10,(4*side,3),(footX,19),(footX-4,footY));
            c.Stroke(steel,7,(4*side,4),(footX,19),(footX-4,footY));
            c.Line(footX,22,footX-4,footY,iron,5);c.Line(footX-2,19,footX-6,footY,white,2);
            c.Line(footX-5,footY,footX+2,footY+2,steel,6);c.Line(footX-5,footY+3,footX+4,footY+4,white);
            c.Jewel(footX,17,5,iron,pale,white);
        }
        c.Poly(iron,(-9+lean,-16+drop),(10+lean,-16+drop),(8,1),(16,16),(0,10),(-20,16),(-8,1));
        c.Poly(steel,(lean-8,-16+drop),(lean+7,-15+drop),(4,1),(-10,9),(-5,2));
        c.Poly(pale,(lean+1,-10+drop),(lean+10,-15+drop),(4,1),(-4,5));
        c.Stroke(ink,3,(lean-6,-15+drop),(5,0),(-14,12));
        c.Line(-10,0,9,2,ink,4);
        c.Jewel(2,1,3,steel,teal,white);
        c.Oval(lean-10,-12+drop,11,8,ink);
        c.Wheel(lean-10,-12+drop,8,iron,2,28,31);
        int y0=-23+drop;
        c.Oval(lean,y0,8,10,ink);
        c.Poly(steel,(lean-6,y0-8),(lean+4,y0-10),(lean+8,y0-3),(lean+5,y0+6),(lean,y0+8),(lean-6,y0));
        c.Poly(black,(lean-4,y0-2),(lean+8,y0-5),(lean+5,y0+3),(lean+2,y0+6));
        c.Line(lean-2,y0-1,lean+2,y0,teal,2);c.P(lean+6,y0-2,white);
        c.Stroke(white,1,(lean-6,y0-3),(lean,y0-9),(lean+6,y0-8));
        c.Line(lean+2,y0+3,lean+3,y0+6,white);
        c.Curve(black,6,1,(lean-7,y0-5),(-24,y0-17),(-20,y0+6));
        (int x,int y,int tilt)=pose switch
        {
            10=>(PlayField.SimonRestX,PlayField.SimonRestY,0),
            >=8=>(PlayField.SimonGripX,PlayField.SimonGripY,0),
            1=>(15,-17,-31),2=>(17,-2,-2),3=>(16,-10,-75),4=>(16,-5,44),
            5=>(14,-6,-43),6=>(12,-20,-15),7=>(17,6,83),_=>(14,-14,17)
        };
        c.Stroke(black,8,(lean+6,-11+drop),(lean+12,-7+drop),(x,y));
        c.Line(lean+12,-8+drop,x,y,pale,5);
        c.Line(lean+11,-10+drop,x,y-2,white);
        if(pose>=8)return; // Held and phantom blades are stamped together during the combo.
        PaintGreatsword(c,x,y,tilt,0);
    }

    // Only the palette changes between steel and the three spectral copies.
    static void PaintGreatsword(NightCel c,int x,int y,int tilt,int color)
    {
        int ink=0x121524,black=0x212333,iron=0x4c5364,steel=0x8e9da9,
            white=0xf6ffff,glint=0xc3f5ff,pale=0xb7c0cd,teal=0x36b8d3,glass=0xdce4fd;
        if(color!=0)
        {
            // Green, carmine and amber rims keep the colour visible even
            // against the luminous white tip of the weapon in his hand.
            int hard=color switch {0xc5ffcc=>0x22de91,0xff73a2=>0xf53563,_=>0xff9e19};
            int dark=hard switch{0x22de91=>0x156b62,0xf53563=>0x922354,_=>0xab501f};
            (ink,black,iron,steel,pale,teal,glint,glass)=(dark,hard,hard,dark,color,white,hard,color);
        }
        // Fixed pixel poses. The glassy blade is nearly two body lengths,
        // with cracks and flecks of ink dissolving into the luminous tip.
        float a=tilt*PI/180,dx=Cos(a),dy=Sin(a);
        (int X,int Y) Q(int u,int v=0)=>(x+(int)Round(dx*u-dy*v),y+(int)Round(dy*u+dx*v));
        c.Stroke(ink,5,Q(-20),Q(11));
        c.Stroke(steel,2,Q(-19,-1),Q(10,-1));
        c.Poly(pale,Q(-24),Q(-18,-3),Q(-15),Q(-18,3));
        c.Poly(white,Q(8,-10),Q(106,-9),Q(PlayField.SimonReach),Q(106,10),Q(8,11));
        c.Poly(glint,Q(10,-9),Q(101,-8),Q(117,-3),Q(79,-5),Q(11,2));
        c.Poly(glass,Q(9,9),Q(106,8),Q(125),Q(60,1),Q(14,-5));
        c.Poly(white,Q(11,0),Q(61,-3),Q(122),Q(64,2));
        c.Poly(pale,Q(8,-9),Q(50,-8),Q(32,-6),Q(19,-1));
        c.Poly(steel,Q(9,9),Q(11,-4),Q(40,2),Q(20,4));
        c.Stroke(iron,1,Q(10,-7),Q(23,1),Q(39,-4),Q(35,-8));
        c.Stroke(pale,1,Q(25,8),Q(47,1),Q(59,4),Q(83,-5),Q(92,-3),Q(104,-7));
        c.Stroke(pale,1,Q(85,9),Q(76,1),Q(80,-4),Q(67,-8));
        for(int j=0;j<13;j++)
        {
            int u=15+j*5,v=(j*11%15)-7;
            c.Poly(j<3?iron:j<7?steel:white,Q(u,v),Q(u+2,v-2),Q(u+4,v+1));
        }
        c.Stroke(white,2,Q(11,10),Q(106,9),Q(PlayField.SimonReach));
        c.Stroke(black,5,Q(4,-14),Q(9,-10),Q(9,10),Q(4,14));
        c.Stroke(pale,2,Q(4,-15),Q(10,-10),Q(10,10),Q(4,15));
        c.Poly(iron,Q(7,-6),Q(24),Q(7,6));
        c.Jewel(x,y,5,ink,iron,pale);
        var guard=Q(10);
        c.Jewel(guard.X,guard.Y,5,steel,teal,white);
    }

    static void PaintNevron(NightCel c,int pose)
    {
        const int ash=0x28152a,red=0x7a2e1c,copper=0xdd6824,amber=0xffab36,hot=0xffeb99;
        if(pose<2)
        {
            // Leaping horned lancer. The cape is swept in the direction
            // opposite the long, thin golden lance.
            int kick=pose==0?0:11;
            for(int j=0;j<4;j++)
            {
                c.Curve(red,10,1,(-3,-15),(-24,4),(-47,j*10-13-kick));
                c.Curve(amber,3,1,(-3,-15),(-24,3),(-47,j*10-14-kick));
            }
            c.Poly(ash,(-21,0),(0,-6),(14,-15),(21,-2),(8,12),(-19,10));
            c.Stroke(copper,4,(-25,2),(-3,-2),(13,-14),(19,0),(10,8));
            for(int j=-1;j<=1;j+=2)
            {
                int x=j*24,y=19+j*7-kick;
                c.Stroke(red,7,(j*11,5),(x,8),(x+3,y));
                c.Stroke(amber,3,(j*11,4),(x,7),(x+3,y));
                c.Line(x+3,y,x+7,y+2,hot,3);
            }
            c.Poly(red,(10,-17),(22,-21),(33,-8),(20,-5),(16,-1));
            c.Stroke(amber,3,(8,-12),(20,-21),(33,-9),(21,-5));
            c.Line(21,-16,38,-36,hot,2);
            c.Jewel(23,-13,3,red,hot,hot);
            c.Line(-5,-4,1,-20,ash,12);
            c.Line(-7,-6,-1,-22,copper,5);
            c.Oval(4,-26,6,7,red);
            c.Wheel(4,-26,6,amber,2,10,48);
            c.Stroke(hot,2,(1,-25),(8,-27),(14,-34));
            int y0=pose==0?-43:6;
            c.Line(-7,-21,54,y0,copper,5);
            c.Line(-7,-21,54,y0,hot,2);
            return;
        }
        if(pose<4)
        {
            int v=pose==3?10:-5;
            // Two folded shields, a central helm and one heavy gauntlet.
            for(int i=-1;i<=1;i+=2)
            {
                c.Poly(ash,(i*2,-25+v),(i*33,-31+v),(i*28,19),(i*15,31),(0,19));
                c.Stroke(amber,3,(0,-24+v),(i*33,-31+v),(i*28,19),(i*15,31),(0,19));
                c.Stroke(red,6,(i*4,-19+v),(i*26,-23+v),(i*22,15),(i*15,23));
                c.Stroke(copper,3,(i*6,-13+v),(i*19,-18+v),(i*14,13),(i*5,18));
                c.Stroke(hot,1,(i*4,-19+v),(i*26,-23+v),(i*22,15),(i*15,23));
                c.Jewel(i*26,-5+v,5,red,amber,hot);
                c.Line(i*4,-21+v,i*16,-37+v,amber,3);
            }
            c.Jewel(0,-16+v,12,amber,red,hot);
            c.Stroke(hot,2,(-6,-16+v),(0,-12+v),(6,-16+v));
            c.Box(-11,-3+v,22,23,red);
            for(int i=-1;i<=2;i++)c.Line(i*6-3,3+v,i*6-3,19+v,copper,4);
            c.Line(-11,6+v,10,6+v,hot,2);
            c.Line(-11,20+v,10,20+v,amber,3);
            return;
        }
        bool cast=pose<6;
        int arm=cast?(pose==4?-24:-4):pose==6?-13:1;
        int shift=cast?0:9;
        for(int j=-1;j<=1;j+=2)
        {
            int toe=cast?j*8:j*arm*2+7;
            c.Stroke(ash,9,(0,1),(12*j,14),(toe,27));
            c.Stroke(amber,3,(0,1),(12*j,14),(toe,27));
            c.Stroke(red,7,(shift,-13),(shift+13*j,-10),(shift+j*25,arm));
            c.Stroke(amber,3,(shift,-14),(shift+13*j,-11),(shift+j*25,arm-1));
            c.Jewel(shift+j*25,arm,5,copper,hot,amber);
            if(cast)c.Curve(amber,6,1,(j*6,-8),(32*j,-29),(17*j,-34));
        }
        c.Line(0,3,shift,-15,ash,15);c.Line(-6,1,shift-5,-15,copper,4);
        c.Jewel(shift+1,-18,8,amber,red,hot);
        c.Jewel(shift+1,-17,4,ash,amber,hot);
        c.Curve(copper,4,1,(shift,-11),(-20,-2),(-42,-13));
        c.Curve(hot,2,1,(shift,-11),(-20,-3),(-42,-14));
    }
}
