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
    public int Count => Light.Max() - '0' + 1;
    public Point Anchor(bool flip) => new(flip ? Width - AnchorX : AnchorX, AnchorY);
    public void Validate(int id, Pose pose, string file)
    {
        int count = Sprites.CelCount(id, pose);
        if (Width <= 0 || Height <= 0 || AnchorX < 0 || AnchorX > Width || AnchorY < 0 || AnchorY > Height ||
            Body == null || Light == null || Body.Length != Animations.Info(pose).Beats.Length || Light.Length != Body.Length ||
            (X != null && X.Length != Body.Length) || (Y != null && Y.Length != Body.Length) ||
            Body.Any(c => c != '-' && (c < '0' || c >= '0' + count)) ||
            Light.Any(c => c != '-' && !char.IsAsciiDigit(c)) || Count <= 0)
            throw new InvalidDataException("特效锚点或持帧表有误 " + file);
    }
}

readonly record struct Drawing(Bitmap Body, Bitmap? Overlay, Point Anchor, Point Shift = default)
{
    public Rectangle Canvas(Point feet) => new(feet.X - Anchor.X, feet.Y - Anchor.Y, Overlay?.Width ?? 0, Overlay?.Height ?? 0);
}

static class Stages
{
    static readonly Bitmap empty = new(72, 88);
    sealed record Animation(Stage Track, Bitmap[] Right, Bitmap?[] Left);
    static readonly Dictionary<(int, Pose), Animation> library = new();
    static string Folder(int id, Pose p) => Path.Combine("Sprites", Roster.Keys[id], p.ToString());
    static string FxFile(string folder, int index) => Path.Combine(folder, "fx", $"{index:00}.png");
    static Stage? Read(int id, string folder, Pose pose)
    {
        string file = Path.Combine(folder, "fx.json");
        if (!File.Exists(file)) return null;
        var track = JsonSerializer.Deserialize<Stage>(File.ReadAllText(file)) ?? throw new InvalidDataException(file);
        track.Validate(id, pose, file);
        return track;
    }
    public static void Load()
    {
        foreach (int id in Roster.Ids) foreach (var pose in Animations.Poses)
        {
            string folder = Path.Combine(AppContext.BaseDirectory, Folder(id, pose));
            var track = Read(id, folder, pose);
            if (track == null) continue;
            var frames = new Bitmap[track.Count];
            for (int j = 0; j < frames.Length; j++)
            {
                string file = FxFile(folder, j);
                using var image = new Bitmap(file);
                if (image.Width != track.Width || image.Height != track.Height)
                    throw new InvalidDataException($"特效画布尺寸应为 {track.Width} × {track.Height}  {file}");
                frames[j] = new Bitmap(image);
            }
            library.Add((id, pose), new(track, frames, new Bitmap?[track.Count]));
        }
    }

    public static int HorizontalReach(int id, Pose p)
    {
        if (!library.TryGetValue((id, p), out var a) || a.Track.X == null) return 0;
        return a.Track.X.MaxBy(x => Math.Abs(x));
    }
    public static Drawing Sample(int id, Pose p, int bodyIndex, double age, bool flip)
    {
        if (!library.TryGetValue((id, p), out var a))
            return new(Sprites.Frame(id, p, bodyIndex, flip), null, default);
        // Both tracks restart on the same beat for each ambient cycle.
        int beat = Animations.Beat(p, age);
        var shift = a.Track.Shift(beat, flip);
        int cel = a.Track.Body[beat] - '0';
        var body = cel < 0 ? empty : Sprites.Frame(id, p, cel, flip);
        int index = a.Track.Light[beat] - '0';
        if (index < 0) return new(body, null, default, shift);
        Bitmap image = a.Right[index];
        if (flip)
        {
            if (a.Left[index] == null)
            {
                var mirror = (Bitmap)image.Clone();
                mirror.RotateFlip(RotateFlipType.RotateNoneFlipX);
                a.Left[index] = mirror;
            }
            image = a.Left[index]!;
        }
        return new(body, image, a.Track.Anchor(flip), shift);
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
