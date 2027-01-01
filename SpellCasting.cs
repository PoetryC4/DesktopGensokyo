// The console and Tab completion share the exact same deck and matching rules.
internal static partial class SpellBook
{
    internal static int FindCaster(string name) => Roster.Find(name.Trim().ToLowerInvariant());

    // Retain the deck's card object (not an original with the same figure):
    // Satori's memory credit and each Prismriver sister's identity live on it.
    internal static SpellCard[] Matches(int owner, string query)
    {
        var deck = For(owner);
        if (string.IsNullOrWhiteSpace(query)) return deck;
        static string Key(string s)
        {
            // A completion prefix can end halfway through a UTF-16 pair
            // even when the full command in the edit control is valid.
            try { s = s.Normalize(System.Text.NormalizationForm.FormKC); }
            catch (ArgumentException) { return ""; }
            return new string(s.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
        }
        string key = Key(query);
        if (key.Length == 0) return [];
        var exact = new List<SpellCard>();
        var partial = new List<SpellCard>();
        foreach (var card in deck)
        {
            string title = Key(card.Name[(card.Name.IndexOf('「')+1)..]);
            string full = Key(card.Name);
            string original = card.RecalledFrom is int from ? Key(For(from).Single(c => c.Figure == card.Figure).Name) : full;
            if ((key == "冻星" && card.Figure == Figure.ShiveringStar) || key == title || key == full || key == original)
                exact.Add(card);
            else if (full.Contains(key) || original.Contains(key) || title.Replace("的","").Contains(key))
                partial.Add(card);
        }
        return (exact.Count > 0 ? exact : partial).ToArray();
    }
}

sealed partial class Colony
{
    const string CastUsage = "play cast 角色 [符卡名]　例如 play cast 芙兰 495，省略卡名随机试放。按 Tab 选卡。";
    readonly Random trialRandom = new();
    readonly Dictionary<int,SpellCard> lastTrialCard = [];
    string? trialReport;
    bool TryingCard => spell is { Trial: true };

    string CastOnce(string[] tokens)
    {
        if (tokens.Length < 3) return CastUsage;
        int id = SpellBook.FindCaster(tokens[2]);
        if (id < 0) return "没找到这位来客，输入 play cast 后按空格和 Tab 选人。";
        string name = Roster.Names[id];
        if (!SpellBook.CanCast(id)) return name+" 暂无符卡，可以参与躲避。";

        string query = string.Join(' ', tokens.Skip(3));
        var matches = SpellBook.Matches(id,query);
        if (matches.Length == 0)
            return $"{name} 没有这张符卡。输入 play list {name} 查看，或按 Tab 选卡。";
        if (matches.Length > 1 && query.Length > 0)
        {
            string names = string.Join("、", matches.Take(6).Select(c=>c.Name));
            return $"匹配到 {matches.Length} 张，补全名称或按 Tab 选择\n{names}" + (matches.Length>6 ? "…" : "");
        }
        if (!timer.Enabled) return "桌面已隐藏，输入 show 恢复后再试放。";
        if (spell is { Trial:false }) return "正在自动玩闹，等本局结束，或输入 play stop 关闭玩闹。";
        if (pets.Any(p=>p.Held)) return "请先松开手中的角色。";

        // Include windows hidden by a previous preview. Validate the replacement
        // before closing that stage, so a typo never interrupts a performance.
        var visible = pets.Where(p => !p.F.HiddenCue && (p.Visible || pausedWindows.Contains(p))).ToArray();
        var caster = visible.FirstOrDefault(p => p.Id == id);
        var area = caster?.ScreenArea ?? Screen.AllScreens.Select(s=>s.WorkingArea)
            .Where(a=>a is { Width: >=640, Height: >=420 })
            .OrderByDescending(a=>visible.Count(p=>p.ScreenArea==a))
            .ThenByDescending(a=>a==Screen.PrimaryScreen!.WorkingArea).FirstOrDefault();
        if (area.Width < 640 || area.Height < 420) return "试放需要至少 640 × 420 像素的工作区。";
        var group = visible.Where(p=>p.ScreenArea==area).ToArray();
        var card = query.Length > 0 ? matches[0] : SpellBook.Draw(id, lastTrialCard.GetValueOrDefault(id), trialRandom);

        if (TryingCard) EndSpell();
        if (!BeginSpell(area, card, group, trial:true)) return displayWarning!;
        lastTrialCard[id] = card;
        string source = card.RecalledFrom is int from ? $"（来自{Roster.Names[from]}）" : "";
        return $"试放 · {name} {card.Name}{source} · {card.Tier}\n再次输入 play cast 可换卡，Ctrl + Alt + P 收招。";
    }

    string CancelTrial()
    {
        if (!TryingCard) return "当前没有试放中的符卡或道中。";
        EndSpell();
        return playEnabled ? "已结束试放，继续自动玩闹。" : "已结束试放，恢复日常来访。";
    }
}
