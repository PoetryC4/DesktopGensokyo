// Hands in the ordinary loops carry the little props. For the six solo
// performances their large stage counterparts can leave the hands entirely.
static partial class CastArt
{
    sealed partial class Cel
    {
        int FanHeight => Step?27-step.Dip:Air?19:pose==Pose.Idle?24-Settle:28;
        bool JourneyArms()
        {
            int d=Float, k=Step?step.Swing:N;
            void Both((int l,int t,int r,int b) hands)
            {
                var (l,t,r,b)=hands;
                Arm(13,22+Offset,l,t+Offset);
                Arm(22,22+Offset,r,b+Offset);
            }
            if(Acting)
            {
                Both((who,pose) switch {
                    (Iku,Pose.Special) => (5,17+5*N,30,18-6*N),
                    (Iku,Pose.Treasure) => (18,25,26+3*N,23+2*N),
                    (Tenshi,Pose.Special) or (Parsee,Pose.Trick) => (21,26+N,14,24-N),
                    (Tenshi,Pose.Trick) or (Yuugi,Pose.Treasure) or (Murasa,Pose.Special) => (10-5*N,25+N,27+3*N,20+10*N),
                    (Tenshi,Pose.Treasure) or (Yuugi,Pose.Trick) or (Parsee,Pose.Skill) => (16,23+N,22,22+N),
                    (Yamame,Pose.Special) or (Yamame,Pose.Trick) => (8+4*N,15-4*N,27+2*N,15+4*N),
                    (Parsee,Pose.Special) or (Kogasa,Pose.Treasure) or (Satori,Pose.Treasure) => (10,19+N,25,19-N),
                    (Yuugi,Pose.Special) or (Utsuho,Pose.Special) or (Nue,Pose.Treasure) => (9-N,16-6*N,26+N,16-6*N),
                    (Satori,Pose.Trick) or (Orin,Pose.Skill) or (Nue,Pose.Skill) => (15,24-N,21,24+N),
                    (Orin,Pose.Special) or (Byakuren,Pose.Treasure) => (22,27,28+N,26+2*N),
                    (Koishi,Pose.Treasure) => (7-N*3,12+3*N,26,11-2*N),
                    (Nazrin,Pose.Special) or (Kogasa,Pose.Special) => (6-N*2,21-N*5,28+N,21-N*4),
                    (Ichirin,Pose.Special) or (Shou,Pose.Special) => (17,26,28+N*3,22-N*4),
                    (Ichirin,Pose.Treasure) or (Shou,Pose.Trick) or (Byakuren,Pose.Special) => (17,23+N,19,23+N),
                    (Murasa,Pose.Skill) => (11,28,25+N,11-N),
                    (Byakuren,Pose.Skill) => (13,27,29+N,25+3*N),
                    (_,Pose.Special) => (8,20-N*4,28+N,20+N*4),
                    (_,Pose.Trick) => (10+N*3,26+N*3,27,17+N*5),
                    (_,Pose.Treasure) => (14-N*3,25+N,24+N*3,26+N),
                    (_,Pose.Skill) => (8,18+N*4,28,19-N*3),
                    _ => (7+N*3,21+N*5,29-N*3,21+N*5)
                });
                return true;
            }
            if(pose==Pose.Idle)
            {
                Both(who switch {
                    Iku=>(16,27,29,22-d),Tenshi=>(16,23-d,21,22-d),
                    Kisume=>(10,20,25,20),Yamame=>(7,23-d,19+d,28),
                    Parsee=>(20,26,14,25),Yuugi=>(12,23-d,24,23-d),
                    Satori=>(12,20-d,19,27),Orin=>(6+d,19-d,27,27),
                    Utsuho=>(9,28,26,27+d),Koishi=>(8,31,27,31),
                    Nazrin=>(10,24-d,26,25+d),Kogasa=>(11,FanHeight,24,21+d),
                    Ichirin=>(11,25,28,22-d),Murasa=>(10,27,28,12-d),
                    Shou=>(16,26,19,26),Byakuren=>(17,24,19,24),
                    _=>(9,20-d,26,20+d)
                });
                return true;
            }
            if(Grab)
            {
                Both(who switch {
                    Iku=>(16,23+N,21,23-N),Tenshi=>(6+N,17-4*N,29+N,17+4*N),
                    Kisume=>(6,21,29,21), Yamame=>(14,27-N,21,27-N),Parsee=>(19,26,14,24),
                    Yuugi or Byakuren=>(8+N,12-N,21,25+N),
                    Satori or Utsuho=>(10-N,29,25+N,29),
                    Orin=>(14+N,23,21-N,23),Koishi=>(6,21+N*5,29,21-N*5),
                    Nazrin=>(11,27+N,25,27-N),Ichirin=>(14,24+N,20,24-N),
                    Murasa=>(8-N,24+N,28+N,22-N),Shou=>(16,28+N,24+2*N,29+N),
                    _=>(17,25,20,25)
                });
                return true;
            }
            if(!Side && pose!=Pose.Stand)return false;
            (int,int,int,int)? hold=who switch {
                Iku when Air=>(5,19+k,29,18-k),
                Tenshi when Step=>(8,14-k/3,28,14+k/3),
                Tenshi when Air=>(21,27,15,26),
                Kisume=>(9,23,27,23),Yamame when Air=>(12+k,10,24,23),
                Parsee=>(21,26,14,25),Yuugi when Air=>(8,27,29,23-k),
                Yuugi when !Side=>(10,29,27,26),
                Satori=>(17,26,19,26),
                Orin when Air=>(21,27,29,26),
                Utsuho=>(9,27,Side?24-k:25,29),
                Koishi when Air=>(7,21-k,30,23+k),
                Nazrin=>(11,27,25,27),
                Kogasa=>(11,FanHeight,Side?25+k:25,27),
                Ichirin=>(16,25,20,25),Murasa=>(10,28,Side?24-k:25,29),
                Shou=>(9,28,27,25),Byakuren when !Side=>(16,26,19,26),
                Nue=>(10,28,Side?25-k:25,28),
                _=>null
            };
            if(hold is null)return false;
            Both(hold.Value);
            return true;
        }

        void JourneyDetails()
        {
            int y=Offset,d=Float;
            bool idle=pose==Pose.Idle, seatDown=pose==Pose.Sit;
            bool carrying=Side || pose==Pose.Stand || idle;
            switch(who)
            {
                case Iku:
                    if(idle) Art(24,14+y-d,"....gggg","...gWwwwg","..gwwwwwwg","gWwwwwwWWg","gWwWwwWWg",".ggggggg");
                    break;
                case Tenshi:
                    if(idle)Art(15,18+y-d,".88..l8","8ll8ll8",".rTTTr","rTssTTr","rTTTTRr",".rRRRr","..rrr");
                    if(Air)
                    {
                        Art(1,36,"....y.........................tR","...yYy...........RRRRRRRRRRRRRT","KKKyYYytTTTTTTTTTTTTTTTTTTTTTTR",
                            "yyyYYYyYYYYYYYYYYYYYYYYYYYYYtR","KKKyYYytTTTTTTTTTTTTTTTTTTR","...yYyRRRRRRRRRRRRRRRRRRR","....y");
                        Art(21,34+N,"gWw","gww","KMMK","KMMMK","KKKKK");
                    }
                    break;
                case Kisume: Bucket();break;
                case Yamame:
                    if(idle)
                    {
                        int x=6+d;
                        Line(x,23,19+d,28+y,'W');Line(x,23,7,34,'w');Line(x,23,13,30,'g');
                        Art(7,26+y,"..w",".w..w","w....w.","....w...w","...w..ww","www.ww","wwww");
                    }
                    break;
                case Parsee:
                    if(idle || Grab)Art(28,20+y,"...8","..8l8","...8","8","l8","8");
                    break;
                case Yuugi:
                    if(idle || pose==Pose.Stand)
                    {
                        int x=idle?11:20,v=idle?20+y-d:22+y;
                        Art(x,v,".rrrrrrrrrrrr","rtyYYYYyyyyytr",".rTTRRRRRRRRr","..rRRRRRRRRr","....rrrrrr",".....rRRr","....rrrrrr");
                    }
                    if(Air)Art(4,26+y,"...rrr","...tyt","..rtttr","..rtYtr","...rrr","..rtttr",".rtYtttr","rtYyttttr","rtytttttr",".rrtttrr","...rrr");
                    break;
                case Satori:case Koishi:
                    ThirdEye();
                    if(idle && who==Satori)Art(4,27+y,"M.M.M","MMMMM","MyMyM",".MMM");
                    if(idle && who==Koishi)
                    {
                        // Lean on both hands. One toe taps while the other heel swings.
                        for(int v=37+y;v<44;v++)for(int i=10;i<27;i++)pixels[i,v]='\0';
                        Foot(14,35,11+d*2,39-d);Foot(20,35,24-d,38+d);
                    }
                    break;
                case Orin:
                    if(Air)Art(1,34,"KgggKKKKKKKKKKKKKKKKKKKKKKKK","KMMgMMggMMggMMggMMggMMgMMgMK",
                        ".KMgMMggMMggMMggMMggMMgMMgK","..KKKKKKKKKKKKKKKKKKKKKKKK","....KggK...........KggK","...KgMMgK.........KgMMgK","...KgMMgK.........KgMMgK","....KggK...........KggK");
                    break;
                case Utsuho:
                    Art(Side?16:14,21+y,"..KKKK",".KrrrrK","KrTRRRrK","KrRYwRrK","KrRKyRrK",".KrRRrK","..KKKK");
                    if(idle)Art(29,3+d,".yyy","y..y","...y","..y","..y","..y");
                    if(pose is not (Pose.Special or Pose.Trick))ControlRod();
                    break;
                case Nazrin:
                    if(carrying || Grab || seatDown)Dowsers();
                    if(Air)for(int j=0;j<3;j++)Art(3+j*10,36+((j+frame)%2),".dd...dd","dHhd.dHhd",".dhhhhhhD",".dhHhhKhdD","..dhhhhhdo","...ddddD");
                    break;
                case Kogasa:
                    if(!WideAct && !Grab)Parasol();
                    break;
                case Ichirin:
                    if(!WideAct)Unzan();
                    if(carrying || seatDown)Art(13,23+y,".yyyy","yA..Ay","y....y","y....y","yA..Ay",".yyyy");
                    if(Air)Art(1,34,".....PppP.....PppP.....PppP","...PppssppPPpppssppPPpppssppP","PPppssssssssssssssssssssssppP",
                        "PpppssppppssssssssssssssssppP",".PppppppppppppppppppppppppP","..PPPPpppPPPPpppPPPPpppPPP","......PPPP...PPP....PPP");
                    break;
                case Murasa:
                    if(carrying || seatDown)Anchor(8,seatDown?y+22:24+y);
                    if(Step)Art(8+step.Swing,35+step.Dip,"u..............b","b..............u","........b","........u");
                    if(Air)Art(1,35,"....V..........................V","....VVVVVVVVVVVVVVVVVVVVVVVVVVVV","....VWWWWWWWWWWWWWWWWWWWWWWWV",
                        ".....V666666666666666666666V","......VVVVVVVVVVVVVVVVVVVVV","..b...uubb...ubb..ubbu...ubb","buuubbbuuuuuubuuuubuuuuububb","..bb....bb...bbb...bbb");
                    break;
                case Shou:
                    if(idle)
                    {
                        for(int v=35+y;v<44;v++)for(int i=9;i<29;i++)pixels[i,v]='\0';
                        Art(5,34+y,"..VccKKccKKcccKKccKKccV",".VKccKKccKKcccKKccKKccKV","VccKccKKccKKcKKccKKccKccV",
                            "VcccKccKccKKcKKccKccKcccV",".VVVccccKKcccccKKccccVVV","...VVVVVVVVVVVVVVVVVVV");
                        Art(4,40+y,"..VaaaaaaaaaaaaaaaaaaaaaV",".VyyyyyyyyyyyyyyyyyyyyyyyV","..VVVVVVVVVVVVVVVVVVVVVVV");
                    }
                    if(carrying || Grab || seatDown)
                    {
                        int z=Grab?21+frame*4:seatDown?29:idle?30:Air?12+N:16+y;
                        Pagoda(Grab?22:idle || seatDown?26:Air?27:24,z);
                        if(!Grab && !idle && !seatDown)
                        {
                            Line(7,12,8,42,'V');Line(8,12,9,42,'y');
                            Art(5,7,"..V",".VyV",".VyV","VyYyV","VyYyV",".VyV","..V",".aYa","a...a");
                        }
                    }
                    if(Air)Art(2,38,"....yy.....yyy.....yyy","...yYYyyyyyYYYyyyyyYYYyy",".yyYYYYYYYYYYYYYYYYYYYYYy","yYYyyyYYYYYyyyyYYYYyyYYYYyy",".yy...yyyyy....yyyy..yyyyy");
                    break;
                case Byakuren:
                    if(Air)Art(2,36,".yyy.....................yyy","yAYayyyyyyyyyyyyyyyyyyyyyAYay","yaAayKAAKAAKAKKAKAAKAAKKaAay",
                        "yaAayKKAKAKKKAAKKAKKKAAKaAay","yAYayyyyyyyyyyyyyyyyyyyyyAYay",".yyy.....................yyy");
                    if(idle || pose==Pose.Special)Art(16,22+y,".ss.ss",".sssss","ossso","opppo",".ooo");
                    break;
                case Nue:
                    if(idle)Bonsai();
                    else if(Step || pose==Pose.Stand)
                    {
                        for(int i=0;i<3;i++)Line(6+i,22,11+i,40,"KrK"[i]);
                        Art(2,16,"r..r..r","r..R..r","R..R..R","rR.R.Rr",".rRRRr","..rrr","...r");
                        if(Step)Art(3,38+y,"..KKKK......KKKKK.....KKKK","KKMMMMKKKKKKMMMMMKKKKKMMMMKK","KMMKKMMMMMKKMMMMMMMKKKKMMMMK",".KKKKKKKKKKKKKKKKKKKKKKKKKK");
                    }
                    break;
            }
        }
    }
}
