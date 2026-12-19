using static Pose;

// All positions are actor centres. Tables are drawn across the lower part
// of the costumes, and transfers have a single owner on each beat.
static partial class StageArt
{
    sealed partial class Ink
    {
        void Ensemble(Chase play)
        {
            switch(play.Key)
            {
                case "tea": case "manor": Manor(play.Ids.Length==6); break;
                case "concert": case "orchestra": Concerto(play.Ids.Length==4); break;
                case "family": NapTime(); break;
                case "market": case "supper": Kitchen(play.Ids.Length==4); break;
                case "clinic": case "medical": Dispensary(play.Ids.Length==6); break;
                case "bookclub": case "library": Reading(play.Ids.Length==4); break;
                case "breaktime": case "staff": OffDuty(play.Ids); break;
                case "game": case "arcade": Contest(play.Ids.Length==4); break;
                case "feast": Barbecue(); break;
                case "toast" or "peach" or "scare" or "pets" or "palace" or "sutra"
                    or "bridge" or "thunder" or "sunrise" or "treasurehunt": Lotus(play); break;
                default: Mountain(play); break;
            }
        }
        void Table(int x,int y,int w,int tone)
        {
            foreach(int s in new[]{-1,1})
            {
                NBox(x+(w-6)*s-2,y+3,5,14,Velvet);
                Line(x+(w-6)*s,y+5,x+(w-6)*s,y+15,0x9c5342);
                NBox(x+(w-6)*s-3,y+16,7,2,Gold);
            }
            NBox(x-w,y,2*w+1,6,Velvet); NBox(x-w+1,y,2*w-1,4,tone);
            Line(x-w+1,y,x+w-1,y,Cream);
            for(int i=-w+3;i<w-2;i+=6)Stamp(x+i-2,y+3,"wwwww",".wsw.","..g..");
        }
        void Dial(int x,int y,int r,int a)
        {
            Disk(x,y,r,Velvet);Arc(x,y,r,r,0,360,Gold);Arc(x,y,r-2,r-2,0,360,Amber);
            for(int i=0;i<12;i++) Star(x+R((r-4)*Cos(i*30)),y+R((r-4)*Sin(i*30)),i%3==0?1:0,Ice);
            Line(x,y,x+R((r-4)*Cos(a)),y+R((r-4)*Sin(a)),White);
            Line(x,y,x-R((r-7)*Cos(a/12)),y-R((r-7)*Sin(a/12)),Rose);Disk(x,y,2,Gold);
        }
        void Manor(bool full)
        {
            int n=full?3:0;
            if(full)
            {
                Act(0,-94,15,f<37?Nap:f<50?Shock:Wave);
                Act(1,Tw(0,27,-15,91)-Tw(54,63,0,51),-34,
                    f<27?Cruise:f<50?Shock:Walk,f<27?1:-1);
                Act(2,94,15,f<22?Trick:f<42?Fan:Shock,-1);
                int x=cast[1][f].X/2;
                TeaPot(x+10,-29);
                for(int i=1;i<5;i++) Star(x-7*i,-30+R(3*Sin(i*35+f*12)),i%3,Cream);
                if(f<19) {Disk(94,-25,7,Gold);for(int a=f;a<360+f;a+=45)Star(94+R(11*Cos(a)),-25+R(11*Sin(a)),1,Cream);}
            }
            int sy=Tw(32,37,0,-45)+Tw(52,57,0,45);
            int sx=Tw(0,10,-47,-54)+Tw(35,41,0,59)-Tw(47,53,0,59);
            Act(n,sx,14+sy,f<9?Skill:f<25?Treasure:f<35?Look:f<40?Dash:f<51?Skill:f<58?Treasure:Flourish,
                f is >=40 and <55?-1:1);
            Act(n+1,-11,14,f<14?Stretch:f<30?Skill:f<36?Flourish:f<54?Shock:Rest,1);
            Act(n+2,51,14+Tw(31,38,0,-19)+Tw(45,54,0,19),f<12?Wave:f<29?Treasure:f<36?Trick:f<48?Swing:Wave,-1);
            if(f<16 || f is >=37 and <55)
            {
                int turn=f<16?Tw(0,11,0,270):Tw(37,41,270,345)+Tw(47,54,0,110);
                Dial(-89,-35,19,turn);
                if(f is >=40 and <48) {NBox(-64,-40,3,11,Ice);NBox(-58,-40,3,11,Ice);}
            }
            int fall=Tw(35,41,0,8)-Tw(48,54,0,8);
            int drift=Tw(35,41,0,13)-Tw(48,54,0,13);
            int y=24-Tw(0,9,-22,0)-fall;
            Table(-drift,y,Tw(0,10,9,67),Ruby);
            for(int j=-1;j<=1;j++)
            {
                int u=Tw(8+j*2,16+j*2,-38,j*38)-drift+j*fall/2;
                TeaCup(u,y-5-(j==0?fall*4:0));
            }
            if(f>=10 && f<29)TeaPot(-42+Tw(11,22,0,26),16);
            for(int i=0;i<10;i++)
            {
                if(f<11+i*2)continue;
                int row=i<4?0:i<7?1:i<9?2:3;
                int k=i-new[]{0,4,7,9}[row],a=i*137;
                int boom=Tw(32,41,0,42)-Tw(48,55,0,42);
                int x=Tw(11+i*2,15+i*2,43,12+6*k+row*3)+R(boom*Cos(a));
                int z=Tw(11+i*2,15+i*2,12,18-6*row)-R(boom*(.93+.44*Sin(a)));
                Stamp(x,z,"iiiiii","iwwwwa","iwwwwa","iwwwwa","iaaaaa");
                if(boom>5)Star(x-2,z-3,2,Gold);
            }
            if(f is >=32 and <41)Ripple(25,0,f-32,Gold,46);
            if(f>54) {Ripple(24,8,f-55,Ice);NightHeart(55,-15,4,Rose);}
        }
        void TeaPot(int x,int y)
        {
            Arc(x+6,y,5,4,0,360,Gold);
            Stamp(x-10,y-7,".........ggg",".......wwwwwww",".......aggggga","iii...iwwwwwwwi",".wwi.iwwwwwwwwwi","..iwiwwwwwwwwwwi","...iwwwwggggwwwi","....iwwwgrrgwwwi","....iwwwggggwwwi",".....iwwwwwwwwi","......aiiiiiia",".......gggggg");
        }
        void Concerto(bool guest)
        {
            int offset=guest?-18:0;
            if(guest)
            {
                Act(3,84,14,f<25?Rest:f<40?Hum:f<56?Wave:Flourish,-1);
                for(int i=0;i<19;i++) Blossom(85+R(26*Sin(f*3+i*44)),(i*29+2*f)%96-58);
                for(int i=0;i<6;i++) S7Bloom(68+i*7,-38-R(9*Sin(36*i)),6,Pink);
            }
            for(int j=0;j<3;j++)
            {
                int x=offset+(j-1)*55;
                int progress=Math.Max(0,f-j*3);
                int bounce=f<11||f>56?0:R((j==1?14:8)*Math.Abs(Sin(progress*20)));
                Pose p=f<9?j==0?Trick:Think:f<24?Special:f<33?j==0?Trick:j==1?Skill:Think:f<56?Special:Wave;
                Act(j,x,16-bounce,p,j==2?-1:1);
                Arc(x,37,20,4,0,360,j==0?Gold:j==1?Cyan:Rose);
                if(f>7 && f<56) for(int k=0;k<4;k++)
                {
                    int t=(f+11*k+j*5)%40;
                    Music(15+j,x+R((13+t/3)*Cos(t*7+40*j)),-9-t);
                }
                if(f>50) Ripple(x,-13,f-51,j==1?Mint:Gold);
            }
            for(int i=-93;i<=Tw(0,20,-69,93);i++)
            {
                int y=-35+R((f is >=19 and <=33?10:5)*Sin(3*i+6*f));
                for(int k=-2;k<=2;k++)if((i+f)%6!=0)Dot(i+offset,y+k*3,k==0?Lilac:Iris);
                if((i+f*2+124)%14==0)Music(15+Math.Abs(i/14)%3,i+offset,y);
            }
            if(f>33)
            {
                for(int j=0;j<9;j++)
                {
                    int x=-88+j*22,y=Tw(34+j,43+j,58,45)+R(3*Sin(f*24+j*55));
                    Stamp(x-5,y-5,"...iiii...","..iwwwwi..",".iwwwwwwi.","iwwwwwwwwi","iwwbwwbwwi","iwwwwwwwwi","iwwrrrrwwi","iwwwwwwwii","iwiiwiwi.c","ii..i.i...");
                    if((f+j)%6==1)Star(x+7,y-5,2,Gold);
                }
            }
        }
        void NapTime()
        {
            int x=Tw(0,18,-58,-26)-Tw(51,63,0,32),y=8-Tw(3,11,0,27)+Tw(11,18,0,23)+Tw(50,60,0,4);
            Act(0,x,y,f<5?Walk:f<14?Launch:f<35?Nap:f<45?Shock:f<53?Swing:Walk,f<52?1:-1);
            Act(1,5,9,f<34?Trick:f<47?Think:Treasure,-1);
            Act(2,65,6,f<25?Nap:f<40?Flourish:f<50?Wave:Nap,-1);
            for(int i=0;i<6;i++) { Line(49,19+i,84,19+i,i%2==0?Rose:Ruby);Line(84,19+i,97,-10+i,i%2==0?Pink:Plum); }
            Line(50,31,88,19,Gold);Line(53,19,90,31,Gold);
            // Nine tails fold into a soft bed underneath Chen.
            for(int j=0;j<9;j++)
            {
                int u=-43+4*j,z=18+R(3*Sin(f*15+j*14));
                Disk(u,z,6,0xe78840); Disk(u,z-1,5,Gold);Disk(u-2,z-3,3,Cream);
            }
            Table(13,27,16,Amber);
            for(int j=0;j<9;j++){Line(j*3,16,j*3,26,Navy);Disk(j*3,18+(f+j*5)%7,1,Gold);}
            if(f>=21&&f<48)
            {
                Gap(-22,-36,Tw(21,27,2,18)-Tw(41,47,0,16));
                int len=Tw(25,32,0,19)-Tw(36,43,0,19);
                for(int j=-3;j<4;j++)Line(-22+j,-36,-22+j,-36+len,j%3==0?Lilac:White);
                Stamp(-26,-36+len,".sssssss.","sspppppss","ss..s..ss","ss.....ss");
                Ripple(-25,-13,f-35,Gold);
            }
            if(f>47)NightHeart(-21,-25,6,Pink);
        }
        void Skewer(int x,int y)
        {
            Line(x-9,y,x+9,y,Gold);Line(x-9,y+1,x+9,y+1,Amber);
            for(int j=-1;j<=1;j++)Stamp(x+j*5-2,y-3,".ggg.","grrrg","rRgrr","rRgrr","rrrrr",".ddd.");
        }
        void Barbecue()
        {
            int d=Tw(0,15,54,64)-Tw(20,32,0,27)+Tw(46,54,0,17);
            Act(0,0,f<36?11:11-Tw(35,41,0,33)+Tw(42,49,0,33),f<16?Treasure:f<32?Think:f<38?Shock:f<47?Special:Rest);
            Act(1,-d,9,f<14?Walk:f<36?Trick:f<49?Shock:Rest);
            Act(2,d,9,f<14?Walk:f<36?Special:f<49?Shock:Rest,-1);
            Table(0,26,78,0x82404b);
            for(int j=-2;j<=2;j++)Flame(j*6,22+R(2*Sin(f*60+j)));
            for(int j=-1;j<=1;j++)
            {
                TeaCup(j*50+9,21);
                if(f<16 || f>41)
                    Skewer(j*Tw(42,51,10,48),f<16?12:Tw(42,46,-20,-14)+Tw(47,51,0,27));
            }
            if(f is >=16 and <=41)Skewer(R(18*Sin(f*35)),11);
            if(f is >=36 and <=48)
            {
                for(int k=0;k<4;k++)Arc(0,-8,44+k,34+k,205+4*(f-36),405+4*(f-36),k==2?White:Mint);
                Ripple(0,2,f-37,Gold,41);
            }
            if(f>=45) {int u=Tw(45,59,-88,-17);Disk(u,-26,6,Ice);Arc(u+5,-31,6,6,80,235,Mint);Skewer(u,-22);}
        }
        void Kitchen(bool feast)
        {
            int n=feast?1:0;
            int g=Tw(0,15,45,56)-Tw(49,63,0,10);
            if(feast)Act(0,Tw(0,26,-44,-31),11-R(3*Sin(f*15)),f<26?Cruise:f<56?Trick:Wave);
            Act(n,feast?-80:-g,12+R(3*Sin(24*f)),f<21?Trick:f<42?Skill:Hum,1);
            int x=Tw(0,16,0,9);
            Act(n+1,x,-19+R(2*Sin(f*12)),f<18?Launch:f<39?Special:Hum,f%32<16?1:-1);
            Act(n+2,g,10,f<12?Special:f<40?Flourish:feast?Shock:Trick,-1);
            int roof=Tw(0,11,-61,-56);
            for(int s=-1;s<=1;s+=2)
            {
                NBox(96*s-2,roof,4,39-roof,Wine);
                Lantern(s*86,roof+17+R(3*Sin(f*12)));
            }
            for(int j=-9;j<=9;j++)
            {
                int k=j*10,y=roof+(j%2==0?0:1)+R(2*Sin(f*13+j*20));
                NBox(k-5,y-4,11,10,j%2==0?Ruby:Red); Disk(k,y+4,5,j%2==0?Ruby:Red);
                if(j%2==0)Stamp(k-2,y,".www.","wgggw",".www.");
            }
            Table(0,26,92,Wine);
            for(int j=0;j<6;j++)
            {
                int v=31-13*j;
                Flame(v,20+(j+f)%3);
                if(!feast || f<26+j*4) Skewer(v,11);
                else if(f<32+j*4) Skewer(Tw(26+j*4,32+j*4,v,-30),Tw(26+j*4,32+j*4,11,10));
            }
            int lamp=Tw(0,22,31,88);
            for(int i=0;i<27;i++)
            {
                int u=R(lamp*Cos(f*4+i*41)),v=-20+R(12*Sin(i*119+f*11));
                if(Math.Abs(u-x)>12)LightBug(u,v,(i+f)%3);
            }
            if(f>32)for(int j=0;j<6;j++) Music(15+j%3,-65+j*28,-16+R(6*Sin(j*52+f*10)));
            if(feast&&f>48) {NBox(g-11,11,23,14,Amber);NBox(g-9,12,19,8,Velvet);Line(g-8,21,g+8,21,Gold);Dot(g,23,White);}
            else NSake(-g+8,17,7,Ice);
        }
        void Pestle(int x,int y,int beat)
        {
            int h=R(6*Cos(beat*45));
            for(int j=-1;j<=1;j++)Line(x+j+5,y-14+h,x+j,y-3+h,j<0?Gold:Amber);
            Stamp(x-8,y-4,"aaaaaaaaaaaaaaaaa","aiwwwwwwwwwwwwwia",".aaiiiiiiiiiiiaa.","..aaiiiiiiiiiaa..","...aaaiiiiiaaa...","....avvvvvvva....",".....aaaaaaa.....");
            if(h>2){Star(x-8,y-8,2,Mint);Star(x+7,y-10,2,Gold);}
        }
        void Dispensary(bool six)
        {
            int n=six?1:0;
            int[] px=six?[-100,-60,-20,20,60,100]:[-56,0,56];
            int[] ids=six?[25,26,27,28,29,30]:[26,27,28];
            for(int i=0;i<ids.Length;i++)
            {
                int id=ids[i],x=px[i],y=10,dir=x>0?-1:1;
                if(!six&&i==0)
                {
                    x+=Tw(16,28,0,135)-Tw(36,51,0,135);
                    y-=Tw(15,20,0,48)-Tw(23,28,0,48)+Tw(36,41,0,48)-Tw(46,51,0,48);
                    if(f>29&&f<47)dir=-1;
                }
                var p=id switch {
                    25=>f<22?Walk:Skill,
                    26=>f<14?Flourish:f<30?Cruise:f<40?Skill:Treasure,
                    27=>f<22?Treasure:f<34?Shock:f<47?Skill:Treasure,
                    28=>f<25?Special:f<40?Think:Flourish,
                    29=>Trick,
                    _=>f<12?Walk:f<29?Skill:Shiver
                };
                int wave=i*2+39;
                bool colour=six && f>=wave && f<=58;
                Act(i,x,y-(colour?R(9*Sin(180*Math.Min(1,(f-wave)/6.0))):0),colour?Shock:p,dir,-1,colour);
                if(colour)
                {
                    using var cel=Effects.Paint(id,f<wave+6?Shock:Wave,(f/3)%3);
                    int tint=Spectrum[(i+2)%7];
                    int lift=R(9*Sin(180*Math.Min(1,(f-wave)/6.0)));
                    for(int u=0;u<36;u++)for(int v=0;v<44;v++)
                    {
                        var c=cel.GetPixel(2*u,2*v);
                        if(c.A==0)continue;
                        int l=(c.R+c.G+c.B)/3;
                        int rgb=l<67?Velvet:l>229?White:l<115?Plum:l<184?tint:((tint&0xfefefe)>>1)+0x7e7e7e;
                        Dot(x+(dir==1?u:35-u)-18,y-lift+v-22,rgb);
                    }
                    Ripple(x,-8,f-wave,Cyan,Math.Abs(x)>90?12:24);
                }
            }
            Table(0,25,six?101:75,0x287673);
            int tx=px[n],rx=px[n+1],ex=px[n+2];
            Pestle(rx,22,f);
            if(f>44)Pestle(tx,22,f+4);
            if(f<37)Bottle(Tw(5,25,tx,ex),17-R(23*Sin(180*Math.Clamp((f-5)/20.0,0,1))),Mint);
            if(!six)
            {
                for(int j=0;j<4;j++)Bottle(29+11*j,20,Spectrum[(j+1)%7]);
                if(f<24)Stamp(Tw(7,18,tx,-3),Tw(7,18,-6,11),"r.r.r",".rrr.","ggggg",".ggg.",".ggg.","..g..");
                if(f is >=25 and <=45)Bunny(44,-23+R(3*Cos(f*16)));
            }
            else
            {
                NBox(-108,-51,216,17,0x21435c);
                for(int i=-8;i<=8;i++)
                {
                    NBox(i*12-5,-49,11,13,i%2==0?0x477681:0x355364);
                    Line(i*12-2,-42,i*12+2,-42,Gold);
                }
                for(int i=-3;i<=3;i++)Bottle(i*26,-29,Spectrum[(i+3)%7]);
                if(f>=31 && f<42)Bottle(Tw(31,41,tx,ex),Tw(31,41,12,-26),Lilac);
                if(f>=38 && f<57)for(int i=0;i<34;i++)
                {
                    int r=(f-38)*5;
                    int a=i*137+f*8;
                    Gem(9+R(r*Cos(a)),-12+R(r*.47*Sin(a)),1+i%4,Spectrum[i%7]);
                }
            }
        }
        void Reading(bool guard)
        {
            int n=guard?1:0;
            int x=Tw(0,17,guard?-36:-55,-32)-Tw(37,44,0,28);
            Act(0,x,9,f<10?Think:f<25?Treasure:f<38?Trick:f<46?Dash:f<51?Shock:Wave);
            if(guard)
                Act(1,Tw(19,35,-76,-10),8-Tw(17,24,0,46)+Tw(32,40,0,46),f<18?Nap:f<30?Cruise:f<55?Special:Wave);
            Act(n+1,guard?30:13,9,f<21?Trick:f<29?Treasure:f<47?Special:Think,-1);
            Act(n+2,guard?75:60,10,f<26?Treasure:f<49?Special:Wave,-1);
            for(int side=-1;side<=1;side+=2)
            {
                int u=side*100;
                NBox(u-13,-39,26,67,Velvet);
                for(int row=0;row<4;row++)
                {
                    int y=-23+row*16;
                    for(int k=0;k<5;k++)
                    {
                        int v=u-11+k*4,h=8+(row*13+k*3)%7;
                        NBox(v,y-h,3,h,Spectrum[(k+row*2)%7]);Line(v,y-3,v+2,y-3,Cream);
                    }
                    NBox(u-14,y,28,2,Amber);
                }
            }
            Table(6,25,76,Plum); Spellbook(guard?30:13,17,Lilac);
            int u0=Tw(4,21,0,x),v0=Tw(4,21,15,-11);
            if(f<22)Grimoire(u0,v0);
            if(f>=20&&f<=53)
            {
                int u=Tw(20,31,45,-36)+Tw(36,53,0,guard?88:76);
                int y=Tw(20,29,-12,-34)+Tw(44,53,0,34);
                S7Doll(u,y,f/3);
                Line(u,y-5,60,-56,Gold);
                if(f>=31)Grimoire(u,y+10);
                if(f<38)Star(u-9,y,2,Ice);
            }
            if(f>=46){int u=guard?30:13;Arc(u,10,26,12,0,360,Lilac);Ripple(u,9,f-46,Cream);if(f>=52)Stamp(u-4,8,"..ggggg..",".g.....g.",".g.....g.","ggggggggg","gwwgdgggg","ggggdgggg","ggggggggg");}
            else if(f>18)ScSmoke((guard?30:13)-9,-6,5,Ice);
        }
        void OffDuty(int[] ids)
        {
            for(int i=0;i<ids.Length;i++)
            {
                int id=ids[i],x=(2*i-ids.Length+1)*(ids.Length==3?28:22);
                int face=x<0?1:-1;
                if(f is >=37 and <46)face=-face;
                Pose job=id switch{6=>Special,8=>Treasure,18=>Skill,20=>Trick,_=>Treasure};
                Pose talk=id switch{8=>Treasure,18=>Special,27=>Trick,20=>Skill,_=>Flourish};
                Pose p=f<12?job:f<23?Rest:f<37?talk:f<46?Look:f<55?Think:Wave;
                Act(i,x,11-(f>=55?R(5*Math.Abs(Sin(f*30))):0),p,face);
                if(f>=12 && f<46)
                {
                    int top=-34+R(2*Sin(i*54+f*12));
                    Disk(x,top,16,Iris);Disk(x,top,15,0xffe0db);Disk(x+5,top+15,3,Pink);Disk(x+7,top+20,1,Cream);
                    switch(id)
                    {
                        case 8: ScBat(x,top,f/4);break;
                        case 18: Skewer(x,top);break;
                        case 27: Bottle(x,top,Purple);break;
                        case 20: Gap(x,top,13);break;
                        default: Grimoire(x,top);break;
                    }
                }
                if(f is >=46 and <55)ScSmoke(x+face*13,-6-(f-46),4,Ice);
                if(f>=55) NightHeart(x,-20,Math.Min(5,f-54),Rose);
            }
            Table(0,26,ids.Length==3?71:100,Iris);
            for(int j=0;j<ids.Length;j++)
            {
                int x=(2*j-ids.Length+1)*(ids.Length==3?28:22);
                TeaCup(Tw(6+j*2,15+j*2,0,x),21);
            }
            TeaPot(Tw(7,36,-74,74),16+R(3*Sin(f*18)));
        }
        void Contest(bool referee)
        {
            int n=referee?1:0;
            Act(0,-62,13,f<14?Skill:f<34?Flourish:f<43?Shock:Treasure);
            Act(1,62,13,f<13?Think:f<30?Flourish:f<45?Shock:f<55?Trick:Treasure,-1);
            Act(2+n,0,13,f<39?Trick:f<54?Wave:Hum);
            if(referee)
            {
                int x=Tw(26,39,-95,-40)-Tw(51,63,0,40);
                Act(2,x,-35,f<32?Look:f<43?Cruise:f<54?Skill:Wave);
                if(f>=39&&f<54){NBox(x+11,-60,12,17,Red);Line(x+11,-44,x+11,-32,Gold);}
            }
            int dx=referee&&f>=27?Tw(27,39,0,40):0;
            NBox(dx-51,-59,102,41,Velvet);NBox(dx-49,-57,98,37,Blue);NBox(dx-47,-55,94,32,Navy);
            for(int j=-43;j<=43;j+=5)Stamp(dx+j,-26,"iiiii","ccccc","bbbvb");
            int u=dx-39+(f*3)%79;
            Bunny(u,-33-R(13*Math.Abs(Sin(f*18))));
            for(int j=0;j<3;j++)Stamp(dx+42-(f*3+j*26)%84,-37,"g.g",".r.","rrr",".r.");
            for(int i=0;i<3;i++) { NBox(dx-42+30*i,-52,24,3,Iris);NBox(dx-42+30*i,-52,(f*(i+1)/4)%24,3,Spectrum[2*i]);}
            if(f is >=18 and <39){Line(-61,14,-41,-14,Lilac);Line(-41,-14,dx-32,-22,Gold);Star(-41,-14,3,White);}
            if(f>43){Pestle(-62,26,f);Pestle(62,26,f+3);if(referee)Pestle(0,26,f+6);}
            else for(int s=-1;s<=1;s+=2)Stamp(s*62-6,14,".aaaaaaaaaa.","aabvvaaavaaab","abgggaaaRaba","aabvvaaaabab",".aaaaaaaaaa.");
        }
    }
}
