// Travelling actors and props sample the same rail coordinates, even when
// either window is dragged between beats. No character image is transformed.
static class Crossings
{
    public static readonly LedgeAct[] All=[
        new("web",47,"蛛丝上的独轮车","山女把丝线搭到对岸。刚走到正中，丝线一沉，她索性踩着一只线轴溜了过去。",76,true),
        new("seals",0,"御札铺的参道","灵梦撒出一叠御札。写着奉纳的那张飞得最慢，她只好站在前一张上等它。",80,true),
        new("comet",1,"流星要交过路费","魔理沙从两道星门中间冲过去。扫帚刹住了，后面追上来的小流星却撞掉了一颗星。",70,true),
        new("keys",17,"从哆走到高音哆","莉莉卡把琴键铺在两扇窗之间。走了一个八度，倒数第二个音却迟到了一拍。",80,true),
        new("maple",36,"一叶渡秋","静叶等来一片枫叶，坐着它顺风漂向对岸。落脚时，叶子已经红透了。",78,true),
        new("frost",4,"冰上九连跳","琪露诺一路冻出九块浮冰。最后一块突然裂开，好在她已经单脚站上了窗台。",76,true),
        new("bolt",44,"云间接力","衣玖在两扇窗上各别了一朵雷云。一道闪电把两端接通，她随第二道雷光到了对面。",68,true)
    ];
}

sealed partial record LedgeRoute
{
    // 0..120 keeps triplets, eighths and tenths on an integer beat grid.
    public (int distance,int drop) Travel(int t)
    {
        int n=t-18;
        ReadOnlySpan<int> sealX=[0,0,6,12,18,20,20],sealY=[0,0,-10,-14,-10,0,0],
            leaf=[0,6,14,22,28,32,32,24,14,0],iceX=[0,4,8,12],iceY=[0,-10,-12,0];
        switch(Act.Key)
        {
            case "web":
                int w=n<18?n*3:54+Math.Max(0,n-24)*4;
                w=Math.Clamp(w,0,120);
                return (w,Math.Min(w,120-w)/3+(n is >=18 and <24?8:0));
            case "seals":
                n-=Math.Clamp(n-21,0,7);
                n=Math.Clamp(n,0,42);
                return (20*(n/7)+sealX[n%7],
                    sealY[n%7]);
            case "comet":
                return (Math.Clamp((n-5)*6,0,120), n switch{<1=>0,<5=>-n*2,<21=>-10,<24=>-6,_=>0});
            case "keys":
                n=Math.Clamp(n,0,48);
                return (15*(n/6)+Math.Min(15,n%6*5),n%6 is 1 or 2?-6:0);
            case "maple":
                n=Math.Clamp(n,0,45);
                return (n*120/45,leaf[n/5]);
            case "frost":
                n=Math.Clamp(n,0,40);
                return (12*(n/4)+iceX[n%4],iceY[n%4]);
            case "bolt":
                return (t<32?0:t<37?24*(t-32):120,0);
            default:throw new InvalidOperationException(Act.Key);
        }
    }
    public Point AcrossAt(int step,int drop=0)
    {
        if(step==0 && drop==0)return A.Feet;
        if(step==120 && drop==0)return B.Feet;
        return new(A.X+2*((B.X-A.X)*step/240),A.Edge.Y+drop+2*((B.Edge.Y-A.Edge.Y)*step/240));
    }
    Cue CrossCue(int t)
    {
        var (step,drop)=Travel(t);
        var p=AcrossAt(step,drop);
        Cue Play(Pose pose,int start,int face=1,int cel=-1,bool hide=false)
            =>new(p.X,p.Y,face,pose,t-start,cel,hide);
        int sealBeat=(Math.Max(0,t-18)-Math.Clamp(t-39,0,7))%7;
        return Act.Key switch {
            "web"=>t switch{<18=>Play(Pose.Skill,4),<36=>Play(Pose.Walk,18),<42=>Play(Pose.Shock,36),
                <59=>Play(Pose.Cruise,42),<64=>Play(Pose.Land,59),_=>Play(Pose.Wave,64,-1)},
            "seals"=>t switch{<18=>Play(Pose.Special,4),>=39 and <46=>Play(Pose.Think,39),
                <67=>drop<0?Play(Pose.Launch,t-(sealBeat-2)):Play(Pose.Land,t-(sealBeat+2)%7),_=>Play(Pose.Hum,67,-1)},
            "comet"=>t switch{<18=>Play(Pose.Trick,4),<23=>Play(Pose.Launch,18),<43=>Play(Pose.Dash,23),
                <50=>Play(Pose.Recover,43),<58=>Play(Pose.Shock,50,-1),_=>Play(Pose.Treasure,58,-1)},
            "keys"=>t switch{<18=>Play(Pose.Flourish,4),<66=>Play(Pose.Walk,18),
                <72=>Play(Pose.Look,66,-1),_=>Play(Pose.Hum,72,-1)},
            "maple"=>t switch{<18=>Play(Pose.Breeze,4),<23=>Play(Pose.Land,18),
                <59=>Play(Pose.Sit,23,cel:t%12<6?4:5),<64=>Play(Pose.Launch,59),_=>Play(Pose.Wave,64,-1)},
            "frost"=>t switch{<18=>Play(Pose.Snow,4),<58=>drop<0?Play(Pose.Hover,18):Play(Pose.Land,t-(t-17)%4),
                <64=>Play(Pose.Shock,58,-1),_=>Play(Pose.Trick,64,-1)},
            "bolt"=>t switch{<16=>Play(Pose.Look,4),<30=>Play(Pose.Skill,16),<38=>Play(Pose.Dash,30,hide:true),
                <47=>Play(Pose.Land,38),_=>Play(Pose.Hum,47,-1)},
            _=>throw new InvalidOperationException(Act.Key)
        };
    }
}

static partial class LedgeArt
{
    sealed partial class Pixels
    {
        Point SpanAt(int progress,int drop=0)
        {
            var p=route.AcrossAt(progress,drop);
            return new((p.X-route.A.X)/2,(p.Y-route.A.Edge.Y)/2);
        }
        void DrawCrossing()
        {
            var (step,drop)=route.Travel(t);
            Point feet=SpanAt(step,drop);
            switch(route.Act.Key){
                case "web":Web(feet);break;
                case "seals":Seals();break;
                case "comet":Comet(feet);break;
                case "keys":Keys();break;
                case "maple":Maple(feet);break;
                case "frost":Frost();break;
                case "bolt":Bolt(feet);break;
            }
        }
        void Web(Point p)
        {
            if(t<5 || t>=71)return;
            int tip=Math.Min(120,10*(t-5));
            int reel=Math.Max(0,t-59)*10;
            var from=SpanAt(reel);
            var end=SpanAt(tip);
            if(t<18 || t>=59)
            {
                Line(from.X,from.Y,end.X,end.Y,White);
                Glint(t<18?end.X:from.X,t<18?end.Y:from.Y,Sky);
                return;
            }
            Line(0,0,p.X,p.Y+1,Sky);Line(p.X,p.Y+1,dx,dy,Sky);
            Line(0,0,p.X,p.Y,White);Line(p.X,p.Y,dx,dy,White);
            for(int i=0;i<10;i++){
                int s=i*12%120;
                var knot=SpanAt(s);
                int h=(p.Y-p.X*dy/dx)*Math.Min(10,Math.Min(s*10/Math.Max(1,route.Travel(t).distance),
                    (120-s)*10/Math.Max(1,120-route.Travel(t).distance)))/10;
                if((i+t/2)%3==0)Glint(knot.X,knot.Y+h,Sky);
            }
            if(t<36)return;
            int y=p.Y-1;
            Box(p.X-4,y,9,4,Ink);Box(p.X-3,y+1,7,2,White);
            for(int i=-4;i<=4;i+=8)Box(p.X+i,y-1,1,6,Honey);
            Dot(p.X-2+t%5,y+1,Blue);
        }
        void Seals()
        {
            for(int i=1;i<6;i++)
            {
                int start=i==4?39:6+i*2;
                int age=t-start;
                if(age<0 || t>=65+i*2)continue;
                var a=SpanAt(i*20);
                int x=a.X,y=a.Y+Math.Max(0,6-age)*3+Math.Max(0,t-59-2*i)*2;
                Box(x-5,y,11,4,Ruby);Box(x-4,y,9,3,White);
                for(int k=-3;k<=3;k+=3)Box(x+k,y+1,2,1,Red);
                if(i==4)Box(x-3,y,7,1,Gold);
                if(age is 5 or 6)Glint(x,y-3,Gold);
            }
        }
        void Comet(Point p)
        {
            if(t is <5 or >=66)return;
            void Gate(int x,int y)
            {
                for(int d=-1;d<=1;d+=2)
                {
                    Line(x+d*7,y,x+d*7,y+7,Wood);
                    Line(x+d*7,y+7,x,y+13,Honey);
                    Glint(x+d*7,y+3,Gold);
                }
                Glint(x,y+12+t%2,Gold);
            }
            Gate(0,0);Gate(dx,dy);
            if(t>=23 && t<43){
                Glint(p.X-21,p.Y-7+t%4,Gold);
                Glint(p.X-25,p.Y-4-t%4,Lilac);
            }
            for(int i=0;i<5;i++)
            {
                int pos=(t-24-i*2)*6;
                if(pos<0 || pos>=120)continue;
                var a=SpanAt(pos);
                Glint(a.X,a.Y+3+i%3*3,i%2==0?Gold:Lilac);
            }
            if(t is >=50 and <63){
                int x=dx-12-(t-50),y=dy-18+(t-53)*(t-53)/3;
                Glint(x,y,Gold);Glint(x+1,y+1,Peach);
            }
        }
        void Keys()
        {
            for(int i=1;i<=8;i++)
            {
                int age=t-5-i;
                if(age<0 || t>=68+i)continue;
                int strike=Math.Max(0,t-17)/6;
                var a=SpanAt(15*i);
                int x=a.X,y=a.Y+Math.Max(0,5-age)*3+(strike==i?1:0);
                int w=Math.Max(3,dx/16);
                Box(x-w,y,2*w,6,Ink);Box(x-w+1,y,2*w-1,4,White);Box(x-w+1,y+4,2*w-1,1,Lilac);
                if(i is not (3 or 7 or 8))Box(x+w-2,y,3,3,Ink);
                int music=t-(18+6*i)-(i==7?9:0);
                if(music is <0 or >10)continue;
                int c=i%3==0?Gold:i%3==1?Mint:Peach;
                y-=5+music;
                x-=6+music;
                Box(x,y,3,2,c);Box(x+2,y-4,1,5,c);Box(x+3,y-4,2,1,c);
            }
        }
        void Maple(Point p)
        {
            if(t is <5 or >=74)return;
            int x=p.X+Math.Max(0,18-t)*2-Math.Max(0,t-63)*2;
            int y=p.Y+Math.Max(0,18-t)+Math.Max(0,t-63)*2;
            int color=t<25?Jade:t<45?Gold:Red;
            int vein=t<25?Mint:t<45?Peach:Gold;
            for(int i=-11;i<=11;i++)
            {
                int depth=8-Math.Abs(i)*2/3;
                int tip=Math.Abs(i) is 0 or 5 or 9?3:0;
                Line(x+i,y+depth,x+i,y+depth/3-tip,color);
                if(i%3==0)Line(x,y+6,x+i,y+depth/3,vein);
            }
            Line(x-10,y+1,x+13,y+8,Wood);Line(x-10,y,x+13,y+7,vein);
            for(int i=0;i<3;i++){
                int u=(t*2+i*11)%33;
                int v=y+9+u/4;
                Line(x+3-u,v,x+7-u,v,Peach);
                Dot(x+4-u,v-1,Gold);
            }
        }
        void Frost()
        {
            for(int i=1;i<=9;i++)
            {
                var a=SpanAt(i*12);
                int age=t-(9+i*3),melt=t-(36+i*3-(i==9?7:0));
                if(age<0 || melt>=10)continue;
                int w=Math.Max(2,Math.Min(dx/20,age+1));
                int x=a.X,y=a.Y+Math.Max(0,melt)*2;
                if(melt>2){
                    for(int j=-1;j<=1;j++)Box(x+j*melt,y+j,2,2,j==0?White:Sky);
                    continue;
                }
                Box(x-w,y,2*w+1,4,Blue);Box(x-w+1,y,2*w-1,3,Sky);
                Line(x-w,y,x+w,y,White);
                for(int k=1-w;k<w;k+=3)Line(x+k,y+3,x+k,y+4+(i+k+20)%4,Sky);
                if(age<4)Glint(x,y-5+age,White);
                if(melt>=0)Line(x-1,y,x+1,y+3,Blue);
            }
        }
        void Bolt(Point p)
        {
            if(t<5 || t>=63)return;
            void Cloud(int x,int y)
            {
                for(int i=-11;i<=11;i++)
                {
                    int rise=Math.Abs(i)<5?5:Math.Abs(i)<9?3:1;
                    Line(x+i,y-rise,x+i,y+2,Slate);
                    Line(x+i,y-rise,x+i,y,Lilac);
                    Dot(x+i,y-rise,White);
                }
                for(int j=-1;j<=1;j++)Dot(x+6*j,y+5+(t+j*4)%9,Sky);
            }
            Cloud(0,5);Cloud(dx,dy+5);
            if(t is >=17 and <23 or >=30 and <43){
                int px=0,py=4;
                for(int i=1;i<=12;i++){
                    int x=dx*i/12, y=dy*i/12+4+(i==12?0:i%2==0?-3:5+t%3);
                    Line(px,py,x,y,Sky);Line(px,py-1,x,y-1,White);
                    px=x;py=y;
                }
            }
            if(t is >=30 and <38){
                Line(p.X-4,p.Y-22,p.X+3,p.Y-14,Gold);
                Line(p.X+3,p.Y-14,p.X-3,p.Y-12,White);
                Line(p.X-3,p.Y-12,p.X,p.Y,Gold);
                Glint(p.X,p.Y-3,Lilac);
            }
        }
    }
}
