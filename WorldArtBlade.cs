using static System.MathF;

internal static partial class WaveArt
{
    static void PaintBlade(NightCel c,MobKind k,int pose)
    {
        if(k==MobKind.Firewheel)PaintMagistrate(c,pose);
        else if(k==MobKind.Snowblade)PaintSnowDuel(c,pose);
        else PaintMoyuan(c,pose);
    }

    static void PaintMagistrate(NightCel c,int pose)
    {
        const int coal=0x160f20,black=0x241d2b,lead=0x48445b,hem=0xefbe67,gilt=0xbb7436,
            shine=0xfff5b4,red=0xb32c35,blood=0x711c2c,wine=0x48172b,trim=0x539392;
        int toss=pose switch { 1=>18, 4=>9, 6=>14, 7=>21, _=>0};
        // Back mantle, sharp upswept shoulders and pleated court robes.
        c.Poly(coal,(-28,-21),(-19,-17),(25,-20),(18,2),(27,29-toss),(15,26),(-41,32-toss),(-32,13-toss),(-48,16-toss));
        c.Poly(black,(-23,-15),(-12,-12),(-13,22),(-38,30-toss),(-29,13-toss),(-46,15-toss));
        c.Curve(lead,2,1,(-28,-17),(-18,-4),(-46,15-toss));
        c.Poly(lead,(17,-12),(22,14),(26,25-toss),(19,16));
        for(int i=-1;i<=1;i+=2)
        {
            c.Line(6*i,19,9*i,36,coal,8);
            c.Line(10*i,24,12*i,33,lead,2);
            c.Line(7*i,36,i*14,36,black,5);
            c.Line(6*i,38,i*14,38,gilt);
        }
        c.Poly(wine,(-10,-2),(10,-2),(21,25),(4,30),(-22,25));
        for(int i=-3;i<=3;i++)
        {
            int x=6*i-toss/3,y=27-Math.Abs(i)-toss*Math.Abs(i)/12;
            c.Poly(i%2==0?red:blood,(3*i-2,0),(3*i+1,0),(x+3,y),(x-3,y));
            c.Line(3*i,4,x-2,y-3,0xe85239);
            c.Line(x-2,y-1,x+3,y,hem,2);
            c.Jewel(x,y-6,2,gilt,trim,hem);
        }
        c.Poly(blood,(-17,-15),(-7,-19),(14,-15),(10,3),(-11,3));
        c.Poly(red,(-9,-17),(9,-16),(8,-5),(-7,-2));
        c.Stroke(hem,2,(9,-16),(1,-10),(-4,-3));
        c.Wheel(-7,-10,4,gilt,2,5,52);
        c.Jewel(-7,-10,3,hem,trim,shine);
        c.Wheel(7,-10,3,trim,2,41,49);
        c.Box(-11,-2,23,6,coal);
        c.Line(-11,-2,11,-2,gilt);
        c.Line(-11,3,11,3,hem);
        c.Oval(1,0,5,3,gilt);
        c.Jewel(1,0,3,shine,blood,shine);
        foreach(int j in new[]{-1,1})
        {
            int dy=pose switch{1=>6,2=>-5*j,3=>5*j,5=>-19,6=>-9*j,7=>9*j,8=>-4,_=>8};
            int h=j*(pose is 2 or 3 or 6 or 7?29:22);
            c.Line(12*j,-13,h,-6+dy,wine,12);
            c.Line(13*j,-14,h,-8+dy,blood,9);
            c.Line(13*j,-14,h,-10+dy,red,3);
            c.Poly(red,(h,-13+dy),(h,-1+dy),(h-7*j,5+dy),(h-9*j,-8+dy));
            c.Stroke(hem,2,(h,-13+dy),(h,-1+dy),(h-7*j,4+dy));
            c.Line(h-3*j,-11+dy,h-3*j,dy,trim,2);
            c.Disk(h+2*j,-8+dy,3,black);
            c.Line(h+j,-10+dy,h+4*j,-10+dy,hem);
            c.Poly(coal,(0,-19),(27*j,-22),(20*j,-12),(17*j,-13),(18*j,-7));
            c.Poly(lead,(4,-19),(27*j,-22),(15*j,-17));
            c.Line(5*j,-19,26*j,-22,hem);
            c.Jewel(12*j,-17,3,gilt,trim,shine);
        }
        c.Oval(0,-20,9,4,gilt);c.Oval(0,-21,8,3,black);
        c.Line(-7,-18,7,-18,hem);
        if(pose<5)
        {
            c.Poly(coal,(-9,-32),(-6,-44),(6,-45),(9,-33));
            c.Stroke(lead,2,(-7,-40),(-1,-43),(5,-43),(8,-37));
            c.Line(-8,-35,8,-35,gilt,2);
            c.Jewel(1,-35,3,hem,red,shine);
            c.Oval(0,-28,8,8,gilt);
            c.Poly(hem,(-6,-32),(0,-34),(7,-31),(6,-24),(1,-20),(-6,-26));
            for(int i=-1;i<=1;i+=2)
            {
                c.Stroke(coal,2,(i,-29),(5*i,-31),(7*i,-30));
                c.Line(2*i,-28,5*i,-29,black,2);
                c.P(4*i,-29,pose<4?shine:0xb5ff41);
                c.Stroke(gilt,1,(i,-27),(5*i,-26),(4*i,-24));
                c.Line(i,-25,4*i,-23,coal);
            }
            c.Line(0,-29,1,-26,shine);
            c.Line(-1,-23,2,-23,gilt);
        }
        if(pose>=4)
        {
            // Acid flame replaces the face and cap in the second phase.
            for(int i=-4;i<=4;i++)
            {
                int v=(i*13+pose*17+60)%11;
                int x=2*i,h=pose==4?-27-v:-43+Math.Abs(i)*2-v;
                int bend=pose==7?-7:pose==6?8:3;
                c.Curve(0x488439,7,1,(0,-22),(x*2-bend,-31),(x+bend,h));
                c.Curve(0xb3f52b,5,1,(0,-22),(x*2-bend,-30),(x+bend,h+3));
                if(i%2==0)c.Curve(0xfaff9e,4,1,(0,-22),(x,-29),(x+bend,h+9));
            }
            c.Line(-6,-21,7,-21,shine,2);
        }
    }

    static void PaintMoyuan(NightCel c,int pose)
    {
        const int ink=0x211429,steel=0x423249,slate=0x766073,bronze=0xa5532b,ochre=0xd59743,
            sun=0xffce6e,red=0xbd191e,silk=0xff4728,cream=0xffddb3,brown=0x622d26;
        bool punch=pose is 2 or 4;
        int tilt=punch?9:pose==1?-3:0,y=pose==4?8:pose==3?-4:0;
        var neck=(tilt,y-16);
        // Knife on the back. Brocade drapes over a black, split tunic.
        c.Stroke(ink,5,(-35,-36),(-11,-11),(26,21-y));
        c.Line(-35,-36,-14,-15,bronze,3);
        c.Line(-24,-34,-34,-24,sun,2);
        c.Line(-23,-20,26,19-y,slate);
        for(int sign=-1;sign<=1;sign+=2)
        {
            int knee=(punch?15:12)*sign;
            int heel=sign<0?(punch?-29:-16):14;
            int h=sign<0 && punch?21:32;
            c.Stroke(ink,10,(sign*4,6),(knee,17),(heel,h));
            c.Stroke(steel,6,(sign*5,9),(knee,17),(heel,h));
            c.Line(knee-3,16,knee+3,18,bronze,3);
            c.Line(heel-3,h+2,heel+5,h+2,ink,6);
            c.Line(heel-5,h+4,heel+7,h+4,ochre);
        }
        c.Poly(ink,(tilt-15,y-16),(tilt+15,y-17),(10,0),(22,23),(1,15),(-24,28),(-10,1));
        c.Poly(steel,(tilt-12,y-12),(tilt+11,y-15),(6,5),(-14,19),(-9,4));
        c.Stroke(slate,2,(tilt-7,y-14),(6,0),(19,21));
        c.Stroke(ochre,2,(tilt+6,y-14),(-4,-2),(-6,6),(-21,24));
        c.Poly(bronze,(tilt-16,y-18),(tilt+12,y-18),(13,3),(1,0),(-13,-4),(-14,16),(-34,26-y),(-29,10-y),(-48,8-y));
        c.Poly(ochre,(tilt-13,y-17),(tilt+13,y-17),(8,-2),(-11,-7),(-24,7-y),(-46,8-y));
        c.Poly(ochre,(-14,-5),(-19,14),(-33,23-y),(-26,8-y));
        c.Curve(sun,3,1,neck,(-7,-6),(-43,7-y));
        c.Stroke(sun,1,(-29,10-y),(-18,9-y),(-25,16-y),(-19,15-y));
        c.Poly(ink,(-9,2),(11,-1),(9,5),(-9,6));
        c.Line(-8,3,10,1,red,3);
        c.Jewel(6,2,4,bronze,sun,cream);
        c.Curve(red,4,1,(2,3),(-12,27),(-39,18-y));
        for(int j=-1;j<=1;j+=2)
        {
            int x=j<0?(pose==3?1:-22):pose switch{ 1=>8,2=>43,3=>14,4=>24,5=>21,6=>27,_=>24 };
            int h=j<0?(pose==3?-34:1+y):pose switch { 1=>-12,2=>-9,3=>-39,4=>22,5=>16,6=>-31,_=>0 };
            int jointX=j<0?tilt-18:(x+tilt)/2+3;
            int jointY=(h-10+y)/2+4;
            c.Stroke(ink,10,(tilt+j*8,y-11),(jointX,jointY),(x,h));
            c.Stroke(steel,6,(tilt+j*8,y-13),(jointX,jointY-1),(x,h));
            c.Line(jointX,jointY-2,x,h-1,bronze,5);
            c.Line(jointX,jointY-3,x,h-3,sun);
            c.Disk(x,h,5,ink);c.Disk(x,h-1,4,punch?red:bronze);
            for(int i=-1;i<=1;i++)c.Line(x+2*i,h-3,x+2*i,h-1,punch?0xffbe56:sun);
            c.Oval(tilt+j*12,y-14,8,6,bronze);
            c.Wheel(tilt+j*12,y-14,6,sun,2,33,31);
            c.Jewel(tilt+j*12,y-14,4,ochre,steel,silk);
        }
        int x0=tilt+3,y0=y-22;
        c.Oval(x0,y0,8,9,brown);
        c.Poly(0xdf9462,(x0-6,y0-5),(x0+7,y0-5),(x0+7,y0+2),(x0+4,y0+7),(x0-3,y0+5));
        c.Line(x0-1,y0+5,x0+4,y0+6,brown,2);
        c.Stroke(ink,2,(x0-2,y0-2),(x0+3,y0),(x0+7,y0-2));
        c.Line(x0,y0,x0+2,y0,silk);
        c.P(x0+6,y0,cream);
        for(int j=-4;j<=4;j++)
        {
            int h=(j*j*7)%11;
            c.Curve(ink,6,1,(x0+j*2,y0-3),(x0+j*2-3,y0-13),(x0+j*3-8,y0-7-h));
            c.Curve(0x965232,3,1,(x0+j*2,y0-4),(x0+j*2-4,y0-13),(x0+j*3-8,y0-6-h));
        }
        c.Curve(brown,6,1,(x0-5,y0-5),(x0-13,y0),(x0-5,y0+10));
        c.Curve(ochre,1,1,(x0-7,y0-7),(x0-13,y0),(x0-6,y0+10));
    }

    static void PaintSnowDuel(NightCel c,int pose)
    {
        const int ink=0x141528,navy=0x2d3151,iron=0x535681,blue=0x599ad3,glow=0x8ce5ff,white=0xe4f6ff,
            dark=0x414d6e,snow=0xa1b8de,blood=0xa21c43;
        int tip=pose switch{1=>-5,2 or 5=>10,3=>7,6=>4,_=>0},h=pose switch{2 or 5=>5,3=>11,6=>-6,_=>0};
        bool flash=pose is 4 or 5;
        int light=flash?0xff2a4a:glow;
        int wind=pose is 2 or 5?21:pose==6?-10:0;
        c.Stroke(ink,9,(-3,1),(-11,17),(-18,33-wind/2));
        c.Stroke(navy,5,(-3,1),(-10,17),(-17,33-wind/2));
        c.Stroke(ink,9,(2,1),(13,15+h/2),(9,34));
        c.Line(12,20,10,31,dark,4);
        c.Line(8,34,16,35,navy,5);
        // Ripped long cloak, a pair of brooches and fur collar.
        for(int i=-4;i<=4;i++)
        {
            int tail=8*i-10-wind/3,fray=25-i*i/2-wind+7*(i%2);
            c.Poly(ink,(tip+4*i,h-14),(tip+4*i+5,h-14),(tail+6,fray),(tail,fray+6),(tail+1,fray-4),(tail-5,fray+1));
            c.Curve(i%2==0?navy:dark,7,1,(tip+4*i,h-11),(-6+5*i,6-wind/2),(tail,fray));
            c.Line(tail+2,fray-6,tail+3,fray-3,iron);
        }
        c.Poly(ink,(tip-10,h-13),(tip+13,h-15),(8,4),(4,23),(-9,12));
        c.Poly(iron,(tip+6,h-12),(tip+10,h-13),(1,7),(-8,19),(-6,8));
        c.Line(-7,3,9,3,blood,4);
        c.Curve(blood,4,1,(4,4),(-27,26-wind*2),(-40,13-wind));
        c.Jewel(6,4,3,white,blue,glow);
        int x=tip+1,y=h-22;
        c.Oval(x,y,9,10,ink);
        c.Stroke(navy,3,(x-5,y),(x+4,y+4),(x+7,y));
        c.Line(x-2,y,x+2,y+1,light,2);
        c.P(x+6,y,light);
        c.Line(x+3,y+3,x+3,y+8,dark);
        c.Oval(x-4,y-9,5,6,dark);
        for(int i=0;i<6;i++)
        {
            int u=x-34-i*2,v=y+13-4*i-wind;
            c.Curve(dark,6,1,(x-3,y-10),(x-17,y-20+i),(u,v));
            c.Curve(i%2==0?snow:iron,3,1,(x-4,y-12),(x-17,y-20+i),(u,v));
        }
        for(int i=-4;i<=4;i++)
        {
            int drop=i is -4 or -3 or 4?10:-2-(i%3);
            c.Curve(dark,5,1,(x-1,y-9),(x+3*i,y-12),(x+2*i,y+drop));
            c.Curve(i%2==0?white:snow,3,1,(x-2,y-10),(x+3*i,y-12),(x+2*i,y+drop));
        }
        for(int j=-1;j<=1;j+=2)
        {
            for(int i=0;i<7;i++)
            {
                var a=(tip+j*(i*2),h-13-i/2);
                var b=(tip+j*(12+i*2),h-7+(i%3)*3);
                c.Curve(i%2==1?iron:dark,7,1,a,(a.Item1+6*j,h-15),b);
                c.Line(a.Item1,a.Item2-2,b.Item1-j*3,b.Item2-4,snow);
            }
            c.Jewel(tip+j*10,h-11,3,snow,blue,white);
        }
        (int ax,int ay,int bx,int by)=pose switch
        {
            1=>(8,-13,32,-49),2=>(20,-6,54,-4),3=>(16,7,47,33),4=>(4,-7,15,-50),
            5=>(19,-8,50,-33),6=>(14,-29,20,-54),_=>(12,1,36,36)
        };
        c.Line(tip+8,h-10,ax,ay,ink,9);
        c.Line(tip+6,h-10,ax,ay,navy,5);
        c.Line(tip+7,h-13,ax,ay-3,iron,2);
        c.Disk(ax,ay,4,ink);
        int dx=(bx-ax)/6,dy=(by-ay)/6;
        c.Line(ax-dx*2,ay-dy*2,ax+dx,ay+dy,dark,3);
        c.Curve(light,6,1,(ax+dx,ay+dy),((ax+bx)/2,(ay+by)/2+4),(bx,by));
        c.Curve(white,3,1,(ax+dx,ay+dy-1),((ax+bx)/2,(ay+by)/2+2),(bx,by));
        c.Line(ax+dx-dy,ay+dy+dx,ax+dx+dy,ay+dy-dx,snow,3);
        c.Jewel(ax+dx,ay+dy,4,ink,blue,light);
    }
}
