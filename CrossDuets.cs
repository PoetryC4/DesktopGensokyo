using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void CrossTill()
        {
            int d=Rail(81,(14,42),(34,42),(46,64),(55,49));
            Act(0,-d,6-Bound(31,43,28),f<14?Walk:f<25?Toss:f<40?Shock:Grab);
            Act(1,d,6-Bound(16,29,12),f<14?Walk:f<29?Treasure:f<45?Toss:Hum,-1);
            if(f<24)GoldCoin(GRun(10,24,-34,34),9-Bound(10,24,34),5);
            DNTable(0,37,65);NBox(-48,14,33,19,Velvet);NBox(-47,16,31,15,NWood);
            for(int j=-44;j<=-20;j+=6)NBox(j,18,3,12,Gold);
            for(int j=0;j<5;j++){
                int t=18+j*5;
                if(f<t)continue;
                int x=GRun(t,t+14,33,-44+6*j);
                int y=GRun(t,t+14,14,12-3*j)-Bound(t,t+14,31+j*4);
                DNDango(x,y);
            }
            int h=Bound(39,58,9)+Bound(51,63,8);
            if(f>=42){Line(-50,-10-h,-14,-12+h/2,Gold);Line(-50,-9-h,-14,-11+h/2,Ruby);}
            if(f>=50)DNSweat(-70,-14);
        }
        void CrossLostStar()
        {
            int x=Rail(-68,(12,20),(19,59),(28,59),(43,-62),(55,-38));
            int b=Rail(73,(18,-32),(31,-32),(45,65),(54,38));
            int y=10-Bound(2,24,45)-Bound(28,47,47);
            Act(0,x,y,f<19?Dash:f<28?Think:f<43?Dash:f<54?Look:Shock,f is >=19 and <=43?-1:1);
            Act(1,b,15,f<18?Walk:f<31?Trick:f<46?Walk:Skill,x>b?1:-1);
            int tip=x+(b>x?4:-4);
            LTRods(b,26,b>x?-20:20);
            for(int j=1;j<=6;j++){
                int u=b+(tip-b)*j/7,v=25+(y-41)*j/7;
                Dot(u,v,j%2==0?Cream:Gold);
            }
            ScStar(tip,y-16,f<45?3:6,Gold);Blink21(tip,y-16,f-50,Gold);
        }
        void CrossYawn()
        {
            int d=Rail(78,(12,49),(30,49),(40,65),(56,34));
            Act(0,-d,10-Bound(32,43,19),f<14?Yawn:f<29?Think:f<42?Shock:Nap);
            Act(1,d,10-Bound(12,26,15),f<15?Look:f<27?Skill:f<47?Yawn:Nap,-1);
            if(f is >=4 and <42){
                int x=Rail(-56,(5,-56),(20,35),(24,35),(39,-46));
                int r=GRun(4,33,3,14);
                NCloud(x,-26-Bound(5,20,14)-Bound(24,39,16),r,White,Ice);
                GEcho(28,-8,-1,Mint,f-21);
            }
            if(f>=41)for(int j=0;j<4;j++){
                int v=-18-(f*2+j*10)%34,u=(j%2==0?d:-d)+j*4-6;
                PSpringStroke(Ice,u-3,v,u+3,v,u-3,v+6,u+3,v+6);
            }
        }
        void CrossSheep()
        {
            int d=Rail(83,(16,54),(53,54),(60,39));
            Act(0,-d,8,f<15?Walk:f<32?Think:f<48?Yawn:Nap);
            Act(1,d,9-Bound(19,37,15),f<10?Look:f<34?Trick:f<50?Hum:Nap,-1);
            for(int i=-1;i<=1;i+=2){
                PSpringShape(Ruby,0,25,i*41,21,i*41,38,0,42);
                PSpringShape(Cream,0,23,i*38,17,i*38,35,0,40);
                for(int j=0;j<3;j++)Line(i*5,26+4*j,i*29,22+4*j,NWood);
            }
            for(int j=0;j<5;j++){
                int t=6+j*9;if(f<t||f>t+22)continue;
                int x=GRun(t,t+22,39,-41),y=17-Bound(t,t+22,39+j*4);
                for(int i=-1;i<=1;i+=2)NBox(x+i*4,y+3,2,6,Velvet);
                NCloud(x,y,5,White,Pink);Disk(x-7,y-2,5,Navy);Dot(x-9,y-3,Cream);
                ScDigit(x,y-17,j+1,1,Gold);
            }
        }
        void CrossYarn()
        {
            int a=Rail(-82,(8,-82),(17,-27),(33,-27),(49,-74),(61,-35));
            int b=Rail(83,(20,83),(29,54),(42,54),(52,75));
            Act(0,a,7-Bound(6,20,32)-Bound(39,54,21),f<7?Look:f<18?Launch:f<35?Grab:f<51?Dash:Hum,f is >=33 and <=50?-1:1);
            Act(1,b,10-Bound(31,43,9),f<18?Look:f<33?Walk:f<50?Skill:Shock,-1);
            int x=Rail(0,(19,0),(36,37),(49,-46),(61,18)),y=Rail(-34,(17,-34),(33,24),(59,24))-Bound(35,49,18);
            int r=GRun(18,34,11,18);
            Ribbon21(a+11,10,x,y,9,Pink);
            if(f>=26)Ribbon21(b-9,14,x,y,6,Cream);
            if(f<21)NMoon(x,y,r);
            else {
                Disk(x,y,r,Plum);Disk(x,y,r-1,Pink);
                for(int i=0;i<7;i++){
                    int t=i*13+f*8;
                    Line(x+R((r-1)*Cos(t)),y+R((r-1)*Sin(t)),x+R((r-1)*Cos(t+123)),y+R((r-1)*Sin(t+123)),i%2==0?Cream:Rose);
                }
            }
            Blink21(x,y,f-23,Cream);
        }
        void CrossCake()
        {
            int d=Rail(84,(17,52),(33,52),(45,71),(56,48));
            Act(0,-d,12-Bound(31,49,14),f<18?Walk:f<34?Grab:f<49?Launch:Hum);
            Act(1,d,9-Bound(8,24,36),f<10?Think:f<21?Launch:f<34?Shock:Shiver,-1);
            int x=GRun(8,22,d-12,-9);
            LTParasol(x,-23,Bound(20,35,16));
            int plate=GRun(15,42,-d+14,-15);
            MoonPlate20(plate,30,21);
            for(int i=0;i<19;i++){
                int age=f-20-(i*7%14);if(age<0)continue;
                int u=x+R(23*Sin(i*53+age*7)),v=age*2-19;
                if(v<47)PSpringBloom(u,v,i%2==0?Pink:Rose);
            }
            for(int i=0;i<3;i++){
                int t=26+5*i;if(f<t)continue;
                int y=GRun(t,t+14,-17,25-i*8);
                NOval(-15,y,10,5,Plum);NOval(-15,y,9,4,Pink);
                ScLeaf(-14,y+1,NLeaf);
            }
            if(f>46)NightHeart(-42,-18,5,Rose);
        }
        void CrossDoors()
        {
            int x=Rail(-83,(9,-83),(24,-47),(43,-47),(54,-82));
            if(f<32){
                Act(0,x,5+GRun(19,31,0,32),f<10?Think:f<20?Walk:Fall,hide:f>=27);
                Act(1,-x,5,f<10?Look:f<25?Dash:Shock,-1,hide:f>=24);
            }else{
                Act(0,-x,5,f<44?Shock:f<55?Walk:Hum,f<55?1:-1);
                Act(1,x,5+GRun(32,40,31,0),f<42?Launch:f<52?Shock:Wave,f<51?-1:1);
            }
            int w=Rail(1,(6,1),(17,22),(45,22),(58,1));
            Gap(-46,26,w);
            NBox(12,-34,27,74,NWood);NBox(14,-32,23,70,Cream);
            for(int j=-3;j<=3;j++)Line(14,j*10,36,j*10,Amber);
            NOval(26,5,w/2+1,w+2,Cyan);NOval(26,5,w/2,w,Velvet);
            if(f is >=24 and <36){
                Ribbon21(-46,28,26,5,25,Lilac);
                Star(GRun(24,34,26,-46),GRun(24,34,5,28)+Bound(24,34,24),5,Mint);
            }
            Blink21(40,4,f-32,Ice);Blink21(-46,26,f-36,Pink);
        }
        void CrossEmber()
        {
            int d=Rail(83,(16,54),(43,54),(55,37));
            Act(0,-d,9-Bound(16,29,14),f<14?Walk:f<28?Skill:f<42?Look:Hum);
            Act(1,d,9-Bound(29,41,12),f<11?Shiver:f<26?Grab:f<38?Shock:f<50?Toss:Hum,-1);
            int x=GRun(14,27,-36,33),y=10-Bound(14,27,26);
            if(f<32)Spark21(x,y,Amber);
            int u=d-20;
            Mask20(u,11,f<29?2:f<36?1:3);
            if(f is >=29 and <42)for(int j=0;j<7;j++)Dot(u+R(12*Cos(j*54+f*9)),11+R(13*Sin(j*54+f*9)),Gold);
            if(f>=40){
                int a=GRun(40,55,32,-23),v=12-Bound(40,55,38);
                Star(a,v,4,Amber);Star(a,v,2,Cream);
            }
            if(f>51)NightHeart(0,-17,6,Pink);
            Blink21(32,10,f-30,Gold);
        }
    }
}
