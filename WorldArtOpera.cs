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
        const int ink=0x1a192b,ash=0x6b5662,sand=0xbea391,silk=0xfffcf2,ivory=0xf7dfd3,
            pearl=0xddc5bd,gold=0xecd19e,grey=0x615f71;
        if(pose==5)
        {
            // Needle-first dive. Body, legs and crest drawn in profile
            // instead of rotating the idle cel.
            c.Curve(silk,13,1,(-14,-4),(-36,-10),(-53,-18));
            c.Curve(pearl,11,1,(-18,3),(-37,13),(-52,18));
            c.Curve(silk,8,1,(-13,0),(-17,15),(-50,20));
            c.Oval(-11,1,17,11,ash);
            c.Oval(-10,0,16,10,pearl);c.Oval(-7,-3,14,7,ivory);
            c.Oval(8,0,8,7,ink);
            c.Oval(19,-6,13,11,silk);
            c.Poly(silk,(19,-10),(53,-26),(25,-3));
            c.Poly(ink,(13,-1),(30,-6),(22,4),(18,5));
            c.Line(0,8,46,8,sand,3);c.Line(0,8,51,8,silk);
            c.Wheel(-1,8,3,sand);
            c.Stroke(ink,3,(10,1),(17,11),(25,7));
            c.Stroke(gold,1,(10,1),(17,11),(25,7));
            return;
        }
        int lean=pose==0?-3:pose is 1 or 3?3:pose==4?8:1;
        int tilt=pose switch{0=>0,1=>-3,2=>5,3=>-7,4=>10,_=>8};
        int y=pose==6?7:0;
        // Thin stilt legs fold around the pearlescent abdomen.
        c.Curve(ink,4,1,(-7,8),(-10,22),(5,30+y));
        c.Curve(ash,2,1,(-7,8),(-10,21),(6,30+y));
        c.Curve(ink,4,1,(7,10),(9,36+y),(3,50));
        c.Curve(sand,2,1,(7,10),(8,36+y),(3,50));
        c.Disk(5,29+y,4,ink);c.Disk(4,29+y,2,grey);
        c.Oval(0,8+y,14,15,ink);
        c.Oval(0,7+y,13,15,pearl);c.Oval(1,4+y,12,13,ivory);c.Oval(2,1+y,10,10,silk);
        c.Curve(silk,4,1,(-10,5+y),(-8,17+y),(2,17+y));
        c.Poly(ink,(-11,-19+y),(11,-20+y),(6,-5+y),(-6,-8+y));
        c.Poly(ash,(-8,-17+y),(9,-17+y),(5,-6+y),(-5,-9+y));
        c.Stroke(silk,2,(-7,-14+y),(0,-9+y),(7,-17+y));
        for(int j=-1;j<=1;j+=2)
        {
            int ax=j*(pose==3?26:pose==4?14:6);
            int ay=y+(pose==3?-17:pose==4?-26:j==1?-13:-19);
            c.Stroke(ink,5,(j*8,-14+y),(j*14,-1+y),(ax,ay));
            c.Stroke(sand,3,(j*8,-14+y),(j*14,-1+y),(ax,ay));
            c.Line(j*13,-1+y,ax,ay,ivory);
            c.Disk(ax,ay,2,ink);
            c.Curve(ink,3,1,(j*13,1+y),(j*22,18+y),(6,28+y));
            c.Curve(gold,2,1,(j*13,1+y),(j*21,18+y),(6,28+y));
            c.Oval(14*j,1+y,3,6,ash);c.Oval(14*j,1+y,2,5,gold);c.Oval(14*j,1+y,1,3,ink);
        }
        for(int j=-7;j<=7;j++)
        {
            int x=lean+5*j;
            c.Curve(j%2==0?ivory:pearl,6,1,(lean,-25+y),(j*4,-19+y),(x,-6+y+Math.Abs(j%3)*9));
        }
        c.Oval(lean,-25+y,15,14,silk);
        c.Poly(silk,(-8+lean,-34+y),(tilt*2,-54+y),(9+lean,-32+y));
        c.Stroke(ash,2,(lean-12,-34+y),(tilt*2,-54+y),(lean+13,-32+y));
        c.Line(lean-5,-35+y,tilt*2,-51+y,ivory,2);
        c.Poly(ink,(lean-10,-23+y),(lean-3,-27+y),(lean+11,-20+y),(lean+7,-14+y),(lean+1,-11+y));
        c.Poly(ivory,(lean-8,-21+y),(lean-4,-24+y),(lean+8,-20+y),(lean+5,-16+y),(lean+1,-14+y));
        c.Stroke(ink,2,(lean-3,-20+y),(lean,-15+y),(lean+1,-11+y));
        if(pose==4 || pose==6)
        {
            c.Line(lean+9,-39+y,lean+14,30+y,ink,4);
            c.Line(lean+9,-39+y,lean+14,30+y,gold,2);
            c.Oval(lean+9,-37+y,3,7,sand);
            c.Oval(lean+9,-37+y,1,5,ink);
        }
    }

    static void PaintTide(NightCel c,int pose)
    {
        const int navy=0x09162e,dark=0x102846,teal=0x1a5365,blue=0x2383a7,glow=0x0acbe6,
            ice=0x67ffff,light=0xddffff,grey=0x59677d;
        int phase=pose switch{0=>8,1=>-5,2=>2,3=>-11,4=>15,_=>-2};
        bool dim=pose==4;
        for(int i=-1;i<=1;i+=2)
        {
            // The six turquoise fins are separate teardrops with a
            // translucent-looking inner highlight, on a dark body.
            for(int j=0;j<3;j++)
            {
                int w=(pose==4?24:37)-6*j,x=i*w;
                int y=-8+j*12+phase;
                var from=(i*7,-7+j*3);
                var mid=(i*(15+j),y-7);
                var tip=(x,y);
                c.Curve(teal,5,10,from,mid,tip);
                c.Disk(x,y,6,blue);
                c.Curve(dim?blue:glow,4,9,from,mid,tip);
                c.Disk(x,y,5,dim?blue:glow);
                c.Curve(dim?glow:ice,1,3,from,(mid.Item1,y-9),(x,y-3));
                c.Line(x-i*4,y-4,x+i,y-4,dim?blue:light);
            }
            c.Curve(navy,3,1,(i*8,4),(i*13,26),(i*3,42));
            c.Curve(teal,2,1,(i*5,9),(i*11,20),(i*8,34));
            c.Curve(navy,3,1,(i*7,-13),(i*20,2),(i*7,9));
        }
        c.Oval(0,10,10,18,navy);
        c.Poly(dark,(-8,6),(0,-3),(8,6),(4,20),(0,30),(-5,20));
        c.Poly(blue,(-7,14),(1,20),(6,15),(2,25),(0,29),(-6,21));
        c.Poly(ice,(-5,17),(0,22),(5,18),(1,27));
        c.Oval(0,-7,9,12,navy);
        for(int j=-3;j<=3;j++)
        {
            int x=j*6,y=-27+j*j;
            c.Oval(x,y,7,6,navy);c.Oval(x,y-1,6,5,teal);
            c.Oval(x,y-2,5,3,grey);
            c.Line(x-4,y,x+1,y+2,dark,2);
        }
        c.Oval(0,-18,13,11,navy);
        c.Curve(teal,3,1,(-11,-17),(-2,-30),(12,-18));
        for(int j=-1;j<=1;j+=2)
        {
            c.Oval(j*6,-18,3,5,glow);
            c.Oval(j*6,-20,2,3,ice);
            c.P(j*6,-21,light);
            c.Curve(blue,4,1,(j*10,-22),(j*6,-32),(j*13,-39));
            c.Oval(j*9,-31+phase/4,5,5,glow);
            c.Disk(j*9,-32+phase/4,3,ice);
            c.Disk(j*9,-34+phase/4,1,light);
        }
        c.Jewel(0,-31,6,blue,glow,light);
        c.Jewel(0,-33,3,ice,light,light);
        if(pose is 3 or 5)
        {
            for(int j=0;j<4;j++)
                c.Wheel(0,-5,35+j%2*4,ice,1,16*j+3,9);
        }
    }

    static void PaintDancer(NightCel c,bool dancer,int pose)
    {
        const int ink=0x1e1120,wine=0x601329,red=0xbd1834,rose=0xf62949,satin=0xff7274,
            ochre=0xc67a49,gold=0xffd288,ivory=0xffefce;
        if(dancer)
        {
            int jump=pose==1?11:-3;
            for(int i=-1;i<=1;i+=2)
            {
                c.Stroke(ink,4,(0,6),(i*9,13),(i*11-6,jump+17));
                c.Curve(ink,4,1,(4,-19),(15*i,-27),(18*i,-36));
                c.Curve(ochre,2,1,(4,-19),(15*i,-27),(18*i,-36));
            }
            for(int j=-3;j<=3;j++)
            {
                c.Poly(j%2==1?rose:red,(0,-6),(j*5-10,12),(j*5-8,21));
                c.Line(0,-4,j*5-10,18,satin);
            }
            c.Oval(3,-3,9,9,ink);
            c.Line(3,-3,21,2,ink,4);
            c.Line(7,10,30,-7,ochre,3);
            c.Poly(ivory,(14,6),(43,-17),(37,-6),(30,0));
            c.Line(20,2,40,-12,gold,2);
            c.Oval(5,-14,14,12,ink);c.Oval(5,-15,13,11,ivory);
            c.Poly(ivory,(-7,-17),(-21,-23),(-7,-9));
            c.Poly(ivory,(8,-16),(22,-22),(16,-10));
            c.Oval(3,-14,3,5,ink);c.Oval(13,-15,2,4,ink);
            c.Jewel(-6,-19,4,ochre,gold,ivory);
            return;
        }
        if(pose is >=5 and <=7)
        {
            c.Oval(0,0,29,29,ink);c.Disk(0,0,27,red);c.Oval(-3,-3,22,23,rose);
            for(int j=0;j<6;j++)
            {
                float angle=j*Tau/6+pose*1.14f;
                int x=(int)Round(27*Cos(angle)),y=(int)Round(27*Sin(angle));
                c.Curve(wine,3,1,(2,0),(x/2-y/2,y/2+x/2),(x,y));
                c.Curve(satin,1,1,(3,1),(x/2-y/2+2,y/2+x/2+2),(x,y));
            }
            c.Jewel(0,0,6,wine,red,satin);
            return;
        }
        bool run=pose==3 || pose==4,spin=pose>=8;
        int bend=run?16:pose==2?-7:spin?4:1;
        int shift=pose==4?6:pose==9?-5:0;
        for(int i=-1;i<=1;i+=2)
        {
            int x=run?-19+i*12:i*6;
            c.Stroke(ink,3,(i*2,7),(i*9+shift,26),(x,run?33:41));
            c.Line(x-3,run?34:42,x+3,run?34:42,gold);
        }
        // Single bell skirt with a split down one side and upturned hem.
        int spread=spin?32:run?24:17;
        for(int i=-1;i<=1;i+=2)
        {
            int x=spread*i-bend,y=spin?15+i*shift:29+shift;
            c.Curve(ink,17,5,(0,5),(x*3/4,33),(x,y-5));
            c.Poly(wine,(-3,0),(6,0),(x,y),(0,34+shift/2),(-5,25));
            c.Poly(red,(0,1),(11*i,6),(x,y-2),(x-i*6,y+2),(0,29));
            c.Curve(rose,13,2,(i*5,6),(x*2/3,34+shift),(x,y-5));
            c.Curve(satin,2,1,(i*7,7),(x*2/3,30+shift),(x,y-4));
        }
        c.Poly(rose,(-8,3),(8,1),(6,22),(-7,31),(-17,29));
        c.Curve(ink,4,2,(0,3),(-1,-7),(bend,-14));
        for(int j=-1;j<=1;j+=2)
        {
            int x=pose==2?bend+16+j*3:bend+19*j;
            int y=pose==2?-25+j*6:run?-9:spin?-13+j*8:-5;
            c.Stroke(ink,3,(bend,-12),(bend+9*j,-3),(x,y));
            c.Line(x-1,y,x+1,y,gold,3);
        }
        int h=run?-11:-21;
        for(int j=0;j<3;j++)
        {
            var tip=(bend-31-j*4,h-10+10*j+shift);
            c.Curve(wine,6,1,(bend-6,h),(bend-21,h-11+j*13),tip);
            c.Curve(satin,3,1,(bend-7,h),(bend-21,h-9+j*11),tip);
        }
        c.Oval(bend,h,11,9,ink);c.Oval(bend-1,h-1,9,8,red);
        c.Oval(bend-3,h-2,6,5,rose);
        c.Line(bend+2,h-5,bend+8,h-3,ink,3);
        c.Line(bend+5,h-4,bend+7,h-4,ivory);
        for(int i=0;i<2;i++)
        {
            c.Curve(ink,4,1,(bend+3*i,h-6),(bend+9*i-7,h-23),(bend+15*i-5,h-25));
            c.Curve(gold,1,1,(bend+3*i,h-6),(bend+9*i-6,h-23),(bend+15*i-5,h-25));
        }
        c.Jewel(bend,h+8,3,wine,gold,ivory);
        if(spin)
        {
            for(int j=-1;j<=1;j+=2)
                c.Curve(ivory,4,1,(-34,shift),(0,j*25),(35,-shift));
        }
    }
}
