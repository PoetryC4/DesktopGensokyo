using static System.MathF;

internal static partial class PlayArt
{
    // Four whorls of overlapping petals. The outer edge folds back to
    // expose the brighter underside, while the centre curls into a bud.
    // This runs only when building a cached projectile tile.
    static Color RosePixel(int x,int y,int r,float turn,Color tone)
    {
        bool ember=tone.R>tone.B;
        Color crease=Rgb(ember ? 0x991b0b : 0x142ba4);
        Color body=Rgb(ember ? 0xff7900 : 0x113de7);
        Color middle=Rgb(ember ? 0xffd425 : 0x2586ff);
        Color rim=Rgb(ember ? 0xfff4a0 : 0x98e3ff);
        float radius=Sqrt(x*x+y*y)/r;
        float angle=Atan2(y,x)-turn;
        if(radius<.07f) return Blend(rim,Color.White,.72f);
        float flicker=.015f*Sin(angle*15+.9f)+.023f*Cos(angle*8);
        for(int layer=3;layer>=0;layer--)
        {
            int lobes=9-2*layer;
            float size=1-.23f*layer;
            float a=(angle+layer*1.38f+radius*.64f)*lobes/Tau;
            float u=2*(a-Floor(a)-.5f);
            float edge=size-(.13f+.015f*layer)*u*u+.048f*u+flicker;
            float depth=(edge-radius)*3;
            if(depth<0) continue;
            float lip=.14f+.09f*(1-u*u);
            float tint=.55f+.27f*u+.12f*Sin(angle*3+layer)+.10f*layer;
            if(depth<.072f) return ember ? crease : Blend(middle,rim,.75f);
            if(depth<lip) return Blend(middle,rim,Clamp01(tint));
            if(depth<.32f) return Blend(body,middle,Clamp01(tint));
            float v=Clamp01(tint+.35f-depth*.94f);
            return v<.29f ? Blend(crease,body,v/.29f) : Blend(body,middle,(v-.29f)/.71f);
        }
        return Color.FromArgb((int)(96*Clamp01((1.12f-radius)*4)),tone);

        static float Clamp01(float value)=>Math.Clamp(value,0,1);
    }
}
