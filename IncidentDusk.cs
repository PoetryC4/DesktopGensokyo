using static Pose;

internal static class IncidentDusk
{
    public static readonly IncidentSpec[] All=[
        new("almanac","同日四季异变",[52,32,37,36,14,11],[
            new("一天开了两次花","阿空点亮小太阳，幽香的向日葵竟在早饭前结了籽。翻开日历，昨天那一页还烫着。",Sun,Shock,Treasure,Look,"日历只翻了一页，向日葵已经结了两回籽。"),
            new("收成赶在播种前","穰子刚挖出红薯，坑里就落了雪。幽香按花盘转过的方向排出四张日历，日期却全一样。",Treasure,Shiver,Think,Wave,"同一张日历下面落满了花瓣、红叶和雪。"),
            new("四页共用一个孔","静叶用枫叶拓下装订孔，莉莉白沿着孔吹进一阵春风。四张纸同时鼓起来，果然钉在了一起。",Skill,Look,Breeze,Shock,"四季的日历叠在一起，共用一枚装订钉。"),
            new("明天只来一次","蕾蒂冻脆了卡住的钉脚，莉莉白把四季按顺序穿回去。第二天早上，花田里只开了一朵花。",Snow,Hum,Skill,Sun,"日历重新一页页翻动，花田里只开了一朵花。")],Sun),
        new("stairs","第七阶异变",[21,67,46,17,48,74],[
            new("抄近路绕了远","紫在山门前开了条近路，青娥穿墙上去做记号。两人走到第七阶，脚下又是刚才那朵墨花。",Trick,Look,Skill,Shock,"上山的第七级石阶和山脚沾着同一滴墨。"),
            new("井底在楼上","琪斯美坐进桶里，沿阶缝慢慢放绳。青娥往石板下凿了个洞，桶却从头顶垂了下来。",Look,Shock,Special,Look,"绳子从石阶下放出去，桶却从头顶垂了下来。"),
            new("两声一样的脚步","莉莉卡给每阶配了个音。帕露西循着重音找到两块路牌，一块是真的，一块是水里的倒影。",Hum,Flourish,Think,Look,"第七声脚步响了两遍，两块路牌指向彼此。"),
            new("请往影子背面走","赤蛮奇让脑袋绕到路牌后面读字，帕露西拨乱水面抹去反向的箭头。第八阶终于露了出来。",Trick,Wave,Skill,Hum,"反向箭头随涟漪散去，第八级石阶通往山门。")],Think),
        new("aurora","极光冰封异变",[88,4,27,28,83,87],[
            new("捏住极光的一角","纯狐从夜色里提取出一线纯净的绿。琪露诺想把它冻成书签，手一松，整道极光都停住了。",Flourish,Think,Snow,Shock,"一道绿光凝在半空，尖端垂下了冰凌。"),
            new("一声响遍半边天","铃仙朝冰面送出一列短波，琪露诺贴上耳朵数回音。第一声还没落下，冰纹已铺到天边。",Skill,Look,Think,Shiver,"极光冻成一整面冰帘，波纹传到了天边。"),
            new("冰里有一粒火","永琳对着光配好显色药，清兰拿杵轻敲薄处。裂纹在一枚菱形冰晶边停下，里面亮着红点。",Treasure,Wave,Skill,Look,"菱形冰晶中藏着一道没冻住的红光。"),
            new("让夜空多一点红","克劳恩皮丝用火把隔空引出红点，清兰照着裂纹敲出最后一下。极光抖掉冰碴，重新流起来。",Special,Hum,Flourish,Wave,"一星火光跃出冰晶，融化的极光流过夜空。")],Shiver),
        new("hush","百音失窃异变",[24,63,65,16,70,77],[
            new("尾音不见了","米斯蒂娅唱完一曲，最后一个音迟迟没落地。露娜撤掉消音的魔法，空鸟笼里却响了一声。",Hum,Look,Wave,Shock,"夜曲少了最后一个音，空鸟笼里传来一声轻响。"),
            new("把山谷喊空了","响子朝山那头喊了一声，露娜拦下旁边的杂音。回声一串串飞进笼子，连风声都跟了进去。",Special,Shock,Skill,Look,"回声全挤进了鸟笼，山里只剩树叶在动。"),
            new("一把不会响的锁","梅露兰绕着笼子吹了三个音。神子从笼里上百种声音之间，听出锁孔正好空着一拍。",Flourish,Look,Think,Wave,"锁孔像一枚休止符，响声越多，锁扣越紧。"),
            new("大家一起停一拍","八桥按住琴弦，神子抬手示意全场停一拍。笼门咔哒弹开，飞出来的第一个音正好接上夜曲。",Skill,Hum,Wave,Hum,"笼门悄悄弹开，走失的尾音追上了夜曲。")],Hum),
        new("tilt","天地倒悬异变",[78,79,45,54,81,42],[
            new("雨滴往屋檐上掉","正邪想把雨倒回云里。针妙丸撑开小碗接水，碗却一路往上飘，咚地撞在山顶小社的屋檐下。",Trick,Look,Treasure,Shock,"檐下的雨滴一颗接一颗，倒着飞回了屋顶。"),
            new("屋瓦朝下的山","天子压下一块要石，山顶反倒翻了个面。针妙丸拿缝衣针一试，针尖竟直直指向头顶。",Special,Shock,Skill,Look,"山顶翻了个面，屋瓦朝下，石头却往天上落。"),
            new("找一找丢掉的下方","娜兹玲的探宝棒在半空打起转来。堇子用念力稳住罗盘，才看清配重跑到了指针上面。",Treasure,Look,Special,Think,"失衡的罗盘转个不停，配重躲到了指针上方。"),
            new("钉住真正的地面","神奈子在山脚立起御柱，堇子隔空把配重送回原位。小社稳稳落地，积了一天的雨哗地浇下来。",Skill,Rain,Trick,Shock,"小社回到山顶，半空攒了一整天的雨同时落下。")],Breeze)
    ];
}

internal static partial class IncidentArt
{
    sealed partial class Tile
    {
        bool DrawDusk(string key,bool clue)
        {
            switch(key)
            {
                case "almanac":if(clue)DuskPage(24,20+Wave(),f/2);else DuskCalendar();break;
                case "stairs":if(clue)DuskSign(24,20+Wave(),true);else DuskSteps();break;
                case "aurora":if(clue)DuskShard(24,20+Wave());else DuskLights();break;
                case "hush":if(clue)DuskLock(24,20+Wave());else DuskCage();break;
                case "tilt":if(clue)DuskDial(24,20+Wave(),f);else DuskGravity();break;
                default:return false;
            }
            return true;
        }

        void DuskPage(int x,int y,int season)
        {
            int cover=season switch{0=>Rose,1=>Jade,2=>Amber,_=>Blue};
            int trim=season switch{0=>Wine,1=>Deep,2=>Bark,_=>Dusk};
            Box(x-10,y-9,21,20,Plum);Box(x-9,y-8,19,17,Pearl);
            Bar(x-9,y+9,18,Lilac);Bar(x-9,y+8,18,Cream);
            Box(x-9,y-8,19,4,cover);Bar(x-9,y-5,19,trim);
            foreach(int h in new[]{-5,5})
            {
                Box(x+h-1,y-11,3,6,Plum);
                Box(x+h,y-10,1,4,Gold);P(x+h,y-10,Cream);
            }
            Bar(x-7,y-3,7,Lilac);Bar(x-7,y+6,7,Lilac);
            Stamp(x-6,y-2,".AAA.","AA.AA","...AA","..AA.",".AA..","AA...","AAAAA");
            int u=x+4,v=y+2;
            switch(season)
            {
                case 0:
                    Stamp(u-4,v-4,"...B.B...",".ABCDCBA.",".BCDDDCB.","ABDCFDCBA",
                        ".ABFFFBA.",".BCDFDCB.",".BCBABCB.","..A...A..");break;
                case 1:
                    Oval(u,v,4,4,Amber);Oval(u,v,3,3,Gold);Oval(u-1,v-1,1,1,Cream);break;
                case 2:
                    Stamp(u-4,v-4,"....A....",".A.ArA.A.",".rAFrFAr.","ArFrrFrrA",
                        ".AHFrrHA.","..AHrHA..","..A.A.A..","....A....");break;
                default:Flurry(u,v,false,true);Bar(u-4,v,9,Sky);Box(u,v-4,1,9,Sky);
                    for(int s=-1;s<=1;s+=2)for(int a=-1;a<=1;a+=2)Line(u+s,v+a,u+s*3,v+a*3,Blue);
                    P(u,v,Pearl);break;
            }
            Stamp(x+6,y+6,"...KK","..KCK",".KCDK","KCDK.","KKK..");
        }

        void DuskCalendar()
        {
            // The four calendars are threaded onto a single red cord.
            int gap=phase switch{0=>3,1=>26,2=>23,_=>Math.Max(1,22-f*5)};
            int axis=72-gap*3/2;
            Line(12,11,72,14,Bark);Line(72,14,131,11,Bark);
            Line(12,10,72,13,Gold);Line(72,13,131,10,Gold);
            for(int s=0;s<4;s++)
            {
                int x=axis+s*gap,y=24+Wave(s*2);
                int k=End?3-s:phase==0?(s+2)%4:s;
                DuskPage(x,y,k);
                if(phase==2 && s==1)Focus(x,y,Jade);
            }
            for(int j=0;j<4;j++)
            {
                int u=13+j*38,h=41+Wave(j)*2;
                if(!Active && j>0 && j<3)continue;
                for(int i=0;i<3;i++)
                {
                    int x=u+3*i,y=h+5*(i%2);
                    Line(x,y,x-2,62,Jade);Line(x-1,y+12,x+4,y+6,Leaf);
                    if(End && f>3 || j==0)Bud(x,y,false);
                    else if(j==1 || !Active)
                    {
                        Oval(x,y,5,5,Amber);Oval(x,y,4,4,Gold);Oval(x,y,2,2,Bark);
                    }
                    else if(j==2)DuskLeaf(x,y);
                    else Bud(x,y,true);
                    Bar(x-3,62+Wave(i),6,Teal);
                }
            }
            for(int j=0;j<16;j++)
            {
                int x=8+j*17%127+Wave(j)*2,y=36+j*11%15+((f+j)&7)*3;
                if(j%4==2)DuskLeaf(x,y);
                else Flurry(x,y,j%4==0 || End,true);
            }
            for(int s=-1;s<=1;s+=2)
            {
                int x=72+s*59;
                Stamp(x-4,8,".AA...AA.","ArBA.ABrA","ArrAFArrA","AABFGFBAA",".AAFFFAA.","..AA.AA..","..A...A..");
                Line(x-1,13,x-2+Wave(),21,Wine);Line(x+1,13,x+3+Wave(),20,Ruby);
            }
        }

        void DuskLeaf(int x,int y)
        {
            Stamp(x-3,y-3,"...r...","Ar.r.rA",".FHrHF.",".AHHHA.","..ArA..","...A...");
        }

        void DuskSign(int x,int y,bool mirror)
        {
            Box(x-1,y-3,3,14,Plum);Box(x,y-3,1,13,Wood);
            void Arrow(int mid,int side)
            {
                Box(x-9,mid-3,17,7,Plum);Box(x-8,mid-2,15,5,Amber);
                for(int i=0;i<4;i++)Box(x+side*(8+i),mid-3+i,1,7-2*i,i==3?Plum:Amber);
                Bar(x-6,mid-2,12,Cream);Bar(x-6,mid+2,12,Wood);
                Line(x-side*5,mid,x+side*4,mid,Plum);
                Line(x+side*2,mid-1,x+side*4,mid,Plum);
                Line(x+side*2,mid+1,x+side*4,mid,Plum);
            }
            Arrow(y-5,1);
            if(mirror)Arrow(y+2,-1);
            Line(x+7,y-3,x+8+Wave(),y+6,Ruby);
            Box(x+7+Wave(),y+6,3,4,Blush);Bar(x+7+Wave(),y+7,3,Gold);
        }

        void DuskSteps()
        {
            bool escaped=End && f>3;
            void Stairs(int x,int y,int dir,int count,int color)
            {
                for(int n=0;n<count;n++)
                {
                    int u=x+n*dir*5,v=y+4*n;
                    Box(u-8,v,17,5,Night);
                    Box(u-7,v+2,15,2,Violet);Bar(u-7,v+1,15,color);
                    Bar(u-6,v+1,7,Lilac);
                    if((f+count-1-n)%8==0)Bar(u-5,v+1,4,Gold);
                    if(n%2==0)
                    {
                        Box(u-8*dir-1,v-5,3,6,Bark);Bar(u-8*dir-1,v-5,3,Ruby);
                        P(u-8*dir,v-6,Cream);
                    }
                }
            }
            Cloud(32+Wave(),50,Dusk,Heather,Lilac);
            Cloud(105+Wave(2),57,Violet,Blue,Lilac);
            int gx=escaped?72:34;
            for(int s=-1;s<=1;s+=2)
            {
                int x=gx+s*11;
                Box(x-2,12,5,20,Plum);Box(x-1,12,3,16,Ruby);
                Box(x-1,12,1,16,Blush);Box(x-3,29,7,3,Dusk);
                Line(gx,22,x,18,Gold);Box(x-2,20,2,4,Cream);
                Line(gx+s*15,11,gx+s*20,9,Night);Line(gx+s*15,12,gx+s*19,11,Ruby);
            }
            Box(gx-17,10,35,5,Plum);Box(gx-17,12,35,2,Ruby);
            Box(gx-15,17,31,2,Ruby);Box(gx-2,13,5,7,Bark);Box(gx-1,14,3,5,Gold);
            Box(gx-14,31,29,4,Violet);Bar(gx-14,31,29,Lilac);
            if(escaped)
            {
                Stairs(72,34,1,8,Ice);DuskSign(46,31,false);
            }
            else
            {
                Stairs(40,33,1,7,Ice);
                Stairs(102,33,-1,7,Sky);
                if(Active)
                {
                    Stairs(111,18,-1,5,Lilac);
                    Stairs(110,17,1,4,Ice);
                    Stairs(105,49,-1,6,Heather);
                }
                int sy=25+Wave();
                DuskSign(72,sy,true);
                if(phase==2)Focus(72,sy,Gold);
            }
            for(int i=0;i<9;i++)
            {
                int x=18+13*i;
                Bar(x,67+i%3*3,9,Teal);
                Bar(x+2+Wave(i),67+i%3*3,5,Sky);
                Twinkle(x+1,11+11*i%31,Gold,i);
            }
            Ripple(70,67,4);
        }

        void DuskShard(int x,int y)
        {
            for(int dy=-11;dy<=11;dy++)
            {
                int w=(11-Math.Abs(dy))*2/3;
                Bar(x-w,y+dy,2*w+1,Dusk);
                Bar(x-w+1,y+dy,2*w-1,Blue);
                if(w>=2)Bar(x-w+1,y+dy,w,Ice);
                if(w>=3)Bar(x,y+dy,w-1,Sky);
                if(w>=4)P(x+w-2,y+dy,Mint);
            }
            Line(x-6,y,x,y+3,Pearl);Line(x,y+3,x+6,y,Pearl);
            Oval(x,y,2,3,Rose);Oval(x,y+1,1,2,Blush);
            P(x,y+Wave(),Cream);
            Twinkle(x+9,y+3,Cream,3);Twinkle(x-8,y-5,Ice,1);
        }

        void DuskLights()
        {
            // Curtain pleats reach their frozen lengths, then release from the center out.
            for(int x=9;x<135;x++)
            {
                int fold=(x+5)/7;
                int y=18+Sway[fold%8]*4+Sway[(x/3+1)%8]+(Active?0:Wave(x/11));
                int length=14+(7-Math.Abs((x+2)%14-7))*2;
                int thaw=End?Math.Max(0,f*13-Math.Abs(x-72)):0;
                int depth=phase==0?6+(x+5)%11:Math.Max(8,length-thaw);
                int side=End && f>3?Blush:Blue;
                Box(x,y-depth/4,1,depth,x%3==0?side:Dusk);
                Box(x,y-depth/4+1,1,Math.Max(1,depth/5),fold%2==0?Blue:Violet);
                int beam=(x+2*f)%16;
                Box(x,y,1,depth/2,beam==2?Ice:beam<5?Mint:fold%2==1?Teal:Lake);
                P(x,y+depth/2-1,beam<8?Ice:Sky);
                Box(x,y+depth/2,1,3,Sky);
                P(x,y+depth/2+2,x%2==1?Mint:Ice);
                if(End && f>=3)
                {
                    P(x,y+depth/2+3,Rose);
                    P(x,y+depth/2+4,Blush);
                }
                if(Active && x%9==0)
                {
                    int tip=y+depth*3/4-2;
                    Box(x-1,tip,3,5,Sky);Box(x,tip,1,8,Ice);
                    if(f%3==x%3)P(x,tip+9,Pearl);
                }
            }
            int cy=28+Wave();
            if(!End || f<=3)DuskShard(72,cy);
            if(phase==2)Focus(72,cy,Cream);
            if(End)
                for(int i=0;i<14;i++)
                    Twinkle(72+((i*17)%13-6)*f,27+i%4*f,Amber,i);
            for(int i=0;i<100;i++)
            {
                int x=22+i,h=9-Math.Abs(i%17-8)+Math.Abs(i-50)/4;
                Box(x,68-h,1,h,Night);Box(x,68-h,1,h/2,Dusk);
                P(x,68-h,Ice);
            }
            for(int i=0;i<9;i++)
            {
                int u=12+15*i,y=6+19*i%39;
                Twinkle(u,y,Ice,i);
                Bar(25+10*i,69+i%3*2,11,Teal);Bar(28+10*i+Wave(i),69+i%3*2,4,Mint);
                Flurry(14+14*i+Wave(i),38+((i+f)&7)*4,false,i%3==1);
            }
        }

        void DuskLock(int x,int y)
        {
            Oval(x,y-5,6,6,Plum);Oval(x,y-5,5,5,Gold);Oval(x,y-5,3,3,Dusk);
            Box(x-9,y-3,19,13,Plum);
            Box(x-8,y-2,17,11,Wine);
            Box(x-7,y-2,14,9,Ruby);
            Bar(x-7,y-2,15,Gold);Bar(x-7,y+7,15,Amber);
            for(int side=-1;side<=1;side+=2)P(x+6*side,y+2,Gold);
            Stamp(x-3,y-1,".GGGGG.","..GGG..","...GG..","..G....",".GGG...","..GGG..","....GG.","..GGG..");
            Twinkle(x-9,y,Cream,0);Twinkle(x+7,y-3,Blush,5);
        }

        void DuskNote(int x,int y,int c)
        {
            Oval(x,y,3,2,Night);Oval(x,y-1,3,2,c);P(x-1,y-2,Pearl);
            Box(x+2,y-8,2,8,c);
            Bar(x+2,y-8,5,c);Bar(x+4,y-7,4,c);Box(x+6,y-7,2,3,c);
        }

        void DuskCage()
        {
            int cx=72+Wave();
            int brass=End && f>=3?Cream:Gold;
            Oval(cx,7,4,4,Plum);Oval(cx,7,3,3,Amber);Oval(cx,7,2,2,Dusk);
            for(int x=-24;x<=24;x++)
            {
                int top=12+x*x/42;
                Box(cx+x,top,1,26-top+1,Bark);
                Box(cx+x,top,1,2,brass);
                if((x+24)%6==0)
                {
                    Box(cx+x,top+2,1,26-top,Wood);
                    Box(cx+x,28,1,24,Amber);
                }
            }
            for(int y=25;y<=52;y+=26)
            {
                Box(cx-26,y,53,4,Plum);
                Bar(cx-25,y+1,51,brass);Bar(cx-25,y+2,51,Wood);
            }
            for(int s=-1;s<=1;s+=2)
            {
                int x=cx+28*s;
                Stamp(x-5,21,"....F.....","...FFF....","..HFGFH...","..AHFHA...","..AAFAA...","...AFA....","....A.....");
                Line(x,28,x+s*8,33,Wood);Line(x+s*8,33,x+s*17,28,Gold);
                Line(x+s*17,28,x+s*20,23,Amber);
                P(x+s*20,22,Pearl);
                if(phase==0)DuskNote(x+s*17,43+Wave(s),Lilac);
            }
            for(int i=0;i<6;i++)
            {
                int x=16+20*i,y=65+5*Wave(i+1);
                Line(x,y,x+9,y+3,Violet);
                Twinkle(x+6,y+1,Cream,i);
                int u=15+22*i;
                Twinkle(u,13+5*(i%3),Amber,i+2);
            }
            int[] notes=[Pink,Sky,Gold,Mint,Blush,Lilac];
            int distance=End?Math.Max(0,f-1):0;
            for(int i=0;i<(phase==0?1:6);i++)
            {
                int s=i%2==0?1:-1;
                int x=cx+s*(14+2*(i/2)+distance*7)+Wave(i);
                int y=34+i/2*7+Wave(i+2)-(i%3+1)*distance;
                DuskNote(x,y,notes[i]);
            }
            if(distance==0)
            {
                DuskLock(cx,32);
                if(phase==2)Focus(cx,33,Ice);
            }
            else
            {
                Box(cx-9,28,19,23,Night);
                Box(cx-10,27,2,25,Gold);Box(cx+9,27,2,25,Gold);
                if(distance>=3)DuskNote(cx,47-distance*5,Gold);
            }
        }

        void DuskDial(int x,int y,int turn)
        {
            int[] px=[0,5,7,5,0,-5,-7,-5],py=[-7,-5,0,5,7,5,0,-5];
            Oval(x,y,11,11,Plum);Oval(x,y,10,10,Amber);
            Oval(x,y,9,9,Cream);Oval(x,y,8,8,Night);
            for(int i=0;i<8;i++)P(x+px[i],y+py[i],Gold);
            int dx=px[turn],dy=py[turn];
            for(int i=-1;i<=1;i++)
            {
                int u=x-dy*i/4,v=y+dx*i/4;
                Line(u,v,x+dx,y+dy,Blush);
                Line(u,v,x-dx,y-dy,Ice);
            }
            Oval(x-dx,y-dy,2,2,Amber);Oval(x-dx,y-dy,1,1,Gold);
            Oval(x,y,1,1,Gold);P(x,y,Pearl);
            Twinkle(x+8,y-8,Cream,1);
        }

        void DuskGravity()
        {
            int direction=phase==0 || End && f>3?1:-1;
            int x=72;
            int y=direction==1?41+Wave():15+Wave();
            void Row(int u,int v,int w,int h,int c)
            {
                for(int j=0;j<h;j++)Bar(x+u,y+(v+j)*direction,w,c);
            }
            void Temple()
            {
                for(int i=0;i<=12;i++)
                {
                    int w=4+i*2;
                    Row(-w,-33+i,2*w+1,1,Night);
                    Row(-w+1,-33+i,2*w-1,1,i%4==1?Teal:Deep);
                    for(int j=-w+2;j<w;j+=6)Row(j,-33+i,1,1,Lake);
                }
                Row(-30,-22,61,2,Night);Row(-28,-20,57,2,Ruby);Row(-27,-20,55,1,Blush);
                Row(-4,-34,9,2,Gold);Row(-2,-36,5,2,Bark);
                for(int s=-1;s<=1;s+=2)
                    for(int n=0;n<6;n++)
                    {
                        Row((27+n)*s,-22-n/2,1,2,Lake);
                        Row((27+n)*s,-20-n/2,1,1,Gold);
                    }
                Row(-21,-18,43,17,Plum);Row(-18,-18,37,16,Bark);
                Row(-8,-17,17,15,Wood);
                for(int side=-1;side<=1;side+=2)
                {
                    Row(15*side-2,-17,5,17,Ruby);Row(15*side-2,-17,2,17,Blush);
                    Row(5*side-2,-15,5,7,Cream);
                    Row(5*side,-15,1,7,Wood);
                    Row(5*side-2,-12,5,1,Wood);
                    Row(24*side-2,-19,5,4,Amber);Row(24*side-1,-18,3,2,Cream);
                    Row(23*side-1,-14,3,1,Ruby);
                    Row(23*side+Wave(),-13,1,3,Gold);
                    for(int n=0;n<16;n++)
                    {
                        int v=-15-n*n/75;
                        Row(n*side,v,1,1,Gold);
                        if(n is 3 or 10)
                        {
                            Row(n*side,v+1,2,3,Pearl);
                            Row((n+1)*side,v+4,2,2,Ice);
                        }
                    }
                }
                Row(-22,-4,45,1,Ruby);Row(-25,-1,51,2,Amber);
                for(int i=0;i<8;i++)
                {
                    int w=22-i*2;
                    Row(-w,i+1,w*2+1,1,i%3==1?Violet:Dusk);
                    if(i<4)Row(-w,i+1,4,1,Teal);
                }
            }
            Cloud(25+Wave()*2,31,Dusk,Heather,Petal);Cloud(112+Wave(3)*2,23,Blue,Sky,Ice);
            if(End && f is 3 or 4)
            {
                y=31;
                int w=f==3?19:12;
                Row(-w,-3,w*2+1,7,Plum);Row(-w,-2,w*2+1,2,Amber);
                Row(-w,1,w*2+1,2,Lake);
            }
            else Temple();
            if(phase==2 || End && f<4)
            {
                var turn=End?f*2:(4+Wave())&7;
                DuskDial(72,29,turn);
                if(!End)Focus(72,29,Gold);
            }
            if(direction<0)
            {
                for(int i=0;i<6;i++)
                {
                    int u=21+(i%3)*13+i/3*74;
                    int v=52-5*((f+i*3)&7);
                    Stamp(u-3,v-3,"..KKK..",".KVVVK.","KVViVVK","KoooooK",".KKKKK.");
                    Box(u,v+3,1,4,Violet);
                }
            }
            for(int i=0;i<28;i++)
            {
                int u=6+i*37%131,v=6+(i*43+7*(End && f>3?f:7-f))%56;
                if(Math.Abs(u-72)<=29 && v<51)continue;
                Box(u,v,1,4,Sky);P(u,v+(End && f>3?3:0),Ice);
            }
            for(int i=0;i<6;i++)
            {
                int u=18+i*20;
                Twinkle(u,51+Wave(i)*2,Cream,i);
                int v=63+Wave(i)*2;
                Bar(u-7,v+3,19,Teal);Bar(u-3,v+1,9,Sky);Bar(u+2,v,4,Ice);
            }
        }
    }
}
