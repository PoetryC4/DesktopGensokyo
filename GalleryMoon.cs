using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void GQuilt(int x,int y)
        {
            NOval(x,y+13,24,10,Night);
            NBox(x-20,y+1,41,14,Purple);NBox(x-21,y,43,5,Cream);Line(x-20,y+4,x+20,y+4,Rose);
            for(int i=-2;i<=2;i++)Star(x+i*8,y+9+i%2*3,2,Gold);
        }
        void GMoon(int a,int b)
        {
            int x,y,d=DNTrack(72,(17,39),(34,39),(43,52),(58,23));
            switch((a,b))
            {
                case (83,84):
                    x=DNTrack(-74,(13,-16),(24,-67),(31,-67),(46,-15),(57,-41));
                    Act(0,x,10,f<24?Walk:f<31?Look:f<46?Dash:f<57?Grab:Hum,f is >=13 and <34?-1:1);
                    Act(1,d,10-DNPeak(16,28,14),f<15?Look:f<26?Special:f<46?Treasure:Hum,-1);
                    Mallet20(x-12,8,f<36?-93+R(15*Sin(25*f)):Tw(40,58,-90,-166));
                    DNDango(DNTrack(56,(7,56),(28,-40),(36,-40),(41,5),(55,-29)),9-DNPeak(31,45,31));
                    if(f>=45){Ripple(-21,7,f-45,Pink);NightHeart(0,-24,Tw(46,55,2,7),Rose);}
                    break;
                case (26,84):
                    Act(0,-d,4-DNPeak(15,33,19),f<12?Walk:f<28?Treasure:f<46?Think:Wave);
                    Act(1,d,5-DNPeak(25,36,24),f<17?Look:f<33?Skill:f<43?Grab:Hum,-1);
                    DNTable(0,19,36);
                    hagglingSign(Tw(36,52,14,-35),f>=36);
                    if(f<36)GoldCoin(0,7-R(8*Sin(f*27)),6);
                    if(f>=45)for(int j=-2;j<=2;j++)DNDango(j*14,9-DNPeak(47+j,59+j,11));
                    break;
                case (29,85):
                    x=DNTrack(82,(24,32),(36,-3),(56,17)); y=5-DNPeak(8,36,27);
                    Act(0,-38,9,f<8?Treasure:f<22?Yawn:f<39?Shiver:Nap);
                    Act(1,x,y,f<19?Cruise:f<35?Trick:f<49?Grab:Wave,-1);
                    if(f<19)Phone20(-24,15,true);
                    for(int j=0;j<6;j++)if(f>3+j*2 && f<29+j*2){
                        int u=Tw(16+j*2,29+j*2,-35,x-9),v=Tw(3+j*2,16+j*2,5,-26)-DNPeak(15+j,30+j,8);
                        NCloud(u,v,5,Velvet,Plum);
                    }
                    GQuilt(Tw(25,46,36,-38),Tw(25,46,44,9));
                    if(f>=36){
                        int r=Tw(36,48,9,38);
                        Arc(-38,5,r,r,-90,270,Lilac);
                        for(int j=0;j<12;j++)Star(-38+R(r*Cos(j*30+f*3)),5+R(r*Sin(j*30+f*3)),j%3,Cream);
                    }
                    if(f>=46)LotusBud(-38,-21,Tw(46,56,2,10));
                    break;
                case (27,86):
                    Act(0,-d,5-DNPeak(31,43,22),f<16?Walk:f<34?Grab:f<47?Shock:Stand);
                    Act(1,d,6,f<18?Skill:f<38?Treasure:Wave,-1);
                    for(int j=0;j<6;j++)
                        NPage(Tw(8+j*3,24+j*3,d-14,13-d),14-j*2-DNPeak(8+j*3,24+j*3,35),12,6,Blue);
                    x=Tw(22,39,16,-29);y=Tw(21,41,8,-35)+Tw(41,57,0,38);
                    NightHeart(x,y,5,Rose);Ripple(-30,-32,f-39,Pink);
                    if(f>=46)NFeather(0,-18,24*f,15,Ice);
                    break;
                case (35,86):
                    Act(0,-d,6-DNPeak(27,46,18),f<14?Walk:f<32?Skill:f<44?Shock:Think);
                    Act(1,d,6,f<18?Look:f<45?Treasure:f<53?Wave:Hum,-1);
                    NPage(-18,3,16,Tw(10,45,8,45),Plum);NPage(18,4,15,Tw(8,43,37,10),Night);
                    if(f<42)NFeather(18+R(7*Sin(f*37)),Tw(8,42,-27,6),-53,14,White);
                    else{
                        NBox(4,-5,28,19,Cream);PSpringStroke(NLeaf,9,4,16,10,Tw(42,49,16,27),Tw(42,49,10,-2));
                        Ripple(18,4,f-49,Mint);
                    }
                    break;
                case (87,88):
                    x=DNTrack(-92,(16,-3),(19,4),(24,-14),(41,-14),(54,-33));
                    Act(0,x,5-DNPeak(17,30,18),f<16?Dash:f<31?Shock:f<47?Grab:Hum);
                    Act(1,d,5,f<20?Look:f<41?Wave:f<51?Skill:Hum,-1);
                    y=DNTrack(-2,(12,-2),(19,-33),(42,-24),(56,-4));
                    FinaleToken(87,x+DNTrack(14,(13,14),(21,-3),(42,-3),(55,13)),y,f%3);
                    if(f is >=22 and <47){
                        LTHand(d-8,6,-1,x+8,-16,Pink);NPage(x+11,-8+R(5*Sin(f*43)),5,6,Ice);
                    }
                    Ripple(x,-27,f-18,Gold,25);if(f>=50)NightHeart(0,-27,7,Rose);break;
                case (4,87):
                    for(int i=0;i<2;i++){
                        int s=i==0?-1:1;
                        Act(i,s*d,8-DNPeak(12+i*6,38+i*6,26),f<9?Look:f<18?Special:f<37?Dash:f<49?Shock:Sit,-s);
                        int t=GRun(8,44,0,540);
                        x=s*R(67*Cos(t));y=s*R(34*Sin(t))-5;
                        if(f<44){
                            if(i==0)Facet(x,y,11,Cyan);else Flame(x,y);
                            GEcho(x,y,-s,i==0?Cyan:Gold,f%9);
                        }else if(f<53)NCloud(s*24,0,13,White,Cyan);
                        else GIcy(s*(d-10),16,i==0?Cyan:Rose);
                    }
                    Ripple(0,0,f-45,Ice,56);break;
                case (88,89):
                    Act(0,-d,3-DNPeak(39,56,19),f<12?Walk:f<31?Think:f<42?Grab:f<52?Shock:Hum);
                    Act(1,d,4,f<13?Skill:f<31?Treasure:f<42?Wave:Hum,-1);
                    DNTable(0,22,37);TeaCup(-23,16);TeaCup(24,16);
                    x=Tw(8,34,d-17,-1); y=3-DNPeak(14,36,17);
                    for(int j=0;j<2;j++)Globe20(d+R(23*Cos(f*8+j*180)),-19+R(13*Sin(f*8+j*180)),7,2*j);
                    Globe20(x,y,16,1);
                    if(f>=35)PSpringStroke(NWood,x-12,y-10,x-6,y-3,x-1,y-7,x+6,y+3,x+12,y-3);
                    if(f>41){Bunny(0,Tw(41,53,1,-21)-DNPeak(42,58,22));Ripple(0,-5,f-42,Gold,36);}
                    break;
                case (87,89):
                    x=DNTrack(-89,(20,-5),(27,-19),(49,-19),(57,-33));
                    Act(0,x,9-DNPeak(12,26,29),f<20?Dash:f<39?Wave:f<51?Shock:Hum);
                    Act(1,d,8,f<16?Look:f<36?Skill:f<55?Wave:Hum,-1);
                    FinaleToken(87,x-16,-3-DNPeak(12,26,29),f%3);
                    for(int j=0;j<3;j++){
                        int u=Tw(11+j*4,35+j*3,d+R(20*Cos(j*120+f*15)),x+(j-1)*15);
                        int v=Tw(11+j*4,35+j*3,7+R(24*Sin(j*120+f*15)),-26-6*(j%2))-DNPeak(11+j*4,35+j*3,27);
                        Globe20(u,v,j==1?8:6,j);
                    }
                    if(f is >=36 and <54)LTHand(d-7,3,-1,x+R(5*Sin(f*44)),-11,Pink);
                    Ripple(x,-28,f-44,Gold,34);break;
                default: throw new InvalidDataException($"Unexpected pairing {a}/{b}");
            }

            void hagglingSign(int v,bool closed)
            {
                if(closed){NPage(0,v,23,12,Ruby);NBox(-21,v-10,43,21,Amber);}
                Strip20(-13,v,Cream);DNDango(13,v);
            }
        }
    }
}
