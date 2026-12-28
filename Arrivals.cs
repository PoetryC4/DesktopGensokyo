// Coordinates are the bottom centre of the 72 x 88 body. A visitor owns this
// position from the start of the entrance, even when her first cel is offset.
static class Arrivals
{
    internal readonly record struct Visitor(Point Feet, bool Idle, bool Partner);
    public static int Band(Rectangle area) => Math.Clamp(Math.Min(area.Width,area.Height)/8,48,136);
    public static int Margin(Rectangle area, Point p) => Math.Min(
        Math.Min(p.X-area.Left-36,area.Right-p.X-36),
        Math.Min(p.Y-area.Top-88,area.Bottom-p.Y));

    internal static Point Pick(Rectangle area, Visitor[] others, Random random, bool favorEdges = true)
    {
        int inset = Math.Clamp(Math.Min(area.Width-72,area.Height-88)/2,0,14);
        int left = area.Left+36+inset, top = area.Top+88+inset;
        int right = Math.Max(left,area.Right-36-inset), bottom = Math.Max(top,area.Bottom-inset);
        int band = Band(area);
        bool edge = favorEdges && random.Next(100)<88;
        bool Clear(Point p) => others.All(v => Math.Abs(v.Feet.X-p.X)>=84 || Math.Abs(v.Feet.Y-p.Y)>=96);

        // During play, do not let a group left on the edge pull every new
        // arrival back there. Ordinary short flights still seek friends.
        foreach (var friend in others.Where(v=>favorEdges && v.Idle).OrderBy(_=>random.Next()))
        {
            if (random.Next(100)>=(friend.Partner ? 70 : 42)) continue;
            int distance = friend.Partner && random.Next(2)==0 ? 98 : random.Next(166,221);
            int sign = random.Next(2)==0 ? 1 : -1;
            for (int i=0;i<4;i++,sign=-sign)
            {
                int drift = distance==98 ? 0 : random.Next(-32,33);
                var p = i<2 ? new Point(friend.Feet.X+distance*sign, Math.Clamp(friend.Feet.Y+drift,top,bottom))
                            : new Point(Math.Clamp(friend.Feet.X+drift,left,right),friend.Feet.Y+distance*sign);
                if (p.X>=left && p.X<=right && p.Y>=top && p.Y<=bottom && (!edge || Margin(area,p)<=band) && Clear(p))
                    return p;
            }
        }

        // Each side gets a chance, including on portrait screens. Try the full
        // area only if all sampled edge slots are crowded.
        double best = -1;
        Point fallback = new(left,top);
        for(int i=0;i<64;i++)
        {
            int x = random.Next(left,right+1), y = random.Next(top,bottom+1);
            if (edge && i<48)
            {
                int depth = random.Next(band-inset+1);
                switch(random.Next(4))
                {
                    case 0: x=Math.Min(right,left+depth); break;
                    case 1: x=Math.Max(left,right-depth); break;
                    case 2: y=Math.Min(bottom,top+depth); break;
                    case 3: y=Math.Max(top,bottom-depth); break;
                }
            }
            Point p=new(x,y);
            double gap = others.Select(v=>double.Hypot(v.Feet.X-x,v.Feet.Y-y)).DefaultIfEmpty(500).Min();
            if(gap>=164) return p;
            if(Clear(p)) gap+=200;
            if(gap>best) { best=gap; fallback=p; }
            if(i==47 && best>=200) return fallback;
        }
        return fallback;
    }
}
