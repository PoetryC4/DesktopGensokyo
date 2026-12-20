# 幻想乡异闻录

[翻开离线绘卷](Tales.html) · [动作总览](Preview.html) · [拾遗绘卷](LostGallery.html) · [返回说明](README.md)

打开程序后按 **Ctrl + Alt + G**，输入一行命令并回车，按 **Esc** 收起调试台。也可以双击托盘图标。桌面点播会临时调换来客，散场后自动恢复随机来访。只想逐帧看图时，打开离线绘卷即可，浏览器里的播放不会影响桌面。

绘卷收录 **45 篇三幕故事、4 场异变、20 种窗沿互动**。右侧可以搜角色、英文代号或篇名。切到「跨作品」「单窗」「双窗」时，下一篇和连播会留在筛选结果里。点击上方卷别可恢复完整目录。

## 一盏灯要做三次才能借走

魔理沙捡到一朵会发光的蘑菇，下一次再遇见帕秋莉，才借到了盛蘑菇的墨水瓶。第三次来访时，她终于带来了做好的夜灯。灯下还躺着一张欠条。

- `memory` 翻阅手头的事和拾遗往事。`memory 魔理沙` 看她的进度、失物和最近惦记的同伴。`memory list` 列出全部 45 篇，`memory list cross` 只列跨作品新篇。
- `memory demo mushroom` 从头连看三幕，只写标为「试映」的新闻。`memory step mushroom` 单独演完下一幕并保存进度。已完成的篇目可以随时试映。
- `memory stop` 中断本幕。`memory off` 暂停自动续篇和熟人偏好，`memory on` 恢复。拾遗与重逢另用 `trace off` / `trace on`。
- 双人幕和三幕连看至少需要 `limit 2`。第三幕由主角独自收尾。抓起演员会打断，之前完成的幕保留。仅移动旁观者不会打断演出。

### 原有十二篇

| 篇名 | 主角与搭档 | 试映 |
| --- | --- | --- |
| [给图书馆的夜灯](Tales.html#mushroom) | 魔理沙、帕秋莉 | `memory demo mushroom` |
| [博丽神社新签筒](Tales.html#shrine) | 灵梦、早苗 | `memory demo shrine` |
| [只响一次的闹钟](Tales.html#watch) | 美铃、咲夜 | `memory demo watch` |
| [最后一块樱饼](Tales.html#mochi) | 幽幽子、妖梦 | `memory demo mochi` |
| [会开花的冰风铃](Tales.html#chime) | 琪露诺、大妖精 | `memory demo chime` |
| [听不见的那句话](Tales.html#phone) | 恋、觉 | `memory demo phone` |
| [替月亮配一服药](Tales.html#moon) | 铃仙、永琳 | `memory demo moon` |
| [河童的黄瓜相机](Tales.html#camera) | 荷取、椛 | `memory demo camera` |
| [宝塔今天没丢](Tales.html#pagoda) | 娜兹玲、星 | `memory demo pagoda` |
| [笑声回来的方向](Tales.html#echo) | 秦心、响子 | `memory demo echo` |
| [逆流的小纸船](Tales.html#boat) | 针妙丸、正邪 | `memory demo boat` |
| [三颗星星的提灯](Tales.html#planet) | 克劳恩皮丝、赫卡提亚 | `memory demo planet` |

### 新增三十三篇跨作品故事

输入 `memory demo cross` 随机试映一篇新故事。也可以输入搭档名，两个人都会指向同一篇。比如 `memory list 小伞` 查到《吓人也要排练》，`memory demo 芙兰` 从第一幕看起，`memory step 小伞` 则演完并保存下一幕。主角出现在三幕中，搭档在第二幕接手道具并回应。

| 篇名 | 主角与搭档 | 试映 |
| --- | --- | --- |
| [黑夜里向右转](Tales.html#fireflies) | 露米娅、莉格露 | `memory demo fireflies` |
| [第零页的学生](Tales.html#footnote) | 小恶魔、慧音 | `memory demo footnote` |
| [大小姐的第三枚桃](Tales.html#pit) | 蕾米莉亚、天子 | `memory demo pit` |
| [吓人也要排练](Tales.html#boo) | 芙兰朵露、小伞 | `memory demo boo` |
| [雪人肚子里的烤薯](Tales.html#roast) | 蕾蒂、妹红 | `memory demo roast` |
| [毛线车下一站](Tales.html#yarn) | 橙、阿燐 | `memory demo yarn` |
| [八条腿的舞台监督](Tales.html#curtain) | 爱丽丝、山女 | `memory demo curtain` |
| [寄到秋天的春信](Tales.html#postleaf) | 莉莉白、静叶 | `memory demo postleaf` |
| [睡着的低音](Tales.html#lullaby) | 露娜萨、哆来咪 | `memory demo lullaby` |
| [爆米花协奏曲](Tales.html#popcorn) | 梅露兰、雷鼓 | `memory demo popcorn` |
| [电量只剩一格](Tales.html#ringtone) | 莉莉卡、堇子 | `memory demo ringtone` |
| [墙那头有人吗](Tales.html#doorbell) | 紫、青娥 | `memory demo doorbell` |
| [碰杯轻一点](Tales.html#toast) | 萃香、勇仪 | `memory demo toast` |
| [水底的夜雀摊](Tales.html#bubbles) | 米斯蒂娅、若鹭姬 | `memory demo bubbles` |
| [运气有多重](Tales.html#scales) | 因幡帝、映姬 | `memory demo scales` |
| [第六道难题](Tales.html#saucer) | 辉夜、鵺 | `memory demo saucer` |
| [厄运往哪儿吹](Tales.html#pinwheel) | 梅蒂欣、雏 | `memory demo pinwheel` |
| [太阳打烊以后](Tales.html#sundial) | 幽香、阿空 | `memory demo sundial` |
| [明天不会出报](Tales.html#headline) | 文、探女 | `memory demo headline` |
| [捞起一片月亮](Tales.html#moonpool) | 小町、村纱 | `memory demo moonpool` |
| [捏一串中秋](Tales.html#skewer) | 穰子、铃瑚 | `memory demo skewer` |
| [盘子的第二份差事](Tales.html#kiln) | 神奈子、布都 | `memory demo kiln` |
| [算不清的第十条尾巴](Tales.html#abacus) | 蓝、猯藏 | `memory demo abacus` |
| [随身携带的雨天](Tales.html#puddle) | 诹访子、琪斯美 | `memory demo puddle` |
| [晴天穿的雷雨](Tales.html#scarf) | 衣玖、屠自古 | `memory demo scarf` |
| [镜子先笑了](Tales.html#mirror) | 帕露西、赤蛮奇 | `memory demo mirror` |
| [云山借出一小团](Tales.html#bunny) | 一轮、华扇 | `memory demo bunny` |
| [伸展操的最后一式](Tales.html#knot) | 白莲、芳香 | `memory demo knot` |
| [月食抓拍指南](Tales.html#eclipse) | 果、影狼 | `memory demo eclipse` |
| [一束光的七种名字](Tales.html#spectrum) | 桑尼、纯狐 | `memory demo spectrum` |
| [第十一人的愿望](Tales.html#silence) | 神子、露娜 | `memory demo silence` |
| [拨片迷航](Tales.html#plectrum) | 弁弁、斯塔 | `memory demo plectrum` |
| [走调的弓弦](Tales.html#bowstring) | 八桥、清兰 | `memory demo bowstring` |

### 自然触发

自然来访时，每位主角每次最多完成一幕。空闲至少 3 秒且周围有空位时，开篇有 58% 的机会。之后优先续写已有的事，每次全场至少间隔 70 秒。中间一幕要两人同屏，横向相隔 86～146 像素、纵向相差不超过 38 像素。角色满员时不会为此换人。补位时若轮到故事选人，有 42% 的机会尝试请来缺席的搭档或待收尾的主角。

未完成的事从上一幕算起保留 7 天，完成后间隔 24 小时可重新开始。全部 90 组角色都能记住近期同伴。原本要结伴短飞时，优先考虑在等的搭档、拾遗时结识的人、近三天共同出现在报上的人。试映不计入熟人，不会因此增加飞行次数。

## 桌角的异变

| 试映 | 线索 | 前两幕与后两幕的主角 |
| --- | --- | --- |
| [`incident demo mist`](Tales.html#mist) | 红雾中的钟楼、蝙蝠和分针 | 蕾米莉亚、灵梦 |
| [`incident demo spring`](Tales.html#spring) | 冻住的樱树与缺角的冰晶 | 幽幽子、妖梦 |
| [`incident demo night`](Tales.html#night) | 不肯落下的月亮与檐下的月牙 | 辉夜、魔理沙 |
| [`incident demo frog`](Tales.html#frog) | 越唱越乱的荷塘合唱团 | 诹访子、早苗 |

- `incident` 查看进度和目录。试映把四幕放在主屏中间，每幕约 4.2 秒。上限为 1 时由调查者独自出演。
- `incident start frog` 立即开一场长篇。可把 frog 换成表里的任一代号。`incident next` 跳到下一幕，第四幕后结束。`incident stop` 提前结束，`incident off` 同时关闭自动发生，`incident on` 恢复自动发生。长篇期间要先停止才能试映另一场异变。手动开启长篇时若地上有遗失物，会先收起并在调试台提示。
- 自然异变会等待 6～12 小时的有效运行时间。累计到点后还要等当前演出、拾遗和布景结束。上一场自然结束后，下一场会避开相同题材。程序退出时不计时。
- 长篇只在主屏工作区右下角绘制 288 × 168 像素的透明布景。征兆、蔓延、调查、收尾依次约 150 秒、360 秒、300 秒、6 秒，合计 13 分 36 秒。无人参与也能随时间结束。正常补位时，有 48% 的机会从关联人物中挑选，按阶段偏向源头或调查者。
- 每幕至多完成一次现场调查，找不到合适的人就只留一条见闻。角色使用既有的空闲时间观察线索。调换阵容、点播其他节目或遇到夜间勿扰时，长篇让出桌面，条件恢复后接着演。

## 沿着真实的窗口边缘

| 点播 | 需要的窗沿 | 看点 |
| --- | --- | --- |
| [`ledge fish`](Tales.html#fish) | 一扇窗 | 小町甩竿、等浮漂点三下，钓上一枚方孔钱 |
| [`ledge swing`](Tales.html#swing) | 一扇窗 | 爱丽丝用红线吊起木板，坐到窗沿下方 |
| [`ledge gap`](Tales.html#gap) | 两扇窗 | 紫在这头收起缎带，从另一头的隙间探出身 |
| [`ledge bridge`](Tales.html#bridge) | 两扇接近等高的窗 | 荷取铺开折叠桥，走过去，再把桥收进口袋 |
| [`ledge flutter`](Tales.html#flutter) | 一扇窗 | 橙追蝴蝶追到窗台底下 |
| [`ledge prism`](Tales.html#prism) | 一扇窗 | 芙兰朵露把七颗水晶变成七只蝙蝠 |
| [`ledge icicle`](Tales.html#icicle) | 一扇窗 | 蕾蒂在窗沿垂下的冰凌上弹曲子 |
| [`ledge bloom`](Tales.html#bloom) | 一扇窗 | 幽香浇出一帘沿窗生长的向日葵 |
| [`ledge phoenix`](Tales.html#phoenix) | 一扇窗 | 妹红让线香花火变成绕窗而回的火鸟 |
| [`ledge well`](Tales.html#well) | 一扇窗 | 琪斯美搭起辘轳，乘桶探井 |
| [`ledge anchor`](Tales.html#anchor) | 一扇窗 | 村纱从窗下打捞星光宝箱 |
| [`ledge tide`](Tales.html#tide) | 一扇窗 | 若鹭姬和金鱼比赛跳水 |
| [`ledge esp`](Tales.html#esp) | 一扇窗 | 堇子让掉下去的书自己飞回窗台 |
| [`ledge web`](Tales.html#web) | 两扇窗 | 山女踏着蛛丝走到一半，踩上线轴滑过去 |
| [`ledge seals`](Tales.html#seals) | 两扇窗 | 灵梦等最后一道御札赶来铺路 |
| [`ledge comet`](Tales.html#comet) | 两扇窗 | 魔理沙飞越星门，刹车后被流星追上 |
| [`ledge keys`](Tales.html#keys) | 两扇窗 | 莉莉卡走完一个八度，等最后的音符跟上来 |
| [`ledge maple`](Tales.html#maple) | 两扇窗 | 静叶坐一叶枫舟，漂过两扇窗 |
| [`ledge frost`](Tales.html#frost) | 两扇窗 | 琪露诺踩过九块接连碎开的浮冰 |
| [`ledge bolt`](Tales.html#bolt) | 两扇窗 | 衣玖跟着第二道闪电跃到另一扇窗 |

输入 `ledge` 查看目录，`ledge 橙` 或 `ledge flutter` 点名橙追蝴蝶。输入 `ledge demo single` 或 `ledge demo pair` 随机挑一段单窗或双窗演出，直接用模拟窗沿。想指定双窗节目也可以输入 `ledge demo keys`。

最容易试出真桥的方法是把两扇普通窗口横向并排，上边缘尽量等高，离屏顶至少留 104 像素，两窗间留约 100 像素。桥要求两个上沿的高度差不超过 26 像素，水平间隔 32～204 像素。其他双窗节目允许高度差到 160 像素，两端落脚点的水平间距为 112～384 像素。输入 `lines` 查看被识别的上沿，再输一次收起。

自然触发只考虑附近 216 像素内、路径没有其他角色挡住的真实窗沿。空闲时每隔至少 7 秒检查一次，符合条件的角色有 26% 的机会尝试，散场后等待 95～160 秒。屏幕底边不能用来钓鱼。点播优先检查主屏，找不到位置时明确标注「模拟窗沿」。`ledge demo bridge` 可直接试模拟桥。

横移会带动相应支点。任一支点被遮住、最小化、突然向下挪开或超出范围时，已经上窗的角色先低头、惊讶，随后才下坠。输入 `ledge drop` 可在站稳后复现。演员被抓起时道具立即收起，角色进入拖拽动作。`ledge stop` 收场，`ledge off` / `ledge on` 切换自动互动。

## 保存与核对

- 自动开篇、异变和窗沿互动遵守本地时间 22:30～次日 07:00 的勿扰时段。手动短篇试映可照常点播。各自动开关只在本次运行生效。
- `news` 打开《文文。新闻》，`news text` 查看近期文字。**`news clear` 会清空报道、拾遗记忆和连续故事进度**。进行中的长篇另用 `incident stop` 结束。
- 沿用本机 `%LOCALAPPDATA%\DesktopGensokyo\events-v1.json`。旧日志没有的新字段按空进度处理。连续故事在完成一幕时保存，异变在阶段切换和定期检查时保存，正常退出时补记。意外退出可能损失约一分钟的计时。不保存窗口标题、应用名或桌面图像。
- 人物使用原有的逐拍帧图。故事道具在 `Sprites/Errand/篇名/幕号`，异变场景及线索在 `Sprites/Incident/篇名`。双窗间距会变化，窗沿道具由 `LedgeArt.cs`、`LedgeSolos.cs` 和 `LedgeCrossings.cs` 按当拍支点绘制。人物脚底与道具使用同一组坐标。
- `--objects` 重新导出物件、奇闻、故事与异变图片。`--tales` 重建本卷，`--preview` 重建三份预览。`--test-journeys` 运行本轮专项检查，`--test` 还会启动真实窗口做下移和最小化验证。双窗几何、遮挡和负坐标使用模拟数据验证。混合缩放多屏、异形窗口和快速层叠变化仍需更多实机覆盖。
