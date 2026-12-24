// Keep the terrain and the light in phase when a guest crosses the threshold.
static partial class StageArt
{
    sealed partial class Ink
    {
        public void PlaceLotus(int id)
        {
            int t=f%16;
            double a=t*22.5;
            switch(id)
            {
                case 45: PLHeaven(t,a);break;
                case 50: PLPalace(t,a);break;
                case 57: PLShip(t,a);break;
                case 59: PLTemple(t,a);break;
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
        }
        void PLHeaven(int t,double a)
        {
            int[] spectrum=[0xff788d,0xffbe72,0xffed80,0x6ce7bd,0x6fcdf5,0x978ae3];
            for(int i=0;i<12;i++)
                Arc(0,15,57-i,49-i,180,360,spectrum[i/2]);
            NCloud(40+R(6*Cos(a)),-16,5,White,Ice);
            for(int j=-3;j<=3;j++)
                NCloud(j*16,28+R(2*Sin(a+j*32)),10,0xcdeaff,0x838fce);
            // Old peach bough leaning over the sea of clouds.
            PSpringShape(0x5e405e,-53,24,-43,0,-45,-21,-38,-10,-31,-26,-16,-31,-29,-22,-37,-3,-40,18);
            PSpringStroke(0xba6773,-49,19,-40,1,-40,-7,-30,-24,-19,-30);
            for(int j=0;j<8;j++){
                int x=-56+j*5,y=-17-j*2+R(4*Sin(j*137));
                Disk(x,y,9,0xb74473);Disk(x,y-2,8,0xf47d98);Disk(x-2,y-4,5,0xffb6b8);
                for(int k=-2;k<=2;k+=2)Star(x+2*k,y+k,1,Cream);
            }
            foreach((int x,int y) in new[]{(-54,-6),(-36,-12),(-22,-22)}) {
                Line(x,y-8,x,y-3,0x446557);LKPeach(x,y+R(Sin(a+x*9)));
            }
            int h=R(3*Sin(a));
            PSpringShape(0x302643,-24,h-4,-13,h-17,11,h-19,26,h-8,20,h+8,5,h+18,-13,h+14);
            PSpringShape(0x8276a1,-23,h-4,-12,h-16,11,h-18,24,h-8,14,h-3);
            PSpringShape(0x585684,-22,h-3,13,h-5,4,h+16,-12,h+12);
            PSpringShape(0x42395e,13,h-4,24,h-7,19,h+7,5,h+16);
            PSpringShape(0xada4c7,-20,h-6,-11,h-15,3,h-16,-6,h-11);
            for(int i=-24;i<=24;i++){
                int y=h+2-i*i/84;
                Line(i,y-2,i,y+2,0x97534b);Line(i,y-2,i,y,(i+24)%4==1?Amber:Gold);
                if(i%4==0)Line(i-1,y-2,i+1,y+1,Cream);
                if(i%10==0)JPaper(i,y+3,i<0?-1:1);
            }
            for(int j=-2;j<=2;j++)NCloud(j*21+R(2*Cos(a+j)),30+R(3*Cos(j*62)),10,White,0xa8ddff);
            int q=t-7;
            LKPeach(37+R(2*Sin(a)),f<16?16+R(2*Sin(a)):19-q*q/2);
            NCloud(42,24,6,0xfdf9ff,Ice);
            for(int j=0;j<(f>=16?10:4);j++){
                double p=a+36*j;
                Star(R(55*Cos(p)),R(25*Sin(p))-6,2,j%2==0?White:Gold);
            }
        }

        void PLPalace(int t,double a)
        {
            const int frame=0x362440,brick=0x7e425b;
            NOval(0,29,63,11,frame);NOval(0,27,61,10,0x775885);
            for(int s=-1;s<=1;s+=2){
                int x=s*39;
                NBox(x-11,-7,23,35,frame);NBox(x-9,-5,19,30,brick);
                PSpringShape(frame,x-15,-6,x-8,-15,x,-35,x+8,-15,x+15,-6);
                PSpringShape(0x545090,x-13,-8,x,-31,x-2,-10,x+10,-8);
                Line(x,-36,x,-32,Gold);Star(x,-36,2,Amber);
                for(int j=-1;j<=1;j++) {
                    int px=x+6*j;
                    Disk(px,1,3,frame);NBox(px-2,0,5,14,frame);
                    Line(px,0,px,12,Gold);Line(px+1,1,px+1,12,f>=16?Cream:Rose);
                    Line(px-1,6,px+2,6,frame);
                }
                for(int j=0;j<3;j++)Line(x-10,18+j*3,x+10,18+j*3,0xb46771);
            }
            NBox(-29,-8,59,38,frame);NBox(-27,-9,55,35,brick);
            PSpringShape(frame,-35,-7,0,-42,35,-7);
            PSpringShape(0xaf6577,-31,-8,0,-38,31,-8);
            PSpringStroke(Gold,-34,-8,0,-42,34,-8);
            for(int i=-2;i<=2;i++)if(i!=0){
                int x=i*12;
                NBox(x-2,-9,5,37,frame);Line(x-1,-8,x-1,26,0xde938c);
                for(int y=-8;y<=26;y+=16)Line(x-3,y,x+3,y,Gold);
            }
            Disk(0,15,11,frame);NBox(-11,14,23,15,frame);
            for(int s=-1;s<=1;s+=2) {
                int x=s*(f>=16?8:5);
                NBox(x-3,12,7,16,0x894465);NBox(x-2,14,5,12,0x53294c);Disk(x-s,20,1,Gold);
                LKFlame(s*18,14,0x57dccb,t+s*2);
                NBox(s*18-3,18,7,8,frame);Line(s*18-4,18,s*18+4,18,Gold);
            }
            for(int j=0;j<4;j++) {
                int w=14+4*j;
                NBox(-w,28+2*j,w*2+1,2,0x4c355b);Line(-w,28+2*j,w,28+2*j,0xc486a1);
            }
            Disk(0,-13,20,frame);Disk(0,-13,18,0xc2819f);Disk(0,-13,17,0x3b2953);
            for(int j=0;j<12;j++){
                double p=j*30;
                int x=R(12*Cos(p)),y=-13+R(12*Sin(p));
                Disk(x,y,3,j%3==0?0xf76a93:j%3==1?0x8d88e7:0x56bcd1);
                Dot(x-1,y-1,White);Dot(x,y,Gold);
            }
            int eye=R((f<16?2:5)*Sin(a));
            NOval(0,-13,13,7,frame);NOval(0,-13,11,t==12?1:6,Cream);
            if(t!=12){Disk(eye,-13,5,Ruby);Disk(eye,-13,3,Navy);Disk(eye-1,-15,1,White);}
            // Two residents peek up from behind the garden wall.
            for(int s=-1;s<=1;s+=2){
                int x=s*46,y=26-(f>=16?5:0)+R(2*Sin(a+s*60));
                if(s<0) {
                    PSpringShape(frame,x-7,y,x-7,y-9,x,y-4,x+7,y-9,x+7,y);
                    NOval(x,y,7,5,frame);
                    for(int k=-2;k<=2;k+=4)Line(x+k,y-1,x+k,y,Mint);
                    Arc(x-9,y+1,4,5,90,305,frame);
                } else {
                    Disk(x,y-2,5,Navy);PSpringShape(Gold,x-3,y-3,x-9,y-1,x-3,y);
                    Dot(x-2,y-4,Rose);NOval(x+4,y+3,7,4,frame);
                    Line(x+5,y+2,x+11,y+1,0x7165ad);
                }
                NOval(x,31,14,4,0x472d56);Line(x-11,30,x+11,30,0x995379);
            }
            Star(R(17*Cos(a)),-13+R(17*Sin(a)),2,White);
        }

        void PLShip(int t,double a)
        {
            int h=R(2*Sin(a));
            NCloud(-48+R(5*Cos(a)),6,6,White,Ice);NCloud(43+R(6*Sin(a)),0,8,White,Ice);
            NBox(-11,h-38,4,52,0x5c3541);Line(-10,h-37,-10,h+6,Amber);
            PSpringShape(Red,-7,h-38,15,h-38+R(2*Sin(a)),10,h-34,15,h-31,-7,h-31);
            Star(1,h-35,2,Cream);
            for(int i=0;i<3;i++){
                int x=i==0?-8:i==1?-33:22,y=i==0?h-27:h-16,w=i==0?19:11,b=i==0?28:18;
                int billow=4+R(2*Sin(a+i*36));
                Line(x,y-3,x,h+9,0x583949);
                PSpringShape(0xbd6c47,x-w,y,x+w,y,x+w+billow,y+b/2,x+w,y+b,x-w,y+b,x-w+3,y+b/2);
                PSpringShape(i==0?Cream:0xffe2a6,x-w+2,y+1,x+w-1,y+1,x+w+billow-1,y+b/2,x+w-1,y+b-2,x-w+2,y+b-2,x-w+4,y+b/2);
                Line(x-w-2,y,x+w+2,y,0x6a3245);
                for(int j=1;j<4;j++)Line(x-w+4,y+b*j/4,x+w,y+b*j/4,0xf6c187);
            }
            Disk(-5,h-13,10,Ruby);Disk(-5,h-13,9,0xde4a4b);LKLotus(-5,h-10,1);
            // Upswept bow, brass rim, portholes and a loose anchor chain.
            PSpringShape(0x583442,-56,h+3,-22,h+9,34,h+8,56,h-5,50,h+15,31,h+29,-30,h+29,-49,h+17);
            PSpringShape(0xa54d36,-54,h+5,-22,h+11,34,h+10,54,h-2,47,h+15,30,h+26,-29,h+26,-46,h+16);
            for(int i=0;i<3;i++)PSpringStroke(i==1?Cream:Amber,-55,h+3+i,-22,h+9+i,34,h+8+i,55,h-5+i);
            for(int j=-3;j<=3;j++){
                int x=j*11,y=h+18-Math.Abs(j);
                Disk(x,y,4,0x643648);Disk(x,y,3,Gold);Disk(x,y,2,0x2d6392);Dot(x+1,y-1,White);
            }
            PSpringStroke(Gold,-43,h+18,-29,h+24,31,h+24,47,h+14);
            Arc(53,h-9,7,7,0,310,Amber);Arc(53,h-9,6,6,0,310,Gold);Star(56,h-12,3,White);
            int swing=R(3*Cos(a));
            Line(45,h+9,46+swing,h+19,0x353363);LKAnchor(46+swing,h+26);
            for(int j=0;j<(f>=16?3:1);j++){
                int k=(t+5*j)%16,x=-35+4*k;
                LKMouse(x,h+3-k%2,1);
                if(f>=16){NBox(x-3,h-7-k%2,6,5,Amber);Line(x,h-7-k%2,x,h-3-k%2,Cream);}
            }
            if(f>=16)LKSaucer(R(47*Cos(a)),-22+R(13*Sin(a)),t);
            for(int j=0;j<4;j++)NCloud(-42+28*j+R(4*Sin(a+j*90)),34+R(2*Sin(a+j*56)),8,0xf5fcff,0x9bd4fb);
            for(int j=0;j<5;j++)Star(-56+(t*3+22*j)%110,28+j*3,2,j%2==0?Gold:Ice);
        }

        void PLTemple(int t,double a)
        {
            NOval(0,30,67,13,0x285274);NOval(0,28,65,12,0x429fa5);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<3;i++){
                    int x=s*(44+i*5),y=i*7;
                    Disk(x,y,12,0x32575c);Disk(x-1,y-4,10,0x498566);Disk(x+1,y-8,7,0xa6bb69);
                }
            }
            NBox(-37,-7,75,34,0x612f42);NBox(-35,-3,71,27,0xfbbf73);NBox(-16,-6,33,30,0x442438);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<5;i++)Line(s*(19+i*3),-6,s*(19+i*3),22,0xb45d41);
                for(int j=0;j<5;j++)Line(s*17,2+j*4,s*31,2+j*4,0xb45d41);
                foreach(int p in new[]{15,33}){
                    int x=s*p;NBox(x-3,-7,7,33,0x75283b);NBox(x-1,-5,3,29,0xd64b36);
                    for(int j=0;j<2;j++)Line(x-4,20+j*4,x+4,20+j*4,Gold);
                }
            }
            Line(0,-43,0,-24,0x7b493b);
            for(int j=0;j<4;j++)NOval(0,-40+3*j,1+j,1,Gold);
            for(int j=0;j<2;j++) {
                int w=32+18*j,y=-21+j*16;
                PSpringShape(0x372f50,-w,y-7,-w+8,y-4,-12,y-12,12,y-12,w-8,y-4,w,y-7,w-6,y+3,-w+6,y+3);
                for(int x=-w+6;x<=w-6;x+=4){
                    int v=y-11+Math.Max(0,Math.Abs(x)-10)*7/(w-16);
                    Line(x*2/3,v,x,y,0x685887);Line(x*2/3+1,v,x+1,y-1,0x5385a0);
                }
                PSpringStroke(Amber,-w,y-7,-w+7,y,-w+17,y+1,w-17,y+1,w-7,y,w,y-7);
                Line(-13,y-12,13,y-12,Gold);
                for(int s=-1;s<=1;s+=2)Star(s*(w-1),y-7,2,Gold);
            }
            int b=R((f>=16?3:1)*Sin(a));
            Line(0,-3,b,3,Gold);Disk(b,8,7,0x498e7e);
            PSpringShape(0x417374,b-7,8,b+7,8,b+9,17,b-9,17);
            for(int y=7;y<=17;y+=5)Line(b-7,y,b+7,y,Gold);
            NBox(b-10,16,21,3,0xcf8839);Line(b-10,16,b+10,16,Cream);
            for(int j=0;j<4;j++){
                int w=16+j*3;NBox(-w,24+3*j,2*w+1,3,0x656383);Line(-w,24+3*j,w,24+3*j,0xdfcada);
            }
            for(int s=-1;s<=1;s+=2) {
                for(int j=0;j<=1;j++){
                    int x=s*(44-j*12),y=17+j*8;
                    bool lit=f>=16 && t>=3*j+(s>0?2:0);
                    NBox(x-2,y,5,10,0x4a475e);NBox(x-5,y+8,11,3,0x67698b);
                    NBox(x-5,y-6,11,8,0x403c59);NBox(x-3,y-5,7,6,lit?Cream:Amber);
                    PSpringShape(0x494265,x-8,y-5,x,y-12,x+8,y-5);
                    Line(x-7,y-6,x+7,y-6,0x879eb1);Disk(x,y-12,1,Gold);
                    if(lit)Star(x,y-3,4,White);
                    LKLotus(s*(52-j*17),32+j*5+R(Sin(a+j*90)),lit?3:1);
                }
                if(f>=16)for(int j=0;j<2;j++){
                    int r=(t+8*j)%16;
                    Arc(0,11,12+r,4+r/3,s>0?-28:152,s>0?28:208,Gold);
                }
            }
            for(int j=0;j<4;j++)Star(R(56*Cos(a+90*j)),10+R(27*Sin(a+90*j)),j==0?3:1,j==0?Cream:Gold);
        }
    }
}
