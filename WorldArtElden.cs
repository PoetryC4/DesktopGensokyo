using static System.MathF;

internal static partial class WaveArt
{
    static void PaintBayle(NightCel c,int pose)
    {
        const int black=0x261628,coal=0x391b29,cinder=0x632833,red=0x923a31,rust=0xc15230,
            heat=0xff7630,amber=0xffbd49,hot=0xfff3b5,bone=0xd49067,scar=0xf5c08a;
        bool flight=pose>=2 && pose<7, breath=pose==6, folded=pose is 0 or 7;
        int bend=pose==5?-6:folded?5:pose==4?3:0;
        // One long hooked tail and a single intact hind leg.
        int lift=pose==1?9:flight?2:-4;
        c.Curve(black,14,2,(-4,7),(-37,41+lift),(-39,21+lift));
        c.Curve(cinder,10,1,(-4,7),(-37,38+lift),(-39,21+lift));
        c.Curve(rust,2,1,(-8,5),(-37,34+lift),(-39,21+lift));
        for(int j=0;j<6;j++)
        {
            int x=-14-j*4,y=17+j*2+lift;
            c.Poly(coal,(x-1,y+4),(x+4,y-2),(x-3,y-7));
        }
        c.Stroke(black,10,(-3,7),(-13,19),(-7,32));
        c.Stroke(red,5,(-7,10),(-14,20),(-9,30));
        c.Stroke(bone,2,(-10,15),(-13,19),(-10,25));
        for(int j=-1;j<=1;j++)c.Line(-7+j*2,30,-5+j*4,36,bone,2);
        c.Poly(coal,(1,4),(14,9),(17,17),(10,22),(3,20));
        c.Line(9,20,16,15,heat,2);
        // The extra span is hot translucent lattice behind the torn wings.
        foreach(int sign in new[]{-1,1})
        {
            int elbow=flight?pose==4?-17:-34:-19;
            int fx=pose==4?54:folded?41:51;
            int fy=pose switch {4=>19,3=>-13,5=>-27,6=>-24,2=>-9,_=>8};
            int root=8*sign;
            if(flight)
            {
                c.Poly(0x9f422e,(root,-5),(sign*19,elbow+5),(sign*29,elbow-5),(sign*fx,fy),
                    (sign*42,fy+9),(sign*33,fy+6),(sign*27,fy+12));
                c.Poly(0xe57837,(root,-6),(sign*19,elbow+4),(sign*28,elbow-5),
                    (sign*48,fy-2),(sign*32,fy),(sign*26,fy+8));
                c.Stroke(amber,3,(root,-7),(sign*18,elbow+4),(sign*29,elbow-6),(sign*fx,fy));
                c.Stroke(hot,1,(root,-7),(sign*18,elbow+4),(sign*29,elbow-6),(sign*fx,fy));
                for(int i=0;i<6;i++)
                {
                    int xx=28+i*5,yy=fy+11-(i%2)*4-i*2;
                    int mx=20+4*i,my=elbow+(i%3)*3;
                    c.Curve(i%2==0?scar:amber,2,1,(root,-6),(sign*mx,my),(sign*xx,yy));
                    c.Stroke(hot,1,(sign*mx,my),(sign*(mx+2),(my+yy)/2),(sign*(xx-2),yy-3));
                    c.P(sign*(xx-1),yy+4,hot);
                }
                for(int j=1;j<5;j++)
                    c.Curve(scar,1,1,(sign*17,elbow+7+j*4),(sign*32,elbow+3+j*4),(sign*45,fy+j-7));
            }
            int y=folded?16:pose==1?0:-9;
            c.Poly(black,(root,-6),(sign*27,y-7),(sign*41,y),(sign*36,y+6),(sign*38,y+12),
                (sign*32,y+9),(sign*28,y+16),(sign*23,y+11),(root,9));
            c.Poly(cinder,(root,-6),(sign*27,y-5),(sign*38,y+2),(sign*29,y+8),(sign*22,y+10),(root,5));
            c.Curve(red,5,2,(root,-4),(sign*29,y-10),(sign*38,y+3));
            for(int i=0;i<6;i++)
            {
                int x=12+i*4,z=(y-7)*i/6-3;
                c.Poly(coal,(sign*x,z),(sign*(x+6),z+4),(sign*(x+4),z-8));
                c.Line(sign*x,z,sign*(x+4),z-8,i%2==0?rust:bone);
            }
        }
        c.Oval(-1,1,20,19,black);
        c.Poly(cinder,(-21,-3),(-16,-15),(-3,-21),(12,-18),(19,-6),(13,9),(-1,19),(-13,10));
        for(int j=0;j<7;j++)
        {
            c.Stroke(j%2==0?red:coal,3,(-16+j,-8+3*j),(-9+j,-5+3*j),(-5+j,-6+3*j));
            c.Line(-14+j,-8+3*j,-11+j,-6+3*j,bone);
        }
        c.Stroke(heat,2,(-9,-13),(-4,-4),(-7,0),(1,7),(-2,14));
        c.Line(-3,-3,-1,6,amber);
        // Broken forearm ends in a long lightning blade.
        int tx=pose==1?50:folded?35:-40,ty=pose==1?13:folded?36:30;
        int ex=pose==1?26:-22;
        c.Stroke(black,9,(-8,-2),(ex,9),(tx,ty));
        c.Stroke(red,5,(-10,-4),(ex,8),(tx,ty));
        c.Stroke(bone,3,(ex,7),(tx,ty));
        if(pose is 1 or 2 or 7)
        {
            c.Stroke(heat,5,(ex,8),(tx-4,ty-5),(tx+1,ty+2));
            c.Stroke(hot,2,(ex,8),(tx-4,ty-5),(tx+1,ty+2));
        }
        int hx=12,hy=(breath?4:0)+bend;
        c.Poly(black,(0,-14),(11,-21+hy),(21,hy-16),(26,hy-6),(20,hy+11),(7,hy+11),(-1,hy+1));
        c.Poly(red,(4,hy-11),(12,hy-18),(22,hy-11),(18,hy+6),(9,hy+6));
        foreach(int sign in new[]{-1,1})
        {
            int x=hx+sign*10,y=hy-8;
            c.Curve(black,8,2,(x,y),(x+sign*13,y-20),(x+sign*4,y-24));
            c.Curve(bone,5,1,(x,y),(x+sign*13,y-20),(x+sign*4,y-24));
            c.Curve(black,5,1,(x,y),(x+sign*12,y+5),(x+sign*11,y-13));
            c.Curve(rust,3,1,(x,y),(x+sign*12,y+5),(x+sign*11,y-13));
            for(int j=0;j<4;j++)c.Line(x+sign*(1+j),y-j*3,x+sign*(6+j),y-j*3+1,cinder);
            c.Line(hx+sign*9,hy-8,hx+sign*3,hy-4,coal,4);
            c.Line(hx+sign*8,hy-6,hx+sign*4,hy-4,amber,2);
            c.P(hx+sign*6,hy-5,hot);
        }
        c.Poly(coal,(hx-6,hy-3),(hx+8,hy-3),(hx+11,hy+7),(hx+3,hy+10),(hx-5,hy+5));
        c.Stroke(bone,2,(hx-4,hy),(hx+1,hy+4),(hx+9,hy+2));
        c.Poly(black,(hx-6,hy+5),(hx+10,hy+6),(hx+7,hy+(breath?18:12)),(hx-4,hy+12));
        if(breath||pose==5)c.Oval(hx+2,hy+10,6,breath?7:3,heat);
        for(int j=0;j<6;j++)c.Line(hx-4+j*2,hy+6,hx-3+j*2,hy+8+j%2,bone);
        if(breath)c.Disk(hx+1,hy+12,4,hot);
    }

    static void PaintRuin(NightCel c,int pose)
    {
        const int pit=0x281e2a,dark=0x49383a,stone=0x665349,ridge=0x897561,
            pale=0xc6a77a,light=0xf2d88d,red=0xff6649,white=0xfff9bd;
        int rise=pose==3?10:0;
        c.Curve(pit,13,3,(-6,6),(-48,42),(-51,14));
        c.Curve(stone,9,1,(-6,6),(-48,37),(-51,14));
        c.Curve(pale,2,1,(-13,9),(-45,34),(-51,14));
        for(int d=-1;d<=1;d+=2)
        {
            // Layers of crumbled stone wings, scalloped and holed.
            int y=pose==3?-40:d==1?-17:-8;
            c.Poly(pit,(d*5,4),(d*17,y+8),(d*37,y-6),(d*51,y+1),(d*53,y+29),
                (d*49,y+25),(d*46,y+35),(d*39,y+25),(d*32,y+36),(d*25,y+25),(d*15,13));
            c.Poly(dark,(d*7,1),(d*19,y+7),(d*36,y-4),(d*50,y+1),(d*46,y+26),
                (d*37,y+16),(d*31,y+23),(d*18,7));
            c.Poly(stone,(d*8,1),(d*17,y+8),(d*37,y-6),(d*51,y+1),(d*33,y+9));
            for(int i=0;i<7;i++)
            {
                int x=21+i*5,z=y+Math.Abs(3-i)*2;
                c.Curve(ridge,3,1,(d*10,4),(d*35,y-9),(d*x,z+17+i%3*4));
                c.Stroke(i%2==0?pale:ridge,1,(x*d,z-4),(d*(x+3),z+4),(d*(x-2),z+11));
                c.Oval(d*x,z+15,1+i%2,2,pit);
            }
            c.Stroke(pale,2,(d*12,y+13),(d*36,y-6),(d*48,y));
            c.Curve(dark,6,2,(d*5,5),(d*25,29),(d*41,23+rise));
            c.Curve(ridge,2,1,(d*5,1),(d*25,24),(d*41,22+rise));
            for(int j=-1;j<=1;j++)c.Line(d*35,22+rise,d*(41+j*2),26+rise+j*3,pale,2);
        }
        c.Oval(0,7,26,16,pit);
        c.Oval(0,6,23,15,stone);
        for(int j=0;j<5;j++)
        {
            int k=j*4;
            c.Stroke(dark,3,(-20+j,1+k),(0,6+k),(19-j,1+k));
            c.Stroke(ridge,1,(-18+j,k),(0,4+k),(18-j,k));
        }
        // Broken stumps between the two living necks.
        for(int i=-1;i<=1;i++)
        {
            int y=-7-Math.Abs(i*7);
            c.Line(i*5,5,i*7,y,dark,5);
            c.Poly(ridge,(i*7-3,y+2),(i*7-1,y-4),(i*7+2,y-1),(i*7+4,y+2));
            c.Line(i*7-2,y,i*7+1,y,red);
            c.Curve(pale,1,1,(i*7-2,y+3),(i*8,5),(i*4,14));
        }
        for(int d=-1;d<=1;d+=2)
        {
            var (x,y)=PlayField.DragonJaw(d,pose);
            int nx=x-d*7,ny=y-5;
            var root=(d*10,9);
            int bend=d*(pose==2?34:17);
            c.Curve(pit,14,10,root,(bend,-1),(nx,ny));
            c.Curve(stone,10,7,root,(bend,-2),(nx,ny));
            c.Curve(pale,4,2,(d*8,8),(bend-3*d,-4),(nx-d*2,ny));
            for(int j=1;j<10;j++)
            {
                float w=j/10f;
                int a=(int)Round(d*10*(1-w)*(1-w)+2*w*(1-w)*bend+w*w*nx);
                int b=(int)Round(9*(1-w)*(1-w)-4*w*(1-w)+w*w*ny);
                c.Stroke(j%3==0?light:ridge,2,(a-2*d,b-1),(a+d,b+1),(a+4*d,b-1));
                c.Poly(stone,(a+3*d,b-2),(a+d*8,b-6),(a+d*4,b+2));
                c.P(a+5*d,b-3,light);
            }
            for(int j=0;j<3;j++)
                c.Curve(pale,3,1,(nx,ny),(nx-d*(8+j*3),ny-9),(nx-d*(12+j*3),ny-17+j*5));
            c.Poly(pit,(nx-d*6,ny-5),(nx+d*3,ny-9),(nx+d*10,ny-4),(x+d*4,y+1),(x-4*d,y+7),(nx-d*4,ny+6));
            c.Poly(ridge,(nx-d*5,ny-5),(nx+d*3,ny-7),(x+5*d,y-2),(nx,ny+1));
            c.Line(nx-d*3,ny-5,nx+6*d,ny-3,pale,2);
            c.Line(nx,ny-2,nx+4*d,ny-1,red,2);
            c.P(nx+3*d,ny-1,white);
            for(int j=0;j<5;j++)c.Line(x+(j-2)*d*2,y-2,x+(j-2)*d*2,y+j%2,pale);
            if(pose==2 || pose>=4)
            {
                c.Oval(x,y+2,5,3,light);
                c.Oval(x,y+2,3,2,white);
            }
            c.Line(x-3*d,y+5,x+5*d,y+3,stone,2);
            c.Stroke(pale,1,(x-2*d,y+6),(x+3*d,y+5),(x+d*7,y+3));
        }
    }

    static void PaintConsort(NightCel c,int pose,bool echo)
    {
        int edge=echo?0xb07135:0x24192a,iron=echo?0xf0bc65:0x483031,clay=echo?0xffdf85:0x855336,
            shell=echo?0xffeead:0xae7943,gold=echo?0xfff4cf:0xebb65e,sun=0xfff4b7,
            red=echo?0xffdb67:0xad2535,wine=echo?0xdf9947:0x541c2e;
        int ox=pose is 2 or 3?4:0,y=pose==5?6:pose==6?-7:0;
        bool swing=pose is 2 or 3 or 4;
        // Windblown mantle, greaves and the long hair behind the red mane.
        c.Poly(wine,(ox-13,y-11),(ox+16,y-8),(21,y+19),(31,y+28),
            (11,22+y),(3,32+y),(-9,27+y),(-23,35+y),(-33,23+y));
        for(int k=0;k<9;k++)
        {
            int u=(k-4)*4;
            c.Curve(k%2==0?red:iron,3,1,(u,y+1),(u-6,y+11),(u-12,y+27+k%3*3));
        }
        for(int d=-1;d<=1;d+=2)
        {
            int foot=pose==5?22:pose==6?7:d==1&&swing?24:13;
            int h=y+(d==1&&swing?22:34);
            c.Stroke(edge,9,(ox+d*6,y+5),(d*(foot-1),y+18),(d*foot,h));
            c.Stroke(clay,6,(ox+d*6,y+6),(d*foot,y+19),(d*foot,h));
            c.Line(d*foot,y+18,d*foot,h-3,gold,2);
            c.Line(d*foot,h,d*(foot+5),h,iron,6);
            c.Line(d*foot,h-2,d*(foot+5),h-2,shell,2);
            c.Oval(d*foot,y+18,5,5,shell);
            c.Jewel(d*foot,y+17,4,clay,gold,sun);
        }

        // The blonde rider and Radahn share a pivot, but not a silhouette.
        // His hair falls as two continuous sheets behind the pauldrons.
        int flax=echo?0xffedaf:0xffe3a3,cream=0xfff6d3,shade=echo?0xe9ac51:0xc3864e,
            deep=echo?0xbb7a38:0x95553e,skin=echo?0xffffe6:0xffdfb1;
        int hx=ox-5,hy=y-41,wind=swing?-14:pose==5?8:pose==6?-9:-5;
        for(int d=-1;d<=1;d+=2)
        {
            int outer=ox+d*32,tail=outer+wind,h=y+(swing?5:pose==6?31:24);
            c.Poly(shade,(hx,hy-7),(hx+d*9,hy-5),(ox+22*d,y-28),(outer,y-19),
                (outer+6*d,y-6),(tail+5*d,h-6),(tail,h-12),(tail-6*d,h),
                (tail-8*d,h-7),(tail-17*d,h+2),(ox+d*15,y-14),(ox,y-16));
            c.Poly(flax,(hx,hy-6),(hx+d*8,hy-5),(outer-3*d,y-20),(outer+5*d,y-5),
                (tail+4*d,h-10),(tail-2*d,h-17),(tail-5*d,h-4),(tail-11*d,h-16),(ox,y-17));
            c.Curve(cream,6,1,(hx+d*6,hy-3),(outer+15*d,y-15),(tail+1*d,h-4));
            c.Curve(sun,6,1,(hx,hy-3),(outer+8*d,y-16),(tail-9*d,h));
            c.Curve(shade,2,1,(hx,hy-4),(outer+6*d,y-12),(tail-9*d,h-1));
            c.Curve(cream,3,1,(hx,hy-2),(outer+6*d,y-19),(tail-17*d,h+3));
            c.Curve(flax,2,1,(outer-4*d,y-20),(outer+18*d,y-7),(tail+10*d,h-16));
            c.Curve(cream,1,1,(hx+5*d,hy-7),(outer+5*d,y-24),(outer+7*d,y-13));
            c.Curve(shade,2,1,(hx+7*d,hy-5),(outer+9*d,y-13),(tail+3*d,h-12));
            c.Curve(gold,3,1,(hx+7*d,hy-5),(outer+11*d,y-13),(tail+6*d,h-12));
            c.Curve(flax,2,1,(outer+2*d,y-11),(outer+17*d,y+8),(tail+9*d,h-6));
            c.Curve(shade,1,1,(hx+5*d,hy-4),(outer+1*d,y-16),(tail-14*d,h-6));
        }
        c.Poly(cream,(hx-3,hy+5),(hx+4,hy+4),(hx+5,hy+9),(ox+12,y-26),(ox+14,y-17),(ox-15,y-17),(ox-12,y-27),(hx-3,hy+9));
        c.Stroke(shade,1,(hx-3,hy+6),(hx-3,hy+9),(ox-10,y-26));
        c.Oval(hx,hy,11,11,deep);
        c.Oval(hx,hy-1,10,10,flax);
        c.Oval(hx+1,hy+2,7,8,deep);
        c.Oval(hx+1,hy+2,6,7,skin);
        c.Poly(cream,(hx,hy-9),(hx+7,hy-7),(hx+10,hy+1),(hx+4,hy-2),(hx+1,hy-4),
            (hx-4,hy+1),(hx-7,hy+3),(hx-7,hy-6));
        c.Curve(cream,4,1,(hx+1,hy-8),(hx-12,hy-6),(hx-8,hy+9));
        c.Curve(sun,3,1,(hx+1,hy-7),(hx+10,hy-4),(hx+8,hy+9));
        c.Curve(shade,1,1,(hx+1,hy-6),(hx-2,hy-1),(hx-7,hy+1));
        c.Stroke(0x76402f,1,(hx-4,hy+1),(hx-3,hy+2),(hx-1,hy+2));
        c.Stroke(0x76402f,1,(hx+3,hy+2),(hx+5,hy+2),(hx+6,hy+1));
        c.Line(hx,hy+6,hx+2,hy+6,shade);
        for(int d=-1;d<=1;d+=2)
        {
            c.Stroke(shade,2,(hx+8*d,hy-6),(hx+3*d,hy-5),(hx,hy-3));
            c.Line(hx+d*7,hy-7,hx+d,hy-5,cream);
            c.Line(hx+6*d,hy-7,hx+8*d,hy-11,gold);
            for(int j=0;j<6;j++)
            {
                int x=hx+d*(8+j%2+j),k=hy+2+j*3;
                c.Oval(x,k,2,2,shade);c.Line(x-d,k-1,x+d,k+1,cream,2);
            }
        }
        c.Jewel(hx,hy-5,2,deep,gold,cream);
        c.Stroke(shade,1,(hx-6,hy-7),(hx-2,hy-9),(hx+4,hy-10),(hx+7,hy-8));
        c.Curve(deep,1,1,(hx-6,hy-7),(hx-10,hy-5),(hx-10,hy+6));
        c.Curve(deep,1,1,(hx+7,hy-7),(hx+10,hy-4),(hx+10,hy+5));
        c.Oval(ox,y-4,17,18,edge);
        c.Oval(ox,y-6,15,15,clay);
        for(int d=-1;d<=1;d+=2)
        {
            c.Oval(ox+16*d,y-10,10,10,edge);
            c.Oval(ox+16*d,y-12,9,7,shell);
            for(int j=0;j<5;j++)
            {
                int ny=y-15+j*4;
                c.Stroke(iron,3,(ox+d*(16-j),ny),(ox+4*d,ny+4),(ox,ny+3));
                c.Stroke(gold,1,(ox+d*(15-j),ny-1),(ox+4*d,ny+2),(ox,ny+1));
            }
            c.Jewel(ox+d*17,y-12,5,iron,gold,sun);
        }
        c.Line(ox-12,y+6,ox+12,y+6,iron,5);
        c.Line(ox-12,y+4,ox+12,y+4,gold);
        c.Poly(red,(ox-9,y+9),(ox+9,y+9),(ox+5,y+22),(ox-6,y+24));
        for(int j=-1;j<=1;j++)c.Jewel(ox+j*5,y+10,3,clay,gold,sun);
        c.Oval(ox,y-18,10,10,wine);
        for(int j=-3;j<=3;j++)
            c.Curve(j%2==0?red:wine,4,1,(ox+j*2,y-20),(ox+j*3,y-29),(ox+j*4,y-26+j%2*4));
        c.Poly(iron,(ox-7,y-19),(ox,y-25),(ox+7,y-19),(ox+5,y-9),(ox,y-6),(ox-6,y-9));
        for(int d=-1;d<=1;d+=2)
        {
            c.Curve(gold,3,1,(ox+4*d,y-19),(ox+12*d,y-22),(ox+13*d,y-29));
            c.Line(ox,y-18,ox+d*7,y-20,shell,3);
            c.Line(ox+d*2,y-15,ox+d*5,y-16,sun);
            c.Line(ox+d*3,y-13,ox+d*3,y-8,clay,2);
        }
        c.Jewel(ox,y-20,3,gold,sun,sun);
        c.Line(ox,y-17,ox,y-11,gold);
        // Arms disappear under the mane and re-emerge over each shoulder.
        // The two small hands lie on the gorget, well clear of his face.
        foreach(int d in new[]{-1,1})
        {
            int a=ox+d*14,b=ox+d*11,m=ox+d*3,z=y+(d<0?-6:-4);
            c.Stroke(edge,5,(a,y-21),(a,y-14),(b,y-10),(m,z));
            c.Stroke(skin,4,(a,y-22),(a,y-14),(b,y-10),(m,z));
            c.Stroke(cream,2,(a,y-22),(a,y-15),(b,y-11),(m,z-1));
            c.Line(b,y-12,b-d*2,y-9,shade);
            c.Line(m,z,ox-d,z+1,skin,2);
            c.Line(m,z-1,ox,z,cream);
            c.P(m-d,z+2,skin);
        }
        for(int d=-1;d<=1;d+=2)
        {
            int handX=pose==1?16:pose==6?18:pose==5?20:27;
            int handY=pose switch{1=>-20,2=>d<0?10:-17,3=>d<0?-19:9,4=>-2,5=>16,6=>-15,_=>7};
            int x=handX*d,z=y+handY;
            if(pose==6)x=24*d;
            c.Stroke(edge,9,(ox+d*17,y-8),(d*21,y),(x,z));
            c.Stroke(clay,6,(ox+d*17,y-8),(d*21,y),(x,z));
            c.Line(d*21,y,x,z,gold,2);
            c.Oval(x,z,5,4,iron);
            // Paired curved, gold-inlaid greatswords.
            int endX=pose==1?7:pose==6?51:pose==5?41:52;
            int endY=pose switch{1=>-49,2=>d<0?23:-41,3=>d<0?-43:27,4=>-24,5=>32,6=>-39,_=>-12};
            int blade=echo?MilkGold:0x29232d;
            int mx=d*(pose==1?22:pose==6?44:46),my=(z+endY)/2+(pose==1||pose==6?-2:13);
            c.Curve(edge,10,2,(x,z),(mx,my),(endX*d,endY));
            c.Curve(blade,7,1,(x,z),(mx,my),(endX*d,endY));
            c.Curve(gold,2,1,(x,z+3),(mx,my+2),(endX*d,endY));
            c.Curve(shell,1,1,(x+d*2,z-2),(mx,my-3),(endX*d,endY));
            c.Jewel(x,z,3,gold,sun,sun);
        }
    }
    const int MilkGold=0xfff5c6;
}
