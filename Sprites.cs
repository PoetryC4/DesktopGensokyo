using System.Text.Json;

// Each digit is a cel to hold for one 100 ms beat, independent of the paint rate.
static class Animations
{
    internal record Clip(string Name, string Beats, string Reimu = "", string Marisa = "");
    static readonly Dictionary<Pose, Clip> clips = new()
    {
        [Pose.Idle] = new("闲时", "0000000000000111111111000000000000000220000000000000011111100000000"),
        [Pose.Encore] = new("特别篇", "000112223344455566667788800"),
        [Pose.Yawn] = new("打哈欠", "001122333344455110"),
        [Pose.Stretch] = new("伸懒腰", "00112233334444322150"),
        [Pose.Hum] = new("哼歌", "00112233445533221100"),
        [Pose.Shiver] = new("搓手取暖", "00112234343234345510"),
        [Pose.Fan] = new("摇团扇", "00112343234323435510"),
        [Pose.Think] = new("托腮", "000000000000111111110000000000000002200000000000"),
        [Pose.Cruise] = new("侧飞", "01210121"),
        [Pose.Stand] = new("站立", "000000000011110000000000000000000020"),
        [Pose.Sit] = new("席地小憩", "00112233444444555555566555554444477777555555444445555588888888555544449933221100"),
        [Pose.Walk] = new("散步", "0123456701234567"),
        [Pose.Hover] = new("悬停", "00001111000011110002"),
        [Pose.Arrive] = new("现身", "000111122222"),
        [Pose.Depart] = new("离场", "000011112222"),
        [Pose.Skill] = new("拿手好戏", "000011122221112222"),
        [Pose.Flourish] = new("灵光一闪", "00000111222222111000"),
        [Pose.Rain] = new("听雨", "000111222333444555"),
        [Pose.Snow] = new("掌心初雪", "000011112222333344445555"),
        [Pose.Sun] = new("日光浴", "00011122233334444555"),
        [Pose.Breeze] = new("风起", "000111222333444555"),
        [Pose.Special] = new("专属", "000001112222200011222", "御币祓除", "八卦炉试运转"),
        [Pose.Trick] = new("小把戏", "000011112222111122220000", "颠阴阳玉", "帽子飞了"),
        [Pose.Treasure] = new("宝物", "000000111122222222", "赛钱入箱", "偷读魔导书"),
        [Pose.Dash] = new("冲刺", "0001122"),
        [Pose.Wave] = new("招手", "001122112210"),
        [Pose.Approach] = new("降落", "01210121"),
        [Pose.Land] = new("落座", "0122"),
        [Pose.Rest] = new("小憩", "00000111112222211111", "喝茶", "擦扫帚"),
        [Pose.Nap] = new("打盹", "00000111112222211111"),
        [Pose.Launch] = new("起飞", "001122"),
        [Pose.Grab] = new("拎起", "00011221"),
        [Pose.Swing] = new("挣扎", "0121"),
        [Pose.Look] = new("低头", "012"),
        [Pose.Shock] = new("惊讶", "01122"),
        [Pose.Fall] = new("下坠", "0121"),
        [Pose.Toss] = new("抛出", "0121"),
        [Pose.Recover] = new("恢复", "001122"),
        [Pose.Winded] = new("累坏了", "001122233344433344455566"),
        [Pose.Cheer] = new("无伤庆祝", "001122333444332234445566")
    };
    public static readonly Pose[] Solos = [Pose.Special, Pose.Trick, Pose.Treasure, Pose.Skill, Pose.Flourish];
    public static bool Solo(Pose pose) => pose is Pose.Special or Pose.Trick or Pose.Treasure or Pose.Skill or Pose.Flourish;

    // Keep the short, shared-scene cues on the original score. A solo has
    // sixteen drawings, with extra time for the anticipation and the reveal.
    static readonly Dictionary<Pose, string> cues = Solos.ToDictionary(p => p, p => clips[p].Beats);
    static Animations()
    {
        foreach (var p in Solos) clips[p] = clips[p] with { Beats = Hold("0001111222222110") };
    }
    public static string Hold(string keys)
    {
        if (keys.Length != 16) throw new InvalidDataException($"Expected sixteen keys, got {keys}");
        int[] ticks = [2,2,2,1,2,2,2,2,3,2,2,2,1,1,2,2];
        return string.Concat(keys.Select((c, i) => new string(c, ticks[i])));
    }
    public static string Cue(Pose pose) => cues.TryGetValue(pose, out var sequence) ? sequence : Info(pose).Beats;
    public static int CueFrame(Pose pose, double age, int kind)
    {
        if (!Solo(pose)) return Frame(pose, age, kind);
        var cue = Cue(pose);
        return cue[(int)(age * 10 + 1e-7) % cue.Length] - '0';
    }
    public static IEnumerable<Pose> Poses => clips.Keys;
    public static Clip Info(Pose p) => clips[p];
    public static double Duration(Pose p) => Info(p).Beats.Length * .1;
    public static int Beat(Pose p, double age)
    {
        var beats = Info(p).Beats;
        int index = (int)(age * 10 + 1e-7);
        if (p is Pose.Arrive or Pose.Depart or Pose.Land or Pose.Look or Pose.Shock or Pose.Launch or Pose.Recover or Pose.Dash)
            index = Math.Min(index, beats.Length - 1);
        return index % beats.Length;
    }
    // Keep the shared nod and blink. Only the open-eyed holds get tail cels.
    const string ChenIdle = "0000334444333111111111005556666655500220003344433300011111105566655";
    public static string Sequence(int kind, Pose p) => (kind,p) switch
    {
        (CastArt.Chen,Pose.Idle) => ChenIdle,
        (30,Pose.Trick) => Hold("0000111222222222"), // stay alight after rebirth
        _ => Info(p).Beats
    };
    public static int Frame(Pose p, double age, int kind) => Sequence(kind, p)[Beat(p, age)] - '0';
}

static class Sprites
{
    // The last four sitting cels are conversational gestures outside the solo loop.
    public static int CelCount(int kind, Pose pose) => pose==Pose.Sit ? 14 : Animations.Sequence(kind, pose).Max() - '0' + 1;
    // Keep the original bytes. Six windows can share one small decoded cache
    // even when the user steps through the full cast in the console.
    internal const int Budget = 384;
    readonly record struct Key(int Id, Pose State, int Cel, bool Flip);
    static readonly Dictionary<(int, Pose, int), byte[]> pngs = new();
    internal static int LoadedBodies => pngs.Count;
    // Live sessions can repaint a damaged individual cel from the original
    // pixel artwork. Tests always check the actual PNGs without this fallback.
    internal static bool AllowRecovery { get; set; }
    internal static bool CanRecover(Exception error) => AllowRecovery && IsAssetError(error);
    internal static bool IsAssetError(Exception error) =>
        error is IOException or InvalidDataException or ArgumentException or UnauthorizedAccessException
            or JsonException or System.Runtime.InteropServices.ExternalException;

    // Keep only distinct installation-relative names. No file contents,
    // desktop information or absolute paths are written to the archive.
    static readonly HashSet<string> replacements = new(StringComparer.OrdinalIgnoreCase);
    internal static IReadOnlyCollection<string> Replacements => replacements;
    internal static void Replaced(string path)
    {
        if (AllowRecovery) replacements.Add(Path.IsPathRooted(path)
            ? Path.GetRelativePath(AppContext.BaseDirectory,path) : path);
    }

    internal static Bitmap ReadOrDraw(string path, Size size, Func<Bitmap> paint)
    {
        try { return Decode(File.ReadAllBytes(path),size,path); }
        catch(Exception e) when(IsAssetError(e))
        {
            Replaced(path);
            return paint();
        }
    }

    internal static Bitmap Decode(byte[] bytes, Size size, string path)
    {
        using var stream = new MemoryStream(bytes, writable:false);
        using var source = new Bitmap(stream);
        if (source.Size != size) throw new InvalidDataException($"{path} expected {size.Width} × {size.Height}");
        return new Bitmap(source);
    }
    static readonly Dictionary<Key, (Bitmap Image, LinkedListNode<Key> Node)> frames = new();
    static readonly LinkedList<Key> recent = new();
    internal static int Decoded => frames.Count;
    internal static string PathOf(int kind, Pose pose, int frame) =>
        Path.Combine("Sprites", Roster.Keys[kind], pose.ToString(), $"{frame:00}.png");
    public static Bitmap Frame(int k, Pose state, int f, bool flip)
    {
        var key = new Key(k, state, f, flip);
        if (frames.TryGetValue(key, out var entry))
        {
            recent.Remove(entry.Node);
            recent.AddLast(entry.Node);
            return entry.Image;
        }
        Bitmap image;
        var address = (k, state, f);
        string path = Path.Combine(AppContext.BaseDirectory, PathOf(k, state, f));
        try
        {
            if (!pngs.TryGetValue(address, out var bytes)) bytes = File.ReadAllBytes(path);
            image = Decode(bytes, new Size(72,88), path);
            pngs[address] = bytes;
        }
        catch (Exception e) when (CanRecover(e))
        {
            Replaced(path);
            image = Effects.Paint(k, state, f);
        }
        if (flip) image.RotateFlip(RotateFlipType.RotateNoneFlipX);
        frames.Add(key, (image, recent.AddLast(key)));
        while (recent.Count > Budget)
        {
            var first = recent.First!;
            var old = frames[first.Value].Image;
            recent.RemoveFirst();
            // A window can still need its last image for a pending WM_PAINT.
            if (Application.OpenForms.OfType<Pet>().Any(p => p.Holds(old)))
            {
                recent.AddLast(first);
                continue;
            }
            frames.Remove(first.Value);
            old.Dispose();
        }
        return image;
    }
    // Only the offline full check deliberately walks the entire collection.
    public static void Load()
    {
        for (int k = 0; k < Roster.Count; k++)
            foreach (var pose in Animations.Poses)
                for (int f = 0; f < CelCount(k, pose); f++)
                    Frame(k, pose, f, false);
        Stages.Load();
        Props.Load();
    }
    public static void Export(bool seatsOnly = false, bool reactionsOnly = false)
    {
        var poses = reactionsOnly ? [Pose.Winded,Pose.Cheer] : seatsOnly ? [Pose.Sit] : Animations.Poses;
        for (int k = 0; k < Roster.Count; k++) foreach (var pose in poses) for (int f = 0; f < CelCount(k, pose); f++)
        {
            var file = PathOf(k, pose, f);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            using var cel = Effects.Paint(k, pose, f);
            cel.Save(file, System.Drawing.Imaging.ImageFormat.Png);
        }
        if (seatsOnly || reactionsOnly) return;
        Stages.Export();
        Props.Export();
        LinkTape.Export();
        Landmark.Export();
    }
    public static void Preview()
    {
        var clips = Animations.Poses.Select(p =>
        {
            var info = Animations.Info(p);
            return new
            {
                key = p.ToString(),
                label = info.Name,
                lift = p is Pose.Winded or Pose.Cheer ? Roster.Ids.Select(k =>
                    Enumerable.Range(0,CelCount(k,p)).Select(frame=>Gestures.RoundLift(k,p,frame))) : null,
                names = Roster.Ids.Select(k => Roster.Title(k, p)),
                effects = Roster.Ids.Select(k => Stages.Preview(k, p)),
                frames = Roster.Ids.Select(k => Enumerable.Range(0, CelCount(k, p)).Select(f =>
                    "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(PathOf(k, p, f))))),
                overrides = Roster.Ids.Where(k => Animations.Sequence(k,p) != info.Beats)
                    .ToDictionary(k => k, k => Animations.Sequence(k,p).Select(c => c - '0')),
                sequence = info.Beats.Select(c => c - '0')
            };
        });
        var scenes = Chase.All.Select(LinkTape.Preview);
        File.WriteAllText("Preview.html", File.ReadAllText("Preview.template.html")
            .Replace("__ROSTER__", JsonSerializer.Serialize(Roster.Names))
            .Replace("__KEYS__", JsonSerializer.Serialize(Roster.Keys))
            .Replace("__CHATS__", JsonSerializer.Serialize(ChatScore.Preview()))
            .Replace("__PLACES__", JsonSerializer.Serialize(Landmark.All.Select(l=>l.Preview())))
            .Replace("__SCENES__", JsonSerializer.Serialize(scenes))
            .Replace("__PROPS__", JsonSerializer.Serialize(new { pairs = Chase.Duets.Length, groups = Chase.Groups.Length }))
            .Replace("__CLIPS__", JsonSerializer.Serialize(clips)));
    }
}
