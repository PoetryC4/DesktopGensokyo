// One low-priority foreground visit at a time. Ordinary speed, group size,
// window physics and the incident clock are never rewritten for a gathering.
sealed partial class Colony
{
    DayScene? day;
    readonly Random villageRng=new();
    bool faunaOn=true,fairsOn=true,shopsOn=true;
    double inspectDay,afterFauna,afterShop,afterFair;
    int Capacity=>day is FeastDay f?f.Fair.Cast.Length:limit;
    VillageLedger Ledger=>gazette.Village;
    FairSpec? NextFair()=>Ledger.Due(localTime,new Random(DateOnly.FromDateTime(localTime).DayNumber));
    void ScheduleVillage()
    {
        afterFauna=now+villageRng.Next(35,76);
        afterShop=now+villageRng.Next(300,601);
        afterFair=now+(localTime.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday?
            villageRng.Next(120,301):villageRng.Next(480,961));
    }

    abstract class DayScene(Rectangle area,bool sample,bool automatic) : IDisposable
    {
        public readonly Rectangle Area=area;
        public readonly bool Sample=sample,Automatic=automatic;
        public int Phase,Beat;
        public double Age;
        protected readonly TaleWindow field=new();
        readonly List<TaleWindow> layers=[];
        readonly HashSet<Pet> cast=[];
        double nextArrival;
        protected int Frame=>Beat/4;
        protected string Prefix=>Sample?"试映 · ":"";
        internal bool Visible=>this.field.Visible;
        internal bool Includes(Pet p)=>cast.Contains(p);
        protected void Bind(Pet p)=>cast.Add(p);
        protected void Unbind(Pet p){cast.Remove(p);p.F.EndScene();}
        public abstract string Status {get;}
        public abstract bool Run(Colony c,double dt);
        public abstract void Present();
        public abstract void Finish(Colony c);
        // A cast change always plays the exit and arrival drawings. No moving
        // a bystander across the screen to fill a reserved place.
        protected Pet? Seat(Colony c,int id,Point where)
        {
            var guest=c.pets.FirstOrDefault(p=>p.Id==id);
            if(guest==null)
            {
                if(c.pets.Count>=c.Capacity || c.now<nextArrival)return null;
                c.Add(id,[],where);
                nextArrival=c.now+(Sample ? .32 : .66);
                guest=c.pets[^1];Bind(guest);
            }
            if(!Includes(guest) || guest.Leaving || guest.F.State==Pose.Arrive)return null;
            if(!guest.F.OnStage)guest.F.PlayCue(new(where.X,where.Y,guest.B.Direction,Pose.Idle));
            return guest;
        }
        protected bool Advance(double dt,double seconds)
        {
            Age+=dt;
            Beat=Math.Min(31,(int)(Age*32/seconds+1e-7));
            return Age+1e-7>=seconds;
        }
        protected void Next(int phase){Phase=phase;Age=Beat=0;}
        protected TaleWindow Layer(int i)
        {
            while(layers.Count<=i)layers.Add(new());
            return layers[i];
        }
        protected void Backdrop(string page,Point center,Point pin,int frame)
        {
            bool lift=!field.Visible;
            field.Present(page,frame,center,pin);
            if(lift)foreach(var p in cast)if(p.Visible)p.RaiseWithoutActivation();
        }
        public void Hide(){field.Hide();foreach(var w in layers)w.Hide();}
        public void Dispose()
        {
            foreach(var p in cast)if(!p.IsDisposed)p.F.EndScene();
            field.Dispose();foreach(var w in layers)w.Dispose();
        }
    }

    void StopDay(bool completed=false,Pet? keep=null)
    {
        if(day is not { } s)return;
        if(completed)s.Finish(this);
        s.Dispose();day=null;
        if(s is FeastDay)
        {
            // Return only the overflow seats. The remaining visitors get to
            // stay until their own ordinary departures.
            foreach(var p in Active.OrderByDescending(p=>p==keep).Skip(limit).ToArray())p.F.Depart();
            afterFair=now+(completed && !s.Sample?5400:120);
        }
        if(s is PopUp)afterShop=now+villageRng.Next(960,1801);
        if(s is Wildlife)afterFauna=now+villageRng.Next(130,261);
        nextShow=Math.Max(now+12,nextShow);arrival=now+3;
        target=RollCrowd();
    }
    void BeginDay(DayScene s)
    {
        day=s;
        if(s is FeastDay || !s.Automatic)
            foreach(var p in Active)p.F.Depart();
    }
    void LookForDay()
    {
        if(now<inspectDay)return;
        inspectDay=now+1;
        if(!FreeMoment || invited>=0 || promised!=null || demo!=null || wish!=null ||
            pets.Any(p=>!p.Free || p.F.Seated) || gazette.UntilIncident<=0 && incidents)return;
        var a=Screen.PrimaryScreen!.WorkingArea;
        if(fairsOn && now>=afterFair && limit==MaxVisitors && FeastDay.Fits(a))
        {
            if(NextFair() is { } today)
            {
                BeginDay(new FeastDay(today,a,false,true));return;
            }
            afterFair=now+60;
        }
        if(shopsOn && now>=afterShop && limit>=2 && PopUp.Fits(a))
        {
            // Wait for normal vacancies. A stall on the opposite bank leaves
            // everyone else exactly where they were.
            var options=StallBook.All.Where(s=>s.Key!=Ledger.LastShop && pets.All(p=>p.Id!=s.Owner)).ToArray();
            if(options.Length>0 && pets.Count<=limit-1 && (pets.Count<limit-1 || pets.Any(p=>p.Remaining<=12)))
            {
                var shop=options[villageRng.Next(options.Length)];
                foreach(bool right in new[]{true,false})
                {
                    var stand=new PopUp(shop,a,false,true,right,villageRng.Next(2,5));
                    if(pets.All(p=>!stand.Footprint.IntersectsWith(p.Bounds)))
                    {
                        BeginDay(stand);return;
                    }
                    stand.Dispose();
                }
            }
        }
        if(!faunaOn || now<afterFauna || !Wildlife.Fits(a))return;
        var friends=pets.Where(p=>p.Idle && p.ScreenArea==a && p.Remaining>=12).ToArray();
        var species=FaunaBook.Pick(localTime,climate.Reaction,villageRng,friends.Select(p=>p.Id).ToArray(),Ledger.LastAnimal);
        var observer=friends.Where(p=>species.Friends.Contains(p.Id)).FirstOrDefault(p=>Wildlife.FitsBeside(a,p,pets));
        bool rightBank=villageRng.Next(2)==0;
        for(int i=0;i<2;i++)
        {
            var life=new Wildlife(species,a,false,true,observer,rightBank);
            if(observer!=null || pets.All(p=>!life.Patch.IntersectsWith(p.Bounds)))
            {
                BeginDay(life);return;
            }
            life.Dispose();rightBank=!rightBank;
        }
        inspectDay=now+6;
    }
    bool UpdateDay(double dt)
    {
        if(day==null)LookForDay();
        if(day is not { } s)return false;
        if(!s.Sample && climate.Quiet || s.Area!=Screen.PrimaryScreen!.WorkingArea)
        {
            StopDay();return true;
        }
        // A shop may take over a vacant place. Let ordinary visitors finish
        // their visits during opening hours without reserving a new cast.
        if(s.Automatic && s is PopUp)
            foreach(var p in Active.Where(p=>!s.Includes(p)))
                if((p.Remaining-=dt)<=0 && !p.F.Busy && !p.F.Seated)p.F.Depart();
        if(s.Run(this,dt))StopDay(true);
        return true;
    }
}
