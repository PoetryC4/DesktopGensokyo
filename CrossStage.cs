using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        void CrossShow(string key)
        {
            switch(key)
            {
                case "iceball": CrossIceball(); break;
                case "postmark": CrossPostmark(); break;
                case "stitch": CrossStitch(); break;
                case "roast": CrossRoast(); break;
                case "hiccup": CrossHiccup(); break;
                case "change": CrossChange(); break;
                case "shutter": CrossShutter(); break;
                case "bottle": CrossBottle(); break;
                case "cart": CrossCart(); break;
                case "bookwall": CrossBookwall(); break;
                case "almanac": CrossAlmanac(); break;
                case "fulcrum": CrossFulcrum(); break;
                case "blush": CrossBlush(); break;
                case "whale": CrossWhale(); break;
                case "orrery": CrossOrrery(); break;
                case "lanterns": CrossLanterns(); break;
                case "lightning": CrossLightning(); break;
                case "aviary": CrossAviary(); break;
                case "silentfilm": CrossSilentFilm(); break;
                case "chalk": CrossChalk(); break;
                case "garland": CrossGarland(); break;
                case "regatta": CrossRegatta(); break;
                case "airshow": CrossAirshow(); break;
                case "milkyway": CrossMilkyWay(); break;
                case "duet00x84": CrossTill(); break;
                case "duet01x54": CrossLostStar(); break;
                case "duet05x65": CrossYawn(); break;
                case "duet07x85": CrossSheep(); break;
                case "duet12x75": CrossYarn(); break;
                case "duet19x55": CrossCake(); break;
                case "duet21x67": CrossDoors(); break;
                case "duet30x72": CrossEmber(); break;
                default: throw new InvalidDataException(key);
            }
        }

        // Authors specify held marks and travel beats. No tweened actor frames:
        // constant stride to a mark, then a hard stop. Arcs belong to thrown props.
        int Rail(int start,params (int beat,int mark)[] turns)
        {
            int from=0;
            foreach(var (to,end) in turns)
            {
                if(f<=to)return start+R((end-start)*(f-from)/(double)(to-from));
                from=to;start=end;
            }
            return start;
        }
        int Bound(int a,int b,int h)=>DNPeak(a,b,h);

        void Parcel(int x,int y,int c)
        {
            NBox(x-10,y-6,21,13,Navy);NBox(x-9,y-5,19,11,Cream);
            PSpringStroke(c,x-9,y-4,x,y+2,x+9,y-4);Disk(x,y+1,2,c);
        }
        void CrossBook(int x,int y,int tone)
        {
            NBox(x-12,y-8,25,17,Velvet);NBox(x-11,y+3,23,5,Gold);
            NBox(x-10,y+3,21,4,Cream);NBox(x-11,y-7,23,11,tone);
            NBox(x-8,y-7,1,11,Gold);Star(x+2,y-2,4,Gold);
            PSpringShape(Red,x+6,y+5,x+9,y+5,x+9,y+12,x+7,y+10,x+6,y+12);
        }
        void Blink21(int x,int y,int age,int c)
        {
            if(age<0||age>7)return;
            for(int i=0;i<8;i++)
            {
                int a=i*45, r=age*3+2,w=8-age;
                Line(x+R(r*Cos(a)),y+R(r*Sin(a)),x+R((r+w)*Cos(a)),y+R((r+w)*Sin(a)),i%2==0?c:White);
            }
        }
        void Spark21(int x,int y,int c)
        {
            int u=f/2%3-1;
            PSpringShape(Ruby,x-7,y+3,x-6,y-6,x-3,y-3,x+u*3,y-15,x+4,y-5,x+6,y-8,x+7,y+3,x,y+7);
            Disk(x,y,6,c);Disk(x+u,y+2,4,Gold);Disk(x+u,y+3,2,Cream);
            Dot(x-u*4,y-16-f%4,Amber);
        }
        void Ribbon21(int x,int y,int u,int v,int sag,int c)
        {
            int n=Math.Max(1,Math.Max(Math.Abs(x-u),Math.Abs(y-v)));
            for(int i=0;i<=n;i++)
            {
                double t=(double)i/n;
                Dot(x+R((u-x)*t),y+R((v-y)*t+4*sag*t*(1-t)),c);
            }
        }
        void Wings21(int x,int y,int c)
        {
            int r=f%6<3?7:3;
            foreach(int s in new[]{-1,1}){
                NOval(x+s*r,y-3,r,6,Plum);NOval(x+s*r,y-4,r-1,5,c);
                Disk(x+s*r,y-6,2,Cream);Disk(x+s*3,y+3,3,Rose);
                Line(x,y,x+s*3,y-8,Navy);
            }
            Line(x,y-4,x,y+6,Velvet);
        }
        void CrossFrame(int x,int y,int w,int h,int c)
        {
            foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})
            {
                Line(x+i*w,y+j*h,x+i*(w-8),y+j*h,c);
                Line(x+i*w,y+j*h,x+i*w,y+j*(h-8),c);
            }
        }
        void CrossLens(int x,int y)
        {
            NBox(x-10,y-6,21,13,Velvet);NBox(x-8,y-8,7,4,Navy);
            NBox(x-9,y-4,19,4,Plum);Disk(x,y,6,Cream);Disk(x,y,5,Navy);Disk(x+1,y+1,3,Blue);
            Disk(x-2,y-2,1,Ice);Dot(x+8,y-4,Rose);
        }
    }
}
