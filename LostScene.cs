// The game world and preview share these holds. Coordinates refer to the
// centre of the prop or to an actor's feet, never to the overlay rectangle.
static class LostScore
{
    public const int Discovery=34, Reunion=36;
    public static int Rest(int beat) => beat switch {
        <2=>0, <4=>1, <6=>2, _=>(beat%57) switch { 36 or 37=>4,38 or 39 or 40=>5,41 or 42=>4,_=>3 }
    };
    public static int Prop(int t)=>t switch {
        <5=>3,<9=>4,<12=>6,<16=>7,<21=>8,<26=>9,<29=>10,<31=>11,_=>-1
    };
    public static (int x,int y) Lift(string key,int t)
    {
        int k=Math.Clamp(t-4,0,5);
        int bounce=t is 12 or 13 ? 4 : t is 14 or 15 ? 2 : 0;
        return key switch {
            "thread"=>(0,0),
            "gear" or "ice"=>(k*2,bounce),
            "feather" or "leaf" or "letter"=>(k*4+(t is >=14 and <19 ? 4:0),k*3+bounce),
            _=>(k*4,k*2+bounce)
        };
    }
    public static (Pose pose,int age) React(LostReply r,int t)=>t switch {
        <5=>(Pose.Look,t), <17=>(r.First,t-5), <31=>(r.Last,t-17), _=>(Pose.Idle,t-31)
    };
    public static (Pose pose,int age) Recall(LostReply r,bool finder,int t)
    {
        bool prank=r.First is Pose.Shock or Pose.Swing or Pose.Shiver;
        if(finder)return t switch {
            <6=>(Pose.Look,t), <15=>(r.First,t-6), <23=>(Pose.Think,t-15), <33=>(r.Last,t-23),_=>(Pose.Idle,t-33)
        };
        return t switch {
            <9=>(Pose.Idle,t), <17=>(prank ? Pose.Shock:Pose.Look,t-9),
            <26=>(prank ? Pose.Think:Pose.Wave,t-17), <33=>(Pose.Hum,t-26),_=>(Pose.Idle,t-33)
        };
    }
    public static int Grid(double x)=>2*(int)Math.Round(x/2);
    public static Point Between(Point a,Point b,int step,int steps)
    {
        if(steps<=0 || step>=steps)return b;
        return new(a.X+Grid((b.X-a.X)*step/(double)steps),a.Y+Grid((b.Y-a.Y)*step/(double)steps));
    }
}

sealed class LostWindow(string key) : Glass
{
    readonly Bitmap?[] images=new Bitmap?[12];
    int frame=-1;
    protected override CreateParams CreateParams
    {
        get {var p=base.CreateParams;p.ExStyle|=0x20;return p;}
    }
    public void Display(int index,Point center)
    {
        if(index<0){if(Visible)Hide();return;}
        Bounds=new(center.X-56,center.Y-72,112,96);
        if(frame!=index)
        {
            images[index]??=ObjectCels.Frame(key,index);
            frame=index;Invalidate();
        }
        if(!Visible)Show();
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if(frame>=0 && images[frame] is Bitmap b)PaintPixels(e.Graphics,b,Point.Empty);
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing)foreach(var b in images)b?.Dispose();
        base.Dispose(disposing);
    }
}

sealed class Dropped(LostItem item,int owner,Rectangle area,Point point,double at,double duration) : IDisposable
{
    public readonly LostItem Item=item;
    public readonly int Owner=owner;
    public readonly Rectangle Area=area;
    public readonly Point Center=point;
    public readonly double Start=at, End=at+duration;
    public readonly LostWindow Window=new(item.Key);
    public void Show(double now)
    {
        int f=now>=End-.4 ? (now>=End-.2?11:10) : LostScore.Rest((int)((now-Start)*10+1e-6));
        Window.Display(f,Center);
    }
    public void Dispose()=>Window.Dispose();
}

// Claim the actor first. No memory is committed until the last beat,
// so a drag, a display change or a command can always cancel the action.
sealed class LostScene
{
    public readonly Pet Finder;
    public readonly Pet? Owner;
    public readonly Keepsake Token;
    public readonly LostReply Reply;
    public readonly Rectangle Area;
    readonly Point from,to,other;
    readonly int face,lead;
    readonly double start;
    int last=-1;
    public int Beat=>last-lead;
    public bool Intact => Live(Finder) && (Owner==null || Live(Owner));
    bool Live(Pet actor)=>!actor.IsDisposed && actor.Free && actor.F.OnStage && actor.ScreenArea==Area;
    public LostScene(Pet p,Pet? previous,Keepsake note,Point target,double now)
    {
        Finder=p; Owner=previous; Token=note; Reply=note.Reply!;
        Area=p.ScreenArea; start=now;
        Point Feet(Pet a)=>new(LostScore.Grid(a.B.X),LostScore.Grid(a.B.Y));
        from=Feet(p); to=target; other=previous==null ? default:Feet(previous);
        face=(previous==null ? to.X>=from.X : other.X>=to.X)?1:-1;
        lead=(int)Math.Ceiling(double.Hypot(to.X-from.X,to.Y-from.Y)/9);
    }
    public bool Step(double now,int side)
    {
        int beat=(int)((now-start)*10+1e-7);
        if(beat==last)return true;
        int t=beat-lead;
        if(t>=(Owner==null?LostScore.Discovery:LostScore.Reunion))return false;
        last=beat;
        void Act(Pet actor,Point p,int direction,(Pose pose,int age) act)=>
            actor.F.PlayCue(new(p.X,p.Y,direction,act.pose,act.age));
        if(t<0)
        {
            Act(Finder,LostScore.Between(from,to,beat,lead),face,(Pose.Cruise,beat));
            return true;
        }
        if(Owner==null)Act(Finder,to,side,LostScore.React(Reply,t));
        else
        {
            Act(Finder,to,face,LostScore.Recall(Reply,true,t));
            Act(Owner,other,-face,LostScore.Recall(Reply,false,t));
        }
        return true;
    }
    public void Stop()
    {
        if(!Finder.IsDisposed)Finder.F.EndScene();
        if(Owner is { IsDisposed:false })Owner.F.EndScene();
    }
}
