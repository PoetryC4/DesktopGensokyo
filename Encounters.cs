using System.Numerics;
using static System.MathF;

internal sealed partial class PlayField
{
    sealed class EncounterState
    {
        internal readonly List<WaveMob> Live=[];
        internal readonly Dictionary<int,WaveMob> Registry=[];
        internal readonly List<FriendlyShot> Shots=[];
        internal readonly List<WaveBurst> Blasts=[];
        internal int Section, Offset, Kills, Launched;
        internal readonly List<int> Rays=[];
        internal readonly Dictionary<int,(PlayBeam Ray,ulong Grazed)> Previous=[];
        internal readonly HashSet<int> Squad=[];
        internal readonly Dictionary<int,int> FireAt=[];
    }
    readonly EncounterState? encounter;
    internal bool IsWave=>encounter!=null;
    internal IReadOnlyList<WaveMob> Mobs=>encounter is {} e?e.Live:Array.Empty<WaveMob>();
    internal IReadOnlyList<FriendlyShot> Volley=>encounter is {} e?e.Shots:Array.Empty<FriendlyShot>();
    internal IReadOnlyList<WaveBurst> Bursts=>encounter is {} e?e.Blasts:Array.Empty<WaveBurst>();
    internal int Defeated=>encounter?.Kills??0;
    internal bool Blame {get;private set;}
    internal int ExtraBeats {get;}
    static bool HasCoda(WaveKind kind,int[] ids)=>kind switch
    {
        WaveKind.Books or WaveKind.Lasers=>ids.Any(i=>i is 1 or 6 or 7),
        WaveKind.StarRings when ids.Contains(4)=>true,
        WaveKind.Meteor when ids.Contains(88)=>true,
        >=WaveKind.Wolves=>false,
        _=>ids.Contains(21) || (kind is WaveKind.Revenge or WaveKind.StarRings && ids.Contains(0) && ids.Contains(1))
    };
    void AttributeReturn(int key,int first)
    {
        int by=encounter!.Registry[key].FellTo;
        for(int i=first;i<bullets.Count;i++)bullets[i].ReturnedBy=by;
    }
    internal int Fired=>encounter?.Launched??0;
    internal int Section=>encounter?.Section??0;
    internal int LocalBeat=>Tick-Release-(encounter?.Offset??0);
    internal WaveSpec CurrentWave=>Card.Route!.Parts[Section];
    internal bool FiringNow(int id)=>encounter!=null && encounter.FireAt.TryGetValue(id,out int last) && Tick-last<3;
    internal bool Defender(int id)=>encounter?.Squad.Contains(id)==true;
    internal string SectionName=>Card.Route!.Parts.Length==1?CurrentWave.Name:
        $"{Section+1}/{Card.Route.Parts.Length}　{CurrentWave.Name}";

    // Keep dead keys until the next section. Leaving the screen isn't a kill.
    bool Mob(int key,MobKind kind,Vector2 at,int age,int hp=0,bool firing=false)
    {
        var e=encounter!;
        if(!e.Registry.TryGetValue(key,out var m))
            e.Registry.Add(key,m=new(key,kind,at,hp));
        if(m.KilledAt>=0) return false;
        m.Delta=m.LastTick==Tick-1?at-m.Pos:Vector2.Zero;
        m.LastTick=Tick; m.Pos=at; m.Age=age; m.Firing=firing; m.Flash=false;
        e.Live.Add(m);
        return true;
    }
    bool JustDefeated(int key,out Vector2 impact)
    {
        if(encounter!.Registry.TryGetValue(key,out var m) && m.KilledAt==Tick-1)
        { impact=m.Pos; return true; }
        impact=default; return false;
    }

    void SelectDefenders()
    {
        var e=encounter!;
        e.Squad.Clear();
        if(CurrentWave.Kind is WaveKind.Ota or WaveKind.Meteor || runners.Length==0) return;
        var random=new Random(unchecked(Seed+Section*1999));
        int first=random.Next(runners.Length);
        e.Squad.Add(runners[first].Id);
        if(runners.Length>=3 && (runners.Length>=5 || random.Next(2)==0))
            e.Squad.Add(runners[(first+random.Next(1,runners.Length))%runners.Length].Id);
    }

    void StepWave()
    {
        var e=encounter!;
        // The order of visible beams changes as emitters enter and leave.
        // Keep both the swept geometry and the graze mask with their source.
        e.Previous.Clear();
        for(int i=0;i<e.Rays.Count;i++)
            e.Previous[e.Rays[i]]=(previousRays[i],beamGrazed[i]);
        e.Rays.Clear();
        e.Live.Clear();
        if(IsNight)Pulses.RemoveAll(p=>Tick-p.Tick>=13);
        for(int i=e.Blasts.Count-1;i>=0;i--)
        {
            var b=e.Blasts[i];
            if(b.Age>=5)e.Blasts.RemoveAt(i);
            else e.Blasts[i]=b with {Age=b.Age+1};
        }
        if(Tick<Release) return;
        if(LocalBeat>=CurrentWave.Beats+WaveRoute.Interval && Section+1<Card.Route!.Parts.Length)
        {
            e.Offset+=CurrentWave.Beats+WaveRoute.Interval;
            e.Section++;
            // Let trailing bullets fly in the interlude, never into a new formation.
            bullets.Clear();
            e.Registry.Clear(); e.Shots.Clear(); e.FireAt.Clear();
            lockedVolley=-1;
        }
        int t=LocalBeat;
        if(t==0)SelectDefenders();
        if(t<CurrentWave.Beats)
        {
            var kind=CurrentWave.Kind;
            if(IsNight)NightStep(t);
            else switch(kind)
            {
                case WaveKind.Fur: case WaveKind.Books: case WaveKind.Lasers: LibraryWave(kind,t);break;
                case WaveKind.Sunflowers: case WaveKind.Crossfire: case WaveKind.Ota: case WaveKind.StarRings: WaveFive(kind,t);break;
                default: WaveSix(kind,t);break;
            }
        }
        Respond(e);
        if(IsNight && t==CurrentWave.Beats-1 && NightBroken)NightWins++;
    }

    // Projectiles belong to one side only. A fighter catching her breath
    // cannot launch new shots. Shots already in flight keep travelling.
    void Respond(EncounterState e)
    {
        foreach(var r in runners)
        {
            if(r.Resting || !e.Squad.Contains(r.Id) || (LocalBeat+r.Id)%4!=0)continue;
            WaveMob? target=null;
            float best=float.MaxValue;
            foreach(var m in e.Live)
            {
                if(m.Hp<=0 || m.Pos.X<0 || m.Pos.X>width || m.Pos.Y<0 || m.Pos.Y>height) continue;
                float d=Vector2.DistanceSquared(m.Pos,r.Pos);
                if(d<best){best=d;target=m;}
            }
            if(target==null)continue;
            int id=r.Id;
            float speed=(id switch { 1=>154, 8=>114, 18=>130, 13=>76, _=>95 })*scale;
            var dir=target.Pos-r.Pos;
            if(id!=0 && id!=13)dir+=target.Delta*Min(5,dir.Length()/speed);
            if(dir.LengthSquared()<1)dir=-Vector2.UnitY;
            var v=Vector2.Normalize(dir)*speed;
            e.Shots.Add(new(id,r.Pos,v,0,target.Key));
            e.Launched++;
            e.FireAt[id]=Tick;
            if(Abs(v.X)>1)r.FaceLeft=v.X<0;
        }

        for(int j=e.Shots.Count-1;j>=0;j--)
        {
            var s=e.Shots[j];
            var v=s.Delta;
            if(s.Owner is 0 or 13 && e.Registry.TryGetValue(s.Target,out var aim) &&
                aim.LastTick==Tick && aim.KilledAt<0 && Vector2.DistanceSquared(s.Pos,aim.Pos)>1)
                v=Vector2.Normalize(aim.Pos-s.Pos)*v.Length();
            var next=s.Pos+v;
            int hit=-1;
            float nearest=float.PositiveInfinity;
            for(int i=0;i<e.Live.Count;i++)
            {
                var m=e.Live[i];
                if(m.Hp<=0)continue;
                float radius=(m.Night is {} boss ? 24*boss.Size*scale : m.Radius)+(s.Owner==18?18:8);
                float d=ClosestSquared(s.Pos-(m.Pos-m.Delta),next-m.Pos);
                float range=Vector2.DistanceSquared(s.Pos,m.Pos);
                if(d<=radius*radius && range<nearest){nearest=range;hit=i;}
            }
            if(hit>=0)
            {
                var m=e.Live[hit];
                e.Shots.RemoveAt(j);
                m.Flash=true;
                if(m.Night.HasValue)
                {
                    NightStrikes++; NightTotal++; NightLead=s.Owner;
                    var impact=s.Pos-m.Pos;
                    if(impact.LengthSquared()>1)impact=Vector2.Normalize(impact)*(24*scale);
                    Impact(m.Pos+impact,0xffe688,0);
                }
                else if(--m.Hp==0)
                {
                    m.KilledAt=Tick; m.FellTo=s.Owner;
                    e.Kills++; e.Live.RemoveAt(hit);
                    e.Blasts.Add(new(m.Kind,m.Pos,0));
                    if(CurrentWave.Kind==WaveKind.Fur && m.Kind==MobKind.Sunflower) bullets.Clear();
                }
            }
            else if(s.Age>32 || next.X<0 || next.X>width || next.Y<0 || next.Y>height)
                e.Shots.RemoveAt(j);
            else e.Shots[j]=s with {Pos=next,Delta=v,Age=s.Age+1};
        }
    }
}
