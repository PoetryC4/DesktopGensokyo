static partial class StageArt
{
    sealed partial class Ink
    {
        // Loop phase survives the change from an empty house to a welcome.
        public void PlaceDream(int id)
        {
            int t=f%16;
            double a=22.5*t;
            bool open=f>=16;
            switch(id) {
                case 62: DTree(t,a,open);break;
                case 70: DSpirit(t,a,open);break;
                case 79: DCastle(t,a,open);break;
                case 81: DCity(t,a,open);break;
                case 85: DWhale(t,a,open);break;
                case 86: DMoonGate(t,a,open);break;
            }
        }
        void DTree(int t,double a,bool open)
        {
            const int bark=0x653c4c, wood=0xad6047, leaf=0x367873;
            PSpringShape(bark,-38,34,-18,25,-12,0,-44,-18,-24,-16,-3,-11,32,-26,19,-4,9,6,17,29,36,36);
            PSpringStroke(wood,-29,32,-11,23,-7,-1,-23,-12);
            PSpringStroke(wood,27,34,10,28,5,11,6,-9);
            for(int j=-4;j<=4;j++){
                int x=j*12,y=-29+j*j;
                Disk(x,y,14,0x245467);Disk(x,y-2,13,leaf);
                Disk(x-1,y-6,9,0x73b957);Disk(x-5,y-9,5,0xbdde63);
                for(int k=0;k<5;k++) Dot(x+k*3-6,y-4+k%3,0xe5ff88);
            }
            PSpringBox(-22,-16,45,28,bark);
            for(int j=0;j<6;j++) PSpringBox(-21,-14+j*4,43,3,wood);
            PSpringShape(0x783548,-30,-13,-2,-36,6,-36,30,-13);
            PSpringShape(0xd34f52,-30,-15,3,-36,30,-15,13,-16,7,-14,-7,-16);
            PSpringStroke(Gold,-29,-15,3,-36,29,-15);
            Disk(1,-23,5,bark);Disk(1,-23,4,open?Cream:Gold);
            Line(-2,-23,4,-23,wood);Line(1,-26,1,-20,wood);
            Disk(0,0,8,bark);PSpringBox(-8,0,17,11,bark);
            if(open)PSpringBox(-5,0,11,10,Cream);
            for(int i=-1;i<=1;i++) {
                int x=i*17,y=(i==0?-7:0);
                Disk(x,y,6,bark);Disk(x,y,5,Navy);
                int c=open && t>=4+i*4?White:new[]{Amber,Gold,Ice}[i+1];
                if(i==-1){Disk(x,y,3,c);for(int j=0;j<4;j++)Line(x+R(4*Cos(90*j)),y+R(4*Sin(90*j)),x+R(5*Cos(90*j)),y+R(5*Sin(90*j)),Cream);}
                if(i==0){Disk(x,y,4,c);Disk(x+2,y-1,3,Navy);}
                if(i==1)Star(x,y,4,c);
                if(open)Gem(x+R(6*Cos(a)),y-2-(t+5*i+16)%16*2,2,Mint);
            }
            PSpringBox(-29,10,59,4,bark);Line(-29,10,29,10,Gold);
            int h=open?11:4;
            for(int i=0;i<=h;i++) {
                int x=R(2*Sin(a-10*i));
                foreach(int j in new[]{-4,4})Line(x+j,14+2*i,x+j,15+2*i,TAWood);
                if(i%2==0)Line(x-4,14+2*i,x+4,14+2*i,0xfcc478);
            }
            for(int j=0;j<7;j++)Star(-50+(17*j+2*t)%100,13+R(12*Sin(a+j*43)),1+j%2,Gold);
        }
        void DSpirit(int t,double a,bool open)
        {
            Disk(0,-12,31,0x7960ac);Disk(0,-13,29,0xecabd3);
            for(int j=-3;j<=3;j++) NCloud(j*16,22+R(2*Sin(a+17*j)),8,0xd3b5ee,0x8969bd);
            for(int i=0;i<7;i++){
                int w=20+i*4;
                PSpringBox(-w,14+3*i,2*w+1,3,0x5c4c89);Line(-w,14+3*i,w,14+3*i,0xe0c9fd);
            }
            PSpringBox(-29,-8,59,22,Plum);
            for(int x=-27;x<=27;x+=9) {
                PSpringBox(x-1,-8,3,22,0x9d4c6e);Line(x,-6,x,12,0xe9877e);
                if(x<27)PSpringBox(x+2,-7,6,12,0xffbe79);
            }
            PSpringBox(-8,-7,17,21,Navy);
            int door=open?Math.Min(7,t+1):0;
            if(door>0)PSpringBox(-door,-6,2*door+1,20,Cream);
            for(int j=0;j<2;j++){
                int y=-20+13*j,w=28+12*j;
                PSpringShape(0x3b3972,-w,y-5,-w+6,y-2,-9,y-11,0,y-16,9,y-11,w-6,y-2,w,y-5,w-5,y+2,0,y,-w+5,y+2);
                for(int i=-3;i<=3;i++)Line(2*i,y-10+Math.Abs(i),i*8,y-3,0x7066a8);
                PSpringStroke(Gold,-w,y-4,-w+6,y+1,0,y-1,w-6,y+1,w,y-4);
            }
            Gem(0,-13,5,Gold);
            foreach(int s in new[]{-1,1}) {
                int x=s*37;
                PSpringBox(x-2,10,5,15,Plum);PSpringBox(x-4,2,9,10,Ruby);
                PSpringBox(x-3,3,7,8,open?Cream:Amber);
                PSpringShape(Night,x-8,2,x,-5,x+8,2);
            }
            for(int i=0;i<(open?10:3);i++){
                int q=(t+i*5)%16,s=i%2*2-1;
                int x=s*(52-q*3),y=22-q+R(6*Sin(36*q));
                Line(x,y,x+4*s,y-4,Blue);Disk(x,y,2,i%2==0?Cyan:Pink);Dot(x,y,White);
            }
        }
        void DCastle(int t,double a,bool open)
        {
            int h=R(2*Sin(a));
            for(int j=-3;j<=3;j++){
                int x=j*16;
                NCloud(x,-19+h+Math.Abs(j)*2,9,0x9799c8,0x51498f);
                if(open) {
                    int y=30-(t+3*j+16)%16*3;
                    Line(x+4,y,x+4,y-5,Ice);Dot(x+4,y-6,White);
                }
            }
            for(int i=0;i<3;i++) {
                int w=28-7*i,y=-18+i*12+h;
                PSpringBox(-w,y,2*w+1,10,0xdfd6f3);
                for(int x=-w+2;x<w-1;x+=5) {
                    PSpringBox(x,y+2,3,5,Plum);Line(x+1,y+3,x+1,y+5,open?Gold:Rose);
                }
                PSpringShape(Navy,-w-8,y+12,-w-4,y+8,w+4,y+8,w+8,y+12,w,y+10,0,y+18,-w,y+10);
                PSpringStroke(0x9b89cd,-w-8,y+12,-w,y+9,0,y+15,w,y+9,w+8,y+12);
                Line(-w-4,y+8,w+4,y+8,Ruby);
                for(int s=-1;s<=1;s+=2)Gem(s*(w+6),y+13,2,Gold);
            }
            Gem(0,28+h,4,Gold);
            if(open) {
                int x=-45+t*6,y=20+R(3*Sin(2*a));
                Line(x,y,x,y-12,TAWood);PSpringShape(White,x+1,y-12,x+10,y-3,x+1,y-3);
                PSpringShape(Ruby,x-10,y,x+10,y,x+5,y+6,x-5,y+6);
                Line(x-10,y,x+10,y,Gold);
            }
            for(int i=-2;i<=2;i++)NCloud(i*23,35+R(2*Cos(a+50*i)),7,Ice,0xaca6e3);
        }
        void DCity(int t,double a,bool open)
        {
            Disk(0,-1,41,0xeb839c);Disk(0,-2,39,0xce7dbe);
            for(int y=0;y<28;y++){
                int w=R(Math.Sqrt(39*39-(14-y)*(14-y)));
                Line(-w,y-16,w,y-16,y<7?0xf7929a:0xffb887);
            }
            Disk(-8,-6,15,0xffd484);Disk(-8,-6,12,Cream);
            for(int j=-4;j<=4;j++){
                int x=j*12,h=10+Math.Abs(j*7)%15;
                PSpringBox(x-5,17-h,11,h,0x69578d);
                for(int k=0;k<3;k++)for(int l=0;l<3;l++)
                    if(open || (j+k+l)%2==0)Line(x+3*k-3,19-h+l*3,x+3*k-2,19-h+l*3,Gold);
            }
            for(int j=-2;j<=2;j++)PSpringBox(j*22-1,20,3,12,Navy);
            PSpringBox(-56,17,112,4,Navy);Line(-56,17,56,17,Ice);
            int car=-42+t*5;
            for(int j=0;j<2;j++) {
                int x=car+13*j-6;
                PSpringBox(x-6,10,12,7,Ice);Line(x-6,15,x+5,15,Red);
                for(int k=0;k<3;k++)PSpringBox(x-5+k*4,11,3,3,open?Gold:Night);
            }
            for(int i=-5;i<=5;i++)Line(10*i,22,10*i,32,Navy);
            Line(-50,22,50,22,Navy);PSpringBox(-56,32,113,5,0x463765);
            for(int i=-3;i<=3;i++)Line(14*i,33,14*i+6,33,0x916996);
            PSpringStroke(Navy,29,0,29,-24,18,-24,40,-24);
            for(int i=-2;i<=2;i++)Line(29+i*4,-27,29+i*4,-21,Navy);
            if(open) {
                int x=14+R(11*Cos(a)),y=-28+R(3*Sin(a));
                Disk(x,y,4,Cyan);NOval(x,y+2,9,2,Navy);
                for(int j=-1;j<=1;j++)Dot(x+j*5,y+2,t%4==0?Rose:Gold);
            }
            Star(-20,-24,1+t%3,White);
        }
        void DWhale(int t,double a,bool open)
        {
            for(int j=-3;j<=3;j++) {
                int x=j*16+R(3*Cos(a+j*40)),y=20+R(4*Sin(a+j*40));
                NCloud(x,y,9,0xffd6e8,0xb88aca);
            }
            int h=R(3*Sin(a)),xw=R(6*Cos(a));
            for(int j=0;j<6;j++){
                int q=(t+j*5)%16,x=-52+20*j+R(4*Sin(j*50+a)),y=12-3*q;
                int r=3+q/4;
                Arc(x,y,r,r,0,360,j%2==0?Pink:Ice);
                Arc(x,y,r-1,r-1,205,272,White);
                Star(x,y,1+q%3,j%2==0?Gold:Lilac);
            }
            if(open){
                int b=h-5;
                PSpringShape(0x4e4c98,xw+14,b+2,xw+30,b-8,xw+31,b-17,xw+37,b-9,xw+46,b-10,xw+40,b-3,xw+32,b-4,xw+22,b+9);
                NOval(xw,b,26,16,0x43417d);NOval(xw,b-1,25,14,0x6e75d6);
                NOval(xw-2,b+6,21,8,Ice);NOval(xw-1,b+3,22,8,0x6e75d6);
                Disk(xw-16,b,2,Navy);Dot(xw-17,b-1,White);Line(xw-15,b+4,xw-11,b+4,Pink);
                NOval(xw+7,b+7,8,4,Night);
                for(int j=0;j<3;j++) Star(xw-3+6*j,b-5+j,1,Gold);
                PSpringShape(Ruby,xw-19,b-11,xw-11,b-26,xw+3,b-19,xw-2,b-14);
                Line(xw-19,b-11,xw-2,b-14,Cream);Disk(xw+4,b-19,2,Cream);
                for(int j=0;j<3;j++){
                    int k=(t+5*j)%16;
                    Arc(xw-21-k,b+6-k*2,2+k/5,2+k/5,0,360,White);
                }
            }else{
                Disk(xw,h-7,16,0x725498);Disk(xw-2,h-9,15,Gold);Disk(xw+4,h-14,12,0x725498);
                Star(xw+5,h-15,4,White);
            }
            NCloud(-22,27+h,10,Ice,0x96a9ef);NCloud(20,28-h,10,Ice,0x96a9ef);
        }
        void DMoonGate(int t,double a,bool open)
        {
            Disk(0,-5,37,0x344883);Disk(0,-6,34,0x496bc2);
            for(int i=0;i<12;i++)Star(R(29*Cos(i*30)),R(29*Sin(i*30))-6,1+(t+i)%3,Ice);
            Disk(-4,-17,16,White);Disk(-4,-17,15,Blue);
            for(int j=0;j<5;j++){
                int k=(t+5*j)%16;
                NOval(-15+k*3/2,-24+j*4,2+j%3,2,j%2==0?Mint:Ice);
            }
            for(int j=-4;j<=4;j++){
                int x=j*13,h=14+Math.Abs(j*9)%17;
                PSpringBox(x-6,22-h,13,h,0xb6d0ff);Disk(x,22-h,6,Ice);
                Line(x,22-h,x,10-h,White);Gem(x,10-h,2,Gold);
                for(int i=-1;i<=1;i++)Line(x+3*i,24-h,x+3*i,16,0x688ad5);
            }
            for(int j=0;j<5;j++) {
                int w=37+j*5;Line(-w,23+j*2,w,23+j*2,White);Line(-w,24+j*2,w,24+j*2,0x8a90dc);
            }
            for(int r=17;r<=23;r++)Arc(0,12,r,r,180,360,r==20?Gold:Ice);
            for(int s=-1;s<=1;s++) {
                PSpringBox(20*s-3,12,7,11,Ice);Line(20*s,12,20*s,22,Gold);
                for(int j=0;j<3;j++)Gem(s*(11+3*j),-4+4*j,2,open?Gold:Blue);
            }
            if(open) {
                int x=39-2*t,y=5-2*t;
                PSpringShape(White,x-5,y-6,x+2,y-4,x+5,y+3,x+1,y+6,x-5,y);
                Line(x+4,y+6,x+6+t%3,y+8+t%3,Amber);
                Disk(x,y,2,Cyan);Dot(x,y,Blue);
                foreach(int s in new[]{-1,1}){
                    int xx=s*12;
                    Disk(xx,19,3,White);Disk(xx,15,3,White);
                    Line(xx-1,15,xx-2,9,White);Line(xx+1,15,xx+2,9,White);
                    Dot(xx-s,15,Red);
                }
            }
        }
    }
}
