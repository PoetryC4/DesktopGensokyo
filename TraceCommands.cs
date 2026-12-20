sealed partial class Colony
{
    enum TourPart { Source, Visitor, Return }
    sealed class TraceTour(LostItem item,int owner,int finder,Point center,double now)
    {
        public readonly LostItem Item=item;
        public readonly int Owner=owner, Finder=finder;
        public readonly Point Center=center;
        public readonly double Deadline=now+40;
        public TourPart Phase;
        public Point Mark(int id)=>new(Center.X+(id==Owner?-54:146),Center.Y+26);
    }
    TraceTour? demo;
    void EndDemo()
    {
        if(demo==null)return;
        StopFinding();RemoveItem();
        demo=null;fixedCast=null;
        target=RollCrowd();arrival=now+4;
    }
    void DirectDemo()
    {
        if(demo is not { } run)return;
        if(now>run.Deadline){EndDemo();return;}
        if(pets.Any(p=>!p.Idle))return;
        if(run.Phase==TourPart.Source && pets.Count==1 && pets[0].Id==run.Owner)
        {
            var source=pets[0];
            if(source.F.Age<1)return;
            PutItem(run.Item,run.Owner,source.ScreenArea,run.Center,true);
            source.F.Depart();
            fixedCast=[run.Finder];arrival=now+2.8;
            run.Phase=TourPart.Visitor;
        }
        else if(run.Phase==TourPart.Visitor && pets.Count==1 && pets[0].Id==run.Finder &&
            pets[0].F.Age>=.6 && dropped!=null)
        {
            if(!Discover(pets[0],dropped))EndDemo();
        }
        else if(run.Phase==TourPart.Return && pets.Count==2 && pets.All(p=>p.F.Age>=.5))
        {
            if(!Remember(new(localTime,run.Item.Key,run.Owner,run.Finder)))EndDemo();
        }
    }

    string TraceStatus()
    {
        if(demo is { } run)return "拾遗试映 · "+run.Item.Name+" · "+People(run.Owner)+" / "+People(run.Finder);
        if(finding is { } f)return People(f.Finder.Id)+(f.Owner==null?"发现了":"想起了")+f.Token.Item!.Name;
        if(dropped is { } d)return $"{People(d.Owner)}的{d.Item.Name} · 余 {Math.Max(0,Math.Ceiling(d.End-now))} 秒";
        return traces?"拾遗 · 自动开启":"拾遗 · 自动关闭";
    }

    string TraceCommand(string[] tokens)
    {
        string arg=tokens.ElementAtOrDefault(1)??"";
        if(arg=="")return TraceStatus()+"\ntrace list 物品簿　trace demo book 帕秋莉　trace clear / off / on\nmemory 往事　news 文文。新闻";
        if(arg=="list")return string.Join("\n",LostCatalog.All.Select(item=>
            $"{item.Key} {item.Name}　{string.Join("、",item.Owners.Select(People))} → {string.Join("、",item.Replies.Select(r=>People(r.Id)))}"));
        if(arg=="on"){traces=true;return TraceStatus();}
        if(arg is "clear" or "off")
        {
            if(arg=="off")traces=false;
            EndDemo();StopFinding();RemoveItem();
            return TraceStatus();
        }
        if(arg!="demo")return "用法 trace demo book 帕秋莉　输入 trace list 查看名单";
        string? key=tokens.ElementAtOrDefault(2);
        var item=key==null?LostCatalog.All[traceRng.Next(LostCatalog.All.Length)]:
            LostCatalog.All.FirstOrDefault(i=>i.Key==key || i.Name==key);
        if(item==null)return "没有这件物品，输入 trace list 查看名单";
        int finder=tokens.Length<4?item.Replies[0].Id:Roster.Find(tokens[3]);
        if(!item.Replies.Any(r=>r.Id==finder))return "可以让这些角色来发现"+item.Name+"　"+string.Join("、",item.Replies.Select(r=>People(r.Id)));
        if(pets.Any(p=>p.Held))return "请先松开手中的角色";
        if(!timer.Enabled)return "请先输入 show 恢复桌面";
        var area=Screen.PrimaryScreen!.WorkingArea;
        if(area.Width<420 || area.Height<200)return "工作区太小，暂时无法试映";
        int owner=tokens.Length>4?Roster.Find(tokens[4]):item.Owners[traceRng.Next(item.Owners.Length)];
        if(!item.Owners.Contains(owner))return "物品来源可选　"+string.Join("、",item.Owners.Select(People));
        Automatic(); ClearSite(); RemoveItem();
        var point=Snap(new(area.Left+area.Width/2,area.Top+area.Height*2/3));
        demo=new(item,owner,finder,point,now);
        fixedCast=[owner];
        foreach(var actor in Active.Where(p=>p.Id==owner))
        {
            actor.Spawn(cache,demo.Mark(owner));actor.Remaining=60;
        }
        return $"拾遗试映 · {People(owner)}的{item.Name} → {People(finder)}"+(limit<2?" · 上限一人，省略重逢":" · 稍后两人重逢")+"\n演完恢复随机来访。输入 news 看报道。";
    }
}
