using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        // Separate the still cel at the scarf. The body keeps its original
        // foot anchor while the head gets its own bounce, without scaling.
        void GBorrowHead(int slot,int body,int foot,int head,int top,int face=-1)
        {
            Act(slot,body,foot,Grab,face,hide:true);
            using var cel=Effects.Paint(74,Stand,0);
            NOval(body,foot,8,3,Velvet);NOval(body,foot,7,2,Ruby);
            for(int j=0;j<44;j++)for(int i=0;i<36;i++)
            {
                var c=cel.GetPixel(2*i,2*j);
                if(c.A==0)continue;
                bool upper=j<22;
                Dot((upper?head:body)+face*(i-18),(upper?top:foot)+j-22,c.ToArgb()&0xffffff);
            }
            NOval(head,top-1,8,2,Navy);Line(head-6,top-1,head+6,top-1,Red);
            Ribbon19(head,top,head+face*13,f*29,Red,Rose);
        }
        void GStrings(int x,int y,bool lute)
        {
            if(lute){
                Line(x,y,x+9,y-14,NWood);Line(x+1,y,x+10,y-14,Amber);
                NOval(x,y,7,8,NWood);NOval(x,y,6,7,Gold);NOval(x,y+2,4,3,Amber);
                for(int j=0;j<3;j++)Line(x+j-2,y+4,x+j+8,y-14,Cream);
            }else{
                PSpringShape(NWood,x-15,y,x+10,y-8,x+15,y+1,x-10,y+9);
                for(int j=0;j<5;j++)Line(x-13+j,y+j*2,x+10+j,y+j*2-7,j%2==0?Cream:Amber);
            }
        }
        void GLake(int a,int b)
        {
            int d=DNTrack(76,(19,39),(34,39),(42,62),(57,31)),x,y,h;
            switch((a,b))
            {
                case (24,73):
                    Act(0,-d,4,f<13?Walk:f<24?Treasure:f<40?Shock:Wave);
                    y=DNTrack(4,(15,4),(22,41),(40,41),(54,10));
                    Act(1,d,y,f<14?Idle:f<22?Shock:f<47?Shiver:Hum,-1,hide:y>12);
                    if(y>12){
                        using var cel=Effects.Paint(73,Look,0);
                        for(int j=0;j<44 && y+j-22<=17;j++)for(int i=0;i<36;i++){
                            var c=cel.GetPixel(2*i,2*j);
                            if(c.A!=0)Dot(d-i+18,y+j-22,c.ToArgb()&0xffffff);
                        }
                    }
                    LTWaves(17);
                    if(f<32){Skewer(-d+14,7);Flame(-d+14,20);}
                    else {x=Tw(32,57,-d+13,d-17);Blossom(x,4);Line(x,8,x-4,18,NLeaf);}
                    Ripple(39,18,f-18,Cyan);Ripple(29,14,f-52,Pink);break;
                case (55,74):
                    x=DNTrack(56,(13,56),(32,-41),(50,6));
                    y=14-DNPeak(13,32,45)-DNPeak(32,50,56)-Tw(14,26,0,21)+Tw(36,50,0,21);
                    Act(0,-41,18-DNPeak(23,38,9),f<12?Look:f<26?Skill:f<35?Grab:f<51?Launch:Wave);
                    if(f is >=13 and <51)GBorrowHead(1,Tw(30,45,56,6),14,x,y);
                    else Act(1,x,14,f<13?Stretch:Hum,-1);
                    LTParasol(-41,-7+DNPeak(30,37,7),4);
                    Ripple(-41,-8,f-31,Rose);Ripple(6,7,f-50,Gold);break;
                case (25,75):
                    NMoon(0,-32,Tw(0,16,6,22));
                    for(int i=0;i<2;i++){
                        int s=i==0?-1:1;
                        Act(i,s*d,9-DNPeak(32+i*3,49+i*3,18+i*7),f<16?Walk:f<29?Grab:f<47?Shock:Hum,-s);
                        x=s*d+Tw(30,59,0,112);y=-8-DNPeak(32,61,33);
                        if(f<47+i*12){
                            PSpringShape(i==0?Ice:Rose,x-14,y,x,y-17,x+15,y);
                            Line(x-14,y,x+15,y,Cream); LTRibbon(x-14,y,x-32,4,i==0?Cyan:Red);
                        }
                        if(f>=30)Leaf20((f*7+i*100)%208-104,-16+i*28,Amber);
                    }
                    break;
                case (40,75):
                    d=DNTrack(79,(23,14),(27,14),(36,44),(53,26));
                    NMoon(0,-35,Tw(30,50,3,20));
                    for(int i=0;i<2;i++){
                        int s=i==0?-1:1;
                        Act(i,s*d,8-DNPeak(28,38,17),f<19?Walk:f<28?Look:f<38?Shock:Idle,f<31?-s:s);
                        if(f<34)Paw20(s*d,34,i==0?Cream:Rose);
                        else{
                            x=s*(d-9);y=20+R(8*Sin(f*31));
                            for(int j=0;j<12;j++)Disk(x-s*j,y-j/2,j>8?10-j/2:4,i==0?Ice:NWood);
                            Disk(x-s*11,y-5,3,Cream);
                        }
                    }
                    Ripple(0,0,f-26,Gold);break;
                case (30,75):
                    Act(0,-d,5,f<15?Special:f<27?Think:f<39?Shock:f<52?Walk:Wave);
                    Act(1,d,7-DNPeak(24,38,19),f<18?Shiver:f<31?Stretch:f<47?Look:Hum,-1);
                    Stick20(0,22,14,13,Amber);Stick20(0,22,14,-13,Amber);
                    if(f<27)Flame(0,13);
                    else {
                        GEcho(d-12,0,-1,Ice,f-24);
                        if(f<40)NCloud(0,38-f,7,Ice,Night);
                        for(int j=0;j<7;j++)Star(6*j+R(8*Sin(f*22+j*50)),12-((f-27)*2+j*9)%67,j%3,Amber);
                    }
                    if(f>=39)LTRibbon(Tw(39,55,-d+9,d-13),5,Tw(39,55,-d+37,d+16),3,Red);
                    if(f>=51){Leaf20(20,-39,Mint);Flame(20,-43);}
                    break;
                case (76,77):
                    for(int i=0;i<2;i++){
                        int s=i==0?-1:1;
                        Act(i,s*d,9-DNPeak(25+i*4,41+i*4,19),f<12?Walk:f<24?Treasure:f<40?Shock:Skill,-s);
                        GStrings(s*Tw(9,25,d-13,13-d),14-DNPeak(9,25,24+30*i),i==0);
                        if(f is >=24 and <40)ScWord(s*d,-26,true,Rose);
                    }
                    for(int j=0;j<10;j++)if(f>35+2*j)
                        Music20(-78+j*17,-23-R(10*Sin(f*18+j*30)),Spectrum[j%7]);
                    break;
                case (78,79):
                    x=DNTrack(-40,(16,-39),(26,-78),(45,89),(57,38));
                    int q=DNTrack(46,(18,5),(31,-90),(51,86),(62,2));
                    y=DNTrack(10,(15,10),(24,-32),(46,-32),(58,14));
                    int v=DNTrack(6,(20,6),(29,-35),(50,-35),(62,12));
                    Act(0,x,y,f<14?Trick:f<23?Shock:f<57?Dash:Fall,f is >=46 and <57?-1:1,hide:f is >=16 and <=53);
                    Act(1,q,v,f<17?Skill:f<50?Cruise:Hum,f is >=30 and <51?1:-1);
                    if(f is >=16 and <=53)Roll19(78,Dash,f%3,x,y,Tw(16,23,0,180)+Tw(47,54,0,180));
                    NSake(q,v+10,17,Cyan);
                    if(f<24)Mallet20(q-11,v,Tw(6,16,-68,-185));
                    if(f>=16)for(int j=-5;j<=5;j++)NBeam(j*20-9,Tw(16,23,34,-55)+Tw(46,55,0,90),18);
                    Ripple(-20,2,f-16,Gold,44);break;
                case (0,79):
                    x=DNTrack(82,(18,-10),(28,20),(39,-6),(51,7));
                    y=DNTrack(9,(20,16),(38,-23),(50,0));
                    Act(0,-d,4,f<17?Dash:f<31?Grab:f<42?Launch:Treasure);
                    Act(1,x,y,f<20?Swing:f<40?Shock:f<52?Recover:Hum,-1);
                    NSake(x,y+12,17,Amber);if(f<36)LTWaves(30);
                    if(f>=31)DNTable(0,Tw(31,47,52,26),28);
                    if(f>=47)DSCake(Tw(47,58,-d+10,-6),12-DNPeak(47,58,22));
                    Ripple(x,12,f-48,Gold);break;
                case (44,80):
                    Act(0,-d,6-DNPeak(16,33,26),f<18?Cruise:f<36?Skill:f<48?Shock:Hum);
                    Act(1,d,9-DNPeak(31,46,27),f<12?Think:f<30?Grab:f<52?Special:Wave,-1);
                    x=Tw(9,28,d-15,6);Drum20(x,15+(f/2%2)*2,17,Red);
                    LTRibbon(-d+9,9,Tw(5,21,-d+25,x),4,Rose);
                    if(f is >=21 and <45 && f%6<3)LTArc(-d+13,6,x,12,Mint);
                    if(f>=23)for(int j=0;j<6;j++){
                        h=(f-23+j*6)%33; Music20(x+(j-3)*h/2,9-h*2,Spectrum[j]);
                    }
                    break;
                case (53,81):
                    Act(0,-d,7-DNPeak(38,57,21),f<29?Idle:f<43?Trick:Wave,hide:f<39);
                    Act(1,d,5-DNPeak(32,48,19),f<21?Skill:f<37?Look:f<50?Shock:Hum,-1);
                    for(int j=-2;j<=2;j++)NPage(d-19+j*9,-28+2*Math.Abs(j)-DNPeak(7,32,14),4,7,j==0?Red:Plum);
                    if(f is >=16 and <39){
                        y=Tw(16,38,21,-16);NOval(-d,y,17,4,Navy);NOval(-d,y-4,10,7,Velvet);NBox(-d-9,y-3,18,3,Gold);
                    }
                    if(f>=30)for(int s=-1;s<=1;s+=2)LTHand(-d+s*23,16,-s,-d+s*(f%6<3?1:9),11,Cream);
                    Ripple(-d,0,f-39,Gold,34);break;
                case (0,82):
                    x=DNTrack(-48,(24,-78),(38,-49),(55,-26));
                    y=DNTrack(7,(25,7),(35,-30),(44,17),(57,9));
                    Act(0,x,y,f<12?Treasure:f<24?Shock:f<36?Launch:f<50?Fall:Hum);
                    Act(1,d,5,f<10?Walk:f<36?Skill:f<47?Think:Wave,-1);
                    if(f<41)NPage(-3,9,19,Tw(7,30,6,47),NLeaf);
                    NOval(x,25,19,9,NWood);NBox(x-19,14,39,13,Ice);Arc(x-18,22,9,7,64,296,Cyan);
                    Line(x-18,14,x+18,14,Mint);Blossom(x,23);
                    if(f>40){Line(x+15,15,x+16,33,Gold);NPage(x+16,36,4,5,NLeaf);Leaf20(x+16,36,Mint);}
                    break;
                case (35,82):
                    for(int i=0;i<2;i++){
                        int s=i==0?-1:1;
                        Act(i,s*(d+12),5-DNPeak(21+i*6,37+i*6,17),f<15?Walk:f<31?Special:f<45?Skill:Look,-s);
                        NPage(s*15,2,12,Tw(8+i*6,37+i*5,7,41),i==0?Plum:NPine);
                    }
                    if(f>=35){
                        Bunny(Tw(35,49,91,0),43);NPage(2,51,9,5,Navy);Stick20(10,45,8,-49+f%4*5,Gold);
                    }
                    break;
                default: throw new InvalidDataException($"Unexpected pairing {a}/{b}");
            }
        }
    }
}
