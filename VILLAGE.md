# 岁时、市集与物候

[周末品酒宴](Tales.html#fair-shrine) · [三色团子](Tales.html#shop-dango) · [橙与铃铛三花](Tales.html#fauna-cat) · [故事、异变与窗沿](JOURNEYS.md) · [返回说明](README.md)

按 **Ctrl + Alt + G** 打开调试台，每次输入一行，按 Esc 收起。双击系统托盘图标也能打开。下表的篇名可以直接打开离线动画。绘卷里的「复制指令」可将试映命令粘到调试台。

| 想做什么 | 操作 |
| --- | --- |
| 现在就看大家举杯 | `fair demo shrine`。十人陆续到场，第三幕轮流举杯 |
| 看今日安排，或直接开席 | `fair today`、`fair start`。指定某一场用 `fair start sakura` |
| 让铃瑚开店，给灵梦留一份团子 | 先输入 `shop start dango`，再输入 `shop guest 灵梦` |
| 临时加货，翻账本 | `shop restock`、`shop ledger` |
| 看萤火虫排成爱心 | `fauna demo firefly` |
| 邀一位角色和小动物相遇 | `fauna demo 橙`，正式记录用 `fauna start 橙` |
| 看手帐、读报 | `fauna book`、`news`、`news text` |

三项各自有 `list`、`status`、`stop`、`off`、`on`。例如 `fair stop` 只收起当前聚会，`fair off` 还会关闭本次运行余下的自动聚会。点播仍可用。直接输入 `status` 能看到人数、当前一幕和天气。

## 岁时历

上周的赊账单压在酒盏下面。萃香坚持说她只带了一壶。等勇仪带头举杯，十个人的杯里都有了梅子香。

- **周六和周日各一次神社宴**。周末启动后先等 2～5 分钟，工作日先等 8～16 分钟。到时间仍需等来客和场地空闲。已完成的聚会按本地日期登记，重启不会再吃同一顿。
- **节日与四季**。固定日期优先于本季轮换。周末若也逢节日，先开神社宴，连续运行再过 90 分钟就有机会赴第二场。每天至多自动完成一场神社宴和一场节日或季节聚会。同季有两场时优先换一场。
- **临时扩席**。平时上限仍为 6。只有标准人数和热闹模式会自动开宴。聚会按名单扩至 8～10 人，四幕约 38 秒，另算入场时间。手动点播指定聚会也会临时扩席，即使之前设置了较低的上限。散场、抓起演员或切换节目时恢复原上限，多出的客人演完离场再退下。
- **动作**。前四位轮流领场，其他人托腮、坐着听、偶尔回应。神社宴的十只酒盏单独画在前景。绘卷中点头像可跳到该组的幕次。

| 篇目 | 点播 | 时间与席位 | 入席名单 |
| --- | --- | --- | --- |
| [博丽神社周末品酒宴](Tales.html#fair-shrine) | `fair demo shrine` | 周六、周日 · 10 人 | 博丽灵梦、伊吹萃香、星熊勇仪、八坂神奈子、雾雨魔理沙、八云紫、茨木华扇、十六夜咲夜、米斯蒂娅、射命丸文 |
| [守矢新年初诣](Tales.html#fair-hatsu) | `fair demo hatsu` | 1 月 1～3 日 · 9 人 | 东风谷早苗、洩矢诹访子、八坂神奈子、博丽灵梦、四季映姬·亚玛萨那度、娜兹玲、寅丸星、上白泽慧音、比那名居天子 |
| [桃花流雏会](Tales.html#fair-hina) | `fair demo hina` | 3 月 3 日 · 8 人 | 键山雏、爱丽丝、梅蒂欣·梅兰可莉、小野冢小町、大妖精、黑谷山女、多多良小伞、幽谷响子 |
| [七夕借星夜](Tales.html#fair-tanabata) | `fair demo tanabata` | 7 月 7 日 · 10 人 | 斯塔·萨菲雅、黑谷山女、雾雨魔理沙、稀神探女、帕秋莉、小恶魔、宇佐见堇子、赫卡提亚·拉碧斯拉祖利、桑尼·米尔克、露娜·切尔德 |
| [红魔馆南瓜舞会](Tales.html#fair-mask) | `fair demo mask` | 10 月 31 日 · 10 人 | 蕾米莉亚、多多良小伞、秦心、芙兰朵露、露米娅、封兽鵺、赤蛮奇、克劳恩皮丝、宫古芳香、霍青娥 |
| [命莲寺除夜钟](Tales.html#fair-bell) | `fair demo bell` | 12 月 31 日 · 10 人 | 幽谷响子、云居一轮、露娜·切尔德、圣白莲、寅丸星、娜兹玲、苏我屠自古、丰聪耳神子、物部布都、二岩猯藏 |
| [白玉楼花见茶会](Tales.html#fair-sakura) | `fair demo sakura` | 春季 · 3～5 月 · 10 人 | 莉莉白、魂魄妖梦、西行寺幽幽子、八云蓝、橙、八云紫、露娜萨、梅露兰、莉莉卡、十六夜咲夜 |
| [原野花冠野餐](Tales.html#fair-garland) | `fair demo garland` | 春季 · 3～5 月 · 9 人 | 风见幽香、大妖精、茨木华扇、姬海棠果、红美铃、比那名居天子、古明地恋、梅蒂欣·梅兰可莉、爱丽丝 |
| [雾之湖萤火舟](Tales.html#fair-firefly) | `fair demo firefly` | 夏季 · 6～8 月 · 9 人 | 莉格露、若鹭姬、琪斯美、村纱水蜜、米斯蒂娅、河城荷取、水桥帕露西、小野冢小町、洩矢诹访子 |
| [河原纳凉花火大会](Tales.html#fair-hanabi) | `fair demo hanabi` | 夏季 · 6～8 月 · 10 人 | 河城荷取、堀川雷鼓、永江衣玖、射命丸文、灵乌路空、克劳恩皮丝、比那名居天子、犬走椛、九十九弁弁、九十九八桥 |
| [永远亭月见宴](Tales.html#fair-tsukimi) | `fair demo tsukimi` | 秋季 · 9～11 月 · 10 人 | 清兰、铃瑚、蓬莱山辉夜、今泉影狼、因幡帝、铃仙、八意永琳、纯狐、稀神探女、宇佐见堇子 |
| [妖怪山红叶丰收祭](Tales.html#fair-harvest) | `fair demo harvest` | 秋季 · 9～11 月 · 10 人 | 秋静叶、秋穰子、藤原妹红、犬走椛、上白泽慧音、二岩猯藏、物部布都、鬼人正邪、少名针妙丸、古明地觉 |
| [雾之湖雪兔赛](Tales.html#fair-yuki) | `fair demo yuki` | 冬季 · 12～2 月 · 10 人 | 蕾蒂、琪露诺、因幡帝、鬼人正邪、大妖精、铃仙、梅露兰、桑尼·米尔克、露娜·切尔德、斯塔·萨菲雅 |
| [地灵殿被炉围炉会](Tales.html#fair-kotatsu) | `fair demo kotatsu` | 冬季 · 12～2 月 · 9 人 | 灵乌路空、火焰猫燐、古明地觉、哆来咪·苏伊特、古明地恋、橙、水桥帕露西、琪斯美、红美铃 |

## 临时建筑与经营

可以等一间小店在桌角开张，也可以输入 `shop start 荷取` 看河童的水车工房。每家都有独立的搭建、候客、交易和打烊图。商品从柜台递到客人手中，方孔钱沿另一条弧线回到店主手里。

- 首次自动开张至少等待 5～10 分钟，之后间隔 16～30 分钟。需要店主和客人两个名额。自动经营会等普通来客腾出位置，检查桌角是否被占用。手动开店会临时切换阵容。
- 正式营业准备 2～4 份货，每次开张可用一次 `shop restock` 追加两份。每次接待一位客人。有偏好顾客可选时，四次抽签里平均三次从偏好名单里抽，一次向全员开放。90 组角色都至少是一家店的熟客候选。
- `shop guest 角色名` 给下一位尚未到场的顾客预留一份。可在上一单成交前排队，全店只保留一个预约。售罄后收摊，店主可以继续在桌面逗留。
- 同一位客人在同一家店每买第三份免单，印章跨次营业累计。每笔在交货动作结束时扣库存、记收入、写新闻。中途抓走店主或顾客会收摊，前面的生意都算数，尚未成交的这一笔不入账。账本只记录应用里的虚拟货币「文」。
- 输入 `shop status` 看余量、已售数、当次收入和预约。输入 `shop ledger` 查看各店的累计售出、赠品、收入和最常光顾的客人。

| 店铺 | 试映 | 店主 | 货品与示例客人 |
| --- | --- | --- | --- |
| [铃瑚的三色屋台](Tales.html#shop-dango) | `shop demo dango` | 铃瑚 | 三色团子 · 6 文 · 西行寺幽幽子来访 |
| [九层冰室](Tales.html#shop-frost) | `shop demo frost` | 琪露诺 | 蓝莓刨冰 · 9 文 · 大妖精来访 |
| [秋野石烤车](Tales.html#shop-roast) | `shop demo roast` | 秋穰子 | 蜜烤红薯 · 5 文 · 秋静叶来访 |
| [河童水车工房](Tales.html#shop-windup) | `shop demo windup` | 河城荷取 | 发条青蛙 · 32 文 · 洩矢诹访子来访 |
| [多多良伞铺](Tales.html#shop-parasol) | `shop demo parasol` | 多多良小伞 | 蛇目纸伞 · 18 文 · 娜兹玲来访 |
| [森林缝纫间](Tales.html#shop-atelier) | `shop demo atelier` | 爱丽丝 | 缎带布兔 · 25 文 · 雾雨魔理沙来访 |
| [秦心的面摊](Tales.html#shop-masks) | `shop demo masks` | 秦心 | 笑狐面 · 16 文 · 丰聪耳神子来访 |
| [月兔捣饼所](Tales.html#shop-mochi) | `shop demo mochi` | 清兰 | 兔耳年糕 · 7 文 · 八意永琳来访 |
| [念写照相亭](Tales.html#shop-photo) | `shop demo photo` | 姬海棠果 | 即影小照 · 14 文 · 射命丸文来访 |
| [七曜旧书摊](Tales.html#shop-folio) | `shop demo folio` | 帕秋莉 | 星图手札 · 28 文 · 小恶魔来访 |
| [浅滩贝壳铺](Tales.html#shop-pearl) | `shop demo pearl` | 若鹭姬 | 潮音珍珠 · 21 文 · 赤蛮奇来访 |
| [云端安眠铺](Tales.html#shop-dream) | `shop demo dream` | 哆来咪·苏伊特 | 晚安星枕 · 12 文 · 梅露兰来访 |

## 小动物与环境生命

天气取自应用内置的随机天气系统，昼夜和四季跟随本机时间。首次候选等待 35～75 秒，之后间隔 130～260 秒。遇到其他演出、地上有遗留物或没有空地时会顺延。每次一处，约 11 秒，不占人物名额。

动物有各自的步点。兔子落地才换步，蜗牛慢慢挪，鸟会在起落时改变高度。向日葵、蒲公英和星屑菇在原地生长。物种抽取避开上一种，符合条件的熟人在场时，相关权重翻倍。若她身边有空地，她会朝向来客，做一个小动作。没有合适的同伴时，也能在空着的桌角单独出现。物候手帐会记录两种情况，有同伴的相遇还会上报。

| 物种 | 试映 | 出没偏好与示例同伴 |
| --- | --- | --- |
| [铃铛三花](Tales.html#fauna-cat) | `fauna demo cat` | 晴天与黄昏 · 橙 |
| [竹林白兔](Tales.html#fauna-rabbit) | `fauna demo rabbit` | 清晨、雪天 · 因幡帝 |
| [稻荷小狐](Tales.html#fauna-fox) | `fauna demo fox` | 秋日、傍晚 · 八云蓝 |
| [叶笠狸](Tales.html#fauna-tanuki) | `fauna demo tanuki` | 秋夜与微风 · 二岩猯藏 |
| [栗鼠](Tales.html#fauna-squirrel) | `fauna demo squirrel` | 秋日白天 · 秋静叶 |
| [宝探小鼠](Tales.html#fauna-mouse) | `fauna demo mouse` | 夜间与冬天 · 娜兹玲 |
| [稻穗雀](Tales.html#fauna-sparrow) | `fauna demo sparrow` | 白天，清晨最多 · 米斯蒂娅 |
| [信鸦](Tales.html#fauna-crow) | `fauna demo crow` | 白天与起风时 · 射命丸文 |
| [雪鸮](Tales.html#fauna-owl) | `fauna demo owl` | 傍晚至清晨，冬天最多 · 蕾蒂 |
| [幽蓝凤蝶](Tales.html#fauna-butterfly) | `fauna demo butterfly` | 晴朗的春夏白天 · 魂魄妖梦 |
| [灯笼萤](Tales.html#fauna-firefly) | `fauna demo firefly` | 暖季傍晚与夜间 · 莉格露 |
| [赤蜻蛉](Tales.html#fauna-dragonfly) | `fauna demo dragonfly` | 夏秋白天 · 琪露诺 |
| [荷叶雨蛙](Tales.html#fauna-frog) | `fauna demo frog` | 春夏雨天 · 洩矢诹访子 |
| [云池锦鲤](Tales.html#fauna-koi) | `fauna demo koi` | 晴天与雨天 · 若鹭姬 |
| [背灯蜗牛](Tales.html#fauna-snail) | `fauna demo snail` | 雨天，尤其是清晨 · 多多良小伞 |
| [向日葵苗](Tales.html#fauna-sunflower) | `fauna demo sunflower` | 晴朗的夏日白天 · 风见幽香 |
| [星屑菇](Tales.html#fauna-mushroom) | `fauna demo mushroom` | 雨天、秋日与傍晚 · 雾雨魔理沙 |
| [风信蒲公英](Tales.html#fauna-dandelion) | `fauna demo dandelion` | 春日白天，微风最多 · 莉莉白 |

## 播放、保存与开发

- 手动 `demo` 跳过日期、天气与时段，加速演完四幕。只写标为「试映」的新闻，不消耗当天活动，不增加图鉴、收入或印章。`start` 可指定节目并正式记录。每日限次仅用于自动安排。22:30～次日 07:00 暂停自然来访事件，仍可试映。进入勿扰时在演的正式活动会收场。
- `hide` 隐藏人物与所有临时图层，`show` 从原拍继续。自然活动不抢固定阵容、异变、故事和窗口互动。主动点播会暂停进行中的长篇异变，散场后在空闲时继续。工作区变化时收起当前活动，避免道具漂到屏幕外。
- 数据保存在本机 `%LOCALAPPDATA%\DesktopGensokyo\events-v1.json`，与旧版新闻共用存档。新字段缺省为空。保留每店各位客人的累计交易、物种观察次数和活动日期。退出时不会保存正在营业的店、排队名单或桌面坐标。**`news clear` 同时清空新闻、重逢记忆、故事进度、账本、手帐和活动日期。**
- 图层在 `Sprites/Village/Fair`、`Stall`、`Fauna` 下按代号、幕次存放。场景和物证与人物使用独立原点。共 1,520 个 PNG 帧位，含商品、酒盏和方孔钱。部分帧刻意停留。纯绘制代码在相应的 `*Art.cs`，运行时与离线预览共用 `VillageScore` 的座位、交货和举杯节拍。
- 在源码目录运行 `--village` 会重绘这三个目录，`--tales` 重建离线异闻录。手改贴图前先备份。运行 `--test-village` 可单独检查日期、限员、演出、打断、库存、印章、存档兼容与图层释放。它会短暂打开测试窗体，使用独立记录。完整测试 `--test` 也包含这一组。
