using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void LTToast()
        {
            int r=DNTrack(82,(14,40),(23,40),(32,72),(51,51));
            int y=8-DNPeak(23,39,42)-DNPeak(43,57,7);
            Act(1,0,y,f<17?Wave:f<24?Toss:f<35?Launch:f<43?Land:f<55?Skill:Look);
            for(int i=0;i<2;i++){
                int d=2*i-1;
                Act(i*2,d*r,8-DNPeak(20,33,25),f<14?Dash:f<21?Toss:f<31?Shock:f<44?Walk:f<54?Grab:Hum,-d);
                int u=DNTrack(79,(18,18),(25,27),(39,62),(54,32));
                int tilt=DNTrack(0,(19,0),(29,19),(48,19),(55,0));
                for(int j=-6;j<=6;j++)Line(d*33+j,24,d*(33+tilt)+j,-30,Math.Abs(j)==6?Velvet:j==-4?Gold:NWood);
                NBeam(d*(33+tilt)-7,-33,15);
                NSake(d*u,DNTrack(17,(18,5),(29,-37),(40,9),(54,24)),9,Gold);
            }
            if(f>=32)DS7Table(0,y+16,18);
            NSake(0,y-3+Tw(18,27,0,10),9,Gold); Ripple(0,6,f-18,Gold,49);
            if(f is >=36 and <52)NPage(0,y+6,13,6,Plum);
            if(f>53)NSparks(0,-18,17,9,Gold);
        }
        void LTPeach()
        {
            int u=Tw(0,14,91,0),y=DNTrack(-29,(10,-30),(16,10),(31,10),(42,-27),(50,-27),(57,8));
            Act(1,u,y,f<14?Cruise:f<24?Treasure:f<32?Hum:f<40?Launch:f<50?Wave:f<56?Shock:Shiver,-1);
            if(f<16)LTFruit(u-13,y+7);
            if(f>30)LTStone(0,y+21);
            for(int i=0;i<2;i++){
                int d=i*2-1,r=DNTrack(44,(26,48),(34,64),(50,38));
                int h=12-DNPeak(42,56,41);
                Act(i*2,d*r,h,f<14?Hum:f<32?Toss:f<41?Shock:f<49?Launch:f<55?Grab:Wave,-d);
                if(f>=46&&f<=58)LTHand(d*r,h+7,-d,d*8,y-16,White);
                LTJar(d*(r+18),23);
            }
            DS7Table(0,26,45);
            for(int j=0;j<3;j++){
                int t=12+j*6;
                NSake(Tw(t,t+5,j%2==0?-32:32,15*(j-1)),18-DNPeak(t,t+10,15),7,f<=t+5?Gold:Cream);
            }
            if(f is >=33 and <49)LTFizz(18,y+6,3,true);
            Ripple(0,12,f-55,Gold,36);
        }
        void LTScare()
        {
            int a=DNTrack(-73,(16,-48),(32,-48),(41,-94),(54,-43));
            int b=DNTrack(6,(18,-8),(31,-8),(42,-54),(56,0));
            int c=DNTrack(76,(23,51),(34,51),(43,86),(56,43));
            int v=DNTrack(-40,(11,12),(23,7),(35,7),(41,-31),(51,12));
            Act(0,a,v,f<9?Fall:f<16?Toss:f<29?Look:f<42?Shock:f<53?Land:Wave,f is >=33 and <=46?-1:1);
            Act(1,b,12-DNPeak(11,23,25)-DNPeak(32,43,44),f<11?Think:f<23?Trick:f<33?Look:f<43?Dash:f<55?Shiver:Wave,f is >=32 and <=43?-1:1);
            Act(2,c,12-DNPeak(17,36,30)-DNPeak(36,46,16),f<18?Look:f<34?Skill:f<45?Shock:f<53?Recover:Wave,-1);
            if(f<46)Line(a,-63,a,v-20,Ice);
            if(f is >9 and <43)LTParasol(b-7,-20,Tw(10,21,1,26));
            LTMonster(Tw(23,39,20,9),-25,DNTrack(0,(18,0),(32,35),(39,40),(48,0)));
            if(f is >31 and <40){ S7Surprise(a,-24,Gold);S7Surprise(c+13,-36,Gold); }
            if(f<24)LTUfo(c-10,-33);
            if(f>=48)foreach(int x in new[]{a,b,c}){
                int u=x+R(16*Sin(f*29+x*5));
                Line(x+11,12,u,30,NWood);
                PSpringShape(Amber,u,26,u-9,34,u+8,34);
                for(int j=-2;j<=2;j++)Line(u,27,u+3*j,34,Gold);
                for(int j=0;j<4;j++)Dot(u+12+j,30-(j+f)%5,White);
            }
        }
        void LTHome(int[] ids,bool family)
        {
            int seat(int id)=>Array.IndexOf(ids,id);
            int cat=seat(51),bird=seat(52),sister=seat(53),host=seat(50);
            // When Satori is away, Koishi gets to sit in the big chair.
            bool surprise=sister>=0 && host>=0;
            int centre=host>=0?host:sister;
            int a=DNTrack(-85,(19,-49),(32,-49),(43,-39)),b=DNTrack(86,(20,49),(33,49),(43,39));
            int v=Tw(5,23,-24,10),t=family?7:10;
            if(family&&f<25)MWRest(centre,0,t,1,0);
            else Act(centre,0,t,f<15?Think:f<32?Wave:f<51?Grab:f<57?Hum:bird>=0?Shock:Wave,f<23||f is >=37 and <43?-1:1);
            if(cat>=0) {
                Act(cat,a,10-DNPeak(24,32,13),f<19?Dash:f<25?Treasure:f<31?Shock:f<39?Stand:f<49?Shiver:f<54?Trick:Hum);
                LTWagon(DNTrack(-58,(19,-20),(23,-20),(38,-74)),21,true);
            }
            if(bird>=0) {
                Act(bird,b,v-DNPeak(23,31,15)-DNPeak(52,59,family?12:0),f<17?Cruise:f<22?Land:f<31?Shock:f<42?Stand:f<51?Hum:f<57?Toss:Shiver,-1);
                if(f<30)LTSmoke(b+12,v+3,4,0);
            }
            if(surprise){
                int d=cat<0?-1:bird<0?1:0;
                int h=DNTrack(-46,(13,-46),(25,-34),(39,-42),(58,d==0?-36:9));
                int x=Tw(29,45,0,39*d);
                Act(sister,x,h,f<16?Hover:f<26?Look:f<45?Trick:f<57?Think:Hum,d==1?-1:1,hide:f<12);
                Ripple(0,-39,f-10,Mint,24);
            }
            if(family){
                LTChair(0,t);
                if(f>=43) {
                    int x=Tw(44,55,a+11,-12);
                    TeaCup(x,20);DS7Pot(a+4,10,x,16,f<54);
                }
            }
            if(f is >20 and <31) {
                if(cat>=0)S7Surprise(a,-23,Red);
                if(bird>=0)S7Surprise(b,-23,Red);
                if(!family)LTEye(0,-28,10);
            }
            if(f is >=33 and <51) {
                int h=DNPeak(36,43,5)+DNPeak(43,50,5),sleeve=host>=0?Pink:Gold;
                if(cat>=0)LTHand(0,t+5,-1,Tw(33,40,-12,a),Tw(33,40,10,-14)+h,sleeve);
                if(bird>=0) {
                    LTHand(0,t+5,1,Tw(33,39,12,b-4),7+R(4*Sin(f*54)),sleeve);
                    NBox(b-10,6+R(4*Sin(f*54)),11,7,Ice);Star(b+11,10,f%4,White);
                }
            }
            if(bird>=0) {
                if(family&&f>=51){
                    LTSmoke(Tw(51,60,b-14,-25),9,5,51);Ripple(b-9,11,f-55,Amber,19);
                    if(f>56)foreach(var row in cast) {
                        var c=row[f];
                        for(int j=0;j<6;j++)Disk(c.X/2-8+j*3,c.Y/2+j%2,1,Velvet);
                    }
                }
                if(f<41)for(int j=0;j<6;j++)Disk(b-8+j*3,10+j%2,1,Velvet);
            }
            if(f>49&&(!family||bird<0))LTFizz(0,-14,5,true);
        }
        void LTSutra(int[] ids)
        {
            // Byakuren stands by the bell even if Nue sorts after her.
            // Use the real Nue track if present. Only a full house needs a
            // seventh, painted cameo to discover the false cushion.
            int seat(int id)=>Array.IndexOf(ids,id);
            int n=ids.Length-1;
            int place(int j)=>ids[j]==59?94:-96+(ids[j]==60?n-1:j)*190/n;
            int nue=seat(60);
            bool cameo=nue<0 && n==5;
            for(int j=0;j<=n;j++){
                int x=place(j),t=11+2*j;
                int d=ids[j]==59?-1:1;
                NOval(x,38,16,4,Plum); NOval(x,36,16,4,0xae5e92);
                if(j==nue&&f>=22&&f<51)Act(j,x,15,Trick,d,hide:true);
                else if(j==nue&&f>=51)Act(j,x,15-DNPeak(51,62,29),f<58?Shock:Shiver);
                else if(f<t)Act(j,x,15,f<7?Look:ids[j]==59?Swing:Think,d);
                else if(f<49+j)MWRest(j,x,15,d,t);
                else Act(j,x,15-DNPeak(49+j,58+j,10),f<57?Shock:Wave,x<0?1:-1);
            }
            int u=82;
            NBeam(64,-48,37);
            Line(u,-47,u,-38,NWood);NOval(u,-33,11,9,NCopper);NBox(u-11,-33,23,12,NCopper);
            NBox(u-13,-23,27,4,Gold);Gem(u,-31,4,Gold);
            int p=Tw(1,9,41,71)-DNPeak(10,27,15);
            NBeam(p-23,-27,25); Ripple(70,-25,f-9,Gold,27);
            if(seat(54)>=0&&f is >7 and <41)LTRods(place(seat(54))+2,24,Tw(10,38,47,0));
            if(seat(55)>=0&&f is >16 and <39)LTParasol(place(seat(55))-7,-21,Tw(19,26,1,10));
            if(seat(56)>=0&&f<42) {
                int centre=place(seat(56));
                LTGrandpa(centre,-37,f>=21);
                if(f is >=21 and <38)S7Sleep(centre+20,-26);
            }
            if(seat(57)>=0)NLeafBoat(place(seat(57))+Tw(18,42,-8,28),34+R(2*Sin(f*24)),9);
            if(seat(58)>=0){
                int x=place(seat(58));
                for(int k=0;k<20;k++)Disk(x+8+k,28+R(k*Sin(k*9+f*35)/2),2,k%6<3?Gold:Velvet);
                if(f>=22)LTTower(Tw(24,44,seat(54)>=0?-82:x-17,x-11),25-DNPeak(24,44,seat(54)>=0?64:19),f<48);
            }
            if(cameo||nue>=0){
                int q=cameo?DNTrack(-46,(38,-46),(49,7),(58,38)):place(nue);
                int h=cameo?-18-DNPeak(41,52,25):29-DNPeak(37,52,19);
                if(f<51&&(cameo||f>=22)){
                    NOval(q,h,15,5,Plum);NOval(q,h-2,15,4,Rose);
                    if(f>31)LTEye(q,h-2,5);
                }
                if(cameo&&f>=51)Figure(60,Shock,0,q,-30);
                Ripple(q,cameo?-27:16,f-48,Purple,25);
                if(f>=51)LTUfo(cameo?3:q-16,-28);
            }else if(f>=29){
                // Roll call: a light follows the actual occupied seats.
                int j=Math.Min(n,(f-29)*(n+1)/35);
                NSparks(place(j),0,21,9,Gold);
                if(f>42)NPage(74,20,11,5,Plum);
            }
        }
        void LTBridge()
        {
            int x=DNTrack(-75,(9,-75),(27,61),(33,61),(53,-40));
            int h=-34-DNPeak(10,26,10)-DNPeak(36,51,10);
            Act(0,x,h,f<8?Look:f<27?Cruise:f<33?Treasure:f<53?Swing:Hum,f<31?1:-1);
            Act(1,-79,19-DNPeak(4,21,13),f<12?Skill:f<31?Grab:f<48?Swing:Hum);
            Act(2,-15,19-DNPeak(23,35,17),f<19?Think:f<36?Wave:f<48?Look:Grab,f<13||f>48?-1:1);
            Act(3,74,19-DNPeak(28,38,10),f<10?Think:f<26?Swing:f<35?Toss:f<51?Skill:Wave,-1);
            LTBridge(-97,41,196,4);
            for(int d=-1;d<=1;d+=2){
                NBox(95*d-2,-52,5,95,NWood);NBeam(95*d-6,-55,13);Gem(95*d,-56,4,Gold);
                Line(95*d,-50,x,h-18,Ice);Line(95*d,-51,x,h-19,Cyan);
                Line(x,h-18,x+12*d,h+7,White);
            }
            JGear(x,h-18,f*17);JGear(55,28,f*34);
            if(f>25){
                int u=DNTrack(67,(27,67),(36,48),(52,-30));
                int v=DNTrack(19,(26,19),(36,-18),(45,-27),(56,23));
                LTJar(u,v); Ripple(-30,23,f-55,Gold,24);
            }
            if(f>=53)LTFizz(-15,13,4,true);
        }
        void LTThunder()
        {
            int a=DNTrack(-80,(22,-80),(39,-89),(55,-61));
            int r=Tw(29,44,38,24);
            Act(0,a,12-DNPeak(7,25,31),f<12?Launch:f<24?Treasure:f<34?Shock:f<45?Walk:Hum);
            Act(1,-r,12-DNPeak(17,40,28),f<14?Think:f<24?Launch:f<39?Skill:Wave);
            Act(2,r,12-DNPeak(4,22,39),f<11?Launch:f<20?Toss:f<24?Land:f<40?Shock:Hum,-1);
            Act(3,79,12-DNPeak(20,32,14),f<12?Think:f<23?Trick:f<36?Grab:f<47?Rain:Hum,-1);
            if(f<44)for(int j=-2;j<=2;j++)NCloud(31+j*27,-47+R(4*Sin(f*18+j*21)),8,Night,Velvet);
            if(f is >=13 and <34)LTArc(28,-46,Tw(17,30,31,-r),Tw(17,30,-16,0),Gold);
            if(f is >=20 and <45){LTRibbon(-r,7,55,6,Purple);LTShower(31,-38,128,58,Ice);}
            LTParasol(76,-19,Tw(19,35,1,17));
            if(f>=31)for(int j=0;j<7;j++)Arc(0,2,77-j,52-j,179,Tw(31,49,179,360),Spectrum[j]);
            int h=12-DNPeak(7,25,31);
            MWPressKit(a+11,h+3,f is >=24 and <28?4:0);
            if(f>=44){
                int x=Tw(45,59,a+17,-36),v=Tw(45,59,13,-33);
                NBox(x-15,v-10,31,23,White); NBox(x-13,v-8,27,16,Blue);
                for(int j=0;j<7;j++)Arc(x,v+5,12-j,10-j,182,358,Spectrum[j]);
            }
        }
        void LTSunrise()
        {
            int h=DNTrack(-24,(20,-27),(36,-44),(52,-29));
            Act(0,-94,21-DNPeak(18,31,13),f<11?Think:f<30?Skill:f<42?Shock:Grab);
            Act(1,-47,21-DNPeak(30,43,22),f<17?Wave:f<31?Think:f<43?Swing:Hum);
            Act(2,0,21-DNPeak(1,17,13),f<14?Wave:f<26?Treasure:f<45?Look:Shock,-1);
            Act(3,46,21-DNPeak(40,52,21),f<19?Look:f<32?Think:f<46?Trick:Hum,-1);
            Act(4,92,21-DNPeak(12,36,34),f<12?Think:f<29?Launch:f<40?Skill:f<50?Shock:Wave,-1);
            int x=Tw(15,31,78,-12);
            if(f>11)LTOrb(x,h,Tw(11,23,2,15)-Tw(34,40,0,15));
            NBeam(-104,39,211);
            for(int j=0;j<5;j++){
                int u=-90+j*45;
                JGear(u,37,f*16+j*18);
                if(f>=26+2*j)LTArc(u,37,u+23,39,Cyan);
            }
            int v=Tw(31,40,8,32);
            Line(-47,5,-47,v,NWood); Disk(-47,v,4,Ruby);Dot(-48,v-1,White);
            if(f>=26 && f<39)LTArc(x,h,-90,34,Gold);
            if(f>=38){
                int p=Tw(38,48,-17,-28);
                NOval(4,p,33,18,0x488d62);NOval(4,p,30,16,0x8adc83);
                for(int d=-1;d<=1;d+=2){
                    int u=4+d*19;
                    Disk(u,p-14,11,Mint);Disk(u,p-14,8,Cream);Disk(u+d*2,p-14,5,Navy);Disk(u,p-16,2,White);
                    NOval(u,p+4,4,2,Rose);
                }
                Arc(4,p+1,13,7,8,172,Navy);
                NSparks(4,p,40,19,Gold); Ripple(4,p,f-40,Mint,45);
            }
        }
        void LTTreasurehunt()
        {
            int x=DNTrack(-24,(15,-24),(37,5),(54,-14));
            int v=DNTrack(20,(20,20),(38,22),(44,1),(55,21));
            Act(0,x,v-44-DNPeak(38,51,6),f<14?Look:f<30?Cruise:f<41?Grab:f<52?Shock:Hum);
            Act(1,-93,21-DNPeak(3,17,13),f<12?Wave:f<25?Think:f<45?Hum:Shiver);
            Act(2,x-34,21-DNPeak(31,48,25),f<15?Think:f<38?Dash:f<46?Shock:Look);
            Act(3,45,21-DNPeak(12,29,18),f<12?Think:f<30?Skill:f<44?Grab:Wave,-1);
            Act(4,92,21-DNPeak(42,58,26),f<21?Look:f<38?Wave:f<45?Think:f<55?Shock:Hum,-1);
            LTWagon(x,v,true);
            if(f<29){
                int y=Tw(3,13,4,-30);
                NPage(-80,y,28,15,Navy);
                Line(-73,y-8,-62,y+6,Red);Line(-73,y+6,-62,y-8,Red);
            }
            if(f is >10 and <41)LTRods(38,28,180-Tw(11,26,53,0));
            if(f>=32)for(int j=0;j<7;j++){
                int u=Tw(33,48,18,24+j*8),h=31-DNPeak(33+j/2,49+j,39+j*5);
                PSpringShape(Amber,u-4,h-8,u+5,h-8,u+2,h+3);
                Line(u,h-8,u+3,h-13,Mint);Line(u,h-8,u-3,h-14,Mint);Dot(u-1,h-6,Gold);
            }
            if(f>=39) {
                int u=Tw(40,59,4,78),h=Tw(40,59,32,24)-DNPeak(42,59,52);
                LTTower(u,h);Ripple(u,h,f-56,Gold,22);
            }
        }
    }
}
