using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    static int WorldTint(MobKind k)=>k switch
    {
        MobKind.Bayle=>0xff6836,MobKind.Placidusax=>0xffeb9a,MobKind.Radahn=>0xefaf51,
        MobKind.RadahnEcho=>0xffefc8,MobKind.Moyuan=>0xff2c46,MobKind.Firewheel=>0x97ff34,
        MobKind.Metyr=>0xffc7ff,MobKind.Yuding=>0x52ffd1,
        MobKind.Snowblade=>0x93f2ff,MobKind.Clea or MobKind.Nevron=>0xffab48,
        MobKind.Lampmaster=>0xc178ff,MobKind.Simon=>0xc6eeff,MobKind.Paintress=>0xf68f86,
        MobKind.Carmelita or MobKind.Chorus=>0xff6d97,MobKind.Dia=>0x45efff,
        _=>0xfff5dc
    };

    static void PaintWorld(NightCel c,MobKind k,int pose)
    {
        switch(k)
        {
            case MobKind.Metyr:PaintMetyr(c,pose);break;
            case MobKind.Yuding:PaintYuding(c,pose);break;
            case MobKind.Bayle:PaintBayle(c,pose);break;
            case MobKind.Placidusax:PaintRuin(c,pose);break;
            case MobKind.Radahn: case MobKind.RadahnEcho:PaintConsort(c,pose,k==MobKind.RadahnEcho);break;
            case MobKind.Firewheel: case MobKind.Moyuan: case MobKind.Snowblade:
                PaintBlade(c,k,pose);break;
            case MobKind.Lampmaster: case MobKind.Clea: case MobKind.Simon: case MobKind.Paintress:
            case MobKind.Nevron:case MobKind.Brazier:
                PaintExpedition(c,k,pose);break;
            case MobKind.Silk: case MobKind.Dia: case MobKind.Carmelita: case MobKind.Chorus:case MobKind.Shuttle:
                PaintOpera(c,k,pose);break;
            default:throw new ArgumentOutOfRangeException(nameof(k));
        }
    }

    // Beam centres, ages and widths come straight from the hit-test object.
    // Tiny sparks and soft coloured rims never advance its lifetime.
    static void DrawWorld(Graphics g,PlayField f)
    {
        if(f.LocalBeat<0 || f.LocalBeat>=f.CurrentWave.Beats)return;
        if(f.CurrentWave.Kind==WaveKind.Firewheel){DrawGhostFire(g,f);return;}
        if(f.CurrentWave.Kind==WaveKind.Metyr){DrawMetyr(g,f);return;}
        if(f.CurrentWave.Kind==WaveKind.Yuding)DrawYuding(g,f);
        using var ink=new WorldInk(g,f);
        foreach(var m in f.StageMarks)if(m.Shape!=Emblem.Column)ink.DrawMark(m);
        for(int i=0;i<f.Beams.Count;i++)
            if(f.CurrentWave.Kind!=WaveKind.Placidusax || f.Materials[i]!=Stroke.Solar)
                ink.DrawRay(f.Beams[i],f.Materials[i]);
        foreach(var m in f.StageMarks)if(m.Shape==Emblem.Column)ink.DrawMark(m);
    }

    internal static void RuinLight(Graphics g,PlayField f)
    {
        if(f.LocalBeat is <101 or >=226)return;
        using var ink=new WorldInk(g,f);
        for(int i=0;i<f.Beams.Count;i++)
            if(f.Materials[i]==Stroke.Solar)ink.DrawRay(f.Beams[i],Stroke.Solar);
    }

    sealed partial class WorldInk(Graphics g,PlayField f): IDisposable
    {
        readonly Pen pen=new(Color.White);
        readonly SolidBrush paint=new(Color.White);
        readonly float s=f.PixelScale;
        readonly int t=f.LocalBeat;
        const int Milk=0xfff9dd,Deep=0x221831;
        public void Dispose(){pen.Dispose();paint.Dispose();}
        static Vector2 Unit(float a)=>new(Cos(a),Sin(a));
        static Color Tone(int c,float a)=>Rgb(c,Math.Clamp((int)a,0,255));
        void StrokeLine(Vector2 a,Vector2 b,int color,float opacity,float width)
        {
            pen.Width=Max(1,Round(width));
            pen.Color=Tone(color,opacity);
            g.DrawLine(pen,Round(a.X),Round(a.Y),Round(b.X),Round(b.Y));
        }
        void Spot(Vector2 p,float rx,float ry,int color,float alpha)
        {
            paint.Color=Tone(color,alpha);
            g.FillEllipse(paint,Round(p.X-rx),Round(p.Y-ry),Max(1,Round(rx*2)),Max(1,Round(ry*2)));
        }
        void Halo(Vector2 p,float x,float y,int rgb,float alpha,float size,float start=0,float arc=360)
        {
            if(x<1||y<1)return;
            pen.Color=Tone(rgb,alpha);
            pen.Width=Max(1,Round(size));
            g.DrawArc(pen,Round(p.X-x),Round(p.Y-y),Round(2*x),Round(2*y),start,arc);
        }
        void Starlet(Vector2 p,float r,int color,float alpha)
        {
            var x=Vector2.UnitX*r;var y=Vector2.UnitY*r*.69f;
            StrokeLine(p-x,p+x,color,alpha*.51f,4*s);
            StrokeLine(p-y,p+y,color,alpha*.65f,3*s);
            StrokeLine(p-x*.8f,p+x*.8f,Milk,alpha,s);
            StrokeLine(p-y*.8f,p+y*.8f,Milk,alpha,s);
            Spot(p,2*s,2*s,Milk,alpha);
        }
        void Sparks(Vector2 p,float size,int col,int age,int n,bool reverse=false)
        {
            for(int j=0;j<n;j++)
            {
                float k=((j*17+age*3)%35+35)%35/35f;
                float u=reverse?1-k:k;
                var dir=Unit(j*2.4f+.43f*k);
                var end=p+dir*((.31f+.69f*u)*size);
                StrokeLine(end-dir*4*s,end,col,230*(1-k),j%3==0?4*s:2*s);
            }
        }
        internal void DrawRay(PlayBeam b,Stroke style)
        {
            if(style==Stroke.Jade){JadeEdge(b);return;}
            int c=b.Ink,age=b.Age-b.Warmup;
            float r=b.WidthAt(0),len=b.Length;
            var a=b.Origin;var v=b.Axis;
            var end=a+v*len;
            var normal=new Vector2(-v.Y,v.X);
            if(age<0)
            {
                // Show the complete line early and thicken the two leading
                // notches just before ignition. This also works on white apps.
                float fraction=1+age/(float)Max(1,b.Warmup);
                StrokeLine(a,end,Deep,150,4*s);
                StrokeLine(a,end,c,134+96*fraction,1.8f*s);
                if(len>75*s)
                {
                    var u=a+v*(len*fraction);
                    StrokeLine(u-v*(9*s),u,Milk,215,s*2);
                    StrokeLine(u-normal*5*s,u+normal*5*s,c,220,s*2);
                }
                if(len>118*s && age>=-3)
                    for(int j=-1;j<=1;j+=2)
                        StrokeLine(a+normal*j*b.Radius,end+normal*j*b.Radius,c,106,s);
                return;
            }
            if(r<=0)return;
            if(style==Stroke.Spear)
            {
                // A metal ferrule and a pointed, faceted leaf at the exposed
                // end keep a rank of real lances distinct from a laser wall.
                float tip=Min(len*.48f,Max(6*s,r*5.5f));
                var basePt=end-v*tip;
                var rod=a+v*Min(r*2,len*.23f);
                StrokeLine(a,end,Deep,187,r*2.21f);
                StrokeLine(a,basePt,c,169,r*1.44f);
                StrokeLine(a+normal*r*.29f,basePt+normal*r*.29f,Milk,243,Max(s,r*.36f));
                StrokeLine(rod,basePt,0xbe783b,171,Max(s,r*.24f));
                StrokeLine(basePt-normal*r,basePt+normal*r,0xeda569,249,r*.57f);
                for(int j=0;j<10;j++)
                {
                    float h=j/10f;
                    var k=basePt+v*(h*tip);
                    var half=normal*r*(1.24f-1.17f*h);
                    StrokeLine(k-half,k+half,c,254,tip*.13f);
                    StrokeLine(k,k+half,Milk,243,tip*.11f);
                }
                StrokeLine(basePt,end,Milk,249,s);
                return;
            }
            if(style==Stroke.Tide && f.CurrentWave.Kind==WaveKind.Dia && len>f.PixelScale*350)
            {
                // Column of flowing droplets. The white centres flicker along
                // the full stream, over the blue guide from the warning.
                StrokeLine(a,end,Deep,138,r*2.1f);
                StrokeLine(a,end,c,79,r*3.5f);
                StrokeLine(a,end,c,134,r*.89f);
                int n=Math.Clamp((int)(len/(36*s)),6,45);
                for(int j=0;j<n;j++)
                {
                    var o=a+v*(((t*7+j*19)% (n*19))/(n*19f)*len);
                    float w=.81f*r;
                    float h=Min(r*2.2f,16*s);
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        var mid=o+normal*sign*w;
                        StrokeLine(o-v*h,mid,c,235,r*.65f);
                        StrokeLine(mid,o+v*h,c,235,r*.65f);
                        StrokeLine(o-v*h,mid,Milk,241,r*.35f);
                        StrokeLine(mid,o+v*h,Milk,241,r*.35f);
                    }
                }
                return;
            }
            if(style==Stroke.Thunder)
            {
                StrokeLine(a,end,c,49,3.7f*r);
                var prev=a;
                int n=Math.Clamp((int)(len/(29*s)),4,36);
                for(int i=1;i<=n;i++)
                {
                    var q=a+v*(len*i/n)+normal*(i==n?0:Sin(i*46.51f+t*2.63f)*r*.6f);
                    StrokeLine(prev,q,c,185,r*1.64f);
                    StrokeLine(prev,q,Milk,250,Max(2*s,r*.39f));
                    if(i%4==0)
                    {
                        Vector2 dir=Unit(b.Angle+Sin(i*2+t)*.88f);
                        StrokeLine(q,q+dir*41*s,c,159,2*s);
                        StrokeLine(q+dir*41*s,q+dir*41*s+v*29*s,c,151,s);
                    }
                    prev=q;
                }
                Starlet(end,r+13*s,c,217);
                return;
            }
            if(style==Stroke.Flame || style==Stroke.Brush || style==Stroke.Dragon)
            {
                bool fire=style==Stroke.Flame;
                StrokeLine(a,end,c,53,3.1f*r);
                StrokeLine(a,end,fire?0xff8734:c,188,1.82f*r);
                int n=Math.Clamp((int)(len/(9*s)),6,84);
                for(int j=0;j<n;j++)
                {
                    float z=j/(float)n;
                    float flicker=Sin(j*11.553f+t*1.92f)+.46f*Cos(j*2.032f-t*.91f);
                    var p=a+v*(len*z);
                    var q=p+v*Min(len*(1-z),s*(19+12*flicker));
                    float sign=Sin(j*92.67f+t*.2f)>0?-1:1;
                    var outcrop=normal*sign*r*(1+flicker*.5f);
                    StrokeLine(p+outcrop*.68f,q+outcrop,fire?0xff5721:Deep,186,r*.45f);
                    StrokeLine(p+outcrop*.31f,q+outcrop*.81f,fire?0xffd954:c,217,r*.29f);
                    if(j%4==0)StrokeLine(q+outcrop*1.4f,q+outcrop*1.4f-v*6*s,c,215,3*s);
                    if(fire)
                    {
                        var core=p+normal*(r*flicker*.52f);
                        Spot(core,r*.48f,r*.48f,j%3==0?0xffdd61:0xff521f,159);
                        StrokeLine(core,q+outcrop*.25f,Milk,181,s*2);
                    }
                }
                StrokeLine(a,end,fire?0xffcd4a:c,210,r*.83f);
                StrokeLine(a,end,Milk,231,Max(2*s,r*.35f));
                return;
            }
            bool filament=style is Stroke.Silk or Stroke.Song or Stroke.Tide;
            bool edge=style is Stroke.Flash or Stroke.Claw or Stroke.Frost;
            StrokeLine(a,end,Deep,108,2.4f*r+2*s);
            StrokeLine(a,end,c,60,4*r+2*s);
            StrokeLine(a,end,c,198,r*2);
            if(filament)
            {
                StrokeLine(a,end,Milk,237,Max(s,r*.64f));
                if(len>72*s)
                {
                    int n=1+(int)(len/(45*s));
                    for(int j=0;j<n;j++)
                    {
                        float q=(j+t*.13f)%n/n;
                        var p=a+v*len*q;
                        StrokeLine(p-v*6*s,p+v*6*s,Milk,238,2*s);
                        StrokeLine(p-normal*4*s,p+normal*4*s,c,245,2*s);
                    }
                }
                return;
            }
            if(style==Stroke.Chain)
            {
                for(float i=0;i<len;i+=13*s)
                {
                    var p=a+v*i;
                    StrokeLine(p,p+v*Min(8*s,len-i),Deep,230,Max(2*s,r*.94f));
                }
                return;
            }
            if(edge)
            {
                if(style==Stroke.Flash && f.CurrentWave.Kind==WaveKind.Simon)
                {
                    // Streaks originate in the blade on this beat. Keep the
                    // coloured ghost edge weaker than the cutting centre.
                    for(int i=0;i<24;i++)
                    {
                        float h=(i+.5f)/24;
                        var edgePt=a+v*len*h-normal*r*.6f;
                        float flick=1+Sin(13.63f*i+t*.92f)*.76f;
                        var tail=edgePt-normal*(r*flick*(1+h*.43f))+v*h*10*s;
                        StrokeLine(edgePt,tail,c,131,r*.27f);
                        if((i+t)%4==0)
                            StrokeLine(tail,tail+v*7*s-normal*3*s,Milk,165,s*2);
                    }
                }
                // Narrow edge on one side, broad comb of streaks on the other.
                StrokeLine(a+normal*r*.42f,end+normal*r*.42f,Milk,254,r*.63f);
                for(int j=1;j<=4;j++)
                {
                    var o=normal*(r*.37f*j);
                    StrokeLine(a-o+v*(j*.08f*len),end-o-v*(.034f*j*len),c,210-33*j,Max(s,.25f*r));
                }
            }
            else
            {
                StrokeLine(a,end,Milk,237,Max(2*s,r*.84f));
                Starlet(end,2.1f*r,c,226);
                if(len>95*s)
                    for(int j=0;j<4;j++)
                    {
                        float u=((t*5+j*13)%53)/53f;
                        var pt=a+v*(len*u)+normal*((j%2==0?1:-1)*(r+3*s));
                        StrokeLine(pt,pt-v*Min(17*s,len*u),c,218,2*s);
                    }
            }
        }

        internal void DrawMark(StageMark m)
        {
            var p=m.P;var q=m.Q;
            float r=m.Size,a=m.Angle;
            int col=m.Tint,u=m.Step;
            switch(m.Shape)
            {
                case Emblem.Wing:
                    if(r<=0)break;
                    for(int k=-1;k<=1;k+=2)
                    {
                        Vector2 root=p+new Vector2(k*29,-8)*s;
                        int flap=(int)a;
                        Vector2 top=p+new Vector2(k*.58f,flap==4?-.37f:-.64f)*r;
                        Vector2 wing=p+new Vector2(k,flap==4?.34f:-.21f)*r;
                        for(int j=0;j<13;j++)
                        {
                            float z=j/12f;
                            var node=Vector2.Lerp(top,wing,z);
                            var dip=Vector2.Lerp(root,wing,z)+Vector2.UnitY*(.065f+.15f*Sin(PI*z))*r;
                            StrokeLine(root,node,col,51,.075f*r);
                            StrokeLine(node,dip,0xff953f,51,r*.071f);
                            StrokeLine(root,node,j%3==0?Milk:col,119,2*s);
                            var kink=Vector2.Lerp(node,dip,.48f)+new Vector2(Sin(3*j+u),Sin(j*2.8f-u))*8*s;
                            StrokeLine(node,kink,Milk,183,s);
                            StrokeLine(kink,dip,0xffca77,187,s);
                            if(j%3==0)Starlet(kink,6*s,0xff992a,201);
                        }
                        StrokeLine(root,top,0xffb456,192,4*s);
                        StrokeLine(top,wing,Milk,230,2*s);
                    }
                    break;
                case Emblem.Orb:
                    Spot(p,r*1.67f,r*1.67f,col,45);
                    Spot(p,r*1.21f,r*1.21f,col,127);
                    Spot(p,r,r,Deep,233);
                    Halo(p,r*.84f,r*.84f,col,239,3*s);
                    for(int i=0;i<3;i++)Halo(p,r*(.56f+i*.21f),r*(.56f+i*.21f),Milk,204,2*s,u*24+i*120,81);
                    Sparks(p,r*1.72f,col,u,14,true);
                    Starlet(p,r,col,236);
                    break;
                case Emblem.Brand:
                    var v=q-p;var side=new Vector2(-v.Y,v.X)/Max(1,v.Length());
                    StrokeLine(p,q,col,35,r*3.4f);
                    StrokeLine(p,q,Deep,140,r);
                    int n=Math.Clamp((int)(v.Length()/(s*13)),3,68);
                    for(int i=0;i<n;i++)
                    {
                        var start=Vector2.Lerp(p,q,i/(float)n);
                        var b=Vector2.Lerp(p,q,(i+1f)/n);
                        var hot=start+side*(r*.42f*Sin(i*3.7f));
                        StrokeLine(start,hot,col,206,3*s);
                        StrokeLine(hot,b,col,224,3*s);
                        var fleck=hot-Vector2.UnitY*((i*5+u*2)%23*s);
                        StrokeLine(fleck,fleck+Vector2.UnitY*4*s,i%2==0?Milk:col,150,2*s);
                    }
                    break;
                case Emblem.Aura:
                    for(int i=0;i<4;i++)Spot(p,r*(1-i*.19f),r*(1-i*.19f),col,17+i*7);
                    Sparks(p,r,col,u,23,true);
                    break;
                case Emblem.Spark:
                    Starlet(p,r,col,235);
                    break;
                case Emblem.Ribbon:
                    StrokeLine(p,q,col,81,r);
                    StrokeLine(p,q,Milk,199,Max(s,r*.27f));
                    break;
                case Emblem.Cleave:
                    for(int i=0;i<7;i++)
                    {
                        float d=r*(1-.046f*i);
                        Halo(p,d,d*.72f,i==1?Milk:col,222-i*29,Max(s,4*s-i*.48f*s),a*180/PI+i*8,141-12*i);
                    }
                    break;
                case Emblem.Ring:
                    Spot(p,r,r,col,20);
                    Halo(p,r,r,Deep,164,4*s);
                    Halo(p,r,r,col,224,2*s);
                    for(int i=0;i<6;i++)Halo(p,r*.93f,r*.93f,Milk,179,s,i*60+u*6,31);
                    break;
                case Emblem.Ember:
                    for(int i=0;i<15;i++)
                    {
                        float phi=i*2.4f;
                        float pulse=.8f+.2f*Sin(u*1.3f+i*31);
                        var basePt=p+Unit(phi)*new Vector2(1,.46f)*(r*.63f);
                        var tip=basePt+new Vector2(Cos(i*3+u)*.31f,-1)*(r*pulse*(.59f+i%4*.23f));
                        StrokeLine(basePt,tip,col,134,r*.34f);
                        StrokeLine(basePt,Vector2.Lerp(basePt,tip,.72f),0xffcd58,195,r*.18f);
                    }
                    Spot(p,r*.66f,r*.27f,Milk,166);
                    break;
                case Emblem.Portal:
                    Spot(p,r,r,0x170f25,163);
                    for(int i=0;i<3;i++)
                    {
                        Halo(p,r-i*5*s,r-i*5*s,col,190-i*34,(i==0?3:2)*s,u*6+i*120,289);
                        float theta=i*Tau/3+u*.12f;
                        for(int j=0;j<3;j++)
                            StrokeLine(p+Unit(theta+j*Tau/3)*r,p+Unit(theta+(j+1)*Tau/3)*r,col,138,s);
                        Starlet(p+Unit(theta)*r,8*s,col,230);
                    }
                    break;
                case Emblem.Drop:
                    Spot(p,r,r*.37f,Deep,172);
                    Halo(p,r,r*.37f,col,228,3*s);
                    Halo(p,r*.78f,r*.28f,Milk,192,s);
                    break;
                default:DrawSpecial(m);break;
            }
        }
    }
}
