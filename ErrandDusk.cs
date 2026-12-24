using static Pose;

// Each exchange picks up one detail left behind in the previous visit.
internal static class ErrandDusk
{
    public static readonly Errand[] All =
    [
        new("doorbell",21,67,"墙那头有人吗",
            new("敲门敲在隙间里", Think, Shock, "紫午睡时听见敲门声。睁开一只眼，才发现有人在敲枕边的隙间。"),
            new("给墙装上门铃", Skill, Wave, "青娥从墙里探出头来，说是一直没找到门。两人商量好，往后穿墙前先摇铃。"),
            new("今天等了一声请进", Look, Treasure, "铃响了，墙那头却迟迟没有动静。紫笑着道了声「请进」，第二杯茶才穿过墙来。")),

        new("toast",22,49,"碰杯轻一点",
            new("酒盏先醉了", Treasure, Shock, "萃香捡起昨晚的两只酒盏，想试试还能不能用。刚一碰，杯沿又崩了一角。"),
            new("鬼王的针线活", Think, Skill, "勇仪捻了根粗草绳。两位鬼王屏住呼吸，一圈一圈给酒盏套上了厚厚的护套。"),
            new("一声也不响", Look, Hum, "酒盏安然无恙，只是碰杯再也听不见响了。萃香举起杯，自己补了一声「叮」。")),

        new("bubbles",24,73,"水底的夜雀摊",
            new("湖里多点了一曲", Hum, Look, "米斯蒂娅收起摊灯，才唱完最后一句，湖面上就咕嘟咕嘟冒出一串安可。"),
            new("把歌装进泡泡", Wave, Hum, "若鹭姬教米斯蒂娅把尾音吹进气泡，轻轻一拨。第一支曲子摇摇摆摆沉到了水底。"),
            new("一湖的小费", Shock, Wave, "夜雀摊还没开张，昨晚的气泡就浮回来了。每个泡泡里都装着一段不同的和声。")),

        new("scales",26,35,"运气有多重",
            new("兔子的幸运符", Trick, Treasure, "帝编好一枚四叶草，打算给它标个好价钱。可一两好运究竟值多少，兔子也说不准。"),
            new("阎魔借来一杆秤", Think, Shock, "映姬叫帝在秤盘里试着放钱。铜钱叠了好几层，四叶草那头还是沉甸甸的。"),
            new("两边一样重", Look, Wave, "帝拿掉铜钱，又编了一枚四叶草，秤终于平了。她把新编的那枚留给了借秤的人。")),

        new("saucer",29,60,"第六道难题",
            new("蓬莱的飞天茶碟", Fan, Think, "辉夜写下第六道难题，要一只会飞的茶碟，绕竹林一周也不能洒掉半滴茶。"),
            new("谁见过那只碟子", Special, Look, "鵺在碟底贴了一颗正体不明之种。碟子飞起来了，绕回来时连辉夜都认不出它。"),
            new("一滴也没洒", Treasure, Shock, "辉夜收到了空空的茶碟。等了半晌，才见一整杯茶悬在空中，慢悠悠地自己飞回来。")),

        new("pinwheel",31,38,"厄运往哪儿吹",
            new("小访客绕了远路", Look, Think, "一只小蜜蜂飞到铃兰边上，急急绕了个弯。梅蒂欣想提醒它，今天的毒雾往东飘。"),
            new("雏的转法", Skill, Breeze, "雏折了一架紫红的纸风车。梅蒂欣学着转了几圈，看懂了迎风的那一面。"),
            new("请从这边走", Wave, Hum, "梅蒂欣把风车插在花田边。小蜜蜂绕到上风处的雏菊上，冲她抖了抖沾满花粉的翅膀。")),

        new("sundial",32,52,"太阳打烊以后",
            new("一朵不肯睡的花", Sun, Look, "夕阳落下，向日葵还扭着脖子朝西望。幽香把花盘轻轻扶正，它又转了回去。"),
            new("地底借来的黄昏", Wave, Shock, "阿空托起一颗小太阳，说可以照到明天早上。向日葵精神了，整片花田也都醒了。"),
            new("给太阳戴上睡帽", Think, Yawn, "幽香给小太阳扣了顶睡帽。最后一丝阳光从帽檐下溜出来，替向日葵盖好了一片叶子。")),

        new("headline",33,86,"明天不会出报",
            new("一片空白的头版", Skill, Think, "文等了一整天，幻想乡竟没出一件新鲜事。她头一次对着空白的头版发起愁来。"),
            new("请说一句话就好", Look, Shock, "探女看了看白纸，小声说「看来明天不会出报了」。文的笔尖忽然在纸上飞了起来。"),
            new("号外，昨日平安无事", Flourish, Wave, "《文文。新闻》发出了创刊以来最短的号外。人间之里很喜欢这一期，纷纷要求明天也照旧。")),

        new("moonpool",34,57,"捞起一片月亮",
            new("桨尖划破了月亮", Yawn, Shock, "小町打了个盹，船桨把水里的月亮磕破了。眼看一弯月牙晃晃悠悠沉进河底。"),
            new("借一只小小的锚", Look, Skill, "村纱倒着甩了一回锚。锚尖勾住月牙，带着一串水珠，稳稳落在小町的船头。"),
            new("夜渡不收灯油钱", Treasure, Hum, "小町把月牙装进船灯。灯光一亮，水里又多出一轮月亮。看来明晚还有一盏。")),

        new("skewer",37,84,"捏一串中秋",
            new("裂开的小满月", Shiver, Look, "穰子掰开一只热乎乎的烤红薯，金黄的薯心滚进掌心，圆得像刚升起来的月亮。"),
            new("团子摊来了新口味", Skill, Treasure, "铃瑚把薯泥揉成小团子，和白的、粉的串在一起。穰子数了三遍，每串总少一颗。"),
            new("给试吃员的那一串", Think, Hum, "穰子给最上头的团子捏出两只长耳朵。这回一颗也没少，连试吃员都舍不得下嘴了。")),

        new("kiln",42,69,"盘子的第二份差事",
            new("神前一声脆响", Wave, Shock, "神奈子刚摆好供盘，一阵山风就把它掀下了台阶。碎瓷上还留着半朵青花。"),
            new("火候刚刚好", Look, Skill, "布都熟门熟路地挑出那片青花，起火烧圆了锋利的边角。神奈子趁热在上头打了个孔。"),
            new("专保盘子平安", Treasure, Hum, "神奈子给青花瓷片穿上朱绳，写了个「守」字。第一枚护符就挂在了新供盘的柜门上。"))
    ];
}

internal static partial class ErrandArt
{
    sealed partial class Tile
    {
        internal bool DrawDusk(string key)
        {
            switch(key)
            {
                case "doorbell":DuskDoorbell();break;
                case "toast":DuskToast();break;
                case "bubbles":DuskBubbles();break;
                case "scales":DuskScales();break;
                case "saucer":DuskSaucer();break;
                case "pinwheel":DuskPinwheel();break;
                case "sundial":DuskSundial();break;
                case "headline":DuskHeadline();break;
                case "moonpool":DuskMoonpool();break;
                case "skewer":DuskSkewer();break;
                case "kiln":DuskKiln();break;
                default:return false;
            }
            return true;
        }

        void DuskDoorbell()
        {
            if(act==0)
            {
                // A knock at either end of the gap opens a sleepy eye.
                int y=At(1,0,1,-1,0,0);
                Stamp(-11,y-4,".......vvvvvvvv.......","....vvvjjqqqqqqvvv....","..vvnnkkkkkkkkkknnvv..",
                    ".vnkkkkkkkkkkkkkkkknv.","vnkkkkkkkkkkkkkkkkkknv",".vvnnkkkkkkkkkkkknnvv.",
                    "...vvvnnkkkkkknnvvv...","......vvvvvvvvvv......");
                Bow(-9,y);Bow(9,y);
                if(f<2)Stamp(-4,y,"m.......m",".mm...mm.","...mmm...");
                else if(f==2)Stamp(-4,y-1,"..mmmm...","mmwwrkwwm","..mmmm...");
                else
                {
                    Stamp(-5,y-3,"...mmmmm...",".mmwwwwwmm.","mwwwwwwwwwm",".mmwwwwwmm.","...mmmmm...");
                    Stamp(At(0,0,0,-3,-1,0),y-2,"rrm","rkk","mrm");
                }
                int x=f%2==0?-7:7;
                if(f<4){Line(x,y-6,x-1,y-10,'g');Line(x+2,y-6,x+4,y-9,'y');}
                return;
            }
            if(act==1)
            {
                Stamp(-9,-9,"kkkkkkkkkkkkkkkkkkk","khhhhbwhhhhhbhhhhhk","kbbbbbbbbbbbbbbbbbk","khhhhhhhbwhhhhhhhhk",
                    "kbbbbbbbbbbbbbbbbbk","khhhbwhhhhhbhhhhhhk","knnnnnnnnnnnnnnnnnk");
                int x=At(-4,-2,2,4,-1,0);
                Line(0,-9,x,-5,'m');
                Stamp(x-6,-6,"....ttttt....","...tgyyygt...","..tgywwwygt..","..tgwyygogt..",
                    "..tgygggoot..",".tgygggggoot.","tggggggggooot","tyyyyyyyygggt","ttttttttttttt");
                Bow(0,-9);
                Line(x,3,x+x/2,6,'t');Box(x+x/2-1,5,3,3,'o');Dot(x+x/2,5,'y');
                if(f>=2)Music(-9,-2-f,'g');
                return;
            }
            Stamp(-12,2,"ttttttttttttttttttttttttt","tygggggggggggggggggggggot",".tccccccccccccccccccccct.","..ttttttttttttttttttttt..");
            void Tea(int x,int y)
            {
                Stamp(x-4,y-6,".nnnnnnn.","nwx+++xwn","nwwwwwwhn","nhswwdwhn",".nwsswhn.",".nhhhban.","..nnnnn..");
                for(int i=0;i<4;i++)Dot(x+((i+f)%4<2?0:1),y-8-i,'w');
            }
            Tea(-6,1);
            if(f<4)Stamp(6+f,-10,"..v..",".vqv.","vnknv","vnknv","vnknv","vnknv","vnknv",".vqv.","..v..");
            if(f>0)Tea(At(0,10,8,6,6,6),At(1,-3,-2,-1,1,1));
            if(f>=4)Heart(0,-5-f);
        }

        void DuskToast()
        {
            void Cup(int x,int y,bool left)
            {
                Stamp(x-5,y-3,".kkkkkkkkk.","kwyyyygggwk","kpppprrrrmk",".kmrrrmmmk.",
                    "..kmmrmmk..","...kkkkk...","....kgk....","...krrmk...","...kkkkk...");
                if(left)Stamp(x-3,y,".y.","ygy",".g.");
                else Stamp(x-2,y-1,"..h..",".hwh.","hwnwh");
            }
            if(act==1)
            {
                Cup(-2,-1,true);
                int wraps=At(0,1,2,3,4,4);
                int rx=At(7,9,8,7,6,8),ry=At(-7,-4,-1,2,5,3);
                Line(2,wraps-3,rx,ry,'t');Line(2,wraps-4,rx,ry-1,'e');
                for(int row=0;row<wraps;row++)
                {
                    int w=row<2?6:5;
                    Line(-2-w,row-3,w-2,row-3,'t');
                    for(int x=1;x<2*w;x++)Dot(x-2-w,row-3,(x+row)%3==1?'e':'c');
                }
                Stamp(rx-4,ry-4,"...ttt...","..tcect..",".tceceut.","tccecuuet","teeececut","tucccuuct",".tuuccut.","..tccct..","...ttt...");
                if(f==5)Gleam(-8,-5);
                return;
            }
            int d=At(9,7,5,6,8,9);
            Cup(-d,Hop,true);Cup(d,Hop,false);
            if(act==0)
            {
                if(f>=2)
                {
                    Line(1,Hop-3,3,Hop,'k');Dot(2,Hop,'k');
                    Stamp(f-3,At(0,0,-5,-9,-6,-1),"mm","mr","r.");
                    if(f==2)Spark(0,-9);
                }
                if(f>2){Dot(7-f,1+f,'r');Dot(8-f,f,'p');}
            }
            else
            {
                foreach(int s in new[]{-1,1})
                {
                    int x=s*d;
                    Stamp(x-5,Hop-2,"tcecececect","tececececet",".tcccccuut.","..tututut..");
                }
                if(f>=2)Music(-1,-3-f,'p');
                if(f>=4)Music(6,2-f,'y');
            }
        }

        void DuskBubbles()
        {
            void Bubble(int x,int y,char color)
            {
                Stamp(x-5,y-5,"...iaaai...","..ia...ai..",".aw.....ai.","iw........i","a........si",
                    "a.........i","a........si","i........is",".i......is.","..sa..ais..","...isssi...");
                Music(x,y+2,color);
            }
            void Foam(int x,int y)=>Stamp(x-1,y-1,".a.","w.i",".i.");
            if(act!=1)
            {
                int x=act==0?-4:-8, y=act==0?Hop-3:0;
                Stamp(x-5,y-10,"...kkkkk...","...kegek...","..ttttttt..",".mppprrrrm.","mlpprrrrrmm",
                    "mlrrrrrrrmm","mlppprrrrmm","mlrrrrrrrmm","mlpprrrrrmm","mlrrrrrrrmm",
                    "mlppprrrrmm",".mprrrrrrm.","..ttttttt..","...kgggk...","....kkk....");
                Stamp(x-2,y-6,"...yy","...y.","...y.","...y.",".yyy.","yyy..",".y...");
                if(act==0)
                {
                    Foam(5,5-3*f);Foam(9,6-f*2);
                    if(f>=2)Music(7,6-f,'i');
                }
                else
                {
                    Bubble(1,3-2*f,'g');Bubble(8,5-2*f,'p');
                    if(f>1)Foam(-2,12-3*f);
                }
            }
            else
            {
                Stamp(3,2,".dd......d.","dsid...did.","dsisd.disid",".dsiidiisd.","..dassasd..","...diisd...","....did....",".....dd....");
                Bubble(At(-3,-1,-2,-5,-5,-4),At(-8,-7,-4,-1,2,4),'l');
                Foam(7,1-2*f);Foam(-10,7-2*f);
            }
            for(int i=-12;i<12;i++)if((i+13+f)%7<5)Dot(i,8+((i+f+12)/3)%2,'i');
        }

        void DuskScales()
        {
            void Clover(int x,int y)
            {
                Line(x,y,x+1,y+4,'f');
                Stamp(x-4,y-4,".ff...ff.","f+xf.fx+f","fxxzfzxxf",".fxxzxxf.","..fz+zf..",
                    ".fxxzxxf.","f+xzfzxxf","fzzf.fzzf",".ff...ff.");
            }
            if(act==0)
            {
                Clover(0,Hop-2);
                Line(0,2,8,At(5,7,8,6,4,2),'m');
                Bow(0,At(7,5,3,2,2,2));
                if(f>=2)Gleam(8-f,-5-f);
                return;
            }
            int tilt=act==1?At(0,1,2,1,2,2):At(2,2,1,-1,0,0);
            Box(-1,-9,3,17,'k');Line(0,-9,0,6,'g');
            Stamp(-5,6,"...ttttt...","..tgyyygt..",".tccccccct.","ttttttttttt");
            for(int s=-1;s<=1;s+=2)
            {
                int x=s*8,y=1-s*tilt;
                Line(0,-7,x,y-8,'t');Line(0,-8,x,y-9,'g');
                Line(x,y-8,x-5,y+1,'e');Line(x,y-8,x+5,y+1,'e');
                if(s<0 || act==2)
                    Clover(x,y-3+(s>0?At(-6,-3,-1,0,0,0):0));
                else for(int i=0;i<=f;i++)
                {
                    int a=x+(i%2==0?1:-1);
                    Stamp(a-3,y-2*i,".oggggo","ooggygo");
                }
                Stamp(x-6,y+1,"ttttttttttttt",".tygggggggot.","..ttttttttt..");
            }
            Stamp(-2,-10,"..t..",".tgt.","tgygt",".tgt.","..t..");
            if(act==2 && f>=4)Gleam(f==4?3:-3,-12);
        }

        void DuskSaucer()
        {
            void Dish(int x,int y)
            {
                Stamp(x-9,y,".nnnnnnnnnnnnnnnnn.","nhaaaaaaaaaaaaaaahn",".nwddwwddwddwwddwn.","..nbhhddhhhddhhbn..",
                    "....nnnhhhhhnnn....",".......nnnnn.......");
            }
            void Tea(int x,int y)
            {
                Stamp(x-5,y-6,".nnnnnnnnn.","nwzzx++zzwn","nwwwwwwwwhn","nhhwwwsswhn",
                    ".nsswswwhn.",".nhhsswhbn.","..nbhhbbn..","...nnnnn...");
            }
            if(act==0)
            {
                int y=At(3,1,-2,2,3,3);Dish(0,y);
                Tea(At(0,1,0,-1,0,0),At(2,-2,-6,-5,-2,2));
                if(f>1)
                {
                    Stamp(5+f,At(0,0,-9,-8,-5,2),".f.","fxf","f+f",".f.");
                    Dot(6+f,4,'z');
                }
            }
            else if(act==1)
            {
                int y=At(3,3,2,1,-1,-3);
                if(f>=2)Stamp(-9,y-7,".......kkkkk......",".....kdiaaaidk....","....ksiawiiisk....",
                    "...kdiawiisssdk...","..kvvqqjjjjqqvvk..",".kqnnnnnnnnnnnnqk.","kqqvvvvvvvvvvvvqqk");
                Dish(0,y);
                if(f<3)Stamp(At(9,4,0,0,0,0)-2,-7+2*f,"..m..",".mrm.","mrwrm",".mrm.","..m..");
                if(f>=2)for(int i=0;i<3;i++)
                {
                    int x=6*(i-1);char c="rxs"[(i+f)%3];
                    Box(x-1,y+1,3,2,c);Dot(x-1,y+1,'w');
                    if(f>=3)Line(x,y+6,x+(i-1),y+f+5,i==1?'y':'i');
                }
            }
            else
            {
                Dish(0,3);
                int x=At(10,7,4,2,0,0),y=At(-2,-4,-5,-3,-1,2);
                if(f>0)
                {
                    Tea(x,y);
                    Gleam(x-8,y-4,'a');
                }
                for(int k=0;k<3;k++)Dot(k-8,k-f-3,'h');
            }
        }

        void DuskPinwheel()
        {
            void Bee(int x,int y)
            {
                Stamp(x-4,y-2,"...k...k.",".kkykkk..","kyygygyk.","kgykykyyk",".kkgkgkk.","...kkk...");
                Stamp(x-2,y+(f%2==0?-4:-3),".ii.ii.","iwaiawi",".aiaia.");
                Dot(x+2,y,'k');
            }
            void Wheel(int x,int y)
            {
                Line(x,y,x,8,'t');Line(x+1,y,x+1,8,'e');
                ReadOnlySpan<int> vx=[1,1,0,-1,-1,-1,0,1],vy=[0,1,1,1,0,-1,-1,-1];
                for(int i=0;i<4;i++)
                {
                    int a=(2*i+f)%8,b=(a+7)%8;
                    int dx=vx[a],dy=vy[a],rx=vx[b],ry=vy[b];
                    int r=dx*dy==0?6:5;
                    for(int j=1;j<=r;j++)
                    {
                        int u=dx*j,v=dy*j;
                        int p=(dx-ry)*j/2,q=(dy+rx)*j/2;
                        Line(x+u,y+v,x+p,y+q,"qprj"[i]);
                        Dot(x+p,y+q,"vmrv"[i]);
                        Dot(x+u,y+v,"jlpl"[i]);
                    }
                }
                Stamp(x-1,y-1,".t.","tyt",".t.");
            }
            if(act==0)
            {
                Line(-8,7,-8,-5,'f');Line(-7,7,-7,-5,'x');Line(-8,-5,-4,-9,'f');
                Leaf(-5,4);Leaf(-10,1);
                for(int i=0;i<2;i++)Stamp(-5-i,6*i-9,"..zz..",".hhwh.","hwwwwh","wawwah","hwahhh",".h..h.");
                for(int i=0;i<=f;i++)Dot(2+i,-4+(i%3)*2,"qjv"[i%3]);
                Bee(At(10,7,5,6,7,10),At(1,-2,-4,-6,-8,-9));
                return;
            }
            if(act==1)
            {
                Wheel(0,-1);
                for(int i=0;i<2;i++)
                {
                    int y=3+i*3;
                    Line(4+f,y,8+f,y,'q');Dot(9+f,y-1,'j');
                }
                return;
            }
            Wheel(6,-2);
            Line(-7,0,-7,7,'z');Leaf(-5,6);
            Stamp(-11,-3,"...hhh...",".hhwwwhh.",".wwwywww.","hwwgggwwh","hwygygywh","hwwgggwwh",".wwwywww.",".hhwwwhh.","...hhh...");
            Bee(At(-1,-3,-6,-8,-7,-7),At(-9,-10,-9,-7,-6,-5));
        }

        void DuskSundial()
        {
            int x=act==0?At(3,2,0,1,3,4):-5;
            int y=act==0?At(0,-1,-3,-2,0,1):act==1?At(1,0,-2,-3,-2,-3):At(-3,-2,0,2,2,3);
            Line(x-1,y,-2,8,'f');Line(x,y,-1,8,'x');
            Leaf(-5,5);Leaf(1,4);
            Stamp(x-7,y-7,"....oo...oo....","..ooggo.oggoo..",".oggyygooyyggo.",".ogygooooogygo.",
                "ogygotttttogygo","oggotucccutoogo",".gotcccccuttoo.","..otcucucuto...",
                ".gotcccccuttoo.","oggotuccuutoogo","ogygotttttogygo",".ogygooooogygo.",
                ".oggyygooyyggo.","..ooggo.oggoo..","....oo...oo....");
            if(act==0)
            {
                for(int j=0;j<4;j++)Line(-12,j-6+f,-7+j,j-6+f,'o');
                Line(-13,-2+f,-5,-2+f,'e');Line(-10,f,-5,f,'g');
                return;
            }
            int sx=act==1?At(9,8,7,6,7,7):6,sy=act==1?At(3,1,-3,-6,-7,-7):-4;
            if(act==1 || f<3)
            {
                for(int j=-1;j<=1;j++)for(int k=-1;k<=1;k++)
                {
                    if(j==0 && k==0 || j>0 && sx>7 || k>0 && sy>2)continue;
                    int r=(j*k==0?6:4)+f%2;
                    Line(sx+j*(r-1),sy+k*(r-1),sx+j*r,sy+k*r,'g');
                }
            }
            Stamp(sx-5,sy-5,"....ooo....","..oogggoo..",".ogyyyyygo.",".ogywwyygo.","ogywwyyyygo","ogyyyyyyygo",
                "ogyyyyyyygo",".ogyyyyygo.",".oggyyyggo.","..oogggoo..","....ooo....");
            if(act==2)
            {
                int cap=At(-9,-8,-7,-6,-5,-4);
                Stamp(sx-6,cap-6,"........vvv..","....vvvqqjvv.", "...vjjjjvqvv.", "..vjjqvqqv.v.",
                    ".vqqqvqqvv..w",".vqqqvvvvvvww","hwwwwwwwwwah.","hhhhhhhhhhhh.");
                if(f>=3)
                {
                    Line(sx-3,-1,sx-2,-1,'u');Line(sx+1,-1,sx+2,-1,'u');
                    Stamp(-11,9-f,"...ffxxxxfff","..fzxxx++xf.",".fxx++xxxzf.","fxxzzzzfff..",".fffffff....");
                }
            }
        }

        void DuskHeadline()
        {
            void Paper(int x,int y,bool print)
            {
                Box(x-8,y-7,17,16,'n');Box(x-7,y-6,15,14,'w');
                Line(x+7,y-5,x+7,y+7,'h');Line(x-7,y+7,x+7,y+7,'h');
                if(print)
                {
                    Stamp(x-6,y-5,".rrrr...r..r.",".r..r..rrr.r.",".rrrr..r.r.rr","......r.rr.rr",
                        "rrrrrr...r.r.",".r.....rr..r.",".rrrr...r..r.","....r..r...r.","..rr..r....r.");
                    for(int i=0;i<2;i++)Line(x-6,y+4+2*i,x+6-2*i,y+4+2*i,'b');
                }
                else
                {
                    Line(x-6,y-5,x-1,y-5,'m');Line(x-6,y-4,x+1,y-4,'r');
                    Line(x-6,y-2,x+5,y-2,'h');
                    Box(x+4,y-5,2,2,'p');
                }
            }
            if(act==2)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    int x=s*At(1,3,5,6,7,7),y=At(-5,-7,-8,-6,-4,-5);
                    Stamp(x-6,y,"bbbbbbbbbbbbb","bwrrrrrrrwwhb","bwrrwwwwwwwhb","bwwwwwwwwwwhb",
                        "bwnnnnnnnnwhb","bwwwwwwwwwwhb","bwnnnnwnnwwhb","bwwwwwwwwwwhb","bbbbbbbbbbbbb");
                }
                Paper(0,Hop+1,true);
                if(f>2)Line(-3,-8,1-f,-6-f,'y');
                return;
            }
            Paper(-2,1,false);
            if(act==0)
            {
                int x=At(-6,-4,-2,-1,-2,-4),y=At(3,2,3,4,3,1);
                Line(x,y,x+7,y-8,'k');Line(x+1,y-1,x+7,y-9,'b');
                Stamp(x+4,y-14,"......nn","....nnkn","...nkkkn","..nkbkn.",".nkbkn..","nkbkn...","nkn.....","n.......");
                if(f>2)Dot(-6,4,'n');
            }
            else
            {
                int x=At(9,8,7,6,7,8),y=At(-6,-7,-8,-8,-7,-8);
                Stamp(x-5,y-5,"...nnnnn...",".nnwwwwwnn.","nwwwwwwwwwn","nwwwwrwwwwn","nwwwwrwwwwn",
                    "nwwwwrwwwwn","nwwwwwwwwwn",".nwwwrwwwn.","..nwwwwnn..","..nwwnn....",".nwnn......","nn.........");
                for(int j=0;j<f;j++)Line(-8,1+j,At(-5,-4,0,2,3,4)-j%2,1+j,j==0?'r':'n');
                if(f>=4)Gleam(-11,2-f,'y');
            }
        }

        void DuskMoonpool()
        {
            void Moon(int x,int y)=>Stamp(x-5,y-5,"....ggg....","..ggyy.....",".gywy......",".gwy.......","gyyy.......",
                "gyyy.......","gyyyg....yg",".gyyyggyyg.",".ggyyyyyg..","...ggggg...");
            if(act==0)
            {
                Moon(0,At(-3,-2,-1,0,1,2));
                int x=At(-8,-6,-3,-1,2,5);
                Line(x+8,-12,x,0,'t');Line(x+9,-12,x+1,0,'e');
                Stamp(x-6,-1,"....ttt","...tect","..tecct",".teccut","teccut.","tccut..","tttt...");
                if(f>=2)for(int j=0;j<3;j++)Line(-9+f,2*j,6+f,2*j,'i');
            }
            if(act==1)
            {
                int y=At(-6,-1,2,0,-4,-6);
                for(int j=-14;j<y;j+=3)Stamp(-3,j,"bnb","n.n","bhb");
                Stamp(-10,y-6,".......nnn......","......nhwhn.....","......nh.hn.....",
                    ".......nnn......","....nnhhwhnn....","....nbbhhbbn....",".......nwn......",
                    ".n.....nwn....n.","nhn....nwn...nhn","nhhn...nwn..nhhn",".nhhhnnhwhnnhhn.",
                    "..nbbhhwwwhhbn..","....nnbbwhnn....",".......nbn......");
                Moon(4,y+1);
                if(f>2){Dot(7,4,'a');Gleam(9,9-f,'i');}
            }
            if(act==2)
            {
                int y=Hop-1;
                Line(-5,y-6,0,y-12,'c');Line(0,y-12,5,y-6,'c');
                Stamp(-8,y-8,"...ttttttttttt...","..tgggyeeeegggt..",".ttuuuuuuuuuuutt.",
                    ".tnnnnnnnnnnnnnt.",".tnvvvvvvvvvvvnt.",".tnvvvvvvvvvvvnt.",
                    ".tnvvvvvvvvvvvnt.",".tnvvvvvvvvvvvnt.",".tnvvvvvvvvvvvnt.",
                    ".tnvvvvvvvvvvvnt.",".tnvvvvvvvvvvvnt.",".tnvvvvvvvvvvvnt.",
                    ".tnnnnnnnnnnnnnt.",".tugggeeeeggggut.","..ttttttttttttt..");
                Moon(1,y);
                for(int j=0;j<=f;j++)Line(-j,7+j%3,j,7+j%3,'g');
                Gleam(10,-8+f,'y');
            }
            for(int i=-12;i<12;i++)if((i+13+f)%8<5)Dot(i,6+((i+f+12)/3)%2,'i');
        }

        void DuskSkewer()
        {
            if(act==0)
            {
                int gap=At(0,0,1,2,3,3);
                for(int side=-1;side<=1;side+=2)
                {
                    string[] tuber=["..mmmm..",".mggrrmm","mgygprrm","myygprppm","myygrrrrm","mggorrpm",".morrmm.","..mmm..."];
                    for(int j=0;j<tuber.Length;j++)for(int i=0;i<tuber[j].Length;i++)
                        if(tuber[j][i]!='.')Dot(side*(i+gap),j+Hop-1,tuber[j][i]);
                }
                if(f>=2)Stamp(-3,At(0,0,-5,-8,-9,-7),"..ooo..",".oyggo.","ogywwgo","ogwygoo","ogyyggo",".ogggo.","..ooo..");
                for(int j=0;j<6;j++)Dot(-6+((j+f)%4<2?0:1),-2-f-j,'w');
                return;
            }
            int tip=act==1?-12:-6;
            Line(-1,tip,-1,10,'t');Line(0,tip,0,10,'e');
            void Ball(int y,string str)
            {
                string[] ball=["..aaa..",".accca.","acdcbba","acccbba","abbbbba",".aaaaa."];
                for(int j=0;j<6;j++)for(int i=0;i<7;i++)
                    if(ball[j][i]!='.')Dot(i-4,y+j-2,str[ball[j][i]-'a']);
            }
            Ball(4,"mplw");Ball(act==1?At(-9,-5,-1,-1,-1,-1):-1,"nbhw");
            if(act==1)
            {
                if(f is >=2 and <5)Ball(At(0,0,-10,-6,-6,0),"togy");
                if(f==5){Gleam(5,-8);Dot(6,-3,'o');Dot(9,0,'y');}
                else Gleam(-8,4-2*f,'p');
                return;
            }
            Ball(-6,"togy");
            int h=At(0,1,3,5,5,5);
            if(h>0)foreach(int sign in new[]{-1,1})
            {
                int x=-1+2*sign;
                Box(x-1,-8-h,3,h,'o');Line(x,-8-h,x,-9,'l');
                Dot(x,-8-h,'g');
            }
            if(f>=3){Dot(-2,-6,'k');Dot(1,-6,'k');Dot(-1,-5,'m');Dot(0,-5,'m');}
            if(f>=4)Heart(8,-1-f);
        }

        void DuskKiln()
        {
            if(act==0)
            {
                int y=Hop-1;
                Stamp(-10,y-7,"......ddddddddd......","...dddhhhhhhhhhddd...","..dhiiidddddddiiihd..",
                    ".dhidddwwwwwwwdddihd.","dhidwwwddwwdddwwwdihd","dhdwwwdssdwdssddwwdhd","dhdwwwdssddsssdwwwdhd",
                    "dhdwwwwdssissdwwwwdhd","dhdwwwddssidssdwwwdhd","dhdwwdsssddssssdwwdhd","dhidwwdddwwddddwwdihd",
                    ".dhidddwwwwwwwdddihd.","..dhiiidddddddiiihd..","...dddhhhhhhhhhddd...","......ddddddddd......");
                for(int j=0;j<=f*3;j++)Dot(j%4<2?0:1,y-7+j,'n');
                if(f>=3){Stamp(-12,f,"dhh","di.","d..");Stamp(7,-f-5,".dh","hwd",".d.");}
                return;
            }
            if(act==1)
            {
                for(int i=0;i<7;i++)
                {
                    int x=i*3-9, h=(i*3+f*2)%7;
                    Stamp(x-2,-6-h,"...m.","..mr.","..mr.",".mrom",".mrgm","mrggm","moggm","roggm","roggm","roggm","roggm","roggm","roggm","roggm","roggm");
                }
                Stamp(-6,-5,"nnnnnnnnnnn..","nwwwwwwwwwhn.","nwwssswwwwwn.","nwdssdwddwwhn","nwwddsdsdwwhn",
                    ".nwwdsisddwhn",".nwssdddsshn.","..nhhwwhdhn..","...nnnhhhn...","......nnn....");
                if(f>2)Stamp(-1,-4,"nnn","non","nnn");
                Gleam(9-f,-8,'y');
                return;
            }
            int v=At(-2,0,1,0,1,1);
            Line(0,-14,0,v-6,'m');
            Stamp(-7,v-8,"...ddddddddd...","..dhhhiiiiihd..",".dhwwwwwwwwwid.","dhwwwwwdwwwwwid",
                "dhwwdddddddwwid","dhwwdwwwwwdwwid","dhwwwwwwdwwwwid","dhwdddddddddwhd",
                "dhwwwwwwdwwwwhd","dhwwdwwwdwwwwhd","dhwwwdwwdwwwwhd","dhwwwwwwdwwwwhd","dhwwwwwddwwwwhd",
                ".dhssiiiiiissd.","..ddddddddddd..");
            Bow(0,v-9);
            Gleam(At(9,10,9,-9,-8,-8),2-f*2,'i');
        }
    }
}
