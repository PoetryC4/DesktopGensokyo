// A gathering biases only ordinary vacant arrivals. Guests keep their own
// lifetime, motion, weather reactions and the right to leave before curtain.
sealed partial class Colony
{
    Chase? gathering;
    double gatherUntil, nextGather;
    string? lastGathering;

    internal static Chase[] GatherOptions(int[] present,int previous,int capacity,string? recent)
    {
        int open=capacity-present.Length;
        if(open<=0 || present.Length==0)return [];
        return Crossroads.Bill.Where(show=>{
            if(show.Ids.Length<3 || show.Key==recent || show.Ids.Contains(previous))return false;
            int missing=show.Ids.Count(i=>!present.Contains(i));
            return missing>0 && missing<=open && missing<show.Ids.Length;
        }).ToArray();
    }

    internal static Point? GatherSpot(Rectangle area,Point[] cast,Point[] others,Random random)
    {
        if(cast.Length==0)return null;
        // Both rows can meet in the 300px circle, even at a corner. The
        // original visitors are not moved to fit the lattice.
        var origin=cast[0];
        var options=from col in Enumerable.Range(-2,5)
                    from row in Enumerable.Range(-2,5)
                    let p=new Point(origin.X+94*col,origin.Y+102*row)
                    let margin=Arrivals.Margin(area,p)
                    where margin>=8 &&
                        cast.All(q=>double.Hypot(q.X-p.X,q.Y-p.Y)<=300) &&
                        cast.Concat(others).All(q=>Math.Abs(q.X-p.X)>=84 || Math.Abs(q.Y-p.Y)>=96)
                    orderby margin>Arrivals.Band(area), cast.Max(q=>double.Hypot(q.X-p.X,q.Y-p.Y)),random.Next()
                    select (Point?)p;
        return options.FirstOrDefault();
    }

    int GatherNext(out Point? spot)
    {
        spot=null;
        int capacity=Math.Min(target,limit);
        if(capacity<3 || pets.Count==0 || climate.Quiet || !stories.CanGather(now) ||
           Site!=null || pets.Any(p=>!p.Free || p.ScreenArea!=Screen.PrimaryScreen!.WorkingArea))
        {
            gathering=null;
            return -1;
        }
        var present=pets.Select(p=>p.Id).ToArray();
        if(gathering!=null && (now>gatherUntil || gathering.Ids.Contains(previous) ||
            !gathering.Ids.Any(present.Contains)))gathering=null;
        if(gathering==null)
        {
            if(now<nextGather || rng.Next(4)!=0)return -1;
            var options=GatherOptions(present,previous,capacity,lastGathering)
                .Where(s=>pets.Where(p=>s.Ids.Contains(p.Id)).All(p=>p.Remaining>22)).ToArray();
            if(options.Length==0)return -1;
            gathering=options[rng.Next(options.Length)];
            lastGathering=gathering.Key;
            gatherUntil=now+24;
            nextGather=now+210;
        }
        var ids=gathering.Ids;
        var missing=ids.Except(present).ToArray();
        if(missing.Length>0 && missing.Length<=capacity-pets.Count)
        {
            var members=pets.Where(p=>ids.Contains(p.Id)).ToArray();
            spot=GatherSpot(Screen.PrimaryScreen!.WorkingArea,members.Select(Feet).ToArray(),
                pets.Except(members).Select(Feet).ToArray(),rng);
            if(spot.HasValue)
            {
                if(missing.Length==1)gathering=null;
                return missing[rng.Next(missing.Length)];
            }
        }
        gathering=null;
        return -1;
    }
}
