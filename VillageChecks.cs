sealed partial class Colony
{
    internal static int TestVillage()
    {
        var log=new List<string>();
        var world=new Colony();
        try
        {
            world.CheckVillage((ok,name)=>{
                if(!ok)throw new InvalidOperationException(name);
                log.Add("PASS "+name);
            });
            return 0;
        }
        catch(Exception ex){log.Add(ex.ToString());return 1;}
        finally {world.ExitThread();File.WriteAllLines("village-checks.log",log);}
    }
    internal void CheckVillage(Action<bool,string> check)
    {
        DisableVillage();
        Execute("mode normal");Execute("memory off");Execute("ledge off");Execute("trace off");Execute("incident off");
        Execute("site off");Execute("wonder off");Execute("news clear");
        var date=new DateTime(2026,12,20,12,0,0);
        void Run(int n)
        {
            for(int i=0;i<n;i++)
            {
                Advance(.1,date);date=date.AddSeconds(.1);
                if(pets.Select(p=>p.Id).Distinct().Count()!=pets.Count || Active.Count()>Capacity)
                    throw new Exception("cast error "+Execute("status"));
            }
        }
        void Until(Func<bool> done,int n=360)
        {
            while(!done() && n-->0)Run(1);
            if(!done())throw new Exception("stalled "+Execute("status"));
        }
        Run(1);
        var rng=new Random(2026);
        check(FairBook.All.Length==14 && FairBook.All[0].Cast.Length==10 &&
            FairBook.All.All(f=>f.Cast.Length is >=8 and <=10 && f.Cast.Distinct().Count()==f.Cast.Length &&
                f.Lines.Length==4 && f.Actions.Length==4),"14 gatherings with distinct guests");
        check(FairBook.All.SelectMany(f=>f.Cast).Distinct().Order().SequenceEqual(Roster.Ids) &&
            StallBook.All.SelectMany(s=>s.Fans).Distinct().Order().SequenceEqual(Roster.Ids) &&
            FaunaBook.All.SelectMany(s=>s.Friends).Distinct().Order().SequenceEqual(Roster.Ids),"90 participants in each programme");
        check(StallBook.All.All(s=>!s.Fans.Contains(s.Owner) && s.Price is >0 and <=50),"no self purchase");
        foreach(var page in VillageCels.Pages())
        {
            for(int i=0;i<8;i++)
            {
                string path=Path.Combine(AppContext.BaseDirectory,TaleCels.Relative(page.Key,i));
                using var img=new Bitmap(path);
                if(img.Size!=page.Size || img.GetPixel(0,0).A!=0)throw new Exception("bad page "+path);
            }
            check(TaleCels.Valid(page.Key),"village cels "+page.Key);
        }
        foreach(var d in Enumerable.Range(0,365).Select(i=>new DateTime(2027,1,1).AddDays(i)))
        {
            bool weekend=d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            var plan=Ledger.Due(d,rng)!;
            if((plan.Key=="shrine")!=weekend)throw new Exception("weekend "+d);
            string? last=null;
            foreach(var weather in new[]{Pose.Snow,Pose.Rain,Pose.Breeze,Pose.Sun})
            {
                var s=FaunaBook.Pick(d.AddHours(rng.Next(7,23)),weather,rng,plan.Cast,last);
                if(last==s.Key || (weather==Pose.Snow && s.Key is "butterfly" or "frog" or "snail"))throw new Exception("habitat");
                last=s.Key;
            }
        }
        check(FairBook.Pick(new(2027,1,1),rng,false)?.Key=="hatsu" && FairBook.Pick(new(2027,7,7),rng,false)?.Key=="tanabata"
            && FairBook.Pick(new(2027,10,31),rng,false)?.Key=="mask" && FairBook.Pick(new(2027,12,31),rng,false)?.Key=="bell",
            "weekend, annual calendar and season gates");
        foreach(var f in FairBook.All)
        {
            Execute("fair demo "+f.Key);
            Until(()=>day is FeastDay {Phase:2,Beat:>=14});
            check(Capacity==f.Cast.Length && limit==6 && pets.Count==Capacity && pets.All(p=>p.F.OnStage) &&
                pets.All(p=>p.ScreenArea.Contains(p.Bounds) && pets.All(q=>q==p || !p.Bounds.IntersectsWith(q.Bounds))),
                "separate seats "+f.Key);
            Execute("hide");check(!day!.Visible,"hide "+f.Key);Execute("show");
            Until(()=>day==null);
            check(gazette.Issues[0].Cast.SequenceEqual(f.Cast) && Ledger.Weekend==null && Ledger.Occasion==null &&
                Capacity==6 && Active.Count()==6 && !pets.Any(p=>p.F.OnStage),"return seats "+f.Key);
        }
        foreach(var s in StallBook.All)
        {
            Execute("shop demo "+s.Key);
            Until(()=>day is PopUp {Phase:2,Beat:>=12});
            check(pets.Count==2 && pets.All(p=>p.F.OnStage) && day!.Visible,"serving "+s.Key);
            Until(()=>day==null);
            check(Ledger.Shops.Count==0 && gazette.Issues[0].Category=="试映","shop rehearsal "+s.Key);
        }
        foreach(var s in FaunaBook.All)
        {
            Execute("fauna demo "+s.Key);
            Until(()=>day is Wildlife {Phase:2,Beat:>=5});
            check(day!.Visible && pets.Single().Id==s.Friends[0],"wildlife "+s.Key);
            Until(()=>day==null);
            check(Ledger.Seen.Count==0 && gazette.Issues[0].Item==VillageCels.Wildlife(s.Key,2),"observation rehearsal "+s.Key);
        }
        Execute("mode quiet");Execute("fair demo shrine");Until(()=>day is {Phase:1});
        var late=pets[^1];PickUp(late);Run(17);
        check(day==null && pets.Count==3 && limit==3 && pets.Contains(late) && Ledger.Weekend==null,
            "drag final guest restores quiet cap and retains dragged actor");
        Execute("limit 1");Run(18);
        Execute("fair demo shrine");Until(()=>day is {Phase:1});
        Execute("sit 射命丸文");Run(17);
        check(pets.Count==1 && pets[0].Id==33 && pets[0].F.Seated,"named sitter keeps a temporary seat on closure");
        Execute("fair demo shrine");Until(()=>day is {Phase:1});
        Execute("pose Idle");Run(17);
        check(preview==Pose.Idle && pets.Count==1 && !pets[0].Leaving,"exit windows retire during pose preview");
        Execute("pose auto");
        check(Execute("shop start dango").Contains("两席"),"one seat cannot run a stall");
        Execute("fauna demo 灵梦");Until(()=>day is Wildlife {Phase:2});
        check(pets.Single().Id==0,"named wildlife observer");
        Execute("fauna start cat");Until(()=>day==null);
        check(Ledger.Seen["cat"]==1 && Execute("fauna book").Contains("1/18"),"record observations");
        Execute("limit 2");Run(15);
        Execute("shop start dango");
        check(Execute("shop guest 灵梦").Contains("预留") || Execute("shop status").Contains("灵梦"),"reserve for Reimu");
        Until(()=>day is PopUp {Phase:2,Beat:>=5});
        PickUp(pets.Single(p=>p.Id==0));
        check(day==null && Ledger.Shops.Count==0,"cancel before handover");
        for(int visit=1;visit<=3;visit++)
        {
            Execute("shop start dango");Execute("shop guest 灵梦");
            var s=(PopUp)day!;
            int start=s.Left;
            Execute("shop restock");Execute("shop restock");
            check(s.Left==start+2,"restock once "+visit);
            Until(()=>s.Phase==2 && s.Beat>=14);
            check(s.CoinsVisible==(visit<3) && s.Status.Contains("免单")==(visit==3) &&
                (Ledger.Shops.GetValueOrDefault("dango")?.Units??0)==visit-1,"quote and coin before sale "+visit);
            Until(()=>s.Sold==1);
            check(s.Income==(visit==3?0:s.Shop.Price) && Ledger.Shops["dango"].Units==visit,
                "third stamp and sale "+visit);
            Execute("shop stop");
        }
        check(Execute("shop ledger").Contains("赠 1"),"loyalty gift in accounts");
        Execute("shop start frost");
        Until(()=>day==null,1100);
        check(Ledger.Shops["frost"].Units is >=2 and <=4 && gazette.Issues[0].Headline.Contains("打烊"),"sold out and folded up");
        Execute("fair on");afterFair=nextShow=inspectDay=0;Run(15);
        check(day==null && limit==2,"do not enlarge small casts automatically");
        Execute("mode normal");
        Until(()=>day is FeastDay {Automatic:true,Phase:1},650);
        check(Capacity==10 && ((FeastDay)day!).Fair.Key=="shrine","automatic Sunday at shrine");
        Until(()=>day==null,550);
        check(Ledger.Weekend?.Date==date.Date,"save event day");
        check(Ledger.Due(date,rng)?.Key is "kotatsu" or "yuki","one shrine per day plus winter gathering");
        Execute("fair off");Execute("shop on");afterShop=nextShow=inspectDay=0;
        Until(()=>day is PopUp {Automatic:true,Phase:2},1800);
        check(Active.Count()<=limit,"automatic shop uses ordinary vacancies");
        Execute("shop off");Execute("fauna on");afterFauna=nextShow=inspectDay=0;
        Until(()=>day is Wildlife {Automatic:true,Phase:1},1200);
        date=date.Date.AddHours(23);Run(1);
        check(day==null && Execute("fair start shrine").Contains("夜间勿扰"),"night cancels real visits");
        Execute("fair demo shrine");Until(()=>day is FeastDay {Phase:1});
        Execute("auto");
        check(day==null && !pets.Any(p=>p.F.OnStage),"manual night preview and early exit");
        string temp=Path.Combine(Path.GetTempPath(),"village-"+Guid.NewGuid().ToString("N")+".json");
        try
        {
            var g=new Gazette(temp);
            g.Village.Counter("dango").Sell(0,StallBook.All[0].Price);
            g.Village.Attend(FairBook.All[0],date);
            g.Village.Seen["cat"]=2;
            g.Record(new(date,"岁时","十人","一杯",FairBook.All[0].Cast,VillageCels.Fair("shrine",2)));
            var restored=new Gazette(temp);
            check(restored.Issues.Single().Cast.Length==10 && restored.Village.Shops["dango"].Units==1 &&
                restored.Village.Seen["cat"]==2 && restored.Village.Due(date,rng)?.Key!="shrine","restart preserves village ledger");
        }
        finally {File.Delete(temp);}
        Execute("news clear");
        check(Ledger.Weekend==null && Ledger.Shops.Count==0 && Ledger.Seen.Count==0,"clear village records");
    }
}
