using System.Text.Json;

// Only game events live here. Positions, screen contents and window titles
// never enter the archive. A null path is an isolated, in-memory edition.
sealed record Keepsake(DateTime At, string Key, int Owner, int Finder)
{
    public LostItem? Item => LostCatalog.All.FirstOrDefault(i=>i.Key==Key && i.Owners.Contains(Owner));
    public LostReply? Reply => Item?.Replies.FirstOrDefault(r=>r.Id==Finder);
    public bool Active(DateTime now) => now>=At && now-At<TimeSpan.FromDays(3);
}

sealed class Gazette
{
    sealed record Archive(Bulletin[] Issues, Keepsake[] Memories, Chapter[]? Chapters=null,
        double? UntilIncident=null, string? LastIncident=null, IncidentProgress? Incident=null, string[]? Completed=null,
        VillageLedger? Village=null);
    public VillageLedger Village { get; private set; }=new();
    readonly List<Chapter> chapters=[];
    public IReadOnlyList<Chapter> Chapters=>chapters;
    public double UntilIncident=Random.Shared.Next(21600,43201);
    public string? LastIncident;
    readonly HashSet<string> completed=[];
    // A round is consumed only on resolution, never on a rehearsal or interruption.
    public IncidentSpec DrawIncident(Random random)
    {
        var choices=IncidentSpec.All.Where(s=>!completed.Contains(s.Key) && s.Key!=LastIncident).ToArray();
        if(choices.Length==0)
        {
            completed.Clear();
            choices=IncidentSpec.All.Where(s=>s.Key!=LastIncident).ToArray();
        }
        return choices[random.Next(choices.Length)];
    }
    public void Resolved(IncidentSpec story)
    {
        LastIncident=story.Key;
        completed.Add(story.Key);
    }
    public IncidentProgress? Incident;
    public void Checkpoint()=>Save(false);
    public static string LocalPath => Path.Combine(Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData),"DesktopGensokyo","events-v1.json");
    readonly string? path;
    readonly List<Bulletin> issues=[];
    readonly List<Keepsake> memories=[];
    public IReadOnlyList<Bulletin> Issues=>issues;
    public IReadOnlyList<Keepsake> Memories=>memories;
    public Action? Changed;
    bool readOnly;
    public string Warning {get; private set;}="";
    public Gazette(string? file=null)
    {
        path=file;
        if(file==null || !File.Exists(file))return;
        try
        {
            if(new FileInfo(file).Length>1024*1024)throw new InvalidDataException();
            var data=JsonSerializer.Deserialize<Archive>(File.ReadAllBytes(file));
            if(data?.Issues==null || data.Memories==null)throw new InvalidDataException();
            issues.AddRange(data.Issues.Where(b=>b is { Category:not null, Headline:not null, Detail:not null,
                Cast:{Length:<=10} } && (b.Cast.Length>0 || b.Category=="异变") && b.Cast.All(i=>i>=0 && i<Roster.Count) &&
                (b.Item==null || TaleCels.Valid(b.Item))).Take(100));
            memories.AddRange(data.Memories.Where(m=>m?.Reply!=null).Take(16));
            chapters.AddRange((data.Chapters??[]).Where(c=>c is { Done:>=1 and <=3 } &&
                ErrandCatalog.All.Any(e=>e.Key==c.Key)).DistinctBy(c=>c.Key));
            if(data.UntilIncident is >=0 and <=43200)UntilIncident=data.UntilIncident.Value;
            LastIncident=data.LastIncident;
            if(data.Village!=null)Village=data.Village.Sanitized();
            foreach(var key in data.Completed??[])
                if(IncidentSpec.All.Any(s=>s.Key==key))completed.Add(key);
            if(data.Incident is { Valid:true })Incident=data.Incident;
        }
        catch(Exception ex) when(ex is JsonException or IOException or InvalidDataException or UnauthorizedAccessException)
        {
            readOnly=true;
            Warning="本地记录无法读取，保留原文件，本次仅在内存中记录。";
        }
    }

    public void Record(Bulletin note, Keepsake? add=null, Keepsake? consumed=null, Chapter? chapter=null)
    {
        if(chapter!=null)
        {
            chapters.RemoveAll(c=>c.Key==chapter.Key);
            chapters.Insert(0,chapter);
        }
        issues.Insert(0,note);
        if(issues.Count>100)issues.RemoveRange(100,issues.Count-100);
        memories.RemoveAll(m=>note.At-m.At>=TimeSpan.FromDays(3) || m==consumed ||
            add!=null && m.Finder==add.Finder && m.Owner==add.Owner);
        if(add!=null)memories.Insert(0,add);
        if(memories.Count>16)memories.RemoveRange(16,memories.Count-16);
        Save();
    }
    public void Clear()
    {
        issues.Clear(); memories.Clear(); chapters.Clear(); Village=new(); readOnly=false; Save();
    }
    void Save(bool notify=true)
    {
        if(notify)Changed?.Invoke();
        if(readOnly || path==null)return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            string next=path+".tmp";
            File.WriteAllBytes(next,JsonSerializer.SerializeToUtf8Bytes(new Archive([..issues],[..memories],[..chapters],UntilIncident,LastIncident,Incident,[..completed],Village)));
            File.Move(next,path,true);
            Warning="";
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
        {
            Warning="暂时无法写入本地记录，仍可阅读本次的新闻。";
        }
    }
}

sealed partial class Colony
{
    readonly Gazette gazette;
    Bunbun? paper;
    DateTime localTime=DateTime.Now;
    // A performance may borrow the poster's score but use different actors.
    // Keep the original copy for the advertised cast and for improvised duets.
    internal static string PlayCaption(Chase show)
    {
        var ids=show.Ids;
        var poster=Chase.All.FirstOrDefault(c=>c.Key==show.Key);
        if(poster==null || poster.Ids.SequenceEqual(ids))return show.Caption;
        return show.Key switch
        {
            "duet29x85" => $"噩梦从掌机里冒出来，哆来咪吞下黑气，给{People(ids[0])}盖好被子，梦里开出一朵月花。",
            "reverse" => $"正邪挑拨{People(ids[0])}和{People(ids[1])}，两人对视一眼，掉头追着正邪跑上了天花板。",
            "tea" => $"方糖越垒越高，{People(ids[2])}轻轻一弹，整桌茶杯险些飞了起来。",
            "manor" => "红魔馆摆开长桌。方糖塔轰然倒下，满桌茶杯在半空停了一拍，红茶竟一滴也没洒。",
            "clinic" => "药罐里多了一根胡萝卜。大家正忙着找出是谁放的，两根药杵已经分到了手里。",
            "palace" when !ids.Contains(50) => "古明地恋坐上大椅子，摸摸阿燐的头，又替阿空擦脸。阿空打了个嗝，三个人都成了花脸。",
            "palace" when !ids.Contains(53) => "觉坐在大椅子上替阿空擦脸。阿燐刚倒好茶，一股黑烟又扑了过来。",
            "palace" when ids.Contains(52) => "觉刚坐稳，古明地恋就从椅背后探出头。阿空一打嗝，三个人都沾了一脸灰。",
            "palace" => "古明地恋从觉的椅背后探出头。阿燐推着小车赶来，赶紧给两位倒茶。",
            "sutra" when ids.Contains(60) => "白莲敲响晨钟，大家依次落座。点名点到封兽鵺，蒲团竟自己跳了起来。",
            "sutra" => "白莲敲响晨钟，众人刚在蒲团上坐稳，又齐刷刷跳了起来。",
            "dawn" => "白莲敲起节拍，响子把早课唱成了摇滚。满堂音符蹦蹦跳跳，连坐在蒲团上的人也跟着跳了起来。",
            "council" => "神子一挥笏板，七嘴八舌的众人齐齐定住。只有一颗供果还在往前滚。",
            "fairies" => "最后一根冰棍飞过彩虹，妖精们争着去接。等大家坐下来一看，手里竟各有一根。",
            "moon" => "两边刚摆开阵势，纯狐从头顶悠悠飞过，还挥了挥手。等她飞远，底下已经有人坐下了。",
            _ => show.Caption
        };
    }
    void PublishPlay(Chase show)
    {
        gazette.Record(new(localTime,"剧场",show.Title,PlayCaption(show),show.Ids));
    }
    string NewsCommand(string arg)
    {
        if(arg=="clear")
        {
            if(finding?.Owner!=null && demo==null)StopFinding();
            StopDay(); StopErrand(); gazette.Clear();
            return "已清空新闻、重逢记录、连续故事进度、物候手帐、节庆记录和摊位账本。"+gazette.Warning;
        }
        if(arg=="text")
            return gazette.Warning+(gazette.Issues.Count==0?"暂时没有新消息。":
                string.Join("\n",gazette.Issues.Take(12).Select(b=>$"{b.At:MM-dd HH:mm} · {b.Headline}　{b.Detail}")));
        if(arg!="")return "news 阅读　news text 最近消息　news clear 清空报道、往事、故事进度、手帐、节庆记录和账本";
        if(paper==null || paper.IsDisposed)paper=new Bunbun();
        paper.ReadIssue(gazette.Issues);
        if(!paper.Visible)paper.Show();
        if(paper.WindowState==FormWindowState.Minimized)paper.WindowState=FormWindowState.Normal;
        paper.Activate();
        return $"文文。新闻 · {gazette.Issues.Count} 条见闻。"+gazette.Warning;
    }
    string MemoryStatus()
    {
        var lines=gazette.Memories.Where(m=>m.Active(localTime))
            .Select(m=>$"{m.At:MM-dd HH:mm}　{Roster.Names[m.Finder]} 记得 {Roster.Names[m.Owner]} 的{m.Item!.Name}").ToArray();
        return lines.Length==0?"没有尚待重逢的往事。trace demo book 可试映完整故事，试映不会写入往事。":string.Join("\n",lines);
    }
}
