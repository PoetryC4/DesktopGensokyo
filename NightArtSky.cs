using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    // Broken silver crown, hollow harness, cold rune and drifting ribbons.
    // The weapon has a small number of deliberately held angular poses.
    static void PaintSky(NightCel c,int pose)
    {
        const int black=0x121126,edge=0x292640,iron=0x494760,silver=0x878ba7,
            frost=0xe1e9f9,cloak=0x231748,shade=0x3d2476,veil=0x6551ba,
            flare=0xc395ff,star=0x7af7ff,deep=0x2657cb;
        bool dive=pose==8,up=pose==7,low=pose is 5 or 6;
        int h=low?4:dive?-3:0,step=pose is 1 or 4 or 8?6:0;
        // Ribbons stream from the shoulder and fray into separate tips.
        for(int k=0;k<6;k++)
        {
            int x=-5,y=h-15+k*4;
            int bend=(pose*3+k*5)%13-6;
            int dx=-43+k%3*6,dy=dive?-42+k*4:y+6+k*2+bend-(up?16:0);
            c.Poly(k%2==0?shade:cloak,(x,y),(-18,y+bend),(-28,dy-5),(dx,dy),
                (dx+10,dy+1),(-20,y+bend+6),(x,y+5));
            c.Line(-16,y+bend,-28,dy-5,k%2==0?veil:iron);
            c.Line(-28,dy-5,dx,dy,shade);
            c.Line(dx-2,dy-2,dx-4,dy-3,veil);
        }
        // Plated boots. The knees bend in opposite directions on the plunge.
        for(int i=-1;i<=1;i+=2)
        {
            int x=i*6,y=17+h-(i<0?step:0),sole=dive?19+i*5:33+(i<0?-step:0);
            int u=i*(low?14:8)+step;
            c.Poly(black,(i*3,h+4),(x+4,y),(u+2,sole-1),(u+6,sole+1),
                (u-4,sole+1),(x-3,y+2),(i*8,h+4));
            c.Poly(iron,(x-3,y),(x+1,y-4),(x+4,y),(u+1,sole-2),(u-3,sole-5));
            c.Line(x+2,y,u+1,sole-4,silver);
            c.Line(x-2,y,x+2,y-2,frost);
            c.Line(u,sole-2,u+5,sole,silver);
        }
        c.Poly(black,(-10,h-15),(11,h-16),(7,h+2),(15,h+15),(2,h+11),(-4,h+22),(-9,h+13),(-18,h+18),(-9,h));
        for(int j=0;j<4;j++)
        {
            int y=h+2+j*3;
            c.Line(-8-j,y,1,y+3,silver);
            c.Line(1,y+3,8+j,y,iron,2);
        }
        // Empty breastplate, gilded rune. Pauldrons overlap the collar.
        for(int side=-1;side<=1;side+=2)
        {
            int x=side*10;
            c.Poly(iron,(side*3,h-13),(x,h-17),(x+side*6,h-12),(x,h-6),(side*6,h-4));
            c.Line(side*3,h-13,x,h-17,frost);
            c.Line(x,h-17,x+side*6,h-12,silver);
            c.Line(x,h-16,x+side*3,h-22,silver);
            for(int i=0;i<3;i++)c.Line(x,h-8+i*3,side*5,h-4+i*3,i==0?silver:iron);
        }
        c.Oval(1,h-5,4,6,black);
        c.Line(1,h-9,1,h,0xd59368);
        c.Line(-2,h-6,1,h-4,0xffeab6);c.Line(1,h-4,3,h-7,0xffeab6);
        c.P(1,h-6,frost);
        // Angular visor and a splintered crown with a high centre tine.
        c.Poly(edge,(-8,h-23),(-4,h-27),(4,h-27),(9,h-22),(5,h-14),(-3,h-13));
        c.Poly(iron,(4,h-26),(8,h-22),(5,h-14),(3,h-17));
        for(int j=-2;j<=2;j++)
        {
            int x=j*3,tip=h-36+Math.Abs(j)*3-(j==-1?3:0);
            c.Poly(iron,(x-2,h-22),(x+j,tip),(x+2,h-22));
            c.Line(x+j,tip,x+1,h-23,j%2==0?frost:silver);
        }
        c.Line(-6,h-21,2,h-18,silver);c.Line(2,h-18,8,h-21,frost);
        c.Line(1,h-19,7,h-21,black);
        c.Line(4,h-19,6,h-20,flare);
        c.P(6,h-20,frost);
        c.Line(1,h-18,4,h-14,silver);
        // Off-hand blade to the rear.
        c.Line(-11,h-10,-15,h+1,edge,5);c.Line(-12,h-8,-15,h+1,silver);
        c.Poly(silver,(-16,h),(-16,h+3),(-34,h+12),(-23,h+4));
        c.Line(-18,h+1,-34,h+12,frost);
        c.Line(-21,h-1,-17,h+6,iron,2);
        // Moonlight greatsword. Coordinates are local pixel stamps, including
        // the guard and the hand. No bitmap rotation between these poses.
        (int gx,int gy,int tx,int ty)=pose switch
        {
            1=>(12,0,39,17),2=>(12,-15,26,-52),3=>(16,-11,49,-37),
            4=>(14,-6,54,-5),5=>(15,2,46,27),6=>(11,6,19,43),
            7=>(12,-17,11,-53),8=>(8,7,8,51),_=>(13,0,44,-23)
        };
        gy+=h;
        float a=Atan2(ty-gy,tx-gx);
        int len=(int)Round(Vector2.Distance(new(gx,gy),new(tx,ty)));
        (int X,int Y) Q(int u,int v)=>(gx+(int)Round(u*Cos(a)-v*Sin(a)),gy+(int)Round(u*Sin(a)+v*Cos(a)));
        bool lit=pose>=2;
        c.Line(10,h-11,gx,gy,edge,6);c.Line(11,h-11,gx,gy,silver,2);
        c.Disk(gx,gy,3,iron);
        c.Poly(lit?deep:iron,Q(3,-3),Q(len-8,-4),Q(len,0),Q(len-9,4),Q(3,3));
        c.Poly(lit?star:silver,Q(4,-2),Q(len-8,-3),Q(len,0),Q(9,1));
        c.Poly(lit?0x4c9eea:edge,Q(5,2),Q(len-8,2),Q(len,0));
        c.Poly(frost,Q(6,-2),Q(len-6,-2),Q(len,0));
        c.Poly(silver,Q(7,0),Q(2,-8),Q(3,0),Q(2,8));
        c.Disk(Q(4,0).X,Q(4,0).Y,2,lit?flare:star);
        if(lit)for(int i=0;i<4;i++)
        {
            var k=Q(9+i*6,1);
            c.P(k.X,k.Y,frost);c.P(k.X,k.Y-1,frost);
        }
    }
}
