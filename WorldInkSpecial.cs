using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    sealed partial class WorldInk
    {
        void DrawSpecial(StageMark m)
        {
            var p=m.P;var q=m.Q;
            float r=m.Size;
            int col=m.Tint,u=m.Step;
            switch(m.Shape)
            {
                case Emblem.Veil:
                    // Fan of silk ribbons behind the crown. Each strip is
                    // rasterised into short sections so the ends fan out.
                    var shoulder=p-Vector2.UnitY*37*s;
                    int stance=(int)m.Angle;
                    float fade=stance==3?.52f:1;
                    for(int j=0;j<5;j++)Spot(shoulder,(135-j*17)*s,(113-j*13)*s,0xffdfc6,(10+j*4)*fade);
                    Spot(shoulder,52*s,65*s,Milk,68*fade);
                    for(int side=-1;side<=1;side+=2)
                    for(int j=0;j<18;j++)
                    {
                        float z=j/17f;
                        float bend=stance==5?.08f:z*.81f;
                        float length=.68f+.29f*Cos(j*1.96f)+.14f*Sin(j*4.83f+u*.09f);
                        float edge=stance==5?1:side;
                        var last=shoulder;
                        for(int i=1;i<=9;i++)
                        {
                            float h=i/9f;
                            float w=(.15f+.85f*Sin(PI*(.2f+.8f*h)))*r;
                            float wave=Sin(i*.68f+j*.62f-u*.151f)*.047f;
                            var pos=shoulder+new Vector2(edge*(1-.88f*z)*h,
                                (bend-.17f)*h+wave*h+(stance==5?side*.08f:.124f*Sin(z*PI))*h*h)*r*length;
                            StrokeLine(last,pos,0xffdecc,(119-10*i)*fade,w*(.038f+.063f*z));
                            if(j%3==0)StrokeLine(last,pos,Milk,(178-15*i)*fade,3*s);
                            last=pos;
                        }
                    }
                    break;
                case Emblem.Ripples:
                    Spot(p,r*1.42f,r*1.42f,col,43);
                    for(int j=0;j<5;j++)
                    {
                        var drop=p+Unit(u*.153f+Tau*j/5)*r*.72f;
                        Spot(drop,r*.28f,r*.28f,Deep,188);
                        Halo(drop,r*.32f,r*.32f,col,247,4*s);
                        Halo(drop,r*.30f,r*.30f,Milk,231,2*s,9*u,201);
                    }
                    Starlet(p,11*s,col,218);
                    break;
                case Emblem.Wave:
                    var surface=q-p;
                    var tangent=surface/Max(1,surface.Length());
                    var normal=new Vector2(-tangent.Y,tangent.X);
                    StrokeLine(p,q,col,39,3*r);
                    for(int j=0;j<2;j++)
                    {
                        var last=p;
                        for(int i=1;i<=27;i++)
                        {
                            var d=p+surface*(i/27f)+normal*((j*2-1)*r*.67f*Sin(i*.81f-u*.78f));
                            StrokeLine(last,d,col,184,r*.64f);
                            StrokeLine(last,d,Milk,227,Max(s,r*.24f));
                            if(i%5==2)Starlet(d,6*s,col,181);
                            last=d;
                        }
                    }
                    for(int j=0;j<6;j++)
                    {
                        var drop=p+surface*((u*3+j*11)%64/64f)+normal*((j%3-1)*r*.75f);
                        Halo(drop,r*.33f,r*.51f,Milk,210,s*2);
                    }
                    break;
                case Emblem.Eclipse:
                    // Restrict the blackout to the area around the crown.
                    // The rest of the user's desktop remains visible.
                    Spot(p,r*.82f,r*.71f,0x0c071e,57);
                    Spot(p,r*.61f,r*.51f,0x19091e,52);
                    for(int i=0;i<9;i++)
                        Halo(p,r*(.29f+.038f*i),r*(.26f+.03f*i),col,43,2*s,u*3+71*i,37);
                    break;
                case Emblem.Lamp:
                    float light=Min(1,(u+6)/6f)*(1-Max(0,u)/10f);
                    Spot(p,r*.66f,r*.66f,0xf6dcff,77*light);
                    for(int i=0;i<41;i++)
                    {
                        var ray=Unit(i*2.4f+.023f*u);
                        float h=r*(.88f+.67f*Sin(i*2.502f));
                        var src=p+ray*(u<0?1.12f*h:h*(.08f+.073f*u));
                        var dst=p+ray*(u<0?.54f*h:h*1.32f);
                        StrokeLine(src,dst,0xa38dff,129*light,8*s);
                        StrokeLine(src,dst,0xfff8ff,249*light,(2+i%4)*s);
                        if(i%4==1)Starlet(dst,7*s,col,254*light);
                    }
                    Halo(p,r*.67f,r*.67f,col,175*light,4*s);
                    Spot(p,38*s,38*s,0xfffcfa,151*light);
                    break;
                case Emblem.Dial:
                    // Clea's halo has two offset golden rings. Loose, thin
                    // sketch lines converge on her wrists, not on a target.
                    Halo(p,r,r,0x70401a,164,6*s);
                    Halo(p,r,r,0xffcf53,239,2*s);
                    Halo(p,r*.94f,r*.94f,0xffeb9d,157,s);
                    for(int j=0;j<23;j++)
                    {
                        var dir=Unit(j*Tau/23+u*.018f);
                        StrokeLine(p+dir*(r*.94f),p+dir*(r*(j%3==0?1.07f:1.01f)),col,229,2*s);
                    }
                    for(int j=0;j<11;j++)
                    {
                        var v=Unit(j*2.412f+u*.009f);
                        var norm=new Vector2(-v.Y,v.X);
                        var x=p;
                        for(int i=1;i<=19;i++)
                        {
                            float z=i/19f;
                            float wave=Sin(16*z+u*.07f+j*7)*.24f+Cos(28*z+j)*.11f;
                            var y=p+v*(r*z*(1.2f+j%4*.43f))+norm*wave*r;
                            StrokeLine(x,y,j%2==0?Milk:col,156-94*z,s);
                            x=y;
                        }
                    }
                    break;
                case Emblem.Crystal:
                    // Count markers, visually distinct from actual cuts.
                    // They extinguish one at a time before the blade sweeps.
                    var vertical=Vector2.UnitY;
                    float opacity=Min(1,.28f+.31f*u);
                    float b=m.Angle>=-3?1.5f:1;
                    StrokeLine(p,q,Deep,127*opacity,r*1.71f*b);
                    StrokeLine(p,q,col,43*opacity,r*3.62f*b);
                    StrokeLine(p,q,col,235*opacity,r*1.31f*b);
                    StrokeLine(p,q,0xfffdf4,201*opacity,r*.31f*b);
                    Spot(p,r*1.72f,r*.4f,col,179*opacity);
                    Halo(p,r*2.3f,r*.66f,col,242*opacity,2*s);
                    Starlet(p-vertical*5*s,24*s*b,col,221*opacity);
                    for(int j=0;j<6;j++)
                    {
                        var x=Vector2.Lerp(p,q,(u*3+j*13)%79/79f)+Vector2.UnitX*((j%2==0?-1:1)*(r+4*s));
                        StrokeLine(x,x-vertical*r,col,180,s*2);
                    }
                    break;
                case Emblem.Pool:
                    Spot(p,r,r,0x0f0e24,61);
                    for(int j=0;j<9;j++)
                    {
                        float h=r*(.84f+.021f*j);
                        Halo(p,h,h,Milk,227-j*18,(6-j*.5f)*s,37+u*2+j,269-j*17);
                    }
                    for(int j=0;j<29;j++)
                    {
                        var dir=Unit(j*2.29f-u*.054f);
                        float size=s*(1+j%6);
                        var dot=p+dir*(r*(.66f+j%5*.17f));
                        Spot(dot,size,size,Deep,178);
                        StrokeLine(dot,dot+new Vector2(-dir.Y,dir.X)*size*4,col,162,s*1.6f);
                    }
                    break;
                case Emblem.Root:
                    if(r<1)break;
                    // The monolith behind the living brush. Twin strokes grow
                    // on both sides. No screen flash or full-window tint.
                    var down=Vector2.UnitY*r;var across=Vector2.UnitX*r;
                    for(int j=-8;j<=8;j++)
                    {
                        var head=p+across*(j*.019f)-down*.53f;
                        var tail=p+across*(j*.024f)+down*.71f;
                        StrokeLine(head,tail,0x161628,114,r*.036f);
                        StrokeLine(head,tail,j%3==0?0xbad5f0:0x88789a,65,j%3==0?4*s:2*s);
                    }
                    for(int side=-1;side<=1;side+=2)
                    {
                        var joint=p+across*side*.28f+down*.04f;
                        var wrist=p+across*side*.53f+down*.31f;
                        StrokeLine(p+across*side*.11f-down*.125f,joint,0x121625,196,r*.076f);
                        StrokeLine(joint,wrist,0x151528,174,r*.051f);
                        StrokeLine(joint,wrist,0xa5bac9,74,4*s);
                        for(int j=0;j<7;j++)
                        {
                            var shift=across*(side*(.16f+j*.009f));
                            StrokeLine(p-down*.51f+shift,p+down*.77f+shift,Milk,191-18*j,(j%3==0?4:1)*s);
                        }
                    }
                    break;
                case Emblem.Snow:
                    if(r<1)break;
                    Spot(p,r,r,0x1d60ae,43);
                    Spot(p,r*.89f,r*.89f,0x80e9ff,18);
                    Halo(p,r,r,Deep,148,4*s);
                    Halo(p,r,r,col,219,2*s);
                    for(int i=0;i<12;i++)
                    {
                        Halo(p,r-3*s,r-3*s,Milk,156,s,i*30+u*5,17);
                        Halo(p,r-8*s,r-8*s,col,190,s,i*30+u*4,13);
                        var x=p+Unit(i*Tau/12-u*.039f)*r;
                        for(int j=0;j<6;j++)
                        {
                            var d=Unit(j*Tau/6+u*.025f);
                            StrokeLine(x,x+9*s*d,Milk,211,s*2);
                        }
                    }
                    for(int j=0;j<67;j++)
                    {
                        float phase=j*2.68f+.051f*u;
                        var x=p+Unit(phase)*(r*(.12f+.85f*((j*7+u)%41)/41f));
                        var v=Unit(phase+PI*.38f);
                        StrokeLine(x-v*s*(3+j%7),x,j%3==1?Milk:col,107+j%5*23,(1+j%2)*s);
                    }
                    break;
                case Emblem.Gem:
                    Spot(p,r*1.4f,r*1.4f,col,69);
                    Spot(p,r,r,Deep,233);
                    Halo(p,r*.83f,r*.83f,col,222,3*s);
                    for(int j=0;j<10;j++)
                    {
                        Vector2 dir=Unit(j*Tau/10+u*.25f);
                        StrokeLine(p+dir*r*.52f,p+dir*r*1.25f,Deep,245,5*s);
                        StrokeLine(p+dir*r*.61f,p+dir*r*1.23f,col,245,3*s);
                        Spot(p+dir*r*.86f,1.5f*s,1.5f*s,Milk,219);
                    }
                    Spot(p,.37f*r,.37f*r,col,213);
                    break;
                case Emblem.Column:
                    // Engraved brass bands and dark core pivot with the actual
                    // endpoints. The upper seal doubles as the dragon head.
                    var shaft=q-p;
                    float len=shaft.Length();
                    if(len<1)break;
                    var axis=shaft/len;
                    var lateral=new Vector2(-axis.Y,axis.X);
                    StrokeLine(p,q,Deep,254,r*1.94f);
                    StrokeLine(p,q,0x6c3130,222,r*1.39f);
                    StrokeLine(p-lateral*.56f*r,q-lateral*.56f*r,0xc47947,191,r*.23f);
                    int n=Math.Clamp((int)(len/(5*s)),5,94);
                    var prevBand=p;
                    for(int i=0;i<=n;i++)
                    {
                        float a=i/(float)n;
                        var pt=p+axis*(len*a);
                        var d=pt+lateral*(r*.85f*Sin(a*6*PI+m.Angle));
                        StrokeLine(prevBand,d,Deep,220,.62f*r);
                        StrokeLine(prevBand,d,0xbc692b,237,.48f*r);
                        StrokeLine(prevBand,d,0xffc253,234,.27f*r);
                        if(i%2==0)
                        {
                            var ridge=d+axis*r*.11f;
                            float lean=Cos(a*6*PI+m.Angle);
                            var spur=ridge+axis*r*.28f-lateral*r*.31f*Sign(lean);
                            StrokeLine(ridge,spur,0xf79222,217,2*s);
                            Spot(ridge,1.5f*s,1.5f*s,Milk,211);
                        }
                        prevBand=d;
                    }
                    foreach(var k in new[]{.04f,.128f,.874f,.96f})
                    {
                        var knot=p+shaft*k;
                        StrokeLine(knot-lateral*r,knot+lateral*r,Deep,241,7*s);
                        StrokeLine(knot-lateral*r,knot+lateral*r,0xd58544,236,4*s);
                        StrokeLine(knot-lateral*r,knot+lateral*r,0xffdf7c,238,s);
                    }
                    Spot(q,r*.78f,r*.78f,Deep,238);
                    for(int j=-1;j<=1;j+=2)
                    {
                        var horn=q+lateral*(j*r*.37f);
                        var tine=horn+lateral*(j*r*.37f)+axis*(r*.41f);
                        StrokeLine(horn,tine,0xffc966,249,5*s);
                        StrokeLine(tine,tine+lateral*(j*r*.47f)+axis*r*.82f,0xffdd9e,232,3*s);
                        StrokeLine(tine,tine+axis*r*.62f,0xff9c31,231,2*s);
                        var jaw=horn-axis*r*.44f;
                        StrokeLine(jaw,jaw+lateral*(j*r*.65f)+axis*(r*.19f),0xd48243,235,r*.22f);
                        var whisker=horn+lateral*j*r;
                        StrokeLine(jaw,whisker,col,227,s*2);
                        StrokeLine(whisker,whisker-axis*r+lateral*j*.41f*r,0xffda78,231,s);
                        StrokeLine(horn,horn+lateral*(j*r*.23f)+axis*(r*.23f),col,255,5*s);
                        Spot(horn,2*s,2*s,Milk,251);
                    }
                    break;
            }
        }
    }
}
