using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void CrossIceball()
        {
            // Time stops for everyone except the maid, including the sparkle trail.
            bool frozen=f is >=14 and <=26;
            int t=frozen?14:f;
            int u=Rail(-86,(6,-61),(33,-61),(42,-86),(55,-86),(61,-58));
            int v=Rail(83,(30,83),(37,55),(54,55),(62,77));
            Act(0,u,15-Bound(5,13,10)-Bound(45,56,14),t<6?Walk:t<14?Toss:t<29?Look:t<49?Shiver:t<57?Shock:Hum,cel:frozen?0:-1);
            Act(1,0,Rail(-32,(14,-32),(20,-11),(23,-11),(29,-32)),f<12?Think:f<21?Special:f<28?Grab:f<42?Look:Wave);
            Act(2,v,13-Bound(29,41,27),t<29?Think:t<36?Dash:t<47?Skill:Hum,-1,frozen?0:-1);
            int x=Rail(-70,(6,-47),(14,-9),(26,-9),(34,43),(39,43),(50,-86),(55,-86),(61,-58));
            int y=Rail(15,(6,15),(14,6),(20,6),(22,9),(26,9),(34,22),(39,-46),(50,-46),(54,-13),(61,-13))-Bound(7,14,5)-Bound(54,60,9);
            if(f>=10 && f<31)ScDial(0,8,26,frozen?0:f*18);
            if(f>=30 && f<=52){
                for(int i=-99;i<65;i+=8)NBox(i,-55,7,2,i%3==0?White:Cyan);
                for(int i=0;i<3;i++)PSpringStroke(Rose,57,i*12-16,62,i*12-21,67,i*12-16);
            }
            Disk(x,y,8,Blue);Disk(x,y,7,Cyan);Snowflake(x,y,6);
            Blink21(x,y,f-34,Mint);Blink21(x,y,f-54,Gold);
        }
        void CrossPostmark()
        {
            int a=Rail(-91,(12,-64),(44,-64),(54,-50)), b=Rail(86,(32,86),(41,60));
            Act(0,a,12-Bound(38,55,15),f<10?Walk:f<20?Toss:f<39?Look:f<50?Grab:Hum);
            Act(1,0,-22-Bound(15,31,12),f<12?Yawn:f<32?Skill:f<50?Shock:Nap,-1);
            Act(2,b,13-Bound(26,39,19),f<23?Nap:f<30?Shock:f<43?Toss:Yawn,-1);
            if(f is >=9 and <=48){
                int w=Rail(1,(9,1),(15,20),(40,20),(48,1));
                Gap(-22,25,w);Gap(56,-26,w);
            }
            if(f<17)Parcel(GRun(4,16,-78,-22),20-Bound(4,16,19),Ruby);
            else if(f<30)Parcel(56,GRun(17,29,-24,17),Ruby);
            NOval(b-10,25,17,6,Plum);NOval(b-10,24,16,5,Pink);
            if(f>=30)CrossBook(f<39?56:Rail(-22,(39,-22),(54,-38)),f<39?GRun(30,38,17,-25):21-Bound(39,54,19),Ruby);
            for(int j=0;j<4;j++){
                int age=f-37-3*j;
                if(age>=0)Arc(-22-age*2,24-age,3+j,3+j,0,360,Ice);
            }
            Blink21(-38,20,f-53,Gold);
        }
        void CrossStitch()
        {
            int x=Rail(-60,(12,-27),(20,26),(28,-25),(36,18),(42,31),(54,93),(63,66));
            int y=Rail(9,(12,18),(20,-5),(28,21),(36,-9),(45,-32),(54,-12),(63,-31));
            int a=Rail(-90,(12,-68),(39,-68),(57,-34),(63,-39));
            int b=Rail(85,(10,70),(40,70),(53,17),(60,14));
            Act(0,a,11-Bound(40,58,18),f<10?Walk:f<40?Skill:f<58?Dash:Shock);
            Act(1,b,12-Bound(15,33,10),f<11?Think:f<39?Flourish:f<54?Dash:Look,-1);
            Act(2,x,y-13,f<7?Grab:f<40?Cruise:f<55?Dash:Wave,f is >=20 and <28 or >=55?-1:1);
            if(f<42){
                LTWeb(0,12,29,0);
                Ribbon21(a+11,19,x,y,5,Gold);Ribbon21(b-10,20,0,25,3,Ice);
                for(int i=0;i<Math.Min(f,36);i++){
                    int t=i*10;
                    Dot(R(21*Sin(2*t)),12+R(14*Cos(t)),Pink);
                }
                Line(x-14,y,x+13,y,White);Arc(x-10,y,3,2,0,360,Gold);
            }else Ribbon21(a+10,17,x,y,11,Gold);
            if(f>=35)Wings21(f<42?0:x+12,f<42?12:y-4,Pink);
            Blink21(0,12,f-39,Rose);
        }
        void CrossRoast()
        {
            int left=Rail(-89,(16,-89),(32,-44),(50,-55)),right=Rail(88,(11,58));
            Act(0,left,11-Bound(20,33,17),f<16?Look:f<29?Dash:f<43?Snow:Hum);
            Act(1,0,-29-Bound(13,28,20),f<12?Look:f<26?Skill:f<43?Shock:Hum);
            Act(2,right,11-Bound(4,15,16),f<6?Walk:f<16?Toss:f<40?Think:Grab,-1);
            if(f is >=12 and <36)Spark21(0,19+f%3,Amber);
            if(f>=18){
                int u=GRun(18,32,-75,0);
                NOval(u,23,17,15,Blue);NOval(u,22,16,14,Ice);
                if(f>=30){
                    int y=GRun(30,36,-9,3);
                    Disk(0,y,11,White);NBox(-9,y-10,19,3,Ruby);NBox(-5,y-16,12,6,Red);
                    Disk(-4,y,1,Navy);Disk(4,y,1,Navy);Line(0,y+2,5,y+3,Amber);
                    NSteam(0,y-15,12,White);
                }
            }
            int px=Rail(74,(6,54),(16,0),(43,0),(53,42)),py=18-Bound(6,16,22)-Bound(43,53,23);
            NOval(px,py,11,6,Ruby);NOval(px,py-1,9,4,f<40?Purple:Gold);
            if(f>=43)NSteam(px,py-4,10,Cream);
            Blink21(0,19,f-42,Gold);
        }
        void CrossHiccup()
        {
            int a=Rail(-82,(19,-82),(30,-45),(48,-45),(55,-76));
            Act(0,a,8-Bound(45,56,29),f<20?Look:f<37?Grab:f<46?Think:f<58?Shock:Yawn);
            Act(1,0,14-Bound(13,26,20),f<13?Look:f<27?Skill:f<44?Think:Shock);
            Act(2,74,5-Bound(5,16,12),f<5?Think:f<19?Hum:f<43?Look:Shiver,-1);
            NMoon(82,-43,13);
            if(f<38){
                GEcho(61,-3,-1,Ice,f-4);GEcho(-12,-2,-1,Mint,f-17);
                for(int i=0;i<5;i++)if(f>=5+i*2 && f<26+i*2)
                    Music20(Rail(62,(5+i*2,62),(16+i*2,3),(26+i*2,-33)),3-Bound(5+i*2,26+i*2,21),Spectrum[i]);
                Disk(a+11,10,Bound(21,38,11),Velvet);
            }
            if(f>=45)for(int j=0;j<9;j++){
                int age=f-45-j/2;
                if(age>=0)Music20(-42+age*(3+j)/2,6-R(2*age+14*Sin(age*10+j*31)),Spectrum[j%7]);
            }
            Blink21(-40,-4,f-45,Pink);
        }
        void CrossChange()
        {
            int x=Rail(-69,(7,-69),(23,63),(30,63),(53,-72),(62,-42));
            int r=Rail(4,(25,4),(48,17),(56,17),(61,4));
            int u=Rail(-83,(8,-83),(23,10),(31,10),(51,-96),(57,-96),(63,-59));
            Act(0,u,10-Bound(33,49,19),f<8?Look:f<23?Dash:f<32?Shock:f<51?Dash:Grab,f is >=31 and <56?-1:1);
            Act(1,-23,-41-Bound(28,42,8),f<16?Skill:f<40?Look:f<54?Shock:Hum);
            Act(2,83,8-Bound(20,32,14),f<20?Think:f<31?Wave:f<54?Shock:Look,-1);
            LTRods(-24,-24,f<26?25:-25);
            GoldCoin(x,31-r,r);Arc(x,31-r,r-2,r-2,f*29,f*29+68,Cream);
            if(f>30 && f<53)for(int j=0;j<3;j++)Line(x+r+3,18+j*5,x+r+9+j*3,18+j*5,Gold);
            if(f is >=21 and <=30)ScWord(65,-16,true,Gold,2);
            Blink21(-68,18,f-52,Gold);
        }
        void CrossShutter()
        {
            int a=Rail(-57,(12,-57),(24,-96),(41,-96),(53,-48)),b=Rail(59,(14,59),(29,0),(35,0),(43,46),(55,48));
            Act(0,a,8-Bound(11,32,32),f<12?Wave:f<25?Launch:f<41?Look:f<55?Walk:Hum);
            Act(1,0,Rail(14,(27,14),(33,32),(42,32),(50,-23)),f<26?Skill:f<44?Shock:f<54?Look:Hum);
            Act(2,b,Rail(8,(13,8),(24,-29),(47,-29),(55,8)),f<13?Wave:f<26?Cruise:f<48?Trick:Hum,-1);
            if(f<40)CrossFrame(0,1,73,36,f<14?Cream:Cyan);
            if(f<40)CrossLens(0,24+Bound(27,40,16));
            Blink21(0,23,f-28,White);
            if(f>=46){
                int y=GRun(46,55,46,20);
                NBox(-24,y-13,49,30,Cream);NBox(-22,y-11,45,23,Navy);
                for(int i=-1;i<=1;i++){
                    int x=14*i;
                    Disk(x,y+3,5,i<0?Ruby:i>0?Mint:Red);Disk(x,y-3,6,i<0?Gold:i>0?0x96cda6:Velvet);
                    NBox(x-4,y-3,9,6,0xffddc4);Dot(x-2,y,Navy);Dot(x+2,y,Navy);
                    if(i==1)NBox(x-7,y-5,15,2,Velvet);
                }
                NightHeart(17,y+14,2,Rose);
            }
        }
        void CrossBottle()
        {
            int l=Rail(-91,(14,-64)),b=Rail(-22,(17,5),(33,5),(52,-19));
            Act(0,l,8-Bound(33,49,21),f<14?Walk:f<28?Skill:f<44?Shock:Grab);
            Act(1,b,-16-Bound(23,37,27),f<11?Grab:f<23?Toss:f<41?Shiver:Hum);
            Act(2,71,12-Bound(18,36,35),f<15?Look:f<29?Launch:f<43?Skill:Wave,-1);
            int bx=-42;
            NBox(bx-14,15,29,26,Blue);NBox(bx-12,16,25,23,f<44?Navy:Cyan);NBox(bx-6,6,13,10,Ice);
            NBox(bx-4,6,9,11,Navy);NBox(bx-11,18,2,11,White);
            if(f<8 || f>=52)NBox(bx-7,4,15,5,NWood);
            for(int j=0;j<99;j++){
                int x=-29+j,y=32-R(4*Sin(7*j+f*28))-Bound(20,45,25)*Math.Max(0,65-Math.Abs(j-(90-f)))/65;
                if(f>=10+j/5 && f<51-j/8)Line(x,y,x,y+3,j%4==0?Ice:Cyan);
            }
            int x0=Rail(0,(17,0),(26,42),(41,bx),(52,bx)),y0=Rail(-4,(10,-4),(20,24),(27,24),(41,3),(51,27))-Bound(27,41,37);
            PSpringShape(White,x0-9,y0,x0+10,y0,x0+6,y0+5,x0-5,y0+5);
            PSpringShape(Rose,x0,y0-8,x0,y0,x0+7,y0);
            Blink21(bx,7,f-49,Ice);
        }
    }
}
