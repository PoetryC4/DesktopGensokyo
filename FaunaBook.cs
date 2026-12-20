using static Pose;

internal sealed record FaunaSpec(string Key,string Name,int[] Friends,string[] Lines,Pose Reaction,string When);

internal static class FaunaBook
{
    public static readonly FaunaSpec[] All=[
        new("cat","铃铛三花",[12,51,50,53,5,0,82],
            ["廊下传来细碎的铃声。","三花趴下来，等一团红线自己滚近。","它把线团推给路人，尾巴尖还在打拍子。","一爪踩住线头，三花带着铃声溜走了。"],Stretch,"晴天与黄昏"),
        new("rabbit","竹林白兔",[26,27,28,29,30,83,84,88],
            ["竹叶间冒出两只长耳朵。","白兔翻出半根胡萝卜，认真地啃了起来。","听见脚步声，两只耳朵先后立正。","耳朵向后一倒，白团子又蹦进了竹林。"],Hum,"清晨、雪天"),
        new("fox","稻荷小狐",[20,21,0,41,42,58,35],
            ["金尾巴先到，小狐狸跟在后面。","它用鼻尖在落叶底下拱出一枚铜钱。","它端端正正坐好，把铜钱顶在鼻尖。","铜钱叮的一响，尾巴扫平了脚印。"],Think,"秋日、傍晚"),
        new("tanuki","叶笠狸",[71,56,59,60,69,22,49,78],
            ["一片绿叶长了四只脚。","叶子底下的小狸猫，正试着把自己变成茶壶。","见有人来，它只好敲起肚皮招待客人。","绿叶一歪，一双黑眼圈匆匆跑远。"],Hum,"秋夜与微风"),
        new("squirrel","栗鼠",[36,37,40,5,45,46,66],
            ["树上掉下一粒松子，后面紧跟着一只栗鼠。","它抱住橡果，想往已经鼓起的腮帮里塞。","栗鼠举起橡果，好像要请人替它保管。","想了想，它还是自己抱走了。"],Look,"秋日白天"),
        new("mouse","宝探小鼠",[54,58,79,6,13,38],
            ["一截粉尾巴绕了个弯。","小鼠沿着气味，找到一颗金纽扣。","它用小爪擦亮纽扣，举起来照了照。","领着纽扣，它回去交差了。"],Treasure,"夜间与冬天"),
        new("sparrow","稻穗雀",[24,65,14,25,0,62,16],
            ["小雀抖落翅尖的露水。","它数了数地上的米粒，一口吃掉了两粒。","听到有人哼歌，它也跟着唱了一小节。","还有半句没唱完，小雀就起飞了。"],Hum,"白天，清晨最多"),
        new("crow","信鸦",[33,61,52,40,67,86,81],
            ["一封小信从云缝里飞了出来。","信鸦叼着信绕了一圈，找不到门牌。","它把信举起来请人辨认，邮票竟贴反了。","认准山上的方向，信鸦振翅而去。"],Think,"白天与起风时"),
        new("owl","雪鸮",[11,7,9,15,70,74,75,85],
            ["暮色里，两点琥珀色的光眨了眨。","雪鸮把脸埋进胸前的羽毛里。","有人也打了个哈欠，它一下睁圆了眼。","翅膀拢住最后一点月光。"],Yawn,"傍晚至清晨，冬天最多"),
        new("butterfly","幽蓝凤蝶",[18,19,34,48,8,72,89],
            ["一小片蓝色的影子迎风飞来。","凤蝶绕着看不见的花兜圈。","它在袖口停了一会儿，把一粒花粉留了下来。","两片蓝绸越过枝头。"],Breeze,"晴朗的春夏白天"),
        new("firefly","灯笼萤",[23,2,63,64,10,87,53],
            ["第一盏绿灯亮了起来。","萤火虫轮流点亮尾灯，排练今晚的队形。","一盏、两盏、三盏，灯光围成了一颗心。","领头的小灯往草丛里拐了个弯。"],Look,"暖季傍晚与夜间"),
        new("dragonfly","赤蜻蛉",[4,44,68,80,76,77],
            ["红蜻蜓贴着水面掠过。","尾尖点了一下水，水纹追着它跑。","听见拍子，它在半空悬停了一拍。","翅尖一闪，只剩半圈涟漪。"],Fan,"夏秋白天"),
        new("frog","荷叶雨蛙",[43,41,3,55,39,17,24],
            ["荷叶被什么东西压弯了。","雨蛙鼓起腮帮，练习雨天的低音。","听到回应，它把最后一声拖得好长。","扑通一声，下一张荷叶又弯了。"],Hum,"春夏雨天"),
        new("koi","云池锦鲤",[73,57,34,39,69,47,32],
            ["脚边漾开了一尾红白相间的水光。","锦鲤朝水面吐出一串气泡。","它探头接住一粒鱼食，尾巴打了个花。","鱼尾划开云池，慢慢沉了下去。"],Look,"晴天与雨天"),
        new("snail","背灯蜗牛",[55,46,38,47,31,3,64],
            ["一只蜗牛背着小夜灯慢慢挪近。","它用触角够着一滴露水。","触角缩了回去，壳里的灯亮了起来。","沿着一条银线，小夜灯继续赶路。"],Think,"雨天，尤其是清晨"),
        new("sunflower","向日葵苗",[32,62,37,45,52,59],
            ["两片绿芽钻出了泥土。","花苞抬起头，悄悄比了比太阳的高度。","花盘迎着笑脸展开，露出一圈金黄。","一颗新种子乘风出发。"],Sun,"晴朗的夏日白天"),
        new("mushroom","星屑菇",[1,6,7,13,28,60,87],
            ["一顶红帽子从苔藓底下拱出来。","两朵小蘑菇挨着它撑开了伞。","有人凑近时，斑点一颗颗亮成了星星。","星屑顺着菌褶落进苔藓。"],Treasure,"雨天、秋日与傍晚"),
        new("dandelion","风信蒲公英",[14,36,31,44,25,4,82],
            ["草丛里探出一颗小花苞。","一朵黄花换上了蓬松的白帽子。","谁轻轻吹了一口气，小伞一齐张开。","带着绒毛的种子飘向了远处。"],Breeze,"春日白天，微风最多")
    ];

    // Weight once per visit. Night and weather gates also apply to friendly callers.
    public static FaunaSpec Pick(DateTime local,Pose? weather,Random rng,int[] present,string? previous)
    {
        bool spring=local.Month is >=3 and <=5, summer=local.Month is >=6 and <=8;
        bool autumn=local.Month is >=9 and <=11, winter=!spring && !summer && !autumn;
        bool dawn=local.Hour is >=5 and <9, day=local.Hour is >=5 and <18, dusk=local.Hour is >=17 and <21;
        bool wind=weather==Breeze, rain=weather==Rain, snow=weather==Snow, dry=!rain && !snow;
        int Weight(string key)=>key switch
        {
            "cat"=>3+(dry?3:0)+(dusk?5:0),
            "rabbit"=>3+(dawn?5:0)+(snow?9:0),
            "fox"=>2+(autumn?5:0)+(dusk?4:0),
            "tanuki"=>2+(!day?4:0)+(autumn?3:0)+(wind?3:0),
            "squirrel"=>day?autumn?12:4:1,
            "mouse"=>2+(winter?4:0)+(day?0:5),
            "sparrow"=>!day?0:dawn?12:5,
            "crow"=>!day?0:wind?11:4,
            "owl"=>day && !dawn && !dusk?0:winter?15:6,
            "butterfly"=>!day || !dry || winter?0:spring?14:summer?9:2,
            "firefly"=>!dry || winter || day && !dusk?0:summer?21:6,
            "dragonfly"=>!day || snow || !summer && !autumn?0:rain?4:9,
            "frog"=>winter || snow?0:(rain?13:2)+(autumn?0:3),
            "koi"=>snow?1:rain?8:4,
            "snail"=>snow?0:(rain?14:1)+(dawn?4:0),
            "sunflower"=>!day || !dry || winter?0:summer?15:2,
            "mushroom"=>snow?0:2+(rain?7:0)+(autumn?5:0)+(dusk?4:0),
            "dandelion"=>!day || !dry || winter?0:(spring?9:2)+(wind?6:0),
            _=>throw new ArgumentOutOfRangeException(nameof(key))
        };
        int total=0;
        Span<int> weights=stackalloc int[All.Length];
        for(int i=0;i<All.Length;i++)
        {
            var s=All[i];
            weights[i]=s.Key==previous?0:Weight(s.Key)*(s.Friends.Any(present.Contains)?2:1);
            total+=weights[i];
        }
        int roll=rng.Next(total);
        for(int i=0;i<weights.Length;i++)if((roll-=weights[i])<0)return All[i];
        throw new InvalidOperationException("Empty fauna pool");
    }

    static readonly int[] Flutter=[0,0,1,2,2,2,1,0];
    static readonly int[] Hop=[0,0,1,4,5,4,1,0];

    // One 8-cel cycle repeats four times in each stage. Ground visitors
    // move only with their steps, while each hop takes off and lands in place.
    public static Point Offset(string key,int phase,int beat,bool left)
    {
        if((uint)phase>=4 || (uint)beat>=32)throw new ArgumentOutOfRangeException();
        if(key is "sunflower" or "mushroom" or "dandelion")return Point.Empty;
        int f=beat&7;
        bool air=key is "owl" or "sparrow" or "crow" or "butterfly" or "dragonfly" or "firefly";
        bool hop=key is "frog" or "rabbit";
        int step=key=="snail"?beat/2:hop?beat/8*8+Math.Clamp((f-1)*2,0,8):beat;
        int stride=key=="snail"?2:air?2:1;
        int x=phase switch
        {
            0=>-stride*((key=="snail"?16:32)-step)-12,
            1=>-12+Math.Min(12,(hop?step:beat)/2),
            2=>0,
            _=>stride*step
        };
        int y=0;
        if(hop && phase is 0 or 3)y=-Hop[f]*(key=="frog"?4:3);
        if(air)
        {
            y=phase switch {0=>beat-32,1=>0,2=>0,_=>-beat};
            if(phase!=2)y-=Flutter[(beat/2)&7]*2;
            if((phase is 0 or 3) && (key is "owl" or "sparrow" or "crow"))
                y-=Math.Clamp((phase==0?30-beat:beat-1)-7,0,20);
        }
        return new(left?-x:x,y);
    }
}
