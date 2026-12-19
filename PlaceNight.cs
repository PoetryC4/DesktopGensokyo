// Two miniature dioramas. Ambient motion follows a sixteen-exposure loop.
// The visitor pass uses that same clock, so the wind, embers and light never reset.
static partial class StageArt
{
    sealed partial class Ink
    {
        public void PlaceNight(int id)
        {
            switch(id)
            {
                case 29: PNEientei(); break;
                case 24: PNYatai(); break;
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
        }

        int PNT => f & 15;
        double PNWave(double phase=0) => Sin(22.5*PNT+phase);
        const int PNI=0x211b39, PNV=0x453151, PNPlum=0x643347, PNBrick=0xa54a38, PNTea=0xc97545,
            PNMaple=0xe89a53, PNWheat=0xffcc73, PNSilk=0xffe9a0, PNLit=0xfff9ce,
            PNRuby=0xa32349, PNRed=0xd43848, PNRose=0xff6565, PNDeep=0x183246,
            PNPine=0x155458, PNLeaf=0x288264, PNJade=0x67bc75, PNLime=0xd1ea89,
            PNSlate=0x293253, PNBlue=0x404d77, PNDusk=0x6278a2, PNFog=0x94acc8, PNSnow=0xcbe6df;

        void PNFill(int x,int y,int w,int h,int color)
        {
            for(int i=0;i<h;i++) Line(x,y+i,x+w-1,y+i,color);
        }
        void PNOval(int x,int y,int a,int b,int color)
        {
            for(int i=-b;i<=b;i++)
            {
                int w=R(a*Math.Sqrt(1-i*i/(double)(b*b)));
                Line(x-w,y+i,x+w,y+i,color);
            }
        }
        void PNMark(int x,int y,int dir,params string[] rows)
        {
            for(int j=0;j<rows.Length;j++) for(int i=0;i<rows[j].Length;i++)
            {
                int col=rows[j][i] switch
                {
                    'k'=>PNI,'v'=>PNV,'p'=>PNPlum,'r'=>PNRuby,'R'=>PNRed,'t'=>PNRose,
                    'b'=>PNBrick,'a'=>PNTea,'o'=>PNMaple,'g'=>PNWheat,'y'=>PNSilk,'w'=>PNLit,
                    'd'=>PNSlate,'s'=>PNBlue,'l'=>PNDusk,'c'=>PNFog,'i'=>PNSnow,'j'=>PNJade,
                    'f'=>PNLeaf,'q'=>PNPine,'n'=>PNDeep,'m'=>PNLime,_=>-1
                };
                if(col>=0) Dot(x+i*dir,y+j,col);
            }
        }
        void PNPost(int x,int top,int foot,bool red=false)
        {
            PNFill(x-2,top,5,foot-top+1,PNI);
            PNFill(x-1,top,3,foot-top,red?PNRuby:PNPlum);
            Line(x-1,top,x-1,foot-1,red?PNRed:PNTea);
            Line(x,top,x,foot-1,red?PNBrick:PNBrick);
            foreach(int y in new[]{top+1,foot-3})
            {
                PNFill(x-2,y,5,3,PNI);Line(x-1,y+1,x+1,y+1,PNDusk);Dot(x-1,y+1,PNWheat);
            }
        }
        void PNRail(int x,int y,int width,int light=PNMaple)
        {
            PNFill(x,y,width,4,PNI);
            Line(x+1,y,x+width-2,y,light);
            Line(x+1,y+1,x+width-2,y+1,PNBrick);
            Line(x+2,y+2,x+width-3,y+2,PNPlum);
            for(int i=2;i+3<width;i+=7)
            {
                Dot(x+i,y+1,PNMaple);
                Dot(x+i+2,y,PNTea);
            }
        }
        void PNMoss(int x,int y,int dir,bool dusk=false)
        {
            int h=dusk?PNLeaf:PNJade,m=dusk?PNPine:PNLeaf;
            for(int j=0;j<8;j++)
            {
                int u=x+dir*j,v=y-Math.Abs(4-j)%2-1;
                Line(u,y,u+dir*(j%3-1),v-(j*7+2)%4,PNDeep);
                Line(u,y,u+dir*(j%3-1),v-(j*7+2)%3,m);
                Dot(u,v-(j*7+2)%3,h);
            }
        }
        void PNSlab(int x,int y,int w,bool warm=false)
        {
            PNOval(x,y+1,w,2,PNI);
            PNOval(x,y,w,2,warm?PNPlum:PNSlate);
            Line(x-w+1,y-1,x+w-1,y-1,warm?PNTea:PNDusk);
            Line(x-w+1,y,x+w-1,y,warm?PNBrick:PNBlue);
            Line(x-w+2,y-2,x,y-2,warm?PNMaple:PNFog);
            Dot(x+2,y,warm?PNTea:PNDusk);
        }
        void PNGround(bool warm)
        {
            PNOval(0,34,59,7,PNI); PNOval(0,33,60,6,warm?PNPlum:PNDeep);
            for(int j=0;j<41;j++)
            {
                int u=j*37%112-56, v=29+j*11%10;
                if(Math.Abs(u)>42 && v>36) v-=2;
                PNOval(u,v,3+j%4,1,warm?(j%3==0?PNBrick:PNV):(j%3==0?PNPine:PNSlate));
                Dot(u-1,v,warm?PNTea:PNLeaf);
            }
            foreach(int s in new[]{-1,1})
            {
                PNSlab(56*s,36,5,warm); PNSlab(49*s,38,3,warm);
                PNMoss(54*s,33,s,warm); PNMoss(43*s,36,s,warm);
                PNMoss(32*s,38,s,warm);
            }
        }

        // Eientei. Slender segmented bamboo behind a flared ceramic roof.
        void PNFrond(int x,int y,int s,int phase,bool front)
        {
            int c=front?PNLeaf:PNPine,l=front?PNJade:PNLeaf;
            int v=R(PNWave(phase));
            Line(x,y,x+s*9,y-4+v,c);
            for(int i=0;i<4;i++)
            {
                int u=x+s*(3+2*i),t=y-1-i+v;
                int h=i%2==0?5:-4;
                Line(u,t,u+s*4,t+h,c);
                Line(u+s,t,u+s*3,t+h/2,c);
                Line(u+s,t-1,u+s*3,t+h/2-1,l);
                if(front && i==1) Dot(u+s,t-1,PNLime);
            }
        }
        void PNBamboo(int x,int top,int s,int tilt,int phase,bool front)
        {
            int foot=32;
            int X(int y)=>x+R(tilt*(foot-y)/(double)(foot-top));
            for(int y=top;y<=foot;y++)
            {
                int u=X(y),j=(foot-y+phase)%13;
                int c=front?PNLeaf:PNPine;
                Line(u-2,y,u+2,y,PNDeep);
                Line(u-1,y,u+1,y,j==0?PNDeep:c);
                if(j!=0) Dot(u-s,y,front?PNJade:PNLeaf);
                if(j==1)
                {
                    Line(u-2,y,u+2,y,c);
                    Line(u-s,y,u,y,front?PNLime:PNJade);
                }
            }
            for(int y=top+8,i=0;y<28;y+=13,i++)
            {
                int dir=Math.Abs(X(y))>53?-s:(i%2==0?s:-s);
                PNFrond(X(y),y,dir,phase*17+y,front);
            }
        }
        void PNFullMoon()
        {
            const int x=28,y=-29;
            PNOval(x,y,15,15,0x8172a6);PNOval(x,y,14,14,0xffbd73);
            PNOval(x,y-1,13,13,PNSilk);
            PNOval(x-2,y-3,11,11,PNLit);
            PNOval(x-4,y-5,8,8,White);
            PNOval(x+8,y-4,3,2,PNSilk);
            PNOval(x+5,y-7,2,1,PNSilk);
            PNOval(x-6,y+6,3,2,PNSilk);
            Arc(x,y,14,14,190,311,White);
            for(int i=0;i<4;i++)
            {
                int u=x+11+i*3+R(2*PNWave(24*i)),v=-21-2*i;
                Line(u-8+i,v,u+5,v,i%2==0?PNFog:PNSnow);
            }
            if(f>=16)
            {
                // The jade rabbit stirs inside the moon.
                int h=R(2*Math.Abs(PNWave()));
                PNMark(19,-38-h,1,
                    "....ss...ss","....sls..sls",".....slssls","......slllss","...ssslllllls",
                    "..slllllllwls",".sllllssllllss","sslllssssssss","ssllssllss","..ssssssssss");
                Line(33,-32-h,36,-25-h,PNBlue);
                Line(31,-35-h,36,-36-h,PNBlue);
                Line(31,-34-h,36,-35-h,PNDusk);
            }
            for(int j=0;j<6;j++)
            {
                int u=-26+j*12,v=-35-j%3*3;
                if(j>3)u+=14;
                if(j==5) v=-30;
                int k=(PNT+5*j)%16;
                if(k<8) Star(u,v,k<3?2:1,PNSilk); else Dot(u,v,PNFog);
            }
        }
        void PNRoof()
        {
            // Four courses of curved ridge tiles; the eaves sweep upward at each corner.
            for(int j=0;j<=20;j++)
            {
                int r=21+R(j*1.3);
                for(int x=-r;x<=r;x++)
                {
                    int u=Math.Abs(x),s=x<0?-1:1;
                    int lift=R(5*Math.Pow(u/(double)r,4));
                    int k=(u*120/r)%8;
                    int col=j%5==0?PNSlate:k<2?PNDusk:k<5?PNBlue:PNSlate;
                    if(s>0 && k<2) col=PNFog;
                    if(k==0&&j%5==2)col=s>0?PNSnow:PNFog;
                    if(k==7 || u==r)col=PNI;
                    int y=-26+j-lift;
                    Line(x,y,x,y+1,col);
                }
            }
            for(int x=-47;x<=47;x++)
            {
                int y=-6-R(5*Math.Pow(Math.Abs(x)/47.0,4));
                Line(x,y,x,y+5,PNI);
                Dot(x,y,PNFog);
                Dot(x,y+1,PNBlue);
                if((x+48)%4==0){Dot(x,y+2,PNDusk);Dot(x+1,y+2,PNFog);}
                Dot(x,y+4,PNTea);
            }
            for(int s=-1;s<=1;s+=2)
            {
                Line(20*s,-31,47*s,-11,PNI);
                Line(19*s,-31,46*s,-11,PNFog);
                for(int i=0;i<6;i++)
                {
                    int x=(19+5*i)*s,y=-32+4*i;
                    Line(x,y,x+3*s,y+2,PNDusk);
                    Dot(x,y,White);
                }
                PNMark(42*s,-15,s,"....gg.","...goyg","..goog.",".ccgg..","cslsk..","kkk....");
            }
            PNFill(-23,-30,47,5,PNI);
            Line(-22,-29,22,-29,PNFog);Line(-21,-28,21,-28,PNBlue);
            for(int i=-18;i<=18;i+=4)Dot(i,-28,PNDusk);
            for(int s=-1;s<=1;s+=2)
                PNMark(s*18,-34,s,".....g.","....gog","...gogy","..lccg.","cccssk.","dddk...");
            // Decorative front gable, red rafters and a gilt crescent.
            for(int u=-24;u<=24;u++)
            {
                int a=Math.Abs(u);
                int y=-24+R(19*(1-Math.Pow(1-a/24.0,1.65)));
                Line(u,y,u,-2,PNI);
                if(y< -9) Line(u,y+6,u,-3,u%3==0?PNBrick:PNPlum);
                Dot(u,y,PNFog); Dot(u,y+1,PNDusk);
                Dot(u,y+3,PNWheat);Dot(u,y+4,PNTea);
            }
            PNRail(-24,-4,49);Line(-20,-6,20,-6,PNMaple);
            PNOval(0,-10,5,5,PNI);PNOval(0,-10,4,4,PNWheat);
            PNOval(2,-11,3,3,PNPlum);
            Arc(0,-10,4,4,90,220,PNLit);
            Dot(2,-11,PNLit);
            for(int s=-1;s<=1;s+=2) PNMark(s*18,-6,s,"gg.gog","boggbb","pppppk");
        }
        void PNLantern(int x,int y,int r,int phase)
        {
            bool hot=PNWave(phase)>.12;
            int h=r+2;
            PNFill(x-2,y-h-2,5,2,PNI); PNFill(x-2,y+h,5,3,PNI);
            for(int k=-h;k<=h;k++)
            {
                int w=r-R(2.6*Math.Pow(k/(double)h,4));
                Line(x-w,y+k,x+w,y+k,PNI);
                int c=k%3==0?PNRed:PNRose;
                Line(x-w+1,y+k,x+w-1,y+k,c);
                if(w>2)
                {
                    Line(x-w+2,y+k,x+w-2,y+k,k%3==0?PNMaple:PNWheat);
                    Line(x-w+2,y+k,x,y+k,k%3==0?PNWheat:hot?PNLit:PNSilk);
                }
            }
            Line(x-1,y+h+1,x+1,y+h+1,PNTea);
            Line(x,y+h+3,x+R(PNWave(phase)),y+h+5,PNRed);
            Dot(x,y+h+4,PNWheat);
        }
        void PNDoors()
        {
            PNFill(-37,-7,75,31,PNI);
            for(int s=-1;s<=1;s+=2)
            {
                for(int u=10;u<=35;u++) for(int y=1;y<=20;y++)
                {
                    int d=Math.Abs(23-u)+Math.Abs(10-y)+R(PNWave(s*50));
                    int c=d<6?PNLit:d<11?PNSilk:d<16?PNWheat:PNMaple;
                    if(y%5==0 || u%6==0)c=PNTea;
                    if(u%12==0 || y==20)c=PNPlum;
                    Dot(s*u,y,c);
                }
                for(int k=0;k<4;k++)
                {
                    int x=s*(34-k*2), y=18-k*2;
                    Line(x,y,x-2*s,y-3,PNTea); Line(x,y,x-4*s,y-1,PNTea);
                }
                PNPost(36*s,-3,23,true); PNPost(10*s,-4,23,true);
                PNFill(13*s,9,1,4,PNI);
            }
            PNFill(-7,1,15,20,0x553152);
            PNOval(0,10,7,7,PNTea);PNOval(0,10,6,6,PNDusk);
            PNOval(1,9,5,5,PNSnow);PNOval(2,8,4,4,PNLit);
            Line(-6,13,3,11,PNPlum);Line(-3,12,-1,7,PNPlum);
            for(int k=0;k<7;k++)Dot(k-4,9-R(2*Cos(k*31)),k%2==0?Pink:Rose);
            PNRail(-38,21,77);
            for(int j=0;j<5;j++)
            {
                int u=38+j;
                Line(-u,23+j,u,23+j,j%2==0?PNTea:PNBrick);
                for(int x=-36;x<38;x+=7)Dot(x+x*j/44,23+j,PNPlum);
            }
            PNRail(-43,28,87);
            for(int j=0;j<3;j++)
            {
                int w=13+j*3;
                PNFill(-w,27+j*3,2*w+1,3,PNI);
                Line(-w+1,27+j*3,w-1,27+j*3,PNWheat);
                Line(-w+2,28+j*3,w-2,28+j*3,PNBrick);
            }
            for(int s=-1;s<=1;s+=2)
            {
                int x=s<0?-42:15;
                PNFill(x,17,28,3,PNI);Line(x,17,x+27,17,PNRed);
                Line(x,18,x+27,18,PNBrick);
                for(int j=0;j<7;j++)
                {
                    int u=x+1+4*j;
                    Line(u,19,u,26,PNPlum);Line(u+1,19,u+1,25,PNRed);
                }
                foreach(int u in new[]{16,40})
                {
                    PNPost(u*s,15,27,true);PNOval(u*s,14,2,2,PNI);
                    PNOval(u*s,13,1,1,PNWheat);Dot(u*s,12,PNLit);
                }
            }
        }
        void PNGarden()
        {
            // Stone lantern on the left, a bamboo water spout on the right.
            PNSlab(-45,32,9);PNFill(-48,20,7,11,PNSlate);
            PNFill(-47,20,3,10,PNDusk);Line(-47,21,-47,28,PNFog);
            PNSlab(-45,21,7);
            PNFill(-50,10,11,10,PNI); PNFill(-49,11,9,8,PNMaple);
            PNFill(-48,12,7,6,PNWheat);PNFill(-47,12,5,5,PNWave(120)>0?PNLit:PNSilk);
            Line(-45,10,-45,18,PNBrick);Line(-49,14,-41,14,PNBrick);
            for(int j=0;j<6;j++)
            {
                int w=2+j+j*j/8;
                Line(-45-w,5+j,-45+w,5+j,j<4?PNBlue:PNSlate);
                Line(-45,5+j,-45+w-1,5+j,j<4?PNFog:PNDusk);
                Dot(-45-w+1,5+j,PNDusk);
            }
            PNOval(-45,4,2,2,PNBlue);Line(-45,3,-44,4,PNFog);
            PNMoss(-50,33,-1);PNMoss(-43,34,1,true);
            PNSlab(44,32,11);
            PNOval(44,29,10,5,PNSlate);PNOval(44,27,10,4,PNDusk);
            PNOval(44,26,10,3,PNFog);PNOval(44,26,8,2,PNDeep);
            Line(38,26,47,26,PNLeaf);Line(41,25,46,25,Ice);
            for(int j=0;j<5;j++)
            {
                int c=j==0||j==4?PNDeep:j==1?PNLime:j==2?PNJade:PNLeaf;
                Line(54+j,14,54+j,32,c);
                Line(45,17+j,57,13+j,c);
            }
            Line(45,18,45,20,PNWheat);
            Dot(45,21+PNT%4,White);Dot(45,22+PNT%4,Ice);
            Line(45-PNT%4,26,45+PNT%4,26,PNFog);
            PNMoss(53,35,1);
            PNSlab(-5,38,9);PNSlab(9,40,7);PNSlab(-20,39,4);PNSlab(24,37,5);
        }
        void PNRabbit(int x,int y,int s)
        {
            PNMark(x-6*s,y-10,s,".....ii..ii",".....ititti",".....ititi","..ii.iiiiii",".iwwiwwwwwwi",
                "iwwwwwwwwwkw","wwwwwwwwwwww","iwwwiwwwwtti","ciiwciiiiic",".ccww..iw");
        }
        void PNEientei()
        {
            PNFullMoon();
            for(int s=-1;s<=1;s+=2)
            {
                PNBamboo(43*s,s==1?-24:-36,s,-3*s,7,false);
                PNBamboo(57*s,s==1?-29:-37,s,4*s,9,false);
                PNBamboo(49*s,s==1?-36:-43,s,4*s,1,true);
                PNBamboo(62*s,s==1?-14:-23,s,-6*s,6,true);
            }
            PNGround(false);PNDoors();PNRoof();
            for(int s=-1;s<=1;s+=2)
            {
                int x=30*s+R(PNWave(s*28));
                Line(30*s,-1,x,3,PNI);
                PNLantern(x,8,4,s*50);
            }
            PNGarden();
            for(int j=0;j<7;j++)
            {
                int age=(PNT+5*j)%16,s=j%2==0?-1:1;
                int x=s*(38+j*3)+R(6*Sin(30*age+j*60)), y=-37+age*4+j;
                int d=age%6<3?1:-1;
                Line(x,y,x+3*d,y+2,PNLeaf);Line(x+d,y,x+3*d,y+1,PNJade);Dot(x+d,y,PNLime);
            }
            if(f<16)return;
            for(int i=0;i<3;i++)
            {
                int age=(PNT+5*i)%16, x=i==0?-25:i==1?0:26;
                int jump=age<10?R((7+i*3)*Sin(18*age)):0;
                PNRabbit(x+R(4*PNWave(i*110)),35-jump,i==2?-1:1);
                if(jump>2) Star(x-6,34-jump/2,1,PNSilk);
            }
            for(int j=0;j<12;j++)
            {
                int a=(PNT+7*j)%16,x=-43+j*8,y=-34+R(6*Sin(j*17))-a/3;
                if(a<11)Star(x,y,a<4?2:1,PNSilk);
            }
        }
        // The night sparrow's cart. Timber shingles, lacquered counter and a
        // hand-painted noren. Separate folds catch the breeze in sequence.
        void PNSparrow(int x,int y,int dir)
        {
            PNMark(x-6*dir,y,dir,
                ".....kkk.....","....ktttk....","...ktwtttk...","..kwwwwykyk..",
                "k.kwywwyyggg.","ktkRRtywwyk..",".kttrRtywyk..","kkRtRrtwwgk..",
                ".kRRrrygok...","kkrkkkkkk....","...g..g......");
        }
        void PNCanopy()
        {
            // Deep, curved shadows between the overlapping courses.
            for(int t=0;t<13;t++)
            {
                int r=38+t;
                for(int u=-r;u<=r;u++)
                {
                    int k=(u+2*r)*86/r%10,j=t%6;
                    int c=k==0?PNI:k<3?PNTea:k<7?PNBrick:PNPlum;
                    if(j==0)c=PNPlum;
                    if(j==5)c=k<3?PNMaple:PNTea;
                    if(j==2 && (u+9)%13==0)c=PNPlum;
                    Dot(u,t-31,c);
                }
            }
            PNRail(-42,-33,85); PNRail(-52,-20,105,PNWheat);
            for(int s=-1;s<=1;s+=2)
            {
                Line(40*s,-32,52*s,-20,PNI);
                Line(39*s,-32,51*s,-20,PNWheat);
                Line(38*s,-32,50*s,-20,PNMaple);
                PNMark(s*47,-21,s,"kkgggk","pyoyok","kbgbbk","kppppk",".kkkk.");
                PNMark(s*9,-38,s,
                    "............ggg",".......gggggyog","...ggggygggobg.","gggygooooobg...",
                    "gobbbbggggg....","bbgggggyog.....","gggoooogg......","bbggggg........");
            }
            PNOval(0,-31,13,12,PNI); PNOval(0,-31,12,11,PNMaple);
            PNOval(0,-31,11,10,PNPlum); PNOval(0,-31,10,9,PNRuby);
            Arc(0,-31,10,9,190,282,PNSilk);
            PNOval(1,-32,8,7,PNWheat);PNOval(-1,-33,7,6,PNSilk);
            PNSparrow(-1,-37,1);
            Line(-8,-27,8,-27,PNBrick);
            for(int j=-2;j<=2;j++)
            {
                int x=j*15, z=R(PNWave(46*j)),baseY=-5+z;
                for(int i=-7;i<7;i++)
                {
                    int d=(i+7)%6;
                    int h=baseY+(i+8)%4/2;
                    int c=d==0?PNRuby:d<3?PNRed:d<5?0xe74750:0xc92d48;
                    if(i==-7||i==6)c=PNPlum;
                    Line(x+i,-16,x+i,h,c);
                    Dot(x+i,-16,PNRuby);Dot(x+i,h,PNPlum);
                    Dot(x+i,h-1,PNSilk);
                }
                if(j==0) PNSparrow(x,-16+z,1);
                else if(Math.Abs(j)==1)
                {
                    PNMark(x-5,-14+z,1,
                        "y..........","yy......yy.",".yyy...yy..","..yyyyyy...",
                        "...yyyy.yy.","..yyy......",".yy........");
                }
                else PNMark(x-5,-13+z,1,
                    "....gg....","..gg..gg..",".g..gg..g.","g.gg..gg.g",".g......g.");
            }
        }
        void PNWagon(int x,int y)
        {
            for(int i=0;i<8;i++)
            {
                int u=x+R(9*Cos(i*45)),v=y+R(9*Sin(i*45));
                Line(x,y,u,v,PNTea);Line(x,y+1,u,v+1,PNPlum);
            }
            for(int i=8;i<=11;i++)Arc(x,y,i,i,0,360,i is 8 or 11?PNI:i==10?PNBrick:PNTea);
            Arc(x,y,10,10,189,300,PNMaple);
            PNOval(x,y,4,4,PNI);PNOval(x,y,3,3,PNTea);
            PNOval(x,y,2,2,PNSlate);Dot(x-1,y-1,PNSnow);
            for(int i=0;i<8;i++)Dot(x+R(9*Cos(i*45)),y+R(9*Sin(i*45)),PNWheat);
        }
        void PNCarafe(int x,int y,int color)
        {
            PNFill(x-2,y-5,6,6,PNI);
            PNFill(x-1,y-9,4,6,PNI);
            PNFill(x,y-8,2,6,color);
            PNFill(x-1,y-5,4,5,color);
            PNFill(x-1,y-4,4,3,PNSilk);Dot(x,y-3,PNRed);
            Line(x-1,y-9,x+2,y-9,PNWheat);Dot(x,y-7,PNSnow);
            Dot(x-1,y-1,PNFog);
        }
        void PNBowl(int x,int y)
        {
            PNMark(x-5,y-5,1,".kkkkkkkkk.","kcygygggyck","kiiccccccck",".ksiiisisk.","..kcciick..","...ksssk...");
        }
        void PNFish(int x,int y,int dir,bool alive)
        {
            if(alive)
                PNMark(x-7*dir,y-3,dir,
                    ".......ggg....","g....ggttg....","gg..gywwwwgg..",".oggtwwwttwyg.",
                    "..ogttwwttwkwg",".ogwwtwwwwwwg.","gg..gywwwyyg..","g.....gggg....");
            else
                PNMark(x-5*dir,y-2,dir,
                    "g...gggg...","og.goyyog..",".bgoooogkg.","og.gyyggg..","g...aaa....");
        }
        void PNSmoke(int x,int y,int phase,bool high)
        {
            for(int j=0;j<3;j++)
            {
                int age=(PNT+j*5+phase)%16;
                int u=x+R(2*Sin(age*29+phase*15))+(high?age/3:0);
                int v=y-age;
                if(high)
                {
                    int r=age<12?2+age/4:2;
                    PNOval(u,v,r,2,age<8?PNFog:PNDusk);
                    PNOval(u-2,v-1,r-1,2,age<10?PNSnow:PNFog);
                }
                else if(age<13)
                {
                    int c=age<5?PNSilk:age<9?PNSnow:PNFog;
                    Line(u,v,u+R(Cos(age*29)),v-2,c);
                    Dot(u+1,v-1,c);
                }
            }
        }
        void PNGrill()
        {
            PNFill(-17,5,35,9,PNI); PNFill(-16,6,33,7,PNPlum);
            for(int i=-15;i<=15;i++)
            {
                int h=R(2+PNWave(i*65)+Sin(45*PNT+i*13));
                Line(i,8,i,8-h,(i%3==0)?PNRed:PNMaple);Dot(i,9,PNWheat);
                if(i%3==0) Line(i,5,i,10,PNSlate);
            }
            Line(-17,5,17,5,PNDusk);Line(-16,10,16,10,PNDusk);
            for(int j=-1;j<=1;j++)
            {
                int x=j*11;
                Line(x-3,7,x+3,-2,PNWheat);PNFish(x,3,j>0?-1:1,false);
                Line(x-3,12,x+2,12,PNI);
                Dot(x,12,PNRed);Dot(x+1,12,PNMaple);
                PNSmoke(x,0,3+4*j,false);
            }
        }
        void PNSign()
        {
            // Small, free-standing painted menu and a steaming sake barrel.
            Line(-58,18,-60,35,PNI);Line(-57,18,-59,35,PNMaple);
            Line(-44,17,-42,35,PNI);Line(-45,17,-43,35,PNTea);
            PNFill(-61,7,20,24,PNI);PNFill(-60,8,18,22,PNMaple);
            PNFill(-59,9,16,20,PNPlum);PNFill(-58,10,14,18,PNDeep);
            PNFish(-52,13,1,false);PNBowl(-52,26);
            for(int x=-57;x<-44;x+=3)Dot(x,18,PNWheat);
            for(int x=-59;x<=-43;x+=16){ Dot(x,8,PNSilk);Dot(x,29,PNSilk); }
            PNFill(40,18,19,16,PNI);
            for(int x=41;x<58;x++)
            {
                int c=(x%4==0)?PNPlum:x<51?PNTea:PNBrick;
                Line(x,19,x,33,c); Dot(x,34,PNPlum);
            }
            for(int y=21;y<=31;y+=10)
            {
                Line(40,y,58,y,PNFog);Line(40,y+1,58,y+1,PNSlate);
                for(int j=43;j<58;j+=5) Dot(j,y,PNLit);
            }
            PNOval(49,18,9,3,PNMaple);PNOval(49,18,8,2,PNI);
            PNCarafe(46,18,PNLeaf);PNCarafe(53,18,PNBlue);
            PNSlab(55,36,4,true);
        }
        void PNStool(int x,int y)
        {
            for(int s=-1;s<=1;s+=2)
            {
                Line(x+4*s,y,x+6*s,y+8,PNI);Line(x+3*s,y,x+5*s,y+8,PNTea);
            }
            Line(x-5,y+5,x+5,y+5,PNBrick);
            PNOval(x,y,9,3,PNI);PNOval(x,y-1,8,3,PNRuby);
            PNOval(x,y-2,8,2,PNRed);
            Line(x-6,y-3,x+1,y-3,PNRose);
        }
        void PNYatai()
        {
            PNGround(true);
            PNFill(-31,-22,63,55,PNI);
            for(int u=-30;u<=30;u++)
            {
                int c=u%8==0?PNI:u%4==0?PNBrick:PNPlum;
                Line(u,-15,u,31,c);
                if(Math.Abs(u)<18) Line(u,-4,u,9,PNV);
            }
            // Bottles on shelves at the back, with a separate cooking chimney.
            for(int s=-1;s<=1;s+=2)
            {
                PNRail(s==1?17:-32,5,16);
                PNCarafe(s*21,4,PNLeaf);PNCarafe(s*28,4,PNBrick);
                PNPost(35*s,-19,33);
                Line(34*s,-6,26*s,-14,PNMaple);
                Line(34*s,-5,26*s,-13,PNTea);
                Line(34*s,-4,26*s,-12,PNI);
            }
            PNFill(34,-35,8,13,PNI);PNFill(35,-34,5,9,PNBlue);
            Line(36,-34,36,-28,PNDusk);
            PNFill(33,-36,10,3,PNSlate);Line(34,-36,41,-36,PNFog);
            PNSmoke(41,-27,1,true);
            PNCanopy();
            for(int s=-1;s<=1;s+=2)
            {
                int x=45*s+R(2*PNWave(32*s));
                Line(45*s,-18,x,-15,PNI);PNLantern(x,-6,7,s*72);
                PNMark(x-3,-8,1,"p.....p","pp...pp",".pp.pp.","..ppp..",".pp..p.");
            }
            PNRail(-40,14,81,PNWheat);
            PNFill(-41,13,83,2,PNTea);Line(-40,13,40,13,PNWheat);
            Line(-39,15,39,15,PNMaple);
            Line(-36,17,36,17,PNI);
            PNRail(-33,30,67);
            for(int i=-31;i<32;i+=8)
            {
                Line(i,19,i,29,PNTea);
                Line(i+1,19,i+1,29,PNBrick);
                Dot(i,20,PNWheat);
            }
            PNGrill();
            PNBowl(-24,12);PNBowl(24,12);
            PNCarafe(-32,12,PNBlue);
            PNMark(29,1,1,"g..g...g",".g.g..g.",".g.g..g.","..gg.g..","..gg.g..","..gg.g..",
                ".kggggk.",".kiiiik.",".kiccck.",".ksllsk.",".kiccck.",".kkkkkk.");
            PNSign();PNWagon(-26,27);
            PNStool(-4,31);PNStool(20,31);
            PNSlab(-14,39,4,true);PNSlab(34,37,5,true);
            if(f<16)return;
            for(int s=-1;s<=1;s+=2)
            {
                // Two paper fish leap to the rhythm of the stall's song.
                int age=(PNT+(s>0?8:0))%16;
                int x=s*R(52+7*Sin(22.5*age)),y=-11-R(25*Sin(12*age));
                PNFish(x,y,age<8?s:-s,true);
                for(int j=0;j<3;j++)
                {
                    int k=(age+j*5)%16;
                    int u=s*(21+j*12+R(2*Sin(k*22.5))),v=-17-k-j*3;
                    int c=j==0?PNSilk:j==1?Pink:Ice;
                    PNOval(u,v,2,1,c);Line(u+2,v,u+2,v-6,c);Line(u+2,v-6,u+5,v-4,c);
                    Dot(u,v,White);
                }
                Star(s*12,-36,1+age%3,PNSilk);
            }
        }
    }
}
