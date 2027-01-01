// Real pets retain their own hit boxes. One click-through window carries
// the shared foreground, so a thrown object can travel between actors.
sealed class Performance(Pet[] actors,LinkTape tape,Performance.Layout layout,Rectangle area)
{
    public sealed record Layout(Rectangle Stage,Cue[][] Tracks,int LeadIn,bool Flip);
    public int Length => layout.LeadIn+Chase.Beats;
    public bool Intact => actors.All(p=>!p.IsDisposed && p.Free && p.F.OnStage && p.ScreenArea==area);
    PlayWindow? foreground;
    int page = -1, displayed = -1;
    public void Apply(int beat)
    {
        for(int i=0;i<actors.Length;i++) actors[i].F.PlayCue(layout.Tracks[i][beat]);
        page=beat-layout.LeadIn;
    }
    // Advance the score in real time, but sample the foreground only on
    // the same display tick as its actors, including at 4 and 16 fps.
    public void Present()
    {
        if(page<0 || page==displayed || !actors[0].Visible)return;
        displayed=page;
        foreground ??= new PlayWindow { Bounds=layout.Stage };
        foreground.Display(tape.Art[page],layout.Flip);
        if(!foreground.Visible)foreground.Show(actors[0]);
    }
    public void Stop()
    {
        foreground?.Dispose(); foreground=null;
        foreach(var p in actors)if(!p.IsDisposed)p.F.EndScene();
    }
    internal static Bitmap? Decode(string encoded,bool mirror)
    {
        try
        {
            using var stream=new MemoryStream(Convert.FromBase64String(encoded));
            using var png=new Bitmap(stream);
            if(mirror)png.RotateFlip(RotateFlipType.RotateNoneFlipX);
            return new Bitmap(png);
        }
        catch(Exception ex) when(ex is FormatException or ArgumentException or System.Runtime.InteropServices.ExternalException)
        {
            // Drop only the broken foreground exposure. The actors keep their cues.
            return null;
        }
    }
    sealed class PlayWindow : Glass
    {
        Bitmap? image;
        protected override CreateParams CreateParams
        {
            get {var p=base.CreateParams;p.ExStyle|=0x20;return p;}
        }
        public void Display(string encoded,bool mirror)
        {
            var next=Decode(encoded,mirror);
            image?.Dispose(); image=next;
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            if(image!=null)PaintPixels(e.Graphics,image,Point.Empty);
        }
        protected override void Dispose(bool disposing)
        {
            if(disposing){ image?.Dispose();image=null; }
            base.Dispose(disposing);
        }
    }

    public static Performance? Prepare(Chase score,Pet[] cast,List<Pet> all)
    {
        var actors=score.Ids.Select(id=>cast.Single(p=>p.Id==id)).ToArray();
        var area=actors[0].ScreenArea;
        if(actors.Any(p=>p.ScreenArea!=area))return null;
        Point Feet(Pet p)=>new(Grid(p.B.X),Grid(p.B.Y));
        Point[] others=all.Except(actors).Where(p=>p.ScreenArea==area).Select(Feet).ToArray();
        try
        {
            var tape=LinkTape.Read(score);
            var layout=Arrange(tape.Tracks,area,actors.Select(Feet).ToArray(),others);
            return layout==null ? null : new Performance(actors,tape,layout,area);
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException)
        {
            // A locally customised pack may lack an expanded scene.
            Sprites.Replaced(LinkTape.PathOf(score.Key));
            return null;
        }
    }

    static int Grid(double x)=>2*(int)Math.Round(x/2);
    internal static Layout? Arrange(Cue[][] local,Rectangle area,Point[] starts,Point[] others)
    {
        var canvas=StageArt.Playhouse;
        var safe=Rectangle.Inflate(area,-8,-8);
        if(safe.Width<canvas.Width || safe.Height<canvas.Height)return null;
        int left=safe.Left+canvas.AnchorX, right=safe.Right-canvas.Width+canvas.AnchorX;
        int top=safe.Top+canvas.AnchorY, bottom=safe.Bottom-canvas.Height+canvas.AnchorY;
        int cx=Grid(starts.Average(p=>p.X)), cy=Grid(starts.Average(p=>p.Y));
        int dir=(starts[0].X-starts[1].X)*(local[0][0].X-local[1][0].X)<0?-1:1;
        // Mirror the whole scene together, never reverse gravity or its story.
        foreach(int sign in new[]{dir,-dir})
        foreach(int dy in new[]{0,-100,100})
        foreach(int dx in new[]{0,96,-96,192,-192})
        {
            int x=Math.Clamp(cx+dx,left,right), y=Math.Clamp(cy+dy,top,bottom);
            var stage=new Rectangle(x-canvas.AnchorX,y-canvas.AnchorY,canvas.Width,canvas.Height);
            if(others.Any(p=>stage.IntersectsWith(new Rectangle(p.X-36,p.Y-88,72,88)))) continue;
            var targets=local.Select(row=>new Point(x+sign*row[0].X,y+row[0].Y)).ToArray();
            double approach=starts.Select((p,i)=>double.Hypot(p.X-targets[i].X,p.Y-targets[i].Y)).Max();
            if(approach>420)continue;
            int lead=approach<4?0:(int)Math.Ceiling(approach/21);
            var rows=local.Select((row,i)=>{
                var start=starts[i];var dest=targets[i];
                int face=Math.Sign(dest.X-start.X);
                var walk=Enumerable.Range(0,lead).Select(t=>new Cue(
                    Grid(start.X+(dest.X-start.X)*t/(double)lead),Grid(start.Y+(dest.Y-start.Y)*t/(double)lead),
                    face==0?sign*row[0].Face:face,start==dest?Pose.Idle:Pose.Cruise,t));
                return walk.Concat(row.Select(c=>c with{X=x+sign*c.X,Y=y+c.Y,Face=sign*c.Face})).ToArray();
            }).ToArray();
            // Contact and crossings between performers are authored. Only
            // uninvolved pets must stay clear of every approach and pose.
            if(rows.Any(row=>row.Any(p=>others.Any(q=>Math.Abs(p.X-q.X)<76 && Math.Abs(p.Y-q.Y)<90)))) continue;
            return new(stage,rows,lead,sign<0);
        }
        return null;
    }
}
