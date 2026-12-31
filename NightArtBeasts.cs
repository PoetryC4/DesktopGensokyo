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

    static void PaintMaw(NightCel c,int pose)
    {
        const int deep=0x181832, rock=0x30274d, facet=0x473968, rim=0x74619a, crack=0xb063fc,
            hot=0xf5abff, ivory=0xffeacb, shadow=0xb89bbd;
        bool fly=pose is 3 or 4;
        int tilt=pose switch {1=>-8,2=>4,3=>-9,4=>-6,5=>8,_=>0};
        int knee=fly?9:pose==5?12:16;
        c.Poly(rock,(-10,3),(-22,7),(-36,4),(-43,-7),(-34,-1),(-29,-1),(-35,-8),(-21,-1),(-9,-5));
        c.Line(-39,-4,-31,1,rim);
        c.Line(-32,1,-20,1,crack);
        c.Line(-26,2,-22,4,hot);
        void Leg(int x,int shift,int h,bool far)
        {
            int toe=x+shift;
            c.Line(x,1,x-3,9,far?deep:rock,8);
            c.Line(x-3,8,toe,h,far?deep:rock,5);
            c.Oval(toe+2,h,6,3,deep);
            for(int i=0;i<3;i++)
            {
                c.Line(toe+1+2*i,h,toe+3+2*i,h+2,far?facet:rim,2);
                c.P(toe+3+2*i,h+2,shadow);
            }
            if(far)return;
            c.Poly(facet,(x-6,8),(x+3,1),(x,8),(toe+1,h-1),(toe-2,h-2));
            c.Line(x,3,x-3,7,rim,2);
            c.Line(x-3,6,x,8,crack);
            c.P(x-3,8,hot);
        }
        Leg(-13,fly?-9:5,knee-2,true);
        Leg(10,pose==2?10:4,knee-1,true);
        c.Oval(-4,1,22,11,deep);
        c.Poly(rock,(-25,3),(-20,-7),(-12,-12),(4,-8),(10,tilt-8),(17,tilt),
            (11,tilt+13),(-9,8),(-16,6));
        // Broken, broad shoulder fins lift like the vanes of a storm.
        int wing=pose switch {3=>-32,4=>-18,1=>-24,5=>-6,_=>-15};
        for(int i=0;i<4;i++)
        {
            int x=-34+9*i,y=wing+(i-1)*(i-1)*3;
            int u=x+16;
            c.Poly(facet,(u+2,-3),(x,y),(x+10,y+3),(x+18,y+11),(u+10,-3));
            c.Poly(rock,(x,y),(x+6,y+5),(u+6,-2),(u-4,0));
            c.Line(x+1,y+1,x+8,y+3,rim);
            c.Line(x+5,y+4,u,-4,i%2==0?crack:rim);
            c.Line(u,-4,u+4,-7,crack);
            c.P(u-2,-6,hot);
        }
        Leg(-13,fly?-9:-6,knee,false);
        Leg(8,pose==2?10:pose==5?6:fly?-6:0,knee+2,false);
        int gape=pose switch {1=>7,3=>12,4=>10,5=>1,_=>3};
        int y0=tilt+1;
        int top=y0-gape, bottom=y0+gape;
        // Heavy squared snout and a separate hinged lower jaw.
        c.Poly(deep,(10,y0+2),(17,top-5),(34,top-3),(38,top+2),(35,bottom+4),
            (22,bottom+6),(15,bottom+3));
        c.Poly(0x802153,(13,y0+1),(32,top),(35,bottom),(17,bottom+3));
        c.Poly(0xdb4182,(19,bottom),(24,bottom-4),(34,bottom),(26,bottom+3));
        if(gape>=7)
        {
            c.Disk(20,y0,5,0x892dca);
            c.Disk(21,y0-1,3,hot);
            c.Line(22,y0-4,23,y0+2,0xffffff);
        }
        c.Poly(rock,(11,y0+2),(19,bottom),(37,bottom-1),(34,bottom+4),(24,bottom+6),(15,bottom+5));
        c.Line(18,bottom+1,32,bottom+1,rim,2);
        c.Line(28,bottom+2,34,bottom,shadow);
        for(int j=0;j<3;j++)
        {
            int x=23+5*j;
            c.Poly(shadow,(x,bottom+1),(x+1,bottom-4),(x+3,bottom));
            c.Line(x+1,bottom-3,x+2,bottom-1,ivory);
        }
        c.Poly(facet,(7,y0-3),(10,top-7),(16,top-11),(23,top-9),(26,top-6),
            (34,top-6),(38,top-3),(38,top+1),(22,top+2),(12,y0+3));
        c.Poly(rock,(6,y0-1),(9,top-6),(14,top-11),(16,top-7),(24,top-6),(19,top-1));
        c.Line(10,top-6,15,top-10,rim,2);
        c.Line(25,top-6,34,top-6,rim);
        c.Line(12,top-7,21,top-4,deep,3);
        c.Line(14,top-6,20,top-4,crack);
        c.P(19,top-4,hot);
        c.Line(29,top-3,34,top-2,deep,2);
        c.P(35,top-4,crack);
        c.Line(18,top+1,36,top+1,shadow,2);
        for(int i=0;i<4;i++)
        {
            int x=19+i*5;
            int length=i==3?8:i==1?5:3;
            c.Poly(shadow,(x,top+1),(x+4,top),(x+3,top+length-2),(x,top+length));
            c.Line(x+3,top+1,x+1,top+length-1,ivory);
        }
        if(fly || pose==1)
        {
            c.Line(-23,-10,-16,-17,crack);
            c.Line(-16,-17,-16,-13,hot);
            c.Line(-16,-13,1,-26,hot);
            c.Line(1,-26,-1,-20,crack);
            c.Line(-1,-20,10,top-10,hot);
            c.Line(30,top-4,28,top-11,crack);
            c.P(32,top-11,hot);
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
