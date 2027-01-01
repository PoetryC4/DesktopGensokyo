using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    static void DrawMetyr(Graphics g,PlayField f)
    {
        using var ink=new WorldInk(g,f);
        foreach(var mark in f.StageMarks)
            if(mark.Shape==Emblem.Pocket)ink.Pocket(mark);
            else if(mark.Shape==Emblem.Abyss && mark.Step is >=235 and <=406)ink.Accretion(mark);
            else if(mark.Shape!=Emblem.Abyss && mark.Shape!=Emblem.Portal)ink.DrawMark(mark);
    }

    // Keep the visible ray anchored at the fingerprint when a guest is on
    // the far side of the body. These are the same beams the solver reads.
    internal static void MetyrLight(Graphics g,PlayField f)
    {
        if(f.LocalBeat<0 || f.LocalBeat>=f.CurrentWave.Beats)return;
        using var ink=new WorldInk(g,f);
        for(int i=0;i<f.Beams.Count;i++)
        {
            var ray=f.Beams[i];
            if(f.Materials[i]!=Stroke.Gravity)ink.DrawRay(ray,f.Materials[i]);
            // Short capsules are the real collision discs for the custom
            // spheres. Rendering a generic beam would draw an extra hit.
            else if(ray.Length>2)ink.PolarJet(ray);
        }
        foreach(var m in f.StageMarks)
            if(m.Shape==Emblem.Abyss && m.Size>0)ink.Singularity(m);
            else if(m.Shape==Emblem.Portal)ink.FingerLight(m);
    }

    sealed partial class WorldInk
    {
        const int GravityDark=0x170d27,GravityLilac=0xd5a6ff,GravityRose=0xf8caf6,GravityWhite=0xfff8ff;
        internal void FingerLight(StageMark m)
        {
            var p=m.P;
            float r=m.Size;
            Spot(p,r*1.2f,r*1.2f,m.Tint,58);
            for(int j=0;j<6;j++)
            {
                float d=(.5f+.106f*j)*r;
                Halo(p,d,d,m.Tint,164,4*s,17*t+j*141,139);
                Halo(p,d,d,GravityWhite,233,1.5f*s,17*t+j*141+42,87);
            }
            Spot(p,r*.41f,r*.41f,m.Tint,172);
            Starlet(p,r*.78f,GravityWhite,245);
        }
        internal void Pocket(StageMark m)
        {
            var p=m.P;var bed=m.Q;
            int a=m.Step;
            float phase=m.Angle,r=m.Size;
            if(a<24)
            {
                // A pale whirlpool contracts as its contents rise through
                // the vertical glimmer. Each bed stays at its original height.
                float k=Min(1,(a+1)*.17f)*Min(1,(24-a)*.17f);
                float w=r*.72f*k;
                Spot(bed,w,w*.34f,GravityDark,235);
                Halo(bed,w,w*.34f,GravityLilac,234,2*s);
                for(int j=0;j<3;j++)
                {
                    Halo(bed,w*(1.08f+j*.11f),w*(.39f+j*.07f),GravityWhite,181-j*34,
                        s,a*19+phase*57+j*109,85);
                    float shimmer=Sin(a*.41f+phase+j*2.4f);
                    var offset=bed+Vector2.UnitX*(w*.62f*shimmer);
                    var up=offset-Vector2.UnitY*(w*(.48f+.39f*j+.41f*shimmer));
                    StrokeLine(offset,up,GravityLilac,63,w*.42f);
                    StrokeLine(offset,up,GravityWhite,135,2*s);
                    Spot(up,1.6f*s,2.1f*s,GravityWhite,224);
                }
            }
            if(a<9)return;

            if(a<44)
            {
                float size=r*.403f*Min(1,(a-8)*.11f);
                float charge=Max(0,(a-31)/13f);
                if(a>=32)
                {
                    // This thin ring is the radius of the coming burst.
                    Halo(p,r,r,Deep,163,s*2.6f);
                    Halo(p,r,r,m.Tint,72+117*charge,s);
                    for(int j=0;j<4;j++)Halo(p,r,r,Milk,203,2*s,j*90+5*a,8+64*charge);
                }
                Spot(p,size*1.64f,size*1.64f,m.Tint,38+75*charge);
                Spot(p,size*1.18f,size*1.18f,GravityRose,144);
                Spot(p,size,size,GravityDark,253);
                Spot(p-Vector2.UnitY*size*.19f,size*.87f,size*.78f,0x423855,196);
                Halo(p,size,size,m.Tint,244,2*s);
                Halo(p,size*.9f,size*.88f,Milk,255,2*s,31,104);
                Halo(p,size*1.2f,size*1.16f,GravityWhite,226,s,phase*57+a*5,91);
                Halo(p,size*1.12f,size*1.08f,m.Tint,197,3*s,-phase*57-a*6,68);
                Halo(p,size*.82f,size*.76f,GravityRose,171,2*s,phase*57-a*9,93);
                for(int j=0;j<5;j++)
                {
                    var star=p+Unit(phase+j*2.37f+a*.043f)*(.76f*size*(1-(j%3)*.24f));
                    Spot(star,1.1f*s,1.1f*s,j%2==0?Milk:GravityRose,219);
                }
                Spot(p,size,size,Milk,220*charge*charge);
                if(a>=28)Starlet(p+Unit(phase+a*.12f)*size,size*(.46f+charge),m.Tint,251);
                return;
            }
            int age=a-44;
            float solid=Min(1,(age+1)*.25f)*r;
            float alpha=Min(1,(12-age)/7f);
            Spot(p,solid*1.32f,solid*1.32f,m.Tint,67*alpha);
            if(age<6)
            {
                Spot(p,solid,solid,m.Tint,183);
                Spot(p,solid*.89f,solid*.89f,GravityWhite,199);
                Halo(p,solid,solid,Milk,253,3*s);
                Starlet(p,r*(1.9f-.13f*age),Milk,243);
                Sparks(p,1.58f*solid,GravityRose,age,10);
            }
            for(int j=0;j<5;j++)
            {
                float q=solid*(.62f+j*.083f+age*.051f);
                Halo(p,q,q,j%2==0?Milk:m.Tint,236*alpha,Max(s,solid*.062f),j*117+phase*57+age*12,39+j*11);
            }
        }

        internal void Accretion(StageMark m)
        {
            // Dust wraps inward twice before it disappears behind the event
            // horizon. A compressed spinning spiral sweeps across a broader,
            // dimmer cloud. No decorative arm is a damage source.
            var p=m.P;
            float r=m.Size;
            var tilt=Unit(-.34f+.13f*Sin(t*.096f));
            var minor=new Vector2(-tilt.Y,tilt.X);
            for(int arm=0;arm<4;arm++)
            {
                float phase=arm*(PI/2)-.137f*t;
                var prev=p;
                for(int j=0;j<=47;j++)
                {
                    float u=j/47f;
                    float a=phase+u*6.25f;
                    float d=r*(.93f+2.65f*u*u);
                    var q=p+(tilt*Cos(a)+minor*(Sin(a)*(.58f+.17f*u)))*d;
                    float opacity=(1-u)*(arm%2==0?1:.57f);
                    if(j>0)
                    {
                        StrokeLine(prev,q,0x9e3acb,68*opacity,Max(4*s,.38f*r*(1-u)));
                        StrokeLine(prev,q,arm%2==0?0xee79d8:0xb75afa,152*opacity,Max(2*s,.12f*r*(1-u)));
                        StrokeLine(prev,q,GravityRose,211*opacity,Max(s,.032f*r*(1-u)));
                    }
                    if(j%2==0)
                    {
                        var speck=q+Unit(j*3.97f+arm)*(.05f+.13f*Sin(j*4.7f))*r;
                        Spot(speck,1.6f*s,1.6f*s,GravityWhite,239*(1-u*.61f));
                    }
                    if(j%13==5)Starlet(q,r*(.056f+.012f*arm),GravityWhite,242);
                    prev=q;
                }
            }
        }

        internal void Singularity(StageMark m)
        {
            var p=m.P;
            float r=m.Size;
            bool black=t is >=235 and <=406;
            int glow=black?GravityLilac:m.Tint;
            if(!black)
            {
                bool flash=t is >=92 and <110 or >=222 and <=234 or >=407 and <418;
                if(flash)
                {
                    Starlet(p,4.7f*r,glow,212);
                    Sparks(p,6*r,GravityRose,t,23,true);
                }
                Spot(p,r*2.3f,r*2.3f,glow,flash?41:16);
                Spot(p,r*1.51f,r*1.51f,glow,82);
                Spot(p,r,r,GravityDark,252);
                Halo(p,r,r,glow,231,1.58f*s);
                Halo(p,r*.9f,r*.9f,Milk,235,2*s,41,105);
                return;
            }

            // A black, unlit centre, concentric lens arcs and streams
            // following the two opposite jets rather than a white starburst.
            for(int j=7;j>=0;j--)
            {
                float w=r*(1.13f+j*.207f);
                Spot(p,w,w,j<4?0xb14fea:0x8b55c7,5+(7-j)*3);
            }
            for(int k=0;k<13;k++)
            {
                float phase=(t*.024f+k*.2645f)%1;
                float a=k*177-6*t;
                float w=r*(1.05f+phase*phase*1.46f);
                Halo(p,w,w,k%3==0?GravityWhite:0xff97ed,(1-phase)*177,
                    (2+k%3)*s,a,42+38*(k%3));
            }
            for(int j=0;j<32;j++)
            {
                float d=1-(t*.025f+j*.03125f)%1;
                float a=j*2.38f+1.72f*d;
                var o=p+Unit(a)*(r*(1+d*d*1.71f));
                var spin=Unit(a-PI/2)*(r*.086f);
                StrokeLine(o,o+spin,GravityRose,168*(1-d),s*2);
            }
            for(int i=5;i>=0;i--)
            {
                float w=r*(1.008f+i*.036f);
                Halo(p,w,w,i>2?GravityLilac:GravityWhite,59+(5-i)*32,Max(3*s,r*.09f));
            }
            Spot(p,r,r,0x0d0519,255);
            var core=p-Vector2.UnitY*(r*.013f);
            Spot(core,r*.95f,r*.96f,0x391348,238);
            Spot(core+Unit(m.Angle)*r*.042f,r*.914f,r*.914f,0x10091c,253);
            Halo(p,r*.957f,r*.957f,GravityRose,218,2*s,130-t*6,126);
            Halo(p,r*1.013f,r*1.013f,GravityWhite,235,3*s,-32-t*6,67);
            for(int i=0;i<2;i++)Starlet(p+Unit(m.Angle+i*PI)*r,.42f*r,GravityWhite,239);
        }

        internal void PolarJet(PlayBeam b)
        {
            float r=b.WidthAt(0);
            var axis=b.Axis;var ortho=new Vector2(-axis.Y,axis.X);
            var end=b.Origin+axis*b.Length;
            if(r<=0)
            {
                DrawRay(b,Stroke.Solar);
                // A pair of marks indicates direction even before release.
                for(int j=1;j<=3;j++)
                {
                    var q=b.Origin+axis*(j*71+87)*s;
                    StrokeLine(q-axis*9*s,q-ortho*13*s,GravityWhite,216,2*s);
                    StrokeLine(q+axis*9*s,q-ortho*13*s,GravityWhite,216,2*s);
                }
                return;
            }
            StrokeLine(b.Origin,end,Deep,114,2.5f*r);
            StrokeLine(b.Origin,end,0x9a53ec,43,5.7f*r);
            StrokeLine(b.Origin,end,0xde70df,69,3.5f*r);
            StrokeLine(b.Origin,end,0xffafff,199,2.45f*r);
            StrokeLine(b.Origin,end,GravityWhite,132,2.16f*r);
            StrokeLine(b.Origin,end,GravityWhite,250,1.57f*r);
            for(int j=0;j<5;j++)
            {
                float h=((t*3+17*j)%85)/85f;
                var p=b.Origin+axis*(h*b.Length);
                float len=Min(.146f,h)*b.Length;
                for(int d=-1;d<=1;d+=2)
                {
                    var hot=p+ortho*d*r;
                    StrokeLine(hot,hot-axis*len,0xee7ef2,187,.62f*r);
                    StrokeLine(hot,hot-axis*len,GravityWhite,245,.23f*r);
                    var spark=hot-axis*len*.48f+ortho*(d*r*.304f);
                    StrokeLine(hot,spark,GravityRose,205,.15f*r);
                }
            }
            for(int j=0;j<26;j++)
            {
                float h=((j*13+t*2)%53)/53f;
                float sign=j%2==0?-1:1;
                float bend=Sin(j*1.19f+t*.39f)*.39f;
                var o=b.Origin+axis*(h*b.Length)+ortho*sign*(r*(1+bend));
                var tip=o+axis*(b.Length*(.033f+(j%4)*.015f))+ortho*sign*bend*r;
                StrokeLine(o,tip,j%3==0?GravityLilac:GravityWhite,213,Max(s,r*.093f));
                if(j%5==0)Starlet(o,r*.51f,GravityWhite,218);
            }
        }
    }
}
