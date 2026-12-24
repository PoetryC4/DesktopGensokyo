using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void GEnsemble(Chase play)
        {
            string key=play.Key;
            if(Chase.VariableGroups.Contains(key) && !play.Ids.SequenceEqual(Chase.Groups.Single(c=>c.Key==key).Ids))
            {
                GMatinee(play);
                return;
            }
            switch(key)
            {
                case "prank":GPrank();break;
                case "masque":GMasque();break;
                case "petals":case "flowerraid":GFlower(key=="flowerraid");break;
                case "fairies":case "liberty":GSkirmish(key=="fairies");break;
                case "scoop":GScoop();break;
                case "reverse":GReverse();break;
                case "band":case "storm":case "crossover":case "underworld":GConcert(key);break;
                case "council":GCouncil();break;
                case "dawn":GDawn();break;
                case "summit":GSummit();break;
                case "picnic":GPicnic();break;
                case "oni":GOni();break;
                case "ghosts":GGhosts();break;
                case "diner":GDiner();break;
                case "moon":GParley();break;
                case "dream":GWatch();break;
                case "selfie":GSelfie();break;
                case "rabbits":GStall();break;
                default:throw new InvalidDataException(key);
            }
        }
        void GMasque()
        {
            // The bowl and the mask meet by contrasting paths. A leaf lands
            // on the mask and brings the new tanuki to life for two jumps.
            int spread=GRun(0,11,79,51)+DNPeak(28,43,16);
            int hop=DNPeak(29,41,25)+DNPeak(43,52,12);
            int x=GRun(6,19,41,0)-DNPeak(29,41,17)+DNPeak(43,52,12);
            int y=GRun(6,19,10,27)-DNPeak(6,19,16)-hop;
            Act(0,-spread,6-DNPeak(31,42,11),f<11?Walk:f<23?Trick:f<35?Skill:f<51?Shock:Hum);
            Act(1,0,-29-DNPeak(29,41,10),f<7?Think:f<20?Toss:f<32?Look:f<48?Shock:Wave,-1);
            Act(2,spread,8-DNPeak(6,19,13)-DNPeak(33,44,8),f<6?Grab:f<19?Toss:f<31?Look:f<48?Shock:Hum,-1);
            if(f>=28) {
                int ty=y-10+R(4*Sin(f*36));
                NOval(x+15,ty,12,7,Velvet);NOval(x+15,ty,11,6,NWood);
                NOval(x+21,ty-1,5,5,0xf5be88);
                for(int i=-1;i<=1;i+=2)Paw20(x+7*i,y+10,NWood);
            }
            PSpringShape(Velvet,x-16,y,x+16,y,x+11,y+9,x+5,y+11,x-5,y+11,x-11,y+9);
            PSpringShape(Ruby,x-14,y+1,x+14,y+1,x+9,y+8,x-9,y+8);
            NOval(x,y,16,4,Gold);NOval(x,y,14,3,Velvet);
            Line(x-6,y+10,x+6,y+10,Gold);
            int maskY=f<20?GRun(7,20,-20,20)-DNPeak(7,20,12):y-7+DNPeak(53,60,7);
            Mask20(f<20?GRun(7,20,-13,0):x,maskY,f<27?2:f<37?3:f<47?1:0);
            int ly=f<28?GRun(10,28,11,6)-DNPeak(10,28,36):maskY-12;
            Leaf20(f<28?GRun(10,28,-spread+13,0):x,ly,NLeaf);
            if(f is 27 or 28)NCloud(0,13,13,Cream,Mint);
            Ripple(0,16,f-27,Gold,43);
            if(f>=48)for(int j=-1;j<=1;j+=2)Star(x+j*22,y-8,1+(f/2)%4,Pink);
        }

        void GConcert(string key)
        {
            bool storm=key=="storm",keys=key=="crossover",hell=key=="underworld";
            int downbeat=storm?34:hell?31:26;
            int d=Tw(3,17,84,57)+DNPeak(downbeat,downbeat+15,14);
            for(int i=0;i<3;i++)
            {
                int x=i==0?-d:i==1?d:0;
                int hop=DNPeak(downbeat+i*3,downbeat+13+i*3,20);
                int y=(i==2?-11:11)-hop-(f<downbeat+12?0:(f%8<4?4:0));
                Act(i,x,y,f<10?Walk:f<19?(i==1?Think:Special):f<downbeat?Shock:f<49?Skill:Hum,i==1?-1:1);
                if(keys && i==0){
                    for(int j=-6;j<=6;j++){
                        int u=x+j*3;
                        NBox(u,y+7,3,10,Navy);NBox(u,y+7,2,9,(f/2+j+7)%5==0?Cyan:White);
                        if(j%3!=0)NBox(u+1,y+7,2,5,Navy);
                    }
                    LTRibbon(x+15,y+14,0,4,Blue);
                }else if(hell && i==0)Stick20(x+12,Tw(16,33,17,39),22,Tw(17,34,-55,0),Gold);
                else if(hell && i==1 && f<32)NPage(x-11,19,12,13,Plum);
                else if(i==2 && !keys){
                    Drum20(x,14,18,Red);Stick20(x+8,y+8,13,f%8<4?54:-42,Cream);
                    if(hell)for(int j=0;j<3;j++)Globe20(x+R(31*Cos(f*9+j*120)),y+R(23*Sin(f*9+j*120)),6,j);
                }else if(storm && i==0)LTRibbon(x+8,y+4,0,6,Rose);
                else if(storm){
                    NCloud(x,-31,10,Night,Ice);
                    if(f is 16 or 17 or 18 || f>=downbeat && f%8<=1)LTArc(x,-30,0,14,Cyan);
                }else GStrings(x,y+14,keys?i==1:i==0);
            }
            if(storm && f>=downbeat)for(int j=0;j<24;j++){
                int x=j*9-103,y=(f*7+j*13)%95-50;
                Line(x,y,x-3,y+6,Ice);
            }
            for(int j=0;j<13;j++){
                if(f<4+j || storm&&f is >=19 and <34)continue;
                int x=j*14-84;
                int y=Tw(downbeat,downbeat+8,17-R(18*Sin(29*f+j*91)),-37+R(9*Sin(f*17+j*26)));
                Music20(x,y,Spectrum[j%7]);
                if(f>=downbeat+4)Line(x,y+6,x+9,y+6+R(3*Cos(f*17+j*26)),Spectrum[j%7]);
            }
            Ripple(0,14,f-downbeat,Gold,38);
        }
        void GCouncil()
        {
            int x=DNTrack(-85,(10,-85),(21,-44),(34,6),(42,29),(52,29),(63,77));
            int y=31-DNPeak(10,21,19)-DNPeak(21,34,18)-DNPeak(34,42,13)-DNPeak(53,63,19);
            bool hush=f is >=42 and <53;
            Act(0,x,y,hush?Stand:f<10?Look:Launch,cel:hush?0:-1);
            Act(1,-84,-13,f<22?Trick:hush?Stand:Hum,cel:hush?0:-1);
            Act(2,-41,-13-DNPeak(14,31,21),f<12?Think:f<30?Skill:f<42?Shock:Stand,cel:hush?0:-1);
            Act(3,51,-13-DNPeak(21,39,23),f<13?Treasure:f<33?Special:f<42?Shock:Stand,-1,hush?0:-1);
            Act(4,4,-27,f<33?Think:f<42?Skill:f<54?Stand:Hum,-1,hush?0:-1);
            if(f<42){
                NPage(GRun(5,33,-72,39),6-DNPeak(5,33,13),9,5,Plum);
                if(f>13)LTArc(-41,-19,17,0,Mint);
                for(int j=0;j<3;j++)MoonPlate20(Tw(8+j*5,36+j,70,-34),-2-j*6,9,R(4*Sin(f*35+j*67)));
            }
            Stick20(19,-19,14,Tw(35,42,-79,8),Gold);
            Ripple(14,-7,f-40,Gold,34);
            LTFruit(GRun(3,63,-62,92),45-DNPeak(42,59,8));
        }
        void GDawn()
        {
            int[] lanes=[-95,-57,-19,19,57,95];
            for(int i=0;i<6;i++){
                int x=lanes[i];
                int h=DNPeak(37+i,52+i,i==4?37:15);
                Act(i,x,10-h,f<9?Walk:f<29?(i==5?Hum:Sit):f<41?(i==3?Look:i==5?Skill:Sit):f<54?Shock:Hum,
                    i<3?1:-1,hide:i==4 && f<40);
                NOval(x,31,16,4,Plum);NOval(x,30,15,3,i==4?Rose:Gold);
                if(i==4 && f<40){
                    NOval(x,26,15,4,Purple);
                    if(f>21)Music20(x,7-R(6*Sin(f*24)),Rose);
                }
            }
            LTGrandpa(-57,-29,f<24);
            LTParasol(-95,30,0);NBeam(8,18,22);
            GoldCoin(19,11,8);Stick20(32,12,9,f%9<4?14:-46,NWood);
            GEcho(83,4,-1,Mint,f-20);
            for(int j=0;j<10;j++)if(f>=19+j*2)
                Music20(91-j*14,-27+R(8*Sin(f*19+j*36)),Spectrum[j%7]);
            Ripple(57,15,f-39,Pink);
        }
        void GSummit()
        {
            int d=Tw(0,13,89,57);
            Act(0,-d,11-DNPeak(23,39,28),f<13?Walk:f<22?Look:f<41?Skill:Hum);
            Act(1,0,-21-DNPeak(29,46,16),f<15?Think:f<30?Treasure:f<48?Wave:Hum);
            Act(2,d,11-DNPeak(25,42,29),f<10?Walk:f<20?Treasure:f<41?Skill:Hum,-1);
            DNTable(0,35,59);TeaCup(-47,26);TeaCup(48,26);
            if(f<42){
                for(int j=0;j<3;j++){
                    NOval(0,25-j*5,21-j*2,6,j==1?Pink:Cream);
                    for(int i=-2;i<=2;i++)Disk(i*6,15-j,2,Rose);
                }
                int u=Tw(22,38,46,4),v=8-DNPeak(17,38,22);
                Stick20(-u,v,15,-46,Mint);Strip20(-u+5,v+5,Cream);
                LotusBud(0,Tw(23,41,-6,14),10);Stick20(u,v,15,56,Gold);
            }
            else for(int i=-1;i<=1;i++)DSCake(i*Tw(42,56,6,29),24-DNPeak(42,56,17+Math.Abs(i)*7));
            Ripple(0,16,f-40,Rose,44);
            if(f>50)for(int i=-1;i<=1;i++)NightHeart(i*57,i==0?-50:-17,5,Rose);
        }
        void GPicnic()
        {
            NMoon(13,-43,15); LTWaves(30);
            int x=DNTrack(83,(14,83),(26,-13),(38,-13),(50,0),(59,57));
            int head=DNTrack(0,(10,0),(23,-39),(29,-29),(43,0));
            int y=9-DNPeak(10,24,35)-DNPeak(26,43,19);
            Act(0,-58,8-DNPeak(19,32,18),f<19?Hum:f<32?Shock:f<49?Look:Sit);
            if(f is >=10 and <=43)GBorrowHead(1,0,9,head,y);
            else Act(1,0,9,f<10?Trick:f<50?Recover:Sit);
            Act(2,x,DNTrack(-11,(15,-11),(27,-35),(48,-35),(57,9)),f<13?Look:f<24?Dash:f<42?Grab:f<56?Walk:Sit,
                f is >=31 and <55?1:-1);
            if(f<22)for(int j=0;j<4;j++)Music20(-46+j*12,-12-(f+3*j)%31,Cyan);
            if(f>43)for(int i=-1;i<=1;i++)DNDango(i*57+10,23-DNPeak(44,57,22));
            Ripple(0,1,f-43,Pink);
        }
        void GOni()
        {
            int d=DNTrack(76,(18,57),(29,72),(41,51),(56,61));
            for(int i=0;i<3;i++){
                int s=i==0?-1:i==1?1:0;
                Act(i,s*d,(i==2?-17:11)-DNPeak(34+i*3,49+i*3,17),
                    f<18?Look:f<32?(i==2?Think:Treasure):f<47?Grab:Hum,i==1?-1:1);
                int x=s*Tw(27,39,39,12);
                NSake(x,(i==2?Tw(18,38,19,-1):12)+(f is >=39 and <51?R(3*Sin(f*90)):0),12,Gold);
            }
            LTJar(-72,27);DNTable(0,32,61);
            for(int j=-4;j<=4;j++)NOval(j*9,29-DNPeak(38,51,19+j%3*5)-DNPeak(51,59,9),3,2,Gold);
            Ripple(0,14,f-37,Gold,38);
        }
        void GGhosts()
        {
            int d=Tw(0,18,89,63);
            Act(0,-d,14-DNPeak(11,35,35),f<10?Look:f<24?Launch:f<41?Fall:Shock);
            Act(1,-18,14-DNPeak(20,41,19),f<10?Look:f<21?Trick:f<36?Skill:Shiver);
            Act(2,28,-19,f<12?Think:f<30?Skill:f<44?Shock:Hum,-1);
            int x=DNTrack(81,(9,81),(26,-33),(36,-19),(49,90));
            int y=15-DNPeak(9,26,57)-DNPeak(26,49,29);
            if(f is >=9 and <50)GBorrowHead(3,Tw(36,50,81,90),15,x,y);
            else Act(3,x,15,f<9?Look:Shiver,-1);
            if(f is >=17 and <=47)LTMonster(28,7,Tw(16,27,6,24)-Tw(36,47,0,15));
            LTParasol(-20,2,DNPeak(18,41,26));
            if(f>=27)ScWord(x,y-25,false,Rose,2);Ripple(90,7,f-49,Ice);
        }
        void GDiner()
        {
            int turn=f%16;
            for(int i=0;i<5;i++){
                int x=i*43-86,y=10;
                if(i==0)y-=R(8*Sin(turn*12));
                if(i==2)y=-24;
                Act(i,x,y,f<10?Walk:f<42?(i==4?Hum:i==0?Grab:Skill):i==3?Shock:Hum,i<3?1:-1);
            }
            DNTable(0,32,100);LTJar(-41,23);Lantern(37,-29);
            for(int i=0;i<7;i++)LightBug(i*12-38,-39+R(9*Sin(f*14+i*39)),2);
            if(f<50)Skewer(40-8*turn,19-R(18*Sin(turn*12)));
            for(int j=0;j<=f/16;j++)MoonPlate20(-68,23-6*j,13);
            if(f>44){NPage(42,15,12,7,NWood);DNSweat(56,-17);}
            GEcho(78,0,-1,Cyan,turn);Music20(85,-18-turn,Mint);
        }
    }
}
