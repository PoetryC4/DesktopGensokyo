// Prop cels have the same two-pixel grid as the cast. Show the original
// drawing if an optional local replacement is missing or unreadable.
internal static class ObjectCels
{
    internal static string FileName(string key,int f,bool rare)=>Path.Combine(
        "Sprites",rare?"Wonder":"Trace",key,$"{f:00}.png");

    internal static Bitmap Frame(string key,int f,bool rare=false,bool preview=false)
    {
        var path=FileName(key,f,rare);
        if(!preview)path=Path.Combine(AppContext.BaseDirectory,path);
        return Sprites.ReadOrDraw(path,rare?new Size(160,144):new Size(112,96),
            ()=>rare?LuckyArt.Paint(key,f):LostArt.Paint(key,f));
    }

    public static void Export()
    {
        void Save(string key,bool rare)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FileName(key,0,rare))!);
            for(int i=0;i<(rare?16:12);i++)
            {
                using var b=rare?LuckyArt.Paint(key,i):LostArt.Paint(key,i);
                b.Save(FileName(key,i,rare),System.Drawing.Imaging.ImageFormat.Png);
            }
        }
        foreach(var item in LostCatalog.All)Save(item.Key,false);
        foreach(var tale in Oddity.All)Save(tale.Key,true);
    }
}
