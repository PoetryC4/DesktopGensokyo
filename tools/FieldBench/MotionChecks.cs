using System.Numerics;
using static Figure;

internal static class MotionChecks
{
    static void Require(bool ok, Figure card, string rule)
    {
        if(!ok) throw new InvalidOperationException($"{card}: {rule}");
    }

    static PlayField Start(Figure card) => new(1370,790,SpellBook.All.Single(c=>c.Figure==card),[7],13);

    public static void Run()
    {
        int moving=0;
        foreach(var card in SpellBook.All)
        {
            // Empty field isolates the recorded path from collision avoidance.
            var f=new PlayField(1600,1000,card,[],4);
            var route=PlayField.Route(card.Figure);
            Require((route.Length>0)==(card.Post==Post.Roving),card.Figure,"route not declared");
            bool moved=false;
            while(!f.Done)
            {
                var old=f.Caster;
                f.Step();
                var p=f.Caster;
                int t=f.Tick-PlayField.Release;
                if(t<0 || t>=f.AttackTicks)
                    Require(p==old && !f.CasterMoving,card.Figure,"drift while declaring or dispersing");
                moved|=p!=old;
                if(route.Length==0) continue;
                foreach(var stop in route)
                    if(t==stop.Beat && t<f.AttackTicks)
                        Require(Math.Abs(p.X-stop.X*1600)<.1f && Math.Abs(p.Y-1000*Math.Clamp(stop.Y,.158f,.5f))<.1f,
                            card.Figure,"missed waypoint "+t);
            }
            Require(moved==(card.Post==Post.Roving),card.Figure,"stationary or unmarked path");
            if(moved) moving++;
        }

        foreach(var card in new[]{MasterSpark,FinalSpark})
        {
            var f=Start(card);
            while(!f.Done)
            {
                f.Step();
                foreach(var ray in f.Beams)
                    Require(!f.CasterMoving && ray.Origin==new Vector2(f.Caster.X,f.Caster.Y),card,"cannon left its post");
            }
        }
        foreach(var card in new[]{DollKnives,Fox,Copies})
        {
            var f=Start(card);
            while(!f.Done)
            {
                f.Step();
                Require(f.Bullets.All(b=>b.TargetId<0),card,"extra aimed layer");
            }
        }

        foreach(var deck in new[]{SpellBook.All,SpellBook.For(SpellBook.Satori)})
        {
            var f=new PlayField(1370,790,deck.Single(c=>c.Figure==RisingGame),[17],20);
            while(f.Tick<PlayField.Release-1) f.Step();
            f.Runners[0].Pos=new(300,580);
            f.Step();
            var blue=f.Bullets.ToDictionary(b=>b,b=>b.Pos);
            Require(blue.Count==84 && blue.Keys.All(b=>b.TargetId==17) &&
                blue.Values.Contains(new(300,418)),RisingGame,"first blue seed must sample position");
            while(f.Tick<PlayField.Release+10) f.Step();
            f.Runners[0].Pos=new(1090,550);
            f.Step();
            var second=f.Bullets.Where(b=>!blue.ContainsKey(b)).ToArray();
            Require(second.Length==52 && second.All(b=>b.TargetId==17 && b.Pos.X>830 && b.Forming &&
                Vector2.Distance(b.Pos,new(1090,550))>60),RisingGame,"second flash did not retarget or no hole");
            Require(blue.All(kv=>kv.Key.Pos==kv.Value && f.Bullets.Contains(kv.Key)),RisingGame,"old pearls followed guest");
            while(f.Tick<PlayField.Release+33) f.Step();
            var red=f.Bullets.Where(b=>b.ColorIndex>=2).ToArray();
            Require(red.Length==18 && red.All(b=>b.TargetId<0 && b.Path[0]==new Vector2(f.Caster.X,f.Caster.Y)),
                RisingGame,"shared red spiral must come from the current post");
        }

        var fox=Start(Fox);
        while(fox.Tick<PlayField.Release+64) fox.Step();
        var posts=Enumerable.Range(0,12).Select(fox.Emitter).ToArray();
        var ran=fox.Caster;
        while(fox.Tick<PlayField.Release+113) fox.Step();
        Require(fox.Caster!=ran && posts.SequenceEqual(Enumerable.Range(0,12).Select(fox.Emitter)),Fox,
            "posted familiars must stay put when Ran moves");

        var ice=Start(Freeze);
        foreach(int age in new[]{40,46,52})
        {
            while(ice.Tick<PlayField.Release+age-1) ice.Step();
            var player=new Vector2(age==46 ? 1110 : 200,660);
            ice.Runners[0].Pos=player;
            ice.Step();
            var at=new Vector2(ice.Caster.X,ice.Caster.Y);
            var shots=ice.Bullets.Where(b=>b.TargetId==7 && b.Path[0]==at).ToArray();
            var axis=Vector2.Normalize(shots.Aggregate(Vector2.Zero,(v,b)=>v+b.Pos-at));
            Require(shots.Length==(age==46 ? 30 : 33) && Vector2.Dot(axis,Vector2.Normalize(player-at))>.9999f,
                Freeze,"blue fan did not re-aim");
        }
        Console.WriteLine($"motion: {moving} routes, {SpellBook.All.Length-moving} holds, blue snapshots, shared spiral, frozen fans and cannons OK");
    }
}
