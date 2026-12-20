sealed partial class Colony
{
    void CheckRelays(Action<bool,string> check)
    {
        var all=IncidentSpec.Cross;
        check(all.Length==15 && all.SelectMany(s=>s.Cast).Order().SequenceEqual(Roster.Ids),
            "15 cross-title cases cover all 90 visitors once");
        foreach(int id in Roster.Ids)
        {
            var s=all.Single(t=>t.Cast.Contains(id));
            check(IncidentSpec.Find(People(id))==s && IncidentSpec.Find(Roster.Keys[id].ToLowerInvariant())==s &&
                Execute("incident list "+People(id)).Contains(s.Name),"case by investigator "+People(id));
        }
        foreach(var s in all)
        {
            check(s.Parts.Length==4 && s.Parts.All(p=>p.Brief?.Length>5 && p.Text.Length>15) &&
                Enumerable.Range(0,4).SelectMany(i=>s.Team(i).Both).Distinct().Order().SequenceEqual(s.Cast.Order()),
                "six roles and four independent briefs "+s.Key);
            var cels=new HashSet<string>();
            for(int phase=0;phase<4;phase++)
            {
                var a=s.Parts[phase];var team=s.Team(phase);
                for(int t=0;t<Exchange.Beats;t++)
                foreach(bool other in new[]{false,true})
                {
                    var p=Exchange.Action(a.First,a.Last,t,other,part:a);
                    int id=other?team.Partner:team.Lead;
                    if(Animations.CueFrame(p.pose,p.age*.1,id)>=Sprites.CelCount(id,p.pose))
                        throw new Exception(s.Key+" invalid cue "+id);
                }
                for(int f=0;f<8;f++)
                {
                    string path=TaleCels.Relative(TaleCels.Field(s.Key,phase),f);
                    cels.Add(Convert.ToBase64String(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path))));
                }
                check(s.OnStage(phase,1).SequenceEqual([team.Lead]) && s.OnStage(phase,6).SequenceEqual(team.Both),
                    $"cast limits and cue sheets {s.Key} {phase}");
            }
            check(cels.Count==32,"independent field images "+s.Key);
        }
        var day=new DateTime(2026,12,21,14,0,0);
        void Run(int n)
        {
            for(int t=0;t<n;t++)
            {
                Advance(.1,day);day=day.AddSeconds(.1);
                if(pets.Count>limit && !pets.Any(p=>p.Leaving))throw new Exception("relay over capacity");
            }
        }
        void Until(Func<bool> ready,int max=200)
        {
            for(int k=0;k<max && !ready();k++)Run(1);
            if(!ready())throw new Exception("relay timeout "+Execute("status")+" "+IncidentLog());
        }
        void Seat(params int[] ids)
        {
            Group(ids,true);
            Until(()=>pets.Count==ids.Length && pets.All(p=>ids.Contains(p.Id) && p.Idle && p.F.Age>=.4));
            foreach(var p in pets)p.Remaining=60;
            Automatic();arrival=now+240;nextShow=0;
            if(incident!=null)incident.SearchAt=0;
        }
        var sample=all[0];
        Execute("news clear");Execute("limit 1");Run(1);
        Execute("incident demo "+sample.Key);
        for(int i=0;i<4;i++)
        {
            Until(()=>incident?.Phase==i && incident.Scene!=null);
            check(pets.Count==1 && pets[0].Id==sample.Team(i).Lead && incident!.Scene!.Friend==null,"solo relay "+i);
        }
        Until(()=>incident==null);
        check(gazette.Issues.Count==4 && gazette.Issues.All(b=>b.Category=="试映" && b.Cast.Length==1) &&
            Execute("incident log").Contains("暂无"),"solo briefing does not credit absent partners");
        Execute("limit 6");Execute("incident demo cross");
        check(incident is {Staged:true,Story.Relay:true},"random relay rehearsal");
        Until(()=>incident is {Phase:1,Scene:not null});
        var held=incident!.Scene!.Friend!;
        PickUp(held);
        check(incident==null && fixedCast==null && pets.All(p=>!p.F.OnStage),"grab second visitor after a changeover");
        Execute("limit 2");Seat(sample.Team(0).Both);
        Execute("incident start "+sample.Key);
        var run=incident!;
        Until(()=>run.Scene!=null);
        PickUp(run.Scene!.Lead);
        check(!run.Acted && run.Witnesses.Length==0 && pets.All(p=>!p.F.OnStage),"interruption preserves unseen clue");
        Until(()=>run.Acted);
        check(run.Joint && run.Witnesses.SequenceEqual(sample.Team(0).Both) && gazette.Incident is {Joint:true},
            "joint observation saved while phase is live");
        Execute("incident next");Run(1);
        check(gazette.Issues[0].Detail==sample.Parts[0].Text && run.Phase==1,"observed report uses both abilities");

        // Simulate separate visits without inventing a meeting. Mid-inquiry
        // persistence is round-tripped through a real, isolated archive.
        var duo=sample.Team(1);
        Seat(duo.Partner);run.Elapsed=16;
        Until(()=>run.Witnesses.Length==1);
        check(!run.Acted && run.Witnesses[0]==duo.Partner && run.Needed(duo.Lead) && !run.Needed(duo.Partner),
            "first visitor can be the assistant");
        var file=Path.Combine(Path.GetTempPath(),"gensokyo-relay-"+Guid.NewGuid().ToString("N")+".json");
        try
        {
            var disk=new Gazette(file){ Incident=run.Progress };
            disk.Checkpoint();
            var reopened=new Gazette(file);
            using var copy=new Disturbance(sample,false,reopened.Incident);
            check(copy.Phase==1 && copy.Needed(duo.Lead) && !copy.Needed(duo.Partner) && !copy.Acted,
                "restart retains partial investigation");
            var rnd=new Random(44);
            var seen=new HashSet<string>();
            for(int i=0;i<IncidentSpec.All.Length;i++)
            {
                var draw=reopened.DrawIncident(rnd);seen.Add(draw.Key);
                reopened.Resolved(draw);reopened.Checkpoint();
                reopened=new Gazette(file);
            }
            check(seen.Count==19 && reopened.DrawIncident(rnd).Key!=reopened.LastIncident,
                "no repeat across 19 completions and restarts");
            check(!(run.Progress with{Witnesses=[duo.Lead,duo.Lead]}).Valid &&
                !(run.Progress with{Witnesses=[sample.Solver]}).Valid &&
                !(run.Progress with{Elapsed=9999}).Valid,"reject invalid investigator history");
        }
        finally {File.Delete(file);}
        Seat(duo.Lead);Until(()=>run.Acted);
        Execute("incident next");Run(1);
        var separate=gazette.Issues[0];
        check(separate.Separate && separate.Cast.SequenceEqual([duo.Partner,duo.Lead]) &&
            !Shares(separate,duo.Lead) && separate.Detail.Contains(sample.Parts[1].Brief!),
            "separate inquiries do not create a joint memory");
        Execute("incident next");Run(1);
        check(gazette.Issues[0].Cast.Length==0 && gazette.Issues[0].Detail==sample.Parts[2].Brief &&
            run.Picture().Phase==2,"no fictional witness in unobserved stage");
        Seat(sample.Team(3).Both);
        // Once the coda has started, even a ready pair must stand down.
        run.Elapsed=run.Duration-5;
        Run(1);
        check(run.Scene==null && run.Picture().Phase==3,"no new exchange during coda");
        run.Elapsed=0;run.SearchAt=0;
        Until(()=>run.Acted);
        check(run.Picture().Phase==3 && run.Duration-run.Elapsed<=6,"final investigators release the coda");
        Until(()=>incident==null);
        check(Execute("incident log").Contains(sample.Parts[3].Name) && gazette.LastIncident==sample.Key,
            "relay resolves and logs");
        var legacy=IncidentSpec.All.Single(s=>s.Key=="mist");
        using var oldScene=new Disturbance(legacy,false,new("mist",0,149,true,[9,0]));
        NextIncidentPart(oldScene);
        check(!gazette.Issues[0].Separate && gazette.Issues[0].Cast.SequenceEqual([9,0]),
            "pre-relay archives preserve shared sightings");
        gazette.Incident=null;
    }
}
