internal static partial class WaveArt
{
    static void PaintHollow(NightCel c,MobKind kind,int pose)
    {
        if(kind==MobKind.Harmony) PaintHarmonia(c,pose);
        else PaintDreglord(c,pose);
    }

    // A strip of silk is drawn edge to edge. A change in the sign of
    // its width turns over the ribbon and reveals the darker reverse.
    static void RoseSilk(NightCel c,params (int X,int Y,int W)[] path)
    {
        (int X,int Y) Edge(int i,float side)
        {
            var a=path[Math.Max(0,i-1)];
            var b=path[Math.Min(path.Length-1,i+1)];
            var p=path[i];
            int dx=b.X-a.X,dy=b.Y-a.Y;
            float s=p.W*side/MathF.Max(1,MathF.Sqrt(dx*dx+dy*dy));
            return (p.X-(int)MathF.Round(s*dy),p.Y+(int)MathF.Round(s*dx));
        }
        for(int i=1;i<path.Length;i++)
        {
            bool front=path[i].W+path[i-1].W>=0;
            void Strip(float u,float v,int rgb)=>c.Poly(rgb,Edge(i-1,u),Edge(i,u),Edge(i,v),Edge(i-1,v));
            Strip(-1,1,front?0xa54079:0x773a6a);
            Strip(-1,.62f,front?0xef7db4:0xbf5389);
            Strip(-.98f,-.47f,front?0xffb5cf:0xe47ca7);
            if(front)
            {
                var a=Edge(i-1,-1);
                var b=Edge(i,-1);
                c.Line(a.X,a.Y,b.X,b.Y,0xffebea);
                if(i%3==2)c.P(path[i].X,path[i].Y,0xfff5ff);
            }
        }
    }

    // A ring of light opens first. All four weapons use the same point
    // (0,46) and align with the floor glint without moving their anchors.
    static void PaintHeavenlyArm(NightCel c,int pose)
    {
        const int shade=0x60354c, bronze=0x9c543e, amber=0xe68f34, gold=0xffcc50,
            edge=0xffee94, white=0xfffdea, silver=0xadd7ef, steel=0x747cac, rose=0xe55c88;
        void Glint(int x,int y,int w)
        {
            c.Line(x-w,y,x+w,y,edge);
            c.Line(x,y-w-2,x,y+w+2,white);
            c.Disk(x,y,2,white);
        }
        void Gem(int x,int y)
        {
            c.Poly(amber,(x-4,y),(x,y-7),(x+4,y),(x,y+7));
            c.Poly(white,(x-3,y),(x,y-5),(x+3,y),(x,y+5));
            c.Poly(rose,(x-2,y),(x,y-4),(x+2,y),(x,y+4));
            c.P(x-1,y-1,white);
        }
        if(pose<=16)
        {
            if(pose==14)
            {
                for(int d=-1;d<=1;d+=2)
                {
                    c.Line(0,0,d*19,d*12,edge);
                    c.Line(0,0,d*15,-d*13,white);
                    c.Line(d*21,-d*14,d*25,-d*17,amber);
                }
                c.Poly(gold,(0,-27),(6,-3),(32,0),(6,3),(0,27),(-6,3),(-32,0),(-6,-3));
                Glint(0,0,24);
                c.Disk(0,0,7,white);
                return;
            }
            for(int d=-1;d<=1;d+=2)
            {
                c.Line(-26,d*6,26,-d*6,bronze);
                c.Line(d*24,1,d*17,16,amber,2);
                c.Line(d*24,1,0,18,edge);
                c.Line(d*17,-12,d*4,3,white);
            }
            for(int layer=0;layer<2;layer++)
            {
                int w=layer==1?19:29, y=layer==1?12:-2;
                for(int x=-w;x<=w;x++)
                {
                    int h=(int)MathF.Round(7*MathF.Sqrt(1-x*x/(float)(w*w)));
                    for(int d=-1;d<=1;d+=2)
                    {
                        int p=y+d*h;
                        c.Line(x,p-1,x,p+2,amber);
                        c.Line(x,p-1,x,p,d<0?edge:white);
                    }
                }
                int dx=(pose==15?1:-1)*(layer==0?20:12);
                Glint(dx,y+4,6);
                Glint(-dx,y-4,3);
            }
            Glint(0,-2,pose==15?23:15);
            return;
        }
        // Ribbed haft and a hanging gold knot.
        c.Line(0,-41,0,13,shade,6);
        c.Line(0,-41,0,13,amber,4);
        c.Line(-1,-41,-1,13,edge,2);
        c.Line(2,-39,2,7,bronze);
        c.Poly(amber,(0,-52),(5,-41),(0,-35),(-5,-41));
        c.Poly(white,(0,-50),(2,-41),(0,-36),(-2,-41));
        for(int y=-38;y<=-15;y+=5)
        {
            c.Line(-2,y+2,2,y,bronze,2);
            c.Line(-2,y+1,2,y-1,gold);
        }
        if(pose==17)
        {
            // Double-edged greatsword, winged crossguard, blue fuller.
            c.Poly(bronze,(-11,-11),(11,-11),(10,19),(0,46),(-10,19));
            c.Poly(white,(-10,-11),(10,-11),(9,18),(0,45),(-9,18));
            c.Poly(silver,(-8,-11),(8,-11),(7,18),(0,40),(-7,18));
            c.Poly(steel,(1,-11),(8,-11),(7,18),(1,38));
            c.Poly(amber,(0,1),(5,12),(0,31),(-5,12));
            c.Line(0,-4,0,35,edge,2);
            for(int d=-1;d<=1;d+=2)
            {
                c.Poly(bronze,(0,-16),(d*16,-13),(d*26,-24),(d*24,-10),(d*10,-6),(d*5,-1));
                c.Poly(gold,(0,-14),(d*16,-11),(d*25,-21),(d*22,-11),(d*10,-8),(d*5,-4));
                c.Line(d*15,-10,d*24,-18,white,2);
                c.Line(d*9,-4,d*2,8,edge,2);
                c.Line(d*9,16,d*5,26,white);
            }
            Gem(0,-12);
            Glint(-9,18,4);
        }
        else if(pose==18)
        {
            // Halberd. Back spike and broad, scalloped cutting edge.
            c.Poly(bronze,(-24,14),(-8,2),(-4,-5),(12,-5),(24,-19),
                (21,-4),(29,7),(24,27),(18,34),(15,20),(9,12),(-5,10));
            c.Poly(gold,(-20,12),(-4,2),(-2,-4),(13,-4),(23,-16),
                (20,-2),(28,8),(22,25),(18,30),(16,18),(9,10),(-4,8));
            c.Poly(white,(22,-13),(20,-1),(28,8),(22,25),(18,30),(21,15),(22,7),(17,0));
            c.Poly(amber,(5,4),(16,-2),(21,7),(17,15));
            c.Line(8,3,19,7,edge,2);
            c.Poly(gold,(0,-7),(6,15),(0,46),(-6,17));
            c.Poly(white,(0,10),(4,16),(0,45),(-4,17));
            Gem(0,3);
            Glint(22,21,5);
        }
        else if(pose==19)
        {
            // A forked lance. The outer tines have a shorter reach.
            for(int d=-1;d<=1;d+=2)
            {
                c.Poly(bronze,(0,-17),(d*9,-6),(d*19,-18),(d*16,33),(d*11,21),(d*11,5),(0,3));
                c.Poly(gold,(0,-13),(d*9,-4),(d*17,-15),(d*16,30),(d*12,21),(d*12,2),(0,0));
                c.Line(d*16,-8,d*16,29,white,2);
                c.Line(d*13,18,d*16,23,edge);
                c.Line(d*5,3,d*13,10,edge);
            }
            c.Poly(gold,(0,-10),(8,7),(0,46),(-8,7));
            c.Poly(white,(0,1),(5,8),(0,45),(-5,8));
            Gem(0,-5);
            Glint(15,13,3);
        }
        else
        {
            // Long gilded spear, matching the silver bearers' weapon.
            for(int d=-1;d<=1;d+=2)
            {
                c.Poly(amber,(0,-14),(d*19,-23),(d*14,-9),(d*16,0),(0,10));
                c.Poly(edge,(0,-10),(d*17,-20),(d*12,-8),(d*15,-1),(0,6));
                c.Poly(bronze,(0,-5),(d*11,-10),(d*13,-2),(0,3));
            }
            c.Poly(gold,(0,-8),(12,7),(6,11),(0,46),(-6,11),(-12,7));
            c.Poly(white,(0,-3),(8,7),(5,10),(0,45),(-5,10),(-8,7));
            c.Poly(amber,(0,3),(5,7),(0,30),(-5,7));
            c.Line(0,0,0,37,edge,2);
            Gem(0,-8);
            Glint(-7,6,5);
        }
    }

    static void PaintHarmonia(NightCel c,int pose)
    {
        const int dark=0x312444,metal=0x515376,silver=0x9cacc2,ice=0xe4edf0,
            wine=0x87365c,pink=0xe06d97,rim=0xffb4c4,shine=0xfff3df,
            bronze=0x854034,gold=0xe09d3f,lemon=0xffed87;
        if(pose>=14){PaintHeavenlyArm(c,pose);return;}
        bool pale=pose==0 || pose>=9, dash=pose is 4 or 11, dive=pose is 5 or 12, land=pose==7;
        int x=dash?9:land?5:0, y=land?8:dive?3:0;
        int plate=pale?silver:wine, light=pale?ice:pink, trim=pale?shine:rim;
        int wing=pose==8?9:land?12:pose==6?-5:0;
        if(pale)
        {
            // The other weapon bearers have a silver train, never silk
            // wings. The medals and armour remain visible during the swipe.
            for(int d=-1;d<=1;d+=2)
            {
                if(dash)
                {
                    c.Poly(silver,(5,-16),(-18,-21),(-33,-13+d*4),(-53,-10+d*12),(-32,-7+d*4),(-5,-11));
                    c.Line(-10,-18,-32,-11+d*3,ice,3);
                    c.Line(-32,-11+d*3,-52,-10+d*12,shine,2);
                    c.Line(-50,6+d*14,-12,4+d*10,lemon);
                    c.Line(-48,-8+d*20,-6,-9+d*14,shine,2);
                }
                else if(dive)
                {
                    c.Poly(silver,(8*d,-11),(15*d,-35),(20*d,-49),(21*d,-27),(16*d,-15));
                    c.Line(12*d,-17,20*d,-49,ice,2);
                    c.Line(29*d,-42,23*d,8,lemon);
                }
                else
                {
                    c.Poly(metal,(3*d,-17),(11*d,-21),(14*d,-8),(14*d,7),(23*d,26),(13*d,20),(8*d,5));
                    c.Poly(silver,(4*d,-16),(10*d,-19),(13*d,-9),(13*d,8),(20*d,23),(9*d,13));
                    c.Line(8*d,-17,10*d,7,shine,2);
                    c.Line(10*d,7,17*d,21,ice,2);
                    c.P(13*d,1,shine);
                    if(pose>=10)c.Line(19*d,-7,21*d,31,lemon);
                }
            }
        }
        else if(dash)
        {
            RoseSilk(c,(7,-8,2),(-10,-16,5),(-24,-17,1),(-37,-12,-4),(-48,-16,0),(-51,-25,3));
            RoseSilk(c,(6,-5,3),(-11,1,2),(-18,9,5),(-32,12,1),(-48,8,-6),(-52,4,0));
            RoseSilk(c,(5,-9,-2),(-14,-5,-5),(-22,0,1),(-38,-1,6),(-51,-6,0));
            RoseSilk(c,(5,0,-2),(-12,13,1),(-24,21,5),(-41,18,0));
        }
        else if(dive)
        {
            for(int side=-1;side<=1;side+=2)
            {
                RoseSilk(c,(7*side,-8,2),(19*side,-13,6),(22*side,-27,1),(14*side,-36,-4),(15*side,-48,0));
                RoseSilk(c,(9*side,-7,4),(29*side,-7,0),(39*side,-16,5),(35*side,-27,1),(24*side,-33,-4),(23*side,-44,0));
            }
        }
        else if(!pale)
        {
            for(int d=-1;d<=1;d+=2)
            {
                int h=wing+(d>0?3:0);
                if(pose==1)
                {
                    RoseSilk(c,(6*d,-6,2),(17*d,-10,4),(23*d,-20,0),(22*d,-28,-3));
                    RoseSilk(c,(6*d,-6,2),(19*d,4,0),(26*d,14,4),(20*d,23,0));
                    continue;
                }
                RoseSilk(c,(8*d,-8+y,-2),(15*d,-21+h,-5),(26*d,-29+h,1),(36*d,-31+h,4),
                    (43*d,-28+h,5),(47*d,-18+h,0),(42*d,-13+h,-4),(33*d,-15+h,0));
                RoseSilk(c,(7*d,-8+y,2),(17*d,-18+h,5),(26*d,-18+h,4),(30*d,-10+h,0),
                    (38*d,-3+h,-5),(47*d,-4+h,1),(50*d,-13+h,4),(45*d,-18+h,0));
                RoseSilk(c,(9*d,-9+y,-3),(20*d,-8+h,-5),(30*d,3+h,0),(30*d,11+h,5),
                    (25*d,20+h,6),(28*d,26+h,1),(37*d,24+h,-4),(42*d,16+h,0));
                RoseSilk(c,(8*d,-9+y,2),(17*d,-3+h,3),(20*d,5+h,2),(28*d,12+h,0),
                    (41*d,13+h,6),(49*d,6+h,3),(47*d,-1+h,0));
                c.P(35*d,-20+h,shine);
                int tip=d<0?-24+h:8+h;
                c.Line(43*d,tip-2,43*d,tip+2,shine);
                c.Line(43*d-1,tip,43*d+1,tip,shine);
                c.P(19*d,-17+h,shine);
                c.P(17*d,-16+h,shine);
                c.Line(27*d,16+h,27*d,18+h,shine);
                c.Line(27*d-1,17+h,27*d+1,17+h,shine);
                c.Box(45*d,18+h,2,2,trim);
                c.P(34*d,21+h,shine);
            }
        }

        // Split train and the two armoured feet below it.
        if(dash || dive)
        {
            int u=dash?-35:-18, v=dash?4:-28;
            c.Poly(plate,(1,2),(u,v+4),(u+8,v-1),(u+4,v-8),(1,-3));
            c.Poly(light,(1,1),(u+3,v+3),(u+14,v-2),(u+10,v-7));
            c.Line(-1,0,u+5,v+3,trim);
            c.Line(1,4,-15,10,metal,5);
            c.Line(-14,10,-28,dash?6:0,silver,3);
            c.Line(-15,8,-28,dash?5:-2,ice);
            c.Line(3,4,-5,13,metal,5);
            c.Line(-5,13,-21,16,silver,4);
            c.Line(-6,12,-21,15,ice);
        }
        else
        {
            c.Poly(plate,(-6,2+y),(-12,16+y),(-18,31+y),(-7,28+y),(-1,34+y),(11,29+y),(6,8+y));
            c.Poly(light,(-6,6+y),(-13,28+y),(-8,25+y),(-3,29+y),(4,6+y));
            c.Line(-7,11+y,-16,29+y,trim);
            c.Line(3,4+y,7,18+y,metal,6);
            c.Line(7,17+y,6,30,silver,4);
            c.Line(8,18+y,7,28,ice);
            c.Line(6,30,11,31,gold,3);
            c.Poly(metal,(-7,3+y),(6,4+y),(4,15+y),(-4,28+y),(-8,25+y));
            c.Poly(silver,(-6,5+y),(3,5+y),(-3,24+y),(-6,21+y));
            c.Line(-6,6+y,-6,20+y,ice);
            c.Line(-3,8+y,-4,19+y,metal);
            c.Line(-6,18+y,-3,21+y,trim);
            c.Line(-3,21+y,0,16+y,trim);
            c.P(-3,18+y,lemon);
            c.Line(-7,24+y,-3,27+y,gold);
            c.Line(-3,27+y,-1,21+y,gold);
            c.P(-3,26+y,lemon);
        }
        // Shell, gorget and the little blue light in the breastplate.
        c.Poly(dark,(-8+x,-10+y),(8+x,-10+y),(5,6+y),(-5,6+y));
        c.Poly(plate,(-7+x,-10+y),(7+x,-9+y),(4,4+y),(-4,4+y));
        c.Line(x-6,-9+y,-2,1+y,light,2);
        c.Line(x+6,-9+y,3,1+y,trim,2);
        c.Line(-5,4+y,6,4+y,gold,2);
        c.Line(-4,3+y,2,4+y,lemon);
        c.Disk(x,-4+y,3,dark);
        c.Disk(x,-4+y,2,0x5687cc);
        c.Box(x,-5+y,2,2,0xbfffff);
        c.P(x+1,-5+y,0xffffff);
        for(int d=-1;d<=1;d+=2)
        {
            int sx=x+7*d;
            c.Oval(sx,-8+y,5,4,metal);
            c.Poly(plate,(sx-3*d,-8+y),(sx,-16+y),(sx+5*d,-11+y),(sx+7*d,-5+y));
            c.Line(sx,-16+y,sx+5*d,-10+y,trim,2);
            c.Line(sx+5*d,-10+y,sx+7*d,-5+y,light);
            c.Line(sx-2*d,-8+y,sx+5*d,-6+y,silver);
        }
        c.Line(x-8,-6+y,x-13,0+y,silver,4);
        c.Line(x-13,0+y,x-9,4+y,metal,3);
        // Fluted, closed silver crown.
        c.Rows(x-7,-25+y,[
            "...v.......v...",
            "...iv..s..vi...",
            ".s.isviviisi.s.",
            ".vismsvsmsmsiv.",
            "..svmssismvis..",
            "..vmssvvvisms..",
            "..vmmsmmmvssm..",
            "..vmvdddddmsi..",
            "...mvdpddpms...",
            "...vmdvmmmsi...",
            "....vmvsmis....",
            ".....vmsis.....",
            "......vsi......",
            "......mgm......",
            ".....gmlmg.....",
            "....lgvvvgl...."],k=>k switch{'i'=>ice,'s'=>silver,'v'=>metal,'p'=>trim,'g'=>gold,'l'=>lemon,_=>dark});
        c.Line(x-3,-19+y,x,-18+y,lemon);
        c.Line(x,-18+y,x+3,-19+y,gold);
        c.P(x,-17+y,trim);
        c.P(x+2,-17+y,shine);
        c.P(x+3,-17+y,trim);

        // The blade changes orientation at the wrist instead of rotating the sprite.
        var (hx,hy,tipX,tipY)=pose switch
        {
            3=>(13,2,42,29),4 or 11=>(21,1,51,1),5 or 12=>(9,10,5,46),6=>(13,-13,21,-48),
            9=>(17,-15,17,-51),10=>(15,1,43,22),13=>(14,-12,22,-51),
            7=>(16,12,32,39),_=>(12,6,36,29)
        };
        c.Line(x+8,-5+y,hx,hy,metal,5);
        c.Line(x+9,-5+y,hx+1,hy,ice,2);
        int dx=tipX-hx,dy=tipY-hy;
        (int X,int Y) Spear(int f,int side=0)=>(hx+(f*dx-side*dy)/30,hy+(f*dy+side*dx)/30);
        var b=Spear(dash?-43:-31);
        c.Line(b.X,b.Y,tipX,tipY,bronze,3);
        c.Line(b.X,b.Y-1,tipX,tipY-1,gold,2);
        c.Line(b.X,b.Y-1,tipX,tipY-1,lemon);
        c.Poly(bronze,Spear(9),Spear(15,-5),Spear(21,-3),Spear(30),Spear(21,3),Spear(15,5));
        c.Poly(gold,Spear(11),Spear(16,-4),Spear(29),Spear(16,4));
        c.Poly(lemon,Spear(14),Spear(16,-4),Spear(29));
        var jewel=Spear(17);
        c.Disk(jewel.X,jewel.Y,2,bronze);
        c.P(jewel.X,jewel.Y,shine);
        c.Disk(hx,hy,3,metal);
        c.Line(hx-2,hy-1,hx+1,hy-2,ice,2);
        if(pose is 3 or 5 or 6 or >=9)
        {
            c.Line(tipX-4,tipY,tipX+4,tipY,lemon);
            c.Line(tipX,tipY-4,tipX,tipY+4,shine);
            c.Disk(tipX,tipY,2,shine);
        }
    }

    static void PaintDreglord(NightCel c,int pose)
    {
        const int deep=0x251c30, ash=0x453548, dust=0x695257, rust=0x985b51, bark=0x9c806a,
            bone=0xd8bb8a, gleam=0xffe6bb, blood=0x8e2541, flare=0xef3445, hot=0xff9671;
        bool low=pose is 4 or 12 or 13 or 15, raised=pose is 1 or 9 or 14, orb=pose is 5 or 7;
        bool dunk=pose is >=9 and <=13;
        int x=pose is 12 or 13?-6:low?4:raised?-4:0, y=pose is 13 or 15?12:low?8:raised?-4:pose==8?2:0;

        // The far arm holds the hooked, chipped staff. The heavy end at
        // (40,24) in the downstroke is the pivot of the ground explosion.
        var (mx,my)=pose switch
        {
            1=>(19,-39),2=>(39,-10),3=>(38,1),4=>(40,21),
            9 or 10=>(39,4),11 or 12 or 13=>(33,-22),14=>(7,-43),15=>(40,21),5 or 6 or 7=>(37,-6),_=>(34,-15)
        };
        int handX=(mx+x+7)/2,handY=(my+y+11)/2;
        c.Line(x+7,y-7,handX,handY,deep,10);
        c.Line(x+8,y-8,handX+1,handY-1,dust,7);
        c.Line(x+8,y-10,handX+1,handY-3,bark,2);
        int bx=handX-(mx-handX),by=handY-(my-handY);
        if(orb || pose==0 || pose==8) {bx=15;by=29;}
        c.Line(bx,by,handX,handY,deep,5);
        c.Line(handX,handY,mx,my,deep,5);
        c.Line(bx-1,by,handX-1,handY,dust,2);
        c.Line(handX-1,handY,mx-1,my,bark,2);
        c.Line(handX+1,handY+1,mx+1,my,rust);
        c.Oval(handX,handY,5,4,ash);
        for(int i=-1;i<=1;i++) c.Line(handX-2,handY+i*2,handX+3,handY+i*2-1,bark);
        c.Poly(deep,(mx-11,my+5),(mx-11,my-6),(mx-5,my-11),(mx+6,my-10),
            (mx+13,my-1),(mx+12,my+7),(mx+7,my+13),(mx+6,my+5),(mx,my+2));
        c.Poly(dust,(mx-10,my+2),(mx-9,my-6),(mx-5,my-9),(mx+5,my-8),
            (mx+11,my-1),(mx+10,my+6),(mx+7,my+9),(mx+6,my+3),(mx-2,my));
        c.Poly(ash,(mx-9,my+3),(mx-7,my-4),(mx+3,my-5),(mx+9,my+1),(mx+8,my+7),(mx+3,my+1));
        c.Line(mx-8,my-6,mx-3,my-10,bone,2);
        c.Line(mx-3,my-10,mx+5,my-9,bark,2);
        c.Line(mx+6,my-7,mx+11,my-1,bark);
        c.Line(mx+11,my,mx+11,my+5,rust);
        c.Line(mx+11,my+6,mx+8,my+10,bark);
        c.P(mx+8,my+10,bone);
        c.Line(mx-7,my-4,mx+3,my-5,rust);
        for(int i=-2;i<=2;i++)
        {
            int xx=mx+i*4, yy=my-(i*i+2)%5;
            c.Line(xx-2,yy-3,xx+1,yy+2,i%2==0?rust:bark,2);
            c.P(xx-2,yy-4,bone);
            c.P(xx+2,yy+1,deep);
        }
        if(pose is 1 or 2 or 3 or 4 or 14 or 15)
        {
            c.Line(mx-9,my+2,mx+1,my-5,flare,2);
            c.Line(mx,my-5,mx+8,my+1,flare);
            c.Line(mx-3,my-1,mx+1,my+3,hot);
            c.P(mx-2,my-3,gleam);
        }

        // Two crooked legs and ragged, trailing strips of refuse.
        for(int d=-1;d<=1;d+=2)
        {
            int k=d*(pose==8?8:13);
            c.Line(x,7+y,k,14+y,ash,10);
            c.Line(k,14+y,k+3*d,29,deep,8);
            c.Line(k+2,13+y,k+3*d+2,27,dust,4);
            c.Line(k+3*d,27,k+3*d+7,30,dust,4);
            for(int i=0;i<3;i++)c.Line(k+3*d+3*i,28,k+3*d+3*i+3,31,bone);
        }
        c.Poly(deep,(x+9,y-21),(x+19,y-6),(x+12,y+15),(x-7,y+25),
            (-18,20),(-34,29),(-29,18),(-44,23),(-29,6),(-24,-14),(-13,y-26));
        for(int i=0;i<16;i++)
        {
            int u=x-21+i, v=y-14+i%4;
            int tail=-44+2*i, tip=17+(7*i)%14+(pose==8?2:0);
            int mid=(u+tail)/2+3;
            c.Poly(i%3==0?dust:ash,(u,v),(u+8,v),(mid+6,tip-12),(tail,tip),(mid,tip-10));
            c.Line(mid+1,tip-12,tail+3,tip-4,i%3==0?bark:deep);
            c.Box(mid+2,tip-17,2,2,i%4==0?rust:dust);
        }
        c.Oval(x-1,y-1,17,19,ash);
        c.Oval(x+6,y-3,13,16,deep);
        c.Poly(blood,(x+2,y-12),(x+16,y-6),(x+11,y+7),(x+1,y+13),(x-4,y+2));
        c.Line(x+10,y-7,x+4,y+8,flare,3);
        c.Line(x+6,y+2,x+5,y+6,hot);
        c.Line(x+11,y-7,x+10,y-1,rust);
        c.Line(x+8,y-5,x+4,y+3,hot);
        c.P(x+5,y+1,gleam);
        for(int i=0;i<4;i++)
        {
            c.Line(x+14-i,y-5+i*4,x+11-i,y-1+i*4,dust,2);
            c.P(x+14-i,y-5+i*4,bark);
        }
        // Concentric rib arches over the dark cavity.
        for(int i=0;i<6;i++)
        {
            int k=x-17+i*2,v=y-17+i*5;
            c.Line(k,v,k+6,v+6,deep,5);
            c.Line(k+5,v+6,k+13,v+4,deep,5);
            c.Line(k,v-1,k+5,v+5,bark,3);
            c.Line(k+5,v+5,k+13,v+3,dust,3);
            c.Line(k+1,v-2,k+5,v+3,bone);
            c.Line(k+6,v+4,k+11,v+3,bark);
            c.P(k+12,v+2,bone);
        }
        // Pale hooked crown around the broken skull.
        c.Poly(dust,(x-14,y-15),(x-16,y-27),(x-9,y-23),(x-4,y-29),(x+8,y-23),
            (x+16,y-25),(x+16,y-16),(x+11,y-9),(x-7,y-8));
        c.Poly(bark,(x-10,y-19),(x-13,y-27),(x-6,y-22),(x+2,y-25),(x+9,y-19),(x+4,y-13));
        c.Poly(deep,(x-4,y-19),(x+6,y-22),(x+15,y-18),(x+13,y-10),(x+3,y-6),(x-3,y-12));
        c.Poly(bone,(x-3,y-20),(x-2,y-27),(x+5,y-36),(x+5,y-29),(x+3,y-24),(x+7,y-20));
        c.Line(x-2,y-24,x+4,y-34,gleam);
        c.Poly(bark,(x+8,y-20),(x+16,y-26),(x+17,y-33),(x+20,y-26),(x+17,y-17),(x+13,y-13));
        c.Line(x+16,y-24,x+18,y-29,bone);
        c.Line(x+11,y-19,x+16,y-24,bone,2);
        c.Line(x+3,y-15,x+8,y-14,blood,4);
        c.Line(x+2,y-15,x+9,y-14,flare,2);
        c.Line(x+6,y-15,x+8,y-15,gleam);
        c.P(x+13,y-15,hot);
        c.Line(x+5,y-9,x+13,y-12,rust,3);
        for(int j=0;j<4;j++)c.Line(x+6+2*j,y-10-j,x+7+2*j,y-8-j,bone);

        // A separate hand rises above the shoulder with a black-red core.
        int fx=orb?-28:pose==6?-18:-24;
        int fy=orb?-21:pose==6?22:16+y;
        int ex=orb?-30:-22,ey=orb?-5:y+3;
        if(dunk)
        {
            (fx,fy)=pose switch {9=>(-37,-33),10=>(-45,-14),11=>(-44,8),12=>(-37,23),_=>(-36,28)};
            ex=-31;ey=pose==9?-11:pose==10?-5:y+1;
        }
        c.Line(x-13,y-12,ex,ey,deep,13);
        c.Line(ex,ey,fx,fy,deep,9);
        c.Line(ex-1,ey,fx-1,fy,bark,5);
        c.Line(ex-2,ey,fx-2,fy,bone,2);
        c.Line(ex+1,ey,fx+2,fy,dust,3);
        c.Oval(x-15,y-12,12,9,dust);
        for(int i=0;i<7;i++)
        {
            int sx=x-24+3*i,sy=y-16+(i-3)*(i-3)/2;
            c.Line(sx,sy,sx+3,sy+8,deep,4);
            c.Line(sx,sy-2,sx+3,sy+5,bark,3);
            c.Line(sx,sy-2,sx+2,sy+1,bone);
        }
        c.Line(x-23,y-14,x-13,y-21,bone,2);
        c.Line(x-13,y-21,x-6,y-16,bark,2);
        for(int i=0;i<5;i++)
        {
            int u=x-24+3*i,v=y-9+(i%3);
            c.Line(u,v,u+2,v+2,dust);
            c.P(u+2,v+2,bark);
        }
        c.Oval(fx,fy,6,4,ash);
        for(int k=-2;k<=2;k++)
        {
            int finger=fy+(orb||pose is 9 or 10?-1:1)*(7-k*k/2);
            c.Line(fx+2*k,fy,fx+3*k,finger,dust,3);
            c.Line(fx+3*k,finger,fx+3*k+1,finger+(orb?-3:3),bone);
        }
        if(dunk)
        {
            for(int k=-2;k<=2;k++)
            {
                int tip=fy+(pose<11?-1:1)*(8-k*k/2);
                c.Line(fx+2*k,fy,fx+4*k,tip,flare,2);
                c.P(fx+4*k,tip,gleam);
            }
        }
        if(!orb)return;
        int r=pose==5?7:12;
        int cy=fy-r-3;
        c.Disk(fx,cy,r+1,blood);
        c.Disk(fx,cy,r,flare);
        c.Disk(fx-1,cy-1,r-2,hot);
        c.Disk(fx-1,cy,r-3,deep);
        for(int i=0;i<21;i++)
        {
            float a=i*2.4f;
            int radius=i%3==0?r+3:r*(i%7)/7;
            int tx=fx+(int)(MathF.Cos(a)*radius);
            int ty=cy+(int)(MathF.Sin(a)*radius);
            c.Line(tx,ty,tx-1,ty-1,i%4==0?hot:flare);
        }
        c.Line(fx+r-5,cy-2,fx+r+5,cy-2,hot);
        c.Line(fx+r-1,cy-6,fx+r-1,cy+2,gleam);
    }
}
