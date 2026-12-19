using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void Gallery(Chase play)
        {
            int a=play.Ids[0], b=play.Ids[1];
            if(cast.Length>2) GEnsemble(play);
            else if(b<=65) GMountain(a,b);
            else if(b<=72) GTemple(a,b);
            else if(b<=82) GLake(a,b);
            else GMoon(a,b);

            // Props are above every actor. Preserve the eyes except for the mask hand-off.
            if((a,b)!=(53,72))ClearFaces();
        }
        void ClearFaces()
        {
            foreach(var row in cast)
            {
                var c=row[f];
                if(c.Hide)continue;
                int nod=c.Pose==Sit && c.Cel>=3?8:0;
                for(int j=-11;j<=-3;j++)for(int i=-7;i<=7;i++)
                {
                    int u=stage.AnchorX+c.X+2*i,v=stage.AnchorY+c.Y-44+2*(j+nod);
                    if(Image.GetPixel(u,v).A==0)continue;
                    for(int s=0;s<2;s++)for(int t=0;t<2;t++)Image.SetPixel(u+s,v+t,Color.Transparent);
                }
            }
        }
        // Cruise segments use a fixed stride. Only the last two beats brake.
        int GRun(int start,int end,int a,int b)
        {
            if(f<=start)return a;
            if(f>=end)return b;
            return a+R((b-a)*(f-start-(f==end-1?.2:0))/(end-start-.7));
        }
        void GIcy(int x,int y,int c)
        {
            NBox(x-1,y+3,3,8,Amber);NBox(x-4,y-8,9,14,Night);
            NBox(x-3,y-7,7,12,c);Line(x-2,y-6,x-2,y+2,White);Dot(x,y-6,White);
        }
        void GEcho(int x,int y,int dir,int c,int age)
        {
            if(age<0||age>18)return;
            int angle=dir>0?0:180;
            for(int j=0;j<3;j++)
            {
                int r=4*age-8*j;
                if(r>1 && r<60)Arc(x,y,r,7+r/2,angle-60,angle+60,j==1?White:c);
            }
        }
        void GMountain(int a,int b)
        {
            int x,y,d=DNTrack(65,(14,38),(30,38),(40,69),(58,27));
            switch((a,b))
            {
                case (33,61):
                    int t=GRun(5,40,0,360);
                    x=R(65*Cos(t)); y=R(35*Sin(t));
                    for(int i=0;i<2;i++){
                        int s=i==0?1:-1;
                        Act(i,-s*x,s*y+DNPeak(40,54,22),f<5?Look:f<40?Dash:f<48?Toss:f<55?Fall:Shock,s*Math.Sign(x==0?1:x));
                        if(f<44)MWPressKit(s*(12-x),s*y+5,f-35-3*i);
                    }
                    MWNews(0,Tw(40,51,0,-19),f/5%2==0);
                    Ripple(0,-19,f-50,Gold,46);break;
                case (40,61):
                    x=DNTrack(85,(29,-6),(43,-6),(49,62));
                    Act(0,-36+DNPeak(37,59,38),3-DNPeak(37,55,26),f<27?Idle:f<37?Look:f<48?Dash:Wave,f<26?-1:1);
                    Act(1,x,7,f<27?Walk:f<43?Treasure:f<50?Fall:Shock,-1);
                    Phone20(x-11,9); MWCameraFrame(-36,0,Tw(8,31,47,19),24,f-42);
                    if(f>=37)for(int i=-1;i<=1;i++){
                        int u=Tw(37,47,-30,0)+i*12;
                        Disk(u,-14+Math.Abs(i)*5,7,NWood); Disk(u,-14+Math.Abs(i)*5,6,Pink);
                    }
                    if(f>=42){NOval(0,3,15,11,NWood);NOval(0,3,13,9,Rose);Ripple(0,0,f-44,Ice,37);}
                    break;
                case (4,62):
                    x=DNTrack(-19,(17,-19),(40,86),(58,49)); y=3-DNPeak(17,40,32);
                    int u0=DNTrack(-60,(20,-60),(44,46),(58,8));
                    Act(0,u0,6-DNPeak(24,42,18),f<13?Treasure:f<20?Shock:f<45?Dash:Hum);
                    bool gone=f is >=13 and <40;
                    Act(1,x,y,f<13?Trick:f<40?Cruise:Wave,gone?1:-1,hide:gone);
                    if(gone)Roll19(62,Cruise,f%3,x,y,0,true,Gold);
                    if(f<13||f>=40)GIcy(x-14,y+1,Cyan);
                    if(f>=43)GIcy(Tw(43,55,x-12,u0+13),5-DNPeak(43,55,27),Mint);
                    for(int j=0;j<8;j++)if(f>16+j*3 && f<42+j*2)Gem(-18+j*14,14+(f+j)%9,2,Cyan);
                    Ripple(-20,0,f-12,Cream);Ripple(83,0,f-39,Gold);break;
                case (54,64):
                    Act(0,-d,10-DNPeak(29,49,23),f<15?Walk:f<29?Skill:f<49?Shock:Grab);
                    Act(1,d,10-DNPeak(30,48,32),f<14?Cruise:f<29?Special:f<49?Look:Grab,-1);
                    y=21-Tw(23,35,0,35)-DNPeak(23,43,26);
                    if(f<31){LTRods(-d+13,6,30);Line(-d+11,4,0,y,Gold);Line(d-11,4,0,y,Cyan);ScStar(d-11,4,7,Ice);}
                    else Ripple(0,-15,f-48,Gold,38);
                    if(f<51)Spirit20(0,y,7,Cyan);else ScStar(0,y,Tw(51,57,5,15),Gold);
                    break;
                case (63,65):
                    Act(0,-d,6-DNPeak(31,49,33),f<18?Treasure:f<32?Skill:f<49?Shock:Shiver);
                    Act(1,d,5-DNPeak(33,47,19),f<30?Hum:f<39?Think:Shiver,-1);
                    Bottle(-d+14,10,Blue);
                    if(f<32)GEcho(d-13,0,-1,Mint,f%15);
                    else {
                        GEcho(-d+14,0,1,Cyan,f-32);GEcho(d-12,0,-1,Gold,f-44);
                        NBox(GRun(32,59,-25,58),4-DNPeak(32,59,59),7,4,NWood);
                    }
                    break;
                case (59,65):
                    Act(0,-d,4,f<17?Wave:f<33?Think:f<46?Shock:Hum);
                    Act(1,d,5-DNPeak(32,52,20),f<17?Grab:f<32?Walk:f<46?Hum:Look,-1);
                    x=Tw(4,17,-42,d-12);Line(x-11,24,x+4,-9,NWood);Line(x-10,24,x+5,-9,Amber);
                    PSpringShape(Gold,x-8,10,x-2,13,x-7,26,x-21,22);
                    for(int j=0;j<15;j++){
                        int u=R((10-j/2)*Sin(60*j)),v=24-j*3;
                        Leaf20(Tw(8,28,7*j-58,u)+Tw(33,57,0,j*13-94),Tw(8,28,23,v)-DNPeak(32,62,33+j%4*6),j%2==1?Gold:NLeaf);
                    }
                    if(f>=28)Music20(d-15,-25,Mint);break;
                case (55,65):
                    x=DNTrack(-73,(17,-28),(33,-28),(43,-91),(55,-65));
                    Act(0,x,5-DNPeak(32,47,27),f<17?Dash:f<29?Special:f<45?Shock:Grab);
                    Act(1,d,5-DNPeak(15,30,25),f<17?Idle:f<27?Shock:f<45?Skill:Hum,-1);
                    LTParasol(x+Tw(32,45,13,0),Tw(34,47,-14,-20),DNPeak(9,32,42));
                    GEcho(x+14,3,1,Lilac,f-14);GEcho(d-11,2,-1,Mint,f-24);
                    GEcho(0,2,-1,Mint,f-30);if(f>44)DNSweat(x+13,-22);break;
                case (60,65):
                    x=R(60*Cos(GRun(9,42,0,360)));y=R(24*Sin(GRun(9,42,0,360)))-26;
                    Act(0,-d,16,f<13?Skill:f<45?Trick:Hum,hide:f is >=13 and <45);
                    Act(1,d,10-DNPeak(40,56,15),f<17?Wave:f<39?Look:f<54?Shock:Hum,-1);
                    LTUfo(x,y);GEcho(d-11,2,-1,Mint,f-8);GEcho(x,y,1,Gold,f-35);
                    if(f is >12 and <46)Music20(x,y-9,Rose);
                    Ripple(-d,16,f-44,Lilac);break;
                default:
                    bool horn=a==16;
                    Act(0,-d,6-DNPeak(12,32,17),f<24?Skill:f<38?Hum:f<52?Stretch:Look);
                    Act(1,d,6-DNPeak(21,47,25),f<18?Look:f<38?Hum:f<52?Stretch:Wave,-1);
                    for(int j=0;j<11;j++){
                        int k=f-2*j;
                        if(k<0||k>34)continue;
                        x=k*4-68;y=horn?-j*4:-22+R(13*Sin(k*18+j*24));
                        Music20(x,y,Spectrum[j%7]);
                    }
                    if(!horn)Lantern(0,15-DNPeak(28,44,43)-DNPeak(45,59,29));
                    else if(f>=50)LTFizz(0,3-(f-50)*2,1);
                    break;
            }
        }
    }
}
