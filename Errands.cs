// Done is the number of completed acts, not the act being played.
// The previous archive has no Chapters property and opens with a clean slate.
sealed record Chapter(string Key,int Done,DateTime At)
{
    internal bool Current(DateTime date)=>date>=At && date-At<TimeSpan.FromDays(Done==3?1:7);
}

sealed partial class Colony
{
    sealed class Working(Errand story,int act,bool directed,bool sample)
    {
        public readonly Errand Story=story;
        public readonly bool Directed=directed, Sample=sample;
        public int Act=act;
        public Exchange? Scene;
        public double Elapsed;
        public int[] Cast=>Act==1?[Story.Lead,Story.Friend]:[Story.Lead];
    }
    Working? work;
    bool errands=true;
    double nextWork=12,nextInvitation;
    // At most one completed chapter in each actual visit, including long visits.
    readonly HashSet<Pet> worked=[];
    Chapter? Current(Errand e)=>gazette.Chapters.FirstOrDefault(c=>c.Key==e.Key && c.Current(localTime));

    static bool Shares(Bulletin b,int id)=>!b.Separate && b.Category!="试映" && b.Cast.Length>=2 && b.Cast.Contains(id);
    // A small preference for a familiar face, without increasing step length
    // or making any additional movement decisions.
    double Familiarity(int a,int b)
    {
        if(!errands || climate.Quiet || a==b)return 0;
        if(ErrandCatalog.All.Any(e=>((e.Lead==a && e.Friend==b)||(e.Lead==b && e.Friend==a)) && Current(e)?.Done==1))return 100;
        if(gazette.Memories.Any(m=>m.Active(localTime) && (a==m.Finder && b==m.Owner || b==m.Finder && a==m.Owner)))return 80;
        return gazette.Issues.Any(n=>n.At<=localTime && localTime-n.At<TimeSpan.FromDays(3) &&
            Shares(n,a) && n.Cast.Contains(b))?44:0;
    }

    int ErrandGuest(out Point? spot)
    {
        spot=null;
        if(!errands || !FreeMoment || now<nextInvitation || traceRng.Next(100)>=42)return -1;
        var area=Screen.PrimaryScreen!.WorkingArea;
        // Prefer filling a vacancy for an existing
        // partner elsewhere on screen. Older unfinished work gets a turn.
        foreach(var e in ErrandCatalog.All.Where(e=>Current(e) is {Done:1 or 2})
            .OrderByDescending(e=>Current(e)!.Done==1 && pets.Any(p=>p.Id==e.Lead || p.Id==e.Friend))
            .ThenBy(e=>Current(e)!.At))
        {
            var chapter=Current(e);
            if(chapter is not {Done:1 or 2} || (localTime-chapter.At).TotalSeconds<45)continue;
            int missing=e.Lead;
            if(chapter.Done==1)
            {
                if(limit<2)continue;
                var p=pets.FirstOrDefault(p=>p.Idle && p.ScreenArea==area && p.Remaining>12 &&
                    ((p.Id==e.Lead && !worked.Contains(p)) || p.Id==e.Friend));
                if(p==null)
                {
                    if(pets.Count+2>limit)continue;
                }
                else
                {
                    missing=p.Id==e.Lead?e.Friend:e.Lead;
                    spot=Nearby(Feet(p),area,108);
                    if(!spot.HasValue)continue;
                }
            }
            if(pets.Any(p=>p.Id==missing) || missing==previous){spot=null;continue;}
            nextInvitation=now+(chapter.Done==1 && spot==null?4:20);
            return missing;
        }
        return -1;
    }

    void StageChapter(Working w)
    {
        fixedCast=w.Cast;
        arrival=now+.45;
        w.Elapsed=0;
    }
    void StopErrand()
    {
        var w=work;
        if(w==null)return;
        w.Scene?.Dispose(); work=null;
        if(w.Directed){fixedCast=null;target=RollCrowd();arrival=now+4;}
        nextWork=now+20;
    }
    bool TryChapter(Errand e)
    {
        var previousAct=Current(e);
        int act=previousAct?.Done??0;
        if(act==3 || previousAct!=null && (localTime-previousAct.At).TotalSeconds<45)return false;
        var p=pets.FirstOrDefault(p=>p.Id==e.Lead && p.Idle && p.F.Age>=3 && p.Remaining>6 && !worked.Contains(p));
        if(p==null)return false;
        if(act==1)
        {
            var friend=pets.FirstOrDefault(q=>q.Id==e.Friend && q.Idle && q.Remaining>6);
            if(friend==null || friend.ScreenArea!=p.ScreenArea || Math.Abs(friend.B.X-p.B.X) is <86 or >146 ||
                Math.Abs(friend.B.Y-p.B.Y)>38)return false;
        }
        else
        {
            int side=p.B.X>p.ScreenArea.Left+p.ScreenArea.Width/2?-1:1;
            if(pets.Any(q=>q!=p && Math.Abs(q.B.X-p.B.X-side*46)<60 && Math.Abs(q.B.Y-p.B.Y)<72))return false;
        }
        work=new(e,act,false,false);
        return true;
    }
    bool UpdateErrands(double dt,bool allow)
    {
        if(work==null)
        {
            if(!errands || !allow || now<nextWork)return false;
            nextWork=now+4;
            // Prefer unfinished plans. Roll once for the first chapter per visit.
            foreach(var e in ErrandCatalog.All.OrderBy(e=>Current(e)?.At??DateTime.MaxValue))
            {
                if(!TryChapter(e))continue;
                if(work!.Act!=0 || traceRng.Next(100)<58)break;
                worked.Add(pets.Single(p=>p.Id==e.Lead));work=null;
            }
        }
        if(work is not { } w)return false;
        w.Elapsed+=dt;
        var script=w.Story;
        var act=script.Acts[w.Act];
        if(w.Scene==null)
        {
            if(w.Elapsed>16){StopErrand();return true;}
            if(w.Directed && (pets.Count!=w.Cast.Length ||
                !w.Cast.All(id=>pets.Any(p=>p.Id==id && p.Idle && p.F.Age>=.6))))return true;
            var lead=pets.Single(p=>p.Id==script.Lead);
            var friend=w.Act==1?pets.Single(p=>p.Id==script.Friend):null;
            w.Scene=new Exchange(lead,friend,act.Start,act.End,TaleCels.ErrandKey(script.Key,w.Act),story:script);
            w.Elapsed=0;
        }
        int t=(int)(w.Elapsed*10+1e-7);
        if(!w.Scene.Intact){StopErrand();return true;}
        if(t<Exchange.Beats){w.Scene.Step(t);return true;}
        if(!w.Sample)worked.Add(w.Scene.Lead);
        w.Scene.Dispose(); w.Scene=null;
        gazette.Record(new(localTime,w.Sample?"试映":"日常",act.Name,act.Report,w.Cast,
            TaleCels.ErrandKey(script.Key,w.Act)),chapter:w.Sample?null:new(script.Key,w.Act+1,localTime));
        if(w.Sample && w.Act<2)
        {
            w.Act++;StageChapter(w);
        }
        else
        {
            StopErrand();
            nextWork=now+70; nextShow=Math.Max(nextShow,now+18);
        }
        return true;
    }

    string Journal(int id=-1)
    {
        var rows=new List<string>();
        if(work is { } w)rows.Add($"正在进行 · {w.Story.Name} · 第 {w.Act+1} 幕");
        foreach(var e in ErrandCatalog.All)
        {
            if(id>=0 && e.Lead!=id && e.Friend!=id)continue;
            var c=Current(e);if(c==null)continue;
            string next=c.Done switch {1=>"等下次遇见"+People(e.Friend),2=>"下次来时收尾",_=>"已完成"};
            rows.Add($"{People(e.Lead)} · {e.Name} {c.Done}/3　{next}");
        }
        if(id<0)rows.Add(MemoryStatus());
        else
        {
            foreach(var m in gazette.Memories.Where(m=>m.Active(localTime) && (m.Finder==id || m.Owner==id)))
                rows.Add(People(m.Finder)+" 记得 "+People(m.Owner)+" 的"+m.Item!.Name);
            var familiar=Roster.Ids.Where(i=>Familiarity(id,i)>0).Select(People);
            rows.Add(People(id)+"最近惦记着　"+(familiar.Any()?string.Join("、",familiar):"暂时没有记录"));
        }
        return string.Join("\n",rows);
    }
    string MemoryCommand(string[] tokens)
    {
        string arg=tokens.ElementAtOrDefault(1)??"";
        if(arg=="list")
        {
            string filter=tokens.ElementAtOrDefault(2)??"";
            var selected=filter switch {
                "cross"=>ErrandCatalog.Cross, ""=>ErrandCatalog.All,
                _=>ErrandCatalog.Find(filter) is { } found?[found]:Array.Empty<Errand>()};
            return selected.Length==0?"未找到篇目，试试 memory list 帕秋莉":
                string.Join("\n",selected.Select(e=>$"{e.Key} · {e.Name}　{People(e.Lead)} / {People(e.Friend)}"));
        }
        if(arg=="on"){errands=true;return "已开启自动续篇和熟人偏好";}
        if(arg is "stop" or "off")
        {
            StopErrand();if(arg=="off")errands=false;
            return errands?"本幕收起，之前的进度保留":"已关闭自动续篇和熟人偏好";
        }
        if(arg=="")return Journal()+"\nmemory list　memory demo mushroom　memory step shrine　memory 角色名";
        if(arg is not ("demo" or "step"))
        {
            int id=Roster.Find(arg);
            return id<0?"输入 memory list 查看故事，或 memory 角色名 看近期往事":Journal(id);
        }
        string key=tokens.ElementAtOrDefault(2)??"mushroom";
        var e=arg=="demo" && key=="cross"?ErrandCatalog.Cross[traceRng.Next(ErrandCatalog.Cross.Length)]:
            ErrandCatalog.Find(key);
        if(e==null)return "未找到故事，可直接输入 memory demo 搭档名 或 memory list";
        bool sample=arg=="demo";
        int act=sample?0:Current(e)?.Done??0;
        if(act>=3)return "已经收尾，明天再来。现在可用 memory demo "+e.Key+" 重看";
        if(limit<2 && (sample || act==1))return "中间一幕需要两人，可先输入 limit 2";
        if(!timer.Enabled || pets.Any(p=>p.Held))return "请先 show 恢复桌面并松开角色";
        Automatic(); ClearSite();
        work=new(e,act,true,sample);
        StageChapter(work);
        foreach(var p in Active.Where(p=>fixedCast!.Contains(p.Id)))
        {
            p.Spawn(cache,Spot(p.Id,fixedCast));p.Remaining=60;
        }
        return (sample?"三幕试映 · ":"续写一幕 · ")+e.Name+"　"+e.Acts[act].Name;
    }
}
