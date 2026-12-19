static partial class CastArt
{
    sealed partial class Cel
    {
        // The stave width narrows towards the base. The two hoops follow the
        // rim even when she disappears into the pail or rocks on her toes.
        void Bucket()
        {
            bool tucked=pose==Pose.Sit;
            int rim=pose==Pose.Idle?18+Offset:Grab?20+Offset:23+Offset;
            int end=Step?37+step.Dip:Air?34:Grab?39:43;
            int shift=Step?Math.Sign(step.Step):Grab?N:0;
            if(!Step && !tucked)
                for(int j=end+1;j<44;j++)for(int i=0;i<36;i++)pixels[i,j]='\0';
            for(int v=rim;v<=end;v++)
            {
                int h=v-rim,w=13-(h>=4?1:0)-(h>=10?1:0)-(h>=16?1:0);
                int u=18+shift*h/(end-rim);
                for(int j=-w;j<=w;j++)
                {
                    int a=Math.Abs(j);
                    char wood=a==w || h==0 || v==end?'V':a>=w-2?'v':((j+18)%5) switch {0=>'v',1=>'C',_=>'c'};
                    if(a<w && v<end && (h==1 || h==2))wood=h==1?'C':'v';
                    if(a<w && (h==4 || end-v==3))wood=a%6==3?'w':'g';
                    if(a<w && (h==5 || end-v==2))wood='M';
                    Dot(u+j,v,wood);
                }
            }
            if(pose!=Pose.Sit || seat<=3 || seat==7 || seat>=10)
            {
                Art(8,rim-1,".oso","pssso","opppo");
                Art(23,rim-1-(seat==7?2:0),".oso","opssp","opppo");
            }
            if(Air)
            {
                Line(20,end,22+N*5,41,'W');
                Art(19+N*5,40,".W.W","..WW");
            }
        }

        void ThirdEye()
        {
            bool shut=who==Koishi;
            int u=Air && !shut?30:26+CordSwing;
            int v=(Air?21:25)+Offset;
            int y=Offset+(Air?27:30);
            Lead((5,HeartLeft+8),(7,y-4),(10,y-1),(14,y),(19,y),(u,v));
            Lead((31,HeartRight+7),(30,Math.Max(v-4,HeartRight+7)),(u,v));
            // A tiny gold crimp where the lead doubles back at the waist.
            if(shut)Art(10,y-2,".55.55.","5YY5Yy5","5Yyyyy5",".5yyt5.","..5t5..","...5");
            else Art(10,y-2,".rr.rr.","rYYrYyr","rYyyyyr",".ryytr.","..rtr..","...r");
            if(shut)Art(u-4,v-4,"...555...",".55bub55.","5bubbbbb5","5ubbbbbb5","5bKbbbKb5","56bKKKb65",".5666665.","..55555..");
            else if(Grab)Art(u-5,v-5,"...rrrrr",".rrRTRRRrr","rRTwwwwwRRr","rRwwKKKwwRr","rRwwKwKwwRr","rRwwKKKwwRr",".rRwwwwwRr",".rrRRRRRrr","...rrrrr");
            else Art(u-4,v-4,"...rrr...",".rrTTRrr.","rRTwwwwRr","rRwwiIwwr","rRwiKIwwr","rRRwiiwRr",".rrRRRrr.","...rrr...");
        }

        void ControlRod()
        {
            int y=23+Offset;
            if(Air)
            {
                Art(15,y,"..jj...........jj","jjAAjjjjjjjjjjjAAjj","yYyyttttttttttyYyjK","yyttttttttttttyyyjK",
                    "tajaaajjjjaaaatajKK","jjjjjjjjjjjjjjjjjK","..jj............j");
                return;
            }
            int x=pose==Pose.Sit?3:5;
            Art(x,y,"..jjjjj",".jyYyyaj","jyYyyyaaj","jjjjjjjjj",".jyYyaaj",".jyYyaaj",".jyYjYaj",".jyyjYaj",
                ".jyyyaaj",".jyyyaaj","jyYyyyaaj","jyyjjjyaj","jjjMMMjaj",".jMKYKMj","..jMMMj","...jjj");
        }

        void Dowsers()
        {
            bool idle=pose==Pose.Idle;
            for(int s=-1;s<=1;s+=2)
            {
                int x=s<0?(idle?10:11):(idle?26:25),v=(idle?24+s*Float:27)+Offset;
                int u=x+s*(Air?4:3), h=v-(Air?-5:4);
                Line(x,v,u,h,'g');Line(x+1,v,u+1,h,'W');
                if(Air)
                {
                    Line(u,h,18,36,'g');Line(u,h+1,18,37,'W');
                    Art(u-1,h-2,".88","8ll8","8ll8",".88");
                }
                else
                {
                    Line(u+1,h,u+s*4,h-4,'W');Line(u,h,u,h-8,'W');
                    Art(u-1,h-2,".g8","g8lg","g88g",".gg");
                    Art(u-1,h-9,".W","gwg",".W");
                    if(idle || Grab)Art(u+s*3,h-9,".y","y",".y");
                }
            }
        }

        void Parasol()
        {
            bool peek=pose==Pose.Idle;
            int x=Air?1:0, y=Air?1:pose==Pose.Sit?17:peek?10+Offset:13+Offset;
            int hand=pose==Pose.Sit?34:FanHeight+Offset;
            int u=x+6;
            Line(u,y+7,11,hand,'K');Line(u+1,y+7,12,hand,'t');
            Line(11,hand,12,hand+4,'K');Line(12,hand,13,hand+4,'t');
            Art(10,hand+3,".gyyg",".gWWg",".ggWgg","ggWWWg","gggggg");
            Art(x,y,"......K",".....KQK","....KQQzK","...KQQzzzK","..KQzQzzzzK",".KQzzQzzzzzK",
                ".KQzzzzzMzMK","KzzzzMzzMzMzK","KzzzzMzzMzMzK","KzMMzMMzMMzMK","KKKKKKKKKKKKK");
            Art(x+2,y+4,"..KKKK",".KwwwwK","KwyyIKwK","KwKKyKwK",".KwwwwK","..KKKK");
            int tip=x+2+Math.Clamp(Sway,-1,1);
            Art(x+4,y+10,"rRRRr","rRTRr","rRTRr","rRTr");
            Art(tip,y+13,"..rRTr",".rRTr","rRTr","rRr",".r");
            if(peek)Art(9,21+Offset,"opsp","opso",".oo");
        }

        void Unzan()
        {
            if(!Grab)
            {
                // He peeks over the hood. Keep the tips of the beard above eye level.
                Art(23,Offset,"...PPPPPP","..PspsssppP",".PsppppppppP","PpwwpppppwwpP","PppwwpppwwppP",
                    ".PKKKpppKKKP",".PpKypTpyKpP","PpwwwwpwwwwpP","PwwgwwwwwgwwP",".PgwwwwwwwgP","...PwwwwwP",".....PPP");
                return;
            }
            int x=3,y=17;
            Art(x,y,"......PPPPP","...PPPsppppPP","..PssspppspsspP",".PpppppppppppppP",".PpwwwpppppwwwpP",
                "PpppwwwpppwwwpppP","PppKKKKpppKKKKppP",".PpKKyKpppKyKKpP",".PpppppTTTpppppP","PppwwwwwwwswwpppP",
                ".PwwwwgMMMgwwwpP","..PwwgwwwwwgwwP","...PpwwwwwwwpP",".....PPpppPP",".......PPP");
            CloudFists(y+12);
        }

        void CloudFists(int y)
        {
            for(int i=0;i<2;i++)Art(i==0?0:28,y+(i==1?Sway:0),"..PPPP",".PssppP","PppppppP","PsPsPsPP","PsPsPsPP",".PppppP","..PPPP");
        }

        void Anchor(int x,int y)
        {
            Art(x-3,y-5,"..KKK",".KgggK","KgWKMgK","KgMKMgK",".KgggK","..KgK","KgggggK","..KgK");
            Art(x-6,y+3,".....KgK",".....KWM","K....KWM....K","KgK..KWM..KgK","KgggKgggKgggK",".KgggggggggK","...KKgggKK",".....KKK");
        }

        void Pagoda(int x,int y)
        {
            Art(x,y,"....y","...yYy","..yYYYy",".yyyyyyy","ttttttttt",".tyYwYyt",".tyYwYyt",".tyyYyyt","ttttttttt",".yyyyyyy");
        }

        void Bonsai()
        {
            int d=Settle;
            Art(12+d,0,"8888.....8888","8lll8...8lll8",".8lll8.8lll8","..8888l8888","......8","......8");
            Art(5,30,"...88l8lll88ll8lll88","..8lll8lll8ll8ll8ll88","V8ll88l8ll8ll8l88lll8V",
                "VtttttttttttttttttttttttV","VTTTTTTTTTTTTTTTTTTTTTTTV","VVVVVVVVVVVVVVVVVVVVVVVVV");
            for(int j=0;j<8;j++)
            {
                int w=10-j/3;
                for(int i=-w;i<=w;i++)Dot(17+i,j+36,Math.Abs(i)==w || j==7?'V':i<1-w/2?'T':i>w-3?'r':'t');
            }
        }

        void JourneyFinish()
        {
            if(who==Nue && (Air || Grab))
            {
                Array.Clear(pixels);
                if(Air)NueWings();
                for(int i=0;i<7;i++)
                {
                    int u=6+(i*5)%23,v=14+(i*11)%17;
                    int radius=i==0?6:i==3?10:7;
                    for(int y=-radius;y<=radius;y++)for(int x=-radius;x<=radius;x++)
                    {
                        int rr=x*x+y*y;
                        if(rr>radius*radius)continue;
                        char c=Grab?(rr>(radius-1)*(radius-1)?'P':y<-2?'w':'s'):(rr>(radius-1)*(radius-1)?'K':y<-2?'M':'V');
                        Dot(u+x,v+y+N*(i%3-1),c);
                    }
                }
                Art(11,20,"rrr.......rrr","rRRr.....rRRr",".rTRr...rRTr","..rrr...rrr");
            }
            if(who==Kogasa && Grab)
            {
                Array.Clear(pixels);
                Line(18,4,18,39,'K');Line(19,4,19,39,'t');
                Art(15,37,".gWWg",".gWWgg",".ggWWgg","ggWWWWgg","gggggggg");
                for(int i=0;i<27;i++)
                {
                    int w=1+i/3;
                    for(int j=-w;j<=w;j++)
                        Dot(18+j+N*i/9,5+i,Math.Abs(j)==w?'K':i is 17 or 18?'y':j%4==1?'M':j<-1?'Q':'z');
                }
                Art(14+N,13,"..KKKK",".KwwwwK","KwyKKywK","KwyyKywK",".KwwwwK","..KKKK");
            }
            if(who==Koishi && pose==Pose.Dash)
            {
                var upright=(char[,])pixels.Clone();
                for(int y=0;y<44;y++)for(int x=0;x<36;x++)pixels[x,y]=upright[35-x,43-y];
            }
        }
    }
}
