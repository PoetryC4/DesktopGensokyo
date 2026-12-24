// The foreground sits at the shared foot line. The two palms are (-11,10)
// and (11,10). Keep tall shapes and moving glints between the two faces.
static partial class StageArt
{
    public static Bitmap ChatProp(string motif,int frame)
    {
        if ((uint)frame>=36) throw new ArgumentOutOfRangeException(nameof(frame));
        var ink=new Ink(new Stage(160,124,80,124,"",""),frame);
        try { ink.TAPlay(motif); return ink.Image; }
        catch { ink.Image.Dispose(); throw; }
    }

    sealed partial class Ink
    {
        public void TAPlay(string motif)
        {
            switch(motif)
            {
                case "tea": TATea(); break;
                case "star": TASweet(); break;
                case "book": TABook(); break;
                case "bloom": TABloom(); break;
                case "snow": TASnow(); break;
                case "bat": TABat(); break;
                case "gem": TAGems(); break;
                case "fish": TAFish(); break;
                case "dango": TADango(); break;
                case "notes": TANotes(); break;
                case "sake": TASake(); break;
                case "firefly": TAFireflies(); break;
                case "carrot": TACarrot(); break;
                case "medicine": TAMedicine(); break;
                case "game": TAGame(); break;
                case "fire": TARoast(); break;
                case "coin": case "news": case "maple": case "gear": case "frog": case "doll":
                    MountainChat(motif);break;
                case "peach": case "web": case "rose": case "sunball": case "pagoda":
                case "boat": case "lotus": case "saucer": case "umbrella":
                    LotusChat(motif);break;
                case "photo": case "mask": case "bolt": case "dish": case "drum": case "dream": case "planet":
                    DreamChat(motif);break;
                default: throw new ArgumentOutOfRangeException(nameof(motif));
            }
        }

        const int TADeep=0x39294e, TAWood=0x904151, TATan=0xe89359,
            TASky=0x7298d6, TAFern=0x25846d, TALime=0xb9f781;
        int TAJump(int start,int end,int h) =>
            f<=start||f>=end?0:R(h*Sin(180.0*(f-start)/(end-start)));
        void TAArt(int x,int y,int dir,params string[] rows)
        {
            for(int i=0;i<rows.Length;i++)
            for(int j=0;j<rows[i].Length;j++)
            {
                int c=rows[i][j] switch {
                    'k'=>TADeep,'b'=>TAWood,'a'=>TATan,'o'=>Amber,'g'=>Gold,'y'=>Cream,'w'=>White,
                    'p'=>Pink,'r'=>Red,'t'=>Rose,'u'=>Ruby,'v'=>Purple,'l'=>Lilac,
                    's'=>TASky,'i'=>Ice,'c'=>Cyan,'f'=>TAFern,'m'=>Mint,'j'=>TALime,_=>-1};
                if(c>=0) Dot(x+dir*j,y+i,c);
            }
        }
        void TAHeart(int x,int y)
        {
            TAArt(x-3,y-3,1,".rr.rr.","rwprppr","rpttttr",".rtttr.","..rtr..","...r...");
        }
        void TASteam(int x,int y,int phase)
        {
            for(int j=0;j<3;j++)
            {
                int a=(j*3+f+phase)%10;
                if(a>7)continue;
                int u=x+R(Sin(55*a+20*f+phase*70));
                Line(u,y-a,u+(a%2==0?1:0),y-a-1,a<5?White:Ice);
            }
        }
        void TAPlate(int x,int y,int r)
        {
            NOval(x,y,r,2,TADeep);
            Line(x-r+1,y,x+r-1,y,Red);
            Line(x-r+2,y-1,x+r-2,y-1,TATan);
            Line(x-r+3,y-1,x-1,y-1,Cream);
        }
        void TATea()
        {
            for(int s=-1;s<=1;s+=2)
            {
                int start=s<0?1:11,returnAt=s<0?23:20;
                int x=s*(10-Tw(start,start+6,0,6)+Tw(returnAt,returnAt+5,0,6));
                int y=14-Tw(start,start+6,0,5)+Tw(returnAt+4,returnAt+10,0,5)
                    -TAJump(returnAt,returnAt+5,2);
                int shift=f is 18 or 19?1:0;
                y-=shift;
                TAArt(x-s*3,y-3,s,".kkkkk.","kyoooyk","kwwwiikkk","kwiiisk.k",
                    ".kwiskkk.",".ksssk.","..kkk..");
                Line(x-2,y,x+2,y,s<0?Rose:Cyan); Dot(x-1,y,White);
                TASteam(x-s*2,y-4,s<0?1:4);
            }
            if(f is >=16 and <22)
            {
                int q=f-16;
                for(int j=-1;j<=1;j++)
                    Line(j*(2+q),4-q,j*(3+q),2-q,Gold);
                Star(0,6,2,White);
            }
            if(f>=23 && f<34)TAHeart(R(Sin(36*f)),5-(f-23));
        }
        void TASweet()
        {
            int x=Tw(3,13,-11,10)-Tw(17,23,0,10);
            int y=11-TAJump(3,13,14)-TAJump(17,29,13);
            if(f<22)
            {
                TAArt(x-6,y-2,1,"pi.........ip","pwp.......pwp","pptt.....ttpp","pwp.......pwp","pi.........ip");
                ScStar(x,y,4,Gold);
                if(f>4 && f<14) Star(x-4,y+5,1,Pink);
            }
            else
            {
                int d=Tw(22,31,1,10);
                for(int s=-1;s<=1;s+=2)
                {
                    int h=y-TAJump(24,31,4)+Tw(31,35,0,3);
                    ScStar(s*d,h,4,s<0?Rose:Cyan);
                    if(f<32)Dot(s*(d+2),h+5,Cream);
                }
                if(f<28)Star(0,4-(f-22)*2,2,Gold);
            }
        }
        void TABook()
        {
            int x=Tw(0,9,-9,0), y=Tw(0,9,12,15)-TAJump(0,9,4);
            int w=Tw(3,10,1,8);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<=w;i++)
                {
                    int u=x+i*s, top=y-5+(i<=1?1:0);
                    Line(u,top-1,u,top+8,TADeep);
                    Line(u,top,u,top+7,Plum);
                    if(i<w)
                    {
                        Line(u,top,u,top+5,i==0?TATan:i<3?Cream:White);
                        Dot(u,top+6,TATan);
                        if(i>1 && i<w-1)
                        {
                            Dot(u,top+1,s<0?Ruby:TASky);
                            if(i!=5)Dot(u,top+3,TASky);
                        }
                    }
                }
                Dot(x+w*s,y+2,Gold);
            }
            if(f<6) {Line(x,y-3,x,y+2,Red);Star(x,y-1,1,Gold);}
            else Line(x+2,y,x+2,y+4,Red);
            if(f is >=11 and <=22)
            {
                int a=(f-11)%6*36;
                int u=R(7*Cos(a)),v=R(5*Sin(a));
                for(int j=0;j<6;j++) Line(x,y+j-4,x+u,y+j-5-v,j==0?Gold:j==3?TASky:White);
            }
            for(int j=0;j<5;j++)
            {
                int age=f-14-3*j;
                if(age<0||age>13)continue;
                int u=R(5*Sin(age*21+80*j));
                Star(u,8-age,age<3?1:age<10?2:0,j%2==0?Gold:Cyan);
            }
        }
        void TAPetal(int x,int y,int col)
        {
            for(int a=0;a<360;a+=72) Dot(x+R(1.7*Cos(a)),y+R(1.7*Sin(a)),col);
            Disk(x,y,1,col);Dot(x,y,Gold);Dot(x-1,y-1,White);
        }
        void TABloom()
        {
            int x=Tw(1,8,-10,0);
            TAArt(x-3,13,1,"kkkkkkk","bgggaab",".booob.",".baabb.","..bbb..");
            int h=Tw(4,13,0,9);
            Line(x,13,x,13-h,TAFern);
            if(h>1)TAArt(x-4,9,1,"jj....jj",".fj..jf.","..jffj..");
            if(f<12){Disk(x,12-h,2,Rose);Dot(x-1,11-h,Pink);return;}
            if(f<20) TAPetal(0,4,White);
            int radius=Tw(12,23,1,7), yy=Tw(16,24,4,1);
            Arc(0,yy,radius,radius,-90,Tw(12,21,-90,270),TAFern);
            for(int i=0;i<8;i++)
            {
                if(f<13+i)continue;
                int a=i*45-90+Tw(22,35,0,45);
                TAPetal(R(radius*Cos(a)),yy+R(radius*Sin(a)),i%3==0?Pink:i%3==1?Cream:Lilac);
            }
            if(f>=23)
            {
                int a=(f-23)*24;
                Star(R(5*Cos(a)),yy+R(5*Sin(a)),1,White);
                Star(-R(5*Cos(a)),yy-R(5*Sin(a)),1,Cream);
            }
            if(f>=26)for(int i=0;i<4;i++)
            {
                int d=(f-26+4*i)%13;
                Dot((i%2==0?-1:1)*(5+d/2),5+d,i%2==0?Pink:Cream);
            }
        }
        void TASnow()
        {
            int x=Tw(0,9,-10,-2),r=Tw(0,10,2,5);
            NOval(0,18,9,2,TASky);Line(-7,17,7,17,Ice);
            int y=16-r;
            if(f<13)
            {
                Disk(x,y,r+1,TASky);Disk(x,y,r,Ice);Disk(x-1,y-1,Math.Max(1,r-2),White);
                if(f>=9)Disk(Tw(9,14,10,3),9-TAJump(9,14,3),3,White);
            }
            else
            {
                int u=Tw(23,28,0,-3)+Tw(28,33,0,5),v=16-TAJump(22,28,5)-TAJump(28,34,4);
                TAArt(u-7,v-7,1,"......ssssss.","...ssswwwwwws","..swwwwwwwwwws",
                    "sswwwwwwwwwwws","siwwwwwwiwwwis",".siwwwwwiiiiis","..ssiiiiiiiis.","....ssssssss.");
                for(int s=-1;s<=1;s+=2)
                {
                    int q=Tw(13,18,0,4);
                    Line(u+2+s,v-7,u+2+3*s,v-7-q,TAFern);
                    Line(u+2+2*s,v-7,u+2+4*s,v-7-q,TALime);
                    if(f>=17)Dot(u+2+2*s,v-4,Red);
                }
                Dot(u+2,v-3,Rose);
            }
            for(int i=0;i<4;i++)
            {
                int d=(f+i*5)%16;
                Star(i*4-6,d-3,d%7==1?1:0,Ice);
            }
        }
        void TABat()
        {
            int a=Tw(5,23,200,560);
            int x=f<6?Tw(0,6,-11,-4):f<24?R(4*Cos(a)):Tw(24,32,-4,10);
            int y=f<6?Tw(0,6,12,1):f<24?3+R(7*Sin(a)):Tw(24,32,1,12);
            if(f<5 || f>31)
            {
                TAArt(x-4,y-3,1,"k.k...k.k","kvkvlvkvk",".kkvvvkk.",".vkrkrkv.",
                    ".kvlllvk.","..kvvvk..","...kkk...");
            }
            else
            {
                for(int s=-1;s<=1;s+=2)
                {
                    int up=f%4==1?-2:f%4==3?2:0;
                    TAArt(x+s*2,y-2+up,s,"..kkk.",".klvvk","klvvkk","kvkk.k","kk....");
                }
                TAArt(x-2,y-3,1,"k...k","kvvvk","kvlvk","kwkwk",".krk.",".kvk.","..k..");
                if(f>=15)TAArt(x-1,y+2,1,"r.r",".r.");
            }
            if(f>=24)
            {
                int h=Tw(24,33,4,-4);
                TAArt(-5,h-4,1,"..gg.",".gy..","gy...","gy...","gy....g",".gyyyg.","..ggg..");
                Star(1,h-2,f%3==0?2:1,Cream);
            }
        }
        void TAGems()
        {
            for(int j=0;j<7;j++)
            {
                int from=j<3?-1:1, start=j<3?3*j:j<6?11+(j-3)*3:22;
                if(f<start)continue;
                int x=Tw(start,start+5,from*10,(j-3)*3);
                int y=Tw(start,start+5,12,15)-TAJump(start,start+5,5)
                    -Tw(23,28,0,R(12*Sin(j*30)));
                Gem(x,y,3,Spectrum[j]);
                if(f>28 && f-29==j) Star(x,y-4,2,White);
            }
            if(f>=24)
            {
                for(int i=0;i<4;i++) Arc(0,15,9-i,10-i,180,Tw(24,32,181,360),Spectrum[i*2]);
                Star(0,13,Math.Min(3,f-24),Gold);
            }
        }
        void TAFish()
        {
            int x=Tw(0,8,-7,5)-Tw(10,15,0,10)+Tw(16,22,0,13)-Tw(25,32,0,8);
            int y=f>31?14:12-R(3*Math.Abs(Sin(38*f)))-TAJump(16,22,5)-TAJump(25,32,7);
            if(f<17)
            {
                int u=Tw(0,7,-6,3)-Tw(10,16,0,6);
                Line(-11,12,u,0,TAWood);Line(-11,11,u,-1,TATan);
                Line(u,0,x,y-2,Ice);
            }
            else TAPlate(0,17,7);
            int s=f<11||f is >=16 and <=24?1:-1;
            if(f<29)TAArt(x-5*s,y-2,s,"a...ggg....","ga.gyygga..",".oggyyyykb.","gg.agggga..","a...aaa....");
            else TAArt(x-5*s,y-2,s,"....i.i.ii.","i...i.i.iwi",".wwwwwwwwkw","i...i.i.iwi","....i.i.ii.");
            if(f is 8 or 12 or 17 or 23)Star(x,4,2,Cream);
            if(f is >=28 and <=33)Star(1,4-(f-28),2,Gold);
        }
        void TADango()
        {
            TAPlate(0,18,9);
            int x=Tw(0,6,-7,0)+Tw(10,15,0,7)-Tw(18,26,0,14)+Tw(30,35,0,7);
            int y=13-TAJump(2,9,4)-TAJump(11,18,4)-TAJump(23,30,4)+Tw(30,35,0,3);
            int d=Tw(6,15,2,-2)+Tw(18,26,0,4);
            Line(x-2*d,y+4,x+2*d,y-6,TATan);
            Line(x-2*d,y+3,x+2*d,y-7,Cream);
            for(int i=0;i<3;i++)
            {
                int bite=i==0?7:i==1?16:27;
                int u=x+(1-i)*d,v=y-5+i*4;
                if(f<bite)
                {
                    NOval(u,v,3,3,TADeep);Disk(u,v,2,i==0?Pink:i==1?White:TALime);
                    Dot(u-1,v-1,White);
                }
                else if(f-bite<4)
                {
                    int a=f-bite;
                    Dot(u-2-a,Math.Min(17,v+a),Cream);Dot(u+1+a,v-a,Gold);Dot(u,Math.Min(17,v+a*2),White);
                }
            }
            if(f>=29)
            {
                // A last shower of rice flour lands on the empty lacquer plate.
                for(int j=0;j<5;j++)
                {
                    int h=Math.Min(17,6+(f-29)*3+j%3);
                    Dot(j*3-6,h,j%2==0?Cream:White);
                }
                if(f>=32)Star(6,14,1,Gold);
            }
        }
        void TANotes()
        {
            NBox(-11,13,23,7,TADeep);Line(-10,13,10,13,TATan);
            for(int i=0;i<7;i++)
            {
                bool hit=f<11?i==f%3:f<23?i==6-f%3:i%3==f%3;
                int x=-10+3*i;
                NBox(x,14,2,5,hit?Spectrum[i]:White);
                if(i!=2&&i!=6) NBox(x+1,14,2,2,TADeep);
            }
            for(int j=0;j<12;j++)
            {
                int age=f-j*3;
                if(age<0||age>=13)continue;
                int s=j<4?-1:j<8?1:j%2==0?1:-1;
                int u=s*(7-age/2)+R(Sin(age*30)),v=11-age;
                int color=j<4?Pink:j<8?Cyan:Gold;
                Line(u+1,v,u+1,v-5,TADeep);
                Line(u,v,u,v-5,color);Line(u,v-5,u-2*s,v-4,color);
                NOval(u-1,v,2,1,color);Dot(u-2,v,White);
            }
            if(f>=24)
            {
                int h=-2-TAJump(24,35,3);
                TAArt(-4,h-4,1,".yyyyyyyy",".yggooggw",".y......y",".y......y",".y......y","yy.....yy",
                    "yg.....yg");
            }
        }
        void TASake()
        {
            int x=Tw(1,8,-10,-6), y=Tw(1,8,12,7)+Tw(23,31,0,6);
            int q=Tw(13,17,8,4)+Tw(21,27,0,5), v=Tw(13,17,15,10)+Tw(21,29,0,4);
            if(f is >=7 and <=24)
            {
                TAArt(x-5,y-4,1,"..kkkk.......",".kvoogk..kk..","kvlvgggkkgokk",
                    "kvvlvgkrkggak","kvvvvgktkaaak",".kvvvkk..kk..","..kkk........");
                int target=Tw(7,11,x+7,7);
                if(f<=15)
                {
                    for(int j=0;j<=7;j++)
                    {
                        int u=x+7+(target-x-7)*j/7;
                        int h=y-1+(v-y)*j*j/49;
                        Dot(u,h,Ice);Dot(u,h+1,(j+f)%3==0?White:Cyan);
                    }
                }
                if(f>15&&f<21)Dot(x+7,y+f-15,Ice);
            }
            else TAArt(x-4,y-6,1,"...ooo...","...gog...","..kvvvk..","..klvvk..","...rrr...",
                  "..rkrrr..",".kvvlvvk.","kvllvvvkk","kvlvvvgvk","kvvvvggvk",".kvvvvvk.","..kkkkk..");
            TAArt(q-5,v-1,1,"kkkkkkkkkkk","rgggggggggr",".rtttttttr.","..urrrrru..","....rrr....","...urrru...");
            if(f>=11) Line(q-3,v,q+3,v,Ice);
            if(f is >=17 and <=25)Star(q-2,v-4,1+f%2,Gold);
            if(f>=24)
            {
                int h=Tw(24,33,3,-3);
                for(int j=0;j<3;j++)
                    Arc(j*4-4,h+R(2*Sin(f*46+j*53)),j==1?2:1,j==1?2:1,0,360,j==1?Gold:Cream);
            }
        }
        void TAFireflies()
        {
            int x=Tw(1,10,-9,0);
            TAArt(x-4,10,1,"..sssss..","..i...i..",".i.....i.","swi.....s","si......s",
                "si......s","s.......s",".icccccs.","..sssss..");
            int cap=Tw(9,13,0,7)-Tw(30,34,0,7);
            TAArt(x+cap-3,8-TAJump(9,14,4)-TAJump(29,34,4),1,"bgggggb","baaaaab");
            for(int j=0;j<7;j++)
            {
                int age=Math.Clamp(f-8-j,0,9);
                int a=j*360/7+f*8;
                int u=x+(j%3-1)*2,v=12+j%4;
                if(f<22)
                {
                    u=R(u+(R(7*Cos(a))-u)*age/9.0);
                    v=R(v+(R(4*Sin(a))-v)*age/9.0);
                }
                else
                {
                    int k=Math.Clamp(f-22-j/2,0,7);
                    u=R(7*Cos(a)*(7-k)/7.0+u*k/7.0);
                    v=R(4*Sin(a)*(7-k)/7.0+v*k/7.0);
                }
                if((f+j*3)%5==0)Disk(u,v,2,TAFern);
                Disk(u,v,1,(f+j)%2==0?TALime:Mint);Dot(u,v,Cream);
            }
            if(f is >=22 and <=30)NightHeart(0,0,4,Mint);
        }
        void TACarrot()
        {
            int x=Tw(1,8,-9,0),lift=Tw(10,17,0,9),wiggle=f is >=10 and <=16?f%3-1:0;
            int y=12-lift+Tw(20,25,0,4);
            x+=wiggle+Tw(18,23,0,7)-Tw(23,30,0,14);
            TAArt(x-3,y,1,".bbbbb.","bogggob","bogooob",".oogoob",".ooooo.",".baago.","..oog..","..ao...","...o...");
            TAArt(x-4,y-5,1,"...jjf...","jj.fjf.jj","fjffjfjff",".fjffjff.","...fff...");
            if(f<=17)
            {
                int h=Tw(0,9,-9,0);
                NOval(h,16,7,3,TAWood);NOval(h,15,6,2,TATan);
                Dot(h-3,14,TAWood);Dot(h+2,16,TAWood);
            }
            else
            {
                NOval(0,17,7,2,TAWood);NOval(0,16,5,1,TADeep);
                if(f<24) for(int i=0;i<6;i++)Dot((i-3)*3,15-TAJump(17,24,3+i%3*2),TATan);
                if(f>=26) TAHeart(2,6-(f-26));
            }
        }
        void TAMedicine()
        {
            for(int s=-1;s<=1;s+=2)
            {
                int start=s<0?0:11;
                if(f<start)continue;
                int x=s*Tw(start,start+5,11,6), y=Tw(start,start+5,11,14)-TAJump(start,start+7,3);
                int c=f<20?(s<0?Rose:Cyan):f<30?Spectrum[(f+3)%7]:Lilac;
                TAArt(x-4,y-6,1,"..aaaaa..","...sis...","..ssiss..","..i...i..",".i.....i.",
                    "swi.....s","si......s","si......s","s.......s",".s.....s.","..sssss..");
                for(int j=0;j<4;j++)
                {
                    int w=j==3?2:3;
                    Line(x-w,y+j,x+w,y+j,c);
                }
                Dot(x-2,y+1,White);Dot(x+1,y+2,Ice);
                if(f>=start+4)for(int j=0;j<3;j++)
                {
                    int age=(f-start+4*j)%12;
                    int u=x-s*age/3,v=y-7-age;
                    Arc(u,v,1+age%2,1+age%2,0,360,c);
                    Dot(u,v-1,White);
                }
            }
            if(f>=22 && f<31)
            {
                int h=7-(f-22);
                NBox(-1,h-3,3,7,White);NBox(-3,h-1,7,3,White);
                Line(0,h-2,0,h+2,Rose);Line(-2,h,2,h,Rose);
            }
        }
        void TAGame()
        {
            int x=Tw(0,9,-9,0)+Tw(11,16,0,6)-Tw(21,26,0,6);
            int y=12-TAJump(0,9,2)-TAJump(11,16,1)+Tw(30,35,0,2);
            NBox(x-10,y-5,21,11,TADeep);
            NBox(x-9,y-4,4,9,Cyan);NBox(x+6,y-4,4,9,Rose);
            NBox(x-4,y-3,9,7,Night);
            Line(x-9,y,x-7,y,TADeep);Line(x-8,y-1,x-8,y+1,TADeep);
            Dot(x+7,y,f%2==0?White:TADeep);Dot(x+8,y-1,Gold);
            if(f<22)
            {
                Line(x-4,y+3,x+4,y+3,Mint);
                int u=x-3+f%7,v=y+1-R(3*Math.Abs(Sin(26*f)));
                NBox(u,v,2,2,Gold);Dot(u,v,White); Dot(x+3,y-2,Rose);
            }
            else
            {
                TAHeart(x,y);
                for(int j=0;j<3;j++)
                {
                    int a=f-22-3*j;
                    if(a>=0&&a<9)TAHeart(5*j-5,4-a);
                }
            }
        }
        void TARoast()
        {
            NOval(0,18,9,2,TADeep);
            for(int j=-2;j<=2;j++)
            {
                int coal=j*3;
                Disk(coal,17,2,TAWood);Dot(coal,16,Amber);
                int h=(j==0?5:3)+R(Sin(47*f+63*j)*2);
                for(int i=0;i<h;i++)
                {
                    int u=coal+R(Sin(i*41+f*43));
                    Line(u-1,15-i,u+1,15-i,Red); Dot(u,15-i,i<3?Gold:Amber);
                }
            }
            int x=Tw(1,8,-10,0),y=Tw(1,8,13,8)+Tw(14,19,0,2);
            if(f<23)
            {
                Line(x-10,y+2,x+8,y-1,TATan);
                TAArt(x-5,y-3,1,"......bbbk.","...urrtttrb",".urtttttrrk","brtttprrbb.",
                    "urrprrrbb..",".bbbbb.....");
                if(f>10)TASteam(x+1,y-4,0);
                if(f>=12)Line(11,12,Tw(12,18,9,1),y+1,TATan);
            }
            else for(int s=-1;s<=1;s+=2)
            {
                int u=s*Tw(23,29,2,10),v=7+Tw(27,33,0,4)-TAJump(23,28,2);
                TAArt(u-s*3,v-3,s,".ggrrb.","gyygttr","gyggtrb","gggotrb",".gorrb.","..bbb..");
                TASteam(u-s*3,v-4,s<0?2:5);
            }
            if(f>=26) TAHeart(0,5-(f-26));
        }
    }
}
