// Seat 1..3 are the weight transfer, 4..8 are resting poses, and 9
// brings the shoulders back over the supporting foot before standing.
static partial class CastArt
{
    sealed partial class Cel
    {
        int SeatNod => seat switch { 1 or 2 or 5 or 6 or 13 => 1, 8 or 9 => 2, _ => 0 };
        bool LegsForward => who is Dai or Cirno or Flandre or Chen or Tewi or Suika
            or Sunny or Luna or Star or Kyouko or Yoshika or Seija or Shinmyoumaru or Ringo or Seiran or Clownpiece or Hecatia
            or Rumia or Lyrica or Mystia or Wriggle or Lily or Medicine or Nitori or Suwako
            or Tenshi or Kisume or Orin or Koishi or Nazrin or Kogasa or Nue;
        bool FoldedSkirt => who is Meiling or Patchouli or Letty or Lunasa or Yuyuko
            or Futo or Miko or Mamizou or Kagerou or Kasen or Sagume or Junko
            or Ran or Yukari or Keine or Kaguya or Eirin or Yuuka or Eiki or Hina or Kanako
            or Iku or Yuugi or Ichirin or Shou or Byakuren;

        void SeatBody()
        {
            if (who is Tojiko or Wakasagihime) { Dress(); return; }
            // Flex the knees without lifting the soles off row 43.
            if (seat==1)
            {
                Foot(15,32,15,40);Foot(21,32,21,40); Dress();return;
            }
            if (seat<=3)
            {
                int knee=seat==2?35:37;
                Foot(16,knee,15,40);Foot(24,knee,seat==2?22:24,40);
                if(who==Mokou){Dress();return;}
            }
            else { leftFoot=new(14,40);rightFoot=new(24,40); }

            // Retain the individual collars and waistlines. Below the belt,
            // the train, knees and feet have completely different silhouettes.
            var backLayer=(char[,])pixels.Clone();
            Dress();
            int top=27+Offset;
            for(int y=top;y<44;y++)for(int x=0;x<36;x++)pixels[x,y]=backLayer[x,y];
            if(who is Wriggle or Mokou){SeatTrousers(top);return;}

            bool crouch=seat is 2 or 3 or 9;
            int width=seat switch {2=>10,3=>12,9=>12,_=>FoldedSkirt?15:13};
            int end=seat switch {2=>38,3=>40,9=>41,_=>FoldedSkirt?43:42};
            // A fan of pleats. The outer folds spread as the knees descend.
            for(int y=top;y<=end;y++)
            {
                int v=y-top,h=end-top;
                int w=v==h?width-3:v==h-1?width-1:Math.Min(width,6+v*2);
                for(int i=-w;i<=w;i++)
                {
                    int dist=Math.Abs(i), pleat=(dist*11/(w+1)+1)%4;
                    char c=pleat==0?'v':pleat==2?'C':'c';
                    if(who==Eirin && i>=0)c=c switch{'v'=>'j','C'=>'A',_=>'a'};
                    if(who==Kaguya)c=c switch{'v'=>'j','C'=>'A',_=>'a'};
                    if(who==Reisen)c=c switch{'v'=>'g','C'=>'w',_=>'W'};
                    if(who==Ran && dist>4)c=pleat==0?'a':'c';
                    if(who==Letty && dist<5)c=pleat==0?'W':'w';
                    if(v==h-2)
                    {
                        if(who is Remilia or Lily or Mystia or Dai or Cirno or Youmu or Chen or Suika)
                            c=dist%3==1 ? who is Remilia or Lily or Mystia?'a':'w' : 'c';
                        if(who is Koakuma or Lunasa or Alice or Keine)c='w';
                    }
                    if(v==h-1)c=dist%3==1?'g':dist%3==2?'W':'w';
                    if(who>=Hatate)c=AtlasHem(c,i,v,h);
                    else if(who>=Iku)c=JourneyHem(c,i,v,h);
                    else if(who>=Medicine)c=SeatedHem(c,i,v,h);
                    if(dist==w || v==h)c=who==Kaguya?'j':'V';
                    Dot(17+i,y,c);
                }
            }
            if(who>=Hatate)AtlasLap(top);
            else if(who>=Iku)JourneyLap(top);
            else if(who>=Medicine)FestivalLap(top);
            switch(who)
            {
                case Sakuya:
                    Art(10,top,"....gWWwwwWg","..gWwwwwwwwwg",".gwwwwwwwwwwWg","gWwwwwwwwwwwwWg","gWWwwwwwwwwwWWg",".ggWwwWWwWWgWg");break;
                case Remilia:
                    Art(12,top,"jaaaaaaaaaaj",".jaAAAAaaaj");break;
                case Ran:
                    Art(14,top,"jAaaaaAj","jwwwwwwj","jw.ww.wj","j.ww.wwj","jww..wwj","jwwwwwwj","jjjjjjjj");break;
                case Kaguya:
                    Art(7,top+2,"...y..........y..","..tyt.......tyyt..",".yyyyy.....ytyyyty","..tyt...y....ty..");break;
                case Meiling:
                    Art(21,top,"Wg",".Wg","..Wg","...Wg","....Wgg",".....WWg");break;
                case Yuyuko:
                    Art(7,top+2,"..w.w.......w.w","..www.......www",".wwww.......wwww","..w.w.......w.w");break;
                case Eirin:
                    Art(9,top+2,".w.w..w","..w...w..w...ww","w...w.w.....wyw","............www");break;
            }
            if(crouch)
            {
                if(seat==9){SeatBoot(16,0);SeatBoot(23,0);}
                return;
            }
            if(LegsForward)
            {
                // Feet pointing towards us: the lifted shoe shows its sole.
                SeatShin(14,seat==7?2:0);
                SeatShin(24,seat==5 || seat==6?1:0);
            }
            else if(FoldedSkirt)
            {
                // Knees tucked under a long skirt, two arcs of gathered cloth.
                char deep=who==Kaguya?'j':'V', bright=who==Kaguya?'A':'C';
                for(int i=0;i<2;i++)
                {
                    int x=9+i*10;
                    Line(x,top+4,x+2,top+2,deep);
                    Line(x+3,top+2,x+6,top+2,bright);
                    Line(x+6,top+2,x+8,top+4,deep);
                }
            }
            else
            {
                // Side saddle. The back shoe is partly hidden by the front shin.
                if(who is Benben or Yatsuhashi)
                {
                    Art(23,37,"..oooooo","..opssssp",".osssssspo","..oppppoo");
                    Art(19,38,".opsso","opsssspoo","opssssssso","opppppssspo",".ooooopssso",".......ooo");
                    return;
                }
                if(who is Doremy or Kokoro or Raiko or Hatate or Sekibanki)
                {
                    if(who is Doremy or Kokoro)
                    {
                        Art(23,37,"..gWwwgg","..gWwwwWgg","..gWwwwWwg","..gggggggg");
                        Art(19,38,".gWwwg","gWwwwwwWgg","gWwwwwwwwwg",".gWWgwwwwwwg","..ggggWWWwwg",".......ggggg");
                        if(who==Doremy)Art(25,38,"....mewem","....meeeE","mEeeEmmmm","mewwem","mEeeEm",".mmmmm");
                    }
                    else
                    {
                        Art(23,37,"..KKKKKK","..KMMMMMKK","..KMMMKMMK","..KKKKKKKK");
                        Art(19,38,".KKMMK","KMMMMMMKKK","KMMMKMMMMMK",".KMMMKMMMMMK","..KKKKKKMMMK",".......KKKKK");
                        if(who==Hatate)Art(24,39,"cMc.....","McM0000","cMc01110","...02110","...0..00");
                        else Art(25,39,"R.R",".R.","R.R",".R.");
                    }
                    return;
                }
                Art(23,37,"..gWwwgg","..gWwwwWMK","..gWwwwMKK","..VvvvvKKK");
                Art(19,38,".opsso","opspppWWwg","opssssswwWg",".oppppgWWWMK","..VVVVVMMMMK",".......KKKKK");
                if(who==Remilia)Art(26,40,".rRrr","RRTrr","rrrrr");
            }
        }

        void SeatBoot(int x,int lift)
        {
            if(who is Shinmyoumaru or Ringo or Hecatia)
            {
                Art(x-2,39-lift,".opp","opssp","oppppo","opssso",".oooo");return;
            }
            if(who==Clownpiece)
            {
                for(int j=0;j<8;j++)
                {
                    string inks=x<18 ? (j%3==0?"vccwcV":"vcwccv") : (j%4<2?"rRRRRr":"gwwwwg");
                    for(int i=j<5?1:0;i<(j<5?5:6);i++)Dot(x-2+i,36+j-lift,inks[i]);
                }
                return;
            }
            if(who==Seiran)
            {
                Art(x-2,36-lift,".gwwg","gwwwg","gWwwg","gWwwg","mEeeEm","mewwem","mEeeEm","mmmmmm");
                return;
            }
            if(who==Seija)
            {
                Art(x-2,39-lift,"ospppo","zpspsz","nzpsz5","nnzznn","nnnnnn");
                return;
            }
            Art(x-2,39-lift,"..gg.",".gwwg","KMMMgK","KggMMK","KKKKKK");
            if(who is Flandre or Chen or Wriggle or Keine or Remilia)Art(x-1,41-lift,"rRTr","rRRr");
        }
        void SeatShin(int x,int lift)
        {
            Art(x-2,36-lift,".ooo","opssp","osspp","gWWWg","gwwwg");
            SeatBoot(x,lift);
        }
        void SeatTrousers(int y)
        {
            bool red=who==Mokou;
            for(int side=-1;side<=1;side+=2)
            {
                int x=18+side*(seat==2?4:seat==3?6:7);
                int k=seat==7 && side==1?1:0;
                for(int v=0;v<7;v++)
                {

                    int u=x-side*v/2;
                    int w=red ? v switch { 0=>3,1 or 5=>5,6=>3,_=>6 } : v==0?4:6;
                    Line(u-w,y+v-k,u+w,y+v-k,'V');
                    Line(u-w+1,y+v-k,u+w-1,y+v-k,red?'v':'5');
                    if(v<5)Line(u-w+2,y+v-k,u+w-3,y+v-k,red?'c':'6');
                    if(v is 1 or 2)Line(u-3,y+v-k,u,y+v-k,red?'C':'7');
                    if(v==0)Line(14,y,22,y,red?'c':'6');
                    if(red && v==1)Line(16,y+1,21,y+1,'v');
                }
                if(red)Art(x-2,y+1-k,"www","wrw","wRw","www");
            }
            if(seat is 2 or 3)return;
            if(!red){SeatShin(14,0);SeatShin(24,seat==7?2:0);return;}
            // The folded shins overlap. Narrow red cuffs meet the shoe tops.
            Art(8,39,"...VvccvcvVCcccccvV","..VvcVvvCccccvvVcvV",
                "VVVvcVccccccvcvVcvVVV","VcwcvVVvcvvvcVVvcwcV","VVVVV..VVVVVVV.VVVVV");
            Art(17,40,"wwww","wRrw","wwww");
        }

        void SeatArms()
        {
            int y=22+Offset;
            var (lx,ly,rx,ry)=seat switch
            {
                1=>(10,30,25,29),
                2=>(9,33,24,32),
                3=>(7,38,24,35),
                9=>(8,40,23,35),
                // 10 and 11 alternate between syllables without moving the prop.
                10 or 11=>(FoldedSkirt?16:10,FoldedSkirt?36:40,26,32),
                12=>(15,34,21,32),
                13=>(13,37,22,30),
                7 when who is Suika or Rumia or Flandre=>(8,40,22,29),
                7 when LegsForward=>(8,40,25,33),
                7 when FoldedSkirt=>(16,36,22,32),
                7=>(9,40,25,33),
                _ when who==Mokou=>(11,35,24,34),
                _ when LegsForward=>(8,40,28,40),
                _ when FoldedSkirt=>(16,36,20,36),
                _=>(9,40,22,36)
            };
            if(HasParasol)(lx,ly)=(11,y+3);
            Arm(13,y,lx,ly);
            Arm(22,y,rx,ry);
            if(ly==40)Art(lx-2,40,".psso","opspo","oooo");
            if(ry==40)Art(rx-1,40,"opsp","opspo",".oooo");
            if(who is Tewi or Reisen && SeatNod>0)
            {
                // Keep a lowered chin in front of the shoulders.
                var arms=(char[,])pixels.Clone();Head();
                for(int j=0;j<44;j++)for(int i=0;i<36;i++)
                    if(i<HeadX+11 || i>HeadX+24 || j<HeadY+13 || j>HeadY+20)pixels[i,j]=arms[i,j];
            }
        }
    }
}
