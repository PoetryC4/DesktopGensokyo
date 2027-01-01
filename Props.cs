// Small shared props are exported once, just like character cels.
static class Props
{
    static readonly Dictionary<(Accent, int, bool), Bitmap> frames = new();
    internal static IEnumerable<Accent> All => Enum.GetValues<Accent>().Where(a => a != Accent.None);
    // Most trails loop in three beats. Hand-offs and expressions have their
    // own exposure lengths, shared by export, playback and offline preview.
    internal static int Count(Accent a) => a switch
    {
        Accent.Notes or Accent.Fluster or Accent.TeaTray => 8,
        Accent.Stow or Accent.Fetch or Accent.Retrieve => 9,
        Accent.Smile => 10,
        Accent.HandBack => 12,
        Accent.Sip => 14,
        Accent.Seal => 16,
        Accent.Leaves or Accent.BatThought or Accent.ButterflyThought or Accent.PotionThought => 6,
        Accent.Sigh => 7,
        _ => 3
    };
    internal static string FileName(Accent a, int f) => Path.Combine("Sprites", "Ensemble", a.ToString(), $"{f:00}.png");
    internal static readonly Stage Canvas = new(176, 132, 104, 110, "000", "012");
    public static void Export()
    {
        foreach (var a in All) for (int f = 0; f < Count(a); f++)
        {
            string file = FileName(a, f);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            using var image = StageArt.Prop(a, f);
            image.Save(file, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    static Bitmap Get(Accent a,int f,bool flip)
    {
        if (frames.TryGetValue((a,f,flip),out var image)) return image;
        string path = Path.Combine(AppContext.BaseDirectory, FileName(a,f));
        try
        {
            image = Sprites.Decode(File.ReadAllBytes(path),new Size(Canvas.Width,Canvas.Height),path);
        }
        catch (Exception e) when (Sprites.CanRecover(e))
        {
            Sprites.Replaced(path);
            image = StageArt.Prop(a,f);
        }
        frames[(a,f,false)] = image;
        var left = new Bitmap(image);
        left.RotateFlip(RotateFlipType.RotateNoneFlipX);
        frames[(a,f,true)] = left;
        return flip ? left : image;
    }
    public static void Load()
    {
        foreach (var a in All) for (int f = 0; f < Count(a); f++) Get(a,f,false);
    }
    public static Drawing Apply(Drawing drawing, Accent a, double age, bool flip)
    {
        var image = Get(a,(int)(age * 10 + 1e-7) % Count(a),flip);
        return drawing with { Overlay = image, Anchor = Canvas.Anchor(flip) };
    }
    public static object Preview() => new
    {
        canvas = Canvas,
        frames = All.ToDictionary(a => a.ToString(), a => Enumerable.Range(0, Count(a)).Select(f =>
            "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(FileName(a, f)))))
    };
}

static partial class StageArt
{
    public static Bitmap Prop(Accent a, int f)
    {
        var ink = new Ink(Props.Canvas, f);
        ink.FlightProp(a);
        return ink.Image;
    }
    sealed partial class Ink
    {
        public void FlightProp(Accent a)
        {
            int drift = 3 * f;
            if (a is Accent.Stars or Accent.Book or Accent.Wind or Accent.Sugar)
            {
                Line(-21 - drift, 7, -32 - drift, 7, a == Accent.Wind ? Ice : Gold);
                Line(-18 - drift, -5, -24 - drift, -5, White);
                Line(-26 - drift, 0, -38 - drift, 0, Lilac);
            }
            switch (a)
            {
                case Accent.Book:
                    Grimoire(10, 8 + f % 2);
                    Stamp(-27 - drift, -9 + f, ".swww", "wwww.", ".ws..");
                    break;
                case Accent.Wind:
                    Arc(-19 - drift, 14, 6, 3, 40, 210, Ice, 8);
                    Star(-36 - drift, -8, 1, Cyan); break;
                case Accent.Stars:
                    Star(-20 - drift, -8, 3, Gold); Star(-33 - drift, 12, 2, Ice); Star(-20, 11, 1, Rose); break;
                case Accent.Hearts:
                    for (int i = 0; i < 2; i++) Stamp(-22 - i * 13 - drift, -14 + i * 14 - f, ".RR.RR.", "RwRRRRR", "RRRRRRR", ".RRRRR.", "..rrr..", "...r...");
                    Star(-19, -19, 1, Silk); break;
                case Accent.Frost:
                    Line(-44, 21, 11, 21, Cyan); Line(-25 - drift, 20, 7, 20, Ice);
                    for (int i = 0; i < 3; i++) Gem(-17 - i * 10 - drift, 17 - i * 2, 2 + i % 2, Blue);
                    Snowflake(-22 - drift, 3, 4); break;
                case Accent.Watch:
                    Arc(0, 0, 26, 26, f * 40, 230 + f * 40, Ice, 5);
                    Arc(0, 0, 28, 28, 0, 360, Gold, 30);
                    for (int i = -1; i <= 1; i++)
                    {
                        Line(-34 + drift, i * 15, -12, i * 15, Cyan);
                        Line(12, i * 15, 24 + drift, i * 15, White);
                    }
                    Star(19, -17, 3, Gold); break;
                case Accent.Sugar:
                    Stamp(7, 5 - f % 2, "..ssssss.", ".swwwwwsi", "swwwwwsii", "swwwwwsii", "swwwwwsii", "swwwwwsic", "swwwwwsc.", ".iiiiic..");
                    Star(18, 4 - f, 2, Cream); break;
                case Accent.Alarm:
                    Stamp(13, -28 + (f == 1 ? 2 : 0), ".rrrr.", "rggggr", "rggggr", ".rggr.", ".rggr.", ".rggr.", "..rr..", "......", ".rggr.", "..rr..");
                    Line(20, -19, 23 + f, -23, Gold); Line(21, -16, 25, -17, White); break;
                default:
                    EnsembleProp(a); break;
            }
        }
    }
}
