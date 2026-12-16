// The visit tracks share the colony's Arrive/Depart lifecycle. Each offset is an
// authored, held position relative to the reserved spot, in desktop pixels.
static partial class StageArt
{
    static StageArt()
    {
        void Pair(int id, int w, int h, int ax, string enter, string leave,
            int[]? inX = null, int[]? inY = null, int[]? outX = null, int[]? outY = null)
        {
            Tracks[(id, Pose.Arrive)] = new(w, h, ax, h / 2 + 44, enter, "01234566789-") { X = inX, Y = inY };
            Tracks[(id, Pose.Depart)] = new(w, h, ax, h / 2 + 44, leave, "-01234556789") { X = outX, Y = outY };
        }
        Pair(1, 180, 120, 122, "-00001112222", "0001112222--",
            [-112, -92, -72, -52, -32, -14, -4, 0, 0, 0, 0, 0], [10, 8, 6, 4, 2, -2, -4, -4, 0, 0, 0, 0],
            [0, 0, 0, 0, 4, 16, 36, 56, 76, 96, 116, 136], [0, 0, 0, 4, 6, 4, 0, -4, -8, -12, -16, -20]);
        Pair(9, 156, 144, 78, "001102222222", "00000112112-",
            [-38, -30, -22, -14, -6, 0, 0, 0, 0, 0, 0, 0], [-26, -14, -8, -4, 0, 0, 0, 0, 0, 0, 0, 0],
            [0, 0, 0, 0, 0, 0, 6, 14, 22, 30, 40, 50], [0, 0, 0, 0, 0, 0, 4, 0, -8, -18, -28, -38]);
        Pair(0, 148, 140, 74, "000011222222", "00000112222-",
            inY: [-24, -14, -4, 8, 4, 0, 0, 0, 0, 0, 0, 0], outY: [0, 0, 0, 0, 0, 0, 0, 0, -6, -16, -26, -36]);
        Pair(2, 140, 128, 70, "000011112222", "00011112222-");
        Pair(4, 160, 148, 80, "000111222222", "000011122---");
        Pair(8, 148, 140, 74, "000011222222", "0000111222--");
        for (int id = 11; id <= 21; id++)
        {
            int[]? inY = id switch
            {
                11 or 13 => [-44,-36,-28,-20,-12,-4,2,2,0,0,0,0],
                12 => [22,6,-8,-18,-24,-22,-16,-8,0,4,0,0],
                14 or 18 or 19 => [36,26,16,6,-4,-8,-6,-4,0,0,0,0],
                15 or 16 or 17 => [8,4,0,-4,-8,-6,-4,-2,0,0,0,0],
                _ => null
            };
            int[]? inX = id switch
            {
                12 => [-90,-80,-70,-60,-50,-40,-30,-20,-10,-2,0,0],
                14 or 18 => [-54,-48,-42,-36,-30,-24,-18,-12,-6,0,0,0],
                15 or 16 or 17 => [-32,-28,-24,-20,-16,-12,-8,-4,0,0,0,0],
                _ => null
            };
            Pair(id,192,176,96,"000011222222","00000112222-",inX,inY,
                inX?.Reverse().Select(x => -x).ToArray(), inY?.Reverse().ToArray());
            var solo = Track(208,184,104,136,"00111222",3,2,2,2,2,2,2,3);
            // Keep Youmu's full silhouette on the first and last holds.
            Tracks[(id,Pose.Special)] = id == 18 ? solo with { Light = "0" + solo.Light[1..^2] + "77" } : solo;
        }
        for(int id=22;id<=30;id++)
        {
            int[]? dx = id switch
            {
                23 or 24 => [-64,-56,-48,-40,-32,-24,-16,-8,-2,0,0,0],
                26 => [-46,-40,-34,-28,-22,-16,-10,-4,0,0,0,0],
                _ => null
            };
            int[]? dy = id switch
            {
                22 or 29 or 30 => [36,28,20,12,6,2,0,0,0,0,0,0],
                23 or 24 => [10,6,2,-2,-6,-10,-8,-6,-4,0,0,0],
                26 => [22,4,-12,-24,-28,-24,-12,0,6,2,0,0],
                27 => [-54,-44,-34,-24,-14,-4,4,6,2,0,0,0],
                _ => null
            };
            Pair(id,192,176,96,"000011222222","00000112222-",dx,dy,
                dx?.Reverse().Select(v=>-v).ToArray(),dy?.Reverse().ToArray());
            Tracks[(id,Pose.Special)] = Track(224,192,112,140,"00111222",3,2,2,2,2,2,2,3);
        }
    }

    // Keep the common idle cel exactly at the join. The two other cels are
    // different on departure where the action calls for a different silhouette.
    public static Bitmap VisitBody(int id, Pose pose, int frame)
    {
        bool enter = pose == Pose.Arrive;
        int phase = enter ? frame : 2 - frame;
        if (phase == 2) return Effects.Paint(id, Pose.Idle, 0);
        if (id == 1) return PixelArt.Ride(phase == 1);
        var ink = new Ink(new Stage(72, 88, 36, 88, "", ""), frame);
        if (id == 9) ink.Bat(enter ? phase == 0 : phase == 1);
        else if (id >= 22 && phase == 0) ink.NightToken(id, 0, 0);
        else if (id >= 11 && phase == 0) ink.SpringToken(id, 0, 0);
        else if (phase == 0) ink.Emblem(id, enter);
        else
        {
            using var source = Effects.Paint(id, Pose.Idle, id == 2 ? 0 : 2);
            ink.Unveil(id, source, enter);
        }
        return ink.Image;
    }

    sealed partial class Ink
    {
        const int Velvet = 0x251b3e, Wine = 0x81294f, Silk = 0xffcfde, Iris = 0x594383;
        void Disk(int x, int y, int r, int color)
        {
            for (int v = -r; v <= r; v++)
            {
                int span = (int)Math.Sqrt(r * r - v * v);
                Line(x - span, y + v, x + span, y + v, color);
            }
        }
        void Stamp(int x, int y, params string[] rows)
        {
            for (int v = 0; v < rows.Length; v++)
                for (int u = 0; u < rows[v].Length; u++)
                {
                    char c = rows[v][u];
                    if (c == '.') continue;
                    Dot(x + u, y + v, c switch
                    {
                        'd' => Velvet,
                        'v' => Iris,
                        'b' => 0x39305d,
                        'p' => 0xa2508f,
                        'r' => Red,
                        'R' => Rose,
                        'w' => White,
                        'g' => Gold,
                        's' => Silk,
                        'a' => 0xa9aecf,
                        'i' => Ice,
                        'c' => Cyan,
                        _ => Wine
                    });
                }
        }

        public void Bat(bool open)
        {
            // Scalloped wings with two ribs, tiny mob cap and the same scarlet bow.
            string[] wing = open
                ? [".........ddddd", "......dddbbbd.", "....ddbbvbbd..", "...dbvvbbbd...", "..dbvbppbbd...",
                   ".dbvpppbbbd...", ".dbbppbbppbd..", "dbpppbbpppbd..", "dbppbbpbbbbbdd", "dbpbdddd...dd.",
                   "dbdd..........", "dd............"]
                : ["dbbdd......", "dbvbbdd....", "dbppvbbdd..", ".dbpppbbbd.", ".dbbpppbvbd",
                   "..dbbppbvb.", "..dbbpbvbd.", "...dbbvbd..", "...dbbbd...", "....dbd....", "....dd....."];
            for (int i = 0; i < wing.Length; i++)
            {
                int y = i + (open ? -10 : 0);
                Stamp(3, y, wing[i]);
                Stamp(-3 - wing[i].Length, y, new string(wing[i].Reverse().ToArray()));
            }
            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1, origin = i == 0 ? -1 : 0;
                if (open)
                {
                    Line(origin + side * 8, -7, origin + side * 13, -9, 0xc68bb6);
                    Line(origin + side * 6, -4, origin + side * 8, -6, 0xc68bb6);
                }
                else Line(origin + side * 6, 1, origin + side * 11, 5, 0xc68bb6);
            }
            Stamp(-6, -6, ".dd......dd.", "dbvd....dvbd", "dbbvddddvbbd", ".dbvvvvvvbd.", ".dvbvvvvbbd.",
                ".dbbbbbbbbd.", ".dbwRbbRwbd.", ".dbRRbbRRbd.", "..dbwbbwbd..", "..dbbbbbbd..",
                "...dsrrsd...", "...dbssbd...", "....dbbd....", "...dd..dd...");
            Stamp(-5, -10, "....aaa....", "..aawwwaa..", ".awwwwwwwa.", "awwwwwwwwwa", "asssssssssa", "aasaaasaaas");
            Stamp(2, -10, ".rr..rr", "rRRrrRr", "rrrgRrr", ".rr..rr", "..r...r");
        }

        void Rune(int x, int y, bool tilted)
        {
            for (int j = -4; j <= 4; j++)
            {
                int a = x + (tilted ? j / 2 : -j / 2);
                Line(a - 2, y + j, a + 2, y + j, Math.Abs(j) == 4 ? Ruby : Cream);
                if (Math.Abs(j) < 3) Dot(a, y + j, Red);
                if (j is -2 or 1) Line(a - 1, y + j, a + 1, y + j, Red);
            }
        }
        void Snowflake(int x, int y, int r)
        {
            for (int i = 0; i < 6; i++)
            {
                int a = 30 + i * 60;
                int u = x + R(Cos(a) * r), v = y + R(Sin(a) * r);
                Line(x, y, u, v, i % 2 == 0 ? Ice : Cyan);
                int mid = R(r * .59);
                for (int s = -1; s <= 1; s += 2)
                    Line(x + R(mid * Cos(a)), y + R(mid * Sin(a)), x + R(mid * Cos(a) + .32 * r * Cos(a + s * 46)), y + R(mid * Sin(a) + .32 * r * Sin(a + s * 46)), Ice);
                Dot(u, v, White);
            }
        }
        public void Emblem(int id, bool enter)
        {
            switch (id)
            {
                case 0:
                    if (!enter) { Rune(-2, 0, true); Rune(2, -3, false); break; }
                    Disk(0, 0, 9, Ruby); Disk(0, 0, 8, Cream);
                    for (int j = -7; j <= 7; j++) Line(0, j, (int)Math.Sqrt(64 - j * j), j, Red);
                    Disk(0, -4, 4, Red); Disk(0, 4, 4, Cream); Disk(0, -4, 1, White); Disk(0, 4, 1, Red);
                    Arc(0, 0, 9, 9, 180, 265, Gold);
                    break;
                case 2:
                    Disk(0, 0, 9, Iris); Disk(0, 0, 8, Velvet);
                    Stamp(-5, -2, ".RR....RR.", ".gw....gw.", ".rg....rg.", "..........", "...w..w...");
                    Stamp(2, -9, ".rr..rr", "rRRrrRr", "rrrgRrr", ".rr..rr");
                    break;
                case 4:
                    Snowflake(0, 0, 10); Gem(0, 0, 4, Blue); break;
                case 8:
                    Disk(0, -11, 3, Gold); Disk(0, -11, 2, Night);
                    Disk(0, 0, 10, Navy); Disk(0, 0, 9, Gold); Disk(0, 0, 8, Amber); Disk(0, 0, 7, Night);
                    Arc(0, 0, 6, 6, 0, 359, White, 30);
                    Line(0, 0, 0, -5, White); Line(0, 0, enter ? 4 : -4, -2, Ice); Dot(0, 0, Gold);
                    break;
            }
        }
        public void Unveil(int id, Bitmap b, bool enter)
        {
            if (id == 2) { Disk(0, 0, 17, Velvet); Arc(0, 0, 17, 17, 90, 280, Plum); }
            for (int v = -22; v < 22; v++) for (int u = -18; u < 18; u++)
            {
                var c = b.GetPixel(36 + 2 * u, 44 + 2 * v);
                if (c.A == 0) continue;
                if (id == 2 && (v > 1 || v < -19 || Math.Abs(u) > 12)) continue;
                if (id == 8 && (v + 22) % 4 == 0) continue;
                int normal = c.ToArgb() & 0xffffff;
                int color = id switch
                {
                    0 => (u + v + 44) % 7 < 2 ? Gold : enter ? Silk : Red,
                    4 => (u - v + 44) % 13 < 3 ? White : (u + v + 44) % 11 < 4 ? Ice : Cyan,
                    8 => (v + 22) % 4 == 1 ? Ice : (v + 22) % 4 == 2 ? Blue : 0x889bda,
                    >= 11 when (u + 2*v + 66) % 6 == 0 => White,
                    >= 22 when v > (enter ? 1 : -6) => NightColor(id),
                    >= 11 when v > (enter ? 1 : -6) => SpringColor(id),
                    _ => normal
                };
                Dot(u, v, color);
            }
            if (id == 2)
            {
                for (int j = -12; j <= 12; j++) Line(j, -2 - Math.Abs(j) / 4, j, 5, Velvet);
                Arc(0, -6, 14, 5, 8, 172, Iris);
                for (int j = -1; j <= 1; j += 2)
                    Stamp(8*j-2, -5, ".sss.", "wswsw", "sssso", ".ooo.");
            }
        }
        public void Visit(int id, bool enter)
        {
            switch (id)
            {
                case 1: Comet(enter); break;
                case 9: Moon(enter); break;
                case 0: Charms(enter); break;
                case 2: Nightfall(enter); break;
                case 4: Glacier(enter); break;
                case 8: Seconds(enter); break;
            }
        }
        void Comet(bool enter)
        {
            bool star = enter ? f == 0 : f >= 8;
            int count = enter ? new[] { 5, 9, 10, 9, 8, 6, 5, 4, 3, 2 }[f] : new[] { 2, 4, 5, 6, 8, 9, 10, 10, 8, 4 }[f];
            if (star)
            {
                int r = f == 9 ? 2 : 5;
                Star(0, 0, r, Gold);
                for (int i = 0; i < 3; i++) Line(-3, -1 + i, -(8 + i * 4), i + 1, i == 1 ? White : Amber);
                if (r == 5) Arc(0, 0, 7, 7, 0, 360, Cream, 10);
            }
            for (int i = 0; i < count; i++)
            {
                int x = -18 - ((11 * i + 7 * f) % 37);
                int y = (star ? 0 : 8) + ((i * 7 + f * 3) % 17) - 8;
                Star(x, y, i == 1 ? 3 : i % 3 == 0 ? 1 : 0, i % 3 == 1 ? Gold : Ice);
            }
            if (enter ? f is >= 1 and <= 5 : f is >= 3 and <= 7)
            {
                int length = enter ? 30 - 3 * f : 5 + 3 * f;
                Line(-18, 9, -18 - length, 11, Amber); Line(-18, 8, -12 - length, 9, Cream);
                Line(-21, 6, -21 - length, 6, Gold);
                Line(-18, -7, -18 - length / 2, -7, Ice);
            }
            if (enter && f >= 5)
            {
                // Stars overtake the broom as she brakes.
                Star(13 + 2 * (f - 5), 10 - 5 * (f - 5), f < 8 ? 2 : 1, Gold);
                Star(-6 + 6 * (f - 5), 20 - (f - 5), 1, Cream);
            }
            if (!enter && f <= 3) Star(-16 - f * 2, 7, 1 + f, Gold);
        }
        void Moon(bool enter)
        {
            int d = enter ? f - 4 : f - 3;
            if (d <= 2)
            {
                int r = enter ? 9 + 2 * f : 26 - 2 * f;
                Arc(-2, -2, r, r, 102 + f * 8, 318 + f * 8, Silk);
                Arc(-2, -2, r - 1, r - 1, 135 + f * 8, 260 + f * 8, Rose);
                Star(-2 + R(r * Cos(318 + f * 8)), -2 + R(r * Sin(318 + f * 8)), 2, Cream);
            }
            // Scarlet vapour masks the change from wings to the full silhouette.
            if (d is >= -1 and <= 2)
            {
                int r = d < 1 ? 11 + d * 3 : 14 + d * 5;
                for (int j = 0; j < 11; j++)
                {
                    int a = j * 33 + f * 19;
                    int x = R(Cos(a) * r), y = R(Sin(a) * r * .85);
                    int size = d == 0 ? 6 : d == 1 ? 4 : 2;
                    Disk(x, y, size, Wine); Disk(x, y - 1, size - 1, Red);
                    if (d <= 0 || j % 2 == 0) Star(x - 1, y - 2, 1, Rose);
                }
            }
            for (int j = 0; j < (enter ? 5 : 4); j++)
            {
                int a = j * 83 + f * 12;
                int r = enter ? 20 + f : 20 + f % 4;
                int x = R(Cos(a) * r), y = R(Sin(a) * r * .82);
                if (!enter && f == 9) { Star(x - 10, y + 6, j % 2, Rose); continue; }
                if (enter && f > 7 && j > 1) continue;
                Line(x, y, x + 1, y - 1, j % 2 == 0 ? Rose : Red); Dot(x - 1, y, Silk);
            }
            if (!enter && f == 9) Star(0, 0, 2, Rose);
        }
        void Charms(bool enter)
        {
            for (int j = 0; j < 4; j++)
            {
                int a = 90 * j + (enter ? f * 19 : 180 - 17 * f);
                int r = enter ? 12 + 2 * f : 30 - 2 * f;
                int x = R(Cos(a) * r), y = R(Sin(a) * r * .84);
                if ((enter && f >= 8) || (!enter && f >= 7)) Star(x, y, 1, Gold);
                else Rune(x, y, (j + f) % 2 == 0);
                Arc(0, 0, r, R(r * .84), a - 42, a - 12, j % 2 == 0 ? Rose : Gold, 5);
            }
            if (enter && f >= 5)
            {
                Arc(0, 19, 24, 5, 5, 175, Gold, 2);
                Star(20 - f, 24, 2, Cream);
            }
            if (!enter && f >= 6) { Star(-5, 8, 2, Gold); Star(7, 15, 1, Rose); }
        }
        void Nightfall(bool enter)
        {
            int r = enter ? new[] { 11, 14, 17, 19, 21, 22, 23, 26, 29, 31 }[f] : new[] { 30, 28, 26, 23, 21, 18, 15, 12, 10, 7 }[f];
            if (enter ? f < 7 : f > 1 && f < 9)
            {
                // A scalloped lid of darkness opens from the centre or folds shut.
                for (int j = 0; j < 18; j++)
                {
                    int a = j * 20 + f * 7;
                    int x = R(r * Cos(a)), y = R(r * .9 * Sin(a));
                    int size = (enter ? f : 9 - f) is 3 or 4 or 5 ? 6 : 3;
                    Disk(x, y, size, Plum); Disk(x, y, size - 1, Velvet);
                }
            }
            for (int j = 0; j < 7; j++)
            {
                int a = 51 * j + f * 8, x = R(r * Cos(a)), y = R(.88 * r * Sin(a));
                if (enter ? f >= 7 : f == 9)
                {
                    if (j % 2 == 0) Star(x, y, 1, Lilac);
                }
                else { Disk(x, y, 1, Velvet); Dot(x, y, j % 2 == 0 ? Gold : Lilac); }
            }
            if (!enter && f == 9) { Dot(-2, 0, Gold); Dot(2, 0, Gold); }
        }
        void Glacier(bool enter)
        {
            int k = enter ? f : Math.Min(f + 1, 9);
            if (k is >= 2 and <= 5)
            {
                int r = k == 2 ? 14 : 20;
                for (int j = 0; j < 6; j++)
                {
                    int a = j * 60;
                    int x = R(r * Cos(a)), y = R(1.33 * r * Sin(a));
                    Line(x, y, R(r * Cos(a + 60)), R(1.33 * r * Sin(a + 60)), j % 2 == 0 ? Cyan : Ice);
                    if (k == 4) Line(x, y, 0, 0, White);
                    Gem(x, y, 3, Blue);
                }
            }
            int radius = k <= 5 ? (enter ? 12 + 2 * k : 29 - 2 * k) : 18 + (k - 5) * 3;
            for (int j = 0; j < 9; j++)
            {
                int a = 40 * j + f * 5, x = R(radius * Cos(a)), y = R(radius * .85 * Sin(a));
                if (k > 7 && j % 2 == 0) continue;
                if (j % 3 == 0 && k <= 7) Snowflake(x, y, 4);
                else if (k < 9) Gem(x, y, 1 + (f + j) % 3, j % 2 == 0 ? Blue : Cyan);
                else Star(x, y, 1, Ice);
            }
        }
        void Seconds(bool enter)
        {
            int r = enter ? Math.Min(26, 12 + 3 * f) : Math.Max(10, 26 - 2 * f);
            if (enter ? f < 8 : f < 7) Arc(0, 0, r, r, -90, 270, 0x96c2f0, 6);
            for (int j = 0; j < 12; j++)
            {
                int a = 30 * j - 90;
                if (enter && f >= 6 && j < (f - 6) * 3) continue;
                if (!enter && f >= 7 && j % 3 != 0) continue;
                Line(R((r - 1) * Cos(a)), R((r - 1) * Sin(a)), R((r + 2) * Cos(a)), R((r + 2) * Sin(a)), j % 3 == 0 ? Gold : Ice);
            }
            if (enter ? f <= 4 : f >= 3 && f <= 7)
            {
                int a = enter ? -210 + f * 30 : -90 + (f - 3) * 60;
                Line(0, 0, R((r - 1) * Cos(a)), R((r - 1) * Sin(a)), Gold);
                Star(R(r * Cos(a)), R(r * Sin(a)), 2, White);
            }
            if (f is >= 3 and <= 5)
                for (int i = -2; i <= 2; i++)
                {
                    int x = i % 2 == 0 ? -28 : -21;
                    Line(x, i * 6, 49 + x, i * 6, i == 0 ? Ice : Blue);
                    Star(49 + x, i * 6, 1, White);
                }
            if (!enter && f >= 8) { Line(-22, 0, 22, 0, f == 8 ? Ice : Blue); Star(0, 0, f == 8 ? 4 : 2, Gold); }
        }
    }
}
