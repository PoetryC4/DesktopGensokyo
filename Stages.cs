using System.Text.Json;

// Timings refer to the same 100 ms beat as the figure. The anchor is the figure's
// foot point measured from the upper left of the independent overlay, in physical pixels.
sealed record Stage(int Width, int Height, int AnchorX, int AnchorY, string Body, string Light)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public int[]? X { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public int[]? Y { get; init; }
    public Point Shift(int beat, bool flip) => new((flip ? -1 : 1) * (X?[beat] ?? 0), Y?[beat] ?? 0);
    public const string Indices = "0123456789ABCDEF";
    public int Count => Indices.IndexOf(Light.Max()) + 1;
    public Point Anchor(bool flip) => new(flip ? Width - AnchorX : AnchorX, AnchorY);
    public void Validate(int id, Pose pose, string file)
    {
        int count = Sprites.CelCount(id, pose);
        // Bound a custom overlay before either GDI allocation or offset
        // arithmetic. In particular Abs(int.MinValue) overflows during entry.
        static bool InvalidShift(int[]? offsets) => offsets?.Any(v => v is < -32767 or > 32767) == true;
        if (Width is <= 0 or > 4096 || Height is <= 0 or > 4096 || (long)Width * Height > 4194304 ||
            InvalidShift(X) || InvalidShift(Y) || AnchorX < 0 || AnchorX > Width || AnchorY < 0 || AnchorY > Height ||
            Body == null || Light == null || Body.Length != Animations.Info(pose).Beats.Length || Light.Length != Body.Length ||
            (X != null && X.Length != Body.Length) || (Y != null && Y.Length != Body.Length) ||
            Body.Any(c => c != '-' && (c < '0' || c >= '0' + count)) ||
            Light.Any(c => c != '-' && !Indices.Contains(c)) || Count <= 0)
            throw new InvalidDataException("特效锚点或持帧表有误 " + file);
    }
}

readonly record struct Drawing(Bitmap Body, Bitmap? Overlay, Point Anchor, Point Shift = default)
{
    public Rectangle Canvas(Point feet) => new(feet.X - Anchor.X, feet.Y - Anchor.Y, Overlay?.Width ?? 0, Overlay?.Height ?? 0);

    // Ease the visible figure in from a screen edge only while the solo
    // opens. The logical landing site stays put. The hitbox follows her.
    public Point FitSolo(Point feet, Rectangle area, int beat, int length)
    {
        var rect = Canvas(feet);
        int roomX = area.Width - rect.Width, roomY = area.Height - rect.Height;
        int t = Math.Min(5, Math.Min(beat, length - 1 - beat));
        double ease = t * t * (15 - 2 * t) / 125.0;
        int Snap(int start, int room, int pos) => room < 0 ? 0 :
            2 * (int)Math.Round((Math.Clamp(pos, start, start + room) - pos) * ease / 2);
        return new(feet.X + Snap(area.X, roomX, rect.X), feet.Y + Snap(area.Y, roomY, rect.Y));
    }
}

static class Stages
{
    internal static readonly Bitmap Empty = new(72, 88);
    // The full gallery would exceed 1 GB decoded in both directions. Keep
    // compressed originals, and only retain recently used cels on the UI thread.
    const int Budget = 128;
    static readonly Queue<(Animation Owner, int Slot)> recent = new();
    sealed class Animation(Stage track, string folder, int id, Pose pose)
    {
        public readonly Stage Track = track;
        readonly byte[]?[] png = new byte[track.Count][];
        readonly Bitmap?[] cache = new Bitmap?[2 * track.Count];
        public Bitmap Get(int index, bool flip)
        {
            int slot = 2 * index + (flip ? 1 : 0);
            if (cache[slot] is Bitmap hit) return hit;
            Bitmap decoded;
            try
            {
                string path = FxFile(folder,index);
                var bytes = png[index] ??= File.ReadAllBytes(path);
                decoded = Sprites.Decode(bytes, new Size(Track.Width,Track.Height),path);
            }
            catch (Exception e) when (Sprites.CanRecover(e))
            {
                Sprites.Replaced(FxFile(folder,index));
                decoded = StageArt.Paint(Track,id,pose,index);
            }
            if (flip) decoded.RotateFlip(RotateFlipType.RotateNoneFlipX);
            cache[slot] = decoded;
            recent.Enqueue((this, slot));
            while (recent.Count > Budget)
            {
                var (owner, key) = recent.Dequeue();
                var old = owner.cache[key]!;
                // A window may be waiting on WM_PAINT for an earlier frame.
                if (Application.OpenForms.OfType<LightWindow>().Any(w => w.Holds(old)))
                {
                    recent.Enqueue((owner, key));
                    continue;
                }
                old.Dispose();
                owner.cache[key] = null;
            }
            return decoded;
        }
    }
    static readonly Dictionary<(int, Pose), Animation?> library = new();
    internal static string Folder(int id, Pose p) => Path.Combine("Sprites", Roster.Keys[id], p.ToString());
    internal static string FxFile(string folder, int index) => Path.Combine(folder, "fx", $"{index:00}.png");
    internal static Stage? Read(int id, string folder, Pose pose)
    {
        string file = Path.Combine(folder, "fx.json");
        if (!File.Exists(file) && !StageArt.Tracks.ContainsKey((id,pose))) return null;
        var track = JsonSerializer.Deserialize<Stage>(File.ReadAllText(file)) ?? throw new InvalidDataException(file);
        track.Validate(id, pose, file);
        return track;
    }
    // Cache absent effects too. Most poses have no fx.json, and both
    // placement and drawing consult the same timeline on the UI thread.
    static Animation? Find(int id, Pose pose)
    {
        var key = (id,pose);
        if (library.TryGetValue(key, out var cached)) return cached;
        string folder = Path.Combine(AppContext.BaseDirectory, Folder(id,pose));
        try
        {
            var track = Read(id,folder,pose);
            return library[key] = track == null ? null : new Animation(track,folder,id,pose);
        }
        catch (Exception e) when (Sprites.CanRecover(e))
        {
            Sprites.Replaced(Path.Combine(folder,"fx.json"));
            return library[key] = StageArt.Tracks.TryGetValue(key, out var original)
                ? new Animation(original,folder,id,pose) : null;
        }
    }

    public static void Load()
    {
        foreach (int id in Roster.Ids) foreach (var pose in Animations.Poses)
            if (Find(id,pose) is { } animation)
                for (int j=0; j<animation.Track.Count; j++) animation.Get(j,false);
    }

    public static int HorizontalReach(int id, Pose p)
    {
        if (Find(id,p) is not { } a || a.Track.X == null) return 0;
        return a.Track.X.MaxBy(x => Math.Abs(x));
    }
    public static Drawing Sample(int id, Pose p, int bodyIndex, double age, bool flip, bool shared = false)
    {
        if (shared || Find(id,p) is not { } a)
            return new(Sprites.Frame(id, p, bodyIndex, flip), null, default,
                new Point(0,Gestures.RoundLift(id,p,bodyIndex)));
        // Both tracks restart on the same beat for each ambient cycle.
        int beat = Animations.Beat(p, age);
        var shift = a.Track.Shift(beat, flip);
        int cel = a.Track.Body[beat] - '0';
        var body = cel < 0 ? Empty : Sprites.Frame(id, p, cel, flip);
        int index = Stage.Indices.IndexOf(a.Track.Light[beat]);
        if (index < 0) return new(body, null, default, shift);
        return new(body, a.Get(index, flip), a.Track.Anchor(flip), shift);
    }
    public static void Export()
    {
        foreach (var ((id, p), stage) in StageArt.Tracks)
        {
            string folder = Folder(id, p);
            stage.Validate(id, p, folder);
            Directory.CreateDirectory(Path.Combine(folder, "fx"));
            File.WriteAllText(Path.Combine(folder, "fx.json"), JsonSerializer.Serialize(stage, new JsonSerializerOptions { WriteIndented = true }));
            for (int j = 0; j < stage.Count; j++)
            {
                using var b = StageArt.Paint(stage, id, p, j);
                b.Save(FxFile(folder, j), System.Drawing.Imaging.ImageFormat.Png);
            }
        }
    }
    public static object? Preview(int id, Pose pose)
    {
        string folder = Folder(id, pose);
        var stage = Read(id, folder, pose);
        if (stage == null) return null;
        return new { stage, layers = Enumerable.Range(0, stage.Count).Select(j => "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(FxFile(folder, j)))) };
    }
}

// A separate owned, click-through layer keeps the original 72x88 mouse target intact.
sealed class LightWindow : Glass
{
    Bitmap? image;
    Point shift;
    protected override CreateParams CreateParams
    {
        get { var p = base.CreateParams; p.ExStyle |= 0x20; return p; }
    }
    internal bool ClickThrough => (CreateParams.ExStyle & 0x20) != 0;
    internal bool Holds(Bitmap bitmap) => image == bitmap;
    public void Display(Pet owner, Drawing drawing, Point feet, Rectangle workArea)
    {
        var canvas = drawing.Canvas(feet);
        var crop = Rectangle.Intersect(canvas, workArea);
        if (drawing.Overlay == null || crop.Width <= 0 || crop.Height <= 0) { Hide(); return; }
        var offset = new Point(canvas.X - crop.X, canvas.Y - crop.Y);
        if (image != drawing.Overlay || shift != offset || Size != crop.Size)
        {
            image = drawing.Overlay;
            shift = offset;
            Invalidate();
        }
        if (Bounds != crop) Bounds = crop;
        if (!Visible) Show(owner);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if (image != null) PaintPixels(e.Graphics, image, shift);
    }
}
