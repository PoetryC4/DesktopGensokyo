sealed record Oddity(string Key,int Host,string Title,string Detail,params int[] Guests)
{
    public static readonly Oddity[] All=[
        new("clock",8,"怀表漏掉的两秒钟","红魔馆的怀表走了半圈。秒针再次跳动之前，只有咲夜悄悄换了个姿势。",5,9),
        new("nine",4,"冰晶拼成了一个⑨","琪露诺举起手，碎冰在身旁排成了一个圈。她对自己的算术相当满意。",3),
        new("dream",85,"梦里也有人递枕头","哆来咪吹了一个小小的梦泡。月亮钻进了枕头，星星在外面打盹。")
    ];
    public (Pose pose,int age) Act(int t)=>Key switch {
        "clock"=>t<7?(Pose.Look,t):t<18?(Pose.Skill,t-7):t<30?(Pose.Trick,t-18):(Pose.Think,t-30),
        "nine"=>t<8?(Pose.Think,t):t<22?(Pose.Skill,t-8):t<31?(Pose.Wave,t-22):(Pose.Shock,t-31),
        _=>t<8?(Pose.Yawn,t):t<25?(Pose.Nap,t-8):t<32?(Pose.Hum,t-25):(Pose.Idle,t-32)
    };
}

sealed class WonderWindow(Oddity tale,Pet host,bool directed) : Glass
{
    readonly Bitmap?[] atlas=new Bitmap?[16];
    public readonly Oddity Tale=tale;
    public readonly Pet Actor=host;
    public readonly bool Directed=directed;
    readonly Rectangle area=host.ScreenArea;
    readonly int x=LostScore.Grid(host.B.X),y=LostScore.Grid(host.B.Y);
    int shown=-1,beat=-1;
    double time;
    public bool Frozen=>Tale.Key=="clock" && beat>=8 && beat<28;
    public bool Intact=>!Actor.IsDisposed && Actor.Free && Actor.ScreenArea==area && (beat<0 || Actor.F.OnStage);
    public bool Advance(double dt)
    {
        time+=dt;
        int next=(int)(time*10+1e-7);
        if(next>=36)return false;
        if(next==beat)return true;
        beat=next;
        var act=Tale.Act(beat);
        Actor.F.PlayCue(new(x,y,Actor.B.Direction,act.pose,act.age));
        return true;
    }
    protected override CreateParams CreateParams
    {
        get {var p=base.CreateParams;p.ExStyle|=0x20;return p;}
    }
    public void Present()
    {
        int index=beat<8?beat/2:beat>=28?12+(beat-28)/2:4+(beat-8)*8/20;
        if(index==shown && Visible)return;
        atlas[index]??=ObjectCels.Frame(Tale.Key,index,rare:true);
        shown=index;
        Bounds=new(x-80,y-116,160,144);
        if(!Visible)Show(Actor);
        Invalidate();
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if(shown>=0 && atlas[shown] is Bitmap frame)PaintPixels(e.Graphics,frame,Point.Empty);
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing)foreach(var image in atlas)image?.Dispose();
        base.Dispose(disposing);
    }
}

sealed partial class Colony
{
    WonderWindow? wonder;
    Oddity? wish;
    double afterWonder=Random.Shared.Next(1200,2401);
    bool wonders=true;
    internal WonderWindow? Glimpse=>wonder;
    string WonderCommand(string arg)
    {
        if(arg=="on"){wonders=true;return "已开启偶遇奇闻";}
        if(arg=="off"){wonders=false;StopWonder();return "已关闭偶遇奇闻，仍可点播";}
        var tale=Oddity.All.FirstOrDefault(t=>t.Key==arg);
        if(tale==null)return "wonder clock 怀表　wonder nine 最强　wonder dream 枕头　wonder on / off";
        if(!timer.Enabled)return "请先输入 show 恢复桌面";
        if(pets.Any(p=>p.Held))return "请先松开手中的角色";
        var area=Screen.PrimaryScreen!.WorkingArea;
        if(area.Width<400 || area.Height<240)return "工作区太小，暂时无法试映";
        var ids=tale.Guests.Prepend(tale.Host).Take(limit).ToArray();
        Automatic(); ClearSite();
        fixedCast=ids;wish=tale;
        foreach(var p in Active.Where(p=>ids.Contains(p.Id)))
        {
            p.Spawn(cache,Spot(p.Id,ids)); p.Remaining=60;
        }
        return $"奇闻试映 · {tale.Title}，演完恢复随机来访";
    }
    void StopWonder()
    {
        bool directed=wish!=null || wonder?.Directed==true;
        wish=null;
        if(wonder!=null)
        {
            if(!wonder.Actor.IsDisposed)wonder.Actor.F.EndScene();
            wonder.Dispose();wonder=null;
            afterWonder=now+traceRng.Next(1800,3601);
            nextShow=Math.Max(nextShow,now+15);
        }
        if(directed){fixedCast=null;target=RollCrowd();arrival=now+4;}
    }
    bool UpdateWonder(double dt)
    {
        if(wonder!=null)
        {
            if(!wonder.Intact){StopWonder();return true;}
            if(!wonder.Advance(dt))
            {
                var t=wonder.Tale;
                gazette.Record(new(localTime,wonder.Directed?"试映":"奇闻",t.Title,t.Detail,[t.Host]));
                StopWonder();
            }
            return true;
        }
        Oddity? tale=wish;
        if(tale!=null)
        {
            if(fixedCast==null || pets.Count!=fixedCast.Length || !fixedCast.All(i=>pets.Any(p=>p.Id==i && p.Idle && p.F.Age>=.5)))return true;
        }
        else
        {
            if(!wonders || now<afterWonder || !QuietTable || dropped!=null || now<nextShow || pets.Any(p=>p.F.Busy || p.F.Seated))return false;
            afterWonder=now+5;
            tale=Oddity.All.FirstOrDefault(t=>pets.Any(p=>p.Id==t.Host && p.Idle && p.Remaining>6 &&
                p.ScreenArea.Contains(new Rectangle(Feet(p).X-80,Feet(p).Y-116,160,144)) &&
                pets.Where(q=>q!=p).All(q=>!Nestled(Feet(q),Feet(p)))));
            if(tale==null)return false;
        }
        wonder=new(tale,pets.Single(p=>p.Id==tale.Host),wish!=null);
        wish=null;wonder.Advance(0);
        return true;
    }
}
