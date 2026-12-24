using static Pose;

internal static class ErrandDawn
{
    public static readonly Errand[] All =
    [
        new("fireflies", 2, 23, "黑夜里向右转",
            new("路牌也天黑了", Hover, Think, "露米娅把路牌罩进了黑暗。等想起来要看路时，箭头究竟指哪边，连她自己也忘了。"),
            new("会飞的箭头", Look, Wave, "莉格露打了声呼哨。萤火虫钻进黑团里，挤成一支亮晶晶的箭头。右转！"),
            new("终点有草莓", Shock, Hum, "露米娅找到了一块草莓蛋糕。她刚要下嘴，领路的小光点已经整整齐齐坐在奶油上了。")),

        new("footnote", 6, 25, "第零页的学生",
            new("有本书从第二页开始", Look, Think, "小恶魔整理旧课本，书脊里扑棱棱飞出一张长着小翅膀的纸。第一页逃课了。"),
            new("寺子屋补点名", Wave, Look, "慧音翻了翻点名册，把一枚出勤印盖在纸上。那张纸自己飞回了课本。"),
            new("图书馆多了一席", Shock, Treasure, "小恶魔翻开课本。第一页前又多了一张小小的第零页，画着一张给旁听生留的课桌。")),

        new("pit", 9, 45, "大小姐的第三枚桃",
            new("果盘的命运", Think, Wave, "果盘上只有两枚桃。蕾米莉亚郑重预言，第三枚桃会在红魔馆长大。"),
            new("天人的解法", Shock, Look, "天子一口气吃掉两枚桃，把桃核往花盆里一按。大小姐一时没想好该不该鼓掌。"),
            new("等得起", Shiver, Hum, "花盆里钻出一棵小苗。蕾米莉亚在树旁插了把小阳伞。吸血鬼最不缺的就是时间。")),

        new("boo", 10, 55, "吓人也要排练",
            new("盒子里没人", Trick, Look, "芙兰做了一只惊吓盒。盖子弹开，里面的弹簧自己倒吓得缩了回去。"),
            new("唐伞老师示范", Shock, Hum, "小伞示范了三遍吐舌头。第四遍，一把小唐伞从盒子里猛地探出来，比老师还快。"),
            new("吓完就跑", Wave, Shock, "芙兰给盒子安上两只木屐。现在还没来得及开盖，盒子已经咔哒咔哒跑去吓下一个人了。")),

        new("roast", 11, 30, "雪人肚子里的烤薯",
            new("冻得硌牙", Shiver, Think, "蕾蒂捡到一根冻硬的红薯。她把它塞进雪人肚子里，想了想，这样好像只会更冰。"),
            new("只借一粒火", Look, Shiver, "妹红用指尖在薯皮上点了一点火。雪人紧张得掉了一颗纽扣，好在肚子还是圆的。"),
            new("热气从帽檐冒出来", Stretch, Hum, "红薯熟了。蕾蒂掰开热腾腾的两半，自己咬了一口，把另一半插回雪人手里。")),

        new("yarn", 12, 51, "毛线车下一站",
            new("线头跑掉了", Hover, Look, "橙把毛线团扑了个正着。两条尾巴都按住了线，线头还是悄悄跑了。"),
            new("猫车改装", Shock, Think, "阿燐推来小车，车轮刚好卷住线头。两只猫看着越滚越圆的车轮，同时竖起了耳朵。"),
            new("去接下一只猫", Wave, Hum, "橙把毛线团绕成两只软车轮。车上多了个小坐垫，这趟她要去接阿燐下班。")),

        new("curtain", 13, 47, "八条腿的舞台监督",
            new("兔子演员罢工", Look, Think, "爱丽丝拉起小剧场的幕布。兔子人偶的一根线断了，鞠躬鞠到一半就没能直起腰。"),
            new("从一根线到一张网", Skill, Shock, "山女来补一根线，顺手把整个台口织成了蛛网。兔子站起来了，还在网上弹了两下。"),
            new("第一排全满", Wave, Hum, "爱丽丝让兔子再鞠一次躬。八只脚的观众倒挂在幕布上，掌声密得像下雨。")),

        new("postleaf", 14, 36, "寄到秋天的春信",
            new("春天到了，收信人呢", Breeze, Look, "莉莉白想把报春的消息送给秋天。她折好信，封口时夹进去一片樱花。"),
            new("枫叶邮戳", Treasure, Wave, "静叶在信封上按下一枚红枫叶。她说路上要走半年，不如趁现在把回信也寄出去。"),
            new("两季同枝", Shock, Hum, "莉莉白把回信插进泥土。小枝一边冒出红叶，一边开出樱花，谁也没迟到。")),

        new("lullaby", 15, 85, "睡着的低音",
            new("低音落了单", Hum, Think, "露娜萨拉完最后一个长音，弦上还吊着一粒蓝色的低音。它困得睁不开眼，怎么也不肯走。"),
            new("一顶刚好的睡帽", Look, Yawn, "哆来咪给低音戴上一顶睡帽。它在半空打了个滚，蜷成一团软乎乎的云。"),
            new("乐谱里数羊", Yawn, Shock, "露娜萨翻开谱子，低音梦见自己成了一只羊。它跳过一条谱线，她就困了一点。")),

        new("popcorn", 16, 80, "爆米花协奏曲",
            new("号里有颗杂音", Hum, Look, "梅露兰试吹小号，喇叭口蹦出一粒玉米。她又吹了一遍，居然还有。"),
            new("鼓皮热起来了", Hover, Shock, "雷鼓接住玉米，越敲越快。重拍落下，第一朵爆米花正好跳过鼓槌。"),
            new("加演一纸杯", Skill, Hum, "梅露兰用乐谱卷了个纸杯。最后一个和弦落下，刚好装满一杯还在噼啪作响的安可。")),

        new("ringtone", 17, 81, "电量只剩一格",
            new("口袋里传来的和弦", Look, Hum, "莉莉卡捡到一部手机。屏幕上有个小红格，隔一会儿就唱两声。她把旋律记了下来。"),
            new("失主赶来伴奏", Wave, Shock, "堇子赶来认领手机。莉莉卡对着琴键弹出那两声，堇子条件反射地摸了摸空口袋。"),
            new("不用充电的铃声", Hum, Trick, "手机还了回去。莉莉卡把那两声藏进乐曲末尾，谢幕时台下齐刷刷亮起一排小屏幕。"))
    ];
}

internal static partial class ErrandArt
{
    sealed partial class Tile
    {
        bool DrawDawn(string key)
        {
            switch(key)
            {
                case "fireflies":DawnFireflies();break;
                case "footnote":DawnFootnote();break;
                case "pit":DawnPit();break;
                case "boo":DawnBoo();break;
                case "roast":DawnRoast();break;
                case "yarn":DawnYarn();break;
                case "curtain":DawnCurtain();break;
                case "postleaf":DawnPostleaf();break;
                case "lullaby":DawnLullaby();break;
                case "popcorn":DawnPopcorn();break;
                case "ringtone":DawnRingtone();break;
                default:return false;
            }
            return true;
        }

        void DawnFireflies()
        {
            if(act==0)
            {
                Stamp(-8,-6,"ttttttttttttt....","uceeeeeeeeeecc...","uceggggeeeeecucc.",
                    "uceggggggggeecucc","uceggggeeeeecucc.","uceeeeeeeeeecc...","ttttttttttttt....");
                Stamp(-1,1,"tct","tut","tut","tut","tut","ttt");
            }
            if(act<2)
            {
                int r=act==0?2+f*2:12;
                for(int y=-8;y<=8;y++)for(int x=-r;x<=r;x++)
                {
                    int d=x*x*3+y*y*5;
                    if(d<=3*r*r)Dot(x,y-2,d<2*r*r?'k':d<=r*r*2.75?'n':'v');
                }
                if(act==0)
                {
                    if(f>1)Bow(6,-5-f);
                    return;
                }
                int i=0;
                foreach((int x,int y) in new (int,int)[]{(-6,0),(-3,0),(0,0),(3,0),(6,0),(3,-3),(3,3)})
                {
                    int v=Math.Max(0,4-f);
                    int px=x+v*(i%3-1),py=y-2+v*(i%2==0?1:-1);
                    if(i==f||f==5)Gleam(px,py,'+');
                    else Stamp(px-1,py-1,".z.","zyz",".z.");
                    i++;
                }
                return;
            }
            Stamp(-8,-4,"....wwwwww......","..wwlllwwwwww...","wwwllwwwwwwwww..","klwwwwwwwwlllpk.",
                "kceeeeeeeeccctk.","kmprrprrprrprmk.","kwlllllwwwwwwhk.","kceeeeeeeecccuk.","kcccccccccccctk.","kkkkkkkkkkkkkkk.");
            Stamp(-2,-9,".zxz.","mmxmm","rllrr","rrprm",".rrm.","..m..");
            Gleam(At(-12,-11,-8,-6,-5,-5),At(-3,-7,-9,-7,-6,-5),'+');
            Gleam(At(10,8,4,5,6,6),At(-9,-12,-10,-8,-6,-5),'+');
            if(f>=2)Gleam(0,At(0,0,-14,-12,-11,-10),'+');
        }

        void DawnFootnote()
        {
            int y=act==2?1:3;
            Stamp(-9,y-2,"kbbbbbbbbkbbbbbbbbk","khwwwwwwwhwwwwwwwhk","khwbbbbwwhwwbwwbwhk",
                 "khwwwwwwwhwwwwwwwhk","khwwbbbwwhwbbbbbwhk","khwwwwwwwhwwwwwwwhk",
                 "kvhhhhhhhjhhhhhhhvk","kkvvvvvvvkvvvvvvvkk","..kkkkkkkkkkkkkkk..");
            if(act==2)
            {
                int h=At(0,2,4,5,6,7);
                Box(-7,y-2-h,6,h,'w');
                Line(-8,y-2-h,-8,y-2,'h');Line(-7,y-3-h,-2,y-3-h,'h');
                if(f>=2)Stamp(-7,y-1-h,"ccceec","tttttt","u...ut","u...ut","t...tt");
                if(f>=4)Heart(6,At(0,0,0,0,-5,-8));
                return;
            }
            int py=act==0?At(0,-2,-5,-7,-6,-7):At(-6,-7,-8,-6,-3,0);
            int px=act==0?At(-4,-3,-1,0,1,1):At(1,0,0,-1,-3,-4);
            int tip=At(-4,-1,2,0,-3,-5);
            for(int s=-1;s<=1;s+=2)
            {
                if(act==1 && f>=4)break;
                int x=px+s*3;
                for(int j=0;j<6;j++)Line(x,py+1,x+s*(7-j),py+tip+j/2,'k');
                Line(x,py,x+s*6,py+tip+1,'v');Dot(x+s*5,py+tip+2,'q');
            }
            Stamp(px-3,py-4,"bwwwwwh","bwwwwhh","bwbwbwh","bwwwwwh","bwbbbwh","bwwwwwh","bwwwwwh","bhhhhhb");
            if(act==1)
            {
                if(f<=2)Stamp(px-2,py-At(10,8,5,0,0,0),"..g..",".ugo.","..t..","tccct","mmmmm");
                if(f>=2)Stamp(px-1,py,".m.","rwr",".m.");
                if(f==2){Gleam(-7,-8,'l');Gleam(8,-7,'l');}
            }
        }

        void DawnPit()
        {
            void Peach(int x,int y)
            {
                Stamp(x-4,y-5,"...ff.zx.","..ffxzz..",".mm.fxmm.","mlwlplllm","mpplplllm","mrpplpppm",
                    ".mrppppm.","..mrrpm..","...mmm...");
            }
            if(act==0)
            {
                Stamp(-11,2,"bwwwwwwwwwwwwwwwwwwwwwb",".bhhhhhhhhhhhhhhhhhhhb.","..bsssssssssssssssssb..","...bbbbbbbbbbbbbbbbb...");
                Peach(-5,At(-6,-4,-2,-3,-2,-2)); Peach(5,At(-2,-4,-7,-5,-3,-2));
                if(f>=3)Gleam(0,-8-f,'g');
                return;
            }
            Stamp(-6,1,"tccccccccccct","tcyyyccccccut","ttttttttttttt",".tcecccccuut.",".tcecccccuut.",
                "..tcccccuut..","..tcuuuuuut..","..ttttttttt..");
            if(act==1)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    int i=s<0?f:Math.Max(0,f-1);
                    if(i==0)Peach(s*5,-6);
                    else if(i<=3)Stamp(s*(6-i)-2,-14+3*i,".tt.","tcut","tcut","tcut",".tt.");
                }
                if(f>=4){Box(At(0,0,0,0,-3,-2),0,5,1,'u');Dot(f,-2,'c');Dot(-f,-3,'u');}
                return;
            }
            int y=At(-1,-3,-5,-7,-8,-9);
            Line(-2,1,-2,y,'f');Line(-1,0,-1,y,'z');
            Leaf(-3,y);if(f>=1)Leaf(1,y+1);if(f>=2)Leaf(-4,y+4);
            if(f>=3)
            {
                int top=At(0,0,0,-14,-12,-11);
                Line(8,top+1,6,3,'t');
                Stamp(3,top,".....k.....","...kkjkk...","..kvjjjvk..",".kvvjjjvvk.","kvvqjjjqvvk",".k.k...k.k.");
            }
        }

        void DawnBoo()
        {
            int x=act==2?At(-5,-5,-3,-1,2,5):0;
            int y=act==2?At(0,-1,-3,-2,-3,-1):1;
            if(act==2)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    int x2=x+3*s+(f%2==0?2:-1);
                    int y2=y+7+(s<0?f%2:1-f%2);
                    Line(x+3*s,y+4,x2,y2,'k');Stamp(x2-2,y2,"..r..","tccct",".t.t.");
                }
                if(f>=2)Line(x-9,y+2,x-7,y+2,'a');
            }
            Stamp(x-6,y-3,"kkkkkkkkkkkkk","krrrrgggrrrrk","krlrrgygrrrrk","krrrrgggrrrrk","krrrrgggrrrrk",
                "krmrrgggrrmrk","kmmmmgggmmmmk","kkkkkkkkkkkkk");
            int h=act==0?At(0,1,6,10,5,2):act==1?At(1,2,4,6,7,8):0;
            if(h<2)
            {
                Stamp(x-7,y-5-h,"kkkkkkkkkkkkkkk","kppppgggggppppk","krrrrgggggrrrrk","kkkkkkkkkkkkkkk");Bow(x,y-7-h);return;
            }
            Stamp(-7,-6,".kkkkkkkkkkkkk.","kmmrrrrrrrrmmmk","kmnnnnnnnnnnnmk","kkkkkkkkkkkkkkk");
            if(act==0)
            {
                for(int i=0;i<h;i++)Box((i%3)-2,-4-i,4,1,i%2==0?'h':'b');
                if(f==3){Gleam(-5,-10,'i');Gleam(6,-12,'i');}
                return;
            }
            int top=-7-h;
            Stamp(-6,top,"......k......","....kkvkk....","..kvqjjjqvk..",".kvqqwwwqqvk.","kvqqqwrwqqqvk","kqvvqwwwqvvqk",".kkk.kkk.kkk.");
            if(f>=3)Stamp(-1,top+6,"mrmm","mprm",".mmm");
            if(f>=4){Line(0,top+8,f,top+8-2*(f-4),'p');Line(1,top+9,f,top+9-2*(f-4),'r');}
        }

        void DawnRoast()
        {
            void Half(int x,int y)
            {
                Stamp(x-3,y-3,".vvvvv.","vjyyygv","vqgyggv",".vqqqv.",".vvqvv.","..vvv..");
            }
            int x=act==2?-4:0;
            Line(x-4,0,x-10,-3,'t');Line(x+4,0,x+9,-3,'t');
            Stamp(x-6,-5,"...bbbbbbb...","..hwwwwwwah..",".hwwwwwwwaah.","hwwwwwwwwaaab",
                "hwwwwwwwwwaih","hwwwwwwwwaaih","hwwwwwwwwaaib","hwwwwwwwaaiib",".hawwwwaaiib.","..hiaaaaiib..","...bbbbbbb...");
            Stamp(x-4,-13,"..mmmm...",".mrpprm..",".mrrmrm..","bhhhhhhhb","hwwwwwaab","hwkwwakab","haawcoaib",".baaaaih.","..mrrrrm.");
            if(act==2)
            {
                Half(5,-4);Half(At(1,2,4,5,7,9),At(1,2,3,2,1,2));
                for(int i=0;i<3;i++)Dot(x+4-(f+i)%2,-13+(f+i)%2-i,'w');
                return;
            }
            int px=act==0?At(9,9,7,4,1,0):0;
            int py=act==0?At(-8,-5,-3,-2,-2,-2):-2;
            Stamp(px-5,py,"..vvvqqvvv.",".vjqqqqjqvv","vqjjqqqqqv.",".vvvvvvv...");
            if(act==0){Gleam(At(8,8,6,2,-2,-4),py,'a');return;}
            int t=At(11,9,6,4,2,0);
            Stamp(t-2,At(-9,-7,-6,-5,-4,-3),"..o..","..go.",".ogy.","ogyyg",".oro.");
            if(f>2)Stamp(-4,-1,".gggygg.","oyyyyggg","..ggg...");
            Dot(-f,2+f,'k');
        }

        void DawnYarn()
        {
            void Ball(int x,int y)
            {
                Stamp(x-3,y-3,"..mmm..",".mppprm.","mrllrrm","mplrrpm","mrrpppm",".mrrrm.","..mmm..");
                Line(x-2,y+1-f%2,x+1,y-2+f%2,'l');
            }
            if(act==0)
            {
                int x=At(-8,-6,-3,1,4,8);
                Line(x,0,x-3,4,'r');Line(x-3,4,-11,4,'p');
                Stamp(-13,3,".m..",".pm.",".mpm","..m.");
                Ball(x,Hop);
                for(int i=0;i<Math.Min(f,3);i++)Stamp(x-5-3*i,-7+(i%2)*2,"p.p",".r.");
                return;
            }
            int k=act==1?0:At(-4,-3,-1,0,2,4);
            int h=act==1?0:Hop;
            if(act==2)
            {
                Stamp(k-6,h-7,"..kkkkkkkk..",".kvjjjjjjqk.","kvvvqqqqqvvk",".kkkkkkkkkk.");
                Heart(k,h-10);
            }
            Line(k-9,h-6,k-5,h-1,'k');Line(k-10,h-6,k-7,h-6,'u');
            Stamp(k-7,h-4,"kccccccccccccck","ktuuuuuuuuuuutk",".tccccccccccct.",".tcuccuccuccut.",
                "..tuuuuuuuuut..","..ttttttttttt..");
            if(act==1)
            {
                for(int s=-1;s<=1;s+=2)Stamp(s*4-2,1,".kkk.","kchck","khkhk","kchck",".kkk.");
                Line(-11,6,-5,5,'p');Ball(At(-10,-9,-8,-6,-5,-4),At(-4,0,3,4,3,3));
            }
            else {Ball(k-4,h+3);Ball(k+4,h+3);}
        }

        void DawnCurtain()
        {
            Stamp(-11,-13,"kkkkkkkkkkkkkkkkkkkkkkk","kprrrprrmrrrrrmrrprrrpk","krprrmrm.mrrrm.mrmrrprk","kmrpm.m...mmm...m.mprmk","kmmm...............mmmk");
            for(int s=-1;s<=1;s+=2)
            {
                Box(s*10-1,-9,3,14,'m');Line(s*10,-9,s*10,3,'r');Box(s*10-2,-3,5,2,'g');
            }
            Box(-11,5,23,2,'t');Box(-10,5,21,1,'e');
            if(act>0)
            {
                for(int j=0;j<=(act==1?f:5);j++)
                {
                    int a=-10+j*4;
                    Line(0,-4,a,-10,'b');Line(0,-4,-a,4,'b');
                    if(j!=0)
                    {
                        Line(a-4,-8,a,-8,'h');Line(a-4,1,a,1,'h');
                    }
                }
            }
            int y=act==0?At(-7,-6,-5,-4,-3,-2):act==1?At(-2,-4,-6,-8,-6,-5):At(-5,-4,-3,-4,-5,-5);
            int x=act==0?-f/2:0;
            Line(-3,-10,x-2,y+2,'w');
            if(act!=0||f==0)Line(3,-10,x+2,y+2,'w');
            Stamp(x-3,y,".h...h.",".wl.lw.",".wl.lw.","hwwwwwh","hwkwkwh",".hwpwh.","..mrm..");
            if(act==2)for(int s=-1;s<=1;s+=2)
            {
                int v=-9+f-(s>0?1:0);
                Line(6*s,-11,6*s,v,'w');
                Stamp(6*s-2,v,"k.k.k",".kkk.","kkgkk",".kkk.","k.k.k");
            }
        }

        void DawnPostleaf()
        {
            void Flower(int x,int y)=>Stamp(x-4,y-4,"...ppp...","...plp...",".pppwppl.","plllwlllp","ppwwywwpp","..plwlp..",".pllpwlp.",".ppp.ppp.");
            void Maple(int x,int y)=>Stamp(x-4,y-4,"....m....",".m.mrm.m.",".rrrorrr.","..rooor..","mroogoorm",
                ".mrogorm.","..mmmmr..","....t....");
            if(act==2)
            {
                int y=At(4,0,-2,-4,-6,-7);
                Box(-6,5,13,2,'t'); Box(-4,4,8,1,'c');
                Line(0,4,-1,y,'t');Line(1,4,0,y,'u');
                Line(0,2,-f,y+1,'t');Line(0,2,f,y,'u');
                if(f>=2)Leaf(-3,2);
                if(f>=3)Flower(-f,y);
                if(f>=4)Maple(f,y+1);
                return;
            }
            Box(-9,-4,19,11,'t');Box(-8,-3,17,9,'e');Box(-8,-3,17,8,'w');
            Line(-8,5,-1,-2,'e');Line(8,5,1,-2,'e');
            int y2=act==0?At(-10,-7,-4,-2,0,1):1;
            for(int s=-1;s<=1;s+=2)
            {
                for(int x=0;x<=8;x++)Line(s*x,-4,0,y2,'l');
                Line(s*8,-4,0,y2,'c');
            }
            if(act==0)Flower(At(-9,-7,-4,-1,1,0),At(-9,-11,-8,-6,-3,0));
            else
            {
                Flower(0,0);
                Maple(At(11,9,6,6,5,5),At(-10,-8,-6,-3,-1,0));
                if(f>=4)Gleam(6,-f-2,'g');
            }
        }

        void DawnLullaby()
        {
            if(act==0)
            {
                Stamp(-11,-7,".............tttt....",".......ttt..tgcuct...","..t.t.tcucttcccggct..","ttctctoyccuuccggoot..","tgeeeewwwwwwwwwwwot..","..t.t.tccuttocccout..",".......ttt..tcccct...",".............tttt....");
                int h=At(-2,-1,0,1,4,5);
                Line(-9,-3,2,h,'w');Line(2,h,4,-3,'w');
                Music(2,h+2,'i');
                if(f>=3)Gleam(-4,h+1,'a');
                return;
            }
            if(act==1)
            {
                Music(1,0,'i');
                if(f>=2)Stamp(-6,1,"..hh..hhh..",".hwwhhwwwh.","hwwwwwwwwwh","hwwwhwwwwah",".haaaahabh.","..bbbbbbb..");
                Stamp(-3,At(-14,-12,-10,-9,-8,-7),"...vvvvv..","..vqqqjjv.",".vqjgyqqv.",".vqqyyqq.h",".vqvqvqv.w",
                      "hwwwwwwwh","bhhhhhhhb");
                return;
            }
            for(int i=0;i<5;i++)Box(-11,i*3-6,23,1,'b');
            int x=At(-7,-5,-2,1,4,6),y=At(-2,-6,-9,-7,-4,1);
            Stamp(x-6,y-4,"..hh.hhh....",".hwwhwwwhhh.","hwwwwwwwwceh","hwwwwwwwhunk",
                "hwwwhwwwhnkn",".haaaaaih.nn","..bhhhhbb...","...k..k.....");
            Dot(x+4,y,'y');Gleam(x-5,y+4,'a');
        }

        void DawnPopcorn()
        {
            void Corn(int x,int y,bool popped)
            {
                if(popped)Stamp(x-2,y-2,".eee.","eywye","ewywe","eyeye",".ege.");
                else Stamp(x-1,y-1,".o.","gyg",".o.");
            }
            if(act==0)
            {
                Stamp(-12,-6,".............tt.","............tgt.",".....uuu...tgyt.","..tttgggtttgyyt.",
                    "tgyyygggyyyyyyt.","ttttogggotccggt.","...tgggggut.ugt.","...ugu.ugu...ut.","...tgggggt.....","....ttttt......");
                Corn(At(4,5,7,9,11,12),At(-2,-6,-8,-6,-3,1),false);
                if(f>=3)Corn(4+f-3,At(0,0,0,-2,-4,-7),false);
                return;
            }
            if(act==1)
            {
                int y=f is 2 or 4 ? 1 : 0;
                Stamp(-8,y,"..kkkkkkkkkkkkk..",".teyyyyyyyyyyyyt.","tewwwwwwwwwwwwwet","tceeeeeeeeeeeeect",
                    "kmryrmryryrmryrmk","krpyrpryrprpyrprk","kmryrmryryrmryrmk","ktttttttttttttttk","..kkkkkkkkkkkkk..");
                Line(-12,-9,-4,y-At(1,4,0,4,0,4),'e');Line(11,-10,3,y-At(4,0,4,0,4,0),'c');
                Corn(At(-6,-4,-1,1,3,5),At(-5,-8,-3,-7,-2,-11),f>=4);
                if(f>=4)Gleam(-6,-5-f,'y');
                return;
            }
            Stamp(-7,-2,"kkkkkkkkkkkkkkk","kmrrywwyrrywwrk",".mrrywwyrrywwm.",".mrrywwyrrywwm.","..mrywwyrrywm..",
                "..mrywwyrrywm..","...mywwyrrym...","...mywwyrrym...","....mwwyrrm....","....kkkkkkk....");
            Music(-1,4,'n');
            for(int i=0;i<=f;i++)Corn(i<4?i*4-6:i*6-27,i<4?-3:-7,true);
            Corn(At(-5,-4,0,4,7,0),At(-11,-9,-6,-10,-13,-10),true);
        }

        void DawnRingtone()
        {
            void Cell(int x,int y)
            {
                Stamp(x-4,y-7,".kkkkkkk.","knnhhhnnk","kbbbbbbbk","ksiiiiaik","ksiaaiiik","ksiaiiisk","ksiiiissk","ksiiisssk",
                    "ksiiisssk","ksiiisssk","ksiissssk","kbbbbbbbk","knnnhnnnk",".kkkkkkk.");
                Stamp(x-3,y-3,"kkkkkk.","krwwwkk","krwwwkk","kkkkkk.");
            }
            if(act==0)
            {
                Cell(0,Hop);
                Music(At(5,6,7,8,9,10),At(-2,-4,-6,-8,-9,-10),'p');
                if(f>=2)Music(-8,5-2*f,'j');
                if(f%2==0)Line(-6,-3,-6,1,'y');
                return;
            }
            if(act==1)Cell(8,-5);
            else
                for(int j=0;j<f;j++)
                {
                    int xx=j<3?10*j-10:(j==3?-5:5);
                    Stamp(xx-2,-9-(j%2)*2,".kkk.","kaahk","kaiik","kiisk","kihsk","kbnbk",".kkk.");
                }
            int u=act==1?-12:-8;
            Stamp(u,-2,"kkkkkkkkkkkkkkkkk","kwnwnwwwnwnwnwwwk","kwnwnwwwnwnwnwwwk","kwnwnwwwnwnwnwwwk",
                "kwnwnwwwnwnwnwwwk","kwhwhwhwhwhwhwhwk","kwhwhwhwhwhwhwhwk","khbhbhbhbhbhbhbhk","kkkkkkkkkkkkkkkkk");
            Box(u+At(3,5,9,13,11,7),1,1,4,'p');
            Music(u+At(3,5,9,13,11,7),-3-f,'p');
        }
    }
}
