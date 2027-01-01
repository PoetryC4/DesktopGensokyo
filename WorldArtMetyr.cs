internal static partial class WaveArt
{
    static void PaintMetyr(NightCel c,int pose)
    {
        // A drooping head with a whorl instead of a face. The fork *behind*
        // the head is two long fingers, twisted around one another at the root.
        const int voidInk=0x201523,pit=0x362239,crease=0x4d3451,shade=0x6d5269,
            flesh=0x9d7683,skin=0xc4969e,light=0xf0cbb9,edge=0xffeee0,bruise=0x8c374d,
            marrow=0xe26e69,blood=0x562436;
        bool aloft=pose is 5 or 9 or 10,twist=pose is 6 or 7,brace=pose is 1 or 8,bright=aloft || pose==4;
        int sway=pose==9?-1:pose==10?1:0;
        int flush=bright?0xffafcd:skin,rim=bright?0xf8defd:light;
        int z=brace?6:pose==2?-3:0;
        var (tx,ty)=PlayField.TailCup(pose);
        var (fx,fy)=PlayField.Fingerprint(pose);

        void Digit((int X,int Y) a,(int X,int Y) b,(int X,int Y) d,int bulk,bool far=false)
        {
            c.Curve(voidInk,bulk+2,4,a,b,d);
            c.Curve(far?crease:shade,bulk,3,a,b,d);
            c.Curve(far?shade:flesh,bulk-3,2,(a.X,a.Y-2),(b.X,b.Y-1),(d.X,d.Y-1));
            c.Curve(far?flesh:flush,2,1,(a.X,a.Y-bulk/2+1),(b.X,b.Y-bulk/3),(d.X,d.Y-2));
            int j=(a.X+2*b.X+d.X)/4,k=(a.Y+2*b.Y+d.Y)/4;
            c.Line(j-1,k-2,j+1,k+1,far?crease:shade);
            c.Line(d.X,d.Y-1,d.X+(b.X-d.X)/5,d.Y-1+(b.Y-d.Y)/5,far?skin:rim,2);
        }

        // Supporting digits flatten to take the impact, then fan out and
        // hang loose as the body leaves the water.
        for(int side=-1;side<=1;side+=2)
        for(int i=0;i<4;i++)
        {
            int x=twist?46-i*4:aloft?44-i*5:brace?46-i*7:47-i*9;
            int y=twist?-14+8*i:aloft?2+i*8+sway*side*4:pose==2?31-i*5:18+i*5;
            int joint=twist?30:aloft?20:37-i*6;
            Digit((side*(10+i),z+3),(side*joint,z-4+i*4),(side*x,y),10-i/2,true);
        }

        // The caudal braid crosses twice; the tip on the lit side wraps
        // in front. Clusters of short growths catch light on its outside.
        var braid=(X:tx,Y:ty+15);
        c.Curve(voidInk,18,15,(-6,z),(tx-3,ty+27),braid);
        c.Curve(shade,15,12,(-6,z),(tx-3,ty+27),braid);
        for(int i=0;i<3;i++)
        {
            int y=ty+16+i*7,x=tx+(-6-tx)*i/3;
            c.Curve(crease,9,7,(x-7,y),(x+1,y+5),(x+5,y+9));
            c.Curve(flesh,5,4,(x-6,y),(x+1,y+5),(x+5,y+8));
            c.Curve(pit,9,8,(x+6,y-2),(x+2,y+4),(x-6,y+7));
            c.Curve(flesh,7,6,(x+6,y-2),(x+2,y+3),(x-6,y+7));
            c.Curve(flush,4,2,(x+6,y-3),(x+1,y+2),(x-6,y+6));
            c.Line(x+3,y-2,x+3,y+1,shade);
        }
        for(int d=-1;d<=1;d+=2)
        {
            int spread=aloft?23:pose==3?19:16;
            int drop=pose==3?d*6:pose==8?-d*5:d*2;
            var knuckle=(X:tx+d*(spread-5),Y:ty+8+drop);
            var nail=(X:tx+d*spread,Y:ty-4+drop);
            c.Stroke(voidInk,10,(tx-d*3,ty+18),knuckle);
            c.Stroke(shade,8,(tx-d*3,ty+18),knuckle);
            c.Stroke(flesh,5,(tx-d*3,ty+16),knuckle);
            c.Stroke(flush,2,(tx-d*3,ty+14),(knuckle.X,knuckle.Y-2));
            Digit(knuckle,(nail.X,ty+3+drop),nail,9);
            c.Line(nail.X-1,nail.Y+2,nail.X+2,nail.Y+3,rim);
            for(int j=0;j<4;j++)
            {
                int x=knuckle.X-d*j*3,y=knuckle.Y+3+j*2;
                c.Line(x,y,x+d*2,y+4-j%2,shade,2);
                c.P(x+d*2,y+3-j%2,skin);
            }
        }

        c.Oval(-1,z+1,24,15,pit);
        c.Oval(-2,z,23,13,shade);
        c.Oval(-3,z-4,19,10,flesh);
        for(int i=0;i<4;i++)
        {
            int x=-20+i*5;
            c.Curve(i==0?light:flush,3,1,(x,z+4),(x+1,z-8),(x+8,z-10));
            c.Curve(shade,2,1,(x+2,z+6),(x+4,z-6),(x+10,z-7));
        }
        // The red ventral cavity is full of tiny curling fingers.
        int center=twist?-3:4;
        c.Oval(center,z+10,15,12,pit);
        c.Oval(center,z+10,13,11,blood);
        c.Oval(center,z+11,9,8,voidInk);
        for(int j=-5;j<=5;j++)
        {
            int h=z+9-j*j/5,x=center+2*j;
            c.Line(x,h,x+j,h+9+(j&3),j%2==0?bruise:marrow,2);
            c.Line(x+j,h+5,x+j+2,h+9,j%2==0?marrow:light);
            c.Line(x,h-4,x-j/3,h+(j&1)*2,skin);
        }
        c.Curve(bruise,2,1,(center-11,z+8),(center-18,z+29),(center+5,z+20));
        c.Curve(marrow,1,1,(center+12,z+8),(center+18,z+26),(center-3,z+23));

        // Two long arms differ from the finger-legs: angular elbows, narrow
        // wrists and five separate finger tips on each little palm.
        for(int d=-1;d<=1;d+=2)
        {
            int ex=twist?26:aloft?35:34;
            int ey=twist?-5:aloft?6+sway*d*3:brace?11:4;
            int wx=twist?42:aloft?44+sway*d*2:brace?40:33;
            int wy=twist?d*17:aloft?-11+sway*d*6:pose==2?16:brace?24:27;
            int y=z+2;
            c.Stroke(voidInk,8,(d*12,y-7),(d*ex,ey),(d*wx,wy));
            c.Stroke(shade,6,(d*12,y-7),(d*ex,ey),(d*wx,wy));
            c.Stroke(flesh,4,(d*12,y-8),(d*ex,ey-1),(d*wx,wy));
            c.Stroke(rim,2,(d*12,y-9),(d*ex,ey-3),(d*(wx-1),wy-1));
            c.Line(d*(ex-3),ey-2,d*(ex-1),ey+2,crease);
            c.Oval(d*wx,wy,4,3,shade);
            c.Oval(d*wx,wy-1,3,2,skin);
            int fall=wy>ey?1:-1;
            for(int j=-2;j<=2;j++)
            {
                int ax=wx+j*2,tip=wx+j*4;
                int reach=j==2?4:j==1?7:j==-2?6:9;
                c.Line(d*ax,wy,d*tip,wy+fall*reach,shade,2);
                c.Line(d*ax,wy-1,d*tip,wy+fall*reach-1,rim);
            }
        }

        // A bent thumb projects forward. Concentric ridges on the pad
        // converge on the one point used by the fingertip ray.
        int mx=pose==8?15:pose==3?10:4;
        int my=pose==8?-5:pose==3?-19:-24;
        c.Curve(voidInk,18,18,(1,z-3),(mx,my),(fx,fy));
        c.Curve(shade,16,16,(1,z-4),(mx,my),(fx,fy));
        c.Curve(flesh,12,12,(0,z-5),(mx,my-5),(fx,fy));
        c.Curve(skin,6,5,(-3,z-7),(mx,my-8),(fx,fy-3));
        c.Curve(rim,2,1,(-4,z-6),(mx,my-12),(fx,fy-5));
        // Curved wrinkles and transverse bands on the knuckle interrupt
        // the flat base of the thumb and pick up the caudal light.
        if(pose is not 8)
        {
            c.Oval(1,z-2,8,6,shade);
            c.Curve(flesh,4,2,(-4,z-4),(1,z+1),(8,z-4));
            c.Curve(crease,2,1,(-8,z-4),(-1,z+4),(8,z-2));
            c.Curve(skin,2,1,(-9,z-3),(-2,z+5),(8,z-1));
            c.Curve(crease,2,1,(-6,z-9),(-2,z-3),(4,z-7));
            c.Curve(rim,1,1,(-6,z-10),(-2,z-4),(3,z-8));
        }
        c.Oval(fx,fy,9,13,voidInk);
        c.Oval(fx,fy,8,12,shade);
        c.Oval(fx,fy-1,7,11,crease);
        for(int i=0;i<4;i++)
        {
            int r=7-2*i;
            c.Curve(i==0?skin:flesh,1,1,(fx-r,fy+1),(fx-r,fy-r-6),(fx,fy-r-3));
            c.Curve(flesh,1,1,(fx,fy-r-3),(fx+r+2,fy-r-2),(fx+r,fy+3));
            c.Curve(shade,1,1,(fx-r,fy+2),(fx-r,fy+r+7),(fx+r,fy+3));
        }
        c.Line(fx,fy-3,fx-1,fy+5,skin);
        if(pose==3)
        {
            c.Disk(fx,fy,4,0xf78cbd);
            c.Disk(fx,fy,2,edge);
            c.Line(fx-11,fy,fx+10,fy,edge);
        }
    }
}
