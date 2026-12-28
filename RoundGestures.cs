// Only used at the end of a spell. Both rigs bake the same contact points
// with their own hair, sleeves, wings and faces. Keys 2..4 form a short loop.
static partial class Gestures
{
    enum Finish { Pant, Wipe, Droop, Breathe, Hooray, Fist, Clap, Salute }

    static Finish FinishFor(int id, Pose pose) => pose == Pose.Winded ? id switch
    {
        // Meiling and Youmu brace their hands on their knees. Reimu wipes
        // her brow. Patchouli and the quieter guests catch their breath.
        1 or 5 or 12 or 18 or 22 or 27 or 30 or 33 or 40 or 41 or 45 or 49 or 51 or 52
            or 56 or 57 or 65 or 69 or 75 or 79 or 80 or 82 or 83 or 87 => Finish.Pant,
        0 or 4 or 8 or 17 or 20 or 23 or 25 or 28 or 34 or 37 or 39 or 42 or 47 or 54
            or 55 or 58 or 61 or 62 or 68 or 76 or 78 or 81 or 84 or 89 => Finish.Wipe,
        2 or 10 or 14 or 16 or 19 or 21 or 24 or 26 or 29 or 31 or 43 or 46 or 48 or 53
            or 60 or 63 or 66 or 72 or 74 or 77 or 85 => Finish.Droop,
        _ => Finish.Breathe
    } : id switch
    {
        2 or 4 or 10 or 12 or 14 or 16 or 17 or 22 or 23 or 26 or 31 or 41 or 43 or 46
            or 51 or 52 or 53 or 55 or 62 or 65 or 66 or 69 or 77 or 79 or 87 => Finish.Hooray,
        1 or 5 or 18 or 27 or 30 or 33 or 34 or 39 or 40 or 45 or 47 or 49 or 56 or 57
            or 60 or 61 or 68 or 75 or 78 or 80 or 81 or 83 or 89 => Finish.Fist,
        8 or 9 or 15 or 20 or 21 or 25 or 28 or 32 or 35 or 42 or 44 or 48 or 54 or 58
            or 67 or 70 or 71 or 72 or 74 or 82 or 86 or 88 => Finish.Salute,
        _ => Finish.Clap
    };

    static readonly Gesture[][] finishKeys =
    [
        // Pant: bend forward, two short breaths, straighten up.
        [
            new(11,28,25,28), new(13,29,23,29,1,1),
            new(14,31,22,31,1,2,true,false,0), new(14,32,22,32,2,3,true,true,2),
            new(14,30,22,30,1,2,true,false,1), new(13,30,23,30,1,1,true), new(12,29,24,29)
        ],
        // Wipe: lift one cuff to the temple and brush away a bead of sweat.
        [
            new(11,28,25,27), new(12,29,27,22,-1,1),
            new(12,30,26,17,-1,2,true,false,0), new(13,30,24,14,-2,2,true,false,2),
            new(12,29,27,15,-1,1,true,false,1), new(12,29,28,21,0,1,true), new(12,29,25,28)
        ],
        // Droop: the head and both wrists sag together.
        [
            new(10,27,26,27), new(11,29,25,29,0,1),
            new(12,31,24,31,-1,2,true,false,0), new(13,32,23,32,-2,3,true,true,1),
            new(12,31,24,31,-1,2,true,false,2), new(11,30,25,30,0,1,true), new(12,29,24,29)
        ],
        // Breathe: a hand held to the chest and a slower exhalation.
        [
            new(11,29,25,28), new(12,29,22,26,1,1),
            new(12,29,19,24,1,1,true,false,0), new(13,30,18,25,1,2,true,true,1),
            new(12,29,19,23,0,1,true,false,2), new(12,29,20,25,0,1,true), new(12,29,24,28)
        ],
        // Hooray: crouch, spring up and spread both arms.
        [
            new(11,28,25,28), new(15,26,21,26,0,2,true),
            new(6,19,30,19,0,1,false,false,0), new(6,13,30,13,0,0,true,true,2),
            new(7,12,29,15,1,0,true,true,1), new(8,23,28,23,0,2,true), new(11,29,25,29)
        ],
        // Fist: a quick double pump, other hand on hip.
        [
            new(11,28,25,28), new(14,27,23,25,-1,2,true),
            new(14,27,28,19,-1,1,false,false,0), new(14,26,28,13,-1,0,true,true,2),
            new(13,27,29,15,0,0,true,false,1), new(13,27,25,21,1,1), new(11,29,24,29)
        ],
        // Clap: the palms meet just below the chin.
        [
            new(12,29,24,29), new(13,26,23,26,0,1),
            new(12,23,24,23,0,0,false,false,0), new(17,23,19,23,0,1,true,false,1),
            new(15,24,21,24,1,0,true,false,2), new(16,26,20,26,0,1,true), new(12,29,24,28)
        ],
        // Salute: a restrained bow followed by a flick of the wrist.
        [
            new(12,29,24,28), new(13,28,20,25,0,2,true),
            new(14,27,24,21,-1,1,true,false,0), new(14,27,28,16,-1,0,false,false,1),
            new(14,27,30,18,0,0,false,false,2), new(13,28,26,23,1,1,true), new(11,29,24,29)
        ]
    ];

    static Gesture[] RoundKeys(int id,Pose pose) => finishKeys[(int)FinishFor(id,pose)];

    // Integer screen offsets only. Both end poses share the original anchor.
    internal static int RoundLift(int id,Pose pose,int frame)
    {
        if (pose is not (Pose.Winded or Pose.Cheer)) return 0;
        return (FinishFor(id,pose),frame) switch
        {
            (_,0 or 6) => 0,
            (Finish.Hooray,3) => -10, (Finish.Hooray,4) => -6,
            (Finish.Fist,3) => -6, (Finish.Fist,4) => -4,
            (_,1 or 5) => 2,
            (Finish.Droop,3) => 6, (Finish.Pant or Finish.Breathe or Finish.Wipe,3) => 4,
            (Finish.Droop or Finish.Pant or Finish.Breathe or Finish.Wipe,_) => 2,
            _ => 0
        };
    }

    static void RoundDetails(int id,Pose pose,int f,int accent,Action<int,int,int> dot)
    {
        if(f is 0 or 6) return;
        const int white=0xfffbee, blue=0x4783c1, ice=0xa3ebff, gold=0xffce57;
        Finish style=FinishFor(id,pose);
        if(pose==Pose.Winded)
        {
            // A blue rim keeps the droplet legible on a white window.
            int x=style==Finish.Wipe ? 5 : 30;
            int y=9+2*f;
            dot(x,y,blue); dot(x,y+1,ice);
            if(f<5)
            {
                dot(x-1,y+2,blue); dot(x,y+2,white); dot(x+1,y+2,blue);
                dot(x-1,y+3,blue); dot(x,y+3,ice); dot(x+1,y+3,blue); dot(x,y+4,blue);
            }
            if(f<2) return;
            // The puff keeps moving away from the cheek between breaths.
            x=style==Finish.Wipe ? 25+f : 10-f;
            int side=style==Finish.Wipe ? 1 : -1;
            y=25-f;
            dot(x,y,white); dot(x+side,y,ice);
            if(f is 3 or 4)
            {
                dot(x+2*side,y-1,white); dot(x+2*side,y-2,ice);
                dot(x+3*side,y-3,white); dot(x+4*side,y-3,ice);
            }
            return;
        }
        if(f<2) return;
        void Glint(int x,int y,int colour)
        {
            dot(x,y,white);
            if(f==5) return;
            dot(x-1,y,colour); dot(x+1,y,colour); dot(x,y-1,colour); dot(x,y+1,colour);
            if(f==3) { dot(x,y-2,white); dot(x,y+2,white); }
        }
        Glint(29+f,18-f*3,gold);
        if(style is Finish.Hooray or Finish.Clap)
            Glint(7-f,style==Finish.Clap ? 23-f : 15-2*f,accent);
        if(f is 3 or 4)
        {
            // Small flecks of each visitor's own accent colour.
            dot(27,12-f,accent); dot(28,11-f,white);
            dot(5+f,10-f,accent); dot(4+f,9-f,gold);
        }
    }
}
