sealed partial class Colony
{
    internal static int TestTraces()
    {
        var log=new List<string>();
        var world=new Colony();
        world.DisableVillage();
        world.Execute("memory off");world.Execute("ledge off");world.Execute("incident off");
        try
        {
            world.CheckTraces((ok,name)=>{
                if(!ok)throw new InvalidOperationException(name);
                log.Add("PASS "+name);
            },true);
            return 0;
        }
        catch(Exception ex){log.Add(ex.ToString());return 1;}
        finally {world.ExitThread();File.WriteAllLines("trace-checks.log",log);}
    }

    internal void CheckTraces(Action<bool,string> check,bool snapshot=false)
    {
        var all=LostCatalog.All;
        check(all.Select(i=>i.Key).Distinct().Count()==16 &&
            all.SelectMany(i=>i.Replies).Count()==120 &&
            all.SelectMany(i=>i.Replies).Select(r=>r.Id).Distinct().Order().SequenceEqual(Roster.Ids),
            "16 items, 120 reactions, all 90 visitors");
        foreach(var item in all)
        {
            var frames=new HashSet<string>();
            for(int f=0;f<12;f++)
            {
                using var b=LostArt.Paint(item.Key,f);
                if(b.Size!=new Size(112,96))throw new Exception("bad size "+item.Key);
                using var m=new MemoryStream();b.Save(m,System.Drawing.Imaging.ImageFormat.Png);
                frames.Add(Convert.ToBase64String(m.ToArray()));
            }
            check(frames.Count==12 && !item.Owners.Intersect(item.Replies.Select(r=>r.Id)).Any() &&
                item.Replies.DistinctBy(r=>r.Id).Count()==item.Replies.Length,"twelve distinct cels and cast "+item.Key);
            foreach(var r in item.Replies)
            {
                void Valid(int id,(Pose pose,int age) c)
                {
                    int frame=Animations.CueFrame(c.pose,.1*c.age,id);
                    if(frame<0 || frame>=Sprites.CelCount(id,c.pose))throw new Exception(item.Key+" bad cue "+id);
                }
                for(int t=0;t<LostScore.Discovery;t++)Valid(r.Id,LostScore.React(r,t));
                for(int t=0;t<LostScore.Reunion;t++)
                {
                    Valid(r.Id,LostScore.Recall(r,true,t));
                    foreach(int owner in item.Owners)Valid(owner,LostScore.Recall(r,false,t));
                }
                check(r.Memory.Length>0 && r.Story.Length>0,"valid pickup and reunion "+item.Key+" "+r.Id);
            }
        }

        var date=new DateTime(2026,12,20,13,0,0);
        string temp=Path.Combine(Path.GetTempPath(),"gensokyo-test-"+Guid.NewGuid().ToString("N")+".json");
        try
        {
            var sample=new Gazette(temp);
            var ticket=new Keepsake(date,"book",1,7);
            sample.Record(new(date,"拾遗","借来的书","翻开一本魔导书。",[1,7],"book"),ticket);
            var read=new Gazette(temp);
            check(read.Memories.Single()==ticket && read.Issues.Single().Cast.SequenceEqual(new[]{1,7}),
                "memory and newspaper survive restart");
            read.Record(new(date.AddMinutes(1),"重逢","借书证","还书日期写满了背面。",[7,1],"book"),consumed:ticket);
            check(new Gazette(temp).Memories.Count==0,"a completed reunion stays completed");
            File.WriteAllText(temp,"bad-data");
            var bad=new Gazette(temp);
            bad.Record(read.Issues[0]);
            check(bad.Warning.Length>0 && File.ReadAllText(temp)=="bad-data","bad archive preserved");
            bad.Clear();
            check(new Gazette(temp).Issues.Count==0,"explicit clear recovers damaged archive");
        }
        finally {File.Delete(temp);}
        void Run(int n)
        {
            for(int i=0;i<n;i++)
            {
                Advance(.1,date);date=date.AddSeconds(.1);
                if(pets.Count>limit && !pets.Any(p=>p.Leaving))throw new Exception("crowd");
            }
        }
        void Until(Func<bool> condition,int maximum=210)
        {
            for(int t=0;t<maximum && !condition();t++)Run(1);
            if(!condition())throw new Exception("timed out "+TraceStatus()+" "+Execute("status"));
        }
        Execute("mode normal");Execute("site off");Execute("news clear");
        var sampleGuest=all.Single(i=>i.Key=="thread").Replies[0].Id;
        check(Execute($"trace demo thread {Roster.Keys[sampleGuest]} Patchouli").Contains("来源") && demo==null,"reject invalid owner");
        int pass=0;
        foreach(var item in all)
        {
            int[] speeds=[4,8,10,16];
            clock.Fps=speeds[pass++%speeds.Length];
            int owner=item.Owners[^1];
            var reply=item.Replies[0];
            string result=Execute($"trace demo {item.Key} {Roster.Keys[reply.Id]} {Roster.Keys[owner]}");
            check(result.Contains("试映"),"direct "+item.Key);
            Until(()=>dropped!=null);
            var obj=dropped!;
            // Creation can fall between two presentation ticks at low frame rates.
            Until(()=>obj.Window.Visible,3);
            check(obj.Owner==owner && obj.Window.Visible && pets.Single().Leaving,"released "+item.Key);
            Until(()=>pets.Count==0);
            check(!obj.Window.IsDisposed && obj.Window.Visible,"outlives visitor "+item.Key);
            Until(()=>finding is {Owner:null, Beat:>=6});
            if(item.Key=="book")
            {
                var sampled=finding!.Beat;
                Execute("hide"); check(!obj.Window.Visible && !timer.Enabled,"hide pauses pickup");
                Execute("show");check(obj.Window.Visible && finding.Beat==sampled,"same held page on return");
            }
            Until(()=>finding?.Owner!=null);
            check(obj.Window.IsDisposed && pets.Count==2 && pets.All(p=>p.F.OnStage),"both remember "+item.Key);
            Until(()=>demo==null);
            check(fixedCast==null && finding==null && pets.All(p=>!p.F.OnStage) && gazette.Memories.Count==0 &&
                gazette.Issues.Take(3).Count(b=>b.Item==item.Key && b.Category=="试映")==3,"three stories plus cleanup "+item.Key);
            if(snapshot && item.Key=="book")
            {
                using var page=new Bunbun();
                page.ReadIssue(gazette.Issues);
                using var im=new Bitmap(page.Width,page.Height);
                page.DrawToBitmap(im,page.ClientRectangle);
                im.Save("news-sample.png",System.Drawing.Imaging.ImageFormat.Png);
            }
        }
        clock.Fps=10;
        Execute("trace demo book");
        Until(()=>finding!=null);
        PickUp(finding!.Finder);
        check(dropped==null && finding==null && demo==null && fixedCast==null,"interrupted demo restores rotation");
        Execute("limit 1");Execute("trace demo ice");
        Until(()=>demo==null);
        check(pets.Count==1 && gazette.Issues[0].Item=="ice","solo demo respects limit");
        Execute("limit 3");
        foreach(var tale in Oddity.All)
        {
            for(int i=0;i<16;i++)
            {
                using var b=LuckyArt.Paint(tale.Key,i);
                if(b.Size!=new Size(160,144))throw new Exception(tale.Key+" canvas");
            }
            Execute("wonder "+tale.Key);
            Until(()=>wonder!=null);
            var light=wonder!;
            if(tale.Key=="clock")
            {
                Until(()=>light.Frozen);
                var bystander=pets.First(p=>p.Id!=light.Actor.Id);
                double elapsed=bystander.F.Age;var before=light.Actor.F.State;
                Run(12);
                check(bystander.F.Age==elapsed && light.Actor.F.State!=before,"time stop only advances Sakuya");
                Until(()=>!light.Frozen);
                Run(2);check(bystander.F.Age>elapsed,"bystanders resume");
            }
            Until(()=>wonder==null);
            check(light.IsDisposed && fixedCast==null && gazette.Issues[0].Headline==tale.Title &&
                pets.All(p=>!p.F.OnStage),"clean wonder "+tale.Key);
        }
        Execute("wonder clock");Until(()=>wonder?.Frozen==true);
        Execute("auto");
        check(wonder==null && pets.All(p=>!p.F.OnStage),"cancel time stop");

        // Set up a genuine vacancy, normal pickup and delayed recognition,
        // bypassing only the departure lottery and the 45-second wait.
        Execute("limit 2");Execute("duo");Until(()=>pets.Count==2 && pets.All(p=>p.Idle));
        Group([7,1],true);Until(()=>pets.Count==2 && pets.All(p=>p.Idle) && pets.Any(p=>p.Id==7));
        var book=all.Single(i=>i.Key=="book");
        var reader=pets.Single(p=>p.Id==7);
        var writer=pets.Single(p=>p.Id==1);
        var area=reader.ScreenArea;
        int mx=area.Left+area.Width/2,my=area.Top+area.Height/2;
        reader.B.X=mx+135;reader.B.Y=my;
        writer.B.X=mx-54;writer.B.Y=my;
        ClearSite(); Automatic();arrival=now+120;nextShow=0;afterWonder=now+500;
        PutItem(book,1,area,new(mx,my-26),false);
        var old=dropped!;
        Run(10);check(finding==null,"allow the owner time to depart");
        Until(()=>finding!=null);
        PickUp(reader);Run(2);
        check(dropped==old && gazette.Memories.Count==0 && finding==null,"drag does not falsely consume an item");
        Until(()=>gazette.Memories.Count==1);
        var note=gazette.Memories.Single();
        check(note.Finder==7 && note.Owner==1 && dropped==null && old.Window.IsDisposed,"pickup creates one memory");
        // The reunion requires two idle guests 76..176 px apart. Stage
        // that precondition explicitly, then check the age gate without
        // letting the random story scheduler spend this idle interval.
        reader.F.Spawn(area); writer.F.Spawn(area);
        reader.B.X=mx+60; reader.B.Y=my;
        writer.B.X=mx-60; writer.B.Y=my;
        reader.Remaining=writer.Remaining=60;
        nextShow=nextLook=0;
        UpdateTraces();
        check(finding==null && note.Active(date) && !note.Active(date.AddDays(3)),"cooldown and three-day expiry");
        date=date.AddSeconds(50); nextLook=now;
        Until(()=>finding?.Owner!=null);
        Until(()=>finding==null);
        check(gazette.Memories.Count==0 && gazette.Issues[0].Category=="重逢","memory spent exactly once");
        PutItem(book,1,area,new(mx,my-26),false);var last=dropped!;
        nextLook=now+200;now=last.End+.5;Run(1);
        check(last.Window.IsDisposed && dropped==null,"unclaimed prop expires");
        Execute("trace off");check(!traces,"disable natural pickup");
        Execute("trace on");Execute("news clear");
        check(gazette.Issues.Count==0 && gazette.Memories.Count==0,"clear issues and memories");
    }
}
