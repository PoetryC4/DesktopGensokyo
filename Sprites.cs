static class Sprites
{
    static readonly Bitmap[,,,] frames = new Bitmap[2, Enum.GetValues<Pose>().Length, 6, 2];
    static string Name(int k) => k == 0 ? "Reimu.png" : "Marisa.png";
    public static Bitmap Frame(int k, Pose state, int f, bool flip) => frames[k, (int)state, f, flip ? 1 : 0];
    public static void Load()
    {
        for (int k = 0; k < 2; k++)
        {
            using var sheet = new Bitmap(Path.Combine(AppContext.BaseDirectory, "Sprites", Name(k)));
            foreach (var state in Enum.GetValues<Pose>())
                for (int f = 0; f < 6; f++)
                    for (int flip = 0; flip < 2; flip++)
                    {
                        var b = sheet.Clone(new Rectangle(f * 72, (int)state * 88, 72, 88), System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                        if (flip == 1) b.RotateFlip(RotateFlipType.RotateNoneFlipX);
                        frames[k, (int)state, f, flip] = b;
                    }
        }
    }
    public static void Export()
    {
        Directory.CreateDirectory("Sprites");
        for (int k = 0; k < 2; k++)
        {
            using var sheet = new Bitmap(432, 88 * frames.GetLength(1));
            using (var g = Graphics.FromImage(sheet))
                foreach (var state in Enum.GetValues<Pose>())
                    for (int f = 0; f < 6; f++)
                    {
                        using var b = PixelArt.Paint(k == 1, state, f);
                        g.DrawImageUnscaled(b, f * 72, (int)state * 88);
                    }
            sheet.Save(Path.Combine("Sprites", Name(k)), System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}

