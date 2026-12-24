using static Pose;

internal static class ErrandStars
{
    public static readonly Errand[] All=[
        new("abacus",20,71,"算不清的第十条尾巴",
            new("多了一颗珠子",Think,Look,"蓝打完算盘，九条尾巴到账，算珠却多了一颗。她拨回去，那颗珠子自己又滚过来了。"),
            new("算珠长出了眼睛",Trick,Shock,"猯藏敲了一下横梁，最末的珠子睁开眼，拖着一条花尾巴钻了出来。"),
            new("今日收入一片叶",Treasure,Hum,"蓝把狸猫留下的叶子夹进账簿，尾巴一栏照旧写九，客人一栏添了一笔。")),
        new("puddle",43,46,"随身携带的雨天",
            new("只下在一处的雨",Rain,Look,"诹访子捧回一小片雨云。云走到哪儿，地上就跟着多出一只湿脚印。"),
            new("给云找间木屋",Skill,Think,"琪斯美递来一只小木桶，把云安在桶口。第一阵雨刚好把桶灌满。"),
            new("一口井那么大的天",Wave,Hum,"诹访子把木桶放在背阴处。小青蛙浮上来，撑开一把只有它自己用得着的荷叶伞。")),
        new("scarf",44,68,"晴天穿的雷雨",
            new("袖口漏电",Breeze,Shock,"衣玖翻过羽衣，发现袖口还挂着昨晚没打完的一截闪电。"),
            new("把雷声挑出来",Skill,Look,"屠自古捏住闪电两头，顺着折痕抽出金线。两人把雷声留在最后一针。"),
            new("围巾先打了个喷嚏",Shiver,Hum,"衣玖刚围上新织的围巾，流苏便啪地炸开。晴天里传来一声很小的雷。")),
        new("mirror",48,74,"镜子先笑了",
            new("桥底的镜子",Look,Think,"帕露西捡到一面手镜。镜子里的人眉头紧锁，连头发都绿了一点。"),
            new("倒影不肯听话",Shock,Look,"赤蛮奇从镜子后面探出另一张脸。帕露西转向右边，镜子却冲左边挤了挤眼。"),
            new("晚一步也算赢",Think,Hum,"帕露西又试了一遍。这次她抢在镜子前面笑了出来。")),
        new("bunny",56,82,"云山借出一小团",
            new("一拳打偏了",Special,Look,"一轮从云山的大拳头旁捡起一团云。她拍拍浮灰，那团云竟打了个滚。"),
            new("先捏耳朵",Trick,Hum,"华扇把云捏出两只长耳朵，又用胡萝卜引它跳过一朵更小的云。"),
            new("拳头上的午觉",Treasure,Yawn,"小云兔认得回家的路。午后，一轮只好举着拳头，等它把午觉睡完。")),
        new("knot",59,66,"伸展操的最后一式",
            new("请把手举高",Stretch,Think,"白莲展开画着伸展操的长卷。示范到最后一式，一条长布带从卷轴里掉了出来。"),
            new("伸直就够了",Look,Wave,"芳香的胳膊弯不下来。白莲递给她布带，两人各拿一端，退了一步又一步。"),
            new("隔着布带拉拉手",Skill,Hum,"白莲把布带打成两个相连的圆环，挂在寺门口。今天来上课的人，进门时都牵着手。")),
        new("eclipse",61,75,"月食抓拍指南",
            new("圆月少了一口",Treasure,Shock,"果刚举起相机，满月就缺了一块。她立刻在照片背面写下了月食的时刻。"),
            new("月食竖起耳朵",Look,Trick,"影狼侧了侧身，月亮上的缺口跟着动了动，随后竖起了两只耳朵。"),
            new("封面换个标题",Think,Hum,"果把那张照片洗了出来。标题改成了「今夜，月亮也长出了毛」。")),
        new("spectrum",62,88,"一束光的七种名字",
            new("偷来半寸日光",Sun,Skill,"桑尼把斜照在桌角的日光折了两折，偷偷往口袋里装。口袋被照得透亮。"),
            new("白得没有影子",Look,Shock,"纯狐把那道光提纯成一点白。桑尼伸手去接，它恰好落进一块三棱镜。"),
            new("把颜色还给下午",Flourish,Hum,"桑尼把棱镜稍稍转过来。桌角长出一小道虹，刚好够七只蚂蚁并排走。")),
        new("silence",70,63,"第十一人的愿望",
            new("十盏灯同时亮",Look,Think,"神子把今日听见的愿望点成十盏灯。灯全亮了，她却迟迟没有合上灯盒。"),
            new("谁把声音关小了",Shock,Yawn,"露娜轻轻盖住灯盒。十盏灯还亮着，屋里终于听得到茶壶里的水开了。"),
            new("留一盏给自己",Treasure,Hum,"神子给灯盒添了第十一个格子，放进一杯茶。她今天的愿望是把它趁热喝完。")),
        new("plectrum",76,64,"拨片迷航",
            new("最后一个音没落地",Skill,Look,"弁弁弹到最后一个音，拨片飞了出去。草里只剩几粒会眨眼的光点。"),
            new("有颗星在跑",Think,Wave,"斯塔把光点连成一幅星图。星图里多出一颗小星，正被一队蚂蚁抬着走。"),
            new("蚂蚁的安可曲",Treasure,Flourish,"弁弁找回拨片，照着蚂蚁走过的路线又弹了一遍。这回最后一个音轻轻落在地上。")),
        new("bowstring",77,83,"走调的弓弦",
            new("一根弦先出发",Trick,Shock,"八桥拨断了一根琴弦。弦在空中卷了几圈，弹出去一小段没唱完的曲子。"),
            new("月兔的试射",Think,Look,"清兰把琴弦绷在小弓上，搭上一颗音符。弓响了一声，树林另一头也响了一声。"),
            new("远处有人合奏",Skill,Hum,"八桥朝树林弹了三个音。等了一会儿，远处清清楚楚地还了她第四个。"))
    ];
}

internal static partial class ErrandArt
{
    sealed partial class Tile
    {
        bool DrawStars(string key)
        {
            switch(key)
            {
                case "abacus": Beads();break;
                case "puddle": RainBucket();break;
                case "scarf": Thunder();break;
                case "mirror": Glass();break;
                case "bunny": Rabbit();break;
                case "knot": Ribbon();break;
                case "eclipse": Photo();break;
                case "spectrum": Prism();break;
                case "silence": Lamps();break;
                case "plectrum": Stars();break;
                case "bowstring": Arrow();break;
                default:return false;
            }
            return true;
        }
        void Beads()
        {
            if(act==2)
            {
                Stamp(-9,-5,".kkkkkkkk.kkkkkkkk.","kwwwywwwykywwwywwwk","kwuuuuuwykywuuuuuwk","kwwwwwwwykywwwwwwwk",
                    "kwuuuwwwykywuuuuuwk","kwwwwwwwykywwwwwwwk","kwuuuwwwykywwuuwwwk","kwwwwwwwykywwwwwwwk",
                    "ktcccccctktcccccctk",".kkkkkkkk.kkkkkkkk.");
                Leaf(At(10,9,7,5,5,5),At(-11,-8,-4,-2,0,2));
                return;
            }
            Box(-10,-6,20,13,'k');Box(-9,-5,18,11,'c');Box(-8,-4,16,9,'n');
            for(int i=-6;i<=6;i+=3)
            {
                Box(i,-4,1,9,'e');
                int top=i==6?At(-3,-1,1,2,1,-2):-3;
                Box(i-1,top,3,2,'o');Dot(i,top,'y');
                if(i!=6){Box(i-1,3,3,2,'r');Dot(i,3,'p');}
            }
            if(act==0){Gleam(6+Hop,-6-f%4);return;}
            int y=At(-1,-2,-4,-5,-6,-7);
            Stamp(-1,y-4,"kk.....kk","kckkkkkck",".keeeeek.","ktktetktk","kwkwkwkwk",".kewwwek.","..kkkkk..");
            Stamp(8,y+Hop,"..kkk",".kcek",".kttk","kcek.","ktk..");
        }
        void RainBucket()
        {
            int c=act==0?Hop-7:-9;
            if(act!=2){
                Stamp(-7,c-3,".....bbbb......","...bbwwwwb.....",".bbwwwwwwwbbb..","bwwwaawwwwwwwb.","bahhhwwwaaaahhb",".bbbbbbbbbbbbb.");
                for(int i=-1;i<=1;i++)Box(i*4,c+3+(i*2+8+f*3)%8,1,2,'i');
            }
            if(act==0)
            {
                Box(-8,5,16,2,'s');Box(-4-f,5,8+f*2,1,'a');
                Dot(At(3,-3,-6,2,5,8),3,'i');
                return;
            }
            Stamp(-8,0,"..kkkkkkkkkkkkk.","kkyaiiiiaaaayyyk","kueuueuuceuueuuk","kggggggggggggggk",".kucueuuceuucck.",
                ".kucueuuceuucck.",".kggggggggggggk.","..kucuccucecuk..","...kkkkkkkkkk...");
            if(act==1){Gleam(f-4,1,'a');return;}
            int y=At(0,-1,-2,-1,-2,-1);
            Stamp(-7,y-3,".fff.fff.","fxwxfxwxf","fxkxxxkxf",".fx+++xf.","..fffff..");
            int x=At(7,6,5,4,3,2);Line(0,y+2,x,y-5,'f');
            Stamp(x-6,y-8,"....fffff....","..ffx+++xff..",".fzxx+xx+xzf.","ffxxxzxxzzzff",".....f.......");
        }
        void Thunder()
        {
            if(act==0){
                Stamp(-10,-9,".....kkk","....kwik","...kwiik","..kwiskk",".kwiskdk","kwwiskk.","kaasdk..","kdddk...","kkkk....");
                int x=At(2,4,6,4,3,5);
                Line(-4,-3,x+1,-7,'g');Line(x,-6,x-4,0,'y');Line(x-4,0,x+2,-1,'g');
                Line(x+2,-1,x-2,6,'y');Gleam(x-2,6-Hop);
                return;
            }
            int w=act==1?7+2*f:17;
            int y=act==1?0:Hop;
            Box(-9,y-3,w,7,'k');Box(-8,y-2,w-2,5,'d');
            for(int i=1;i<w-1;i++)Box(i-9,y-1+Math.Abs(i%6-3),1,2,'g');
            if(act==1){
                Line(w-10,y-3,10,-10+f,'h');Line(w-10,y+2,6+f,-8,'w');
                Gleam(w-9,-4+Hop,'i');
            }
            else{
                for(int i=0;i<4;i++)Line(7,y-3+i*2,10+f%3,y-5+i*3,'q');
                Stamp(-6,y-6,"..kkkkkk","..kddssk",".kdsiddk",".kddsdk.","kddsdk..","kssdk...","kddsk...","ksidk...","kddsk...","kgkgk...","g.g.g...");
                if(f>1)Gleam(10,4-f*2,'i');
            }
        }
        void Glass()
        {
            int y=act==0?Hop:0;
            Stamp(-2,y+2,".kkk.",".kgk.",".kck.",".kgk.","kgygk",".kkk.");
            Stamp(-7,y-10,".....kkkkk.....","...kkgyyygkk...","..kggbsssbggk..",".kgbsiiaaaasbgk.",
                ".kbsiaawaaaabgk","kgbiaawwaaaabgk","kybiiaaaaaaabyk","kybiaaaaaaaabyk","kgbiaaaaaaaabgk",
                ".kbsiaaaaaasbk.",".kgbsiiaaasbgk.","..kggbsssbggk..","...kkgyyygkk...",".....kkkkk.....");
            int x=act==1?At(-2,-1,0,1,2,2):0;
            if(act==1)Stamp(x-5,y-8,"..mmmmmm..",".mrrrprrm.","mrprprrrrm","mrmerrpemr","mleeeeeelm","mmleeeelmm",".mmlllmm..");
            if(act==2 && f>=2){
                Stamp(-4,y-5,".k....k.","k.k..k.k","p......p");
                Gleam(At(-7,-6,-7,-8,-6,-4),-5-f,'p');
            }else{
                Box(x-3,y-5,1,2,'k');Box(x+2,y-5,1,act==1 && f>=4?1:2,'k');
                if(act==0){Line(-4,y-7,-1,y-6,'f');Line(0,y-6,3,y-7,'f');}
                Gleam(-6+f,y-8,'w');
            }
        }
        void Rabbit()
        {
            int x=act==1?At(-6,-5,-4,-2,1,3):0,y=act==2?2:Hop;
            if(act==2){
                Stamp(-10,2,"..bbb...bbb.bbb.....",".bwwabbbwwabwwwbbb..","bwwwwwwwwwwwwwwaawb.","baaaawwwwwwwaaaaaab.",".bbhaaaaaaaaaaahbb..","...bbbbbbbbbbbb.....");
                if(f>1)Stamp(5+Hop,-6-f,"hhhh","..h.",".h..","hhhh");
            }
            if(act>0)Stamp(x-4,y-11,"bb....bb","bwb..bwb","bwpbbpwb",".bwppwb.",".bwwwwb.");
            Stamp(x-7,y-7,"....bbbbbb.....","..bbwwwwwwbb...","bbwwwwwwwwwwb..","bwwwwwwwwwwwab.","bawwwwwwwwwaab.",".bhaaaaaaaahb..","..bbbbbbbbbb...");
            if(act>0)
            {
                Box(x-3,y-4,act==2?2:1,1,'k');Box(x+2,y-4,act==2?2:1,1,'k');
                Dot(x,y-3,'p');
                if(act==1){Leaf(10,-5);Line(9,-4,7,1,'o');Line(10,-4,8,0,'c');}
                else Dot(9-f,0,'a');
            }else {Gleam(f-6,-9,'i');Dot(8,3-f,'w');}
        }
        void Ribbon()
        {
            if(act==0)
            {
                Box(-8,-8,16,13,'t');Box(-7,-7,14,11,'y');
                Box(-9,-8,3,14,'u');Box(6,-8,3,14,'u');Box(-8,-8,1,13,'g');Box(7,-8,1,13,'g');
                Box(-1,-6,3,3,'r');Line(0,-3,0,0,'r');Line(-4,-6,0,-2,'m');Line(4,-6,0,-2,'m');
                Line(-3,2,0,0,'r');Line(3,2,0,0,'r');Line(7,5,8+f,7-Hop,'p');
            }
            if(act==1){
                int d=5+f*2,h=7-f*2;
                for(int i=0;i<3;i++){
                    char color=i==0?'m':i==1?'p':'r';
                    Line(-d,-4+i,0,h+i,color);Line(0,h+i,d,-4+i,color);
                }
                Bow(0,h-1);return;
            }
            for(int i=-1;i<=1;i+=2)
            {
                int y=i*Hop;
                Stamp(i*5-5,y-5,"...mmmmm...","..mprrrpm..",".mpm...mpm.","mrm.....mrm","mrm.....mrm","mrm.....mrm",".mrm...mrm.","..mrrrrrm..","...mmmmm...");
            }
            Bow(0,0);Gleam(f-4,-6-f,'p');
        }
        void Photo()
        {
            int y=act==2?Hop:0;
            if(act==2){Box(-10,y-10,20,19,'t');Box(-9,y-9,18,17,'w');}
            Box(-8,y-8,16,13,'n');
            Stamp(-6,y-8,"....gggg....","..ggyyyygg..",".gyyyyyyyyg.",".gyyyywyyyg.","gyyyyyyyyyyg",
                "gyyyyyyyyyyg","gyyyyyyyyyyg",".gyyyyyyyyg.",".ggyyyyyygg.","..ggyyyygg..","....gggg....");
            int x=act==0?At(10,8,7,6,5,4):act==1?At(3,1,0,-1,-2,0):0;
            int ears=act==1?Math.Min(f+1,5):act==2?5:0;
            for(int d=0;d<ears;d++){
                Box(x-5,y-1-d,5-d,1,'k');Box(x+1+d,y-1-d,5-d,1,'k');
            }
            Stamp(x-5,y-1,"...kkkkk...","..kkkkkkk..",".kkkkkkkkk.","kkkkkkkkkkk","kkkkkkkkkkk","kkkkkkkkkkk");
            Gleam(f-8,y-6-Hop,'w');
            if(act==2)Heart(7,4+y);
        }
        void Prism()
        {
            if(act==0){
                Stamp(-8,-2,"kkk...........kkk","kcukkkkkkkkkkkuck","ktuuuuuuuueuuuutk",".ktcucuucucecutk.",
                    "..ktuuuuueuuutk..","...kkcuuuuuckk...",".....kkkkkkk.....");
                Line(-11,-12+f,-2,-7,'g');Line(-2,-7,-5+f,-4,'y');
                Line(-5+f,-4,0,1,'g');Gleam(0,1);
                return;
            }
            if(act==2)
            {
                string colors="rogyxsq";
                for(int i=0;i<7;i++)
                {
                    int x=4+2*f;
                    Line(0,0,x,i-4,colors[i]);
                    Line(x,i-4,x+1,i-3,colors[i]);
                }
                Line(-13,Hop,-2,0,'w');
            }
            Stamp(-7,-7,".......s.......","......sas......","......sis......",".....sawis.....",".....sawiis....",
                "....sawiihs....","....saiiihs....","...sawiiihhs...","...saiiiihhs...","..swiaaaaiihs..","..saaaaiiihhs..",
                ".swwaaaiihhhbs.","sssssssssssssss");
            if(act==1){
                int x=At(-9,-6,-4,-2,0,1);
                Gleam(x,x-1,'y');
                if(f<4)Line(-12,-6+f,x,x-1,'w');
                else Spark(0,-3);
            }
        }
        void Lamps()
        {
            Box(-11,-6,22,13,'t');Box(-10,-5,20,11,'k');
            for(int i=0;i<10;i++)
            {
                int x=i%5*4-9,y=i/5*5-4;
                bool on=act!=0 || i<=2*f;
                Box(x,y,3,4,on?'r':'n');Box(x+1,y,1,3,on?'g':'b');if(on)Dot(x+1,y+1,'y');
            }
            if(act==0){Gleam(-10+4*f,-9-Hop);return;}
            if(act==1){
                int h=1+f*2;
                Box(-10,-6,20,h,'u');Box(-9,-5,18,h,'c');Box(-10,h-6,20,1,'g');
                for(int i=-8;i<10;i+=4)Dot(i,h-6,'y');
                return;
            }
            Stamp(-5,-2,"kkkkkkkkkk.","kffzzxxzfk.","kzwwwwwxzk.","kzwuucuwzk.","kzwwwwwxzk.","kzzxxzxzzk.","kkffffffkk.",".kkkkkkkk..");
            for(int i=0;i<4;i++)Dot(At(-1,0,1,0,-1,-2)+i%2,1-i-f,'w');
        }
        void Stars()
        {
            int[] xs=[-10,-6,-4,1,6,10],ys=[2,-2,-8,-4,-6,1];
            if(act==0)
            {
                Stamp(-10,-9,"......kkk",".....kgyk","....kuck.","...kuck..","..kuck...",".ktuck...",
                    "ktggctk..","kueyuck..","kucuctk..",".ktttk...","..kkk....");
                Music(-3+3*f,-2-f,'j');
            }
            if(act==1)
            {
                for(int i=0;i<6;i++){
                    if(i>0 && i<=f)Line(xs[i-1],ys[i-1],xs[i],ys[i],'s');
                    Gleam(xs[i],ys[i],i==f?'g':'a');
                }
            }
            int x=act==0?At(-3,0,4,6,9,11):xs[f],y=act==0?At(-4,-6,-9,-8,-6,-2):3;
            Stamp(x-3,y-3,"kkkkkkk","kyeegyk",".kgggk.","..kgk..","...k...");
            if(act>0){
                for(int i=-10;i<=9;i+=6){
                    Box(i+f%2,6,4,2,'k');Dot(i+1+f%2,5,'m');
                    Dot(i+f%2,8,'k');Dot(i+3+f%2,8,'k');
                }
                if(act==2)Music(x,ys[f],'p');
            }
        }
        void Arrow()
        {
            if(act==0)
            {
                Stamp(-11,-4,"kkkkkkkkkkkkkkkkkkkkkk","keccccccccccccccccecck","kuuuuuuuuuuuuuuuuuuuuk",
                    "keeeeeeeeeeeeeeeeeeeek","kcccccccccccccccccccck","ktcttttttttttttttttctk",".kkkkkkkkkkkkkkkkkkkk.");
                int h=At(0,1,2,5,7,4);
                Line(-9,-2,-h,-2-h,'w');Line(9,-2,h,-2-h/2,'w');
                Music(1,-2-f*2,'i');
                return;
            }
            if(act==1)
            {
                int x=At(-4,-8,-10,-3,1,1);
                for(int s=-1;s<=1;s+=2){
                    Line(-6,-2+s*9,0,-2+s*4,'t');Line(0,-2+s*4,1,-2,'c');
                    Line(-6,-2+s*9,x,-2,'a');Gleam(-6,-2+s*9,'i');
                }
                x=At(-4,-8,-10,-3,2,6);Line(x,-2,x+7,-2,'y');Music(x+7,-2,'p');
                return;
            }
            for(int i=0;i<3;i++)Music(-10+i*6,2-i*3+Hop,"isq"[i]);
            if(f>=3)Music(11,-4-f,'y');
            Gleam(-12+4*f,6,'a');
        }
    }
}
