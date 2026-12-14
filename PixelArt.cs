// Offline pixel drawing tools. Each pose is baked into whole, unfiltered cels.
static class PixelArt
{
    public static Bitmap Paint(bool marisa, Pose pose, int frame)
    {
        var b = new Bitmap(72, 88);
        using var g = Graphics.FromImage(b);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
        new Cel(g, marisa, pose, frame).Draw();
        return b;
    }

    sealed class Cel(Graphics g, bool m, Pose p, int f)
    {
        const int ink = 0x292337, night = 0x1f2334, plum = 0x55324a, white = 0xfff8ed,
            pearl = 0xe3dfed, lav = 0xaaa5c4, grey = 0x706785, skin = 0xffdfd2, rose = 0xf1a298,
            blush = 0xda7974, gold = 0xffd159, lemon = 0xfff1a2, bronze = 0xb17236,
            red = 0xd63e3c, bright = 0xff6953, claret = 0x9e2937, burgundy = 0x721f36,
            coal = 0x303043, slate = 0x4b5068, steel = 0x686e87;
        int x, y;
        readonly bool sitting = p is Pose.Rest or Pose.Nap or Pose.Look;
        readonly bool loose = p is Pose.Grab or Pose.Swing;
        readonly bool startled = p is Pose.Shock or Pose.Fall or Pose.Toss;
        readonly bool fast = p is Pose.Cruise or Pose.Dash or Pose.Toss;
        readonly int hair = m ? 0xf5bf45 : 0x394161, baseHair = m ? 0xab5529 : 0x242842,
            glint = m ? 0xffed84 : 0x717ea4, mid = m ? 0xdd8833 : 0x515e82;
        int Wave => f - 1;
        int Lean => p switch
        {
            Pose.Dash => f == 2 ? -3 : 5,
            Pose.Cruise => 2,
            Pose.Swing => Wave * 3,
            Pose.Approach => -2,
            Pose.Recover => Wave * 3,
            Pose.Treasure => f == 2 ? -2 : 2,
            Pose.Special => f == 2 ? (m ? -3 : 3) : 0,
            Pose.Look => 2,
            Pose.Toss => -3,
            Pose.Nap => 2,
            _ => 0
        };
        int Dip => p switch
        {
            Pose.Land => new[] { 2, 7, 5 }[f],
            Pose.Launch => new[] { 5, 2, 0 }[f],
            Pose.Nap or Pose.Rest or Pose.Look => 5,
            Pose.Grab => 1,
            Pose.Shock => -1,
            Pose.Dash => f == 2 ? 0 : 2,
            Pose.Special => f == 2 ? -1 : 1,
            Pose.Trick => f == 1 ? 1 : 0,
            _ => 0
        };
        int HeadTop => Dip + (p == Pose.Look ? f + 1 : p == Pose.Nap ? 2 : 0);
        void At(int dx = 0, int dy = 0) { x = dx; y = dy; }
        static Color ColorOf(int c) => Color.FromArgb(unchecked((int)0xff000000) | c);
        void R(int c, int a, int b, int w = 1, int h = 1)
        {
            using var fill = new SolidBrush(ColorOf(c)); g.FillRectangle(fill, a + x, b + y, w, h);
        }
        void L(int c, params int[] coords)
        {
            using var pen = new Pen(ColorOf(c)); g.DrawLines(pen, Points(coords));
        }
        Point[] Points(int[] coords)
        {
            var pts = new Point[coords.Length / 2];
            for (int i = 0; i < pts.Length; i++) pts[i] = new(coords[2 * i] + x, coords[2 * i + 1] + y);
            return pts;
        }
        void Fill(int c, params int[] coords)
        {
            using var fill = new SolidBrush(ColorOf(c)); g.FillPolygon(fill, Points(coords));
        }
        void P(int c, params int[] coords)
        {
            Fill(c, coords); using var line = new Pen(ColorOf(ink)); g.DrawPolygon(line, Points(coords));
        }
        void Star(int a, int b, int size, int c = gold)
        {
            R(c, a - size, b, size * 2 + 1); R(c, a, b - size, 1, 2 * size + 1);
            if (size >= 3) { R(c, a - 1, b - 1, 3, 3); R(white, a, b); }
        }
        void HairBack()
        {
            At(Lean, HeadTop);
            int n = fast ? 4 : 0, t = (startled ? 24 : fast ? 30 : 39) + Wave * 2;
            if (!m)
            {
                // White stitched edge on both lobes of the ribbon.
                L(claret, 23, 10, 12, 12, 6, 18 + Wave, 6, 23 + Wave);
                L(red, 23, 11, 13, 13, 7, 18 + Wave, 7, 22 + Wave);
                L(claret, 48, 11, 57, 11, 64, 16 - Wave, 66, 23);
                L(bright, 49, 11, 57, 12, 63, 16 - Wave);
                P(claret, 34, 9, 21, 2, 16, 1, 15, 14, 19, 17, 33, 13, 48, 16, 55, 4, 53, 1, 47, 1);
                Fill(red, 18, 3, 30, 8, 28, 13, 18, 11); Fill(red, 38, 9, 51, 2, 47, 13);
                Fill(bright, 42, 7, 48, 3, 51, 3, 47, 6); L(bright, 18, 3, 24, 5, 26, 7);
                L(pearl, 17, 2, 17, 7, 16, 11, 17, 14); L(white, 52, 2, 50, 6, 48, 10, 47, 13);
                R(lav, 16, 7, 3, 2); R(lav, 49, 5, 3); R(lav, 47, 10, 3);
                R(burgundy, 30, 7, 8, 5); R(red, 31, 7, 5, 2);
            }
            P(baseHair, 18, 17, 28, 10, 48, 13, 53, 23, 55, 31, 59, 36 + Wave, 52, 34, 49, 39,
               42, 37, 29, 42, 23, t + 3, 14 - n, t + 1, 17 - n, t - 3, 7 - n, t, 11 - n, t - 4, 5 - n, t - 5, 16, 23);
            P(hair, 19, 15, 24, 22, 26, 32, 21, t, 20, t - 4, 13 - n, t, 16 - n, t - 5, 7 - n, t - 3, 13 - n, t - 8);
            Fill(mid, 18, 19, 22, 24, 16, t - 7, 9 - n, t - 4);
            L(glint, 15, 23, 13 - n, t - 8, 10 - n, t - 6); L(baseHair, 24, 22, 22, 29, 18 - n, t - 4);
            Fill(hair, 49, 20, 54, 29, 57, 34, 51, 32, 50, 36, 46, 29);
            if (m) { L(bronze, 17, 28, 11 - n, t + 3, 13 - n, t + 5); R(gold, 10 - n, t + 1, 2); }
        }
        void Face()
        {
            At(Lean, HeadTop + (m ? 3 : 0));
            // A broad cheek line just beneath the eyes. Hair covers the forehead.
            P(rose, 24, 15, 48, 14, 50, 20, 48, 24, 43, 27, 35, 27, 29, 25, 25, 22);
            Fill(skin, 26, 17, 47, 16, 48, 22, 45, 24, 41, 26, 35, 26, 29, 23);
            R(skin, 32, 21, 14, 4); R(skin, 35, 25, 8, 2);
            R(0xffb5a2, 29, 23, 3); R(0xffb5a2, 46, 22, 2);
            bool blink = p == Pose.Nap || p == Pose.Land && f == 1 || p == Pose.Hover && f == 2 ||
                p == Pose.Wave || p == Pose.Rest && f == 2 || m && p == Pose.Special && f == 2;
            foreach (int a in new[] { 32, 43 })
            {
                int b = p == Pose.Look ? 20 : 18;
                if (blink)
                {
                    L(ink, a - 1, b + 2, a, b + 3, a + 3, b + 3, a + 4, b + 2);
                    R(burgundy, a, b + 4, 2);
                }
                else if (startled)
                {
                    R(white, a - 1, b - 1, 6, 5); R(ink, a + 1, b, 2, 3); R(ink, a, b - 2, 4);
                }
                else
                {
                    R(white, a - 1, b + 1, 5, 3); R(ink, a, b, 4, 4);
                    R(m ? 0x8b522b : 0x743c37, a + 1, b + 1, 3, 3);
                    R(m ? 0xf0ad38 : 0xc97a40, a + 1, b + 3, 2); R(white, a, b, 1, 2);
                    R(ink, a - 1, b - 1, 6); R(ink, a - 2, b - 2, 3);
                }
            }
            if (p == Pose.Shock) { R(burgundy, 38, 23, 4, 3); R(rose, 39, 25, 2); }
            // Long side locks and layered fringe.
            P(hair, 19, 25, 17, 18, 13, 20, 17, 14, 16, 14, 22, 9, 29, 7, 42, 7, 49, 11, 53, 17, 56, 22, 51, 20,
                52, 26, 48, 23, 47, 16, 43, 14, 45, 17, 39, 16, 37, 14, 37, 19, 34, 16, 33, 14, 28, 20, 27, 27, 23, 30, 24, 22);
            Fill(mid, 17, 16, 23, 10, 30, 8, 41, 8, 48, 11, 51, 16, 44, 13, 40, 12, 38, 14, 34, 11, 30, 13, 27, 12, 21, 17, 22, 14);
            Fill(baseHair, 17, 19, 23, 16, 22, 21, 19, 24);
            L(baseHair, 29, 12, 26, 16, 25, 23); L(mid, 23, 18, 22, 21);
            L(glint, 22, 13, 25, 11, 28, 11); R(glint, 30, 10, 4, 2); R(glint, 36, 11, 4); R(glint, 43, 11, 3, 2);
            R(glint, 25, 15, 2); R(glint, 49, 15, 2); R(mid, 25, 20, 2, 4);
            if (!m)
            {
                P(red, 22, 23, 28, 22, 29, 26, 22, 27); L(pearl, 23, 24, 27, 23);
                P(hair, 23, 27, 27, 26, 26, 33, 20, 36, 22, 31); L(mid, 24, 28, 23, 32);
                R(claret, 48, 22, 4, 3); R(white, 49, 23, 3);
            }
            else
            {
                P(hair, 23, 21, 26, 22, 24, 28, 19, 31, 21, 27); L(glint, 23, 24, 21, 28);
                P(hair, 47, 16, 51, 18, 51, 25, 55, 29, 49, 27, 47, 23);
                L(glint, 49, 19, 49, 23, 51, 26);
            }
        }
        void Hat()
        {
            // Oversized brim, folded crown, cream lace and honey bow.
            int fly = p == Pose.Trick ? new[] { 0, -5, -2 }[f] : 0;
            At(Math.Clamp(Lean, -2, 2), Math.Max(0, HeadTop));
            int h = Math.Max(-1, fly);
            int a = p == Pose.Trick ? new[] { 0, -5, -2 }[f] : p == Pose.Dash ? 2 : Wave;
            int b = p == Pose.Trick ? new[] { 0, -1, -4 }[f] : 0;
            P(coal, 3, 17 + a, 7, 13 + a, 18, 10 + h, 43, 10 + h, 55, 11 + b, 65, 9 + b, 68, 11 + b, 68, 14 + b, 63, 18 + b, 48, 16 + h, 16, 23 + a, 6, 22 + a);
            P(coal, 13, 15 + a, 19, 9 + h, 26, 3 + h, 33, 1 + h, 42, 1 + h, 47, 4 + h, 46, 7 + h, 53, 12 + b, 39, 11 + h);
            Fill(slate, 19, 11 + h, 27, 4 + h, 34, 2 + h, 41, 2 + h, 38, 4 + h, 31, 5 + h, 25, 11 + h);
            L(steel, 24, 7 + h, 29, 4 + h, 35, 3 + h);
            P(night, 30, 9 + h, 42, 4 + h, 48, 4 + h, 56, 7 + h, 59, 11 + h, 53, 9 + h, 45, 9 + h, 43, 12 + h);
            Fill(bronze, 17, 12 + a, 29, 9 + h, 42, 8 + h, 49, 10 + b, 48, 13 + b, 38, 11 + h, 30, 12 + h, 17, 16 + a);
            L(gold, 21, 12 + a, 34, 9 + h, 40, 9 + h);
            P(slate, 3, 17 + a, 9, 16 + a, 21, 13 + a, 35, 11 + h, 48, 11 + b, 58, 13 + b, 65, 17 + b, 62, 20 + b, 55, 19 + b, 45, 15 + b, 35, 14 + h, 21, 17 + a, 11, 22 + a, 5, 23 + a);
            L(lav, 5, 21 + a, 11, 20 + a, 20, 16 + a, 34, 13 + h, 44, 13 + b, 57, 17 + b, 63, 18 + b);
            for (int i = 0; i < 7; i++) R(white, 9 + i * 3, 19 - i + a, 2, 2);
            R(white, 31, 13 + h, 6, 2); R(white, 39, 13 + b, 5, 2); R(white, 46, 14 + b, 5, 2); R(white, 53, 16 + b, 4, 2);
            P(bronze, 18, 10 + a, 11, 6 + a, 7, 7 + a, 8, 13 + a, 12, 16 + a, 18, 13 + a, 23, 15 + a, 28, 9 + a, 26, 7 + a);
            Fill(gold, 10, 8 + a, 15, 10 + a, 17, 12 + a, 12, 12 + a); Fill(gold, 20, 11 + a, 25, 8 + a, 23, 12 + a);
            R(lemon, 10, 8 + a, 3); R(gold, 16, 10 + a, 4, 3); R(lemon, 17, 10 + a, 2);
        }
        void Legs()
        {
            At();
            void Boot(int a, int b, int u, int v)
            {
                P(blush, a, b, a + 7, b, u + 3, v, u - 3, v);
                Fill(skin, a + 3, b + 1, a + 6, b + 2, u + 2, v, u - 1, v);
                P(lav, u - 4, v - 3, u + 4, v - 2, u + 4, v + 1, u - 3, v + 2);
                R(white, u - 2, v - 2, 6, 2); R(pearl, u + 2, v, 2);
                P(ink, u - 3, v + 2, u + 3, v + 1, u + 4, v + 4, u + 8, v + 5, u + 8, v + 7, u + 6, v + 8, u - 3, v + 8);
                Fill(m ? slate : claret, u - 2, v + 3, u + 2, v + 2, u + 6, v + 5, u + 1, v + 7, u - 2, v + 6);
                R(m ? steel : red, u - 2, v + 4, 7); R(lav, u + 4, v + 5, 2);
            }
            int lift = p == Pose.Dash && f < 2 ? 10 : fast ? 5 : 0;
            if (sitting)
            {
                Boot(31, 59, 34 + Wave, 78); Boot(41, 59, 48 - Wave, 79);
            }
            else if (p == Pose.Approach)
            {
                Boot(30, 56, 30 - Wave, 76); Boot(40, 58, 44 + Wave, 79);
            }
            else if (m && !loose && !startled)
            {
                Boot(30, 56, 29 - Wave - lift, 75 + Wave); Boot(44, 52, 57 + Wave, 66 + Wave);
            }
            else
            {
                Boot(26, 57, 22 - 2 * Wave - lift, 75 - lift);
                Boot(40, 58, 47 + 2 * Wave, 77 - (p == Pose.Dash ? 4 : 0));
            }
        }
        void Outfit()
        {
            At(0, Dip);
            int a = Lean, top = m ? 29 : 26, c = m ? coal : claret, main = m ? slate : red;
            int t = sitting ? 55 : 62, wind = (fast ? 4 : 0) + Wave;
            P(burgundy, 12, t - 8, 20, 45, 47, 42, 59, t - 10, 55, t - 2, 42, t + 1, 26, t + 2);
            P(lav, 6, t - 10 - wind, 23, 42, 44, 43, 60, t - 7, 56, t - 1, 49, t + 3, 43, t + 2, 40, t + 4, 31, t + 1, 26, t + 4, 17, t + 1, 13, t - 3, 9, t - 4);
            Fill(white, 10, t - 8, 56, t - 7, 53, t - 2, 48, t + 1, 41, t, 39, t + 3, 31, t - 1, 25, t + 2, 19, t);
            P(c, 5, t - 11 - wind, 15, t - 13 - wind, 27, 39, 45, 40, 51, 47, 59, t - 8, 55, t - 3, 49, t, 38, t - 5, 40, t + 1, 31, t - 1, 26, t + 1, 21, t - 3, 14, t - 4, 9, t - 6 - wind);
            Fill(main, 8, t - 11 - wind, 17, t - 13 - wind, 28, 41, 21, t - 5, 16, t - 8);
            Fill(main, 31, 41, 36, 41, 37, t - 3, 30, t - 4, 24, t - 1, 26, 51);
            Fill(main, 39, 41, 45, 43, 56, t - 7, 49, t - 3, 45, t - 4);
            Fill(m ? night : burgundy, 31, 42, 24, 56, 20, t - 4, 25, 48);
            L(m ? steel : bright, 29, 51, 28, 55, 26, t - 4);
            L(m ? steel : bright, 49, 49, 54, t - 8); L(m ? slate : bright, 11, t - 10 - wind, 16, t - 11 - wind, 20, t - 12 - wind);
            L(lav, 21, t - 1, 23, t + 1, 25, t + 1); R(pearl, 49, t, 4); R(grey, 43, t + 1, 3);
            if (m)
            {
                P(lav, 32, 40, 44, 39, 52, 53, 46, 58, 38, 57, 28, 54);
                Fill(pearl, 34, 42, 43, 42, 49, 53, 44, 56, 41, 54, 32, 53);
                Fill(white, 35, 43, 40, 43, 40, 52, 33, 50); L(white, 44, 46, 47, 52);
            }
            P(c, 26 + a, top + 3, 35 + a, top - 2, 47 + a, top + 2, 45, 41, 27, 42);
            Fill(main, 28 + a, top + 4, 39 + a, top, 41, 39, 32, 39);
            P(pearl, 28 + a, top + 1, 35 + a, top - 1, 46 + a, top, 40 + a, top + 8, 36 + a, top + 6);
            if (m) { L(ink, 32 + a, top + 5, 35, 38, 41, 38); R(white, 30, 40, 16, 2); }
            else { R(white, 28, 40, 17, 1); R(burgundy, 28, 41, 16, 2); }
            P(m ? red : gold, 37 + a, top + 4, 39 + a, top + 2, 44 + a, top + 8, 39 + a, top + 7, 36 + a, top + 10, 34 + a, top + 8);
            R(m ? bright : lemon, 37 + a, top + 4, 2, 3);
        }
        void Broom()
        {
            At(0, Dip);
            int b = sitting ? 49 : startled ? 59 : 52 + Wave;
            P(0x77472b, 0, b - 8, 9, b - 10, 20, b - 3, 20, b + 3, 13, b + 8, 5, b + 9, 8, b + 6, 1, b + 7, 2, b + 3, 0, b + 3);
            Fill(0xbb7940, 1, b - 7, 8, b - 9, 17, b - 3, 11, b - 4, 17, b, 12, b + 4, 2, b + 5, 6, b + 2, 1, b + 1);
            L(0xe7ac58, 1, b - 6, 8, b - 6, 14, b - 3); L(0xe7ac58, 2, b - 3, 11, b); L(0x5f372d, 4, b + 2, 13, b + 1);
            P(bronze, 18, b - 1, 68, b - 9, 70, b - 8, 69, b - 6, 18, b + 2);
            L(0xf6c678, 22, b - 1, 68, b - 8);
            P(night, 15, b - 5, 20, b - 3, 21, b + 2, 16, b + 5); R(gold, 18, b - 3, 1, 6);
        }
        void Arm(int a, int u, int v, bool front)
        {
            int h = m ? 34 : 32;
            At(0, Dip);
            int t = front ? 1 : -1;
            if (m)
            {
                P(lav, a - 3, h - 2, a + 1, h - 4, a + 5, h - 2, a + 6, h + 4, u + 3, v + 2, u - 2, v + 3, a - 4, h + 5);
                Fill(pearl, a - 3, h, a, h - 3, a + 4, h - 1, a + 4, h + 3, u + 1, v + 1, u - 1, v + 1);
                Fill(white, a - 2, h, a, h - 2, a + 3, h, a + 1, h + 3, a - 2, h + 3);
                L(grey, u - 3, v + 1, u + 2, v - 2);
            }
            else
            {
                P(rose, a - 2, h - 4, a + 2, h - 3, a + 4 * t, h + 2, a + 1, h + 4, a - 3, h + 3);
                int low = Math.Max(v + 5, h + 5);
                P(lav, a - 3, h, a + 2, h - 1, u + 5 * t, v - 4, u + 7 * t, v + 2, u + 3 * t, low + 3, u - 5 * t, low + 6, a - 3 * t, h + 6);
                Fill(pearl, a - 2, h + 1, u + 4 * t, v - 3, u + 5 * t, v + 1, u + 2 * t, low + 2, u - 4 * t, low + 3);
                Fill(white, a, h + 1, u + 2 * t, v - 2, u + 3 * t, v + 2, u - t, low + 1, a - 2 * t, h + 4);
                L(claret, u + 4 * t, v - 3, u + 6 * t, v + 2, u + 2 * t, low + 2, u - 4 * t, low + 5);
                L(red, u + 3 * t, v - 2, u + 5 * t, v + 2, u + 1 * t, low + 1);
                R(claret, a - 3, h, 6); R(red, a - 2, h + 1, 5);
            }
            P(rose, u - 3, v, u - 2, v - 2, u + 2, v - 3, u + 3, v + 1, u - 1, v + 3);
            R(skin, u - 1, v - 2, 3, 3);
        }
        void Rod(int hand, int h, int end, int b)
        {
            At(0, Dip);
            int tailX = hand - (end - hand) / 2, tailY = h - (b - h) / 2;
            L(ink, tailX, tailY, hand, h, end, b); L(bronze, tailX, tailY + 1, end, b + 1);
            L(gold, hand, h + 1, end, b + 1);
            int side = end > 60 ? -1 : 1;
            if (p == Pose.Special && f == 1) side = -1;
            for (int i = 0; i < 4; i++)
            {
                int a = end + side * (i % 2 == 0 ? 0 : 3), v = b + 3 * i;
                P(lav, a - 2, v, a + 2, v - 1, a + side * 3 + 2, v + 3, a + side * 3 - 2, v + 4);
                R(white, a - 1, v, 3, 3);
            }
            R(red, end - 1, b - 1, 3, 2);
        }
        void Arms()
        {
            int hx = m ? 49 : 54, hy = m ? 46 : 38 + Wave;
            if (loose || startled) { Arm(27 + Lean, 10, 21 + Wave * 5, false); hx = 60; hy = 22 - Wave * 5; }
            else Arm(27 + Lean, p == Pose.Treasure ? 28 : m ? 37 : 16, p == Pose.Treasure ? 41 : m ? 48 : 39 + Wave, false);
            if (p == Pose.Special)
            {
                hx = m ? 49 : new[] { 49, 56, 55 }[f];
                hy = m ? new[] { 40, 37, 39 }[f] : new[] { 34, 29, 43 }[f];
            }
            if (p == Pose.Trick) { hx = m ? 55 : 53; hy = m ? new[] { 20, 17, 21 }[f] : 37; }
            if (p == Pose.Treasure) { hx = 53; hy = 40; }
            if (p == Pose.Wave) { hx = 58 + Wave * 3; hy = 24 + Wave * 2; }
            if (sitting) { hx = m ? 52 + Wave * 5 : 43; hy = m ? 44 : 36 - f * 2; }
            if (!m && !sitting && !loose && !startled && p is not (Pose.Trick or Pose.Treasure or Pose.Special))
                Rod(hx, hy, 65, hy - 14);
            Arm(45 + Lean, hx, hy, true);
        }
        void Furnace()
        {
            int a = 51, b = f == 1 ? 34 : 37;
            At(a, b + Dip);
            L(ink, -7, -1, -10, -1, -11, 4, -6, 6);
            R(skin, -9, 0, 3, 4);
            P(0x633332, -7, -3, -3, -7, 3, -7, 7, -3, 7, 3, 3, 7, -3, 7, -7, 3);
            P(bronze, -6, -2, -2, -6, 2, -6, 6, -2, 6, 2, 2, 6, -2, 6, -6, 2);
            R(gold, -2, -5, 5); R(gold, -2, 5, 5); R(gold, -5, -2, 1, 5); R(gold, 5, -2, 1, 5);
            R(ink, -3, -3, 7, 7); R(f == 0 ? red : 0x69e1ff, -2, -2, 5, 5); R(f == 0 ? gold : white, -1, -1, 3, 3);
            At();
            if (f == 1)
            {
                Star(58, 29, 5, 0x5edcff); Star(66, 23, 4, lemon); Star(68, 39, 3, 0xff8a44);
                L(white, 56, 35, 67, 32); L(gold, 62, 40, 65, 43);
            }
            if (f == 2)
            {
                P(lav, 56, 34, 54, 31, 56, 28, 60, 27, 60, 24, 65, 23, 68, 25, 68, 28, 71, 30, 71, 34, 68, 37, 62, 37, 60, 35);
                Fill(white, 56, 32, 57, 29, 62, 28, 61, 25, 65, 24, 67, 27, 66, 29, 70, 31, 69, 34, 65, 32, 62, 34);
                R(grey, 57, 22, 3, 3); R(lav, 56, 21, 3, 2); Star(67, 17, 3, gold);
                R(0x564250, 47, 26, 3, 2); R(0x564250, 43, 28, 2);
            }
        }
        void Orb()
        {
            At(58, new[] { 29, 13, 21 }[f]);
            for (int j = -7; j <= 7; j++) for (int i = -7; i <= 7; i++)
            {
                int r = i * i + j * j;
                if (r > 50) continue;
                int a = f == 1 ? j : i, b = f == 1 ? -i : j;
                bool dark = a < 0;
                if (a * a + (b + 3) * (b + 3) < 12) dark = true;
                if (a * a + (b - 3) * (b - 3) < 12) dark = false;
                R(r >= 40 ? ink : dark ? red : white, i, j);
            }
            R(white, f == 1 ? 3 : -1, f == 1 ? 0 : -4, 2, 2);
            R(red, f == 1 ? -4 : -1, f == 1 ? 0 : 3, 2, 2);
            if (f == 1) { Star(9, -5, 3); Star(-8, 4, 2); L(lav, 3, 9, 3, 14); L(pearl, 6, 8, 6, 11); }
            if (f == 2) Star(9, 6, 3);
        }
        void Effects()
        {
            At();
            if (p == Pose.Recover || p == Pose.Launch)
            {
                int b = 71 + f * 3;
                L(m ? gold : bright, 6, b, 13, b + 3, 20, b + 4); L(pearl, 49, b + 5, 58, b + 3, 66, b - 1);
                Star(9 + f * 4, b - 5, 2); Star(57 - f * 3, b + 2, 3, white);
            }
            if (p == Pose.Treasure) Treasure();
            if (p == Pose.Special)
            {
                if (m) Furnace();
                else
                {
                    if (f == 0)
                    {
                        Rod(49, 34, 20, 29);
                        R(skin, 48, 33, 4, 3);
                        L(ink, 20, 29, 14, 31, 11, 35, 7, 37);
                        L(white, 20, 30, 14, 32, 11, 36, 7, 38);
                        R(pearl, 9, 36, 4, 3); R(white, 6, 39, 4, 3);
                    }
                    else Rod(f == 1 ? 56 : 55, f == 1 ? 29 : 43, f == 1 ? 64 : 67, f == 1 ? 11 : 48);
                    At();
                }
                if (!m && f == 1)
                {
                    L(white, 43, 4, 53, 5, 60, 8, 66, 14, 68, 20);
                    L(gold, 55, 4, 62, 7, 67, 12); Star(63, 9, 3);
                }
                else if (!m && f == 2)
                {
                    L(white, 67, 26, 69, 35, 68, 44, 63, 52, 57, 56);
                    L(gold, 70, 40, 69, 46, 64, 54); Star(59, 55, 4); Star(67, 31, 2);
                    for (int n = 0; n < 2; n++)
                    {
                        At(9 + n * 6, 15 + 19 * n); P(white, 0, 0, 5, 2, 2, 11, -3, 9); L(red, 1, 3, 2, 4, 0, 7);
                    }
                }
            }
            if (p == Pose.Trick)
            {
                if (!m) Orb(); else if (f > 0) { Star(6, 25, 3); L(white, 61, 21, 65, 24); R(gold, 64, 20, 4); }
            }
            At();
            if (p == Pose.Wave) Star(62, 13 + Wave * 3, 4, bright);
            if (p == Pose.Rest)
            {
                if (m) { R(lav, 47 + Wave * 5, 50, 10, 5); R(white, 48 + Wave * 5, 50, 8, 3); Star(61, 45, 3); }
                else
                {
                    At(44, 39 - f * 2);
                    P(0x296472, -5, -2, 5, -2, 3, 5, -3, 5); R(0x8eceba, -4, -1, 8, 3); R(white, -4, -2, 8);
                    L(pearl, 4, -4, 6, -6, 5, -8, 7, -10 - Wave);
                }
            }
            if (p == Pose.Nap) { int a = 6 + f * 6, b = 17 - 5 * f; R(steel, a, b, 6); L(steel, a + 5, b, a, b + 5); R(steel, a, b + 5, 6); }
            if (p == Pose.Shock || p == Pose.Look)
            {
                int a = m ? 2 : 59, b = 3 + Wave;
                R(ink, a, b, 6, 11); R(gold, a + 1, b + 1, 4, 9);
                R(ink, a, b + 12, 6, 5); R(gold, a + 1, b + 13, 4, 3);
                if (p == Pose.Look) { R(ink, a - 3, b, 8, 4); R(gold, a - 2, b + 1, 6, 2); R(ink, a - 3, b, 2, 6); }
            }
            if (p == Pose.Dash || p == Pose.Cruise && m)
            {
                Star(5 + f * 3, 46 + Wave * 6, 3, m ? gold : red); Star(9 + Wave * 4, 64, 2, white);
                if (p == Pose.Dash) { R(white, 1, 33, 11 + f); R(m ? lemon : bright, 4, 37, 9); R(lav, 0, 56, 10); }
            }
            if (p is Pose.Fall or Pose.Toss or Pose.Swing)
                for (int i = 0; i < 3; i++) R(lav, i == 1 ? 68 : 3 + i * 3, (f * 19 + i * 17) % 60, 1, 9);
        }
        void Treasure()
        {
            At(40, 42);
            if (m)
            {
                // A borrowed grimoire. One leaf flips across the spine.
                P(burgundy, -13, -9, 0, -6, 13, -9, 13, 5, 0, 9, -13, 5);
                P(pearl, -12, -10, -5, -9, 0, -6, 5, -9, 12, -10, 12, -6, 0, -3, -12, -6);
                L(gold, -11, -4, -11, 3, -3, 5); L(gold, 11, -4, 11, 3, 3, 5);
                L(ink, 0, -4, 0, 8);
                if (f == 1) P(white, 0, -5, 2, -14, 9, -16, 6, -9);
                Star(-6, 0, 3); Star(6, 0, 2);
                if (f == 2) { Star(19, -14, 4); Star(24, -22, 3, white); }
            }
            else
            {
                // A single coin drops into the donation box.
                P(0x9c4c2e, -13, -4, 13, -4, 12, 6, -12, 6);
                R(0xea9756, -10, -2, 21, 6); R(ink, -14, -6, 29, 4);
                R(0xc58249, -13, -6, 27, 2); R(ink, -6, -6, 13);
                for (int i = -10; i < 12; i += 4) R(0xa95636, i, -2, 1, 7);
                R(red, -4, -3, 9, 9); R(white, -1, -2, 3, 7); R(white, -3, 0, 7, 2);
                if (f != 2)
                {
                    int b = f == 0 ? -20 : -10;
                    P(gold, 10, b - 2, 12, b - 4, 16, b - 4, 18, b - 2, 18, b + 2, 16, b + 4, 12, b + 4, 10, b + 2);
                    R(bronze, 13, b - 1, 3, 3); R(lemon, 12, b - 3, 3);
                    Star(20, b - 5, 2);
                }
                else { Star(7, -10, 4); Star(-7, -11, 2, white); }
            }
        }
        public void Draw()
        {
            HairBack(); Legs(); Outfit(); if (m) Broom(); Arms(); Face(); if (m) Hat(); Effects();
        }
    }
}
