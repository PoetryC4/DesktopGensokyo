sealed partial class Colony
{
    Dropped? dropped;
    LostScene? finding;
    int itemSide;
    double nextDrop, nextLook, nextNudge;
    bool traces=true;
    readonly Random traceRng=new();
    static bool Nestled(Point a,Point b)=>Math.Abs(a.X-b.X)<80 && Math.Abs(a.Y-b.Y)<94;
    static Point Snap(Point p)=>new(LostScore.Grid(p.X),LostScore.Grid(p.Y));
    internal Dropped? LeftBehind=>dropped;
    internal LostScene? Encounter=>finding;
    internal Gazette Archive=>gazette;
    bool FreeMoment=>QuietTable && dropped==null && now>=nextShow && pets.All(p=>!p.F.Busy && !p.Held);
    bool QuietTable=>day==null && work==null && !LedgeBusy && incident==null && !climate.Quiet && !stories.Playing && visit==null && request==null &&
        fixedCast==null && preview==null && Site==null && finding==null && gathering==null && wonder==null;
    static string People(int i)=>Roster.Names[i];

    void RemoveItem()
    {
        dropped?.Dispose();dropped=null;
    }
    void StopFinding()
    {
        if(finding!=null){finding.Stop();finding=null;nextLook=now+4;}
    }
    void DisplayItem()
    {
        if(dropped is not { } d)return;
        if(!timer.Enabled || day!=null || LedgeBusy || work!=null || IncidentBusy || preview!=null || request!=null || stories.Playing || visit!=null ||
            demo==null && (fixedCast!=null || Site!=null))
        {
            if(d.Window.Visible)d.Window.Hide();
            return;
        }
        if(finding is { Owner:null, Beat:>=0 } play)
        {
            var offset=LostScore.Lift(d.Item.Key,play.Beat);
            d.Window.Display(LostScore.Prop(play.Beat),new(d.Center.X-itemSide*offset.x,d.Center.Y-offset.y));
        }
        else d.Show(now);
    }
    void PutItem(LostItem item,int owner,Rectangle area,Point point,bool directed)
    {
        RemoveItem();
        dropped=new(item,owner,area,point,now,directed?50:traceRng.Next(100,181));
        nextDrop=now+90;nextLook=now+3.5;nextNudge=now+1.6;
        gazette.Record(new(localTime,directed?"试映":"拾遗",item.Name+"留在了原地",
            People(owner)+item.Left,[owner],item.Key));
    }

    void TryLeave(Pet p)
    {
        if(!traces || dropped!=null || !QuietTable || now<nextDrop || p.Held ||
            p.F.Busy || p.F.Seated || pets.Any(q=>q!=p && q.F.Busy))return;
        var list=LostCatalog.All.Where(t=>t.Owners.Contains(p.Id)).ToArray();
        if(list.Length==0 || traceRng.Next(100)>=(lively?64:limit<=3?36:50))return;
        Rectangle a=p.ScreenArea;
        var feet=Feet(p);
        int side=feet.X<a.Left+a.Width/2?1:-1;
        foreach(int sign in new[]{side,-side})
        {
            if(a.Height<126)continue;
            var center=Snap(new(feet.X+sign*42,Math.Clamp(feet.Y-26,a.Top+74,a.Bottom-32)));
            if(!a.Contains(new Rectangle(center.X-56,center.Y-72,112,96)))continue;
            if(pets.Any(q=>q!=p && Nestled(new Point(center.X,center.Y+26),Feet(q))))continue;
            PutItem(list[traceRng.Next(list.Length)],p.Id,a,center,false);
            break;
        }
    }

    bool EmptySpot(Point point,Rectangle area,Pet? except=null)
    {
        if(Arrivals.Margin(area,point)<4)return false;
        foreach(var p in pets)
        {
            if(p==except)continue;
            var end=p.F.MeetingPoint;
            if(Nestled(point,Feet(p)) || Nestled(point,new((int)end.x,(int)end.y)))return false;
        }
        return true;
    }
    Point? Nearby(Point origin,Rectangle area,int distance)
    {
        int sign=origin.X<area.Left+area.Width/2?1:-1;
        foreach(int side in new[]{sign,-sign})
        foreach(int dy in new[]{0,-36,36})
        {
            var pt=Snap(new(origin.X+side*distance,origin.Y+dy));
            if(EmptySpot(pt,area))return pt;
        }
        return null;
    }

    // A nudge can only choose who fills an existing vacancy. It cannot
    // displace a guest, enlarge the cast, or override a requested visit.
    int TraceGuest(out Point? spot)
    {
        spot=null;
        if(!traces || !QuietTable || now<nextNudge || traceRng.Next(100)>=45)return -1;
        var area=Screen.PrimaryScreen!.WorkingArea;
        bool Absent(int id)=>id!=previous && pets.All(p=>p.Id!=id);
        if(dropped is { } d && d.Area==area && d.End-now>12 && !pets.Any(p=>p.ScreenArea==area && !p.Leaving &&
            double.Hypot(p.B.X-d.Center.X,p.B.Y-d.Center.Y)<228 && d.Item.Replies.Any(r=>r.Id==p.Id)))
        {
            var choices=d.Item.Replies.Where(r=>Absent(r.Id)).ToArray();
            if(choices.Length>0)
            {
                spot=Nearby(new(d.Center.X,d.Center.Y+26),area,144);
                if(spot.HasValue){nextNudge=now+35;return choices[traceRng.Next(choices.Length)].Id;}
            }
        }
        foreach(var note in gazette.Memories)
        {
            if(!note.Active(localTime) || (localTime-note.At).TotalSeconds<45)continue;
            var friend=pets.FirstOrDefault(p=>(p.Id==note.Finder || p.Id==note.Owner) && p.Idle &&
                p.ScreenArea==area && p.Remaining>11);
            if(friend==null)continue;
            int next=friend.Id==note.Finder?note.Owner:note.Finder;
            if(!Absent(next))continue;
            spot=Nearby(Feet(friend),area,100);
            if(spot.HasValue){nextNudge=now+45;return next;}
        }
        return -1;
    }

    bool Discover(Pet p,Dropped d)
    {
        if(!p.Idle || p.ScreenArea!=d.Area || !d.Item.Replies.Any(r=>r.Id==p.Id))return false;
        var from=Feet(p);
        itemSide=from.X>d.Center.X?-1:1;
        var to=Snap(new(d.Center.X-itemSide*46,d.Center.Y+26));
        if(double.Hypot(from.X-to.X,from.Y-to.Y)>204 || !EmptySpot(to,d.Area,p))return false;
        for(int j=1;j<12;j++)if(!EmptySpot(LostScore.Between(from,to,j,12),d.Area,p))return false;
        var token=new Keepsake(localTime,d.Item.Key,d.Owner,p.Id);
        finding=new(p,null,token,to,now);
        finding.Step(now,itemSide);
        return true;
    }
    bool Remember(Keepsake note)
    {
        var a=pets.FirstOrDefault(p=>p.Id==note.Owner && p.Idle);
        var b=pets.FirstOrDefault(p=>p.Id==note.Finder && p.Idle);
        if(a==null || b==null || a.ScreenArea!=b.ScreenArea || Math.Abs(a.B.Y-b.B.Y)>54 ||
           Math.Abs(a.B.X-b.B.X) is <76 or >176)return false;
        finding=new(b,a,note,Snap(Feet(b)),now);
        finding.Step(now,0);
        return true;
    }
    void FinishFinding(LostScene scene)
    {
        bool directed=demo!=null;
        var note=scene.Token with {At=localTime};
        var item=note.Item!;
        bool reunion=scene.Owner!=null;
        var title=reunion?item.Key switch {
            "book" when note.Finder==7=>"今天起，借书要有借书证",
            "thread"=>"再遇三妖精，这次有准备",
            _=>"再相逢，聊起了"+item.Name
        }:item.Key switch {
            "book" when note.Finder==7=>"借书条上，多了两个字",
            "ice" when note.Finder==30=>"冰晶遇上了不死鸟",
            "skewer"=>"空盘旁的最后一根团子签",
            "thread"=>"三妖精的绊线等来了谁？",
            "mask"=>"今天，面具是什么表情？",
            "coin"=>"这枚赛钱会落到哪儿？",
            "gear"=>"河童机器忽然冒烟了",
            "letter"=>"遗落的信，谁来拆？",
            _=>item.Name+"有了下落"
        };
        var text=People(note.Finder)+(reunion ?
            scene.Reply.Memory.Replace("{0}",People(note.Owner)) : scene.Reply.Story);
        gazette.Record(new(localTime,directed?"试映":reunion?"重逢":"拾遗",title,text,
            [note.Finder,note.Owner],note.Key),!directed && !reunion ? note:null,
            !directed && reunion ? scene.Token:null);
        if(!reunion)RemoveItem();
        StopFinding();
        nextLook=now+24; nextShow=Math.Max(nextShow,now+12);
        if(demo is { } run)
        {
            if(reunion || limit<2)EndDemo();
            else
            {
                run.Phase=TourPart.Return;
                fixedCast=[note.Owner,note.Finder];
                arrival=now+1.2;
            }
        }
    }

    // Called before visits and plays. Presentation is sampled separately
    // on the same display clock as the actors.
    bool UpdateTraces()
    {
        if(dropped is { } d && (now>=d.End && finding==null ||
            !Screen.AllScreens.Any(s=>s.WorkingArea==d.Area)))
        {
            if(finding?.Owner==null)StopFinding();
            RemoveItem(); if(demo!=null)EndDemo();
        }
        if(finding is { } scene)
        {
            if(!scene.Intact){StopFinding();if(demo!=null)EndDemo();}
            else if(!scene.Step(now,itemSide))FinishFinding(scene);
            return true;
        }
        if(demo!=null){DirectDemo();return true;}
        if(!traces || !QuietTable || now<nextLook || now<nextShow || pets.Any(p=>p.F.Busy))return false;
        nextLook=now+1;
        if(dropped is { } current && current.End-now>7)
            foreach(var p in pets.Where(p=>p.Remaining>7))
                if(Discover(p,current))return true;
        foreach(var note in gazette.Memories)
            if(note.Active(localTime) && (localTime-note.At).TotalSeconds>=45 &&
                pets.All(p=>p.Remaining>5) && Remember(note))return true;
        return false;
    }
}
