using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void CrossCart()
        {
            int x=Rail(-66,(8,-66),(31,13),(34,19),(36,16),(58,16),(63,9));
            int runner=Rail(-27,(7,-27),(29,56),(34,56),(45,-22),(58,-27));
            Act(0,runner,-33-Bound(25,45,12),f<7?Look:f<36?Dash:f<47?Cruise:Hum,f<35?1:-1);
            Act(1,41,11-Bound(17,29,3),f<17?Think:f<34?Trick:f<50?Shock:Hum,-1);
            Act(2,x-32,13-Bound(32,43,17),f<7?Grab:f<35?Dash:f<45?Shock:Look);
            Act(3,88,14-Bound(33,53,17),f<29?Look:f<49?Skill:Hum,-1);
            if(f is >=17 and <37){
                NBox(30,1,2,42,Gold);
                for(int i=0;i<8;i++)NBox(27,5*i,7,5,i%2==0?White:Red);
            }
            LTWagon(x,24,false);
            int skewer=GRun(33,50,48,67);
            Line(skewer,1,skewer,34,NWood);Line(skewer+1,3,skewer+1,34,Gold);
            for(int i=0;i<3;i++){
                int a=32+i*2,b=46+i*2;
                int u=f<a?x-9+9*i:f>=b?skewer:GRun(a,b,9*i+4,skewer);
                int y=GRun(a,b,20,21-i*9)-Bound(a,b,49-i*7);
                Disk(u,y,5,Plum);Disk(u,y,4,i==0?Mint:i==1?White:Pink);Dot(u-1,y-2,White);
                Blink21(u,y,f-b,Gold);
            }
        }
        void CrossBookwall()
        {
            int x=Rail(-94,(7,-94),(21,-31),(22,28),(31,52),(37,52),(46,26),(47,-26),(57,-91));
            bool passing=f is 21 or 22 or 46 or 47;
            Act(0,x,12,f<6?Look:f<29?Dash:f<37?Shock:f<58?Dash:Shiver,
                f<32?1:-1,hide:passing);
            Act(1,91,13-Bound(22,33,15),f<22?Think:f<37?Skill:f<44?Grab:Hum,-1);
            Act(2,-38,-34-Bound(8,20,7),f<9?Think:f<25?Trick:f<39?Hum:Shock);
            Act(3,36,-33-Bound(35,47,9),f<30?Look:f<45?Toss:f<52?Shock:Hum,-1);
            NBox(-16,-38,33,79,NWood);NBox(-14,-37,29,77,Cream);
            for(int j=-3;j<=3;j++)Line(-14,j*10,14,j*10,0xd39266);
            for(int i=-1;i<=1;i+=2)Line(7*i,-37,7*i,39,0xd39266);
            if(f is >=9 and <50){
                int r=Rail(2,(9,2),(16,19),(46,19),(50,5));
                NOval(0,11,17,r+3,Mint);NOval(0,11,15,r,Velvet);
                if(passing)ScStar(0,11,7,Gold);
            }
            int u=Rail(-79,(7,-79),(20,-17),(21,0),(22,17),(31,65),(43,74));
            CrossBook(u,19-Bound(30,43,15),Ruby);
            if(f>30)MoonPlate20(GRun(32,49,32,0),GRun(32,49,-22,10),19);
            if(f>=43)ScStar(GRun(44,50,36,0),GRun(44,50,4,9),7,Gold);
            Blink21(0,6,f-50,Amber);
        }
        void CrossAlmanac()
        {
            int season=Math.Min(3,f/15);
            for(int i=0;i<4;i++){
                int x=i<2?-85+i*37:48+37*(i-2), start=i*15;
                int y=(i is 1 or 2?-17:16)-Bound(start,start+13,19);
                Act(i,x+(i<2?1:-1)*Bound(start,start+14,12),y,
                    f>=59?Hum:season!=i?Look:i==0?Wave:i==1?Skill:i==2?Flourish:Toss,i<2?1:-1);
            }
            for(int i=-2;i<=2;i++)Line(i,37,i,0,i==2?Amber:NWood);
            for(int i=-3;i<=3;i++){
                int x=i*8,y=-18+Math.Abs(i)*4;
                Line(0,10,x,y,NWood);Line(x,y,x+4,y-6,NWood);
                int t=f-i-3;
                if(t<0)continue;
                if(t<42){
                    int c=t<11?Pink:t<26?NLeaf:Amber;
                    Disk(x,y,9,t<26?0x395765:Ruby);Disk(x,y-2,8,c);
                    if(t<11)PSpringBloom(x,y,White);
                    else if(t<26){Disk(x,y,4,Gold);Disk(x,y,2,NWood);}
                    else ScLeaf(x+R(5*Sin(t*26)),y+(t-26)*3,Red);
                }
                else {
                    NOval(x,y-3,6,3,White);Snowflake(x+6,y+(t-42)*3,4);
                }
            }
            NOval(0,39,26,4,f>=45?White:NLeaf);
            if(f>=58){PSpringBloom(0,-25,Rose);Blink21(0,-25,f-58,Pink);}
        }
        void CrossFulcrum()
        {
            int tilt=Rail(0,(18,0),(23,17),(37,17),(43,-16),(57,-16),(62,0));
            int drop=GRun(3,14,-22,0);
            Act(0,-93,10-tilt-Bound(40,58,34),f<13?Grab:f<31?Skill:f<43?Look:f<58?Shock:Recover);
            Act(1,-53,8-tilt-Bound(21,41,39),f<18?Hum:f<25?Launch:f<36?Hover:f<42?Fall:Trick);
            Act(2,0,-20-Bound(6,19,15)-Bound(41,60,23),f<7?Think:f<17?Toss:f<39?Hum:f<55?Shock:Fall);
            Act(3,52,8+tilt-Bound(5,22,31)-Bound(40,58,42),f<8?Look:f<14?Launch:f<23?Fall:f<40?Hum:f<56?Shock:Recover,-1);
            LTStone(0,36+drop);
            for(int j=0;j<5;j++)Line(-80,28-tilt*3/2+j,80,28+tilt*3/2+j,j==0?Gold:j==4?Velvet:NWood);
            for(int j=-2;j<=2;j++)Disk(j*24,30+tilt*j/2,1,Cream);
            Blink21(52,30+tilt,f-22,Gold);Blink21(-53,30-tilt,f-41,Rose);
            if(f is >=27 and <=37)NSake(-33,-24,8,Amber);
        }
        void CrossBlush()
        {
            int a=Rail(-88,(17,-66),(25,-66),(30,-91),(50,-91),(62,-67));
            int u=Rail(90,(24,90),(36,52),(50,52),(62,34));
            Act(0,a,10-Bound(23,38,17),f<15?Think:f<24?Shiver:f<40?Shock:Hum);
            Act(1,-30,-25-Bound(8,25,12),f<8?Think:f<25?Special:f<40?Look:Wave);
            Act(2,30,-23-Bound(15,30,25),f<15?Think:f<26?Launch:f<40?Shock:Hum,-1);
            Act(3,u,12-Bound(28,45,13),f<23?Look:f<38?Dash:f<50?Grab:Hum,-1);
            int x=Rail(-66,(10,-66),(20,-32),(26,-32),(40,33),(54,33),(62,12));
            int y=Rail(16,(9,16),(20,3),(40,20),(62,8))-Bound(24,40,23);
            if(f<23)Ribbon21(-31,-12,x,y,8,Pink);
            if(f is >=15 and <40)LTParasol(29,-2,Bound(20,37,14));
            Mask20(u-19,20,f<40?2:0);
            if(f is >=8 and <41)NightHeart(x,y,8,Mint);
            Blink21(x,y,f-40,Pink);
            if(f>=41){
                for(int i=-1;i<=1;i+=2)NBox(u-20+i*5,22,3,2,Rose);
                NightHeart(x,y-8,6+f%3,Rose);NightHeart(a+17,-12,5,Pink);
            }
        }
        void CrossWhale()
        {
            int boat=Rail(-89,(8,-89),(27,-56),(40,-56),(53,-91));
            int y=Rail(-17,(7,-17),(24,26),(29,26),(41,-30),(54,14),(63,20));
            Act(0,boat,11-Bound(31,51,18),f<10?Look:f<25?Skill:f<37?Grab:f<52?Shock:Wave);
            Act(1,-29,-32-Bound(29,46,13),f<8?Think:f<25?Skill:f<42?Grab:Shock);
            Act(2,18,y,f<10?Wave:f<27?Fall:f<44?Launch:f<56?Grab:Hum,-1);
            Act(3,84,5-Bound(21,43,23),f<8?Look:f<22?Trick:f<39?Skill:Hum,-1);
            LTHull(boat,27,25);LTWaves(42);
            if(f<34){LTArc(-22,-16,18,y+13,Cyan);LTGrandpa(75,-34,f<13);}
            if(f>=25){
                int x=GRun(25,41,62,12), v=y+31;
                PSpringShape(Blue,x+18,v,x+41,v-12,x+38,v-3,x+46,v+4,x+36,v+5);
                NOval(x,v,30,13,Blue);NOval(x,v-2,29,12,Ice);NOval(x-3,v+4,24,7,White);
                Disk(x-18,v-4,2,Navy);Dot(x-19,v-5,White);Arc(x-17,v+2,8,3,20,152,Blue);
                NCloud(x+11,v-6,6,White,Ice);
                for(int i=-1;i<=1;i++)Ribbon21(x-17,v-12,x-17+i*10,v-21-f%4,-6,Cyan);
            }
            NBox(5,y+9,26,10,NWood);NBox(4,y+8,28,3,Gold);NBox(6,y+16,24,2,Cream);
            Blink21(5,31,f-32,Cyan);
        }
    }
}
