// All dimensions below are logical two-pixel cells. The wares on the
// counter and in a visitor's hands use exactly the same little drawings.
internal static class StallArt
{
    public static Bitmap Paint(string key,int phase,int frame) =>
        new Ink(120,80,phase,frame).Draw(key,false);
    public static Bitmap Goods(string key,int frame) =>
        new Ink(32,28,2,frame).Draw(key,true);

    sealed class Ink(int width,int height,int phase,int f)
    {
        const int K=0x261c37, Plum=0x562d50, Bark=0x783545, Cedar=0xae5042, Oak=0xd87b47,
            Tan=0xffb863, Gold=0xffcd48, Butter=0xffea9a, Ivory=0xfff4cd, W=0xfffdf3,
            Wine=0x95254a, Red=0xd63046, Blush=0xff7061, Rose=0xee4780, Pink=0xff9eb6,
            Petal=0xffdbe1, Slate=0x393661, Navy=0x354588, Blue=0x477ddd, Cyan=0x60c9fa,
            Ice=0xc8f5ff, Pine=0x194d5a, Teal=0x237981, Jade=0x28b497, Mint=0x79eed2,
            Leaf=0x6ec245, Lime=0xc5ef68, Grape=0x674192, Iris=0x9c6dd1, Lilac=0xd4a8ff;

        readonly int[,] cells=new int[width,height];
        static readonly int[] Wave=[0,1,1,1,0,-1,-1,0];
        int S(int i=0)=>Wave[(i+f)&7];
        int Step=>phase switch{0=>f,3=>7-f,_=>8};
        public Bitmap Draw(string key,bool goods)
        {
            if((uint)f>7 || (uint)phase>3)throw new ArgumentOutOfRangeException();
            if(goods)
            {
                Item(key,16,14+S());
                Spark(4,12,Butter);Spark(27,8,Mint,4);
                int[] xs=[5,9,15,22,27,22,15,9],ys=[14,21,24,21,14,5,3,5];
                P(xs[f],ys[f],W);
            }
            else Market(key);

            var b=new Bitmap(width*2,height*2);
            for(int x=0;x<width;x++)for(int y=0;y<height;y++)
            {
                if(cells[x,y]==0)continue;
                var c=Color.FromArgb(unchecked((int)0xff000000)|cells[x,y]);
                b.SetPixel(x*2,y*2,c);b.SetPixel(x*2+1,y*2,c);
                b.SetPixel(x*2,y*2+1,c);b.SetPixel(x*2+1,y*2+1,c);
            }
            return b;
        }

        void P(int x,int y,int color)=>cells[x,y]=color;
        void Box(int x,int y,int w,int h,int color)
        {
            for(int i=x;i<x+w;i++)for(int j=y;j<y+h;j++)P(i,j,color);
        }
        void Bar(int x,int y,int w,int color)=>Box(x,y,w,1,color);
        void V(int x,int y,int h,int color)=>Box(x,y,1,h,color);
        static int R(double x)=>(int)Math.Round(x);
        void L(int x,int y,int a,int b,int c)
        {
            int steps=Math.Max(1,Math.Max(Math.Abs(x-a),Math.Abs(y-b)));
            for(int i=0;i<=steps;i++)P(x+R((double)(a-x)*i/steps),y+R((double)(b-y)*i/steps),c);
        }
        void O(int x,int y,int a,int b,int color)
        {
            for(int v=-b;v<=b;v++){
                int s=R(a*Math.Sqrt(1-v*v/(double)(b*b)));Bar(x-s,y+v,2*s+1,color);
            }
        }
        void Ball(int x,int y,int radius,int dark,int mid,int light)
        {
            O(x,y,radius,radius,K);
            O(x,y,radius-1,radius-1,dark);
            O(x-1,y-1,radius-2,radius-2,mid);
            Bar(x-radius+2,y-radius+2,2,light);
            P(x-radius+1,y-radius+3,light);
        }
        void Spark(int x,int y,int c,int shift=0)
        {
            int stage=(f+shift)&7;
            int r=stage switch{2 or 4=>1,3=>2,_=>0};
            if(stage is 0 or 7)return;
            Bar(x-r,y,r*2+1,c);V(x,y-r,r*2+1,c);if(r>0)P(x,y,W);
        }
        void Bow(int x,int y,int dark,int mid,int light)
        {
            foreach(int s in new[]{-1,1})
            {
                O(x+s*4,y,4,4,K);
                O(x+s*4,y,3,3,dark);
                O(x+s*4,y-1,3,2,mid);
                Bar(x+s*4-1,y-2,2,light);
                P(x+s*3,y,dark);
            }
            Box(x-1,y-2,3,5,K);V(x,y-1,3,light);
        }
        void Star(int x,int y)
        {
            int[] wide=[0,1,1,2,5,4,3,3,4,4];
            for(int i=0;i<wide.Length;i++)
            {
                int r=wide[i];Bar(x-r,y+i-5,2*r+1,Bark);
                if(r>0)Bar(x-r+1,y+i-5,2*r-1,i<5?Butter:Gold);
            }
            Bar(x-2,y+3,5,Gold);
            P(x,y-2,W);
        }
        void Tome(int x,int y,int w,int h,int a,int b)
        {
            Box(x,y,w,h,K);Box(x+1,y+1,w-2,h-2,a);Bar(x+2,y+1,w-4,b);
            Box(x+4,y+2,w-5,h-4,Tan);Bar(x+4,y+2,w-5,Ivory);
            V(x+2,y+1,h-2,Gold);P(x+w-4,y+h-2,Red);
        }
        void Item(string key,int x,int y)
        {
            switch(key)
            {
                case "dango":
                    Box(x-1,y-5,3,16,K);V(x,y+4,6,Tan);
                    Ball(x,y+4,3,Jade,Leaf,Lime);
                    Ball(x,y-1,3,Tan,Ivory,W);
                    Ball(x,y-6,3,Rose,Pink,Petal);break;
                case "frost":
                    L(x+1,y,x+6,y-9,Bark);L(x+2,y,x+7,y-9,Tan);
                    O(x,y+4,7,4,K);O(x,y+4,6,3,Red);O(x-1,y+4,4,2,Blush);
                    O(x,y,7,4,Navy);O(x,y-2,6,4,Blue);O(x,y-4,4,4,Blue);
                    O(x-1,y-3,5,3,Cyan);O(x-1,y-5,3,3,Ice);
                    Bar(x-5,y,11,Ice);P(x-3,y-5,W);P(x+3,y-2,W);
                    Ball(x+1,y-6,3,Grape,Iris,Lilac);Bar(x-7,y+3,15,K);Bar(x-6,y+3,13,Ivory);
                    Bar(x-3,y+8,7,K);break;
                case "roast":
                    L(x-8,y+6,x+8,y-6,K);O(x,y+1,6,4,K);O(x+3,y-2,4,4,K);
                    O(x-2,y+2,5,3,Wine);O(x+2,y-1,4,4,Red);
                    O(x+1,y-2,4,3,Oak);O(x+1,y-3,3,2,Gold);
                    Bar(x,y-4,3,Butter);P(x-3,y+1,Blush);
                    L(x-6,y+1,x-1,y+5,Petal);L(x-5,y,x,y+4,Ivory);break;
                case "windup":
                    O(x-2,y-7,2,2,Bark);O(x+2,y-7,2,2,Bark);
                    O(x-2,y-7,1,1,Gold);O(x+2,y-7,1,1,Gold);V(x,y-6,5,Gold);
                    foreach(int s in new[]{-1,1}){
                        O(x+s*5,y+5,3,2,K);O(x+s*5,y+5,2,1,Leaf);
                    }
                    O(x,y+2,7,5,K);O(x,y+2,6,4,Jade);O(x,y+4,4,2,Butter);
                    foreach(int s in new[]{-1,1}){
                        Ball(x+s*4,y-2,3,Teal,Lime,W);
                        Box(x+s*4-1,y-3,2,3,K);P(x+s*4-1,y-3,W);
                    }
                    Bar(x-2,y+2,5,Pine);break;
                case "parasol":
                    V(x,y-9,17,K);V(x+1,y-5,13,Cedar);Bar(x-2,y+8,4,K);
                    for(int j=0;j<7;j++){
                        int n=1+j*4/3;
                        Bar(x-n,y-7+j,n*2+1,K);
                        for(int a=1-n;a<n;a++)P(x+a,y-7+j,
                            j==5?Petal:j==6?Wine:Math.Abs(a)==j?Rose:a<=0?Red:Wine);
                    }
                    P(x-1,y-5,Blush);break;
                case "atelier":
                case "mochi":
                    bool doll=key=="atelier";
                    foreach(int s in new[]{-1,1})
                    {
                        int u=x+s*3;O(u,y-4,2,5,K);O(u,y-4,1,4,Ivory);V(u,y-7,5,Pink);
                    }
                    O(x,y+2,7,6,K);O(x,y+2,6,5,doll?Tan:Pink);
                    O(x-1,y+1,5,4,doll?Ivory:W);
                    foreach(int s in new[]{-1,1}){V(x+3*s,y,2,K);Bar(x+4*s-1,y+3,2,Pink);}
                    P(x,y+2,Wine);
                    if(doll)Bow(x,y+7,Wine,Red,Pink);
                    else {Bar(x-8,y+7,17,Pine);Bar(x-6,y+8,13,Jade);}
                    break;
                case "masks":
                    for(int j=0;j<15;j++){
                        int n=j<5?6:j<10?7:16-j;
                        for(int a=-n;a<=n;a++)
                        {
                            if(j<5&&Math.Abs(a)<5-j)continue;
                            P(x+a,y-7+j,Math.Abs(a)==n||j==14||Math.Abs(a)==5-j?K:
                                j<5&&Math.Abs(a)>3?Red:Math.Abs(a)==n-1?Tan:Ivory);
                        }
                    }
                    foreach(int s in new[]{-1,1}){
                        L(x+2*s,y+1,x+4*s,y-1,K);P(x+5*s,y-1,Wine);Bar(x+4*s-1,y+2,2,Red);P(x+4*s,y+3,Red);
                    }
                    V(x,y-3,3,Red);Bar(x-1,y-2,3,Red);Bar(x-1,y+4,3,K);break;
                case "photo":
                    Box(x-8,y-8,17,17,K);Box(x-7,y-7,15,15,Ivory);
                    Box(x-6,y-6,13,11,Blue);Box(x-6,y-6,13,5,Cyan);
                    O(x+3,y-4,1,1,Butter);O(x-3,y+1,3,4,Petal);
                    O(x-4,y,2,3,Pink);V(x-3,y+1,4,Cedar);
                    Bar(x-6,y+4,13,Jade);Bar(x-2,y+6,5,Rose);break;
                case "folio":
                    Tome(x-7,y-8,15,17,Navy,Blue);Box(x-3,y-6,10,11,Navy);
                    Star(x+1,y);V(x+4,y+6,4,Red);break;
                case "pearl":
                    O(x,y+4,8,4,Plum);O(x,y+4,7,3,Rose);O(x,y+4,5,3,Pink);
                    Ball(x,y-1,6,Iris,Ice,W);O(x+1,y+1,2,1,Lilac);
                    Bar(x-3,y-4,3,W);P(x+3,y-3,W);break;
                case "dream":
                    Box(x-8,y-6,17,13,K);O(x,y,9,7,K);
                    O(x,y,8,6,Grape);O(x-1,y-1,7,5,Iris);
                    Bar(x-5,y-5,10,Lilac);Star(x,y);break;
                default:throw new ArgumentOutOfRangeException(nameof(key));
            }
        }

        // The front counter stays on the same grid throughout assembly and
        // closing. Staff can hand over an item without the cart jumping.
        void Market(string key)
        {
            var (dark,mid,light)=key switch{
                "dango"=>(Wine,Red,Blush),"frost"=>(Navy,Blue,Cyan),
                "roast"=>(Bark,Cedar,Oak),"windup"=>(Pine,Teal,Jade),
                "parasol"=>(Plum,Grape,Iris),"atelier"=>(Pine,Jade,Mint),
                "masks"=>(Wine,Red,Blush),"mochi"=>(Navy,Blue,Ice),
                "photo"=>(Plum,Rose,Pink),"folio"=>(Slate,Grape,Iris),
                "pearl"=>(Pine,Teal,Mint),"dream"=>(Grape,Iris,Lilac),
                _=>throw new ArgumentOutOfRangeException(nameof(key))};
            bool cart=key is "dango" or "roast" or "windup" or "mochi";
            bool cloudy=key is "dream" or "pearl" or "frost";
            if(!cloudy)
            {
                O(60,74,47,3,K);O(60,73,46,3,Slate);
                for(int j=0;j<12;j++)Bar(20+j*7,74-j%3,4+(j%2),j%2==0?Plum:Bark);
            }
            if(Step>=1)
            {
                int top=Step==1?43:Step==2?34:21;
                for(int s=-1;s<=1;s+=2)
                {
                    int u=60+33*s;
                    Box(u-3,top,7,55-top,K);Box(u-2,top+1,5,54-top,cloudy?dark:Bark);
                    V(u-2,top+1,53-top,cloudy?light:Tan);Box(u-1,top+1,2,53-top,cloudy?mid:Cedar);
                    foreach(int y in new[]{35,46})if(top<=y){Box(u-3,y,7,4,K);Box(u-2,y+1,5,2,Oak);P(u-1,y+1,Butter);}
                }
                if(Step>=3){
                    Box(30,26,60,28,K);Box(31,27,58,26,dark);
                    for(int j=0;j<8;j++)
                    {
                        Box(32+7*j,29,6,22,cloudy?mid:Cedar);
                        Box(32+7*j,29,6,14,cloudy?light:Oak);
                        Bar(33+7*j,32,4,cloudy?Ice:Tan);
                    }
                    Box(29,37,62,2,dark);Box(29,46,62,2,dark);
                    V(60,31,19,dark);
                }
            }
            // The same trolley folds down into a low travelling case.
            if(!cart&&!cloudy)foreach(int u in new[]{26,87}){
                Box(u,66,8,9,K);Box(u+1,68,5,5,Cedar);V(u+1,68,5,Oak);
            }
            Box(23,53,75,18,K);Box(24,55,73,15,dark);
            Box(26,57,69,11,mid);
            for(int j=0;j<9;j++){
                V(28+j*8,57,11,dark);V(29+j*8,57,11,light);
                Bar(30+j*8,58,5,light);
                P(32+j*8,67,dark);
            }
            Bar(25,69,71,cloudy?light:Oak);
            Box(19,52,83,5,K);Box(20,53,81,3,cloudy?light:Cedar);
            Bar(20,53,81,cloudy?Ice:Tan);Bar(20,54,81,cloudy?mid:Oak);
            for(int u=23;u<98;u+=9)P(u,54,Butter);
            if(cart)
            {
                Wheel(32,69,8,0);Wheel(88,69,8,0);
                if(Step<2)Box(9,58,16,3,K);
            }
            if(cloudy)
            {
                for(int j=0;j<9;j++){
                    int u=24+9*j,v=69+(j%2==0?0:2);
                    O(u,v,8,6,dark);O(u,v-1,7,5,mid);O(u-1,v-2,6,4,light);
                    Bar(u-4,v-5,5,Ice);P(u+2,v-4,W);
                }
            }
            if(Step>=3)
            {
                switch(key)
                {
                    case "dango": Awning(mid,light,dark);Bow(60,16,Wine,Rose,Pink);Item(key,60,14);break;
                    case "frost": Glacier();break;
                    case "roast": Oven();break;
                    case "windup": Mill();break;
                    case "parasol":
                        foreach(int s in new[]{-1,1})V(60+s*23,14,21,Bark);
                        Umbrella(39,15,30,Grape,Iris,Lilac);
                        Umbrella(81,13,29,Wine,Red,Blush);
                        Umbrella(59,7,28,Slate,Grape,Iris);break;
                    case "atelier":
                        Gable(mid,light,dark);
                        Bow(60,20,Wine,Rose,Pink);
                        foreach(int x in new[]{19,101}){
                            Box(x-6,58,13,14,K);Box(x-5,59,11,12,Oak);
                            for(int i=0;i<4;i++){
                                Box(x-5,61+i*2,11,2,x<60?Rose:Blue);Bar(x-4,61+i*2,9,x<60?Pink:Cyan);
                            }
                            Bar(x-5,59,11,Tan);Bar(x-5,70,11,Tan);
                        }
                        break;
                    case "masks":
                        Tiles(18,Slate,Grape,Iris);
                        Tiles(25,Bark,Red,Blush);
                        Item(key,60,17);break;
                    case "mochi":
                        Moon(60,17,14);
                        Awning(mid,light,dark);
                        Ear(54);Ear(66);
                        Item(key,60,19);Mortar(12,59);break;
                    case "photo": Camera();break;
                    case "folio":
                        Tome(28,17,66,9,Bark,Cedar);Tome(20,22,78,9,Slate,Blue);
                        Tome(26,11,54,9,Grape,Iris);
                        for(int s=-1;s<=1;s+=2){
                            int u=60+24*s;
                            for(int y=0;y<10;y++) {
                                int drop=(10-y)*(10-y)/12;
                                L(60,10+y,u,7+y,Navy);L(u,7+y,u+s*6,9+y,y%3==0?Tan:Ivory);
                                L(60,10+y,u,7+y,drop==0?Tan:y%3==0?Butter:Ivory);
                            }
                            L(60,19,u,16,Bark);L(u,16,u+s*7,18,Bark);
                        }
                        Star(60,22);
                        Tome(9,64,18,7,Slate,Blue);Tome(13,58,23,7,Wine,Rose);Tome(11,52,20,7,Pine,Jade);break;
                    case "pearl": Scallop();break;
                    case "dream":
                        Moon(69,17,15);
                        O(75,13,12,12,0);
                        for(int j=-4;j<=4;j++)
                        {
                            int r=11-Math.Abs(j),u=60+10*j,v=25+Math.Abs(j)/2;
                            O(u,v,r+1,r,K);O(u,v,r,r-1,Iris);O(u-1,v-1,r-1,r-2,Lilac);
                            O(u-1,v-3,r-2,r-4,Petal);Bar(u-3,v-r+2,5,W);
                        }
                        Star(60,22+S());break;
                }
                if(Step>=4){
                    foreach(int s in new[]{-1,1})Lantern(60+s*(41+S(s)),30,dark,mid,light);
                    if(Step<=5)
                    {
                        int h=Step==4?19:11;
                        for(int j=0;j<5;j++){
                            int u=30+j*12;
                            Box(u,30,12,h,K);Box(u+1,31,11,h-2,mid);
                            V(u+1,31,h-3,light);Bar(u+1,27+h,11,light);
                        }
                    }
                }
            }
            if(Step>=6)
            {
                int count=Step==6?1:Step==7?2:3;
                for(int j=0;j<count;j++){
                    int x=41+j*19;
                    O(x,51,9,2,K);Bar(x-7,51,15,dark);
                    // Third sample leaves the counter in the sale pass.
                    if(phase==2 && j==2 && f>=4)continue;
                    Item(key,x,42-(phase==2&&j==2?f:0));
                }
                if(phase==2)
                {
                    int x=78+(7-f)*2,y=41-f*3;
                    Ball(x,y,4,Oak,Gold,Butter);Box(x-1,y-1,3,3,Bark);
                    Spark(x-6,y-2,Butter);
                }
                if(key=="roast"||key=="mochi")Steam(41,34);
            }
            Box(46,58,29,11,K);Box(47,59,27,9,Gold);Box(48,60,25,7,dark);
            if(Step>=5) {
                // Copper coins are an opening sign. The till lights up on sale.
                for(int i=-1;i<=1;i++){
                    Ball(60+i*8,63,3,Oak,Gold,Butter);
                    P(60+i*8,63,Bark);
                }
                if(phase==2)Bar(48,67,3+3*f,Butter);
            }
            else {Bar(53,62,15,light);Bar(53,64,15,light);}
            // Following the last hammer tap, stars remain small and local.
            int px=phase is 0 or 3?26+Step*9:19+f;
            int py=phase is 0 or 3?49-Step*4:24+S();
            Spark(px,py,phase==3?Ice:Butter);Spark(98,26+S(2),light,4);
            P(px,py-3,phase==3?Ice:Ivory);
        }

        void Lantern(int x,int y,int dark,int mid,int light)
        {
            V(x,y-3,10,K);
            O(x,y+10,6,8,K);O(x,y+10,5,7,dark);O(x-1,y+9,4,6,mid);O(x-1,y+9,3,5,light);
            for(int i=-3;i<=3;i+=3)Bar(x-4,y+10+i,9,mid);
            Bar(x-3,y+3,7,K);Bar(x-3,y+17,7,K);
            V(x,y+18,3,Gold);P(x+S(),y+21,Blush);
            Box(x-2,y+8,3,4,f is 0 or 6?Butter:Ivory);
        }
        void Wheel(int x,int y,int r,int tick)
        {
            O(x,y,r,r,K);O(x,y,r-1,r-1,Oak);O(x,y,r-2,r-2,Bark);O(x,y,r-3,r-3,Plum);
            for(int i=0;i<6;i++){
                double a=Math.PI*(i*8+tick)/24;
                int u=x+R((r-2)*Math.Cos(a)),v=y+R((r-2)*Math.Sin(a));
                L(x,y,u,v,Oak);P(u,v,Tan);
            }
            Ball(x,y,3,Bark,Oak,Gold);
        }
        void Steam(int x,int y)
        {
            for(int j=0;j<3;j++){
                int t=(f+3*j)&7;
                int u=x+S(t)+j*2-2,v=y-t*2;
                Bar(u,v,2,Ivory);P(u+1,v-1,Tan);
            }
        }
        void Moon(int x,int y,int r)
        {
            O(x,y,r,r,Bark);O(x,y,r-1,r-1,Gold);O(x-1,y-1,r-2,r-2,Butter);
            O(x+4,y-5,3,2,Tan);O(x+6,y,2,1,Tan);
            Bar(x-5,y-r+3,6,W);
        }
        void Ear(int u)
        {
            O(u,12,4,10,K);O(u,12,3,9,Ivory);O(u,13,1,8,Pink);
        }

        void Awning(int mid,int light,int dark)
        {
            Box(24,12,73,5,K);Box(25,13,71,3,light);Bar(26,13,69,Ivory);
            for(int j=0;j<13;j++)
            {
                int r=36+j;Bar(60-r,15+j,2*r+1,K);
                for(int i=-r+1;i<r;i++){
                    int strip=R(i*4.5/r);
                    int c=strip%2==0?j<3?light:j>10?dark:mid:j<3?W:j>10?Tan:Ivory;
                    P(60+i,15+j,c);
                }
            }
            for(int j=-4;j<=4;j++){
                int x=60+j*10;
                O(x,28,5,4,K);O(x,27,4,4,j%2==0?dark:Oak);
                Box(x-4,26,9,4,j%2==0?mid:Ivory);
                Bar(x-3,27,7,j%2==0?light:W);
            }
        }
        void Tiles(int y,int dark,int mid,int light)
        {
            for(int j=0;j<=9;j++)
            {
                int span=28+2*j;
                for(int i=-span;i<=span;i++){
                    int a=Math.Abs(i),v=y+j-Math.Max(0,a-37)/2;
                    P(60+i,v,a==span||j==9?K:j==0?light:(a%6) switch{0=>light,1=>mid,_=>dark});
                }
            }
            for(int i=-7;i<=7;i++)Bar(60+6*i-2,y+8-Math.Max(0,Math.Abs(6*i)-37)/2,4,light);
        }
        void Gable(int mid,int light,int dark)
        {
            for(int j=0;j<25;j++)
            {
                int n=j*2;
                for(int i=-n;i<=n;i++){
                    int a=Math.Abs(i);
                    int c=a==n||j==24?K:a>n-4?light:a>n-10?mid:
                        a>n-14?dark:j%4==0?Tan:Ivory;
                    P(60+i,j+5,c);
                }
            }
            foreach(int s in new[]{-1,1}){
                L(60,3,60+s*50,28,K);L(60,4,60+s*50,29,Oak);L(60,5,60+s*50,30,Butter);
                Box(60+s*24-3,18,7,10,Plum);Box(60+s*24-2,19,5,8,Blush);
                V(60+s*24,19,8,Ivory);Bar(60+s*24-2,23,5,Ivory);
            }
            Box(18,29,85,3,K);Bar(19,30,83,light);
            for(int i=22;i<100;i+=5)Bar(i,31,3,Ivory);
        }
        void Glacier()
        {
            for(int j=-4;j<=4;j++){
                int u=60+j*9,h=24-Math.Abs(j)*3-(j%2==0?0:4);
                for(int i=0;i<h;i++)
                {
                    int r=Math.Min(7,i*4/5);
                    Bar(u-r,26-h+i,2*r+1,Navy);
                    if(r>1){
                        Bar(u-r+1,26-h+i,2*r-1,Blue);
                        Bar(u-r+1,26-h+i,r,Cyan);
                        P(u-r+1,26-h+i,Ice);
                    }
                }
                L(u,26-h+4,u,24,Ice);
            }
            for(int i=-6;i<=6;i++){
                int x=60+i*7,h=2+Math.Abs(i*5%7);
                for(int j=0;j<h;j++){
                    int w=(h-j)/3;Bar(x-w,27+j,w*2+1,Blue);
                    P(x,27+j,Ice);
                }
            }
            Box(14,23,93,7,Navy);Box(15,24,91,5,Cyan);Bar(15,25,91,Ice);
            for(int i=-5;i<=5;i++)O(60+i*8,24,5,2,Ice);
            for(int i=0;i<4;i++){
                int u=60+R(10*Math.Cos(i*Math.PI/4)),v=16+R(10*Math.Sin(i*Math.PI/4));
                L(u,v,120-u,32-v,W);
            }
            for(int i=0;i<6;i++)Spark(25+i*14,17+S(i),W,i);
        }
        void Oven()
        {
            // Staggered brick courses and an iron hood.
            Box(33,7,14,20,K);Box(34,8,12,18,Bark);
            for(int j=0;j<4;j++){
                Box(34,9+j*4,12,3,Cedar);V(38+j%2*4,9+j*4,3,Plum);
            }
            Box(30,6,19,5,K);Box(31,7,17,3,Oak);Bar(31,7,17,Tan);
            for(int i=0;i<3;i++)Bar(40+i*4+S(i),5-i*2,5,Ivory);
            for(int i=0;i<14;i++)
            {
                int r=R(Math.Sqrt(1-(13-i)*(13-i)/196.0)*44);
                Bar(60-r,15+i,2*r+1,K);
                for(int j=-r+2;j<r-1;j++)P(60+j,15+i,
                    i%4==0||(j+60+(i/4%2)*5)%10==0?Bark:i%4==1?Oak:Cedar);
            }
            Box(13,27,95,5,K);Box(14,28,93,3,Slate);Bar(15,28,91,Oak);
            for(int i=19;i<107;i+=10)P(i,29,Gold);
            O(60,20,11,6,K);O(60,20,10,5,Wine);Item("roast",60,20);
            Box(39,57,43,13,K);Box(41,59,39,9,Plum);
            for(int j=0;j<9;j++){
                int u=43+4*j;O(u,65,2,3+S(j),Red);O(u,65,1,2+S(j),Gold);
            }
        }
        void Mill()
        {
            Wheel(26,43,19,f);
            for(int j=0;j<4;j++){
                int t=(f+j*2)&7;
                Bar(8+j*3+S(j),52+t*2,2,Cyan);
            }
            Box(78,9,8,19,K);Box(79,10,6,16,Oak);V(80,10,17,Butter);
            Box(78,8,18,6,K);Box(79,9,16,4,Oak);Bar(80,9,14,Butter);
            Box(92,7,6,8,K);Box(93,8,4,6,Teal);
            for(int j=0;j<4;j++){
                int t=(f+j*2)&7;O(100+t*2,12+j*3+S(j),2,2,Teal);P(99+t*2,11+j*3,Ice);
            }
            Box(21,16,78,13,K);Box(22,17,76,11,Pine);
            for(int i=0;i<9;i++)
            {
                Box(24+8*i,18,7,10,Teal);V(24+8*i,18,9,Jade);
                P(27+8*i,20,Mint);
            }
            Box(17,25,86,6,K);Box(18,26,84,4,Oak);Bar(18,26,84,Butter);
            Wheel(70,20,11,7-f);Wheel(46,14,12,f);
            Ball(57,21,8,Pine,Jade,Mint);V(57,16+S(),6,W);
        }
        void Umbrella(int x,int y,int w,int dark,int mid,int light)
        {
            Box(x-2,y-3,5,6,K);Box(x-1,y-2,3,5,Tan);
            for(int j=0;j<16;j++){
                int r=R(w*Math.Sqrt(1-(16-j)*(16-j)/256.0));
                Bar(x-r,y+j,2*r+1,K);
                for(int k=1-r;k<r;k++)
                {
                    int n=Math.Abs(k);
                    P(x+k,y+j,n>=r-2?dark:j==12?Petal:j==11?Ivory:
                        j>=13?dark:n%(2+j/2)==0?dark:j<4?light:mid);
                }
            }
            Bar(x-w+1,y+15,2*w-1,K);
            for(int i=-4;i<=4;i++){
                int u=x+i*(w-2)/4;
                L(x,y+2,u,y+14,dark);P(u,y+16,Tan);P(u,y+17,Pink);
            }
        }
        void Camera()
        {
            Box(31,7,22,11,K);Box(32,8,20,9,Rose);
            Box(78,5,14,11,K);Box(79,6,12,9,Grape);
            Box(80,7,10,6,f==3?W:Lilac);
            Box(23,12,75,20,K);Box(24,13,73,18,Plum);
            for(int j=0;j<4;j++)for(int i=0;i<18;i++)Box(25+4*i,14+4*j,4,4,
                (j+i)%2==0?Rose:Pink);
            Box(28,17,16,6,Plum);Box(29,18,14,4,Slate);
            Bar(30,18,8,Cyan);Box(79,18,9,5,Plum);Bar(80,19,6,W);
            Ball(60,19,15,Plum,Slate,Gold);O(60,19,12,12,Lilac);Ball(60,19,11,Navy,Blue,Ice);
            Ball(60,19,7,Slate,K,Cyan);O(56+S(),15,2,2,W);P(64,23,Ice);
            for(int i=0;i<3;i++){
                Box(17,29+i*11,7,10,Slate);Box(18,30+i*11,5,8,Lilac);
                Box(96,29+i*11,7,10,Slate);Box(97,30+i*11,5,8,Petal);
            }
        }
        void Mortar(int x,int y)
        {
            int n=f is 3 or 4?0:f is 2 or 5?5:10;
            L(x,y-5-n,x+13,y-17-n,K);L(x+1,y-5-n,x+14,y-17-n,Oak);
            Box(x-4,y-13-n,9,13,K);Box(x-3,y-12-n,7,11,Oak);V(x-2,y-12-n,11,Tan);
            O(x,y-1,9,3,Ivory);Box(x-9,y,19,14,K);
            for(int i=0;i<5;i++){
                Box(x-8+i*3,y+1,3,12,Cedar);V(x-8+i*3,y+1,12,Oak);
            }
            Bar(x-8,y+3,17,Gold);Bar(x-8,y+10,17,Gold);
        }
        void Scallop()
        {
            for(int i=-4;i<=4;i++){
                int u=60+i*9,v=14+Math.Abs(i)*2;
                O(u,v,11,10,Grape);O(u,v,10,9,Rose);O(u,v-1,9,8,Pink);
                O(u,v-2,7,6,Petal);Bar(u-4,v-6,6,W);
                L(u,v-4,60,29,Rose);L(u+1,v-3,61,29,Pink);
            }
            for(int i=-6;i<=6;i++){
                int u=60+i*7,v=29-i*i/8;
                Ball(u,v,4,Iris,Ice,W);
            }
            Ball(60,21,10,Iris,Ice,W);O(62,24,3,2,Lilac);
            foreach(int side in new[]{-1,1}){
                for(int j=0;j<3;j++){
                    int u=60+side*(38+6*j),v=58+S(j);
                    O(u,v,3,11-j*2,Pine);O(u-1,v,2,10-j*2,Jade);V(u-1,v-6,6,Mint);
                }
                Ball(60+side*47,68,5,Iris,Petal,W);
            }
        }
    }
}
