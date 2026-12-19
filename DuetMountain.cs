using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void Mountain(Chase play)
        {
            switch(play.Key)
            {
                case "duet31x32": MWGarden(); break;
                case "duet13x31": MWDolls(); break;
                case "duet00x32": MWParry(); break;
                case "duet33x40": MWErrand(); break;
                case "duet00x33": MWReporter(); break;
                case "duet34x35": MWLecture(); break;
                case "duet18x34": MWVault(); break;
                case "duet00x35": MWTax(); break;
                case "duet36x37": MWBasketRun(); break;
                case "duet19x36": MWMaple(); break;
                case "duet38x41": MWSpin(); break;
                case "duet39x41": MWRobot(); break;
                case "duet05x40": MWGuards(); break;
                case "duet00x41": MWRivals(false); break;
                case "duet42x43": MWPartners(); break;
                case "duet00x42": MWSales(); break;
                case "duet12x43": MWFrog(); break;
                case "duet41x43": MWScarf(); break;
                case "duet41x42": MWPillar(); break;
                case "duet33x39": MWSplash(); break;
                case "duet39x40": MWWatch(); break;
                case "duet14x32": MWSpring(); break;
                case "duet22x42": MWToast(); break;
                case "harvest": MWHarvest(); break;
                case "misfortune": MWFreight(); break;
                case "mountain": MWTeam(); break;
                case "moriya": MWFamily(); break;
                case "garden": MWFlowerfield(); break;
                case "press": MWPress(); break;
                case "rivals": MWRivals(true); break;
                case "repair": MWBooks(); break;
                case "patrol": MWInspection(); break;
                case "festival": MWFestival(); break;
                default: throw new InvalidDataException(play.Key);
            }
            // The transparent stage is in front of every actor. Let eyes read
            // through swirling leaves, lifted props and shutter trails.
            foreach(var row in cast)
            {
                var c=row[f];
                if(c.Hide)continue; // The character has already been drawn on this layer.
                int nod=c.Pose==Sit && c.Cel>=3?8:0;
                for(int j=-11;j<=-3;j++)for(int i=-7;i<=7;i++)
                {
                    int u=stage.AnchorX+c.X+2*i,v=stage.AnchorY+c.Y-44+2*(j+nod);
                    if(Image.GetPixel(u,v).A==0)continue;
                    for(int a=0;a<2;a++)for(int b=0;b<2;b++)Image.SetPixel(u+a,v+b,Color.Transparent);
                }
            }
        }

        // Use the exact cue frame, including gait and facing, when the
        // parasol has left Yuuka's shoulder to shelter a different actor.
        void YuukaWithStageParasol(int x,int y,Pose pose,int face)
        {
            bool separate=CastArt.YuukaCarries(pose);
            Act(1,x,y,pose,face,hide:separate);
            if(!separate)return;
            using var body=CastArt.YuukaWithoutParasol(pose,cast[1][f].Frame(32));
            PlaceCel(body,x,y,face<0);
        }

        void MWGarden()
        {
            int a=DNTrack(-32,(8,-36),(18,-59),(38,-59),(53,-23));
            int b=DNTrack(53,(17,17),(30,17),(50,73),(62,58));
            Act(0,a,5-DNPeak(44,57,7),f<10?Shiver:f<18?Dash:f<39?Look:f<52?Walk:Hum, f is >10 and <18?-1:1);
            for(int j=0;j<7;j++)MWLily(-89+10*j,28,8+(j*3)%9+Tw(0,16,0,8));
            for(int j=0;j<4;j++)MWFlower(28+22*j,35,Tw(33+j*3,46+j*3,0,13+j*5),Gold);
            int u=DNTrack(32,(18,-12),(34,-12),(43,-37));
            MWSunshade(u,DNTrack(-28,(16,-43),(31,-39),(48,-36)),Tw(2,12,5,32));
            if(f<29)for(int j=0;j<9;j++)
            {
                int x=112-(f*9+j*31)%145,y=-46+j*8;
                Line(x,y,x+9,y,Cyan);Blossom(x,y);
            }
            if(f>=21)
            {
                int x=Tw(21,30,9,-7),y=Tw(21,30,6,21)-Tw(46,52,0,8);
                TeaCup(x,y);NSteam(x+1,y-5,10,White);
                DNDango(7,23);
            }
            if(f>52)NightHeart(-22,-26,Math.Min(5,f-52),Pink);
            YuukaWithStageParasol(b,5,f<17?Walk:f<27?Skill:f<33?Land:f<49?Walk:f<56?Stand:Wave,f is >=33 and <53?1:-1);
        }
        void MWDolls()
        {
            int a=DNTrack(-33,(12,-23),(25,-54),(41,-47)),b=DNTrack(35,(9,23),(19,53),(44,34));
            Act(0,a,4,f<10?Walk:f<20?Think:f<39?Trick:Wave);
            if(f<38)Act(1,b,4,f<12?Look:f<20?Dash:f<30?Shiver:Think,f is >=12 and <20?1:-1);
            else MWRest(1,b,4,-1,38);
            int x=DNTrack(-19,(14,6),(26,28),(38,14),(57,17)),y=DNTrack(2,(16,-17),(25,-9),(40,17),(55,18))-DNPeak(42,48,6);
            if(f<29)for(int s=-1;s<=1;s+=2)Line(a+7,1,x+4*s,y-5,Silk);
            if(f>=23 && f<35)Ripple(x,y-8,f-24,Gold,10);
            S7Doll(x,y,f/3);
            int x1=x+8,y1=y-3-Tw(46,55,0,4);
            Line(x+5,y,x1,y1,Mint);S7Bloom(x1,y1,3,Rose);
            if(f>=37)for(int j=0;j<9;j++)MWLily(-57+14*j,31,Tw(37+j,48+j,0,9+j%3*3));
            if(f>=50)S7Butterfly(Tw(50,63,3,37),-17+R(5*Sin(f*25)),Pink,f);
        }
        void MWParry()
        {
            int r=DNTrack(28,(9,63),(20,22),(26,48),(40,57),(55,23));
            int h=DNPeak(11,23,34),k=DNPeak(24,40,35);
            Act(0,-r,4-h,f<8?Walk:f<14?Skill:f<22?Dash:f<35?Special:f<44?Shock:f<54?Walk:Treasure);
            int p=r-18;
            MWSunshade(p,-30-k,Tw(9,18,7,23));
            if(f<40)
            {
                for(int i=0;i<3;i++)
                {
                    double t=Math.Clamp((f-5-i*3)/15d,0,1);
                    double angle=180+Math.Max(0,f-20-i*3)*22;
                    Rune(R((1-t)*(-r+12)+t*(p+22*Cos(angle))),R((1-t)*(9-h)+t*(-22-k+13*Sin(angle))),i%2==0);
                }
                if(f is >=17 and <=28)Ripple(0,-13,f-19,Cream,26);
            }
            else
            {
                MWLeaves(15,13,false);
                int x=Tw(40,54,37,-12),y=Tw(40,53,-32,8)-DNPeak(40,55,12);
                Line(x+2,y+6,x,y,Mint);S7Bloom(x,y,5,Gold);Disk(x,y,3,Wine);
            }
            YuukaWithStageParasol(r,4-k,f<11?Think:f<23?Skill:f<41?Cruise:f<55?Walk:Wave,-1);
        }
        void MWErrand()
        {
            int a=DNTrack(-42,(14,-21),(28,-21),(39,-76),(58,-56)),b=DNTrack(58,(8,58),(16,22),(32,22),(49,-25),(63,-19));
            int y=DNTrack(-17,(7,-17),(16,9))-DNPeak(7,16,26);
            Act(0,a,8-DNPeak(26,47,43),f<16?Wave:f<27?Skill:f<44?Dash:Wave,f is >=28 and <39?-1:1);
            Act(1,b,y,f<7?Stand:f<17?Launch:f<26?Look:f<34?Shock:f<50?Walk:Think,f>54?1:-1);
            ScPillar(59);
            int x=Tw(12,24,-29,10)+Math.Min(0,b-22);
            for(int j=0;j<6;j++) NPage(x+j%2,16-j*2-DNPeak(12+j,23+j,17),8,4,j%2==0?Blue:Red);
            if(f>=28)MWFliers(5,28);
            if(f is >=26 and <39)ScWord(b,-25,false,Amber,2);
            if(f>48)DNSweat(b+9,-19);
        }
        void MWReporter()
        {
            int a=DNTrack(-28,(8,-60),(22,-81),(32,-28),(44,-40),(62,-33));
            int b=DNTrack(45,(15,-21),(25,-23),(38,66),(49,51),(63,37)),y=6-DNPeak(7,21,36)-DNPeak(28,43,50);
            Act(0,a,6,f<16?Walk:f<22?Yawn:f<35?Dash:f<43?Special:f<50?Look:Shock,f<16?-1:1);
            Act(1,b,y,f<15?Cruise:f<28?Skill:f<42?Dash:f<48?Land:Wave,f is >28 and <41?1:-1);
            MWPressKit(b-13,y+1,f-(f<30?18:40));
            if(f is >=23 and <46)for(int j=0;j<3;j++)
                Rune(Tw(23+j*3,37+j*3,-61,95),9-DNPeak(23+j*3,37+j*3,20+j*9),j%2==1);
            if(f>=43)MWNews(Tw(43,52,70,0),Tw(43,52,-34,2)-DNPeak(43,52,15),false);
            if(f>=55)ScWord(a,-24,false,Gold);
        }
        void MWLecture()
        {
            int x=DNTrack(-31,(18,-38),(34,-67),(49,-28),(60,-23));
            int b=DNTrack(37,(18,17),(36,7),(43,-4),(49,3),(56,18)),y=3-DNPeak(28,44,34)+DNPeak(45,52,9);
            int nod=f<20?R(2*Sin(f*76)):0;
            Act(0,x,3+nod,f<10?Think:f<21?Nap:f<35?Walk:f<46?Dash:f<54?Grab:Treasure,f is >=20 and <35?-1:1);
            Act(1,b,y,f<16?Skill:f<27?Look:f<42?Launch:f<51?Shock:f<57?Land:Rest,-1);
            if(f<48)MWGavel(b-7,y+6,DNTrack(275,(22,220),(32,270),(43,135)));
            NLeafBoat(x,28,11);
            if(f is >=13 and <49)
            {
                int u=DNTrack(-38,(13,-38),(32,-87),(42,-46),(49,-28));
                S7Soul(u,-21-DNPeak(13,49,27),f*8);
            }
            Ripple(-36,8,f-43,Amber);
            if(f>=46){TeaCup(Tw(46,56,-34,8),8-DNPeak(46,56,12));NSteam(6,0,10,Ice);}
        }
        void MWVault()
        {
            int a=DNTrack(-34,(10,-60),(25,-13),(38,55),(57,22)),b=DNTrack(39,(11,64),(20,28),(42,-51),(56,-21));
            int y=3-DNPeak(17,39,52);
            int face=f<29?-1:1;
            int grip=f switch { <13 or >=45 => -1, <17 or >=42 => 0, <26 or >=38 => 1, _ => 2 };
            if(f<52)
            {
                Act(0,a,3-DNPeak(23,29,5),f<14?Skill:f<32?Dash:f<38?Special:f<45?Look:Walk,f<29?1:-1);
                // The swing cels leave her back clear for the drawn scythe.
                Act(1,b,y,grip<0?Walk:Trick,face,grip);
            }
            else {MWRest(0,a,3,-1,52);MWRest(1,b,3,1,52);}
            for(int i=0;i<9;i++)Arc(i*24-96,29,13,3,0,180,i%2==0?Cyan:Blue);
            if(f<45)
            {
                // Komachi walks in with the scythe strapped to her back, then plants it.
                if(grip>=0)
                {
                    var (dx,dy)=grip switch {0=>(3,7),1=>(12,-6),_=>(9,-1)};
                    int u=b+face*dx,v=y+dy;
                    int foot=Tw(13,18,b+13,0)+Tw(39,44,0,b-13);
                    int water=Tw(13,18,15,31)-Tw(39,44,0,16);
                    Line(u,v+1,foot,water,NWood);Line(u+1,v,foot+1,water,Gold);
                    if(water>=29)Arc(foot,30,4+(f-17)%8,2,0,360,Ice);
                    for(int j=0;j<=21;j++)
                    {
                        int sx=u+face*j,sy=v-R(10*Sin(j*4));
                        Line(sx,sy,sx,sy+3-j/6,Ice);Dot(sx,sy,White);
                    }
                    Disk(u,v,2,Red);Dot(u,v,Gold);
                }
                Line(a,10,a+(f<29?20:-20),-8,White);Ripple(0,2,f-25,Cyan,34);
            }
            else DNDango(Tw(45,57,43,2),14-DNPeak(45,57,24));
        }
        void MWTax()
        {
            int a=DNTrack(-28,(9,-54),(31,-42),(43,-51),(55,-31));
            Act(0,a,6,f<10?Yawn:f<19?Think:f<35?Treasure:f<49?Shock:Wave);
            Act(1,-a,6-DNPeak(40,49,12),f<10?Walk:f<18?Skill:f<36?Trick:f<47?Launch:Think,-1);
            int h=Tw(0,17,4,22)-Tw(25,36,0,20);
            if(f<36)NPage(-a-18,10-h,11,h,Wine);
            MWBallot(a+13,19-DNPeak(19,28,13),Red);
            int k=f<23?0:R(7*Sin((f-22)*28));
            NBox(-1,-16,3,39,NCopper);Line(-20,-12+k,20,-12-k,Gold);
            for(int s=-1;s<=1;s+=2)
            {
                int x=s*20,y=-k*s;
                Line(x,y-12,x-7,y,Gold);Line(x,y-12,x+7,y,Gold);NSake(x,y,7,Cream);
            }
            if(f>=23)
            {
                int phase=(f-23)%14;
                int x=R(-20*Cos((f-23)*180/14.0));
                GoldCoin(x,-6-R(29*Sin(phase*180/14.0))-x*k/20,4);
            }
            if(f>=52)ScWord(0,-47,true,Gold,2);
        }
        void MWBasketRun()
        {
            int a=DNTrack(-86,(12,-63),(22,-27),(28,-27),(48,7),(57,-23)),b=DNTrack(-27,(15,23),(35,79),(43,67),(57,23));
            Act(0,a,5+DNPeak(14,20,6)+DNPeak(24,30,6)+DNPeak(37,43,6),f<13?Walk:f<19?Look:f<25?Walk:f<30?Land:f<40?Walk:f<50?Treasure:Hum);
            Act(1,b,5-DNPeak(2,13,11)-DNPeak(16,27,12),f<33?Walk:f<42?Wave:f<52?Dash:Treasure,f<33?1:-1);
            MWLeaves(13,0,true);
            MWCrate(b+(f<36?-14:15),16,Math.Max(1,6-f/9));
            for(int i=0;i<3;i++)
            {
                int s=4+10*i;
                if(f>=s && f<s+15)MWTuber(Tw(s,s+14,-20+30*i,-60+31*i),Tw(s,s+10,1,20)-DNPeak(s+9,s+14,5),5);
            }
            if(f>=44)
            {
                int x=Tw(44,57,48,-10);
                MWTuber(x,14-DNPeak(44,57,18),10,true);NSteam(x,3-DNPeak(44,57,18),9,White);
                if(f>53)MWTuber(b+3,12,4,true);
            }
        }
        void MWMaple()
        {
            int a=DNTrack(-50,(13,-24),(26,3),(38,-42),(54,-21)),b=DNTrack(26,(11,52),(24,46),(35,70),(54,20));
            Act(0,a,5-DNPeak(17,28,15),f<12?Walk:f<22?Look:f<28?Dash:f<39?Shock:f<54?Shiver:Treasure);
            Act(1,b,5,f<12?Breeze:f<25?Shock:f<37?Skill:f<55?Walk:Wave,-1);
            for(int j=0;j<23;j++)
            {
                int x=Tw(20+j%5,35+j%4,-82+8*j,69+j%8);
                int y=25-DNPeak(20+j%5,35+j%4,20+j);
                if(f<42)MWLeaf(x,y+j%4,j%2==0?Amber:Red);
            }
            for(int i=0;i<5;i++)Blossom(a+i*4-9,-25+R(4*Sin(i*45+f*17)));
            if(f>=41)MWLeaf(Tw(42,60,62,-10),7-DNPeak(41,60,20),Red);
            if(f>=56)NightHeart(-21,-28,5,Pink);
        }
        void MWSpin()
        {
            int t=Tw(11,45,0,720);
            int x=R(Tw(0,11,49,23)*Cos(t)),y=R(19*Sin(t));
            for(int i=0;i<2;i++)
            {
                int side=i==0?-1:1;
                if(f<49)Act(i,x*side,5+y*side,f<11?(i==0?Look:Walk):f<21?Treasure:f<43?Cruise:Shock,
                    (t+90)%360<180?-side:side);
                else MWRest(i,side*23,5,-side,49);
            }
            if(f<46)
            {
                for(int j=0;j<5;j++)
                {
                    int a=t+72*j;
                    MWSeal(R(51*Cos(a)),-2+R(27*Sin(a)),false);
                }
                DNDango(Tw(0,11,31,0),11-DNPeak(11,44,48));Arc(0,4,51,27,t,t+174,Lilac);
            }
            else for(int s=-1;s<=1;s+=2)for(int i=0;i<3;i++)
                Star(23*s+R(11*Cos(18*f+120*i)),-15+R(4*Sin(18*f+120*i)),2,Gold);
            NBeam(-51,27,103);NBeam(-64,34,129);
        }
        void MWRobot()
        {
            int lift=DNTrack(0,(19,0),(33,39),(40,39),(49,0));
            int a=DNTrack(-38,(10,-56),(26,-37),(35,-78),(48,-49));
            int b=DNTrack(40,(13,35),(22,1),(41,1),(48,62),(61,43));
            Act(0,a,6-DNPeak(28,43,26),f<12?Think:f<25?Skill:f<31?Shock:f<42?Toss:f<53?Land:Look);
            Act(1,b,6-lift-DNPeak(10,23,22)-DNPeak(41,49,15),f<9?Wave:f<22?Launch:f<40?Treasure:f<48?Toss:f<56?Land:Shock,-1);
            int y=8-lift;
            for(int s=-1;s<=1;s+=2)
            {
                int u=16*s;
                NBox(u-6,y+4,11,11,Navy);NBox(u-4,y+5,7,8,Ice);
                int r=Tw(19,28,25,40)-Tw(40,48,0,15);
                int v=y-DNPeak(23,42,s<0?11:28);
                for(int j=-3;j<=3;j++)Line(u,y+j,r*s,v+j,j%2==0?Blue:Navy);
                NBox(r*s-7,v-7,15,15,Velvet);NBox(r*s-6,v-6,13,13,Red);
                for(int j=-4;j<6;j+=3) NBox(r*s+j,v-4,2,6,Rose);
                if(lift>5)Flame(u,y+21);
                if(f is >=40 and <57)for(int i=0;i<3;i++)ScSmoke((9+(f-40)+i*7)*s,y-9+i*5-(f-40)*2,6,Ice);
            }
            NBox(-17,y-3,35,15,Navy);NBox(-15,y-2,31,10,Blue);
            for(int s=-1;s<=1;s+=2)Line(14*s,y,0,y+6,Gold);
            Gem(0,y+5,5,Cyan);MWPropeller(0,y+13,6);
            if(f<19){Line(a+6,10,b-10,8,Cyan);Gem(Tw(5,16,b-10,-42),7,3,Ice);}
            if(f>=47)for(int j=0;j<2;j++)Stamp(-11+17*j,27-DNPeak(47+j,61,21),".aaa.","abbba",".aaa.","..b..","..b..");
            Ripple(0,20,f-47,Cream,39);
        }
        void MWGuards()
        {
            int r=DNTrack(54,(21,20),(40,20),(47,52));
            for(int i=0;i<2;i++)
            {
                int s=2*i-1;
                Act(i,s*r,2-DNPeak(40,50,27),f<8?Stand:f<22?Walk:f<28?Yawn:f<41?Nap:f<49?Shock:Stand,f<21?-s:s);
                ScPillar(91*s);
                if(f>=24&&f<41)S7Sleep(r*s,-27);
                if(f>49)ScWord(r*s,-27,false,Red);
            }
            NBeam(-97,-45,195);
            if(f>=31)
            {
                Dial(-69,-32,Tw(31,39,2,12),f*45);
                MWPressKit(69,-32,f-40);Ripple(-69,-32,f-39,Gold);
            }
            if(f>=42)
            {
                int h=Tw(42,53,-47,1);
                Figure(8,Skill,f%3,Tw(42,48,-99,-19),h);
                Figure(33,Wave,f%3,Tw(42,48,99,19),h,true);
            }
        }
        void MWRivals(bool group)
        {
            int r=DNTrack(group?79:32,(14,52),(34,52),(48,31),(63,31));
            int drift=Tw(49,63,0,-34);
            int h=DNPeak(43,55,17);
            for(int i=0;i<2;i++)
            {
                int s=2*i-1;
                Act(i==1&&group?3:i,s*r+drift,6-h,f<13?Walk:f<26?(i==0?Special:Wave):f<38?Skill:f<49?Shock:Swing,-s);
                if(f<47)
                {
                    MWBallot(s*(r-12),25,i==0?Ruby:Mint);
                    MWFaith(s*17,9,Tw(9+4*i,29+i*4,3,45)+R(2*Sin(45*f+i*90)),i==0?Rose:Mint);
                    if(i==0&&f>=9){Rune(-r+13,-28,true);GoldCoin(-r+10,-38+f%4,4);}
                }
            }
            MWFliers(5,18);
            int x=Tw(29,46,group?21:98,0)+drift;
            if(group)
            {
                int z=DNTrack(-23,(12,-90),(41,-90),(59,57));
                int lift=DNPeak(1,15,46)+DNPeak(36,62,54);
                Act(1,z,5-lift,f<13?Cruise:f<39?Think:f<56?Dash:Skill,f<12||f>54?-1:1);
                Act(2,x,8-DNPeak(30,46,31),f<28?Look:f<44?Dash:f<49?Grab:Walk,-1);
                if(f>=55){MWPressKit(z-14,5,f-57);MWCameraFrame(drift,5,48,26,f-57);}
            }
            else if(f>=29)Figure(22,f<43?Dash:f<51?Grab:Walk,f<51?f%3:f%8,x,8-DNPeak(29,46,48),true);
            if(f>=46)NSake(drift,12,10,Cream);
        }
        void MWPartners()
        {
            int r=DNTrack(39,(14,23),(32,19),(48,39));
            int y=Tw(20,36,3,-26)-DNPeak(20,36,27)+Tw(44,56,0,29);
            Act(0,-r,3-DNPeak(27,34,8),f<12?Think:f<21?Skill:f<34?Shock:f<44?Flourish:Wave);
            Act(1,r,y,f<14?Treasure:f<22?Walk:f<36?Launch:f<45?Trick:Wave,-1);
            int h=Tw(18,31,0,29)-Tw(44,56,0,29);
            MWTotem(r,25,h);
            if(f<28){NPage(0,7,8,9,Ruby);GoldCoin(0,-12-DNPeak(11,26,24),4);}
            if(f is >=14 and <36)for(int s=-1;s<=1;s+=2)
            {
                int k=R(6*Sin(f*61));
                int v=s<0?-2:y-4;
                Line(s*13,v,-s*(4+k),v,Silk);Disk(-s*(4+k),v,2,Silk);
            }
            if(f>=35)
            {
                int x=Tw(35,51,-6,3),sweep=Tw(35,51,49,14);
                Figure(41,f<52?Walk:Think,f<52?f%8:f%3,x,sweep);
                Line(x+5,sweep,x+15,sweep+21,NWood);ScLeaf(x+16,sweep+21,Gold);
                if(f>=51)NightHeart(0,-22,5,Rose);
            }
        }
        void MWSales()
        {
            int r=DNTrack(44,(12,35),(23,48),(39,54),(50,23));
            Act(0,-r,4-DNPeak(37,50,23),f<17?Yawn:f<32?Nap:f<39?Look:f<50?Launch:Treasure);
            Act(1,r,4,f<16?Walk:f<29?Special:f<41?Skill:f<51?Think:Wave,-1);
            int y=Tw(0,14,35,12)+Tw(30,38,0,29);
            DNTable(0,y,21);
            if(f<34)
            {
                ScTorii(0,y-1,19);NPage(0,y-12,8,9,Ruby);MWFliers(6,8);
            }
            else
            {
                NSake(Tw(34,46,46,-9),7-DNPeak(34,46,17),Tw(33,44,6,19),Cream);
                for(int i=0;i<4;i++)Star(-26+R(17*Cos(90*i+f*10)),-16+R(14*Sin(90*i+f*10)),2,Gold);
            }
        }
        void MWFrog()
        {
            int a=DNTrack(-57,(13,-38),(28,16),(36,7),(58,-56)),b=DNTrack(42,(25,60),(53,25));
            Act(0,a,5-DNPeak(14,28,32)-DNPeak(40,55,26),f<12?Look:f<29?Launch:f<37?Land:f<55?Dash:Treasure,f<37?1:-1);
            Act(1,b,5,f<19?Wave:f<35?Look:f<47?Treasure:Hum,-1);
            NOval(0,31,68,5,Blue);NOval(-10,28,38,4,Mint);
            int u=Tw(13,25,-1,46)-Tw(40,55,0,34);
            ScFrog(u,18-DNPeak(12,27,47)-Tw(17,26,0,13));
            if(f>=31)
            {
                int x=Tw(31,54,45,-66),y=10-DNPeak(31,56,44);
                Stamp(x-6,y-2,".aa.....ii","abaaaaaii","aaaiwwicii","aaaaaai.ii",".aaa....ii");
                if(f>53)NightHeart(a,-20,5,Gold);
            }
        }
        void MWScarf()
        {
            int r=DNTrack(48,(16,21),(39,21),(59,78)),h=DNPeak(38,48,17);
            Act(0,-r,5-h,f<16?Walk:f<21?Land:f<32?Skill:f<40?Stand:f<46?Shock:f<59?Dash:Wave,
                f is >=46 and <59?-1:1);
            int x=DNTrack(48,(16,21),(39,21),(53,40));
            Act(1,x,5,f<13?Look:f<32?Nap:f<44?Trick:Wave,-1);
            if(f is >=18 and <36)Star(x+12,-16,2+f%3,Gold);
            if(f>=13)
            {
                for(int i=0;i<27;i++)Line(x-9+i,6,x-9+i,9,i%4<2?Red:Rose);
                for(int j=0;j<17;j++){int u=x+6+R(3*Sin(7*f+j*20));Line(u,9+j,u+4,9+j,j%4<2?Rose:Red);}
            }
            if(f>=35){ScWord(-r,-23-h,true,Gold);Stamp(-10,-24,"..w","wwwwwwwwww","wwwwwwwwww","..w");}
        }
        void MWPillar()
        {
            int r=DNTrack(33,(13,67),(25,43),(39,66),(56,26));
            Act(0,-r,5-DNPeak(16,31,24),f<13?Walk:f<25?Launch:f<42?Shock:f<55?Walk:Wave);
            Act(1,r,5-DNPeak(22,38,16),f<20?Stand:f<32?Grab:f<42?Skill:f<54?Walk:Wave,-1);
            int x=DNTrack(-18,(14,-49),(28,31),(39,66));
            if(f<41)MWTotem(x,20-DNPeak(14,29,37),37);
            if(f>=35)
            {
                MWTotem(-66,24,Tw(35,44,0,53));MWTotem(66,24,Tw(40,46,34,53));
                int y=Tw(41,52,-62,-34);
                NBeam(-81,y,163);NBeam(-71,y+13,143);NBox(-7,y+2,15,13,Ruby);
                Rune(0,y+9,false);
                Ripple(0,y+8,f-52,Gold,39);
            }
        }
        void MWSplash()
        {
            int a=DNTrack(-37,(14,12),(27,34),(42,-50),(61,-36)),b=DNTrack(29,(12,58),(23,81),(53,28));
            int h=DNPeak(3,23,39),j=DNPeak(15,43,31);
            Act(0,a,5-h,f<21?Cruise:f<30?Skill:f<43?Toss:f<53?Land:Shock);
            Act(1,b,5-j,f<10?Walk:f<33?Launch:f<47?Recover:Wave,-1);
            if(f is >=14 and <42)
            {
                for(int k=0;k<7;k++)Arc(0,6,63+k,49+k,198,342,Spectrum[k]);
                for(int i=0;i<14;i++)
                {
                    int d=(i*3+f)%15,x=b-9-d*6,y=7-j+d*d/7;
                    Line(x,y,x+6,y-2,i%2==0?Cyan:Ice);
                }
            }
            int u=a+13,v=4-h+Tw(30,43,0,18);
            MWPressKit(u,v,f-24);
            if(f>=33)for(int i=0;i<7;i++)S7Bubble(u+R(10*Cos(52*i)),v-(i*11+f*2)%46,2+i%3);
        }
        void MWWatch()
        {
            int a=DNTrack(-32,(14,-60),(46,-66),(61,-23)),b=DNTrack(30,(13,42),(40,64),(60,29));
            Act(0,a,4,f<12?Walk:f<27?Skill:f<43?Shock:f<55?Dash:Think);
            Act(1,b,4-DNPeak(34,46,26),f<18?Stand:f<34?Wave:f<49?Launch:Hum,-1);
            int x=DNTrack(-21,(14,4),(26,4),(44,68),(59,-6)),y=10-DNPeak(37,46,11);
            MWPropeller(x,y-14,6);
            NBox(x-9,y-8,19,14,Navy);NBox(x-7,y-7,15,11,Ice);
            NBox(x-6,y-5,13,5,Velvet);
            for(int s=-1;s<=1;s+=2){Dot(x+s*3,y-3,Rose);Disk(x+s*5,y+8,4,Navy);Dot(x+s*5,y+8,Gold);}
            if(f is >13 and <32)Line(x+8,y,x+14,y-10,Ice);
            if(f>=26)MWCucumber(DNTrack(0,(26,4),(41,84),(58,-16)),5-DNPeak(26,41,39)-DNPeak(41,58,31));
        }
        void MWSpring()
        {
            Act(0,DNTrack(-42,(20,-19),(32,-54),(56,-27)),6-DNPeak(6,25,42)-DNPeak(43,55,17),f<24?Cruise:f<32?Look:f<48?Special:Wave);
            for(int j=-4;j<=4;j++)
            {
                int d=4-Math.Abs(j);
                MWFlower(j*23,31,Tw(d*7,d*7+17,0,j==0?48:10+Math.Abs(j)*5),j==0?Gold:Pink);
            }
            MWSunshade(39,-33,Tw(17,30,3,28));
            MWLeaves(8,24,false);
            if(f>=40)Gem(Tw(40,56,0,-18),10-DNPeak(40,59,44),4,Gold);
            YuukaWithStageParasol(DNTrack(49,(25,26),(38,45),(55,29)),6,f<12?Nap:f<29?Walk:f<47?Skill:Hum,-1);
        }
        void MWToast()
        {
            int r=DNTrack(32,(9,51),(23,21),(33,50),(46,40),(55,26));
            for(int i=0;i<2;i++)
            {
                int s=2*i-1,h=DNPeak(24,37,28-i*9);
                Act(i,s*r,4-h,f<9?Walk:f<22?Treasure:f<28?Special:f<39?Shock:f<50?Skill:Hum,-s);
                NSake(s*(r-10),7-h,10,Cream);
            }
            int angle=DNTrack(0,(21,0),(41,41),(54,0));
            for(int j=0;j<65;j++)Line(70+R(j*Sin(angle)),24-R(j*Cos(angle)),80+R(j*Sin(angle)),24-R(j*Cos(angle)),j%12==0?Gold:NCopper);
            for(int j=0;j<6;j++)Stamp(74+R(54*Sin(angle))+j*2-5,24-R(54*Cos(angle)),"gg","ww","w");
            Ripple(0,4,f-22,Cream,44);
            if(f is >=22 and <43)for(int j=0;j<16;j++)Gem(R(65*Cos(j*47)),13-DNPeak(22,42,14+j*3),2,Ice);
            if(f>=51)Star(72,-41,4,Gold);
        }
    }
}
