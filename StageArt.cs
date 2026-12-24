// Coordinates are logical 2px cells relative to the figure centre.
// Large stages are exported. Small shared conversation props also draw live.
static partial class StageArt
{
    public static readonly Dictionary<(int, Pose), Stage> Tracks = new();
    public static Bitmap Paint(Stage stage, int id, Pose pose, int f)
    {
        var ink = new Ink(stage, f);
        if (Animations.Solo(pose))
        {
            if (id == 10 && pose == Pose.Special) ink.Quartet();
            else if (id < 11) ink.GrandScarlet(id, pose);
            else if (id < 22) ink.GrandSpring(id, pose);
            else if (id < 31) ink.GrandNight(id, pose);
            else if (id < 44) ink.GrandMountain(id, pose);
            else if (id < 61) ink.GrandLotus(id,pose);
            else ink.GrandFinale(id,pose);
            return ink.Image;
        }
        if (pose == Pose.Encore)
        {
            ink.Personal(id);
            return ink.Image;
        }
        if (id >= 61)
        {
            ink.FinaleVisit(id,pose == Pose.Arrive);
            return ink.Image;
        }
        if (id >= 44)
        {
            ink.LotusVisit(id, pose == Pose.Arrive);
            return ink.Image;
        }
        if (id >= 31)
        {
            ink.NewVisit(id, pose == Pose.Arrive);
            return ink.Image;
        }
        if (id >= 22)
        {
            ink.NightVisit(id, pose == Pose.Arrive);
            return ink.Image;
        }
        if (id >= 11)
        {
            ink.SpringVisit(id, pose == Pose.Arrive);
            return ink.Image;
        }
        if (pose is Pose.Arrive or Pose.Depart)
        {
            ink.Visit(id, pose == Pose.Arrive);
            return ink.Image;
        }
        throw new ArgumentOutOfRangeException(nameof(pose));
    }

    const int White = 0xfffef9, Cream = 0xfff3b5, Gold = 0xffc445, Amber = 0xf4773b,
        Rose = 0xff7099, Red = 0xe13758, Ruby = 0xab285b, Pink = 0xffb8e4, Ice = 0xc6ffff,
        Mint = 0x77f8dc, Cyan = 0x52d9ff, Blue = 0x5086f6, Night = 0x454691, Purple = 0x9563e4,
        Lilac = 0xc99cff, Plum = 0x693b91, Navy = 0x253259;
    static readonly int[] Spectrum = [Rose, Amber, Gold, 0x83e99f, Cyan, Blue, Lilac];
    static int R(double number) => (int)Math.Round(number);
    static double Cos(double angle) => Math.Cos(angle * Math.PI / 180);
    static double Sin(double angle) => Math.Sin(angle * Math.PI / 180);
    sealed partial class Ink(Stage stage, int f)
    {
        public readonly Bitmap Image = new(stage.Width, stage.Height);
        void Dot(int x, int y, int rgb)
        {
            int u = stage.AnchorX + 2 * x, v = stage.AnchorY - 44 + 2 * y;
            if (u < 0 || u + 1 >= stage.Width || v < 0 || v + 1 >= stage.Height) return;
            var col = Color.FromArgb(255, Color.FromArgb(rgb));
            Image.SetPixel(u, v, col); Image.SetPixel(u + 1, v, col);
            Image.SetPixel(u, v + 1, col); Image.SetPixel(u + 1, v + 1, col);
        }
        void Line(int x, int y, int u, int v, int c)
        {
            int n = Math.Max(1, Math.Max(Math.Abs(x - u), Math.Abs(y - v)));
            for (int i = 0; i <= n; i++) Dot(x + R((u - x) * i / (double)n), y + R((v - y) * i / (double)n), c);
        }
        void Arc(int x, int y, int rx, int ry, int a, int end, int c, int step = 1)
        {
            for (int t = a; t <= end; t += step) Dot(x + R(rx * Cos(t)), y + R(ry * Sin(t)), c);
        }
        void Star(int x, int y, int size, int col)
        {
            if (size > 0)
            {
                int w = Math.Max(1, size - 1);
                Line(x - w, y, x + w, y, col); Line(x, y - size, x, y + size, col);
                if (size >= 3) for (int i = -1; i <= 1; i++) Line(x - 1, y + i, x + 1, y + i, White);
            }
            Dot(x, y, White);
        }
        void Gem(int x, int y, int size, int c)
        {
            for (int v = -size; v <= size; v++)
            {
                int r = (size - Math.Abs(v)) * 2 / 3;
                Line(x - r, y + v, x, y + v, c);
                Line(x, y + v, x + r, y + v, v < 0 ? White : c);
                if (r > 1) Dot(x - 1, y + v, Cream);
            }
            Dot(x, y, White);
        }

    }
}
