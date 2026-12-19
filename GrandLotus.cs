// Scarlet Weather Rhapsody through UFO. For travelling solos the stage
// carries the actor from cel two to cel thirteen. The ordinary body anchors
// the opening and the landing, including the two neutral return cels.
static partial class StageArt
{
    internal static string GrandLotusBody(int id,Pose p) => (id,p) switch
    {
        (44, Pose.Trick or Pose.Flourish)
        or (45, Pose.Special or Pose.Trick or Pose.Treasure or Pose.Flourish)
        or (46, Pose.Special or Pose.Trick or Pose.Skill)
        or (47, Pose.Trick or Pose.Skill)
        or (48, Pose.Special or Pose.Treasure or Pose.Skill or Pose.Flourish)
        or (49, Pose.Special or Pose.Treasure or Pose.Flourish)
        or (50, Pose.Treasure or Pose.Skill)
        or (51, Pose.Special or Pose.Treasure or Pose.Skill or Pose.Flourish)
        or (52, Pose.Trick or Pose.Treasure)
        or (53, _)
        or (54, Pose.Skill)
        or (55, Pose.Special or Pose.Trick or Pose.Treasure or Pose.Flourish)
        or (56, Pose.Special or Pose.Trick or Pose.Treasure or Pose.Flourish)
        or (57, Pose.Trick or Pose.Skill)
        or (58, Pose.Trick or Pose.Skill)
        or (59, Pose.Special or Pose.Trick or Pose.Treasure or Pose.Flourish)
        or (60, Pose.Special or Pose.Treasure or Pose.Skill or Pose.Flourish) => "00------------10",
        (_, Pose.Trick) => "0001111222112210",
        (_, Pose.Treasure) => "0011122211222110",
        (_, Pose.Skill) => "0001112221122110",
        (_, Pose.Flourish) => "0001122112222110",
        _ => "0001111222222110"
    };

    sealed partial class Ink
    {
        public void GrandLotus(int id, Pose p)
        {
            switch(id)
            {
                case 44: Iku19(p); break;
                case 45: Tenshi19(p); break;
                case 46: Kisume19(p); break;
                case 47: Yamame19(p); break;
                case 48: Parsee19(p); break;
                case 49: Yuugi19(p); break;
                case 50: Satori19(p); break;
                case 51: Orin19(p); break;
                case 52: Okuu19(p); break;
                case 53: Koishi19(p); break;
                case 54: Nazrin19(p); break;
                case 55: Kogasa19(p); break;
                case 56: Ichirin19(p); break;
                case 57: Murasa19(p); break;
                case 58: Shou19(p); break;
                case 59: Byakuren19(p); break;
                case 60: Nue19(p); break;
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
        }
        int Swing19(int start,int peak,int end,int distance) =>
            Tw(start,peak,0,distance)-Tw(peak,end,0,distance);

        // Inverse-map the 36 x 44 costume grid so a tumbling body has neither
        // holes nor interpolated colours. A checker mask makes the travelling
        // afterimages transparent without drifting off the two-pixel grid.
        void Roll19(int id,Pose p,int n,int x,int y,int degrees,bool shade=false,int tint=0)
        {
            using var b=Effects.Paint(id,p,n);
            double cos=Cos(degrees),sin=Sin(degrees);
            for(int j=-28;j<=28;j++)for(int i=-28;i<=28;i++)
            {
                if(shade && (i+j+f)%2!=0)continue;
                int u=R(i*cos+j*sin)+18,v=R(j*cos-i*sin)+22;
                if((uint)u>=36 || (uint)v>=44)continue;
                Color s=b.GetPixel(u*2,v*2);
                if(s.A!=0)Dot(x+i,y+j,tint==0?(s.ToArgb()&0xffffff):tint);
            }
        }

        // The text is part of the performance, never sampled from the desktop.
        // Cache each short line as a one-bit mask so a rebake keeps the pixel scale.
        static readonly Dictionary<string,Point[]> Lines19=[];
        void Say19(int x,int y,string text,int color)
        {
            int w=text.Length*6+3;
            if(!Lines19.TryGetValue(text,out var marks))
            {
                using var font=new Font("Microsoft YaHei UI",12,FontStyle.Regular,GraphicsUnit.Pixel);
                using var b=new Bitmap(w*2+2,18);
                using(var g=Graphics.FromImage(b))
                {
                    g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
                    g.DrawString(text,font,Brushes.White,2,-1,StringFormat.GenericTypographic);
                }
                List<Point> mask=[];
                for(int j=0;j<b.Height;j++)for(int i=0;i<b.Width;i++)
                    if(b.GetPixel(i,j).A!=0)mask.Add(new(i-w,j-8));
                Lines19[text]=marks=mask.ToArray();
            }
            NBox(x-w,y-9,2*w+1,19,Velvet);NBox(x-w-2,y-7,2*w+5,15,Velvet);
            NBox(x-w,y-8,2*w+1,17,color);NBox(x-w-1,y-6,2*w+3,13,color);
            for(int i=0;i<5;i++)Line(x-2+i,y+8+i,x+3,y+8+i,color);
            foreach(var mark in marks)Dot(x+mark.X,y+mark.Y,Velvet);
        }
        void Drop19(int x,int y,int c)
        {
            Disk(x,y,2,c);Line(x,y-1,x+1,y-5,c);Line(x+1,y-1,x+1,y-4,c);Dot(x-1,y,White);
        }
        void Rain19(int x,int y,int w,int count,int fall)
        {
            for(int j=0;j<count;j++)
            {
                int u=x+(j*17+f*3)%(2*w)-w,v=y+(f*9+j*23)%fall;
                if(Math.Abs(u)<15 && v is >=-24 and <=7)continue;
                Line(u,v,u-1,v+4,j%3==1?White:Cyan);Dot(u-2,v+5,Ice);
            }
        }
        void Peach19(int x,int y,int r)
        {
            for(int s=-1;s<=1;s+=2)
            {
                Disk(x+s*r/2,y,r,Ruby);Disk(x+s*r/2,y-1,r-1,s<0?Pink:Rose);
            }
            Line(x,y-2,x,y-r+2,Ruby);Dot(x-r,y-2,White);
            for(int k=0;k<r;k++)
            {
                int h=Math.Min(k,r-k)/2;
                Line(x+k,y-r-k/2-h,x+k,y-r-k/2+h,NLeaf);
                Dot(x+k,y-r-k/2,NLime);
            }
        }
        void Ribbon19(int x,int y,int end,int phase,int c,int echo)
        {
            int sign=Math.Sign(end-x);
            for(int i=0;i<Math.Abs(end-x);i++)
            {
                int u=x+i*sign,v=y+R(Math.Min(13,i*.38)*Sin(phase+i*8));
                Line(u,v-3,u,v+3,c);Line(u,v,u,v+1,echo);
                Dot(u,v+3,Gold);Dot(u,v-3,Silk);
            }
        }
        void Ripple19(int x,int y,int w)
        {
            for(int j=0;j<3;j++)
            {
                int r=(f*3+j*10)%w+2;
                Arc(x,y+j,r,r/4,0,360,j==0?Ice:Cyan);
            }
        }
        void Bolt19(int x,int y,int u,int v)
        {
            for(int i=1;i<=7;i++)
            {
                int dx=i==7?u:x+(u-x)/(8-i)+R(3*Cos(i*151+f*72));
                int dy=i==7?v:y+(v-y)/(8-i)+R(5*Sin(i*122+f*61));
                Line(x+1,y,dx+1,dy,Blue);Line(x,y-1,dx,dy-1,Cyan);
                Line(x,y,dx,dy,White);
                x=dx;y=dy;
            }
        }
    }
}
