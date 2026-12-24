using System.Drawing.Drawing2D;
using System.Drawing.Text;

internal sealed record Bulletin(DateTime At, string Category, string Headline, string Detail, int[] Cast, string? Item = null, bool Separate=false);

// An issue consists only of the events supplied by the colony. Illustrations
// use the same sprite cache as the actors and never sample the desktop.
internal sealed class Bunbun : Form
{
    const int W=850, H=568, Rows=5;
    static readonly Color Ink=Color.FromArgb(46,43,42), Red=Color.FromArgb(168,46,34),
        Paper=Color.FromArgb(251,242,218), Sepia=Color.FromArgb(104,85,67),
        Rule=Color.FromArgb(177,151,118), Wash=Color.FromArgb(242,225,194);

    Bulletin[][] issues=[];
    int issue, article;
    Bulletin[] Edition => issues.Length==0 ? [] : issues[issue];
    int Page => article/Rows;
    int Pages => (Edition.Length+Rows-1)/Rows;

    enum Target { None, Close, Older, Newer, Prev, Next, Row }
    readonly record struct Link(Target What, int Index=0);
    Link hover;
    Point? drag;
    static readonly Rectangle CloseBox=new(788,27,36,36), Older=new(503,49,38,36),
        Newer=new(731,49,38,36), Prev=new(530,463,79,32), Next=new(737,463,79,32);
    static Rectangle Row(int i)=>new(530,170+i*56,286,54);

    public Bunbun()
    {
        Text="文文。新闻 · 幻想乡地方版";
        FormBorderStyle=FormBorderStyle.None;
        AutoScaleMode=AutoScaleMode.None;
        StartPosition=FormStartPosition.Manual;
        DoubleBuffered=TopMost=KeyPreview=true;
        ShowInTaskbar=false;
        BackColor=Paper;
        ClientSize=new(W,H);
    }

    internal void ReadIssue(IReadOnlyList<Bulletin> newestFirst)
    {
        // Keep a reader on the same story if an event arrives mid-article.
        Bulletin? bookmark=Visible && Edition.Length>0 ? Edition[article] : null;
        issues=newestFirst.GroupBy(n=>n.At.Date).Select(day=>day.ToArray()).ToArray();
        issue=article=0;
        if(bookmark!=null)
        {
            int i=Array.FindIndex(issues,day=>day[0].At.Date==bookmark.At.Date);
            if(i>=0)
            {
                int j=Array.IndexOf(issues[i],bookmark);
                if(j<0)j=Array.FindIndex(issues[i],n=>n.At==bookmark.At && n.Headline==bookmark.Headline);
                if(j>=0){issue=i;article=j;}
            }
        }
        hover=default;
        Invalidate();
    }

    void Fit(Rectangle area,Point center,int dpi)
    {
        double z=Math.Min(dpi/96d,Math.Min((area.Width-16d)/W,(area.Height-16d)/H));
        int w=(int)Math.Round(W*z), h=(int)Math.Round(H*z);
        Bounds=new(Math.Clamp(center.X-w/2,area.Left,area.Right-w),
            Math.Clamp(center.Y-h/2,area.Top,area.Bottom-h),w,h);
    }
    protected override void OnVisibleChanged(EventArgs e)
    {
        if(Visible)
        {
            issue=article=0;
            hover=default;
            drag=null;
            var area=Screen.FromPoint(Cursor.Position).WorkingArea;
            Fit(area,new(area.Left+area.Width/2,area.Top+area.Height/2),DeviceDpi);
        }
        base.OnVisibleChanged(e);
    }
    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        var rect=e.SuggestedRectangle;
        Fit(Screen.FromRectangle(rect).WorkingArea,new(rect.Left+rect.Width/2,rect.Top+rect.Height/2),e.DeviceDpiNew);
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if(e.CloseReason==CloseReason.UserClosing){ e.Cancel=true; Hide(); }
        base.OnFormClosing(e);
    }

    void Open(int date,int row)
    {
        if(date<0 || date>=issues.Length || row<0 || row>=issues[date].Length)return;
        issue=date; article=row;
        UpdateHover(PointToClient(Cursor.Position));
        Invalidate();
    }
    void Browse(int delta)
    {
        if(Edition.Length==0)return;
        if(article+delta>=Edition.Length)Open(issue+1,0);
        else if(article+delta<0){ if(issue>0)Open(issue-1,issues[issue-1].Length-1); }
        else Open(issue,article+delta);
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        switch(e.KeyCode)
        {
            case Keys.Escape: Hide();break;
            case Keys.Up: Browse(-1);break;
            case Keys.Down: Browse(1);break;
            case Keys.Left: Open(issue+1,0);break;
            case Keys.Right: Open(issue-1,0);break;
            case Keys.Home: Open(issue,0);break;
            case Keys.End: Open(issue,Edition.Length-1);break;
            case Keys.PageUp: Open(issue,(Page-1)*Rows);break;
            case Keys.PageDown: Open(issue,(Page+1)*Rows);break;
            default: base.OnKeyDown(e);return;
        }
        e.SuppressKeyPress=true;
    }
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        if(e.Delta!=0)Browse(-Math.Sign(e.Delta));
    }
    Link Hit(Point p)
    {
        p=new(p.X*W/ClientSize.Width,p.Y*H/ClientSize.Height);
        if(CloseBox.Contains(p))return new(Target.Close);
        if(Older.Contains(p) && issue+1<issues.Length)return new(Target.Older);
        if(Newer.Contains(p) && issue>0)return new(Target.Newer);
        if(Prev.Contains(p) && Page>0)return new(Target.Prev);
        if(Next.Contains(p) && Page+1<Pages)return new(Target.Next);
        for(int i=0;i<Rows && Page*Rows+i<Edition.Length;i++)
            if(Row(i).Contains(p))return new(Target.Row,i);
        return default;
    }
    void UpdateHover(Point p)
    {
        var next=Hit(p);
        Cursor=next.What==Target.None ? Cursors.Default : Cursors.Hand;
        if(next==hover)return;
        hover=next;Invalidate();
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if(drag is Point offset && e.Button==MouseButtons.Left)
            Location=Cursor.Position-new Size(offset);
        else UpdateHover(e.Location);
    }
    protected override void OnMouseLeave(EventArgs e)
    {
        hover=default;
        Invalidate();
        base.OnMouseLeave(e);
    }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if(e.Button!=MouseButtons.Left)return;
        var link=Hit(e.Location);
        switch(link.What)
        {
            case Target.Close: Hide();break;
            case Target.Older: Open(issue+1,0);break;
            case Target.Newer: Open(issue-1,0);break;
            case Target.Prev: Open(issue,(Page-1)*Rows);break;
            case Target.Next: Open(issue,(Page+1)*Rows);break;
            case Target.Row: Open(issue,Page*Rows+link.Index);break;
            default: if(e.Y*H<114*ClientSize.Height)drag=e.Location;break;
        }
    }
    protected override void OnMouseUp(MouseEventArgs e) => drag=null;

    static void Fill(Graphics g,Color color,Rectangle box)
    {
        using var b=new SolidBrush(color);
        g.FillRectangle(b,box);
    }
    static void Border(Graphics g,Color color,Rectangle box)
    {
        using var pen=new Pen(color);
        g.DrawRectangle(pen,box);
    }
    static void Print(Graphics g,string text,float size,RectangleF box,Color color,
        StringAlignment align=StringAlignment.Near,bool bold=false,string face="Microsoft YaHei UI",bool wrap=false)
    {
        using var brush=new SolidBrush(color);
        using var font=new Font(face,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
        using var fmt=new StringFormat{
            Alignment=align,LineAlignment=wrap?StringAlignment.Near:StringAlignment.Center,
            Trimming=StringTrimming.EllipsisCharacter,
            FormatFlags=wrap?StringFormatFlags.LineLimit:StringFormatFlags.NoWrap
        };
        g.DrawString(text,font,brush,box,fmt);
    }
    const StringAlignment Center=StringAlignment.Center, RightAlign=StringAlignment.Far;
    void ButtonFace(Graphics g,Rectangle box,Target target,string label,bool active,bool date=false)
    {
        bool hot=active && hover.What==target;
        if(hot)Fill(g,Red,box);
        Border(g,hot?Red:active?Ink:Rule,box);
        Print(g,label,date?22:14,box,hot?Paper:active?Ink:Rule,Center,true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g=e.Graphics;
        g.ScaleTransform(ClientSize.Width/(float)W,ClientSize.Height/(float)H);
        g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        g.Clear(Paper);
        Border(g,Ink,new(1,1,W-3,H-3));
        Border(g,Ink,new(5,5,W-11,H-11));
        Border(g,Rule,new(9,9,W-19,H-19));
        Masthead(g);
        Fill(g,Ink,new(32,109,786,3));
        Fill(g,Ink,new(32,115,786,1));
        if(Edition.Length==0)Empty(g);
        else
        {
            Article(g,Edition[article]);
            Fill(g,Rule,new(510,134,1,360));
            Contents(g);
        }
        Fill(g,Ink,new(32,510,786,2));
        Fill(g,Red,new(34,521,26,26));
        Print(g,"文",20,new(34,521,26,26),Paper,Center,true,"KaiTi");
        Print(g,"主笔　射命丸文",14,new(68,519,220,30),Ink,bold:true);
        Print(g,"↑ ↓  选读       ← →  换期       PgUp / PgDn  翻页       Esc  收起",13,new(270,518,550,31),Sepia,RightAlign);
    }

    void Masthead(Graphics g)
    {
        // Newsprint crow and a folded dispatch in a vermilion sun.
        using var seal=new SolidBrush(Red);
        g.FillEllipse(seal,35,32,68,68);
        string[] bird=[
            "     ###       ", "    ##o##      ", "   #######ooo  ", "  #######      ",
            "  ########     ", " #########     ", " #####.###     ", "#####..###     ",
            "#### ..##      ", "##   # #       ", "  ooooooooooo  ", "  ooooooooooo  ",
            "  ##ooooooooo  "];
        for(int y=0;y<bird.Length;y++)for(int x=0;x<bird[y].Length;x++)
        {
            char c=bird[y][x];if(c==' ')continue;
            Fill(g,c=='#'?Ink:c=='o'?Paper:Sepia,new(39+x*4,39+y*4,4,4));
        }
        Print(g,"文文。新闻",48,new(114,26,279,78),Ink,Center,true,"KaiTi");
        Border(g,Red,new(405,40,61,48));
        Border(g,Red,new(408,43,55,42));
        Print(g,"幻想乡",14,new(406,44,59,20),Red,Center,true,"SimSun");
        Print(g,"地方版",14,new(406,64,59,20),Red,Center,true,"SimSun");
        var day=Edition.Length==0 ? DateTime.Today : Edition[0].At.Date;
        ButtonFace(g,Older,Target.Older,"‹",issue+1<issues.Length,true);
        ButtonFace(g,Newer,Target.Newer,"›",issue>0,true);
        Print(g,$"{day:yyyy 年 M 月 d 日}",17,new(542,37,188,32),Ink,Center,true);
        Print(g,$"星期{"日一二三四五六"[(int)day.DayOfWeek]}   ·   本期 {Edition.Length} 则",13,new(542,66,188,24),Sepia,Center);
        bool hot=hover.What==Target.Close;
        if(hot)Fill(g,Red,CloseBox);
        using var pen=new Pen(hot?Paper:Ink,2);
        g.DrawLine(pen,798,37,814,53);
        g.DrawLine(pen,798,53,814,37);
    }

    void Contents(Graphics g)
    {
        Fill(g,Red,new(530,136,5,20));
        Print(g,"本 期 目 录",17,new(541,128,156,34),Ink,bold:true,face:"SimSun");
        Print(g,$"存档 {issues.Length} 期",13,new(699,128,119,34),Sepia,RightAlign);
        Fill(g,Ink,new(530,163,286,1));
        for(int i=0;i<Rows;i++)
        {
            int index=Page*Rows+i;
            if(index>=Edition.Length)break;
            var entry=Edition[index];var box=Row(i);
            bool selected=index==article;
            if(selected)Fill(g,Red,box);
            else if(hover==new Link(Target.Row,i))Fill(g,Wash,box);
            if(i>0)Fill(g,Rule,new(box.Left,box.Top-1,box.Width,1));
            Print(g,$"{entry.At:HH:mm}",13,new(box.Left+9,box.Top+3,56,21),selected?Paper:Red,bold:true);
            Print(g,entry.Category,12,new(box.Left+65,box.Top+3,104,21),selected?Paper:Sepia);
            Print(g,entry.Headline,15,new(box.Left+8,box.Top+22,271,29),selected?Paper:Ink,bold:true);
        }
        ButtonFace(g,Prev,Target.Prev,"上页",Page>0);
        ButtonFace(g,Next,Target.Next,"下页",Page+1<Pages);
        Print(g,$"{Page+1}  /  {Pages}",15,new(614,463,117,32),Ink,Center);
    }

    void Article(Graphics g,Bulletin news)
    {
        Fill(g,Red,new(34,134,78,25));
        Print(g,news.Category,14,new(34,134,78,25),Paper,Center,true);
        Print(g,$"{news.At:HH:mm}",14,new(118,132,63,28),Sepia,bold:true);
        Fill(g,Rule,new(182,146,243,1));
        Print(g,article==0?"头条":$"第 {article+1} 则",13,new(424,132,68,28),Red,RightAlign,true);
        Print(g,news.Headline,26,new(28,165,467,44),Ink,bold:true,face:"SimSun");
        var ids=news.Cast.Where(id=>id>=0 && id<Roster.Count).Take(10).ToArray();
        Illustration(g,ids,news.Item,news.At.Hour);
        var names=ids.Select(id=>Roster.Names[id]).ToArray();
        string credit=names.Length==0?"幻想乡观测记":string.Join(news.Separate?"　接力　":"　·　",names);
        if(credit.Length<=34)
            Print(g,credit,13,new(30,368,465,27),Sepia,Center);
        else
        {
            // Never lose a cast member to a long ensemble credit line.
            int cut=(names.Length+1)/2;
            Print(g,string.Join(" · ",names[..cut]),12,new(30,366,465,17),Sepia,Center);
            Print(g,string.Join(" · ",names[cut..]),12,new(30,383,465,17),Sepia,Center);
        }
        Print(g,news.Detail,17,new(30,401,464,97),Ink,wrap:true);
    }
    void Empty(Graphics g)
    {
        Print(g,"编辑部还在等第一封来稿",25,new(35,138,780,49),Ink,Center,true,"SimSun");
        var state=g.Save();g.TranslateTransform(162,-10);
        Illustration(g,[],null,DateTime.Now.Hour);
        g.Restore(state);
        Print(g,"桌上有了新鲜事，文就会把它写进报纸。",16,new(25,372,800,36),Ink,Center);
        Print(g,"也可以在调试台输入下方指令，看看谁会捡到魔导书。",15,new(25,405,800,34),Sepia,Center);
        Print(g,"trace demo book",19,new(25,445,800,35),Red,Center,true,"Consolas");
    }
    static void Illustration(Graphics g,int[] ids,string? item,int hour)
    {
        // Low-resolution woodcut, with the time of the event rather than the
        // current hour. Repeatable scenery avoids visual changes on hover.
        bool night=hour<5 || hour>=20, dusk=hour>=17 || hour<8;
        Color sky=night?Color.FromArgb(50,53,83):dusk?Color.FromArgb(251,200,146):Color.FromArgb(223,231,219);
        Color far=night?Color.FromArgb(72,82,112):dusk?Color.FromArgb(188,144,123):Color.FromArgb(169,192,179);
        Color near=night?Color.FromArgb(40,47,74):dusk?Color.FromArgb(135,105,95):Color.FromArgb(108,139,128);
        Color ground=night?Color.FromArgb(28,34,53):Color.FromArgb(80,89,80);
        var box=new Rectangle(34,216,456,146);
        var state=g.Save();
        g.SetClip(box);
        g.TranslateTransform(box.Left,box.Top);
        void Tile(Color c,int x,int y,int w,int h)=>Fill(g,c,new(x*2,y*2,w*2,h*2));
        Tile(sky,0,0,228,73);
        for(int y=-12;y<=12;y++)
        {
            int r=(int)Math.Sqrt(156-y*y);
            Tile(night?Paper:Color.FromArgb(212,94,68),184-r,20+y,2*r+1,1);
        }
        if(night)
        {
            var stars=new Random(516);
            for(int i=0;i<50;i++)Tile(Paper,stars.Next(228),stars.Next(32),1,1);
        }
        else foreach(var (x,y) in new[]{(5,13),(27,19),(71,9),(159,23),(195,15)})
        {
            Tile(Paper,x,y,26,1);Tile(Paper,x+9,y-2,11,2);Tile(Paper,x+22,y+2,16,1);
        }
        void Ridge(Color color,params int[] heights)
        {
            for(int i=0;i<heights.Length-1;i++)
            {
                int a=heights[i],b=heights[i+1];
                for(int j=0;j<20;j++)
                {
                    int y=a+(b-a)*j/20;
                    Tile(color,i*20+j,y,1,73-y);
                }
            }
        }
        Ridge(far,32,27,34,25,32,40,30,33,29,37,23,31,28);
        Ridge(near,35,48,44,52,51,43,47,42,49,39,42,37,34);
        foreach(int x in new[]{2,11,20,29,201,213,222})
        {
            int y=20+x*11%14;
            Tile(ground,x-1,y,2,63-y);
            for(int j=0;j<4;j++)
            {
                int z=y+j*6,w=j+4;
                Tile(ground,x-w,z,2*w,2);Tile(ground,x-w-3,z+2,2*w+6,2);
                Tile(ground,x-w+2,z-2,2*w-4,2);
            }
        }
        Tile(ground,0,61,228,12);
        for(int x=0;x<228;x+=5)
            Tile(near,x,63+(x*7%9),3,1);
        void Image(Bitmap png,int x,int y)=>g.DrawImage(png,new Rectangle(x,y,png.Width,png.Height),
            0,0,png.Width,png.Height,GraphicsUnit.Pixel);
        if(item!=null && item.StartsWith("Village/Fair/"))
        {
            // Party photographs use a half-size pixel grid so even ten names
            // get a place beside the shrine without covering the offering table.
            using var hall=TaleCels.ForNews(item);
            g.InterpolationMode=InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode=PixelOffsetMode.Half;
            g.DrawImage(hall,new Rectangle(138,12,180,92),0,0,360,184,GraphicsUnit.Pixel);
            for(int i=0;i<ids.Length;i++)
            {
                var p=VillageScore.Seat(Point.Empty,i);
                int x=228+p.X*2/3,y=136+p.Y/2;
                var cel=Sprites.Frame(ids[i],Pose.Idle,0,x>228);
                g.DrawImage(cel,new Rectangle(x-18,y-44,36,44),0,0,72,88,GraphicsUnit.Pixel);
            }
            g.Restore(state);Border(g,Ink,box);Border(g,Ink,Rectangle.Inflate(box,3,3));return;
        }
        bool prop=!string.IsNullOrEmpty(item);
        int slots=ids.Length+(prop?1:0), step=Math.Min(108,376/Math.Max(1,slots-1));
        int CenterX(int index)=>228+(2*index+1-slots)*step/2;
        int middle=(ids.Length+1)/2;
        for(int i=0;i<ids.Length;i++)
        {
            int cx=CenterX(i+(prop && i>=middle?1:0));
            Fill(g,Ink,new(cx-21,123,42,4));
            Image(Sprites.Frame(ids[i],Pose.Idle,0,cx>228),cx-36,36);
        }
        if(prop)
        {
            using var sprite=TaleCels.ForNews(item!);
            Image(sprite,CenterX(middle)-sprite.Width/2,100-sprite.Height*3/4);
        }
        g.Restore(state);
        Border(g,Ink,box);
        Border(g,Ink,Rectangle.Inflate(box,3,3));
    }
}
