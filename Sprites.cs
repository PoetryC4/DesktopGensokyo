// Original 32x32 lantern spirits. Cache complete stills, including mirrored frames.
static class Sprites
{
    static readonly Dictionary<(int, int, int, bool), Bitmap> Cache = new();
    public static void Export()
    {
        Directory.CreateDirectory("Sprites");
        for (int k = 0; k < 3; k++)
        {
            string file = $"Sprites/{k}.png";
            if (File.Exists(file)) continue;
            using var sheet = new Bitmap(128, 160);
            using (var g = Graphics.FromImage(sheet))
                for (int row = 0; row < 5; row++)
                    for (int col = 0; col < 4; col++)
                        g.DrawImageUnscaled(Frame(k, row, col, false), 32 * col, 32 * row);
            sheet.Save(file, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    public static void Load()
    {
        for (int k = 0; k < 3; k++)
        {
            var file = Path.Combine(AppContext.BaseDirectory, "Sprites", $"{k}.png");
            if (!File.Exists(file)) continue;
            using var sheet = new Bitmap(file);
            if (sheet.Width != 128 || sheet.Height != 160) continue;
            for (int row = 0; row < 5; row++)
                for (int col = 0; col < 4; col++)
                    foreach (bool flip in new[] { false, true })
                    {
                        var b = sheet.Clone(new Rectangle(32 * col, 32 * row, 32, 32), System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                        if (flip) b.RotateFlip(RotateFlipType.RotateNoneFlipX);
                        Cache[(k, row, col, flip)] = b;
                    }
        }
    }
    public static Bitmap Frame(int kind, int pose, int phase, bool flip)
    {
        var key = (kind, pose, phase, flip);
        if (Cache.TryGetValue(key, out var ready)) return ready;
        var b = new Bitmap(32, 32);
        var ink = Color.FromArgb(42, 31, 65);
        var shade = Color.FromArgb(new[] { 0xAA3856, 0x286586, 0x7250A8 }[kind] | unchecked((int)0xff000000));
        var bright = Color.FromArgb(new[] { 0xFF7760, 0x42DCC4, 0xC699FF }[kind] | unchecked((int)0xff000000));
        var cream = Color.FromArgb(255, 237, 202);
        var gold = Color.FromArgb(255, 205, 80);
        int lift = pose == 1 ? phase % 2 : 0;
        void Box(int x, int y, int w, int h, Color c)
        {
            for (int i = x; i < x + w; i++)
                for (int j = y; j < y + h; j++)
                    if (i >= 0 && i < 32 && j >= lift && j - lift < 32)
                        b.SetPixel(flip ? 31 - i : i, j - lift, c);
        }
        void Tile(int x, int y, int w, int h, Color c)
        {
            Box(x + 1, y, w - 2, h, ink); Box(x, y + 1, w, h - 2, ink);
            Box(x + 1, y + 1, w - 2, h - 2, c);
        }
        int stride = pose == 1 ? new[] { -2, 0, 2, 0 }[phase] : 0;
        Tile(10 + stride, 28, 5, 4, shade); Tile(17 - stride, 28, 5, 4, shade);
        Tile(5, 14, 21, 14, shade);
        Tile(9, 21, 14, 9, bright); Box(11, 26, 10, 2, cream);
        int hand = pose == 2 ? 15 : pose == 3 ? 9 : pose == 4 ? 16 + phase : 22;
        Tile(5, hand, 5, 6, cream); Tile(22, hand, 5, 6, cream);
        Tile(6, 9, 20, 14, cream);
        Box(7, 11, 3, 8, shade); Box(23, 11, 2, 8, shade);
        Box(9, 12, 14, 2, shade); Box(11, 14, 3, 2, shade); Box(17, 14, 2, 1, shade);
        int eye = pose == 0 && phase == 3 ? 1 : 3;
        foreach (int x in new[] { 13, 20 }) Box(x, 19 - eye, 2, eye, ink);
        Box(11, 19, 2, 1, Color.Salmon); Box(22, 19, 2, 1, Color.Salmon);
        Box(16, 20, 2, pose == 2 ? 2 : 1, ink);
        Tile(7, 6, 18, 7, bright); Tile(4, 10, 24, 4, shade);
        Box(6, 11, 18, 1, bright); Box(10, 7, 5, 1, cream);
        Tile(17, 8, 5, 5, gold);
        if (kind == 0) { Tile(12, 2, 7, 6, bright); Box(14, 1, 2, 4, gold); }
        if (kind == 1) { Tile(8, 2, 8, 5, bright); Tile(16, 1, 7, 5, bright); Box(15, 4, 2, 4, ink); }
        if (kind == 2) { Tile(7, 2, 5, 7, shade); Tile(20, 2, 5, 7, shade); }
        if (pose == 4)
        {
            int x = 27, y = 5 + phase;
            Box(x - 2, y, 5, 1, gold); Box(x, y - 2, 1, 5, gold);
        }
        return Cache[key] = b;
    }
}
