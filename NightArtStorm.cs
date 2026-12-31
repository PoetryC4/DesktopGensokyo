using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    static void DrawStorm(Graphics g,PlayField field)
    {
        int t=field.LocalBeat;
        if(field.Mobs.Count!=1 || t>=field.CurrentWave.Beats)return;
        float s=field.PixelScale;
        var beast=field.Mobs[0].Pos;
        var hub=field.StormHub;
        using var pen=new Pen(Color.White);
        using var cloud=new SolidBrush(Color.White);
        void Line(Vector2 a,Vector2 b,int rgb,float alpha,float thickness)
        {
            pen.Width=Max(1,s*thickness);
            pen.Color=Rgb(rgb,(int)alpha);
            g.DrawLine(pen,a.X,a.Y,b.X,b.Y);
        }
        void Flash(Vector2 p,float span,int color,float alpha)
        {
            var w=Vector2.UnitX*span*s;
            var h=Vector2.UnitY*span*s;
            Line(p-w,p+w,color,alpha*.56f,4);
            Line(p-h,p+h,color,alpha*.56f,4);
            Line(p-w*.74f,p+w*.74f,0xffe8ff,alpha,1.5f);
            Line(p-h*.74f,p+h*.74f,0xffe8ff,alpha,1.5f);
        }
        if(t<PlayField.StormImpact)
        {
            // The silhouette drops in with the violet streaks above it.
            // The expanding shadow beneath the jaws marks the landing.
            for(int i=-10;i<=10;i++)
            {
                int n=(t*29+(i+12)*17)%97;
                var a=beast+new Vector2(i*11,-30-n)*s;
                Line(a,a-new Vector2(8,80+n)*s,i%2==0?0x8b5cfb:0xef77ff,80+n,1+n%4);
            }
            float r=24+5*t;
            for(int i=4;i>0;i--)
            {
                float w=s*r*(1+i*.16f);
                cloud.Color=Rgb(i==4?0x141125:0x51067a,38+2*t);
                g.FillEllipse(cloud,hub.X-w,hub.Y-w*.27f,2*w,.54f*w);
            }
            return;
        }

        float u=Math.Clamp((t-PlayField.StormImpact+1f)/(PlayField.StormWall-PlayField.StormImpact),0,1);
        float fade=Min(1,(field.CurrentWave.Beats-t)/20f);
        float wall=u*(2-u)+.32f*(1-fade);
        float opening=t<PlayField.StormWall?Math.Clamp((t-32)/8f,0,1):
            Math.Clamp((PlayField.StormLock-t)/10f,0,1);
        const float sector=Tau/PlayField.StormGateCount;
        var axes=field.StormRadius;
        Vector2 V(float theta,float radius)=>hub+axes*new Vector2(Cos(theta),Sin(theta))*(wall*radius);
        // A rolling bank of black clouds and two recessed violet shelves.
        // Only the outer skirt is darkened; the eye remains transparent.
        var band=new PointF[66];
        for(int i=0;i<PlayField.StormGateCount;i++)
        {
            float start=i*sector+opening*.20f*sector;
            float span=sector*(1-opening*.40f);
            for(int layer=0;layer<3;layer++)
            {
                for(int j=0;j<=32;j++)
                {
                    float a=start+span*j/32;
                    float noise=Sin(11*a-t*.3f+layer)*.043f+Sin(25*a-t*.74f)*.034f+Sin(85*a-t)*.017f;
                    var outer=V(a,1.265f-.063f*layer+noise);
                    var inner=V(a,.87f+layer*.056f+noise*.44f);
                    band[j]=new(outer.X,outer.Y);
                    band[65-j]=new(inner.X,inner.Y);
                }
                cloud.Color=Rgb(layer==0?0x0d0928:layer==1?0x30104e:0x622894,
                    (int)(fade*(layer==0?176:144)));
                g.FillPolygon(cloud,band);
            }
        }
        // Torn ribbons spiral towards the eye. Each wisp has a broad dark
        // leading edge and a thin cold tail, leaving the six approaches clear.
        for(int pass=0;pass<3;pass++)
        {
            int strips=pass==0?16:pass==1?21:29;
            for(int i=0;i<strips;i++)
            {
                float origin=Tau*i/strips+t*(.019f+pass*.012f);
                float outer=(pass==0?1.31f:pass==1?1.20f:1.06f)+.046f*Sin(7*i+t*.12f);
                float span=.34f+.045f*(i%6);
                int tint=pass==0?i%2==0?0x241238:0x0e0d21:
                    pass==1?i%2==0?0x6c2694:0x3949a4:i%3==0?0x44ddfb:0xbe62ff;
                float alpha=(pass==0?196:pass==1?156:172)*fade;
                var prev=V(origin,outer);
                for(int j=1;j<=11;j++)
                {
                    float a=origin+j*span/11;
                    float depth=.021f*j+.005f*Sin(j*2+i+t*.5f);
                    var next=V(a,outer-depth);
                    float delta=Abs(IEEERemainder(a-span/22,sector));
                    if(delta>opening*.198f)
                    {
                        float w=Min(j,12-j)*(pass==0?7:pass==1?4.3f:.92f);
                        Line(prev,next,tint,alpha,w*wall);
                        if(pass==1 && j%3==0)
                        {
                            float k=wall*s*(7+(j+i)%4*3);
                            cloud.Color=Rgb(i%2==0?0x14152c:0x562a95,(int)(112*fade));
                            g.FillRectangle(cloud,next.X-1.4f*k,next.Y-.6f*k,3.6f*k,k);
                            g.FillRectangle(cloud,next.X-.5f*k,next.Y-1.1f*k,1.7f*k,k*.65f);
                        }
                    }
                    prev=next;
                }
            }
        }
        // Forks race through the clouds on the far side of the wall.
        // They reach the advancing front from the outside; none can draw
        // a bright line through a valid passage or over the visitors.
        for(int i=0;i<PlayField.StormGateCount;i++)
            for(int side=-1;side<=1;side+=2)
            {
                float center=sector*(i+.5f);
                float reach=sector*(.49f-.21f*opening);
                var last=V(center,1.02f);
                float flash=fade*(.72f+.28f*Sin(t*1.7f+i*7+side));
                for(int j=1;j<=13;j++)
                {
                    float a=center+side*reach*j/13;
                    float r=1.04f+.12f*Sin(PI*j/13)+.034f*Sin(i*2+j*8+side*2.5f+t);
                    var q=V(a,r);
                    Line(last,q,0xa933ff,flash*107,17);
                    Line(last,q,0xd04cff,flash*190,6);
                    Line(last,q,0xffc5ff,flash*254,2);
                    if(j%4==2)
                    {
                        var joint=V(a+.025f*side,r+.071f);
                        var tip=V(a-.016f*side,r+.16f);
                        Line(q,joint,0xe972ff,flash*238,2);
                        Line(joint,tip,0xcb65ff,flash*193,1);
                    }
                    last=q;
                }
            }
        // Loose fragments and streaks in the updraft are dimmer than shots.
        // Keep the centres of the open gates completely free of debris.
        for(int i=0;i<72;i++)
        {
            float a=i*2.4f+t*(.031f+.009f*(i%5));
            if(Abs(IEEERemainder(a,sector))<.24f*opening)continue;
            float r=.78f+.28f*((t+i*9)%73)/73;
            if(t is >=213 and <269)r-=.34f*((t+i)%17)/17;
            var q=V(a,r);
            Line(q,V(a-.05f,r+.027f),i%4==0?0x6eddff:0xf7adff,126*fade,1.5f);
            float k=(i%5+2)*s;
            cloud.Color=Rgb(0x28172d,(int)(202*fade));
            g.FillRectangle(cloud,q.X,q.Y,k*1.65f,k);
        }
        if(t<PlayField.StormWall)
        {
            // Impact ripples radiate from the feet in three successive rings.
            for(int ring=0;ring<3;ring++)
            {
                float age=t-PlayField.StormImpact-3*ring;
                if(age<=0)continue;
                float r=age/21;
                float span=Min(1,r*(2-r));
                var size=axes*span;
                for(int i=0;i<18;i++)
                {
                    pen.Width=Max(1,s*(4-ring)*wall);
                    pen.Color=Rgb(ring==0?0xfcc0ff:0x68b7fe,(int)(218*(1-r)));
                    g.DrawArc(pen,hub.X-size.X,hub.Y-size.Y,size.X*2,size.Y*2,t*4+i*20,16);
                }
            }
        }
        if(t is >=PlayField.StormWall and <PlayField.StormLock)
        {
            // Broken cyan chevrons flow inwards. The closing warning
            // replaces cyan with magenta before collision is enabled.
            for(int i=0;i<PlayField.StormGateCount;i++)
            {
                float a=i*sector;
                var start=V(a,1);
                var normal=Vector2.Normalize(hub-start);
                var lateral=new Vector2(-normal.Y,normal.X);
                for(int side=-1;side<=1;side+=2)
                {
                    Flash(V(a+side*.20f*sector,1),11,0xe885ff,214);
                    for(int j=0;j<2;j++)
                    {
                        var p=start+normal*(s*(j*16+t%8*2));
                        var q=p+(lateral*side-normal)*(s*10);
                        Line(p,q,0x101431,185,6);
                        Line(p,q,t<PlayField.StormWarning?0x73ffff:0xff75dd,237,3);
                    }
                }
            }
        }
        if(t is >=160 and <205)
        {
            // Overhead corona on the main pillar. Keep the bright fork
            // tips attached to the diameter and leave Adel's teeth clear.
            for(int sign=-1;sign<=1;sign+=2)
                for(int k=0;k<3;k++)
                {
                    var last=new Vector2(beast.X,hub.Y-axes.Y);
                    for(int j=1;j<=15;j++)
                    {
                        float off=Sin(j*1.9f+k*7f+t*.61f)*11+Sin(k*1.2f+j*.45f)*23;
                        var q=new Vector2(beast.X+sign*axes.X*.052f*j,hub.Y-axes.Y+off*s);
                        Line(last,q,0xcd56ff,54,10);
                        Line(last,q,k==0?0xfdacff:0xb771ff,125,2);
                        last=q;
                    }
                }
        }

        // The standard beam painter overlays the actual collision cores.
        // Rough bright contours cling to each live segment, never spanning
        // an opening in the wall or a missing piece of a spiral arm.
        foreach(var b in field.Beams)
        {
            if(b.WidthAt(0)<=0)continue;
            var d=b.Axis*b.Length;
            var n=new Vector2(-b.Axis.Y,b.Axis.X);
            float factor=b.Radius>10*s?2:1;
            Line(b.Origin,b.Origin+d,0xd45bff,68,26*factor);
            var last=b.Origin;
            for(int i=1;i<=5;i++)
            {
                float offset=i==5?0:Sin(b.Lane*2.15f+t*.9f+i*2.13f)*14*s*factor;
                var q=b.Origin+d*(i*.2f)+n*offset;
                Line(last,q,0xfe97ff,194,1.7f);
                last=q;
            }
            if((b.Lane+t/2)%10==0)Flash(last,10,0xec95ff,180);
        }
    }
}
