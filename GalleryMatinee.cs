using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        // Fixed seats in the full shows have character-specific gags. Reblock
        // the short versions around the actual lead, including the hand-offs.
        void GMatinee(Chase play)
        {
            var ids=play.Ids;
            int n=ids.Length;
            int lane(int i)=>-92+i*184/(n-1);
            int seat(int id)=>lane(Array.IndexOf(ids,id));
            switch(play.Key){
                case "dawn":
                    LTSutraShort();
                    break;
                case "council":
                    for(int i=0;i<n;i++){
                        int x=lane(i);
                        int h=DNPeak(11+2*i,31+2*i,17)+DNPeak(54,63,9);
                        Act(i,x,7-h,f<9?Look:f<39?Skill:f<53?Stand:Hum,x<=0?1:-1,f is >=39 and <53?0:-1);
                        if(f is >=39 and <53)continue;
                        if(ids[i]==66)Strip20(x+9,-7-h,Cream);
                        if(ids[i]==67)NPage(x,18-h,11,6,Plum);
                        if(ids[i]==68)LTArc(x,-19-h,0,-32,Ice);
                        if(ids[i]==69)MoonPlate20(x,-19-h,10,R(4*Sin(f*31)));
                    }
                    Stick20(seat(70)-13,11,13,Tw(31,39,-70,-166),Gold);
                    Ripple(seat(70)-22,9,f-38,Gold,38);
                    LTFruit(GRun(4,63,-83,87),34-DNPeak(37,53,10));
                    break;
                case "fairies":
                    for(int i=0;i<n;i++){
                        int x=lane(i);
                        int y=10-DNPeak(9+i*3,37+i*3,24+6*(i%3));
                        Act(i,x,y,f<9?Look:f<24?Skill:f<38?Dash:f<49?Shock:Sit,x<0?1:-1);
                        if(f>=49)GIcy(x+(x<0?12:-12),25,Spectrum[i]);
                        else if(ids[i]>=62)FinaleToken(ids[i],x,y-22,f%3);
                        else if(ids[i]==4)Facet(x,y-23,8,Cyan);
                        else Blossom(x,y-23);
                    }
                    for(int j=0;j<7;j++)Arc(0,24,Tw(7,33,5,89),36+2*j,183,357,Spectrum[j]);
                    if(f<44)GIcy(0,14-DNPeak(6,43,40),Ice);
                    Ripple(0,9,f-40,Gold,41);
                    break;
                case "moon":
                    for(int i=0;i<n;i++){
                        int x=lane(i),id=ids[i];
                        int h=DNPeak(21+i,43+i,20);
                        if(id==88){
                            Act(i,GRun(11,52,85,-81),-36,f<11?Look:f<52?Cruise:Wave,-1);
                            continue;
                        }
                        Act(i,x,13-h,f<13?Walk:f<27?Shiver:f<46?Treasure:id<87?Sit:Hum,id<87?1:-1);
                        if(id==27 || id==83)Bottle(x+12,23-h,Mint);
                        if(id==84)DNDango(x+12,20-h);
                        if(id==86){Disk(x,27-h,8,Red);NBox(x-5,26-h,11,3,Cream);}
                        if(id==87)FinaleToken(87,x-13,-3-h,f%3);
                        if(id==89)for(int j=0;j<3;j++)
                            Globe20(x+R(22*Cos(f*7+j*120)),9-h+R(20*Sin(f*7+j*120)),5,j);
                    }
                    Ripple(-33,-28,f-44,Gold);
                    break;
                default:throw new InvalidDataException(play.Key);
            }

            void LTSutraShort()
            {
                for(int i=0;i<n;i++){
                    int x=lane(i),id=ids[i];
                    Act(i,x,9-DNPeak(33+i,52+i,15),f<10?Look:f<31?(id==65?Hum:Sit):f<46?Shock:Wave,
                        x<=0?1:-1,hide:id==60 && f is >=10 and <34);
                    NOval(x,30,16,4,id==60?Purple:Gold);
                    if(id==54)LTRods(x+6,15,30);
                    if(id==55)LTParasol(x,-22,7);
                    if(id==56)LTGrandpa(x,-36,f<29);
                    if(id==57)NLeafBoat(x,32,9);
                    if(id==58)LTTower(x+11,14,true);
                    if(id==60 && f is >=10 and <34){NOval(x,26,13,5,Rose);LTEye(x,26,4);}
                }
                GoldCoin(seat(59),21,7);Stick20(seat(59)-9,19,7,f%8<4?0:-51,NWood);
                GEcho(seat(65)-14,4,-1,Mint,f-18);
                for(int j=0;j<11;j++)if(f>=17+j*2)
                    Music20(90-j*17,-24+R(8*Sin(f*19+j*36)),Spectrum[j%7]);
            }
        }
    }
}
