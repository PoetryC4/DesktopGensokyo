// Independent prop pages retain their own footprint and pin on every beat.
static class TaleCels
{
    public static string ErrandKey(string key,int act)=>$"Errand/{key}/{act+1}";
    public static string Field(string key,int phase)=>$"Incident/{key}/{phase+1}";
    public static string Clue(string key)=>$"Incident/{key}/clue";
    static readonly Dictionary<string,(int Count, Size Size, Func<int,Bitmap> Paint)> sources=Make();
    static Dictionary<string,(int,Size,Func<int,Bitmap>)> Make()
    {
        var table=new Dictionary<string,(int,Size,Func<int,Bitmap>)>();
        foreach(var story in ErrandCatalog.All)
            foreach(int act in Enumerable.Range(0,3))
                table.Add(ErrandKey(story.Key,act),(6,new(112,96),f=>ErrandArt.Paint(story.Key,act,f)));
        foreach(var incident in IncidentSpec.All)
        {
            foreach(int phase in Enumerable.Range(0,4))
                table.Add(Field(incident.Key,phase),(8,new(288,168),f=>IncidentArt.Paint(incident.Key,phase,f)));
            table.Add(Clue(incident.Key),(8,new(96,80),f=>IncidentArt.Clue(incident.Key,f)));
        }
        foreach(var page in VillageCels.Pages())
            table.Add(page.Key,(8,page.Size,page.Paint));
        return table;
    }
    public static bool Valid(string key)=>sources.ContainsKey(key) || LostCatalog.All.Any(i=>i.Key==key);
    public static Bitmap ForNews(string key)=>sources.ContainsKey(key)?Read(key,3):ObjectCels.Frame(key,3);
    public static string Relative(string key,int index)=>Path.Combine("Sprites",key,$"{index:00}.png");
    public static Bitmap Read(string key,int index,bool preview=false)
    {
        var definition=sources[key];
        string path=Relative(key,index);
        if(!preview)path=Path.Combine(AppContext.BaseDirectory,path);
        try
        {
            if(File.Exists(path))
            {
                using var png=new Bitmap(path);
                if(png.Size==definition.Size)return new Bitmap(png);
            }
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or ArgumentException){}
        return definition.Paint(index);
    }
    public static void Export(bool villageOnly=false)
    {
        foreach(var (key,spec) in sources)
        {
            if(villageOnly && !key.StartsWith("Village/"))continue;
            Directory.CreateDirectory(Path.Combine("Sprites",key));
            for(int i=0;i<spec.Count;i++)
            {
                using var b=spec.Paint(i);
                if(b.Size!=spec.Size)throw new InvalidDataException(key);
                b.Save(Relative(key,i),System.Drawing.Imaging.ImageFormat.Png);
            }
        }
    }
}

sealed class TaleWindow : Glass
{
    readonly Dictionary<(string,int),Bitmap> pages=[];
    Bitmap? page;
    protected override CreateParams CreateParams
    {
        get {var p=base.CreateParams; p.ExStyle|=0x20; return p;}
    }
    public void Present(string key,int frame,Point anchor,Point pin,Pet? above=null,bool flip=false)
    {
        var slot=(key,flip?~frame:frame);
        if(!pages.TryGetValue(slot,out var next))
        {
            next=TaleCels.Read(key,frame);
            if(flip)next.RotateFlip(RotateFlipType.RotateNoneFlipX);
            pages[slot]=next;
        }
        if(next!=page){page=next;Invalidate();}
        var rect=new Rectangle(anchor.X-pin.X,anchor.Y-pin.Y,next.Width,next.Height);
        if(Bounds!=rect)Bounds=rect;
        if(!Visible)
        {
            Show();
            if(above is {Visible:true})above.RaiseWithoutActivation();
        }
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if(page!=null)PaintPixels(e.Graphics,page,Point.Empty);
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing)foreach(var image in pages.Values)image.Dispose();
        base.Dispose(disposing);
    }
}

// The same small exchange is used for a carried project and an investigation.
// Neither participant is ever moved to join an automatic encounter.
sealed class Exchange(Pet lead,Pet? friend,Pose first,Pose last,string key,bool clue=false,Errand? story=null,IncidentPart? part=null) : IDisposable
{
    public readonly Pet Lead=lead;
    public readonly Pet? Friend=friend;
    readonly TaleWindow layer=new();
    readonly Rectangle area=lead.ScreenArea;
    int beat=-1;
    public const int Beats=36;
    public bool Includes(Pet p)=>Lead==p || Friend==p;
    public bool Intact=>Live(Lead) && (Friend==null || Live(Friend));
    bool Live(Pet p)=>!p.IsDisposed && p.Free && p.ScreenArea==area && (beat<0 || p.F.OnStage);
    static int Grid(double n)=>LostScore.Grid(n);

    public static (Pose pose,int age) Action(Pose first,Pose last,int t,bool other,Errand? story=null,IncidentPart? part=null)
    {
        if(other && part!=null)
        {
            return t switch {<4=>(Pose.Think,t),<8=>(Pose.Look,t-4),<23=>(part.Partner,t-8),
                <34=>(part.Reply,t-23),_=>(Pose.Idle,t-34)};
        }
        if(other && story!=null)
        {
            var reply=story.Response;
            return t switch{<5=>(Pose.Think,t),<9=>(Pose.Look,t-5),<23=>(reply.Offer,t-9),
                <33=>(reply.Parting,t-23),_=>(Pose.Idle,t-33)};
        }
        if(other)return t switch {
            <7=>(Pose.Think,t),<15=>(Pose.Look,t-7),<24=>(first==Pose.Shock?Pose.Shock:Pose.Treasure,t-15),
            <32=>(last==Pose.Yawn?Pose.Yawn:Pose.Wave,t-24),_=>(Pose.Idle,t-32)
        };
        return t switch {<4=>(Pose.Look,t),<18=>(first,t-4),<33=>(last,t-18),_=>(Pose.Idle,t-33)};
    }
    public static int Pass(int beat,double span)
    {
        // On narrow perches leave the whole gap clear of both faces.
        int reach=Math.Clamp((int)(Math.Abs(span)/2)-46,0,10)/2;
        int step=beat switch{<6=>-4,<8=>-2,<10=>0,<12=>2,<21=>4,<23=>2,<25=>0,<27=>-2,_=>-4};
        return 2*Math.Sign(span)*(reach*step/4);
    }
    public static int Page(int beat,bool clue)=>Math.Clamp(beat*(clue?8:6)/Beats,0,clue?7:5);
    public static int Height(int beat)=>beat switch { <3=>-20,<6=>-26,<10=>-30,<23=>-34,<29=>-30,<33=>-26,_=>-20 };
    public void Step(int next)
    {
        if(beat==next)return;
        beat=next;
        int face=Friend==null?(Lead.B.X>area.Left+area.Width/2?-1:1):Math.Sign(Friend.B.X-Lead.B.X);
        void Hold(Pet p,int dir,bool other)
        {
            var a=Action(first,last,beat,other,story,part);
            p.F.PlayCue(new(Grid(p.B.X),Grid(p.B.Y),dir,a.pose,a.age));
        }
        Hold(Lead,face,false);
        if(Friend!=null)Hold(Friend,-face,true);
    }
    public void Present()
    {
        if(beat<0 || !Lead.Visible)return;
        int x=Friend==null?Grid(Lead.B.X)+Lead.B.Direction*46:Grid((Lead.B.X+Friend.B.X)/2);
        if((story!=null || part!=null) && Friend!=null)x+=Pass(beat,Friend.B.X-Lead.B.X);
        int y=Friend==null?Grid(Lead.B.Y):Grid((Lead.B.Y+Friend.B.Y)/2);
        layer.Present(key,Page(beat,clue),new(x,y+Height(beat)),clue?new(48,40):new(56,64));
    }
    public void Hide()=>layer.Hide();
    public void Dispose()
    {
        layer.Dispose();
        if(!Lead.IsDisposed)Lead.F.EndScene();
        if(Friend is { IsDisposed:false })Friend.F.EndScene();
    }
}
