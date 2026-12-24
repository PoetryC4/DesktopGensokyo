// A pin stays attached to a particular exposed point on the window.
// Track both ends independently, even after the rider steps off the first one.
readonly record struct LedgePin(Edge Edge, int X)
{
    public Point Feet=>new(X,Edge.Y);
    public bool Follow(List<Edge> visible,out LedgePin moved)
    {
        moved=this;
        var probe=new Body { X=X,Y=Edge.Y,Ground=Edge };
        if(!probe.Follow(visible) || probe.Ground is not Edge e)return false;
        if(probe.X-e.Left<16 || probe.X>e.Right-16)return false;
        moved=new(e,(int)probe.X);
        return true;
    }
}

sealed record LedgeAct(string Key,int Id,string Title,string Caption,int Length,bool Across=false)
{
    public bool Pair=>Across || Key is "gap" or "bridge";
    public static readonly LedgeAct[] All=[
        new("fish",34,"三途川的午休","小町把鱼线垂下窗沿，鱼漂连点三下。收竿时，金鱼带着枚方孔钱跃了上来。",70),
        new("swing",13,"红线上的秋千","爱丽丝打了两枚蝴蝶结，把一块小木板吊在窗沿下。试坐的人正是人偶师自己。",72),
        new("gap",21,"两扇窗只隔一眨眼","紫在两扇窗之间拉开隙间。缎带在这头打结，她已经在那头挥手了。",56),
        new("bridge",39,"河童折叠桥","荷取从包里掏出一座折叠桥，铺好、试走、收回，全程没往窗框里钉一颗钉子。",78),
        ..SoloLedges.All, ..Crossings.All
    ];
}

sealed partial record LedgeRoute(LedgeAct Act, Rectangle Area, LedgePin A, LedgePin B, bool Model)
{
    public Rectangle Field
    {
        get
        {
            var p=A.Feet;var q=B.Feet;
            int top=Math.Min(p.Y,q.Y)-104;
            int lower=Act.Key=="maple"?78:Act.Pair?50:116;
            int left=p.X-(Act.Pair?68:96),right=q.X+(Act.Pair?68:96);
            return Rectangle.FromLTRB(left,top,right,Math.Max(p.Y,q.Y)+lower);
        }
    }

    bool Valid()
    {
        if(!Area.Contains(Field))return false;
        if(!Act.Pair)return true;
        int separation=B.X-A.X;
        if(separation is <112 or >384 || A.Edge.Id==B.Edge.Id)return false;
        if(Act.Key=="bridge")
            return separation<=284 && Math.Abs(A.Edge.Y-B.Edge.Y)<=26 &&
                A.Edge.Right<=B.Edge.Left && A.Edge.Right-A.X<=62 && B.X-B.Edge.Left<=62;
        return Math.Abs(A.Edge.Y-B.Edge.Y)<=160;
    }

    public bool Track(List<Edge> lines,out LedgeRoute updated)
    {
        updated=this;
        if(Model)return true;
        if(!A.Follow(lines,out var a))return false;
        var b=a;
        if(Act.Pair && !B.Follow(lines,out b))return false;
        updated=this with { A=a, B=b };
        return updated.Valid();
    }

    public static LedgeRoute? Choose(LedgeAct act,Rectangle area,List<Edge> lines,Point near,Point[] others,
        bool mock=false,int radius=int.MaxValue)
    {
        if(mock)
        {
            int mid=area.Left+area.Width/2,y=area.Top+area.Height/2;
            int x=act.Pair?mid-92:mid;
            var a=new LedgePin(new(-1,x-66,x+34,y),x);
            int dy=act.Key switch{"gap"=>46,"web"=>28,"maple"=>38,"keys"=>-14,"bolt"=>-12,"frost"=>36,_=>10};
            var b=act.Pair?new LedgePin(new(-2,mid+58,mid+158,y+dy),mid+92):a;
            var content=new LedgeRoute(act,area,a,b,true);
            return content.Valid()?content:null;
        }
        var edges=lines.Where(e=>!e.Floor && e.Id!=0 && e.Left>=area.Left &&
            e.Right<=area.Right && e.Right-e.Left>=72 && e.Y>=area.Top+104 && e.Y<area.Bottom).ToArray();
        LedgeRoute? best=null;
        double cost=double.PositiveInfinity;
        void Consider(LedgePin a,LedgePin b)
        {
            double dist=double.Hypot(a.X-near.X,a.Edge.Y-near.Y);
            if(dist>radius || dist>=cost)return;
            var route=new LedgeRoute(act,area,a,b,false);
            if(!route.Valid())return;
            var path=Rectangle.Union(route.Field,new(near.X-36,near.Y-88,72,88));
            if(others.Any(p=>path.IntersectsWith(new Rectangle(p.X-40,p.Y-92,80,96))))return;
            best=route;cost=dist;
        }
        foreach(var e in edges)
        {
            if(!act.Pair)
            {
                int min=Math.Max(e.Left+32,area.Left+96),max=Math.Min(e.Right-32,area.Right-96);
                if(min>max)continue;
                int x=Math.Clamp(near.X,min,max);
                foreach(int seat in new[]{x,min,max,(min+max)/2})Consider(new(e,seat),new(e,seat));
                continue;
            }
            foreach(var other in edges)
            {
                if(e.Id==other.Id)continue;
                if(act.Key=="bridge")
                {
                    // Leave a visible stretch over open air.
                    if(other.Left-e.Right<32)continue;
                    Consider(new(e,e.Right-40),new(other,other.Left+40));
                }
                else
                {
                    int l=Math.Max(e.Left+32,area.Left+68);
                    int r=Math.Min(e.Right-32,Math.Min(area.Right-68,other.Right-32)-112);
                    if(l>r)continue;
                    int x=Math.Clamp(near.X,l,r);
                    int y=Math.Clamp(x+184,other.Left+32,other.Right-32);
                    Consider(new(e,x),new(other,y));
                }
            }
        }
        return best;
    }

    // Baked holds. The logical foot and the plank always use the same step.
    static readonly int[] SwingX=[0,10,18,26,32,36,36,32,26,18,10,0,-10,-18,-26,-32,-36,-36,-32,-26,-18,-10];
    public Point Swing(int t)
    {
        int down=Math.Clamp(Math.Min(t-9,64-t),0,5);
        int x=SwingX[Math.Clamp(t-15,0,44)%SwingX.Length];
        return new(A.X+x,A.Edge.Y+down*17-x*x/152);
    }

    public Cue At(int t)
    {
        Point p=A.Feet,q=B.Feet;
        Cue Draw(Point f,Pose pose,int start,int face=1,int cel=-1,bool hide=false)
            =>new(f.X,f.Y,face,pose,t-start,cel,hide);
        int Sit(int frame)=>Animations.Info(Pose.Sit).Beats[frame]-'0';
        if(t<4)return Draw(p,Pose.Land,0);
        switch(Act.Key)
        {
            case "fish":
                if(t<12)return Draw(p,Pose.Sit,4,cel:Sit(t-4));
                if(t<46)return Draw(p,Pose.Sit,12,cel:t is 38 or 39?7:t is 26 or 27?6:4);
                if(t<52)return Draw(p,Pose.Shock,46);
                if(t<62)return Draw(p,Pose.Hum,52);
                return Draw(p,Pose.Stand,62);
            case "swing":
                if(t<10)return Draw(p,Pose.Skill,4);
                if(t<15)return Draw(Swing(t),Pose.Approach,10);
                if(t<59)return Draw(Swing(t),Pose.Sit,15,cel:t is 22 or 44?6:t%22<8?4:5);
                if(t<64)return Draw(Swing(t),Pose.Cruise,59);
                return Draw(p,Pose.Wave,64);
            case "gap":
                if(t<16)return Draw(p,Pose.Skill,4);
                if(t<23)return Draw(p,Pose.Think,16);
                if(t<33)return Draw(t<28?p:q,Pose.Idle,23,hide:true);
                if(t<39)return Draw(q,Pose.Look,33,-1);
                return Draw(q,Pose.Wave,39,-1);
            case "bridge":
                if(t<18)return Draw(p,Pose.Trick,4);
                if(t<60)return Draw(LostScore.Between(p,q,t-18,42),Pose.Walk,18);
                if(t<70)return Draw(q,Pose.Skill,60,-1);
                return Draw(q,Pose.Hum,70,-1);
            default:return Act.Across?CrossCue(t):SoloCue(t);
        }
    }
}
