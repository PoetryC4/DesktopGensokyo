using System.Diagnostics;
using System.Runtime.InteropServices;

sealed class ConsoleKeyWindow : NativeWindow, IDisposable
{
    [DllImport("user32")] static extern bool RegisterHotKey(nint hwnd, int id, uint modifiers, uint key);
    [DllImport("user32")] static extern bool UnregisterHotKey(nint hwnd, int id);
    readonly Action toggle;
    public bool Registered { get; }
    public ConsoleKeyWindow(Action toggle, Keys key = Keys.G)
    {
        this.toggle = toggle;
        CreateHandle(new CreateParams { Parent = (nint)(-3) });
        Registered = RegisterHotKey(Handle, 1, 0x4003, (uint)key);
    }
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x312 && m.WParam == 1) toggle();
        else base.WndProc(ref m);
    }
    public void Dispose() { if (Registered) UnregisterHotKey(Handle, 1); DestroyHandle(); }
}

sealed partial class Colony : ApplicationContext
{
    readonly List<Pet> pets = [];
    readonly Guide guide = new();
    readonly NotifyIcon tray;
    readonly DebugConsole console;
    readonly ConsoleKeyWindow shortcut;
    readonly PixelClock clock = new();
    readonly Climate climate = new();
    readonly Stories stories = new();
    readonly Random rng = new();
    readonly System.Windows.Forms.Timer timer = new() { Interval = 15 };
    readonly Stopwatch watch = Stopwatch.StartNew();
    double last, now, arrival, scanTime, previewStart, nextShow;
    List<Edge> cache = [];
    const int MaxVisitors = 6;
    bool lively;
    int target, limit = MaxVisitors, previous = -1, invited = -1;
    int[]? fixedCast, request;
    Pose? preview;
    internal bool KeyAvailable => shortcut.Registered;
    internal DebugConsole Panel => console;
    internal IReadOnlyList<Pet> Pets => pets;

    public Colony(string? archivePath=null)
    {
        gazette=new(archivePath);
        ScheduleVillage();
        if(gazette.Incident is {Valid:true} saved)
            incident=new(IncidentSpec.All.Single(i=>i.Key==saved.Key),false,saved);
        gazette.Changed=()=>{ if(paper is {Visible:true})paper.ReadIssue(gazette.Issues); };
        stories.Finished=PublishPlay;
        console = new(Execute);
        shortcut = new(ToggleConsole);
        guestKey = new(ToggleVisitors, Keys.H);
        spellKey = new(ToggleSpells, Keys.P);
        tray = new NotifyIcon { Text = Program.Edition+" · 单击来客簿 · 双击调试台", Icon = shrineIcon, Visible = true };
        SetupTray();
        timer.Tick += (_, _) => Tick();
        target = RollCrowd();
        Tick();
        timer.Start();
    }
    int MinCrowd => lively ? 5 : limit switch { <= 2 => limit, 3 => 2, _ => 3 };
    int RollCrowd() => rng.Next(MinCrowd, limit + 1);

    Point Spot(int id, int[]? group)
    {
        var a = Screen.PrimaryScreen!.WorkingArea;
        if (LedgeEntrance(id) is Point rail)return rail;
        if (work is {Directed:true} job)
            return Snap(new(a.Left+a.Width/2+(id==job.Story.Lead?-54:54),a.Top+a.Height*2/3));
        if (incident is {Staged:true} run)
            return Snap(new(a.Left+a.Width/2+(limit==1?0:id==run.Story.Left(run.Phase)?-76:76),a.Top+a.Height*2/3));
        if (demo!=null)return demo.Mark(id);
        if (wish!=null && group!=null)
        {
            int index=Array.IndexOf(group,id);
            return Snap(new(a.Left+a.Width/2+(index==1?-110:index==2?110:0),a.Top+a.Height*2/3));
        }
        if (group != null)
        {
            int index = Array.IndexOf(group, id);
            int step = Math.Min(requestedChat!=null?168:96, (a.Width - 72) / Math.Max(1, group.Length - 1));
            return new Point(a.Left + a.Width / 2 + (2 * index - group.Length + 1) * step / 2, a.Top + (int)(a.Height * .81));
        }
        var visitors = pets.Where(p=>p.ScreenArea == a).Select(p=>new Arrivals.Visitor(
            new Point((int)Math.Round(p.B.X),(int)Math.Round(p.B.Y)), p.Idle, Stories.Has(id,p.Id))).ToArray();
        return Arrivals.Pick(a, visitors, rng, favorEdges: !playEnabled);
    }
    internal void PickUp(Pet p)
    {
        // A guest on a different display can still be reached by the user.
        if (spell != null) EndSpell();
        if(day!=null)
        {
            if(!day.Includes(p))return;
            // MouseDown is raised before Pet marks the participant as held.
            // Keep her among the returning guests even if she was seat ten.
            StopDay(keep:p);
            return;
        }
        if(work?.Scene is { } act && !act.Includes(p) ||
           ledge!=null && ledge.Actor!=p || incident?.Scene is { } scene && !scene.Includes(p))return;
        // An observer can be dragged without cutting short another pair's scene.
        if ((stories.Playing || visit != null || finding!=null) && !stories.Includes(p)) return;
        Resume();
    }
    void Add(int id, int[]? group,Point? nearby=null)
    {
        var where = nearby ?? Spot(id, group);
        if(group==null && nearby==null && (incident==null || promised!=null))where=ScenicArrival(id,where);
        var p = new Pet(id) { Remaining = rng.Next(25, 91) };
        p.MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && !p.Leaving) PickUp(p);
        };
        p.F.Company = () =>
        {
            var screen = p.ScreenArea;
            return pets.Where(q => q != p && q.Free && q.ScreenArea == screen)
                .Select(q => q.F).ToArray();
        };
        p.F.Preference=q=>Familiarity(id,q.Identity);
        p.F.ChooseGesture = previous => climate.PickGesture(id, rng, previous);
        p.F.ChooseAction = () =>
        {
            if(incident is {Paused:false} effect && effect.Story.Cast.Contains(id) && traceRng.Next(100)<45)
                return effect.Story.Reaction;
            var pose = climate.PickAction(id, rng);
            if (pose is Pose.Rain or Pose.Snow or Pose.Breeze or Pose.Sun) return pose;
            if (now < nextShow) return climate.Reaction ?? Pose.Think;
            nextShow = now + ShowInterval;
            return pose;
        };
        pets.Add(p);
        p.Spawn(cache, where);
        if(group==null && Site is { } site && site.Area==p.ScreenArea && site.Near(where)
            && (id==site.Place.Host || site.Place.Welcomes(id)))
        {
            int door=site.Window.Left+site.Window.Width/2;
            p.B.Direction=where.X<door?1:-1;
        }
        p.Show();
        arrival = now + (group != null ? .35 : rng.Next(2, 5));
    }
    int ShowInterval => lively ? 6 : limit <= 3 ? 60 : 30;
    void RemoveDeparted()
    {
        foreach (var p in pets.Where(p => p.F.Gone).ToArray())
        {
            worked.Remove(p);
            previous = p.Id;
            pets.Remove(p);
            p.Dispose();
        }
    }
    void Rotate(double dt)
    {
        var group = request ?? fixedCast;
        if (group != null)
        {
            foreach (var p in pets.Where(p => p.Free && !group.Contains(p.Id))) p.F.Depart();
            if (pets.Count < limit && now >= arrival)
            {
                int id = group.FirstOrDefault(k => pets.All(p => p.Id != k), -1);
                if (id >= 0) Add(id, group);
            }
            return;
        }
        foreach (var p in pets)
            if (p.Free) p.Remaining -= dt;
        int present = pets.Count(p => !p.Leaving);
        if (present > limit)
        {
            foreach (var p in pets.Where(p => p.Free && p.Id != invited).OrderBy(p => p.Remaining).Take(present - limit))
                p.F.Depart();
            return;
        }
        if (pets.Any(p => p.Leaving)) return;
        bool replace = invited >= 0 && pets.Count >= limit;
        var oldest = pets.Where(p => p.Free && (replace || !p.F.Busy && !p.F.Seated)).MinBy(p => p.Remaining);
        if (oldest != null && (replace || present >= MinCrowd && oldest.Remaining <= 0 && now >= arrival))
        {
            if(!replace)TryLeave(oldest);
            oldest.F.Depart();
            target = RollCrowd();
            arrival = now + (replace ? .1 : rng.Next(2, 6));
            return;
        }
        if (LedgeBusy || work!=null || IncidentBusy || stories.Playing || visit!=null || finding!=null || wonder!=null || pets.Count >= limit || pets.Count >= target && invited < 0 || now < arrival) return;
        int next = invited;
        Point? nearby=null;
        if(next<0)next=IncidentGuest(out nearby);
        if(next<0)next=TraceGuest(out nearby);
        if(next<0)next=ErrandGuest(out nearby);
        if(next<0 && incident==null)next=GatherNext(out nearby);
        if (next < 0 && !climate.Quiet && pets.Count >= 2 && rng.Next(4) == 0)
            next = Stories.MissingPartner(pets.Select(p => p.Id), previous);
        if (next < 0) next = climate.Pick(Roster.Ids.Where(k => k != previous && pets.All(p => p.Id != k)), rng, LocalAttraction);
        if (next >= 0 && pets.All(p => p.Id != next)) Add(next, null,nearby);
        invited = -1;
    }
    void Tick()
    {
        double elapsed = watch.Elapsed.TotalSeconds;
        double dt = Math.Clamp(elapsed - last, 0, .08);
        last = elapsed;
        if (spell != null)
        {
            AdvanceSpell(Math.Clamp(elapsed - spellLast, 0, .3));
            spellLast = elapsed;
            return;
        }
        if (now >= scanTime)
        {
            cache = Desktop.Scan();
            bool active = LedgeBusy || guide.Visible || pets.Any(p => p.B.Ground != null || p.F.State is Pose.Approach or Pose.Fall or Pose.Toss);
            scanTime = now + (active ? .016 : .35);
        }
        Advance(dt, DateTime.Now);
        if (guide.Visible && !guide.Lines.SequenceEqual(cache)) { guide.Lines = cache; guide.Invalidate(); }
    }
    internal void Advance(double dt, DateTime local)
    {
        if (spell != null) { AdvanceSpell(dt); return; }
        localTime=local;
        // Sakuya stops only the simulation. The UI, drag cancellation and
        // her own 10-beat timeline keep running on the regular timer.
        if(wonder is {Frozen:true} clockScene)
        {
            UpdateWonder(dt);
            if(clock.Advance(dt) && wonder!=null)
            {
                clockScene.Present();
                clockScene.Actor.UpdatePet(cache,now,0,false,true,null,clock.Fps,true);
            }
            return;
        }
        now += dt;
        Pose? weather = climate.Reaction;
        climate.Tick(local, dt);
        if(Site!=null && Site.Remaining(now)<=0)ClearSite();
        // Even in pose preview, outgoing guests finish their exit cels.
        RemoveDeparted();
        if (preview == null && !UpdateDay(dt))
        {
            Rotate(dt);
            if (work==null && !LedgeBusy && incident==null && demo==null && wish==null && weather != climate.Reaction && climate.Reaction is Pose cue && request == null && pets.All(p => !p.F.Busy))
                pets.FirstOrDefault(p => p.Idle && p.Remaining > 4)?.Perform(cue, fromIdle: true);
            // Guests from the previous cast still occupy their spots for the
            // entire exit. Do not plan a chase around a disappearing bystander.
            bool ready = request != null && pets.Count == request.Length &&
                request.All(k => pets.Any(p => p.Id == k && p.Idle));
            if (!AdvanceIncident(dt) && !UpdateLedges(dt,FreeMoment) && !UpdateErrands(dt,FreeMoment) &&
                !UpdateWonder(dt) && !UpdateTraces() && !UpdateVisits(ready) && (ready || request == null))
            {
                bool playing = stories.Playing;
                stories.Tick(pets, now, dt, limit, climate, now >= nextShow && pets.All(p => !p.F.Busy), request);
                if (!playing && stories.Playing)
                {
                    gathering=null;
                    nextShow = now + ShowInterval;
                    arrival = Math.Max(arrival, now + 4.2);
                }
                if (ready) { request = null; target = RollCrowd(); }
            }
        }
        bool render = clock.Advance(dt);
        if (render)
        {
            day?.Present();
            PresentIncident(); PresentLedges(); work?.Scene?.Present();
            stories.Present();
            visit?.Present();
            DisplayItem();
            wonder?.Present();
        }
        if(render && Site is { } site)
        {
            if(preview==null && request==null && fixedCast==null && !stories.Playing)
                foreach(var p in pets)
                    if(p.Idle && p.F.State==Pose.Idle && p.ScreenArea==site.Area && site.Arrive(p.Id,Feet(p),now))
                        p.F.Welcome(site.Place.Host);
            RefreshSite();
        }
        foreach (var p in pets)
        {
            bool neighbor = !climate.Quiet && pets.Any(q => q != p && q.Idle && Math.Abs(p.B.X - q.B.X) < 100 && Math.Abs(p.B.Y - q.B.Y) < 28);
            p.UpdatePet(cache, now - previewStart, dt, neighbor, render, preview, clock.Fps, stories.Playing || pets.Any(q => q != p && q.F.Busy));
        }
        if (playEnabled && now >= nextSpell) TrySpell();
    }
    protected override void ExitThreadCore()
    {
        checkingAssets?.Cancel();
        CloseVisitors();
        StopDay(); StopLedges(); StopErrand();
        if(!DirectingIncident && incident!=null)SaveIncident();
        else if(!DirectingIncident && now>=30)gazette.Checkpoint();
        incident?.Dispose();
        ClearSite(); stories.Cancel(); CancelVisit();
        StopFinding(); StopWonder(); RemoveItem(); paper?.Dispose();
        timer.Dispose(); shortcut.Dispose(); tray.Dispose(); guide.Dispose(); console.Dispose();
        foreach (var p in pets) p.Dispose();
        base.ExitThreadCore();
    }
}
