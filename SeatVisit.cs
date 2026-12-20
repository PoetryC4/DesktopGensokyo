// A visit borrows exactly two existing pets. Keep the first sitter where
// she is, including when the edge carrying her moves during a conversation.
internal sealed class SeatVisit
{
    readonly Pet host,guest;
    readonly Rectangle area;
    readonly int sign;
    readonly ChatScore score;
    readonly double start;
    readonly bool captions;
    readonly bool onEdge;
    int last=-1;
    ChatWindow? art;
    internal Teatime Script { get; }
    internal int Beat => last;
    internal bool Completed {get; private set;}
    internal bool Captions => captions;
    internal SeatVisit(Teatime script,Pet seated,Pet visitor,double now,bool requested,bool text)
    {
        Script=script;host=seated;guest=visitor;area=host.ScreenArea;
        int gap=(int)Math.Round(Math.Abs(guest.B.X-host.B.X));
        int dy=(int)Math.Round(guest.B.Y-host.B.Y);
        score=new ChatScore(host.Id==script.A,gap,dy);
        sign=-score.HostSide*Math.Sign(guest.B.X-host.B.X);
        // Natural invitations come from a seated character. Do not replay
        // the first crouch or snap a guest across the room.
        start=requested?now:now-.8;
        captions=text;
        onEdge=host.B.Ground.HasValue;
        Apply(requested?0:8);
    }

    internal static bool Clear(Pet h,Pet g,List<Pet> pets)
    {
        var area=h.ScreenArea;
        if(g.ScreenArea!=area || !g.Free || !g.F.CanJoin || g.B.Ground!=null && g.B.Ground!=h.B.Ground)return false;
        double dx=g.B.X-h.B.X,dy=g.B.Y-h.B.Y;
        if(Math.Abs(dx)<ChatScore.Spacing || Math.Abs(dy)>80 || double.Hypot(dx,dy)>260)return false;
        double dest=h.B.X+Math.Sign(dx)*ChatScore.Spacing;
        if(dest<area.Left+36 || dest>area.Right-36 || h.B.Y<area.Top+88 || h.B.Y>area.Bottom)return false;
        if(h.B.Ground is Edge e && (!e.Holds(dest-24) || !e.Holds(dest+24) ||
            !e.Holds(g.B.X) || !e.Holds(h.B.X)))return false;
        double left=Math.Min(g.B.X,h.B.X)-72,right=Math.Max(g.B.X,h.B.X)+72;
        double top=Math.Min(g.B.Y,h.B.Y)-88,bottom=Math.Max(g.B.Y,h.B.Y)+88;
        bool Occupied(double x,double y)=>x>left && x<right && y>top && y<bottom;
        foreach(var p in pets)
        {
            if(p==h || p==g || p.ScreenArea!=area)continue;
            var target=p.F.MeetingPoint;
            if(Occupied(p.B.X,p.B.Y) || Occupied(target.x,target.y))return false;
        }
        return true;
    }
    internal bool Advance(double now,List<Edge> lines)
    {
        if(!host.Free || !guest.Free || !host.F.OnStage || !guest.F.OnStage ||
            host.IsDisposed || guest.IsDisposed || host.ScreenArea!=area || guest.ScreenArea!=area)
        { Stop(); return false; }
        if(onEdge)
        {
            // Match Body.Follow's support rules without letting a falling edge
            // teleport either pet, or changing the independent voice timings.
            var old=host.B.Ground;
            var probe=new Body { X=host.B.X,Y=host.B.Y,Ground=old };
            if(!probe.Follow(lines) || probe.Ground is not Edge edge)
            { Stop(true); return false; }
            double dx=probe.X-host.B.X;
            if(!edge.Holds(guest.B.X+dx) || probe.Y<area.Top+88 || probe.Y>area.Bottom ||
                Math.Min(probe.X,guest.B.X+dx)<area.Left+36 || Math.Max(probe.X,guest.B.X+dx)>area.Right-36)
            { Stop(); return false; }
            host.B.X=probe.X; host.B.Y=probe.Y; host.B.Ground=edge;
        }
        int beat=(int)((now-start)*10+1e-7);
        if(beat>=score.Length){ Completed=true; Stop(); return false; }
        if(last!=beat || onEdge)Apply(beat);
        return true;
    }
    void Apply(int beat)
    {
        var moment=score.At(beat,Script.Motif);
        double cx=host.B.X-sign*score.HostSide*ChatScore.Spacing/2,cy=host.B.Y;
        var edge=host.B.Ground;
        void Position(Pet p,ChatScore.Actor actor)
        {
            p.F.ChatFrame(actor,beat,sign,cx+sign*actor.X,cy+actor.Y,actor.Y==0?edge:null);
        }
        Position(host,host.Id==Script.A?moment.A:moment.B);
        Position(guest,guest.Id==Script.A?moment.A:moment.B);
        last=beat;
    }
    internal void Present()
    {
        var moment=score.At(last,Script.Motif);
        double cx=host.B.X-sign*score.HostSide*ChatScore.Spacing/2,cy=host.B.Y;
        if(moment.Prop<0 || !host.Visible)
        {
            art?.Hide();
            return;
        }
        art ??= new ChatWindow(Script,sign);
        art.Display((int)Math.Round(cx),(int)Math.Round(cy),area,moment.Prop,captions?moment.Line:-1);
        if(!art.Visible)art.Show(host);
    }
    internal void Stop(bool lostSupport=false)
    {
        art?.Dispose(); art=null;
        if(!host.IsDisposed)host.F.EndChat(lostSupport);
        if(!guest.IsDisposed)guest.F.EndChat(lostSupport);
    }
}

internal sealed class ChatWindow(Teatime t,int sign) : Glass
{
    readonly Font letters=new("Microsoft YaHei UI",13,FontStyle.Bold,GraphicsUnit.Pixel);
    int prop=-1,line=-1;
    Rectangle work;
    Bitmap? image;
    protected override CreateParams CreateParams
    {
        get { var p=base.CreateParams;p.ExStyle|=0x20;return p; }
    }
    internal void Display(int x,int y,Rectangle area,int next,int words)
    {
        var rect=new Rectangle(x-80,y-124,160,158);
        if(Bounds==rect && next==prop && words==line)return;
        if(prop!=next)
        {
            image?.Dispose();
            image=StageArt.ChatProp(t.Motif,next);
            if(sign<0)image.RotateFlip(RotateFlipType.RotateNoneFlipX);
            prop=next;
        }
        work=area; line=words; Bounds=rect;
        Invalidate();
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g=e.Graphics;
        if(image!=null)PaintPixels(g,image,Point.Empty);
        if(line<0)return;
        string text=line==0?t.First:line==1?t.Reply:t.End;
        const TextFormatFlags flags=TextFormatFlags.NoPadding|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|
            TextFormatFlags.VerticalCenter|TextFormatFlags.HorizontalCenter;
        int speaker=80+(line==1?36:-36)*sign;
        int left=Math.Max(0,work.Left-Left),right=Math.Min(160,work.Right-Left);
        int w=Math.Min(right-left,TextRenderer.MeasureText(g,text,letters,Size.Empty,flags).Width+18);
        int x=Math.Clamp(speaker-w/2,left,right-w);
        bool under=work.Top-Top>12;
        int y=under?132:Math.Max(4,work.Top-Top);
        using var ink=new SolidBrush(Color.FromArgb(47,33,61));
        using var fill=new SolidBrush(line==1?Color.FromArgb(214,247,255):Color.FromArgb(255,239,204));
        void Box(int l,int top,int width,int height,Brush brush)
        {
            g.FillRectangle(brush,l+4,top,width-8,height);
            g.FillRectangle(brush,l,top+4,width,height-8);
            g.FillRectangle(brush,l+2,top+2,width-4,height-4);
        }
        Box(x,y,w,26,ink); Box(x+2,y+2,w-4,22,fill);
        for(int i=0;i<4;i++)
        {
            int top=under?y-2*i:y+24+2*i;
            g.FillRectangle(ink,speaker-7+2*i,top,14-4*i,2);
            if(i<3)g.FillRectangle(fill,speaker-5+2*i,top,10-4*i,2);
        }
        TextRenderer.DrawText(g,text,letters,new Rectangle(x,y,w,26),ink.Color,flags);
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing){image?.Dispose();image=null;letters.Dispose();}
        base.Dispose(disposing);
    }
}
