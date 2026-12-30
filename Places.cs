// A location has its own lifetime, independent of the pet that brought it.
// Only decode the cels used by this visit, and release them when it ends.
sealed class PlaceWindow(Landmark place) : Glass
{
    readonly Bitmap?[] cache=new Bitmap?[Landmark.Frames];
    int index=-1;
    protected override CreateParams CreateParams
    {
        get { var p=base.CreateParams; p.ExStyle|=0x20; return p; }
    }
    internal void Display(int frame,List<Pet> pets)
    {
        if(index!=frame)
        {
            if(cache[frame]==null)
            {
                using var png=new Bitmap(Path.Combine(AppContext.BaseDirectory,place.FileName(frame)));
                if(png.Size!=new Size(Landmark.Width,Landmark.Height))throw new InvalidDataException(place.Title);
                cache[frame]=new Bitmap(png);
            }
            index=frame;
            Invalidate();
        }
        if(Visible)return;
        Show();
        // This form has no owner. It must survive the departure of its host.
        foreach(var p in pets)if(p.Visible)p.RaiseWithoutActivation();
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if(index>=0 && cache[index] is Bitmap image)PaintPixels(e.Graphics,image,Point.Empty);
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing)foreach(var image in cache)image?.Dispose();
        base.Dispose(disposing);
    }
}

sealed class PlaceVisit(Landmark place,Point feet,Rectangle area,double start) : IDisposable
{
    public const int Radius=210;
    public const double Reception=3.2;
    public readonly Landmark Place=place;
    public readonly Point Origin=feet;
    public readonly Rectangle Area=area;
    public readonly PlaceWindow Window=new(place){Bounds=Landmark.Bounds(area,feet)};
    readonly HashSet<int> greeted=[];
    double last=double.NegativeInfinity;
    public int Greetings=>greeted.Count;
    public double Remaining(double now)=>start+Place.Seconds-now;
    public bool Near(Point p)=>double.Hypot(p.X-Origin.X,p.Y-Origin.Y)<=Radius;
    public bool Arrive(int id,Point p,double now)
    {
        if(!Place.Welcomes(id) || !Near(p) || !greeted.Add(id))return false;
        last=now;return true;
    }
    public int Frame(double now)
    {
        int edge=(int)(Math.Min(now-start,Remaining(now))*10+1e-7);
        if(edge<Landmark.Wipe)return 2*Landmark.Loop+Math.Max(edge,0);
        if(now-last<Reception)return Landmark.Loop+Math.Min(15,(int)((now-last)*5+1e-7));
        return (int)((now-start)*5+1e-7)%Landmark.Loop;
    }
    public void Dispose()=>Window.Dispose();
}

sealed partial class Colony
{
    internal PlaceVisit? Site { get; private set; }
    bool scenery=true;
    double nextSite;
    Landmark? promised;
    string placeError="";
    static Point Feet(Pet p)=>new((int)Math.Round(p.B.X),(int)Math.Round(p.B.Y));
    void ClearSite()
    {
        if(Site==null)return;
        Site.Dispose(); Site=null;
        nextSite=now+45;
    }
    void OpenSite(Landmark place,Point point,Rectangle area)
    {
        ClearSite();
        placeError="";
        if(!Landmark.Fits(area)){placeError="工作区过小，无法布景";return;}
        Site=new(place,point,area,now);
        RefreshSite();
    }
    void RefreshSite()
    {
        if(Site==null)return;
        if(Site.Remaining(now)<=0 || !Screen.AllScreens.Any(s=>s.WorkingArea==Site.Area))
        {
            ClearSite();
            return;
        }
        if(!timer.Enabled)return;
        try { Site.Window.Display(Site.Frame(now),pets); }
        catch(Exception e) when(e is IOException or ArgumentException or InvalidDataException)
        {
            placeError="场景图无效，请检查 "+Site.Place.FileName(Site.Frame(now));
            ClearSite();
        }
    }
    internal static bool CanOpen(Landmark place,int roll,bool quiet,bool enabled,bool clear) =>
        enabled && clear && !quiet && roll<place.Chance;

    Point ScenicArrival(int id,Point pick)
    {
        var area=Screen.PrimaryScreen!.WorkingArea;
        var force=promised?.Host==id;
        if(force)promised=null;
        if(Landmark.For(id) is { } proposal && Landmark.Fits(area) &&
            (force || CanOpen(proposal,rng.Next(100),climate.Quiet,scenery,Site==null && now>=nextSite)))
        {
            var point=Landmark.Seat(area,pick,pets.Where(p=>p.ScreenArea==area).Select(Feet));
            OpenSite(proposal,point,area);
            return point;
        }
        if(Site is { } location && location.Place.Welcomes(id))
        {
            area=location.Area;
            var seats=pets.Where(p=>p.ScreenArea==area).Select(Feet).ToArray();
            return Landmark.Nearby(area,location.Origin,seats,rng) ?? pick;
        }
        return pick;
    }
    Landmark? LocalAttraction=>Site?.Place;
    string PlaceStatus()
    {
        string mode=scenery?"自动开启":"自动关闭";
        if(promised!=null)return "下一处 · "+promised.Title+" · "+mode;
        if(Site is not { } s)
            return "场景 · "+mode+(placeError!=""?" · "+placeError:nextSite>now?$" · 冷却 {Math.Ceiling(nextSite-now)} 秒":"");
        string visitors=string.Join("、",s.Place.Guests.Select(i=>Roster.Names[i]));
        return $"{s.Place.Title} · 余 {Math.Max(0,Math.Ceiling(s.Remaining(now)))} 秒 · 已迎客 {s.Greetings} 人 · {mode}\n"+
            $"附近优先 · {visitors} · 随机权重 ×{Landmark.Boost}";
    }
    string PlaceCommand(string arg)
    {
        if(arg=="")return PlaceStatus()+"\nsite 角色名或场景名 · site guest 邀客 · site clear 收起 · site off 关闭 · site on 开启\n"+
            string.Join("\n",Landmark.All.Select(l=>$"{Roster.Names[l.Host]}　{l.Title}　{l.Chance}%　{l.Seconds} 秒"));
        if(arg=="on"){scenery=true;return PlaceStatus();}
        if(arg is "off" or "clear")
        {
            if(promised!=null && invited==promised.Host)invited=-1;
            promised=null;placeError="";
            if(arg=="off")scenery=false;
            ClearSite();return PlaceStatus();
        }
        if(arg=="guest")
        {
            if(LocalAttraction is not { } attraction)return "当前没有场景。试试 site 蕾米";
            int guest=climate.Pick(attraction.Guests.Where(i=>pets.All(p=>p.Id!=i)),rng);
            return guest<0?"客人都已在场":Execute("summon "+Roster.Names[guest]);
        }
        var place=Landmark.All.FirstOrDefault(l=>l.Title==arg) ?? Landmark.For(Roster.Find(arg));
        if(place==null)return "仅部分角色能带来场景。输入 site 查看名单";
        if(pets.Any(p=>p.Held))return "请先松开手中的角色";
        var host=pets.FirstOrDefault(p=>p.Id==place.Host && p.Free);
        var area=host?.ScreenArea??Screen.PrimaryScreen!.WorkingArea;
        if(!Landmark.Fits(area))return "工作区过小，无法布景";
        Automatic();
        if(host!=null)
        {
            OpenSite(place,Feet(host),area);
            return PlaceStatus();
        }
        invited=place.Host;promised=place;
        return "下一位 · "+Roster.Names[invited]+" · "+place.Title;
    }
}
