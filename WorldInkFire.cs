using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    // The raised weight is harmless; the footprint underneath tells which
    // side will ignite. Draw the footprint on the live collider, not on a
    // second set of animation coordinates.
    static void DrawGhostFire(Graphics g,PlayField f)
    {
        using var ink=new WorldInk(g,f);
        int age=PlayField.WheelTime(f.LocalBeat,out bool outer);
        if(age is >=0 and <PlayField.WheelEnd)ink.FireCourt(age,outer);
        foreach(var m in f.StageMarks)ink.GhostMark(m);
        for(int i=0;i<f.Beams.Count;i++)
            if(f.Materials[i]==Stroke.Chain)ink.DrawRay(f.Beams[i],Stroke.Chain);
    }

    sealed partial class WorldInk
    {
        const int GhostMint=0xd6ffbe, Phosphor=0x8fff38, JadeFire=0x34df59, Pine=0x12472c;

        // Chunky forked wisps. Short flickers follow the flying weights;
        // only a grounded wheel throws up the tall columns.
        void FoxFire(Vector2 p,float h,float w,int id,float alpha)
        {
            var tilt=Vector2.UnitX*(w*Sin(id*17+t*1.6f));
            var up=new Vector2(0,-h);
            var elbow=p+up*.56f+tilt*.64f;
            var end=p+up-tilt;
            StrokeLine(p,elbow,JadeFire,alpha*.33f,w*2.6f);
            StrokeLine(elbow,end,Phosphor,alpha*.53f,w*.65f);
            StrokeLine(p,elbow,Phosphor,alpha*.75f,w*1.25f);
            StrokeLine(p,p+up*.64f-tilt*.38f,GhostMint,alpha,w*.41f);
            if(id%3==0)Spot(end+up*.21f,2*s,3*s,Phosphor,alpha);
        }

        internal void GhostMark(StageMark m)
        {
            if(m.Shape==Emblem.Ring)
            {
                var p=m.P;
                var radii=m.Q;
                Halo(p,radii.X,radii.Y,Pine,196,20*s);
                Halo(p,radii.X,radii.Y,JadeFire,166,13*s);
                Halo(p,radii.X,radii.Y,Phosphor,230,8*s);
                Halo(p,radii.X,radii.Y,GhostMint,220,3*s);
                int n=Math.Clamp((int)(radii.X/(4*s)),18,128);
                for(int i=0;i<n;i++)
                {
                    float a=i*Tau/n+t*.11f;
                    float h=11+9*Sin(i*8+t*2)+11*Sin(i*9+t)*Sin(i*9+t);
                    FoxFire(p+radii*Unit(a),s*h,s*(3+i%6),i,207);
                }
            }
            else if(m.Shape==Emblem.Ember)
            {
                for(int j=-5;j<=5;j++)
                {
                    float h=(3.9f+.74f*Sin(j*17+t*2)-.51f*Abs(j))*m.Size;
                    FoxFire(m.P+Vector2.UnitX*(j*.15f*m.Size),h,.34f*m.Size,j,220);
                }
                Spot(m.P,m.Size*.74f,m.Size*.25f,GhostMint,197);
            }
            else
            {
                if(m.Shape==Emblem.Gem)
                    for(int j=-2;j<=2;j++)
                        FoxFire(m.P+Vector2.UnitX*j*m.Size*.26f,(1.8f+.72f*Sin(t+j))*m.Size,.73f*m.Size,j,222);
                DrawMark(m);
            }
        }

        internal void FireCourt(int age,bool outer)
        {
            var p=f.WheelHub;
            var span=f.WheelAxes(outer);
            int contact=age-PlayField.WheelHit;
            float build=Min(1,(age+1)/10f);
            float burst=contact<0?0:Min(1,(PlayField.WheelEnd-age)/5f);
            // Shade only the dangerous side, including the desktop corners.
            using var scorch=new System.Drawing.Drawing2D.GraphicsPath();
            if(outer)scorch.AddRectangle(g.VisibleClipBounds);
            scorch.AddEllipse(p.X-span.X,p.Y-span.Y,span.X*2,span.Y*2);
            paint.Color=Tone(contact<0?JadeFire:Pine,build*25+burst*90);
            g.FillPath(paint,scorch);
            float heat=1+burst*.62f;
            Halo(p,span.X,span.Y,Pine,203,heat*7*s);
            Halo(p,span.X,span.Y,Phosphor,190,heat*4*s);
            if(contact>=0)Halo(p,span.X,span.Y,GhostMint,219,2*s);
            int count=outer?80:52;
            for(int i=0;i<count;i++)
            {
                float a=Tau*i/count;
                var ray=span*Unit(a);
                var foot=p+ray;
                if(contact<0)
                {
                    // Inward/outward cinders draw attention to the lethal
                    // side of the line while the airborne ring is suspended.
                    float u=((t+3*i)%10)*.014f;
                    var offset=ray*(outer?1:-1);
                    StrokeLine(foot+offset*u,foot+offset*(u+.041f),Phosphor,(190-u*640)*build,3*s);
                    if(i%4==0)
                    {
                        float step=age/(float)PlayField.WheelHit;
                        Halo(p,span.X,span.Y,GhostMint,228,2*s,a*180/PI,step*1440/count);
                    }
                }
                else
                {
                    float h=1+.35f*Sin(i*29+t*1.1f)+.16f*Cos(3*i-t*2);
                    FoxFire(foot,h*38*s*burst,9*s,i,201*burst);
                }
            }
            if(contact<0)return;
            // The first few frames land as vertical sheets. Clip them to
            // the marked area so the refuge remains legible on a small field.
            var state=g.Save();
            g.SetClip(scorch,System.Drawing.Drawing2D.CombineMode.Intersect);
            for(int i=0;i<(outer?114:51);i++)
            {
                var point=p+span*Unit(i*2.4f)*(outer?1.02f+i%5*.17f:.13f+i%5*.19f);
                float h=(contact<5?238:94)*(.8f+.3f*Sin(t+i*7.6f));
                FoxFire(point,h*s*burst,(12+i%8)*s,i,137*burst);
            }
            g.Restore(state);
        }
    }
}
