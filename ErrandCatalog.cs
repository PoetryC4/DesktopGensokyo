using static Pose;

// The second beat brings in the friend. The last one belongs to the
// returning lead, even if the friend is no longer on the same screen.
internal sealed record ErrandBeat(string Name, Pose Start, Pose End, string Report);
internal sealed record Errand(string Key, int Lead, int Friend, string Name, params ErrandBeat[] Acts)
{
    public (Pose Offer,Pose Parting) Response=>Friend switch
    {
        7 or 25 or 35 or 40 or 50 or 86=>(Think,Look),
        23 or 64 or 73 or 85=>(Hum,Wave),
        46 or 49 or 51 or 71 or 74=>(Trick,Hum),
        18 or 47 or 67 or 68 or 80 or 83=>(Skill,Wave),
        8 or 41 or 52 or 60 or 88 or 89=>(Special,Hum),
        3 or 36 or 38 or 55 or 65 or 78=>(Flourish,Wave),
        45 or 69 or 75 or 81=>(Shock,Hum),
        63=>(Wave,Yawn),66=>(Stretch,Hum),
        82=>(Trick,Wave),
        _=>(Treasure,Hum)
    };
}

internal static class ErrandCatalog
{
    public static Errand? Find(string key)
    {
        var exact=All.FirstOrDefault(e=>e.Key==key || e.Name==key);
        if(exact!=null)return exact;
        int id=Roster.Find(key);
        return All.FirstOrDefault(e=>e.Lead==id || e.Friend==id);
    }
    internal static readonly Errand[] All =
    [
        new("mushroom", 1, 7, "给图书馆的夜灯",
            new("蘑菇藏着一颗星", Look, Shock, "魔理沙拍了拍一朵蓝蘑菇。伞盖漏出几粒星光，差点把她的帽檐点亮。"),
            new("帕秋莉借出一只瓶", Treasure, Think, "帕秋莉找了只空墨水瓶。魔理沙把蘑菇种进去，两个人等到瓶子亮了才松手。"),
            new("灯下留了一张欠条", Skill, Hum, "魔理沙给小灯系上丝带，打算还给图书馆。她在欠条上又添了一行「灯下读的那本也借走了」。")),

        new("shrine", 0, 41, "博丽神社新签筒",
            new("签筒里只剩一支", Look, Think, "灵梦把签筒倒过来晃了三遍，最后一支竹签上清清楚楚写着「休」。"),
            new("两家神社合写一签", Wave, Special, "早苗从守矢神社带来一支新签。两支并排，终于读全了「休息」二字。"),
            new("今日签文很灵", Yawn, Hum, "灵梦照签文给自己泡了一盏茶。杯里还竖起一根茶梗，看来明天也宜休息。")),

        new("watch", 5, 8, "只响一次的闹钟",
            new("门卫在等三点钟", Think, Yawn, "美铃把小闹钟拨到三点，守着指针打了个长长的哈欠。"),
            new("少走半圈的指针", Shock, Look, "咲夜在钟面上点了一下。美铃还没来得及辩解，时针已经跳到了下午三点。"),
            new("原来是下午茶铃", Stretch, Hum, "美铃打开闹钟背后的小抽屉，两片饼干还热着。闹钟只响了一声，她却笑了好一会儿。")),

        new("mochi", 19, 18, "最后一块樱饼",
            new("樱饼迟迟没动", Look, Think, "幽幽子面前只剩一块樱饼。白玉楼罕见地安静了片刻。"),
            new("楼观剑平分春色", Shock, Wave, "妖梦应邀把樱饼劈成两半。幽幽子弯下腰，认真比了比两边的馅。"),
            new("大的那半包起来", Treasure, Hum, "幽幽子吃掉小的那半，把大的包进樱叶。包袱结上压着一张写给妖梦的字条。")),

        new("chime", 4, 3, "会开花的冰风铃",
            new("第一声没响出来", Skill, Shiver, "琪露诺冻出一只风铃。她捧了半天才发现，铃舌也冻在里面了。"),
            new("大妖精借来一阵风", Wave, Hum, "大妖精解下一根绿丝带，给冰风铃挂上纸签。琪露诺总算听见了第一声叮当。"),
            new("风铃落进花盆", Look, Shock, "琪露诺循着滴答声找到空花盆。风铃化完了，昨天播的种子倒是开了一朵小蓝花。")),

        new("phone", 53, 50, "听不见的那句话",
            new("恋做了一只纸杯", Look, Think, "恋在纸杯底穿了根细线。线的另一头一直空着，她把它留得很长。"),
            new("姐妹俩拉直了线", Wave, Hum, "觉在另一头接上纸杯，轻声说了句悄悄话。恋捧着杯口，半晌才点头。"),
            new("地灵殿的晚安", Think, Hum, "恋把两只杯子叠好。临睡前，她贴着杯口把姐姐说的那声「晚安」还了回去。")),

        new("moon", 27, 28, "替月亮配一服药",
            new("瓶里装进了月光", Look, Shiver, "铃仙把药瓶举向夜空。瓶底晃着一弯月牙，怎么也倒不出来。"),
            new("师父只添了三滴水", Treasure, Shock, "永琳往瓶里点了三滴水。铃仙轻轻一摇，月牙就圆了。"),
            new("兔子也该睡了", Look, Yawn, "铃仙按师父的叮嘱盖好瓶塞。瓶里的月亮睡着了，她也跟着打起了哈欠。")),

        new("camera", 39, 40, "河童的黄瓜相机",
            new("快门上长出两片叶", Skill, Shock, "荷取给相机接上黄瓜电池，快门旁竟长出两片小叶子。"),
            new("千里眼来校焦", Think, Wave, "椛帮荷取对准远处的瀑布。快门一响，两个人都被闪光晃得眯起了眼睛。"),
            new("头一张照片洗出来了", Treasure, Shock, "荷取等到相纸显影。瀑布只占了一个角，其余地方全是镜头前的那根黄瓜。")),

        new("pagoda", 54, 58, "宝塔今天没丢",
            new("探宝棒指向自己", Look, Think, "娜兹玲绕着命莲寺走了半圈。无论她往哪儿拐，探宝棒都指回她身后。"),
            new("失物一直跟在后头", Shock, Look, "星抱着宝塔跟上来，请娜兹玲帮忙找个不会忘的地方。探宝棒这才消停。"),
            new("探宝棒上多了个铃", Skill, Hum, "娜兹玲把铃铛系上探宝棒。下回星再抱着宝塔跟过来，她就能早点听见了。")),

        new("echo", 72, 65, "笑声回来的方向",
            new("一张练习用的面具", Look, Think, "秦心对着一张没画嘴的面具练习微笑，面具沉默地望着她。"),
            new("山谷把笑声还回来", Shock, Hum, "响子朝山谷笑了一声。回声一层层叠上去，秦心手里的面具先笑弯了眼。"),
            new("面具背后也有笑声", Think, Hum, "秦心把笑脸面具转过来，回声还在。等她遮住嘴，才发现这回笑的是自己。")),

        new("boat", 79, 78, "逆流的小纸船",
            new("针尖挑起一面帆", Treasure, Wave, "针妙丸折了一条小船，又用缝衣针给它挑起一面红帆。"),
            new("河水往天上走", Swing, Shock, "正邪将小船连同水面翻了个面。针妙丸紧紧抓住桅杆，等一朵云从船底经过。"),
            new("天河寄来的星砂", Look, Hum, "针妙丸把小船翻回正面。折痕里积了一小捧星砂，够她缝一整晚的亮片了。")),

        new("planet", 87, 89, "三颗星星的提灯",
            new("一颗星绕着火苗转", Hover, Look, "克劳恩皮丝试着点亮一盏小灯。一颗蓝星凑近了火苗，绕着它转了一圈。"),
            new("赫卡提亚的三色轨道", Wave, Skill, "赫卡提亚给蓝星找来两个伴。克劳恩皮丝举着灯，三颗小星球各自找到了轨道。"),
            new("地狱也有星夜", Stretch, Hum, "克劳恩皮丝拎着三色提灯走了几步。脚下的影子分成三道，像极了主人来接她。")),
        ..ErrandDawn.All, ..ErrandDusk.All, ..ErrandStars.All
    ];
    public static readonly Errand[] Cross=[..ErrandDawn.All,..ErrandDusk.All,..ErrandStars.All];
}
