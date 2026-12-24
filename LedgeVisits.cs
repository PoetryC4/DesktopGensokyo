sealed class LedgeWindow : Glass
{
    Bitmap? art;
    LedgeRoute? last;
    int page=-2;
    protected override CreateParams CreateParams
    {
        get {var p=base.CreateParams;p.ExStyle|=0x20;return p;}
    }
    internal void Display(LedgeRoute route,int beat,Pet speaker)
    {
        if(page!=beat || last!=route)
        {
            // Both pins can move between beats. The artwork is local, so
            // translating the whole scene does not require a new bitmap.
            if(page!=beat || last==null || last.Field.Size!=route.Field.Size ||
                last.A.Edge.Y-last.B.Edge.Y!=route.A.Edge.Y-route.B.Edge.Y)
            {
                art?.Dispose();
                art=LedgeArt.Paint(route,beat);
                Invalidate();
            }
            Bounds=route.Field;page=beat;last=route;
        }
        if(!Visible)Show(speaker);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if(art!=null)PaintPixels(e.Graphics,art,Point.Empty);
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing)art?.Dispose();
        base.Dispose(disposing);
    }
}

sealed class LedgeScene
{
    public readonly Pet Actor;
    public readonly bool Directed;
    public readonly LedgeWindow Overlay=new();
    public LedgeRoute Route {get;private set;}
    readonly Point start;
    readonly int lead;
    double elapsed;
    public int Beat=>(int)(elapsed*10+1e-7)-lead;
    public bool Landed {get;private set;}
    public bool Done=>Beat>=Route.Act.Length;

    public LedgeScene(Pet actor,LedgeRoute route,bool directed)
    {
        Actor=actor;Route=route;Directed=directed;
        start=new(LostScore.Grid(actor.B.X),LostScore.Grid(actor.B.Y));
        lead=(int)Math.Ceiling(double.Hypot(start.X-route.A.X,start.Y-route.A.Edge.Y)/10);
        Apply();
    }
    void Apply()
    {
        if(Beat<0)
        {
            var p=LostScore.Between(start,Route.A.Feet,Beat+lead,lead);
            Actor.F.PlayCue(new(p.X,p.Y,Route.A.X<start.X?-1:1,Pose.Approach,Beat+lead));
            return;
        }
        Landed=true;
        var cel=Route.At(Beat);
        Actor.F.PlayCue(cel);
        // Preserve the exact odd Y of a live top border. On a bridge or
        // swing this point belongs to the prop until the scene releases it.
        var pin=Route.Act.Pair && cel.X==Route.B.X ? Route.B : Route.A;
        Actor.B.Ground=pin.Edge with {Y=cel.Y};
    }

    public bool Step(double dt,List<Edge> lines)
    {
        if(!Route.Track(lines,out var revised))return false;
        int previousBeat=Beat;
        bool moved=revised!=Route;
        Route=revised;
        elapsed+=dt;
        if(!Done && (previousBeat!=Beat || moved))Apply();
        return true;
    }
    public void Present()
    {
        if(Actor.Visible && (Route.Model || Landed))
            Overlay.Display(Route,Math.Max(-1,Beat),Actor);
    }
    public void Close(bool lost=false)
    {
        Overlay.Dispose();
        if(Actor.IsDisposed || !Actor.F.OnStage)return;
        if(lost && Landed)Actor.F.EndChat(true);
        else if(Done && !Route.Model)
        {
            var end=Route.Act.Pair?Route.B:Route.A;
            Actor.B.Ground=end.Edge;
            Actor.B.X=end.X;Actor.B.Y=end.Edge.Y;
            Actor.F.EndChat(false);
        }
        else Actor.F.EndScene();
    }
}

sealed partial class Colony
{
    LedgeScene? ledge;
    LedgeRoute? reservation;
    bool ledgesEnabled=true;
    double ledgePoll=10,ledgeDeadline;
    bool LedgeBusy=>ledge!=null || reservation!=null;
    Point? LedgeEntrance(int id)
    {
        if(reservation is not { } r || r.Act.Id!=id)return null;
        var p=r.A.Feet;
        int sign=p.X<r.Area.Left+r.Area.Width/2?1:-1;
        return new(p.X+sign*48,Math.Max(r.Area.Top+92,p.Y-36));
    }
    string LedgeStatus()
    {
        var route=ledge?.Route??reservation;
        if(route==null)return ledgesEnabled?"窗沿 · 自动开启":"窗沿 · 自动关闭";
        return (route.Model?"模拟窗沿":"真实窗沿")+" · "+route.Act.Title+(ledge==null?" · 入场中":"");
    }
    void HideLedges()=>ledge?.Overlay.Hide();
    void StopLedges()=>CloseLedges(false);
    void CloseLedges(bool lost)
    {
        bool directed=reservation!=null || ledge?.Directed==true;
        if(ledge!=null)
        {
            ledge.Close(lost);
            ledge=null;
            nextShow=Math.Max(now+12,nextShow);
            ledgePoll=now+rng.Next(95,161);
        }
        reservation=null;
        if(directed)
        {
            fixedCast=null;target=RollCrowd();arrival=now+4;
        }
    }
    void PresentLedges()
    {
        if(timer.Enabled)ledge?.Present();
    }
    bool UpdateLedges(double dt,bool allow)
    {
        if(ledge!=null)
        {
            var p=ledge.Actor;
            var r=ledge.Route;
            if(p.IsDisposed || !p.Free || !p.F.OnStage || p.ScreenArea!=r.Area)
            {
                CloseLedges(false);
                return true;
            }
            if(!ledge.Step(dt,cache))
            {
                CloseLedges(true);
                return true;
            }
            if(ledge.Done)
            {
                gazette.Record(new(localTime,r.Model?"试映":"窗沿",r.Act.Title,r.Act.Caption,[p.Id]));
                CloseLedges(false);
            }
            return true;
        }
        if(reservation is { } pending)
        {
            if(now>ledgeDeadline || pets.Any(p=>p.Id==pending.Act.Id && p.Held) ||
                !pending.Track(cache,out var current))
            {
                CloseLedges(false);
                return true;
            }
            reservation=current;
            if(pets.Count==1 && pets[0].Id==current.Act.Id && pets[0].Idle)
            {
                var p=pets[0];
                if(p.ScreenArea!=current.Area || double.Hypot(p.B.X-current.A.X,p.B.Y-current.A.Edge.Y)>340)
                {
                    CloseLedges(false);
                    return true;
                }
                ledge=new LedgeScene(p,current,true);
                reservation=null;
            }
            return true;
        }
        if(!allow || !ledgesEnabled || climate.Quiet || now<ledgePoll || now<nextShow || fixedCast!=null ||
            request!=null || preview!=null || pets.Any(p=>p.F.Busy || p.Held))return false;
        ledgePoll=now+7;
        foreach(var p in pets)
        {
            if(p.Remaining<13 || p.F.DisplayPose is not (Pose.Idle or Pose.Stand))continue;
            var act=LedgeAct.All.FirstOrDefault(a=>a.Id==p.Id);
            if(act==null || rng.Next(100)>=26)continue;
            var other=pets.Where(q=>q!=p).Select(Feet).ToArray();
            var route=LedgeRoute.Choose(act,p.ScreenArea,cache,Feet(p),other,radius:216);
            if(route==null)continue;
            ledge=new LedgeScene(p,route,false);
            return true;
        }
        return false;
    }

    string LedgeCommand(string[] tokens)
    {
        string key=tokens.ElementAtOrDefault(1)??"";
        switch(key)
        {
            case "stop":StopLedges();return "窗沿演出已收起";
            case "on":ledgesEnabled=true;return "已开启自动窗沿互动";
            case "off":ledgesEnabled=false;StopLedges();return "已关闭自动窗沿互动，仍可点播";
            case "drop":
                if(ledge is not {Landed:true})return "等角色站上窗沿后再试 ledge drop";
                if(!ledge.Route.Model && ledge.Actor.B.Ground is Edge pin)
                {
                    var r=ledge.Route;
                    ledge.Actor.F.DroppedEdge=pin.Id==r.B.Edge.Id?r.B.Edge:r.A.Edge;
                }
                CloseLedges(true);
                return "支撑已抽走，角色将在原地惊讶后下坠";
        }
        bool mock=key=="demo";
        if(mock)key=tokens.ElementAtOrDefault(2)??"fish";
        int named=Roster.Find(key);
        var act=LedgeAct.All.FirstOrDefault(a=>a.Key==key || a.Title==key) ??
            LedgeAct.All.FirstOrDefault(a=>a.Id==named);
        if(mock && key is "single" or "pair")
        {
            var pool=LedgeAct.All.Where(a=>a.Pair==(key=="pair")).ToArray();
            act=pool[rng.Next(pool.Length)];
        }
        if(act==null)return LedgeStatus()+"　ledge demo 角色名 / single / pair\n"+
            string.Join("\n",LedgeAct.All.Select(a=>$"ledge {a.Key}　{People(a.Id)} · {a.Title}"+(a.Pair?"（双窗）":"")))+
            "\n无合适窗沿时使用模拟窗沿。ledge demo bridge 强制模拟，ledge drop 抽走支撑，ledge on / off / stop";
        if(!timer.Enabled)return "先输入 show 恢复桌面";
        if(pets.Any(p=>p.Held))return "请先松开手中的角色";
        var area=Screen.PrimaryScreen!.WorkingArea;
        var center=new Point(area.Left+area.Width/2,area.Top+area.Height/2);
        cache=Desktop.Scan();scanTime=now;
        var chosen=mock?null:LedgeRoute.Choose(act,area,cache,center,[]);
        chosen??=LedgeRoute.Choose(act,area,[],center,[],mock:true);
        if(chosen==null)return "工作区太小，暂时无法试映";
        Automatic(); ClearSite();
        fixedCast=[act.Id];
        reservation=chosen;
        ledgeDeadline=now+12;
        foreach(var p in Active.Where(p=>p.Id==act.Id))
        {
            p.Spawn(cache,LedgeEntrance(p.Id));
            p.Remaining=60;
        }
        return (!mock && chosen.Model?"未找到合适的主屏窗沿，改用":"")+LedgeStatus()+"。输入 ledge drop 可抽走支撑";
    }
}
