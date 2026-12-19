// TH07 solo scenes, in 2 px cells. A dash in the body track lets the actor
// leave her normal mark. Her moving silhouette is painted on the stage instead.
static partial class StageArt
{
    internal static string GrandSpringBody(int id, Pose p) => (id,p) switch
    {
        (11,Pose.Special) or (12,Pose.Special or Pose.Trick or Pose.Flourish) or
        (13,Pose.Flourish) or (14,Pose.Trick) or (17,Pose.Treasure) or
        (18,Pose.Flourish) or (19,Pose.Treasure) => "00------------10",
        (12,Pose.Treasure) or (21,Pose.Trick) => "000---------2110",
        (15,Pose.Trick) or (16,Pose.Trick) or (17,Pose.Special or Pose.Flourish) => "0011221100112210",
        (18,Pose.Special) => "0000000112222210",
        (18,Pose.Skill) or (19,Pose.Trick or Pose.Skill) => "0000011111222222",
        (20,Pose.Treasure) => "0011221100112211",
        _ => "0001111222222110"
    };

    sealed partial class Ink
    {
        // Slow anticipation and a slightly quicker exit.
        int S7Rise => Math.Min(Math.Min(f+1,16-f),5);
        void S7Bar(int left,int top,int right,int bottom,int c)
        {
            for(int y=top;y<=bottom;y++) Line(left,y,right,y,c);
        }
        void S7Bubble(int x,int y,int r)
        {
            Arc(x,y,r,r,0,360,Ice);
            Arc(x,y,r-1,r-1,35,142,Lilac);
            Arc(x,y,r-2,r-2,194,247,White);
            Star(x+r*2/3,y-r*2/3,1,Pink);
        }
        void S7Sleep(int x,int y)
        {
            for(int j=0;j<3;j++)
            {
                int h=(f*2+7*j)%22,k=x+h/2,v=y-h;
                int d=h<8?3:5;
                Line(k,v,k+d,v,Ice); Line(k+d,v,k,v+d,Ice); Line(k,v+d,k+d,v+d,Ice);
            }
        }
        void S7Surprise(int x,int y,int c)
        {
            Stamp(x-2,y-6,".ddd.","dwwwd","dwiwd","dwiwd",".did.",".did.","..d..",".....",".ddd.",".dwd.",".ddd.");
            Line(x,y-5,x,y-2,c); Dot(x,y+3,c);
            Line(x+4,y-4,x+8,y-7,c); Line(x-4,y-4,x-8,y-7,c);
        }
        void S7Butterfly(int x,int y,int c,int phase)
        {
            int span=phase%3==0?3:7;
            for(int s=-1;s<=1;s+=2)
            {
                for(int u=1;u<=span;u++)
                {
                    int v=R(5.0*u/span);
                    Line(x+s*u,y-v-1,x+s*u,y-v/2,c);
                    Line(x+s*u,y+v-1,x+s*u,y+v/2,c);
                    if (u>2) Dot(x+s*u,y-v,White);
                    if(u>=span-1) Dot(x+s*u,y+v-1,Plum);
                }
                Line(x,y-1,x+s*2,y-4,Cream);
            }
            Line(x,y-2,x,y+3,Velvet); Dot(x,y-2,White);
        }
        void S7Cloud(int x,int y, int c)
        {
            Disk(x-6,y,4,c); Disk(x,y-2,6,c); Disk(x+7,y,4,c);
            Line(x-6,y+4,x+7,y+4,c);
            Arc(x,y-2,5,5,195,292,White);
            Arc(x+7,y,4,4,0,90,Lilac);
        }
        void S7Spray(int x,int y,int age,int c)
        {
            for(int i=0;i<10;i++)
            {
                int a=i*36+17,d=age*(i%3+2);
                int u=x+R(d*Cos(a)),v=y+R(d*Sin(a))+age*age/3;
                if(Math.Abs(u)<=70 && Math.Abs(v)<=50) Star(u,v,age>=5 ? 0 : 1+i%2,c);
            }
        }
        public void GrandSpring(int id,Pose p)
        {
            switch(id)
            {
                case 11: S7Letty(p); break;
                case 12: S7Chen(p); break;
                case 13: S7Alice(p); break;
                case 14: S7Lily(p); break;
                case 15: S7Lunasa(p); break;
                case 16: S7Merlin(p); break;
                case 17: S7Lyrica(p); break;
                case 18: S7Youmu(p); break;
                case 19: S7Yuyuko(p); break;
                case 20: S7Ran(p); break;
                case 21: S7Yukari(p); break;
            }
        }

        void S7Snowman(int x,int ground,int r,bool asleep)
        {
            int y=ground-r,head=y-r-r/2;
            Line(x-r-5,y-7,x+r+5,y-2,Amber);
            Disk(x,y,r,Blue); Disk(x,y-1,r-1,Ice); Disk(x-1,y-2,r-2,White);
            Disk(x,head,r-1,Blue); Disk(x,head-1,r-2,White);
            S7Bar(x-r+1,y-r,x+r-1,y-r+2,Red);
            S7Bar(x+2,y-r+2,x+4,y-1,Rose);
            Line(x-r+1,head-r+1,x+r-1,head-r+1,Navy);
            S7Bar(x-r/2,head-r-3,x+r/2,head-r,Night);
            for(int s=-1;s<=1;s+=2) Line(x+s*2,head-2,x+s*(asleep?3:2),head-1,Navy);
            Line(x,head,x+4,head+1,Amber); Dot(x,y+1,Navy); Dot(x,y+4,Navy);
        }
        void S7Letty(Pose p)
        {
            int k=S7Rise;
            switch(p)
            {
                case Pose.Special:
                    // A waltz on a turning lake. The sneeze flings its crown of ice outwards.
                    int r=14+9*k;
                    Arc(0,18,r,9,0,360,Cyan); Arc(0,18,r-4,6,20+f*27,230+f*27,Ice);
                    for(int j=0;j<8;j++)
                    {
                        int a=j*45+f*24,x=R((r-4)*Cos(a)),y=17+R(6*Sin(a));
                        int h=k*(2+j%3);
                        if(Math.Abs(x)>15) Gem(x,y-h,h,Blue);
                    }
                    if(f is >=2 and <=13)
                    {
                        int x=R(14*Sin((f-2)*30)), y=R(-10*Sin((f-2)*15));
                        Figure(11,f>=11 ? Pose.Shock : Pose.Special,f%3,x,y,f is 5 or 6 or 9 or 10);
                    }
                    for(int j=0;j<8;j++)
                    {
                        int a=f*28+j*45, rx=f>=11 ? 50+4*(f-11) : r-2;
                        int x=R(rx*Cos(a)), y=R((26+k*3)*Sin(a))-3;
                        Arc(0,-3,rx,26+k*3,a-24,a,Cyan);
                        Snowflake(x,y,2+(j+f)%5);
                    }
                    if(f is >=10 and <=13) S7Cloud(15+11*(f-10),-12,Ice);
                    break;
                case Pose.Trick:
                    int w=4*k,x0=40;
                    S7Bar(x0-w,-29,x0+w,16,Navy);
                    S7Bar(x0-w+1,-28,x0+w-1,15,Blue);
                    S7Bar(x0-w+3,-26,x0+w-3,13,0x729ed4);
                    Line(x0-w,-6,x0+w,-6,Ice); Line(x0,-28,x0,15,Ice);
                    for(int j=0;j<2;j++)
                    {
                        int age=f-6*j;
                        if(age is >=0 and <6) S7Cloud(17+age*5,-4-age,Ice);
                    }
                    if(f>=3)
                        for(int j=0;j<6;j++)
                        {
                            int u=x0+(j%2==0?-10:10),v=-20+j/2*12;
                            if(f>=11) v+=(f-10)*(f-10);
                            Snowflake(u,v,Math.Min(7,Math.Max(1,f-2-j/2)));
                        }
                    break;
                case Pose.Treasure:
                    int drop= f<5 ? -40+7*f : -5;
                    if(f<5)
                    {
                        Gem(34,drop,5,Cyan); Arc(34,drop+2,3,3,15,171,White);
                        Star(14+f*4,-2,2,Ice);
                    }
                    else if(f<=10)
                    {
                        int s=Math.Min(22,6*(f-4));
                        Arc(34,-5,s+2,s+2,0,360,Cyan,5);
                        Snowflake(34,-5,s);
                        for(int i=0;i<6;i++) Gem(34+R(s*Cos(60*i)), -5+R(s*Sin(60*i)),4,Blue);
                        for(int i=0;i<3;i++) Star(34+R((s+5)*Cos(120*i+f*14)),-5+R((s+5)*Sin(120*i+f*14)),2,White);
                        Star(34,-5,6,White);
                    }
                    else
                    {
                        S7Spray(34,-5,f-10,Ice);
                        for(int j=0;j<12;j++) Gem(34+R((22+f-10)*Cos(j*30)), -3+R(22*Sin(j*30))+(f-10)*3,2,Cyan);
                    }
                    break;
                case Pose.Skill:
                    Arc(0,21,12+k*7,4,0,360,Ice);
                    if(f<10) S7Snowman(32,-9+f,Math.Max(5,9-f/2),true);
                    else
                    {
                        Arc(32,2,14,3,0,360,Cyan);
                        Line(24,1,41,1,Ice); S7Bar(30,-2,36,0,Navy); Dot(40,0,Amber);
                        for(int i=0;i<3;i++) Blossom(20+i*12,18-R((f-9)*2.2)+i%2*4);
                    }
                    S7Sleep(-34,-9);
                    break;
                case Pose.Flourish:
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*42;
                        S7Bubble(x,0,12+2*k);
                        S7Snowman(x,12+R(2*Sin(f*45)),4+k,f>=6);
                        S7Bar(x-13,19,x+13,22,Plum); Line(x-12,20,x+12,20,Lilac);
                        for(int i=0;i<6;i++) Dot(x-10+4*i,(i*17+f*3)%24-14,White);
                        if(f>=6) S7Sleep(x-8,-10);
                    }
                    break;
            }
        } // Letty

        void S7Chen(Pose p)
        {
            bool moving=f is >=2 and <=13;
            int k=S7Rise;
            switch(p)
            {
                case Pose.Special:
                    // A pawprint zigzag crosses three short-lived smoke plumes.
                    ReadOnlySpan<int> path=[0,0,-18,-34,-42,-36,-16,8,28,42,38,24,10,2,0,0];
                    for(int j=0;j<3;j++)
                    {
                        int t=f-j*5,x=j==0?0:j==1?-40:40;
                        if(t<0 || t>5) continue;
                        for(int i=0;i<6;i++) S7Cloud(x+R((6+t*3)*Cos(i*60)),12-t*4+R(7*Sin(i*60)),Silk);
                    }
                    for(int j=Math.Max(0,f-5);j<=f;j++) SpringToken(12,path[j],21+(j%2)*4);
                    if(moving && f is not (2 or 7 or 11)) Figure(12,Pose.Cruise,f%3,path[f],-R(16*Math.Abs(Sin(36*f))),f<5||f>9);
                    break;
                case Pose.Trick:
                    int a=f*f*4;
                    for(int j=0;j<4;j++)
                    {
                        int off=a+90*j;
                        Arc(0,13,31+k*4,12,off-60,off,Gold);
                        SpringToken(12,R((31+k*4)*Cos(off)),13+R(12*Sin(off)));
                    }
                    if(moving) Figure(12,f>=11?Pose.Recover:Pose.Trick,f%3,R(k*3*Cos(a)),R(6*Sin(a)),Sin(a)>0);
                    if(f>=10) for(int i=0;i<3;i++) Star(R(18*Cos(a+120*i)),-28+R(5*Sin(a+120*i)),3,Gold);
                    break;
                case Pose.Treasure:
                    if(f is >=3 and <=11) Figure(12,Pose.Nap,f%3,0,3);
                    int w=13+k*4;
                    for(int y=0;y<=13;y++)
                    {
                        int h=w-y/2;
                        Line(-h,9+y,h,9+y,y is 0 or 13 ? Wine : Amber);
                        for(int i=-h+1;i<h;i++) if((i+y/3*3)%7==0) Dot(i,9+y,Gold);
                    }
                    for(int i=-w;i<=w;i+=5) Disk(i,8,3,i%2==0 ? Rose : Silk);
                    Stamp(-6,9,"rrr......rrr","rRRrr..rrRRr","rRrrrRrrrrRr","rrr.rgrr.rrr","...rRrRr","..rRr.rRr");
                    if(f>=3) S7Sleep(19,-4);
                    break;
                case Pose.Skill:
                    S7Bar(-33,10,35,20,Night);
                    for(int i=0;i<4;i++) Line(-30,12+2*i,32,12+2*i,i%2==0?Cyan:Blue);
                    for(int i=0;i<11;i++)
                    {
                        int t=(7*i+f*3)%54, x=(i%2==0?1:-1)*(21+i*3+R(5*Sin(t*12)));
                        if(t<48) S7Bubble(x,9-t,4+i%5);
                        else Star(x,9-t,2,Ice);
                    }
                    for(int i=0;i<6;i++) Disk(i*11-27,9+R(2*Sin(i*60+50*f)),3,Ice);
                    SpringToken(12,28+R(6*Sin(f*44)),2-f*2);
                    break;
                case Pose.Flourish:
                    int ballX=40+R(13*Cos(f*43)),ballY=-3+R(13*Sin(f*43));
                    Line(66,-43,53,-30,Amber); Line(53,-30,ballX,ballY,Gold);
                    Disk(ballX,ballY,6,Ruby); Disk(ballX,ballY-1,5,Rose);
                    Star(ballX-2,ballY-2,2,White);
                    if(moving)
                    {
                        int u=f<5?-3*(f-2):R(34*Sin(20*(f-5)));
                        int v=f<5?2:-R(17*Sin(40*(f-5)));
                        Figure(12,f<5?Pose.Treasure:f<10?Pose.Cruise:Pose.Recover,f%3,u,Math.Min(2,v),f>10);
                    }
                    if(f>=9) S7Spray(34,12,f-9,Gold);
                    break;
            }
        } // Chen

        void S7Doll(int x,int y,int beat)
        {
            SpringToken(13,x,y);
            for(int s=-1;s<=1;s+=2)
            {
                int v=beat%2==0?1:-1;
                Line(x+s*2,y+1,x+s*6,y+s*3*v,White);
                Disk(x+s*6,y+s*3*v,1,Silk);
                Line(x+s*2,y+4,x+s*(s==v?5:2),y+(s==v?6:8),Navy);
                Dot(x+s*(s==v?5:2),y+(s==v?6:8),Red);
            }
        }
        void S7Alice(Pose p)
        {
            int k=S7Rise;
            switch(p)
            {
                case Pose.Special:
                    for(int i=0;i<6;i++)
                    {
                        int s=i<3?-1:1, beat=f-(i==5?2:0);
                        int x=s*(19+3*k+14*(i%3)), y=R(10*Sin(beat*47+i*35))-6;
                        Line(s*9,0,x,y-9,i%2==0?Silk:Ice);
                        Line(x-5,y-9,x+5,y-9,Gold);
                        Line(x-4,y-9,x-5,y,Ice); Line(x+4,y-9,x+5,y,Ice);
                        S7Doll(x,y,beat);
                        if(f>=10) Music(15+i%3,x,y-16);
                    }
                    if(f>=9) S7Surprise(0,-33,Red);
                    break;
                case Pose.Trick:
                    S7Bar(20,12,62,16,Plum); Line(21,12,61,12,Silk);
                    Line(24,17,24,22,Navy); Line(59,17,59,22,Navy);
                    int potX=34+R(6*Sin(24*f)),potY=-8-R(4*Sin(f*18));
                    S7Doll(potX-4,potY-13,f);
                    Stamp(potX-8,potY-6,".......gg",".....awwwwa","....aaaaaaa","aaaaawwwwwwa..aaa","a..awwwwwwwaaawa",
                        "a..awccwwccwwaa",".aaawwwwwwwaa","....awwwwwwa",".....aaaaaa");
                    TeaCup(49,7);
                    if(f is >=3 and <12) Line(potX+7,potY-3, f<7?60:49, f<7?11:3,Amber);
                    if(f>=6) { Arc(59,11,6,2,0,360,Gold); S7Surprise(potX+9,-34,Red); }
                    break;
                case Pose.Treasure:
                    S7Doll(41,-4,f);
                    for(int i=0;i<Math.Min(10,f+1);i++) Line(23+i*4,13,25+i*4,10,i%2==0?Red:Blue);
                    int needle=23+4*Math.Min(f,10);
                    Line(needle-5,18,needle+4,4,Ice);
                    Arc(needle+4,3,1,2,0,360,White);
                    Arc(39,2,22,10,3,Math.Min(178,f*19),Red);
                    if(f>=10) { NightHeart(41,-25,8,Rose); S7Spray(41,-26,f-9,Silk); }
                    break;
                case Pose.Skill:
                    int curse=8+k*2;
                    Arc(39,-6,curse+3,curse+3,f*29,f*29+310,Lilac);
                    for(int i=0;i<5;i++)
                    {
                        int a=72*i+17*f;
                        Line(39+R(curse*Cos(a)),-6+R(curse*Sin(a)),39+R(curse*Cos(a+144)),-6+R(curse*Sin(a+144)),Purple);
                    }
                    int jx=39+(f is 7 or 8 ? 3 : 0);
                    Disk(jx,-12,7,Velvet); S7Bar(jx-4,-8,jx+4,0,Velvet);
                    Line(jx-9,-6,jx+9,-6,Navy);
                    for(int s=-1;s<=1;s+=2)
                    {
                        Line(jx+2*s,0,jx+6*s,5,Velvet);
                        Star(jx+s*3,-12,1,Red);
                    }
                    if(f<10) Line(15,5,20+Math.Min(18,f*3),-4,White);
                    else { Star(jx,-6,4,Pink); NightHeart(0,-32,5,Rose); }
                    break;
                case Pose.Flourish:
                    int height=R(19*Sin(f*12));
                    for(int s=-1;s<=1;s+=2)
                    {
                        S7Doll(s*36,-24-height/2,f);
                        Line(s*36,-19-height/2,-s*13,1-height,Ice);
                        Line(s*36,-19-height/2,s*10,12-height,Gold);
                    }
                    if(f is >=2 and <=13) Figure(13,Pose.Swing,f%3,R(6*Sin(49*f)),-height);
                    for(int j=0;j<3;j++) Arc(0,6-height,19,5+j*3,j*120+f*19,j*120+f*19+202,j%2==0?Silk:Ice);
                    break;
            }
        } // Alice

        void S7Bloom(int x,int y,int r,int color)
        {
            for(int a=0;a<360;a+=72)
            {
                int u=x+R(r*Cos(a-90)),v=y+R(r*Sin(a-90));
                Disk(u,v,r*2/3+1,Ruby); Disk(u,v,r*2/3,color); Dot(u-1,v-1,White);
            }
            Disk(x,y,Math.Max(1,r/2),Gold); Dot(x,y-1,Cream);
        }
        void S7Lily(Pose p)
        {
            int k=S7Rise;
            switch(p)
            {
                case Pose.Special:
                    for(int j=0;j<3;j++)
                    {
                        int d=11+(5*f+14*j)%44;
                        Arc(10,-2,d,d*2/3,-43,43,Spectrum[j]);
                    }
                    for(int j=0;j<8;j++)
                    {
                        int x=(j<4?1:-1)*(23+12*(j%4)), age=f-j;
                        if(age<1) { Snowflake(x,14,5); continue; }
                        int h=Math.Min(k*4,age*4)+(j%2)*5;
                        Line(x,21,x,20-h,0x359d7c);
                        Line(x,19-h/3,x+4,15-h/3,Mint);
                        S7Bloom(x,20-h,Math.Min(5,age),j%2==0?Pink:Silk);
                    }
                    break;
                case Pose.Trick:
                    for(int j=0;j<10;j++)
                    {
                        int a=36*j+f*25;
                        int x=R((20+7*k)*Cos(a)), y=R((18+4*k)*Sin(a))-2;
                        Arc(0,-2,20+7*k,18+4*k,a-23,a,Silk);
                        S7Bloom(x,y,2+j%3,j%2==0?Pink:White);
                    }
                    if(f is >=2 and <=13)
                    {
                        int x=R(19*Sin((f-2)*30)),y=-R(12*Sin((f-2)*15));
                        Figure(14,Pose.Trick,f%3,x,y,f%4>=2);
                        for(int i=-2;i<=2;i++) S7Bloom(x+i*6,y+12-i*i,3,White);
                    }
                    break;
                case Pose.Treasure:
                    Figure(11,f<8?Pose.Nap:f<12?Pose.Shock:Pose.Wave,f%3,44,0,true);
                    if(f<8) S7Sleep(41,-21);
                    else if(f<12) S7Surprise(44,-34,Gold);
                    for(int i=0;i<6;i++) Blossom(13+(f*4+i*6)%22,-4+R(8*Sin(i*31+f*38)));
                    if(f>=10) S7Bloom(36,-22,4,Pink);
                    break;
                case Pose.Skill:
                    for(int i=0;i<3 && i*2<=f;i++)
                    {
                        int y=-16+R(3*Sin(i*35+46*f));
                        Disk(21+i*8,y,3,Plum); Disk(21+i*8,y,2,Lilac);
                    }
                    if(f>=5)
                    {
                        for(int j=0;j<3;j++) Arc(27,18,9+j*5,2+j*2,0,Math.Min(360,(f-4)*54),Iris);
                        Line(12,6,27+R(19*Cos(f*54)),18+R(6*Sin(f*54)),Amber);
                    }
                    if(f>=11) { S7Bloom(42,4,4,Pink); S7Surprise(-22,-20,Gold); }
                    break;
                case Pose.Flourish:
                    int y0=-25-R(15*Sin(12*f)),r=k*4+7;
                    Arc(0,y0,r,5,0,360,0x35bc94);
                    for(int j=0;j<12;j++)
                    {
                        int a=30*j+f*9;
                        if(j<=f) S7Bloom(R(r*Cos(a)),y0+R(5*Sin(a)),j%2==0?3:2,j%2==0?White:Pink);
                        else Blossom((j%2==0?-1:1)*(18+j*4),14-f*4);
                    }
                    if(f>=10) for(int s=-1;s<=1;s+=2) S7Butterfly(s*(r+14),-17+R(7*Sin(f*34)),Gold,f);
                    break;
            }
        } // Lily

        void S7Staff(int id,int y,int width,int bend,bool reverse=false)
        {
            int phase=(reverse?-f:f)*27;
            for(int x=-width;x<=width;x++)
            {
                int v=y+R(bend*Sin(x*5+phase));
                if(Math.Abs(x)<16 && v<16 && v>-30) continue;
                for(int l=-2;l<=2;l++) Dot(x,v+l*3,l==0?SpringColor(id):Iris);
            }
            for(int j=0;j<7;j++)
            {
                int x=(j*17+phase/3+300)%(width*2)-width;
                int v=y+R(bend*Sin(x*5+phase))+3*(j%3-1);
                if(Math.Abs(x)>17 || v<-26 || v>20) Music(id,x,v);
            }
        }
        void S7Lunasa(Pose p)
        {
            int k=S7Rise;
            switch(p)
            {
                case Pose.Special:
                    S7Staff(15,6,28+k*7,7);
                    Crescent(-39,-26,5+k);
                    for(int j=0;j<6;j++)
                    {
                        int x=(j%2==0?1:-1)*(26+15*(j/2)), y=7-(3*f+j*7)%42;
                        if(y>-9) Music(15,x,y); else S7Butterfly(x,y,Cream,f+j);
                    }
                    for(int j=0;j<9;j++) Star(-59+14*j,-43+R(5*Sin(f*28+j*48)),(f+j)%3,Gold);
                    break;
                case Pose.Trick:
                    // The two sections initially tug in opposite directions, then lock to the downbeat.
                    Figure(16,Pose.Special,f%3,-45,-R(4*Math.Abs(Sin(f*65))));
                    Figure(17,Pose.Special,(f<10?f+1:f)%3,45,-R(4*Math.Abs(Sin(f*(f<10?90:65)))),true);
                    for(int s=-1;s<=1;s+=2)
                    {
                        int v=-31+R(6*Sin((f<10?s:1)*f*44));
                        Music(s<0?16:17,s*46,v);
                        Line(s*16,-21,s*30,v,Gold);
                    }
                    if(f is >=6 and <=10) S7Surprise(0,-35,Red);
                    if(f>10) S7Staff(15,-34,60,3);
                    break;
                case Pose.Treasure:
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*(f<7?51-f*3:f<12?30:30+(f-11)*5);
                        Figure(s<0?16:17,f<6?Pose.Trick:f<12?Pose.Wave:Pose.Shock,f%3,x,0,s>0);
                        if(f is >=6 and <=11) NightHeart(s*18,-29-(f-6)*2,5+f%3,Rose);
                        else Music(s<0?16:17,x,-30);
                    }
                    if(f>=8) { Line(-6,-4,-4,-4,Rose); Line(4,-4,6,-4,Rose); }
                    break;
                case Pose.Skill:
                    for(int i=-1;i<=1;i++) S7Cloud(i*19+35,-28+R(3*Sin(f*34+i*38)),Night);
                    for(int i=0;i<9;i++)
                    {
                        int y=-20+(i*11+f*6)%38,x=22+i*5;
                        Line(x,y,x-2,y+5,Cyan);
                    }
                    if(f%5 is 2 or 3)
                    {
                        int x=32+f;
                        Line(x,-24,x-8,-7,Gold); Line(x-8,-7,x+2,-10,White);
                        Line(x+2,-10,x-5,11,Gold); Star(x-5,11,4,Cream);
                        S7Surprise(0,-33,Cyan);
                    }
                    if(f>11) Crescent(23,-40,6);
                    break;
                case Pose.Flourish:
                    // A close-up of the bow sliding over amber rosin.
                    int h=-10+R(6*Sin(f*53));
                    for(int i=0;i<3;i++) Line(19,h+19+i,57,h-18+i,i==1?White:Amber);
                    Stamp(31,-3,"..bbbbbbbbbbbb","..bggggggggggb","..bgwwgggggggb","..bggggggggggb",
                        ".bbbbbbbbbbbbbb","brRrrRrrRrrRrrRb","brrrrrrrrrrrrrrb",".bbbbbbbbbbbbbb");
                    for(int i=0;i<9;i++) Star(24+(i*9+f*4)%26,-5-(i*8+f*3)%20,i%3,Gold);
                    if(f>=10) Music(15,24+6*(f-10),-33);
                    break;
            }
        } // Lunasa

        void S7Merlin(Pose p)
        {
            int k=S7Rise;
            switch(p)
            {
                case Pose.Special:
                    Figure(11,f<=6?Pose.Nap:f<=10?Pose.Shock:Pose.Walk,f%3,43+Math.Max(f-10,0)*2,
                        f is 7 or 8 ? -8 : 0,f<=10);
                    if(f<6) S7Sleep(38,-19); else S7Surprise(40,-34,Amber);
                    for(int j=0;j<3;j++)
                    {
                        int rad=8+(f*4+9*j)%23;
                        Arc(10,0,rad,rad,-55,55,Spectrum[j]);
                    }
                    for(int j=0;j<3;j++) Music(16,18+12*j,-17-(f*3+12*j)%24);
                    break;
                case Pose.Trick:
                    for(int j=0;j<6;j++)
                    {
                        int r=12+(f*5+9*j)%53,x=12+r/2;
                        Arc(x,-2,r/3,r*2/3,0,360,Spectrum[j]);
                        Arc(x,-2,r/3+1,r*2/3+1,-40,40,White);
                        Music(16,x+R(r/3*Cos(f*26+j*60)),-2+R(r*.56*Sin(f*26+j*60)));
                    }
                    S7Staff(16,20,9*k+15,3);
                    break;
                case Pose.Treasure:
                    for(int i=0;i<5;i++)
                    {
                        int a=f*42+72*i;
                        int x=R((17+k*3)*Cos(a)),y=-29+R(7*Sin(a));
                        if(f<6) Music(16,x,y); else Star(x,y,3,Gold);
                        Arc(0,-29,17+k*3,7,a-48,a,Ice);
                    }
                    if(f>5) { Line(-6,-4,-4,-4,Rose); Line(4,-4,6,-4,Rose); }
                    if(f>9) S7Cloud(24+4*(f-10),-4-2*(f-10),Ice);
                    break;
                case Pose.Skill:
                    Figure(15,f<4?Pose.Stand:f<10?Pose.Trick:Pose.Wave,f%3,-44,0);
                    S7Bar(28,14,58,18,Navy);
                    Line(43,-18,28,14,Amber); Line(43,-18,58,14,Amber);
                    int a0=f<8?f*87:f*45;
                    int bob=43+R(14*Sin(a0));
                    Line(43,12,bob,-16,Cream);
                    Disk(bob,-16,4,Ruby); Disk(bob,-17,3,Gold);
                    if(f<8) S7Surprise(-43,-33,Red);
                    else S7Staff(16,-32,58,4);
                    break;
                case Pose.Flourish:
                    for(int x=-59;x<=59;x++)
                    {
                        int v=-39+R(11*Cos(x*2))+R(2*Sin(x*6+40*f));
                        Dot(x,v,Gold);
                        if((x+59)%12==0)
                        {
                            int index=(x+59)/12;
                            for(int j=0;j<k+5;j++)
                            {
                                int span=(k+5-j)/2,u=x+R(2*Sin(j*10+f*37));
                                Line(u-span,v+j+1,u+span,v+j+1,Spectrum[index%7]);
                            }
                        }
                    }
                    for(int s=-1;s<=1;s+=2)
                    {
                        Line(s*60,-45,s*60,20,Amber); Gem(s*60,-45,4,Gold);
                        for(int i=0;i<3;i++) Music(16,s*(24+14*i),3+R(9*Cos(i*40+f*23)));
                    }
                    break;
            }
        } // Merlin

        void S7Keys(int x,int y,int count,int active,bool reverse=false)
        {
            int w=count*5;
            S7Bar(x-2,y-2,x+w+1,y+10,Velvet);
            for(int j=0;j<count;j++)
            {
                int u=x+5*j;
                S7Bar(u,y,u+3,y+8,j==active?Spectrum[(reverse?count-1-j:j)%7]:White);
                Line(u,y+8,u+3,y+8,j==active?Gold:0xafb6db);
                if(j%7 is not (2 or 6)) S7Bar(u+3,y,u+5,y+4,Velvet);
            }
        }
        void S7Lyrica(Pose p)
        {
            int k=S7Rise;
            switch(p)
            {
                case Pose.Special:
                    for(int i=0;i<8;i++)
                    {
                        int x=(i<4?-1:1)*(23+i%4*11), age=(f+8-i)%8;
                        int y=13-9*(i%4)-R(5*Sin(age*23));
                        S7Bar(x-5,y,x+5,y+5,Navy); S7Bar(x-5,y,x+5,y+3,Spectrum[i%7]);
                        Line(x-3,y,x+3,y,White);
                        if(age<4) Music(17,x,y-9-3*age);
                    }
                    S7Keys(-21,20,8,f%8);
                    S7Staff(17,-32,40+k*4,4,f>7);
                    break;
                case Pose.Trick:
                    int w=4*k,xx=39;
                    S7Bar(xx-w,-32,xx+w,-14,Navy); S7Bar(xx-w+1,-31,xx+w-1,-15,White);
                    Line(xx-w,-14,17,-7,Navy); Line(xx-w+6,-14,17,-7,Navy);
                    for(int i=0;i<3;i++) if(f>i) Disk(xx+(i-1)*Math.Min(w-2,10),-22+R(2*Sin(f*61+i*29)),2,Navy);
                    if(f>=6)
                    {
                        int yy=-6+R(3*Sin(f*58));
                        Line(43,yy,43,yy+8,Red); Line(39,yy+5,43,yy+9,Red); Line(47,yy+5,43,yy+9,Red);
                        Music(17,43,14);
                        if(f>10) S7Surprise(-22,-18,Gold);
                    }
                    break;
                case Pose.Treasure:
                    int u=f<2||f>13 ? 0 : R(-40*Sin(30*(f-2)));
                    int rise=f is >=8 and <=12 ? R(19*Sin(45*(f-8))) : 0;
                    if(f is >=2 and <=13) Figure(17,Pose.Stand,f%3,u,-rise,f<=5);
                    int board=f is >=8 and <=12?u+R(12*Sin((f-8)*45)):u;
                    S7Keys(board-18,17,7,f%7);
                    for(int j=0;j<3;j++)
                    {
                        int trail=Math.Clamp(board+(f<6?1:-1)*(20+j*4),-60,60);
                        Line(trail-6,15+j*4,trail+6,15+j*4,Spectrum[j]);
                    }
                    break;
                case Pose.Skill:
                    S7Bar(20,9,63,15,Ruby);
                    S7Bar(23,-26,61,7,Velvet); S7Bar(25,-24,59,5,Amber);
                    for(int i=0;i<5;i++)
                    {
                        int x=28+i*7,pos=(f+3*i)%5;
                        Line(x,-23,x,4,Navy);
                        for(int j=0;j<4;j++) S7Bar(x-2,-21+j*4+(j>=pos?9:0),x+2,-19+j*4+(j>=pos?9:0),Cream);
                    }
                    for(int i=0;i<Math.Min(5,f+1);i++) GoldCoin(-26-i*8,12-R(12*Math.Abs(Sin(24*f+17*i))),3);
                    if(f>=11) Star(43,-34,5,Gold);
                    break;
                case Pose.Flourish:
                    S7Keys(-41,19,16,15-f,true);
                    for(int i=0;i<6;i++)
                    {
                        int x=54-(f*7+19*i)%108,v=-28-R(11*Sin(x*3+f*19));
                        if(Math.Abs(x)<19) v=-31;
                        Music(17,x,v); Line(x+6,v,x+12,v,Spectrum[(i+f)%7]);
                    }
                    for(int s=-1;s<=1;s+=2)
                    {
                        int u0=s*45;
                        for(int j=0;j<3;j++)
                        {
                            Line(u0+7*j,-5,u0-5+7*j,1,Gold);
                            Line(u0-5+7*j,1,u0+7*j,7,Gold);
                        }
                    }
                    break;
            }
        } // Lyrica

        void S7Soul(int x,int y,int a)
        {
            for(int j=10;j>=0;j--) Disk(x-j,y-j+R(3*Sin(j*21+a)),Math.Max(1,4-j/3),j>7?Mint:Ice);
            SpringToken(18,x,y);
            Star(x-3,y+1,2,Mint);
        }
        void S7Youmu(Pose p)
        {
            int k=S7Rise;
            switch(p)
            {
                case Pose.Special:
                    // Connect to the actual sword tip. The second cut separates the blossom.
                    int n=GrandSpringBody(18,p)[f]-'1';
                    for(int j=7;j<=37;j++)
                    {
                        int y=-1+6*n+R(j*n*.64)-Math.Max(0,j-16)/5;
                        Dot(11+j,y-1,Blue); Dot(11+j,y,White); Dot(11+j,y+1,Mint);
                    }
                    int angle=f<7?-78+6*f:f<=9?-30+25*(f-7):28+(f-10)*9;
                    for(int j=0;j<3;j++) Arc(0,0,52+j,41+j,angle-53,angle+21,j==1?White:Mint);
                    if(f<8) S7Bloom(38,-34+4*f,6,Pink);
                    else
                    {
                        int t=f-8;
                        for(int s=-1;s<=1;s+=2)
                        {
                            int x=38+s*t*2, y=s*(4+t)+t*t/3;
                            for(int i=0;i<3;i++) Blossom(x-4+i*4,y+s*(i%2)*3);
                            Line(x-6,y-s*3,x+6,y-s*3,White);
                        }
                        if(t<4) { Line(-59,31,62,-6,Ice); Line(-34,24,65,-5,White); Star(38,0,7,White); }
                        else S7Spray(38,0,t-3,Mint);
                    }
                    for(int i=0;i<6;i++) Blossom(-55+(i*17+f*6)%36,-28+(i*13+4*f)%48);
                    break;
                case Pose.Trick:
                    S7Sleep(-31,-13);
                    for(int i=0;i<4;i++) S7Bubble(27+i*9,16-(f*4+i*17)%49,3+i);
                    int x0=41,y0=-20+R(4*Sin(f*29));
                    S7Bubble(x0,y0,15); S7Soul(x0,y0+1,33*f);
                    S7Cloud(0,19,Ice); S7Cloud(14,19,White); S7Cloud(-14,19,White);
                    break;
                case Pose.Treasure:
                    for(int i=0;i<17;i++)
                    {
                        int start=-54+(i*13)%109,end=30+i%5*4;
                        int t=Math.Min(10,Math.Max(0,f-i%4));
                        int x=start+(end-start)*t/10,y=19-i%4-R(9*Sin(18*t));
                        if(i==0 && f>=10) { x=35; y=16-8*(f-10); }
                        int tint=i%3==0?Red:Amber;
                        Line(x-3,y+2,x+3,y-2,tint);
                        Line(x-2,y+1,x,y-3,tint); Line(x-1,y,x+1,y-3,tint);
                        Line(x,y,x+2,y+1,Ruby); Dot(x,y,Gold);
                    }
                    Arc(3,14,42,12,30+f*14,90+f*14,Gold);
                    if(f>=10) { Line(9,3,35,17-8*(f-10),Mint); Star(35,16-8*(f-10),2,White); }
                    break;
                case Pose.Skill:
                    Figure(19,f<7?Pose.Stand:f<13?Pose.Trick:Pose.Flourish,f%3,49-Math.Min(f,7),0,true);
                    if(f<6) Star(13,-6-2*f,2,Cream);
                    for(int i=0;i<3;i++)
                    {
                        int t=Math.Clamp(f-3-i*2,0,6),x=16+t*4, y=8-i*7-R(17*Sin(30*t));
                        if(t==6) continue;
                        Disk(x,y,4,Navy); Disk(x,y,3,i==0?Mint:i==1?White:Pink); Dot(x-1,y-1,White);
                    }
                    Line(16,-9,16,14,Amber);
                    if(f>8) { S7Surprise(-3,-35,Red); NightHeart(44,-26-2*(f-9),7,Rose); }
                    break;
                case Pose.Flourish:
                    int a=30*(f-2), u=R(34*Sin(a)), v=-R(13*Sin(a*.5));
                    if(f is >=2 and <=13)
                    {
                        // Keep the half-phantom independent while she reaches for it.
                        var hands=new Gesture(7,24+f%3,28+f%3,19+f%4,1,0,false,true,f%3);
                        using var chase=CastArt.Perform(18,Pose.Flourish,hands);
                        PlaceCel(chase,u,v,Cos(a)<0);
                    }
                    for(int j=3;j>=0;j--)
                    {
                        int b=a+39-j*10,x=R(42*Sin(b)),y=-17-R(17*Cos(b));
                        if(j==0) S7Soul(x,y,a); else Star(x,y,3-j,Mint);
                    }
                    for(int i=0;i<5;i++) Blossom(-44+22*i,23+R(3*Sin(f*33+i*50)));
                    break;
            }
        } // Youmu
        void S7Tree(int side,int age)
        {
            int top=20-Math.Min(48,age*7);
            for(int y=20;y>=top;y--)
            {
                int x=side*(43+R(3*Sin(6*y)));
                Line(x-3,y,x+3,y,Velvet); Line(x,y,x+2,y,0x975477);
            }
            for(int j=0;j<6;j++)
            {
                int height=-5-j*4;
                if(top>height) continue;
                int tip=side*(43+(j%2==0?1:-1)*(13+j%3*2)), y=height-7;
                Line(side*43,height,tip,y,Velvet); Line(side*43,height+1,tip,y+1,Wine);
                for(int i=0;i<3;i++) S7Bloom(tip-5+i*5,y-4*(i%2),Math.Min(4,1+(height-top)/3),i==1?Silk:Pink);
            }
        }
        void S7Yuyuko(Pose p)
        {
            int k=S7Rise;
            switch(p)
            {
                case Pose.Special:
                    S7Tree(1,Math.Min(f+1,16-f)); S7Tree(-1,Math.Min(f+1,16-f));
                    for(int i=0;i<24;i++)
                    {
                        int x=-60+(i*13+f*6)%120,y=-38+(i*17+f*4)%64;
                        if(Math.Abs(x)<14 && y is >-25 and <13) continue;
                        if(y>12 && f>=7) S7Butterfly(x,y-2*(f-7),Cyan,f+i);
                        else Blossom(x,y);
                    }
                    break;
                case Pose.Trick:
                    for(int i=0;i<Math.Min(10,f+1);i++)
                    {
                        int yy=16-i*3;
                        Line(-48,yy,-23,yy,Navy); Line(-47,yy+1,-24,yy+1,Ice);
                        Line(-43,yy+2,-28,yy+2,Blue);
                    }
                    for(int j=0;j<3;j++)
                    {
                        int t=(f+4*j)%12, x=63-4*t,y=11-R(18*Sin(15*t));
                        S7Bar(x-7,y,x+7,y+1,White); Line(x-5,y+2,x+5,y+2,Blue);
                        if(j==0) { Disk(x,y-5,5,Rose); Line(x-4,y-4,x+4,y-2,Mint); }
                        if(j==1) Stamp(x-5,y-8,"....ww","...wwww","..wwwwww",".wwwwwwww","wwwwwwwwww","wwwddddwww","wwwddddwww","wwwddddwww");
                        if(j==2) { Disk(x-3,y-4,3,Gold); Disk(x+3,y-4,3,Amber); Star(x,y-7,1,White); }
                    }
                    if(f>=11) NightHeart(-36,-24,6,Rose);
                    break;
                case Pose.Treasure:
                    for(int i=0;i<10;i++)
                    {
                        int a=f*24+36*i,x=R((6+k*10)*Cos(a)),y=R((6+k*6)*Sin(a));
                        S7Butterfly(x,y,i%2==0?Cyan:Lilac,i+f);
                        Arc(0,0,6+k*10,6+k*6,a-16,a-6,Ice);
                    }
                    Blossom(-38+f*5,-29+R(6*Sin(22*f)));
                    Blossom(38-f*5,29-R(6*Sin(22*f)));
                    if(f is >=3 and <=12)
                    {
                        for(int i=0;i<5;i++)
                        {
                            int a=f*17+i*72;
                            SpringToken(19,R((k+8)*Cos(a)),R((k+8)*Sin(a)));
                        }
                        Star(0,0,4+f%4,Silk);
                    }
                    if(f is 2 or 3 or 11 or 12 or 13)
                        Figure(19,Pose.Flourish,f%3,f<5?-8:8,-4,f<5);
                    break;
                case Pose.Skill:
                    int yy0=-29-R(8*Sin(12*f));
                    for(int i=0;i<10;i++) Line(-14+i,yy0+i,14-i,yy0+i,i is 0 or 9?Navy:i==4?Blue:White);
                    Line(-6,yy0+10,6,yy0+10,Navy);
                    for(int i=0;i<6;i++)
                    {
                        int x=(i%2==0?-1:1)*(22+i*6);
                        int y=13-(i*11+f*4)%44;
                        if(f<10) SpringToken(19,x,y);
                        else S7Bubble(x,y,6);
                    }
                    break;
                case Pose.Flourish:
                    // Paper fan unfolding one golden rib at a time.
                    int half=12*k;
                    for(int a=-half;a<=half;a++)
                    {
                        int x=39+R(29*Sin(a)), y=14-R(29*Cos(a));
                        Line(39,14,x,y,a%15==0 || Math.Abs(a)==half?Gold:(a+75)/15%2==0?Silk:Pink);
                    }
                    Arc(39,14,29,29,270-half,270+half,Ruby);
                    for(int a=-half+10;a<half;a+=20) Blossom(39+R(23*Sin(a)),14-R(23*Cos(a)));
                    for(int i=0;i<3;i++) S7Butterfly(-28-i*12,3-R(20*Sin(f*14+i*19)),Pink,i+f);
                    break;
            }
        } // Yuyuko

        void S7Ran(Pose p)
        {
            int k=S7Rise;
            switch(p)
            {
                case Pose.Special:
                    int r=18+5*k;
                    Arc(0,0,r,r,0,360,Gold); Arc(0,0,r-3,r-3,0,360,Cream,6);
                    for(int i=0;i<5;i++)
                    {
                        int a=i*72+f*11;
                        int x=R(r*Cos(a)),y=R(r*Sin(a));
                        for(int j=0;j<=100;j++)
                        {
                            int u=x+R((r*Cos(a+144)-x)*j/100.0),v=y+R((r*Sin(a+144)-y)*j/100.0);
                            if(Math.Abs(u)>15 || Math.Abs(v)>21) Dot(u,v,Gold);
                        }
                        Rune(x,y,i%2==0);
                        if(f>=7)
                        {
                            int dx=x+R(10*Cos(a)),dy=y+R(5*Sin(a));
                            Disk(dx,dy,3,Cyan); Gem(dx,dy-1,4,Ice);
                        }
                    }
                    break;
                case Pose.Trick:
                    // Nine independent pencils, one carry, and a hasty correction.
                    for(int j=0;j<9;j++)
                    {
                        int x=-56+14*j, y=-30+(f==9?0:R(4*Sin(70*f+j*90)));
                        S7Bar(x-5,-26,x+5,-19,Navy); S7Bar(x-4,-25,x+4,-20,White);
                        Line(x-3,-23,x+2,-23,Red); Dot(x-2,-21,Red);
                        Line(x-1,y+5,x+4,y-10,Amber); Line(x,y+5,x+5,y-10,Gold);
                        Dot(x-1,y+6,Navy);
                        if(f==9) Star(x,-42,2,Red);
                    }
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*44;
                        S7Bar(x-14,-12,x+14,14,Wine); S7Bar(x-12,-10,x+12,12,Cream);
                        for(int j=0;j<5;j++)
                        {
                            int u=x-10+j*5;
                            Line(u,-10,u,12,Navy);
                            for(int i=0;i<3;i++) Disk(u,-8+5*i+((f+j)%3==i?0:4),2,Amber);
                        }
                    }
                    if(f>=9) S7Surprise(0,-42,f<12?Red:Gold);
                    break;
                case Pose.Treasure:
                    Figure(12,f<9?Pose.Stand:Pose.Nap,f%3,39,0,true);
                    int comb=35+R(8*Sin(f*47));
                    S7Bar(comb-8,-24,comb+8,-22,Ruby); Line(comb-7,-23,comb+7,-23,Rose);
                    for(int i=-7;i<8;i+=2) Line(comb+i,-21,comb+i,-17,Cream);
                    if(f>9) { NightHeart(39,-35,6,Rose); S7Sleep(53,-7); }
                    else for(int i=0;i<3;i++) Star(23+i*15,-29-R(6*Sin(f*51+i*38)),2,Gold);
                    break;
                case Pose.Skill:
                    for(int s=-1;s<=1;s+=2)
                    {
                        int h=2+Math.Min(8,f);
                        for(int j=0;j<h;j++)
                        {
                            int x=s*40+R((j+1)*Sin(f*34)*.4),y=18-j*4;
                            S7Bar(x-13,y,x+13,y+3,Navy);
                            Line(x-12,y+1,x+12,y+1,j%2==0?Blue:Red);
                            Line(x-10,y+2,x+11,y+2,White);
                        }
                    }
                    S7Keys(-17,11,7,f%7);
                    if(f<=10) S7Sleep(-24,-15); else S7Surprise(0,-32,Gold);
                    break;
                case Pose.Flourish:
                    int w=8+3*k;
                    S7Bar(42-w,-6,42+w,17,Wine); S7Bar(43-w,-5,41+w,12,Red);
                    S7Bar(44-w,-4,40+w,10,Velvet); Line(42-w,15,42+w,15,Gold);
                    for(int i=0;i<2;i++)
                    {
                        int x=37+i*10;
                        for(int y=0;y<7;y++) Dot(x+R(2*Sin(50*f+40*y)),-7-y,Ice);
                    }
                    for(int j=0;j<4;j++)
                    {
                        int x=42+(j%2==0?-1:1)*(w/2),y=j/2*7-1;
                        if(j==0 && f>5)
                        {
                            x=Math.Max(13,x-3*(f-5));
                            y=-4-R(15*Sin((f-5)*17));
                            Line(x+3,y,51,-34,Gold); Line(x-3,y,48,-34,Amber);
                        }
                        Stamp(x-6,y-3,"..ooooooooo",".ogggggggggo","ogwwggwwggggo","ogggggggggggo",".ogggggggggo","..ooooooooo");
                    }
                    if(f>10) NightHeart(-19,-25,6,Rose);
                    break;
            }
        } // Ran

        void S7Yukari(Pose p)
        {
            int k=S7Rise;
            switch(p)
            {
                case Pose.Special:
                    // The locomotive leaves one gap and vanishes through the other.
                    for(int rail=0;rail<2;rail++) Line(-60,26+rail*4,60,26+rail*4,Iris);
                    for(int x=-59;x<=59;x+=7) Line(x,26,x+3,30,Lilac);
                    int head=-55+f*13;
                    for(int j=0;j<6;j++)
                    {
                        int x=head-j*24;
                        if(x<-48 || x>69) continue;
                        S7Bar(x-22,9,x,23,Velvet);
                        S7Bar(x-21,10,x-1,20,Red); Line(x-20,19,x-1,19,Cream);
                        for(int i=0;i<3;i++) Stamp(x-20+i*7,11,"bbbbb","bwiib","bwiib","biccb","bbbbb");
                        for(int i=0;i<2;i++) { Disk(x-17+13*i,24,3,Navy); Disk(x-17+13*i,24,1,Gold); }
                        if(j==0)
                        {
                            Star(x,16,4,Gold);
                            S7Bar(x-8,5,x-3,9,Navy); S7Bar(x-9,4,x-2,5,Velvet);
                            if(Math.Abs(x)>21) S7Cloud(x-7,-4,Lilac);
                        }
                    }
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*59;
                        for(int i=-16;i<=16;i++)
                        {
                            int r=1+(16-Math.Abs(i))/2;
                            Line(x-r,14+i,x+r,14+i,Velvet);
                            Dot(x-r,14+i,Pink); Dot(x+r,14+i,Lilac);
                        }
                        for(int j=0;j<3;j++) Stamp(x-3,5+j*8,".wwrww.","wwrdrww",".wwrww.");
                        Stamp(x-4,-6,"rr.....rr","rRr...rRr","rrRrgrRrr","..rr.rr");
                    }
                    break;
                case Pose.Trick:
                    Gap(0,20,19+k*8);
                    for(int x=-32;x<=32;x++)
                    {
                        int y=-39+x*x/70;
                        Line(x,y,x,-22,x%8==0?Iris:(x+32)/8%2==0?Silk:Rose);
                        Dot(x,y,Plum); Dot(x,-22,Purple);
                    }
                    Line(0,-40,0,-45,Gold);
                    if(f is >=3 and <=11) Figure(21,Pose.Nap,f%3,0,0);
                    S7Sleep(37,-12); S7Butterfly(-41,-6+R(6*Sin(f*25)),Lilac,f);
                    break;
                case Pose.Treasure:
                    // Two opposite landscapes fold around a hinge of eyes.
                    int panel=5+R(18*Math.Abs(Cos(f*22.5)));
                    for(int s=-1;s<=1;s+=2)
                    {
                        int left=s*23,right=s*(23+2*panel);
                        int tilt=R(11*Sin(f*23))*s;
                        for(int j=0;j<=2*panel;j++)
                        {
                            int y0=tilt*j/(2*panel),x=left+s*j;
                            Line(x,y0-21,x,y0+13,s>0?Night:0x57b8df);
                            Line(x,y0+5-R(5*Sin(j*21)),x,y0+13,s>0?Plum:0x42a788);
                            Dot(x,y0-21,Gold); Dot(x,y0+13,Gold);
                        }
                        Line(left,-21,left,13,Gold); Line(right,tilt-21,right,tilt+13,Gold);
                        if(panel>=9)
                        {
                            if(s>0) Crescent(left+s*panel,-9+tilt/2,6);
                            else Disk(left+s*panel,-9+tilt/2,6,Cream);
                        }
                        Star(left+s*(2+(f*3)%(2*panel-3)),-17+tilt/2,1,White);
                        Gap(left+s*panel,19+tilt/2,panel);
                    }
                    break;
                case Pose.Skill:
                    Gap(0,-32,9+8*k);
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=42*s,a=R(8*Sin(f*35));
                        Gap(x,3+a,20);
                        if(f>=7)
                        {
                            S7Bar(x-5,a,x+5,a+6,White);
                            Disk(x,a+3,4,Red); Disk(x,a+3,2,Velvet); Dot(x-1,a+2,White);
                        }
                    }
                    if(f>=9) Star(-8,-10,3,Gold);
                    break;
                case Pose.Flourish:
                    Gap(41,16,4+5*k);
                    int height=Math.Min(29,6*(k-1)),px=40-3*k;
                    for(int y=0;y<height;y++)
                    {
                        int x=40-(40-px)*y/height;
                        Line(x-5,15-y,x+5,15-y,Iris);
                        Line(x-3,15-y,x+3,15-y,Purple);
                        Dot(x+1,15-y,Lilac);
                    }
                    Stamp(px-9,9-height,".sss..ss...ss","sssss.ss..ss","..ssssssssss","...sssssssss","....sssssss",
                        "...awwwwwwwa","..awawawawawa");
                    TeaCup(px,4-height);
                    if(f>=5) for(int i=0;i<3;i++) Blossom(px+12+i*7,1-height-R(6*Sin(f*20+i*44)));
                    break;
            }
        }
    }
}
