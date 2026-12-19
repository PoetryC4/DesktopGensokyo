using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void GTemple(int a,int b)
        {
            int x,y,h,w,d=DNTrack(78,(15,44),(34,44),(44,65),(60,28));
            switch((a,b))
            {
                case (66,67):
                    x=DNTrack(-70,(11,-70),(21,-35),(24,-35),(34,1),(37,1),(46,37),(60,7));
                    y=8-DNPeak(11,21,17)-DNPeak(24,34,23)-DNPeak(37,46,32);
                    int p=DNTrack(-23,(11,-23),(21,12),(24,12),(34,48),(47,48),(56,63));
                    Act(0,x,y,f<11?Stand:f<46?Launch:f<54?Hum:Look);
                    Act(1,p+23,7,f<10?Trick:f<38?Cruise:f<53?Wave:Treasure,-1);
                    if(f<14)Strip20(Tw(1,9,-12,-69),Tw(1,9,8,-7),Cream);
                    if(f<47)DSCake(p,y-2);
                    if(f>=51)DSCake(Tw(51,63,p+8,42),Tw(51,63,7,25));
                    Ripple(47,3,f-44,Gold);if(f>53)ScWord(x+12,-17,false,Rose);
                    break;
                case (67,70):
                    Act(0,-d,8-DNPeak(24,54,24),f<16?Walk:f<30?Skill:f<43?Shock:Shiver);
                    Act(1,d,6,f<22?Think:f<38?Trick:Look,-1);
                    w=DNTrack(22,(27,22),(33,3),(39,22));
                    for(int j=0;j<10;j++){
                        int v=-38+j*7;
                        NBox(-w,v,2*w,6,j%2==0?NWood:Velvet);
                        for(int u=-w+(j%2)*6;u<w;u+=12)Line(u,v,u,v+5,NCopper);
                    }
                    Arc(0,1,9,6,0,360,Cyan);
                    if(f<32)NPage(Tw(5,27,-47,33),1,9,5,Purple);
                    if(f>=36)for(int j=0;j<10;j++){
                        if(f<36+j)continue;
                        NPage(j%2*20-10,j/2*13-30,8,5,j%3==1?Red:Plum);
                    }
                    if(f>40)DNSweat(-d-17,-27);break;
                case (68,69):
                    x=DNTrack(40,(13,0),(25,-76),(41,77),(55,35));
                    y=DNTrack(9,(12,9),(24,-41),(41,-32),(55,-16));
                    int runner=DNTrack(59,(14,44),(24,-25),(31,-25),(43,79),(55,35));
                    Act(0,-d,7,f<12?Look:f<27?Skill:f<44?Shock:Hum);
                    Act(1,runner,7-DNPeak(30,47,25),f<11?Special:f<20?Shock:f<54?Dash:Look,f is >=28 and <=43?1:-1);
                    if(f is >=10 and <28)LTArc(-d+9,5,x,y,Cyan);
                    MoonPlate20(x,y,12,f<54?R(6*Sin(f*53)):0);
                    for(int j=0;j<6;j++)Star(x+R(18*Cos(j*60+f*23)),y+R(9*Sin(j*60+f*23)),j%3,Gold);
                    Ripple(runner,-16,f-55,Gold,31);break;
                case (68,70):
                    x=DNTrack(-43,(14,-43),(27,-93),(33,-93),(46,-36));
                    Act(0,x,10,f<14?Think:f<27?Walk:f<33?Look:f<46?Dash:Treasure,f is >=14 and <31?-1:1);
                    Act(1,47,10-DNPeak(45,57,12),f<19?Skill:f<45?Think:f<56?Shock:Hum,-1);
                    PSpringShape(NWood,-10,26,0,-28,10,26);
                    h=DNTrack(0,(9,0),(23,13),(35,13),(46,-12),(55,4),(61,0));
                    for(int s=-1;s<=1;s+=2){
                        Line(0,-22,s*24,-22+s*h,Gold);
                        Line(s*24,-22+s*h,s*24-8,6+s*h,Cream);Line(s*24,-22+s*h,s*24+8,6+s*h,Cream);
                        MoonPlate20(s*24,6+s*h,12);
                    }
                    Spirit20(-24,-1-h,5,Mint);NightHeart(24,-1+h,6,Rose);
                    if(f>35)DSCake(Tw(36,46,x+11,-27),5-h-DNPeak(36,46,36)-13);
                    Ripple(-24,-14,f-45,Gold);break;
                case (69,70):
                    Act(0,-d,5-DNPeak(7,30,24),f<15?Walk:f<31?Skill:f<51?Look:Hum);
                    Act(1,d,5-DNPeak(28,51,16),f<22?Think:f<40?Wave:f<53?Flourish:Hum,-1);
                    for(int j=0;j<8;j++){
                        if(f<2*j)continue;
                        int ang=45*j+Tw(31,57,0,180);
                        x=Tw(28+j,42+j,Tw(j*2,j*2+12,-59,j*14-49),R(24*Cos(ang)));
                        y=Tw(28+j,42+j,21-DNPeak(j*2,j*2+12,31),R(18*Sin(ang))-10);
                        MoonPlate20(x,y,8,Tw(29,44,0,R(5*Sin(ang))));
                    }
                    if(f>=42){ScStar(0,-10,10,Gold);Ripple(0,-10,f-43,Cyan,48);}
                    break;
                case (59,70):
                    DNTable(0,21,44);
                    for(int i=0;i<2;i++){
                        int s=i==0?-1:1;
                        Act(i,s*(d+8),7-DNPeak(23,55,32),f<13?Walk:f<28?Skill:f<38?Stretch:f<56?Treasure:Sit,-s);
                        for(int j=0;j<10;j++)if(f>2*j+4){
                            NBox(s*12-10,16-j*5,21,5,(j+i)%2==1?Plum:Red);NBox(s*12-7,17-j*5,15,3,Cream);
                        }
                        if(f>=29){
                            x=s*GRun(30,51,35,-35); y=-19-DNPeak(30,51,31-i*20)+Tw(50,61,0,30);
                            if(i==0)DSCake(x,y);else DNDango(x,y);
                        }
                    }
                    Ripple(0,-41,f-38,Pink,29);
                    break;
                case (56,70):
                    Act(0,-d,6,f<16?Walk:f<34?Think:f<45?Shock:Hum);
                    Act(1,d,6-DNPeak(32,55,25),f<18?Treasure:f<30?Skill:f<50?Fall:Shiver,-1);
                    LTGrandpa(-d,-33,f<14);
                    NPage(0,9,24,14,Navy);
                    if(f>=22)LTHand(-d,-25,1,Tw(22,40,20,-36),0,Pink);
                    for(int j=0;j<7;j++){
                        if(f<26+j*2||f>52+j*2)continue;
                        NPage(GRun(26+j*2,52+j*2,15,-101),2-DNPeak(26+j*2,52+j*2,42+j*4),8,10,Lilac);
                    }
                    break;
                case (70,71):
                    Act(0,-d,6-DNPeak(41,55,20),f<18?Walk:f<38?Think:f<55?Skill:Hum);
                    Act(1,d,7,f<22?Treasure:f<38?Trick:Look,-1);
                    h=Tw(20,29,0,56); NPage(0,2,26,19,Navy); NBox(-24,-15,49,35,Night);
                    if(f<26){
                        PSpringShape(Red,-19,12,0,-11,19,12); NBox(-14,6,29,10,Gold);
                        NBox(-5,9,11,7,NWood); Line(-15,4,15,4,Cream);
                    }else{
                        PSpringStroke(Gold,-12,15,0,-2,12,15); Arc(0,-2,13,13,0,360,Cream);
                        for(int j=0;j<7;j++)Disk(R(13*Cos(j*51+f*9)),-2+R(13*Sin(j*51+f*9)),3,Spectrum[j]);
                    }
                    if(f is >=20 and <29)Leaf20(28-h,2,Mint);
                    if(f>=40)MWSeal(-15,11-DNPeak(40,52,37),false);
                    Ripple(-15,11,f-52,Red);break;
                case (0,71):
                    bool twin=f is >=15 and <44;
                    Act(0,-d,6-DNPeak(35,51,18),f<20?Idle:f<34?Think:f<50?Skill:Hum);
                    Act(1,d,6,f<15?Trick:f<44?Think:f<54?Shock:Treasure,-1,hide:twin);
                    if(twin){
                        NOval(d+14,12,13,8,NWood);NOval(d+21,11,4,6,Velvet);
                        Figure(0,Think,f%3,d,6,true);
                    }
                    if(f is >=10 and <19 or >=40 and <48)NCloud(d,4,17,Cream,Cyan);
                    Leaf20(d,-18-DNPeak(30,54,32),NLeaf);Ripple(d,4,f-43,Mint,32);
                    if(f>=48){Bottle(Tw(48,59,d-9,0),18-DNPeak(48,59,24),Gold);NSake(-17,19,8,Cream);}
                    break;
                case (53,72):
                    x=DNTrack(-63,(17,-23),(39,-23),(52,-17));
                    Act(0,x,7,f<17?Cruise:f<34?Grab:f<47?Shock:Hum);
                    Act(1,d,7,f<19?Treasure:f<40?Look:f<51?Wave:Hum,-1);
                    int off=DNTrack(11,(19,11),(40,5),(49,0));
                    Mask20(Tw(9,21,d-12,x+off),Tw(9,21,9,0)-DNPeak(9,21,34),0);
                    Mask20(d-Tw(47,57,16,0),Tw(47,57,14,0),f<47?3:0);
                    Ripple(x,0,f-49,Pink,27);if(f>=55)NightHeart(4,-29,7,Rose);break;
                case (0,72):
                    int t=GRun(6,54,0,360),late=GRun(13,54,0,360);
                    Act(0,-R(54*Cos(late)),R(25*Sin(late)),f<13?Look:f<53?Walk:Flourish,Sin(late)>=0?1:-1);
                    Act(1,R(54*Cos(t)),-R(25*Sin(t)),f<6?Wave:f<53?Walk:Flourish,Sin(t)>=0?-1:1);
                    for(int j=0;j<24;j++)if(f>j*2+4)Blossom(R(64*Cos(j*15)),20-R(27*Sin(j*15)));
                    if(f<34)Mask20(0,-11,3);else Mask20(0,-11,0);
                    Ripple(0,-11,f-52,Rose,52);break;
                default:throw new InvalidDataException($"Unexpected pairing {a}/{b}");
            }
        }
    }
}
