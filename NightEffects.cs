// Transparent visit and solo planes. Positions are two-pixel cells about the
// character centre; the actor's window and mouse target never grow with them.
static partial class StageArt
{
    sealed partial class Ink
    {
        static int NightColor(int id) => id switch
        {
            22=>Amber,23=>0xc1ff74,24=>Rose,25=>Ice,26=>Silk,27=>Lilac,28=>Mint,29=>Pink,_=>Gold
        };
        void Flame(int x,int y)
        {
            Stamp(x-3,y-5,"...r","..rR","..rRgr",".rRggRr","rRgwwgR","rRgwggR",".rgggR","..rrr");
        }
        void LightBug(int x,int y,int size)
        {
            Disk(x,y,size,0x9ce450);
            Dot(x,y,Cream);
            if (size>1) { Dot(x-1,y,White); Dot(x+1,y,White); }
        }
        void PaperLeaf(int x,int y,bool turned)
        {
            for(int j=0;j<9;j++)
            {
                int u=x-3+(turned ? j/3 : -j/3);
                Line(u,y+j-4,u+6,y+j-4,j==0||j==8?Iris:Cream);
                if(j is 2 or 4 or 6)Line(u+1,y+j-4,u+4,y+j-4,j==4?Red:Iris);
            }
        }
        void Bottle(int x,int y,int hue)
        {
            Stamp(x-4,y-6,"...ggg","...ava","...iwi","..iwwwi",".iwwwwwi","iwwwwwwwi",
                "iwwwwwwwi","iwwwwwwwi",".iwwwwwi","..iiiii");
            for(int j=0;j<4;j++) Line(x-3+j/3,y+j-1,x+3-j/3,y+j-1,hue);
            Dot(x-2,y-1,White); Dot(x-2,y,White);
        }
        void Bunny(int x,int y)
        {
            Stamp(x-5,y-6,".aa....aa",".ws....sw",".ws....sw",".wwaaaaww",".awwwwwwa","awRwwwwRwa",
                "awrswwsrwa",".awwwwwwa","..agggga","..awwwwa","..aa..aa");
        }
        void Lantern(int x,int y)
        {
            Stamp(x-4,y-6,"...vvv","..ddddd",".rRRRRRr","rRsgRgRRr","rRsgRgRRr","rRRgggRRr",
                "rRsgRgRRr",".rRgggRr","..ddddd","....g","...g.g");
        }
        public void NightToken(int id,int x,int y)
        {
            switch(id)
            {
                case 22:
                    Stamp(x-5,y-7,"....rrr","....ggg","...gwwgg","...gwggg","....rrr","...rrrrr","..gwwgggg",
                        ".ggwgggggg",".ggggggggg","..ggggggg","...ooooo");
                    break;
                case 23: LightBug(x,y,5); Star(x,y,8,Cream); break;
                case 24: Lantern(x,y); break;
                case 25: PaperLeaf(x-3,y,true); PaperLeaf(x+3,y,false); break;
                case 26: Bunny(x,y); break;
                case 27:
                    Disk(x,y,8,Plum); Disk(x,y,7,Lilac);
                    Stamp(x-6,y-2,"....wwwww","..wwrrdrrww","wwwrrddrRrwww","..wwrrdrrww","....wwwww");
                    break;
                case 28: Bottle(x,y,Mint); break;
                case 29: Disk(x,y,8,Cream); Disk(x+4,y-2,7,Velvet); Star(x+6,y+1,3,Pink); break;
                case 30: Flame(x,y); Star(x,y-6,2,Cream); break;
            }
        }
        public void NightVisit(int id,bool enter)
        {
            int t=enter?f:9-f;
            int c=NightColor(id);
            if (id==26)
            {
                Arc(0,18,10+t,3,0,360,Rose);
                Arc(0,19,9+t,3,0,180,Silk);
                for(int j=0;j<3;j++) Star(-22+21*j,16-(t*4+7*j)%38,2,Gold);
                return;
            }
            if(id==24)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    int x=s*(12+2*t);
                    Line(x,-29,x,-9-t,Gold);
                    Lantern(x,-5-t);
                    Star(x,4+t*2,2,Pink);
                }
                return;
            }
            if (id==29)
            {
                int w=11+2*t;
                Arc(0,0,w,w,0,360,Cream);
                Arc(0,-1,w+1,w+1,180,282,Pink);
                for(int s=-1;s<=1;s+=2)
                {
                    Line(s*w,26,s*w,12-4*t,Mint);
                    for(int j=0;j<3;j++)Line(s*w,20-j*9,s*(w+6),14-j*9,Mint);
                }
                return;
            }
            for(int i=0;i<6;i++)
            {
                int a=i*60+t*16, x=R((8+t*3)*Cos(a)), y=R((9+t*3)*Sin(a));
                switch(id)
                {
                    case 22: Disk(x,y,2+(t+i)%4,i%2==0?Silk:White); Disk(x+3,y+1,2,Cream); break;
                    case 23: LightBug(x,y,1+(t+i)%2); LightBug(-30+i*4,10+R(Sin(a)*6),1); break;
                    case 25: if(i%2==0) PaperLeaf(x,y,t%2==0); else Star(x,y,2,c); break;
                    case 27:
                        Arc(0,0,10+t*3,5+t*2,i*60+t*4,i*60+t*4+41,i%2==0?Rose:Lilac);
                        Star(x,y,1,c); break;
                    case 28: Arc(x,y,3,3,0,360,c); Dot(x-1,y-1,White); break;
                    case 30:
                        if(i%2==0) Flame(x,y); else Star(x,y,2,Amber);
                        Line(x,y+1,x-2,y+4,Red);
                        break;
                }
            }
        }


    }
}
