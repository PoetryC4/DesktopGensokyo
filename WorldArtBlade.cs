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
                c.P(4*i,-29,pose<4?shine:0x9aff88);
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
                c.Curve(0x168448,7,1,(0,-22),(x*2-bend,-31),(x+bend,h));
                c.Curve(0x64ed40,5,1,(0,-22),(x*2-bend,-30),(x+bend,h+3));
                if(i%2==0)c.Curve(0xcaffbb,4,1,(0,-22),(x,-29),(x+bend,h+9));
            }
            c.Line(-6,-21,7,-21,0xafff9c,2);
        }
    }

    static void PaintMoyuan(NightCel c,int pose)
    {
        const int ink=0x161622,night=0x24212d,charcoal=0x35313a,ash=0x524b4d,
            dust=0x76695d,linen=0x9a8870,rust=0x714732,bronze=0xa97b46,
            gilt=0xdbc082,light=0xffedb3,skin=0xc38762;
        bool lunge=pose is 2 or 4;
        int x=lunge?10:pose==1?-4:0,y=pose switch {4=>7,3=>-4,1=>3,_=>0};
        int wind=lunge?19:pose==6?13:pose==3?9:4;
        // A single frayed travelling cloak, caught to one side in a rush.
        c.Poly(ink,(x-12,y-22),(x+11,y-17),(18,9),(23,26),(6,21),(-19,34-wind),
            (-17,27-wind),(-30-wind,30-wind),(-24-wind,20-wind),(-28-wind,21-wind),(-19,y-9));
        c.Poly(charcoal,(x-13,y-19),(-19-wind,6-wind),(-27-wind,26-wind),(-17-wind,17-wind),(-8,y-8));
        c.Curve(ash,3,1,(x-12,y-19),(-21-wind,1-wind),(-26-wind,22-wind));
        c.Curve(dust,1,1,(x-14,y-18),(-22-wind,2-wind),(-28-wind,17-wind));
        for(int j=0;j<5;j++)
        {
            int a=-27-wind+j*3;
            c.Line(a,23-wind-j,a-3,26-wind-j+(j*5)%7,j%2==0?night:ash);
        }
        // Wide trousers taper into wrapped boots. Only the front foot plants.
        foreach(int d in new[]{-1,1})
        {
            int knee=d*13+(lunge?4:0),ankle=d*(lunge?23:12),h=d<0&&lunge?21:pose==3&&d>0?25:38;
            c.Stroke(ink,10,(d*5,5),(knee,h-15),(ankle,h-3));
            c.Stroke(charcoal,7,(d*5,6),(knee,h-15),(ankle,h-6));
            c.Line(knee+2,h-16,ankle,h-8,ash,2);
            c.Line(ankle-1,h-4,ankle+4,h,ink,5);
            c.Line(ankle-3,h+2,ankle+7,h+2,dust);
            for(int i=0;i<3;i++)c.Line(ankle-3,h-9+2*i,ankle+3,h-10+2*i,i==1?ink:ash);
        }
        c.Poly(night,(x-12,y-16),(x+14,y-14),(10,1),(18,19),(7,23),(3,14),(-4,26),(-18,22),(-11,4));
        c.Poly(charcoal,(-8,3),(-15,21),(-7,18),(0,7),(4,18),(13,21),(9,5));
        c.Stroke(ash,2,(x+10,y-13),(0,-2),(-7,16),(-11,20));
        c.Stroke(ink,3,(x+5,y-13),(-6,-3),(-9,10));
        for(int i=0;i<3;i++)
        {
            int u=i*3;
            c.Stroke(ink,4,(-11-i,-3+u),(1,-5+u),(12,-3+u));
            c.Stroke(i==1?bronze:ash,1,(-11-i,-4+u),(1,-6+u),(12,-4+u));
        }
        c.Jewel(2,-1,3,rust,bronze,gilt);
        c.Line(6,1,8,10,bronze);c.P(8,11,gilt);
        // The loose rear hand keeps the long, narrow dark-red blade low.
        int sx=lunge?-27:-19,sy=pose==3?-6:9;
        c.Stroke(ink,9,(x-11,y-15),(-17,y-7),(sx,sy));
        c.Stroke(charcoal,6,(x-11,y-15),(-18,y-7),(sx,sy));
        c.Line(sx,sy,sx-13-wind/2,sy-48,ink,4);
        c.Line(sx-1,sy-5,sx-13-wind/2,sy-48,0x833032,2);
        c.Line(sx-3,sy-8,sx-13-wind/2,sy-48,0xd85941);
        c.Line(sx-6,sy-4,sx+3,sy-6,bronze,2);
        c.Line(sx,sy-3,sx+3,sy+9,night,3);
        c.Line(sx,sy+9,sx+4,sy+8,bronze,2);
        c.Oval(sx,sy,3,3,rust);c.Line(sx-2,sy-1,sx+1,sy,skin,2);
        // Open palm, two-finger seal, wind-up, thrust and ground strike.
        var (ex,ey,hx,hy)=pose switch
        {
            1=>(14,-3,4,-10),2=>(29,-10,43,-13),3=>(21,-25,20,-36),
            4=>(26,9,31,26),5=>(19,-6,10,-14),6=>(23,-15,31,-27),
            _=>(17,-1,21,9)
        };
        c.Stroke(ink,10,(x+10,y-15),(ex,ey),(hx,hy));
        c.Stroke(charcoal,7,(x+11,y-15),(ex,ey),(hx,hy));
        c.Stroke(ash,2,(x+12,y-16),(ex+2,ey-2),(hx,hy-2));
        int wx=(hx*3+ex)/4,wy=(hy*3+ey)/4;
        c.Line(wx,wy,hx,hy,night,6);c.Line(wx-1,wy-2,hx,hy-1,dust);
        c.Oval(hx,hy,3,3,rust);c.Oval(hx,hy-1,2,2,skin);
        if(!lunge)
        {
            int sign=pose==0?1:-1;
            c.Line(hx,hy,hx+1,hy+sign*7,skin,2);
            c.Line(hx+2,hy,hx+3,hy+sign*6,skin);
        }
        // Scalloped double capelet and a bulky crossed scarf.
        c.Poly(charcoal,(x-11,y-24),(x+12,y-22),(x+18,y-10),(x+8,y-12),
            (x+1,y-9),(x-11,y-11),(x-23,y-8),(x-18,y-17));
        for(int i=0;i<6;i++)c.Line(x-11+i*4,y-18,x-20+i*7,y-10-i%3,i%2==0?night:ash,2);
        c.Stroke(night,7,(x-11,y-23),(x+10,y-17),(x+12,y-22));
        c.Stroke(ash,2,(x-12,y-24),(x-3,y-19),(x+10,y-17));
        c.Line(x-12,y-22,x+7,y-15,ink,2);c.Line(x-9,y-22,x+6,y-17,dust);
        // Ash-streaked shoulder-length hair. The worn half mask has one
        // dark eye socket and a broken edge running diagonally down the cheek.
        c.Oval(x,y-32,11,12,ink);
        c.Poly(ash,(x-8,y-39),(x-2,y-43),(x+8,y-40),(x+14,y-23),(x-14,y-20));
        c.Oval(x+2,y-31,8,9,rust);
        c.Poly(bronze,(x-5,y-36),(x+3,y-38),(x+5,y-34),(x+2,y-30),(x+6,y-26),(x+2,y-22),(x-4,y-26));
        c.Poly(gilt,(x-4,y-35),(x+2,y-37),(x+1,y-32),(x+3,y-29),(x-2,y-29));
        c.Line(x-5,y-33,x+1,y-31,night,2);c.Line(x+5,y-31,x+8,y-33,ink,2);
        c.Line(x+3,y-31,x+4,y-28,light);c.Line(x-1,y-26,x+5,y-26,night);
        c.P(x-2,y-31,light);c.P(x+6,y-31,skin);c.P(x+2,y-24,gilt);
        foreach(int d in new[]{-1,1})
        {
            int tail=x+14*d-(d<0?wind/2:0);
            c.Curve(night,7,2,(x,y-40),(x+d*11,y-46),(tail,y-22));
            c.Curve(ash,4,1,(x,y-39),(x+11*d,y-42),(tail-2,y-19));
            c.Curve(dust,2,1,(x,y-41),(x+8*d,y-44),(x+12*d,y-29));
            c.Curve(charcoal,4,1,(x+1,y-39),(x+8*d,y-40),(x+d*8-2,y-21));
            c.Curve(linen,1,1,(x+1,y-40),(x+7*d,y-41),(x+d*9,y-31));
        }
        c.Curve(ink,2,1,(x+4,y-39),(x+10,y-36),(x+4,y-25));
        c.Curve(ash,3,1,(x+2,y-40),(x-14,y-45),(x-16-wind/2,y-30));
        c.Curve(linen,1,1,(x-3,y-42),(x-13,y-43),(x-22,y-24));
        c.Curve(charcoal,3,1,(x-5,y-40),(x-15,y-31),(x-20-wind/3,y-23));
        c.Stroke(dust,1,(x-7,y-41),(x-10,y-38),(x-14,y-29),(x-18,y-27));
        c.Curve(ash,3,1,(x+5,y-41),(x+10,y-42),(x+16,y-29));
        c.Curve(dust,2,1,(x+9,y-37),(x+13,y-29),(x+16,y-26));
        c.P(x-2,y-31,light);c.P(x+6,y-31,linen);
        c.Line(x+1,y-29,x+1,y-27,bronze);
        c.Line(x,y-24,x+3,y-24,gilt);
        c.Stroke(ash,1,(x-21,y-9),(x-13,y-13),(x-8,y-12),(x-2,y-10));
        c.Stroke(dust,1,(x-15,y-15),(x-12,y-16),(x-7,y-15));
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
