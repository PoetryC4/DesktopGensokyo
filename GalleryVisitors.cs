using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void GParley()
        {
            // Advance in two rows so Junko can cross above both teams
            // without crossing the other five faces.
            int gap=Tw(0,14,22,0);
            for(int i=0;i<6;i++){
                if(i==4){
                    Act(4,GRun(10,55,75,-88),-31,f<10?Look:f<55?Cruise:Wave,-1);
                    continue;
                }
                int x=i switch{0=>-92-gap/3,1=>-55-gap/2,2=>-18-gap,3=>29+gap,_=>79+gap/2};
                int y=16-DNPeak(14+i,27+i,11)-DNPeak(41+i,52+i,13);
                Act(i,x,y,f<14?Walk:f<26?(i<2?Shiver:Skill):f<46?(i==3?Wave:Treasure):i<3?Sit:Hum,i<3?1:-1);
                if(i<2 && f>=19){
                    if(i==0)Bottle(x+13,y+8,Mint);
                    else DNDango(x+12,y+8);
                }
                if(i==3)FinaleToken(87,x+13,y-14,f%3);
                if(i==5)for(int j=0;j<3;j++)
                    Globe20(x+R(25*Cos(j*120+f*11)),y+R(22*Sin(j*120+f*11)),7,j);
            }
            int v=DNTrack(36,(11,36),(22,-8),(45,-8),(57,35));
            Line(0,v,0,37,NWood);Disk(0,v,10,Red);Disk(0,v,7,Cream);Line(-6,v-6,6,v+6,Ruby);
            if(f>40 && f<55)DNSweat(-33,-11);
        }
        void GWatch()
        {
            for(int i=0;i<4;i++){
                int x=i*53-78,y=10-DNPeak(31+i*3,46+i*3,20);
                if(i==0)y=13;
                Act(i,x,y,f<14?(i==0?Nap:Look):f<35?(i==0?Yawn:Skill):f<49?Shock:Nap,i<2?1:-1);
                if(i==0||f>42+i*3)GQuilt(x,13);
                if(i>0 && f<35){
                    if(i==1)NPage(x+11,21,13,11,Plum);
                    if(i==2)LotusBud(x+4,19,9);
                    if(i==3)Globe20(x-12,22,8,2);
                    Music20(x,-14-R(6*Sin(i*55+f*17)),Gold);
                }
                if(f>21+i*4){
                    int v=Tw(21+i*4,41+i*4,-11,-41);
                    S7Bubble(x,v,13);
                    if(i==0)Crescent(x,v,9);else Music20(x,v+3,Spectrum[i+2]);
                }
            }
            for(int j=0;j<10;j++)if(f>20+j*2)Star(-94+21*j,-24+R(10*Sin(f*13+j*41)),j%3+1,Lilac);
        }
        void GSelfie()
        {
            int d=Tw(6,36,81,32);
            int h=DNPeak(18,39,29);
            Act(0,-d,13-DNPeak(28,42,10),f<14?Think:f<26?Walk:f<44?Grab:Shock);
            Act(1,d,13-h,f<11?Look:f<29?Cruise:f<44?Grab:Hum,-1);
            Act(2,0,4,f<16?Treasure:f<35?Skill:f<46?Look:Wave,-1);
            if(f is >=10 and <=37){
                Gap(0,-31,Tw(10,22,2,19));Spirit20(0,-31,8,Purple);
                LTRibbon(11,9,d-8,5,Red);
            }
            DSCake(Tw(25,44,0,-21),21);
            if(f<47){
                Phone20(0,36);
                int count=(47-f+14)/15;
                for(int i=0;i<count;i++)Disk(-4*(count-1)+8*i,-49,3,Gold);
            }
            MWCameraFrame(0,0,62,41,f-46);
            if(f>=46){Ripple(0,20,f-46,Gold,53);NightHeart(0,-30,Tw(46,57,2,8),Rose);}
        }
        void GStall()
        {
            int d=DNTrack(88,(16,55),(28,33),(39,52));
            Act(0,0,8-DNPeak(22,38,19),f<15?Stand:f<26?Look:f<37?Shock:f<52?Grab:Wave);
            Act(1,-d,9,f<18?Walk:f<31?Treasure:f<49?Skill:Hum);
            Act(2,d,9,f<18?Cruise:f<30?Wave:f<46?Grab:Hum,-1);
            if(f>=22){
                int x=Tw(22,34,31,0),y=Tw(22,34,20,12);
                PSpringShape(White,x-8,y-6,x+8,y-6,x+12,y+12,x-12,y+12);
                NightHeart(x,y+3,4,Rose);
            }
            int v=Tw(13,27,51,26);
            DNTable(0,v,78);NPage(-d+9,v-8,12,7,Rose);
            NBox(-d+8,v-13,3,10,Red);NBox(-d+4,v-10,11,3,Red);
            for(int j=0;j<3;j++)DNDango(d-16+j*12,v-11);
            if(f>33){
                int h=Tw(34,47,-11,-40);
                NBeam(-80,h,161);
                for(int j=-3;j<=3;j++){
                    NBox(j*22-10,h+4,20,10,j%2==0?Red:Plum);
                    Star(j*22,h+8,3,Cream);
                }
                Lantern(-77,h+19);Lantern(78,h+19);
            }
        }
    }
}
