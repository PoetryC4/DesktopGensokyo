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
        foreach(int id in new[]{3,5,6,7,10})
        {
            int[] lift = id switch
            {
                3 => [22,16,10,4,-4,-8,-6,-4,-2,0,0,0],
                5 => [-36,-28,-18,-8,-2,4,2,0,0,0,0,0],
                6 => [12,6,-2,-8,-12,-6,0,4,2,0,0,0],
                7 => [8,6,4,2,0,-2,-4,-2,0,0,0,0],
                _ => [-24,-16,-8,0,6,2,-4,-2,0,0,0,0]
            };
            Pair(id,192,176,96,"000111222222","00000011122-",inY:lift,outY:lift.Reverse().ToArray());
        }
        foreach (int id in Roster.Ids) foreach (var action in Animations.Solos)
        {
            bool four = id == 10 && action == Pose.Special;
            string keys = four ? QuartetBody : id < 11 ? GrandScarletBody(id, action)
                : id < 22 ? GrandSpringBody(id, action) : id<31 ? GrandNightBody(id, action)
                : id < 44 ? GrandMountainBody(id,action) : id < 61 ? GrandLotusBody(id,action) : GrandFinaleBody(id,action);
            string body = Animations.Hold(keys), light = Animations.Hold(Stage.Indices);
            Tracks[(id, action)] = four ? new(320, 272, 160, 200, body, light)
                : new(304, 224, 152, 156, body, light);
        }
        foreach(int id in Roster.Ids)
        {
            string beats = Animations.Sequence(id, Pose.Encore);
            // The final neutral pose has no light. Each preceding cel advances its own drawing.
            Tracks[(id,Pose.Encore)] = new Stage(224,176,112,132,beats,beats[..^2]+"--");
        }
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

        }
        // Twelve held positions. A few travellers coast in from the edge,
        // others bob in water, materialise midair, or bounce on landing.
        for(int id=61;id<Roster.Count;id++)
        {
            int[]? dx=id switch
            {
                61 or 83=>[-112,-86,-60,-34,-12,2,8,4,0,0,0,0],
                62 or 64 or 75 or 87=>[-76,-64,-52,-40,-28,-16,-4,2,0,0,0,0],
                67 or 81=>[-26,-26,-26,-26,16,12,8,4,0,0,0,0],
                69 or 73 or 79=>[-88,-74,-60,-46,-32,-18,-8,-2,0,0,0,0],
                77=>[-116,-94,-72,-50,-28,-6,8,12,6,0,0,0],
                78=>[72,54,36,18,0,-18,-28,-16,-6,0,0,0],
                71 or 85 or 89=>[-4,-14,-22,-26,-22,-10,4,12,8,0,0,0],
                _=>null
            };
            int[] dy=id switch
            {
                66=>[4,-12,-20,-14,4,-8,-14,-10,0,0,0,0],
                65 or 68 or 80 or 83=>[-74,-54,-34,-14,6,-6,-12,-6,0,0,0,0],
                73 or 79=>[8,4,0,-4,-8,-6,0,6,4,0,0,0],
                69 or 77 or 87=>[28,16,4,-8,-20,-22,-16,-8,0,0,0,0],
                63 or 70 or 72 or 84 or 88=>[42,34,26,18,10,2,-6,-4,-2,0,0,0],
                67 or 74 or 81=>[0,0,0,0,0,0,0,0,0,0,0,0],
                78=>[54,42,30,18,6,-6,-18,-10,-4,0,0,0],
                71 or 85 or 89=>[20,14,4,-8,-18,-22,-16,-8,-2,0,0,0],
                _=>[-40,-32,-24,-16,-8,0,6,4,0,0,0,0]
            };
            int[] retreat=id switch {
                66 or 84=>[0,0,0,0,-6,-10,-6,2,14,26,38,50],
                63 or 64 or 70 or 85 or 89=>[0,0,0,0,2,-2,-8,-16,-24,-32,-40,-48],
                _=>dy.Reverse().ToArray()
            };
            Pair(id,232,192,116,"000111222222","00000011122-",dx,dy,
                dx?.Reverse().Select(x=>-x).ToArray(),retreat);
        }
        for(int id=44;id<=60;id++)
        {
            // A cloud ride, a suspended barrel, a cat cart or a ship all have
            // different momentum. The last hold lands exactly on the idle cel.
            int[]? dx=id switch {
                44 or 45=>[-74,-60,-46,-32,-18,-6,2,4,0,0,0,0],
                47=>[-48,-30,-10,8,18,20,14,8,2,0,0,0],
                49=>[-68,-62,-50,-40,-32,-18,-6,0,0,0,0,0],
                51 or 59=>[-124,-92,-64,-34,-10,6,12,8,4,0,0,0],
                53=>[24,30,22,10,-26,-12,-6,0,0,0,0,0],
                54 or 57=>[-64,-54,-44,-34,-24,-16,-10,-6,-2,0,0,0],
                55=>[-28,-14,6,16,20,14,6,-4,-6,-2,0,0],
                60=>[0,18,26,8,-14,-22,-12,-4,0,0,0,0],
                _=>null
            };
            int[] dy=id switch {
                44 or 55=>[-62,-56,-50,-44,-36,-28,-20,-12,-6,-2,0,0],
                45 or 49=>[-32,-20,-6,4,-6,-14,-8,-2,4,0,0,0],
                46=>[-90,-72,-48,-18,6,-8,-16,-10,0,4,0,0],
                47=>[-28,-12,-2,0,-6,-8,-4,0,0,0,0,0],
                48 or 54 or 58=>[38,32,22,12,2,-6,-8,-4,-2,0,0,0],
                50 or 53=>[4,-4,-12,-18,-22,-18,-12,-6,-2,0,0,0],
                51 or 57=>[0,-4,-6,-4,0,4,6,2,-4,-2,0,0],
                52=>[-82,-60,-40,-18,2,6,2,-6,-4,0,0,0],
                56 or 59=>[12,4,-8,-18,-24,-24,-18,-12,-6,-2,0,0],
                _=>[-46,-38,-28,-18,-12,-8,-6,-2,0,0,0,0]
            };
            Pair(id,232,192,116,"000111222222","00000011122-",dx,dy,
                dx?.Reverse().Select(x=>-x).ToArray(),dy.Reverse().ToArray());
        }
        for(int id=31;id<=43;id++)
        {
            int[]? dx=id switch {
                33=>[-136,-104,-72,-40,-16,4,10,4,0,0,0,0],
                34=>[-68,-58,-48,-38,-28,-18,-10,-4,0,0,0,0],
                36 or 38=>[-32,-14,2,16,20,12,4,0,-2,0,0,0],
                39 or 40=>[-76,-60,-44,-32,-20,-10,-4,0,0,0,0,0],
                43=>[-60,-50,-40,-30,-22,-16,-10,-4,0,0,0,0],
                _=>null
            };
            int[] dy=id switch {
                31 or 32 or 37 => [34,26,16,6,-2,-6,-4,-2,0,0,0,0],
                33 => [-22,-14,-8,-2,4,2,0,0,0,0,0,0],
                34 => [0,4,6,6,4,2,-2,-2,0,0,0,0],
                35 or 42 => [-56,-40,-24,-8,8,6,0,-2,0,0,0,0],
                36 => [-52,-46,-38,-32,-26,-18,-12,-4,0,0,0,0],
                38 or 41 => [26,18,8,-4,-14,-16,-10,-4,0,0,0,0],
                39 => [32,14,-4,-18,-24,-14,-8,-2,4,0,0,0],
                40 => [4,-8,-16,-20,-18,-8,2,4,0,0,0,0],
                _ => [0,-22,-32,-24,0,-10,-14,-8,0,-4,0,0]
            };
            Pair(id,216,184,108,"000111222222","00000011122-",dx,dy,
                dx?.Reverse().Select(x=>-x).ToArray(),dy.Reverse().ToArray());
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
        else if (id >= 61 && phase == 0) ink.FinaleToken(id,0,0,frame);
        else if (id >= 44 && phase == 0) ink.LotusToken(id,0,0,frame);
        else if (id >= 31 && phase == 0) ink.JourneyToken(id,0,0);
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
                case 3: Daisy(0,0,7); break;
                case 5: LotusBud(0,0,8); break;
                case 6: Spellbook(0,0,Red); break;
                case 7: Spellbook(0,3,Plum); Crescent(0,-7,6); break;
                case 10: Gem(0,0,10,Rose); Arc(0,0,12,12,10,350,Cyan,15); break;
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
                    3 or 5 or 6 or 7 or 10 when (u+v+44)%5==0 => White,
                    3 or 5 or 6 or 7 or 10 when v > (enter ? 3 : -5) => EntryHue(id),
                    4 => (u - v + 44) % 13 < 3 ? White : (u + v + 44) % 11 < 4 ? Ice : Cyan,
                    8 => (v + 22) % 4 == 1 ? Ice : (v + 22) % 4 == 2 ? Blue : 0x889bda,
                    >= 11 when (u + 2*v + 66) % 6 == 0 => White,
                    >= 61 when v > (enter ? 1 : -6) => Effects.Accent[id],
                    >= 44 when v > (enter ? 1 : -6) => LotusHue(id),
                    >= 31 when v > (enter ? 1 : -6) => JourneyInk(id),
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
                case 3 or 5 or 6 or 7 or 10: ScarletVisit(id,enter); break;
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
