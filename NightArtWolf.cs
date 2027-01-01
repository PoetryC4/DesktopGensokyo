using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    // The three heads are offset so the raised sword stays in the jaws of
    // the nearer mask. Each cut has its own native-grid tip and guard.
    static void WolfMane(NightCel c,int neck,int tail,int pose)
    {
        int flare=pose is 11 or 13?7:0;
        c.Curve(0x351d30,6,1,(-12,0),(-38,tail+6),(-50,tail-13+flare));
        c.Curve(0x792639,4,1,(-12,-2),(-32,tail+2),(-45,tail-14+flare));
        c.Curve(0xed5727,2,1,(-15,-3),(-35,tail),(-42,tail-12+flare));
        for(int i=0;i<5;i++)
        {
            int y=neck-14+3*i,x=-25+i*4;
            c.Curve(0xba3f2d,4,1,(10,y),(-2,y-16),(x,y-9+flare));
            c.Curve(0xff9736,2,1,(10,y),(-3,y-16),(x+3,y-10+flare));
            c.Line(x-3,y-10+flare,x-5,y-11+flare,0xffdb88);
        }
    }

    static void PaintWolfBlade(NightCel c,int pose,int neck)
    {
        const int dark=0x3c1528,rust=0xa13721,glow=0xff7c2e,edge=0xffda64,hot=0xfffbd9;
        Vector2 jaw=new(22,neck-4);
        Vector2 tip=pose switch {
            7=>new(54,-14), 8=>new(29,-54), 9=>new(54,9), 10 or 11=>new(38,16),
            12=>new(54,-21), 13=>new(-3,-53), _=>new(51,-35)
        };
        var u=Vector2.Normalize(tip-jaw);
        var n=new Vector2(-u.Y,u.X);
        (int X,int Y) Point(float along,float side=0)
        {
            var p=jaw+u*along+n*side;
            return ((int)Round(p.X),(int)Round(p.Y));
        }
        for(int i=0;i<9;i++)
        {
            int x=21-3*i,y=neck-3+(int)Round(8*Sin(i*PI/8))+i;
            c.Box(x-1,y-1,3,i%2+2,0x996148);
            c.P(x,y-1,edge);
            c.P(x,y,dark);
        }
        float d=(tip-jaw).Length();
        c.Stroke(dark,3,Point(-1),Point(7));
        c.Stroke(edge,1,Point(0),Point(6));
        c.Stroke(rust,3,Point(4,-6),Point(6),Point(4,6));
        c.Stroke(edge,1,Point(4,-6),Point(6),Point(4,6));
        c.Poly(rust,Point(7,-4),Point(d-6,-3),Point(d),Point(d-6,3),Point(7,4));
        c.Poly(glow,Point(7,-3),Point(d-6,-2),Point(d),Point(d-6,2),Point(7,3));
        c.Stroke(hot,1,Point(7,-3),Point(d-6,-2),Point(d));
        c.Stroke(edge,1,Point(7,3),Point(d-6,2),Point(d));
        c.Stroke(hot,2,Point(9),Point(d-3));
        var gem=Point(6);
        c.Jewel(gem.X,gem.Y,2,dark,glow,hot);
        if(pose is 10 or 11)
        {
            c.Stroke(0x4e2333,3,(32,17),(38,16),(45,17));
            c.Stroke(edge,1,(31,16),(38,15),(44,16));
            for(int i=0;i<5;i++)c.Line(33+3*i,15,34+3*i,14-i*pose%7,i%2==0?edge:glow);
        }
    }

    // Embers are decorative. Only the lit lip of each hinged slab can
    // hurt a runner and it follows the actual swept segment edge to edge.
    static void DrawWolfGround(Graphics g,PlayField field)
    {
        if(field.LocalBeat>=field.CurrentWave.Beats)return;
        float s=field.PixelScale;
        var (tip,age,remaining)=field.WolfGround;
        int t=field.LocalBeat;
        using var pen=new Pen(Color.White);
        using var brush=new SolidBrush(Color.White);
        void Line(Vector2 a,Vector2 b,int tint,int alpha,float width)
        {
            pen.Color=Rgb(tint,alpha);pen.Width=Max(1,Round(width*s));
            g.DrawLine(pen,Round(a.X),Round(a.Y),Round(b.X),Round(b.Y));
        }
        void Fill(Vector2 a,Vector2 b,Vector2 c,Vector2 d,int tint,int alpha)
        {
            static Point P(Vector2 v)=>new((int)Round(v.X),(int)Round(v.Y));
            brush.Color=Rgb(tint,alpha);
            g.FillPolygon(brush,new Point[]{P(a),P(b),P(c),P(d)});
        }
        void Puff(Vector2 p,int tint,int alpha,float r)
        {
            brush.Color=Rgb(tint,alpha);
            g.FillEllipse(brush,Round(p.X-r*s),Round(p.Y-r*s),Round(2*r*s),Round(2*r*s));
        }
        // Uneven pieces pivot around their front lip before being thrown.
        // Light hits the exposed underside, leaving the top almost black.
        void Basalt(Vector2 center,float w,float h,float angle,int hash,int alpha)
        {
            var axis=new Vector2(Cos(angle),Sin(angle));
            var across=axis*w;
            var up=new Vector2(axis.Y,-axis.X)*h;
            var a=center-across;
            var b=center+up-across*(.3f+hash%3*.2f);
            var c=center+up*(.34f+hash%7*.1f)+across*.65f;
            var d=center+across;
            var bottom=center-up*.61f;
            Fill(a,b,c,d,0x271d2a,alpha);
            Fill(a,center+up*.24f,d,bottom,0x78242a,alpha);
            Fill(bottom,a+across*.28f,center,d,0xd24b1d,alpha);
            Line(a,b,0x955041,alpha,1);
            Line(bottom,d,0xff9331,alpha,2);
            Line(bottom,center,0xffc04d,alpha,1);
        }
        void Jet(Vector2 root,Vector2 v,float radius,int hash)
        {
            var edge=new Vector2(v.Y,-v.X)*(radius/Max(1,v.Length()));
            var bend=edge*(hash%3-1)*.54f;
            var tongue=root+v*.58f+bend;
            Fill(root-edge,root+v*.6f-edge*.7f,root+v,root+edge,0xff300a,147);
            Fill(root-edge*.8f,tongue-edge*.52f,root+v*.94f,root+edge*.8f,0xff7813,188);
            Fill(root-edge*.4f,tongue+edge*.32f,root+v*.43f+edge*.51f,root+edge*.65f,0xffd736,216);
            Line(root,tongue,0xffeb8a,201,2);
            Line(root+v*1.08f,root+v*(1.16f+hash%9*.023f),0xffbb3d,185,2);
        }
        if(age is >=0 && remaining>=-3)
        {
            int heat=remaining<=0?3:remaining<5?2:1;
            Puff(tip,0xff340c,68,29+9*heat);
            for(int i=0;i<11;i++)
            {
                float u=(i*5+t*2)%13;
                var p=tip+new Vector2((i-5)*6,-2)*s;
                var q=p+new Vector2((i%3-1)*(u+5),-u*(3+heat))*s;
                if(remaining<=0)
                {
                    float side=field.Mobs[0].Night?.Left==true?1:-1;
                    q+=new Vector2(side*(16+u*5)+(i-5)*15,-u*8)*s;
                }
                Jet(p,q-p,(4+3*heat)*s,i+t);
                if(u>8)Puff(q-Vector2.UnitY*12*s,0xffd05e,192,1.7f);
            }
        }
        foreach(var b in field.Beams)
        {
            var p=b.Origin;var q=p+b.Length*b.Axis;
            var u=b.Axis;var n=new Vector2(-u.Y,u.X);
            int k=b.Age-b.Warmup;
            float r=b.WidthAt(0)/s;
            if(b.Sustain!=5)
            {
                // The short thrust into the dirt, and the much longer
                // cut at the end, after the third front has passed.
                Line(p,q,0xff381c,112,r>0?r*2.8f:5);
                Line(p,q,0xffde76,230,r>0?r*1.65f:1);
                if(r>0)Line(p,q,0xfff7e0,249,r*.76f);
                continue;
            }
            int seed=Math.Abs((int)(p.X*13.63f+q.Y*33.1f));
            var middle=(p+q)*.5f;
            if(k<0)
            {
                var a=p+(q-p)*.29f+n*((seed%15-7)*s);
                var d=p+(q-p)*.63f-n*((seed%16-8)*s);
                int fade=Math.Clamp(217+9*k,87,216);
                Line(p,a,0x310c1c,fade,5);
                Line(a,d,0x310c1c,fade,5);
                Line(d,q,0x310c1c,fade,5);
                int hot=k< -4?0xff6721:0xffcb57;
                Line(p,a,hot,fade,2);
                Line(a,d,hot,fade,2);
                Line(d,q,hot,fade,2);
                if(k>=-5)
                {
                    var branch=d+n*(12+seed%14)*s-u*8*s;
                    Line(d,branch,0xeb470c,fade,2);
                    Line(branch,branch+u*7*s+n*6*s,0xff9b2a,fade,1);
                }
                continue;
            }

            // The lifted plate grows out of the predicted crack. Crumble
            // the rear edge just as the next row starts disintegrating.
            int alpha=Math.Min(247,58*(8-k));
            float boost=k*(8-k)/16f;
            var loft=new Vector2((seed%33-16)*k*.19f,-(38+seed%57)*boost)*s;
            float w=Min(31*s,b.Length*.39f)*(1-.06f*k);
            float h=(12+seed%19)*s;
            float angle=(seed%9-4)*.09f+k*(seed%2==0?.24f:-.23f);
            if(k>=5)
            {
                Puff(middle+loft,0x6b3541,29*(8-k),14+seed%24);
                Basalt(middle+loft,w*.66f,h*.54f,angle,seed,alpha);
                continue;
            }
            var edge=n*r*s;
            // Four uneven facets along the burning break, with the
            // brightest edge inside the true physical width.
            Line(p,q,0xb4200b,155,r*2.4f);
            Line(p,q,0xff9614,219,r*1.5f);
            for(int j=0;j<4;j++)
            {
                int hash=(seed+37*j+11*t)%91;
                var a=p+(q-p)*(j*.25f);
                var c=a+(q-p)*.25f;
                var o=(a+c)*.5f;
                var v=new Vector2((hash%37-18),-14-hash%58)*s;
                Jet(o,v,Min(b.Length*.34f,(8+hash%12)*s),hash);
                var e=o+edge*(.66f+hash%15*.038f);
                Fill(a+edge*.56f,o-edge*.80f,c+edge*.21f,e,
                    hash%4==0?0xff6b12:0xffc928,226);
                Fill(a,o-edge*(hash%9*.08f),c,o+edge*(.22f+hash%4*.14f),
                    hash%3==0?0xffed83:0xfffde1,246);
                if(j%2==0)
                {
                    var piece=o+loft*(.85f+hash%5*.1f)+v*.36f;
                    Basalt(piece,(3+hash%6)*s,(4+hash%7)*s,angle*1.8f,hash,alpha);
                }
            }
            Basalt(middle+loft,w,h,angle,seed,alpha);
            Line(p,q,0xffef90,220,2);
        }
    }
}
