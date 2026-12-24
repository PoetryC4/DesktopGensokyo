using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void MWHarvest()
        {
            int x=DNTrack(-63,(14,-51),(25,-34),(43,-48),(54,-21));
            Act(0,x,5-DNPeak(32,46,32),f<12?Walk:f<24?Treasure:f<33?Hum:f<46?Launch:f<56?Dash:Shock);
            Act(1,Tw(4,21,0,6),4-DNPeak(46,57,15),f<12?Rest:f<36?Think:f<46?Look:f<55?Special:Wave,f<22?1:-1);
            Act(2,Tw(1,14,78,51),4+R(2*Sin(52*f)),f<14?Walk:f<26?Skill:f<44?Flourish:f<54?Shock:Yawn,-1);
            Table(0,23,91,NWood);
            MWCrate(69,13,Math.Max(0,6-f/8));
            NBox(23,13,22,10,Velvet);
            for(int j=0;j<4;j++)Flame(26+j*5,12-j%2);
            for(int j=0;j<6;j++)
            {
                int start=j*8+3,end=start+12;
                if(f<start || f>=end)continue;
                MWTuber(Tw(start,end,34,x+8),9-DNPeak(start,end,j%2==0?43:28),6,true);
            }
            if(f<50)NSake(3,12,9,Ice);
            else
            {
                MWTuber(12,19,6,true);
                NSake(Tw(50,57,3,12),15-DNPeak(50,57,24),10,Gold);
                Ripple(11,15,f-56,Amber,14);
                if(f>=57)ScWord(x,-23,true,Gold,2);
            }
            for(int j=0;j<Math.Min(6,f/9);j++)NOval(-76,19-j*3,10,2,j%2==0?Ice:Lilac);
        }
        void MWFreight()
        {
            int x=DNTrack(-62,(13,-46),(32,-46),(43,-72),(59,-46)),y=DNTrack(3,(13,3),(29,18),(43,21),(58,0));
            Act(0,x,y,f<11?Nap:f<23?Grab:f<34?Shock:f<43?Walk:f<54?Grab:Launch,f is >=35 and <44?-1:1);
            Act(1,DNTrack(0,(14,24),(40,2),(56,19)),4-DNPeak(32,44,30),f<22?Think:f<34?Skill:f<42?Launch:f<55?Grab:Wave,-1);
            Act(2,DNTrack(56,(10,74),(32,65),(48,49),(59,63)),5,f<10?Walk:f<32?Skill:f<46?Shiver:f<54?Grab:Hum,-1);
            for(int i=0;i<4;i++)Arc(-58,35+i*5,53,2,0,360,i%2==0?Blue:Ice);
            NLeafBoat(x,22+y,14);
            for(int j=0;j<6;j++)
            {
                int start=3+j*3;
                if(f<start)continue;
                int end=start+11;
                int u=f<end?Tw(start,end,69,-28+(j%3)*7):x+15+(j%3)*7;
                int v=9+y-j/3*11-DNPeak(start,end,39+j*3);
                MWSeal(u,v,true);Arc(u,v,7,10,f*17,130+f*17,Lilac);
            }
            if(f is >=25 and <45)MWGavel(-7,2-DNPeak(32,44,30),Tw(31,42,-90,-203));
            if(f>=40)
            {
                Line(x+20,12+y,48,6,Gold);Line(x+20,13+y,48,7,NWood);
                if(f>=49)Ripple(x,20,f-50,Cyan,28);
            }
        }
        void MWTeam()
        {
            int a=DNTrack(-66,(14,-37),(37,-79),(53,-47)),b=DNTrack(57,(13,67),(32,44),(52,47));
            if(f<50)
            {
                Act(0,a,5-DNPeak(23,41,39),f<14?Walk:f<26?Skill:f<41?Toss:Land);
                Act(1,0,5-DNPeak(20,38,52),f<12?Treasure:f<21?Skill:f<38?Launch:Shock);
                Act(2,b,5-DNPeak(27,38,13),f<16?Stand:f<29?Look:f<39?Dash:Grab,-1);
            }
            else for(int i=0;i<3;i++)MWRest(i,(i-1)*47,5,i==0?1:-1,50);
            if(f<47)
            {
                MWPressKit(a+11,3-DNPeak(23,41,39),f-22);
                MWPropeller(0,13-DNPeak(20,38,52),9);
                int u=b-12;
                Disk(u,6,13,Navy);Disk(u,6,11,White);MWLeaf(u,6,Red);
                if(f>=19) for(int i=-12;i<=12;i++)
                {
                    int j=(f*3+i*3+60)%23;
                    Line(i*j/5,11+j-DNPeak(20,38,52),i*j/5+3,14+j-DNPeak(20,38,52), i%2==0?Ice:Cyan);
                }
            }
            else for(int j=-1;j<=1;j++)MWCucumber(j*47+4,16-DNPeak(47,56,16),f<58?7:3);
        }
        void MWFamily()
        {
            int a=DNTrack(-55,(10,-82),(25,-32),(48,-4),(55,0));
            int b=DNTrack(0,(13,12),(25,11),(45,-50),(53,-42));
            int c=DNTrack(65,(14,53),(27,78),(46,36),(53,42));
            int h=DNPeak(8,24,26)+DNPeak(27,44,34);
            Act(0,a,6,f<17?Walk:f<26?Wave:f<36?Shock:f<47?Walk:Hum,f is >30 and <44?-1:1);
            Act(1,b,6-DNPeak(25,45,45),f<14?Wave:f<25?Hum:f<45?Launch:Wave,f<20||f>38?1:-1);
            Act(2,c,1-h,f<16?Trick:f<32?Launch:f<45?Skill:Wave,-1);
            MWTotem(-100,28,Tw(2,18,0,70)); MWTotem(100,28,Tw(2,18,0,70));
            ScFrog(c,23-h);MWFliers(5,10);
            if(f>=39)
            {
                MWCameraFrame(0,0,66,29,f-54);
                MWPressKit(0,36,f-54);
                if(f>=55)for(int i=-1;i<=1;i++)NightHeart(i*42,-30,3+i*i,Rose);
            }
        }
        void MWFlowerfield()
        {
            int k=DNTrack(-72,(13,-57),(35,-48),(43,-79),(56,-71));
            Act(0,k,6-DNPeak(3,22,42)-DNPeak(35,46,22),f<19?Cruise:f<28?Breeze:f<36?Land:f<49?Shock:Wave);
            Act(1,-14,7+DNPeak(29,45,8),f<15?Look:f<27?Wave:f<45?Shiver:Hum);
            Act(2,DNTrack(29,(17,36),(35,31),(49,24),(63,30)),6-DNPeak(35,44,13),f<14?Skill:f<31?Nap:f<37?Look:f<45?Launch:Wave,-1);
            Act(3,DNTrack(79,(19,91),(42,61),(58,79)),5,f<22?Walk:f<40?Breeze:f<48?Look:Hum,-1);
            MWSunshade(17,-41,23);
            for(int j=0;j<5;j++)MWLily(-33+8*j,34,Tw(j*2,15+j*2,0,15+j%3*4));
            for(int j=0;j<10;j++)MWLeaf(93-j*14,36+j%3*3,j%2==0?Red:Amber);
            for(int j=0;j<8;j++)MWFlower(-101+j*28,29,Tw(j*3,19+j*3,0,14+j%2*5),j%2==0?Gold:Pink);
            MWLeaves(11,8,false);MWLeaves(6,3,true);
            if(f is >=33 and <44)ScWord(k,-37,false,Gold,2);
            if(f>=43)S7Butterfly(Tw(43,62,8,-55),-25+R(6*Sin(11*f)),Cyan,f);
        }
        void MWPress()
        {
            int a=DNTrack(-72,(13,-87),(32,-53),(56,-74));
            int b=DNTrack(-19,(13,-49),(29,-6),(43,1),(56,-28));
            int c=DNTrack(32,(13,4),(33,35),(47,35),(55,18));
            int d=DNTrack(79,(15,61),(30,77),(43,63),(59,74));
            int h=DNPeak(0,17,28)+DNPeak(23,38,40);
            Act(0,a,6,f<11?Walk:f<20?Yawn:f<31?Special:f<46?Look:Hum);
            Act(1,b,6-h,f<10?Cruise:f<21?Skill:f<33?Dash:f<43?Shock:f<54?Toss:Land,f is >=24 and <39?1:-1);
            Act(2,c,6-DNPeak(33,47,41),f<14?Walk:f<28?Treasure:f<44?Launch:Wave,-1);
            Act(3,d,6,f<12?Stand:f<23?Look:f<36?Walk:f<47?Skill:Hum,-1);
            int u=DNTrack(-32,(13,-61),(19,-58),(36,57),(46,12)),v=5-h-DNPeak(36,49,38);
            if(f<49)MWPressKit(u,v,f-(f<30?16:43));
            if(f is >=19 and <40)for(int i=0;i<3;i++)Rune(Tw(19+i*2,34+i*2,-66,79),2-DNPeak(18+i,35+i,15+i*6),true);
            if(f<39)for(int j=0;j<9;j++)Arc(c,13,13+j,14+j,210+f,340+f,j%2==0?Cyan:Mint);
            Disk(d-11,6,12,Navy);Disk(d-11,6,10,Ice);MWLeaf(d-11,6,Amber);
            Ripple(53,2,f-36,Cyan);
            if(f>=46)MWNews(Tw(46,56,44,0),Tw(46,55,-3,-40),true);
        }
        void MWBooks()
        {
            int x=DNTrack(-86,(13,-67),(35,-91),(56,-74)),k=DNTrack(-38,(16,-29),(33,-51),(59,-33));
            Act(0,x,4-DNPeak(18,33,32),f<10?Think:f<22?Treasure:f<32?Dash:f<43?Shock:Hum);
            Act(1,k,4-DNPeak(17,31,12),f<20?Walk:f<37?Skill:Stand,-1);
            Act(2,6,4,f<19?Think:f<31?Look:f<44?Skill:Rest,-1);
            Act(3,47,4,f<12?Think:f<28?Treasure:f<45?Special:Wave,-1);
            Act(4,88,4-DNPeak(32,48,13),f<19?Skill:f<38?Trick:f<53?Shock:Look,-1);
            Table(0,22,105,NWood);
            MWPropeller(77,13,9);
            int u=DNTrack(7,(18,-59),(25,-75),(34,-92),(56,18));
            int v=DNTrack(11,(16,8),(26,-43),(38,-32),(55,11))-DNPeak(38,55,17);
            NPage(u,v,8,7,Plum);
            if(f>18)
            {
                int a=DNTrack(38,(18,38),(34,-92),(56,18));
                int b=DNTrack(0,(18,0),(32,-47),(53,-11));
                S7Doll(a,b,f/2);Line(a,b+6,u,v-4,Cream);
            }
            if(f>=24)NBox(-109,Tw(24,34,-66,-31),6,49,Wine);
            if(f>35)DNSweat(96,-31);
        }
        void MWInspection()
        {
            int r=DNTrack(76,(15,25),(34,25),(42,0),(55,-56));
            int h=DNPeak(34,50,45);
            Act(0,-r,4-h,f<14?Walk:f<22?Yawn:f<34?Nap:f<49?Launch:Stand,f<44?1:-1);
            Act(3,r,4,f<14?Walk:f<22?Yawn:f<34?Nap:f<47?Dash:Stand,f<44?-1:1);
            int z=DNTrack(27,(14,79),(29,79),(45,96),(58,95));
            int k=DNPeak(1,17,46);
            Act(1,-z,4-k,f<16?Cruise:f<27?Look:f<37?Special:Think);
            Act(2,z,4-k,f<16?Cruise:f<28?Look:f<39?Skill:Wave,-1);
            if(f is >=19 and <34){S7Sleep(-r,-27);S7Sleep(r,-27);}
            for(int s=-1;s<=1;s+=2)
            {
                int x=s*(f<34?25:Tw(34,50,25,61));
                int y=12-DNPeak(33,53,49);
                NBox(x-10,y,21,9,Plum);NBox(x-9,y+1,19,7,Silk);
                ScLeaf(x,y+2,s<0?Gold:Amber);
            }
            Dial(-z+14,-17-k,10,f*19);MWPressKit(z-12,6-k,f-33);
            if(f>=51)for(int s=-1;s<=1;s+=2)ScWord(s*56,-22,false,Gold);
        }
        void MWFestival()
        {
            int q=Tw(5,29,-99,-76)-Tw(34,56,0,24);
            int u=DNTrack(-58,(14,-48),(34,-50),(56,-60));
            int v=DNTrack(-20,(20,-7),(45,-25),(59,-17));
            int w=DNTrack(18,(18,33),(35,18),(60,23));
            int r=DNTrack(59,(22,72),(48,57));
            int b=DNTrack(99,(25,97),(43,-49),(60,93));
            int h=DNTrack(0,(23,0),(30,49),(42,36),(44,36),(55,49),(63,0));
            Act(0,q,7,f<18?Breeze:f<36?Walk:f<46?Shock:Wave);
            Act(1,u,7,f<18?Treasure:f<37?Skill:f<46?Shock:Wave);
            Act(2,v,7-DNPeak(4,23,32),f<19?Launch:f<36?Hum:f<50?Look:Wave,f<36&&f%6<3?-1:1);
            Act(3,w,7,f<12?Walk:f<34?Wave:f<44?Look:Hum,-1);
            Act(4,r,7,f<20?Skill:f<38?Stand:f<46?Shock:Hum,-1);
            Act(5,b,3-h,f<22?Look:f<43?Launch:f<60?Cruise:Land,f<43?-1:1);
            MWCrate(u+13,16,f<43?6:4);
            ScFrog(b,25-h);
            if(f>=39)MWTuber(f<43?Tw(39,43,-34,-57):b-8,14-(f<43?Tw(39,43,0,36):h),8,true);
            if(f<37)for(int i=0;i<3;i++)
            {
                int a=i*120+f*12;
                MWSeal(v+R(20*Cos(a)),R(13*Sin(a))-DNPeak(4,23,32),false);
            }
            MWLeaves(9,0,true); MWFliers(5,14);
            Ripple(-45,29,f-43,Gold,26);
        }
    }
}
