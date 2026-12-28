// Each key sets both wrists, the head and the expression. The two existing
// drawing rigs retain their own sleeves, hair, shoulders and colour ramps.
readonly record struct Gesture(int L, int Ly, int R, int Ry, int Lean = 0, int Nod = 0, bool Closed = false, bool Mouth = false, int Wind = 1);

static partial class Gestures
{
    public static bool Uses(Pose p) => p is Pose.Yawn or Pose.Stretch or Pose.Hum or Pose.Shiver or Pose.Fan
        or Pose.Rain or Pose.Snow or Pose.Sun or Pose.Breeze or Pose.Encore or Pose.Winded or Pose.Cheer;

    static readonly Gesture[] yawns = [
        new(11,29,24,29), new(12,29,22,25,0,1), new(12,29,20,21,0,1,true,true,0),
        new(12,29,19,20,0,0,true,true,2), new(13,28,19,21,1,1,true,true), new(13,29,21,22,1,2,true)
    ];
    static readonly Gesture[] stretches = [
        new(11,29,24,29), new(15,26,20,26,0,2,true), new(6,21,29,21,0,1,true,false,0),
        new(5,13,30,13,0,0,true,true,2), new(6,10,31,12,1,0,true,true,1), new(8,27,27,27,-1,1)
    ];
    static readonly Gesture[] melodies = [
        new(11,29,24,29), new(12,28,25,24,-1,1,false,true,0), new(14,26,27,21,-1,0,true,true,0),
        new(16,26,26,25,0,1,true), new(17,26,28,21,1,0,true,true,2), new(16,26,27,23,1,1,false,true,2)
    ];
    static readonly Gesture[] warm = [
        new(12,29,23,29), new(15,26,20,25,0,1), new(17,24,19,23,0,2,true,true),
        new(16,22,19,24,-1,2,true,false,0), new(17,24,20,22,1,2,true,false,2), new(16,24,19,24,0,1,false,true)
    ];
    static readonly Gesture[] fan = [
        new(12,29,24,29), new(13,29,27,28,0,1), new(14,28,28,26,-1,0,true,false,0),
        new(14,28,26,25,0,1,true), new(14,28,24,24,1,0,true,false,2), new(13,29,28,27,1,1)
    ];
    static readonly Gesture[] rain = [
        new(11,29,24,29), new(12,28,25,26,1,0), new(13,28,28,24,2,0,false,false,0),
        new(14,28,29,23,2,1,false,true), new(14,27,28,24,1,1,true,false,2), new(12,28,26,27,0,1)
    ];
    static readonly Gesture[] snow = [
        new(12,29,24,29), new(13,28,26,26,1,1), new(16,27,28,24,1,0,false,false,0),
        new(17,26,29,22,1,0,false,true,2), new(18,25,27,23,2,1,true,true), new(16,26,23,25,1,2)
    ];
    static readonly Gesture[] sun = [
        new(11,29,24,29), new(11,29,28,21,0,1), new(11,28,26,13,-1,0,false,false,2),
        new(10,28,25,11,-1,0,true), new(10,29,27,13,0,1,true,true,0), new(11,29,28,23,1,1,true)
    ];
    static readonly Gesture[] breeze = [
        new(11,29,24,29), new(10,26,27,21,0,1), new(7,21,28,14,1,1,true,false,0),
        new(6,19,27,10,1,2,true,false,0), new(9,23,28,13,0,1,true,false,2), new(11,28,26,24,-1,1)
    ];

    // Three kinds of contact. A throw follows through, a spell expands with
    // both palms and a craft stays close to the chest before being presented.
    static readonly Gesture[] toss = [
        new(11,29,24,29), new(15,26,21,26,0,1), new(17,26,19,25,-1,2,true,false,0),
        new(12,26,26,23,1,1,false,false,0), new(8,25,30,16,2,0,false,true,2),
        new(9,26,29,18,1,0,false,false,2), new(12,28,28,23,1,1), new(15,26,24,25,0,2,true,true,0), new(13,28,25,27,-1,1)
    ];
    static readonly Gesture[] conjure = [
        new(11,29,24,29), new(15,27,20,27,0,1), new(17,24,19,24,0,2,true,false,0),
        new(12,23,23,23,0,1,true), new(7,19,28,19,0,0,false,true,2),
        new(4,16,31,16,0,0,false,true,2), new(5,20,30,20,0,0,false,false,1), new(9,24,26,24,0,1,true,false,0), new(13,27,22,27,0,1)
    ];
    static readonly Gesture[] craft = [
        new(11,29,24,29), new(14,28,21,27,-1,1), new(16,26,21,23,0,2,false,false,0),
        new(16,25,21,28,0,2,true), new(17,27,24,23,1,1,false,false,2),
        new(18,26,27,22,2,0,false,true,2), new(17,25,28,23,2,1), new(15,26,25,24,1,1,true,true,0), new(12,28,23,27,0,1)
    ];
    public static Gesture At(int id, Pose pose, int frame) => (pose switch
    {
        Pose.Winded or Pose.Cheer => RoundKeys(id,pose),
        Pose.Yawn => yawns, Pose.Stretch => stretches, Pose.Hum => melodies, Pose.Shiver => warm, Pose.Fan => fan,
        Pose.Rain => rain, Pose.Snow => snow, Pose.Sun => sun, Pose.Breeze => breeze,
        Pose.Encore when id is 0 or 2 or 4 or 5 or 7 or 9 or 10 or 11 or 15 or 16 or 17 or 21 or 22 or 27 or 30 or 32 or 35 or 38 or 41 or 42 or 44 or 47 or 50 or 52 or 56 or 58 or 59
            or 62 or 63 or 64 or 65 or 67 or 68 or 70 or 72 or 78 or 80 or 85 or 87 or 88 or 89 => conjure,
        Pose.Encore when id is 1 or 3 or 12 or 14 or 18 or 19 or 23 or 26 or 31 or 33 or 36 or 37 or 43 or 45 or 49 or 51 or 53 or 55 or 60
            or 66 or 69 or 75 or 77 or 81 or 82 or 83 or 86 => toss,
        Pose.Encore => craft,
        _ => throw new ArgumentOutOfRangeException(nameof(pose))
    })[frame];

    public static Bitmap Paint(int id, Pose p, int f, int accent)
    {
        var key = At(id, p, f);
        var b = id < 2 ? PixelArt.Perform(id == 1, p, key) : CastArt.Perform(id, p, key);
        if (p == Pose.Encore) return b; // props have a separate anchored track
        void Dot(int x, int y, int c)
        {
            if ((uint)x >= 36 || (uint)y >= 44) return;
            Color ink = Color.FromArgb(unchecked((int)0xff000000) | c);
            for (int i=0;i<2;i++) for (int j=0;j<2;j++) b.SetPixel(2*x+i,2*y+j,ink);
        }
        const int White = 0xfffbee, Ice = 0xa3eaff, Night = 0x42385a, Yellow = 0xffdf74;
        void Spark(int x, int y, int color)
        {
            Dot(x-1,y,color); Dot(x+1,y,color); Dot(x,y-1,color); Dot(x,y+1,color); Dot(x,y,White);
        }
        void Curl(int x, int y)
        {
            Dot(x,y,White); Dot(x+1,y-1,Ice); Dot(x+1,y-2,White); Dot(x,y-3,Ice);
        }
        switch(p)
        {
            case Pose.Winded:
            case Pose.Cheer:
                RoundDetails(id,p,f,accent,Dot);
                break;
            case Pose.Yawn when f is >= 2 and <= 4:
                Curl(29+f-2, 19-f);
                if(f==4) Dot(25,17,Ice);
                break;
            case Pose.Stretch when f is 3 or 4:
                Spark(3,9-f,Yellow); Spark(32,3+f,accent); break;
            case Pose.Hum when f>0:
                int x=28+f, y=21-3*f;
                for(int j=0;j<4;j++) Dot(x,y+j,White);
                Dot(x+1,y+1,accent); Dot(x+2,y+1,accent);
                Dot(x-1,y+3,accent); Dot(x-1,y+4,White); Dot(x-2,y+4,accent);
                if(f>=3) Spark(5,15-f,accent);
                break;
            case Pose.Shiver when f is >= 2 and <= 4:
                Curl(25+f,25-f);
                for(int j=0;j<5;j++) Dot(4+(j+f)%2,23+j,Ice);
                break;
            case Pose.Fan when f>0:
                int dx = f is 2 or 5 ? 2 : f==4 ? -2 : 1;
                int cx = key.R+dx, cy = key.Ry-5;
                for(int j=0;j<=5;j++) Dot(key.R+j*dx/5,key.Ry-j,0x90523d);
                for(int v=-4;v<=4;v++) for(int u=-4;u<=4;u++)
                {
                    int d = u*u+v*v;
                    if(d>18) continue;
                    Dot(cx+u,cy+v,d>=13 ? Night : d<=2 || v==2 && u%2==0 ? accent : v<1 ? White : 0xe3e2f9);
                }
                if(f==4) Curl(32,18);
                break;
            case Pose.Rain:
                for(int j=0;j<6;j++)
                {
                    int a=(j%2==0 ? 3 : 33) + j%3 - f/2, t=(j*13+f*7)%42;
                    Dot(a,t,0x6297d8); Dot(a,t+1,Ice); Dot(a-1,t+2,White);
                }
                if(f==3) { Dot(27,20,White); Dot(31,19,Ice); Dot(30,21,White); }
                for(int u=-f%3;u<=f%3;u++) Dot(5+u,41,Ice);
                break;
            case Pose.Snow:
                for(int j=0;j<5;j++)
                {
                    int a=(j%2==0 ? 2 : 31)+(j+f)%3, t=(j*17+f*7)%42;
                    if(j%2==0) Spark(a,t,Ice); else Dot(a,t,White);
                }
                if(f<=4) Spark(f<3 ? 31-f : key.R, f<3 ? 3+6*f : key.Ry-2, Ice);
                else Dot(23,23,Ice);
                break;
            case Pose.Sun:
                if(f<5) Spark(31-f,4+f,Yellow);
                if(f>1) Spark(3,26-f,Yellow);
                break;
            case Pose.Breeze:
                for(int j=0;j<3;j++)
                {
                    int a=34-f*6-j%2, t=j==0?4+f:j==1?30+f:41-f;
                    Dot(a-1,t,0x458f68); Dot(a,t,0x8fcf53); Dot(a+1,t-1,0xffcf69); Dot(a,t+1,0x4d9265);
                    for(int u=3;u<6;u++) Dot(a+u,t-1,0xb2ecd9);
                }
                break;
        }
        return b;
    }
}
