// Each pose is rasterized to a complete 36x44 cel. No runtime deformation.
static class PixelArt
{
    public static Bitmap Paint(bool m, Pose p, int f)
    {
        using var tile = new Bitmap(36, 44);
        using var g = Graphics.FromImage(tile);
        int beat = new[] { 0, 1, 2, 1, 0, -1 }[f], kick = new[] { 0, 1, 2, 0, -1, -2 }[f];
        bool sit = p is Pose.Rest or Pose.Nap or Pose.Look;
        bool panic = p is Pose.Shock or Pose.Fall or Pose.Toss;
        bool held = p is Pose.Grab or Pose.Swing;
        bool rush = p is Pose.Cruise or Pose.Special or Pose.Swing;
        bool cast = p == Pose.Special && !m;
        int y = sit ? 5 : p == Pose.Land ? new[] { 1, 3, 4, 4, 4, 5 }[f] : p == Pose.Launch ? 5 - f : held ? 2 : 0;
        int flow = rush ? 3 : panic ? 2 : 1;
        const int ink = 0x282239, w = 0xfff6ed, l = 0xbcb5d4, red = 0xdb4341, r = 0x962b3b, skin = 0xffdfcf,
            gold = 0xffcf4e, black = 0x353346, slate = 0x565573;
        int hair = m ? 0xffcb46 : 0x404667, shade = m ? 0xaa5725 : 0x27253e, hi = m ? 0xffed86 : 0x7786ab;
        Color C(int color) => Color.FromArgb(color | unchecked((int)0xff000000));
        void R(int c, int x, int a, int b = 1, int h = 1) { using var brush = new SolidBrush(C(c)); g.FillRectangle(brush, x, a + y, b, h); }
        void L(int c, int x, int a, int u, int b) { using var pen = new Pen(C(c)); g.DrawLine(pen, x, a + y, u, b + y); }
        void P(int c, params int[] z)
        {
            Point[] pts = new Point[z.Length / 2];
            for (int i = 0; i < pts.Length; i++) pts[i] = new(z[i * 2], z[i * 2 + 1] + y);
            using var brush = new SolidBrush(C(c)); g.FillPolygon(brush, pts);
            using var pen = new Pen(C(ink)); g.DrawPolygon(pen, pts);
        }
        void Star(int x, int a, int c) { R(c, x - 1, a, 3); R(c, x, a - 1, 1, 3); R(w, x, a); }
        int origin = y; y++; int tail = panic ? 10 + beat : 21 + beat;
        P(shade, 14, 9, 23, 12, 21, 22, 12, 23, 6 - flow, tail + 2, 10, tail, 4 - flow, tail - 1, 9, 13);
        P(hair, 13, 10, 16, 16, 11, tail + 2, 11, tail - 1, 6 - flow, tail, 10, 15, 6, 16);
        L(hi, 10, 14, 8 - flow, tail - 1);
        if (!m)
        {
            L(r, 13, 8, 5, 9 + beat); L(red, 5, 9 + beat, 2, 14 + beat);
            P(r, 16, 5, 6, 0, 7, 10, 16, 8, 26, 10, 27, 0);
            P(red, 16, 5, 7, 1, 9, 8, 16, 7, 24, 8, 26, 1);
            L(w, 7, 2, 8, 8); L(w, 26, 2, 25, 8); R(r, 15, 4, 4, 3);
            R(l, 6, 3, 2); R(l, 7, 6, 2); R(l, 26, 4, 2); R(l, 25, 7, 2);
            L(0xff8061, 10, 4, 13, 5); L(0xff8061, 21, 5, 23, 4);
        }
        y = origin; int leg = sit ? 35 : Math.Min(40 - origin, panic ? 39 : 38);
        int swing = sit ? 0 : held || panic ? kick : beat;
        void Boot(int x, int a, int u, int b)
        {
            P(skin, x, a, x + 3, a, u + 2, b, u - 1, b);
            L(0xd98980, x + 1, a + 1, u, b - 1);
            R(l, u - 1, b - 1, 4, 2); R(w, u, b - 1, 3);
            R(ink, u - 1, b + 1, 5, 3); R(ink, u + 1, b + 2, 4, 2);
            R(m ? slate : r, u, b + 1, 3);
            R(m ? slate : red, u + 2, b + 2, 2); R(l, u, b + 1);
        }
        Boot(14, 28, sit ? 17 : m ? 15 - swing : 12 - swing, leg - 1);
        Boot(20, 28, sit ? 23 : m && !held && !panic ? 27 + swing : 22 + swing, leg - (m && !held && !panic && !sit ? 3 : 0));
        y = origin + 3; int hem = sit ? 26 : 29;
        P(w, 15, 19, 22, 19, 27, hem - 2, 25, hem, 20, hem + 1, 16, hem, 13, hem + 1, 7, hem - 2);
        P(m ? black : r, 15, 18, 21, 18, 26, hem - 3, 22, hem, 16, hem - 2, 13, hem, 6 - flow, hem - 4 + beat);
        P(m ? slate : red, 17, 19, 20, 20, 20, hem - 2, 14, hem - 1, 10, hem - 3);
        L(m ? black : r, 16, 22, 13, hem - 2);
        L(m ? slate : 0xf47954, 17, 23, 15, hem - 2);
        L(m ? slate : red, 21, 22, 24, hem - 3);
        L(l, 12, hem - 1, 14, hem + 1); R(w, 16, hem, 2); R(l, 22, hem, 2);
        if (m) P(w, 18, 20, 22, 20, 25, hem - 2, 21, hem, 17, hem - 2);
        P(m ? black : red, 14, 14, 22, 14, 22, 21, 15, 21);
        R(w, 15, 19, 7); R(m ? red : gold, 18, 17, 3, 3);
        L(w, 15, 15, 18, 17); L(l, 22, 15, 20, 17);
        R(m ? r : 0xc07727, 17, 16, 5, 2); R(m ? red : gold, 18, 16, 3, 2); R(w, 19, 16);
        if (m)
        {
            int by = panic ? 30 : 25;
            P(0x956031, 1, by - 3, 5, by - 2, 10, by + 1, 6, by + 4, 1, by + 5, 2, by + 2, 0, by + 1);
            L(0xe4ae51, 1, by - 2, 7, by); L(0x64382d, 2, by + 3, 7, by + 2);
            L(ink, 8, by, 34, by - 4); L(0xe1ac64, 8, by + 1, 34, by - 3); L(ink, 8, by + 2, 34, by - 2);
            R(gold, 7, by, 2, 3);
        }
        int arm = held ? 9 + kick : panic ? 12 + kick : cast ? 15 + beat : p == Pose.Wave ? 11 + kick : sit ? 20 : m ? 21 : 19 + beat;
        void Sleeve(int shoulder, int hand, int h)
        {
            P(l, shoulder - 2, 17, shoulder + 2, 16, hand + 3, h, hand + 3, h + 5, hand - 4, h + 4);
            P(w, shoulder - 1, 17, shoulder + 1, 16, hand + 2, h, hand + 2, h + 3, hand - 3, h + 3);
            L(l, hand - 2, h + 1, hand - 1, h + 3);
            if (!m) L(r, hand - 3, h + 3, hand + 2, h + 4);
            if (!m) L(red, hand - 2, h + 1, hand + 2, h);
            R(ink, hand - 1, h - 1, 4, 3); R(skin, hand, h - 1, 2, 2);
        }
        Sleeve(14, held ? 5 : panic ? 6 : m ? 17 : 8, held || panic ? arm : 20 + beat);
        if (!m && !sit && !held)
        {
            int tip = cast ? 5 + beat : arm - 5;
            L(ink, 21, arm + 3, 31, tip); L(0xdd995b, 22, arm + 3, 32, tip);
            for (int i = 0; i < 4; i++) R(i % 2 == 0 ? w : l, 30 + (i % 2) * 2, tip + i * 2, 3, 3);
        }
        Sleeve(22, held ? 30 : 27, arm);
        y = origin + 1; int d = p == Pose.Look ? (f < 2 ? 1 : 2) : p == Pose.Nap ? 1 : 0;
        P(skin, 11, 9 + d, 26, 9 + d, 26, 14 + d, 23, 16 + d, 16, 16 + d, 12, 14 + d);
        P(hair, 10, 14 + d, 9, 10 + d, 12, 6 + d, 21, 5 + d, 26, 8 + d, 27, 13 + d, 22, 10 + d, 22, 12 + d, 18, 10 + d, 16, 13 + d, 15, 11 + d, 13, 17 + d, 10, 18 + d);
        L(hi, 12, 9 + d, 15, 7 + d); R(hi, 17, 7 + d, 4); R(hi, 11, 12 + d);
        if (!m) { R(red, 11, 14 + d, 3, 2); R(w, 11, 15 + d, 3); }
        foreach (int x in new[] { 16, 22 })
        {
            int a = 11 + d + (p == Pose.Look ? 1 : 0);
            if (p == Pose.Nap || (p == Pose.Hover && f == 5) || p == Pose.Land || p == Pose.Wave)
            {
                R(ink, x, a + 1, 3); R(ink, x - 1, a);
            }
            else
            {
                if (panic) R(w, x - 1, a - 1, 4, 4);
                R(ink, x - 1, a, 4); R(ink, x, a, 3, 3); R(panic ? ink : m ? 0x965027 : 0x7a3948, x + 1, a + 1, 2, 2); R(panic ? ink : 0xe39c58, x + 1, a + 2);
                R(w, x, a);
            }
            if (p != Pose.Look) R(0xffaf9f, x - 1, a + 3, 2);
        }
        if (p == Pose.Shock) R(r, 19, 15 + d, 2, 2);
        if (m)
        {
            int a = held ? 0 : panic ? -1 : d;
            P(black, 9, 6 + a, 14, 1 + a, 21, 0 + a, 25, 2 + a, 21, 2 + a, 25, 7 + a);
            L(slate, 13, 4 + a, 18, 1 + a); R(0xb87932, 11, 5 + a, 13, 2);
            R(slate, 16, 2 + a, 5); R(0x6e748c, 16, 2 + a, 2); R(gold, 15, 5 + a, 5);
            P(black, 4, 7 + a, 10, 5 + a, 23, 6 + a, 30, 9 + a, 29, 11 + a, 20, 8 + a, 9, 8 + a, 4, 10 + a);
            L(l, 6, 8 + a, 16, 7 + a); L(w, 17, 7 + a, 28, 10 + a);
            P(gold, 11, 5 + a, 6, 2 + a, 6, 7 + a, 11, 6 + a, 14, 8 + a, 15, 4 + a);
            R(0xb87932, 9, 5 + a, 3); R(w, 7, 4 + a, 2);
        }
        y = origin + 3; if (p == Pose.Rest && !m)
        {
            R(ink, 21, 18, 6, 4); R(0x64a79b, 22, 19, 4, 2); R(w, 22, 18, 4);
            R(l, 26, 15 - beat, 1, 2);
        }
        y = origin; if (p == Pose.Nap) { R(slate, 29, 4 - beat, 4); L(slate, 32, 4 - beat, 29, 7 - beat); R(slate, 29, 7 - beat, 4); }
        if (p == Pose.Shock || p == Pose.Look)
        {
            int a = 1 + (p == Pose.Look ? 0 : beat);
            R(ink, 30, a, 4, 6); R(gold, 31, a + 1, 2, 4); R(ink, 30, a + 7, 4, 3); R(gold, 31, a + 8, 2);
            if (p == Pose.Look) R(ink, 28, a, 4, 2);
        }
        if (cast)
        {
            int u = 4 + f * 4;
            R(ink, u, 1, 4, 6); R(w, u + 1, 1, 2, 5); R(red, u + 1, 2, 2, 2);
            Star(31, 12 + beat, gold);
        }
        if (m && rush) { Star(2 + f, 30 + kick, gold); Star(4, 10 + beat, gold); Star(9 - f, 26 + beat, w); }
        if (p == Pose.Wave) Star(31, 6 + beat, red);
        if (p is Pose.Fall or Pose.Toss or Pose.Swing)
        {
            for (int i = 0; i < 3; i++) R(l, i == 1 ? 32 : 2 + i * 2, (f * 5 + i * 9) % 29, 1, 5);
        }
        var output = new Bitmap(72, 88);
        for (int a = 0; a < 88; a++) for (int x = 0; x < 72; x++) output.SetPixel(x, a, tile.GetPixel(x / 2, a / 2));
        return output;
    }
}

