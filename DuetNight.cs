// Night encounters. Each beat controls both actors and the shared stage.
static partial class StageArt
{
    internal static (string title,string caption) NightLabel(int a,int b) => (a,b) switch
    {
        (0,22)  => ("神社借碗","灵梦借出一只碗，萃香倒出一条酒河，连赛钱都漂了回来。"),
        (21,22) => ("隙间里的旧账","萃香抱着酒葫芦钻出隙间，紫翻出旧账，两人碰杯把账本忘在了宴会上。"),
        (22,24) => ("深夜酒友","萃香拿酒换烤串，夜雀越唱越起劲，小摊也跟着打起了拍子。"),
        (4,23)  => ("冻住一小片空气","莉格露挡在虫群前，琪露诺把冰枪挪了半步，萤火虫给冰晶点上了灯。"),
        (23,24) => ("萤灯开市","莉格露指挥虫群给夜雀照亮烤架，聊着聊着，萤火把夜空画成了小鸟。"),
        (19,24) => ("最后一串烤鳗","幽幽子循香飘来，烤串转眼只剩竹签，夜雀打开空钱箱欲哭无泪。"),
        (25,30) => ("满月下的急刹车","慧音化身白泽冲出竹林，妹红一把按住双角，递串团子陪她巡夜。"),
        (4,25)  => ("重做算术题","琪露诺把每道题都答成九，慧音只好把青蛙一只一只摆出来数。"),
        (26,27) => ("胡萝卜失踪案","假胡萝卜把铃仙绊了个跟头，帝躲在永琳背后扮鬼脸，跑累了才分她一根真的。"),
        (26,28) => ("打工兔的交班术","帝把捣药杵塞给铃仙，刚要开溜，永琳已经端着第二只药臼在等她了。"),
        (27,28) => ("师父，这剂量对吗","铃仙一口闷下新药，兔耳先变紫，个头又缩了一半，永琳忙着记笔记。"),
        (28,29) => ("公主与军师","永琳边念叨边捡起散落的袜子和游戏机，最后还是给辉夜剥好了橘子。"),
        (28,30) => ("药师的微笑","妹红刚抱怨药太苦，永琳微笑着又推来一瓶，瓶子比刚才大了三倍。"),
        (29,30) => ("永夜追月","五难题撞上不死鸟，辉夜为一根断发大惊小怪，妹红在废墟上给她续茶。"),
        (17,24) => ("夜雀点唱机","莉莉卡铺开琴键，米斯蒂娅把高音唱成了一群鸟，最后一只落在了休止符上。"),
        (12,26) => ("猫兔捉迷藏","帝藏进竹筒只露出耳尖，橙扑错了三次，反倒被自己的尾巴出卖了。"),
        (2,24)  => ("夜晚的捕食链","露米娅追着夜雀绕圈，夜雀一路扔烤串求饶，最后两人并排吃起了宵夜。"),
        (18,27) => ("格斗旧识","妖梦与铃仙点头行礼，剑风挑开波长弹，过完两招又一起坐下揉胳膊。"),
        _ => throw new ArgumentOutOfRangeException(nameof(a))
    };

    sealed partial class Ink
    {
        public void DuetNight(int a,int b)
        {
            switch ((a,b))
            {
                case (0,22): DNBowl(); break;
                case (21,22): DNParty(); break;
                case (22,24): DNDrink(); break;
                case (4,23): DNFrost(); break;
                case (23,24): DNFireflies(); break;
                case (19,24): DNDinner(); break;
                case (25,30): DNMoon(); break;
                case (4,25): DNClass(); break;
                case (26,27): DNChase(); break;
                case (26,28): DNShift(); break;
                case (27,28): DNExperiment(); break;
                case (28,29): DNHome(); break;
                case (28,30): DNBitter(); break;
                case (29,30): DNRivals(); break;
                case (17,24): DNSong(); break;
                case (12,26): DNBamboo(); break;
                case (2,24): DNHungry(); break;
                case (18,27): DNSpar(); break;
                default: throw new ArgumentOutOfRangeException(nameof(a));
            }
            // Keep crossing props on the far side of the eyes. The two live
            // actors are drawn underneath this shared transparent foreground.
            foreach(var track in cast)
            {
                var cue=track[f];
                if(cue.Hide) continue;
                for(int y=-11;y<=-4;y++)
                {
                    int r=y is -11 or -4?5:7;
                    for(int x=-r;x<=r;x++)
                    {
                        int u=stage.AnchorX+cue.X+2*x, v=stage.AnchorY-44+cue.Y+2*y;
                        if(Image.GetPixel(u,v).A==0) continue;
                        Image.SetPixel(u,v,Color.Transparent); Image.SetPixel(u+1,v,Color.Transparent);
                        Image.SetPixel(u,v+1,Color.Transparent); Image.SetPixel(u+1,v+1,Color.Transparent);
                    }
                }
            }
        }

        // Interpolate a continuous route between named beats, including pauses.
        int DNTrack(int initial,params (int beat,int value)[] keys)
        {
            int start=0;
            foreach(var (beat,value) in keys)
            {
                if(f<=beat) return Tw(start,beat,initial,value);
                (start,initial)=(beat,value);
            }
            return initial;
        }
        int DNPeak(int start,int end,int height) =>
            f<=start || f>=end ? 0 : R(height*Sin(180.0*(f-start)/(end-start)));
        void DNSweat(int x,int y)
        {
            for(int i=0;i<3;i++) Gem(x+i*4,y+(f*2+i*5)%11,2+i%2,Cyan);
        }
        void DNBlush(int x,int y)
        {
            for(int s=-1;s<=1;s+=2) for(int j=0;j<3;j++)
                Line(x+s*(4+2*j),y-5,x+s*(4+2*j)-1,y-3,Rose);
        }
        void DNBreath(int x,int y,int s)
        {
            for(int j=0;j<3;j++)
            {
                int age=(f+4*j)%13;
                Arc(x+s*(9+age),y-3-age/2,2+age/4,2+age/4,0,360,Ice);
            }
        }
        void DNTable(int x,int y,int r)
        {
            NBeam(x-r,y,2*r+1);
            for(int s=-1;s<=1;s+=2)
            {
                NBox(x+s*(r-5)-2,y+4,5,9,NWood);
                Line(x+s*(r-5),y+4,x+s*(r-5),y+11,NCopper);
            }
        }
        void DNDango(int x,int y)
        {
            Line(x-5,y+4,x+8,y-8,NCopper);
            for(int i=0;i<3;i++)
            {
                int u=x+i*4-4,v=y-i*4;
                Disk(u,v,3,Iris); Disk(u,v,2,i==0?Mint:i==1?White:Pink);
                Dot(u-1,v-1,White);
            }
        }
        void DNBowl()
        {
            int l=DNTrack(-26,(10,-43),(32,-44),(39,-51),(54,-30),(63,-26));
            int r=DNTrack(26,(12,44),(22,36),(44,51),(63,26));
            Act(0,l,-DNPeak(28,43,17),f<8?Pose.Think:f<19?Pose.Treasure:f<29?Pose.Look:
                f<38?Pose.Shock:f<50?Pose.Special:Pose.Rest);
            Act(1,r,-DNPeak(12,20,9),f<10?Pose.Wave:f<36?Pose.Trick:f<50?Pose.Skill:Pose.Rest,-1);
            ScTorii(-83,20,20);
            int u=DNTrack(-15,(9,-25),(18,7),(34,7),(43,-28),(54,-6),(63,-6));
            int y=8-DNPeak(9,18,20)-DNPeak(32,48,13);
            NSake(u,y,10,f<20?Wine:Ice);
            if(f is >=17 and <38)
            {
                for(int j=0;j<26;j++)
                {
                    double q=j/25.0;
                    int x=R((r-10)*(1-q)+u*q),v=R(-7*(1-q)+y*q-34*q*(1-q));
                    Line(x,v,x,v+3,j%3==0?White:Cyan);
                    Dot(x,v+4,Blue);
                }
            }
            if(f is >=23 and <=51)
            {
                int w=DNTrack(0,(22,0),(35,90),(41,90),(52,0));
                for(int x=-w;x<=w;x++)
                {
                    int h=15+R(4*Sin(f*23+x*6));
                    Line(x,h,x,h+6,Cyan); Dot(x,h,White); Dot(x,h+6,Blue);
                }
                for(int j=0;j<7;j++)
                {
                    int x=R(w*Cos(f*8+j*47));
                    GoldCoin(x,11+R(4*Sin(f*23+x*6)),3);
                }
            }
            if(f>=45) GoldCoin(Tw(45,55,22,l+8),4-DNPeak(45,55,39),4);
        }
        void DNParty()
        {
            int l=DNTrack(-26,(11,-52),(30,-39),(52,-42),(63,-26));
            int r=DNTrack(26,(10,57),(24,39),(53,42),(63,26));
            Act(0,l,0,f<15?Pose.Flourish:f<22?Pose.Yawn:f<37?Pose.Think:f<50?Pose.Hum:Pose.Rest);
            Act(1,r,-DNPeak(13,24,24),f<6?Pose.Flourish:f<14?Pose.Idle:f<27?Pose.Special:
                f<46?Pose.Trick:Pose.Hum,-1,hide:f is >=6 and <13);
            int w=DNTrack(7,(7,35),(14,35),(21,7),(47,16),(63,4));
            Gap(r,16,w);
            if(f is >=6 and <=12)
            {
                for(int j=0;j<4;j++) NCloud(r-22+j*14,12-(f+j)%8,4,White,Lilac);
                NightToken(22,r,6-(f-6)*4);
            }
            if(f>=12)
            {
                int width=DNTrack(12,(12,12),(24,92),(53,92),(63,20));
                for(int s=-1;s<=1;s+=2)
                {
                    int x=s*width;
                    Line(0,-38,x,-51,Gold); Lantern(x,-46+R(2*Sin(f*24)));
                    if(f is >=22 and <56)
                    {
                        Gap(x,18,16);
                        NOni(x,8-R(9*Math.Abs(Sin(f*25+s*40))),f%3-1);
                    }
                }
                int close=DNTrack(16,(25,16),(31,7),(37,17),(45,7),(53,16));
                for(int s=-1;s<=1;s+=2) NSake(s*close,4-DNPeak(25,37,12)-DNPeak(40,50,10),7,Ice);
                if(f is >=28 and <=48)
                {
                    NPage(0,-32,14,11,NCopper);
                    for(int j=0;j<3;j++) GoldCoin(-8+8*j,-33+R(2*Sin(f*21+j*32)),2);
                }
                if(f is 31 or 32 or 45 or 46) NSparks(0,-8,9,12,Gold);
                if(f>=48) for(int j=0;j<5;j++) Music(15+j%3,-48+j*24,-19-(f*2+j*5)%18);
            }
        }

        // Lanterns, charcoal, lacquered counter and skewers share the stall's sway.
        void DNStall(int x,int y,int w,int stock,bool lit=true)
        {
            for(int s=-1;s<=1;s+=2)
            {
                int u=x+s*w;
                NBox(u-1,y-40,3,63,NWood);
                Line(u,y-40,u,y+21,Amber);
                NBox(u-4,y+20,9,3,NCopper);
                Line(u-s*8,y-35,u-s*8,y-24,Gold);
                Lantern(u-s*8,y-21+R(2*Sin(f*21+s*40)));
                if(!lit) Disk(u-s*8,y-22,4,Wine);
            }
            NBeam(x-w-4,y-42,2*w+9);
            for(int j=-w;j<=w;j++)
            {
                int k=(j+w)%15;
                if(k==14) continue;
                int v=y-30+R(2*Sin(f*13+j*3));
                Line(x+j,y-38,x+j,v,(j+w)/15%2==0?Red:Ruby);
                Dot(x+j,v,Gold);
                if(k==6) Gem(x+j,y-34,3,Cream);
            }
            NBeam(x-w-3,y+15,2*w+7);
            NBox(x-27,y+10,55,5,NCoal);
            for(int j=0;j<7;j++)
            {
                int u=x-24+j*8;
                if(lit) Flame(u,y+10+(f+j)%3);
                if(j<stock)
                {
                    NSkewer(u,y+4,f%9-4);
                    if(lit && j%2==0) NSteam(u,y-4,9+(f+j)%6,Silk);
                }
            }
        }
        void DNDrink()
        {
            int l=DNTrack(-26,(11,-45),(24,-31),(41,-32),(62,-26));
            int r=DNTrack(26,(9,39),(28,31),(54,36),(63,26));
            int bounce=f<29?0:R(4*Sin(f*40));
            Act(0,l,bounce,f<9?Pose.Wave:f<30?Pose.Trick:f<50?Pose.Skill:Pose.Hum);
            Act(1,r,-bounce,f<17?Pose.Special:f<28?Pose.Flourish:Pose.Trick,-1);
            DNStall(bounce,bounce,64,f<18?6:f<36?4:2);
            NSake(DNTrack(-12,(10,-27),(21,17),(33,20),(45,-7),(63,-9)),1-DNPeak(11,23,13),7,Ice);
            NSkewer(DNTrack(18,(15,21),(24,l+10),(35,l+10),(40,-12)),1-DNPeak(16,24,20),4);
            if(f>=27)
            {
                DNBlush(l,bounce); DNBlush(r,-bounce);
                for(int j=0;j<6;j++)
                {
                    int x=-57+j*23,h=(f*2+j*7)%25;
                    Music(15+j%3,x,-32-h);
                    if(j%2==1) NSparrow(x+11,-35-h,1);
                }
            }
        }
        void DNFrost()
        {
            int l=DNTrack(-26,(12,-54),(26,-44),(37,-47),(49,-64),(63,-26));
            int r=DNTrack(26,(9,57),(21,27),(25,8),(39,8),(51,50),(63,26));
            Act(0,l,-DNPeak(15,28,12),f<11?Pose.Wave:f<28?Pose.Skill:f<36?Pose.Shock:f<53?Pose.Treasure:Pose.Hum);
            Act(1,r,-DNPeak(14,25,16),f<15?Pose.Special:f<24?Pose.Dash:f<37?Pose.Stretch:f<48?Pose.Think:Pose.Special,
                -1,f is >=24 and <37 ? 2:-1);
            int iceX=DNTrack(-36,(12,-38),(23,-15),(34,-15),(47,-5),(63,-5));
            int iceY=-6-DNPeak(13,29,11);
            if(f<35)
            {
                for(int j=0;j<6;j++) Gem(iceX-j*5,iceY+R(4*Sin(f*28+j*60)),2+j%3,Ice);
                if(f>=23) for(int j=0;j<3;j++) Arc(r,0,20+j*3,21+j*3,108,252,j==1?Mint:NLime);
            }
            else
            {
                int size=Tw(35,46,2,14);
                Facet(iceX,-6,size,Ice);
                Arc(iceX,-6,size+3,size+3,10*f,10*f+240,Cyan);
            }
            int swarm=DNTrack(46,(14,29),(26,49),(39,56),(56,0),(63,-5));
            for(int i=0;i<24;i++)
            {
                int a=71*i+11*f;
                LightBug(swarm+R((18+i%11)*Cos(a)),-7+R((18+i%7)*Sin(a)),1+i%2);
            }
            if(f>52) Star(iceX,-6,2+f%5,NLime);
        }
        void DNFireflies()
        {
            int l=DNTrack(-26,(9,-52),(26,-33),(45,-31),(62,-26));
            int r=DNTrack(26,(7,38),(32,33),(53,37),(63,26));
            Act(0,l,-DNPeak(6,26,18),f<9?Pose.Think:f<32?Pose.Special:f<43?Pose.Hum:Pose.Wave);
            Act(1,r,0,f<10?Pose.Treasure:f<28?Pose.Special:f<38?Pose.Flourish:f<48?Pose.Trick:Pose.Hum,-1);
            DNStall(0,0,66,Tw(5,24,0,7),f>=15);
            for(int j=0;j<36;j++)
            {
                int a=j*57+f*11;
                int x=l+R(25*Cos(a)), y=-20+R(18*Sin(a));
                int u=j%2==0?-58:58;
                x=NMix(x,u+R(10*Cos(a)),f-7,14);
                y=NMix(y,-21+R(11*Sin(a)),f-7,14);
                int k=j-18;
                int h=-47-R(11*Math.Abs(Sin(k*10)))+R(3*Sin(f*21));
                x=NMix(x,k*4,f-32,14); y=NMix(y,h,f-32,14);
                LightBug(x,y,(f+j)%4==0?2:1);
            }
            if(f>25)
            {
                Music(17,10+R(6*Sin(f*24)),-12-(2*f)%19);
                if(f>38) NSparrow(Tw(39,63,-42,56),-50+R(5*Sin(f*33)),1);
            }
        }
        void DNDinner()
        {
            int l=DNTrack(-26,(9,-63),(23,-29),(47,-34),(55,-29),(63,-26));
            int r=DNTrack(26,(11,55),(24,44),(43,38),(54,49),(63,26));
            int feet=f<22?-DNPeak(0,22,11):0;
            Act(0,l,feet,f<8?Pose.Look:f<21?Pose.Cruise:f<44?Pose.Trick:f<52?Pose.Wave:Pose.Rest);
            Act(1,r+(f is >18 and <47 ? f%3-1:0),0,f<12?Pose.Special:f<20?Pose.Shock:f<40?Pose.Flourish:f<52?Pose.Treasure:Pose.Nap,-1);
            int count=7-NLimit((f-16)/4,7);
            int stall=Tw(0,14,15,4);
            DNStall(stall,0,92,count,f<49);
            for(int j=0;j<6;j++) NSteam(stall-24-j*8,-4-j*2,6+j,Silk);
            if(f<21)
            {
                for(int j=0;j<4;j++) S7Butterfly(l-18-j*4,feet+j*5,Pink,f+j);
            }
            else
            {
                if(f<49)
                {
                    int q=(f-21)%4;
                    NSkewer(NMix(22,l+7,q,3),3-R(12*Sin(q*60)),2);
                    DNSweat(r+13,-19);
                }
                for(int j=0;j<7-count;j++) Line(-29+j*2,18,-24+j*2,12,Gold);
            }
            if(f>=45)
            {
                int x=r-5;
                NBox(x-12,6,25,11,NWood); NBeam(x-13,4,27);
                NOval(x,5,9,2,Velvet); Gem(x,12,3,Gold);
                ScWord(r,-32,true,Gold,2);
                for(int s=-1;s<=1;s+=2) Gem(r+s*6,-5+f%7,2,Cyan);
            }
        }

        void DNMoon()
        {
            // Three charges. The first two are dodged, the third stops at the horns.
            int l=DNTrack(-26,(9,-61),(14,-68),(20,41),(23,37),(30,-56),(33,-60),(38,-11),(49,-23),(63,-26));
            int r=DNTrack(26,(10,66),(18,8),(25,-14),(32,51),(38,16),(49,22),(63,26));
            int h=-DNPeak(12,24,19)-DNPeak(24,34,20);
            int shake=f is >=37 and <=43 ? f%3-1:0;
            int face=f is >=20 and <=30?-1:1;
            Act(0,l+shake,-DNPeak(8,15,8),f<8?Pose.Idle:f<44?Pose.Trick:f<51?Pose.Look:f<55?Pose.Think:Pose.Walk,
                face,f is >=10 and <44 ? 1+f/3%2:-1);
            Act(1,r+shake,h,f<10?Pose.Treasure:f<15?Pose.Shock:f<34?Pose.Cruise:f<45?Pose.Stretch:
                f<51?Pose.Wave:f<55?Pose.Flourish:Pose.Walk,f>=55?1:-face,f is >=34 and <45?3:-1);
            NMoon(0,-50,DNTrack(5,(10,16),(44,16),(63,8)));
            for(int s=-1;s<=1;s+=2)
            {
                NBamboo(s*91,22,74,s); NBamboo(s*79,22,47,s);
                for(int i=0;i<4;i++) ScLeaf(s*(47+11*i),-38+(f+13*i)%54,NLeaf);
            }
            if(f is >=10 and <38)
            {
                for(int i=0;i<8;i++)
                {
                    int x=l-face*(13+i*4);
                    Line(x,-10+i*4,x-face*(4+i%3),-12+i*4,i%2==0?Mint:Ice);
                }
                Arc(l,2,21,25,face==1?-87:93,face==1?78:258,Mint);
            }
            if(f is >=36 and <=44)
            {
                Line(r-6,-3,l+10,-17+shake,White);
                Line(r-6,-2,l+10,-16+shake,Silk);
                Disk(l+10,-17+shake,3,Silk);
                NSparks(0,-15,9+(f-36)*2,11,Gold);
                NCloud(-16,17,4,White,Mint);
            }
            if(f is >=45 and <55)
            {
                DNBlush(l,1); DNDango(Tw(46,54,r-6,l+10),3-DNPeak(46,54,12));
            }
            if(f>=55)
            {
                for(int j=0;j<4;j++) Flame(-67+j*39,11+R(3*Sin(f*37+j*60)));
                DNDango(l+9,3);
            }
        }
        void DNClass()
        {
            int l=DNTrack(-26,(8,-59),(32,-54),(45,-43),(58,-41),(63,-26));
            int r=DNTrack(26,(9,52),(26,55),(42,48),(57,54),(63,26));
            Act(0,l,-DNPeak(10,18,13)-DNPeak(46,54,10),f<10?Pose.Think:f<19?Pose.Special:f<27?Pose.Shock:
                f<46?Pose.Look:f<56?Pose.Wave:Pose.Hum);
            Act(1,r,0,f<14?Pose.Skill:f<26?Pose.Flourish:f<46?Pose.Skill:f<55?Pose.Think:Pose.Wave,-1);
            int y=DNTrack(-42,(9,-27),(51,-27),(63,-42));
            NBox(-36,y-16,73,32,NWood); NBox(-34,y-14,69,28,0x215658);
            NBeam(-37,y+13,75);
            ScDigit(-25,y,2,3,White); ScDigit(0,y,3,3,White);
            Line(-16,y,-9,y,Gold); Line(-12,y-4,-12,y+4,Gold);
            Line(9,y-2,15,y-2,Gold); Line(9,y+2,15,y+2,Gold);
            if(f<10) ScWord(25,y,true,White,2);
            else if(f<45)
            {
                ScDigit(25,y,9,3,Cyan);
                if(f>=18) { Line(18,y-9,32,y+9,Red); Line(18,y+9,32,y-9,Red); }
            }
            else
            {
                ScDigit(25,y,5,3,Gold); Arc(25,y,9,11,-90,Tw(46,53,-89,270),Red);
            }
            for(int j=0;j<5;j++)
            {
                int start=23+4*j;
                if(f<start || f>=59) continue;
                int x=Tw(start,start+5,r-10,j*20-40);
                int h=11-DNPeak(start,start+5,17)-DNPeak(49,56,5);
                ScFrog(x,h); ScDigit(x,h+13,j+1,1,Gold);
            }
        }
        void DNChase()
        {
            int l=DNTrack(-26,(9,-29),(16,-49),(24,-88),(34,82),(42,64),(49,72),(59,-24),(63,-26));
            int r=DNTrack(26,(9,12),(17,-2),(25,-44),(35,21),(48,14),(59,26));
            int h=-DNPeak(16,24,17)-DNPeak(25,35,42)-DNPeak(49,59,32);
            Act(0,l,h,f<10?Pose.Flourish:f<17?Pose.Skill:f<36?Pose.Cruise:f<49?Pose.Trick:f<59?Pose.Dash:Pose.Rest,
                f is >=16 and <24 || f is >=36 and <59 ? -1:1);
            Act(1,r,DNPeak(10,18,10)-DNPeak(26,34,8),f<10?Pose.Look:f<19?Pose.Shock:f<36?Pose.Dash:
                f<45?Pose.Special:f<54?Pose.Yawn:Pose.Rest,f is >=25 and <50 ? 1:-1);
            if(f<21)
            {
                NOval(-2,17,15,5,NWood); NOval(-2,16,12,4,Velvet);
                int x=Tw(1,9,-15,-3);
                Line(x,-24,x,-4,White);
                if(f<11) NCarrot(x,-3);
                else { Line(x,-4,x-9,-12,Amber); Line(x+2,-2,x+8,8,Amber); NSparks(-2,13,7+f%5,10,Gold); }
            }
            if(f is >=17 and <=37)
            {
                for(int j=0;j<7;j++)
                {
                    int x=l+(f<24?1:-1)*(4+3*j);
                    Star(x,h+13+j%2,1+j%2,Gold);
                }
                for(int j=0;j<3;j++) Arc(r,1,12+4*j,13+4*j,10*f+90*j,10*f+90*j+58,Rose);
            }
            if(f is >=34 and <=53)
            {
                int x=48;
                Figure(28,f<46?Pose.Think:Pose.Treasure,f%3,x,0,true);
                ScWord(x,-30,f<43,Gold,2);
                if(f>=39 && f<=48)
                {
                    Stamp(l-3,h-6,"rr...rr",".rrrrr.","..RRR..","..RsR..");
                    Music(17,l+10,h-25);
                }
            }
            if(f>=50)
            {
                NCarrot(Tw(50,58,62,r-10),3-DNPeak(50,58,28));
                NCarrot(l+9,h+2);
                if(f>58) { DNBreath(l,0,-1); DNBreath(r,0,1); }
            }
        }
        void DNMortar(int x,int y,int q)
        {
            int v=R(7*Sin(q*56));
            for(int i=-2;i<=2;i++) Line(x+i,y+v,x+12+i,y-20+v,i==0?Gold:NCopper);
            NOval(x,y+v,5,4,NCopper);
            for(int j=0;j<10;j++) Line(x-13+j/2,y+j,x+13-j/2,y+j,j>7?Night:Ice);
            NOval(x,y,14,3,Blue); NOval(x,y,12,2,NPine);
            for(int i=0;i<6;i++)
            {
                int a=23+i*25,d=(q*2+i*13)%16;
                Disk(x+R(d*Cos(a)),y-2-R((10+v)*Sin(d*11)),1,NLeaf);
            }
        }
        void DNShift()
        {
            int l=DNTrack(-26,(8,-38),(17,-24),(29,-57),(40,-90),(49,-79),(56,-53),(63,-26));
            int r=DNTrack(26,(7,39),(22,40),(29,76),(44,60),(53,27),(63,26));
            Act(0,l,-DNPeak(31,43,19),f<10?Pose.Look:f<21?Pose.Treasure:f<29?Pose.Skill:
                f<43?Pose.Cruise:f<52?Pose.Shock:Pose.Think,f is >=23 and <=43?-1:1);
            Act(1,r,0,f<11?Pose.Wave:f<22?Pose.Flourish:f<36?Pose.Special:f<45?Pose.Think:Pose.Treasure,
                f is >=21 and <35 ? 1:-1);
            DNMortar(0,10,f<8?0:f);
            if(f<25)
            {
                int x=Tw(6,16,l+9,0);
                for(int j=0;j<4;j++) ScLeaf(x+3*j,2-j*3,NLeaf);
                Bottle(Tw(12,20,12,r-8),6-DNPeak(12,20,13),Mint);
            }
            if(f is >=22 and <=57)
            {
                int x=DNTrack(-15,(22,-15),(30,-23),(49,-22),(57,8));
                Figure(27,f<27?Pose.Shock:f<47?Pose.Treasure:Pose.Trick,f%3,x,0);
                if(f<29 || f>=45) ScWord(x,-32,true,Gold,2);
                else DNSweat(x-10,-19);
            }
            if(f>=32)
            {
                int x=DNTrack(45,(32,45),(41,28),(49,-51),(58,-26),(63,-7));
                int y=10-DNPeak(39,51,48);
                DNMortar(x,y,f-32);
                if(f is >=44 and <=51) ScWord(l,-32,false,Red,2);
            }
        }
        void DNExperiment()
        {
            int l=DNTrack(-26,(9,-35),(19,-29),(31,-46),(51,-43),(63,-26));
            int r=DNTrack(26,(10,29),(25,49),(53,40),(63,26));
            bool change=f is >=24 and <=54;
            Act(0,l,0,f<10?Pose.Think:f<19?Pose.Shiver:f<32?Pose.Shock:f<55?Pose.Wave:Pose.Trick,1,hide:change);
            Act(1,r,0,f<13?Pose.Treasure:f<24?Pose.Think:f<54?Pose.Flourish:Pose.Wave,-1);
            if(f<23)
            {
                int x=Tw(4,14,r-10,l+9);
                Bottle(x,4-DNPeak(11,22,11),Lilac);
                if(f>12) for(int j=0;j<4;j++) Gem(x+5+j*3,4-(f*2+j*6)%18,1+j%2,Plum);
            }
            if(change)
            {
                // Re-rasterise the supplied cel at a smaller integer grid size.
                // Keep the soles anchored, and recolour the white ears only.
                int height=DNTrack(44,(29,44),(36,23),(48,23),(54,44));
                int width=R(36*height/44.0);
                using var body=Effects.Paint(27,f<34?Pose.Shock:Pose.Wave,f%3);
                for(int j=0;j<height;j++) for(int i=0;i<width;i++)
                {
                    int y=j*44/height;
                    var c=body.GetPixel(i*36/width*2,2*y);
                    if(c.A==0) continue;
                    int ink=y<=8 && c.R>168 ? c.G>157?Lilac:Plum : c.ToArgb()&0xffffff;
                    Dot(l-width/2+i,22-height+j,ink);
                }
                int u=l-23;
                Line(u,-23,u,22,Gold);
                for(int j=0;j<=44;j+=4) Line(u,22-j,u+(j%12==0?7:3),22-j,Gold);
                Line(u,22-height,u+15,22-height,Red);
                if(f is <=29 or >=49) NSparks(l,0,24,16,Lilac);
            }
            if(f>=22)
            {
                NPage(6,-7,13,19,Night);
                Line(10,5-f%17,25,-16-f%17,Red);
                Arc(4,2,8,4,-90,Tw(35,50,-89,270),Red);
            }
            if(f>=55) NCloud(l,17,5,Ice,Lilac);
        }

        void DNHome()
        {
            int l=DNTrack(-26,(8,-57),(18,-35),(30,-9),(40,-24),(52,-23),(63,-26));
            int r=DNTrack(26,(9,44),(36,49),(53,24),(63,26));
            Act(0,l,0,f<8?Pose.Walk:f<15?Pose.Treasure:f<24?Pose.Yawn:f<41?Pose.Look:f<55?Pose.Flourish:Pose.Hum);
            Act(1,r,0,f<33?Pose.Trick:f<40?Pose.Shock:f<52?Pose.Wave:Pose.Flourish,-1);
            DNTable(-78,10,23);
            Bottle(Tw(5,13,l+6,-88),5-DNPeak(5,13,9),Mint);
            TeaCup(-72,5);
            NBox(-67,10,20,13,NCopper); NBeam(-68,9,22);
            int sock=Tw(17,26,-17,-56), top=12-DNPeak(17,26,23);
            if(f<27) Stamp(sock-2,top,"rrrrr","wwwii","wwwii","wwwii","wwwiiww","wwwwwwii",".iiiiii");
            int treat=Tw(24,32,11,-55);
            if(f<33) DNDango(treat,15-DNPeak(24,32,29));
            if(f is >=31 and <=43)
            {
                int x=Tw(31,43,r-4,-56),y=6-DNPeak(31,43,34);
                NBox(x-12,y-5,25,12,Velvet); NBox(x-7,y-4,15,9,Blue);
                Line(x-11,y,x-8,y,White); Line(x-10,y-2,x-10,y+2,White);
                Disk(x+10,y,2,Red); Star(x,y,2,Gold);
            }
            if(f<33) for(int j=0;j<4;j++) Music(15+j%3,r+12+j*7,-23-(f*2+j*4)%19);
            if(f>=37)
            {
                int x=Tw(44,56,l+15,r-15);
                Disk(x,7,7,f<44?Amber:Cream);
                for(int j=0;j<6;j++)
                {
                    int a=60*j,d=Tw(39,49,4,13);
                    Disk(x+R(d*Cos(a)),7+R(d*Sin(a)),3,Gold);
                }
                if(f>=53) { DNBlush(r,0); DNBreath(l,0,-1); }
            }
            if(f>=44) for(int j=0;j<3;j++) Blossom(r-10+11*j,-29+R(4*Sin(f*18+j*90)));
        }
        void DNBitter()
        {
            int l=DNTrack(-26,(12,-48),(27,-27),(41,-43),(55,-34),(63,-26));
            int r=DNTrack(26,(12,48),(20,29),(34,60),(47,75),(56,44),(63,26));
            Act(0,l,0,f<14?Pose.Special:f<26?Pose.Treasure:f<37?Pose.Think:f<54?Pose.Treasure:Pose.Wave);
            Act(1,r,-DNPeak(21,31,16)-DNPeak(40,51,19),f<10?Pose.Trick:f<18?Pose.Look:f<25?Pose.Shiver:
                f<36?Pose.Shock:f<43?Pose.Special:f<52?Pose.Dash:Pose.Yawn,f is >=43 and <53?1:-1);
            int x=Tw(8,19,l+10,r-12);
            if(f<26)
            {
                Bottle(x,4-DNPeak(15,25,10),NLeaf);
                for(int j=0;j<3;j++) Arc(x-j*4,-6-(f+j*5)%14,1+j,1+j,0,360,Mint);
            }
            if(f is >=21 and <40)
            {
                DNSweat(r+12,-15);
                int u=Tw(24,34,r-9,l+15);
                Flame(u,-5); Flame(u+7,1);
                if(f>=33) ScWord(l,-32,true,Gold,2);
            }
            if(f>=32)
            {
                int k=Tw(32,44,3,13),v=Tw(34,49,-17,12);
                NBox(v-k/2,-3-2*k,k,k+5,Ice); NBox(v-k/2-1,-3-2*k,k+2,4,NCopper);
                NOval(v,2,k+3,k+4,Night); NOval(v,1,k+1,k+2,Ice);
                for(int j=-k/2;j<k;j++)
                {
                    int w=R(Math.Sqrt(k*k-j*j));
                    Line(v-w,j+2,v+w,j+2,j==-k/2?Lilac:Plum);
                }
                for(int j=0;j<4;j++) Arc(v-6+4*j,-4-2*k-(f+5*j)%16,2+j%3,2+j%3,0,360,Lilac);
                if(f>=46) ScWord(r,-31,false,Red,2);
            }
            DNTable(0,19,20);
        }

        // The firebird crosses the right half while five streams from the
        // jeweled branch braid around one another on the left.
        void DNPhoenix(int x,int y,int spread)
        {
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<7;j++)
                {
                    int a=15+10*j+R(6*Sin(f*31));
                    NFeather(x+2+j,y+s*3,s*a,spread+5-j,j%2==0?Red:Ruby);
                }
                for(int j=0;j<3;j++)
                    for(int i=0;i<spread+3;i++)
                    {
                        int v=y+s*(j*4+R(4*Sin(i*12+f*34)));
                        Dot(x+i,v,j==1?Gold:Red); Dot(x+i,v+1,j==1?Cream:Amber);
                    }
            }
            Stamp(x-10,y-6,"......r..r","....rrggr","...rrrggrrr","..rgrggggrgg",
                ".rgdwggggggr","ggggggwwggrr","..rrggwgggrr","....rgwgggrr","....rrgggrr","......rrr");
        }
        void DNRivals()
        {
            int l=DNTrack(-26,(6,-32),(15,-81),(31,-73),(39,-67),(44,-90),(51,-71),(60,-31),(63,-26));
            int r=DNTrack(26,(7,34),(16,83),(31,79),(39,64),(45,89),(51,68),(60,31),(63,26));
            int lh=-DNPeak(9,45,25), rh=-DNPeak(12,46,23);
            Act(0,l,lh,f<8?Pose.Skill:f<14?Pose.Dash:f<40?Pose.Special:f<46?Pose.Shock:
                f<52?Pose.Rest:f<57?Pose.Shock:Pose.Rest,f is >=8 and <14?-1:1);
            Act(1,r,rh,f<6?Pose.Think:f<13?Pose.Launch:f<41?Pose.Special:f<45?Pose.Toss:
                f<52?Pose.Yawn:f<56?Pose.Think:Pose.Rest,f is >=7 and <14?1:-1);
            if(f<9)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    int x=s*(29+f);
                    ScWord(x,-31,f<5,s==1?Amber:Rose,2);
                    Line(x,-23,s*10,-19,s==1?Amber:Rose);
                }
                if(f>=5) Stamp(-3,-26,"...ggg","..ggg",".ggg","gggggg","...gg","..gg",".gg","g");
            }
            if(f is >=9 and <43)
            {
                // Five treasure seals occupy a half-circle in front of the caster.
                int open=Tw(9,16,7,29);
                for(int j=-2;j<=2;j++)
                {
                    int a=j*37, x=l+R(open*Cos(a)),y=lh+R(open*Sin(a));
                    Arc(x,y,7,7,f*13,f*13+310,Gold);
                    switch(j)
                    {
                        case -2: Disk(x,y,5,Cyan); Star(x-2,y-2,2,Mint); break;
                        case -1: NSake(x,y-1,5,Cream); break;
                        case 0: Flame(x,y); break;
                        case 1: Stamp(x-4,y-3,"..wwwww",".wswswsw","wswswswsw",".wswswsw","..wswsw","...rrr"); break;
                        case 2:
                            for(int i=-1;i<=1;i++) { Line(x,y+4,x+i*4,y-3,Gold); Gem(x+4*i,y-3,2,Spectrum[i+2]); }
                            break;
                    }
                    int remaining=Math.Min(19,f-12);
                    for(int k=0;k<remaining;k++)
                    {
                        double t=((f*2+2*k+3*j+72)%36)/36.0;
                        int u=R(x*(1-t)),v=R(y*(1-t)+t*(-9)+16*Sin(t*360+j*57)*Sin(t*180));
                        Facet(u,v,1+(k%3),Spectrum[j+3]);
                    }
                }
                for(int i=0;i<6;i++)
                {
                    int x=r-13-i*7;
                    int y=rh-17+R(6*Sin(f*29+i*43));
                    if(f<=23) NFeather(x,y,-54,12+i,Red);
                }
                if(f>=18)
                {
                    int x=DNTrack(51,(18,51),(27,19),(32,29),(39,9));
                    DNPhoenix(x,-10+R(5*Sin(f*24)),Tw(18,27,7,32));
                    for(int j=0;j<12;j++)
                    {
                        int u=6+(j*19+3*f)%44, v=-9+R(32*Sin(j*73+f*24));
                        if(j%4==0) Flame(u,v); else Gem(u,v,2,Amber);
                    }
                }
            }
            if(f is >=30 and <48)
            {
                int r0=DNTrack(1,(30,1),(37,12),(41,38),(48,3));
                for(int i=0;i<18;i++)
                {
                    int a=i*20+f*17, d=r0+R(6*Sin(i*75+f*21));
                    Line(R(d*Cos(a)),-9+R(d*Sin(a)),R((d+10)*Cos(a)),-9+R((d+10)*Sin(a)),Spectrum[i%7]);
                }
                Disk(0,-9,r0,Red); Disk(0,-9,r0*4/5,Gold); Disk(0,-9,r0*3/5,Cream);
                Star(0,-9,r0/2+1,White);
            }
            if(f>=42)
            {
                for(int j=0;j<15;j++)
                {
                    int x=-84+12*j;
                    NOval(x,20+j%3,6+j%4,3+j%3,j%2==0?NCoal:NWood);
                    if(j%3==0 && f<57) NSteam(x,17,18-f%6,0xb3b1c3);
                }
                if(f is >=50 and <=56)
                {
                    ScWord(l,-34,false,Rose,2);
                    Arc(l+24,-15,5,11,195,345,Velvet); Arc(l+33,-16,5,9,0,167,Velvet);
                    DNBreath(r,0,1);
                }
                if(f>=55)
                {
                    DNTable(0,14,17); TeaCup(-8,9); TeaCup(8,9);
                    NSteam(-8,4,14,White); NSteam(8,4,14,White);
                    if(f>=58) { DNBlush(l,0); DNBlush(r,0); }
                }
            }
        }
        void DNSpar()
        {
            // A bow, one sword pass, a ranged reply, then a simultaneous parry.
            int l=DNTrack(-26,(7,-30),(15,-73),(20,-63),(24,12),(29,61),(35,65),(40,32),(46,14),(52,-44),(63,-26));
            int r=DNTrack(26,(7,30),(15,76),(21,59),(25,-7),(30,-65),(37,-57),(44,-19),(46,-14),(53,42),(63,26));
            int h=-DNPeak(19,31,41);
            int face=f is >=25 and <48?-1:1;
            Act(0,l,-DNPeak(32,42,19),f<7?Pose.Look:f<13?Pose.Launch:f<20?Pose.Stand:f<28?Pose.Special:
                f<34?Pose.Dash:f<48?Pose.Special:f<54?Pose.Toss:Pose.Rest,face);
            Act(1,r,h-DNPeak(46,53,31),f<7?Pose.Look:f<12?Pose.Launch:f<19?Pose.Stand:f<28?Pose.Cruise:
                f<41?Pose.Special:f<48?Pose.Dash:f<54?Pose.Fall:Pose.Rest,-face);
            if(f<17)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    Arc(s*(s<0?-l:r),19,12+f,3,0,360,s<0?Mint:Rose);
                    if(f>=8) ScWord(15*s,-23,false,Gold);
                }
            }
            if(f is >=14 and <=49)
            {
                int a=face==1?-84:98;
                S7Soul(l-face*17,-21+R(6*Sin(f*30)),f*13);
                if(f is >=19 and <30 || f>=39)
                {
                    int reach=21+f%10;
                    for(int j=0;j<5;j++)
                    {
                        int k=a+f%5*5+j*6;
                        Arc(l,-5,reach+j,26+j,k,k+107,j==0?White:j<3?Ice:Mint);
                    }
                    Line(l+8*face,2,l+30*face,-18,Mint);
                    Line(l+8*face,3,l+30*face,-17,White);
                }
                if(f>=28)
                {
                    for(int j=0;j<5;j++)
                    {
                        int x=NMix(r+10,Math.Max(2,l-12),f-28-j,10);
                        int y=-8+R(11*Sin(j*51+f*18));
                        if(f>39 && j<3) y-=3*(f-39);
                        Arc(x,y,5,8,0,360,Rose); Disk(x,y,3,Ruby); Gem(x,y,2,White);
                    }
                    for(int x=r+10;x<l-9;x++) Dot(x,-8+R(6*Sin(f*41+x*15)),Lilac);
                }
            }
            if(f is >=43 and <53)
            {
                int q=f-43;
                NSparks(0,-7,6+q*4,18,Gold);
                for(int s=-1;s<=1;s+=2)
                    Line(-32*s,-32,32*s,18,s==1?Mint:Pink);
                if(q<6) Star(0,-7,10+q,Gold);
            }
            if(f>=53)
            {
                DNBreath(l,0,-1); DNBreath(r,0,1);
                for(int s=-1;s<=1;s+=2)
                {
                    int x=s<0?l+7:r-7;
                    Stamp(x-3,3+f%3,"..www","wwrrwww","wrrrrrw","wwrrwww","..www");
                }
            }
        }

        void DNSong()
        {
            int l=DNTrack(-26,(9,-44),(18,-68),(27,-45),(40,-8),(50,-56),(63,-26));
            int r=DNTrack(26,(12,63),(23,48),(37,53),(52,44),(63,26));
            int h=-DNPeak(13,22,11)-DNPeak(29,44,19);
            Act(0,l,-DNPeak(18,26,12)-DNPeak(28,38,14),f<6?Pose.Wave:f<16?Pose.Special:f<47?Pose.Treasure:f<55?Pose.Flourish:Pose.Hum);
            Act(1,r,h,f<10?Pose.Think:f<18?Pose.Wave:f<48?Pose.Trick:f<56?Pose.Skill:Pose.Hum,-1);
            int count=DNTrack(6,(12,32),(54,32),(63,9));
            S7Keys(-count*5/2,20,count,(f*3)%count);
            if(f<14)
            {
                for(int j=0;j<=Math.Min(f,7);j++) Music(17,-34+j*9,-18-j*3+R(3*Sin(f*30+j*56)));
                return;
            }
            S7Staff(17,-42,86,5);
            for(int j=0;j<9;j++)
            {
                int age=f-18-3*j;
                if(age<0) continue;
                int x=NMix(r-10,-76+15*j,age,18), y=NMix(h-7,-43+R(5*Sin(f*19+j*30)),age,14);
                if(age<7) Music(16,x,y);
                else if(f<56 || j==8)
                {
                    if(f>=49)
                    {
                        x=NMix(x,j==8?0:-103+j*3,f-49,8);
                        y=NMix(y,j==8?6:-53,f-49,8);
                    }
                    NSparrow(x,y,-1);
                }
            }
            if(f>=48) Stamp(-3,10,".wwwww","..wwww","...ww.","..ww..",".ww...","wwwwww");
        }
        void DNBamboo()
        {
            int l=DNTrack(-26,(8,-69),(15,-42),(23,10),(32,59),(38,81),(46,-10),(56,-48),(63,-26));
            int r=DNTrack(26,(8,55),(13,72),(19,-3),(27,52),(35,-54),(46,-72),(56,49),(63,26));
            int leap=-DNPeak(10,17,19)-DNPeak(18,24,22)-DNPeak(26,34,23)-DNPeak(38,48,36);
            int rabbit=-DNPeak(12,20,31)-DNPeak(21,28,31)-DNPeak(29,37,42)-DNPeak(49,58,36);
            Act(0,l,leap,f<8?Pose.Look:f<38?Pose.Flourish:f<50?Pose.Dash:f<56?Pose.Shock:Pose.Think,
                f is >=35 and <54?-1:1);
            Act(1,r,rabbit,f<10?Pose.Trick:f<36?Pose.Cruise:f<48?Pose.Skill:f<56?Pose.Wave:Pose.Hum,
                f is >=19 and <28 || f is >=36 and <56 ? 1:-1,hide:f is >=8 and <=13 or >=20 and <=22 or >=28 and <=30);
            for(int j=-1;j<=1;j++)
            {
                int x=54*j;
                NBamboo(x+13,21,42+j*6,1);
                NBox(x-12,7,25,17,NPine); NBox(x-10,8,21,14,NLeaf);
                NOval(x,6,13,4,NLime); NOval(x,6,11,3,NPine);
                Line(x-10,20,x+11,20,NLime);
                if(f>=7 && f<37)
                {
                    int peek=(f+7*j+21)%12;
                    if(peek<8) for(int s=-1;s<=1;s+=2)
                    {
                        NOval(x+4*s,3-peek,2,6,White); Line(x+4*s,1-peek,x+4*s,5-peek,Pink);
                    }
                }
                if(Math.Abs(l-x)<16 && f is >=12 and <=34)
                    for(int k=0;k<4;k++) ScLeaf(x-18+11*k,-16+R(10*Sin(38*f+k*45)),NLeaf);
            }
            if(f>=38)
            {
                for(int i=0;i<4;i++) SpringToken(12,71-i*24,29+i%2*6);
                if(f>=50)
                {
                    for(int i=0;i<2;i++)
                    {
                        int u=l-17-i*4;
                        Arc(u,1,11,10,99,283,NCopper);
                        Gem(u-1,-9,3,White);
                    }
                    ScWord(l,-31,true,Gold,2); Music(17,r+9,-28);
                }
            }
        }
        void DNHungry()
        {
            int l=DNTrack(-26,(6,-42),(16,39),(23,68),(32,-39),(38,-75),(47,15),(55,-26),(63,-26));
            int r=DNTrack(26,(12,83),(20,64),(29,-8),(37,-81),(47,70),(54,34),(63,26));
            // Give the bird the high lane through both hairpins. The skewers
            // still travel between the actual hand positions on every beat.
            int ly=-DNPeak(6,18,16)+DNTrack(0,(17,0),(21,10),(24,6),(27,15),(34,5),(39,10),(46,0))-DNPeak(42,51,19);
            int ry=DNTrack(0,(5,0),(14,-34),(22,-30),(26,-20),(30,-32),(35,-35),(41,-43),(49,0));
            int facing=f is >=18 and <37?-1:1;
            Act(0,l,ly,f<6?Pose.Special:f<46?Pose.Cruise:f<53?Pose.Trick:Pose.Rest,f>=47?1:facing);
            Act(1,r,ry,f<5?Pose.Shock:f<48?Pose.Dash:f<55?Pose.Flourish:Pose.Rest,f>=48?-1:facing);
            if(f<=47)
            {
                for(int j=1;j<5;j++)
                {
                    int x=l-facing*(10+5*j);
                    Disk(x,ly+R(3*Sin(f*24+j*47)),8-j,Velvet);
                }
                for(int j=0;j<4;j++)
                {
                    int age=f-6-j*10;
                    if(age<0 || age>12) continue;
                    int u=NMix(r,l,age,12),v=NMix(ry,ly,age,12)-R(12*Sin(15*age));
                    NSkewer(u,v,4); Star(u+4,v-7,2,Gold);
                }
                if(f<9) ScWord(r,ry-25,false,Gold,1);
                if(f>11 && f<35) DNSweat(r+11,ry-18);
                if(f>36) NSparks(0,-5,11+f%7,10,Gold);
            }
            else
            {
                DNTable(0,13,18);
                for(int s=-1;s<=1;s+=2)
                {
                    NSkewer(s*Tw(49,58,7,18),2-DNPeak(53,63,7),4);
                    NSteam(s*12,-7,12,Silk);
                    Music(16+s,s*33,-29+R(4*Sin(f*30+s*40)));
                }
                Lantern(0,-38+f%3);
            }
        }
    }
}
