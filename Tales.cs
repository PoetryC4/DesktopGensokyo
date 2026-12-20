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
        string template=File.ReadAllText("Tales.template.html");
        if(!template.Contains("__TALES__"))throw new InvalidDataException("Missing tales placeholder");
        File.WriteAllText("Tales.html",template.Replace("__TALES__",JsonSerializer.Serialize(new{images,entries})));
    }
}
