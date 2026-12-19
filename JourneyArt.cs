// Miniatures for the flower paths and Youkai Mountain. The same objects
// pass through the entrance, the scenery and the conversations at full pixel size.
static partial class StageArt
{
    sealed partial class Ink
    {
        static int JourneyInk(int id)=>id switch {
            31=>Lilac,32=>Gold,33=>0x524f80,34=>Cyan,35=>Mint,36=>Amber,37=>0xffad43,
            38=>Rose,39=>0x48aeff,40=>Red,41=>0x70e199,42=>Purple,_=>0xb3eb65
        };
        void JMaple(int x,int y,int c,int wind=0)
        {
            Line(x-wind,y+4,x,y,0x9a3950);
            for(int i=-2;i<=2;i++)
            {
                int u=x+2*i+wind,v=y-4+2*Math.Abs(i);
                Line(x,y+1,u,v,c); Line(x,y,u-Math.Sign(i),v,c);
                Dot(u,v,i<=0?Gold:c);
            }
            Line(x-2,y+1,x+2,y+1,Red); Dot(x,y,Gold);
        }
        void JSunflower(int x,int y,int r,int phase)
        {
            for(int i=0;i<12;i++)
            {
                int a=30*i+phase,dx=R(r*Cos(a)),dy=R(r*Sin(a));
                Line(x+dx,y+dy,x,y,Amber);
                Line(x+dx,y+dy-1,x,y-1,i%2==0?Gold:0xffdd45);
                if(i>6)Dot(x+dx,y+dy-1,Cream);
            }
            Disk(x,y,Math.Max(1,r/2),0x733640);
            for(int i=-r/3;i<=r/3;i+=2)Dot(x+i,y+(i%2),0xd17b34);
        }
        void JFrog(int x,int y,int t)
        {
            int k=t%2;
            NOval(x,y+3,7,2,0x217465);NOval(x,y,6,4,0x2d6358);
            NOval(x,y,5,3,0x89d348);NOval(x,y+2,4,2,0xfaf5a8);
            foreach(int side in new[]{-1,1}){
                int u=x+3*side;
                Disk(u,y-3,3,0x308455);Disk(u,y-3,2,0xbbe65a);
                Disk(u,y-4,1,White);
                if(k==0)Dot(u,y-4,Navy);else Line(u-1,y-4,u+1,y-4,Navy);
                Line(x+4*side,y,x+5*side,y,Rose);
            }
            Line(x-1,y+1,x+1,y+1,0x375152);
        }
        void JPinwheel(int x,int y,int t,int col,int radius)
        {
            for(int i=0;i<4;i++)
            {
                int a=t+90*i;
                PSpringShape(i%2==0?col:White,x,y,x+R(radius*Cos(a)),y+R(radius*Sin(a)),
                    x+R(.68*radius*Cos(a+44)),y+R(.68*radius*Sin(a+44)));
            }
            Disk(x,y,1,Gold);Dot(x,y,White);
        }
        void JJingle(int x,int y)
        {
            Line(x-2,y-5,x,y-3,0x5ca875);
            NOval(x,y,3,3,0x9077d1);NOval(x,y-1,2,2,White);
            Line(x-3,y+1,x+3,y+1,Ice);Dot(x-2,y+2,White);Dot(x+2,y+2,White);Dot(x,y+3,Gold);
        }
        void JCoin(int x,int y)
        {
            Disk(x,y,4,0xb35638);Disk(x,y-1,3,Gold);
            Arc(x,y-1,3,3,195,290,Cream);NBox(x-1,y-2,3,3,0x934037);Dot(x,y-1,Velvet);
        }
        void JGear(int x,int y,int t)
        {
            for(int i=0;i<8;i++)
            {
                int a=i*45+t;
                Disk(x+R(6*Cos(a)),y+R(6*Sin(a)),1,0x6699b1);
            }
            Disk(x,y,6,0x315687); Disk(x,y,5,Ice);Disk(x,y,4,0x7193bb);Disk(x,y,2,Navy);
            Dot(x-3,y-3,White);
        }
        void JPaper(int x,int y,int dir)
        {
            Disk(x,y-4,2,White);
            Line(x-5,y-2,x+5,y-2,Ice);Line(x-4,y-1,x+3,y-1,White);
            NBox(x-1,y-2,3,6,White);
            Line(x-1,y+1,x-3+dir,y+5,Ice);Line(x+1,y+1,x+2+dir,y+5,White);
            Line(x-1,y,x+1,y,Red);
        }
        void JRice(int x,int y,int sway)
        {
            Line(x,y,x+sway,y-13,0xf8a735);
            for(int i=0;i<5;i++){
                int u=x+R(sway*i/5d),v=y-3-i*2;
                for(int d=-1;d<=1;d+=2)Line(u,v,u+d*2,v-2,d<0?Cream:Gold);
            }
            Line(x+sway,y-13,x+2*sway,y-14,Cream);
        }
        public void JourneyToken(int id,int x,int y)
        {
            switch(id)
            {
                case 31:
                    for(int j=0;j<3;j++){
                        Line(x,y+9,x-5+j*5,y-8+2*j,0x6ccb7b);
                        JJingle(x-4+j*5,y-5+j*3);
                    }
                    Arc(x,y+9,9,6,180,260,Mint);break;
                case 32: JSunflower(x,y,11,3*f);break;
                case 33:
                    NBox(x-9,y-5,19,12,0x282441);NBox(x-8,y-4,17,9,0x57597e);
                    NBox(x-4,y-7,9,3,Silk);NBox(x-7,y-3,3,2,Red);
                    Disk(x+2,y+1,5,Navy);Disk(x+2,y+1,4,Cyan);Disk(x+2,y+1,3,Night);Star(x+1,y,2,White);break;
                case 34: JCoin(x-4,y+2);JCoin(x+4,y-3);break;
                case 35:
                    Disk(x,y,10,0x235657);Disk(x,y,9,Gold);Disk(x,y,8,0x236b66);
                    Disk(x,y,7,Mint);Line(x-4,y+2,x+2,y-4,White);Line(x-2,y+5,x+5,y-2,White);
                    NBox(x-1,y+9,3,5,Gold);break;
                case 36: JMaple(x-5,y-3,Red,-1);JMaple(x+3,y+3,Amber,1);break;
                case 37: for(int s=-1;s<2;s++)JRice(x+s*3,y+7,s*3);NBox(x-4,y+4,9,2,Red);break;
                case 38: JPinwheel(x,y,22*f,Rose,12);break;
                case 39: JGear(x,y,f*12);break;
                case 40:
                    Disk(x,y,11,Navy); Disk(x,y,10,White); Disk(x,y,9,0xdedcef); Disk(x,y,8,White);
                    JMaple(x,y,Red);break;
                case 41:
                    Arc(x,y,10,8,10,327,0x4aba91);Arc(x,y,9,7,10,328,Mint);
                    NOval(x+8,y-5,4,2,White);Dot(x+9,y-6,Red);Star(x-1,y,5,Gold);break;
                case 42:
                    for(int a=0;a<360;a+=12)Disk(x+R(9*Cos(a)),y+R(9*Sin(a)),2,a%24==0?Gold:0xb56a47);
                    for(int s=-1;s<=1;s+=2)Line(x+6*s,y+6,x+s*8,y+11,White);
                    Disk(x,y,5,Ruby);Disk(x,y,4,Red);Star(x-2,y-2,1,Cream);break;
                case 43: JFrog(x,y,f);break;
            }
        }
        public void NewVisit(int id,bool enter)
        {
            int t=enter?f:9-f, c=JourneyInk(id);
            int d=enter?1:-1;
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<3;j++)
                {
                    int a=t*32+j*120;
                    int x=s*(18+3*j+t*2);
                    int y=R(17*Sin(a+s*33));
                    Star(x,y,(j+t)%4==0?2:1,c);
                }
                switch(id)
                {
                    case 31:
                        int h=Math.Min(35,t*5);
                        Line(s*16,23,s*25,23-h,0x44a881);
                        for(int j=0;j<3;j++)if(h>6+j*9)JJingle((25-j*3)*s,26-h+j*9);
                        for(int j=0;j<5;j++)Arc(s*(18+4*j),23-(t*4+j*7)%49,2,2,0,325,j%2==0?Lilac:Pink);
                        break;
                    case 32:
                        for(int j=0;j<3;j++){
                            int x=s*(19+11*j),y=23-R((11+20*Sin(65+j*80))*Sin(t*17));
                            Line(x,24,x,y,0x5cb572);JSunflower(x,y,4+(t+j)%4,t*12);
                        }
                        break;
                    case 33:
                        for(int i=0;i<6;i++){
                            int k=i*6-t*5+10;
                            int x=s*k,y=s*(20-i*3)-9;
                            Line(x-12*d,y,x+5*d,y,i%2==0?Ice:Navy);
                            if(i%2==0)Line(x-5*d,y-1,x,y-1,White);
                        }
                        for(int i=0;i<3;i++){
                            int x=s*(19+((t*5+i*19)%25)),y=R(23*Sin(t*32+i*112));
                            PSpringShape(0x2c2749,x-6,y+5,x-2,y-2,x+6,y-4,x+3,y,x-2,y+3);
                            Line(x-5,y+4,x+3,y-2,0x9691c3);
                        }
                        break;
                    case 34:
                        for(int j=0;j<4;j++){
                            int y=18+3*j;
                            Line(0,y,s*(21+(7*j+4*t)%25),y,j%2==0?Cyan:Blue);
                        }
                        int u=20+R(7*Cos(t*22));
                        PSpringShape(0x67384b,0,15,s*(u+7),12,s*(u-1),21,0,22);
                        Line(0,15,s*(u+6),12,Gold);Line(0,18,s*u,16,Amber);
                        JCoin(s*(18+2*t),9-R(30*Sin(19*t)));break;
                    case 35:
                        int w=12+3*t;
                        Line(s*w,-27,s*w,24,Gold);Line(s*(w-2),-26,s*(w-2),21,Mint);
                        NBox(s*w-3,-28,7,3,Gold);
                        for(int j=0;j<3;j++)Gem(s*(w-1),j*14-17,3,s==1?Ice:Purple);
                        if(s>0)Arc(0,20,w,6,0,360,Mint);break;
                    case 36:
                        for(int j=0;j<7;j++){
                            int a=j*53+26*t;
                            JMaple(s*(18+R(21*(.5+.5*Cos(a)))),R(28*Sin(a))+j,(j+t)%3==0?Gold:j%2==0?Amber:Red,s);
                        }
                        break;
                    case 37:
                        for(int j=0;j<6;j++){
                            int x=s*(13+j*6),y=24-Math.Clamp(t*3-j*3,0,14);
                            JRice(x,y,s*R(3*Sin(t*30+j*35)));Line(x,y,x,25,0x9ec24a);
                        }
                        break;
                    case 38:
                        for(int i=0;i<3;i++){
                            int a=i*120+s*t*31;
                            int x=s*(27+R(12*Cos(a))),y=R(26*Sin(a));
                            JPaper(x,y,s);Arc(x,y,8,9,t*32,t*32+98,Lilac);
                        }
                        break;
                    case 39:
                        for(int j=0;j<11;j++){
                            int x=s*(11+3*j),y=10+2*j-R((8+t)*Sin(j*20+3*t));
                            Arc(x,y,3,2,160,340,j%2==0?Ice:Cyan);
                            if(j%3==1)NOval(x,y-3-t,1,2,Ice);
                        }
                        JGear(s*(16+t*3),-4-R(14*Sin(t*21)),f*16);break;
                    case 40:
                        for(int j=0;j<3;j++){
                            int a=t*27+j*34;
                            Arc(0,0,27+j*6,19+j*4,a+(s<0?180:0),a+(s<0?180:0)+64,j==1?White:Red);
                            JMaple(s*R(41*Cos(a)),s*R(28*Sin(a)),Amber,s);
                        }
                        break;
                    case 41:
                        for(int i=0;i<7;i++){
                            int x=s*(25+R(13*Sin(t*22+i*20))),y=24-i*8;
                            Star(x,y,2+(i+t)%3,i%2==0?Mint:White);
                            if(i>0)Line(x,y,s*(25+R(13*Sin(t*22+(i-1)*20))),y+8,Mint);
                        }
                        break;
                    case 42:
                        int b=Math.Min(24,-15+t*9);
                        for(int j=0;j<2;j++){
                            int x=s*(24+j*15),bottom=b-j*5;
                            NBox(x-4,bottom-21,9,22,0x804746);NBox(x-3,bottom-20,5,21,0xcf8350);
                            Line(x-2,bottom-20,x-2,bottom,Cream);NOval(x,bottom-21,4,2,Gold);
                            NBox(x-4,bottom-14,9,3,Gold);NBox(x-4,bottom-12,9,1,0x9c4e2e);
                            for(int i=-1;i<=1;i+=2)Line(x+i,bottom-11,x+3*i,bottom-7,White);
                            if(t>4)NCloud(x,bottom-2,4,White,Lilac);
                        }
                        break;
                    case 43:
                        int hop=(t+(s==1?0:3))%7;
                        int ax=s*(18+2*t),ay=16-R(25*Sin(hop*30));
                        NOval(ax,21,10,3,0x369c6b);Arc(ax,21,10,3,185,340,Mint);
                        Arc(ax,23,13,5,12,150,Ice);JFrog(ax,ay,hop);break;
                }
            }
            if(id==33 && t==3)Star(8,-10,10,Cream);
        }
    }
}
