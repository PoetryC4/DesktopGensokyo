using System.Drawing.Imaging;

// One fixed backdrop. Feet are the original arrival point, not a reference to a pet.
sealed record Landmark(int Host,string Title,int Chance,int Seconds,string Welcome,params int[] Guests)
{
    public const int Boost=4;
    public static readonly Landmark[] All = [
        new(9,"红魔馆",45,90,"钟楼拨快指针，大门透出金光，蝙蝠群掠过血月。",8,10,7,6,5),
        new(14,"春告樱",50,72,"枝头扬起一阵花吹雪。",3,4,11,18,19),
        new(0,"博丽神社",35,84,"御札穿过鸟居，几枚钱币打着转落进赛钱箱。",1,20,21,22),
        new(1,"雾雨魔法店",35,76,"星阵在帽檐边旋转，药瓶自己飘离了柜台。",0,6,7,10,13),
        new(19,"白玉楼",40,84,"冥界的幽灵与蝶影齐聚门前。",15,16,17,18,21),
        new(21,"境界隙间",40,68,"瞳孔向两边让开，缝隙里伸出一双招手的猫爪。",12,20,0,19,22),
        new(24,"夜雀食堂",45,80,"夜雀开嗓，烟火和音符从摊头升起。",23,22,19,2,17),
        new(29,"永远亭",40,90,"竹叶间月光流动，玉兔来拜访。",26,27,28,30),
        new(32,"太阳花田",45,78,"一群蝴蝶飞过风车，向日葵追着蝶影转头。",31,14,36,37,13),
        new(34,"三途渡口",35,72,"引魂灯次第亮起，载着幽灵的小舟划过水面。",35,38,18,19),
        new(41,"守矢神社",45,88,"御柱间扬起御币，湖上的青蛙接力跳向神社。",42,43,39,40,33,52),
        new(45,"有顶天",42,76,"桃子落到云海里，注连绳一晃，彩虹从要石两边架起。",44,22,49,0),
        new(50,"地灵殿",48,92,"彩窗里的眼睛循声望去，猫和地狱鸦从门边探头。",51,52,53,46,47,48,49),
        new(57,"圣辇船",40,80,"船头抬起，鼠群沿甲板搬运补给，飞碟绕过船帆。",54,55,56,58,59,60),
        new(59,"命莲寺",45,90,"梵钟敲响，石灯一盏盏亮起，莲花沿参道盛开。",54,55,56,57,58,60,65,71),
        new(62,"三妖精树屋",46,80,"绳梯放下，三盏小灯相继亮起，树梢飞出发光的种子。",63,64,4,3,14,61,87),
        new(70,"神灵庙",43,84,"庙门敞开，十缕小小的愿望沿着石阶飘进门。",65,66,67,68,69,71,72,59,82),
        new(79,"辉针城",45,78,"倒悬的塔楼下落起反向的雨，碗船扬帆渡过云海。",73,74,75,76,77,78,80,0),
        new(81,"外界天台",38,74,"电车穿过晚霞，窗里一盏盏亮起灯，对面天台有个不明飞行物。",61,82,0,1,30,85,53),
        new(85,"梦境通道",42,76,"一头梦鲸背着睡帽浮出云层，吹出小小的彩色梦泡。",81,86,83,84,53,29,72,89),
        new(86,"月之都",45,88,"玉兔点亮拱门，一艘小火箭从塔尖飞向蓝色地球。",83,84,85,87,88,89,27,28)
    ];
    public static Landmark? For(int host) => Array.Find(All,l=>l.Host==host);
    internal const int Width=288, Height=192, Loop=16, Wipe=6, Frames=Loop*2+Wipe;
    public static readonly Stage Canvas=new(Width,Height,144,140,"","");
    public string FileName(int i)=>Path.Combine("Sprites","Places",Roster.Keys[Host],$"{i:00}.png");
    public bool Welcomes(int id)=>Array.IndexOf(Guests,id)>=0;
    public static bool Fits(Rectangle area)=>area.Width>=Width+12 && area.Height>=Height+12;
    // Keep the base under the visitor. At a screen edge the scenery extends inward.
    public static Rectangle Bounds(Rectangle area,Point feet)
    {
        int drift=feet.X<area.Left+area.Width/2 ? 50 : -50;
        int x=Math.Clamp(feet.X-Width/2+drift,area.Left+6,area.Right-Width-6);
        int y=Math.Clamp(feet.Y-170,area.Top+6,area.Bottom-Height-6);
        return new(x,y,Width,Height);
    }
    public static Point Seat(Rectangle area,Point picked,IEnumerable<Point> occupied)
    {
        var scene=Bounds(area,picked);
        // Leave the central feature (front door, tree trunk) visible.
        int x=scene.Left+Width/2, y=scene.Top+170;
        int left=picked.X<x?-1:1;
        foreach(int offset in new[]{left*50,-left*50,left*96,-left*96,0})
        {
            var p=new Point(x+offset,y);
            if(Clear(p,occupied))return p;
        }
        return picked;
    }
    static bool Clear(Point p,IEnumerable<Point> occupied) =>
        occupied.All(q=>Math.Abs(p.X-q.X)>=84 || Math.Abs(p.Y-q.Y)>=96);
    public static Point? Nearby(Rectangle area,Point origin,Point[] occupied,Random random)
    {
        int direction=random.Next(2)==0?-1:1;
        foreach(var (dx,dy) in new[]{(100,0),(94,-32),(0,-102),(0,102),(120,-100),(120,100),(188,0),(48,-174),(48,174)})
        {
            foreach(int sign in new[]{direction,-direction})
            {
                Point p=new(origin.X+sign*dx,origin.Y+dy);
                if(Arrivals.Margin(area,p)>=8 && Clear(p,occupied))return p;
            }
        }
        return null;
    }
    public static void Export()
    {
        foreach(var spot in All)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(spot.FileName(0))!);
            for(int i=0;i<Loop*2;i++)
            {
                using var image=StageArt.Scenery(spot.Host,i);
                image.Save(spot.FileName(i),ImageFormat.Png);
                if(i!=0)continue;
                // A broken, glowing edge unveils the place from the ground up.
                for(int k=0;k<Wipe;k++)
                {
                    using var cut=new Bitmap(Width,Height);
                    for(int y=0;y<Height;y+=2)for(int x=0;x<Width;x+=2)
                    {
                        int edge=(Wipe-k)*Height/(Wipe+1)+((x/2*17+7)%13-6)*2;
                        if(y<edge)continue;
                        var pixel=image.GetPixel(x,y);
                        if(pixel.A==0)continue;
                        if(y-edge<=2)pixel=Color.FromArgb(0xff,0xe9,0xa6);
                        cut.SetPixel(x,y,pixel); cut.SetPixel(x+1,y,pixel);
                        cut.SetPixel(x,y+1,pixel); cut.SetPixel(x+1,y+1,pixel);
                    }
                    cut.Save(spot.FileName(Loop*2+k),ImageFormat.Png);
                }
            }
        }
    }
    public object Preview()=> new {Host,Title,Chance,Seconds,Welcome,Guests,
        frames=Enumerable.Range(0,Frames).Select(i=>"data:image/png;base64,"+Convert.ToBase64String(File.ReadAllBytes(FileName(i))))};
}

static partial class StageArt
{
    public static Bitmap Scenery(int id,int frame)
    {
        var ink=new Ink(Landmark.Canvas,frame);
        switch(id)
        {
            case 9: ink.PlaceScarlet();break;
            case 14: case 19: case 21: ink.PlaceSpring(id);break;
            case 24: case 29: ink.PlaceNight(id);break;
            case 0: case 1: ink.PlaceShrine(id);break;
            case 32: case 34: case 41: ink.PlaceMountain(id);break;
            case 45: case 50: case 57: case 59: ink.PlaceLotus(id);break;
            case 62: case 70: case 79: case 81: case 85: case 86: ink.PlaceDream(id);break;
            default: throw new ArgumentOutOfRangeException(nameof(id));
        }
        return ink.Image;
    }
}
