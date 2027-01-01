using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    // All poses use a common pivot. Rasterise once at native pixel resolution,
    // including the continuous outer contour, then cache both directions.
    sealed partial class NightCel
    {
        readonly int R,N;
        readonly int[,] pixels;

        public NightCel(int radius)
        {
            R=radius;
            N=2*R+1;
            pixels=new int[N,N];
        }

        public void P(int x,int y,int rgb)
        {
            if(Abs(x)<=R-2 && Abs(y)<=R-2)pixels[x+R,y+R]=rgb;
        }
        public void Rows(int x,int y,string[] lines,Func<char,int> color)
        {
            foreach(var row in lines)
            {
                for(int i=0;i<row.Length;i++)
                    if(row[i]!='.')P(x+i,y,color(row[i]));
                y++;
            }
        }
        public void Box(int x,int y,int w,int h,int rgb)
        {
            for(int j=y;j<y+h;j++)
                for(int i=x;i<x+w;i++)P(i,j,rgb);
        }
        public void Line(int x,int y,int u,int v,int rgb,int thickness=1)
        {
            int n=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
            for(int i=0;i<=n;i++)
            {
                int a=x+(int)Round((u-x)*(float)i/n),b=y+(int)Round((v-y)*(float)i/n);
                if(thickness<=1)P(a,b,rgb);
                else Box(a-thickness/2,b-thickness/2,thickness,thickness,rgb);
            }
        }
        public void Disk(int x,int y,int r,int rgb)=>Oval(x,y,r,r,rgb);
        public void Oval(int x,int y,int rx,int ry,int rgb)
        {
            if(ry==0){Line(x-rx,y,x+rx,y,rgb);return;}
            for(int j=-ry;j<=ry;j++)
            {
                int w=(int)Round(rx*Sqrt(1-(float)(j*j)/(ry*ry)));
                for(int i=-w;i<=w;i++)P(x+i,y+j,rgb);
            }
        }
        public void Poly(int rgb,params (int X,int Y)[] points)
        {
            if(points.Length<2)return;
            int[] cuts=new int[points.Length];
            for(int y=points.Min(p=>p.Y);y<points.Max(p=>p.Y);y++)
            {
                int n=0;
                var a=points[^1];
                foreach(var b in points)
                {
                    if((a.Y<=y)!=(b.Y<=y))
                        cuts[n++]=(int)Round(a.X+(float)(b.X-a.X)*(y-a.Y)/(b.Y-a.Y));
                    a=b;
                }
                Array.Sort(cuts,0,n);
                for(int i=1;i<n;i+=2)
                    for(int x=cuts[i-1];x<=cuts[i];x++)P(x,y,rgb);
            }
            var prev=points[^1];
            foreach(var p in points){ Line(prev.X,prev.Y,p.X,p.Y,rgb);prev=p; }
        }
        public Bitmap Bake(bool left,bool flash,int opacity=255)
        {
            var b=new Bitmap(N,N,PixelFormat.Format32bppPArgb);
            for(int i=1;i<N-1;i++)
            for(int j=1;j<N-1;j++)
            {
                int rgb=pixels[i,j];
                if(rgb==0)
                {
                    if((pixels[i-1,j]|pixels[i+1,j]|pixels[i,j-1]|pixels[i,j+1])==0)continue;
                    rgb=0x211a38;
                }
                else if(flash && rgb!=Ink)
                    rgb=((rgb&0xfefefe)>>1)+0x7f6f63;
                b.SetPixel(left?N-1-i:i,j,Rgb(rgb,opacity));
            }
            return b;
        }
    }
    static readonly Dictionary<(MobKind,int,bool,bool),Bitmap> giants=[];
    static int NightTint(MobKind kind)=>kind switch
    {
        MobKind.Frost=>0x78eaff, MobKind.Maw=>0xc084ff,
        MobKind.Wolf or MobKind.WolfPack=>0xff7735,
        MobKind.Moth or MobKind.Scorpion or MobKind.Dregs=>0xff345b,
        MobKind.Nightlord=>0x8f77ff, MobKind.Harmony=>0xf99adb,
        >=MobKind.Bayle=>WorldTint(kind),
        _=>0xffce57
    };

    static void DrawNight(Graphics g,PlayField f,MobKind kind,Vector2 at,NightPose pose,bool flash)
    {
        var key=(kind,pose.Pose,pose.Left,flash);
        if(!giants.TryGetValue(key,out var image))
        {
            var c=new NightCel(kind switch
            {
                MobKind.Simon=>148,
                MobKind.Radahn or MobKind.RadahnEcho=>66,
                _=>57
            });
            switch(kind)
            {
                case MobKind.Wolf:case MobKind.WolfPack:case MobKind.Maw:case MobKind.Moth:case MobKind.Scorpion:
                    PaintBeasts(c,kind,pose.Pose);break;
                case MobKind.Charger:case MobKind.Scales:case MobKind.Frost:
                    PaintCrown(c,kind,pose.Pose);break;
                case MobKind.Nightlord:PaintSky(c,pose.Pose);break;
                case MobKind.Harmony:case MobKind.Dregs:PaintHollow(c,kind,pose.Pose);break;
                default:PaintWorld(c,kind,pose.Pose);break;
            }
            giants[key]=image=c.Bake(pose.Left,flash);
        }
        float s=f.NightUnit(kind,pose);
        int x=(int)Round(at.X),y=(int)Round(at.Y);
        if(pose.Charging)
        {
            int tint=NightTint(kind);
            using var core=new SolidBrush(Rgb(tint,38));
            using var rim=new Pen(Rgb(tint,133),Max(1,s));
            using var mote=new SolidBrush(Rgb(tint,218));
            int radius=(int)((32+f.Tick%3)*s);
            g.FillEllipse(core,x-radius,y-radius,radius*2,radius*2);
            for(int i=0;i<12;i++)
            {
                float a=i*30+f.Tick*6;
                if(i%3==0)g.DrawArc(rim,x-radius,y-radius,radius*2,radius*2,a,63);
                float r=(49-(i*7+f.Tick*3)%25)*s;
                int u=(int)Round(x+Cos(a*PI/180)*r),v=(int)Round(y+Sin(a*PI/180)*r);
                int z=(int)Round(i%3==0?s*2:s);
                g.FillRectangle(mote,u-z/2,v-z/2,z,z);
            }
        }
        StampNight(g,image,x,y,s);
    }

    static void StampNight(Graphics g,Bitmap image,int x,int y,float s)
    {
        int w=(int)Round(image.Width*s);
        var mode=g.InterpolationMode;
        var offset=g.PixelOffsetMode;
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        g.DrawImage(image,new Rectangle(x-w/2,y-w/2,w,w),0,0,image.Width,image.Height,GraphicsUnit.Pixel);
        g.PixelOffsetMode=offset;
        g.InterpolationMode=mode;
    }

    static void NightEffects(Graphics g,PlayField f)
    {
        if(f.IsWorld)DrawWorld(g,f);
        if(f.CurrentWave.Kind==WaveKind.Wolves)DrawHunt(g,f);
        if(f.CurrentWave.Kind==WaveKind.Moth)DrawScarletFaults(g,f);
        if(f.CurrentWave.Kind is WaveKind.Charger or WaveKind.Scales or WaveKind.Frost)DrawCrown(g,f);
        if(f.CurrentWave.Kind==WaveKind.Dregs)DrawDregRift(g,f);
        if(f.CurrentWave.Kind==WaveKind.Maw)DrawStorm(g,f);
        if(f.CurrentWave.Kind==WaveKind.Nightlord)DrawSky(g,f);
        // The middle lane always belongs to the real projectile/attacker.
        // Trails are broken, tapered, and much dimmer than the active core.
        float s=f.PixelScale;
        foreach(var m in f.Mobs)
        {
            if(m.Radius<=0 || m.Delta.LengthSquared()<16*s*s)continue;
            var normal=Vector2.Normalize(new Vector2(-m.Delta.Y,m.Delta.X));
            var back=m.Delta*Min(2.6f,220*s/m.Delta.Length());
            int tint=NightTint(m.Kind);
            using var trail=new Pen(Rgb(tint,64),s*3);
            for(int i=-3;i<=3;i++)
            {
                var q=m.Pos+normal*(i*10*s);
                var a=q-back*((i&1)==0?.16f:0);
                var b=q-back*(1.14f-Abs(i)*.15f+(f.Tick+i)%3*.07f);
                trail.Width=(i%2==0?6:2)*s;
                g.DrawLine(trail,a.X,a.Y,b.X,b.Y);
            }
        }
        foreach(var p in f.Pulses)
        {
            int age=f.Tick-p.Tick;
            int x=(int)Round(p.At.X),y=(int)Round(p.At.Y);
            if(p.Size==0)
            {
                if(age>2)continue;
                using var spark=new SolidBrush(Rgb(p.Tint,238-age*66));
                int r=(int)((10-age*3)*s);
                g.FillRectangle(spark,x-r,y-1,2*r,3);
                g.FillRectangle(spark,x-1,y-r,3,r*2);
                continue;
            }
            if(age>=12)continue;
            float reach=p.Size*s;
            int rim=(int)(reach*(age+2)/14);
            int height=(int)(rim*.43f);
            using var pen=new Pen(Rgb(p.Tint,12*(12-age)),Max(1,(12-age)*s*.56f));
            using var fill=new SolidBrush(Rgb(p.Tint,5*(12-age)));
            if(age<7)
            {
                int core=(int)(reach*(7-age)/13);
                g.FillEllipse(fill,x-core,y-core,2*core,2*core);
            }
            for(int i=0;i<5;i++)
                g.DrawArc(pen,x-rim,y-height,rim*2,height*2,i*72+age*5,54);
            // Burst from the actual impact, not the attacker's new location.
            pen.Width=Max(1,pen.Width*.53f);
            for(int j=0;j<18;j++)
            {
                float a=Tau*(j*.0556f+.005f*age);
                var axis=new Vector2(Cos(a),Sin(a)*.79f);
                var u=p.At+axis*rim*(.58f+j%4*.12f);
                var v=u+axis*reach*((12-age)*.021f);
                g.DrawLine(pen,u.X,u.Y,v.X,v.Y);
            }
            if(p.Size<200 || age>6)continue;
            // A flaring pillar and two diffraction spikes for the nova.
            int high=(int)(reach*.86f);
            for(int j=4;j>0;j--)
            {
                pen.Width=Max(1,j*j*s*(7-age));
                pen.Color=Rgb(j==1?(f.CurrentWave.Kind==WaveKind.Firewheel?0xd8ffdb:0xfffee6):p.Tint,36*(7-age)/j);
                g.DrawLine(pen,x,y-high,x,y+high/4);
                g.DrawLine(pen,x-high,y,x+high,y);
            }
        }
    }

    // Counter finish is visual only. The last attacker lends their shot
    // colour and position to the cut. No cross-wave hit box or forced warp.
    static void NightExit(Graphics g,PlayField f)
    {
        int age=f.LocalBeat-f.CurrentWave.Beats;
        if(age<0 || age>=WaveRoute.Interval || f.NightLast is not {} last)return;
        var at=last.At;
        float s=f.PixelScale;
        bool win=f.NightBroken;
        if(age<(win?5:7))
            DrawNight(g,f,last.Kind,at-new Vector2(0,win?0:age*age*3*s),last.Pose with { Charging=false },win && age>=3);
        int tint=win?f.NightLead switch {0=>0xff556d,1=>0xffce55,8=>0x68cdff,13=>0xffb7f1,18=>Mint,_=>0xf1d9ff}:NightTint(last.Kind);
        if(win && age<9)
        {
            var from=f.Runners.First(r=>r.Id==f.NightLead).Pos;
            var dir=at-from;
            dir=dir.LengthSquared()<1?Vector2.UnitX:Vector2.Normalize(dir);
            var a=Vector2.Lerp(from,at,Math.Clamp((age-1)/3f,0,1));
            var b=Vector2.Lerp(from,at+dir*108*s,Math.Min(1,(age+1)/4f));
            using var light=new Pen(Rgb(tint,175),s*(age<3?4:9-age)*2);
            using var edge=new Pen(Rgb(0xfffcee,235),Max(1,s*(age<3?2:9-age)));
            g.DrawLine(light,a.X,a.Y,b.X,b.Y);
            g.DrawLine(edge,a.X,a.Y,b.X,b.Y);
            if(age>=3)
            {
                int r=(int)((age-2)*19*s);
                g.DrawEllipse(edge,at.X-r,at.Y-r,2*r,2*r);
                g.DrawLine(edge,at.X-r,at.Y+r*.75f,at.X+r,at.Y-r*.75f);
            }
        }
        if(age<4)return;
        using var shard=new SolidBrush(Rgb(tint,25*(13-age)));
        for(int j=0;j<26;j++)
        {
            float a=j*2.4f,r=(age-3)*(6+j%9)*s;
            int z=(int)Ceiling((13-age)*s*.7f);
            g.FillRectangle(shard,at.X+Cos(a)*r,at.Y+Sin(a)*r-(win?0:r),z,z*(j%2+1));
        }
    }
}
