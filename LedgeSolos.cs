static class SoloLedges
{
    public static readonly LedgeAct[] All=[
        new("flutter",12,"猫和花间客","橙沿着窗框追一只青蝶。钻到窗下，扑了个空。等她探头回来，蝴蝶早就停在了帽檐上。",78),
        new("prism",10,"七色小夜班","芙兰把七颗水晶挂在窗沿下，轻轻一拍手，七只彩色蝙蝠应声出发，最后一只却偷偷飞了回来。",78),
        new("icicle",11,"屋檐上的八音盒","蕾蒂让长短不一的冰凌从窗沿垂下来。指尖弹过一遍，最后一个音化成了水滴。",76),
        new("bloom",32,"开在楼下的太阳","幽香往窗缝里浇了点水。藤蔓沿着窗沿往下爬，三朵向日葵仰起脸来，跟她一起晒太阳。",82),
        new("phoenix",30,"一颗火星的归程","妹红把线香花火探出窗外。掉下去的火星在半空舒展开双翼，绕了一圈又落回她的手上。",80),
        new("well",46,"窗沿深处有光","琪斯美在窗框上搭起辘轳，摇着桶下去探险。升回来时，桶边多了一朵发光的小蘑菇。",86),
        new("anchor",57,"打捞星光","村纱顺着窗沿放下铁锚。链子绷紧，挂上来的小箱子里装满了沉到水底的星星。",80),
        new("tide",73,"金鱼教室","若鹭姬把窗沿当作跳台，跃进下方的一泓水里。跟着她练习的小金鱼，第二次竟跳得比她还高。",82),
        new("esp",81,"失重的书架","堇子的书从窗沿滑了下去。她伸手一指，三本书一齐悬停，按大小自己排队回到了架上。",76)
    ];

    // Integer stops are in local two-pixel units. A repeat is an actual
    // hold, and a short segment can carry a sudden dart or a double take.
    public static Point Path(int beat,params ReadOnlySpan<(int At,int X,int Y)> stops)
    {
        var a=stops[0];
        foreach(var b in stops[1..])
        {
            if(beat<b.At)
            {
                int n=Math.Max(0,beat-a.At),d=b.At-a.At;
                return new(a.X+(b.X-a.X)*n/d,a.Y+(b.Y-a.Y)*n/d);
            }
            a=b;
        }
        return new(a.X,a.Y);
    }
}

sealed partial record LedgeRoute
{
    Cue SoloCue(int t)
    {
        Cue Play(Pose pose,int start,int face=1,Point offset=default,int cel=-1)
            =>new(A.X+2*offset.X,A.Edge.Y+2*offset.Y,face,pose,t-start,cel);
        switch(Act.Key)
        {
            case "flutter":
            {
                var cat=SoloLedges.Path(t,(10,0,0),(16,10,0),(21,10,0),(24,19,-6),(26,21,-6),
                    (32,22,44),(35,22,46),(43,-18,46),(46,-20,46),(53,-12,-6),(55,-11,-6),(58,-9,0),(64,0,0));
                return t switch{
                    <10=>Play(Pose.Look,4), <16=>Play(Pose.Walk,10,1,cat),
                    <21=>Play(Pose.Think,16,1,cat), <27=>Play(Pose.Launch,21,1,cat),
                    <33=>Play(Pose.Fall,27,-1,cat), <45=>Play(Pose.Cruise,33,-1,cat),
                    <48=>Play(Pose.Shock,45,1,cat), <58=>Play(Pose.Toss,48,1,cat),
                    <64=>Play(Pose.Walk,58,1,cat), <70=>Play(Pose.Look,64),_=>Play(Pose.Hum,70)
                };
            }
            case "prism":
                return t switch{
                    <17=>Play(Pose.Treasure,4), <27=>Play(Pose.Look,17), <39=>Play(Pose.Special,27),
                    <54=>Play(Pose.Hum,39), <63=>Play(Pose.Shock,54), _=>Play(Pose.Wave,63)
                };
            case "icicle":
                return t switch{
                    <18=>Play(Pose.Snow,4), <26=>Play(Pose.Sit,18),
                    <54=>Play(Pose.Sit,26,t<40?-1:1,cel:t%4==1?6:4),
                    <63=>Play(Pose.Hum,54), <68=>Play(Pose.Look,63), _=>Play(Pose.Stand,68)
                };
            case "bloom":
                return t switch{
                    <25=>Play(Pose.Idle,4), <39=>Play(Pose.Look,25),
                    <52=>Play(Pose.Wave,39,-1), <70=>Play(Pose.Sun,52), _=>Play(Pose.Hum,70)
                };
            case "phoenix":
                return t switch{
                    <19=>Play(Pose.Special,4), <30=>Play(Pose.Look,19), <39=>Play(Pose.Skill,30),
                    <56=>Play(Pose.Wave,39,-1), <66=>Play(Pose.Wave,56), _=>Play(Pose.Treasure,66)
                };
            case "well":
            {
                var bucket=SoloLedges.Path(t,(14,0,0),(19,0,16),(21,0,16),(28,0,44),(32,0,45),
                    (36,0,49),(50,0,49),(56,0,35),(59,0,35),(68,0,0));
                return t switch{
                    <14=>Play(Pose.Wave,4), <29=>Play(Pose.Idle,14,1,bucket),
                    <40=>Play(Pose.Look,29,1,bucket), <48=>Play(Pose.Shock,40,1,bucket),
                    <68=>Play(Pose.Hum,48,1,bucket), _=>Play(Pose.Wave,68)
                };
            }
            case "anchor":
                return t switch{
                    <12=>Play(Pose.Skill,4), <25=>Play(Pose.Wave,12), <37=>Play(Pose.Look,25),
                    <48=>Play(Pose.Trick,37), <57=>Play(Pose.Shock,48), <70=>Play(Pose.Hum,57),
                    _=>Play(Pose.Treasure,70)
                };
            case "tide":
            {
                var leap=SoloLedges.Path(t,(9,0,0),(13,-10,-6),(15,-14,-6),(22,-23,49),(25,-23,49),
                    (31,-6,23),(34,3,19),(36,9,19),(42,23,49),(46,23,49),(52,4,23),(56,-8,19),
                    (62,-22,49),(64,-22,49),(71,-5,-4),(73,-3,-4),(76,0,0));
                return t switch{
                    <9=>Play(Pose.Look,4,-1), <17=>Play(Pose.Launch,9,-1,leap),
                    <23=>Play(Pose.Approach,17,-1,leap), <36=>Play(Pose.Cruise,23,1,leap),
                    <43=>Play(Pose.Hum,36,1,leap), <57=>Play(Pose.Cruise,43,-1,leap),
                    <63=>Play(Pose.Shock,57,-1,leap), <76=>Play(Pose.Toss,63,1,leap), _=>Play(Pose.Wave,76)
                };
            }
            case "esp":
                return t switch{
                    <13=>Play(Pose.Idle,4), <19=>Play(Pose.Shock,13), <30=>Play(Pose.Skill,19),
                    <43=>Play(Pose.Flourish,30), <57=>Play(Pose.Wave,43), _=>Play(Pose.Hum,57)
                };
            default:throw new InvalidDataException(Act.Key);
        }
    }
}

static partial class LedgeArt
{
    sealed partial class Pixels
    {
        // The model rail shares the foreground window with the props.
        // Open a little gate while someone passes through its plane.
        void PartedRail()
        {
            Rail(0,0);
            var actor=route.At(t);
            int h=(actor.Y-route.A.Edge.Y)/2;
            if(h<=0 || h>=46)return;
            int x=(actor.X-route.A.X)/2;
            int half=Math.Min(16,Math.Min(h+3,48-h)*2);
            for(int i=x-half;i<=x+half;i++)
                for(int j=0;j<12;j++)
                {
                    int px=2*(tx+i),py=2*ty+j;
                    b.SetPixel(px,py,Color.Transparent);
                    b.SetPixel(px+1,py,Color.Transparent);
                }
            foreach(int side in new[]{-1,1})
            {
                int end=x+side*(half+1);
                if(Math.Abs(end)<32)Box(end,1,1,4,Lilac);
            }
        }

        void DrawSolo()
        {
            if(t<4 || t>=route.Act.Length-4)return;
            switch(route.Act.Key)
            {
                case "flutter":Flutter();break;
                case "prism":Prism();break;
                case "icicle":Icicle();break;
                case "bloom":Bloom();break;
                case "phoenix":Phoenix();break;
                case "well":Well();break;
                case "anchor":Anchor();break;
                case "tide":Tide();break;
                case "esp":Esp();break;
            }
        }

        void Flutter()
        {
            Point Butterfly(int k)=>SoloLedges.Path(k,(4,23,-39),(9,18,-22),(12,23,-16),(19,32,-23),
                (23,36,-10),(27,37,14),(29,26,36),(33,3,37),(37,-14,28),(42,-36,19),(45,-38,8),
                (50,-35,-14),(54,-35,-29),(60,-22,-45),(64,-6,-43),(68,5,-41),(72,5,-41),(74,15,-45));
            for(int i=2;i<=7 && t>i+4;i+=2)
            {
                var dust=Butterfly(t-i);
                Dot(dust.X-i/2,dust.Y+i, i==4?White:Sky);
            }
            var p=Butterfly(t);
            int x=p.X,y=p.Y,span=(t%4) switch {0=>2,2=>5,_=>4};
            foreach(int s in new[]{-1,1})
            {
                for(int w=1;w<=span;w++)
                {
                    int xx=x+s*w,u=y-w/2-2;
                    Line(xx,u,xx,y+1,Ink);
                    Line(xx,u+1,xx,y,w==span?Blue:Mint);
                    if(w<span)Line(xx,y+2,xx,y+2+w/3,Blue);
                }
                Dot(x+s*(span-1),y-2,White);Dot(x+s,y-3,Ink);
                Dot(x+2*s,y-4,Gold);
            }
            Box(x,y-2,1,6,Ink);Dot(x,y,Gold);
            if(t is 20 or 21 or 46 or 47)Glint(x>0?21:-29,y-3,Gold);
        }

        void Prism()
        {
            ReadOnlySpan<int> colors=[Red,Peach,Gold,Mint,Sky,Blue,Lilac];
            for(int i=0;i<7;i++)
            {
                int x=(i-3)*9, length=18-Math.Abs(i-3)*4;
                int age=t-6-2*i,burst=t-30-3*i;
                if(age<0)continue;
                if(burst<0)
                {
                    int y=Math.Min(length,age*3);
                    Line(x,0,x,y,Slate);Dot(x,0,Gold);Dot(x,y,White);
                    for(int j=-4;j<=4;j++)
                    {
                        int r=3-Math.Abs(j)*3/4;
                        Line(x-r,y+6+j,x+r,y+6+j,Ink);
                        if(r>0)
                        {
                            Line(x-r+1,y+6+j,x+r-1,y+6+j,colors[i]);
                            Dot(x,y+6+j,j<0?White:colors[i]);
                        }
                    }
                    if((t+i*2)%13<3)Glint(x+3,y+3,White);
                    continue;
                }
                if(burst<6)Glint(x,length+6-burst,colors[i]);
                if(i!=6 && burst>13)continue;
                int y0=length+6;
                var p=i==6?
                    SoloLedges.Path(burst,(0,x,y0),(6,35,31),(11,38,23),(15,32,-8),(18,19,-21),(23,17,-21),(26,30,-35)):
                    new Point(x+(i%2==0?1:-1)*burst/2,y0+burst*2+(burst>9?burst-9:0));
                int v=p.Y,u=p.X,wing=burst%4==0?0:burst%4==2?3:-3;
                for(int s=-1;s<=1;s+=2)
                {
                    for(int j=1;j<=6;j++)
                    {
                        int a=u+j*s,b=v+wing*j/6;
                        int d=j==6?0:j%2==0?3:2;
                        Line(a,b-1,a,b+d,Black);
                        Line(a,b,a,b+d/2,colors[i]);
                    }
                    Dot(u+s,v-3,Black);
                }
                Box(u-1,v-2,3,6,Black);
                Dot(u-1,v,colors[i]);Dot(u+1,v,White);
            }
        }

        void Icicle()
        {
            for(int i=0;i<8;i++)
            {
                int x=-28+i*8;
                int age=t-6-i, note=t-25-i*4;
                if(age<0)continue;
                int len=31-i*3;
                int n=Math.Clamp(Math.Min(age*4,len-Math.Max(0,t-57)*3),0,len);
                if(n>0)
                {
                    int swing=note is 0 or 2?1:note==1?-1:0;
                    Box(x-3,0,7,2,Sky);Line(x-2,0,x+2,0,White);
                    for(int j=1;j<=n;j++)
                    {
                        int u=x+swing*j/n,w=(n-j)*3/n;
                        Line(u-w,j,u+w,j,Blue);
                        Line(u-w,j,u,j,note is >=0 and <3?White:Sky);
                        if(w>0 && j%7<4)Dot(u+1,j,White);
                    }
                }
                if(note is >=0 and <11)
                {
                    int u=x+(note%6-3)/2,y=len+7+note;
                    int main=i%2==0?Lilac:Gold;
                    Box(u-2,y,4,3,Ink);Box(u-2,y,3,2,main);
                    Line(u+1,y-5,u+1,y,main);
                    Line(u+1,y-5,u+4,y-4,main);
                    Dot(u-1,y,White);Dot(u+4,y-3,White);
                    if(note<4)Glint(x+3,len-2,White);
                }
                if(t is >=58 and <71)
                {
                    int y=len+4+(t-58)*4;
                    if(y<55){Box(x-1,y,3,3,Sky);Dot(x,y-1,White);Dot(x-1,y,White);}
                }
            }
        }

        void Bloom()
        {
            if(t is >=8 and <31)
            {
                int u=17,v=-16+(t<13?13-t:0);
                Box(u-6,v,7,6,Jade);Box(u-5,v+1,4,4,Mint);
                Box(u-3,v-2,8,9,Jade);Box(u-2,v-1,6,6,Mint);
                Line(u-3,v-2,u+4,v-2,Gold);Dot(u-1,v,White);
                Line(u+3,v,u+10,v+3,Jade);Line(u+4,v,u+10,v+2,Mint);
                Box(u+9,v+1,3,4,Gold);
                for(int i=0;i<3;i++)
                {
                    int drop=(t+3*i)%9;
                    Box(u+11-i+(drop/3),v+5+drop*3,1,2,Sky);
                }
            }
            int end=Math.Clamp(Math.Min(t-15,78-t)*4,0,58);
            for(int i=0;i<end;i++)
            {
                int x=27-i,y=2+i/3+i*(58-i)/90;
                Box(x,y,2,2,Jade);Dot(x,y,Mint);
                if(i%8==5)
                {
                    Line(x,y,x-4,y-4,Jade);Box(x-4,y-4,3,3,0x89d449);Dot(x-4,y-4,Mint);
                }
            }
            for(int i=0;i<3;i++)
            {
                int u=22-23*i,d=5+23*i;
                int v=2+d/3+d*(58-d)/90;
                int grow=Math.Clamp(Math.Min(t-23-6*i,70-t+i*2),0,12);
                if(grow<=0)continue;
                int sway=(t/4+i)%4-2,x=u+sway,y=v+grow+4;
                Line(u,v,x,y,Jade);Line(u+1,v,x+1,y,Mint);
                for(int s=-1;s<=1;s+=2)
                {
                    Line(x,y,x+9*s,y-5,Jade);Box(x+s*8-1,y-6,3,3,0x83c240);
                    Dot(x+9*s,y-6,Mint);
                }
                int r=1+grow/2;
                for(int a=-r;a<=r;a++)for(int b=-r;b<=r;b++)
                {
                    int square=a*a+b*b;
                    if(square>r*r || (Math.Abs(a)+Math.Abs(b))%3==0 && square>(r-1)*(r-1))continue;
                    Dot(x+a,y+b,square<=r*r/4?(b<0?Wood:0x763143):b<0?0xffeb62:Gold);
                }
                if(grow>8)
                {
                    Dot(x-1,y-1,Honey);Dot(x+1,y,Honey);
                    if((t+i*2)%13<3)Glint(x+5,y-6,Gold);
                }
            }
        }

        void Phoenix()
        {
            Point Fire(int k)=>SoloLedges.Path(k,(4,14,-19),(12,24,-11),(21,24,-11),
                (29,24,30),(34,20,31),(40,-6,22),(46,-27,31),(51,-30,34),(58,18,32),
                (62,31,19),(65,30,1),(69,17,-16),(74,15,-16));
            int u=Fire(t).X,v=Fire(t).Y;
            if(t<=21)Line(8,-16,u,v,Honey);
            for(int i=1;i<11 && i<t-4;i++)
            {
                var p=Fire(t-i);
                int d=i*(t%2==0?1:-1);
                Dot(p.X+d/3,p.Y+i,Peach);
                if(i%3==1)Dot(p.X-d/2,p.Y+i+1,Gold);
                if(t is >=28 and <70 && i<7)
                    for(int j=-1;j<=1;j++)
                        Box(p.X-1,p.Y+i+j*i/2,3,2,j==0?Gold:Red);
            }
            if(t is >=30 and <66)
            {
                int wing=Math.Min(14,Math.Min(t-29,66-t)*3);
                int angle=(t%8) switch {0 or 7=>-11,1 or 6=>-7,2 or 5=>0,_=>4};
                for(int s=-1;s<=1;s+=2)
                {
                    for(int i=1;i<=wing;i++)
                    {
                        int y=v-2+i*angle/14,x=u+i*s;
                        int len=2+(wing-i)/3+i%3;
                        Line(x,y,x,y+len,Red);
                        Line(x,y,x,y+len/2,Peach);
                        Dot(x,y,Gold);
                    }
                    Glint(u+(wing+1)*s,v+angle-2,Gold);
                }
                Box(u-2,v-4,5,9,Red);Box(u-1,v-4,3,8,Gold);
                Box(u-1,v-6,3,5,Peach);Dot(u-1,v-6,White);Dot(u+1,v-6,White);
            }
            else
            {
                for(int i=-2;i<=2;i++)Dot(u+i*2,v+(i*i+t)%7-3,Peach);
                Glint(u,v,t%2==0?Gold:White);
            }
        }

        void Well()
        {
            int y=(route.At(t).Y-route.A.Edge.Y)/2;
            if(t<74)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    int x=17*s,h=y>6?y-5:0;
                    Line(x,0,x,h,Wood);Line(x+1,0,x+1,h,Gold);
                    for(int j=y%5;j<h;j+=5)Dot(x,j,Honey);
                    Line(x,h,10*s,h-1,Honey);
                    Box(x-4,-3,9,7,Ink);Box(x-3,-4,7,9,Ink);
                    Box(x-3,-2,7,5,Wood);Box(x-2,-3,5,7,Honey);
                    Box(x-1,-1,3,3,Ink);Dot(x,0,Gold);
                    int phase=y/3%4;
                    Dot(x+(phase==0?-2:phase==2?2:0),phase==1?-2:phase==3?2:0,White);
                }
            }
            if(t is >=24 and <64)
            {
                for(int i=0;i<6;i++)
                {
                    int x=(i%2==0?1:-1)*(20+(i/2)*7),u=y/2+i*4;
                    Glint(x,u, i%2==0?Mint:Lilac);
                }
            }
            if(t>=35)
            {
                int x=13+Math.Clamp(45-t,0,10),u=t<44?43:y-7;
                Box(x-1,u-5,3,6,White);Box(x-4,u-6,9,3,Purple);
                Box(x-3,u-8,7,4,Lilac);Box(x-1,u-9,3,4,Lilac);
                Dot(x-2,u-7,White);Dot(x+1,u-6,White);
                if(t%7<3)Glint(x+4,u-10,Sky);
            }
        }

        void Anchor()
        {
            if(t>=75)return;
            int x=23,y=SoloLedges.Path(t,(4,0,-10),(10,0,-10),(22,0,25),(34,0,25),
                (45,0,8),(48,0,10),(55,0,6),(69,0,6),(74,0,24)).Y;
            if(t<38)
            {
                int w=(t%6)+2;
                for(int s=-1;s<=1;s+=2)
                {
                    Line(x+7*s,28,x+(7+w)*s,28,Sky);
                    Line(x+10*s,31,x+(10+w)*s,31,Blue);
                    Dot(x+7*s,25,White);
                }
            }
            for(int i=-14;i<y;i+=4)
            {
                Box(x-1,i,3,4,Slate);Box(x,i,1,3,White);Dot(x,i+3,Ink);
            }
            Line(10,-16,x,-15,Slate);Line(10,-15,x,-14,White);
            Box(x-1,y-2,3,11,Ink);Line(x,y-2,x,y+8,Sky);
            Box(x-5,y+1,11,2,Slate);Line(x-4,y+1,x+4,y+1,White);
            for(int s=-1;s<=1;s+=2)
            {
                Line(x,y+8,x+s*6,y+5,Slate);Line(x,y+7,x+s*6,y+4,White);
                Box(x+s*6-1,y+3,3,3,Blue);Dot(x+s*6,y+3,White);
            }
            if(t<28)return;
            int top=y+9+Math.Max(0,34-t)*2;
            Box(x-9,top,19,10,Ink);Box(x-8,top+1,17,8,Wood);
            Box(x-8,top+2,17,2,Honey);
            foreach(int s in new[]{-1,1})Box(x+s*6,top+1,2,8,Gold);
            Box(x-1,top+2,3,4,Gold);Dot(x,top+3,Ink);
            int lid=top-3-Math.Clamp(t-49,0,4);
            Box(x-9,lid,19,5,Ink);Box(x-8,lid+1,17,3,lid<top-3?Ruby:Wood);
            Line(x-7,lid+3,x+7,lid+3,Gold);
            for(int i=0;i<5;i++)
            {
                int u=t-50-i*3;
                if(u<0 || u>=11)continue;
                int px=x+(i%2==0?1:-1)*(4+u),py=top-4-u*3+u*u/10;
                Glint(px,py,Gold);Dot(px+2,py-2,White);
            }
        }

        void Tide()
        {
            int radius=Math.Clamp(Math.Min(t-4,77-t)*5,0,40);
            for(int i=-radius;i<=radius;i++)
            {
                int u=47+(i+42+t*2)%9/4;
                Dot(i,u,(i+t)%3==0?White:Sky);
                if(i%9<4)Dot(i,u+2,Blue);
            }
            foreach(var (when,x) in new[]{(22,-23),(42,23),(62,-22)})
            {
                int age=t-when;
                if(age is <0 or >9)continue;
                for(int s=-1;s<=1;s+=2)
                {
                    int u=x+s*(age+3),v=47-age*4+age*age/2;
                    Box(u,v,2,2,Sky);Dot(u,v-1,White);Dot(u+2*s,v+2,Blue);
                    Line(u,51,u+5*s,51,Sky);
                }
            }
            if(t<17 || t>72)return;
            var p=SoloLedges.Path(t,(17,-35,46),(27,-33,41),(32,-23,31),(36,-18,30),(46,5,45),
                (49,33,46),(53,32,4),(56,27,-12),(60,16,-7),(67,-3,43),(73,28,48));
            int face=t<48||t>67?1:-1,xp=p.X,yp=p.Y;
            for(int i=-5;i<=5;i++)
            {
                int w=3-i*i/8;
                Line(xp+i,yp-w,xp+i,yp+w,Red);
                Line(xp+i,yp-w+1,xp+i,yp,Gold);
                if(w>1)Dot(xp+i,yp+w-1,White);
            }
            Box(xp+3*face-1,yp-1,2,2,White);Dot(xp+3*face,yp,Black);
            for(int i=0;i<4;i++)
            {
                int x=xp-face*(5+i);
                Line(x,yp-i,x,yp+i,Peach);Dot(x,yp-i,Gold);
            }
            if(t is >=54 and <62)Glint(xp+7,yp-5,White);
        }

        void Esp()
        {
            for(int i=0;i<3;i++)
            {
                int u=24,v=-3-i*6,first=(i+1)%3;
                int trigger=t-12-first*2,stop=i switch{0=>36,1=>14,_=>31};
                int left=i switch{0=>-24,1=>0,_=>23};
                var pos=SoloLedges.Path(t,(12+first*2,u,-3-first*6),(22+i,left,stop),
                    (40+i*3,left,stop),(48+i*4,u,v));
                int x=pos.X,y=pos.Y;
                bool caught=t>=22+i && t<=43+i*4;
                if(caught)
                {
                    y+=(t/3+i)%3-1;
                    int w=12+(t+i)%3;
                    Line(x-w,y+6,x+w,y+6,Purple);Line(x-w+3,y+7,x+w-3,y+7,Lilac);
                    Glint(x-w,y-2,Lilac);Glint(x+w,y+4,Sky);
                }
                int color=i==0?Red:i==1?Jade:Purple;
                int half=9-i*2;
                for(int j=-half;j<=half;j++)
                {
                    int a=x+j,b=y+(trigger is >=1 and <=7?(i==0?-1:1)*j/2:0);
                    Line(a,b-3,a,b+2,Ink);Line(a,b-2,a,b+1,color);
                    if(j>=-half+3 && j<half)Line(a,b-1,a,b,White);
                    if(j==-half+2)Line(a,b-2,a,b+1,Gold);
                }
                if(t>=49+i*4 && t<54+i*4)Glint(x+half+1,y-3,Lilac);
            }
        }
    }
}
