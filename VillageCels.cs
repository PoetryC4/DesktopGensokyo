// Permanent identifiers are also the paths used by the newspaper and reader.
internal static class VillageCels
{
    public static string Fair(string key,int phase)=>$"Village/Fair/{key}/{phase+1}";
    public static string Stall(string key,int phase)=>$"Village/Stall/{key}/{phase+1}";
    public static string Goods(string key)=>$"Village/Stall/{key}/goods";
    public static string Wildlife(string key,int phase)=>$"Village/Fauna/{key}/{phase+1}";
    public const string Cups="Village/Fair/shrine/cups";
    public const string Change="Village/Stall/coins";
    public static IEnumerable<(string Key,Size Size,Func<int,Bitmap> Paint)> Pages()
    {
        foreach(var s in FairBook.All)
            foreach(int p in Enumerable.Range(0,4))
                yield return (Fair(s.Key,p),new(360,184),f=>FairArt.Paint(s.Key,p,f));
        foreach(var s in StallBook.All)
        {
            foreach(int p in Enumerable.Range(0,4))
                yield return (Stall(s.Key,p),new(240,160),f=>StallArt.Paint(s.Key,p,f));
            yield return (Goods(s.Key),new(64,56),f=>StallArt.Goods(s.Key,f));
        }
        foreach(var s in FaunaBook.All)
            foreach(int p in Enumerable.Range(0,4))
                yield return (Wildlife(s.Key,p),new(96,80),f=>FaunaArt.Paint(s.Key,p,f));
        yield return (Cups,new(32,32),f=>Token(f,true));
        yield return (Change,new(32,32),f=>Token(f,false));
    }

    // Hand-held sake cups and a square-holed coin. The two sides of a
    // transaction travel in opposite directions on the same beat sheet.
    static Bitmap Token(int f,bool cup)
    {
        Bitmap result=new(32,32);
        void Ink(int x,int y,int w,int color)
        {
            for(int a=x*2;a<(x+w)*2;a++)
            for(int b=y*2;b<y*2+2;b++)result.SetPixel(a,b,Color.FromArgb(color|unchecked((int)0xff000000)));
        }
        const int outline=0x50263c, cream=0xfff1cb, gold=0xffc055, red=0xc53142;
        if(cup)
        {
            int[] span=[4,6,6,5,4,3,2,2,3,3];
            for(int y=0;y<span.Length;y++)
            {
                int r=span[y];
                Ink(8-r,y+4,r*2,outline);
                if(y is >0 and <9)Ink(9-r,y+4,r*2-2,y<=2?cream:y==3||y==8?gold:red);
            }
            Ink(5,6,6,0xed9275);
            Ink(4,8,1,0xff8786);
            if(f is 2 or 3 or 4){Ink(11,2,3,gold);Ink(12,1,1,cream);Ink(12,3,1,cream);}
            if(f>4)Ink(2,3,1,cream);
        }
        else
        {
            int r=new[]{5,4,2,1,2,4,5,5}[f];
            for(int y=-5;y<=5;y++)
            {
                int w=Math.Max(1,r-(Math.Abs(y) switch{5=>3,4=>1,_=>0}));
                Ink(8-w,8+y,2*w,outline);
                if(w>1&&Math.Abs(y)<5)Ink(9-w,8+y,2*w-2,y<0?gold:0xec8d38);
                if(w>2&&Math.Abs(y)<=1)Ink(7,8+y,2,outline);
                if(w>=3&&y<0)Ink(9-w,8+y,1,cream);
            }
        }
        return result;
    }
}

// Desktop and offline player share the blocking and the same discrete beats.
internal static class VillageScore
{
    public static Point Seat(Point center,int i)
    {
        (int dx,int dy)=(i/2) switch {0=>(102,0),1=>(202,-116),2=>(190,-8),3=>(284,-130),_=>(274,-30)};
        return new(center.X+(i%2==0?-dx:dx),center.Y+dy);
    }
    public static Cue Guest(FairSpec s,Point center,int i,int phase,int t)
    {
        var pt=Seat(center,i);
        int face=i%2==0?1:-1;
        // One lead, one answering guest. The rest sit, listen and blink at
        // different times. Only the shrine's communal toast goes round the room.
        Pose pose=Pose.Idle;int age=t+17*i;
        int start=5+(i/2)*2;
        if(i==phase && t>=3 && t<22){pose=s.Actions[phase];age=t-3;}
        else if(i==(phase^1) && t>=18 && t<31){pose=phase==3?Pose.Wave:Pose.Hum;age=t-18;}
        else if(s.Key=="shrine" && phase==2 && t>=start && t<start+16){pose=Pose.Rest;age=t-start;}
        else if(i>=4 && (i+phase)%3==0 && t>=8){pose=Pose.Think;age=t-8;}
        else if(i>=4 && (i+phase)%3==1){pose=Pose.Sit;age=24+(i*7+t)%32;}
        return new(pt.X,pt.Y,face,pose,age);
    }
    public static Point? Toast(Point seat,int i,int phase,int beat)
    {
        int n=beat-3-i/2*2;
        if(phase!=2 || n<0 || n>=20)return null;
        int height=n switch{<2=>25,<4=>32,<6=>40,<14=>46,<16=>40,<18=>32,_=>25};
        return new(seat.X+(i%2==0?26:-26),seat.Y-height);
    }
    public static Cue Counter(StallSpec shop,Point center,bool owner,int phase,int t)
    {
        Pose pose=Pose.Idle;
        if(phase==0 && t>8)pose=Pose.Stretch;
        if(phase==1 && owner && t<12)pose=Pose.Wave;
        if(phase==2)pose=owner?(t<21?shop.Serve:Pose.Hum):(t<10?Pose.Look:t<27?shop.Receive:Pose.Wave);
        if(phase==3 && t<17)pose=Pose.Wave;
        return new(center.X+(owner?-128:128),center.Y,owner?1:-1,pose,phase==2 && !owner && t>=10?t-10:t);
    }
    public static Point Payment(Point center,int beat,bool coin)
    {
        int t=Math.Clamp(beat-(coin?11:3),0,16);
        int y=t switch{<2=>0,<5=>8,<7=>14,<11=>18,<13=>14,<15=>8,_=>0};
        return new(center.X+(coin?-1:1)*(t-8)*12,center.Y-(coin?12:36)-y);
    }
    public static Point Animal(string key,Point foot,int phase,int beat,bool left)
    {
        var d=FaunaBook.Offset(key,phase,beat,left);
        return new(foot.X+(left?80:-80)+d.X,foot.Y+d.Y);
    }
    public static Cue Observer(FaunaSpec species,Point foot,int phase,int beat,bool left)
    {
        Pose p=phase switch{1=>Pose.Look,2 when beat<22=>species.Reaction,3 when beat<12=>Pose.Wave,_=>Pose.Idle};
        return new(foot.X,foot.Y,left?-1:1,p,beat);
    }
}
