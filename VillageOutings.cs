sealed partial class Colony
{
    sealed class FeastDay(FairSpec fair,Rectangle area,bool demo,bool automatic) : DayScene(area,demo,automatic)
    {
        internal readonly FairSpec Fair=fair;
        readonly Point center=Snap(new(area.Left+area.Width/2,area.Bottom-14));
        readonly Pet?[] seats=new Pet?[fair.Cast.Length];
        bool full;
        public static bool Fits(Rectangle a)=>a.Width>=656 && a.Height>=288;
        public override string Status=>Prefix+Fair.Name+" · "+(full?$"{Phase+1}/4　{Fair.Lines[Phase]}":
            $"入席 {seats.Count(p=>p!=null)}/{Fair.Cast.Length}");
        public override bool Run(Colony c,double dt)
        {
            if(!full)
            {
                for(int i=0;i<seats.Length;i++)
                    seats[i]??=Seat(c,Fair.Cast[i],VillageScore.Seat(center,i));
                if(seats.Any(p=>p==null))return false;
                full=true;
            }
            bool last=Advance(dt,Sample?3.2:Phase is 1 or 2?12:7);
            for(int i=0;i<seats.Length;i++)
                seats[i]!.F.PlayCue(VillageScore.Guest(Fair,center,i,Phase,Beat));
            if(!last)return false;
            if(Phase==3)return true;
            Next(Phase+1);return false;
        }
        public override void Present()
        {
            Backdrop(VillageCels.Fair(Fair.Key,Phase),new(center.X,center.Y-68),new(180,184),Frame);
            if(Fair.Key!="shrine")return;
            for(int i=0;i<seats.Length;i++)
            {
                if(VillageScore.Toast(VillageScore.Seat(center,i),i,Phase,Beat) is Point pt)
                    Layer(i).Present(VillageCels.Cups,(Beat+i)%8,pt,new(16,16));
                else if(Phase>=2)Layer(i).Hide();
            }
        }
        public override void Finish(Colony c)
        {
            if(!Sample)c.Ledger.Attend(Fair,c.localTime);
            c.gazette.Record(new(c.localTime,Sample?"试映":"岁时",Fair.Name,
                Fair.Lines[1]+Fair.Lines[3],Fair.Cast,VillageCels.Fair(Fair.Key,2)));
        }
    }

    sealed class Wildlife : DayScene
    {
        public readonly FaunaSpec Species;
        readonly Point foot;
        readonly bool left;
        Pet? friend;
        bool started;
        readonly int watchId;
        public static bool Fits(Rectangle a)=>a.Width>=464 && a.Height>=208;
        static Rectangle Space(Point pt,bool left)=>new(pt.X+(left?-48:-208),pt.Y-134,256,144);
        public Rectangle Patch=>Space(foot,left);
        public static bool FitsBeside(Rectangle a,Pet p,List<Pet> others)
        {
            Point pt=Feet(p);
            var patch=Space(pt,pt.X<a.Left+a.Width/2);
            return a.Contains(patch) && others.All(q=>q==p || !q.Bounds.IntersectsWith(patch));
        }
        public Wildlife(FaunaSpec species,Rectangle a,bool sample,bool auto,Pet? watcher=null,
            bool rightBank=false,int requested=-1):base(a,sample,auto)
        {
            Species=species;friend=watcher;
            watchId=species.Friends.Contains(requested)?requested:species.Friends[0];
            foot=watcher!=null?Snap(Feet(watcher)):auto?
                Snap(new(rightBank?a.Right-226:a.Left+226,a.Bottom-16)):Snap(new(a.Left+a.Width/2+42,a.Top+a.Height*2/3));
            left=foot.X<a.Left+a.Width/2;
            if(watcher!=null)Bind(watcher);
        }
        public override string Status=>Prefix+Species.Name+" · "+Species.Lines[Phase]+
            (friend==null?"":"　"+People(friend.Id)+"在旁边。");
        public override bool Run(Colony c,double dt)
        {
            if(!Automatic && friend==null)
            {
                friend=Seat(c,watchId,foot);
                if(friend==null)return false;
            }
            started=true;
            bool done=Advance(dt,Sample?3.2:2.8);
            friend?.F.PlayCue(VillageScore.Observer(Species,foot,Phase,Beat,left));
            if(!done)return false;
            if(Phase==3)return true;
            Next(Phase+1);return false;
        }
        public override void Present()
        {
            if(!started)return;
            var at=VillageScore.Animal(Species.Key,foot,Phase,Beat,left);
            field.Present(VillageCels.Wildlife(Species.Key,Phase),Beat%8,at,new(48,70),flip:left);
        }
        public override void Finish(Colony c)
        {
            if(!Sample)
            {
                c.Ledger.LastAnimal=Species.Key;
                c.Ledger.Seen[Species.Key]=c.Ledger.Seen.GetValueOrDefault(Species.Key)+1;
            }
            if(friend!=null)c.gazette.Record(new(c.localTime,Sample?"试映":"物候",People(friend.Id)+"遇见"+Species.Name,
                Species.Lines[1]+Species.Lines[2],[friend.Id],VillageCels.Wildlife(Species.Key,2)));
            else c.gazette.Checkpoint();
        }
    }
}
