// Crimson sandstone, warm windows and blue-black slate. The minute hand,
// weather vane, bat silhouettes and the reflection in the mist have independent cycles.
static partial class StageArt
{
    sealed partial class Ink
    {
        public void PlaceScarlet()
        {
            const int ink=0x23172e, shade=0x522448, stone=0xa53d55, light=0xe76b67,
                ledge=0xffad78, tile=0x44345e, slate=0x785782, core=0xfff0a4;
            int tick=f%16, phase=tick*360/16;
            bool company=f>=16;
            void Wall(int x,int y,int w,int h)
            {
                NBox(x-w,y,w*2+1,h,ink); NBox(x-w+1,y+1,w*2-1,h-2,stone);
                NBox(x-w+1,y+1,w/2,h-2,shade); NBox(x+w-2,y+1,2,h-2,light);
                for(int v=3;v<h-1;v+=3)for(int u=-w+2+(v%2)*2;u<w-2;u+=5)
                    if((x+u+v)%3!=0)Line(x+u,y+v,x+u+1,y+v,(u+v)%2==0?0xc5525b:0x87304d);
            }
            void Rail(int x,int y,int w)
            {
                NBox(x-w,y,2*w+1,3,ink); Line(x-w+1,y+1,x+w-1,y+1,light);
                Line(x,y+1,x+w-2,y+1,ledge);
            }
            void Pane(int x,int y,int h)
            {
                NBox(x-2,y,5,h+1,shade);NBox(x-1,y-1,3,h+1,ink);
                int c=company || (x+tick+64)%13<8 ? core : 0xf7944b;
                Line(x,y,x,y+h-2,c); Dot(x,y+1,White);Dot(x,y+3,stone);
                Line(x-2,y+h,x+2,y+h,light);
            }
            void Spire(int x,int y,int w,int h)
            {
                for(int v=0;v<h;v++)
                {
                    double k=v/(double)h;
                    int a=R(w*(.2*k+.8*k*k));
                    Line(x-a-1,y+v,x+a+1,y+v,ink);
                    if(a<1)continue;
                    Line(x-a,y+v,x+a,y+v,tile);
                    Line(x,y+v,x+a,y+v,v%4==2?0x533966:slate);
                    if(v%4!=2)Dot(x+a,y+v,0xc7819b);
                }
                Rail(x,y+h,w+1); Line(x,y-5,x,y,ink);Dot(x,y-4,Gold);
                Line(x-1,y-3,x+1,y-3,ledge);
            }
            // A blood moon behind the western roof.
            Disk(-29,-21,19,0xd35065);Disk(-29,-21,18,0xff8a72);
            Disk(-29,-21,16,0xffb580);
            for(int i=0;i<8;i++) {
                int x=-29+R(12*Sin(i*121)), y=-21+R(9*Cos(i*126));
                Disk(x,y,1+i%3,0xff9974);
            }
            Arc(-29,-21,17,17,183,299,0xffdf95);
            for(int i=0;i<12;i++){
                int x=(i*37)%113-55,y=-14-(i*11)%24;
                if(x<-47 || x>7)Star(x,y,(i+tick)%9==0?2:0,0xffabc7);
            }
            // Ground island and cypresses.
            NOval(0,33,61,7,ink);NOval(0,33,59,5,0x603152);
            for(int s=-1;s<=1;s+=2)
            for(int j=0;j<4;j++){
                int x=s*(50+j*4), h=31-(j%2)*11-j*3;
                for(int v=0;v<h;v++) {
                    int w=(v+v%4)/6;
                    Line(x-w,31-h+v,x+w,31-h+v,ink);
                    if(w>=1)Line(x,31-h+v,x+w-1,31-h+v,v%5==0?0x654066:0x402644);
                }
            }
            for(int s=-1;s<=1;s+=2){
                int mid=26*s;
                Wall(mid,4,20,27);
                for(int j=0;j<12;j++){
                    int w=13+j/2;
                    Line(mid-w-1,j-7,mid+w+1,j-7,ink);
                    Line(mid-w+1,j-7,mid+w-1,j-7,j%3==1?tile:slate);
                }
                Rail(mid,4,21); Rail(mid,17,20);Rail(mid,28,21);
                for(int i=0;i<5;i++) {
                    int x=(14+6*i)*s;
                    Pane(x,9,6);Pane(x,21,6);
                    if(i%2==0) {Wall(x,-4,3,8);Spire(x,-9,3,5);Dot(x,0,core);Dot(x,1,Gold);}
                }
                int u=s*45;
                Wall(u,-5,8,37);Rail(u,8,9);Rail(u,23,9);
                foreach(int i in new[]{-3,3}){Pane(u+i,-1,7);Pane(u+i,13,7);}
                Spire(u,-26,9,21);
                Wall(15*s,-10,5,40);Spire(15*s,-26,6,16);
                Pane(15*s,-6,8);Rail(15*s,4,5);Pane(15*s,10,8);
            }
            // Clock tower, lanterns and the front door.
            Wall(0,-12,12,45);Spire(0,-37,14,25);
            for(int j=0;j<11;j++) {
                int y=-39+R(1.3*Sin(j*23+phase));
                Line(1+j,y,1+j,y+3-j/5,j<6?Red:Ruby);
                Dot(1+j,y,light);
            }
            Rail(0,9,13);
            Disk(0,-2,10,ink);Disk(0,-2,9,ledge);Disk(0,-2,8,0x622038);
            Disk(0,-2,7,company?Cream:0xffd57c);
            for(int a=0;a<360;a+=30)Dot(R(6*Cos(a)),-2+R(6*Sin(a)),Ruby);
            int hand=company?phase-90:-90+tick*3;
            Line(0,-2,R(5*Cos(hand)),-2+R(5*Sin(hand)),shade);
            Line(0,-2,-3,-4,ink); Dot(0,-2,Red);
            Disk(0,23,8,ink);NBox(-8,23,17,10,ink);
            Disk(0,23,6,ledge);NBox(-6,23,13,10,ledge);
            Disk(0,23,5,shade);NBox(-5,23,11,10,shade);
            if(company){Disk(0,23,4,core);NBox(-4,23,9,10,core);}
            for(int s=-1;s<=1;s+=2){
                Pane(9*s,17,7);
                int x=s*(company?5:2);
                NBox(x-1,23,3,10,stone);Line(x,24,x,31,Ruby);Dot(x,27,Gold);
                for(int j=0;j<10;j++){
                    int u=s*(16+j*4), y=27+j%2;
                    Line(u,y,u,34,ink);Dot(u,y,ledge);
                    Line(u,30,u+s*4,30,ink);
                    Disk(u,34,j%3+1,shade);Dot(u,33,j%2==0?Rose:Red);
                }
                Wall(s*14,25,2,10);Disk(14*s,23,2,ink);Disk(s*14,23,1,core);
            }
            for(int i=0;i<4;i++)Rail(0,32+i*2,8+i*2);
            // Wisps stay below the windows.
            for(int i=0;i<24;i++) {
                int x=i*9%110-55+R(4*Sin(phase+i*31)),y=35+i*7%9;
                if(Math.Abs(x)>14) Line(x-5,y,x+4,y,i%3==1?0xfa6994:0xb54973);
            }
            if(company){
                // A ring of light travels around the clock as the bells chime.
                for(int a=0;a<360;a+=45){
                    int k=a+phase;
                    Star(R(11*Cos(k)),-2+R(11*Sin(k)),(tick+a/45)%4==0?2:1,Gold);
                }
                for(int s=-1;s<=1;s+=2)for(int j=0;j<10;j++){
                    int n=(tick+j*7)%16;
                    int x=s*(13+j*5)+R(2*Sin(n*24));
                    Star(x,32-n*2,(n+j)%6==0?2:0,Gold);
                }
            }
            for(int i=0;i<(company?10:3);i++){
                int a=phase+(i*137), x=(i%2==0?-1:1)*(31+R(23*Sin(a))),
                    y=-23+R((company?15:9)*Cos(a*2+i*43));
                int wing=(tick+i)%4<2?1:-2;
                for(int s=-1;s<=1;s+=2){
                    Line(x,y,x+2*s,y+wing,ink); Dot(x+3*s,y+wing-1,ink);
                    Dot(x+s,y+1+wing/2,ink);
                }
                Dot(x,y+1,ink);
            }
        }
    }
}
