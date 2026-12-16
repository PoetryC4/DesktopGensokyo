// TH07.5 and TH08. Like the earlier sets, all the work here happens during export.
static partial class CastArt
{
    const int Suika=22, Wriggle=23, Mystia=24, Keine=25, Tewi=26, Reisen=27,
        Eirin=28, Kaguya=29, Mokou=30;

    sealed partial class Cel
    {
        bool Hakutaku => who == Keine && pose == Pose.Trick && frame != 0;

        void NightBack()
        {
            int n = Still ? 0 : N;
            if (who is Suika or Keine or Reisen or Kaguya or Mokou or Tewi)
            {
                int length = who switch { Kaguya => 37, Mokou or Reisen => 38, Tewi => 21, Keine => 29, _ => 30 };
                for (int j=8;j<=length;j++)
                {
                    int s = Air ? Math.Max(0,j-11)/2 : 0;
                    int x = 7+HeadX;
                    int flare = Math.Clamp((j-10)/5,0,3);
                    int left = x-1-s-flare+(j<11?2:0);
                    int right = Side ? x+22-Math.Max(0,j-13)/2 : x+21+flare;
                    for (int col=left;col<=right;col++)
                    {
                        int edge = Math.Min(col-left,right-col);
                        int shift = who==Kaguya ? Math.Max(0,4-edge) + (edge*3)%4 : (edge/2+1)%4;
                        if (who==Kaguya && edge<2 && j>28) shift+=2;
                        if (j+shift>length) continue;
                        char c = edge==0 || j+shift==length ? 'D' : edge==1 || edge%5==0 || j+shift>=length-2 ? 'd' :
                            edge%6==2 && j%9==2 ? 'H' : 'h';
                        Dot(col,HeadY+j,c);
                    }
                    // Draw each ribbon after the whole lock it wraps has been inked.
                    if (who==Mokou && j is 24 or 31)
                    {
                        Art(left,HeadY+j-2,"Rw..wR","wRwwRw",".wRRw");
                        if (!Side) Art(right-4,HeadY+j-4,"Rw..wR","wRwwRw",".wRRw");
                    }
                }
            }
            if(who==Suika)
            {
                foreach(int dir in new[]{-1,1})
                {
                    int x=17+dir*11;
                    for(int j=0;j<5;j++)
                    {
                        int u=x+dir*(j<3 ? j : 4-j);
                        Art(u,22+Offset+2*j,j%2==0 ? ".KK" : "KgK", ".KK");
                    }
                    Art(x-1,31+Offset+n,dir<0 ? ".KK.":"KKKK","KggK","KggK",".KK");
                }
            }
            if (who==Wriggle)
            {
                for(int v=0;v<15;v++)
                {
                    int left=Math.Max(0,9-v/2-(Air?5:0));
                    int right=Side?22-v/2:26+v/2;
                    for(int u=left;u<=right;u++)
                        Dot(u,v+17+Offset+(Air?n:0)+(v>8?(u/3%2):0),u==left || u==right || v==14 ? 'V' :
                            u<left+3 || u>right-3 || v==13 ? 'a' : (u+v/3)%6==0?'C':'c');
                }
            }
            if(who==Mystia)
            {
                string[] feathers = ["..M","..McM","..MCCM","..McccMM",".MvCcCccM","MCCcvcCccMM",
                    ".McccvvcCccM","..MvcCvvcCccM",".MCCcvvcvvccM","..McCvccvvvcM","...MvvvccvvM",
                    "..MCCcvcvvM","...MccvvvM","....MMvvM","......MM"];
                int lift = Air || Grab || pose==Pose.Skill ? 10+2*n : Still ? 16 : 15+n;
                for(int i=0;i<(Side?1:2);i++)
                    for(int j=0;j<feathers.Length;j++)
                        for(int u=0;u<feathers[j].Length;u++)
                            if(feathers[j][u]!='.') Dot(i==0?u:35-u,lift+j+Offset,
                                feathers[j][u] switch { 'C'=>'w','c'=>'W','v'=>'z',_=>'M' });
            }
            if(who==Eirin)
            {
                // Interleaved, offset links keep the braid attached during the grab frames.
                for (int j=0;j<6;j++)
                {
                    int u=7+HeadX-(Air?j*2:j/2)+j%2;
                    Art(u,14+HeadY+j*3,".DhdhhD","DhHdhhdD","DhhHhddD",".DdhdhD","..DDDD");
                }
                int end=Air ? 1 : 5+HeadX;
                Art(end,31+HeadY,"rrr..rrr","rTRrrRTr",".rRrrRr","..DhhD","..DhdD","..DdD");
            }
        }

        void NightHat(int x, int y)
        {
            int n = Still ? 0 : N;
            switch(who)
            {
                case Suika:
                    Art(x-5,y,"D","DtD","DYtD","DtYtD","DttYtD","DdtYttD",".DdtYttD",
                        ".DddttttD","..DddttdD","...DDDDD");
                    Art(x+18,y,".......D","......DtD",".....DtYD","....DtYtD","...DtYtdD",
                        "..DtYtdD",".DttYtdD","DttYttdD","DtttddD",".DDDDD");
                    Art(x+1,y+1,"rrr.........rrr","rTRrr.....rrRTr","rRRRRrrrrrRRRRr",".rrRRRrRrRRRrr","...rrr...rrr");
                    Art(x-5,y+2,".gW","..wWw","...ggW",".....w");
                    Art(x+21,y+2,"VvVcV","vCccV",".vcvV","..vv",".VvvV");
                    break;
                case Wriggle:
                    Line(x+6,y+7,x+1+n,y+1,'K');
                    Line(x+15,y+6,x+19-n,y+1,'K');
                    Art(x+n,y,".KK","KyK","KK");
                    Art(x+18-n,y,"KK","KyK",".KK");
                    Art(x+1,y+9,".hhd","hHhd","hhdd","hdD","hD");
                    break;
                case Mystia:
                    Art(x-1,y,"........VVVVVV",".....VVVccccccVV","...VVCCcccCccccvVV",
                        "..VCccccCHhHcccccvV","..VcccvvvccvvvvccvV",".VvvvgggggggggggvvvV",
                        "VgggWwwwwwWwwwwwWgggV","gWwwgwwWwwgwwWwwgwwWg",".ggg.ggggg.ggggg.ggg");
                    Art(x+7,y,".VVV","VCccV","VccvV",".VvV");
                    Art(x+1,y+4,"w..w..w..w..w..w",".ww....ww....ww");
                    Art(x-4,y+1,"wW..","gwwWg",".gWwwg","...ggg");
                    Art(x+15,y+1,"....Ww",".gWwwg","gwwWg","ggg");
                    Art(x-5,y+7,"D","dDD","dhhdDD","DhHHhhdD",".DhhddD","..DddD");
                    Art(x+18,y+7,".......D",".....DDd","..DDdhhd","DdhhHHhD",".DddhhD","..DddD");
                    break;
                case Keine:
                    if (Hakutaku)
                    {
                        Art(x-3,y,".t","tYt","tYyt","tyyyt","ttytyt",".tyyyyt","..tttt");
                        Art(x+17,y,".....t","....tYt","...tyYt","..tyyyt",".tytytt","tyyyyt",".tttt");
                        Art(x+15,y+1,"jjj..jjj","jAajjAaj","jjjaaajj","..jjj");
                    }
                    else
                    {
                        Art(x+2,y+4,".....VVVVVVVV","..VVVCCCCccccVV","VVcccvvvvccccvvVV",
                            "VVVVVcccccvvVVVVV","...VvaajaajavV","...VVvvvccccvV","....VVVVVVVVV");
                        Art(x+2,y,"..j....jj.....jj","..jAj.jAaj..jjAj","...jajjAajjjAaj","...jAaajajaaaj",
                            ".jjjjaaaaaajjaj","jAajjjjaaajj.jjj","jjj...jjjj");
                    }
                    break;
                case Tewi: case Reisen:
                    BunnyEars(x,y,n);
                    break;
                case Eirin:
                    // A folded cap with a high point and two small star maps.
                    Art(x-1,y,"..........VVVV","........VVCCCCVV","......VVCCcRRccCVV",
                        "....VVCccccRRcccccVV","..VVCCcwcRRRRRRccwcCVV","VVCcwCCccRRRRRRcCccwcCVV",
                        "VvcccccccccRRccwcccCccvV",".VvcwccccccRRccccccwcvV","..VvvvvvvvvvvvvvvvvvvV",
                        "...VVVDDDDDDDDDDDDVVV");
                    break;
                case Kaguya:
                    Art(x+1,y+7,"...hhHHhhhhhhhHHhh","..hhHhhhhhhhhhHhhhh","..hhhhhhdhhhhhdhhhh",
                        "..hhdhhhhdhhhhhdhhh","..ddhdddhdddhddhdhd","...DDDDDDDDDDDDD");
                    Art(x-1,y+11,"DdhhhD","DdhHhdD","Ddhhhhd","Ddhhhhd","Ddhhhhd","Ddhhhhd","Ddhhhhd",
                        "Ddhhhhd","DdhhhdD","DdhhhdD","DdhhhdD","DdhhdD",".DddD");
                    Art(x+18,y+12,"dhhdD","dhhdD","dhhdD","dhhdD","dhhdD","dhhdD","dhhdD","dhdD","ddD"); break;
                case Mokou:
                    Art(x,y,".....rr","....rwwr","...rwrwwr.........rrr","..rwrRrwwr......rrwwr",
                        ".rwwwRrRwwrrrrrrwwRwr","rRRRwwwwRrRwwRRwwRRwr","....rrRRrrwRRwrRwRwwr",
                        ".......rr.rrrr.rwwRwr","................rrRRr","...................rr");
                    Art(x-1,y+12,"Rw.wR","wRwRw",".R.R","DhdD","DddD");
                    break;
            }
        }

        void BunnyEars(int x,int y,int n)
        {
            bool flop = pose==Pose.Trick && who==Reisen && frame!=0 || Grab;
            for(int side=0;side<2;side++)
            {
                int tilt = side==0 ? n : -n;
                int root = Math.Clamp(side==0 ? x+4 : x+17,9,26);
                int outer = side==0 ? -1 : 1;
                string[] rows = flop ?
                    ["...ggggg","..gwwwwwg",".gwTTTTwwg","gwwTgggTwg","gwwg...gWg",".gg....gWg",".......gg"] :
                    who==Tewi ?
                    ["..gggg",".gwwwwg","gwwwwwWg","gwWwwwWg","gWggwwwwg","gg.gwwwwg","...gwwwwg","....gwwWg",".....gWWg","......gg"] :
                    ["..ggg",".gwwwgg",".gTTRwwg",".gTRggWg",".gRTg.gg","gTRwg","gTRg","gWwg","gWg","ggg"];
                int top = Math.Max(0, y+(flop?2:who==Tewi?1:-2)+(side==1?Settle:0));
                for(int j=0;j<rows.Length;j++)
                    for(int u=0;u<rows[j].Length;u++)
                    {
                        char c=rows[j][u];
                        if(c!='.') Dot(root+outer*(u-1+(j<4?tilt:0)),top+j,c);
                    }
                if(who==Reisen) Art(root-2,y+5,".ggg","gwWg",".ggg");
                else Art(root-2,y+6,".gwwg","gwwwg",".ggg");
            }
        }

        void Trousers(int u, int v)
        {
            // Both cuffs follow the feet used by Legs(), including the crossing stride.
            // Paint a complete far leg before the near one so the seals overlap naturally.
            bool full = who == Mokou;
            int start = v+8;
            for(int i=1;i>=0;i--)
            {
                Point foot = i==0 ? leftFoot : rightFoot;
                int hip = u+2+i*7;
                int end = full ? foot.Y-1 : Math.Min(start+6,foot.Y-3);
                int span = Math.Max(1,end-start);
                int Center(int j) => hip + (int)Math.Round((foot.X-hip)*(j-start)/(double)span);
                for(int j=start;j<=end;j++)
                {
                    int width = j==end ? 2 : j==start || j==end-1 ? 3 : 4;
                    int tx = Center(j);
                    for(int k=-width;k<=width;k++)
                    {
                        char ink = Math.Abs(k)==width ? 'V' : j>=end-1 || k==width-1 ? 'v'
                            : k==1-width && j<end-3 ? 'C' : 'c';
                        if(!full) ink = ink switch {'V'=>'V','v'=>'5','C'=>'7',_=>'6'};
                        Dot(tx+k,j,ink);
                    }
                }
                if (!full) continue;
                // White paper, red writing. Stagger the two pairs on the folds.
                int high=start+2-i, low=end-4+i;
                Art(Center(high)-2,high,i==0?"www.":".www",i==0?"wrw.":".wrw",
                    i==0?".wRw":"wRw.",i==0?".www":"www.");
                if(low>=high+4)
                    Art(Center(low)-2+i,low,i==0?".www":"www.",i==0?"wwrw":"wrww",i==0?"www.":".www");
            }
        }

        void EirinDress(int x, int y, int u, int v)
        {
            // Reverse the split at the belt. Keep each existing fold and edge.
            for (int j=0;j<=9;j++)
            for (int col=x+10;col<x+20;col++)
            {
                ref char ink = ref pixels[col,y+j];
                ink = ink switch { 'C'=>'A','c'=>'a','v'=>'j','V'=>'j',_=>ink };
            }
            Art(u,v+2,"jaawwwwwwccV","jaaawwwvcccV","jaaajwvvvvvV","jAaaawccCccV","jaaaawcccccV",
                "jaaajwccccvV","gWWwwwwwwWWg");
            Art(x+3,y+4,"..w..Cw....w..w","...CC...w...A..","w.C.w......w.A.",".w.....w......w");
            Art(x+1,y+8,"vVVvVVvccaaaKKjKKj","vVVVVVvccaajjKKKKK","vVVvVVvvcaajjKjKjK",
                "gwwwwWwwWWwwwWwwwg",".gWggwWggWwgWggWg");
        }

        void NightDress(int x,int y,int u,int v)
        {
            void Shirt() => Art(u+1,v+2,"gwwwggwwwg","gwwwaawwwg","gwwaaaawwg","gwwwajwwwg","gwwwajwwwg","gWWWjWWWWg");
            switch (who)
            {
                case Suika:
                    Shirt();
                    Art(x+2,y+6,"..w..w....w..w..",".ww..ww..ww..ww.","wWw.wwWwwWww.wWw","RvrRvrRvrRvrRvrr");
                    Art(u,v+7,"jAAaaajaaaaj","jjaaaaajaajj");
                    break;
                case Wriggle: case Mokou:
                    Shirt();
                    Trousers(u,v);
                    if(who==Mokou)
                        Art(u,v+2,"vcwwWwwWwwcv","wcwwwwwwwwcw","wcwwwgwwwwcw","wcwwwwwwwwcw",
                            "wcwwwgwwwwcw","WvWWWWWWWWvW","VgccccccccgV","VvvvccvccvvV");
                    else Art(u,v+7,"V5555555555V","V6666776666V");
                    break;
                case Mystia:
                    Art(x+1,y+5,".a..a...a....a..a","aAaaAaccaAccaAaaAa",".aa..aaAaaAaa..aa","..a....aa.a....a");
                    Art(u+2,v+3,"AawwwwaA","aAaaaaAa",".aaAAaa.","...aa");
                    break;
                case Keine:
                    Art(u,v+2,".wwgwwwwgww",".wwgaaagwww","..wgaajgww","..wgaajgww","..wgaajgww","..ggjaajgg");
                    Art(x+1,y+6,".ww..ww...ww..ww.",".WW..WW...WW..WW.","vvvvvvvvvvvvvvvvvv",
                        "wwWWwwWwwwwWwwWWww","gwwggwwgwwgwwggwwg");
                    break;
                case Tewi:
                    Art(u+4,v+2,".ll.","lttl",".ty.",".tt.","..t.");
                    Art(x+1,y+8,"WwwWWwwWWwwWWwwWWw","ggwggwwggwwggwwggg");
                    break;
                case Reisen:
                    Art(x+1,y+4,"..gWwwWwwWwwWwwg","..gWwwWwwWwwWwwg",".gWwwWwwwWwwWwwWg",".gWwwWwwwWwwWwwWg",
                        "gWwwWwwwwWwwwWwwWg","gWwwWwwwwWwwwWwwWg",".ggWggWggWggWggWg","..ggg..ggg..ggg");
                    Art(u+1,v+2,"vwwwaawwwv","vcWaaaWwcv","vccwRrwccv",".vccRrccv",".vccRyccv",".vccyyccv",".vvyccyvv");
                    break;
                case Eirin:
                    EirinDress(x,y,u,v);
                    break;
                case Kaguya:
                    for (int j=2;j<=13;j++)
                    {
                        int inset=Math.Max(0,5-j/2);
                        for (int k=inset;k<20-inset;k++)
                            Dot(x+k,y+j,j==13?(k is <2 or >17?'g':k%3==1?'w':'W'):j==12?'w':
                                k==inset||k==19-inset||k%6==0?'j':k%6==1?'A':'a');
                    }
                    Art(x+2,y+5,"...y........y...",".ty.....t..yty..","..y..y.....tyt..",
                        ".tyyy....tt...y.","..y...y..tyt.yty","..yt.yty..y...y.",".t....y.........");
                    Art(u+2,v+2,"wWw..wWw","WwwwWwwW","..wWWw..","..W..W..",".w.ww.w.","..WwwW..");
                    break;
            }
        }

        void Gourd(int x,int y) => Art(x,y,"..rr","..tt",".VCCV","VCcccv","VcccvV",".rrRr",
            ".VCCV","VCwwcv","VcwRcv","VvwwvV",".VVVV");
        void Fire(int x,int y) => Art(x,y,"...R","..Rt","..RttR",".RtyytR","RtyYyyt","RtYYYyt",".Rtyyt","..RRR");
        void Carrot(int x,int y) => Art(x,y,"..l.l","...ll",".ttytt","tyYYtt","tyytt",".ttt",".tt","t");
        void Vial(int x,int y,char color)
        {
            Art(x,y,".ttt",".gWg",".gwg","gwwwg","gwWwg","gwwwg","gwwwg",".ggg");
            for(int j=4;j<=6;j++) for(int i=1;i<4;i++) Dot(x+i,y+j,(j==4 && i==1)?'w':color);
        }
        void Pages(int x,int y) => Art(x,y,".gggg..gggg","gwwwwggwwwwg","gwgggwWwggwg","gwwwwwWwwwwg",
            "gwgggwWwggwg","gWWwwwWwwwWg","gWWWWWgWWWWg",".MMMMMMMMMM");
        void ConsoleGame(int x,int y)
        {
            Art(x,y,".KKKKKKKKKKKKK","KMMggggggggMMMK","KMKgububbwgMRMK","KKKgbblybbgMyMK",
                "KMKgbbYybbgMMMK","KMMggggggggMMMK",".KKKKKKKKKKKKK");
            Dot(x+6+(Acting?N*2:Settle),y+3,'w');
        }
        void NightArms()
        {
            int y=Offset, n=Acting?N:0, up=Acting && frame==1?3:0;
            bool big=pose==Pose.Special;
            void Hands(int a,int b,int c,int d)
            {
                Arm(13,22+y,a,b+y);
                Arm(22,22+y,c,d+y);
            }
            switch(who)
            {
                case Suika:
                    if (big) { Hands(6,23+n*4,29,16-up); Gourd(27,10-up); }
                    else if(pose==Pose.Trick)
                    {
                        Hands(13,28,26,18-up); Gourd(25,10-up);
                        Line(21,18,26,16-up,'u'); Dot(27,19+n,'u');
                    }
                    else if(pose==Pose.Treasure)
                    {
                        Hands(19,25,26,25); Art(18+n,15,"t.....t","tyyyytt",".tsKst",".tyyyt",".waww.","vzzzzv",".d..d");
                    }
                    else if(pose==Pose.Skill) { Hands(10+n*6,20+3*n,25+n*5,22-n*4); Gourd(2,26+n); }
                    else
                    {
                        Hands(16,26,24,26); Gourd(17,20+y);
                        if(pose==Pose.Flourish)
                        {
                            for(int j=0;j<7;j++)
                            {
                                int h=32-3*j-4*frame;
                                Art(2+((j*9+frame*5)%23),h,"..WwwW",".WwWwwwW","WWwwwWWWW",".WWWW");
                            }
                            Gourd(15+4*n,25);
                        }
                    }
                    break;
                case Wriggle:
                    Hands(big ? 6 : 15, big?22+3*n:27, pose==Pose.Skill?25:26,24-up);
                    if(pose==Pose.Trick)
                    {
                        Art(12+n*5,28,".gllg","glll","ll","KK..KK..KK","..y...y...y");
                    }
                    else if(pose==Pose.Treasure) { Pages(10,25+n); Art(23,23-up,"K.K.K.K",".M...M.","KKK.KKK"); }
                    else if(pose==Pose.Skill) { Hands(10,16+n,25,16-n); Art(27,6-up,".y","yyy",".y"); }
                    else if(pose==Pose.Flourish) Art(13+3*n,21-up,".....l","....ll","l..lll..l",".lllllll","..ddddd");
                    else
                    {
                        Art(24+n*3,19+y-up,"..l",".lyl","lYwYl",".lyl","..l");
                        if(big) Art(3,17+3*n,".y","ywy",".y");
                    }
                    break;
                case Mystia:
                    Hands(14-n*2,26-up,25+n*2,25);
                    if(pose==Pose.Trick) Art(26+n*3,10-up,"..KKK","..K.K","..K.K","KKK.K","KK.KK");
                    else if(pose==Pose.Treasure) Art(14,22+n,"..ggggggg",".gWg...gWg","MtttttttttM","MtyyyyytjtM","MtttttttttM",".MMMMMMMMM");
                    else if(pose==Pose.Skill)
                    {
                        for(int i=0;i<3;i++) Art(4+i*10+n,17+i*4-up,".Cww","Cww","Ww","g");
                    }
                    else
                    {
                        for(int i=0;i<3;i++) Line(16+i*2,29+y,15+i*5+n*2,20+y-up,'t');
                        if(Acting)
                        {
                            Art(13+n*2,21-up,".rtt..rtt..rtt","rtyyrtyyrtyyt",".rrr..rrr..rrr");
                            Line(23+n*3,17,20+n*2,23-up,'M');
                        }
                    }
                    break;
                case Keine:
                    Hands(14,27,25+n*3,23-up);
                    if(pose==Pose.Trick)
                    {
                        Hands(7+n,19-up,28-n,19-up);
                        Art(26,10-up,".y","yYy",".y");
                    }
                    else if(pose==Pose.Treasure) Art(27+n,12+up,".gggg","gRwwRg","gwRRwg","gwRRwg","gRwwRg",".gggg");
                    else if(pose==Pose.Skill)
                    {
                        Art(3,20+n,"tttttttttt","tVVVVVVVVt","tVwVVwwwVt","tVVwVVVVVt","tVwwwVwwVt","tVVVVVVVVt","tttttttttt");
                        Line(24,23-up,10,22+n,'y');
                    }
                    else
                    {
                        Pages(13,23+y-up);
                        Line(20+n*3,27+y-up,27+n*2,21+y-up,'R');
                        if(pose==Pose.Flourish) Art(12+3*frame,23,".RRR","R...R","R...R",".RRR");
                    }
                    break;
                case Tewi:
                    Hands(17,27,24+n*2,25-up);
                    if(pose==Pose.Treasure) Art(19+n*2,18-up,"..rr","..yr",".jyYyj","jywYYyj","jyyRyyj","jyyyyyj",".jjjjj","..r.r");
                    else if(pose==Pose.Skill) { Hands(18,21+n,21,21-n); Art(26,12-up,"RR.RR","RTRTR",".RRR","..R"); }
                    else if(pose==Pose.Trick) Art(25+n*2,5+up,".w..w","..w..w","..w..w",".w..w");
                    else { Carrot(17+n*5,21+y-up); if(pose==Pose.Flourish)Carrot(26-n*4,15+4*n); }
                    break;
                case Reisen:
                    if(big)
                    {
                        Hands(10-n*3,22-up,27+n*3,21-up);
                        if(frame==1) { Art(13,14,"RRR","wYR"); Art(20,14,"RRR","wYR"); }
                    }
                    else if(pose==Pose.Treasure)
                    {
                        Hands(14,27,24,22-up); Line(23+n,16-up,19,27-up,'t'); Line(24+n,16-up,20,27-up,'y');
                        Art(14,26,"ggggggggggg","gWwwwwwwwWg",".gWWwwwWWg","..ggWWgg","..gggggg");
                    }
                    else if(pose==Pose.Skill) { Hands(11,27,25,26); Art(16+n*2,18-up,"..ggg",".gWWWg","gWuuuWg","gWubuWg","ggWWWgg","gRRRRRg","g.t.t.g","..y.y"); }
                    else if(pose==Pose.Flourish) { Hands(14,25,22,24-up); Art(15+n,21,"..K",".MK","MMMMMMMM","MbbbbbbM","M.KK.K.M","MMMMMMMM"); }
                    else { Hands(12,28,26+n,13+y+up); Art(24+n,12+y+up,"WwwW","gWWg"); }
                    break;
                case Eirin:
                    Hands(15-n,26,26+n,25-up);
                    if(pose==Pose.Skill) { Hands(13,29,24+n,12+up); Art(23+n,12+up,"osss","poo"); }
                    else if(pose==Pose.Trick)
                    {
                        Line(14,24,31,17+n*3,'u'); Line(24,24,7,20-n*3,'W');
                        Art(26,16+n*3,"..y",".yYy","..y");
                    }
                    else if(pose==Pose.Flourish) { Pages(9,25+n); Vial(22+3*n,21,'l'); }
                    else
                    {
                        Vial(21+(Acting?3*n:0),20+y-up,big? 'l':'u');
                        if(big || pose==Pose.Treasure)Vial(12+n*2,20+up,'P');
                    }
                    break;
                case Kaguya:
                    Hands(14,26,25+n,25);
                    if(big || pose==Pose.Skill) Fan(14+n*4,20-up);
                    else if(pose==Pose.Treasure)
                    {
                        Hands(17,21+n,23,27);
                        Art(5,25+n,"..gggggggggggg",".gwwwwwwwwwwwwg","gWWwwwWwwwwwwWWg",".gggggggggggggg");
                    }
                    else if(pose==Pose.Flourish)
                    {
                        Art(15+n*2,19-up,"..PP..yy",".PwwPtyyt",".aaaa.rrr","gwwwwwwwwg",".gggggggg");
                    }
                    else ConsoleGame(13+n*3,23+y-up);
                    break;
                case Mokou:
                    Hands(15,26,24+n*2,25-up);
                    if(pose==Pose.Flourish)
                    {
                        Art(14+n,21-up,"..vvv",".vyYyv","vyYYYyv",".vyytv","..vvv");
                        Art(20+n*2,16-up,".w","w",".w");
                    }
                    else if(pose==Pose.Skill) { Art(16+2*n,19-up,"gwwwg","gwRwg","gwwwg","gwRwg","gwwwg"); Fire(15,19+4*n); }
                    else if(pose==Pose.Trick && frame==0)
                    {
                        for(int j=10;j<36;j+=3) Art(10,j,".KKMMKKKKMMKKK","KKKKKKKKKKKKKK","KKMKKKKKKMMKKKK");
                        Fire(20,20);
                    }
                    else if(big) { Hands(6,21+3*n,29,21+3*n); Fire(1,15+3*n); Fire(27,15+3*n); }
                    else Fire(17+(Acting?5*n:0),18+y-up);
                    break;
            }
        }

        void NightDetails()
        {
            int n=Still?0:N;
            switch(who)
            {
                case Suika:
                    if(Grab) { Arm(13,22,17,26); Arm(22,22,23,26); Gourd(17,20); }
                    else if(Side) Gourd(3,23+n);
                    if(Air) Art(1,30+n,".ww....Www","wWWwwwwwWW",".WWWW");
                    break;
                case Wriggle:
                    if(Air || Grab) for(int j=0;j<3;j++) Art(1+j*5,22+3*n+j*4,".l","lYl",".l");
                    break;
                case Mystia:
                    if(Grab) for(int j=0;j<3;j++) Line(4+11*j,29+2*n+j,8+11*j,35+j,'y');
                    break;
                case Keine:
                    if(Step) Pages(14,23+Offset);
                    if(Air) Pages(4,35+N);
                    break;
                case Tewi:
                    if(Air) Art(4,34+n,"...y","..yYy","yyYYYyy",".tyYyt","..y.y");
                    break;
                case Reisen:
                    if(Air) Art(2,28+n,".Q..Q","..Q..Q",".Q..Q");
                    break;
                case Eirin:
                    if(Air) Vial(6,23+n,'u');
                    break;
                case Kaguya:
                    if(Air) Art(1,24+n,".jjjj","jaaaajj","jAaAaaaajj","..jjjjj");
                    break;
                case Mokou:
                    if(Air || Grab) { Fire(1,25+n); Fire(6,29-n); }
                    break;
            }
        }
    }
}
