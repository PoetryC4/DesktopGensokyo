using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void CrossOrrery()
        {
            // A missing piece of the moon becomes two ears on its far side.
            for(int i=0;i<5;i++){
                int x=(i-2)*46,y=i==2?30:i%2==0?8:17;
                int t=i*8;
                Act(i,x,y-Bound(t,t+14,11),f<t?Think:f<t+13?i==2?Skill:Treasure:
                    f<37?Look:f<51?Shock:Hum,i<3?1:-1);
                if(f>=t && f<39)Ribbon21(x, y+9,0,-27,7,i%2==0?Gold:Ice);
            }
            Arc(0,-28,76,19,0,360,0x7466ad);Arc(0,-28,55,32,0,360,0x6290db);
            for(int j=0;j<15;j++)Dot(R(76*Cos(j*24)),-28+R(19*Sin(j*24)),Cream);
            if(f>14) {
                int t=(f-15)*6;
                Globe20(R(76*Cos(t)),-28+R(19*Sin(t)),7,0);
                for(int j=0;j<8;j++)Star(R(23*Cos(t+j*45)),-28+R(23*Sin(t+j*45)),2,Gold);
            }
            int w=f<8?2:Rail(2,(8,2),(17,16),(36,16),(41,3),(47,16));
            NOval(0,-28,w+1,17,Amber);NOval(0,-28,w,16,Cream);
            if(f is >=22 and <=39){Disk(12,-36,7,0x423366);ScWord(47,-32,true,Gold,2);}
            if(f>41){
                int y=GRun(42,48,-26,-33);
                NOval(-3,y-5,2,7,Pink);NOval(3,y-5,2,7,Pink);
                Disk(0,y+4,6,White);Dot(-2,y+3,Ruby);Dot(2,y+3,Ruby);
            }
            Blink21(0,-28,f-46,Pink);
        }
        void CrossLanterns()
        {
            for(int j=0;j<5;j++){
                int x=j*45-90,t=5*j;
                int u=x+(2-j)*Bound(9+t,29+t,5);
                int y=13-Bound(4+t,23+t,22)-Bound(37+t/2,58+t/2,9);
                Act(j,u,y,f<t?Look:f<15+t?j==2?Flourish:j==4?Skill:Trick:f<36?Wave:Hum,j<3?1:-1);
                if(j==4 && f<36)Spark21(u-11,y-1,Amber);
                int a=GRun(20,36+j*2,-76,x),b=Rail(24,(18,24),(27,-44),(38+j*2,-44),(51+j*2,27));
                if(j==0 || f>=27){
                    int c=Spectrum[j+1];
                    NOval(a,b,9,12,Plum);NOval(a,b,8,11,c);NOval(a,b,5,10,Cream);
                    for(int i=-1;i<=1;i+=2)NBox(a-5,b+10*i,11,2,Ruby);
                    Line(a,b+11,a,b+16,c);Disk(a,b,2,f<11?Gold:White);
                }
            }
            if(f>=9)for(int i=0;i<14;i++){
                int x=Rail(-45,(9,-45),(18,-71),(39,i*14-91));
                int v=GRun(10,33,12,-34)+R(17*Sin(f*11+i*46));
                LightBug(x+R(9*Cos(f*9+i*46)),v,1+i%2);
            }
            if(f is >=15 and <35)for(int j=0;j<3;j++)Arc(-30,-12,45+j*10,27+j*3,15*f+j*75,15*f+j*75+76,Mint);
            Blink21(-65,-26,f-23,Gold);
        }
        void CrossLightning()
        {
            // Lightning runs down the blade, along the shield and splits into chopsticks.
            Act(0,Rail(-89,(20,-89),(29,-31),(36,-31),(44,-81)),-9-Bound(21,38,12),
                f<18?Think:f<28?Dash:f<36?Skill:f<45?Dash:Shock,f is >=36 and <45?-1:1);
            Act(1,-50,27-Bound(9,20,12),f<9?Look:f<26?Grab:f<42?Shock:Hum);
            Act(2,0,-28-Bound(3,16,12),f<6?Think:f<21?Special:f<38?Look:Shock,-1);
            Act(3,46,23-Bound(22,35,14),f<17?Think:f<33?Treasure:f<42?Shock:Hum,-1);
            Act(4,90,0-Bound(38,49,15),f<32?Look:f<46?Grab:Hum,-1);
            if(f<33)NCloud(0,-50,7,Plum,Night);
            if(f is >=6 and <30)LTArc(1,-15,-37,GRun(6,15,-15,15),Cyan);
            Disk(-37,19,10,Velvet);Disk(-37,19,9,Red);PSpringShape(Cream,-44,22,-37,12,-30,22);
            if(f is >=15 and <=30)LTArc(-37,12,GRun(15,25,-37,10),GRun(15,25,12,-10),Ice);
            if(f is >=25 and <=36)ScKnife(-10,-4,25+f*12,20);
            if(f>=30){
                for(int j=-1;j<=1;j+=2){
                    int sx=GRun(30,41,0,78),sy=GRun(30,41,-2,4+j*3);
                    int v=GRun(30,45,20,37)-GRun(49,57,0,28);
                    int u=Rail(0,(30,0),(45,42+j*7),(49,46+j*3),(57,72+j*3));
                    Line(sx,sy,u,v,Navy);Line(sx+1,sy,u+1,v,Gold);
                }
            }
            MoonPlate20(46,42,14);DSCake(GRun(49,57,46,72),35-GRun(49,57,0,28));
            Blink21(-8,0,f-30,Ice);
        }
        void CrossAviary()
        {
            for(int j=0;j<5;j++){
                int k=j switch{0=>2,1=>0,2=>3,3=>1,_=>4};
                int start=7*k;
                int x=44*(j-2),y=(j%2==0?9:19)-Bound(start,15+start,15)-Bound(37+2*j,53+2*j,8);
                Act(j,x,y,f<start?Look:f<start+18?j==2?Hum:Skill:f<37?Wave:f<51?Shock:Hum,j<3?1:-1);
                if(j==0){
                    PSpringShape(Amber,x+6,y+6,x+22,y-1,x+22,y+12);NBox(x,y+5,14,3,Gold);
                    Arc(x+21,y+5,3,7,0,360,Cream);
                }
                if(j==1)for(int i=0;i<10;i++)NBox(x-18+i*4,y+5,3,9,i==(f/2)%10?Cyan:White);
                if(j==3)GStrings(x,y+8,true);
                if(j==4){Drum20(x,y+11,13,Red);Stick20(x-8,y+1,14,f%8<4?-48:28,Gold);}
            }
            for(int i=0;i<5;i++)Line(-96,-38+i*4,96,-38+i*4,0x8474aa);
            for(int j=0;j<13;j++){
                if(f<j*2)continue;
                int x=j*14-84,phase=j*3%5;
                int y=-38+4*phase-Bound(j*2,j*2+11,9);
                int release=36+Math.Abs(j-6)*2;
                if(f<release)Music20(x,y,Spectrum[j%7]);
                else {
                    int dir=j%2==0?1:-1;
                    NSparrow(x+dir*(f-release),y-9-R(12*Sin((f-release)*9+j*13)),dir);
                }
            }
            Blink21(83,19,f-34,Gold);
        }
        void CrossSilentFilm()
        {
            // Keep the projected silhouettes in the upper lane. The fourth actor's
            // head leaves her native cel and returns to the very same shoulders.
            for(int i=0;i<5;i++){
                int x=(i-2)*45,y=19-Bound(4*i,4*i+12,8);
                if(i==3 && f is >=19 and <54){
                    int u=Rail(45,(19,45),(24,54),(37,-58),(44,-58),(51,45));
                    int v=Rail(19,(19,19),(24,-23),(35,-30),(44,-18),(51,-22),(54,19));
                    GBorrowHead(i,x,y,u,v,f<39?-1:1);continue;
                }
                Act(i,x,y,f<9?Look:f<22?i==2?Skill:i==0?Trick:Hum:f<48?i%2==1?Special:Shock:Wave,i<3?1:-1);
            }
            for(int i=0;i<2;i++){
                int x=i==0?-45:90;
                Ribbon21(x,27,i==0?-69:66,-14,10,Gold);
                GStrings(x,29,i==0);
            }
            if(f<14)Music20(0,0,Ice);
            if(f>=9)Line(-6,-6,6,3,Red);
            if(f>=11){
                CrossFrame(0,-29,91,26,Cream);
                for(int j=0;j<4;j++){
                    int x=GRun(11+j*2,43+j*2,-81,82);
                    if(f<11+j*2||f>43+j*2)continue;
                    ScBat(x,-41+R(7*Sin(j*51+f*17)),j);
                }
                for(int i=-7;i<=7;i++)NBox(i*11,-54,5,2,Gold);
            }
            Blink21(45,7,f-53,Rose);
        }
        void CrossChalk()
        {
            int l=Rail(51,(34,51),(45,4),(49,4),(61,51));
            Act(0,-91,5-Bound(6,17,9),f<6?Think:f<28?Skill:f<47?Look:Shock);
            Act(1,-44,13-Bound(31,45,14),f<15?Wave:f<30?Think:f<50?Shock:Look);
            Act(2,0,24,f<18?Think:f<35?Treasure:f<53?Shock:Shiver);
            int leap=Bound(33,43,20)+Bound(43,55,21);
            Act(3,l,11-leap-GRun(33,40,0,26)+GRun(53,60,0,26),f<30?Look:f<46?Launch:f<56?Grab:Hum,f<48?-1:1);
            Act(4,91,9-Bound(24,39,13),f<22?Look:f<39?Trick:Hum,-1);
            NBox(-39,-54,79,26,NWood);NBox(-37,-52,75,22,0x24565d);
            ScDigit(-26,-41,4,3,White);ScDigit(-3,-41,5,3,White);
            Line(-18,-41,-11,-41,White);Line(-15,-45,-15,-37,White);
            Line(6,-43,14,-43,White);Line(6,-39,14,-39,White);
            if(f>9)ScDigit(25,-41,f<30?9:6,3,f<30?Cream:Pink);
            if(f<45)NBox(8,-31,9,3,White);
            NBox(-105,15,29,14,NWood);NBox(-104,16,27,12,Velvet);
            for(int j=-2;j<=2;j++){
                int x=-91+j*5;Line(x,16,x,27,Gold);
                for(int k=0;k<3;k++)Disk(x,(j+f/3)%3==0?18+3*k:20+3*k,1,Amber);
            }
            Phone20(78,15);
            if(f is >=20 and <43){
                NBox(-10,26,21,16,Cream);ScDigit(0,34,f<34?9:6,2,Ruby);
            }
            Blink21(25,-41,f-30,Pink);Blink21(11,-29,f-45,White);
            if(f>50)DNSweat(-42,-14);
        }
    }
}
