// Export only. Coordinates are logical 2px cells relative to the figure centre.
// All arcs, glints and silhouettes are rasterised once into held PNGs.
static partial class StageArt
{
    static Stage Track(int w, int h, int x, int y, string bodies, params int[] holds)
    {
        string body = "0", light = "-";
        for (int i = 0; i < holds.Length; i++)
        {
            body += new string(bodies[i], holds[i]);
            light += new string((char)('0' + i), holds[i]);
        }
        return new(w, h, x, y, body + "22", light + "--");
    }
    public static readonly Dictionary<(int, Pose), Stage> Tracks = new()
    {
        [(0, Pose.Special)] = Track(216, 160, 94, 124, "00111222", 3, 2, 2, 2, 2, 2, 2, 3),
        [(1, Pose.Special)] = Track(224, 128, 52, 108, "00011122", 3, 2, 2, 1, 3, 2, 2, 3),
        [(4, Pose.Skill)] = Track(192, 176, 96, 132, "00111222", 2, 2, 2, 2, 2, 1, 2, 2),
        [(5, Pose.Treasure)] = Track(226, 168, 74, 128, "00112222", 2, 2, 2, 2, 1, 2, 2, 2),
        [(7, Pose.Special)] = Track(200, 184, 100, 136, "00111122", 3, 2, 2, 2, 2, 2, 2, 3),
        [(8, Pose.Trick)] = Track(224, 220, 112, 154, "00111122", 3, 2, 2, 4, 2, 2, 3, 3),
        [(10, Pose.Trick)] = Track(252, 176, 80, 132, "00112222", 4, 3, 2, 1, 2, 3, 3, 3)
    };
    public static Bitmap Paint(Stage stage, int id, Pose pose, int f)
    {
        var ink = new Ink(stage, f);
        if (id >= 22)
        {
            ink.MoonScene(id, pose);
            return ink.Image;
        }
        if (id >= 11)
        {
            ink.Spring(id, pose);
            return ink.Image;
        }
        if (pose is Pose.Arrive or Pose.Depart)
        {
            ink.Visit(id, pose == Pose.Arrive);
            return ink.Image;
        }
        switch (id)
        {
            case 0: ink.Paper(); break;
            case 1: ink.Spark(); break;
            case 4: ink.Frost(); break;
            case 5: ink.Lotus(); break;
            case 7: ink.Planets(); break;
            case 8: ink.Clock(); break;
            case 10: ink.Prism(); break;
            default: throw new ArgumentOutOfRangeException(nameof(id));
        }
        return ink.Image;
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
        void Dust(int x, int y, int amount, int radius, int c)
        {
            for (int i = 0; i < amount; i++)
            {
                double angle = i * 137 + 14, d = radius * (.60 + .04 * (i % 11));
                int u = x + R(Cos(angle) * d), v = y + R(Sin(angle) * d * .84);
                if (Math.Abs(u) < 15 && Math.Abs(v) < 21) continue;
                Star(u, v, (i + f) % 6 == 0 ? 2 : (i + f) % 3 == 0 ? 1 : 0, i % 2 == 0 ? c : Cream);
            }
        }

        public void Spark()
        {
            // A pinpoint of light swells inside two elliptical seals; the core outruns the rings.
            if (f < 3)
            {
                for (int i = 0; i < 6; i++)
                {
                    int a = 60 * i + f * 17, d = 16 - 4 * f;
                    int x = 12 + R(Cos(a) * d), y = -2 + R(Sin(a) * d);
                    if (x < 10) continue;
                    Line(x, y, 12 + R(Cos(a) * (d - 3)), -2 + R(Sin(a) * (d - 3)), i % 2 == 0 ? Cyan : Gold);
                    Star(x, y, 1, i % 2 == 0 ? Ice : Gold);
                }
                Star(11, -2, f + 1, Gold);
                if (f >= 1) Arc(17, -2, 2 + f, 5 + f * 3, 0, 360, Cyan);
                return;
            }
            if (f <= 5)
            {
                int end = f == 3 ? 43 : f == 4 ? 76 : 81;
                int width = f == 4 ? 10 : f == 3 ? 4 : 5;
                for (int x = 11; x <= end; x++)
                {
                    int r = Math.Max(0, Math.Min(end - x, R(width * (.25 + .75 * (x - 11) / (end - 11.0)))));
                    int y = -2 - (x - 11) / 12;
                    for (int k = -r; k <= r; k++)
                    {
                        int edge = r - Math.Abs(k);
                        Dot(x, y + k, edge == 0 ? Blue : edge == 1 ? Cyan : edge == 2 ? Ice : k < -r / 3 ? Cream : White);
                    }
                }
                for (int i = 0; i < 9; i++)
                {
                    int x = 19 + (i * 17 + f * 9) % (end - 21), y = -2 - (x - 11) / 12 + (i % 2 == 0 ? 1 : -1) * (width + 3 + i % 5);
                    Line(x, y, Math.Min(x + 3 + i % 8, 82), y - 1, i % 3 == 0 ? Gold : Cyan);
                    if (i % 2 == 1) Star(x, y, 2, Cream);
                }
                for (int j = 0; j < 2; j++)
                {
                    int x = 18 + j * 14 + (f - 3) * 3, y = -2 - j;
                    Arc(x, y, 4 + j, 10 + 2 * j, 0, 360, j == 0 ? Gold : Blue);
                    Arc(x + 1, y, 4 + j, 10 + 2 * j, 15, 260, j == 0 ? Cream : Cyan);
                    for (int i = 0; i < 4; i++) Star(x + R(5 * Cos(i * 90)), y + R((10 + 2 * j) * Sin(i * 90)), 1, White);
                }
                Star(end - 2, -2 - (end - 11) / 12, 4, Gold);
                return;
            }
            for (int j = 0; j < 14; j++)
            {
                int x = 16 + (j * 17 + f * 4) % 64, y = -2 - x / 12 + (j * 7 % 19) - 9;
                if (f == 6) Line(x, y, x + 3 + j % 4, y, j % 2 == 0 ? Ice : Gold);
                if (f == 6 || j % 3 != 0) Star(x, y, j % 3, j % 2 == 0 ? Cyan : Gold);
            }
        }

        public void Prism()
        {
            // The ruby hangs for a beat, splinters into a hot rosette, then showers coloured glass.
            int x = 36, y = -4;
            if (f < 3)
            {
                x = 17 + f * 9;
                Gem(x, y, 4 + f, Rose);
                for (int j = 0; j < 4; j++) Star(x + R(9 * Cos(90 * j + f * 32)), y + R(9 * Sin(90 * j + f * 32)), 1, Pink);
                if (f == 2) { Arc(x, y, 10, 10, 0, 360, Rose); Star(x, y, 7, Cream); }
                return;
            }
            int radius = new[] { 0, 0, 0, 19, 30, 37, 40, 41 }[f];
            if (f <= 5)
            {
                int r = f == 3 ? 18 : f == 4 ? 25 : 15;
                for (int a = 0; a < 360; a++)
                {
                    double spoke = .65 + .22 * Cos(a * 9) + .14 * Sin(a * 17);
                    for (int k = 0; k <= R(r * spoke); k++)
                    {
                        if (f == 5 && k < 9) continue;
                        double v = k / (r * spoke);
                        int color = v > .91 ? Ruby : v > .73 ? Red : v > .56 ? Amber : v > .43 ? Gold : v > .34 ? Cream : White;
                        int u = x + R(k * Cos(a)), v2 = y + R(k * Sin(a));
                        if (u >= 13) Dot(u, v2, color);
                    }
                }
                Arc(x, y, radius, R(radius * .53), -80, 121, Pink);
                Arc(x, y, radius, R(radius * .53), -72, 77, White);
                if (f < 5) Star(x, y, r + 3, Cream);
            }
            for (int j = 0; j < 16; j++)
            {
                int a = j * 23 + 7;
                double d = radius * (.78 + .1 * (j % 3));
                int u = x + R(d * Cos(a)), v = y + R(d * .85 * Sin(a)) + (f - 4) * (f - 4) / 2;
                if (u < 15) continue;
                int c = Spectrum[j % 7];
                if (f <= 5) Line(u, v, u - R(7 * Cos(a)), v - R(7 * Sin(a)), c);
                if (f == 7) { if (j % 2 == 0) Star(u, v, 1, c); }
                else Gem(u, v, j % 2 == 0 ? 3 : 2, c);
            }
            Dust(x, y, f == 7 ? 8 : 20, radius + 3, Rose);
        }

        public void Clock()
        {
            // Twelve silver petals form a pocket-watch dial and hang motionless at the third exposure.
            int radius = new[] { 23, 27, 32, 34, 34, 39, 44, 46 }[f];
            if (f < 6)
            {
                int span = f == 0 ? 65 : f == 1 ? 135 : 180;
                Arc(0, 0, 27, 27, 90 - span, 90 + span, Blue);
                Arc(0, 0, 27, 27, 270 - span, 270 + span, Cyan);
                Arc(0, 0, 29, 29, 0, 360, Ice, 6);
                for (int j = 0; j < 12; j++)
                {
                    var a = j * 30 - 90;
                    Line(R(24 * Cos(a)), R(24 * Sin(a)), R(28 * Cos(a)), R(28 * Sin(a)), j % 3 == 0 ? Gold : White);
                }
            }
            for (int j = 0; j < 12; j++)
            {
                double a = j * 30 - 90 + (f < 3 ? (3 - f) * 13 : f > 4 ? (f - 4) * 6 : 0);
                if (f < 2 && j % 3 > f) continue;
                if (f == 7) { Star(R(43 * Cos(a)), R(43 * Sin(a)), j % 3, Ice); continue; }
                if (f > 3) Line(R(30 * Cos(a)), R(30 * Sin(a)), R((radius - 2) * Cos(a)), R((radius - 2) * Sin(a)), f == 4 ? Cyan : Blue);
                // Indexed artwork for the decorative silver motif. The highlights travel around the dial.
                string[] shape = [".D...", ".DW..", ".DD..", "..b..", "bGGGb", ".DWW.", ".DcWW", ".DbWW", ".DcWW", ".DcW.", "..WW.", "..W..", "..W.."];
                double turn = a + (f == 0 ? 68 : f == 1 ? 32 : f == 2 ? 16 : 0);
                for (int v = 0; v < shape.Length; v++) for (int u = 0; u < 5; u++)
                {
                    char k = shape[v][u]; if (k == '.') continue;
                    int x = R(radius * Cos(a) + (v - 5) * Cos(turn) - (u - 2) * Sin(turn));
                    int y = R(radius * Sin(a) + (v - 5) * Sin(turn) + (u - 2) * Cos(turn));
                    Dot(x, y, k switch { 'D' => Navy, 'b' => Blue, 'G' => Gold, 'c' => Cyan, _ => White });
                }
                if ((j + f) % 3 == 0) Star(R((radius + 4) * Cos(a)), R((radius + 4) * Sin(a)), 2, Ice);
            }
        }

        public void Paper()
        {
            int angle = -156 + f * 30;
            for (int i = 0; i < 6; i++)
            {
                int a = angle - i * 31;
                int rx = 25 + i * 2, ry = 26 + i;
                int x = 5 + R(rx * Cos(a)), y = R(ry * Sin(a));
                if (i > f || f - i > 4) continue;
                Arc(5, 0, rx, ry, a - 20, a - 5, i % 2 == 0 ? Rose : Cream);
                // Little paper seals with vermilion characters.
                for (int v = -4; v <= 4; v++) for (int u = -2; u <= 2; u++)
                {
                    int c = Math.Abs(v) == 4 || Math.Abs(u) == 2 ? Ruby : White;
                    if ((u == 0 && Math.Abs(v) <= 2) || v == -1) c = Red;
                    Dot(x + R(u * Cos(a) - v * Sin(a)), y + R(u * Sin(a) + v * Cos(a)), c);
                }
                Star(x + 4, y - 3, 1, Gold);
            }
            Dust(4, 0, 8, 30 + f, Rose);
        }
        public void Frost()
        {
            int r = 21 + f * 2;
            for (int i = 0; i < 6; i++)
            {
                int a = 60 * i + f * 12, x = R(r * Cos(a)), y = R(r * Sin(a));
                if (f < 6) Arc(0, 0, r, r, a - 34, a - 5, Blue);
                if (f == 7) { Star(x, y, 2, Ice); continue; }
                for (int j = 0; j < 6; j++)
                {
                    int theta = 60 * j + f * 9;
                    int u = x + R(5 * Cos(theta)), v = y + R(5 * Sin(theta));
                    Line(x, y, u, v, j % 2 == 0 ? Cyan : Ice);
                    Dot(u, v, White);
                    for (int k = -1; k <= 1; k += 2)
                        Dot(x + R(3 * Cos(theta) + 2 * Cos(theta + 45 * k)), y + R(3 * Sin(theta) + 2 * Sin(theta + 45 * k)), Ice);
                }
                Star(x, y, 1, White);
            }
            Dust(0, 0, 15, 41, Cyan);
        }
        public void Lotus()
        {
            int x = 15 + f * 4, y = 7;
            int r = new[] { 6, 10, 14, 18, 24, 25, 26, 27 }[f];
            for (int i = 0; i < 7; i++)
            {
                int a = -162 + i * 24;
                int col = Spectrum[i];
                for (int j = 0; j <= r; j++)
                {
                    double w = Sin(180.0 * j / r) * r * .16;
                    int u = x + R(j * Cos(a)), v = y + R(j * Sin(a));
                    if (f == 7 || (f == 6 && j < r / 2)) continue;
                    for (int k = -1; k <= 1; k += 2) Dot(u + R(k * w * Sin(a)), v - R(k * w * Cos(a)), col);
                    if (f < 5) Dot(u, v, Cream);
                }
                Star(x + R(r * Cos(a)), y + R(r * Sin(a)), f == 7 ? 1 : 2, col);
            }
            if (f < 7) Arc(x, y, r, 3, 0, 360, Gold);
            Dust(x, y, 8, r + 4, Gold);
        }
        public void Planets()
        {
            int radius = new[] { 23, 27, 30, 34, 35, 33, 30, 26 }[f];
            int spin = f * 11;
            for (int i = 0; i < 7; i++)
            {
                double a = spin + i * 360.0 / 7;
                int x = R(radius * Cos(a)), y = R(radius * Sin(a));
                if (f < 7)
                {
                    double b = a + 360.0 / 7;
                    Line(x, y, R(radius * Cos(b)), R(radius * Sin(b)), i % 2 == 0 ? Lilac : Purple);
                    Arc(0, 0, radius + 3, radius + 3, R(a) - 35, R(a), Pink);
                    for (int v = -3; v <= 3; v++)
                    {
                        int w = R(Math.Sqrt(10 - v * v));
                        Line(x - w, y + v, x + w, y + v, Spectrum[i]);
                    }
                    Dot(x - 1, y - 1, White); Dot(x, y - 2, White);
                }
                else Star(x, y, 2, Spectrum[i]);
            }
            Dust(0, 0, 12, radius + 6, Lilac);
        }
    }
}
