using System.Text.Json;
using System.Drawing.Imaging;

// Replay the same cue sheets on a fixed-size stage. Frame references share
// a single image bank so the entire book works offline as one HTML file.
static class Tales
{
    public static void Export()
    {
        var images=new List<string>();
        var refs=new Dictionary<string,int>();
        var entries=new List<object>();
        int Add(string key,Func<byte[]> png)
        {
            if(refs.TryGetValue(key,out int id))return id;
            id=images.Count;
            images.Add("data:image/png;base64,"+Convert.ToBase64String(png()));
            refs.Add(key,id);
            return id;
        }
        int Painted(string key,Func<Bitmap> paint)=>Add(key,()=>{
            using var b=paint();
            using var bytes=new MemoryStream();
            b.Save(bytes,ImageFormat.Png);
            return bytes.ToArray();
        });
        int Art(string key,int frame)=>Painted($"{key}/{frame}",()=>TaleCels.Read(key,frame,true));
        int Actor(int id,Pose pose=Pose.Idle,int frame=0)
        {
            var path=TaleCels.Relative($"{Roster.Keys[id]}/{pose}",frame);
            return Add(path,()=>File.ReadAllBytes(path));
        }
        int[] Figure(int id,int x,int face,Pose first,Pose last,int t,bool other=false,int top=72,Errand? script=null,IncidentPart? part=null)
        {
            (Pose pose,int age)=t<Exchange.Beats?Exchange.Action(first,last,t,other,script,part):(Pose.Idle,t-Exchange.Beats);
            int frame=Animations.CueFrame(pose,.1*age,id);
            return [Actor(id,pose,frame),x-36,top,face<0?1:0];
        }
        object Cast(params int[] ids)=>new{names=ids.Select(i=>Roster.Names[i]),keys=ids.Select(i=>Roster.Keys[i])};
        foreach(var story in ErrandCatalog.All)
        {
            var parts=new List<object>();
            for(int i=0;i<story.Acts.Length;i++)
            {
                var a=story.Acts[i];
                var frames=new List<List<int[]>>();
                for(int t=0;t<Exchange.Beats;t++)
                {
                    List<int[]> frame=[Figure(story.Lead,138,1,a.Start,a.End,t)];
                    if(i==1)frame.Add(Figure(story.Friend,246,-1,a.Start,a.End,t,true,script:story));
                    int item=Art(TaleCels.ErrandKey(story.Key,i),Exchange.Page(t,false));
                    frame.Add([item,(i==1?192+Exchange.Pass(t,108):184)-56,96+Exchange.Height(t),0]);
                    frames.Add(frame);
                }
                parts.Add(new{name=a.Name,text=a.Report,frames});
            }
            entries.Add(new{key=story.Key,cast=Cast(story.Lead,story.Friend),tag=ErrandCatalog.Cross.Contains(story)?"跨作品":"往事",group="往事",title=story.Name,command="memory demo "+story.Key,icon=Actor(story.Lead),parts});
        }
        foreach(var story in IncidentSpec.All)
        {
            var parts=new List<object>();
            for(int i=0;i<story.Parts.Length;i++)
            {
                var a=story.Parts[i];
                var team=story.Team(i);
                int left=story.Left(i);
                int right=left==team.Lead?team.Partner:team.Lead;
                IncidentPart? response=story.Relay?a:null;
                var frames=new List<List<int[]>>();
                for(int t=0;t<42;t++)
                {
                    int bg=Art(TaleCels.Field(story.Key,i),Disturbance.Frame(i,t*.1,4.2));
                    List<int[]> frame=[[bg,48,8,0],
                        Figure(left,116,1,a.First,a.Last,t,left==team.Partner,86,part:response),
                        Figure(right,268,-1,a.First,a.Last,t,right==team.Partner,86,part:response)];
                    if(t<Exchange.Beats)frame.Add([Art(TaleCels.Clue(story.Key),Exchange.Page(t,true)),144+(story.Relay?Exchange.Pass(t,152):0),134+Exchange.Height(t),0]);
                    frames.Add(frame);
                }
                parts.Add(new{name=a.Name,text=a.Text,pair=team.Both,frames});
            }
            var crew=story.Relay?story.Cast.Select(id=>new{id,icon=Actor(id),name=Roster.Names[id]}).ToArray():null;
            entries.Add(new{key=story.Key,cast=story.Relay?Cast(story.Cast):Cast(story.Source,story.Solver),
                tag=story.Relay?"接力":"异变",group="异变",title=story.Name,command="incident demo "+story.Key,
                icon=Actor(story.Source),crew,parts});
        }
        foreach(var act in LedgeAct.All)
        {
            var route=LedgeRoute.Choose(act,new(0,0,384,240),[],default,[],mock:true)??throw new InvalidDataException(act.Key);
            var frames=new List<List<int[]>>();
            for(int t=0;t<act.Length;t++)
            {
                var c=route.At(t);
                var frame=new List<int[]>();
                if(!c.Hide)frame.Add([Actor(act.Id,c.Pose,c.Frame(act.Id)),c.X-36,c.Y-88,c.Face<0?1:0]);
                int prop=Painted($"ledge/{act.Key}/{t}",()=>LedgeArt.Paint(route,t));
                frame.Add([prop,route.Field.X,route.Field.Y,0]);
                frames.Add(frame);
            }
            var parts=new[]{new{name=Roster.Names[act.Id],text=act.Caption,frames}};
            entries.Add(new{key=act.Key,cast=Cast(act.Id),tag=act.Pair?"双窗":"单窗",group="窗沿",title=act.Title,command="ledge demo "+act.Key,icon=Actor(act.Id),parts});
        }
        int[] Person(int id,Cue cue)=>[Actor(id,cue.Pose,cue.Frame(id)),cue.X-36,cue.Y-88,cue.Face<0?1:0];
        foreach(var s in FairBook.All)
        {
            var parts=new List<object>();
            Point center=new(336,336);
            for(int i=0;i<4;i++)
            {
                var frames=new List<List<int[]>>();
                for(int t=0;t<32;t++)
                {
                    List<int[]> frame=[[Art(VillageCels.Fair(s.Key,i),t/4),156,84,0]];
                    for(int j=0;j<s.Cast.Length;j++)
                    {
                        frame.Add(Person(s.Cast[j],VillageScore.Guest(s,center,j,i,t)));
                        if(s.Key=="shrine" && VillageScore.Toast(VillageScore.Seat(center,j),j,i,t) is Point cup)
                            frame.Add([Art(VillageCels.Cups,(t+j)%8),cup.X-16,cup.Y-16,0]);
                    }
                    frames.Add(frame);
                }
                var pair=s.Cast.Where((id,j)=>j%4==i).ToArray();
                parts.Add(new{name=Roster.Names[s.Cast[i]].Split('·')[0],text=s.Lines[i],pair,frames});
            }
            var crew=s.Cast.Select(id=>new{id,icon=Actor(id),name=Roster.Names[id]}).ToArray();
            entries.Add(new{key="fair-"+s.Key,tag="岁时",group="岁时",title=s.Name,command="fair demo "+s.Key,
                cast=Cast(s.Cast),icon=Actor(s.Cast[0]),crew,parts,info=$"{s.When} · {s.Cast.Length} 人",width=672});
        }
        foreach(var s in StallBook.All)
        {
            var parts=new List<object>();
            Point center=new(192,196);
            string[] steps=["搭摊","开张","交货","打烊"];
            for(int i=0;i<4;i++)
            {
                var frames=new List<List<int[]>>();
                for(int t=0;t<32;t++)
                {
                    List<int[]> frame=[[Art(VillageCels.Stall(s.Key,i),t/4),72,36,0],
                        Person(s.Owner,VillageScore.Counter(s,center,true,i,t))];
                    if(i==2 || i==1 && t>=20)
                    {
                        frame.Add(Person(s.Fans[0],i==1?new(320,196,-1,Pose.Arrive,t-20):
                            VillageScore.Counter(s,center,false,i,t)));
                        if(i==2)
                        {
                            var good=VillageScore.Payment(center,t,false);
                            frame.Add([Art(VillageCels.Goods(s.Key),t/4),good.X-32,good.Y-28,0]);
                            if(t is >=10 and <=28)
                            {
                                var coin=VillageScore.Payment(center,t,true);
                                frame.Add([Art(VillageCels.Change,t%8),coin.X-16,coin.Y-16,0]);
                            }
                        }
                    }
                    frames.Add(frame);
                }
                parts.Add(new{name=steps[i],text=s.Lines[i],frames});
            }
            entries.Add(new{key="shop-"+s.Key,tag="市集",group="市集",title=s.Name,command="shop demo "+s.Key,
                cast=Cast(s.Owner,s.Fans[0]),icon=Actor(s.Owner),parts,info=$"{s.Goods} · {s.Price} 文 · {Roster.Names[s.Fans[0]]}来访"});
        }
        foreach(var s in FaunaBook.All)
        {
            var parts=new List<object>();
            Point foot=new(236,162);
            string[] steps=["初见","驻足","相逢","道别"];
            for(int i=0;i<4;i++)
            {
                var frames=new List<List<int[]>>();
                for(int t=0;t<32;t++)
                {
                    var pt=VillageScore.Animal(s.Key,foot,i,t,false);
                    frames.Add([Person(s.Friends[0],VillageScore.Observer(s,foot,i,t,false)),
                        [Art(VillageCels.Wildlife(s.Key,i),t%8),pt.X-48,pt.Y-70,0]]);
                }
                parts.Add(new{name=steps[i],text=s.Lines[i],frames});
            }
            entries.Add(new{key="fauna-"+s.Key,tag="物候",group="物候",title=s.Name,command="fauna demo "+s.Key,
                cast=Cast(s.Friends[0]),icon=Art(VillageCels.Wildlife(s.Key,2),3),parts,info=s.When+" · "+Roster.Names[s.Friends[0]]});
        }
        string template=File.ReadAllText("Tales.template.html");
        if(!template.Contains("__TALES__"))throw new InvalidDataException("Missing tales placeholder");
        File.WriteAllText("Tales.html",template.Replace("__TALES__",JsonSerializer.Serialize(new{images,entries})));
    }
}
