using static Pose;

static class IncidentDawn
{
    public static readonly IncidentSpec[] All=[
        new("ticker","第十三拍异变",[8,15,68,39,20,80],[
            new("多出来的一拍","咲夜按停怀表，露娜萨数着弓弦的余音。分明敲过十二下，表壳里怎么还有一声？",
                Special,Look,Skill,Shock,"钟声敲足十二下，表壳里又传出一声轻响。"),
            new("正午过不去","屠自古用雷光照出一圈倒走的音符。露娜萨拉长第十三拍，整条街又回到了正午。",
                Flourish,Shock,Special,Think,"音符沿表盘倒着跑，街上反复响起正午的钟声。"),
            new("齿间的休止符","荷取拆开擒纵轮，蓝挨个算过轮齿。缺口里嵌着一枚休止符，每转一圈就要重来。",
                Skill,Treasure,Think,Look,"齿轮的缺口里，卡着一枚会发光的休止符。"),
            new("留一拍给明天","蓝算准缺口朝上的一瞬，雷鼓举起鼓槌，偏偏没有敲。休止符心满意足地跳回了谱上。",
                Special,Hum,Think,Wave,"鼓槌悬了一拍，时针终于走过十二点。")],Hum),
        new("press","铅字出走异变",[33,6,61,25,35,86],[
            new("头版开天窗","文刚提起一叠晨报，小恶魔便从空白处夹出一根羽毛。头版的「风」字拍着翅膀飞走了。",
                Treasure,Shock,Look,Wave,"晨报上缺了一个字，窗边多了一根沾墨的羽毛。"),
            new("一群动词过境","果用念写拍下半空中的字群。小恶魔对着书目一查，连辞典里的「飞」也不见了。",
                Skill,Look,Think,Shock,"整版铅字结队飞过屋檐，纸上只剩标点。"),
            new("被删掉的归途","慧音翻出昨夜的删稿，映姬照了照净颇梨镜。原来那行「白鸟归来」，只印了前两个字。",
                Treasure,Think,Special,Look,"镜子映出一条未排完的标题，末尾空着两格。"),
            new("这回一定赶不上","映姬在空格上盖下准印章。探女低声道「这群鸟赶不上截稿了」。第一只铅字应声落版。",
                Think,Hum,Skill,Wave,"最后两个铅字落回版面，晨报带着羽毛出刊。")],Breeze),
        new("pillow","枕中猫异变",[85,12,51,50,53,72],[
            new("枕头长出耳朵","哆来咪清点昨夜的梦，少了一整筐。橙朝最高的枕头喵了一声，枕套里也喵了一声。",
                Yawn,Think,Trick,Shock,"一只绣着星星的枕头，悄悄竖起了两只耳朵。"),
            new("屋顶全在打呼","阿燐顺着梦里的小脚印找上屋顶，橙扯住一截尾巴。隔壁三户人家同时翻了个身。",
                Look,Wave,Skill,Shock,"枕头叠成一座小山，屋瓦随着呼噜声起伏。"),
            new("没响过的猫铃","觉从呼噜声里读到一句「再陪一会儿」。恋不知何时已钻进梦里，找回了没有铃舌的猫铃。",
                Special,Think,Trick,Treasure,"猫爪下藏着一只空铃铛，梦都缠在红绳上。"),
            new("晚安面具","恋把一颗梦珠放进铃里。秦心戴上安睡的面具，梦猫学着闭上眼睛，把梦一个个还了回去。",
                Skill,Yawn,Treasure,Hum,"铃铛轻响，梦珠飘散，枕头上只剩一只熟睡的小猫。")],Yawn),
        new("harbor","云上停泊异变",[57,73,34,47,44,76],[
            new("往高处涨的潮","村纱把锚抛向湖底，锚链却绷向天边。若鹭姬探出水面，看见一群鲤鱼正在云间摆尾。",
                Skill,Shock,Look,Wave,"湖面落下一截锚链，另一头一直伸向白云。"),
            new("头顶的渡口","小町划着桨追上云层，若鹭姬向鱼群打听航路。每一条鱼都往同一座屋顶游。",
                Special,Look,Hum,Wave,"一艘帆船泊在云端，鱼群从屋脊上空游过。"),
            new("风在拉哪根线","山女用蛛丝试了试风向，衣玖沿着震颤的丝线摸过去。云里的船锚钩住了风的尾巴。",
                Trick,Think,Breeze,Look,"一根绷紧的细丝，指向云层里抖动的铁锚。"),
            new("一曲顺流","衣玖抖开羽衣引来顺风，弁弁把锚链当作琵琶弦轻轻一拨。帆船顺着最后一个音滑进湖里。",
                Special,Hum,Flourish,Wave,"铁锚松脱，云帆降回湖面，鱼群溅起一圈水花。")],Breeze),
        new("puppet","发条巡游异变",[10,55,82,13,31,59],[
            new("玩具不肯谢幕","芙兰看准发条的眼，轻轻一捏。小伞赶紧把断掉的钥匙接住，木偶却照旧走着正步。",
                Special,Shock,Trick,Treasure,"红幕缓缓升起，没有钥匙的木偶仍在齐步走。"),
            new("不许掉队","华扇请麻雀跟着队伍飞了一圈，小伞从空中认出了自己的伞印。游行已经绕了七圈。",
                Wave,Look,Hover,Shock,"每绕一圈，玩具队伍后面就多出一面小旗。"),
            new("缺了一半的心","爱丽丝解开木偶背后的丝线，梅蒂欣在铃兰丛里找到了半颗铜心。两块断口正好相合。",
                Skill,Think,Look,Treasure,"幕布后露出半颗铜心，缺口与发条钥匙相合。"),
            new("请坐下来听","梅蒂欣接回铜心，白莲合掌为木偶们道了声辛苦。领队头一回弯腰谢幕，后排跟着坐了下来。",
                Hum,Wave,Skill,Hum,"发条停稳，玩具们鞠躬谢幕，台口落下一颗金星。")],Think)
    ];
}

internal static partial class IncidentArt
{
    sealed partial class Tile
    {
        bool DrawDawn(string key,bool clue)
        {
            switch(key)
            {
                case "ticker":if(clue)DawnGear(24,20+Wave(),true);else DawnChimes();break;
                case "press":if(clue)DawnLetter(24,20+Wave(),0);else DawnPress();break;
                case "pillow":if(clue)DawnBell(24,21+Wave());else DawnCat();break;
                case "harbor":if(clue)DawnAnchor(24,20+Wave());else DawnPort();break;
                case "puppet":if(clue)DawnKey(24,20+Wave(),true);else DawnStage();break;
                default:return false;
            }
            return true;
        }

        void DawnGear(int x,int y,bool broken)
        {
            // The empty tooth and rest point upward on the last beat.
            for(int i=0;i<8;i++)
            {
                if(i==0 && broken)continue;
                double a=(f-15-i*4)*Math.PI/16;
                int u=x+R(8*Math.Cos(a)),v=y+R(8*Math.Sin(a));
                Box(u-2,v-2,5,5,Bark);Box(u-1,v-1,3,3,Gold);Bar(u-1,v-1,3,Cream);
            }
            Oval(x,y,8,8,Bark); Oval(x,y,7,7,Amber); Oval(x,y-1,6,6,Gold);
            Oval(x,y,5,5,Bark); Oval(x,y,4,4,Night);
            if(broken)
            {
                Stamp(x-2,y-4,".CCC.","..BB.",".BB..","..BB.",".CBC.","B....",".CC..");
                Twinkle(x-10,y-8,Cream,0);
            }
            else { Oval(x,y,3,3,Gold);Oval(x,y,1,1,Wine); }
            P(x-4,y-4,Pearl);Bar(x-2,y-6,4,Cream);
        }
        void DawnNote(int x,int y,int c)
        {
            Oval(x,y,2,1,Dusk);Bar(x-1,y,3,c);
            Box(x+1,y-6,1,7,c);Bar(x+2,y-6,2,c);P(x+3,y-5,c);
        }
        void DawnChimes()
        {
            bool free=End && f>=4;
            // Five lines of music curve behind the casing.
            for(int x=10;x<134;x++)
            {
                int lift=R(4*Math.Sin(x*.067+1));
                for(int j=0;j<5;j++)
                    if((x+j)%14!=0)P(x,25+lift+j*3,j==0 || j==4?Heather:Dusk);
            }
            for(int n=0;n<(Active?10:5);n++)
            {
                int x=12+(n*25+122+(Active?-1:1)*f*3)%120;
                DawnNote(x,28+Wave(n)*3+n%4,free?Mint:n%2==0?Gold:Pink);
            }
            // Pendulum with a stagger and short reverse swing.
            int swing=phase switch{0=>Wave()*5,1 or 2=>Wave(2)*11,_=>f*3-12};
            Box(58,35,29,24,Plum);Box(60,37,25,21,Violet);Box(62,39,21,21,Night);
            Line(72,31,72+swing,53,Amber);Line(73,31,73+swing,53,Gold);
            Oval(72+swing,53,5,4,Bark);Oval(72+swing,52,4,3,Gold);
            Bar(69+swing,51,4,Cream);
            Bar(55,59,35,Bark);Bar(56,60,33,Gold);Bar(58,61,29,Wood);
            foreach(int s in new[]{-1,1})
            {
                int x=72+19*s;
                Box(x-2,25,5,29,Bark);Box(x-1,25,2,29,Wood);Box(x-1,26,1,27,Amber);
                Box(x-4,51,9,5,Bark);Bar(x-4,50,9,Gold);
                Oval(x,23,5,6,Bark);Oval(x,22,4,4,Gold);Oval(x,23,2,2,Wood);
                Box(x-2,14,5,4,Amber);P(x,13,Cream);
            }
            Oval(72,23,18,18,Plum);Oval(72,23,17,17,Wood);Oval(72,23,16,16,Gold);
            Oval(72,23,15,15,Amber);Oval(72,23,14,14,Night);Oval(72,23,13,13,free?Teal:Dusk);
            for(int n=0;n<12;n++)
            {
                int x=72+R(12*Math.Cos(n*Math.PI/6)),y=23+R(12*Math.Sin(n*Math.PI/6));
                Box(x,y,n%3==0?2:1,n%3==0?2:1,Cream);
            }
            if(phase==2 || End && f<4){DawnGear(72,23,true);if(phase==2)Focus(72,23,Ice);}
            else
            {
                double a=free?(f-4)*Math.PI/6:-Math.PI/6*(phase==0?1:2);
                Line(72,23,72+R(8*Math.Sin(a)),23-R(8*Math.Cos(a)),Gold);
                Line(72,23,72+(free?f-1:Wave()),13,Cream);
                Oval(72,23,2,2,Gold);P(72,23,Ruby);
            }
            if(Active)
            {
                for(int i=0;i<3;i++)DawnNote(29+44*i+(i==1?-14:0),13+Wave(i)*2,Pink);
            }
            if(free)DawnNote(98+f*2,17-f,Mint);
            for(int i=0;i<8;i++)Twinkle(15+i*16,11+i*23%38,free?Mint:Gold,i);
        }

        void DawnLetter(int x,int y,int offset)
        {
            int lift=((f+offset)&3) switch{0=>-4,1=>-7,2=>-1,_=>3};
            for(int side=-1;side<=1;side+=2)
            {
                // Separated primaries, feathered undersides.
                for(int j=0;j<7;j++)
                {
                    int top=y-2+lift*j/6;
                    int h=j==6?2:6-j/2+(j&1);
                    int u=x+(6+j)*side;
                    Box(u,top,1,h,Blue);Box(u,top,1,h-1,Ice);
                    P(u,top,Pearl);
                }
            }
            Box(x-5,y-5,11,12,Plum);Box(x-4,y-4,9,9,offset==0?Ruby:Blue);
            Bar(x-4,y+5,9,Heather);
            Stamp(x-3,y-3,".EEEEE.",".E...E.",".EE.EE.",".E.E.E.",".EE.EE.",".E...EE","E.....E");
            Twinkle(x-7,y+7,Gold,4);
        }
        void DawnPress()
        {
            // Woodblock press, movable bed, near flywheel, hanging newspaper.
            int roller=Wave()*2;
            Box(44,44,56,12,Plum);Box(46,45,52,8,Wine);Box(46,46,52,2,Wood);
            for(int s=-1;s<=1;s+=2)
            {
                int x=72+23*s;
                Box(x-2,18,5,43,Plum);Box(x-1,18,2,38,Wood);
                Box(x-3,58,7,4,Plum);Bar(x-2,58,5,Amber);
            }
            Box(44,15,57,6,Plum);Box(45,16,55,4,Bark);Bar(46,16,53,Amber);
            for(int i=0;i<6;i++)Box(68,10+i*2,9,2,i%2==0?Wood:Bark);
            Bar(57,8+Wave(),31,Gold);Oval(56,8+Wave(),2,2,Wine);Oval(89,8+Wave(),2,2,Wine);
            Box(53,23+roller,39,6,Plum);Box(54,24+roller,37,2,Blush);
            int paper=End?58+f*2:58+Wave(2);
            Box(57,29,31,paper-29,Dusk); Box(58,30,29,paper-31,Cream);
            Box(59,30,26,paper-34,Pearl);
            Bar(60,31,25,Ruby);Bar(60,42,25,Wine);
            // 白鸟归来. Two empty columns are reserved for the returning type.
            Stamp(60,33,"..o..","ooooo","o...o","ooooo","o...o","o...o","ooooo");
            Stamp(66,33,".ooo.",".o.o.",".ooo.",".o...","ooooo","....o","ooo.o");
            if(End && f>=5)
            {
                Stamp(72,33,".o...",".oooo","oo..o","ooooo","oo..o",".o..o","o.ooo");
                Stamp(78,33,"..o..","ooooo","o.o.o","..o..","ooooo",".ooo.","o.o.o");
            }
            else
            {
                Box(72,33,5,7,Lilac);Box(78,33,5,7,Lilac);
                if(phase==0)Stamp(78,33,".ooo.","...o.","o..o.","..oo.","...o.","...o.","....o");
            }
            for(int y=45;y<paper-3;y+=2)
            {
                Bar(60,y,10-(y%3),Dusk);Bar(72,y,12-(y%4),Heather);
            }
            if(End && f>=3)
            {
                Box(76,paper-10,8,8,Ruby);
                Stamp(77,paper-9,"EEEEEE","E.E..E","EEEEEE","E.EE.E","E..E.E","EEEEEE");
            }
            Oval(98,39,10,10,Plum);Oval(98,39,9,9,Wood);Oval(98,39,7,7,Night);
            for(int j=0;j<4;j++)
            {
                double a=(f+j*8)*Math.PI/16;
                Line(98,39,98+R(8*Math.Cos(a)),39+R(8*Math.Sin(a)),Gold);
            }
            Oval(98,39,2,2,Amber);P(98,39,Cream);
            if(phase==0)DawnLetter(102+f*2,27-f*2,0);
            if(phase==1)
            {
                DawnLetter(23+f*2,20+Wave()*4,0);DawnLetter(114-f*2,12+Wave(2)*3,1);
                DawnLetter(66+f*2,33+Wave(6)*2,2);
            }
            if(phase==2){Focus(71,34,Gold);DawnLetter(71,34+Wave(),0);}
            if(End && f<6)DawnLetter(36+f*7,12+f*4,0);
            for(int i=0;i<8;i++)
            {
                int p=(i+f)&7;
                int x=18+i*15,y=34+p*4;
                if(Active && i%3!=0)
                {
                    Box(x-3,y,6,7,Plum);Box(x-2,y+1,4,3,Cream);Bar(x-1,y+2,3,Plum);
                }
                Twinkle(x+3,17+i*17%44,Ice,i);
            }
        }

        void DawnBell(int x,int y)
        {
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<9;i++)
                {
                    int h=2+Math.Min(i/2,8-i);
                    Box(x+s*i,y-6-h,1,h*2+1,Wine);Box(x+s*i,y-5-h,1,h*2-1,Ruby);
                    P(x+s*i,y-5-h,Blush);
                }
            }
            Oval(x,y-6,2,2,Gold);P(x,y-7,Cream);
            Oval(x,y+2,7,7,Bark);Oval(x,y+2,6,6,Amber);Oval(x-1,y+1,5,5,Gold);
            Bar(x-7,y+1,15,Wood);Bar(x-7,y,15,Cream);Bar(x-3,y-2,3,Pearl);
            Oval(x,y+4,2,2,Bark);Box(x,y+5,1,4,Bark);
            for(int s=-1;s<=1;s+=2)Line(x+9*s,y+2,x+(11+Wave())*s,y+1,Pink);
        }
        void DawnCat()
        {
            bool sleep=End && f>=3;
            int h=phase==0?38:End?21+f*2:21;
            int n=phase==0?1:End?Math.Max(1,4-f/2):4;
            for(int i=0;i<8;i++)
            {
                int x=14+16*i+Wave(i)*2,y=13+i*13%24;
                if(i%3!=1 && Active)
                {
                    Oval(x,y,4,4,Violet);Oval(x,y,3,3,Blue);
                    P(x-1,y-1,Pearl);Bar(x,y+2,2,Sky);
                }
                Twinkle(x+4,y-4,i%2==0?Cream:Petal,i);
            }
            for(int i=n-1;i>=0;i--)
            {
                int x=72+(i%2==0?3:-4),y=h+13+i*9;
                int c=i%2==0?Rose:Blue;
                Oval(x,y,29,7,Plum);Oval(x,y,28,6,c);Oval(x,y-2,25,4,i%2==0?Pink:Lilac);
                for(int s=-1;s<=1;s+=2)
                {
                    int u=x+s*27;
                    Oval(u,y+1,5,6,Plum);Oval(u,y,4,5,c);
                    Bar(u-3,y-4,6,i%2==0?Petal:Ice);
                }
                for(int j=-2;j<=2;j++)Stamp(x+j*9-1,y-1,".G.","GFG",".G.");
            }
            // A round blue-black kitten. The two tails take turns swishing.
            int a=72,b=h+Wave();
            for(int s=-1;s<=1;s+=2)
            {
                int u=a+21*s,v=b-4+Wave(2*s)*3;
                for(int pass=0;pass<2;pass++)
                for(int j=0;j<13;j++)
                {
                    int x=u-s*R(7*Math.Cos(j*.33)),y=v+R(11*Math.Sin(j*.33));
                    if(pass==0)Oval(x,y,3,3,Night);
                    else Oval(x,y,2,2,j>8?Lilac:Dusk);
                }
            }
            if(phase>0 || f>=3)
            {
                Oval(a,b,16,11,Night);Oval(a,b,15,10,Dusk);
                for(int s=-1;s<=1;s+=2)
                {
                    for(int i=0;i<11;i++)
                    {
                        int x=a+s*(14-i/3);
                        Bar(x-i/2,b-14+i,i+1,Night);
                        if(i>=3)Bar(x-i/2+1,b-14+i,i-1,i<6?Rose:Pink);
                    }
                    int u=a+s*7;
                    if(sleep || f==3) Stamp(u-3,b,".ooooo.","o.....o");
                    else
                    {
                        Oval(u,b,3,3,Gold);Box(u,b-2,1,5,Night);P(u-1,b-1,Pearl);
                    }
                    Bar(u-2,b+4,5,Blush);
                    for(int k=0;k<2;k++)Line(a+12*s,b+2+k,a+19*s,b+1+k*4,Lilac);
                    Oval(u,b+9,5,3,Night);Oval(u,b+8,4,2,Lilac);
                    P(u,b+9,Heather);P(u+2,b+9,Heather);
                }
                Stamp(a-2,b+1,".CCC.","..B..",".o.o.");
                if(phase==2){Focus(103,20,Pink);DawnBell(103,20+Wave());}
                if(sleep)Stamp(79+f,15+Wave(),"GGGG","..G.",".G..","GGGG");
            }
            else for(int s=-1;s<=1;s+=2)
                Stamp(69+10*s,39,"..oo...","..ofo..",".ofCfo.",".ofCCfo","offfffo");
            for(int j=0;j<6;j++)
            {
                int x=22+j*19,y=60+Wave(j)*3;
                int rise=End?f*5:0;
                if(End || phase==1)Oval(x,y-rise,2,2,j%2==0?Pink:Sky);
                Twinkle(x,y-rise,Cream,j+1);
            }
        }

        void DawnAnchor(int x,int y)
        {
            Oval(x,y-8,4,4,Night);Oval(x,y-8,3,3,Blue);Oval(x,y-8,2,2,Ice);
            Box(x-1,y-6,3,15,Deep);Box(x,y-6,1,14,Sky);
            Box(x-6,y-4,13,3,Bark);Bar(x-6,y-4,13,Gold);Bar(x-5,y-3,11,Amber);
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<10;j++)
                {
                    int h=y+8-j*j/13;
                    Box(x+j*s,h-1,1,3,Night);P(x+j*s,h,Sky);P(x+j*s,h-1,Ice);
                }
                for(int j=0;j<5;j++)Bar(x+9*s-j/2,y+j-1,j+1,j<3?Sky:Blue);
                Twinkle(x+12*s,y+2,Ice,s+2);
            }
            Oval(x,y-3,2,2,Amber);P(x,y-3,Pearl);
        }
        void DawnPort()
        {
            int x=68+Wave(2)*3;
            int y=phase switch{0=>42-f*2,1 or 2=>33+Wave(),_=>32+f*4};
            for(int j=0;j<12;j++)
            {
                int a=12+(j*17+f*2)%104,b=59+j*5%19;
                Bar(a,b,14,Teal);Bar(a+2,b+1,9,Lake);Bar(a+1,b,5,Ice);
            }
            for(int j=0;j<4;j++)Cloud(24+31*j+Wave(j)*3,41+5*Wave(j+1),Dusk,Blue,Ice);
            if(!End || f<4)
            {
                for(int i=0;i<3;i++)
                {
                    int u=(i==0?24:i==1?94:31)+Wave(i)*3;
                    int v=19+7*i+Wave(i+2)*2;
                    if(phase==0 && i>0)continue;
                    Stamp(u-6,v-3,"..HH.......F","HHFGFFFF..FH","FoFGFGFFHFH.","HHFFGFFFHHH.","..HHHHH...HH","....H......F");
                }
            }
            // A little lacquered boat, coral pennants and ribbed sails.
            Box(x-1,y-27,3,27,Plum);Box(x,y-26,1,24,Wood);
            for(int j=0;j<13;j++)Box(x+j,y-27+Wave(j/4),1,6-j/3,j<2?Amber:Ruby);
            for(int side=-1;side<=1;side+=2)
            {
                int h=side==1?18:14;
                for(int i=0;i<h;i++)
                {
                    int w=6+i/2+R(Math.Sin(i*Math.PI/h)*4);
                    int u=x+(side==1?2:-1-w),v=y-4-h+i;
                    Bar(u,v,w,i%5==0?Blue:side==1?Ice:Cream);
                    P(u,v,side==1?Lake:Amber);P(u+w-1,v,Deep);
                }
            }
            Oval(x+10,y-13,3,3,Ruby);P(x+9,y-14,Pink);
            for(int j=0;j<10;j++)
            {
                int span=25-j;
                Bar(x-span,y+j,span*2+1,Plum);
                if(j<9)Bar(x-span+1,y+j,span*2-1,j==0?Gold:j<3?Ruby:j==5?Amber:Bark);
            }
            for(int j=-3;j<=3;j++)Box(x+5*j,y+3,2,2,Cream);
            if(!End || f<3)
            {
                int u=110+Wave()*2,v=17+Wave(2);
                Line(x+21,y,u,v+6,Gold);
                for(int i=0;i<6;i++)
                {
                    int a=x+21+R((u-x-21)*i/6.0),b=y+R((v+6-y)*i/6.0);
                    Box(a,b,2,2,Wood);P(a,b,Cream);
                }
                if(phase==2)Focus(u,v,Gold);
                DawnAnchor(u,v);
            }
            else {Ripple(66,69,4);Ripple(91,65,6);}
            for(int j=0;j<6;j++)Twinkle(11+22*j,12+j*11%42,Ice,j+1);
        }

        void DawnKey(int x,int y,bool broken)
        {
            Box(x-2,y,5,12,Bark);Box(x-1,y,3,11,Amber);Box(x-1,y,1,11,Cream);
            Bar(x+2,y+7,4,Gold);Bar(x+2,y+10,4,Gold);
            Stamp(x-8,y-10,"...HHHH...HHHH...","..HFGGFH.HFGGFH..",".HFGEEGFHFGEEGFH.",
                "HFGECCEGFGECCEGFH","HFECCBBCBCCBCCEFH","HFGCBBCDBCCBBCGFH",
                ".HFGCBBBBBBBCGFH.","..HFGCBBCBBCGFH..","...HFGCBBBCGFH...","....HFGCBCGFH....",
                ".....HFGCGFH.....","......HFGFH......",".......HFH.......","........H........");
            if(broken)
            {
                Line(x,y-8,x-2,y-5,Plum);Line(x-2,y-5,x+1,y-3,Plum);Line(x+1,y-3,x,y,Plum);
            }
            Twinkle(x+8,y-9,Cream,2);Twinkle(x-9,y+1,Gold,5);
        }
        void DawnToy(int x,int y,int offset)
        {
            int hop=(f+offset)&3;
            bool bow=End && f>=4;
            y+=bow?4:hop==2?-1:0;
            for(int s=-1;s<=1;s+=2)
            {
                int foot=x+s*(hop==1?4:2);
                if(!bow)Box(foot-1,y+5,3,4,Night);
                Box(foot-2,y+(bow?5:8),5,2,Wood);
                int h=bow?3:Wave(offset+2*s)*3;
                Line(x+3*s,y-2,x+7*s,y+h,Amber);Line(x+3*s,y-3,x+7*s,y+h-1,Gold);
                Oval(x+7*s,y+h,1,1,Cream);
            }
            Box(x-4,y-5,9,11,Plum);Box(x-3,y-4,7,9,offset==0?Ruby:Blue);
            Bar(x-4,y-4,9,Gold);Box(x-1,y-3,3,2,Wood);
            Bar(x-3,y+3,7,Gold);Box(x,y-1,1,5,Cream);
            int face=y+(bow?3:0);
            Stamp(x-6,face-16,"....FFFFF....","...HHGGGFH...","...HHHFHHH...","..ooooGoooo..",
                "..ooooFoooo..","..FFFFFFFFF..",".ooooooooooo.",".KHHGGGGGHHK.",".KHGGoGoGGHK.",
                ".KHGCGGGCGHK.","..KGGGFGGGK..","...KKKKKKK...");
        }
        void DawnStage()
        {
            // The open proscenium gradually closes after the bow.
            bool close=End && f>=5;
            int gather=close?(f-4)*9:0;
            Box(30,12,85,38,Night);
            Box(26,49,93,7,Plum);Box(27,49,91,3,Wood);Bar(27,49,91,Gold);
            for(int i=0;i<15;i++)Box(28+6*i,53,3,2,Gold);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<38;i++)
                {
                    int w=20+gather-Math.Min(i,36-i)/2;
                    w=Math.Min(w,42);
                    for(int j=0;j<w;j++)
                    {
                        int x=72+s*(42-j),y=12+i;
                        int c=(j+i/6)%8;
                        P(x,y,j==w-1?Gold:c<2?Wine:c<5?Ruby:Blush);
                    }
                }
                Box(71+s*44,10,4,41,Bark);Box(72+s*44,11,1,38,Gold);
                int u=72+44*s;
                Oval(u,10,5,5,Wine);Oval(u,10,4,4,Amber);Oval(u-1,9,2,2,Cream);
                for(int j=0;j<2;j++)
                {
                    int x=72+s*(35+j*14),y=30+j*6+Wave(j)*2;
                    if(j==0 || Active)
                    {
                        Box(x,y,1,12,Wood);
                        for(int k=0;k<8;k++)Box(x+k*s,y+k/3,1,7-k*2/3,j==0?Pink:Sky);
                    }
                }
            }
            Box(32,9,81,6,Wine);
            for(int i=0;i<10;i++)
            {
                int x=36+8*i;
                Oval(x,13,4,3,Ruby);Bar(x-3,15,7,Gold);P(x,16,Cream);
                Box(x-1,10,3,2,((f+i)&7)<2?Pearl:Amber);
            }
            if(!close)
            {
                if(phase==1 || End)
                {
                    DawnToy(52,39,1);DawnToy(92,39,3);
                }
                if(phase==2){Focus(72,31,Gold);DawnKey(72,31,true);}
                else DawnToy(72,39,0);
            }
            else
            {
                DawnKey(72,21+(f-4)*4,false);
                for(int i=-2;i<=2;i++)Twinkle(72+i*10,26+Wave(i)*6,Cream,2+i);
            }
            for(int i=0;i<10;i++)Twinkle(9+i*14,56+(i*13)%17,i%2==0?Ice:Gold,i);
        }
    }
}
