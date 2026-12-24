// Two-person plays share one local stage. Characters and the objects they
// pass between them are keyed against the same 100 ms clock.
static partial class StageArt
{
    internal static (string title,string caption) ScarletLabel(int a,int b) => (a,b) switch
    {
        (0,1) => ("红白与黑白","谁先发现异变？灵梦刚要指路，魔理沙已经连人家的御币也一起带跑了。"),
        (1,6) => ("防盗演习","小恶魔张开翅膀封住书架。魔理沙只漏下一颗星，图书管理员就被弹得连跺三脚。"),
        (1,7) => ("借书攻防","魔理沙躲到书架后面，帕秋莉啪地合上书。偷书的人溜了，掉在地上的书被锁进七曜阵。"),
        (1,10) => ("陪玩时间","芙兰要看会爆炸的魔法。扫帚一路掉星星，两个人最后坐在炸黑的屋顶上笑个不停。"),
        (2,4) => ("笨蛋邻居","暗幕里亮起两只红眼。琪露诺吓得把邻居和自己冻在一起，冰刚化开，两人就互相指了起来。"),
        (3,4) => ("监护人模式","琪露诺举起最强奖牌，一脚冻住自己。大妖精敲开冰壳，鞠个躬，拉着她就跑。"),
        (5,8) => ("摸鱼执法","怀表停了一拍。飞刀贴着美铃的帽檐钉了一排，最后一把钉住裙角。咲夜还是递了杯醒神茶。"),
        (6,7) => ("主人与使魔","一本书、一杯茶……等一下，这回是要药！小恶魔垂着翅膀换回来一整瓶。"),
        (7,9) => ("图书馆午后","蕾米枕着书睡着，翻页声也轻了下来。醒来分完一块蛋糕，大小姐就拉着帕秋莉出门玩。"),
        (8,9) => ("大小姐的日常","咲夜撑伞送来茶点。大小姐坚持自己倒茶，茶壶脱手的一瞬间，女仆长已经在微笑了。"),
        (9,10) => ("姐妹时间","姐姐来喊吃饭，妹妹从背后扑上来抱个满怀。等到两人倒挂在房梁上，威严早就掉到了地上。"),
        (5,12) => ("逗猫日常","美铃逗得橙接连扑空。两条尾巴同时炸毛时，藏在身后的小鱼干终于派上了用场。"),
        (1,8) => ("时停与星尘小偷","魔理沙刚把一罐星星藏进帽子，时间就停住了。咲夜把星星一颗颗收回，只留一颗作糖。"),
        (3,10) => ("妖精与棱镜玩伴","一朵雏菊钻进芙兰的棱镜，折出七色光。大妖精扇动翅膀，把小小的彩虹编成花环。"),
        _ => throw new ArgumentOutOfRangeException(nameof(b))
    };

    sealed partial class Ink
    {
        public void DuetScarlet(int a,int b)
        {
            switch(a,b)
            {
                case (0,1): DSRace(); break;
                case (1,6): DSTheft(); break;
                case (1,7): DSLock(); break;
                case (1,10): DSRoof(); break;
                case (2,4): DSFreeze(); break;
                case (3,4): DSRescue(); break;
                case (5,8): DSWatch(); break;
                case (6,7): DSFetch(); break;
                case (7,9): DSTea(); break;
                case (8,9): DSCatch(); break;
                case (9,10): DSHug(); break;
                case (5,12): DSCat(); break;
                case (1,8): DSJar(); break;
                case (3,10): DSPetal(); break;
                default: throw new ArgumentOutOfRangeException(nameof(b));
            }
        }

        (int x,int y) DSPath(params (int beat,int x,int y)[] marks)
        {
            var m=marks[0];
            for(int i=1;i<marks.Length;i++)
            {
                var n=marks[i];
                if(f<=n.beat) return (Tw(m.beat,n.beat,m.x,n.x),Tw(m.beat,n.beat,m.y,n.y));
                m=n;
            }
            return (m.x,m.y);
        }
        void DSHeart(int x,int y)
        {
            Stamp(x-5,y-4,".rrr...rrr.","rRwwr.rRRRr","rRwRRrRRRRr","rRRRRRRRRRr",".rRRRRRRRr.",
                "..rRRRRRr..","...rRRRr...","....rRr....",".....r.....");
        }
        void DSSteam(int x,int y)
        {
            for(int i=0;i<8;i++) Dot(x+R(2*Sin(47*i+29*f)),y-i,Ice);
        }
        void DSThump(int x,int y,int age,int tint)
        {
            if(age<0 || age>5) return;
            for(int j=0;j<9;j++)
            {
                int a=j*40+12,r=4+age*3;
                Line(x+R(r*Cos(a)),y+R(r*Sin(a)),x+R((r+6-age)*Cos(a)),y+R((r+6-age)*Sin(a)),j%2==0?tint:White);
            }
        }

        void DSRace()
        {
            var r=DSPath((0,-26,0),(8,-43,0),(16,-21,0),(22,-3,-18),(31,-59,-26),
                (37,-66,-18),(44,-38,6),(52,-16,7),(59,-26,0));
            var m=DSPath((0,26,0),(9,6,0),(15,24,0),(20,42,10),(27,-46,19),(32,-81,15),
                (37,-73,26),(44,43,17),(48,51,0),(59,26,0));
            Act(0,r.x,r.y,f<12?Pose.Walk:f<16?Pose.Special:f<26?Pose.Cruise:f<33?Pose.Shock:
                f<45?Pose.Dash:f<54?Pose.Look:f<59?Pose.Walk:Pose.Special,f<10 || f>=35?1:-1);
            Act(1,m.x,m.y,f<10?Pose.Walk:f<16?Pose.Look:f<32?Pose.Dash:f<36?Pose.Shock:f<47?Pose.Cruise:
                f<53?Pose.Trick:f<59?Pose.Walk:Pose.Wave,f<35 || f>=48?-1:1);

            ScTorii(84,23,25);
            int slit=Tw(0,13,4,33)-Tw(42,58,0,33);
            if(slit>0)
            {
                for(int x=-slit;x<=slit;x++)
                {
                    int d=R((slit-Math.Abs(x))*.28);
                    Line(x-9,-49-d,x-9,-49+d,Velvet); Dot(x-9,-49-d,Lilac); Dot(x-9,-49+d,Rose);
                }
                if(slit>14) ScEyes(-9+R(4*Sin(f*27)),-49,f%11==0);
            }
            if(f>=15 && f<52)
            {
                var g=DSPath((15,-8,0),(21,9,22),(25,-12,32),(28,-24,25),(34,-41,23),(40,-9,40),
                    (44,21,18),(47,22,-18),(51,-5,4));
                int a=f*22;
                int x=g.x+R(11*Cos(a)), y=g.y+R(11*Sin(a));
                Line(g.x*2-x,g.y*2-y,x,y,Gold); Line(g.x*2-x,g.y*2-y+1,x,y+1,Wine);
                for(int j=0;j<5;j++) Stamp(x-3*j,y+(j%2)*2,".www","wwww","iiww");
                Stamp(x-1,y-1,"rrr","rrr"); Star(x+2,y-3,2,Cream);
            }
            if(f>=21 && f<45) for(int i=0;i<6;i++)
            {
                int x=m.x+(f<35?1:-1)*(16+4*i);
                Line(x,m.y+i*2,x+6,m.y+i*2,i%2==0?Gold:Ice);
            }
            if(f>=52) { GoldCoin(0,14,4); ScWord(m.x,-28-f%3,true,Gold); }
        }

        void DSTheft()
        {
            var thief=DSPath((0,-26,0),(10,-51,0),(17,-42,2),(26,-23,-12),(33,-16,-19),
                (39,-6,-34),(46,68,-35),(50,79,-27),(55,5,-37),(61,-26,0));
            var keeper=DSPath((0,26,0),(9,39,1),(18,3,2),(26,10,-3),(31,16,-2),(36,75,15),(40,69,15),
                (47,34,17),(52,29,19),(60,26,0));
            int x=keeper.x, y=keeper.y;
            if(f>=40 && f<=51) y-=Math.Abs(R(6*Sin(45*(f-40))));
            Act(0,thief.x,thief.y,f<10?Pose.Walk:f<18?Pose.Treasure:f<25?Pose.Look:f<32?Pose.Special:
                f<47?Pose.Dash:f<58?Pose.Cruise:Pose.Think,f<14 || f>=49?-1:1);
            Act(1,x,y,f<9?Pose.Idle:f<18?Pose.Cruise:f<30?Pose.Stretch:f<40?Pose.Toss:f<53?Pose.Shock:
                f<60?Pose.Cruise:Pose.Think,-1);
            ScShelf(-78,20);
            if(f>=15 && f<31)
            {
                for(int s=-1;s<=1;s+=2)
                for(int j=0;j<=23;j++)
                {
                    int u=x+s*(9+j),top=y-2-R(14*Sin(j*6)),btm=top+12-R(4*Sin(j*34));
                    Line(u,top,u,btm,Plum); Dot(u,top,Velvet); Dot(u,btm,Iris);
                    if(j%10==0) Line(x+s*10,y+1,u,top,Velvet);
                }
            }
            if(f is >=24 and <=33)
            {
                int u=Tw(24,31,-13,15),v=Tw(24,31,-10,7);
                ScStar(u,v,f<31?6:4,Gold);
                Arc(u,v,8,8,f*31,180+f*31,Cyan);
            }
            DSThump(15,1,f-31,Gold);
            if(f>=31 && f<59)
            {
                Spellbook(thief.x+8,thief.y+8,Ruby);
                for(int j=0;j<4;j++) Star(thief.x-13-j*4,thief.y+j*2,j%2,Gold);
            }
            if(f>=40 && f<53)
            {
                int q=(f-40)%4;
                ScSplash(x,39,9+3*q,Amber);
                ScWord(x+17,y-21,false,Red);
            }
            if(f>=53) ScWord(x+16,y-18,true,Rose);
        }

        void DSLock()
        {
            int x=Tw(0,14,-26,-62)+Tw(19,28,0,41)-Tw(30,36,0,62)+Tw(49,62,0,57);
            int y=-Tw(29,35,0,32)+Tw(55,62,0,32);
            int librarian=Tw(14,23,26,20)+Tw(37,43,0,6);
            Act(0,x,y,f<14?Pose.Walk:f<20?Pose.Think:f<26?Pose.Treasure:f<30?Pose.Shock:
                f<36?Pose.Dash:f<49?Pose.Look:f<60?Pose.Cruise:Pose.Think,f<15 || f is >=28 and <37?-1:1);
            Act(1,librarian,0,f<17?Pose.Trick:f<24?Pose.Stand:f<30?Pose.Shock:f<36?Pose.Yawn:
                f<55?Pose.Skill:Pose.Trick,-1);
            ScShelf(-62,19);
            if (f is >=9 and <23)
            {
                // Only the twitching tip of her broom betrays the hiding place.
                int end=-86+R(3*Sin(f*48)), height=6+R(4*Cos(f*44));
                Line(-76,7,end,height,Wine); Line(-76,6,end,height-1,Gold);
                for(int j=-3;j<=3;j++)
                    Line(end,height,end-6+j%2,height+j,j%2==0?Gold:Amber);
                if(f>=12) Star(end-10,height-4,1+f%3,Cream);
            }
            if(f is >=13 and <=35)
            {
                var pos=DSPath((13,-60,-16),(19,-31,5),(26,-13,4),(30,-16,4),(33,-23,-12),(35,-16,15));
                Spellbook(pos.x,pos.y,Ruby);
            }
            if(f>=17 && f<=29)
            {
                Stamp(librarian-11,-27-f%3,".rr..rr.","..r..r..","rrr..rrr","........","rrr..rrr","..r..r..",".rr..rr.");
                ScWord(x+14,y-24,false,Gold);
            }
            if(f>=35)
            {
                int cx=Tw(36,48,-16,0),cy=Tw(36,48,15,-32);
                int r=Tw(35,43,3,21)-Tw(53,63,0,13);
                Arc(cx,cy,r,r,0,360,Gold);
                for(int j=0;j<7;j++)
                {
                    int a=j*360/7+f*9;
                    int u=cx+R(r*Cos(a)),v=cy+R(r*Sin(a));
                    Line(u,v,cx+R(r*Cos(a+103)),cy+R(r*Sin(a+103)),Iris);
                    Gem(u,v,3,Spectrum[j]);
                }
                Spellbook(cx,cy,Ruby);
                if(f>=46) Stamp(cx-4,cy-7+Tw(46,51,0,3),"...ggg","..gwwgg","..g..gg",".ggggggg",
                    "gwwgggggg","gwwgdgggg","gggdddggg",".ooooooo");
            }
        }

        void DSRoof()
        {
            var m=DSPath((0,-26,0),(7,-15,0),(15,-80,-18),(20,-77,-38),(30,71,-31),(35,77,3),
                (41,74,-7),(45,57,-43),(51,-42,-32),(55,-24,-10),(60,-24,0));
            var s=DSPath((0,26,0),(7,10,0),(15,-31,-5),(21,-67,6),(30,14,12),(37,34,-10),
                (43,22,-32),(48,23,0),(52,35,-26),(56,27,-10),(60,24,0));
            int bounce=f>=56?R(2*Sin(f*68)):0;
            Act(0,m.x,m.y+bounce,f<6?Pose.Look:f<10?Pose.Shock:f<42?Pose.Cruise:f<47?Pose.Toss:
                f<54?Pose.Land:Pose.Rest,f<19 || f is >=34 and <49?-1:1);
            Act(1,s.x,s.y-bounce,f<5?Pose.Wave:f<10?Pose.Grab:f<21?Pose.Dash:f<37?Pose.Cruise:
                f<42?Pose.Trick:f<48?Pose.Toss:f<55?Pose.Land:Pose.Rest,f<22 || f>=40?-1:1);

            // Four rows of tiles, charring from the point of impact outwards.
            for(int j=0;j<4;j++) for(int i=-8;i<=8;i++)
            {
                int u=i*11+(j%2)*4,v=22+j*7;
                bool burnt=f>=40 && Math.Abs(i-2)*2+j<f-39;
                ScRect(u-5,v,11,8,Velvet);
                ScRect(u-4,v+1,10,5,burnt?0x352742:j%2==0?Ruby:Wine);
                Line(u-4,v+1,u+4,v+1,burnt?0x63445b:Rose);
                if(!burnt) Dot(u+4,v+4,Amber);
            }
            for(int i=0;i<4;i++)
            {
                int age=f-11-6*i;
                if(age<0 || age>14) continue;
                int x=Tw(11+6*i,25+6*i,-66+i*37,-49+i*23);
                int y=-17+age*3;
                if(i==0) x-=Tw(11,21,9,0);
                if(Math.Abs(s.x-x)<13 && y<s.y+5 && y>s.y-19) x=s.x+(x<s.x?-15:15);
                ScStar(x,y,6,Spectrum[(i+2)%7]);
                Star(x+4,y-8,2,Ice);
            }
            if(f>=35 && f<=50)
            {
                double q=ScPhase(35,50);
                int r=R(34*Sin(q*180));
                if(r>0)
                {
                    for(int j=0;j<14;j++)
                    {
                        int a=185+j*13;
                        int x=18+R(r*1.65*Cos(a)),y=19+R(r*Sin(a));
                        Line(18,18,x,y,j%2==0?Red:Gold); ScStar(x,y,4,Spectrum[j%7]);
                    }
                    ScSmoke(18,19-r/3,Math.Max(1,r/3),Amber);
                    ScStar(18,13,Math.Max(1,r/2),Gold);
                    // A pair of loose tiles cartwheel out of the blast.
                    for(int side=-1;side<=1;side+=2)
                    {
                        int x=18+side*Tw(36,50,7,93), z=19-R(46*Sin(180*q));
                        for(int j=-3;j<=3;j++)
                        {
                            int dx=R(j*Cos(f*44)), dy=R(j*Sin(f*44));
                            Line(x+dx,z+dy,x+dx+1,z+dy+1,Wine);
                            Dot(x+dx,z+dy-1,Amber);
                        }
                    }
                }
            }
            if(f>=47)
            {
                for(int i=0;i<3;i++) ScSmoke(5+8*i,15-(f-47+i*3)%12,2,0x766083);
                if(f>=55)
                {
                    for(int dir=-1;dir<=1;dir+=2)
                    {
                        Stamp(24*dir-6,-4+dir*bounce,".v...v..v","v...v.vv...");
                        DSHeart(dir*22,-29-(f%4));
                    }
                }
            }
        }

        // The performers stay visible through a faceted, stippled ice crust.
        // Cracks propagate into the corners before the shell breaks apart.
        void DSCube(int x,int y,int start,int crack,int thaw)
        {
            if(f<start || f>=thaw+7) return;
            if(f<thaw)
            {
                int height=Tw(start,start+6,7,48);
                int top=y+23-height;
                for(int j=0;j<height;j++)
                {
                    int edge=20-Math.Max(0,4-Math.Min(j,height-j));
                    int v=top+j;
                    for(int i=-edge;i<=edge;i++)
                    {
                        int u=x+i,d=Math.Min(edge-Math.Abs(i),Math.Min(j,height-1-j));
                        if(d<2) Dot(u,v,d==0?Blue:Ice);
                        else if(Math.Abs(i)>14 || j<4 || j>=height-5)
                            Dot(u,v,i+j%4>0?0x49b8e6:Cyan);
                        else if(Math.Abs(i)>6 || v-y>1 || v-y< -12)
                        {
                            int glint=(i+v+160-3*(f-start))%59;
                            if(glint<3) Dot(u,v,glint==1?White:Ice);
                            else if((i+v+60)%11==0) Dot(u,v,Blue);
                        }
                    }
                }
                Star(x+13,top,3,White); Star(x-15,y+20,2,Ice);
                if(f>=crack)
                {
                    int deep=Tw(crack,thaw,2,18);
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x1=x+s*17,y1=y+2*s;
                        Line(x1,y1,x1-s*deep/2,y1-deep,White);
                        Line(x1-s*deep/2,y1-deep,x1-s*deep/3,y1-deep-5,Navy);
                        Line(x1-s*deep/3,y1-deep*2/3,x1-s*deep,y1-deep*2/3,Ice);
                    }
                }
            }
            else
            {
                int age=f-thaw;
                for(int i=0;i<12;i++)
                {
                    int a=i*30+8;
                    int u=x+R((18+age*3)*Cos(a)),v=y+R((23+age)*Sin(a))+age*age/3;
                    Gem(u,v,5-age/2,i%2==0?Blue:Cyan);
                }
                ScSplash(x,y+23,15+age*2,Cyan);
            }
        }

        void DSFreeze()
        {
            int a=Tw(4,18,-26,6)+Tw(20,25,0,11)-Tw(44,56,0,43);
            int b=Tw(4,18,26,47)+Tw(20,25,0,14)-Tw(44,56,0,35);
            int ya=-Tw(6,15,0,11)+Tw(16,22,0,11);
            Act(0,a,ya,f<6?Pose.Think:f<15?Pose.Hover:f<21?Pose.Trick:f<43?Pose.Shock:
                f<52?Pose.Shiver:f<57?Pose.Look:Pose.Stretch,1,f>=26&&f<42?1:-1);
            Act(1,b,0,f<14?Pose.Walk:f<18?Pose.Look:f<23?Pose.Special:f<42?Pose.Shock:
                f<51?Pose.Shiver:f<58?Pose.Stretch:Pose.Look,f<14?1:-1,f>=26&&f<42?0:-1);
            if(f<23)
            {
                int r=Tw(0,10,3,23)-Tw(16,22,0,22);
                if(r>=5)
                {
                    Disk(a,ya,r,Iris); Disk(a,ya,r-1,Velvet);
                    ScEyes(a,ya-5,f%9==0);
                }
                for(int i=0;i<4;i++)
                {
                    int q=f*15+i*90;
                    ScBat(a+R((r+10)*Cos(q)),ya+R((r+10)*Sin(q)),i);
                }
            }
            if(f is >=16 and <32)
            {
                int x=Tw(16,21,31,-8);
                for(int i=0;i<8;i++)
                {
                    int u=x+i*10,y=20+R(5*Sin(f*16+i*45));
                    Line(u,y,u+9,22,Cyan); Snowflake(u,y,4+(f+i)%5);
                }
            }
            DSCube(a,0,21,36,42);
            DSCube(b,0,23,35,42);
            if(f is >=23 and <48)
            {
                // Both panes wedge into an expanding bank of icicles.
                for(int i=0;i<11;i++)
                {
                    int x=-6+i*9;
                    int h=Tw(23+i,31+i,0,7+(i*7)%11)-Tw(41,48,0,7+(i*7)%11);
                    for(int j=0;j<h;j++)
                    {
                        int w=(h-j)*4/h;
                        Line(x-w,23+j,x,23+j,Cyan); Line(x,23+j,x+w,23+j,Blue);
                        Dot(x-w,23+j,Ice);
                    }
                }
                if(f<42)
                    for(int i=0;i<5;i++) Snowflake(-4+20*i+R(3*Cos(7*f+30*i)),-55+(f*2+i*11)%23,3+i%2);
            }
            if(f>=42)
            {
                for(int j=0;j<3;j++) Arc(4+j*23,24,18,3,0,360,j%2==0?Cyan:Blue);
                if(f>=51)
                {
                    int s=f%6<3?1:-1;
                    ScWord(a,-25-(s+1)*2,s==1,Red);
                    ScWord(b,-25+(s-1)*2,s==-1,Ice);
                    Stamp(-10+3*s,-2,s==1?["rrrrr","..rrr","...rr","...r."]:["ccccc","ccc","cc",".c"]);
                }
            }
        }

        void DSRescue()
        {
            int x=Tw(6,18,-26,0)-Tw(37,48,0,82)+Tw(49,61,0,56);
            int y=-R(7*Sin(180*ScPhase(9,18)))-Tw(37,47,0,21)+Tw(49,60,0,21);
            int b=Tw(5,13,26,35)-Tw(39,49,0,84)+Tw(50,61,0,75);
            int z=-R(19*Sin(180*ScPhase(4,13)))-Tw(40,49,0,20)+Tw(51,61,0,20);
            Act(0,x,y,f<7?Pose.Wave:f<13?Pose.Think:f<18?Pose.Cruise:f<29?Pose.Wave:
                f<33?Pose.Look:f<37?Pose.Land:f<59?Pose.Cruise:Pose.Wave,f<37 || f>=49?1:-1);
            Act(1,b,z,f<10?Pose.Wave:f<16?Pose.Skill:f<30?Pose.Shock:f<39?Pose.Recover:
                f<60?Pose.Cruise:Pose.Look,f<39 || f>=49?1:-1);

            // The trail of icicles outlives the boast. A dropped medal rolls after them.
            int edge=Tw(7,18,34,94)-Tw(36,51,0,69), left=Tw(21,31,34,7)+Tw(33,50,0,32);
            if(edge>=left)
                for(int i=left;i<=edge;i++)
                {
                    int h=R(4*(1+Cos(28*i)));
                    Line(i,20-h,i,24,Blue); Line(i,19-h,i,21,Cyan); Dot(i,19-h,White);
                }
            int medalX=Tw(2,9,35,51)+Tw(12,21,0,23)-Tw(40,62,0,73);
            int medalY=Tw(12,21,-31,15)+Math.Min(f/4,2)+R(3*Sin(f*33));
            Disk(medalX,medalY,8,Gold); Disk(medalX,medalY,6,Cream);
            ScDigit(medalX,medalY,9,2,Red);
            DSCube(b,z,12,22,29);
            if(f is >=17 and <31)
            {
                int a=R(47*Sin(f*72))-28;
                int u=x+7+R(14*Cos(a)),v=y+1+R(14*Sin(a));
                Line(x+6,y+1,u,v,Wine); Line(x+7,y+1,u+1,v,Gold);
                ScRect(u-3,v-5,8,10,Plum); ScRect(u-2,v-4,5,8,Amber);
                DSThump(14,0,(f-17)%5,Ice);
            }
            if(f is >=30 and <39)
            {
                Gem(x-11,y-12,4,Cyan);
                ScWord(b+14,z-17,true,Ice);
            }
            if(f>=39 && f<52)
            {
                Line(x+11,y+2,b-10,z+4,0xfabf96);
                for(int i=0;i<4;i++) Snowflake(b+13+i*5,z+15-i*3,2+i%3);
            }
            if(f>=52) ScSplash(61,22,13,Ice);
        }

        void DSWatch()
        {
            int m=Tw(36,39,-26,-18)-Tw(40,43,0,8);
            int s=f<15?Tw(0,11,26,43):Tw(28,40,41,18)+Tw(52,63,0,8);
            int hop=f is >=28 and <=36?-R(6*Sin(22.5*(f-28))):0;
            Act(0,m,hop,f<26?Pose.Special:f<35?Pose.Shock:f<39?Pose.Walk:f<43?Pose.Grab:
                f<48?Pose.Stand:f<54?Pose.Look:Pose.Flourish,f<43?-1:1);
            Act(1,s,0,f<7?Pose.Walk:f<15?Pose.Skill:f<28?Pose.Trick:f<38?Pose.Stand:
                f<46?Pose.Yawn:f<57?Pose.Treasure:Pose.Flourish,-1);
            ScPillar(-51);
            for(int j=0;j<5;j++)
            {
                int x=-66-j*9;
                Line(x,-17+j,x,20,Navy); Line(x+1,-15+j,x+1,20,Iris);
                Gem(x,-18+j,3,Gold);
            }
            Line(-104,17,-59,17,Gold); Line(-104,-4,-59,-4,Iris);
            if(f>=8 && f<23)
            {
                ScDial(79,-17,26,Math.Min(15,f)*36-90);
                if(f>=15)
                {
                    using var echo=CastArt.Paint(8,Pose.Skill,1);
                    ScRaster(echo,78,-13,3);
                    for(int i=0;i<4;i++) Line(56,-26+i*8,90,-26+i*8,Ice);
                }
            }
            // Three silver blades just clear the brim. The last catches her hem.
            for(int j=0;j<4;j++)
            {
                int launch=17+4*j;
                if(f<launch || f>=48+j) continue;
                int target=j==3?-8:-39;
                int x=Tw(launch,launch+5,s-12,target);
                int y=Tw(launch,launch+5,0,j==3?12:-32+j*7);
                if(j<3 && x>target && x<4) y-=10;
                ScKnife(x,y,180);
                if(f<launch+5) Line(x+6,y,x+19,y,Cyan);
                else if(f<=launch+10) DSThump(target-9,y,f-launch-5,Gold);
            }
            if(f>=34 && f<48)
            {
                Line(m+5,10,-16,12,0x3fbb85);
                ScWord(m+12,-25,false,Gold); Gem(m+11,-8,3,Cyan);
            }
            if(f>=47)
            {
                int cup=Tw(48,55,8,-18);
                if(f<56) TeaCup(cup,5);
                DSSteam(cup,0);
                if(f>=57) DSHeart(3,-16+f%3);
            }
        }

        void DSFetch()
        {
            int x=Tw(0,8,-26,-60)+Tw(9,17,0,55)-Tw(23,29,0,41)
                +Tw(30,36,0,34)-Tw(40,45,0,46)+Tw(46,53,0,50)-Tw(56,63,0,18);
            int y=-R(12*Sin(180*ScPhase(8,17)))-R(9*Sin(180*ScPhase(44,53)));
            bool away=f<8 || f is >=23 and <30 or >=40 and <46;
            Act(0,x,y,f<14?Pose.Cruise:f<21?Pose.Flourish:f<33?Pose.Walk:f<37?Pose.Stand:
                f<41?Pose.Look:f<51?Pose.Cruise:f<58?Pose.Wave:Pose.Walk,away?-1:1);
            Act(1,26,0,f<10?Pose.Wave:f<22?Pose.Trick:f<27?Pose.Look:f<34?Pose.Yawn:
                f<41?Pose.Treasure:f<50?Pose.Think:f<56?Pose.Treasure:Pose.Wave,-1);
            ScShelf(-85,18);
            ScRect(-65,17,30,3,Wine); Line(-65,17,-36,17,Gold);
            if(f<45) Bottle(-56,12,Mint);
            if(f<28 || f>42) TeaCup(-44,12);
            if(f<28 || f>42) DSSteam(-44,6);
            if(f<=13)
            {
                Spellbook(39,-29+f%3,Plum);
                if(f>=7) Spellbook(x+7,y+6,Plum);
            }
            else if(f<=23) ScStar(43,-13,4,Gold);
            else if(f<=42)
            {
                Bottle(40,-27+R(2*Sin(f*35)),Mint);
                if(f>=28) { TeaCup(x+10,6); DSSteam(x+13,0); }
                if(f>=33) { ScWord(5,-21,true,Gold,2); Gem(x-14,-6,3,Cyan); }
            }
            else
            {
                if(f<56) Bottle(Tw(46,54,x+10,20),y+2,Mint);
                else { NightHeart(3,-20,6,Rose); Star(0,-21,2,Cream); }
            }
        }

        void DSCake(int x,int y)
        {
            Stamp(x-5,y-5,"....rrr....","...rRwr....","..wwwwwww..",".wswswswsw.","owwwwwwwwwo","ogggggggggo",
                "ossssssssso","ogggggggggo","oooooooouoo","iiiiiiiiiii");
        }
        void DSTea()
        {
            int x=Tw(38,43,-26,-16)+Tw(43,52,0,55)-Tw(53,62,0,65);
            int y=Tw(43,51,0,-14)+Tw(53,61,0,14);
            int b=Tw(0,11,26,10)+Tw(24,31,0,13)+Tw(43,52,0,54)-Tw(53,62,0,51);
            int z=-Tw(2,10,0,10)+Tw(23,30,0,10)-Tw(43,49,0,19)+Tw(53,61,0,19);
            Act(0,x,y,f<23?Pose.Trick:f<30?Pose.Wave:f<37?Pose.Rest:f<43?Pose.Think:
                f<49?Pose.Grab:f<53?Pose.Cruise:f<58?Pose.Shock:Pose.Wave,1,f<23?f/7%3:-1);
            Act(1,b,z,f<10?Pose.Walk:f<23?Pose.Nap:f<30?Pose.Stretch:f<38?Pose.Rest:
                f<43?Pose.Wave:f<58?Pose.Cruise:Pose.Wave,f<43 || f>=53?-1:1);
            ScShelf(-76,19);
            if(f<27)
            {
                for(int i=0;i<3;i++) ScStack(10,20-5*i,i+1);
                if(f>=8)
                {
                    int q=(f-8)%9;
                    Stamp(24+q,-19-q,"wwwww","...w.","..w..",".w...","wwwww");
                    // A slow page turns above the closed book.
                    int h=R(7*Sin(180*(f-8)/14));
                    int u=R(6*Cos(180*(f-8)/14));
                    for(int i=0;i<4;i++) Line(-26,4+i,-26+u,4+i-h,i==0?Silk:White);
                }
            }
            else
            {
                for(int i=0;i<3;i++) ScStack(Tw(27,37,10,-54),20-5*i,i+1);
                if(f<44)
                {
                    int split=Tw(28,35,5,15),h=Tw(28,35,12,6);
                    DSCake(-split,h); DSCake(split,h);
                    if(f>=36) DSHeart(0,-21+f%3);
                }
                if(f>=43 && f<56)
                {
                    Line(x+7,y+2,b-8,z+1,0xffd9ba);
                    Line(x+7,y+3,b-8,z+2,0xd88185);
                    ScWord(x-13,y-16,true,Lilac);
                }
            }
            if(f>=38)
            {
                for(int i=0;i<5;i++) Daisy(46+13*i,19+R(4*Sin(i*48+f*17)),2);
                ScBat(40+(f-38)*2,-48+R(4*Sin(f*25)),0);
            }
        }

        void DSPot(int x,int y,int direction)
        {
            Disk(x,y,8,Navy); Disk(x,y,7,White);
            for(int j=-2;j<=1;j++) Line(x+direction*4,y+2+j,x+direction*12,y-5+j,Ice);
            Arc(x-direction*8,y,4,5,0,360,White);
            Line(x-6,y-5,x+6,y-5,Gold); Line(x-5,y+4,x+5,y+4,Cyan);
            Disk(x,y-8,2,Gold); Daisy(x,y,1);
        }

        void DSCatch()
        {
            int x=Tw(5,12,-26,-14)-Tw(14,22,0,25)+Tw(25,32,0,13);
            int y=-Tw(29,34,0,14)+Tw(39,45,0,14);
            int b=Tw(16,24,26,19)+Tw(26,31,0,9)-Tw(35,46,0,2);
            Act(0,x,y,f<6?Pose.Stand:f<12?Pose.Walk:f<18?Pose.Flourish:f<24?Pose.Think:
                f<32?Pose.Skill:f<39?Pose.Dash:f<46?Pose.Land:f<55?Pose.Treasure:Pose.Wave);
            Act(1,b,0,f<11?Pose.Stretch:f<17?Pose.Wave:f<26?Pose.Stand:f<35?Pose.Shock:
                f<44?Pose.Look:f<55?Pose.Skill:Pose.Wave,-1);

            // A scalloped red parasol opens on the sunny side.
            int w=Tw(3,12,2,27);
            Line(43,6,44,-37,Wine);
            for(int i=-w;i<=w;i++)
            {
                int h=-39+R(13.0*i*i/(w*w));
                Line(44+i,h,44+i,-25,i%11==0?Ruby:i<=0?Rose:Red);
                Dot(44+i,h,Velvet); Dot(44+i,-24+R(Cos(i*40)),White);
            }
            Disk(84,-36,9,Gold);
            for(int i=0;i<10;i++)
            {
                int a=f*5+i*36;
                Line(84+R(13*Cos(a)),-36+R(13*Sin(a)),84+R(17*Cos(a)),-36+R(17*Sin(a)),Cream);
            }
            int cup=Tw(8,15,-16,12);
            TeaCup(cup,9);
            var pot=DSPath((0,-58,8),(14,-51,8),(21,4,5),(26,1,-5),(30,2,-27),
                (35,2,-27),(38,-6,-17),(44,-6,-10),(53,-6,-10),(56,-14,9),(60,-43,9));
            DSPot(pot.x,pot.y,f<35?-1:1);
            if(f is >=25 and <42)
            {
                int tick=Math.Min(f,30)+Math.Max(0,f-35);
                for(int i=0;i<5;i++)
                    Gem(-13-i*3+Tw(36,42,0,23),-29+i*6+Math.Abs(tick-30),2,Amber);
                if(f is >=30 and <=36) ScDial(-68,-15,22,-90);
            }
            if(f>=44 && f<54)
                for(int j=0;j<14;j++)
                {
                    int u=ScMix(6,cup,j/13.0),v=ScMix(-14,6,j*j/169.0);
                    Dot(u,v,Amber); Dot(u+1,v,Gold);
                }
            if(f>=54) { DSSteam(cup,3); DSHeart(0,-18+f%3); }
        }

        void DSHug()
        {
            int swing=f is >=31 and <55?R(9*Sin((f-31)*24)):0;
            int gap=Tw(26,32,0,7)+Tw(45,56,0,10);
            int left=Tw(6,15,-26,-10)-gap+swing;
            int right=Tw(9,15,26,10)+gap+swing;
            int y=Tw(23,29,0,-31)+Tw(44,54,0,31);
            int jump=f<16?-R(13*Sin(180*ScPhase(9,16))):0;
            bool cuddle=f is >=14 and <28;
            bool inverted=f is >=28 and <=50;
            Act(0,left,y,inverted?Pose.Treasure:f<5?Pose.Wave:f<12?Pose.Walk:f<22?Pose.Shock:
                f<51?Pose.Flourish:f<57?Pose.Land:Pose.Wave,f<9 || f>50?1:-1,hide:cuddle);
            Act(1,right,y+jump,inverted?Pose.Flourish:f<8?Pose.Think:f<15?Pose.Dash:
                f<51?Pose.Wave:f<57?Pose.Land:Pose.Hum,-1,hide:cuddle);
            // The embrace is drawn with both sleeves reaching around the other
            // shoulder. Place the elder in front of the younger sister's wing.
            if(cuddle)
            {
                int nod=R(2*Sin(f*43));
                using var little=CastArt.Perform(10,Pose.Wave,new Gesture(2,24,31,20,-1,nod,true,true,f%3));
                using var big=CastArt.Perform(9,Pose.Shock,new Gesture(4,19,24,27,1,0,f>20,true,f%3));
                PlaceCel(little,right,y+jump);
                PlaceCel(big,left,y);
                Line(right-5,y+3,left+1,y+5,Rose); Line(right-5,y+4,left+1,y+6,Silk);
                Stamp(left-1,y+4,".sss","ssww","ssss",".oo.");
                DSHeart(2,y-26-f%4);
            }
            ScRect(-68,-59,137,7,Velvet);
            Line(-68,-58,68,-58,0x87496d); Line(-66,-54,66,-54,Wine);
            for(int i=-3;i<=3;i++) Dot(19*i,-56,Gold);
            if(f<12) DSCake(left+12,5);
            if(f<14) ScCrown(left,-23);
            else
            {
                int drop=Tw(14,24,-21,17)-R(8*Sin(180*ScPhase(24,30)));
                ScCrown(Tw(14,26,-11,-42),drop);
            }
            if(inverted)
            {
                for(int s=-1;s<=1;s+=2) Line(s*13,-53,s<0?left:right,y-18,Gold);
                ScBat(-53+swing,-39+f%5,0); ScBat(53-swing,-36-f%5,1);
                if(f>=38) DSHeart(swing,-2+f%4);
            }
            if(f>=52) { ScWord(left-18,-21,true,Gold); DSHeart(right+12,-24+f%4); }
        }

        void DSCat()
        {
            int m=Tw(5,17,-26,-45)+Tw(37,49,0,19);
            var cat=DSPath((0,26,0),(8,18,5),(14,-4,-24),(17,-13,0),(22,5,4),(27,42,-16),
                (30,59,0),(37,56,0),(41,42,0),(47,5,-11),(51,9,2),(60,26,0));
            var lure=DSPath((0,-13,4),(8,2,-8),(13,10,-46),(16,20,-39),(24,51,-22),
                (29,79,-19),(35,90,14),(45,101,27),(63,107,32));
            Act(0,m,0,f<12?Pose.Wave:f<25?Pose.Trick:f<31?Pose.Think:f<39?Pose.Shock:
                f<48?Pose.Walk:f<56?Pose.Wave:Pose.Hum,1);
            Act(1,cat.x,cat.y,f<7?Pose.Look:f<16?Pose.Dash:f<20?Pose.Land:f<25?Pose.Walk:
                f<29?Pose.Dash:f<32?Pose.Toss:f<39?Pose.Shock:f<42?Pose.Look:
                f<51?Pose.Cruise:f<56?Pose.Rest:Pose.Wave,f<19 || f>=37?-1:1);
            for(int i=0;i<6;i++) ScLeaf(-86+i*34,27+R(2*Sin(f*11+i*60)),i%2==0?Gold:Amber);
            ScLeaf(lure.x,lure.y,Mint);
            if(f<32)
            {
                for(int j=0;j<3;j++) Arc(lure.x,lure.y,6+j*3,4+j,40+f*21,143+f*21,j==1?Mint:Cream);
            }
            if(f is >=30 and <40)
            {
                for(int s=-1;s<=1;s+=2)
                    for(int i=0;i<5;i++)
                    {
                        int x=cat.x+s*(15+i*2);
                        Line(x,10-i*5,x+s*6,7-i*6,Gold);
                    }
                ScWord(cat.x,-26,false,Red);
            }
            if(f>=38)
            {
                int x=Tw(38,49,m+9,2)+Tw(51,58,0,14),y=6-R(5*Sin(180*ScPhase(42,48)));
                Stamp(x-8,y-4,"......bwwb....","....bwwiiib...ib","..bwwiiicccibibb","bwiiicccciiibbb",
                    "biwdwiiiiiiibb","biiwiiiaaaaaaibb","..bbbbbbbbbb..ib","......bbb");
                if(f>=51) DSHeart(cat.x+10,-25+f%4);
            }
        }

        void DSStarsInGlass(int x,int y,int amount)
        {
            for(int j=-11;j<=10;j++)
            {
                int w=j< -5 ? 4 : j>8?7:9;
                Line(x-w,y+j,x+w,y+j,j==-11?Gold:j<-8?Amber:j==-8||j==10?Blue:Night);
                Dot(x-w,y+j,Ice); Dot(x+w,y+j,Cyan);
                if(j>-4 && j<6) Dot(x-w+2,y+j,White);
            }
            for(int i=0;i<amount;i++)
            {
                int u=x+((i+1)%3-1)*4, v=y+6-i/3*7-i%2;
                ScStar(u,v,2,Spectrum[(2*i+1)%7]);
            }
            Star(x+7,y-4,2,Ice);
        }

        void DSJar()
        {
            int x=Tw(1,11,-26,-14)-Tw(11,19,0,54)+Tw(40,51,0,42);
            int y=Tw(12,19,0,-15)+Tw(39,47,0,15);
            int b=Tw(11,20,26,41)-Tw(21,27,0,49)+Tw(34,46,0,52)-Tw(51,61,0,18);
            int v=-Tw(21,27,0,24)+Tw(34,46,0,24);
            Act(0,x,y,f<7?Pose.Think:f<12?Pose.Trick:f<39?Pose.Cruise:f<44?Pose.Shock:
                f<50?Pose.Walk:f<57?Pose.Look:Pose.Wave,f<12 || f>=39?1:-1,
                f is >=19 and <39?1:-1);
            Act(1,b,v,f<12?Pose.Stand:f<21?Pose.Skill:f<27?Pose.Dash:f<35?Pose.Wave:
                f<46?Pose.Cruise:f<56?Pose.Flourish:Pose.Think,-1);

            if(f<15)
            {
                int u=Tw(5,10,0,4)+Tw(10,14,0,-31);
                DSStarsInGlass(u,Tw(5,11,8,-34),6);
            }
            else if(f>=23)
            {
                int pieces=Math.Clamp((f-24)/2,0,5);
                DSStarsInGlass(Tw(23,35,-41,-20)+Tw(35,47,0,49),Tw(23,31,-38,-16)+Tw(36,49,0,24),pieces);
            }
            for(int i=0;i<6;i++)
            {
                int u=Tw(11,20,-20,-46+i*11),h=Tw(11,20,-21,-24+R(14*Sin(32*i)));
                if(f<11 || i<5 && f>=28+i*2) continue;
                if(i<5)
                {
                    u=Tw(22+i*2,28+i*2,u,-24);
                    h=Tw(22+i*2,28+i*2,h,-18);
                }
                else
                {
                    u=Tw(41,53,u,-13);
                    h=Tw(35,43,h,4);
                }
                ScStar(u,h,4,Gold);
            }
            if(f>=15 && f<43)
            {
                ScDial(82,-10,29,Math.Min(19,f)*45-90+Math.Max(f-39,0)*45);
                if(f>=19 && f<=39)
                {
                    for(int i=0;i<3;i++) Line(-91,5*i-5,-47,5*i-5,Ice);
                    ScRect(32,-44,4,13,Gold); ScRect(41,-44,4,13,Gold);
                }
            }
            if(f>=45) TeaCup(-12,12);
            if(f>=54) { DSSteam(-12,5); DSHeart(-23,-28+f%3); }
        }

        void DSPetal()
        {
            int dist=Tw(6,17,26,46)+Tw(24,35,0,23)-Tw(46,60,0,43);
            int lift=-R(9*Sin(180*ScPhase(11,26)));
            int other=-R(8*Sin(180*ScPhase(27,42)));
            Act(0,-dist,lift,f<8?Pose.Think:f<14?Pose.Wave:f<25?Pose.Cruise:f<43?Pose.Skill:
                f<52?Pose.Hum:f<59?Pose.Walk:Pose.Wave);
            Act(1,dist,other,f<8?Pose.Look:f<17?Pose.Walk:f<24?Pose.Special:f<32?Pose.Wave:
                f<46?Pose.Hover:f<55?Pose.Cruise:Pose.Wave,-1);
            int size=Tw(3,20,1,17)-Tw(41,55,0,16);
            int y=Tw(12,24,1,-12);
            for(int j=-size;j<=size;j++)
            {
                int w=R(.68*(size-Math.Abs(j)));
                Line(-w,y+j,0,y+j,j<0?Ice:Cyan);
                Line(0,y+j,w,y+j,j<0?Lilac:Purple);
                Dot(w,y+j,Pink); Dot(-w,y+j,White);
            }
            if(f<23)
            {
                int x=Tw(5,21,-13,0),z=Tw(5,22,2,-11)-R(25*Sin(180*ScPhase(5,21)));
                Daisy(x,z,4);
                for(int i=0;i<3;i++) Star(x-i*4,z+4+i,1,Mint);
            }
            if(f>=21)
            {
                for(int i=0;i<7;i++)
                {
                    int r=Tw(21+i,34+i,3,36+3*i)-Tw(42,56,0,36+3*i);
                    if(r>0)
                    {
                        Arc(0,3,r,r,177,363,Spectrum[i]);
                        Arc(0,3,r+1,r+1,177,363,Spectrum[i]);
                        for(int j=0;j<4;j++)
                        {
                            int a=180+(f*5+j*49+i*2)%180;
                            Star(R(r*Cos(a)),3+R(r*Sin(a)),1,White);
                        }
                    }
                    for(int s=-1;s<=1;s+=2)
                    {
                        double q=ScPhase(34+i,52+i);
                        int u=ScMix(0,s*dist-9+i*3,q);
                        int v=ScMix(y,-21+Math.Abs(i-3),q)-R(26*Sin(q*180));
                        if(f>=34+i)
                        {
                            Daisy(u,v,2); Disk(u,v,1,Spectrum[i]);
                        }
                    }
                }
                if(f>=52) DSHeart(0,-19+R(4*Sin(f*31)));
            }
        }
    }
}
