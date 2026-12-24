sealed partial class Colony
{
    internal void DisableVillage()=>faunaOn=fairsOn=shopsOn=false;
    string VillageStatus()=>day?.Status??$"物候 {(faunaOn?"开":"关")}　岁时 {(fairsOn?"开":"关")}　市集 {(shopsOn?"开":"关")}";
    string ShopLedger()
    {
        List<string> lines=["行商账本 · 同一位客人每第三份免单"];
        foreach(var s in StallBook.All)
        {
            var b=Ledger.Shops.GetValueOrDefault(s.Key);
            if(b==null || b.Units==0)continue;
            int fan=b.Visits.MaxBy(v=>v.Value).Key;
            lines.Add($"{s.Name}　{b.Units} 份 · 赠 {b.Gifts} · {b.Revenue} 文　常客 {People(fan)} {b.Visits[fan]} 次");
        }
        if(lines.Count==1)lines.Add("还没有生意。输入 shop start dango，等第一位客人接过团子。");
        return string.Join("\n",lines);
    }
    string VillageCommand(string kind,string[] words)
    {
        var arg=words.ElementAtOrDefault(1)??"";
        var key=words.ElementAtOrDefault(2)??"";
        bool current=day!=null && (day is FeastDay?"fair":day is PopUp?"shop":"fauna")==kind;
        if(arg is "on" or "off" or "stop")
        {
            if(current && arg!="on")StopDay();
            if(arg!="stop")
            {
                if(kind=="fair")fairsOn=arg=="on";
                if(kind=="fauna")faunaOn=arg=="on";
                if(kind=="shop")shopsOn=arg=="on";
            }
            return VillageStatus();
        }
        if(arg=="status")return VillageStatus();
        if(kind=="shop")
        {
            if(arg=="ledger")return ShopLedger();
            if(arg=="restock")return (day as PopUp)?.Restock()??"先用 shop start dango 开张";
            if(arg=="guest")return (day as PopUp)?.Invite(this,Roster.Find(key))??"先用 shop start dango 开张";
        }
        if(kind=="fauna" && arg=="book")
            return $"物候手帐　{Ledger.Seen.Count}/{FaunaBook.All.Length}\n"+string.Join("\n",FaunaBook.All.Select(s=>
                $"{s.Name}　{Ledger.Seen.GetValueOrDefault(s.Key)} 次　{ s.When}"));
        if(kind=="fair" && arg=="today")
        {
            var choice=NextFair();
            string tip=!fairsOn?"自动关闭":limit<MaxVisitors?"小阵容，不自动扩席":climate.Quiet?"夜间勿扰":"空闲时入席";
            return $"{localTime:MM-dd dddd}　{choice?.Name??"今日已散席"} · {tip}"+
                (current?"\n"+VillageStatus():"");
        }
        if(arg is "" or "list")
        {
            var title=kind switch {
                "fair"=>"fair demo shrine 品酒 · today 今日安排 · start 正式开席",
                "shop"=>"shop start dango 营业 · guest 角色 预留 · restock 补货 · ledger 账本",
                _=>"fauna demo cat 点播 · start 记入手帐 · book 观察记录"
            };
            var lines=kind switch {
                "fair"=>FairBook.All.Select(f=>$"{f.Key}　{f.Name}　{f.When} · {f.Cast.Length}人"),
                "shop"=>StallBook.All.Select(s=>$"{s.Key}　{s.Name} · {s.Goods} {s.Price} 文"),
                _=>FaunaBook.All.Select(f=>$"{f.Key}　{f.Name} · {f.When}　{People(f.Friends[0])}")
            };
            return VillageStatus()+"\n"+title+"\n"+kind+" demo / start 代号　stop / off / on\n"+string.Join("\n",lines);
        }
        if(!timer.Enabled || pets.Any(p=>p.Held))return "请先 show 恢复桌面并松开角色";
        bool sample=arg!="start";
        if(!sample && climate.Quiet)return "夜间勿扰，仍可使用 "+kind+" demo 试映";
        if(arg is not ("start" or "demo"))key=arg;
        int id=Roster.Find(key);
        var area=Screen.PrimaryScreen!.WorkingArea;
        DayScene scene;
        switch(kind)
        {
            case "fair":
                var fair=key==""?NextFair()??FairBook.Pick(localTime,villageRng):FairBook.All.FirstOrDefault(s=>
                    key==s.Key || key==s.Name || key=="weekend" && s.Key=="shrine")??
                    FairBook.All.FirstOrDefault(s=>s.Cast.Contains(id));
                if(fair==null)return "输入 fair list 查看岁时历";
                if(!FeastDay.Fits(area))return "主屏工作区至少需要 656 × 288";
                scene=new FeastDay(fair,area,sample,false);break;
            case "shop":
                var stall=key==""?StallBook.All[villageRng.Next(StallBook.All.Length)]:StallBook.All.FirstOrDefault(s=>
                    key==s.Key || key==s.Name || key==s.Goods || id==s.Owner);
                if(stall==null)return "输入 shop list 查看摊位";
                if(limit<2)return "店主和客人需要两席，请先输入 limit 2";
                if(!PopUp.Fits(area))return "主屏工作区至少需要 384 × 252";
                scene=new PopUp(stall,area,sample,false,true,sample?1:villageRng.Next(2,5));break;
            default:
                var f=key==""?FaunaBook.Pick(localTime,climate.Reaction,villageRng,[],Ledger.LastAnimal):
                    FaunaBook.All.FirstOrDefault(x=>x.Key==key || x.Name==key)??
                    FaunaBook.All.FirstOrDefault(x=>x.Friends.Contains(id));
                if(f==null)return "输入 fauna list 查看出没偏好";
                if(!Wildlife.Fits(area))return "主屏工作区至少需要 464 × 208";
                scene=new Wildlife(f,area,sample,false,requested:id);break;
        }
        Automatic();ClearSite();BeginDay(scene);
        return VillageStatus()+(scene is FeastDay?$" · 临时上限 {Capacity}，散席后恢复 {limit}":"");
    }
}
