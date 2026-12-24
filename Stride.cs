// The supporting shoe slides backwards by two logical cells per beat.
// During the return only the airborne foot and its corresponding knee lift.
// The earlier rigs still get their three keys for accessories and fabric.
readonly record struct Stride(int Key, int Step, int NearLift, int FarLift, int Dip, int Swing)
{
    static readonly Stride[] cycle = [
        new(0,-4,0,0,1,-4), new(0,-3,1,0,1,-3), new(1,0,3,0,0,-1), new(2,3,2,0,0,2),
        new(2,4,0,0,1,4), new(2,3,0,1,1,3), new(1,0,0,3,0,1), new(0,-3,0,2,0,-2)
    ];
    public static Stride At(int frame) => cycle[frame];
}
