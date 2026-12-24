using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void GPrank()
        {
            int x=DNTrack(10,(16,10),(29,82),(43,28),(54,0));
            int h=DNTrack(17,(27,8),(42,-22),(54,-39),(61,-35));
            int u=DNTrack(-37,(18,-37),(30,23),(47,3),(53,0));
            int v=DNTrack(-83,(27,-53),(46,0));
            bool hidden=f is >=16 and <34;
            Act(0,x,h,f<14?Look:f<29?Dash:f<37?Grab:f<51?Launch:Shock,f<34?1:-1,hide:hidden);
            Act(1,u,Tw(31,48,20,1),f<11?Think:f<31?Skill:f<46?Cruise:Grab);
            Act(2,v,Tw(24,42,14,41),f<19?Treasure:f<42?Dash:f<54?Grab:Shock);
            if(hidden)Roll19(62,Dash,f%3,x,h,0,true,Gold);
            if(f<20){
                int r=Tw(1,13,34,9);
                ScStar(v+15,-8,8,Cyan);
                for(int i=0;i<12;i++)Star(v+28+i*12,-8,i%2,Ice);
                Arc(84,-8,r,r,0,360,Gold);Arc(84,-8,r+3,r+3,0,360,Cyan);
            }
            if(f is >=11 and <=29)GEcho(u+10,10,1,Ice,f-11);
            Ripple(11,9,f-15,Gold);Ripple(81,5,f-30,Gold);
            if(f<37)DNTable(83,11,21);
            int sweetX=f<29?83:f<51?x-13:GRun(51,63,-13,-52);
            int sweetY=f<29?1:f<51?h:Tw(51,63,-39,47);
            PSpringShape(Rose,sweetX-11,sweetY-5,sweetX+11,sweetY+5,sweetX+11,sweetY-5,sweetX-11,sweetY+5);
            Spirit20(sweetX,sweetY,6,Gold);
            if(f>=55)for(int i=-1;i<=1;i++)ScWord(15,38*i-8,false,Rose);
        }
        void GFlower(bool raid)
        {
            int lead=raid?2:1;
            // The fairies take the upper lane on their way back. Lily cuts
            // through the lower one, scattering a trail of fresh flowers.
            // Open a gap for the parasol, then turn back in formation.
            int Mark(int i) => raid ? i switch { 0=>14, 1=>44, _=>96 } : 25+i*34;
            for(int i=0;i<3;i++){
                int x=DNTrack(-48+i*40,(18-i*3,Mark(i)),(26,Mark(i)),(42,-87+i*34),(55,(i-1)*40));
                int y=DNTrack(8,(21,6),(30-i*2,-34),(42,-30),(55,12));
                Act(lead+i,x,y,f<16?Dash:f<26?Shock:f<48?Cruise:f<55?Fall:Grab,f is >=23 and <45?-1:1);
                if(i==2 && f<51){
                    NSake(x+6,y+10,12,Gold);
                    if(raid)JSunflower(x+8,y+3,7,f*9);else Blossom(x+8,y+3);
                }
            }
            Act(0,DNTrack(-93,(24,-14),(32,56),(52,-83)),DNTrack(15,(21,14),(27,24),(50,24),(56,12)),f<8?Look:f<50?Dash:Wave,f<31?1:-1);
            for(int j=0;j<13;j++)if(f>8+2*j){
                int x=j*15-90,y=38+R(5*Sin(j*24));
                Line(x,y,x-1,y+10,NLeaf);
                if(raid && j%3==0)JSunflower(x,y,7,f*4);else Blossom(x,y);
            }
            if(raid){
                int x=DNTrack(94,(11,94),(17,70),(26,70),(36,94),(49,84));
                int y=Tw(14,26,-39,42)-Tw(36,51,0,32);
                Act(1,x,y,f<11?Think:f<29?Approach:f<45?Skill:Wave,-1);
                MWSunshade(x,y-25,Tw(10,22,7,26)-Tw(35,46,0,10));
                if(f is >=16 and <29)for(int j=0;j<3;j++)ScWord(Mark(j),-18,false,Rose);
            }
            else if(f>38)for(int i=0;i<7;i++)Blossom(15*i-46,-49+((f+i*3)%23));
        }
        void GSkirmish(bool six)
        {
            int start=six?2:0;
            for(int i=0;i<cast.Length;i++){
                int x=(2*i+1-cast.Length)*19;
                int h=DNPeak(12+i*2,41+i*2,38+(i%2)*12);
                int u=six?x+DNPeak(12,46,i switch {0=>14,1=>7,2=>0,3=>-7,4=>-14,_=>-21}):x;
                int y=19-(six && i==0?0:h);
                Act(i,u,y,f<12?Look:f<27?Skill:f<39?Dash:f<48?Shock:six?Sit:Hum,i<cast.Length/2?1:-1);
                if(six && f>48)GIcy(x+(i<3?11:-11),32,Spectrum[i]);
                if(i>=start && i<start+3 && f<40)FinaleToken(62+i-start,u,y-22,f%3);
            }
            int extent=Tw(10,29,5,87);
            if(f<53)for(int j=0;j<7;j++)
                Arc(0,28,extent,extent*2/3+j*2,181,359,Spectrum[j]);
            if(six){
                if(f<42){
                    int x=GRun(11,35,78,0);
                    Facet(-x,5-DNPeak(11,35,24),9,Cyan);Flame(x,5-DNPeak(11,35,24));
                    GIcy(0,12,Ice);
                }
                Ripple(0,4,f-36,Rose,55);
                for(int j=0;j<7;j++)if(f>36 && f<53)Music20(j*22-66,14-DNPeak(36,55,28+j%3*11),Spectrum[j]);
            }else{
                int x=Tw(8,32,64,1);Flame(x,-17-DNPeak(8,32,31));
                if(f>=32){
                    NBox(-41,-62,83,19,Blue);
                    for(int j=0;j<4;j++)NBox(-12,-62+j*5,54,3,Rose);
                    for(int j=0;j<6;j++)Star(-36+j%3*9,-57+j/3*8,2,Cream);
                    for(int j=0;j<4;j++)Ripple(38*j-57,4,f-34-j*4,Spectrum[j],26);
                }
            }
        }
        void GScoop()
        {
            int t=GRun(16,50,0,360);
            for(int i=0;i<3;i++){
                int a=120*i+180+t;
                int x=R(80*Cos(a)),y=R(32*Sin(a));
                int to=i==0?-58:i==1?0:58;
                x=Tw(0,16,to,x);y=Tw(0,16,5,y);
                x=Tw(50,58,x,to);y=Tw(50,58,y,9);
                int face=f<16||f>54?(i==2?-1:1):Sin(a)>0?-1:1;
                Act(i,x,y,f<12?Look:f<16?(i==1?Shock:Treasure):f<51?Dash:i==1?Hum:Fall,face);
                if(f<51){
                    if(i==0)MWPressKit(x+face*12,y+6,f-12);
                    if(i==1)Stick20(x+face*12,y,12,-44,Ice);
                    if(i==2)Phone20(x+face*11,y+4);
                }
            }
            if(f<17)MWCameraFrame(0,4,21,25,f-12);
            if(f>48){
                MWNews(0,-31,true);
                for(int j=0;j<12;j++)Disk(-14+j,-23-R(8*Sin(j*10)),j<9?4:3,j<8?Ice:White);
                Ripple(0,-31,f-50,Gold,33);
            }
        }
        void GReverse()
        {
            // Only Seija is rasterized into the upside-down prop layer. The
            // two real partners can be any rehearsed pairing.
            int x=DNTrack(0,(8,-28),(16,22),(25,75),(34,90),(51,-90),(61,-85));
            int y=DNTrack(14,(25,14),(35,-33),(50,-33),(59,16));
            Act(2,x,y,f<18?Trick:f<25?Look:f<58?Dash:Shock,f<10||f is >=28 and <56?-1:1,hide:f is >=28 and <=55);
            if(f is >=28 and <=55){
                Roll19(78,Dash,f%3,x,y,Tw(28,34,0,180)+Tw(50,56,0,180));
                for(int j=-5;j<=5;j++)NBeam(j*20-9,-56,18);
            }
            for(int i=0;i<2;i++){
                int s=i==0?-1:1;
                int u=DNTrack(s*58,(19,s*58),(27,s*18),(37,42+i*38),(58,-50+40*i));
                int v=DNTrack(15,(35-i*3,15),(42-i*3,-24),(51,-24),(58,16));
                Act(i,u,v,f<13?Idle:f<20?Shock:f<27?Skill:f<33?Look:f<58?Dash:Grab,f<24?-s:f<36?1:-1);
                if(f>7+i*5&&f<25)ScWord(u,-14,f<16+i*3,i==0?Gold:Rose,2);
            }
            if(f is >=20 and <28)LTArc(-21,-8,21,-8,Cyan);
            Ripple(-70,17,f-54,Gold,37);
        }
    }
}
