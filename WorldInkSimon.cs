using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    // Four colourways, 36 bearings. Rasterise every orientation directly
    // on the pixel grid, using the same hilt, guard and tip as the idle cel.
    static readonly Dictionary<(int Bearing,int Color),Bitmap> greatswords=[];
    static void DrawSimonBlades(Graphics g,PlayField f,bool held)
    {
        foreach(var m in f.StageMarks)
        {
            if(m.Shape!=Emblem.Greatsword || (m.Tint==f.Palette[5])!=held)continue;
            var v=m.Q-m.P;
            int tilt=(360+10*(int)Round(Atan2(v.Y,v.X)*18/PI))%360;
            int color=m.Tint==f.Palette[5]?0:m.Tint;
            if(!greatswords.TryGetValue((tilt,color),out var b))
            {
                var c=new NightCel(PlayField.SimonReach+4);
                PaintGreatsword(c,0,0,tilt,color);
                greatswords[(tilt,color)]=b=c.Bake(false,false,held?255:209);
            }
            StampNight(g,b,(int)Round(m.P.X),(int)Round(m.P.Y),m.Size);
        }
    }

    sealed partial class WorldInk
    {
        public void SwordTrail(StageMark m)
        {
            var pivot=m.P;
            var tip=m.Q;
            float unit=m.Size;
            int beat=m.Step;
            if(beat>=4)return; // The held white blade has already come to rest.
            int col=m.Tint;
            float length=(tip-pivot).Length(),a=Atan2(tip.Y-pivot.Y,tip.X-pivot.X);
            float turn=m.Angle;
            Vector2 Point(float angle,float fraction=1)=>pivot+Unit(angle)*(length*fraction);
            if(beat<0)
            {
                // The poised blade and the thin dotted line predict the arc.
                // Gold sometimes waits several beats before it follows green.
                for(int i=0;i<32;i++)
                {
                    float start=a+turn*3*i/32;
                    StrokeLine(Point(start),Point(start+.052f*turn),col,i%4==0?190:105,unit);
                }
                Starlet(tip,(beat>=-2?22:11)*unit,col,224);
                return;
            }

            // Broken glass along the arc swept between adjacent cels. Render
            // the wake behind both swords so the held white stays legible.
            float sweep=turn*Min(beat,1.65f);
            if(beat>0)
            {
                for(int i=0;i<36;i++)
                {
                    float w=i/36f,z=1-w;
                    float u=a-sweep*w,v=a-sweep*(i+1)/36;
                    float j=.97f-.043f*Sin(i*13.1f+t);
                    StrokeLine(Point(u),Point(v),col,200*z,unit*(2+7*z));
                    StrokeLine(Point(u,1.015f),Point(v,1.015f),Milk,245*z,unit*2);
                    float inset=.22f+.47f*w+.14f*Sin(i*9.3f+t);
                    StrokeLine(Point(u,inset),Point(v,j),col,82*z,unit*(1+3*z));
                    if(i%3==1)
                        StrokeLine(Point(u,j),Point(u+.15f*turn,j-.11f),Milk,210*z,2*unit);
                    if(i%5==0)
                        Starlet(Point(u,1.05f+.04f*Sin(t+i)),unit*(2+4*z),col,220*z);
                }
            }
            StrokeLine(pivot,tip,col,80,unit*27);
            Starlet(tip,16*unit,Milk,245);
        }
    }
}
