sealed partial class Colony
{
    internal void CheckLedges(Action<bool,string> check)
    {
        Rectangle area=new(-1200,-90,1200,810);
        Edge a=new(223,-920,-660,220),b=new(314,-530,-310,232);
        Edge floor=new(0,area.Left,area.Right,area.Bottom,true);
        Point near=new(-700,220);
        foreach(var act in LedgeAct.All)
        {
            var key=act.Key;
            check(LedgeRoute.Choose(act,area,[floor],near,[])==null,key+" never stages on the floor");
            var route=LedgeRoute.Choose(act,area,[a,b],near,[])??throw new Exception(key+" valid ledge");
            var simulated=LedgeRoute.Choose(act,new Rectangle(0,0,384,240),[],default,[],true)!;
            check(simulated is {Model:true} && simulated.Track([],out _) && !route.Model,key+" test rails are explicit");
            check(LedgeRoute.Choose(act,area,[a,b],near,[near])==null,key+" keeps path clear");
            check(!route.Track([],out _),key+" detects minimization");
            var first=route.A.Edge;
            var shift=first with { Left=first.Left+16, Right=first.Right+16,Y=first.Y+2 };
            check(route.Track([shift,b],out var moved) && moved.A.X==route.A.X+16 &&
                moved.A.Edge.Y==route.A.Edge.Y+2,key+" follows window even on left monitor");
            check(!route.Track([first with {Y=first.Y+6},b],out _),key+" reacts before falling");
            var cut=Desktop.Clip(first,[new Rectangle(route.A.X-12,first.Y-10,24,50)]).ToList();
            if(act.Pair)
            {
                cut.Add(b);
                check(!route.Track([a],out _) && LedgeRoute.Choose(act,area,[a,b with {Id=a.Id}],near,[])==null,
                    key+" needs distinct windows, not two pieces of one");
            }
            check(!route.Track(cut,out _),key+" clipping removes the pin");
            using var p=new Pet(act.Id);
            p.F.Spawn(area);
            p.B.X=route.A.X;p.B.Y=route.A.Edge.Y;
            var stage=new LedgeScene(p,route,false);
            var unique=new HashSet<string>();
            for(int i=0;i<act.Length;i++)
            {
                var q=route.At(i);
                if(!route.Field.Contains(new Rectangle(q.X-36,q.Y-88,72,88)) ||
                    q.Frame(act.Id)>=Sprites.CelCount(act.Id,q.Pose) || p.B.X!=q.X ||
                    p.B.Y!=q.Y || p.F.HiddenCue!=q.Hide || !p.F.OnStage)
                    throw new Exception(key+" actor drift at "+i);
                using var layer=LedgeArt.Paint(route,i);
                using var stream=new MemoryStream();
                layer.Save(stream,System.Drawing.Imaging.ImageFormat.Png);
                unique.Add(Convert.ToBase64String(stream.ToArray()));
                stage.Step(.1,[a,b]);
            }
            stage.Close();
            check(stage.Done && stage.Overlay.IsDisposed && !p.F.OnStage && !p.F.HiddenCue &&
                p.B.Ground==(act.Pair?b:first) && unique.Count>=10,key+" ends on real destination and releases overlay");
            p.B.X=route.A.X;p.B.Y=route.A.Edge.Y;
            stage=new LedgeScene(p,route,false);
            stage.Step(.04,[shift,b]);
            check(stage.Beat==0 && p.B.X==route.A.X+16 && p.B.Y==shift.Y,key+" carries actor between animation beats");
            stage.Step(act.Key=="gap"?2.56:3.36,[a,b]);
            double x=p.B.X,y=p.B.Y;
            check(!stage.Step(.08,act.Pair?[a]:[]),key+" interrupted on a moving pose");
            stage.Close(true);
            check(p.F.State==Pose.Look && p.B.X==x && p.B.Y==y && !p.F.HiddenCue && p.B.Ground==null,
                key+" no snap on lost support");
            p.F.Tick([],area,.3,false);
            check(p.F.State==Pose.Shock && p.B.Y==y,key+" waits in the air");
            p.F.Tick([],area,.52,false);p.F.Tick([],area,.04,false);
            check(p.F.State==Pose.Fall && p.B.Y>y,key+" falls after surprise");
            if(key=="fish")
            {
                p.B.X=route.A.X;p.B.Y=first.Y;
                ledge=new LedgeScene(p,route,true);
                Execute("ledge drop");
                var lower=first with {Id=501,Y=first.Y+60};
                List<Edge> stillVisible=[floor,first,lower];
                p.F.Tick(stillVisible,area,.30,false);p.F.Tick(stillVisible,area,.52,false);
                p.F.Tick(stillVisible,area,.06,false);
                check(p.F.State==Pose.Fall && p.B.Y>first.Y && p.B.Ground==null,"drop passes stationary real edge");
                p.F.Tick(stillVisible,area,.25,false);
                check(p.B.Ground==lower && p.F.DroppedEdge==null,"next real window still catches falling visitor");
            }
            p.B.X=simulated.A.X;p.B.Y=simulated.A.Edge.Y;
            stage=new LedgeScene(p,simulated,true);
            stage.Step(10,[]);stage.Close();
            check(!p.F.OnStage && p.B.Ground==null,key+" model leaves no physical ledge");
            stage=new LedgeScene(p,simulated,true);
            stage.Step(2.7,[]);
            p.F.Hold(true);
            stage.Close();
            check(!p.F.OnStage && p.F.State==Pose.Swing && stage.Overlay.IsDisposed &&
                p.B.Ground==null && !p.F.HiddenCue,key+" grab keeps the dragged pose and clears props");
        }
    }
}
