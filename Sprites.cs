using System.Text.Json;

// Each digit is a cel to hold for one 100 ms beat, independent of the paint rate.
static class Animations
{
    internal record Clip(string Name, string Beats, string Reimu = "", string Marisa = "");
    static readonly Dictionary<Pose, Clip> clips = new()
    {
        [Pose.Idle] = new("闲时", "0000000000000111111111000000000000000220000000000000011111100000000"),
        [Pose.Think] = new("托腮", "000000000000111111110000000000000002200000000000"),
        [Pose.Cruise] = new("侧飞", "01210121"),
        [Pose.Stand] = new("站立", "000000000011110000000000000000000020"),
        [Pose.Walk] = new("散步", "0011221100112211"),
        [Pose.Hover] = new("悬停", "00001111000011110002"),
        [Pose.Arrive] = new("现身", "000111122222"),
        [Pose.Depart] = new("离场", "000011112222"),
        [Pose.Skill] = new("拿手好戏", "000011122221112222"),
        [Pose.Flourish] = new("灵光一闪", "00000111222222111000"),
        [Pose.Rain] = new("听雨", "000111222000111222"),
        [Pose.Snow] = new("初雪", "000011112222000011112222"),
        [Pose.Sun] = new("日光浴", "00000111112222211111"),
        [Pose.Breeze] = new("风起", "000111222000111222"),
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
        [Pose.Recover] = new("恢复", "001122")
    };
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
    public static string Sequence(int kind, Pose p) =>
        kind == CastArt.Chen && p == Pose.Idle ? ChenIdle : Info(p).Beats;
    public static int Frame(Pose p, double age, int kind) => Sequence(kind, p)[Beat(p, age)] - '0';
}

static class Sprites
{
    public static int CelCount(int kind, Pose pose) => Animations.Sequence(kind, pose).Max() - '0' + 1;
    static readonly Dictionary<(int, Pose, int, bool), Bitmap> frames = new();
    static string PathOf(int kind, Pose pose, int frame) =>
        Path.Combine("Sprites", Roster.Keys[kind], pose.ToString(), $"{frame:00}.png");
    public static Bitmap Frame(int k, Pose state, int f, bool flip)
    {
        if (frames.TryGetValue((k, state, f, flip), out var bitmap)) return bitmap;
        var mirror = (Bitmap)frames[(k, state, f, false)].Clone();
        mirror.RotateFlip(RotateFlipType.RotateNoneFlipX);
        frames.Add((k, state, f, true), mirror);
        return mirror;
    }
    public static void Load()
    {
        for (int k = 0; k < Roster.Count; k++) foreach (var pose in Animations.Poses) for (int f = 0; f < CelCount(k, pose); f++)
        {
            string name = Path.Combine(AppContext.BaseDirectory, PathOf(k, pose, f));
            using var png = new Bitmap(name);
            if (png.Width != 72 || png.Height != 88) throw new InvalidDataException(name + " expected 72 × 88");
            frames.Add((k, pose, f, false), new Bitmap(png));
        }
        Stages.Load();
        Props.Load();
    }
    public static void Export()
    {
        for (int k = 0; k < Roster.Count; k++) foreach (var pose in Animations.Poses) for (int f = 0; f < CelCount(k, pose); f++)
        {
            var file = PathOf(k, pose, f);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            using var cel = Effects.Paint(k, pose, f);
            cel.Save(file, System.Drawing.Imaging.ImageFormat.Png);
        }
        Stages.Export();
        Props.Export();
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
                names = Roster.Ids.Select(k => Roster.Title(k, p)),
                effects = Roster.Ids.Select(k => Stages.Preview(k, p)),
                frames = Roster.Ids.Select(k => Enumerable.Range(0, CelCount(k, p)).Select(f =>
                    "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(PathOf(k, p, f))))),
                overrides = Roster.Ids.Where(k => Animations.Sequence(k,p) != info.Beats)
                    .ToDictionary(k => k, k => Animations.Sequence(k,p).Select(c => c - '0')),
                sequence = info.Beats.Select(c => c - '0')
            };
        });
        var scenes = Chase.All.Select(s => new
        {
            s.Title,
            s.Command,
            s.Caption,
            s.Length,
            ids = s.Parts.Select(part => part.Id),
            tracks = s.Frames().Select((row, index) => row.Select(c => new
            {
                c.X,
                c.Y,
                c.Face,
                c.Beat,
                key = c.Pose.ToString(),
                fx = c.Fx.ToString(),
                frame = Animations.Frame(c.Pose, c.Beat * .1, s.Parts[index].Id)
            }))
        });
        File.WriteAllText("Preview.html", File.ReadAllText("Preview.template.html")
            .Replace("__ROSTER__", JsonSerializer.Serialize(Roster.Names))
            .Replace("__SCENES__", JsonSerializer.Serialize(scenes))
            .Replace("__PROPS__", JsonSerializer.Serialize(Props.Preview()))
            .Replace("__CLIPS__", JsonSerializer.Serialize(clips)));
    }
}
