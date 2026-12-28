using System.Collections.Concurrent;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

/// <summary>Opaque pixel effects only. The stage owns the transparent key and paints the actors afterwards.</summary>
internal static class PlayArt
{
    static Color Rgb(int rgb) => Color.FromArgb(unchecked((int)0xff000000) | rgb);
    static readonly Color Ink = Rgb(0x292339), Paper = Rgb(0xfff2d6), Gold = Rgb(0xffcf74),
        Scarlet = Rgb(0xb3393c), Mint = Rgb(0x8bf8db), White = Rgb(0xfffef8);

    sealed record Seal(int Sides, int Step, int Motif, int[] Colors)
    {
        public Color Tone(int i) => Rgb(Colors[i & 3]);
    }

    // Number of points, chord interval, orbiting motif, four tints shared by the spell and its warnings.
    static readonly Dictionary<int, Seal> Seals = new()
    {
        [0]  = new(8, 2, 2, [0xf53a50, 0x6299ff, 0xf79d30, 0xffc8ba]),
        [1]  = new(5, 2, 3, [0xffbf2c, 0xaa72ff, 0xf6649d, 0x84efff]),
        [4]  = new(6, 2, 4, [0x31cbff, 0x5478fb, 0x47e5cc, 0xc2faff]),
        [8]  = new(12, 1, 5,[0x83c9ea, 0x7164d6, 0xe94764, 0xe7e8ff]),
        [10] = new(8, 3, 1, [0xff3572, 0x9567ff, 0x38d6d0, 0xffcd58]),
        [18] = new(4, 1, 7, [0x21c197, 0x60bdee, 0xb5ea60, 0xadffe3]),
        [19] = new(5, 1, 6, [0xf781bb, 0xb172ec, 0x65c8ff, 0xffdeb9]),
        [88] = new(9, 2, 0, [0xfe4642, 0xff9438, 0xfa51b4, 0xffeb89])
    };

    // Reuse the eight motifs, with each guest's own ink and a lighter
    // secondary tint. Build these once rather than allocating per beat.
    static readonly Seal[] GuestSeals = Roster.Ids.Select(id =>
    {
        var seal = Seals[SpellBook.Pattern(id)];
        if (Seals.ContainsKey(id)) return seal;
        int ink = SpellBook.Accent(id);
        int light = ((ink & 0xfefefe) >> 1) + 0x7f7f7f;
        return seal with { Colors = [ink, seal.Colors[1], light, seal.Colors[3]] };
    }).ToArray();

    // Hand-pixelled masters facing right. Ink, shade, colour and light are separate runs
    // so one stamp can serve all four tints, with no interpolated or translucent pixels.
    static readonly string[][] Masters =
    [
        [ "...###...", ".##ooo##.", ".#o++oo#.", "#o+++oox#", "#oo++oox#",
          "#oooooxx#", ".#ooxxx#.", ".##xxx##.", "...###..." ],
        [ "....###....", "..##o+o##..", ".#oo++++o#.", "#xxooooooo#",
          ".#xxxxooo#.", "..##xxx##..", "....###...." ],
        [ "###########", "#xxoooooox#", "#o++o+++oo#", "#o+ooo+o+o#",
          "#o++o+++oo#", "#xxoooooox#", "###########" ],
        [ ".....#.....", "....#o#....", "....#+#....", "####o+o####", "#oo+++++oo#",
          ".#xo+++oo#.", "..#oo+ox#..", "..#ooxoo#..", ".#oo###oo#.", ".#x#...#x#.", ".##.....##." ],
        [ ".....#.....", "..#.#o#.#..", ".#o##o##o#.", "..#o#+#o#..", ".###o+o###.",
          "#oo+++++oo#", ".###o+o###.", "..#o#+#o#..", ".#o##o##o#.", "..#.#o#.#..", ".....#....." ],
        [ "....###........", "....#o######...", "#####o#+++++##.", "#oxo#x#ooooooo#",
          "#####x#xxxx###.", "....#o#####....", "....###........" ],
        [ ".##......", "#oo###...", "#o+++o#..", "#o++++o#.", ".#o+++oo#",
          "#o++oox#.", "#ooxxx#..", ".####....", "........." ],
        [ ".##..........", "..#o#........", "...#oo#......", "....#o+#.....", "....#xo+#....",
          ".....#oo+#...", ".....#o++#...", ".....#oo+#...", "....#xo+#....", "....#o+#.....",
          "...#oo#......", "..#o#........", ".##.........." ]
    ];
    readonly record struct Stamp(int Style, int Radius, int Turn);
    // At most eight shapes × six radii × sixteen headings. No cached GDI objects.
    static readonly ConcurrentDictionary<Stamp, Rectangle[][]> Stamps = new();

    static Rectangle[][] Bake(Stamp key)
    {
        var art = Masters[key.Style];
        float angle = key.Turn * MathF.Tau / 16, scale = 9f / (key.Radius * 2 + 1);
        float c = MathF.Cos(angle) * scale, s = MathF.Sin(angle) * scale;
        int halfW = art[0].Length / 2, halfH = art.Length / 2;
        int bound = 2 * key.Radius + 2;
        List<Rectangle>[] rows = [[], [], [], []];
        for (int y = -bound; y <= bound; y++)
        {
            int start = -bound, last = -1;
            for (int x = -bound; x <= bound + 1; x++)
            {
                int u = halfW + (int)MathF.Round(x * c + y * s);
                int v = halfH + (int)MathF.Round(y * c - x * s);
                int layer = (uint)u < art[0].Length && (uint)v < art.Length ? "#xo+".IndexOf(art[v][u]) : -1;
                if (layer == last) continue;
                if (last >= 0) rows[last].Add(new(start, y, x - start, 1));
                last = layer;
                start = x;
            }
        }
        return rows.Select(row => row.ToArray()).ToArray();
    }

    internal static void Draw(Graphics g, PlayField field, int width, int height)
    {
        var state = g.Save();
        try
        {
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Default;
            g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
            using var art = new Painter(g);
            var seal = GuestSeals[field.CasterId];
            int left = Math.Max(0, field.Duration - field.Tick);
            bool result = field.Done || left <= 15;
            if (!result)
            {
                art.Circle(Point.Round(field.Caster), field.Tick, left, seal);
                foreach (var mark in field.Marks)
                {
                    // A warning at the release point would be hidden by the caster.
                    int radius = mark.Center == field.Caster ? 62 : (int)mark.Radius;
                    art.Warning(Point.Round(mark.Center), radius, mark.Ticks, seal.Tone(mark.ColorIndex));
                }
                foreach (var b in field.Bullets)
                    art.Bullet(b, field.Tick, left, seal.Tone(b.ColorIndex));
                foreach (var runner in field.Runners)
                    art.Reaction(runner, field.Tick, width, height);
            }
            art.Banner(field, width, left, result, seal.Tone(0));
        }
        finally { g.Restore(state); }
    }

    sealed class Painter(Graphics g) : IDisposable
    {
        readonly SolidBrush brush = new(Ink);
        readonly Pen pen = new(Ink) { LineJoin = LineJoin.Bevel };
        readonly Font title = new("Microsoft YaHei UI", 16, FontStyle.Bold, GraphicsUnit.Pixel);
        readonly Font small = new("Microsoft YaHei UI", 13, FontStyle.Regular, GraphicsUnit.Pixel);
        readonly StringFormat center = new()
        {
            Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.NoWrap, Trimming = StringTrimming.EllipsisCharacter
        };
        public void Dispose()
        {
            brush.Dispose(); pen.Dispose(); title.Dispose(); small.Dispose(); center.Dispose();
        }

        void Box(int x, int y, int w, int h, Color color)
        {
            brush.Color = color;
            g.FillRectangle(brush, x, y, w, h);
        }

        void Line(Point a, Point b, Color color, int width = 1)
        {
            pen.Color = color;
            pen.Width = width;
            g.DrawLine(pen, a, b);
        }

        void Spark(Point p, int r, Color color)
        {
            Box(p.X - 2, p.Y - 2, 5, 5, Ink);
            Box(p.X - r, p.Y - 1, r * 2 + 1, 3, color);
            Box(p.X - 1, p.Y - r, 3, r * 2 + 1, color);
            Box(p.X - 1, p.Y - 1, 3, 3, White);
        }

        static Point Offset(Point p, float r, float a) =>
            new(p.X + (int)MathF.Round(MathF.Cos(a) * r), p.Y + (int)MathF.Round(MathF.Sin(a) * r));

        void Print(Point p, int style, int radius, int turn, Color tone)
        {
            var layers = Stamps.GetOrAdd(new(style, Math.Clamp(radius, 4, 9), turn & 15), Bake);
            g.TranslateTransform(p.X, p.Y);
            for (int i = 0; i < layers.Length; i++)
            {
                if (layers[i].Length == 0) continue;
                brush.Color = i switch
                {
                    0 => Ink, 1 => Color.FromArgb(tone.R * 2 / 3, tone.G / 2, tone.B * 2 / 3),
                    2 => tone, _ => White
                };
                g.FillRectangles(brush, layers[i]);
            }
            g.TranslateTransform(-p.X, -p.Y);
        }

        public void Bullet(PlayBullet b, int tick, int left, Color tone)
        {
            var p = Point.Round(b.Center);
            int r = (int)MathF.Round(b.Radius);
            if (left <= 20)
            {
                int size = left - 15 + (b.ColorIndex & 1);
                Spark(p, size, tone);
                return;
            }
            var v = b.Velocity;
            var heading = v == PointF.Empty ? b.Heading : v; // Knives keep their aim during a time stop.
            float angle = MathF.Atan2(heading.Y, heading.X);
            int turn = b.Style switch
            {
                0 or 4 => 0, 3 => tick / 4 + b.ColorIndex,
                _ => (int)MathF.Round(angle * 16 / MathF.Tau)
            };
            if (v.X * v.X + v.Y * v.Y >= 36)
            {
                var a = Offset(p, -r - 4, angle);
                var z = Offset(p, -r - 8, angle);
                Box(z.X, z.Y, 2, 2, tone);
                Box(a.X - 1, a.Y - 1, 3, 3, tone);
                Box(a.X, a.Y, 1, 1, White);
            }
            Print(p, b.Style, r, turn, tone);
        }

        public void Circle(Point caster, int tick, int left, Seal seal)
        {
            int n = seal.Sides, radius = 56 + Math.Max(0, 10 - tick) * 2 - Math.Max(0, 21 - left) * 4;
            float shift = tick / 2 * MathF.Tau / 80 - MathF.PI / 2;
            float span = MathF.Tau / n;
            Point Vertex(int i) => Offset(caster, radius, shift + i * span);
            // Ink under the fine lines keeps the crest legible on pale and dark desktops alike.
            for (int pass = 0; pass < 2; pass++)
            {
                pen.Width = pass == 0 ? 3 : 1;
                pen.Color = pass == 0 ? Ink : Gold;
                g.DrawEllipse(pen, caster.X - radius, caster.Y - radius, radius * 2, radius * 2);
                for (int i = 0; i < n; i++)
                    Line(Vertex(i), Vertex(i + seal.Step), pass == 0 ? Ink : seal.Tone(i), pass == 0 ? 3 : 1);
            }
            for (int i = 0; i < n; i++)
            {
                float a = -shift + (i + .5f) * span;
                var p = Offset(caster, radius + 5, a);
                Line(p, Offset(caster, radius + 10, a), Ink, 3);
                Line(p, Offset(caster, radius + 10, a), Paper);
                if (seal.Motif == 5 && i % 3 != 0)
                    Spark(Vertex(i), 3, seal.Tone(i));
                else
                    Print(Vertex(i), seal.Motif, 4, (int)MathF.Round((shift + i * span) * 16 / MathF.Tau), seal.Tone(i));
            }
        }

        public void Warning(Point p, int radius, int ticks, Color tone)
        {
            int r = radius + ticks;
            for (int i = 0; i < 4; i++)
            {
                float angle = i * MathF.PI / 2;
                var a = Offset(p, r - 5, angle);
                var b = Offset(p, r + 3, angle);
                Line(a, b, Ink, 5);
                Line(a, b, tone, 3);
                var q = Offset(p, r, angle + MathF.PI / 4);
                Box(q.X - 2, q.Y - 2, 5, 5, Ink);
                Box(q.X - 1, q.Y - 1, 3, 3, Gold);
            }
            Spark(p, Math.Clamp(8 - ticks, 2, 7), tone);
        }

        public void Reaction(PlayRunner runner, int tick, int width, int height)
        {
            var p = Point.Round(runner.Center);
            int inv = runner.Invincible;
            if (inv <= 0 && runner.GrazeFlash <= 0) return;
            if (inv > 0)
            {
                for (int i = 0; i < 12; i++)
                {
                    float angle = (tick + i * 4) * MathF.Tau / 48;
                    int radius = inv > 7 ? 44 + 3 * (12 - inv) : 45;
                    var a = Offset(p, radius, angle);
                    var b = inv > 7 ? Offset(a, inv - 2, angle) : Offset(p, radius, angle + .25f);
                    Line(a, b, Ink, 4);
                    Line(a, b, inv > 7 ? Gold : Mint, 2);
                }
                if (inv <= 7) return;
            }
            int age = inv > 0 ? 12 - inv : 5 - runner.GrazeFlash;
            // Only milestone grazes get a caption; dense streams still get a tiny spark.
            int sign = p.X + 74 > width ? -1 : 1;
            int x = p.X + 54 * sign;
            int y = p.Y + (p.Y > 115 || p.Y + 60 > height ? -29 - age * 3 : 38 - age * 3);
            if (inv <= 0 && runner.Grazes > 1 && runner.Grazes % 10 != 0)
            {
                Spark(new(x - sign * 9, y + 4), 6 - age, Mint);
                Spark(new(x + sign * 2, y - 5), 3, Gold);
                return;
            }
            Box(x - 16, y - 10, 32, 20, Ink);
            Box(x - 18, y - 8, 36, 16, Ink);
            Text(inv > 0 ? "哎呀" : "擦弹", small, inv > 0 ? Gold : Mint, x - 18, y - 10, 36, 20);
            Spark(new(x - 17, y - 8), 5 - age / 2, inv > 0 ? Scarlet : Mint);
        }

        void Text(string text, Font face, Color color, int x, int y, int w, int h)
        {
            brush.Color = color;
            g.DrawString(text, face, brush, new RectangleF(x, y, w, h), center);
        }

        public void Banner(PlayField field, int width, int left, bool result, Color tone)
        {
            int grazes = 0, hits = 0, clean = 0;
            PlayRunner? best = null;
            foreach (var runner in field.Runners)
            {
                grazes += runner.Grazes;
                hits += runner.Hits;
                if (runner.Hits == 0) clean++;
                if (best == null || runner.Grazes > best.Grazes) best = runner;
            }
            int w = Math.Clamp(width - 12, 315, 392), x = (width - w) / 2;
            Box(x + 5, 4, w - 10, 56, Ink);
            Box(x, 9, w, 46, Ink);
            Box(x + 4, 8, w - 8, 25, Paper);
            Box(x + 4, 8, 28, 25, Scarlet);
            Box(x + w - 77, 8, 73, 25, result ? Mint : Gold);
            for (int i = 0; i < 2; i++)
            {
                int u = i == 0 ? x : x + w - 1;
                Box(u - 1, 21, 3, 34, Ink);
                Box(u, 28, 1, 29, Gold);
                Box(u - 2, 50, 5, 7, Scarlet);
                Spark(new(u, 20), 5, tone);
            }
            string heading = $"{Roster.Names[field.CasterId].Split('·')[0]}「{PlayField.Title(field.CasterId)}」";
            if (result)
                heading = best != null && best.Grazes > 0
                    ? $"擦弹最多   {Roster.Names[best.Id]} · {best.Grazes} 次"
                    : $"{Roster.Names[field.CasterId]}  收起了符卡";
            Text(result ? "报" : "符", title, White, x + 4, 8, 28, 25);
            Text(heading, title, Ink, x + 32, 8, w - 109, 25);
            Text($"{left / 10f:0.0} s", title, Ink, x + w - 77, 8, 73, 25);
            int split = w / 4;
            Text($"擦弹 {grazes}", small, Mint, x, 33, split, 21);
            Text($"中弹 {hits}", small, Gold, x + split, 33, split, 21);
            Text(result ? $"无伤过关  {clean} / {field.Runners.Count} 人" : "Ctrl + Alt + P  关闭玩闹",
                small, Paper, x + split * 2, 33, w - split * 2, 21);
            int remaining = (w - 12) * left / Math.Max(1, field.Duration);
            if (remaining > 0) Box(x + 6, 55, remaining, 2, result ? Mint : tone);
        }
    }
}
