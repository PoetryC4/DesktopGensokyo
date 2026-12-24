// TH07.5 and TH08. Like the earlier sets, all the work here happens during export.
static partial class CastArt
{
    const int Suika=22, Wriggle=23, Mystia=24, Keine=25, Tewi=26, Reisen=27,
        Eirin=28, Kaguya=29, Mokou=30;

    sealed partial class Cel
    {
        bool Hakutaku => who == Keine && pose == Pose.Trick && frame != 0;

        // Grow the back hair from the crown. Only the free ends respond to
        // movement, and each clump has its own length rather than a flat edge.
        void NightHair()
        {
            int length = who switch { Kaguya => 38, Mokou => 39, Reisen => 36, Tewi => 23, Keine => 30, _ => 31 };
            if (pose==Pose.Sit) length=Math.Min(length,42-HeadY);
            int swing = Still ? Settle : Grab ? -2*N : N;
            int x = 7 + HeadX;
            for (int j=8; j<=length; j++)
            {
                int free = Math.Max(0,j-15);
                int wind = Air ? Math.Min(x-2,(j-10)/2) : 0;
                int drift = swing*free/12;
                int flare = Math.Clamp((j-11)/4,0,3);
                if (who == Tewi) flare += j is 17 or 18 or 19 ? 1 : 0;
                if (who == Kaguya && j>=25) flare -= (j-24)/5;
                int tuck = Math.Max(0,j-length+5)/2;
                int left = Math.Max(1, x-flare-wind+drift+tuck);
                int right = Math.Min(34, x+21+(Side ? -free/2 : flare)+drift-tuck);
                for (int col=left; col<=right; col++)
                {
                    int edge = Math.Min(col-left,right-col);
                    int lockEnd = length - (who == Kaguya ? Math.Max(0,3-edge) + edge%3 :
                        (edge%7) switch { 0=>3, 1=>1, 2=>0, 3=>1, 4=>4, 5=>2, _=>1 });
                    if (j>lockEnd) continue;
                    char ink = edge==0 || j==lockEnd ? 'D' :
                        edge==1 || edge%7==4 || j>=lockEnd-2 || edge>7 ? 'd' :
                        edge is 2 or 3 && (j+edge==26 || j+edge==27 && who==Mokou) ? 'H' : 'h';
                    if (who==Kaguya && edge==3 && j>21) ink='d';
                    Dot(col,HeadY+j,ink);
                }
                if (who == Mokou && j is 24 or 31)
                {
                    // The tails of the paper ribbons lead the turn by one cell.
                    Art(left-1,HeadY+j-3,"rww..rr","wRwwwwr","rwwRwwR",".rwwrr");
                    if (!Side) Art(right-4,HeadY+j-3,"rr..wr","RwwwRw","wwRwwr","rrwwr");
                }
            }
        }

        void SuikaChains()
        {
            // Sway the weights opposite the direction of the stride.
            int sway = Still ? Settle : N;
            for (int dir=-1; dir<=1; dir+=2)
            {
                if (Side && dir>0) continue;
                int x=dir<0 ? 9 : 26, y=24+(pose==Pose.Sit?Math.Min(6,Offset):Offset);
                for(int link=0; link<5; link++)
                {
                    x=(dir<0 ? 9 : 26)+dir*Math.Min(5,link+1+link/2)-sway*link/3;
                    Art(x-1,y+2*link,link%2==0 ? "KMK" : ".K",link%2==0 ? "KgK" : "MK");
                }
                if (dir<0) Art(x-2,y+9,"..K",".KgK",".KMK","KgMMK","KKKKK");
                else Art(x-2,y+9,".KKK","KgWMK","KgMMK","KMMMK",".KKK");
            }
        }

        void NightWings()
        {
            // The tips point up on the leading stroke and fold against the
            // shoulders on landing. Keep a fixed root under the sleeve.
            string[] feathers = [
                "..M","..MwM","..MwwM","..MwWwM",".MwWWWwM","MwWzwWWwMM",
                "MwWWzwwWWwM",".MWwWzWWwWwM","MwWzWwzzWzWwM",".MWWzWwwzzWwM",
                "..MwWWzzWzzM",".MwWWzWzzWM","..MWWzWzzM","...MzWzzM",".....MMM" ];
            int lift=Air || Grab || pose==Pose.Skill ? 7+4*N : pose==Pose.Special ? 3+2*N : Settle;
            for (int i=0; i<(Side?1:2); i++)
                for (int j=0; j<feathers.Length; j++)
                    for (int u=0; u<feathers[j].Length; u++)
                    {
                        char ink=feathers[j][u];
                        if (ink=='.') continue;
                        int fold = Step ? Math.Max(0,3-u/4) : 0;
                        Dot(i==0 ? u+fold : 35-u, 16+j+Offset-lift*(13-u)/13+fold,ink);
                    }
        }

        void NightBack()
        {
            int n = Still ? Settle : N;
            if (who is Suika or Keine or Reisen or Kaguya or Mokou or Tewi) NightHair();
            if (who == Suika) SuikaChains();
            if (who == Wriggle)
            {
                for (int v=0; v<16; v++)
                {
                    int left=Math.Max(0,9-v/2-(Air?5:0));
                    int right=Side?23-v/2:26+v/2;
                    for(int u=left;u<=right;u++)
                    {
                        int edge=Math.Min(u-left,right-u);
                        int hem = edge/3%2 + (edge<4 ? n : 0);
                        int tail = v>8 ? hem*(v-8)/6 : 0;
                        Dot(u,v+17+Offset+(Air?n:0)+tail,
                            edge==0 || v==15 ? 'V' : edge==1 || v==14 ? 'j' :
                            edge<4 || v==13 ? 'a' : (u+v/3)%6==0?'C':'c');
                    }
                }
            }
            if (who == Mystia) NightWings();
            if (who == Eirin)
            {
                int u=7+HeadX;
                for (int j=0; j<6; j++)
                {
                    u=Math.Max(1,7+HeadX-(Air?2*j:j<4?j:4)+j%2+n*j/4);
                    Art(u,14+HeadY+j*3,".DhdhhD","DhHdhhdD","DhhHhddD",".DdhdhD","..DDDD");
                }
                Art(u,31+HeadY,"rrr..rrr","rTRrrRTr",".rRrrRr","..DhhD","..DhdD","..DdD");
            }
        }

        void NightHat(int x, int y)
        {
            int n = Still ? 0 : N;
            switch(who)
            {
                case Suika:
                    int horn = Math.Clamp(x,6,9);
                    Art(horn-6,y,"D","DdD","DtdD",".DhtDD",".DdhhtDD","..DdhthdD",
                        "..DddthhdD","...DddthdD","....DddtdD","......DDD");
                    Art(horn+17,y,".........D",".......DdD","......DdtD","....DDthD",
                        "...DDthdD","..DdthddD",".DdthddD","DdhthdD","DdtddD",".DDD");
                    Art(x+1,y,".rrr...........rrr","rTRRrr.......rrRTr","rRRRTRrrrrrrrRTRRr",
                        "rRRrrRRrTRrRRrrRRr",".rrRRrrRrrRrrRRrr","...rrr......rrr");
                    Art(horn-6,y+3,"..gW","..wW.g","...W.wW","....gW");
                    Art(horn+19,y+3,"..VcvV",".VvCCcV","..VcvV","...cv","...VcV","....vV");
                    break;
                case Wriggle:
                    Line(x+6,y+7,x+1+n,y+1,'K');
                    Line(x+15,y+6,x+19-n,y+1,'K');
                    Art(x+n,y,".KK","KyK","KK");
                    Art(x+18-n,y,"KK","KyK",".KK");
                    Art(x+1,y+9,".hhd","hHhd","hhdd","hdD","hD");
                    break;
                case Mystia:
                    Art(x-1,y,".........VVVVV","......VVVCCcccVVV","....VVCCcccccccccVV",
                        "...VCcccccvvccccccvV","..VCcwccvvccvvccwccvV",".VccvwwcccccCccwwvccvV",
                        ".VvvvvvvvwwwwvvvvvvvvV","VgggWwwwwwWwwwwwWggggV","gWwwgwWwwgwwWwwgWwwWgg",".ggg.gggg.ggggg.gggg");
                    Art(x+8,y,".VVV","VCccV","VccvV",".VvV");
                    Art(x-4,y+1,"wW..","WwwWg","gWwwwg",".ggWwwg","...ggg");
                    Art(x+18,y+1,"....Ww",".gWwww","gwwwWg","gwwgg",".gg");
                    Art(x-5,y+7,"D","dDD","dhhdDD","DhHHhhdD",".DhhddD","..DddD");
                    Art(x+18,y+7,".......D",".....DDd","..DDdhhd","DdhhHHhD",".DddhhD","..DddD");
                    break;
                case Keine:
                    if (Hakutaku)
                    {
                        Art(x-3,y,".M","MwM","MwwM","MWwWMM","MWwwWWM",".MgwwWgM","..MgWWgM","....MM");
                        Art(x+17,y,"......M",".....MwM","....MwwM","..MMWwWM",".MWWwwWM","MgWwwgM","MgWWgM","..MM");
                        Art(x+15,y+2,"jjj..jjj","jAajjAaj","jjaAAaaj",".jajjjj","ja..ja","j....j");
                    }
                    else
                    {
                        Art(x+1,y+3,".....VVVVVVVVVV","..VVVCCCCccccccVV","VVCcccccCcCcccvvvVV",
                            "VVVvvvcvcvcvcvvvVVV","...VaaaaajaaaaaV","...VccvvvcvvvccV","...VvcccvvvcccvV",
                            "....VVVVVVVVVVV");
                        Art(x+3,y,".jj...jjj...jj","jAAj.jAAaj.jAaj","jaaajjAajjjaajj",".jjAjaaaajaaj",
                            "....jjjaajjj","......jjj");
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
                    Art(x+1,y+7,"...hhHHhhhhhhhHHhh","..hhHhhHhhhhhHhHhhh","..hhhhhhdhhhhhdhhhh",
                        "..hhdhhhhdhhhhhdhhh","..ddhdddhdddhddhdhd","...DDDDDDDDDDDDD");
                    Art(x-1,y+11,"DdhhhD","DdhHhdD","Ddhhhhd","Ddhhhhd","Ddhhhhd","Ddhhhhd","Ddhhhhd",
                        "Ddhhhhd","DdhhhdD","DdhhhdD","DdhhhdD","DdhhdD",".DddD");
                    Art(x+18,y+12,"dhhdD","dhhdD","dhhdD","dhhdD","dhhdD","dhhdD","dhhdD","dhdD","ddD"); break;
                case Mokou:
                    Art(x-1,y,"....rr.............rr","...rwwr...........rwwr","..rwwRwr.......rrwwRwr",
                        ".rwwRRwwrr...rrwwwRRwr","rwwRRwwwwwrrrwwwRwwwr","rRRwwwwrrRwwwRrrwwwRr",
                        ".rrrRRRrrwRrRwrRRRRr","....rrr..rrrrr..rrr");
                    Art(x-1,y+12,"Rw.wR","wRwRw",".R.R","DhdD","DddD");
                    break;
            }
        }

        void BunnyEars(int x,int y,int n)
        {
            // Draw from each fixed root outwards. Only the free half bends.
            // Tewi listens with one ear at a time, then pricks up both.
            for (int dir=-1; dir<=1; dir+=2)
            {
                bool listen = who==Tewi && pose==Pose.Trick && (n==1 || n==0 && dir==-1);
                bool down = who==Reisen && (pose==Pose.Trick && frame!=0 || pose==Pose.Nap || Grab);
                bool folded = who==Tewi && !listen && !Grab;
                int root = Math.Clamp(dir<0 ? x+4 : x+17,9,26);
                int top;
                string[] rows;
                if (folded)
                {
                    top = y + (dir<0 ? 3 : 2);
                    rows = ["..ggggg",".gwwwwwg","gwwwwwwwg","gWWgwwwwWg","ggg.gwwwWg",
                        "....gwwwWg","....gwwwWg","....gwwWWg","....gwwWg",".....gWg","......g"];
                }
                else if (down)
                {
                    top = y + 2;
                    rows = ["...ggggg","..gwwwwwg",".gwTrrTwwg","gwTrTTggWg","gwwWgg.gWg",
                        "gWgg...gwg","gg.....gWg","........g"];
                }
                else
                {
                    top = y - 2 + (pose==Pose.Idle && dir==1 ? 1+Settle : 0);
                    rows = who==Tewi ?
                        ["..ggg",".gwwwg","gwwwwg","gwwwwg","gwwwWg","gwwwWg","gwwWg","gwwWg",".gWg","..g"] :
                        ["..gggg",".gwwwwg","gwwTTwwg","gwTrrgWg","gwTrTggg","gwTrWg",
                         "gwTTWg","gwWWg","gwwWg","gWWg",".gg"];
                }
                for(int j=0;j<rows.Length;j++)
                {
                    int distance=folded ? Math.Max(0,j-3) : Math.Max(0,rows.Length-j-2);
                    int lean=Step || Grab ? -n : Still ? dir*Settle : dir*n;
                    int shift = (Air ? -4 : lean)*distance/6;
                    for (int u=0;u<rows[j].Length;u++)
                    {
                        char c=rows[j][u];
                        if (c!='.') Dot(Math.Clamp(root+dir*(u-2)+shift,0,35),top+j,c);
                    }
                }
                if (who == Reisen) Art(root-2,y+6,".MMMg","gWwwg",".gMM");
                else Art(root-1,y+5,"gwwg","gWg",".g");
            }
        }

        void Trousers(int u,int v)
        {
            // Close the seat above the leg split, even when the feet spread apart.
            if(who==Mokou)
            {
                if(seat>=4)return; // the crossed legs have their own silhouette
                Art(u+2,v+9,"vccccccv","vccvvccv",".vvVVvv.");
            }
            // Back leg first, including on the two passing strides.
            for(int i=1;i>=0;i--)
            {
                Point foot=i==0?leftFoot:rightFoot;
                int hip=u+2+i*7, start=v+8;
                if(who==Mokou)
                {
                    GatheredLeg(hip,start,foot,i==0);
                    continue;
                }
                int end=Math.Min(start+6,foot.Y-3);
                for(int j=start;j<=end;j++)
                {
                    int width=j==end?2:j==start || j==end-1?3:4;
                    int tx=hip+(int)Math.Round((foot.X-hip)*(j-start)/(double)Math.Max(1,end-start));
                    for(int k=-width;k<=width;k++)
                        Dot(tx+k,j,Math.Abs(k)==width?'V':j>=end-1 || k==width-1?'5':
                            k==1-width && j<end-3?'7':'6');
                }
            }
        }

        // Shape each leg separately. The waist and the ankle stay pinned,
        // while the loose cloth bows out over the knee and folds into a band.
        void GatheredLeg(int hip,int start,Point foot,bool near)
        {
            int span=foot.Y-1-start;
            int outside=near?-1:1;
            int Center(int row)
            {
                double t=row/(double)span;
                int bow=Air || Step?0:outside;
                return hip+(int)Math.Round((foot.X-hip)*t+4*bow*t*(1-t));
            }
            for(int row=0;row<=span;row++)
            {
                int left=span-row;
                int x=Center(row);
                string fold=left switch
                {
                    0 => "VvV",
                    1 => "VccvV",
                    2 => "VvVcVvV",
                    3 => "VvCccvcvV",
                    _ when row<2 => "VccvV",
                    _ when row<=3 => "VcccvvV",
                    _ when row<=4 => "VCccccvvV",
                    _ => near?"VCCcccvvvV":"VCcccvcvvV"
                };
                // The extra pixel at the knee belongs on the outside.
                int edge=x-(fold.Length-(near?0:1))/2;
                for(int j=0;j<fold.Length;j++) Dot(edge+j,start+row,fold[j]);
            }
            // The paper seals sit above the gathering, clear of the shoe.
            int high=span==11?2:near?3:2, mark=Center(high+1);
            if(span>=11)
            {
                Art(mark-1,start+high,"www","wrw","www");
                int low=span-5;
                Art(Center(low+1)-1+outside,start+low,"www","wRw","www");
            }
            else if(span>=8)
                Art(mark-2,start+high,near?"www.":".www",near?"wrw.":".wrw",
                    near?".wRw":"wRw.",near?".www":"www.");
            else Art(mark-1,start+2,"www","wrw","wRw");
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
                    int swing=Step ? -N : Air ? -2 : 0;
                    for (int j=2;j<=13;j++)
                    {
                        int inset=Math.Max(-1,5-j/2);
                        for (int k=inset;k<20-inset;k++)
                        {
                            int dy = j>=10 && (k<3 || k>16) ? -1 : 0;
                            Dot(x+k+(j<7 ? 0 : swing),y+j+dy,j==13?(k%3==1?'g':'W'):j==12?'w':
                                k==inset||k==19-inset||k%6==0?'j':k%6==1?'A':'a');
                        }
                    }
                    Art(x+2+swing,y+5,"...y........y...",".ty.....t..yty..","..y..y.....tyt..",
                        ".tyyy....tt...y.","..y...y..tyt.yty","..yt.yty..y...y.",".t....y.........");
                    Art(u+2,v+2,"wWw..wWw","WwwwWwwW","..wWWw..","..W..W..",".w.ww.w.","..WwwW..");
                    if (Still || pose==Pose.Rest)
                    {
                        Art(u-4,v+5,"..Vcc",".VvCc",".Vccc","Vvccc","Vcccv","Vccvg","VvvgW","VgWWg",".ggg");
                        Art(u+11,v+5,"ccV","cCvV","cccV","cccvV","vcccV","gvccV","WgvvV","gWWgV",".ggg");
                    }
                    break;
            }
        }

        void Gourd(int x,int y) => Art(x,y,"..rrr","..tyt",".VCCcV",".VccvV","..rrr",".VCCcV",
            "VCwwcvV","VcwRcvV","VvwwvvV",".VvvvV","..VVV");

        void StarBow()
        {
            int bend=frame==1?2:0;
            int grip=28+bend, draw=frame switch {0=>20,1=>13,_=>24};
            Arm(22,22,grip,23);
            Arm(13,22,draw,23);
            for(int j=-11;j<=11;j++)
            {
                int x=grip-j*j*(5+bend)/121;
                Dot(x,23+j,'M');
                Dot(x+1,23+j,Math.Abs(j)<2 ? 'r' : Math.Abs(j)>8 ? 'y' : 'a');
            }
            Line(23,12,draw,23,'W');
            Line(23,34,draw,23,'W');
            Art(22,11,".y","yYy",".y");
            Art(22,33,".y","yYy",".y");
            if (frame!=2)
            {
                Line(draw,23,32,23,'u');
                Art(31,22,"b","uwu","b");
                if (frame==1) Art(31,20,".u",".u","uwu","www","uwu",".u",".u");
            }
            else
            {
                Line(26,16,34,22,'u');
                Line(26,30,34,24,'u');
                Line(32,17,27,27,'W');
                Line(32,29,27,19,'W');
                Art(31,21,"..y",".yYy","yYwYy",".yYy","..y");
            }
        }

        void PhoenixAsh()
        {
            // Preserve the silhouette, eyes and seals as the fire travels up.
            int edge=frame==0 ? 41 : 20;
            for (int j=0; j<edge; j++)
                for (int i=0; i<36; i++)
                {
                    ref char ink=ref pixels[i,j];
                    if (ink=='\0' || ink is 'I' or 'i') continue;
                    if (frame==1 && j>=edge-2-i%3) ink=j+i%2==edge-1?'y':'t';
                    else ink = ink switch
                    {
                        'r' or 'R' or 'c' => 'v',
                        'w' when j<8 || j>27 => 'C',
                        'h' or 's' or 'w' or 'H' => 'M',
                        _ => 'K'
                    };
                }
            Art(13,13,"rrr....rrr","tR.....tR","Rt.....Rt");
            if (frame==0) Fire(16,29);
            else { Fire(5,13); Fire(25,13); }
            Art(3,20-9*frame,".R","ty","R");
            Art(30,25-7*frame,".y","tR");
        }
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
            Art(x-1,y+3+Settle,".pp","pss",".po");
            Art(x+12,y+3-Settle,".sp","pss",".op");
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
                        if (frame==0) { Hands(14,26,26,23); Gourd(23,18); }
                        else
                        {
                            Hands(13,28,28,16-up);
                            Art(23,11-up,"......VVVV","...VVVCCcvV","..VCCrwwcvV","rtVccrwRcvV","rtVvvrwwvvV",
                                "..VVVVvvvV","......VVV");
                            Line(19,19,23,15-up,'u');
                            Art(17,18,"rrr",".T");
                            Dot(22,19+n,'u');
                        }
                    }
                    else if(pose==Pose.Treasure)
                    {
                        Hands(19,25,28,25); Art(24+n,17-up,"t.....t","tyyyytt",".tKsKt",".tyyyt",".waww.","vzzzzv",".d..d");
                    }
                    else if(pose==Pose.Skill) { Hands(10+n*6,20+3*n,25+n*5,22-n*4); Gourd(2,26+n); }
                    else
                    {
                        Hands(16,26,24,26);
                        if(pose==Pose.Flourish)
                        {
                            for(int j=0;j<7;j++)
                            {
                                int h=32-3*j-4*frame;
                                Art(2+((j*9+frame*5)%23),h,"..WwwW",".WwWwwwW","WWwwwWWWW",".WWWW");
                            }
                            Gourd(15+2*n,24+frame);
                        }
                        else Gourd(17+Settle,20+y);
                    }
                    break;
                case Wriggle:
                    if (pose!=Pose.Skill) Hands(big ? 6 : 15, big?22+3*n:27,26,24-up);
                    if(pose==Pose.Trick)
                    {
                        int load=10+n*7;
                        Art(load,31-Settle,".....l....g","..gll.....u","glll.....ubu","ll......guug",
                            ".KK..KK..KK","KgyKKgyKKgyK");
                        Art(load,37,frame==1 ? ".K.K.K.K.K.K":"K.K.K.K.K.K");
                    }
                    else if(pose==Pose.Treasure) { Pages(10,25+n); Art(23,23-up,"K.K.K.K",".M...M.","KKK.KKK"); }
                    else if(pose==Pose.Skill) { Hands(10,16+n,25,16-n); Art(27,6-up,".y","yyy",".y"); }
                    else if(pose==Pose.Flourish) Art(13+3*n,21-up,".....l","....ll","l..lll..l",".lllllll","..ddddd");
                    else
                    {
                        if (!big && frame==1) Art(26,17,".l","lYl",".l");
                        else Art(24+n*3,19+y-up,"..l",".lyl","lYwYl",".lyl","..l");
                        if(big) Art(3,17+3*n,".y","ywy",".y");
                    }
                    break;
                case Mystia:
                    Hands(14-n*2,26-up,25+n*2,25);
                    if(pose==Pose.Trick)
                    {
                        Art(17,18,frame==1 ? "rrr":"rr",frame==1 ? "rTr":".T");
                        Art(27+n*2,11-frame*4,"..KKK","..KaK","..K.K","KKK.K","KK.KK");
                        if(frame==2) Art(1,11,"M...MM",".M.MwKt","..Mwww",".MMMWM");
                    }
                    else if(pose==Pose.Treasure) Art(14,22+n,"..ggggggg",".gWg...gWg","MtttttttttM","MtyyyyytjtM","MtttttttttM",".MMMMMMMMM");
                    else if(pose==Pose.Skill)
                    {
                        for(int i=0;i<3;i++) Art(4+i*10+n,17+i*4-up,".Cww","Cww","Ww","g");
                    }
                    else
                    {
                        for(int i=0;i<3;i++) Line(16+i*2,29+y,15+i*5+n*2,20+y-up-(frame==1 && i==2 ? 2 : 0),'t');
                        if(Acting)
                        {
                            Art(13+n*2,21-up,".rtt..rtt..rtt","rtyyrtyyrtyyt",".rrr..rrr..rrr");
                            Line(23+n*3,17,20+n*2,23-up,'M');
                        }
                    }
                    break;
                case Keine:
                    if(pose!=Pose.Trick) Hands(14,27,25+n*3,23-up);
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
                    if(pose!=Pose.Skill) Hands(17,27,24+n*2,25-up);
                    if(pose==Pose.Treasure) Art(20+n*2,21-up,"..rr","..yr",".jyYyj","jywYYyj","jyyRyyj","jyyyyyj",".jjjjj","..r.r");
                    else if(pose==Pose.Skill) { Hands(17,25+n,21,25-n); Head(); Art(26,12-up,"RR.RR","RTRTR",".RRR","..R"); }
                    else if(pose==Pose.Trick && frame==2) Art(29,4,".w..w","..w..w","..w..w",".w..w");
                    else if(pose!=Pose.Trick) { Carrot(17+n*5+Settle,22+y-up); if(pose==Pose.Flourish)Carrot(27-n*2,16+4*n); }
                    break;
                case Reisen:
                    if(big)
                    {
                        Hands(10-n*3,22-up,27+n*3,21-up);
                        if(frame==1) { Art(13,14,"RRR","wYR"); Art(20,14,"RRR","wYR"); }
                    }
                    else if(pose==Pose.Treasure)
                    {
                        Hands(14,27,24,24-up); Line(25+n,19-up,19,27-up,'t'); Line(26+n,19-up,20,27-up,'y');
                        Art(14,26,"ggggggggggg","gWwwwwwwwWg",".gWWwwwWWg","..ggWWgg","..gggggg");
                        if (frame==2) Art(21,20,"...l..l",".l....ll","...l","..ll");
                    }
                    else if(pose==Pose.Skill) { Hands(11,27,25,26); Art(21+n*4,23-up,"..ggg",".gWWWg","gWuuuWg","gWubuWg","ggWWWgg","gRRRRRg","g.t.t.g","..y.y"); }
                    else if(pose==Pose.Flourish) { Hands(14,25,22,24-up); Art(15+n,21,"..K",".MK","MMMMMMMM","MbbbbbbM","M.KK.K.M","MMMMMMMM"); }
                    else if(pose==Pose.Trick)
                    {
                        Hands(16,29,21,29);
                        Head();
                        if (frame>0) Art(28,17-frame*2,"..W",".W","WwwW",".WWW");
                    }
                    else { Hands(12,28,29,11+Settle); Art(26,10+y+Settle,"WwwW","gWWg"); }
                    break;
                case Eirin:
                    if(pose is not (Pose.Trick or Pose.Skill)) Hands(15-n,26,26+n,25-up);
                    if(pose==Pose.Skill) { Hands(13,29,24+n,12+up); Art(23+n,12+up,"osss","poo"); }
                    else if(pose==Pose.Trick) StarBow();
                    else if(pose==Pose.Flourish) { Pages(9,25+n); Vial(22+3*n,21,'l'); }
                    else
                    {
                        Vial(22+(Acting?2*n:0),21+y-up,big ? "lQu"[frame] : 'u');
                        if(big || pose==Pose.Treasure || pose==Pose.Idle)Vial(12+n*2,21+up,'P');
                        if(big && frame>0) Art(28,15-frame*2,"..u",".u.u","..u","u");
                    }
                    break;
                case Kaguya:
                    if(pose!=Pose.Treasure) Hands(14,26,25+n,25);
                    if(big || pose==Pose.Skill) Fan(14+n*4,20-up);
                    else if(pose==Pose.Treasure)
                    {
                        Hands(17,21+n,23,27);
                        Art(5,25+n,"..gggggggggggg",".gwwwwwwwwwwwwg","gWWwwwWwwwwwwWWg",".gggggggggggggg");
                    }
                    else if(pose==Pose.Flourish)
                    {
                        Art(15+n*2,22-up,"..PP..yy",".PwwPtyyt",".aaaa.rrr","gwwwwwwwwg",".gggggggg");
                    }
                    else ConsoleGame(13+n*3,23+y-up);
                    break;
                case Mokou:
                    if (!big) Hands(15,26,24+n*2,25-up);
                    if(pose==Pose.Flourish)
                    {
                        Art(14+n,22-up,"..vvv",".vyYyv","vyYYYyv",".vyytv","..vvv");
                        Art(20+n*2,16-up,".w","w",".w");
                    }
                    else if(pose==Pose.Skill) { Art(18+2*n,21-up,"gwwwg","gwRwg","gwwwg","gwRwg","gwwwg"); Fire(16,23-2*frame); }
                    else if(pose==Pose.Trick && frame<2) PhoenixAsh();
                    else if(big) { Hands(6,21+3*n,29,21+3*n); Fire(1,15+3*n); Fire(27,15+3*n); }
                    else Fire(17+(Acting?4*n:Settle),20+y-up);
                    break;
            }
        }

        void NightDetails()
        {
            int n=Still?0:N;
            // The rabbits' eyes sit two cells lower to make room for their
            // ears. On deep nods the chin passes in front of both shoulders.
            if (who is Tewi or Reisen && motion is Gesture { Nod: >= 1 } g)
            {
                char[,] arms = (char[,])pixels.Clone();
                Head();
                for (int y=0; y<44; y++) for(int x=0; x<36; x++)
                    if (x<HeadX+11 || x>HeadX+24 || y<HeadY+13 || y>HeadY+20)
                        pixels[x,y]=arms[x,y];
                void Fingers(int x,int y)
                {
                    if (y is >= 19 and <= 24)
                        Art(x-1,Math.Max(HeadY+17,y-1),"ops","pss",".po");
                }
                Fingers(g.L,g.Ly);
                Fingers(g.R,g.Ry);
            }
            switch(who)
            {
                case Suika:
                    if(Side) Gourd(3,23+n);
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
