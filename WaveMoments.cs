using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    // A short optional curtain call between scoring and the trip home.
    // It draws the same actors on the spell surface. No new desktop forms,
    // collision objects, roster slots or changes to the real visitor clocks.
    internal static bool Aftermath(Graphics g,PlayField f,Size size)
    {
        int t=f.Tick-f.CodaTick;
        if(t<0 || t>=f.ExtraBeats)return false;
        var actors=f.Runners.ToDictionary(r=>r.Id,r=>r.Pos);
        var drawn=new HashSet<int>();
        Vector2 Keep(Vector2 p)=>Vector2.Clamp(p,new(38,95),new(size.Width-38,size.Height-45));
        void Actor(int id,Pose pose,Vector2 p,bool left=false)
        {
            var q=Keep(p);
            SpellStage.PaintActor(g,id,new(q.X,q.Y),pose,t,left);
            drawn.Add(id);
        }
        void Stamp(MobKind kind,Vector2 p,bool open=false)
        {
            var key=(kind,(t/2)&3,open,false,false,false);
            if(!figures.TryGetValue(key,out var sprite))
                figures[key]=sprite=MakeMob(kind,(t/2)&3,open,false,false,false);
            Print(g,sprite,p);
        }
        void Quip(Vector2 p,string text)
        {
            using var font=new Font("Microsoft YaHei UI",14,FontStyle.Bold,GraphicsUnit.Pixel);
            int w=18+text.Length*15;
            int x=Math.Clamp((int)p.X-w/2,4,size.Width-w-4);
            int y=(int)p.Y+(p.Y<130?44:-69);
            using var ink=new SolidBrush(Rgb(Ink));
            using var paper=new SolidBrush(Rgb(Ivory));
            g.FillRectangle(ink,x-2,y,w+4,22);
            g.FillRectangle(ink,x,y-2,w,26);
            g.DrawString(text,font,paper,x+6,y+1);
        }
        if(f.Blame && actors.TryGetValue(0,out var reimu) && actors.TryGetValue(1,out var marisa))
        {
            Actor(0,t<6?Pose.Shock:Pose.Look,reimu,reimu.X>marisa.X);
            Actor(1,t<12?Pose.Hover:Pose.Think,marisa,marisa.X<reimu.X);
            if(t is >=4 and <18)Quip(Keep(reimu),"魔理沙！");
        }
        else if(f.CurrentWave.Kind is WaveKind.Books or WaveKind.Lasers)
        {
            if(actors.TryGetValue(7,out var witch))
            {
                Actor(7,Pose.Trick,witch);
                if(t<10)Stamp(MobKind.GreenBook,Keep(witch+new Vector2(-120+10*t,-65+6*t)),t>5);
            }
            if(actors.TryGetValue(1,out var thief))
            {
                int sign=thief.X<size.Width/2?1:-1;
                var run=Keep(thief+new Vector2(sign*8*Max(0,Min(t-10,23-t)),0));
                Actor(1,t<10?Pose.Treasure:Pose.Cruise,run,sign<0);
                Stamp(MobKind.RedBook,run+new Vector2(sign*Max(21,105-t*10),8),t<9);
                if(actors.TryGetValue(6,out var assistant))
                {
                    var end=run-new Vector2(sign*93,0);
                    var chase=Vector2.Lerp(assistant,end,Math.Clamp(Min((t-6)/10f,(23-t)/7f),0,1));
                    Actor(6,t<6?Pose.Shock:Pose.Cruise,chase,run.X<chase.X);
                    if(t is >=5 and <17)Quip(Keep(chase),"还书！");
                }
                else if(t is >=5 and <17)Quip(run,"借一下！");
            }
            else if(actors.TryGetValue(6,out var librarian))Actor(6,Pose.Special,librarian);
        }
        else if(f.CurrentWave.Kind==WaveKind.StarRings && actors.TryGetValue(4,out var ice))
        {
            var pos=Keep(ice);
            Actor(4,t<12?Pose.Wave:t<18?Pose.Shock:Pose.Shiver,pos);
            for(int s=-1;s<=1;s+=2)
                Stamp(MobKind.Fairy,pos+new Vector2(54*s,(t-9)*7),t is >=8 and <=10);
            if(t is >=8 and <=12)
                Print(g,Star(),pos+new Vector2((t-12)*13,0));
            if(t is >=13 and <21)Quip(pos,"自己人！");
        }
        else if(f.CurrentWave.Kind==WaveKind.Meteor && actors.TryGetValue(88,out var junko))
        {
            Actor(88,Pose.Think,junko);
            var pos=Keep(junko);
            Print(g,Star(),pos+new Vector2(-39,Min(8,-122+t*9)));
        }
        else if(actors.TryGetValue(21,out var gap))
        {
            Actor(21,Pose.Treasure,gap);
            int y=Math.Clamp((int)gap.Y-65,104,size.Height-82);
            int a=size.Width/3,b=size.Width-a;
            using var edge=new SolidBrush(Rgb(0xe99bbb));
            int h=(int)Min(42,Min(t+1,24-t)*9);
            foreach(int x in new[]{a,b})
            {
                g.FillEllipse(edge,x-9,y-h/2,18,h);
                g.FillEllipse(Brushes.Black,x-6,y-h/2+2,12,h-4);
            }
            for(int i=0;i<3;i++)
            {
                int k=t-i*3;
                if(k is <0 or >17 or 8 or 9)continue;
                Stamp(MobKind.Spirit,new(k<8?a-(8-k)*13:b+(k-9)*13,y));
            }
        }
        else if(actors.ContainsKey(0) && actors.ContainsKey(1))
        {
            Actor(0,Pose.Wave,actors[0],actors[0].X>actors[1].X);
            Actor(1,Pose.Wave,actors[1],actors[1].X>actors[0].X);
        }
        foreach(var r in f.Runners)
            if(!drawn.Contains(r.Id)) SpellStage.PaintActor(g,r.Id,r.Center,Pose.Hover,t,r.FaceLeft);
        return true;
    }

    static Bitmap? tinyStar;
    static Bitmap Star()
    {
        if(tinyStar!=null)return tinyStar;
        var c=new Cel();
        c.Rows(-5,-5,[".....y.....","....yyy....","....ywy....","yyyywwwyyyy",
            ".ywwwwwwwy.","..ywwwwwy..","...ywwwy...","..yywwwyy..","..ywwywwy..","..yyy.yyy..","..y.....y.."],
            x=>x=='y'?0xffba46:Ivory);
        return tinyStar=c.Bake();
    }
}
