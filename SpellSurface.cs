using System.ComponentModel;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// A premultiplied, top-down DIB. One backing store for the round lets the
// desktop show through both the hazy shot births and the laser penumbra.
internal sealed class SpellSurface : IDisposable
{
    [StructLayout(LayoutKind.Sequential)]
    struct Header
    {
        public int Size, Width, Height;
        public ushort Planes, Bits;
        public int Compression, Bytes, XRes, YRes, Used, Important;
    }

    [DllImport("gdi32", SetLastError=true)] static extern nint CreateCompatibleDC(nint source);
    [DllImport("gdi32", SetLastError=true)] static extern nint CreateDIBSection(nint dc, ref Header info,
        uint usage, out nint bits, nint section, uint offset);
    [DllImport("gdi32")] static extern nint SelectObject(nint dc,nint obj);
    [DllImport("gdi32")] static extern bool DeleteObject(nint obj);
    [DllImport("gdi32")] static extern bool DeleteDC(nint dc);
    [DllImport("user32", SetLastError=true)] static extern bool UpdateLayeredWindow(nint window,
        nint screen,ref Point dest,ref Size size,nint dc,ref Point src,uint key,ref uint blend,uint flags);

    nint dc, dib, previous;
    readonly Bitmap pixels;
    internal Graphics Canvas { get; }

    internal SpellSurface(Size size)
    {
        try
        {
            dc=CreateCompatibleDC(0);
            if(dc==0) throw new Win32Exception();
            var info=new Header { Size=Marshal.SizeOf<Header>(),Width=size.Width,Height=-size.Height,Planes=1,Bits=32 };
            dib=CreateDIBSection(dc,ref info,0,out nint data,0,0);
            if(dib==0) throw new Win32Exception();
            previous=SelectObject(dc,dib);
            if(previous==0) throw new Win32Exception();
            pixels=new(size.Width,size.Height,4*size.Width,PixelFormat.Format32bppPArgb,data);
            Canvas=Graphics.FromImage(pixels);
        }
        catch { Dispose(); throw; }
    }
    internal void Show(nint window, Rectangle bounds)
    {
        Canvas.Flush(System.Drawing.Drawing2D.FlushIntention.Sync);
        var dest=bounds.Location;
        var size=bounds.Size;
        var src=Point.Empty;
        uint blend=0x01ff0000; // AC_SRC_OVER, source constant alpha 255, AC_SRC_ALPHA
        if (!UpdateLayeredWindow(window,0,ref dest,ref size,dc,ref src,0,ref blend,2))
            throw new Win32Exception();
    }
    public void Dispose()
    {
        if(dc==0) return;
        Canvas?.Dispose();
        pixels?.Dispose();
        if(previous!=0) SelectObject(dc,previous);
        if(dib!=0) DeleteObject(dib);
        DeleteDC(dc);
        dc=0;
    }
}
