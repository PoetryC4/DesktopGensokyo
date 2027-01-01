using static System.MathF;

internal static partial class WaveArt
{
    // 01:53.8. A long silver edge on deep green jade, mauve hair, white
    // cuirass, square lamellae and two violet ribbons over a split skirt.
    static void PaintYuding(NightCel c,int pose)
    {
        const int coal=0x18152a,slate=0x342e53,skirt=0x222041,blue=0x524b86,
            lavender=0xb5b6f7,lilac=0x7869d4,pearl=0xf8f0fa,silver=0xa9adce,
            gold=0xe0b076,brass=0x945a39,sun=0xffefbe,rose=0xf5c7bc,ash=0x675379;
        bool turn=pose>=16;
        bool leap=pose is 1 or 13 or 14;
        bool still=pose is 0 or 7 or 8 or 9;
        bool low=pose is 5 or 10 or 15;
        int stride=leap?14:turn?10:still?1:low?12:7;
        int lean=pose switch {1=>9,2 or 11=>-5,4 or 10=>10,5 or 15=>12,7=>-3,12=>7,14=>8,_=>1};
        int bend=low?10:leap?4:turn?3:0;
        int hip=-lean/3;
        int chin=-22+bend;
        int crown=chin-13,waist=bend-1;
        int toss=pose switch {0 or 8=>0,7 or 9=>5,3 or 11=>10,5 or 15=>-8,_=>14};
        int wind=turn?36:Math.Abs(lean)*2+12;

        // The back hair and scarf fan out on the acceleration frames.
        for(int i=0;i<7;i++)
        {
            int x=Math.Max(-52,lean-13-wind+(i*7)%12);
            int y=chin+26+i*4-toss-(turn?20:0);
            c.Curve(i%2==0?slate:ash,9,1,(lean-i,chin-7),(x+10,chin+8-toss), (x,y));
            c.Curve(i%2==0?ash:0x927397,2,1,(lean-i,chin-7),(x+9,chin+7-toss),(x,y-1));
        }
        for(int i=0;i<2;i++)
        {
            var tip=(hip-18-wind/2,waist+15+i*10-toss);
            c.Curve(i==0?blue:lilac,5,2,(hip,waist),(tip.Item1+14,waist-2-toss),tip);
            c.Curve(lavender,1,1,(hip,waist),(tip.Item1+14,waist-4-toss),tip);
        }

        for(int j=-1;j<=1;j+=2)
        {
            int foot=hip+j*(7+stride);
            int y=39-(leap?(j<0?15:6):0);
            int knee=foot+(j<0 && leap?10:2);
            c.Stroke(coal,8,(hip+j*3,waist+4),(knee,waist+20),(foot,y-3));
            c.Line(knee,waist+18,foot,y-3,ash,5);
            c.Line(knee+2,waist+17,foot+2,y-4,silver,2);
            c.Line(foot-1,y-1,foot+5,y,slate,5);
            c.Line(foot,y-3,foot+6,y-1,lavender,2);
            c.Line(foot-3,y+2,foot+6,y+2,coal);
        }

        // Underskirt. A gap remains between folds where the front boot
        // steps forward, rather than translating the whole hem.
        int flare=turn?15:leap?10:stride/2;
        int hem=32-(leap?8:0);
        c.Poly(coal,(hip-9,waist),(hip+8,waist+1),(14+flare,hem-5),
            (10,hem),(5,22),(2,hem+2),(-15-flare,hem+1),(-20-flare,hem-3));
        for(int j=-3;j<=3;j++)
        {
            int end=j*(5+flare/3)-lean/2;
            int y=hem-(j+4)%3*2-(turn?7:0);
            c.Poly(j%2==0?skirt:slate,(hip+j*2,waist+2),(hip+j*2+3,waist+5),
                (end+3,y-1),(end-2,y+1));
            c.Line(hip+j*2,waist+5,end-1,y-2,j%2==0?blue:coal);
        }
        for(int j=-1;j<=1;j+=2)
        {
            int a=hip+j*4,z=hip+j*(13+flare/2),y=Math.Min(24,waist+19);
            c.Poly(coal,(a,waist),(a+7*j,waist),(z+j*6,y-3),(z-j*5,y));
            c.Poly(silver,(a,waist),(a+6*j,waist),(z+j*2,waist+5),(z-j*4,waist+7));
            c.Line(a+5*j,waist+1,z+j*2,waist+5,pearl,2);
            c.Stroke(silver,1,(a,waist),(z-j*5,y),(z+j*6,y-3),(a+7*j,waist));
            for(int i=0;i<3;i++)
            for(int k=0;k<3;k++)
            {
                int x=z+j*(3*i-3)-(2-k)*j;
                c.Box(x,y-9+k*3-i,2,2,slate);
                c.P(x,y-9+k*3-i,i==0?silver:0x847ca6);
            }
        }

        int sh=lean-2;
        c.Poly(coal,(sh-11,chin+3),(sh+8,chin+3),(hip+10,waist+2),(hip-10,waist+1));
        c.Poly(silver,(sh-9,chin+5),(sh+7,chin+3),(sh+11,chin+12),
            (hip+3,waist-2),(hip-6,waist-4));
        c.Poly(pearl,(sh-5,chin+5),(sh+5,chin+7),(sh+9,chin+11),(hip+3,waist-5),(hip-2,waist-8));
        c.Stroke(slate,2,(sh-7,chin+6),(sh+2,chin+15),(hip+8,waist-11));
        c.Jewel(sh+2,chin+14,3,blue,lavender,pearl);
        c.Box(hip-10,waist-2,20,4,coal);
        c.Line(hip-10,waist-2,hip+9,waist-2,silver);
        c.Jewel(hip+1,waist,4,silver,slate,pearl);
        for(int j=-1;j<=1;j+=2)
        {
            int x=hip+j*3,tail=x-toss/2+j*2;
            c.Poly(blue,(x-2,waist+1),(x+2,waist+1),(tail+2,hem-1),(tail-3,hem-4));
            c.Line(x,waist+3,tail-1,hem-5,lilac,2);
            c.Line(x+1,waist+4,tail,hem-6,lavender);
            c.Line(tail-2,hem-4,tail+1,hem-3,silver);
        }

        // Re-draw the haft, hooked spine and silver cutting lip on the
        // native grid for each stance. Both hands stay on the shaft.
        float angle=turn?(pose-16)*Tau/16:pose switch
        {
            1=>2.84f,2=>-1.03f,3=>-1.41f,4=>-.34f,5=>.71f,6=>.43f,
            7=>-.08f,8=>-.79f,9=>-1.31f,10=>.06f,11=>-2.55f,12=>-2.92f,
            13=>-2.13f,14=>-1.49f,15=>.99f,_=>.62f
        };
        float dx=Cos(angle),dy=Sin(angle);
        int gripX=Abs(dx)<.45f?12:2;
        int gripY=pose switch {10 or 7=>-1,2 or 11=>-9,13 or 14=>-5,_=>waist-6};
        if(dy<-.85f)gripY=1;
        if(dy>.85f)gripY=-1;
        (int X,int Y) Q(float u,float v=0)=>
            (gripX+(int)Round(dx*u-dy*v),gripY+(int)Round(dy*u+dx*v));
        void Rod(int a,int b,int y,int color,int thick=1)=>c.Stroke(color,thick,Q(a,y),Q(b,y));
        void Glaive()
        {
            Rod(-43,34,0,coal,4);Rod(-43,34,0,0x493445,2);
            Rod(-42,30,-1,0x9d7854);
            for(int i=-38;i<=23;i+=6)Rod(i,i+1,0,brass,3);
            c.Poly(brass,Q(-48),Q(-42,-3),Q(-39),Q(-43,3));
            Rod(-47,-43,0,sun);
            c.Poly(0x10373d,Q(27,-3),Q(32,-3),Q(35,-7),Q(36,-3),
                Q(43,-4),Q(50,-9),Q(47,3),Q(42,7),Q(36,8),Q(28,5));
            c.Poly(0x0a895a,Q(29,-2),Q(35,-5),Q(35,-2),Q(43,-3),
                Q(48,-7),Q(45,2),Q(40,5),Q(32,5));
            c.Stroke(0x52ed97,1,Q(30,1),Q(34,-2),Q(39,2),Q(45,-2));
            c.Stroke(0x20ca97,1,Q(37,-2),Q(43,-3),Q(48,-7));
            c.Stroke(0x0b5447,2,Q(29,2),Q(34,1),Q(39,4),Q(46,-1));
            c.Poly(0x99edd8,Q(28,4),Q(37,5),Q(42,4),Q(47,0),Q(50,-9),
                Q(48,2),Q(43,7),Q(37,9),Q(32,8),Q(28,6));
            c.Stroke(0xf5fff7,1,Q(28,6),Q(34,8),Q(39,8),Q(44,6),Q(48,2),Q(50,-8));
            // Dragon throat with a gilded crest and ruby eye.
            c.Poly(brass,Q(21,-3),Q(18,-6),Q(25,-5),Q(27,-7),Q(28,-4),Q(33,-3),
                Q(30,0),Q(33,4),Q(25,5),Q(21,3));
            c.Stroke(gold,2,Q(21,-5),Q(24,-2),Q(29,-3),Q(32,-3));
            c.Stroke(sun,1,Q(24,1),Q(28,3),Q(31,2));
            c.Stroke(coal,2,Q(25,0),Q(28,-1));
            c.Stroke(0xff6332,1,Q(26,-1),Q(27,-1));
            Rod(20,21,0,gold,5);
            Rod(20,20,-1,sun,2);
        }
        bool behind=pose is 1 or 11 or 12 or 13 || (turn && dx<-.55f);
        if(behind)Glaive();
        for(int j=-1;j<=1;j+=2)
        {
            var hand=Q(j*11);
            int x=sh+j*11,y=chin+8;
            int elbow=x+j*6;
            int elbowY=Math.Max(y+3,(y+hand.Y)/2+4);
            c.Stroke(coal,6,(x,y),(elbow,elbowY),hand);
            c.Line(elbow,elbowY,hand.X,hand.Y,silver,4);
            c.Line(elbow-1,elbowY-2,hand.X,hand.Y-2,pearl);
            c.Oval(x,y,7,7,slate);
            c.Poly(blue,(x-j*6,y-3),(x+j*3,y-8),(x+j*10,y+2),(x+j*5,y+8),(x-j*4,y+4));
            c.Stroke(silver,2,(x-j*5,y-3),(x+j*3,y-7),(x+j*9,y+1),(x+j*4,y+6),(x-j*4,y+3));
            c.Oval(x,y-2,5,4,silver);
            c.Stroke(pearl,2,(x-j*3,y-4),(x+j,y-5),(x+j*4,y-3));
            c.Jewel(x+j,y,3,slate,blue,pearl);
        }
        c.Oval(lean,crown+4,10,11,ash);
        c.Oval(lean,crown+2,9,8,0xa785a5);
        c.Poly(rose,(lean-5,crown+4),(lean+7,crown+2),(lean+8,chin-4),(lean+3,chin+1),(lean-4,chin-2));
        c.Line(lean,chin-1,lean+4,chin,0xffe2d9);
        c.Poly(0x997698,(lean-8,crown-1),(lean+4,crown-4),(lean+9,crown+1),
            (lean+9,crown+9),(lean+4,crown+3),(lean+4,crown+6),(lean,crown+4),
            (lean-2,crown+6),(lean-4,crown+5),(lean-6,chin+7));
        foreach(int x in new[]{lean,lean+6})
        {
            c.Line(x-1,chin-6,x+2,chin-6,coal);
            c.Box(x,chin-5,2,2,coal);
            c.P(x+1,chin-4,pose is 11 or 12?0xff341b:lilac);
            c.P(x,chin-5,pose is 11 or 12?0xffd857:pearl);
        }
        c.Curve(0xc69eb7,3,1,(lean-8,crown+2),(lean,crown-7),(lean+7,crown+2));
        c.Curve(0xdfb2c0,1,1,(lean-5,crown+5),(lean,crown-3),(lean+6,crown+2));
        c.Curve(0xb991b4,4,1,(lean-6,crown+2),(lean-5,chin+3),(lean-14,chin+10-toss/2));
        c.Curve(ash,2,1,(lean+7,crown+2),(lean+10,chin-2),(lean+6,chin+6));
        c.Jewel(lean-7,crown+5,2,silver,lilac,pearl);
        if(!behind)Glaive();
        foreach(int j in new[]{-1,1})
        {
            var hand=Q(j*11);
            c.Disk(hand.X,hand.Y,3,coal);
            c.Box(hand.X-2,hand.Y-2,5,4,ash);
            c.Line(hand.X-2,hand.Y-2,hand.X+2,hand.Y-2,silver);
            c.P(hand.X,hand.Y-1,pearl);
        }
    }
}
