// Each location keeps the same wind phase when a guest arrives.
static partial class StageArt
{
    sealed partial class Ink
    {
        public void PlaceMountain(int id)
        {
            int t=f%16;
            double a=t*22.5;
            switch(id){
                case 32: PMMeadow(t,a);break;
                case 34: PMRiver(t,a);break;
                case 41: PMSummit(t,a);break;
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
        }
        void PMMeadow(int t,double a)
        {
            Disk(-26,-19,16,0xffa458);Disk(-26,-20,15,0xffdb54);Disk(-26,-21,12,0xfff59a);
            for(int i=0;i<12;i++) {
                double p=i*30+a/6;
                int r=18+(i%2)*2;
                Line(-26+R(17*Cos(p)),-19+R(17*Sin(p)),-26+R(r*Cos(p)),-19+R(r*Sin(p)),Gold);
            }
            NCloud(-43+R(5*Sin(a)),-10,5,0xffedce,0xec98a0);
            NCloud(43+R(5*Cos(a)),-13,4,White,0x9bdee3);
            NOval(-12,14,52,15,0x416e64);NOval(-12,11,51,13,0x749f5b);
            NOval(22,13,41,18,0x327961);NOval(22,11,39,16,0x84bb55);
            // The sails alternate linen and open lattice.
            PSpringShape(0x6d404d,11,11,15,-17,29,-17,34,11);
            PSpringShape(0xffcf84,13,10,17,-17,28,-17,30,10);
            NBox(20,0,6,9,0x733843);NBox(19,-11,6,6,0x864348);NBox(20,-10,4,4,Gold);
            PSpringShape(0x743344,8,-14,22,-29,36,-14);
            PSpringShape(0xe85244,11,-16,22,-27,33,-16);Line(15,-20,22,-27,0xff9556);
            for(int b=0;b<4;b++){
                double p=a/4+90*b;
                int X(int r,int w)=>22+R(r*Cos(p)-w*Sin(p));
                int Y(int r,int w)=>-17+R(r*Sin(p)+w*Cos(p));
                PSpringShape(0x834146,X(5,0),Y(5,0),X(22,0),Y(22,0),X(22,6),Y(22,6),X(5,4),Y(5,4));
                PSpringShape(0xfff5cb,X(6,1),Y(6,1),X(21,1),Y(21,1),X(21,5),Y(21,5),X(6,3),Y(6,3));
                for(int j=9;j<21;j+=4)Line(X(j,1),Y(j,1),X(j,4),Y(j,4),0xf1b765);
                Line(22,-17,X(23,0),Y(23,0),0x773a45);
            }
            Disk(22,-17,3,0x883341);Disk(22,-17,2,Gold);Dot(22,-18,Cream);
            NOval(0,25,67,16,0x215652);NOval(0,23,64,15,0x4e954b);
            for(int i=-9;i<=9;i++) {
                int x=i*6,y=9+R(4*Sin(i*67))+Math.Abs(i)/2;
                JSunflower(x,y,3,i*8);
                Line(x+3,y+6,x+6,y+3,0xbddd52);
            }
            for(int i=-5;i<=5;i++) {
                int x=11*i,dx=R((f>=16?4:2)*Sin(a+26*i)),y=13+R(7*Sin(93*i))+Math.Abs(i);
                if(Math.Abs(i)==4)y-=14;
                for(int side=0;side<=1;side++)Line(x+side,33,x+dx+side,y,side==0?0x275e48:0x9fc649);
                foreach(int side in new[]{-1,1}) {
                    PSpringShape(0x235a46,x,31,x+8*side,23,x+6*side,30,x+3*side,32);
                    Line(x,31,x+7*side,25,0xbcd649);
                }
                JSunflower(x+dx,y,Math.Abs(i)==4?9:6,dx*4);
            }
            for(int i=-6;i<=6;i++) {
                int x=9*i,y=36-Math.Abs(i);
                JSunflower(x,y,i%3==0?5:4,i*15);
            }
            for(int j=0;j<(f<16?1:6);j++) {
                int x=R(49*Cos(a+j*61)),y=-10+R(11*Sin(a*2+j*60))-j;
                int w=1+((t+j)%3);
                for(int s=-1;s<=1;s+=2) {
                    NOval(x+s*w,y-1,w,2,j%2==0?Rose:Lilac);
                    NOval(x+s*w,y+1,1,1,White);
                }
                Line(x,y-1,x,y+1,Navy);
            }
        }

        void PMPool(int t,bool dusk)
        {
            NOval(0,29,68,14,dusk?0x393964:0x285477);
            NOval(0,26,66,14,dusk?0x515693:0x388da0);
            NOval(-8,25,54,10,dusk?0x716fbe:0x54b9b2);
            for(int i=0;i<26;i++){
                int x=(i*29+t*(i%2+1))%109-57;
                int y=20+(i*7)%18;
                Line(x,y,x+2+i%6,y,i%4==0?Ice:dusk?0xb1a2df:0x80e8d3);
            }
        }
        void PMGhost(int x,int y,int phase)
        {
            int dx=R(3*Sin(phase*45));
            PSpringShape(Cyan,x-3,y,x+dx,y-4,x+2*dx,y-9,x+3,y);
            Disk(x,y,4,0x7adbdc);Disk(x,y,3,Ice);
            Dot(x-1,y,Navy); Dot(x+1,y,Navy);Line(x-1,y+2,x+1,y+2,White);
        }
        void PMRiver(int t,double a)
        {
            Disk(19,-16,17,0xff986d);Disk(19,-17,16,0xffde91);
            Line(4,-12,34,-12,0xffac78);Line(5,-9,33,-9,0xffac78);
            for(int j=0;j<2;j++) {
                int x=36+R(8*Cos(a+180*j));
                NCloud(x,-7-10*j,3,0xe298b8,0x926598);
            }
            PSpringShape(0x6b5485,-62,19,-47,-7,-27,9,-4,-8,10,3,35,-5,57,14,64,20);
            PSpringShape(0x423c69,-57,20,-47,4,-27,10,-12,2,6,15,35,6,55,9,63,22);
            PMPool(t,true);
            for(int i=0;i<8;i++){
                int x=18+R(3*Sin(a+i*70));
                Line(x-8+i,20+2*i,x+8-i,20+2*i,i%2==0?0xffb69e:0xffde95);
            }
            // Crooked landing and a lantern pavilion.
            for(int i=-2;i<=1;i++){
                NBox(-26+15*i,17,4,15,0x382c54);NBox(-25+15*i,20,1,10,0x965369);
            }
            PSpringShape(0x352245,-59,14,-18,14,2,23,2,26,-58,26);
            for(int i=0;i<5;i++) {
                Line(-59,14+i*2,-18+4*i,14+i*2,0xcd7358);
                Line(-59,15+i*2,-16+4*i,15+i*2,0x995064);
            }
            foreach(int side in new[]{-1,1}) {
                int x=-35+side*12;
                NBox(x-2,-10,5,28,0x442844);NBox(x-1,-9,2,25,0xb2514e);NBox(x-2,12,5,2,Gold);
            }
            PSpringShape(0x312443,-56,-8,-55,-14,-49,-12,-35,-25,-21,-12,-15,-14,-14,-8,-35,-6);
            for(int i=0;i<=7;i++)Line(-35-i*2,-23+i,-35+i*2,-23+i,i%2==0?0x825580:0x574575);
            PSpringStroke(0xffc679,-56,-13,-48,-10,-35,-9,-22,-10,-14,-13);
            NBox(-36,-28,3,6,0x352341);Disk(-35,-28,2,Gold);
            for(int j=-1;j<=1;j++) {
                int x=-35+j*8;
                Line(x,-9,x,-3,0x3e284c);
                bool lit=j==0 || f>=16 && t>=4*(j+1);
                NOval(x,0,3,5,lit?Amber:Ruby);NBox(x-1,-4,3,9,lit?Cream:Red);
                Line(x-2,4,x+2,4,0x532445);Line(x,5,x,6+t%2,Red);
            }
            int u=29+R((f>=16?13:3)*Sin(a)),v=25+R(2*Cos(a));
            NOval(u,v+6,20,2,0x423665);
            Line(u+3,v-4,u+13+R(6*Sin(a)),v+8,0xffd889);
            if(f>=16){PMGhost(u-8,v-6+R(2*Sin(a)),t);PMGhost(u+3,v-7+R(2*Cos(a)),t+3);}
            PSpringShape(0x382336,u-22,v-5,u-12,v-2,u+13,v-2,u+21,v-6,u+14,v+5,u-13,v+5);
            PSpringStroke(0xffae6d,u-22,v-5,u-12,v-2,u+13,v-2,u+21,v-6);
            Line(u-15,v,u+15,v,0xb85849);Line(u-13,v+2,u+12,v+2,0x893747);
            for(int j=0;j<(f<16?2:5);j++){
                int x=R(26*Cos(a+72*j))+12,y=R(7*Sin(a+72*j))-1;
                PMGhost(x,y,t+j);
            }
            for(int i=0;i<7;i++){
                int x=-58+i*6,y=26+i%3;
                Line(x,33,x,y-4,0x4f8e71);JMaple(x,y-5,Red,i%2);
            }
        }

        void PMSummit(int t,double a)
        {
            PSpringShape(0x536897,-60,20,-44,-5,-35,1,-9,-29,3,-21,19,-33,40,-6,48,-10,61,21);
            PSpringShape(0x83adb9,-35,1,-9,-29,2,-21,-4,-8,-14,-11);
            PSpringShape(0xe8f6d8,-19,-17,-9,-29,2,-21,-7,-22,-6,-18,-11,-21);
            PSpringShape(0xa4d4ce,6,-22,19,-33,32,-16,20,-24,14,-22,16,-26);
            for(int i=-3;i<=3;i++){
                int x=i*16;
                NCloud(x,9+R(3*Sin(i*75)),8,0x417d69,0x316057);
            }
            NCloud(-32+R(6*Sin(a)),-14,4,0xfff6df,0xc9dfde);
            NCloud(32+R(5*Cos(a)),-17,3,0xfff6df,0xc9dfde);
            PMPool(t,false);
            NOval(0,21,51,11,0x344c57);NOval(0,18,51,10,0x9ca381);
            for(int s=-1;s<=1;s+=2)for(int i=0;i<2;i++){
                int x=s*(35+i*11),h=-22+i*11;
                NBox(x-4,h,9,40-i*9,0x603f40);
                NBox(x-3,h,6,38-i*9,0xaa6343);NBox(x-2,h,2,38-i*9,0xeaa667);
                NOval(x,h,4,2,0xffd494);Line(x-4,h+6,x+4,h+6,Gold);
                Line(x-4,h+7,x+4,h+7,0xffeda8);
                JPaper(x,h+12,s);
            }
            NBox(-23,-7,47,28,0x714245);
            for(int i=-2;i<=2;i++){
                NBox(i*9-3,-5,7,21,0xd64935);NBox(i*9-2,-2,5,15,0xffc763);
                for(int j=0;j<3;j++)Line(i*9-2,1+j*4,i*9+2,1+j*4,0x9c4c3c);
            }
            NBox(-6,-6,13,24,0x462542);
            PSpringShape(0x27394b,-33,-5,-32,-11,-27,-9,-7,-19,7,-19,27,-9,32,-11,33,-5,24,-3,-24,-3);
            for(int i=0;i<8;i++)Line(-7-i*2,-18+i,7+i*2,-18+i,i%2==1?0x48717a:0x65887c);
            for(int i=0;i<5;i++)NBox(-11-i*2,17+3*i,23+i*4,2,i%2==0?0xe9d69e:0xb49686);
            // Vermilion gate and thick plaited shimenawa.
            foreach(int s in new[]{-1,1}){
                int x=s*22;
                NBox(x-3,-20,7,46,0x76213a);NBox(x-2,-19,4,44,0xe64837);NBox(x-2,-18,1,43,0xff9961);
                NBox(x-4,21,9,7,0x332b49);NBox(x-4,21,9,1,Gold);
            }
            NBox(-30,-14,61,5,0x982939);NBox(-30,-13,61,2,0xff6744);
            for(int i=-32;i<=32;i++){
                int h=-24-i*i/202;
                Line(i,h,i,h+6,0xb43637);
                Line(i,h,i,h+3,0x2d2940);Dot(i,h+4,0xffad5f);
            }
            NBox(-4,-21,9,12,Gold);NBox(-3,-20,7,10,Navy);Star(0,-16,2,Mint);
            for(int i=-20;i<=20;i++) {
                int y=-3-i*i/90;
                Line(i,y-2,i,y+2,0x995032);Line(i,y-2,i,y+1,(i+20)%4<2?0xffce68:0xd88d42);
                Dot(i,y-2,Cream);
            }
            for(int j=-2;j<=2;j++){
                int x=j*7,dx=R(2*Sin(a+35*j)),y=1-j*j/2;
                PSpringStroke(White,x,y-2,x+dx,y+1,x+dx-1,y+2,x+dx+1,y+5);
                Line(x+1,y-1,x+dx+1,y+1,Ice);
                if(f>=16)JPaper(x*2+dx,-12-(t+j*3+16)%16,Math.Sign(dx));
            }
            for(int i=0;i<3;i++){
                int x=38*(i-1),k=(t+i*5)%16;
                NOval(x,35,9,2,0x367b4d);NOval(x,34,8,2,0x91c953);
                if(i!=1 || f>=16) JFrog(x+(f>=16?R(7*Cos(k*22.5)):0),29-(f>=16?R(12*Math.Abs(Sin(k*22.5))):0),k==1?1:0);
            }
        }
    }
}
