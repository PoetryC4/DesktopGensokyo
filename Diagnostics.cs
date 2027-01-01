using System.Text.Json;

// Check the installation on demand. Never touch the UI's mutable bitmap
// caches, synthesize missing art, inspect the desktop or open the save file.
internal sealed class AssetAudit
{
    readonly List<string> examples = [];
    int images, tracks, links;
    internal int Files => images + tracks + links;
    internal int Errors { get; private set; }
    public override string ToString()
    {
        var totals = $"贴图 {images:N0} 张 · 特效表 {tracks} 份 · 联动 {links} 份";
        return Errors == 0 ? $"素材检查通过 · {Files:N0} 个文件\n{totals}" :
            $"有 {Errors} 个文件缺失或无法读取 · 共检查 {Files:N0} 个\n{totals}\n" +
            string.Join("\n",examples) + (Errors > examples.Count ? $"\n另有 {Errors-examples.Count} 个" : "") +
            "\n请备份自定义素材，补齐相应文件后重启。";
    }

    internal static AssetAudit Scan(string root, CancellationToken cancel=default)
    {
        var result = new AssetAudit();
        void Check(string relative, Action<string> verify)
        {
            cancel.ThrowIfCancellationRequested();
            try { verify(Path.Combine(root,relative)); }
            catch(Exception e) when (Sprites.IsAssetError(e) || e is FormatException)
            {
                result.Errors++;
                if (result.examples.Count < 6)
                {
                    string reason = e switch
                    {
                        FileNotFoundException or DirectoryNotFoundException => "缺失",
                        UnauthorizedAccessException => "无权读取",
                        IOException => "读取失败",
                        _ => "内容或尺寸异常"
                    };
                    result.examples.Add($"{reason}　{relative}");
                }
            }
        }
        static void Verify(byte[] bytes, Size expected)
        {
            using var stream = new MemoryStream(bytes,writable:false);
            using var image = Image.FromStream(stream,false,true);
            if (image.Size != expected) throw new InvalidDataException();
        }
        void Png(string relative, Size size)
        {
            result.images++;
            Check(relative,path => Verify(File.ReadAllBytes(path),size));
        }

        foreach (int id in Roster.Ids)
        foreach (var pose in Animations.Poses)
        {
            for (int i=0;i<Sprites.CelCount(id,pose);i++) Png(Sprites.PathOf(id,pose,i),new(72,88));
            if (!StageArt.Tracks.TryGetValue((id,pose),out var stage)) continue;
            var folder = Stages.Folder(id,pose);
            result.tracks++;
            // If the map itself is damaged, still check the standard page set.
            Check(Path.Combine(folder,"fx.json"),path =>
                stage = Stages.Read(id,Path.GetDirectoryName(path)!,pose) ?? throw new InvalidDataException());
            for (int i=0;i<stage.Count;i++) Png(Stages.FxFile(folder,i),new(stage.Width,stage.Height));
        }
        foreach (var place in Landmark.All)
            for (int i=0;i<Landmark.Frames;i++) Png(place.FileName(i),new(Landmark.Width,Landmark.Height));
        foreach (var accent in Props.All)
            for (int i=0;i<Props.Count(accent);i++) Png(Props.FileName(accent,i),new(Props.Canvas.Width,Props.Canvas.Height));
        foreach (var item in LostCatalog.All)
            for (int i=0;i<12;i++) Png(ObjectCels.FileName(item.Key,i,false),new(112,96));
        foreach (var tale in Oddity.All)
            for (int i=0;i<16;i++) Png(ObjectCels.FileName(tale.Key,i,true),new(160,144));
        foreach (var file in TaleCels.Files()) Png(file.Path,file.Size);
        foreach (var play in Chase.All)
        {
            result.links++;
            Check(LinkTape.PathOf(play.Key),path =>
            {
                var tape = JsonSerializer.Deserialize<LinkTape>(File.ReadAllText(path),LinkTape.Options)
                    ?? throw new InvalidDataException();
                tape.Validate(play,path);
                var canvas = StageArt.Playhouse;
                foreach (var frame in tape.Art)
                {
                    cancel.ThrowIfCancellationRequested();
                    Verify(Convert.FromBase64String(frame),new(canvas.Width,canvas.Height));
                }
            });
        }
        return result;
    }
}

sealed partial class Colony
{
    CancellationTokenSource? checkingAssets;
    string? assetReport;
    const string InProgress = "正在后台检查素材，完成后会在指令台显示结果。";
    string Diagnose(string arg)
    {
        if (arg is "assets" or "素材")
        {
            if (checkingAssets == null) _ = InspectAssets();
            return InProgress;
        }
        if (arg.Length != 0) return "doctor　桌面自检 · doctor assets　检查安装素材";
        static string Key(string name,ConsoleKeyWindow key) => name + (key.Registered ? " 可用" : " 未注册");
        var lines = new List<string>
        {
            Program.Edition + " · " + (timer.Enabled ? "运行中" : "已隐藏，输入 show 恢复"),
            "Ctrl + Alt + " + string.Join("　",Key("G",shortcut),Key("H",guestKey),Key("P",spellKey)),
            gazette.Warning.Length>0 ? gazette.Warning : "存档 · 暂无读写警告",
        };
        if (!shortcut.Registered || !guestKey.Registered || !spellKey.Registered)
            lines.Add("快捷键不可用时，单击托盘鸟居打开来客簿，双击打开指令台。");
        if (displayWarning != null) lines.Add(displayWarning);
        var replaced = Sprites.Replacements;
        lines.Add($"本次运行降级显示的素材 · {replaced.Count} 个");
        lines.AddRange(replaced.Take(3));
        if (checkingAssets != null) lines.Add(InProgress);
        else
        {
            if (assetReport != null) lines.Add("上次"+assetReport);
            lines.Add("输入 doctor assets 可在后台检查安装素材。");
        }
        return string.Join("\n",lines);
    }

    async Task InspectAssets()
    {
        using var stop = new CancellationTokenSource();
        checkingAssets = stop;
        try
        {
            var report = await Task.Run(()=>AssetAudit.Scan(AppContext.BaseDirectory,stop.Token),stop.Token);
            if (stop.IsCancellationRequested) return;
            assetReport = report.ToString();
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { return; }
        catch (Exception e) { assetReport = $"素材检查中止（{e.GetType().Name}）"; }
        finally { checkingAssets = null; }
        if (!stop.IsCancellationRequested && !console.IsDisposed && console.IsHandleCreated)
            console.ShowReport(assetReport);
    }
}
