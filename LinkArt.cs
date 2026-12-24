using static Pose;

static partial class StageArt
{
    internal static readonly Stage Playhouse=new(480,288,240,188,"","");
    public static Bitmap Rehearse(Chase play,Cue[][] tracks,int f)
    {
        var ink=new Ink(Playhouse,f);
        try
        {
            ink.Direct(play,tracks);
            return ink.Image;
        }
        catch { ink.Image.Dispose(); throw; }
    }

    sealed partial class Ink
    {
        Cue[][] cast=[];
        public void Direct(Chase play,Cue[][] tracks)
        {
            cast=tracks;
            int a=play.Ids[0], b=play.Ids[1];
            switch (play.Section)
            {
                case Section.Scarlet: DuetScarlet(a,b); break;
                case Section.Spring: DuetSpring(a,b); break;
                case Section.Night: DuetNight(a,b); break;
                case Section.Mountain: Mountain(play); break;
                case Section.Lotus: Lotus(play); break;
                case Section.Gallery: Gallery(play); break;
                case Section.Crossroads: CrossShow(play.Key); ClearFaces(); break;
                case Section.Guests: if(a==0) TeaTicket(); else TeaDrops(); break;
                case Section.Ensemble: Ensemble(play); break;
                case Section.Improvised: Improv(play.Key); break;
            }
            for(int i=0;i<cast.Length;i++)
            {
                var c=cast[i][f];
                if (Math.Abs(c.Face)!=1 || Math.Abs(c.X)>204 || Math.Abs(c.Y)>100 || c.Cel < -1 ||
                    c.Cel>=Sprites.CelCount(play.Ids[i],c.Pose))
                    throw new InvalidDataException($"{play.Key} beat {f} slot {i} {c}");
            }
        }
        // Cues use the same centre as Dot/Figure. Conversion to the foot grid
        // is done only here. A held pose continues through changes of position.
        void Act(int slot,int x,int y,Pose p,int face=1,int cel=-1,bool hide=false)
        {
            var track=cast[slot];
            var last=f==0?default:track[f-1];
            int age=f!=0 && last.Pose==p ? last.Beat+1 : 0;
            track[f]=new(2*x,2*y,face,p,age,cel,hide);
        }
        int Tw(int startBeat,int endBeat,int from,int to)
        {
            if (f<=startBeat) return from;
            if (f>=endBeat) return to;
            double t=(f-startBeat)/(double)(endBeat-startBeat);
            return from+R((to-from)*t*t*(3-2*t));
        }
        void Ripple(int x,int y,int age,int color,int radius=20)
        {
            if(age<0 || age>12) return;
            for(int i=0;i<12;i++)
            {
                int a=30*i+age*2;
                int r=(radius+i%3*2)*age/12;
                Star(x+R(r*Cos(a)),y+R(.77*r*Sin(a)),Math.Min(2,(12-age)/3),i%2==0?color:Cream);
            }
        }
        void TeaTicket()
        {
            int x=Tw(0,10,-27,-47)+Tw(30,36,0,28)-Tw(42,50,0,28)+Tw(55,63,0,20);
            int y=Tw(33,38,0,-14)+Tw(38,46,0,14);
            Act(0,x,y,f<11?Walk:f<21?Rest:f<30?Look:f<37?Dash:f<44?Special:f<52?Shock:Wave,1,
                f is >=37 and <44 ? 1:-1);
            Act(1,27+Tw(4,13,0,23)-Tw(52,63,0,23),f>=43&&f<52?R(5*Sin(45*f)):0,
                f<12?Think:f<29?Flourish:f<44?Trick:f<53?Shock:Rest,-1);
            int size=Tw(0,8,2,18)-Tw(53,63,0,17);
            Gap(0,-18,size);
            if (f is >=6 and <21) TeaCup(Tw(6,17,0,-39),Tw(6,17,-17,5));
            if (f is >=19 and <=37)
            {
                int a=Tw(19,28,0,-30), b=Tw(19,28,-18,7);
                Stamp(a-6,b-8,"rrrrrrrrrrrrr","rwwwwwwwwwwwr","rwrwwwrwwwrwr","rwwrwwrwwrwwr","rwwwrwrrrwwwr",
                    "rwwwwrrwwwwwr","rwwrrrrrrrwwr","rwwwwrwwwwwwr","rwwrrrrrrrwwr","rwwwwrwwwwwwr","rwwwwrwwwwwwr","rrrrrrrrrrrrr");
            }
            if(f is >=34 and <=51)
            {
                int h=Tw(35,42,0,21)-Tw(46,51,0,21);
                Gap(50,-48,size);
                Line(50,-48,50,-48+h,Gold);
                for(int i=-1;i<=1;i++) Stamp(47+i*4,h-50,"rwww","ww","..ww","ww","..ww");
                Ripple(50,-22,f-42,Rose);
            }
            for(int j=0;j<6;j++)Star(R(26*Cos(6*f+60*j)),R(12*Sin(6*f+60*j))-18,j%2,Lilac);
        }
        void TeaDrops()
        {
            int dist=Tw(2,13,26,45)-Tw(49,62,0,19);
            Act(0,-dist,4,f<12?Walk:f<26?Treasure:f<43?Skill:f<54?Shock:Wave);
            Act(1,dist,4-Tw(31,38,0,19)+Tw(38,45,0,19),f<12?Walk:f<32?Trick:f<46?Launch:f<56?Rest:Wave,-1);
            if(f<16||f>=44) TeaCup(1,14);
            if(f is >=12 and <49)
            {
                int r=Tw(12,20,2,24)-Tw(41,48,0,21);
                Arc(0,-22,r,r,0,360,Cream); Arc(0,-22,r+2,r+2,0,360,Gold);
                for(int j=0;j<12;j++)Dot(R((r-2)*Cos(30*j)),-22+R((r-2)*Sin(30*j)),White);
                int angle=Tw(12,24,-90,30)+Tw(39,47,0,200);
                Line(0,-22,R((r-2)*Cos(angle)),-22+R((r-2)*Sin(angle)),Rose);
                Line(0,-22,0,-22-r/2,White);
                for(int j=0;j<7;j++)
                {
                    int x=-35+j*10, y=R(-36*Sin(30*j))+3;
                    int step=Tw(12+j,20+j,0,8);
                    Gem(-35+(x+35)*step/8,4+(y-4)*step/8+Tw(39,48,0,16),3,Amber);
                }
            }
            Ripple(36,-31,f-36,Cyan);Ripple(-12,10,f-47,Gold);
            if(f>=52)NightHeart(0,-18,Math.Min(7,f-51),Rose);
        }

        void Improv(string key)
        {
            int v=Tw(0,11,26,53)-Tw(50,63,0,27);
            switch(key)
            {
                case "jam0":
                    int p=f%16;
                    for(int i=0;i<2;i++) Act(i,i==0?-v:v,-R(7*Sin(p*12)),f>48?Wave:(f/16)%2==i?Special:Grab,i==0?1:-1);
                    if(f<48)
                    {
                        for(int i=4;i>=0;i--)
                        {
                            int u=Math.Max(0,p-i),x=(f/16%2==0?1:-1)*(v-9)*(2*u-15)/15;
                            ScStar(x,-5-R((25+10*(f/16))*Sin(12*u)),i==0?6:Math.Max(1,4-i),Spectrum[(i+f/4)%7]);
                        }
                    }
                    else for(int s=-1;s<=1;s+=2) {ScStar(s*Tw(48,63,0,18),-25-R(17*Sin((f-48)*12)),5,Gold);Ripple(0,-23,f-48,Amber);}
                    break;
                case "jam1":
                    for(int j=0;j<2;j++)
                        Act(j,j==0?-v:v,0,f<10?Walk:f<21?Trick:f<32?Stretch:f<43?Skill:f<51?Shock:f<58?Land:Wave,j==0?1:-1);
                    if(f<46)
                    {
                        int w=Tw(1,15,2,18);
                        for(int j=-2;j<=2;j++)Arc(0,-3,w+j,33+j,0,360,j==0?White:j<0?Blue:Gold);
                        for(int y=-30;y<=25;y++)for(int x=-w+2;x<w-1;x++)
                            if(x*x*1225+y*y*w*w<(w-2)*(w-2)*950)Dot(x,y-3,(x+y+f)%12<3?Ice:Blue);
                    }
                    else for(int j=0;j<14;j++)Blossom(R((f-45)*5*Cos(j*42)),(f-45)*2+R(25*Sin(j*42)));
                    break;
                case "jam2":
                    for(int j=0;j<2;j++)
                    {
                        int s=2*j-1,a=Tw(3,52,0,360),x=s*R(v*Cos(a)),y=s*R(29*Sin(a));
                        Act(j,x,y,f<5?Launch:f<51?Cruise:f<56?Land:Rest,-s*(a>180?-1:1));
                        NCloud(x,y+24,8,Ice,Blue);
                    }
                    int u0=R(72*Cos(7*f)),v0=R(11*Sin(f*14))-42;
                    for(int j=0;j<9;j++)Star(u0-j*3,v0+j*2+R(3*Sin(f*19+j*33)),1,Spectrum[j%7]);
                    Facet(u0,v0,10,Rose);
                    break;
                case "jam3":
                    Act(0,-v,0,f<16?Treasure:f<45?Look:Wave);
                    Act(1,v,0,f<16?Look:f<38?Treasure:f<48?Shock:Hum,-1);
                    int bx=Tw(0,19,-16,36)-Tw(21,35,0,36);
                    NBox(bx-10,1,21,18,Ruby);NBox(bx-9,2,18,14,Rose);NBox(bx-1,1,3,18,Gold);
                    int lift=Tw(35,44,0,36)-Tw(55,63,0,35);
                    NBox(bx-12,-2-lift,25,5,Red);NightHeart(bx,-5-lift,5,Gold);
                    if(f>37)for(int s=-1;s<=1;s+=2)Bunny(s*Tw(37,60,1,19),Tw(37,48,4,-23)+Tw(48,60,0,34));
                    Ripple(0,0,f-38,Pink);
                    break;
                case "jam4":
                    for(int s=-1;s<=1;s+=2)
                    {
                        Act(s<0?0:1,s*v,10,f<15?Treasure:f<35?Flourish:f<44?Shock:f<54?Look:Wave,-s);
                        int h=Tw(10,31,4,-39),x=s*Tw(12,31,20,0);
                        if(f<32){Flame(x,h);Line(x,h+3,x+s*3,h+9,s<0?Ice:Cream);}
                        else for(int j=0;j<18;j++)
                        {
                            int t=(f-31),angle=j*20+5*s+t;
                            int q=R(Math.Min(1,t/16.0)*(j%2==0?50:78)*Cos(angle));
                            int r=-39+R(Math.Min(1,t/16.0)*(j%2==0?21:34)*Sin(angle))+t*t/17;
                            Star(q+s*6,r,Math.Max(0,4-t/8),s<0?Cyan:Rose);
                        }
                    }
                    break;
                default:
                    int d=Tw(8,22,45,20)+Tw(50,63,0,7);
                    Act(0,-d,0,f<10?Shock:f<24?Walk:f<45?Rain:Wave,1);
                    Act(1,d,0,f<10?Shiver:f<24?Walk:f<45?Rain:Hum,-1);
                    if (f<49)
                    {
                        int r=Tw(8,17,2,46);
                        for(int i=-r;i<=r;i++)
                        {
                            int y=-43+17*i*i/(r*r);
                            Line(i,y,i,-25,i%10==0?Cream:i<0?Rose:Red);
                        }
                        Line(0,-25,0,4,Gold);
                        for(int j=0;j<44;j++)
                        {
                            int x=j*37%213-107,y=(j*19+f*6)%102-59;
                            if(Math.Abs(x)>r||y< -49)Line(x,y,x-2,y+4,Cyan);
                        }
                    }
                    else for(int j=-5;j<=5;j++){Line(j*14,28,j*14,36,Mint);Blossom(j*14,27);}
                    break;
            }
        }
    }
}
