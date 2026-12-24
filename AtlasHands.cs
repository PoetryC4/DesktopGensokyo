static partial class CastArt
{
    sealed partial class Cel
    {
        bool AtlasArms()
        {
            int y=Offset;
            void Hands(int l,int t,int r,int b)
            {
                Arm(Side?15:13,22+y,l,t+y);
                Arm(Side?23:22,22+y,r,b+y);
            }
            if(pose==Pose.Idle)
            {
                int d=Settle;
                switch(who)
                {
                    case Hatate: Hands(19,27,25,24-d);break;
                    case Sunny: Hands(13,28,26,23);break;
                    case Luna: Hands(18,27,21,27);break;
                    case Star: Hands(18,26-d,24,26);break;
                    case Kyouko: Hands(18,26,24,26-d);break;
                    case Yoshika: Hands(14,29,23,28);break;
                    case Seiga: Hands(19,26,25,25-d);break;
                    case Tojiko: Hands(21,25,15,25-d);break;
                    case Futo: Hands(13,29,28,24);break;
                    case Miko: Hands(18,26,23,25);break;
                    case Mamizou: Hands(14,28,26,22);break;
                    case Kokoro: Hands(19,26,17,27);break;
                    case Wakasagihime: Hands(17,27,26,19-d);break;
                    case Sekibanki: Hands(19,26,17,25);break;
                    case Kagerou: Hands(10,26-d,16,27);break;
                    case Benben: Hands(14,27-d,25,22); break;
                    case Yatsuhashi: Hands(14,26,24,26-d);break;
                    case Seija: Hands(9,28,23,28);break;
                    case Shinmyoumaru: Hands(17,26,26,25);break;
                    case Raiko: Hands(16,26,23,25-d);break;
                    case Sumireko: Hands(19,26,25,26-d);break;
                    case Kasen: Hands(18,27,19,26);break;
                    case Seiran: Hands(17,26,24,24-d);break;
                    case Ringo: Hands(19,26,26,26);break;
                    case Doremy: Hands(16,27,23,26);break;
                    case Sagume: Hands(15,26,24,26-d);break;
                    case Clownpiece: Hands(17,26,27,25);break;
                    case Junko: Hands(16,26,26,25);break;
                    case Hecatia: Hands(8,25,27,25-d);break;
                }
                return true;
            }
            if(Side)
            {
                int s=Step?step.Swing:2*N;
                switch(who)
                {
                    case Yoshika: Hands(29,24+N+Math.Sign(s),31,21+N+s%2);break;
                    case Wakasagihime: Hands(11,26+s/2,25,24-s/2-Math.Sign(s));break;
                    case Benben: case Yatsuhashi: Hands(16-s/3,27,25,24+s/3);break;
                    case Kyouko: case Seiran: Hands(16-s,28,25,25+s/3);break;
                    case Futo: case Junko: Hands(15-s/2,28,24+s/3,25);break;
                    case Clownpiece: Hands(17-s,27,29,21+s/2);break;
                    case Hecatia: Hands(10-s/2,26,26+s/2,25);break;
                    case Kagerou when Air: Hands(25,24,30,21+s);break;
                    default:return false;
                }
                return true;
            }
            if(Grab)
            {
                switch(who)
                {
                    case Sunny: case Seiran: case Shinmyoumaru: Hands(11-N,18,25-N,18);break;
                    case Luna: case Star: case Kasen: case Doremy: Hands(15,18+N,22,18-N);break;
                    case Yoshika: Hands(11+N,30,24+N,30);break;
                    case Tojiko: case Sagume: case Junko: Hands(20,26,15,25+N);break;
                    case Sekibanki: Hands(12,20+N,23,20-N);break;
                    case Kyouko: case Kagerou: case Ringo: Hands(9,21+2*N,26,21-2*N);break;
                    case Benben: case Yatsuhashi: Hands(14,26+N,24,25-N);break;
                    default:return false;
                }
                return true;
            }
            if(!Acting)return false;
            int reach=N*3;
            switch(who)
            {
                case Hatate: case Sumireko: case Sagume: Hands(17+N,24,25-N,24+N);break;
                case Sunny: case Seija: Hands(6,18+reach,29,18-reach);break;
                case Luna: case Star: case Ringo: Hands(15+reach,24+N,23-reach,24-N);break;
                case Kyouko: Hands(12-N,19-N,24+N,19-N);break;
                case Yoshika: Hands(8,21+N*2,27,21+N*2);break;
                case Seiga: case Miko: Hands(16,26,28-reach,19+reach);break;
                case Tojiko: case Kagerou: Hands(6+N,19-reach,29-N,19-reach);break;
                case Futo: case Shinmyoumaru: Hands(13,28,28,18+reach);break;
                case Mamizou: Hands(16+N,25-N*2,21-N,25+N*2);break;
                case Kokoro: case Hecatia: Hands(8,22+reach,27,22-reach);break;
                case Wakasagihime: Hands(8+N,25+reach,26+N,25-reach);break;
                case Sekibanki: Hands(9,22+Settle*4,26,22+Settle*4);break;
                case Benben: case Yatsuhashi when pose!=Pose.Trick: Hands(14+N,26+N*2,25-N,22+N);break;
                case Yatsuhashi: case Raiko: Hands(8,19+reach*2,27,19-reach*2);break;
                case Kasen: Hands(6+N,18+reach,19,25);break;
                case Seiran: Hands(20,25+N,28,23-N);break;
                case Doremy: Hands(14-N,24+N,22+N,25+N);break;
                case Clownpiece: Hands(10,24+N,29,15+reach);break;
                case Junko: Hands(10,24-N,25,24-N);break;
                default:return false;
            }
            return true;
        }

        void AtlasDetails()
        {
            int y=Offset,d=Settle;
            if(back)return;
            if(who==Sekibanki)
                Art(Side?13:11,(Side?19:20)+y,"VvccCccccccCvV","VvvvvccccvvvvV",".VvccjjjccCvV","..VvvvcvcvvV");
            if(who==Benben && (Still || Side || Grab || Acting))
            {
                int k=pose==Pose.Sit?y-2:y;
                for(int i=0;i<4;i++)Line(15,25+k+i,31+i,13+k+2*i,"RTtR"[i]);
                Line(17,30+k,25,23+k,'y');
                Art(24,22+k,".y.","y.y",".y.");
                Art(7,22+k,".......00000",".....00122210","...001222yyy10","..01222yy21110",".01222yy21t110",
                    "0122yy21t10110","022yy21t11010","012222111110","01121111110",".011111110","..0000000");
                Art(12+(Acting?N:0),26+k+(Acting?2*N:-d),"ops","pss",".po");
            }
            if(who==Yatsuhashi && (Still || Side || Grab || Acting) && pose!=Pose.Trick)
            {
                int k=24+y+d;
                for(int j=0;j<24;j++)
                {
                    int u=6+j,t=k-j/7;
                    string inks=j==0 || j==23?"KKKKKKKK":j==1||j==22?"Kq0M0MqK":j%5==1?"Kq0q0qtK":"KTrTrTrK";
                    for(int i=0;i<8;i++)Dot(u,t+i,inks[i]);
                }
                Art(13+(Acting?N:0),k+(Acting?N:0),"ops","pss",".po");
                Art(22,k-2,"ops","pss",".po");
                Dot(15+(Acting?N:0),k+1+(Acting?N:0),'R'); Dot(22,k-1,'R');
            }
            if(who==Kyouko && (Side || pose==Pose.Idle))
            {
                Line(20,36+y,29,18+y,'0');Line(21,36+y,30,18+y,'2');
                Art(11,33+y,".......0000",".....012210","....012y210","..00122y210",".0122y2y210","012y2y22y10","122y2y2110","012111000","..0000");
            }
            if(who==Seiran && (Side || pose==Pose.Idle))
            {
                Line(17,33+y,30,17+y,'0');Line(18,33+y,31,17+y,'2');
                Art(24,13+y,".0000","0122100","022222100","01222y22100",".0122yy22210","..0011yy2210","....00112210","......00110","........00");
            }
            if(who==Clownpiece && (Side || pose==Pose.Idle))
            {
                int x=Side?29:27,k=Side?y-3:y;
                Art(x-2,k+17,"01110",".0y0",".020",".020",".020",".010",".010");
                Art(x-4,k+8-d,".....R","....Rr","..R.RTR","..RTRtRr",".RTtyyTTr",".RtyYYytR",".rtYwYytR","..rtyytr","...rrrr");
                if(d!=0)Line(x-2,k+16,x+1,k+16,'r');
            }
            if(who==Hecatia && (Still || Side))
            {
                int k=17+y;
                for(int i=0;i<6;i++) {
                    Dot(13-i,k+3+i/2,i%2==1?'q':'Y');
                    Dot(22+i,k+3+i/2,i%2==1?'Y':'q');
                    Dot(22+i,7+HeadY+i*2,i%2==1?'q':'Y');
                }
                AtlasPlanet(2,k,1);AtlasPlanet(26,k-d,0);
            }
            if(pose!=Pose.Idle)return;
            switch(who)
            {
                case Hatate:
                    Art(22,18+y-d,".ttttt",".tYYYt",".tYwYt",".tYYyt",".ttttt","tyyyyt","tyMyyt","tyyyyt","tttttt");
                    Dot(24,20+y-d,d==1?'u':'b');break;
                case Sunny:
                    Art(23,15+y,"..yy",".ywwy","ywbuwy","ywubwy","yuubuy",".ybby","..yy","..yt","..yt");Dot(25+d,18+y,'w');break;
                case Luna:
                    Art(26,7+y-d,"...gg","..gwwg",".gwwwwgg","gwwwwwwwg",".gWWWWgg");break;
                case Star:
                    Art(19,21+y-d,"..bbb",".buwwb","buuuwub",".buuub","..bub","...b");Dot(22+d,22+y,'w');break;
                case Yoshika: Art(20,19+y,".u",".w",".b",d==1?".u":"..");break;
                case Seiga:
                    Art(21,21+y-d,"tyYYYt","tYRYyt","tyRyyt","tYRRyt","tyyRyt","tttttt");break;
                case Tojiko:
                    Art(27,29+y,".y","yY",d==1?"yyY":"yY",".Y","y");break;
                case Futo:
                    Art(21,20+y-d,"..ggggggggg","gwwwwwwwwwwwg",".gWwwwwwwwWg","...ggWWWgg");Dot(27+d,21+y-d,'b');break;
                case Miko:
                    Art(22,18+y,".000","02220","02Y20","02Y20","02220","02220","02220",".010",".010",".000");break;
                case Mamizou:
                    Line(20,20+y,30,23+y,'1');Art(28,20+y,".yyy","tyyy0",".0000");
                    Art(28,13+y-d,".gg","g..g",".gg","...g","..g");break;
                case Wakasagihime: Art(24,16+y-d,"yyyyyyy","yYyYyYy","y.y.y.y");break;
                case Seija: Art(4,23+y-d,"..R",".RRR","RRRRR","..R","..R","..R");break;
                case Shinmyoumaru:
                    Line(26,26+y,32-d,11+y,'w');Art(25,24+y,".gg","gwg","gg");break;
                case Raiko:
                    Line(16,26+y,27-d,20+y,'1');Line(24,26+y,13+d,21+y,'2');
                    Dot(27-d,20+y,'w');Dot(13+d,21+y,'w');break;
                case Sumireko:
                    Art(21,19+y-d,".ggggg","gwwwwwg","gwKKKwg","gwKQKwg","gwKzKwg","gwKKKwg","gwwgwwg",".ggggg");break;
                case Ringo:
                    for(int j=0;j<2;j++)
                    {
                        int x=22+j*6;
                        Line(x,18+y-j*d,x+j,28+y,'1');
                        Art(x-1,17+y-j*d,".P","PPP",".P",".W","WwW",".W",".8","8l8",".8");
                    }
                    break;
                case Doremy:
                    Art(10,22+y,"PP.........PP","PTTTPPPPPTTTP",".PTTTTTTTTTP",".PTTPPPPPTTP","PTTTTTTTTTTTP","PPPPPPPPPPPPP");
                    Art(26,15+y-d,".buub","bw...b","bu...b","b....b",".buub");break;
                case Sagume:
                    Art(14,22+y,"ggggggggg","gwwwwwwwg","gwgggggwg","gwwwwwwwg","gwgggwwwg","gwwwwwwwg","ggggggggg");
                    Line(19+d,26+y,26,21+y,'K');break;
                case Junko: AtlasPlanet(24,17+y-d,1);break;
            }
        }
    }
}
