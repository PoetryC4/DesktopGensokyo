using static Pose;

static class IncidentStars
{
    public static readonly IncidentSpec[] All=[
        new("lanterns","百灯迷途异变",[2,23,64,40,62,0],[
            new("谁在带路","露米娅收起黑暗，夜路却还在兜圈。莉格露让萤火虫停在路口，一盏纸灯笼竟领着它们往回飞。",Special,Look,Wave,Shock,"路口的萤火跟着一盏灯折了回去。"),
            new("同一条小路","斯塔感到同一只獾经过了七次。莉格露数了数它身后的萤火，每绕一圈就多出一排灯。",Think,Shock,Look,Wave,"每绕一圈，山道上就多亮起一排灯。"),
            new("穗子朝上","椛从山头望见最后一盏灯的穗子朝上。桑尼折开周围的光，满山的重影只剩这一盏。",Look,Flourish,Skill,Sun,"光影散开，露出一盏穗子朝上的灯笼。"),
            new("请往这边走","灵梦把倒挂的路引翻正，桑尼朝神社折出一线金光。那只獾终于走上了第二级石阶。",Special,Wave,Sun,Hum,"灯火排成两列，石阶一直通到神社。")
        ],Breeze),
        new("atlas","书页漂流异变",[7,3,60,9,58,1],[
            new("湖岸翘了起来","帕秋莉把地图翻到雾之湖。大妖精认出湖边的老树，伸手一碰，一座小岛连根浮出了书页。",Treasure,Shock,Look,Wave,"地图翘起一角，纸上的小岛浮了起来。"),
            new("换了名字的岛","鵺试着揭去正体不明的种子，岛名却四处乱跑。大妖精拽住树枝，连着扯出三座山。",Trick,Think,Skill,Shock,"地名换了位置，山峰接二连三飘上半空。"),
            new("罗盘朝着哪儿","蕾米看见每座岛最终都会撞上书脊。星举起宝塔照了照，罗盘的针正指着夹在书缝里的磁石。",Think,Look,Treasure,Flourish,"书缝漏出金光，罗盘针牢牢指着书脊。"),
            new("归还原处","魔理沙拔走磁石，星用宝塔的光把山河逐一送回页上。合起书时，借书条上又多了件东西。",Skill,Hum,Special,Wave,"山河落回纸上，书缝里滑出一张借条。")
        ],Think),
        new("banquet","夜宵行军异变",[19,66,84,26,69,18],[
            new("盘子空了","幽幽子伸筷去夹最后一串团子，芳香跟着香味追到桌沿。团子竟跳下盘子，排着队走了。",Treasure,Shock,Look,Stretch,"最后一串团子带着整盘点心溜下桌沿。"),
            new("越追越长","铃瑚沿途撒下新做的团子当诱饵，芳香挨串点名。新来的全都站到了队尾，步子比领队还齐。",Trick,Look,Wave,Shock,"三色团子跳过杯盏，行列又长了一截。"),
            new("跟着盘子走","帝在岔路两边各放一碟，队伍果然分了岔。布都这才认出领头的小碟，昨晚给它施过行船的法术。",Trick,Hum,Look,Flourish,"领头的白瓷碟升起一面小小的三角帆。"),
            new("夜航到此为止","妖梦一刀割断帆绳，布都将小碟靠回桌边。团子依次归盘，最后一串还在原地踏步。",Skill,Wave,Special,Hum,"帆落下了，盘里只剩一串团子还在踏步。")
        ],Hum),
        new("fortune","福气满溢异变",[22,49,56,43,38,41],[
            new("酒里有响声","萃香晃晃葫芦，倒出一枚五圆钱。勇仪拿酒盏接住，叮的一声，两只杯子都满了。",Treasure,Shock,Look,Hum,"葫芦里响了一声，两只酒盏都盛满了钱。"),
            new("好事都成双","一轮请云山伸手拦住钱雨，五指间反倒挤出了十只福铃。勇仪把酒盏一扣，桌上立刻多出一张桌子。",Skill,Stretch,Trick,Shock,"每接住一枚钱，就有两只福铃从云中落下。"),
            new("结打反了","诹访子让土里的钱全翻过面。雏顺着背面的红线转了三圈，发现用来送走厄运的绳结给系反了。",Flourish,Look,Special,Think,"钱币齐齐翻面，红线连向一个反扣的结。"),
            new("一人一份","早苗解开反扣，雏把多出来的运气卷进御守。山脚的签筒里只剩一种签，恰好够用的小吉。",Skill,Wave,Flourish,Treasure,"红绳收成一只御守，钱雨恰好停了。")
        ],Sun),
        new("orbit","三月同辉异变",[29,75,71,5,30,89],[
            new("月亮的回声","辉夜挑开竹帘，影狼对月长啸。啸声才落，池里便应了三声，竹梢上多出两弯月牙。",Look,Shock,Hum,Wave,"池水应了三声，竹梢上又升起两弯月牙。"),
            new("三次满月","猯藏把落叶变成乌云，遮住正中的月亮。影狼刚收回爪子，左右两轮月又一起圆了。",Trick,Breeze,Shiver,Shock,"云遮住一轮月，另外两轮却同时圆了。"),
            new("错扣的月环","美铃循着气流打出一掌，三道月影在池心叠成圆环。妹红借火一照，环上有三枚扣错的星钩。",Skill,Wave,Special,Look,"月影在水面重合，露出三枚错位的星钩。"),
            new("各回各的天","赫卡提亚把三枚星钩各归其位，妹红点亮竹径送走两轮客月。天上剩下一轮，水里只跟着一轮。",Flourish,Hum,Skill,Wave,"客月退去，天上的满月只留下一道倒影。")
        ],Shiver)
    ];
}

internal static partial class IncidentArt
{
    sealed partial class Tile
    {
        bool DrawStars(string key,bool clue)
        {
            switch(key)
            {
                case "lanterns":if(clue)StarsLantern(24,19+Wave(),true);else StarsRoad();break;
                case "atlas":if(clue)StarsCompass(24,20);else StarsBook();break;
                case "banquet":if(clue)StarsDango(24,23+Wave(),f);else StarsTable();break;
                case "fortune":if(clue)StarsBell(24,20+Wave(),false);else StarsCharm();break;
                case "orbit":if(clue)StarsRing(24,20);else StarsPool();break;
                default:return false;
            }
            return true;
        }

        // Silk ribs and a wind-blown tassel. Only the false guide hangs upside down.
        void StarsLantern(int x,int y,bool wrong)
        {
            int s=wrong?-1:1;
            void Row(int dx,int dy,int length,int c)=>Bar(x+dx,y+s*dy,length,c);
            for(int i=-7;i<=7;i++)
            {
                int half=Math.Abs(i) switch {7=>4,6=>5,5=>6,_=>7};
                Row(-half,i,2*half+1,Plum);
                Row(-half+1,i,2*half-1,Wine);
                Row(2-half,i,2*half-4,i%3==0?Ruby:Blush);
                if(Math.Abs(i)<6)Row(-half+2,i,2,Amber);
                if(Math.Abs(i)<5)Row(-3,i,7,i%3==0?Amber:Gold);
            }
            Row(-4,-8,9,Plum); Row(-3,-7,7,Gold);
            Row(-4,8,9,Plum); Row(-2,7,5,Amber);
            Row(-2,0,5,Cream);Row(-1,-1,3,Pearl);Row(-1,1,3,Pearl);
            Row(0,-2,1,Cream);Row(0,2,1,Cream);
            int swing=Wave()*2;
            Line(x,y+8*s,x+swing,y+12*s,Gold);
            for(int i=-1;i<=1;i++)Line(x+swing,y+11*s,x+swing+i+Wave(1),y+14*s,i==0?Gold:Ruby);
            Twinkle(x+9,y-4,Gold,1);Twinkle(x-10,y+5,Cream,4);
        }
        void StarsRoad()
        {
            // Stone steps recede beneath a double lintel.
            for(int i=0;i<7;i++){
                int w=12+i*4,y=51+3*i+i*i/6;
                Bar(72-w,y,2*w,Heather);Bar(73-w,y+1,2*w-2,Dusk);
                Bar(76-w,y,5+i,Lilac);Bar(70+w-i,y,3+i,Blue);
                P(69+(i%3)*5,y,Dusk);
            }
            foreach(int x in new[]{52,92}){
                Box(x-3,11,7,46,Plum);Box(x-2,11,5,43,Wine);
                Box(x-2,16,3,37,Ruby);Bar(x-3,49,7,Gold);
                Box(x-4,54,9,4,Night);Bar(x-4,54,9,Heather);
            }
            Box(41,20,63,4,Plum);Box(42,20,61,2,Ruby);
            for(int i=-38;i<=38;i++){
                int y=10-Math.Max(0,Math.Abs(i)-24)/3;
                Box(72+i,y,1,5,Plum);P(72+i,y,Heather);P(72+i,y+3,Ruby);P(72+i,y+4,Wine);
            }
            Box(67,12,11,11,Plum);Box(68,13,9,9,Gold);Box(69,14,7,7,Wine);
            Stamp(70,15,"..G..","..G..","GGGGG","..G..","GG.GG");
            for(int i=-1;i<=1;i+=2){
                int x=72+i*51;
                Box(x-1,26,3,39,Deep);Box(x,27,1,37,Teal);
                for(int j=0;j<4;j++)
                {
                    Line(x,30+j*8,x+i*10,24+j*8,Jade);
                    Line(x+i*4,27+j*8,x+i*6,20+j*8,Leaf);
                    Line(x+i*8,25+j*8,x+i*13,25+j*8,Leaf);
                }
                Line(x,65,x+3*i,66,Teal);Bar(x-6,66,13,Deep);
            }
            if(phase==1){
                for(int i=0;i<7;i++){
                    int k=(f+i*2)%8;
                    double a=i*2*Math.PI/7+f*.11;
                    int x=72+R(50*Math.Cos(a)),y=37+R(20*Math.Sin(a));
                    Oval(x,y,4,5,Wine);Oval(x,y,3,4,Ruby);Box(x-1,y-3,3,7,Amber);
                    Bar(x-2,y-5,5,Plum);Bar(x-2,y+5,5,Plum);P(x+Wave(k),y+7,Gold);
                }
            }
            if(phase==2)Focus(72,37,Gold);
            if(!End || f<4)StarsLantern(72+Wave(),37,true);
            else foreach(int x in new[]{52,92})StarsLantern(x,35,false);
            for(int i=0;i<12;i++)
            {
                int t=(f+i*3)&7,x=9+i*11+Wave(i)*3,y=25+(i*23)%43-t;
                if(End && f>3){x=72+(i%2==0?1:-1)*(16+i*2);y=44+3*i-t/2;}
                Twinkle(x,y,Lime,i);P(x,y,Gold);P(x,y+1,Lime);
            }
        }
        void StarsCompass(int x,int y)
        {
            Oval(x,y,11,11,Plum);Oval(x,y,10,10,Amber);
            Oval(x,y,9,9,Gold);Oval(x,y,8,8,Night);
            for(int i=0;i<8;i++)
            {
                double a=i*Math.PI/4;
                P(x+R(7*Math.Sin(a)),y-R(7*Math.Cos(a)),Cream);
            }
            ReadOnlySpan<int> turn=[-6,-4,-2,1,3,2,0,-3];
            int u=turn[f],v=R(Math.Sqrt(49-u*u));
            for(int k=-2;k<=2;k++){
                Line(x+k,y,x+u,y-v,k>=0?Ruby:Blush);
                Line(x+k,y,x-u,y+v,k>=0?Blue:Ice);
            }
            P(x,y,Gold);Twinkle(x-7,y-7,Pearl,1);Twinkle(x+9,y+7,Mint,5);
        }
        void StarsBook()
        {
            int fall=End?Math.Max(0,f-2):0;
            // The cover stays on the desk while the pages ripple upwards.
            for(int i=-40;i<=40;i++){
                int x=72+i,y=48+Math.Abs(i)/6+Math.Max(0,7-Math.Abs(i))/2;
                if(i>0)y+=Wave(i/8);
                Box(x,y,1,16,Plum);
                Box(x,y+12,1,3,i<0?Wine:Violet);
                Box(x,y+1,1,11,i<0?Amber:Bark);
                Box(x,y+1,1,8,i<0?Cream:Gold);
                P(x,y,Petal);P(x,y+10,Gold);
                if(i%9==0 && i>-36 && i<36)P(x,y+12,Gold);
                if(Math.Abs(i)>5 && i%7!=0)P(x,y+4,Wood);
            }
            Box(69,54,7,13,Wine);Box(70,54,4,12,Ruby);Bar(70,63,4,Gold);
            Bar(70,65,2,Ruby);Bar(73,65,2,Ruby);
            if(phase!=0)for(int i=0;i<13;i++){
                int x=22+i*8+Wave(i),y=15+(i*29)%35;
                Twinkle(x,y,i%2==0?Ice:Gold,i);
            }
            void Island(int x,int y,int w)
            {
                for(int i=-w;i<=w;i++)
                {
                    int h=(w-Math.Abs(i))/2;
                    int top=y-(Math.Abs(i)*2<w?2:1);
                    Box(x+i,top,1,h+4,Plum);
                    Box(x+i,top,1,h+2,i>0?Bark:Wood);
                    Box(x+i,top,1,3,Teal);
                    P(x+i,top,i<0?Lime:Leaf);
                    if((i+w)%5==0)P(x+i,top+4,Amber);
                }
                int high=w==14?12:9;
                for(int row=0;row<high;row++)
                {
                    int span=row*2/3;
                    Bar(x-span,y-high-3+row,2*span+1,Deep);
                    Bar(x-span+1,y-high-3+row,span,row<=3?Ice:Teal);
                    Bar(x,y-high-3+row,span,row<=2?Sky:Lake);
                }
                Bar(x-3,y-2,8,Sky);Bar(x-2,y-1,4,Ice);
                for(int i=0;i<9;i++)Box(x+i%2,y+i,1,2,(i+f)%4==0?Pearl:Sky);
                P(x+Wave(),y+11+f%4,Ice);
                int tree=x+w-4;
                Box(tree,y-7,1,6,Bark);Oval(tree,y-8,3,3,Deep);
                Oval(tree-1,y-9,2,2,Jade);Bar(tree-2,y-10,3,Lime);
            }
            if(phase!=0 && fall<4){
                Island(36-2*Wave(),26+Wave(1)+fall*5,11);
                Island(108+2*Wave(),24-Wave(1)+fall*4,11);
            }
            if(phase<2 || fall>0 && fall<=4){
                Island(72+Wave(1)*2,(phase==0?34:24)+Wave()+5*fall,14);
            }
            if(phase==2 || End && f<3){
                Focus(72,25,Ice);
                StarsCompass(72,25);
                Line(72,37,72,49,Gold);
                Stamp(68,42,"rrr...bbb","rrr...bbb","rrr...bbb","rrr...bbb",".rrfffff.","..fffff..");
            }
            if(End && f>=6){
                int x=74+(f-6)*5;
                Box(x,45,12,18,Bark);Box(x+1,46,10,16,Pearl);
                Bar(x+3,48,6,Ruby);for(int i=0;i<3;i++)Bar(x+2,52+i*2,8,Heather);
                Box(x+6,59,3,2,Blush);
            }
            for(int i=0;i<6;i++){
                int k=(f+i*5)&7,x=20+19*i+Wave(i)*2;
                int y=14+i%3*10+k*3;
                Bar(x,y,3,Gold);P(x-1,y+1,Cream);P(x+1,y+1,Pearl);
            }
        }

        void StarsDango(int x,int y,int tick)
        {
            int k=tick&3;
            int s=k==0?-1:k==2?1:0;
            Box(x,y-13,1,20,Bark);P(x,y-14,Amber);
            Line(x-2,y+4,x-3+s,y+8,Plum);Line(x+1,y+4,x+2-s,y+8,Plum);
            Bar(x-4+s,y+8,4,Amber);Bar(x+2-s,y+8-s,4,Amber);
            for(int i=0;i<3;i++)
            {
                int u=x+s*(2-i),v=y+1-6*(2-i);
                Oval(u,v,5,4,Plum);Oval(u,v,4,3,i==0?Rose:i==1?Amber:Jade);
                Oval(u-1,v-1,3,2,i==0?Pink:i==1?Cream:Lime);
                Bar(u-2,v-2,2,Pearl);
                if(i==1){P(u+2,v,Plum);P(u-1,v,Plum);}
            }
            Line(x-4,y-3,x-7,y-3+s*2,Amber);Line(x+4,y-3,x+7,y-3-s*2,Amber);
        }
        void StarsTable()
        {
            // A little blue-and-white dish carries the procession's sail.
            int lead=End?82-3*f:100;
            void Plate(int x,int y)
            {
                Bar(x-17,y,35,Blue);Bar(x-16,y+1,33,Pearl);
                Bar(x-14,y+2,29,Ice);Bar(x-12,y+3,25,Sky);
                Bar(x-9,y+4,19,Blue);Bar(x-6,y+5,13,Plum);
                for(int j=-10;j<=10;j+=5)Bar(x+j,y+2,2,Blue);
            }
            for(int i=-1;i<=1;i+=2)
            {
                int x=72+i*39;
                Box(x-3,54,7,16,Plum);Box(x-2,54,3,14,Wood);
                Box(x-5,64,11,2,Ruby);Box(x-5,67,11,3,Bark);
            }
            Box(19,47,106,10,Plum);Box(20,48,104,7,Bark);Box(21,48,102,3,Wood);
            Bar(21,48,102,Amber);Bar(23,54,98,Gold);
            for(int i=0;i<12;i++)Bar(24+i*8,52,4,Wine);
            if(!End || f<5){
                if(phase!=0){
                    int x=phase==2?72:lead,y=34+Wave(1)+(End?f*2:0);
                    Plate(x,y);
                    if(!End||f<3){
                        Box(x,y-23,2,23,Bark);Box(x,y-23,1,23,Gold);
                        for(int h=0;h<16;h++){
                            int w=h*3/4+1;
                            Bar(x+2,y-22+h,w,h==15?Wine:Ruby);
                            if(h>6 && h<12)Bar(x+2,y-22+h,w-1,Blush);
                        }
                        Bar(x-8,y-21,8,Amber);Bar(x-6,y-20,6,Cream);
                        Twinkle(x,y-23,Gold,2);
                    }
                    if(phase==2)Focus(x,y-12,Gold);
                }
                int count=phase==0?1:phase==2?2:3;
                for(int i=0;i<count;i++)
                {
                    int x=phase switch {0=>68+f*3,1=>18+i*22+f*3,2=>39+i*66+2*Wave(i),_=>28+i*19+f*3};
                    StarsDango(x,38+Jump[(f+3*i)&7]/3,f+3*i);
                }
                if(phase==0)Plate(42,41);
            }
            else{
                Plate(72,41);
                for(int i=-1;i<=1;i++)StarsDango(72+11*i,32+(i==0?Jump[f]/4:0),i==0?f:1);
            }
            for(int i=0;i<8;i++){
                int x=13+i*16+Wave(i),y=10+17*i%26+((f+3*i)&7);
                Twinkle(x,y,Gold,i);P(x,y,Cream);
            }
            for(int i=0;i<2;i++){
                int x=i==0?11:133;
                Box(x-5,31,11,13,Night);Box(x-4,31,9,10,Teal);
                Bar(x-4,31,9,Mint);Bar(x-4,33,9,Jade);
                Bar(x-2,36,5,Lake);Box(x-4,42,9,2,Gold);
                for(int j=0;j<4;j++)Bar(x+Wave(j),29-2*j,2,Mint);
            }
        }
        void StarsBell(int x,int y,bool tied)
        {
            Stamp(x-9,y-13,
                "...AA.........AA...","..ArrAA.....AArrA..",".ArBBBrAAAAArBBBrA.",".ArAAArrrFrrrAAArA.",
                "..A...AAFFFAA...A..","...AAA.AArrA.AAA...","......AArArAA......",".....ArA...ArA.....",
                ".....AA.....AA.....");
            Oval(x,y+3,9,9,Plum);Oval(x,y+3,8,8,Amber);
            Oval(x-1,y+2,7,7,Gold);Oval(x-3,y-1,2,2,Cream);
            if(tied){
                Box(x-6,y-2,13,15,Wine);Box(x-5,y-2,11,14,Ruby);Box(x-4,y,9,10,Cream);
                Stamp(x-3,y+2,"...A...","..AAA..","..A.A..",".A...A.","..AAA..","..A.A..","..AAA..");
                Bar(x-3,y-2,7,Gold);Bar(x-4,y+11,9,Gold);
            }
            else
            {
                Box(x-8,y+3,17,2,Bark);Bar(x-8,y+2,17,Cream);
                Oval(x,y+7,2,2,Plum);Line(x,y+8,x+Wave(),y+10,Plum);
            }
            Twinkle(x-6,y-1,Ice,2);Twinkle(x+10,y-9,Gold,5);
        }
        void StarsCharm()
        {
            // A drinking gourd flanked by two shallow lacquer cups.
            int x=72+Wave(),y=29+Wave(1);
            if(phase<2)
            {
                Oval(x,y+7,13,11,Plum);Oval(x,y+7,12,10,Bark);
                Oval(x-1,y+6,10,9,Wood);Oval(x-3,y+4,7,7,Amber);
                Oval(x,y-6,9,8,Bark);Oval(x-1,y-7,7,6,Amber);
                Box(x-4,y-18,9,7,Bark);Box(x-3,y-17,5,6,Wood);
                Box(x-5,y-20,11,3,Plum);Bar(x-4,y-19,9,Gold);
                Oval(x-4,y-9,2,1,Cream);Oval(x-6,y+4,2,2,Cream);
                Box(x-7,y-1,15,3,Wine);Bar(x-7,y,15,Blush);
                Line(x+6,y,x+13,y-3,Ruby);Line(x+13,y-3,x+10,y+9,Ruby);
                Box(x+9,y+8,4,4,Ruby);Box(x+10,y+8,1,4,Blush);
            }
            void Coin(int u,int v,int tick)
            {
                int w=(tick&3) switch{0=>2,1=>4,2=>5,_=>4};
                Oval(u,v,w,5,Bark);Oval(u,v,w-1,4,Amber);
                Oval(u-1,v-1,Math.Max(1,w-2),3,Gold);
                if(w>=4){Box(u-1,v-1,3,3,Bark);Bar(u-1,v+2,3,Cream);}
                Bar(u-1,v-3,2,Cream);
            }
            foreach(int side in new[]{-1,1})
            {
                int cup=72+side*30;
                for(int i=0;i<8;i++){
                    int w=16-i*3/2;
                    Bar(cup-w,43+i,2*w+1,Plum);
                    Bar(cup-w+1,43+i,2*w-1,i==0?Gold:i>5?Wine:Ruby);
                }
                Box(cup-5,51,11,3,Bark);Bar(cup-7,53,15,Amber);
                for(int j=0;j<3;j++)Coin(cup+6*j-6,41-j%2*3,j+1);
            }
            if(phase>=2){
                int knotX=72+Wave()*2;
                for(int i=-1;i<=1;i+=2){
                    Line(knotX,16,72+i*20,10,Ruby);
                    Line(72+i*20,10,72+i*36,33,Ruby);
                    Line(knotX,17,72+i*20,11,Blush);
                    Line(72+i*20,11,72+i*36,34,Blush);
                }
                if(phase==2)Focus(72,27,Gold);
                StarsBell(knotX,27+Wave(2),End && f>3);
            }
            if(phase==1)
            {
                Cloud(34+Wave()*2,14,Violet,Lilac,Cream);
                Cloud(110+Wave(3)*2,14,Violet,Lilac,Cream);
            }
            int count=phase==0?2:phase==1?12:phase==2?6:Math.Max(0,8-2*f);
            for(int i=0;i<count;i++){
                int k=(f+3*i)&7;
                int u=72+(i%2==0?1:-1)*(18+12*(i/2%3)+Wave(i)*3);
                int v=phase==1?16+3*k+i/6*9:8+4*k+i/6*10;
                if(phase==1 && i%3==0){
                    Stamp(u-4,v-4,".AA...AA.",".rrrArrr.","...rrr...",".KFFFFFK.","KFEEFFHHK","KHHHHHHHK","KFFFFFFHK",".KHHKHHK.","..KKKKK..");
                }else Coin(u,v,k);
            }
            for(int i=0;i<7;i++){
                int k=(i*5+f)&7;
                P(14+i*19,49+2*k,Cream);Twinkle(14+i*19,48+2*k,Gold,i);
            }
        }

        void StarsRing(int x,int y)
        {
            for(int i=0;i<3;i++)
            {
                int c=i==0?Blush:i==1?Sky:Gold;
                int u=x+(i-1)*6+Wave(i*2),v=y+(i==1?4:-2);
                for(int k=0;k<40;k++){
                    double a=k*Math.PI/20;
                    int px=u+R(Math.Cos(a)*7),py=v+R(Math.Sin(a)*7);
                    P(px,py+1,Dusk);P(px,py,k is 22 or 23 or 24?Pearl:c);
                }
                Twinkle(u,v-7,c,i*3);
            }
        }
        void StarsPool()
        {
            // Moonlit bamboo stalks are fixed, only the pointed leaves shift.
            foreach(int side in new[]{-1,1})
            {
                for(int i=0;i<3;i++){
                    int x=72+side*(49+i*7),y=6+(i*13%28);
                    Box(x-2,y,5,69-y,Deep);Box(x-1,y+1,3,67-y,Teal);
                    Box(x-side,y+1,1,67-y,Jade);
                    for(int j=y+7;j<66;j+=13)
                    {
                        Bar(x-2,j,5,Deep);Bar(x-2,j-1,5,Leaf);
                        int a=x-side*(9+Wave(i)),b=j-8;
                        Line(x,j,a,b,Teal);
                        Line(a,b,a-side*6,b+1,Leaf);Line(a+side,b+1,a-side*4,b+2,Jade);
                        Line(a+side*4,b+4,a-side,b+9,Jade);Line(a+side*3,b+4,a-side,b+8,Leaf);
                    }
                }
            }
            int offset=End?Math.Max(0,f-2):0;
            for(int j=-1;j<=1;j++){
                int x=72+j*(23+offset*3);
                int y=j==0?19:27+Wave(j+1)*2-offset*3;
                int c=j==0?Gold:j<0?Blush:Sky;
                if(j==0)Moon(x,y,12,false);
                else if(phase==0){
                    // An open crescent with no opaque disk behind it.
                    for(int h=-8;h<=8;h++)
                    {
                        int span=R(Math.Sqrt(64-h*h));
                        int cut=R(Math.Sqrt(Math.Max(0,49-(h+2)*(h+2))));
                        for(int d=-span;d<=span;d++)
                            if(d-3< -cut || d-3>cut)P(x+d,y+h,d==-span?c:Ice);
                    }
                }
                else if(offset<5)
                {
                    int r=10-offset*2;
                    Oval(x,y,r,r,j<0?Wine:Blue);
                    Oval(x,y,r-1,r-1,c);
                    Oval(x-r/4,y-r/4,Math.Max(1,r-3),Math.Max(1,r-3),j<0?Petal:Ice);
                    Twinkle(x-3,y-5,Pearl,j+3);
                }
                if(j!=0 && offset>=5)continue;
                for(int h=0;h<6;h++)
                {
                    int w=9-h;
                    Bar(x-w+Wave(h)*2,55+h*3,2*w,c);
                    Bar(x-w+Wave(h)*2+3,55+h*3,h+1,Ice);
                }
            }
            if(phase==1)Cloud(72+Wave()*2,22,Night,Dusk,Heather);
            if(phase==2){
                Focus(72,36,Petal);
                StarsRing(72,36);
            }
            if(End){
                for(int i=0;i<3;i++)
                {
                    int x=47+i*26;
                    if(f<5)Line(x,34,x+(i-1)*8,42+f*4,Gold);
                    for(int n=0;n<3;n++)Twinkle(x+Wave(i)*3+n*3,58+n*4,Amber,i+2*n);
                }
            }
            for(int i=0;i<9;i++){
                int x=16+i*13,y=46+(i*3+f)%8*4;
                Bar(x+Wave(i)*2,y,7,Teal);P(x+Wave(i)*2+2,y,Mint);
                Twinkle(x,12+(i*19)%28,Ice,i);
            }
        }
    }
}
