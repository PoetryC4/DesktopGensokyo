using System.Runtime.InteropServices;

sealed partial class Colony
{
    readonly ConsoleKeyWindow guestKey, spellKey;
    readonly System.Windows.Forms.Timer trayDelay = new() { Interval = SystemInformation.DoubleClickTime };
    readonly Icon shrineIcon = ShrineIcon();
    VisitorPanel? visitorPanel;

    // A tiny torii that remains legible on either taskbar colour.
    [DllImport("user32")] static extern bool DestroyIcon(nint icon);
    static Icon ShrineIcon()
    {
        using var icon = new Bitmap(32, 32);
        using var g = Graphics.FromImage(icon);
        using var ink = new SolidBrush(Color.FromArgb(45, 32, 62));
        using var red = new SolidBrush(Color.FromArgb(226, 65, 63));
        using var ivory = new SolidBrush(Color.FromArgb(255, 236, 185));
        g.FillRectangle(ink, 4, 4, 24, 24);
        g.FillRectangle(ink, 0, 2, 32, 6);
        g.FillRectangle(ink, 2, 12, 28, 6);
        g.FillRectangle(ink, 4, 26, 8, 4);
        g.FillRectangle(ink, 20, 26, 8, 4);
        g.FillRectangle(ivory, 10, 8, 12, 18);
        g.FillRectangle(red, 6, 6, 4, 20);
        g.FillRectangle(red, 22, 6, 4, 20);
        g.FillRectangle(red, 4, 12, 24, 4);
        g.FillRectangle(red, 2, 4, 28, 4);
        g.FillRectangle(ivory, 2, 2, 28, 2);
        g.FillRectangle(ink, 14, 8, 4, 6);
        g.FillRectangle(ink, 10, 18, 12, 10);
        var h = icon.GetHicon();
        try { using var original = Icon.FromHandle(h); return (Icon)original.Clone(); }
        finally { DestroyIcon(h); }
    }

    void SetupTray()
    {
        // Windows sends a click before the double-click. Defer that click so
        // the familiar shortcut never flashes a second panel underneath.
        trayDelay.Tick += (_, _) => { trayDelay.Stop(); OpenVisitors(); };
        tray.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left) trayDelay.Start();
            if (e.Button == MouseButtons.Right) { trayDelay.Stop(); OpenVisitors(); }
        };
        tray.MouseDoubleClick += (_, e) =>
        {
            if (e.Button != MouseButtons.Left) return;
            trayDelay.Stop();
            ToggleConsole();
        };
        if (!guestKey.Registered || !spellKey.Registered || !shortcut.Registered)
            tray.ShowBalloonTip(4000, "部分快捷键已占用", "单击鸟居打开来客簿，双击打开调试台。玩闹也可以从来客簿收场。", ToolTipIcon.Info);
    }

    void ToggleConsole()
    {
        trayDelay.Stop();
        visitorPanel?.Hide();
        console.Toggle();
    }
    void ToggleVisitors()
    {
        if (visitorPanel is { Visible: true }) visitorPanel.Hide();
        else OpenVisitors();
    }
    internal void ShowVisitorsOnLaunch() => OpenVisitors();

    void OpenVisitors(bool playTab = false)
    {
        trayDelay.Stop();
        console.Hide();
        visitorPanel ??= new VisitorPanel(Execute, VisitorState, ToggleConsole);
        visitorPanel.Open(playTab || spell != null);
    }
    VisitorPanel.State VisitorState() => new(limit, lively, climate.ManualWeather, timer.Enabled,
        spell?.Field is {IsWave:false} active ? active.CasterId : null, pets.Where(p => p.Free && !p.F.HiddenCue).Select(p => p.Id).ToArray(),
        trialReport ?? lastRound, playEnabled, spellCount+waveCount, spell?.Field is {IsWave:true} wave ? wave.SectionName : spell?.Field.CardName, ReadyCasters,
        spell is {Trial:true,Field:var field} ? field.IsWave ? field.Runners.Select(r=>r.Id).ToArray() : [field.CasterId, .. field.Runners.Select(r=>r.Id)] : null, spell?.Field.Card.Route);
    void ToggleSpells()
    {
        if (TryingCard) CancelTrial();
        else if (playEnabled) DisablePlay();
        else OpenVisitors(true); // Opening the panel never enables spontaneous spells.
    }
    void CloseVisitors()
    {
        trayDelay.Dispose();
        guestKey.Dispose();
        spellKey.Dispose();
        visitorPanel?.Dispose();
        spell?.Dispose();
        spell = null;
        tray.Visible = false;
        shrineIcon.Dispose();
    }
}
