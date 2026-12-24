using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void Lotus(Chase play)
        {
            switch(play.Key)
            {
                case "duet44x45": LTStomp(); break;
                case "duet46x47": LTCradle(); break;
                case "duet39x47": LTTrial(); break;
                case "duet48x49": LTCheers(); break;
                case "duet22x48": LTBitter(); break;
                case "duet22x49": LTWrestle(); break;
                case "duet50x53": LTGuess(); break;
                case "duet48x50": LTMind(); break;
                case "duet50x51": LTCup(); break;
                case "duet51x52": LTDive(); break;
                case "duet12x51": LTPounce(); break;
                case "duet50x52": LTGulp(); break;
                case "duet04x52": LTSteam(); break;
                case "duet10x53": LTBoo(); break;
                case "duet54x58": LTSleeve(); break;
                case "duet12x54": LTMice(); break;
                case "duet56x59": LTCloud(); break;
                case "duet57x59": LTDinner(); break;
                case "duet56x57": LTSink(); break;
                case "duet58x59": LTSermon(); break;
                case "duet59x60": LTMirror(); break;
                case "duet44x55": LTRod(); break;
                case "duet00x45": LTGate(); break;
                case "duet46x55": LTParachute(); break;
                case "duet55x60": LTShadow(); break;
                case "duet34x57": LTFerry(); break;
                case "duet42x52": LTOrbit(); break;
                case "toast": LTToast(); break;
                case "peach": LTPeach(); break;
                case "scare": LTScare(); break;
                case "pets": case "palace": LTHome(play.Ids,play.Key=="palace"); break;
                case "sutra": LTSutra(play.Ids); break;
                case "bridge": LTBridge(); break;
                case "thunder": LTThunder(); break;
                case "sunrise": LTSunrise(); break;
                case "treasurehunt": LTTreasurehunt(); break;
                default: throw new InvalidDataException(play.Key);
            }
            // Stage props are drawn in front of all native windows, even
            // during the bucket drop, cloud bow and thunderstorm.
            foreach(var row in cast)
            {
                var c=row[f];
                if(c.Hide)continue;
                int nod=c.Pose==Sit && c.Cel>=3?8:0;
                for(int j=-11;j<=-3;j++)for(int i=-7;i<=7;i++)
                {
                    int u=stage.AnchorX+c.X+2*i,v=stage.AnchorY+c.Y-44+2*(j+nod);
                    if(Image.GetPixel(u,v).A==0)continue;
                    for(int a=0;a<2;a++)for(int b=0;b<2;b++)Image.SetPixel(u+a,v+b,Color.Transparent);
                }
            }
        }

        void LTStomp()
        {
            int a=DNTrack(-79,(14,-62),(24,-26),(42,-26),(54,-18)),b=DNTrack(67,(12,15),(22,51),(41,51),(54,19));
            int h=5-DNPeak(1,12,48)-DNPeak(13,23,24);
            Act(0,a,5-DNPeak(14,32,17),f<14?Look:f<24?Dash:f<41?Skill:f<53?Stand:Hum);
            Act(1,b,h,f<10?Launch:f<14?Land:f<24?Fall:f<43?Shiver:f<54?Walk:Wave,-1);
            if(f<21)LTStone(b,h+20);
            int seam=Tw(22,44,-53,81);
            for(int i=-53;i<81;i++){
                int v=27+(i>=seam&&f>=12?((i+56)/8%2)*5:0);
                Line(i,v,i,v+3,i%8==0?Velvet:NWood);
                if(i<seam && f is >=22 and <48 && i%6==0)Line(i,v-3,i+2,v+5,Gold);
            }
            Ripple(15,25,f-12,Amber,45);
            if(f is >=22 and <44){LTArc(a+11,2,seam,27,Cyan); LTRibbon(a,4,seam,7,Lilac);}
            if(f>46)LTFruit(Tw(51,59,b-7,a+9),8-DNPeak(51,59,19));
            if(f>57)NightHeart(0,-27,6,Rose);
        }
        void LTCradle()
        {
            int x=DNTrack(-66,(15,0),(24,-22),(35,-22),(53,10),(63,-9));
            int y=DNTrack(-38,(14,2),(23,-18),(35,0),(53,-9),(63,3));
            int b=DNTrack(68,(17,68),(28,21),(46,39),(55,54));
            Act(0,x,y,f<13?Cruise:f<19?Shock:f<31?Grab:f<49?Look:Hum);
            Act(1,b,7-DNPeak(18,31,18),f<16?Idle:f<28?Dash:f<49?Skill:Wave,-1);
            Line(-14,-65,x-15,y,Ice); Line(15,-65,x+15,y,Ice);
            LTWeb(4,6,DNTrack(27,(15,27),(30,8),(44,17),(52,0)),f>=17?4:-1);
            if(f is >=17 and <29)LTHand(x,y+4,1,-5,0,Pink);
            if(f is >=27 and <49)Line(b-11,11,x+13,y+10,White);
            if(f>=35)for(int j=-1;j<=1;j++){
                int u=x+11*j,v=y+11;
                if(f<40+j*3)continue;
                for(int d=-1;d<=1;d+=2)NOval(u+3*d,v,3,3,j==0?Rose:Lilac);
                Gem(u,v,2,Gold); Star(u,v-4,f%4,White);
            }
            Ripple(x,y+10,f-46,Gold,29);
        }
        void LTTrial()
        {
            int sag=DNTrack(0,(15,5),(23,29),(28,-13),(34,8),(42,0));
            int u=DNTrack(-54,(15,0),(30,0),(48,21),(56,0));
            int v=4+sag-DNPeak(27,56,50);
            Act(0,-72,3-DNPeak(24,38,25),f<14?Walk:f<24?Skill:f<36?Shock:f<54?Look:Hum);
            Act(1,72,3-DNPeak(23,33,22),f<13?Trick:f<28?Grab:f<47?Wave:Treasure,-1);
            LTBridge(-59,21,Tw(0,11,1,119),sag);
            NBox(u-12,v-9,25,22,Velvet); NBox(u-11,v-8,23,19,Blue);
            JGear(u,v,f*17);MWPropeller(u,v-12,14);
            for(int j=0;j<4;j++)if(f>=15&&f<50) {
                int h=(f*3+j*4)%17;
                Line(u+4*j-6,v+12,u+4*j-6+j,v+12+h,Ice);Gem(u+4*j-6+j,v+12+h,2,Cyan);
            }
            Ripple(0,23,f-26,Ice,37);LTWaves(46);
            if(f>=38) {
                int x=Tw(38,56,47,u+19),y=Tw(38,56,47,v+2)-DNPeak(38,56,41);
                Stamp(x-7,y-3,"rr...ggggg....","rrr.ggggwwg...","rrrrRgggdggg..","rrr.gggggggg..","rr...rrrrr....");
                NSparks(x,y,9,5,Gold);
            }
        }
        void LTCheers()
        {
            int x=DNTrack(-64,(20,-18),(27,-23),(32,-18),(39,-24),(58,-17));
            int b=Tw(3,20,63,18),y=9-DNPeak(19,28,14)-DNPeak(30,39,21)-DNPeak(41,50,11);
            Act(0,x,y,f<17?Walk:f<24?Shock:f<48?Shiver:f<56?Recover:Hum,f<47?1:-1);
            Act(1,b,9,f<17?Dash:f<26?Grab:f<48?Toss:Wave,-1);
            if(f>=16)LTHand(b,10,-1,x+13,y+3,White);
            if(f is >19 and <51){
                for(int i=0;i<3;i++)Ripple(x+13,y,f-20-i*11,Gold,12);
                DNBreath(x,y,-1);
            }
            LTFizz(x-17,y,4);
            if(f>=32)for(int j=0;j<6;j++)NightHeart(x-26+j*10,31+(f+2*j)%7,3,Mint);
            NSake(b+14,8-DNPeak(45,61,10),10,Gold);
        }
        void LTBitter()
        {
            int a=DNTrack(-73,(19,-55),(36,-19)),b=DNTrack(55,(13,30),(38,19));
            if(f<36)Act(0,a,7,f<18?Think:Walk);else MWRest(0,a,7,1,36);
            if(f<19)Act(1,b,7,f<12?Shiver:Think,-1);else MWRest(1,b,7,-1,19);
            LTJar(a-18,20);
            if(f>=14)NSake(Tw(37,47,a+7,-8),Tw(36,47,22,12),8,Gold);
            NSake(Tw(35,47,b-6,8),Tw(35,47,21,12),8,f<43?Mint:Gold);
            LTFizz(b+13,13,6,f>=47);
            if(f>46)DNBlush(b,17);
            Ripple(0,12,f-47,Pink,29);
        }
        void LTWrestle()
        {
            int a=DNTrack(59,(11,16),(18,32),(24,21),(46,21),(51,43),(59,19));
            for(int i=0;i<2;i++){
                int d=2*i-1,x=d*a,y=6-DNPeak(3,11,14)-DNPeak(43,55,22);
                Act(i,x,y,f<10?Dash:f<16?Shock:f<22?Grab:f<44?Swing:f<53?Fall:f<60?Recover:Hum,-d);
                NSake(d*Tw(47,54,12,a+11),8-DNPeak(11,54,62),10,Gold);
                if(f is >21 and <46)LTHand(x,11,-d,R(9*Sin((f-22)*28)),3+R(3*Sin(f*30)),i==0?Lilac:White);
            }
            if(f<45)DS7Table(0,17,24);
            else for(int d=-1;d<=1;d+=2)DS7Table(d*Tw(44,54,12,31),20-DNPeak(44,54,12),11);
            Ripple(0,-6,f-10,Gold,34);Ripple(0,10,f-44,Rose,45);
            if(f is >25 and <44)LTArc(-1,-7,0,-39,Amber);
            if(f>52)LTFizz(0,4,4,true);
        }
        void LTGuess()
        {
            int d=f<23||f>=42?1:-1,x=d*DNTrack(52,(12,34),(30,41),(43,34),(55,36));
            int y=DNTrack(-40,(15,4),(27,-6),(39,4),(45,-22),(53,7));
            if(f<57)MWRest(0,0,8,f<27||f>=39?1:-1,0);
            else Act(0,0,8,Hum);
            Act(1,x,y,f<12?Hover:f<21?Look:f<43?Trick:f<54?Fall:Hum,-d,hide:f is 22 or 23 or 41 or 42);
            LTChair(0,8);
            for(int i=0;i<2;i++)for(int j=-1;j<=1;j+=2)Ripple(j*35,-1,f-20-i*19,Mint,24);
            if(f>=31)LTHand(0,14,1,Tw(31,46,15,34),Tw(31,46,10,-15)+DNPeak(49,55,4)+DNPeak(55,61,4),Pink);
            if(f>=49)LTFizz(31,-16,4,true);
        }
        void LTMind()
        {
            int a=Tw(2,21,-70,-32),b=Tw(24,38,53,33);
            Act(0,a,4,f<20?Walk:f<33?Shock:f<44?Think:f<57?Trick:Hum);
            Act(1,b,4,f<20?Skill:f<38?Walk:f<55?Look:Wave,-1);
            DS7Table(0,18,27);
            if(f<38) {
                int x=Tw(3,24,b-12,a+12),y=-17-DNPeak(3,24,23);
                Arc(6,-5,42,21,183,350,Lilac);LTEye(x,y,9,f>30);LTFizz(a+17,8,5);
            }
            NSake(Tw(32,41,-23,-10),11,8,f<46?Cream:Gold);
            NSake(Tw(24,36,b-9,10),11,8,f<53?Cream:Gold);
            int u=DNTrack(-22,(37,-22),(45,-9),(51,10),(57,10),(63,-24));
            int v=11-DNPeak(37,63,27);
            LTJar(u,v);
            if(f is >=43 and <=56)Line(u,v+5,u,10,Gold);
            if(f>=52)NightHeart(0,-20,5+f%4,Rose);
        }
        void LTCup()
        {
            int a=Tw(28,47,53,21),b=DNTrack(-88,(21,-35),(32,-35),(40,-21));
            Act(0,a,6,f<14?Think:f<26?Treasure:f<37?Look:f<46?Walk:Hum,-1);
            Act(1,b,6-DNPeak(21,29,12),f<20?Dash:f<27?Wave:f<36?Shock:f<52?Grab:Shiver);
            int w=DNTrack(-56,(21,-3),(32,-3),(49,-61));
            LTWagon(w,13,false);
            int x=Tw(35,55,w+1,a-10),y=5-DNPeak(35,55,24);
            NOval(a-12,10,10,2,Ice);
            TeaCup(x,y);
            if(f is >=32 and <53){
                for(int j=0;j<19;j++)Disk(b-10+(x-b+10)*j/18,15+(y-15)*j/18+R(4*Sin(23*j+39*f)),2,Velvet);
                Star(x+5,y-4,3+f%3,Gold);
            }
            if(f is >21 and <34)S7Surprise(b,-26,Red);
            if(f>52)NSteam(x,y-4,15,White);
        }
        void LTDive()
        {
            int x=DNTrack(-71,(10,-44),(26,55),(31,55),(46,0));
            int y=DNTrack(15,(10,8),(17,0),(26,23),(36,24),(45,13));
            for(int i=0;i<2;i++) {
                int d=2*i-1,u=x+d*DNTrack(0,(25,0),(31,23),(46,20));
                int v=i==0?y+Tw(29,38,-42,0):y;
                if(f<47)Act(i,u,v,f<12?Launch:f<24?Cruise:f<29?Grab:f<35?Fall:f<42?Shiver:Shock,f<28?1:-d);
                else MWRest(i,u,v,-d,47);
                if(f<27)for(int j=0;j<5;j++)Line(u-20-j,v+j*3,u-33-j*4,v+j*3+1,i==0?Rose:Cyan);
                if(f is >=40 and <50) {
                    LTHand(0,-37,d,u,v-23+DNPeak(42,48,6),Lilac);
                    Ripple(u,v-17,f-45,Gold,13);
                }
            }
            int a=Tw(26,46,63,x),b=19-DNPeak(26,39,23);
            if(f<31)NSparks(a,b,15,7,Gold);
            for(int d=-1;d<=1;d+=2){
                int u=a+d*Tw(50,57,4,12);
                Disk(u,b,5,f>=33?Velvet:Amber); Disk(u-1,b-1,3,f>=33?NWood:Gold);Dot(u,b-2,White);
            }
            if(f is >=29 and <42){LTOrb(a,b,Tw(32,39,13,0));LTSmoke(a,b,4,31);}
            if(f is >=38 and <50)LTEye(0,-35,8);
            if(f>52)NightHeart(0,-15,5+f%3,Pink);
        }
        void LTPounce()
        {
            int x=DNTrack(58,(10,16),(16,16),(25,68),(33,87),(43,16),(48,30),(55,18));
            for(int i=0;i<2;i++){
                int d=2*i-1,u=x*d,v=7-DNPeak(16,28,21+i*9)-DNPeak(32,43,21)-DNPeak(43,52,19);
                Act(i,u,v,f<8?Walk:f<16?Look:f<41?Dash:f<49?Shock:f<54?Recover:Hum,f is >15 and <31?d:-d);
                if(f<16)DNBreath(u,v,-d);
                if(f>=51) {
                    LTHand(u,v+6,-d,-d*9,v-1+R(4*Sin(f*43)),i==0?Red:Velvet);
                    Star(-d*12,v-7,f%4,Ice);
                }
            }
            if(f is >=14 and <44) {
                int u=R(97*Sin(360*(f-14)/29.0)),v=14-DNPeak(14,43,59);
                Disk(u,v,3,Ruby); Disk(u,v,2,Red);Star(u,v,1,White);
            }
            Ripple(0,8,f-43,Gold,39);
            if(f is >42 and <51)NCloud(0,10,11,White,Ice);
            if(f>54)LTFizz(0,-16,3,true);
        }
        void LTGulp()
        {
            int a=DNTrack(-51,(17,-51),(24,-83),(42,-36)),b=Tw(1,15,64,32);
            Act(0,a,5-DNPeak(18,28,15),f<15?Look:f<27?Shock:f<40?Wave:f<51?Think:Shiver);
            Act(1,b,5-DNPeak(46,53,12),f<12?Walk:f<22?Treasure:f<37?Think:f<47?Grab:f<52?Shock:Recover,-1);
            int x=DNTrack(51,(18,-14),(27,-14),(43,b-8));
            int y=DNTrack(5,(15,-19),(31,-19),(42,5));
            LTOrb(x,y,DNTrack(3,(16,24),(27,24),(42,3),(45,0)));
            if(f is >25 and <42)LTHand(a,6,1,-28,2,Pink);
            if(f is >44 and <60) {
                LTSmoke(b-11,0,4,46); LTOrb(b-12-Tw(46,58,0,24),Tw(46,58,0,-42),Tw(46,58,8,2));
            }
            Ripple(b,5,f-47,Amber,25);
            if(f>=53)DNSweat(a-20,-19);
        }
        void LTSteam()
        {
            int x=DNTrack(82,(18,49),(31,49),(36,78),(52,32));
            for(int i=0;i<2;i++){
                int d=2*i-1;
                Act(i,d*x,8-DNPeak(0,15,29)-DNPeak(30,43,36),f<11?Dash:f<17?Toss:f<31?Skill:f<40?Fall:f<47?Recover:f<54?Wave:Rain,-d);
            }
            if(f<37) {
                int r=Tw(5,23,5,23),u=Tw(6,20,x-12,18);
                LTOrb(u,5,r);
                for(int j=0;j<6;j++){
                    int a=j*60+f*5,h=-u+R(r*Cos(a)),k=5+R(r*Sin(a));
                    PSpringShape(Cyan,-u-5,0,h,k,-u+5,10);
                    Line(-u,5,h,k,Ice);Gem(h,k,4,White);
                }
            }
            if(f>=20)for(int j=-2;j<=2;j++) {
                int y=Tw(20+Math.Abs(j)*3,43,5,-40);
                NCloud(j*20,y+R(2*Sin(f*21+j*52)),Tw(20,36,1,12),White,0xa4c6e3);
            }
            Ripple(0,5,f-30,Ice,62);
            if(f>42)LTShower(0,-35,113,62,Cyan);
            if(f>51)for(int j=-2;j<=2;j++)NSteam(j*24,31,14,White);
        }
        void LTBoo()
        {
            int a=DNTrack(-35,(12,-81),(24,-81),(32,-15),(41,-15),(46,25),(63,45));
            int b=DNTrack(35,(12,81),(29,81),(37,-54),(43,-54),(47,-78),(63,-45));
            Act(0,a,6-DNPeak(24,34,37)-DNPeak(40,49,42),f<12?Dash:f<24?Think:f<36?Toss:f<47?Shock:Wave,f is >=37 and <46?-1:1,hide:f is >=47 and <58);
            Act(1,b,6-DNPeak(26,43,54),f<12?Dash:f<27?Look:f<40?Cruise:f<47?Shock:Hum, f<29?-1:1,hide:f is >=47 and <58);
            for(int d=-1;d<=1;d+=2){
                NBox(63*d-5,-17,11,47,NWood); NBox(63*d-4,-16,6,42,NCopper); NBeam(63*d-8,-19,17);
                Ripple(d*Tw(47,53,38,27),-17,f-46,d==1?Rose:Mint,30);
                Ripple(d*45,6,f-56,d==1?Gold:Ice,32);
            }
            if(f is >=12 and <=43)for(int j=0;j<3;j++){
                int tick=j==2?38:12+7*j;
                if(f>=tick)Disk(14*j-14,-37,4,j==2?Mint:Rose);
            }
            if(f is >=38 and <47)S7Surprise(a,-30,Gold);
            if(f is >=47 and <58)for(int j=0;j<4;j++)S7Butterfly(-30+j*20,-9+R(10*Sin(f*37+j*50)),Spectrum[j],f+j);
        }
        void LTSleeve()
        {
            int a=DNTrack(-83,(13,-54),(28,-65),(39,-20),(52,-20),(62,-34)),b=Tw(3,20,63,21);
            Act(0,a,8,f<12?Walk:f<29?Skill:f<40?Dash:f<49?Grab:Wave);
            Act(1,b,8-DNPeak(40,50,18),f<21?Dash:f<34?Shiver:f<43?Stretch:f<51?Shock:Hum,f<9||f is >14 and <19?1:-1);
            if(f<40)LTRods(a+9,11,Tw(20,37,66,0));
            if(f<36)DNSweat(b+13,-20);
            if(f>=35)LTHand(b,12,-1,5,12-DNPeak(35,49,25),Cream);
            if(f>=41) {
                int u=Tw(41,54,8,a+10),v=Tw(41,54,-6,8)-DNPeak(41,54,27);
                LTTower(u,v);
                Ripple(u,v,f-53,Gold,22);
            }
        }
        void LTMice()
        {
            int a=DNTrack(-83,(11,-35),(23,30),(36,65),(51,13));
            int b=DNTrack(12,(15,26),(28,-51),(42,-51),(55,-24));
            Act(0,a,7-DNPeak(10,23,16)-DNPeak(37,49,23),f<14?Dash:f<24?Grab:f<35?Look:f<47?Shock:Shiver,f<24?1:-1);
            Act(1,b,7-DNPeak(9,27,56),f<13?Think:f<26?Launch:f<32?Land:f<47?Wave:Hum,f<23?-1:1);
            if(f is >=23 and <37)for(int k=0;k<3;k++)Arc(b+9,4,5+k*5,5+k*5,-37,37,Cyan);
            for(int j=0;j<14;j++){
                int d=j%2==0?1:-1,u=Tw(27+j/2,48+j/2,d*(103-j),a+R(41*Cos(j*26))),v=25+R(9*Sin(j*26));
                if(f>=25+j/2)LTMouse(u,v,u>a?-1:1);
            }
            if(f>43) {
                int v=Tw(44,54,34,10);
                Arc(a,v-5,11,4,0,180,Red);GoldCoin(a,v,4);Star(a+4,v-3,f%4,Gold);
            }
        }
        void LTCloud()
        {
            int a=Tw(0,17,-72,-39),b=Tw(1,17,72,40);
            int y=DNTrack(-44,(19,-39),(32,-6),(48,-6),(62,-30));
            Act(0,a,9,f<17?Walk:f<29?Treasure:f<40?Look:Hum);
            Act(1,b,9,f<17?Walk:f<26?Treasure:f<38?Think:f<53?Wave:Hum,-1);
            LTGrandpa(0,y,f is >=38 and <53);
            if(f is >=29 and <=56)LTHand(b,11,-1,Tw(29,38,b-9,2),Tw(29,38,11,-25)+R(3*Sin(f*54)),White);
            if(f>=37)for(int j=0;j<7;j++){
                int d=f-37-j*3;
                if(d>=0)NCloud((j%2==0?1:-1)*(10+2*d),7-d*2,3+d/10,Pink,0xa66d97);
            }
            if(f>52)NightHeart(0,-55,5+f%3,Rose);
        }
        void LTDinner()
        {
            int a=DNTrack(-65,(14,-44),(26,-44),(39,-14),(49,-22));
            int b=DNTrack(78,(9,78),(26,7),(39,27),(49,22));
            int y=DNTrack(6,(20,35),(27,35),(38,6));
            Act(0,a,y-DNPeak(32,45,22),f<16?Trick:f<24?Look:f<38?Shock:f<46?Recover:Hum);
            Act(1,b,6,f<9?Think:f<25?Dash:f<39?Grab:f<49?Wave:Treasure,-1);
            LTHull(a,y+14,30); LTWaves(31);
            if(f is >=17 and <39)Line(b-10,14,a+24,y+14,Gold);
            if(f is >=39 and <51)LTHand(b,12,-1,a+8,8,White);
            if(f>=46){
                int v=Tw(46,57,22,10);
                NSake(0,v,11,Cream);NOval(0,v-3,9,4,White); Disk(0,v-6,2,Ruby);
                NSteam(0,v-8,13,Ice);
            }
        }
        void LTSink()
        {
            int y=DNTrack(0,(20,0),(28,32),(35,21),(47,38),(61,9));
            int x=DNTrack(-32,(18,-23),(35,-23),(46,-45),(63,-40));
            Act(0,x,y-DNPeak(27,41,27),f<18?Wave:f<32?Shock:f<42?Fall:f<54?Grab:Recover);
            Act(1,-x,y-DNPeak(37,49,30),f<14?Walk:f<25?Think:f<36?Shiver:f<49?Launch:Hum,-1);
            int v=DNTrack(-43,(13,-36),(22,-4),(30,26),(43,26),(55,-39));
            LTGrandpa(0,v,f>29);
            LTHull(0,y+14,54);LTWaves(26);
            Ripple(0,28,f-23,Cyan,56);
            if(f>=27)for(int j=0;j<14;j++){
                int h=(f*2+j*13)%33;
                Arc(-55+j*8,35-h,2+j%3,2+j%3,0,360,Ice);
            }
        }
        void LTSermon()
        {
            int a=Tw(27,38,-37,-19),b=DNTrack(54,(16,34),(32,18));
            Act(0,a,8-DNPeak(32,44,30),f<12?Think:f<30?Treasure:f<46?Shock:f<57?Grab:Recover);
            Act(1,b,8-DNPeak(24,34,13),f<12?Walk:f<23?Think:f<33?Wave:f<43?Shock:f<57?Grab:Hum,-1);
            DS7Table(0,22,38);NPage(4,9,Tw(2,18,3,18),8,Plum);
            if(f is >23 and <37)LTHand(b,11,-1,Tw(24,32,b-9,a+8),6,White);
            int x=Tw(32,51,a+11,0)+DNPeak(32,51,24),y=5-DNPeak(32,51,53);
            LTTower(x,y);Ripple(a+8,5,f-32,Amber,18);
            if(f>=43)for(int d=-1;d<=1;d+=2)LTHand(d*18,15,-d,d*6,15,White);
            if(f>=51)DNSweat(a-17,-19);
        }
        void LTMirror()
        {
            int a=DNTrack(-69,(12,-42),(33,-42),(48,61),(59,13)),b=DNTrack(69,(12,42),(37,42),(48,18),(59,-25));
            int y=7-DNPeak(15,26,19)-DNPeak(33,49,53);
            Pose p=f<12?Walk:f<17?Think:f<26?Launch:f<33?Hum:f<46?Cruise:f<53?Grab:Walk;
            Act(0,a,y,p,f<41?1:-1);
            Act(1,b,7-DNPeak(15,26,19)-DNPeak(49,56,17),f<8?Trick:f<46?Look:f<54?Shock:Walk,-1,hide:f is >=11 and <=49);
            if(f is >=11 and <=49)Figure(59,f<33?p:Think,0,b,7-DNPeak(15,26,19),true);
            if(f is >=45 and <=54)LTHand(a,y+4,-1,b+10,8,White);
            if(f<12||f is >=45 and <=54)LTUfo(b,-27);
            Ripple(b,6,f-8,Purple,34);Ripple(b,6,f-47,Rose,34);
            if(f>=50)LTSmoke(b,12,4,50);
        }
        void LTRod()
        {
            int a=Tw(12,34,-75,-24),b=DNTrack(43,(13,43),(24,81),(42,26));
            Act(0,a,6-DNPeak(21,43,29),f<17?Think:f<26?Dash:f<40?Skill:f<50?Wave:Hum);
            Act(1,b,6-DNPeak(14,25,18),f<13?Trick:f<20?Shock:f<42?Dash:f<52?Look:Hum,f is >=14 and <24?1:-1);
            int u=b-13;
            LTParasol(u,-26,DNTrack(0,(12,31),(21,5),(49,5),(59,22)));
            if(f<41)NCloud(u,-54,8,Night,Velvet);
            if(f is >11 and <37)LTArc(u,-50,Tw(23,36,u,a+11),Tw(23,36,-28,4),Cyan);
            if(f>25)LTRibbon(a,8,u,7,Lilac);
            if(f>=38)for(int j=-2;j<=2;j++){
                int y=Tw(38,49,-21,-9)+R(3*Sin(27*f+j*36));
                Line(u+j*11,-21,u+j*11,y,Gold); Star(u+j*11,y,4,Spectrum[j+2]);
            }
        }
        void LTGate()
        {
            int a=Tw(18,32,-70,-27),b=DNTrack(72,(11,34),(23,60),(35,28));
            Act(0,a,12,f<11?Look:f<17?Shock:f<32?Walk:f<39?Toss:f<51?Think:Hum);
            Act(1,b,12-DNPeak(2,11,37)-DNPeak(38,48,31),f<9?Launch:f<14?Land:f<24?Shock:f<39?Grab:f<49?Swing:Recover,-1);
            int shift=DNTrack(0,(10,0),(16,23),(42,23),(48,0));
            for(int d=-1;d<=1;d+=2){
                for(int j=-4;j<=4;j++)Line(49*d+j,34,49*d+shift+j,-34,Math.Abs(j)==4?Velvet:j==-2?Rose:Red);
                if(f is >=32 and <=50)LTStone(49*d+shift,-39-DNPeak(32,46,20));
            }
            NBox(shift-70,-39,141,7,Navy);NBox(shift-62,-32,125,4,Red);NBox(shift-60,-22,121,4,Red);
            NBox(-13,18,27,14,NWood);NBeam(-14,18,29);GoldCoin(0,26,4);
            if(f is >=20 and <54){
                int x=DNTrack(-37,(25,-37),(34,19),(45,19),(51,0)),y=Tw(44,51,7,15)-DNPeak(25,34,29)-DNPeak(39,51,27);
                Line(x,y,x+7,y+11,NWood);NBox(x-7,y-4,15,8,Velvet);NBox(x-6,y-3,13,5,0x909ebc);
            }
            Ripple(44,29,f-11,Gold);Ripple(0,18,f-51,Gold,29);
        }
        void LTParachute()
        {
            int a=DNTrack(-45,(18,-45),(28,-21),(49,20),(57,11));
            int b=DNTrack(82,(13,82),(23,14),(49,55),(57,47));
            int y=DNTrack(-35,(11,-35),(22,13),(27,-13),(46,18),(52,7),(58,14));
            Act(0,a,y,f<12?Hover:f<22?Fall:f<32?Shock:f<46?Breeze:f<54?Land:Wave);
            Act(1,b,14-DNPeak(19,42,26),f<13?Look:f<23?Dash:f<37?Launch:f<49?Cruise:Shiver,-1);
            Line(-45,-65,-45,f<12?y-18:-54,Ice);
            Ripple(-45,-53,f-11,Gold,15);
            if(f>13){
                int u=Tw(14,23,b,a+9),v=Tw(14,23,-13,y-27);
                LTParasol(u,v,Tw(19,33,1,23));
                if(f>=22)for(int d=-1;d<=1;d+=2)Line(u+21*d,v+3,a+12*d,y+10,Ice);
            }
            if(f>=44)Line(a+12,y+2,-45,-54,Ice);
            if(f>53)DNSweat(b+13,-15);
        }
        void LTShadow()
        {
            int a=DNTrack(-65,(14,-46),(33,-46),(49,40)),b=Tw(28,43,56,75);
            Act(0,a,8-DNPeak(8,20,17)-DNPeak(35,50,46),f<10?Walk:f<23?Trick:f<35?Look:f<42?Shock:f<50?Dash:Shiver,f<27?-1:1);
            Act(1,b,8-DNPeak(46,54,13),f<16?Think:f<34?Skill:f<46?Hum:f<53?Grab:Shock,-1);
            LTParasol(a-26,-19,Tw(3,17,3,26));
            LTMonster(DNTrack(25,(32,7),(52,-42)),-16,DNTrack(0,(12,0),(32,41),(48,41),(60,0)));
            if(f is >=32 and <43)S7Surprise(a,-27,Gold);
            if(f>47)LTHand(b,13,-1,a+9,11,Velvet);
            if(f>52)DNSweat(b+12,-14);
        }
        void LTFerry()
        {
            int r=DNTrack(82,(22,64),(28,64),(39,34),(54,34),(63,58));
            for(int i=0;i<2;i++){
                int d=i*2-1,y=6+R(3*Sin(f*20+d*100))-DNPeak(27,39,9);
                Act(i,d*r,y,f<14?Cruise:f<23?Toss:f<34?Swing:f<39?Land:f<54?Grab:Wave,-d);
                LTHull(d*r,y+14,29);
            }
            LTWaves(28);
            int x=DNTrack(63,(12,51),(26,-47),(38,-13),(56,-13),(63,42)),v=15-DNPeak(12,26,39);
            Line(r-14,12,x,v-6,Navy);LTAnchor(x,v);
            for(int j=0;j<3;j++){
                int t=32+j*6,u=Tw(t,t+11,73,-77);
                S7Soul(u,-29+R(5*Sin(f*25+j*40)),f*27);
                if(f>=t)GoldCoin(Tw(t,t+10,46,-r+10),Tw(t,t+10,-29,5)-DNPeak(t,t+10,13),4);
            }
        }
        void LTOrbit()
        {
            int r=DNTrack(75,(17,31),(32,65),(43,65),(57,37));
            Act(0,-r,7-DNPeak(18,34,26),f<13?Walk:f<20?Toss:f<33?Shock:f<46?Skill:Hum);
            Act(1,r,7-DNPeak(33,50,29),f<16?Look:f<23?Grab:f<47?Dash:f<56?Treasure:Wave,-1);
            int a=Tw(20,53,-90,270),x=DNTrack(-58,(19,0),(53,0),(61,25)),y=DNTrack(2,(19,-40),(53,-40),(61,8));
            if(f is >=20 and <53){
                x=R(89*Cos(a)); y=R(40*Sin(a));
                for(int j=0;j<7;j++)Arc(0,0,87+j,38+j,a-73,a-15,Spectrum[j]);
            }
            LTOrb(x,y,DNTrack(4,(15,11),(39,18),(58,8)));
            Ripple(25,8,f-57,Gold,30);
        }
    }
}
