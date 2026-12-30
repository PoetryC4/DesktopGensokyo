sealed record IncidentProgress(string Key,int Phase,double Elapsed,bool Acted,int[]? Witnesses=null,bool Joint=false)
{
    [System.Text.Json.Serialization.JsonIgnore]
    public bool Valid
    {
        get
        {
            if(Phase is <0 or >3 || !double.IsFinite(Elapsed) || Elapsed<0)return false;
            var story=IncidentSpec.All.FirstOrDefault(e=>e.Key==Key);
            if(story==null || Elapsed>Disturbance.Length(story,Phase)+5)return false;
            var ids=Witnesses??[];
            if(ids.Length>2 || ids.Distinct().Count()!=ids.Length || ids.Any(i=>!story.Cast.Contains(i)))return false;
            return !story.Relay || ids.All(story.Team(Phase).Includes) && Acted==(ids.Length==2) && (!Joint || Acted);
        }
    }
}

sealed class Disturbance(IncidentSpec story,bool staged,IncidentProgress? resume=null) : IDisposable
{
    public readonly IncidentSpec Story=story;
    public readonly bool Staged=staged;
    public int Phase=resume?.Phase??0;
    public double Elapsed=resume?.Elapsed??0;
    public bool Acted=resume?.Acted??false;
    public int[] Witnesses=resume?.Witnesses??[];
    public bool Joint=resume?.Joint??false;
    public bool Paused;
    public double SceneAge, SearchAt, Waiting;
    public Exchange? Scene;
    public readonly TaleWindow Scenery=new();
    public static double Length(IncidentSpec spec,int phase)=>spec.Relay?
        phase switch{0=>150,1=>270,2=>300,_=>96}:phase switch{0=>150,1=>360,2=>300,_=>6};
    public double Duration=>Staged?4.2:Length(Story,Phase);
    public Investigators Team=>Story.Team(Phase);
    public bool Needed(int id)=>!Acted && Team.Includes(id) && !Witnesses.Contains(id);
    public IncidentProgress Progress=>new(Story.Key,Phase,Elapsed,Acted,Witnesses,Joint);
    public static int Frame(int phase,double elapsed,double length)
    {
        if(phase==3)return Math.Clamp((int)(elapsed*8/length),0,7);
        return (int)(elapsed*(length<10?4:1.6))%8;
    }
    public (int Phase,int Frame) Picture()
    {
        if(!Staged && Story.Relay && Phase==3)
        {
            // While the last two visitors assemble, loop the investigation
            // backdrop. Only the six-second coda plays the resolution frames.
            double coda=Elapsed-(Duration-6);
            return coda<0?(2,Frame(2,Elapsed,300)):(3,Frame(3,coda,6));
        }
        return (Phase,Frame(Phase,Elapsed,Duration));
    }
    public void StopAct()
    {
        Scene?.Dispose();Scene=null;
    }
    public void Hide(){Scenery.Hide();Scene?.Hide();}
    public void Dispose(){StopAct();Scenery.Dispose();}
}

sealed partial class Colony
{
    Disturbance? incident;
    bool incidents=true;
    double nextJournalSave=60;
    bool DirectingIncident=>incident?.Staged==true;
    bool IncidentBusy=>DirectingIncident || incident?.Scene!=null;
    bool OtherVisit=>stories.Playing || finding!=null || demo!=null || wonder!=null || wish!=null ||
        visit!=null || request!=null || fixedCast!=null || Site!=null || work!=null || LedgeBusy || gathering!=null;
    void SaveIncident()
    {
        if(!DirectingIncident)gazette.Incident=incident?.Progress;
        gazette.Checkpoint();nextJournalSave=now+60;
    }
    void EndIncident(bool finished=false)
    {
        if(incident is not { } run)return;
        run.Dispose();incident=null;
        if(run.Staged)
        {
            fixedCast=null;target=RollCrowd();arrival=now+4;
        }
        else
        {
            if(finished)gazette.Resolved(run.Story);
            gazette.Incident=null;
            gazette.UntilIncident=traceRng.Next(21600,43201);
            SaveIncident();
        }
        nextShow=Math.Max(nextShow,now+14);
    }
    void PauseIncident()
    {
        if(DirectingIncident){EndIncident();return;}
        if(incident is not { } d)return;
        d.StopAct();d.Paused=true;d.Hide();d.SearchAt=now+5;
    }
    void StartIncident(IncidentSpec spec,bool demoMode)
    {
        incident=new(spec,demoMode);
        if(!demoMode){SaveIncident();return;}
        fixedCast=spec.OnStage(0,limit);
        foreach(var p in Active.Where(p=>fixedCast.Contains(p.Id)))
        {
            p.Spawn(cache,Spot(p.Id,fixedCast));p.Remaining=60;
        }
    }

    string IncidentStatus()
    {
        if(incident==null)return incidents?"异变 · 平静":"异变 · 自动关闭";
        var d=incident;var part=d.Story.Parts[d.Phase];
        string state=d.Staged?"试映":d.Paused?"暂停":$"余 {Math.Max(0,Math.Ceiling(d.Duration-d.Elapsed))} 秒";
        string team=d.Story.Relay?"　"+(d.Staged && limit==1?People(d.Team.Lead):d.Team.Names):"";
        return $"{d.Story.Name} · {d.Phase+1}/4 {part.Name} · {state}"+team;
    }
    string IncidentLog()
    {
        List<string> text=[IncidentStatus()];
        if(incident is { } d)
        {
            if(d.Witnesses.Length>0)text.Add("本幕已查验　"+string.Join("、",d.Witnesses.Select(People)));
            if(d.Scene is { } scene)text.Add("正在查验　"+People(scene.Lead.Id)+(scene.Friend==null?"":"、"+People(scene.Friend.Id)));
        }
        foreach(var issue in gazette.Issues.Where(n=>n.Category=="异变").Take(12))
        {
            var spec=IncidentSpec.All.FirstOrDefault(s=>TaleCels.Clue(s.Key)==issue.Item);
            string team=issue.Cast.Length==0?"环境记录":string.Join(issue.Separate?" → ":" × ",issue.Cast.Select(People));
            text.Add($"{issue.At:MM-dd HH:mm}　{spec?.Name} · {issue.Headline}　{team}\n{issue.Detail}");
        }
        if(text.Count==1)text.Add("暂无长篇调查记录。试映见 news，不写入调查手记。");
        return string.Join("\n",text);
    }
    string IncidentCommand(string[] tokens)
    {
        var arg=tokens.ElementAtOrDefault(1)??"";
        if(arg is "on" or "off" or "stop")
        {
            if(arg!="stop")incidents=arg=="on";
            if(arg!="on")EndIncident();
            return IncidentStatus();
        }
        if(arg=="log")return IncidentLog();
        if(arg=="next")
        {
            if(incident==null || DirectingIncident)return "用 incident start harbor 开始长篇，next 只用于长篇";
            incident.StopAct();incident.Elapsed=incident.Duration;
            return "下一次运行时进入下一阶段";
        }
        var name=tokens.ElementAtOrDefault(2)??"";
        if(arg is "" or "list")
        {
            if(name is not ("" or "cross"))
            {
                var found=IncidentSpec.Find(name);
                if(found==null)return "未找到异变，输入 incident list 查看目录";
                return found.Name+" · incident demo "+found.Key+"\n"+string.Join("\n",found.Parts.Select((p,i)=>
                    $"{i+1}　{p.Name}　{found.Team(i).Names}"));
            }
            var list=name=="cross"?IncidentSpec.Cross:IncidentSpec.All;
            return IncidentStatus()+"\nincident demo cross 随机接力 / list 角色名 分工 / start 长篇 / next 推进 / log 手记 / stop / off / on\n"+
                string.Join("\n",list.Select(s=>$"{s.Key} · {s.Name}　{People(s.Source)} → {People(s.Solver)}"));
        }
        bool quick=arg!="start";
        var key=arg is "start" or "demo"?name.Length==0?"mist":name:arg;
        var spec=key=="cross"?IncidentSpec.Cross[traceRng.Next(IncidentSpec.Cross.Length)]:IncidentSpec.Find(key);
        if(spec==null)return "输入 incident list 查看目录，也可直接用 incident demo 角色名";
        if(!timer.Enabled || pets.Any(p=>p.Held))return "请先 show 恢复桌面并松开角色";
        if(incident is {Staged:false})return "当前长篇仍在进行，可用 incident stop 结束后再点播";
        if(!quick && climate.Quiet)return "夜间勿扰时仅开放 incident demo "+spec.Key;
        Automatic();ClearSite();
        bool removed=!quick && dropped!=null;
        if(removed)RemoveItem();
        StartIncident(spec,quick);
        return IncidentStatus()+(quick?" · 四幕结束后恢复随机":spec.Relay?" · 约 12～14 分钟":" · 约 14 分钟")+
            (removed?" · 已收起地上的遗失物":"");
    }

    int IncidentGuest(out Point? spot)
    {
        spot=null;
        if(incident is not {Staged:false,Paused:false} d || climate.Quiet)return -1;
        bool Absent(int id)=>id!=previous && pets.All(p=>p.Id!=id);
        if(d.Story.Relay)
        {
            if(d.Acted || d.Phase==3 && d.Duration-d.Elapsed<10 || traceRng.Next(100)>=68)return -1;
            var candidates=d.Team.Both.Where(i=>d.Needed(i) && Absent(i)).ToArray();
            if(candidates.Length==0)return -1;
            int chosen=candidates[0];
            var host=pets.FirstOrDefault(p=>d.Needed(p.Id) && p.Idle && p.Remaining>7 &&
                p.ScreenArea==Screen.PrimaryScreen!.WorkingArea);
            if(host!=null)spot=Nearby(Feet(host),host.ScreenArea,120);
            return chosen;
        }
        if(traceRng.Next(100)>=48)return -1;
        var pool=d.Story.Cast.Where(Absent).ToArray();
        if(pool.Contains(d.Team.Lead) && traceRng.Next(2)==0)return d.Team.Lead;
        return pool.Length==0?-1:pool[traceRng.Next(pool.Length)];
    }

    void LookForInvestigators(Disturbance d)
    {
        if(d.Acted || d.Scene!=null || now<d.SearchAt || d.Elapsed>=d.Duration-.1)return;
        // Keep the last six seconds free for the resolution animation.
        if(!d.Staged && d.Story.Relay && d.Phase==3 && d.Duration-d.Elapsed<10)return;
        d.SearchAt=now+2;
        if(!d.Staged && (now<nextShow || pets.Any(p=>p.F.Busy || p.Held)))return;
        var team=d.Team;
        var eligible=pets.Where(p=>p.Idle && p.Remaining>5 && p.ScreenArea==Screen.PrimaryScreen!.WorkingArea &&
            (d.Story.Relay?d.Needed(p.Id):d.Story.Cast.Contains(p.Id))).OrderByDescending(p=>p.Id==team.Lead).ToArray();
        if(eligible.Length==0)return;
        var lead=eligible[0];
        var partner=eligible.Skip(1).FirstOrDefault(p=>Math.Abs(p.B.X-lead.B.X) is >=84 and <=158 &&
            Math.Abs(p.B.Y-lead.B.Y)<=38);
        if(d.Staged && fixedCast!.Length>1 && partner==null)return;
        if(!d.Staged && d.Story.Relay && partner==null && limit>1 && d.Witnesses.Length==0 &&
            d.Elapsed<14 && lead.Remaining>9)return;
        var part=d.Story.Parts[d.Phase];
        bool substitute=d.Story.Relay && lead.Id==team.Partner;
        d.Scene=new(lead,partner,substitute?part.Partner:part.First,substitute?part.Reply:part.Last,
            TaleCels.Clue(d.Story.Key),true,part:d.Story.Relay?part:null);
        d.SceneAge=0;
    }

    void FinishInquiry(Disturbance d,Exchange action)
    {
        // Keep individual observations across visits. Only a simultaneous
        // exchange counts as a meeting for the familiar-face preference.
        d.Joint=action.Friend!=null;
        d.Witnesses=action.Friend is { } mate?[action.Lead.Id,mate.Id]:[..d.Witnesses,action.Lead.Id];
        d.Acted=d.Staged || !d.Story.Relay || d.Witnesses.Length>=2;
        d.StopAct();nextShow=now+16;
        if(!d.Staged)
        {
            if(d.Story.Relay && d.Phase==3 && d.Acted)d.Elapsed=Math.Max(d.Elapsed,d.Duration-6);
            SaveIncident();
        }
    }

    void NextIncidentPart(Disturbance d)
    {
        int phase=d.Phase;
        var part=d.Story.Parts[phase];
        int[] ids=d.Witnesses;
        string text=part.Text;
        bool separate=d.Story.Relay && ids.Length>1 && !d.Joint;
        if(d.Story.Relay && !d.Joint)
        {
            string note=ids.Length switch{
                0=>"",
                1=>People(ids[0])+"独自查验了现场。",
                _=>People(ids[0])+"留下记录，"+People(ids[1])+"接手复查。"
            };
            text=note+part.Brief;
        }
        if(phase==3)EndIncident(true);
        else
        {
            d.Phase++;
            d.Elapsed=d.SceneAge=d.SearchAt=d.Waiting=0;
            d.Acted=d.Joint=false;d.Witnesses=[];
            if(!d.Staged)gazette.Incident=d.Progress;
            else if(d.Story.Relay)
            {
                // The outgoing cast keeps its places until the exit cels
                // finish. A returning partner stays exactly where she was.
                fixedCast=d.Story.OnStage(d.Phase,limit);
                arrival=now+1.3;
            }
        }
        gazette.Record(new(localTime,d.Staged?"试映":"异变",part.Name,text,ids,TaleCels.Clue(d.Story.Key),separate));
    }

    bool AdvanceIncident(double dt)
    {
        if(incident==null)
        {
            if(!incidents || climate.Quiet || fixedCast!=null || request!=null)return false;
            gazette.UntilIncident=Math.Max(0,gazette.UntilIncident-dt);
            if(now>=nextJournalSave)SaveIncident();
            if(gazette.UntilIncident>0 || OtherVisit || dropped!=null || pets.Any(p=>p.Held))return false;
            StartIncident(gazette.DrawIncident(traceRng),false);
        }
        var d=incident!;
        if(!d.Staged)
        {
            d.Paused=climate.Quiet || OtherVisit;
            if(d.Paused){d.StopAct();d.Hide();return false;}
            if(now>=nextJournalSave)SaveIncident();
        }
        if(d.Scene!=null && !d.Scene.Intact)
        {
            if(d.Staged){EndIncident();return true;}
            d.StopAct();d.SearchAt=now+4;
        }
        if(d.Staged && !d.Acted && d.Scene==null)
        {
            d.Waiting+=dt;
            if(d.Waiting>16 || fixedCast==null){EndIncident();return true;}
            if(pets.Count!=fixedCast.Length || !fixedCast.All(k=>pets.Any(p=>p.Id==k && p.Idle && p.F.Age>=.25)))
                return true;
        }
        LookForInvestigators(d);
        if(d.Staged && !d.Acted && d.Scene==null)return true;
        if(d.Scene is { } action)
        {
            int beat=(int)(d.SceneAge*10+1e-7);
            if(beat>=Exchange.Beats)FinishInquiry(d,action);
            else {action.Step(beat);d.SceneAge+=dt;}
        }
        d.Elapsed+=dt;
        if(d.Elapsed>=d.Duration && d.Scene==null)NextIncidentPart(d);
        return d.Staged || d.Scene!=null;
    }
    void PresentIncident()
    {
        if(incident is not {Paused:false} d || !timer.Enabled)return;
        var a=Screen.PrimaryScreen!.WorkingArea;
        if(a.Width<288 || a.Height<168){d.Hide();return;}
        var center=d.Staged?new Point(a.Left+a.Width/2,a.Top+a.Height*2/3-82):
            new Point(a.Right-152,a.Bottom-92);
        bool newlyVisible=!d.Scenery.Visible;
        var page=d.Picture();
        d.Scenery.Present(TaleCels.Field(d.Story.Key,page.Phase),page.Frame,center,new(144,84));
        if(newlyVisible)foreach(var p in pets)if(p.Visible && !p.Leaving)p.RaiseWithoutActivation();
        d.Scene?.Present();
    }
}
