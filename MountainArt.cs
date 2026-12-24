// TH09 / TH10. The waist and feet use the original anchors. Individual
// embroidery is redrawn along the changing hem on the seated cels.
static partial class CastArt
{
    sealed partial class Cel
    {
        void FestivalShoe(int x,int y)
        {
            switch(who)
            {
                case Aya:
                case Momiji:
                    Art(x-1,y,"gwwg","rRRrr","jMMMj",".K.K");break;
                case Medicine:
                case Yuuka:
                case Shizuha:
                    Art(x-1,y+1,"rRRr","rRTrR","rrrrr");break;
                case Hina:
                case Nitori:
                    Art(x-1,y-2,".KK","KMKK","KMMK","KyMK","KMggK","KKKKK");break;
                case Minoriko:
                    Art(x-1,y,".ps","ossop","opsss","ooopo");break;
                case Kanako:
                    Art(x-1,y+1,"awwa","aaajA","jjjjj");break;
            }
        }

        void FestivalCuff(int x,int y,int tx,int ty,bool horizontal)
        {
            if(who==Kanako)
                Art(x-2,y-1,".jAj","jAaaaj","jaaaj",".jaj");
            if(who is Sanae or Momiji or Suwako)
            {
                char trim=who==Sanae?'v':who==Momiji?'a':'c';
                int n=Math.Sign(horizontal?x-tx:y-ty);
                // Wide detached sleeves, edged twice in the costume colour.
                for(int k=0;k<4;k++)
                {
                    int dx=horizontal?n*(k+1):0,dy=horizontal?0:n*(k+1);
                    int w=k<2?3:2;
                    for(int p=-w;p<=w;p++)
                        Dot(tx+dx+(horizontal?0:p),ty+dy+(horizontal?p:0),
                            Math.Abs(p)==w?'g':k==1?trim:k==3 && p%2==0?trim:'w');
                }
            }
            if(who==Eiki || who==Medicine)Art(tx-2,ty-2,who==Eiki?"jaAaj":"rRRRr");
        }

        void FestivalDress(int x,int y,int u,int v)
        {
            void Blouse()=>Art(u,v+2,"gwwwgwwgwwwg","gwwwwggwwwwg","gwwwwgwwwwwg",
                 "gwwwwgwwwwwg","gwwwwgwwwwwg","gWWWWWWWWWWg");
            switch(who)
            {
                case Medicine:
                    Art(u,v+2,"gwwwgrrgwwwg","VgwrRRRRrwgv","VccrrRrrrccV","VccwyrcywccV","VccwcrrcwccV","VrwwrccrwwrV","VrrRrrrRrrrV","raaaaaaaaaar");
                    Art(x+1,y+6,"..rrr..rrr..rrr","rRwwRrrRwwRrrRwwRr","rrRRrrrrRRrrrrRRrr","gwWWwggwWWwggwWWwg");
                    Art(x+6,y+3,".rRRr","rRrrRr",".rRrr","..r");
                    break;
                case Yuuka:
                    // Windowpane checks bend around the pleats.
                    for(int j=1;j<10;j++)
                        for(int col=x+1;col<x+19;col++)
                        {
                            int r=Math.Abs(col-x-10),p=(r+1-(j/4))%4;
                            if(pixels[col,y+j] is not ('c' or 'C' or 'v'))continue;
                            if(j%4==0 || p==0)Dot(col,y+j,p==0 && j%4==0?'T':'C');
                            if(p==1 && j%4!=0)Dot(col,y+j,'v');
                        }
                    Art(u,v+2,"VcgwwggwwgcV","VcCwwyywwCcV","VvccwyywccvV","VcccvAAvcccV",
                        "VcCccyAccCcV","VvvvvjjvvvvV","VccvccccvccV","VccCvccvCccV");
                    break;
                case Aya:
                    Blouse();
                    Art(u+3,v+2,"rrrRrr","rRarrR","..rr","..rr","..rr");
                    Art(u,v+7,"VVVVVVVVVVVV","vvvvvyyvvvvv");
                    Line(u+1,v+3,u+4,v+8,'M');Line(u+10,v+3,u+7,v+8,'M');
                    if(pose is not (Pose.Idle or Pose.Special or Pose.Grab or Pose.Swing))
                        Camera(u+2,v+7+(Air?N:0));
                    Art(x+1,y+8,".vCCvvCCvvCCvvCCv");
                    break;
                case Komachi:
                    Blouse();
                    Art(u+3,v+2,".r..r","rrRRrr","rRrrRr","..rr");
                    Art(u,v+7,"VVVVVVVVVVVV","rRRRrrRRRrrR","rrRrrrrRrrrr");
                    for(int k=0;k<3;k++)Art(u+1+k*4,v+8,"yay","aja","yay");
                    Art(x+1,y+6,"...W..W..W..W..W","..w....ww....ww",".ww..ww..ww..ww","wwwwwwwwwwwwwwwwww");
                    break;
                case Eiki:
                    Art(u,v+2,"VaWWWWWWWWaV","VaaWwrrwWaaV","VcaaWrrWaacV","VccaayYaaccV","VcccaYyaccvV","VvccayayccvV","VttttttttttV","VyyyAyyyyyyV");
                    Art(x+2,y+5,"..y...yaay...y","..a..aa..aa..a",".y..aa....aa..y","y..aa......aa..y");
                    Art(x+1,y+9,"ayyyAyyyyyyyyAyyya");
                    break;
                case Shizuha:
                    Art(u,v+2,"VccccyyycccV","VcccayyyaccV","VcccayayaccV","VccaaaAAaccV","VccvccvcccvV","VvvvvvvvvvvV");
                    for(int j=2;j<=10;j++)for(int k=1;k<=18;k++)
                        if(pixels[x+k,y+j] is 'v' or 'c' or 'C' or 'W' or 'w')
                            Dot(x+k,y+j,j<4?'v':j<6?'c':j<8?k%3==0?'C':'R':k%3==0?'y':'t');
                    Art(x+1,y+10,".tjttjttjttjttjt","..t..t..t..t..t");
                    break;
                case Minoriko:
                    Art(u,v+2,"VccAaaaAaccV","VacAyYyAcaav","Vaaaytyaaaav","VaAaaAaaaaaV",
                        "VaaajjjjaaaV","VjjjaaaajjjV","VAcAajcaAaAV","VjjjjjjjjjjV");
                    for(int k=0;k<4;k++)
                        Art(x+2+4*k,y+5,"..y",".yy","..y",".yy");
                    Art(x+1,y+9,"jAAjaAAjaAAjaAAjaAj");
                    break;
                case Hina:
                    Art(u,v+2,"VgwwgwwgwwgV","VcgwwggwwgcV","VccgwwwwgccV","VcccaRRaccvV",
                        "VccwwrrwwccV","VccwRrrRwccV","VwwrrrrrrwwV","VVvvvvvvvvVV");
                    Art(x+3,y+3,".w..w..w..w..w","..ww....ww..w","..w..ww..w.w","..w.w..w.w.w",
                        "..w..www.w.w","...ww...ww",".....www");
                    break;
                case Nitori:
                    Art(u,v+2,"V8wwwggwww8V","V8ccwyywcc8V","V8cwyjyywc8V","V8ccwyywcc8V","V8cccayccc8V",
                        "V8cccayycc8V","jajjjyjjjjaj","jAjjjyyjjjAj");
                    Art(x+1,y+4,"VcccV...V....VcccV","VvvvV...V....VvvvV","VcycV...V....VcycV",
                        "VcccV...V....VcccV",".VVV....V.....VVV","CCvvCCCCvCCCCvvCCC");
                    break;
                case Momiji:
                    Blouse();
                    Art(u+3,v+2,".KMKK","..KMK","..KK","..KM","..MM");
                    Art(u,v+7,"rrrrrrrrrrrr","RrrRRRrrRRrR");
                    Art(x+2,y+5,"..R.......R","rTRRr...rTRRr",".Ryr...rRyRR","r.Rrr...rR.rR");
                    break;
                case Sanae:
                    Blouse();
                    Art(u,v+2,".wvvwwwvvww","..wvvwwvvw","...wvvvvw","....wvvw",".....vv");
                    Art(u,v+7,"VvvvvvvvvvvV","VCCvvCCvvCCV");
                    Art(x+2,y+6,"..w......w....w","..wwwww..ww...w","......ww..wwwww","..wwww.w......w","www..wwwwwwwwwwww");
                    break;
                case Kanako:
                    Art(u,v+2,"jawwjaajwwaj","jaawwwwwwaaj","jaaajjjjaaaj","jaajgwwgjaaj","jaagwWWwgaaj",
                        "jaajgwwgjaaj","jyyyjjjjyyyj","jAaaAAaaAAaj");
                    Art(x+2,y+4,"..Y....y....Y","..yy..yyy..yy",".y.yy.yaay.y.y",
                        "y...yyyaayy...y","..yy..y..y..yy","yyyyyyYYYYyyyyyy");
                    break;
                case Suwako:
                    Art(u,v+2,".gWWwggwWWg","..gwwggwwg","..ggwwwwgg","..cccwwccc",
                        "...VcccccV","..VccccccV","..VvvccvvV");
                    Art(x+4,y+4,".w..w...w..w",".wwww...wwww","wwwwww.wwwwww","w.ww.w.w.ww.w","w.ww.w.w.ww.w");
                    break;
            }
        }

        char SeatedHem(char c,int i,int v,int h)
        {
            if(who==Yuuka && (i%4==0 || v%4==1) && v<h-1)return i%4==0 && v%4==1?'T':'C';
            if(who==Shizuha)return v>=h-2?'t':v>=h-4?'C':c;
            if(who is Medicine or Momiji && v==h-2)return i%3==0?'r':'R';
            if(who is Minoriko or Eiki or Kanako && v==h-2)return i%3==0?'j':'y';
            return c;
        }

        void FestivalLap(int top)
        {
            switch(who)
            {
                case Komachi:
                    for(int i=0;i<3;i++)Art(12+4*i,top,"aya","yjy","aya");break;
                case Nitori:Art(9,top,"jyyjjjjjjjjjjjyyj");break;
                case Hina: Art(11,top,"..wwwww","ww.....w","w..ww..w","w.w..w.w","w..www.w",".ww...w","...www");break;
                case Sanae:Art(10,top+2,"..w...w....w","...ww..ww.w.",".www.w...ww");break;
                case Suwako: Art(15,top,".w..w","wwwwww","w.ww.w","w....w");break;
            }
        }


        void Camera(int x,int y)
        {
            Art(x,y,".MM..KKK","KggKMMMMK","KMMgggKMK","KKgubuKKK","KKgb5bKKK","KKKgggKKK");
        }

        bool FestivalArms()
        {
            if(pose==Pose.Idle) { FestivalIdle(); return true; }
            if(Acting) { FestivalAct(); return true; }
            if(HasParasol)
            {
                if(pose==Pose.Think)
                {
                    Arm(13,22+Offset,11,25+Offset);
                    Arm(22,22+Offset,20,20+Offset);
                }
                else
                {
                    // Far hand high on the shaft, near hand just below it.
                    // The near sleeve folds back from the elbow across the vest.
                    Art(10,20+Offset,
                        "....03.....ggg",
                        "..gopsp...gWwwg",
                        ".gWpsso...gwwwWg",
                        ".gWo30g...gWwwWg",
                        ".opspgWg..gwwWg",
                        "opssogwwggwwwWg",
                        ".opogWWwwwWWg",
                        "......gggggg");
                }
                return true;
            }
            if(who==Komachi && (pose is Pose.Stand or Pose.Hover || Side))
            {
                Arm(13,22+Offset,9,26+Offset);
                Arm(22,22+Offset,Side?21-2*Sway:24,28+Offset);return true;
            }
            if(who==Eiki && (Step || Grab))
            {
                int h=(Grab?14+N:25+Offset);
                Arm(13,22+Offset,17,27+Offset);Arm(22,22+Offset,26,h);
                Art(24,h-8,".jjj","jaAaj","jaYaj","jyyaj","jAyaj","jyAaj",".jyj",".jaj",".jaj",".jjj");
                return true;
            }
            if(who==Aya && Step)
            {
                Arm(13,22+Offset,11+Sway,28+Offset);
                Arm(22,22+Offset,26,25+Sway);
                Line(26,25+Sway,30,21+2*Sway,'j');
                Maple(26,16+2*Sway);
                return true;
            }
            if(who==Minoriko && (Side || Grab))
            {
                int h=(Grab?20+N:23+Offset);
                Arm(13,22+Offset,16,h+3); Arm(22,22+Offset,24,h+3);
                Art(14,h,"..rrr..rrr",".rTRRrrRTrRr",".rTTrrRRrTrr","jyyyyyyyyyyyj","jAtAtAtAtAtAj",
                    ".jaAaaAaaAaj",".jAtAtAtAtAj","..jyyyAyyyj","...jjjjjjj");
                return true;
            }
            if(who==Hina && (Air || Grab))
            {
                Arm(13,22+Offset,17,26+N);Arm(22,22+Offset,23,26+N);
                Art(17,21+N,"..MMM",".MsspM","..ppp","..wrg",".wwrrg","wwwrwwg","ggggggg");
                return true;
            }
            if(who==Momiji && Side)
            {
                Arm(13,22+Offset,10+Sway,27+Offset);
                Arm(22,22+Offset,24,(Air?25:29)+Offset);
                return true;
            }
            if(who==Medicine && Grab)
            {
                Arm(13,22+Offset,11+N,31+Offset);Arm(22,22+Offset,24+N,31+Offset);
                return true;
            }
            if(who==Sanae && Grab)
            {
                Arm(13,22+Offset,7+HeadX,11+Offset);Arm(22,22+Offset,19+N,28+Offset);
                return true;
            }
            if(who==Nitori && Grab)
            {
                Arm(13,22+Offset,6+HeadX,9+Offset);Arm(22,22+Offset,29+HeadX,9+Offset);
                return true;
            }
            if(who==Aya && Grab)
            {
                Arm(13,22+Offset,15+N,24+N);
                Arm(22,22+Offset,22+N,24+N);
                Camera(14+N,20+N);return true;
            }
            return false;
        }

        void FestivalDetails()
        {
            if(HasParasol)
            {
                // Free the near hand only for a prop, a gesture or a seated pose.
                int y=Offset;
                if(motion!=null || pose is Pose.Idle or Pose.Think or Pose.Sit)
                {
                    Line(14,20+y,11,25+y,'0'); Line(15,20+y,12,25+y,'3');
                    Art(9,24+y,".osp","opss",".psp");
                }
                Art(5,y+26,".....03",".0..03","03.03","0330",".00");
            }
            if(who==Medicine && Air)
                Art(2,34+N,"Q...z....P",".z..P",".P..z..Q",".....P....z");
            if(who==Suwako && Grab)
                Art(11+HeadX,16+Offset,".pp.........pp",".TT...rr....TT","......pp");
            if(who==Shizuha && Air)Maple(1,22+N*5);
            if(who==Momiji && (pose is Pose.Stand or Pose.Hover or Pose.Trick || Side))
            {
                int ox=2+(Air?4:0)+Sway, oy=22+Offset+(Air?-1:Sway);
                Art(ox,oy,"....KKKK","..KKgWWgKK",".KgwwwwwwgK",".KwwwwwWwwK","KwwWWWWWwwwK",
                    "KwwWwwwwWwwK","KwwWWwwWWwwK","KwwWwwwwWwwK",".KwWwwwwWwK",".KgwwwwwwgK","..KKgWWgKK","....KKKK");
                Maple(ox+2,oy+3);
                if(pose!=Pose.Trick)
                {
                    int h=29+Offset+(Air?-4:0);
                    Line(22,h+2,27,h-3,'K');Line(22,h+3,27,h-2,'j');
                    Art(25,h-11,".........g","........gW","........gW",".......gWg",
                        ".......gwg","......gwwg","......gwg",".....gwwg","y...gwwg",".y.gwwg","..yWWg","...yy");
                }
            }
            if(who==Hina && !Acting && pose!=Pose.Idle && !Air && !Grab)
                Art(14+HeadX,24+HeadY,"rrr...rrr","rRTr.rTRr","rRRRrRRRr",".rrRrRrr",".rRr.rRr");
        }

        // These small props live on the hands. They can stay readable at the
        // native 72 x 88 size, even without particles or a scene behind them.
        void FestivalIdle()
        {
            int y=Offset;
            void L(int u,int v)=>Arm(13,22+y,u,v+y);
            void R(int u,int v)=>Arm(22,22+y,u,v+y);
            switch(who)
            {
                case Medicine:
                    L(16,27); R(21,26);
                    Art(12+N,19+y,"....88.88","...8..8..8",".gWW..8.gWW","gwwwg.8gwwwg",
                        "w.w.w.8w.w.w","......8","..ll..8..l","..8ll.8.ll","...8ll8ll8","....8lll8",".....888");
                    break;
                case Yuuka:
                    L(11,25); R(23,27-N);
                    Art(21,23+y-N,"..gggg",".gW..Wg",".g...Wg....gg","gWWWWWWg..gWW",
                        "gWwwwWgg.gWg","gWWWgWgggWg",".gggggggg");
                    Art(27,34,"...y.y","..yytyy",".yytrtyy","..yttry","...yy.y",".l.8","..l88ll","...8l","...8");
                    Art(33-N,30+N,"u",".b","u");
                    break;
                case Aya:
                    L(15,26);R(22,25);
                    Art(13,22+y,"gggggggggg","gwgwwwgwWg","gwgggggwWg","gwgwggwwWg","gwgggggwWg","gwwwwwWWgg","ggggggggg");
                    Line(19,18+y,26,19+y+N,'M');Line(22,19+y,26,20+y+N,'y');Dot(27,19+y+N,'R');
                    break;
                case Komachi:
                    L(10,27+Settle);R(24,27+Settle);
                    break;
                case Eiki:
                case Sanae:
                    L(11,27);R(25,27);
                    Art(11,22+y,".ggggg...ggggg",".gwwwwgggwwwwg",".gWwggwgwggwWg",".gWwwwWgWwwwWg",
                        ".gWwggwgwggwWg",".gWwwwwgwwwwWg",".gggggWgWggggg","vvvvvvvgvvvvvv");
                    Art(14+N*2,21+y,"gg","gWg","gwg","gwg","gwg",".gg");
                    if(who==Sanae)Art(20,24+y,".8.8","8lll8","8lll8",".888");
                    else Art(20,24+y,".rrr","rwwr","rrrr");
                    break;
                case Shizuha:
                    L(14,29);R(27,23+N);
                    // The leaf drifts two pixels per step as the palm rises to catch it.
                    Maple(25-N,13+2*N);
                    Art(31,9+2*N,".y","t");break;
                case Minoriko:
                    L(15,22+N);R(22,22+N);
                    Art(15,18+y+N,"..YYy","ryYYyt","rTTyyRr","rRTTRRr",".rRRRr","..rrr");
                    Art(24+N,16+y,".W","W",".W");break;
                case Hina:
                    L(14-N,26);R(21+N,26);
                    Art(14,21+y,"...MMM","..MpssM","...ppp","..wrwWg",".wwrwwWg","wwwrrwwWg",".ggggggg");
                    Art(13+N,26+y,".P....P",".PP..PP","..PPPP");
                    break;
                case Nitori:
                    L(16,26);R(23+N,24-N);
                    Art(13,23+y,"KKKKKKK","KWWWWWgK","KgWMWggK","KgMMMgWK","KggMgggK","KKKKKKK");
                    int tx=25+2*N,ty=18-N+y;
                    Line(17,26+y,tx,ty+2,'M'); Line(18,26+y,tx+1,ty+2,'W');
                    Art(tx-2,ty,"gW..gW","gW..gW","gWWWWg",".gggg");
                    break;
                case Momiji:
                    L(12,28);R(29,11+N);Art(23,9+y+N,".opppp","opssss","pppp");break;
                case Kanako:
                    L(14,28-N);R(22,28-N);
                    Art(29,3+y+N,"..w",".wyw","..w");
                    Art(2,12+y-N,".w","wYw",".w");break;
                case Suwako:
                    L(12,27);R(25,26-N);
                    Art(24,19+y-3*N,".88..88","8wl88lw8","8KllllK8",".8llll8","8l8ww8l8","88wWWw88",".88..88");
                    break;
            }
        }
        void FestivalAct()
        {
            // Wind-up, release, follow-through. Keep a free side of the
            // silhouette to stage the large effects and moving props.
            int reach=N<0?0:N==0?1:2;
            int open=reach==0?1:reach==1?10:7;
            int high=reach==0?26:reach==1?13:18;
            (int l,int t,int r,int b)=(who,pose) switch
            {
                (Aya,Pose.Special)=>(14+N,21-Settle,22+N,21-Settle),
                (Nitori,Pose.Special) or (Aya,Pose.Treasure)=>(8-N,28+N,30+N,18+N),
                (Momiji,Pose.Special)=>(12,28-N,26,11+N),
                (Komachi,Pose.Special)=>(12-3*N,27+N,23-3*N,20+N),
                (Kanako,Pose.Special)=>(8,23+4*N,30,19+8*N),
                (Medicine,Pose.Skill) or (Nitori,Pose.Trick) or (Hina,Pose.Treasure)=>(16,26-N,20+N,23+N),
                (Momiji,Pose.Trick) or (Yuuka,Pose.Trick) or (Komachi,Pose.Trick)=>(11+N*2,25-N,20+open,high+3),
                (Minoriko,Pose.Trick) or (Hina,Pose.Special) or (Shizuha,Pose.Special)=>(5,22+6*N,30,22-6*N),
                (Sanae,Pose.Trick) or (Eiki,Pose.Flourish) or (Suwako,Pose.Trick)=>(7,18-N*2,28,18+N*2),
                (Eiki,Pose.Special) or (Aya,Pose.Skill) or (Sanae,Pose.Skill) or (Shizuha,Pose.Flourish)=>(14,26,23+N*5,20-Settle*4),
                (Komachi,Pose.Treasure) or (Momiji,Pose.Treasure) or (Shizuha,Pose.Trick)=>(17,22+N,20,22+N),
                (Minoriko,Pose.Skill) or (Kanako,Pose.Trick) or (Momiji,Pose.Skill)=>(14-N,27,22+N,27),
                (Shizuha,Pose.Skill) or (Hina,Pose.Skill) or (Suwako,Pose.Treasure)=>(12,19+N,24,19-N),
                (_,Pose.Treasure) or (_,Pose.Skill)=>(13,27+N,22,23-Settle*4),
                (_,Pose.Flourish)=>(15-open,25+N,20+open,high),
                _=>(15-open,high+3,20+open,high)
            };
            Arm(13,22,l,t);Arm(22,22,r,b);
            if(who==Aya && pose==Pose.Special)Camera(14+N,17-Settle);
        }
    }
}
