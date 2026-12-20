// Prop cels have the same two-pixel grid as the cast. Show the original
// drawing if an optional local replacement is missing or unreadable.
internal static class ObjectCels
{
    static string FileName(string key,int f,bool rare)=>Path.Combine(
        "Sprites",rare?"Wonder":"Trace",key,$"{f:00}.png");

    internal static Bitmap Frame(string key,int f,bool rare=false,bool preview=false)
    {
        var path=FileName(key,f,rare);
        if(!preview)path=Path.Combine(AppContext.BaseDirectory,path);
        try
        {
            if(File.Exists(path))
            {
                using var original=new Bitmap(path);
                if(original.Size==(rare?new Size(160,144):new Size(112,96)))return new Bitmap(original);
            }
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or ArgumentException) {}
        return rare?LuckyArt.Paint(key,f):LostArt.Paint(key,f);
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
