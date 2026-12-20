using static Pose;

sealed record IncidentPart(string Name,string Text,Pose First,Pose Last);
sealed record IncidentSpec(string Key,string Name,int Source,int Solver,int[] Cast,IncidentPart[] Parts)
{
    public static readonly IncidentSpec[] All=[
        new("mist","红雾异变",9,0,[9,0,1,8,7,6,5,10],[
            new("钟楼漏了一缕红","红魔馆的钟声响了。雾沿着钟楼的砖缝溜出来，还没走远就露出一对小翅膀。",Look,Hum),
            new("红云压过塔尖","屋檐和月亮都染上了红色。几只蝙蝠逆着雾飞，像是在给谁带路。",Hover,Wave),
            new("跟着小蝙蝠","蝙蝠绕了三圈，停在钟面上。雾的源头藏在分针背面。",Think,Look),
            new("把清晨拨回来","钟面上的红雾被封进符纸，钟楼又敲了一下。天亮了。",Special,Wave)]),
        new("spring","春雪异变",19,18,[19,18,11,14,0,1,8,21],[
            new("樱树结霜","一片不肯融的雪花停在枝头。花苞缩回去了。",Look,Shiver),
            new("白玉楼的迟春","积雪一层层覆上花枝，冰里却有一粒粉红的光。",Shiver,Think),
            new("数一数花瓣","每颗冰晶都少了一个角。把缺口拼起来，正好是一朵樱花。",Treasure,Shock),
            new("这一刀，春分","冰壳裂开，春度沿树枝一路跑到梢头。雪落下来的时候已经成了花。",Skill,Hum)]),
        new("night","永夜异变",29,1,[29,1,0,27,28,30,21,8],[
            new("月亮慢了一拍","檐角下的星星眨了两次眼，月亮还在原来的位置。",Look,Think),
            new("三更又三更","夜露落完了，月亮依然没有西沉。窗下打盹的人又做了一轮梦。",Yawn,Stretch),
            new("找回缺掉的一角","一片弯弯的月光卡在屋檐上。细看才发现，天上的月轮也缺了同样的一角。",Think,Treasure),
            new("替夜空补一笔","那一小片光回到了月轮上。星星熄了几盏，檐下终于有了晨色。",Flourish,Wave)]),
        new("frog","青蛙异变",43,41,[43,41,4,3,39,42],[
            new("荷塘响了一声","荷叶底下多了一双眼睛。刚数到一，旁边又冒出来一双。",Look,Hum),
            new("一池子指挥家","青蛙越聚越多，谁也不肯唱第二声部，连浮萍都跟着一起抖。",Shock,Hover),
            new("领唱藏在哪儿","一只小青蛙跳上荷叶。它向左一歪头，整座池塘都安静了。",Look,Trick),
            new("散场也得排队","领唱一挥前爪，大家排队跳回水里。荷叶上只剩一串水珠。",Wave,Hum)])
    ];
}

sealed record IncidentProgress(string Key,int Phase,double Elapsed,bool Acted,int[]? Witnesses=null)
{
    [System.Text.Json.Serialization.JsonIgnore]
    public bool Valid=>Phase is >=0 and <4 && double.IsFinite(Elapsed) && Elapsed>=0 &&
        IncidentSpec.All.Any(e=>e.Key==Key && (Witnesses==null || Witnesses.Length<=2 && Witnesses.All(e.Cast.Contains)));
}

// Long incidents reserve no cast slots. The scenery outlives its witnesses.
// In a rehearsal the same four scenes are condensed into four short exchanges.
sealed class Disturbance(IncidentSpec story,bool staged,IncidentProgress? resume=null) : IDisposable
{
    public readonly IncidentSpec Story=story;
    public readonly bool Staged=staged;
    public int Phase=resume?.Phase??0;
    public double Elapsed=resume?.Elapsed??0;
    public bool Acted=resume?.Acted??false;
    public int[] Witnesses=resume?.Witnesses??[];
    public bool Paused;
    public double SceneAge, SearchAt;
    public Exchange? Scene;
    public readonly TaleWindow Scenery=new();
    public double Duration=>Staged?4.2:Phase switch{0=>150,1=>360,2=>300,_=>6};
    public IncidentProgress Progress=>new(Story.Key,Phase,Elapsed,Acted,Witnesses);
    public static int Frame(int phase,double elapsed,double length)
    {
        if(phase==3)return Math.Clamp((int)(elapsed*8/length),0,7);
        return (int)(elapsed*(length<10?4:1.6))%8;
    }
    public void StopAct()
    {
        Scene?.Dispose(); Scene=null;
    }
    public void Hide(){Scenery.Hide(); Scene?.Hide();}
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
            if(finished)gazette.LastIncident=run.Story.Key;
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
        fixedCast=limit==1?[spec.Solver]:[spec.Source,spec.Solver];
        foreach(var p in Active.Where(p=>fixedCast.Contains(p.Id)))
        {
            p.Spawn(cache,Spot(p.Id,fixedCast));p.Remaining=60;
        }
    }
    string IncidentStatus()
    {
        if(incident==null)return incidents?"异变 · 平静":"异变 · 自动关闭";
        var d=incident;var part=d.Story.Parts[d.Phase];
        return $"{d.Story.Name} · {d.Phase+1}/4 {part.Name}"+(d.Staged?" · 试映":d.Paused?" · 暂停":$" · 余 {Math.Max(0,Math.Ceiling(d.Duration-d.Elapsed))} 秒");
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
        if(arg=="next")
        {
            if(incident==null || DirectingIncident)return "用 incident start frog 开始长篇，next 只用于长篇";
            incident.StopAct();incident.Elapsed=incident.Duration;return "进入下一阶段";
        }
        if(arg is "" or "list")return IncidentStatus()+"\nincident demo 试映 / start 长篇 / next 推进 / stop 停止 / off / on\n"+
            string.Join("\n",IncidentSpec.All.Select(t=>$"{t.Key} · {t.Name}　{string.Join(" → ",t.Parts.Select(p=>p.Name))}"));
        bool quick=arg!="start";
        var key=arg is "start" or "demo"?tokens.ElementAtOrDefault(2)??"mist":arg;
        var spec=IncidentSpec.All.FirstOrDefault(i=>i.Key==key || i.Name==key);
        if(spec==null)return "可选 mist / spring / night / frog";
        if(!timer.Enabled || pets.Any(p=>p.Held))return "请先 show 恢复桌面并松开角色";
        if(incident is {Staged:false})return "当前长篇仍在进行，可用 incident stop 结束后再点播";
        if(!quick && climate.Quiet)return "夜间勿扰时仅开放 incident demo "+key;
        Automatic();ClearSite();
        bool removed=!quick && dropped!=null;
        if(removed)RemoveItem();
        StartIncident(spec,quick);
        return IncidentStatus()+(quick?" · 四幕结束后恢复随机":" · 约 14 分钟")+(removed?" · 已收起地上的遗失物":"");
    }

    int IncidentGuest()
    {
        if(incident is not {Staged:false,Paused:false} d || climate.Quiet || traceRng.Next(100)>=48)return -1;
        var pool=d.Story.Cast.Where(i=>i!=previous && pets.All(p=>p.Id!=i)).ToArray();
        int preferred=d.Phase<2?d.Story.Source:d.Story.Solver;
        if(pool.Contains(preferred) && traceRng.Next(2)==0)return preferred;
        return pool.Length==0?-1:pool[traceRng.Next(pool.Length)];
    }

    bool AdvanceIncident(double dt)
    {
        if(incident==null)
        {
            if(!incidents || climate.Quiet || fixedCast!=null || request!=null)return false;
            gazette.UntilIncident=Math.Max(0,gazette.UntilIncident-dt);
            if(now>=nextJournalSave)SaveIncident();
            if(gazette.UntilIncident>0 || OtherVisit || dropped!=null || pets.Any(p=>p.Held))return false;
            var pool=IncidentSpec.All.Where(t=>t.Key!=gazette.LastIncident).ToArray();
            StartIncident(pool[traceRng.Next(pool.Length)],false);
        }
        var d=incident!;
        if(!d.Staged)
        {
            d.Paused=climate.Quiet || OtherVisit;
            if(d.Paused){d.StopAct();d.Hide();return false;}
            if(now>=nextJournalSave)SaveIncident();
        }
        else if(d.Scene==null && (pets.Count!=fixedCast!.Length ||
            !fixedCast.All(k=>pets.Any(p=>p.Id==k && p.Idle && p.F.Age>=.25))))return true;

        var s=d.Story;
        var part=s.Parts[d.Phase];
        if(d.Scene!=null && !d.Scene.Intact)
        {
            if(d.Staged){EndIncident();return true;}
            d.StopAct();d.SearchAt=now+4;
        }
        if(!d.Acted && d.Scene==null && now>=d.SearchAt && d.Elapsed<d.Duration-.1)
        {
            d.SearchAt=now+2;
            int id=d.Phase<2?s.Source:s.Solver;
            var eligible=pets.Where(p=>p.Idle && p.Remaining>5 && p.ScreenArea==Screen.PrimaryScreen!.WorkingArea &&
                (d.Staged || s.Cast.Contains(p.Id))).OrderByDescending(p=>p.Id==id).ToArray();
            if(eligible.Length>0 && (d.Staged || now>=nextShow && pets.All(p=>!p.F.Busy)))
            {
                var lead=eligible[0];
                var partner=eligible.Skip(1).FirstOrDefault(p=>Math.Abs(p.B.X-lead.B.X) is >=84 and <=158 && Math.Abs(p.B.Y-lead.B.Y)<=32);
                d.Scene=new(lead,partner,part.First,part.Last,TaleCels.Clue(s.Key),true);
                d.SceneAge=0;
            }
        }
        if(d.Scene is { } action)
        {
            int beat=(int)(d.SceneAge*10+1e-7);
            if(beat>=Exchange.Beats)
            {
                d.Witnesses=action.Friend==null?[action.Lead.Id]:[action.Lead.Id,action.Friend.Id];
                d.Acted=true;d.StopAct();nextShow=now+16;
            }
            else {action.Step(beat); d.SceneAge+=dt;}
        }
        d.Elapsed+=dt;
        if(d.Elapsed>=d.Duration && d.Scene==null)
        {
            int stage=d.Phase;
            int[] ids=d.Staged?fixedCast!.ToArray():d.Witnesses;
            d.Witnesses=[];
            d.Phase++;d.Elapsed=d.SceneAge=0;d.Acted=false;d.SearchAt=0;
            if(stage==3)EndIncident(true);
            else if(!d.Staged)gazette.Incident=d.Progress;
            gazette.Record(new(localTime,d.Staged?"试映":"异变",part.Name,part.Text,ids,TaleCels.Clue(s.Key)));
        }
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
        d.Scenery.Present(TaleCels.Field(d.Story.Key,d.Phase),
            Disturbance.Frame(d.Phase,d.Elapsed,d.Duration),center,new(144,84));
        if(newlyVisible)foreach(var p in pets)if(p.Visible && !p.Leaving)p.BringToFront();
        d.Scene?.Present();
    }
}
