sealed partial class Colony
{
    internal static int TestJourneys()
    {
        var log=new List<string>();
        var world=new Colony();
        world.DisableVillage();
        try
        {
            world.CheckJourneys((ok,name)=>{
                if(!ok)throw new InvalidOperationException(name);
                log.Add("PASS "+name);
            });
            return 0;
        }
        catch(Exception ex){log.Add(ex.ToString());return 1;}
        finally {world.ExitThread();File.WriteAllLines("journey-checks.log",log);}
    }

    internal void CheckJourneys(Action<bool,string> check)
    {
        var date=new DateTime(2026,12,20,13,0,0);
        void Run(int beats)
        {
            for(int i=0;i<beats;i++)
            {
                Advance(.1,date);date=date.AddSeconds(.1);
                if(pets.Select(p=>p.Id).Distinct().Count()!=pets.Count || pets.Count>limit && !pets.Any(p=>p.Leaving))
                    throw new Exception("invalid cast");
            }
        }
        void Until(Func<bool> test,int max=320)
        {
            for(int i=0;i<max && !test();i++)Run(1);
            if(!test())throw new Exception("timeout "+Journal()+" "+Execute("status"));
        }
        void CheckArt(string key,int count,Size size)
        {
            var seen=new HashSet<string>();
            for(int i=0;i<count;i++)
            {
                var path=Path.Combine(AppContext.BaseDirectory,TaleCels.Relative(key,i));
                using var png=new Bitmap(path);
                if(png.Size!=size)throw new Exception(path);
                seen.Add(Convert.ToBase64String(File.ReadAllBytes(path)));
            }
            check(seen.Count>=(count==6?6:4),"independent object cels "+key);
        }
        Execute("mode normal");Execute("site off");Execute("trace off");Execute("news clear");
        Execute("memory on");Execute("incident on");Execute("ledge on");
        afterWonder=now+5000;
        Run(1);
        CheckLedges(check);
        check(ErrandCatalog.All.Length==45 && ErrandCatalog.Cross.Length==33 && IncidentSpec.All.Length==19 &&
            LedgeAct.All.Length==20 && LedgeAct.All.Count(e=>e.Pair)==9,"84 tales");
        check(ErrandCatalog.All.SelectMany(e=>new[]{e.Lead,e.Friend}).Order().SequenceEqual(Roster.Ids),
            "all 90 guests have an individual story role");
        check(ErrandCatalog.All.Select(e=>e.Key).Concat(IncidentSpec.All.Select(e=>e.Key))
            .Concat(LedgeAct.All.Select(e=>e.Key)).Distinct().Count()==84,"unique anchors");
        foreach(var id in Roster.Ids)
        {
            var story=ErrandCatalog.All.Single(e=>e.Lead==id || e.Friend==id);
            check(ErrandCatalog.Find(People(id))==story && ErrandCatalog.Find(Roster.Keys[id].ToLowerInvariant())==story &&
                Execute("memory list "+People(id)).Contains(story.Name),"story lookup "+People(id));
        }
        foreach(int span in new[]{86,96,108,146})
        for(int t=0;t<Exchange.Beats;t++)
        {
            int offset=Exchange.Pass(t,span);
            if(offset!=-Exchange.Pass(t,-span) || offset%2!=0 || span/2-Math.Abs(offset)<43)
                throw new Exception("handoff drift");
        }
        check(Exchange.Pass(14,108)>0 && Exchange.Pass(35,108)<0,"hand-off returns to lead");
        Execute("memory demo cross");
        check(work is {Sample:true} && ErrandCatalog.Cross.Contains(work.Story),"cross-title sampling");
        Execute("memory stop");
        check(Execute("memory list cross").Split('\n').Length==33,"cross-title list");
        foreach(string type in new[]{"single","pair"})
        {
            Execute("ledge demo "+type);
            check(reservation is {Model:true} && reservation.Act.Pair==(type=="pair"),"window sampling "+type);
            Execute("ledge stop");
        }
        foreach(var script in ErrandCatalog.All)
        {
            for(int i=0;i<3;i++)CheckArt(TaleCels.ErrandKey(script.Key,i),6,new(112,96));
            Execute("memory demo "+People(script.Friend));
            check(work?.Sample==true && work.Story==script,"rehearsal assembled "+script.Key);
            Until(()=>work==null);
            check(gazette.Chapters.Count==0 && gazette.Issues.Take(3).Select(b=>b.Headline).SequenceEqual(
                script.Acts.Reverse().Select(a=>a.Name)) && gazette.Issues[1].Cast.SequenceEqual([script.Lead,script.Friend]) &&
                fixedCast==null && pets.All(p=>!p.F.OnStage),"three acts without spending memory "+script.Key);
        }
        Execute("news clear");
        Execute("memory step mushroom");Until(()=>work?.Scene!=null);
        Execute("hide");Execute("show");
        using(var other=new Pet(9))PickUp(other);
        check(work?.Scene!=null,"bystander pickup ignored");
        PickUp(work!.Scene!.Lead);Run(2);
        check(work==null && gazette.Chapters.Count==0 && gazette.Issues.Count==0,"interrupted act cannot complete");
        for(int act=1;act<=3;act++)
        {
            Execute("memory step mushroom");
            Until(()=>work==null);
            check(gazette.Chapters.Single().Done==act && gazette.Issues.Count==act &&
                Execute("memory 魔理沙").Contains(act+"/3"),"saved act "+act);
            if(act==1)
            {
                check(Familiarity(7,1)==100 && Familiarity(1,7)==100,"unfinished partner preference");
                Execute("memory demo mushroom");Until(()=>work==null);
                check(gazette.Chapters.Single().Done==1,"demo preserves pending act");
                Execute("limit 1");
                check(Execute("memory step mushroom").Contains("两人") && work==null,"one guest cannot start duet");
                Execute("limit 2");
                Execute("memory step mushroom");Until(()=>work?.Scene?.Friend!=null);
                PickUp(work!.Scene!.Friend!);
                check(gazette.Chapters.Single().Done==1 && work==null && pets.All(p=>!p.F.OnStage),"second actor pickup");
                Execute("news clear");
                gazette.Record(new(localTime,"日常","夜灯","第一幕",[1]),chapter:new("mushroom",1,localTime));
            }
        }
        check(Execute("memory step mushroom").Contains("收尾") && Familiarity(1,7)==44,"cooldown and recent company");
        check(!gazette.Chapters.Single().Current(date.AddDays(1)) &&
            !new Chapter("shrine",1,date).Current(date.AddDays(7)),"completion and pending expiry");
        Execute("memory off");check(Familiarity(1,7)==0,"disable preference");
        Execute("news clear");Execute("memory on");

        // Force only the scheduling opportunity. Do not pin the pair during the act.
        Group([1,7],true);
        Until(()=>pets.Count==2 && pets.All(p=>p.Idle && p.F.Age>=3.1));
        var lead=pets.Single(p=>p.Id==1);var partner=pets.Single(p=>p.Id==7);
        partner.B.X=lead.B.X+108;partner.B.Y=lead.B.Y-36;
        lead.Remaining=partner.Remaining=60;
        worked.Clear();
        gazette.Record(new(localTime,"日常","灯","第一幕",[1]),chapter:new("mushroom",1,localTime));
        Automatic();arrival=now+60;nextShow=0;nextWork=0;
        check(!TryChapter(ErrandCatalog.All[0]),"minimum interval between chapters");
        // The time jump may also redraw the weather. A weather gesture or
        // an unrelated ledge scene would occupy the sole scheduling beat.
        // Hold these inputs constant for this one eligibility assertion.
        climate.SetWeather("sun");ledgePoll=now+1;
        date=date.AddSeconds(50);
        Run(1);check(work is {Directed:false,Act:1,Scene:not null},"natural second act at staggered vacancy");
        climate.SetWeather("auto");
        Until(()=>work==null);
        check(gazette.Chapters.Single().Done==2 && worked.Contains(lead),"only one natural act per visit");
        date=date.AddSeconds(60);Run(1);
        check(!TryChapter(ErrandCatalog.All[0]),"same visit cannot finish the project");
        Execute("memory off");
        foreach(var story in IncidentSpec.All)
        {
            for(int i=0;i<4;i++)CheckArt(TaleCels.Field(story.Key,i),8,new(288,168));
            CheckArt(TaleCels.Clue(story.Key),8,new(96,80));
            Execute("incident demo "+(story.Relay?People(story.Cast[4]):story.Key));
            for(int stage=0;stage<4;stage++)
            {
                Until(()=>incident?.Phase==stage && incident.Scene!=null);
                var team=story.Team(stage);
                check(incident!.Scene!.Lead.Id==team.Lead && incident.Scene.Friend?.Id==team.Partner &&
                    pets.Count==2 && pets.All(p=>p.F.OnStage),"pair "+story.Key+"/"+stage);
                if(stage==1 && story.Relay)
                {
                    Execute("hide");
                    check(!incident.Scenery.Visible && pets.All(p=>!p.Visible),"hide "+story.Key);
                    Execute("show");
                }
            }
            Until(()=>incident==null);
            check(gazette.Issues.Take(4).Reverse().Select((issue,i)=>issue.Cast.SequenceEqual(story.Team(i).Both) &&
                issue.Detail==story.Parts[i].Text && !issue.Separate).All(x=>x),"actual pair credited "+story.Key);
            check(gazette.Issues.Take(4).Select(b=>b.Headline).SequenceEqual(story.Parts.Reverse().Select(p=>p.Name))
                && gazette.LastIncident==null && fixedCast==null && pets.All(p=>!p.F.OnStage),"four short scenes "+story.Key);
        }
        CheckRelays(check);
        Execute("limit 1"); Execute("incident demo mist");Until(()=>incident?.Scene!=null);
        check(pets.Count==1 && pets[0].Id==0,"one-person incident");
        PickUp(pets[0]);
        check(incident==null && fixedCast==null && !pets[0].F.OnStage,"incident pickup releases actor");
        Execute("incident start mist");Run(4);
        check(incident is {Staged:false,Paused:false} && gazette.Incident?.Key=="mist","long episode saved");
        var time=incident!.Elapsed;
        date=date.Date.AddHours(23);Run(10);
        check(incident.Paused && !incident.Scenery.Visible && time==incident.Elapsed,"quiet hours suspend incident");
        date=date.Date.AddDays(1).AddHours(11);
        Execute("ledge demo fish");Run(10);
        check(incident.Paused && incident.Elapsed==time && LedgeBusy,"window takes priority over scenery");
        Execute("ledge stop");Run(2);
        check(!incident.Paused && incident.Elapsed>time,"resume after window act");
        for(int phase=0;phase<4;phase++)
        {
            Execute("incident next");Run(1);
            check(phase<3?gazette.Incident?.Phase==phase+1:incident==null && gazette.Incident==null,"long phase "+phase);
        }
        check(gazette.LastIncident=="mist" && gazette.UntilIncident is >=21600 and <=43200,"six to twelve hours active time");
        gazette.UntilIncident=.05;Run(1);
        check(incident is {Staged:false} && incident.Story.Key!="mist","natural incident never repeats immediately");
        Execute("incident off");Run(2);
        check(incident==null && !incidents && gazette.Incident==null,"incident stop");
        foreach(var a in LedgeAct.All)
        {
            Execute("ledge demo "+People(a.Id));
            Until(()=>ledge is {Landed:true,Beat:>=6});
            check(ledge!.Route.Model && ledge.Overlay.Visible && ledge.Actor.F.OnStage,"window command "+a.Key);
            Execute("hide");check(!ledge.Overlay.Visible,"hide ledge "+a.Key);
            Execute("show");Until(()=>!LedgeBusy);
            check(fixedCast==null && gazette.Issues[0].Headline==a.Title && pets.All(p=>!p.F.OnStage && p.B.Ground==null),
                "release window "+a.Key);
        }
        Execute("ledge demo swing");Until(()=>ledge is {Beat:>=25});
        var rider=ledge!.Actor;
        Execute("ledge drop");check(rider.F.State==Pose.Look && !LedgeBusy,"drop command");
        Run(4);check(rider.F.State==Pose.Shock,"surprise before gravity");
        Run(5);check(rider.F.State==Pose.Fall,"unsupported fall");

        string temp=Path.Combine(Path.GetTempPath(),"gensokyo-archive-"+Guid.NewGuid().ToString("N")+".json");
        try
        {
            File.WriteAllText(temp,"{\"Issues\":[],\"Memories\":[]}");
            var legacy=new Gazette(temp);
            check(legacy.Warning=="" && legacy.Chapters.Count==0 && legacy.Incident==null,"read v0.22 archive");
            legacy.UntilIncident=4321;
            legacy.Incident=new("mist",2,43,true,[0,9]);
            legacy.Record(new(date,"异变","夜","月",[],TaleCels.Clue("night")),chapter:new("moon",2,date));
            var persisted=new Gazette(temp);
            check(persisted.Incident is {Phase:2,Elapsed:43,Witnesses.Length:2} && persisted.UntilIncident==4321 &&
                persisted.Chapters.Single().Done==2 && persisted.Issues.Single().Cast.Length==0,"restart preserves stories and unstaffed reports");
            persisted.Incident=new("mist",9,12,false);persisted.Checkpoint();
            check(new Gazette(temp).Incident==null,"ignore invalid phase");
        }
        finally {File.Delete(temp);}
        Execute("news clear");
        check(gazette.Chapters.Count==0 && gazette.Issues.Count==0,"clear all chapters");
    }
}
