// The stage origin is the midpoint of the two seats at foot height.
// A speaks first, regardless of who sits down first or where she is sitting.
internal sealed class ChatScore(bool hostIsA,int gap=168,int height=0)
{
    public const int Spacing=72, Approach=16, Talk=72, ArtCount=Talk/2;
    public readonly record struct Actor(Pose Pose,int Cel,int X,int Y,int Face)
    {
        public object Preview() => new { key=Pose.ToString(),frame=Cel,x=X,face=Face };
    }
    public readonly record struct Moment(Actor A,Actor B,int Prop,int Line)
    {
        public object Preview() => new { a=A.Preview(),b=B.Preview(),art=Prop,line=Line };
    }
    public int HostSide => hostIsA ? -1 : 1;
    // Four physical pixels per beat match the stride length of the walking cels.
    readonly int walk=Math.Max(height==0?4:14,(int)Math.Ceiling(Math.Abs(gap-Spacing)/4d));
    public int Start => Approach+walk+10;
    public int Length => Start+Talk+18;
    static int Seat(int beat) => Animations.Info(Pose.Sit).Beats[beat]-'0';
    static int Speech(int beat) => beat switch
    {
        >=0 and <21 => 0, >=23 and <45 => 1, >=47 and <69 => 2, _ => -1
    };

    // Short open-mouth holds are separated by the same hand pose. The
    // listener looks up, nods, then smiles a little after the punch line.
    static int Converse(int t,bool first,string motif)
    {
        bool speaking = (t<22 || t>=46)==first;
        int u=t<22?t:t<46?t-22:t-46;
        if(t>=64)
        {
            bool gentle=motif is "fire" or "firefly" or "book" or "tea";
            return (t+(first?2:0)) switch { <68=>gentle?8:12, <71=>5, _=>4 };
        }
        if(speaking) return u switch
        {
            <2=>10, <5=>11, <7=>10, <10=>11, <13=>10, <16=>11, <19=>10, _=>5
        };
        if(t>=53 && t<=62)return motif is "fire" or "medicine" or "book"?13:12;
        return u switch { <4=>4, <9=>13, <11=>6, <15=>5, <19=>7, _=>4 };
    }
    public Moment At(int beat,string motif)
    {
        int turn=beat-Start;
        Actor Cast(bool first)
        {
            int side=first?-1:1;
            int x=side*(Spacing/2),face=-side;
            bool host=first==hostIsA;
            Actor Rest(int cel)=>new(Pose.Sit,cel,x,0,face);
            if(turn>=Talk)
            {
                int rise=turn-Talk-(host?6:0);
                return rise<0 ? Rest(rise< -3?5:4) : Rest(Seat(70+Math.Min(9,rise)));
            }
            if(turn>=0)return Rest(Converse(turn,first,motif));
            if(host)
                return Rest(beat<8?Seat(beat):beat switch { <12=>4,<17=>7,<22=>5,<24=>6,_=>beat%17<6?5:4 });
            if(turn>=-10)return Rest(Seat(turn+10));
            int step=beat-Approach;
            int from=side*(gap-Spacing/2);
            if(step<0)
            {
                if(beat<5)return new(Pose.Stand,0,from,height,face);
                return new(Pose.Wave,Animations.Info(Pose.Wave).Beats[beat-5]-'0',from,height,face);
            }
            int here=from+(int)Math.Round((x-from)*step/(double)walk);
            // A friend slightly above or below the ledge alights first.
            if(height!=0 && step<10)
            {
                double k=Math.Min(1,step/8d);
                int y=(int)Math.Round(height*(1-k));
                if(step<8)return new(Pose.Approach,step%3,here,y,face);
                return new(Pose.Land,step-8,here,0,face);
            }
            return new(gap==Spacing?Pose.Stand:Pose.Walk,gap==Spacing?0:step%8,here,0,face);
        }
        return new(Cast(true),Cast(false),turn>=0 && turn<Talk?turn/2:-1,Speech(turn));
    }

    internal static IEnumerable<object> Preview()
    {
        var library=new Dictionary<string,string[]>();
        foreach(var t in Teatime.All)
        {
            if(!library.TryGetValue(t.Motif,out var art))
            {
                art=Enumerable.Range(0,ArtCount).Select(i=>{
                    using var cel=StageArt.ChatProp(t.Motif,i);
                    using var stream=new MemoryStream();
                    cel.Save(stream,System.Drawing.Imaging.ImageFormat.Png);
                    return "data:image/png;base64,"+Convert.ToBase64String(stream.ToArray());
                }).ToArray();
                library.Add(t.Motif,art);
            }
            object Track(int host)
            {
                var score=new ChatScore(host==t.A);
                return new { Host=host,score.Length,Frames=Enumerable.Range(0,score.Length)
                    .Select(i=>score.At(i,t.Motif).Preview()) };
            }
            yield return new { t.A,t.B,t.Title,t.Motif,t.First,t.Reply,t.End,t.Chance,Art=art,Tracks=new[]{Track(t.A),Track(t.B)} };
        }
    }
}
