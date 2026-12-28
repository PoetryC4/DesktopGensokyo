// Shared by the whole colony. Local civil time drives the calendar; a separate
// clock holds one weather sample for a while, independent of the number of pets.
sealed class Climate
{
    enum Season { Winter, Spring, Summer, Autumn }
    enum Period { Dawn, Day, Dusk, Night }

    static readonly string[] Seasons = ["冬", "春", "夏", "秋"];
    static readonly string[] Periods = ["清晨", "白天", "傍晚", "夜晚"];
    readonly Random weatherRandom;
    DateTime now, due;
    readonly System.Globalization.ChineseLunisolarCalendar lunar = new();
    bool moonDays;
    bool Moonlit => moonDays && Night;
    Season season;
    Period period;
    Pose sampled;
    Pose? manual;
    internal Pose? ManualWeather => manual;
    double remaining;
    Pose Weather => manual ?? sampled;
    bool Night => period == Period.Night;
    public bool Evening => Night || period == Period.Dusk;
    bool Day => period == Period.Day;
    bool NewYear => now.Month == 1 && now.Day <= 3;
    bool Halloween => now.Month == 10 && now.Day == 31;
    public bool GardenSeason => season is Season.Spring or Season.Autumn;
    public bool FestivalDay => NewYear || Halloween || now.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
    public bool TeaTime => now.Hour is >= 15 and < 17;
    public bool Quiet => now.Hour < 7 || now.Hour > 22 || (now.Hour == 22 && now.Minute >= 30);
    // Clear skies are possible all night. Only a deliberate preview can show sunshine then.
    public Pose? Reaction => Night && manual == null && sampled == Pose.Sun ? null : Weather;

    public Climate() : this(DateTime.Now, new Random()) { }
    Climate(DateTime local, Random random)
    {
        weatherRandom = random;
        Tick(local, 0);
    }

    // Percentages per draw in the order clear / breeze / rain / snow.
    static Pose WeatherAt(Season s, int roll)
    {
        (int clear, int wind, int rain) = s switch
        {
            Season.Spring => (46, 28, 26),
            Season.Summer => (57, 17, 26),
            Season.Autumn => (56, 30, 14),
            _ => (52, 24, 9)
        };
        if (roll < clear) return Pose.Sun;
        if (roll < clear + wind) return Pose.Breeze;
        return roll < clear + wind + rain ? Pose.Rain : Pose.Snow;
    }

    public void Tick(DateTime local, double dt)
    {
        if(local.Date != now.Date)
            moonDays = local >= lunar.MinSupportedDateTime && local <= lunar.MaxSupportedDateTime
                && lunar.GetDayOfMonth(local) is 15 or 16;
        now = local;
        period = local.Hour switch { < 5 => Period.Night, < 8 => Period.Dawn, < 17 => Period.Day, < 20 => Period.Dusk, _ => Period.Night };
        Season current = (Season)(local.Month % 12 / 3);
        remaining -= Math.Max(0, dt);
        // Even if the animation timer was paused or clamped after sleep, refresh on wake.
        if (current == season && remaining > 0 && local < due) return;
        season = current;
        sampled = WeatherAt(season, weatherRandom.Next(100));
        remaining = weatherRandom.Next(480, 1081);
        due = local.AddSeconds(remaining);
    }

    public string Status
    {
        get
        {
            string sky = Weather switch { Pose.Sun => Night ? "晴夜" : "晴天", Pose.Rain => "雨天", Pose.Snow => "雪天", _ => "微风" };
            string festival = NewYear ? " · 新年" : Halloween ? " · 万圣节" : "";
            if (Moonlit) festival += " · 望月夜";
            return $"{now:HH:mm} · {Seasons[(int)season]}季 · {Periods[(int)period]} · {sky}（{(manual == null ? "随机" : "指定")}）{festival}{(Quiet ? " · 夜间勿扰" : "")}";
        }
    }

    public string SetWeather(string arg)
    {
        switch (arg.Trim().ToLowerInvariant())
        {
            case "": return Status + "\nweather auto / sun / breeze / rain / snow";
            case "auto": case "自动": case "随机": manual = null; break;
            case "sun": case "晴": case "晴天": manual = Pose.Sun; break;
            case "breeze": case "风": case "微风": manual = Pose.Breeze; break;
            case "rain": case "雨": case "雨天": manual = Pose.Rain; break;
            case "snow": case "雪": case "雪天": manual = Pose.Snow; break;
            default: return "weather auto / sun / breeze / rain / snow";
        }
        return Status;
    }

    double Presence(int id)
    {
        double rate = id switch
        {
            0 => (Night ? .6 : 1) * (NewYear ? 1.5 : 1),
            1 => (Night ? .9 : 1) * (season switch { Season.Autumn => 1.2, Season.Winter => .8, _ => 1 }),
            2 => Night ? 1.8 : Day ? .55 : 1,
            3 or 4 => (Night ? .5 : 1) * (season switch { Season.Summer => 1.5, Season.Winter => 1.4, Season.Spring => .9, _ => .8 }),
            >= 5 and <= 10 => (Night ? 1.4 : Day ? .6 : 1) * (season == Season.Winter ? 1.1 : 1),
            11 => season switch { Season.Winter => 1.9, Season.Summer => .3, _ => .8 },
            12 => period is Period.Dawn or Period.Dusk ? 1.6 : 1,
            14 => season switch { Season.Spring => 2, Season.Winter => .35, _ => .9 },
            15 or 16 or 17 => period == Period.Dusk ? 1.45 : Quiet ? .65 : 1,
            18 or 19 => season == Season.Spring ? 1.6 : 1,
            20 => period == Period.Dawn ? 1.5 : 1,
            21 => Night ? 1.8 : Day ? .6 : 1,
            22 => NewYear ? 2 : period == Period.Dusk ? 1.6 : 1,
            23 => Night ? (season is Season.Summer or Season.Autumn ? 2 : 1.45) : Day ? .55 : 1,
            24 => (Night || period == Period.Dusk ? 1.7 : .65) * (Weather == Pose.Rain ? .65 : 1),
            25 => Moonlit ? 1.8 : Day ? 1.3 : 1,
            26 => Day ? 1.25 : .9,
            27 or 28 or 29 => Moonlit ? 2 : Night ? 1.35 : 1,
            30 => Night ? 1.4 : 1,
            31 => season switch { Season.Spring=>1.6,Season.Winter=>.5,_=>1 },
            32 => (Day ? 1.35 : .8) * (season switch { Season.Spring or Season.Summer=>1.45,Season.Winter=>.45,_=>1 }),
            33 => period is Period.Dawn or Period.Dusk ? 1.5 : 1,
            34 or 35 => period==Period.Dusk ? 1.5 : 1,
            36 or 37 => season switch { Season.Autumn=>2,Season.Winter=>.45,_=>.75 },
            38 => now.Month==3 && now.Day==3 ? 2 : 1,
            39 => Weather==Pose.Rain ? 1.65 : 1,
            40 => season==Season.Autumn ? 1.35 : 1,
            41 or 42 => FestivalDay ? 1.5 : period==Period.Dawn ? 1.3 : 1,
            43 => season==Season.Winter ? .5 : Weather==Pose.Rain || season==Season.Summer ? 1.65 : 1,
            44 => Weather is Pose.Breeze or Pose.Rain ? 1.5 : 1,
            45 => season==Season.Summer ? 1.5 : 1,
            46 or 47 or 48 or 49 or 50 or 51 or 53 => Evening ? 1.35 : .9,
            52 => Weather==Pose.Snow || season==Season.Winter ? 1.5 : 1,
            55 => Weather==Pose.Rain ? 1.8 : Halloween ? 1.6 : 1,
            54 or 56 or 57 or 58 or 59 => period is Period.Dawn or Period.Dusk ? 1.3 : 1,
            60 => Night ? 1.6 : 1,
            61 => Evening ? 1.35 : 1,
            62 or 63 or 64 => (Night ? .55 : 1.2) * (season==Season.Summer ? 1.3 : 1),
            65 => period==Period.Dawn ? 1.7 : Night ? .6 : 1,
            >=66 and <=70 => (Night ? .8 : 1) * (FestivalDay ? 1.2 : 1),
            71 => Evening ? 1.35 : 1,
            72 => FestivalDay ? 1.8 : Evening ? 1.3 : 1,
            73 => (Evening ? 1.3 : 1)*(season==Season.Summer ? 1.2 : 1),
            75 when Moonlit => 1.85,
            >=74 and <=80 => (Evening ? 1.3 : 1)*(season==Season.Autumn ? 1.1 : 1),
            81 => Evening ? 1.5 : .8,
            82 => period==Period.Dawn ? 1.45 : 1,
            87 when Halloween => 2,
            >=83 and <=89 => (Night ? 1.2 : .9)*(Moonlit ? 1.4 : 1)*(FestivalDay ? 1.2 : 1),
            _ => 1
        };
        rate *= (Weather, id) switch
        {
            (Pose.Sun, 62) when Day => 1.25,
            (Pose.Rain, 68 or 73 or 80) => 1.35,
            (Pose.Breeze, 61 or 76 or 77 or 86) => 1.25,
            (Pose.Snow, 4 or 11) => 1.4,
            (Pose.Rain, 6 or 7 or 9 or 13) => 1.3,
            (Pose.Breeze, 3 or 14 or 19) => 1.2,
            (Pose.Sun, 9 or 10) when Day => .8,
            _ => 1
        };
        return Math.Clamp(rate, .2, 2);
    }

    // Weighted reservoir sampling: only consider the caller's unoccupied slots.
    public int Pick(IEnumerable<int> available, Random rng, Landmark? attraction = null)
    {
        int choice = -1;
        double total = 0;
        foreach (int id in available)
        {
            double weight = Presence(id) * (attraction?.Welcomes(id)==true ? Landmark.Boost : 1);
            total += weight;
            if (rng.NextDouble() * total < weight) choice = id;
        }
        return choice;
    }

    // Slot order matches Acts.Name. Quiet hours use an allow-list, so a future
    // large effect cannot play by accident. Direct clicks bypass this picker.
    static bool Subtle(int id, Pose action) => id switch
    {
        0 => action == Pose.Skill,
        1 => action is Pose.Treasure or Pose.Skill,
        2 => action is Pose.Trick or Pose.Flourish,
        3 => action is Pose.Trick or Pose.Flourish,
        4 => action is Pose.Special or Pose.Trick,
        5 => action is Pose.Special or Pose.Flourish,
        6 => action is Pose.Treasure or Pose.Flourish,
        7 => action is Pose.Trick or Pose.Flourish,
        8 => action is Pose.Treasure or Pose.Skill or Pose.Flourish,
        9 => action is Pose.Skill or Pose.Flourish,
        10 => action is Pose.Treasure,
        11 or 12 => action is Pose.Skill or Pose.Trick,
        13 or 20 => action is Pose.Trick or Pose.Treasure or Pose.Skill,
        14 or 19 => action is Pose.Skill or Pose.Flourish,
        15 => action is Pose.Treasure or Pose.Flourish,
        16 => action == Pose.Treasure,
        17 => action == Pose.Skill,
        18 => action is Pose.Trick or Pose.Skill,
        21 => action is Pose.Trick or Pose.Skill,
        22 or 29 => action is Pose.Trick or Pose.Treasure,
        23 or 26 or 27 => action is Pose.Trick or Pose.Treasure or Pose.Flourish,
        24 or 25 => action == Pose.Flourish,
        28 => action is Pose.Skill or Pose.Flourish,
        30 => action is Pose.Treasure or Pose.Flourish,
        32 or 34 or 39 or 43 => action == Pose.Treasure,
        36 => action == Pose.Trick,
        40 => action == Pose.Flourish,
        44 or 48 or 51 or 57 or 59 or 60 => action==Pose.Skill,
        45 or 50 or 52 or 53 or 54 or 55 => action==Pose.Treasure,
        46 => action==Pose.Treasure,
        47 => action==Pose.Special,
        49 or 56 or 58 => action==Pose.Trick,
        61 or 62 or 63 or 67 or 70 or 74 or 75 or 79 or 82 or 83 or 86 => action==Pose.Treasure,
        64 or 65 or 68 or 71 or 73 or 85 => action==Pose.Trick,
        69 or 78 or 80 or 81 or 87 => action==Pose.Encore,
        _ => action == Pose.Skill
    };

    double ActionWeight(int id, Pose action)
    {
        if (Quiet && !Subtle(id, action)) return 0;
        return (id, action) switch
        {
            (3 or 14 or 19, Pose.Encore) when season == Season.Spring => 1.8,
            (4 or 11, Pose.Encore) when Weather == Pose.Snow => 1.9,
            (15 or 16 or 17 or 24, Pose.Encore) when period == Period.Dusk => 1.7,
            (23 or 27 or 28 or 29 or 30, Pose.Encore) when Moonlit => 1.7,
            (0, Pose.Treasure) => NewYear ? 2 : Day ? 1 : 0,
            (0, Pose.Skill) when season == Season.Autumn || period == Period.Dawn => 1.5,
            (1, Pose.Treasure) when Night => 1.5,
            (1, Pose.Skill) => season == Season.Winter ? .4 : season == Season.Autumn ? 1.8 : Night ? 1.3 : 1,
            (2, Pose.Special) => Night ? 1.8 : Day ? .4 : 1,
            (2, Pose.Skill) => Night ? 1.4 : .5,
            (3, Pose.Trick) => Weather == Pose.Snow ? .2 : season == Season.Summer ? 1.8 : .5,
            (3, Pose.Flourish) => Weather == Pose.Snow || season == Season.Winter ? 1.8 : .6,
            (4, Pose.Trick) when season == Season.Summer => 1.8,
            (4, Pose.Treasure) => Weather == Pose.Snow || season == Season.Winter ? 1.9 : season is Season.Spring or Season.Summer ? .3 : 1,
            (5, Pose.Special) when Day => now.Hour is >= 13 and < 15 ? 2 : 1.8,
            (5, Pose.Trick) when period == Period.Dawn => 1.5,
            (6, Pose.Treasure) or (7, Pose.Trick) when Weather == Pose.Rain => 1.5,
            (8, Pose.Treasure) => TeaTime ? 1.8 : Night ? 1.3 : 1,
            (9, Pose.Special) => Weather == Pose.Rain || (Day && Weather == Pose.Sun) ? 1.8 : .4,
            (9, Pose.Treasure) => Halloween ? 2 : Night ? 1.5 : Day ? .4 : 1,
            (9, Pose.Skill) when TeaTime => 1.8,
            (10, Pose.Flourish) => Halloween ? 2 : Night ? 1.4 : Day ? .3 : 1,
            (11, Pose.Special) => Weather == Pose.Snow ? 2 : season == Season.Winter ? 1.6 : .3,
            (11, Pose.Trick) => season == Season.Summer ? .2 : season == Season.Autumn ? .5 : 1,
            (11, Pose.Skill) => season == Season.Spring ? 1.8 : season == Season.Summer ? .5 : 1,
            (12, Pose.Trick) when period == Period.Dawn => 1.2,
            (12, Pose.Treasure) when Day => 1.7,
            (12, Pose.Flourish) when period == Period.Dusk => 1.4,
            (13, Pose.Trick) or (18, Pose.Skill) or (19, Pose.Trick) when TeaTime => 1.8,
            (13, Pose.Treasure) or (15, Pose.Skill) when Weather == Pose.Rain => 1.6,
            (14, Pose.Special) or (19, Pose.Special) when season == Season.Spring => 1.8,
            (15, Pose.Special) or (17, Pose.Special) when period == Period.Dusk => 1.6,
            (16, Pose.Special) when period == Period.Dawn => 1.8,
            (18, Pose.Treasure) when Weather == Pose.Breeze => 1.7,
            (20, Pose.Treasure) when period == Period.Dawn => 1.3,
            (21, Pose.Trick) when Day => 2,
            (22, Pose.Special) => (NewYear || Halloween ? 2 : 1) * (period == Period.Dusk ? 1.6 : 1),
            (23, Pose.Special) => Night ? 2 : Day ? .3 : 1,
            (23, Pose.Treasure) when period == Period.Dusk => 1.3,
            (24, Pose.Special) => (Day ? .4 : Night || period == Period.Dusk ? 1.7 : 1) *
                (season is Season.Autumn or Season.Winter ? 1.2 : 1) * (Weather == Pose.Rain ? .5 : 1),
            (25, Pose.Trick) when Moonlit => 2.5,
            (25, Pose.Skill) when Day => 1.5,
            (26, Pose.Treasure) when NewYear => 2,
            (27, Pose.Special) or (28, Pose.Skill) or (29, Pose.Treasure) when Moonlit => 1.5,
            (29, Pose.Trick) => Night ? 1.8 : period == Period.Dawn ? .3 : 1,
            (30, Pose.Special) when Night => Moonlit ? 1.68 : 1.4,
            (30, Pose.Treasure) when season == Season.Autumn => 1.2,
            (31, Pose.Trick) => season switch {Season.Spring=>1.6,Season.Winter=>.4,_=>1},
            (32, Pose.Special) => season switch {Season.Spring=>1.7,Season.Winter=>.3,_=>1},
            (32, Pose.Treasure) => (Day ? 1.8 : 1)*(season==Season.Summer ? 1.2 : 1)*(Weather is Pose.Rain or Pose.Snow ? .1 : 1),
            (33, Pose.Special) => (period==Period.Dawn ? 1.2 : period==Period.Dusk ? 1.3 : 1)*(season==Season.Autumn ? 1.2 : 1),
            (33, Pose.Trick) => (season==Season.Summer ? 1.6 : 1)*(Weather==Pose.Rain ? .4 : 1),
            (33, Pose.Skill) when Night => 1.6,
            (34, Pose.Treasure) when Day => 1.6,
            (34, Pose.Skill) when period==Period.Dusk => 1.3,
            (35, Pose.Skill) when Day => 1.5,
            (36, Pose.Special) => season switch {Season.Autumn=>2,Season.Spring=>.3,_=>.2},
            (37, Pose.Special) => (period==Period.Dusk ? 1.6 : 1)*(season switch {Season.Autumn=>1.6,Season.Summer=>.4,_=>1}),
            (37, Pose.Trick) when season==Season.Autumn => 1.8,
            (39, Pose.Special) when Weather==Pose.Rain => 1.3,
            (39, Pose.Trick) when Day => 1.3,
            (40, Pose.Special) when season==Season.Autumn => 1.2,
            (41, Pose.Skill) => (period==Period.Dawn ? 1.8 : 1)*(FestivalDay ? 1.8 : 1),
            (41, Pose.Trick) when Day => 1.3,
            (42, Pose.Treasure) when Day => 1.5,
            (42, Pose.Skill) when season==Season.Winter => 1.4,
            (43, Pose.Special) => season switch {Season.Summer=>1.5,Season.Winter=>.4,_=>1},
            (43, Pose.Skill) => (period==Period.Dawn ? 1.4 : 1)*(season==Season.Summer ? 1.2 : 1)*(Weather==Pose.Rain ? 1.4 : 1),
            (31 or 32, Pose.Encore) when season==Season.Spring => 1.6,
            (36 or 37 or 40, Pose.Encore) when season==Season.Autumn => 1.7,
            (41 or 42 or 43, Pose.Encore) when FestivalDay => 1.5,
            (44, Pose.Skill) when Weather==Pose.Rain => 2,
            (44, Pose.Trick) when season==Season.Winter => 1.7,
            (45, Pose.Special) when Weather==Pose.Rain => 1.6,
            (45, Pose.Treasure) => (Day ? 1.5 : 1)*(season==Season.Summer ? 1.4 : 1),
            (48, Pose.Special) when period==Period.Dusk => 1.5,
            (48, Pose.Skill) when Night => 1.5,
            (49, Pose.Trick) => (season==Season.Winter ? 1.4 : 1)*(Night ? 1.3 : 1),
            (52, Pose.Special) => (season==Season.Winter ? 1.5 : 1)*(Weather==Pose.Snow ? 1.5 : 1),
            (53, Pose.Skill) when Night => 1.3,
            (55, Pose.Trick) => Weather switch {Pose.Rain=>2.2, Pose.Snow=>.3, Pose.Sun when Day=>.4, _=>1},
            (55, Pose.Special) => (Halloween ? 1.4 : 1)*(Night ? 1.3 : period==Period.Dusk ? 1.2 : 1),
            (59, Pose.Special) when period==Period.Dusk => 1.3,
            (60, Pose.Special) when Night => 1.6,
            (61, Pose.Special) when Evening => 1.5,
            (62, Pose.Special) when Day && Weather==Pose.Sun => 1.7,
            (63, Pose.Skill) when TeaTime => 1.7,
            (64, Pose.Special) when Night => 1.5,
            (65, Pose.Special) when period==Period.Dawn => 1.7,
            (66, Pose.Special) when Halloween => 2,
            (68 or 80, Pose.Special) when Weather==Pose.Rain => 1.6,
            (69, Pose.Treasure) when Weather==Pose.Snow => 1.7,
            (70, Pose.Special) when Day => 1.5,
            (71, Pose.Trick) when Evening => 1.5,
            (72, Pose.Treasure) when FestivalDay => 1.8,
            (73, Pose.Special) when Weather==Pose.Rain || season==Season.Summer => 1.6,
            (74, Pose.Treasure) when Quiet => 1.6,
            (75, Pose.Special) => Moonlit ? 2.5 : Night ? 1 : .3,
            (76 or 77 or 80, Pose.Flourish) when period==Period.Dusk => 1.5,
            (78, Pose.Trick) when FestivalDay => 1.3,
            (79, Pose.Special) when Weather==Pose.Rain => 1.4,
            (81, Pose.Special) when Night || Halloween => 1.8,
            (82, Pose.Treasure) when Day => 1.4,
            (83, Pose.Treasure) when Moonlit => 1.4,
            (84, Pose.Special) when Moonlit => 1.8,
            (85, Pose.Trick) when Night => 1.5,
            (86, Pose.Skill) when Weather==Pose.Breeze => 1.6,
            (87, Pose.Special) when Halloween => 2,
            (88, Pose.Skill) when Night => Moonlit ? 2.55 : 1.7,
            (89, Pose.Skill) when Night => 1.3,
            _ => 1
        };
    }

    static readonly Pose[] Actions = [Pose.Special, Pose.Trick, Pose.Treasure, Pose.Skill, Pose.Flourish, Pose.Encore];

    public Pose PickGesture(int id, Random rng, Pose? previous)
    {
        // Avoid a second identical gesture. Seasonal gestures don't replace the
        // ordinary pool, even during a run of the same weather.
        int yawn = Quiet || id == 5 && Day || id == 11 && season == Season.Summer ? 6 : 2;
        int hum = Quiet ? 0 : id is 14 or 15 or 16 or 17 or 24 or 65 or 73 or 76 or 77 or 80 ? 6 : 2;
        bool cold = Weather == Pose.Snow || season == Season.Winter;
        Span<(Pose pose,int weight)> options = [
            (Pose.Yawn, yawn), (Pose.Stretch, period == Period.Dawn ? 5 : 3),
            (Pose.Hum, hum), (Pose.Shiver, cold && id is not (4 or 11 or 30) ? 4 : 0),
            (Pose.Fan, !cold && season == Season.Summer ? 5 : 0)
        ];
        int total = 0;
        foreach (var (p,w) in options) if (p != previous) total += w;
        int draw = rng.Next(total);
        foreach (var (p,w) in options) if (p != previous && (draw -= w) < 0) return p;
        throw new InvalidOperationException("Empty gesture pool");
    }
    public Pose PickAction(int id, Random rng)
    {
        Pose? reaction = Reaction;
        double total = reaction switch { Pose.Rain or Pose.Snow => 1.7, Pose.Sun or Pose.Breeze => .65, _ => 0 };
        Pose choice = reaction ?? Pose.Skill;
        foreach (Pose slot in Actions)
        {
            double weight = ActionWeight(id, slot);
            if (weight <= 0) continue;
            total += weight;
            if (rng.NextDouble() * total < weight) choice = slot;
        }
        return choice;
    }

    public static void Check(Action<bool, string> check)
    {
        DateTime date = new(2026, 12, 15);
        var c = new Climate(date, new Random(111));
        foreach (var (hour, minute, period, quiet) in new[] {
            (4,59,Period.Night,true), (5,0,Period.Dawn,true), (7,0,Period.Dawn,false),
            (8,0,Period.Day,false), (17,0,Period.Dusk,false), (20,0,Period.Night,false),
            (22,29,Period.Night,false), (22,30,Period.Night,true) })
        {
            c.Tick(date.AddHours(hour).AddMinutes(minute), 0);
            check(c.period == period && c.Quiet == quiet, $"local clock {hour:D2}:{minute:D2}");
        }
        var rng = new Random(32);
        check(Roster.Ids.All(id => Enumerable.Range(0, 100).All(_ =>
        {
            var action = c.PickAction(id, rng);
            return action == c.Reaction || Subtle(id, action);
        })), "quiet action pool");
        check(c.Pick([], rng) == -1 && c.Pick([9], rng) == 9, "limited cast pool");
        int mansion = Enumerable.Range(0, 5000).Count(_ => c.Pick([3, 7], rng) == 7);
        check(mansion > 2900, "night visitors favor mansion over fairies");
        for (int month = 1; month <= 12; month++)
        {
            c.Tick(new DateTime(2026, month, 1, 12, 0, 0), 0);
            check(c.season == (month switch { < 3 or 12 => Season.Winter, < 6 => Season.Spring, < 9 => Season.Summer, _ => Season.Autumn }), "local season " + month);
        }
        foreach (var s in Enum.GetValues<Season>())
        {
            var samples = Enumerable.Range(0, 100).Select(i => WeatherAt(s, i)).ToList();
            check(samples.Count(p => p == Pose.Snow) == (s == Season.Winter ? 15 : 0) && samples.Count(p => p == Pose.Sun) >= 46, "weather distribution " + s);
        }
        c.SetWeather("snow");
        c.Tick(new DateTime(2027, 7, 10, 12, 0, 0), 1200);
        check(c.Reaction == Pose.Snow && c.ActionWeight(3, Pose.Trick) == .2, "snow override survives season change");
        c.SetWeather("auto");
        check(c.Reaction != Pose.Snow && c.ActionWeight(4, Pose.Trick) > c.ActionWeight(4, Pose.Treasure), "automatic summer and Cirno");
        c.SetWeather("rain");
        check(c.FestivalDay && !c.GardenSeason && c.ActionWeight(43,Pose.Skill)>1.6 &&
            c.ActionWeight(39,Pose.Special)==1.3 && c.ActionWeight(32,Pose.Treasure)<.25,"rain over the mountain");
        c.Tick(new DateTime(2027,10,6,18,0,0),0);
        check(c.GardenSeason && !c.FestivalDay && c.ActionWeight(36,Pose.Special)==2 &&
            c.ActionWeight(37,Pose.Special)>2.5 && c.ActionWeight(33,Pose.Special)>1.5,"autumn dusk, harvest and photography");
        c.SetWeather("auto");
        c.SetWeather("rain");
        check(c.ActionWeight(55,Pose.Trick)==2.2 && c.ActionWeight(44,Pose.Skill)==2 &&
            c.ActionWeight(48,Pose.Special)==1.5,"umbrella, storm and bridge at dusk");
        c.Tick(new DateTime(2027,1,12,12,0,0),0);
        c.SetWeather("snow");
        check(c.ActionWeight(52,Pose.Special)==2.25 && c.ActionWeight(55,Pose.Trick)==.3,"winter sun in the snow");
        c.Tick(new DateTime(2027,10,31,23,0,0),0);
        check(c.ActionWeight(55,Pose.Special)==0 && c.ActionWeight(52,Pose.Special)==0,"quiet Halloween night");
        c.SetWeather("auto");
        double held = c.remaining;
        c.Tick(c.now.AddSeconds(1), 1);
        check(held is >= 480 and <= 1080 && c.remaining == held - 1, "weather held across frames");
        c.Tick(c.now.AddSeconds(held), held);
        check(c.remaining is >= 480 and <= 1080, "weather next interval");
        var midMonth = Enumerable.Range(0,31).Select(n=>date.AddDays(n).AddHours(21))
            .First(d=>c.lunar.GetDayOfMonth(d)==15);
        c.Tick(midMonth,0);
        check(c.Moonlit && c.ActionWeight(25,Pose.Trick)==2.5 && c.ActionWeight(23,Pose.Special)==2, "moonlit actions");
        check(c.ActionWeight(75,Pose.Special)==2.5, "Kagerou sees the full moon");
        c.Tick(midMonth.AddHours(2),0);
        check(c.ActionWeight(75,Pose.Special)==0 && c.ActionWeight(85,Pose.Trick)>0, "quiet dreams after moonrise");
        check(c.Quiet && c.ActionWeight(29,Pose.Trick)==1.8 && c.ActionWeight(30,Pose.Special)==0, "quiet moonlit night");
        c.Tick(midMonth.AddDays(2),0);
        check(!c.Moonlit && c.ActionWeight(25,Pose.Trick)==1, "local date refresh");
    }
}
