// Small plays for two actors. The stage is painted once, actor cels remain independent.
static partial class StageArt
{
    internal static (string title,string caption) SpringLabel(int a,int b) => (a,b) switch
    {
        (1,13) => ("借书不成，双重魔炮","人偶拦下借书的魔理沙，一句夸奖让爱丽丝红了脸。两人背靠背，把星光和丝线轰向两边。"),
        (3,14) => ("花环换春天","大妖精和莉莉白隔空抛出两顶花冠，撞散的花瓣落地开成一座小花园。"),
        (4,11) => ("雪堆借我靠一下","琪露诺造冰，蕾蒂降温。戳了两下没叫醒雪女，琪露诺干脆也靠着她睡了。"),
        (7,13) => ("人偶的第八种魔法","元素和人偶该怎样合阵？两人背过身去，一声咳嗽让上海人偶端着茶跑回来。"),
        (8,18) => ("从者茶会","咲夜边听边续茶，妖梦比划起主人一天的饭量。两人朝各自家里看了一眼，同时叹气。"),
        (11,14) => ("春追着冬跑","莉莉白一路追着蕾蒂撒花，雪花化作雨滴。一个喷嚏过后，她把最后一朵花塞给了蕾蒂。"),
        (12,20) => ("罚你睡在九尾里","闯祸的橙躲到蓝身后。蓝替她道歉、擦脸、梳毛，又悄悄塞了条鱼干。"),
        (12,21) => ("隙间里的膝枕","紫一招手，橙扑进怀里。紫隔着隙间给蓝递公文，另一只手还在挠猫耳朵。"),
        (15,16) => ("慢一点，梅露兰","琴弓刚举起来，小号已经冲了出去。两行越跑越远的音符竟在最后一拍叠成和弦。"),
        (15,17) => ("弓弦与黑白键","姐姐要莉莉卡评理，幺妹把两边的拍子都录进琴键，请幽灵听众来投票。"),
        (16,17) => ("号角滑音","梅露兰的高音震飞了琴键。莉莉卡踏着散落的音阶追上她，顺手接了一段滑奏。"),
        (18,19) => ("最后一串团子","妖梦想讲道理，幽幽子只伸了伸手。盘里的、手里的，连半灵藏的那份也飞了过去。"),
        (19,21) => ("樱花与偷酒","紫从隙间偷取珍藏，幽幽子忙着吃樱饼。说起年龄，两人同时微笑，酒杯却结了霜。"),
        (20,21) => ("九条尾巴都说喜欢","蓝一本正经地汇报工作。紫偷偷从隙间拍拍她的头，九条尾巴全摇了起来。"),
        (14,19) => ("花与吃货","看幽幽子盯着花瓣，莉莉白干脆下了一场花雨。幽幽子把花瓣卷起来，一口吃掉了。"),
        (15,19) => ("庭院音乐会","樱树下的小提琴曲引来了幽灵听众。露娜萨才松一口气，掌声又把她请回台上。"),
        (0,20) => ("谁在念叨我们","蓝替紫接待灵梦，两人越聊越投机。隙间那头，紫和神社巫女忽然一起打了个喷嚏。"),
        _ => throw new ArgumentOutOfRangeException(nameof(b))
    };

    sealed partial class Ink
    {
        public void DuetSpring(int a,int b)
        {
            switch((a,b))
            {
                case (1,13): DS7MasterSpark(); break;
                case (3,14): DS7Garlands(); break;
                case (4,11): DS7Rink(); break;
                case (7,13): DS7Research(); break;
                case (8,18): DS7Break(); break;
                case (11,14): DS7Seasons(); break;
                case (12,20): DS7Groom(); break;
                case (12,21): DS7Lap(); break;
                case (15,16): DS7Race(); break;
                case (15,17): DS7Judge(); break;
                case (16,17): DS7Glissando(); break;
                case (18,19): DS7Dango(); break;
                case (19,21): DS7Sake(); break;
                case (20,21): DS7Tails(); break;
                case (14,19): DS7Roll(); break;
                case (15,19): DS7Concert(); break;
                case (0,20): DS7Visit(); break;
                default: throw new ArgumentOutOfRangeException(nameof(a));
            }
        }

        // A few shared props. All their coordinates are relative to the two players.
        int DS7Lift(int start,int end,int height) =>
            f<=start || f>=end ? 0 : R(height*Sin(180.0*(f-start)/(end-start)));

        void DS7Table(int x,int y,int w)
        {
            for(int s=-1;s<=1;s+=2)
            {
                int u=x+s*(w-5);
                S7Bar(u-2,y,u+2,y+10,Velvet);
                Line(u,y+2,u,y+9,0xb8664a);
            }
            S7Bar(x-w-1,y,x+w+1,y+4,Velvet);
            S7Bar(x-w,y,x+w,y+2,0xb8664a);
            Line(x-w+1,y,x+w-1,y,Gold);
            for(int j=-w+3;j<w;j+=5) Dot(x+j,y+2,Cream);
        }
        void DS7Pot(int x,int y,int cupX,int cupY,bool pour)
        {
            int d=cupX>x?1:-1;
            if(pour)
                for(int j=0;j<20;j++)
                {
                    int u=x+9*d+(cupX-x-9*d)*j/20,v=y-3+(cupY-y+3)*j*j/400;
                    Dot(u,v,Amber); Dot(u+d,v,(f+j)%4==0?Cream:Gold);
                }
            Arc(x-6*d,y,5,4,0,360,Ice);
            for(int i=-1;i<=1;i++) Line(x+4*d,y+2+i,x+10*d,y-4+i,Ice);
            NOval(x,y,8,7,Navy); NOval(x,y,7,6,White); NOval(x-2,y+2,4,2,Ice);
            Line(x-5,y-4,x+5,y-4,Gold); Disk(x,y-7,2,Gold); Blossom(x,y+1);
        }
        void DS7Book(int x,int y,int w)
        {
            for(int side=-1;side<=1;side+=2)
                for(int i=0;i<w;i++)
                {
                    int u=x+i*side,v=y-R(4*Sin(150*i/(double)w));
                    Line(u,v,u,v+13,Plum); Line(u,v-2,u,v+10,i==0?Gold:Cream);
                    if(i>=3 && i<w-2 && i%6!=0)
                        for(int j=1;j<10;j+=3) Dot(u,v+j,j==1?Red:0x846976);
                }
            Line(x,y+4,x,y+15,Red);
        }
        void DS7Garden(int sign,int t)
        {
            int stem=sign*82,h=Math.Min(t*5,61);
            for(int j=0;j<h;j++)
            {
                int x=stem+R(6*Sin(j*4)),w=6-j/12;
                Line(x-w,22-j,x+w,22-j,Velvet);
                Line(x-w+2,22-j,x,22-j,0x925274);
            }
            for(int j=0;j<5;j++)
            {
                int y=3-j*9;
                if(h<22-y) continue;
                int x=stem+(j%2==0?1:-1)*(10+2*j);
                Line(stem,y,x,y-12,Velvet); Line(stem,y+1,x,y-11,0x925274);
                for(int l=0;l<5;l++)
                {
                    int u=x-9+l*4,v=y-13-(l%2)*7;
                    NOval(u,v,6,6,l%2==0?Rose:0xdf668c);
                    S7Bloom(u,v-2,3,l%2==0?Pink:Silk);
                }
            }
            for(int j=0;j<14;j++)
            {
                int age=(j*13+f)%63,x=stem+R(13*Sin(j*73+f*6))-sign*age/3;
                Blossom(x,-37+age);
            }
        }
        void DS7DangoStick(int x,int y,int pieces)
        {
            Line(x-5,y+9,x+5,y-10,0xa55536);
            Line(x-4,y+9,x+6,y-10,Gold);
            for(int j=0;j<pieces;j++)
            {
                int u=x+(j-1)*3,v=y+(1-j)*6;
                Disk(u,v,4,Plum); Disk(u,v,3,j==0?Mint:j==1?White:Pink);
                Dot(u-1,v-1,White);
            }
        }
        void DS7MasterSpark()
        {
            int x=Tw(0,12,-26,-13)+Tw(13,19,0,-15)+Tw(22,29,0,11)-Tw(53,63,0,9);
            int y=Tw(0,13,26,34)-Tw(21,29,0,17)+Tw(53,63,0,9);
            bool firing=f is >=26 and <=53;
            int lift=DS7Lift(24,55,13);
            Act(0,x,-lift,f<12?Pose.Walk:f<18?Pose.Shock:f<25?Pose.Wave:f<51?Pose.Special:f<57?Pose.Recover:Pose.Wave,firing?-1:1);
            Act(1,y,-lift,f<8?Pose.Treasure:f<18?Pose.Special:f<25?Pose.Think:f<53?Pose.Special:Pose.Flourish,firing?1:-1);
            if(f<26)
            {
                int doll=Tw(0,9,48,6)+Tw(18,25,0,34);
                DS7Book(Tw(0,8,10,44),4,10);
                int h0=-5+R(3*Sin(20*f))-DS7Lift(0,9,25)-DS7Lift(18,26,27);
                Line(y-8,1,doll,h0-9,Silk); S7Doll(doll,h0,f/2);
                if(f<10) ScWord(x,-30,true,Gold,2);
                else if(f<17) S7Surprise(x,-32,Gold);
                else { NightHeart(x+12,-25-DS7Lift(17,25,9),5,Rose); Line(y+8,-7,y+10,-7,Rose); }
                return;
            }
            for(int s=-1;s<=1;s+=2)
            {
                int src=s<0?x:y, h=-lift+1;
                int c=s<0?Gold:Pink;
                int r=Tw(26,34,4,18)-Tw(47,55,0,15);
                for(int j=0;j<3;j++)
                    Arc(src+s*18,h,r/2+j,r+j,f*22+j*120,f*22+j*120+95,j==0?White:c);
                if(s==1 && f<54)
                    for(int k=-1;k<=1;k+=2)
                    {
                        Line(src+5,h,src+15,h+18*k,Ice);
                        S7Doll(src+15,h+18*k,f/2);
                    }
                if(f is >=33 and <52)
                {
                    int length=Tw(33,38,12,78);
                    for(int j=0;j<length;j++)
                    {
                        int u=src+s*(16+j),v=h-j/5;
                        int width=Math.Max(1,R((2+j*.16)*Math.Min(1,(52-f)/6.0)));
                        for(int l=-width;l<=width;l++)
                        {
                            int edge=width-Math.Abs(l);
                            int tint=edge==0?Spectrum[(j/8+f/2)%7]:edge<3?c:edge<5?(s<0?Cream:Silk):White;
                            Dot(u,v+l,tint);
                        }
                        if(j%18==f%18) Arc(u,v,4,width+4,0,360,c);
                    }
                }
                for(int i=0;i<9;i++)
                {
                    int w=(i*11+f*5)%79;
                    Star(src+s*(10+w),h+R((8+w/3)*Sin(40*i+f*12)),1+i%3,c);
                }
            }
        } // MasterSpark

        void DS7Garlands()
        {
            int d=Tw(0,12,26,54)-Tw(38,59,0,28);
            int v=DS7Lift(15,41,18);
            Act(0,-d,-v,f<12?Pose.Flourish:f<26?Pose.Wave:f<34?Pose.Shock:f<44?Pose.Hover:Pose.Hum);
            Act(1,d,-v,f<12?Pose.Flourish:f<26?Pose.Trick:f<34?Pose.Shock:f<44?Pose.Hover:Pose.Hum,-1);
            for(int s=-1;s<=1;s+=2)
            {
                int x=s*(d+10-Tw(10,24,0,64)),y=10-DS7Lift(15,37,56);
                if(f is >=10 and <24) x-=s*DS7Lift(10,24,20);
                if(f<27 || f>=43)
                {
                    if(f>=43) { x=-s*d; y=-23-DS7Lift(43,55,15); }
                    Arc(x,y,16,6,0,360,Mint);
                    for(int j=0;j<10;j++)
                    {
                        int a=j*36+4*f;
                        if(f>=j) S7Bloom(x+R(16*Cos(a)),y+R(6*Sin(a)),2,s<0?White:Pink);
                    }
                }
                else for(int j=0;j<10;j++)
                {
                    int u=Tw(27,42,0,s*(10+j*10)),h=Tw(27,42,-45,20)-DS7Lift(27,42,5+j);
                    if(Math.Abs(u-s*d)>12 || Math.Abs(h+v+7)>9) S7Bloom(u,h,3,s<0?White:Pink);
                }
                if(f>=39) for(int i=0;i<9;i++)
                {
                    int u=s*(14+i*11),h=Tw(39,52,0,8+4*(i%3));
                    Line(u,24,u,24-h,0x459b72);
                    Line(u,23-h/2,u+s*4,18-h/2,Mint);
                    S7Bloom(u,23-h,Math.Min(4,1+(f-39)/2),i%2==0?Silk:Gold);
                }
            }
        }
        void DS7Rink()
        {
            int x=Tw(0,14,-26,-48)+Tw(26,38,0,56)-Tw(49,62,0,34);
            int y=Tw(0,14,26,41)-Tw(26,36,0,9)-Tw(49,62,0,6);
            Act(0,x,-DS7Lift(4,25,14),f<22?Pose.Skill:f<32?Pose.Walk:f<40?Pose.Wave:f<52?Pose.Rest:Pose.Nap);
            Act(1,y,0,f<19?Pose.Special:f<28?Pose.Skill:Pose.Nap,-1);
            int w=Tw(0,21,13,100)-Tw(47,63,0,64);
            NOval(0,22,w,6,Blue); NOval(0,21,w,4,Ice);
            for(int i=0;i<6;i++)
            {
                int x0=(i%2==0?-1:1)*(72+14*(i/2));
                int h=Tw(4+i*2,22+i,0,11+i*2)-Tw(48,61,0,11+i*2);
                if(h>0) Gem(x0,21-h,h,Cyan);
            }
            for(int j=0;j<22;j++)
            {
                int t=(11*j+2*f)%79,u=-94+j*9+R(5*Sin(7*t));
                if(f>36 && j%3!=0) continue;
                if(Math.Abs(u-x)<13 || Math.Abs(u-y)<13) continue;
                Snowflake(u,t-56,1+j%4);
            }
            if(f>=27) S7Sleep(y,-23);
            if(f is >=34 and <41) Star(x+14,-5,2+f%3,Gold);
            if(f>=43) S7Sleep(x-12,-22);
        }
        void DS7Research()
        {
            int d=Tw(0,9,26,37)+Tw(20,26,0,15)-Tw(31,41,0,16)-Tw(54,63,0,10);
            bool sulk=f is >=21 and <33;
            Act(0,-d,0,f<10?Pose.Trick:f<21?Pose.Special:f<33?Pose.Think:f<43?Pose.Treasure:Pose.Rest,sulk?-1:1);
            Act(1,d,0,f<18?Pose.Treasure:f<33?Pose.Think:f<46?Pose.Special:f<57?Pose.Trick:Pose.Wave,sulk?1:-1);
            DS7Table(0,12,24); DS7Book(0,-1,19);
            if(f<21 || f>=47)
            {
                int angle=f*6;
                for(int j=0;j<7;j++)
                {
                    int a=angle+j*360/7,u=R(29*Cos(a)),v=-32+R(19*Sin(a));
                    ScPlanet(j,u,v);
                    if(f>=47) Line(u,v,0,-31,Gold);
                }
                S7Doll(0,-30,f/3);
                int pen=4+(2*f)%12;
                Line(pen,3,pen+10,-9,Amber); Star(pen,3,1,Gold);
            }
            else if(sulk)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    ScWord(s*d,-32,false,Red,2);
                    S7Cloud(s*(d+19),-9-DS7Lift(21,33,8),Ice);
                }
                Line(-3,-46,5,-33,Gold); Line(5,-33,-4,-30,White); Line(-4,-30,4,-17,Gold);
            }
            else
            {
                int courier=Tw(33,44,35,-21),height=-2-DS7Lift(33,45,12);
                S7Doll(courier,height-14,f/2); TeaCup(courier,height);
                Line(d-6,-2,courier,height-21,Silk);
                if(f<39) S7Cloud(-d-19,-8-(f-33)*2,Ice);
            }
        }
        void DS7Break()
        {
            int d=Tw(0,8,26,35)-Tw(52,63,0,9);
            bool sigh=f is >=43 and <=54;
            Act(0,-d,0,f<8?Pose.Treasure:f<34?Pose.Rest:f<43?Pose.Look:f<55?Pose.Yawn:Pose.Hum,sigh?-1:1);
            Act(1,d,-DS7Lift(21,32,5),f<14?Pose.Rest:f<34?Pose.Skill:f<43?Pose.Look:f<55?Pose.Yawn:Pose.Hum,sigh?1:-1);
            DS7Table(0,13,23);
            TeaCup(-13,8); TeaCup(13,8);
            int pour=DS7Lift(21,38,10);
            DS7Pot(-6,-1-pour,13,6,pour>3);
            for(int s=-1;s<=1;s+=2)
            {
                int age=f-(s==1?12:0);
                if(age>=0 && f<43)
                {
                    int x=66*s,y=-27;
                    S7Bubble(x,y,24);
                    for(int j=0;j<3;j++) Disk(s*(42+5*j),-13-2*j,j+1,Ice);
                    if(s<0)
                    {
                        ScBat(x-12,y+7,0); ScBat(x+12,y+7,1); ScCrown(x,y-8);
                        TeaCup(x,y+6);
                    }
                    else
                    {
                        int n=Math.Min(6,1+age/3);
                        for(int i=0;i<n;i++)
                        {
                            Line(x-12,y+12-i*3,x+12,y+12-i*3,Ice);
                            Line(x-8,y+13-i*3,x+8,y+13-i*3,Blue);
                        }
                        DS7DangoStick(x,y-1-n*2,3);
                    }
                }
                if(sigh)
                {
                    int t=f-43;
                    S7Cloud((d+20+2*t)*s,-7-t,Ice);
                    for(int i=0;i<3;i++) Dot(s*(d+10+i*3),-7-t/2,Ice);
                }
                if(f>=55) Music(15,s*(d+15),-16-(f-55)*2);
            }
        }
        void DS7Seasons()
        {
            int x=Tw(0,13,-26,-45)-Tw(16,32,0,32)+Tw(39,58,0,51);
            int y=Tw(0,12,26,47)-Tw(15,32,0,74)+Tw(39,58,0,53);
            Act(0,x,0,f<15?Pose.Special:f<31?Pose.Walk:f<39?Pose.Shiver:f<45?Pose.Shock:f<56?Pose.Walk:Pose.Stand,f is >=14 and <39?-1:1);
            int lift=DS7Lift(12,36,21);
            Act(1,y,-lift,f<15?Pose.Special:f<33?Pose.Cruise:f<39?Pose.Wave:f<45?Pose.Shock:f<56?Pose.Walk:Pose.Stand,f is >=39 and <54?1:-1);
            for(int i=0;i<13;i++)
            {
                int u=-95+16*i,t=33-2*i;
                if(f<t)
                {
                    int sy=((f+7*i)*2)%68-48;
                    if(Math.Abs(u-x)>12 && Math.Abs(u-y)>12) Snowflake(u,sy,3+i%4);
                }
                else if(f<t+8)
                {
                    if(Math.Abs(u-x)>10 && Math.Abs(u-y)>10) Gem(u,-10+4*(f-t),3,Cyan);
                    ScSplash(u,22,6,Cyan);
                }
                else
                {
                    int h=Tw(t+8,t+17,0,8+i%4*2);
                    Line(u,24,u,24-h,Mint); S7Bloom(u,23-h,3,i%2==0?Pink:White);
                }
                if(f<39)
                {
                    int bx=52-(4*f+9*i)%151, by=-19+R(18*Sin(i*40+f*8));
                    if((Math.Abs(bx-x)>10 || Math.Abs(by+7)>7) && (Math.Abs(bx-y)>10 || Math.Abs(by+7+lift)>7)) Blossom(bx,by);
                }
            }
            if(f is >=39 and <46)
            {
                int t=f-39;
                S7Cloud(x+16+t*4,-9-2*t,Ice); S7Spray(x+19,-9,t,White);
            }
            if(f>=46)
            {
                int flower=Tw(46,58,y-18,-11);
                Line(flower,9,flower,-5,Mint); S7Bloom(flower,-6,5,Silk);
            }
        } // Seasons

        void DS7Palm(int x,int y,int side)
        {
            for(int i=0;i<3;i++)
                Line(x+side*16,y-10+i,x,y+i,i==1?Silk:0xd27272);
            Stamp(x-5,y-3,"..oooooo","osssssssso","oswwsswwso","osssssssso","..ooooooo");
        }
        void DS7Fish(int x,int y)
        {
            Stamp(x-10,y-4,".........bbb.......b",".....bbbbcccbb...bcb","...bbccwccccccbbbccb",
                ".bbccwddccciiccciccb","biiiiiidciicccbbcib","bwwiiiiiiwwwwb..bcb","..bbwwwwwwbbb....bb","....bbbbbb.........b");
        }
        void DS7Groom()
        {
            int x=Tw(0,7,-26,-46)+Tw(8,19,0,99)-Tw(20,31,0,80)+Tw(42,50,0,21)-Tw(52,63,0,20);
            int y=Tw(0,15,26,10)+Tw(22,33,0,13)-Tw(43,50,0,5)+Tw(53,63,0,8);
            int jump=DS7Lift(7,20,36)+DS7Lift(20,31,30)+DS7Lift(42,49,12);
            Act(0,x,-jump,f<6?Pose.Shock:f<20?Pose.Cruise:f<31?Pose.Walk:f<38?Pose.Skill:f<49?Pose.Treasure:Pose.Nap,f is >=17 and <30?-1:1);
            Act(1,y,0,f<11?Pose.Shock:f<22?Pose.Skill:f<38?Pose.Treasure:f<46?Pose.Think:Pose.Idle,f is >=13 and <21?1:-1);
            // The overturned inkstone and the paw trail identify the culprit.
            for(int i=0;i<Math.Min(7,2+f/3);i++)
            {
                int u=-81+i*19,v=26+i%2*4;
                NOval(u,v,5,3,Navy); for(int j=0;j<3;j++) Dot(u-4+j*3,v-4,Navy);
            }
            if(f<24)
            {
                S7Bar(-92,12,-68,20,Velvet); S7Bar(-89,12,-71,15,Ice); S7Bar(-86,12,-74,14,Navy);
                Line(-75,14,-63,-4,Amber); Gem(-63,-4,4,Navy);
                for(int i=0;i<5;i++) Disk(-67+i*3,17-R(12*Math.Abs(Sin(27*f+i*20))),2,Navy);
                if(f>8) S7Surprise(y,-33,Red);
            }
            if(f<32) { Dot(x+5,-4-jump,Navy); Dot(x+6,-5-jump,Navy); }
            if(f is >=29 and <38)
            {
                int u=Tw(29,32,y-12,-16);
                Line(y-7,2,u,-4,Silk);
                Stamp(u-4,-9+R(3*Sin(62*f)),".aaaaaa","awwwwwwa","awiiwwwa","awiiwwwa","awwwwwwa","awwwwwwa",".aaaaaa");
            }
            if(f is >=33 and <=46)
            {
                int u=Tw(33,41,y-14,x+8);
                DS7Fish(u,7-DS7Lift(33,41,10));
                DS7Palm(x,-23+R(2*Sin(62*f)),1);
                NightHeart(x-7,-35,5,Rose);
            }
            if(f>=45)
            {
                S7Sleep(x-23,-19);
                for(int j=0;j<3;j++)
                {
                    int u=y-32+j*5,v=11-j;
                    NOval(u,v,15,5,Amber); NOval(u,v-1,14,4,Gold);
                    NOval(u-10,v-2,5,3,Cream);
                }
                DS7Book(y+23,-1,11);
                if(f<56)
                {
                    int brush=x+R(5*Sin(f*48));
                    S7Bar(brush-7,-24-jump,brush+7,-22-jump,Ruby);
                    Line(brush-6,-23-jump,brush+6,-23-jump,Rose);
                    for(int j=-6;j<=6;j+=2) Line(brush+j,-22-jump,brush+j,-18-jump,Cream);
                }
            }
        }
        void DS7Lap()
        {
            int x=Tw(0,13,-26,-54)+Tw(14,29,0,66)-Tw(43,51,0,67)+Tw(52,63,0,29);
            int y=Tw(0,13,26,43)-Tw(19,28,0,13)-Tw(48,63,0,4);
            int lift=DS7Lift(14,29,36)+DS7Lift(43,51,24);
            Act(0,x,-lift,f<10?Pose.Think:f<15?Pose.Launch:f<29?Pose.Cruise:f<43?Pose.Nap:f<52?Pose.Cruise:f<56?Pose.Recover:Pose.Wave,f is >=43 and <52?-1:1);
            Act(1,y,0,f<15?Pose.Wave:f<26?Pose.Rest:f<43?Pose.Flourish:f<52?Pose.Shock:Pose.Think,-1);
            Gap(y-2,21,16+DS7Lift(0,63,23));
            if(f<16)
            {
                DS7Palm(y-21,-2+R(4*Sin(47*f)),1);
                for(int j=0;j<3;j++) Star(y-31-7*j,-4+R(4*Sin(30*f+90*j)),2,Gold);
            }
            if(f is >=14 and <=53)
            {
                Gap(79,13,23);
                Figure(20,Pose.Idle,(f/5)%3,78,-8,true);
                int paper=Tw(18,38,y+12,68),v=-25-DS7Lift(18,38,19);
                S7Bar(paper-6,v-8,paper+6,v+9,Plum); S7Bar(paper-5,v-7,paper+5,v+8,Cream);
                for(int j=0;j<4;j++) Line(paper-3,v-4+j*3,paper+3,v-4+j*3,j==3?Red:Amber);
                if(f is >=29 and <43)
                {
                    DS7Palm(x,-21+R(2*Sin(f*49)),1); S7Sleep(x-20,-18);
                    if(f>=37) S7Surprise(79,-41,Gold);
                }
            }
            if(f>=45) for(int i=0;i<3;i++) SpringToken(12,-70+i*20,20+i%2*5);
        }

        // The sisters each have a different musical phrase. A note moves along its own staff.
        void DS7Score(int id,int x,int y,int w,int bend,int speed)
        {
            int phase=speed*f;
            for(int i=-w;i<=w;i++)
            {
                int v=y+R(bend*Sin(i*6+phase));
                for(int j=-2;j<=2;j++) Dot(x+i,v+j*3,j==0?SpringColor(id):Iris);
            }
            for(int j=0;j<6;j++)
            {
                int u=(j*w/3+phase/3+100*w)%(2*w)-w;
                Music(id,x+u,y+R(bend*Sin(6*u+phase))+3*(j%3-1));
            }
        }
        void DS7Audience(int x,int y,int n,bool clap)
        {
            for(int i=0;i<n;i++)
            {
                int u=x+i*18,v=y+R(2*Sin(i*42+f*28));
                Disk(u,v,6,Cyan); Disk(u,v-1,5,Ice);
                for(int j=0;j<4;j++) Line(u-4+j*3,v+1,u-4+j*3,v+7-(i+f+j)%3,Ice);
                Dot(u-2,v-2,Night); Dot(u+2,v-2,Night);
                if(clap)
                {
                    int span=f%4<2?2:6;
                    for(int s=-1;s<=1;s+=2) Disk(u+s*span,v+2,2,White);
                    if(span==2) Star(u,v-9,2,Cream);
                }
            }
        }
        void DS7Race()
        {
            int d=Tw(0,8,26,39)+Tw(13,27,0,19)-Tw(31,46,0,19)-Tw(52,63,0,13);
            int jump=f is >=7 and <31?R(Math.Abs(Sin(25*f))*8):0;
            Act(0,-d,0,f<15?Pose.Trick:f<30?Pose.Treasure:f<37?Pose.Shock:f<54?Pose.Special:Pose.Wave);
            Act(1,d,-jump,f<7?Pose.Skill:f<27?Pose.Trick:f<36?Pose.Treasure:f<54?Pose.Special:Pose.Wave,-1);
            if(f<37)
            {
                DS7Score(15,-48,-35,37,4,6);
                DS7Score(16,48,-38,37,8,19);
                int angle=f<29?f*19:0;
                Line(0,12,-16,12,Amber); Line(0,12,16,12,Amber);
                Line(-15,12,0,-17,Gold); Line(15,12,0,-17,Gold);
                int bob=R(18*Sin(angle));
                Line(0,9,bob,-20,White); Disk(bob,-20,4,Red);
                if(f>14 && f<30)
                    for(int k=0;k<3;k++)
                    {
                        int radius=10+(f*3+13*k)%39;
                        Arc(d-10,-jump,radius,radius,143,217,Cyan);
                    }
                if(f>=27) S7Surprise(-d,-26,Gold);
            }
            else
            {
                DS7Score(15,0,-36,87,5,10); DS7Score(16,0,31,87,5,10);
                DS7Audience(-18,8,3,true);
                if(f>50) NightHeart(0,-10,7,Rose);
            }
        }
        void DS7Judge()
        {
            int d=Tw(0,9,26,47)-Tw(52,63,0,21);
            Act(0,-d,0,f<12?Pose.Trick:f<21?Pose.Treasure:f<28?Pose.Think:f<50?Pose.Special:Pose.Hum);
            Act(1,d,0,f<16?Pose.Rest:f<26?Pose.Trick:f<36?Pose.Flourish:f<50?Pose.Special:Pose.Hum,-1);
            S7Keys(d-20,15,8,(f/2)%8);
            if(f<22)
            {
                Figure(16,Pose.Trick,(f/4)%3,-83,0);
                for(int j=0;j<4;j++) Music(16,-99+j*12,-31+R(5*Sin(f*34+j*70)));
                ScWord(-d,-31,false,Red,2);
                if(f>=9) ScWord(d,-32,true,Gold,2);
                // Lyrica watches from her keyboard with a slice of melon.
                for(int i=0;i<9;i++) Line(d-9+i,1+i,d+9-i,1+i,i>5?Mint:Red);
                Dot(d-4,3,Velvet); Dot(d+4,3,Velvet);
            }
            else
            {
                DS7Score(15,0,-41,77,4,9);
                int off=R(8*Sin(f*24)*(f<41?1:0));
                int spread=Tw(53,63,21,11);
                Line(0,-22,0,11,Gold); Line(-8,11,8,11,Amber);
                Line(-spread,-12+off,spread,-12-off,Gold); Star(0,-12,3,Cream);
                for(int s=-1;s<=1;s+=2)
                {
                    int v=-12-s*off;
                    Line(s*spread,v,s*spread-6,v+9,Ice); Line(s*spread,v,s*spread+6,v+9,Ice);
                    Line(s*spread-7,v+9,s*spread+7,v+9,Gold); Music(s<0?15:16,s*spread,v+4);
                }
                DS7Audience(-45,32,6,f>40);
                if(f>=48) for(int s=-1;s<=1;s+=2) NightHeart(s*d,-26,5,Rose);
            }
        }
        void DS7Glissando()
        {
            int x=Tw(0,9,-26,-52)+Tw(22,37,0,105)-Tw(39,57,0,79);
            int y=Tw(0,13,26,54)-Tw(23,40,0,105)+Tw(41,57,0,77);
            int v=DS7Lift(20,40,27),h=DS7Lift(40,59,28);
            Act(0,x,-v,f<13?Pose.Trick:f<20?Pose.Shock:f<43?Pose.Cruise:f<56?Pose.Treasure:Pose.Special,f is >=37 and <54?-1:1);
            Act(1,y,-h,f<10?Pose.Special:f<20?Pose.Trick:f<56?Pose.Treasure:Pose.Special,f is >=39 and <54?1:-1);
            if(f<20) for(int j=0;j<4;j++)
            {
                int radius=12+(f*4+14*j)%62;
                if(Math.Abs(x+8+radius-y)>10) Arc(x+8,1,radius,radius*2/3,-57,57,Spectrum[j]);
            }
            for(int i=0;i<12;i++)
            {
                int u=Tw(12,28,26+4*i,-77+14*i);
                int dy=19-DS7Lift(11+i,36+i,9+(i%4)*3);
                if(f>40) dy=Tw(41,55,dy,25);
                S7Bar(u-5,dy,u+5,dy+5,Navy); S7Bar(u-4,dy,u+4,dy+3,Spectrum[i%7]);
                Line(u-3,dy,u+3,dy,White);
                if(f>14 && (f+i)%5<2 && Math.Abs(u-y)>12 && Math.Abs(u-x)>12) Music(17,u,dy-7);
            }
            if(f>=20) DS7Score(16,0,-52,85,4,-9);
            if(f>=54) DS7Audience(-18,7,3,true);
        } // Glissando

        void DS7Dango()
        {
            int d=Tw(0,8,26,34)-Tw(31,41,0,11)+Tw(49,62,0,3);
            Act(0,-d,0,f<6?Pose.Stand:f<24?Pose.Skill:f<36?Pose.Think:f<43?Pose.Wave:f<55?Pose.Shock:Pose.Rest);
            Act(1,d,-DS7Lift(31,40,5),f<7?Pose.Skill:f<22?Pose.Trick:f<32?Pose.Flourish:f<39?Pose.Think:Pose.Trick,-1);
            DS7Table(0,14,21);
            for(int j=0;j<Math.Min(6,1+f/8);j++)
            {
                Line(-12,13-2*j,12,13-2*j,Navy);
                Line(-11,12-2*j,11,12-2*j,Ice);
            }
            if(f<8)
            {
                ScWord(d,-31,true,Gold,2); DS7DangoStick(d+18,-34,3);
            }
            if(f is >=6 and <=26)
            {
                for(int i=0;i<3;i++)
                {
                    int t=f-6-4*i;
                    if(t<0 || t>11) continue;
                    int u=Tw(6+4*i,17+4*i,-d+10,d-12);
                    DS7DangoStick(u,2-DS7Lift(6+4*i,17+4*i,15),Math.Min(3,11-t));
                }
            }
            if(f is >=23 and <=39)
            {
                if(f<32) ScWord(-d,-31,false,Red,2);
                else
                {
                    S7Bubble(d+16,-33,15); DS7DangoStick(d+16,-33,3);
                    NightHeart(d-10,-27,4+(f%3),Rose);
                }
            }
            if(f is >=31 and <=54)
            {
                // The gardener's phantom tries to save one serving.
                int u=Tw(38,51,-64,d-9),v=-33+Tw(38,51,0,28)-DS7Lift(38,51,17);
                DS7DangoStick(u,v,Math.Clamp(52-f,0,3));
                if(f<45) S7Soul(-73,-21+R(3*Sin(17*f)),f*12);
                if(f>=44) S7Surprise(-d,-32,Amber);
            }
            if(f>=52)
            {
                DS7DangoStick(-d+11,0,0); S7Cloud(-d-20,-8-(f-52),Ice);
                NightHeart(d,-26-(f-52),5,Rose);
            }
        }

        void DS7Sake()
        {
            int d=Tw(0,8,26,38)-Tw(51,63,0,12);
            bool cold=f is >=42 and <56;
            Act(0,-d,0,f<12?Pose.Rest:f<31?Pose.Trick:f<42?Pose.Flourish:cold?Pose.Wave:Pose.Hum);
            Act(1,d,0,f<14?Pose.Trick:f<24?Pose.Think:f<42?Pose.Flourish:cold?Pose.Wave:Pose.Hum,-1);
            DS7Garden(-1,Math.Min(14,f+3)); DS7Garden(1,Math.Min(14,f+3));
            DS7Table(0,14,23);
            if(f<26)
            {
                TeaCup(-14,9); TeaCup(14,9);
                DS7Pot(5,-5-DS7Lift(2,14,6),-14,7,f is >=3 and <14);
                Disk(-2,9,5,Rose); Line(-6,9,2,11,Mint); Dot(-3,7,White);
                int u=Tw(10,20,-3,-d+13),v=7-DS7Lift(10,24,13);
                if(f<21) { Disk(u,v,5,Pink); Line(u-4,v,u+3,v+2,0x57ae80); }
                if(f<10) { S7Cloud(-14,-35,Ice); Disk(8,-39,7,Gold); }
                else if(f<18) { S7Butterfly(-8,-37,Pink,f); SpringToken(18,14,-37); }
                else for(int i=-1;i<=1;i++) Disk(i*9,-33,2,Silk);
            }
            else
            {
                int gapWidth=Tw(26,32,7,28)-Tw(36,41,0,23);
                if(f<42) Gap(0,-41,gapWidth);
                int y=Tw(26,36,-40,2);
                Stamp(-6,y-10,"....ddddd","....dgggd","....dwwwd","....dwiid","...dwwiiid",
                    "..dwwwiiiid",".dwwwwiiiiid","dwwwwiiiiiiid","diiiirrrriiic","diiiirwwriiic",
                    "diiiirgrriiic","diiiirwwriiic","diiiirrrriiic",".diiiiiiiicd","..ddddddddd");
                NSake(-15,6,7,cold?Ice:Cream); NSake(15,6,7,cold?Ice:Cream);
                if(f is >=34 and <43)
                {
                    ScDial(0,-35,14,f*24);
                    ScWord(-23,-35,true,Gold,2); ScWord(23,-35,true,Gold,2);
                }
                if(cold)
                {
                    for(int j=0;j<12;j++) if(Math.Abs(Math.Abs(-61+j*11)-d)>12) Snowflake(-61+j*11,-46+(f*3+13*j)%69,2+j%4);
                    for(int s=-1;s<=1;s+=2)
                    {
                        Gem(15*s,3,9,Cyan); Snowflake(15*s,0,6);
                        S7Cloud(s*(d+20),-8-R(2*Sin(f*50)),Ice);
                    }
                }
                if(f>=56) for(int s=-1;s<=1;s+=2) Music(15,s*d,-31-(f-56));
            }
        }
        void DS7Tails()
        {
            int x=Tw(0,8,-26,-38)+Tw(52,63,0,12);
            int y=Tw(0,10,26,50)-Tw(26,40,0,18)-Tw(52,63,0,6);
            bool pet=f is >=21 and <51;
            Act(0,x,0,f<12?Pose.Idle:f<24?Pose.Trick:f<30?Pose.Shock:f<38?Pose.Think:f<51?Pose.Wave:Pose.Idle,1,
                pet?(f/2)%3:-1);
            Act(1,y,0,f<12?Pose.Nap:f<20?Pose.Yawn:f<51?Pose.Flourish:Pose.Hum,-1);
            DS7Table(-3,14,19);
            DS7Book(-3,0,14);
            if(f<21)
            {
                S7Sleep(y+7,-24);
                for(int i=0;i<5;i++)
                {
                    int u=-13+i*6;
                    Line(u,0,u+4,-11-R(3*Sin(i*40+f*38)),Amber);
                }
            }
            else
            {
                int h=Tw(21,26,-41,-27)-Tw(45,52,0,14);
                Gap(x,-44,18); Gap(y+20,3,10);
                S7Bar(x+6,-42,x+11,h,Plum); S7Bar(x+8,-42,x+10,h,Lilac);
                DS7Palm(x,h+R(3*Sin(f*44)),1);
                if(f<36) ScWord(x-21,-24,false,Red,2);
                for(int i=0;i<9;i++)
                {
                    int a=i*33+43+R(8*Sin(28*f+i*30)),u=x+R(28*Cos(a)),v=4+R(25*Sin(a));
                    if(f<45)
                    {
                        Arc(x,4,28,25,a-15,a,Gold);
                        Star(u,v,1+i%3,Cream);
                    }
                    else NightHeart(x+R(34*Cos(a)),-9+R(28*Sin(a))-f+45,3,Rose);
                }
            }
        }

        void DS7Roll()
        {
            int d=Tw(0,9,26,42)-Tw(22,33,0,9)-Tw(52,63,0,7);
            int lift=DS7Lift(4,30,18);
            Act(0,-d,-lift,f<10?Pose.Wave:f<27?Pose.Trick:f<39?Pose.Special:f<53?Pose.Shock:f<59?Pose.Shiver:Pose.Think,1,
                f is >=39 and <53?1:-1);
            Act(1,d,0,f<20?Pose.Think:f<29?Pose.Flourish:f<46?Pose.Trick:f<54?Pose.Wave:Pose.Hum,-1);
            if(f<39)
            {
                int count=Math.Min(32,3+f);
                for(int i=0;i<count;i++)
                {
                    int t=(i*11+f*2)%50;
                    int x=-d+8+R((2*d-14)*t/49.0);
                    int y=-5-R((10+i%6*6)*Sin(180*t/49.0))+R(5*Sin(i*71+f*11));
                    if(f>=23) { x=Tw(23,36,x,6+i%17); y=Tw(23,36,y,-9+i%12); }
                    if(Math.Abs(x-d)>10 || Math.Abs(y+7)>6) Blossom(x,y);
                }
                if(f<23) for(int j=0;j<2;j++) Star(d-14+4*j,-11+6*j,2,Gold);
            }
            if(f is >=26 and <=45)
            {
                int u=Tw(28,44,9,d-13),v=Tw(33,43,5,-1);
                int w=Tw(26,36,13,4),h=Tw(26,36,2,4);
                S7Bar(u-w-1,v-h-1,u+w+1,v+h+1,Wine);
                S7Bar(u-w,v-h,u+w,v+h,Cream);
                Line(u-w,v-h+1,u+w,v-h+1,White);
                for(int j=-w;j<=w;j+=4) Line(u+j,v-h,u+j+2,v+h,Gold);
                NOval(u+w,v,3,h,Rose); Dot(u+w,v-2,Mint);
            }
            if(f>=39)
            {
                if(f<52)
                {
                    // Petrified: even the startled outline stops moving.
                    for(int j=0;j<9;j++) Line(-d-11+j*3,-20,-d-10+j*3,-13+j%4,0x9da6ce);
                    ScWord(-d,-34,false,Cyan,2);
                    Arc(-d,-1,21,25,0,360,Ice);
                }
                if(f>44) { NightHeart(d,-30,6,Rose); S7Spray(d-11,-3,(f-45)%7,Gold); }
                for(int i=0;i<12;i++) Blossom(-45+8*i,22+R(2*Sin(f*8+i*31)));
            }
        } // Roll

        void DS7Concert()
        {
            int d=Tw(0,8,26,43)-Tw(54,63,0,17);
            bool play=f is >=10 and <36 || f>=52;
            Act(0,-d,0,f<5?Pose.Walk:f<10?Pose.Skill:play?Pose.Special:f<43?Pose.Rest:f<49?Pose.Shock:Pose.Trick,1,
                play?(f/2)%3:-1);
            Act(1,d,0,f<8?Pose.Walk:f<36?Pose.Rest:f<48?Pose.Wave:f<54?Pose.Flourish:Pose.Rest,-1);
            DS7Garden(1,Math.Min(14,f+3)); DS7Garden(-1,Math.Min(14,f+3));
            S7Bar(-68,21,68,26,Velvet); S7Bar(-68,21,68,23,0xac644d);
            for(int j=-6;j<=6;j++) Line(j*10,21,j*10+3,23,Wine);
            for(int s=-1;s<=1;s+=2) S7Bar(s*60-3,26,s*60+3,34,Navy);
            S7Bar(d-16,17,d+16,20,Ruby); Line(d-14,17,d+14,17,Gold);
            if(play)
            {
                DS7Score(15,0,-39,66,6,f>=52?10:6);
                for(int j=0;j<5;j++)
                {
                    int u=-12+(j*17+f*2)%25, v=-5-R(11*Sin(30*j+f*13));
                    S7Butterfly(u,v,j%2==0?Cream:Silk,f+j);
                }
            }
            if(f<10 || f is >=44 and <52) Gem(-d+12,-14-DS7Lift(4,9,7),3,Cyan);
            int n=Math.Min(9,1+f/3);
            DS7Audience(9-9*n,40,n,!play && f>=36);
            if(f is >=36 and <52)
            {
                for(int j=0;j<7;j++)
                {
                    int u=-63+j*21;
                    Star(u,-35+R(5*Sin(f*26+j*30)),j%3+1,Gold);
                }
                // The fans ask for another round with a repeat sign and a raised note.
                S7Bubble(0,-12,18);
                for(int s=-1;s<=1;s+=2)
                {
                    int x=11*s;
                    Line(x,-22,x,-2,White); Line(x-s*2,-22,x-s*2,-2,Gold);
                    Disk(x-s*5,-16,1,White); Disk(x-s*5,-8,1,White);
                }
                Music(15,-1,-12);
                ScWord(-d,-30,false,Gold,2); NightHeart(d,-29,5,Rose);
            }
        }

        void DS7Visit()
        {
            int d=Tw(0,9,26,39)-Tw(28,35,0,9)+Tw(42,47,0,8)-Tw(54,63,0,12);
            bool sneeze=f is >=42 and <=48;
            Act(0,-d,sneeze?-DS7Lift(42,48,6):0,f<8?Pose.Walk:f<20?Pose.Think:f<30?Pose.Rest:f<42?Pose.Wave:sneeze?Pose.Shock:Pose.Hum);
            Act(1,d,0,f<9?Pose.Wave:f<23?Pose.Idle:f<32?Pose.Rest:f<48?Pose.Think:Pose.Hum,-1);
            ScTorii(-84,20,21);
            DS7Table(0,14,19);
            TeaCup(-10,9); TeaCup(10,9);
            if(f<16)
            {
                DS7Pot(6,-4-DS7Lift(2,15,8),-10,8,true);
                ScWord(-d,-30,true,Gold,2);
                Gap(76,17,25); S7Sleep(66,-4);
            }
            else
            {
                Gap(78,19,25); Figure(21,f<39?Pose.Nap:sneeze?Pose.Shock:Pose.Think,(f/3)%3,
                    78,-2-(sneeze?DS7Lift(42,48,6):0),true);
                if(f<39) S7Sleep(84,-26);
                if(f<42)
                {
                    int x=f<28?-12:12;
                    S7Bubble(x,-32,18);
                    if(f<28) Gap(x,-32,11);
                    else
                    {
                        for(int i=0;i<4;i++)
                        {
                            S7Bar(x-10,-26-i*4,x+10,-24-i*4,i%2==0?Plum:Red);
                            Line(x-7,-25-i*4,x+9,-25-i*4,White);
                        }
                    }
                }
                else if(f<57)
                {
                    int t=f-42;
                    foreach(int x in new[]{-d,78})
                    {
                        int s=x<0?1:-1;
                        S7Cloud(x+s*(19+t),-5-2*t,Ice);
                        for(int j=0;j<6;j++) Star(x+s*(7+2*t+j),-8+R(t*Sin(60*j)),j%2,White);
                    }
                    S7Surprise(d,-33,Amber);
                }
                else { Music(15,-d,-32); Music(16,d,-32); ScWord(80,-32,true,Gold,2); }
            }
        }
    }
}
