using System.Numerics;
using static System.MathF;

internal static partial class WaveArt
{
    // Presentation only. Read the poses of this beat's living actors rather
    // than creating beams, marks, or another copy of their movement paths.
    static void DrawCleaThreads(Graphics g,PlayField f)
    {
        if(f.Mobs.Count<2 || f.Mobs[0] is not {Kind:MobKind.Clea,Night:{} pose} clea)return;
        Vector2 Socket(WaveMob mob,NightPose frame,(int X,int Y) joint)
        {
            float unit=f.NightUnit(mob.Kind,frame);
            return new Vector2(Round(mob.Pos.X),Round(mob.Pos.Y))+
                new Vector2(frame.Left?-joint.X:joint.X,joint.Y)*unit;
        }
        using var ink=new WorldInk(g,f);
        foreach(var mob in f.Mobs)
        {
            if(mob.Kind!=MobKind.Nevron || mob.Night is not {} puppet)continue;
            bool runner=puppet.Pose>=6;
            for(int side=-1;side<=1;side+=2)
            {
                // Each hand drives half of the charge. Keeping the assignment
                // stable stops a thread jumping hands as the runner crosses.
                if(runner && (mob.Key%2==0?-1:1)!=side)continue;
                var hand=Socket(clea,pose,CleaHand(pose.Pose,side));
                (int X,int Y) joint=puppet.Pose switch
                {
                    0 or 1=>side<0?(4,-26):(23,-13),  // rider and mount
                    2 or 3=>(side*26,puppet.Pose==2?-10:5), // shield inlays
                    4 or 5=>(side*25,puppet.Pose==4?-24:-4), // casting hands
                    _=>(10,-18)
                };
                ink.GoldThread(g,hand,Socket(mob,puppet,joint),mob.Key,side,runner);
            }
        }
    }

    sealed partial class WorldInk
    {
        // The two strands follow the same knots but have different slack.
        // A pulse runs from the fingertips to the Nevron along the warp.
        public void GoldThread(Graphics canvas,Vector2 hand,Vector2 joint,int key,int side,bool runner)
        {
            float length=Vector2.Distance(hand,joint);
            if(length<6*s)return;
            float phase=t*.23f+key*2.17f+side;
            float slack=Min(length*.56f,(runner?74:145)*s);
            var bow=new Vector2(side*(.8f+.24f*Cos(phase)),-.84f+.45f*Sin(phase));
            var a=Vector2.Lerp(hand,joint,runner?.23f:.06f)+bow*slack;
            var b=Vector2.Lerp(hand,joint,.71f)+new Vector2(-bow.X*.6f,.95f+.35f*Cos(phase))*slack;
            void Strand(Vector2 p,Vector2 q,float width,int color,float opacity)
            {
                pen.Width=Max(1,Round(width*s));
                pen.Color=Tone(color,opacity);
                canvas.DrawBezier(pen,hand.X,hand.Y,p.X,p.Y,q.X,q.Y,joint.X,joint.Y);
            }
            Strand(a,b,runner?4:7,0xff7e14,runner?30:40);
            Strand(a,b,runner?2:3,0xff9b1c,runner?120:170);
            Strand(a,b,1,0xfff3b2,runner?208:250);
            if(!runner)
            {
                // A loose loop pays out at the fingers. The finer return
                // strand rejoins the bright filament at the puppet's joint.
                var curl=new Vector2(side*.54f,-.20f+.28f*Cos(phase))*slack;
                var lift=new Vector2(-curl.Y,curl.X)*(.36f+.13f*Sin(phase));
                var loop=hand+curl;
                void Silk(Vector2 p,Vector2 q,Vector2 r,Vector2 end)=>
                    canvas.DrawBezier(pen,p.X,p.Y,q.X,q.Y,r.X,r.Y,end.X,end.Y);
                pen.Width=Max(1,Round(s*.65f));
                pen.Color=Tone(0xffdb83,200);
                Silk(hand,hand+lift*2,loop-lift*2,loop);
                Silk(loop,loop+lift*2,loop+curl-lift*2,loop+curl*.25f);
                Silk(loop+curl*.25f,loop-lift*2,b-bow*slack*.57f,joint);
            }
            float u=((t*2+key*5+side+43)%43)/43f,v=1-u;
            var spark=hand*(v*v*v)+a*(3*v*v*u)+b*(3*v*u*u)+joint*(u*u*u);
            Spot(spark,7*s,7*s,0xffab22,58);
            Starlet(spark,(runner?5:9)*s,0xffbc32,245);
        }
    }
}
