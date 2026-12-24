using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void CrossGarland()
        {
            // Send one bloom down the line, add a petal at each stop.
            int[] lanes=[-97,16,78,-59,-21,42];
            int[] cues=[9,33,49,0,17,25];
            for(int i=0;i<6;i++){
                int t=cues[i],x=lanes[i],y=i is 3 or 4 or 5?-14:21;
                int bow=Bound(t,t+14,i==2?4:9);
                Act(i,x,y-bow,i==3 && f<4?Grab:f<t?Look:f<t+12?i switch{0=>Wave,1=>Toss,2=>Shock,3=>Skill,4=>Treasure,_=>Flourish}:i is 0 or 2?Hum:Wave,i==2||i==5?-1:1);
            }
            int h=GRun(0,9,33,-48);
            foreach(int side in new[]{-1,1}){
                int x=side*109;NBox(x-2,h,5,43-h,NWood);NBox(x-1,h,2,43-h,Gold);
            }
            Ribbon21(-109,h,109,h,6,Gold);
            for(int j=-5;j<=5;j++){
                if(f<10+j+5)continue;
                int y=h+6-j*j/4;
                if(j%2==0)Strip20(j*18,y+5,White);
                else PSpringBloom(j*18,y+2,Pink);
            }
            int bx=Rail(-84,(10,-84),(18,-21),(27,42),(36,16),(49,78));
            int by=Rail(31,(10,31),(18,3),(27,3),(36,29),(49,0))-Bound(35,49,29);
            if(f>=9){
                int r=GRun(19,44,5,15);
                Arc(bx,by,r,5,0,360,NLeaf);
                for(int i=0;i<Math.Min(9,(f-7)/3);i++)
                    PSpringBloom(bx+R(r*Cos(i*40)),by+R(5*Sin(i*40)),i%2==0?Pink:Cream);
            }
            if(f is >=16 and <32)LTTower(-21,4);
            Blink21(78,0,f-49,Gold);
            if(f>=53)for(int j=-2;j<=2;j++)NightHeart(72+j*13,-13-(f+j*3)%13,3,Pink);
        }
        void CrossRegatta()
        {
            int finish=67;
            for(int i=0;i<6;i++){
                int x=i*38-95,y=-14-Bound(4+i*5,17+i*5,13);
                Pose lead=i switch{0=>Special,1=>Wave,2=>Launch,3=>Trick,4=>Skill,_=>Toss};
                Act(i,x,y,f<5*i?Look:f<16+5*i?lead:f<39?Look:f<51?Shock:Hum,i<3?1:-1);
                if(i==1 && f<20){Line(x+9,y+16,x+18,y-16,NWood);NBox(x+18,y-16,12,8,f<9?Red:Mint);}
                if(i==4)CrossLens(x,y+11);
            }
            LTWaves(45);
            for(int j=0;j<2;j++)for(int i=-21;i<21;i++)
                if((i+f/2)%4!=0)NBox(i*5,10+24*j,3,1,j==0?Pink:Ice);
            int u=GRun(9,46,-89,68),v=GRun(13,41,-84,87);
            int jump=Bound(10,21,13)+Bound(22,33,16)+Bound(34,46,14);
            ScFrog(u,25-jump);
            if(f>16)LTUfo(GRun(19,38,-98,92),44-Bound(22,35,8));
            int leaf=GRun(0,16,89,-70);
            if(f>16)leaf=v;
            NLeafBoat(leaf,33+R(2*Sin(23*f)),14);
            for(int i=0;i<8;i++)NBox(finish,i*6+3,4,6,i%2==0?White:Velvet);
            Blink21(finish,34,f-37,White);
            if(f>=46){
                NBox(-24,8,49,32,Cream);NBox(-22,10,45,24,Blue);
                NLeafBoat(0,28,15);ScCrown(0,19);
                for(int j=0;j<3;j++)Star(-29-j*6,18+j*6,2,Gold);
            }
        }
        void CrossAirshow()
        {
            int[] xs=[-46,-93,-50,-5,45,93];
            int[] ys=[-39,22,29,38,37,15];
            // The lead draws five continuous, constant-speed strokes. The
            // guide covers the left wing while the needle pays out the thread.
            int[] px=[0,54,-51,51,-54,0],py=[-48,4,-29,-29,4,-48];
            (int x,int y) Pen(int t)
            {
                t=Math.Clamp(t,0,35);
                int k=Math.Min(4,t/7),step=t-7*k;
                return (px[k]+(px[k+1]-px[k])*step/7,py[k]+(py[k+1]-py[k])*step/7);
            }
            int trace=Math.Clamp(f-12,0,35);
            for(int i=0;i<6;i++){
                int x=xs[i],y=ys[i];
                if(i==0){
                    var p=Pen(trace);
                    x=Rail(-52,(5,-52),(12,0),(47,0),(56,-83))+p.x;
                    y=p.y-1;
                    Act(i,x,y,f<5?Grab:f<56?Dash:Wave,trace is >=7 and <14 or >=21 and <28 || f>=47?-1:1);
                }else if(i==2){
                    x=Rail(-50,(3,-50),(12,-87),(21,-74),(34,-93),(43,-79),(53,-50));
                    y=Rail(28,(3,28),(12,-26),(21,-42),(34,-20),(43,-25),(53,28));
                    Act(i,x,y,f<4?Look:f<43?Cruise:Hum,f is >=3 and <12 or >=21 and <34?-1:1);
                }else{
                    int t=i==1?0:i==3?5:i==4?16:45;
                    Act(i,x,y-Bound(t,t+13,10),f<t?Look:f<t+14?i==1?Special:i==3?Trick:Skill:f<48?Think:Hum,i>3?-1:1);
                }
            }
            ScDial(-95,38,11,Math.Min(47,f)*24);
            if(f<20){NBox(-11,43,13,13,Navy);Disk(-5,49,4,f<9?Red:Mint);}
            for(int j=0;j<trace;j++){
                var a=Pen(j);var b=Pen(j+1);
                int c=f>=47+(34-j)/3?White:Spectrum[j/7];
                Line(a.x,a.y,b.x,b.y,c);if(j%7==0)Star(a.x,a.y,4,c);
            }
            if(f>=15 && f<=47){
                var end=Pen(trace);Ribbon21(35,42,end.x,end.y,15,Gold);
            }
            Blink21(0,-18,f-56,White);
        }
        void CrossMilkyWay()
        {
            // The train advances as one rigid formation. A bell, the sleepers
            // and the wheel cranks run on the same discrete beat counter.
            int dx=Rail(-6,(15,-6),(53,6)),lift=Rail(0,(15,0),(29,-16),(44,-16),(56,0));
            int front=94+dx;
            int y=22+lift;
            for(int i=0;i<6;i++){
                int lane=i switch{0=>5,1=>1,2=>3,3=>4,4=>2,_=>0};
                int x=dx+lane*37-93;
                int t=i switch{0=>0,1=>28,2=>12,3=>5,4=>18,_=>32};
                int hop=Bound(t,t+14,10);
                Act(i,x,y-16-hop,f<t?Look:f<t+13?i==3?Skill:i==0?Snow:i==1?Flourish:Wave:f<54?Hum:Wave,1);
            }
            for(int j=0;j<3;j++){
                int t=f*3+120*j;
                int x=R(86*Cos(t)),v=-49+R(10*Sin(t));
                Globe20(x,v,7,j);
                for(int d=1;d<=4;d++)Dot(R(86*Cos(t-d*6)),-49+R(10*Sin(t-d*6)),Cream);
            }
            for(int k=0;k<22;k++){
                int x=107-(k*10+Math.Max(0,f-13)*3)%218;
                if(f*15<110-x)continue;
                NBox(x,y+19,7,3,Navy);Line(x,y+18,x+9,y+18,Ice);
                if(f is >=20 and <=48 && k%3==0)LTArc(x,y+23,x-8,y+34,Cyan);
            }
            for(int j=0;j<6;j++){
                int x=dx+j*37-93;
                NBox(x-18,y,37,13,Velvet);NBox(x-16,y+1,32,9,j==5?Ruby:Night);
                NBox(x-16,y+8,32,2,Gold);Star(x,y+5,3,Spectrum[j]);
                foreach(int d in new[]{-9,9}){
                    Disk(x+d,y+13,5,Velvet);Disk(x+d,y+13,4,0x976658);
                    Line(x+d,y+13,x+d+R(4*Cos(42*f)),y+13+R(4*Sin(42*f)),Cream);
                }
            }
            NBox(front+8,y-8,8,12,Navy);NBox(front+6,y-9,12,4,Ruby);Disk(front+14,y+4,4,Gold);
            if(f>5)Spark21(front+12,y-10,Red);
            if(f is >=10 and <=26){NOval(dx+15,y,6,4,Gold);Disk(dx+15,y+5,2,Cream);Music20(dx+28,y-27,Gold);}
            if(f>24)for(int j=0;j<12;j++)PSpringBloom((f*4+j*19)%218-109,y+35+R(7*Sin(f*15+j*32)),j%2==0?Pink:Cream);
        }
    }
}
