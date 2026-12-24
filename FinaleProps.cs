using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {

        static readonly int[] Hue20 = [
            Pink,Gold,Cream,Blue,Mint,Lilac,Cyan,0x6eedb7,Ice,Gold,Rose,Pink,
            Mint,Red,Amber,Purple,0xcaff6a,Red,Rose,Cyan,Lilac,Mint,Cyan,Gold,
            Pink,Ice,Amber,Purple,Blue
        ];

        void Phone20(int x,int y,bool dead=false)
        {
            NBox(x-5,y-9,11,19,Velvet);NBox(x-4,y-8,9,17,Purple);
            NBox(x-3,y-7,7,8,dead?Velvet:Ice);
            if(dead)Line(x-2,y-2,x+2,y-2,Red);
            else {Dot(x+1,y-5,Gold);Line(x-3,y,x-1,y-4,Mint);Line(x-1,y-4,x+3,y,Blue);}
            Line(x-4,y+2,x+4,y+2,Plum);
            for(int i=-2;i<=2;i+=2)for(int j=4;j<=7;j+=2)Dot(x+i,y+j,White);
            Line(x+5,y+8,x+7,y+11,Gold);Disk(x+8,y+11,2,Rose);
        }
        void Music20(int x,int y,int color)
        {
            NOval(x-1,y,3,2,Navy);NOval(x-1,y-1,2,1,color);
            NBox(x,y-8,2,8,color);Line(x+1,y-8,x+4,y-6,color);Dot(x+4,y-5,color);
        }
        void Drum20(int x,int y,int r,int color)
        {
            NOval(x,y+6,r,4,Velvet);NBox(x-r,y,2*r+1,6,Ruby);NOval(x,y+5,r-1,3,color);
            for(int j=-r+1;j<r-2;j+=4)PSpringStroke(Gold,x+j,y+1,x+j+2,y+7,x+j+4,y+1);
            NOval(x,y,r+1,5,Velvet);NOval(x,y,r,4,Cream);NOval(x,y,r-2,3,White);
            for(int j=-r;j<=r;j+=4)Dot(x+j,y+4,NWood);
            Arc(x,y,3,2,f*24,f*24+270,Red);
        }
        void Strip20(int x,int y,int color)
        {
            NBox(x-4,y-8,9,17,Velvet);NBox(x-3,y-7,7,15,color);
            Line(x-2,y-5,x+2,y-5,Red);PSpringStroke(Ruby,x,y-6,x,y-1,x-2,y+3,x+2,y+2,x,y+5);
            Line(x-2,y-2,x+2,y-2,Ruby);Dot(x+1,y+6,Red);
        }
        void MoonPlate20(int x,int y,int r,int lean=0)
        {
            for(int i=-r;i<=r;i++)
            {
                int h=R(Math.Sqrt(r*r-i*i)*.3),v=y+i*lean/r;
                Line(x+i,v-h-1,x+i,v+h+2,Night);Line(x+i,v-h,x+i,v+h+1,Cyan);
                Line(x+i,v-h,x+i,v+h-1,White);
                if(i%5==2)Dot(x+i,v+h,Blue);
            }
            Line(x-r/2,y-lean/2,x+r/2,y+lean/2,Ice);
        }
        void Mask20(int x,int y,int emotion)
        {
            emotion&=3;
            int shade=emotion switch{0=>Cream,1=>0xff6a55,2=>0xb9e5ff,_=>Pink};
            for(int s=-1;s<=1;s+=2)
            {
                PSpringShape(Velvet,x+s*7,y-1,x+s*8,y-10,x,y-5);
                Line(x+s*6,y-3,x+s*7,y-8,Red);
            }
            NOval(x,y,8,9,Velvet);NOval(x,y,7,8,shade);NOval(x,y+2,6,6,emotion==1?Rose:White);
            for(int s=-1;s<=1;s+=2)
            {
                int u=x+s*3;
                Line(x+s*2,y-3,x+s*5,y-(emotion==1?5:2),emotion==1?Velvet:Red);
                if(emotion==0)Arc(u,y,2,1,180,360,Navy);
                else {Line(u,y-1,u,y+1,Navy);Dot(u,y-1,White);}
                if(emotion==2)Line(u,y+2,u,y+4,Cyan);
                else Line(u+s,y+2,u+2*s,y+1,Red);
            }
            if(emotion==3)Disk(x,y+4,2,Red);
            else Arc(x,y+4,2,1,emotion==0?0:180,emotion==0?180:360,Ruby);
        }
        void Leaf20(int x,int y,int c)
        {
            PSpringShape(NPine,x-7,y+2,x-1,y-5,x+6,y-5,x+4,y+1,x-3,y+3);
            PSpringShape(c,x-5,y+1,x,y-4,x+5,y-4,x+3,y,x-2,y+2);
            Line(x-8,y+4,x+3,y-3,NLime);
        }
        void Paw20(int x,int y,int c)
        {
            NOval(x,y+2,5,3,NWood);NOval(x,y+2,4,2,c);
            for(int j=-3;j<=3;j+=2)Disk(x+j*2,y-5+Math.Abs(j),2,c);
        }
        void Stick20(int x,int y,int radius,int a,int tip)
        {
            int dx=R(radius*Cos(a)),dy=R(radius*Sin(a));
            Line(x-dx,y-dy+1,x+dx,y+dy+1,NWood);Line(x-dx,y-dy,x+dx,y+dy,Gold);
            Disk(x+dx,y+dy,2,tip); Dot(x+dx-1,y+dy-1,Cream);
        }
        void Mallet20(int x,int y,int angle)
        {
            int u=x+R(11*Cos(angle)),v=y+R(11*Sin(angle));
            for(int j=-1;j<=1;j++)Line(x+j,y,u+j,v,j==0?Gold:NWood);
            for(int j=-8;j<=8;j++)
            {
                int a=u-R(j*Sin(angle)),b=v+R(j*Cos(angle));
                Disk(a,b,5,Math.Abs(j)>6?NWood:Math.Abs(j)==5?Amber:Gold);
            }
            Disk(u,v,4,Ruby);Star(u,v,2,Cream);
        }
        void Spirit20(int x,int y,int w,int c)
        {
            Disk(x,y,w+1,Plum);Disk(x,y,w,c);Arc(x,y,w-2,w-2,191,270,White);
            ScStar(x,y,Math.Max(2,w/2),Cream);
        }
        void Globe20(int x,int y,int w,int index)
        {
            int c=index switch{0=>0x3c8dfa,1=>0xfec552,_=>0xef5366};
            Disk(x,y,w+1,Velvet);Disk(x,y,w,c);
            if(index==0)
            {
                for(int j=-2;j<=2;j++)
                {
                    int u=x+j*w/4,v=y+R(w*Sin(31*f+j*80)*.45);
                    Disk(u,v,w/4,j%2==0?Mint:NLeaf);
                }
            }
            else if(index==1)
            {
                Disk(x+w/3,y-w/3,w/4,0xc57c52);Disk(x-w/2,y+1,w/5,0xe19457);Disk(x+1,y+w/2,w/6,Amber);
            }
            else
            {
                Arc(x,y,w+5,w/2,130,390,Cream);Arc(x,y,w+5,w/2,22,143,Gold);
                Line(x-w/2,y-1,x+w/2,y+2,Amber);
            }
            Arc(x,y,w-1,w-1,198,302,White);Star(x-w/2,y-w/2,1,White);
        }
        // Each miniature is small enough to fit the 36 x 44 first/last cel.
        public void FinaleToken(int id,int x,int y,int frame)
        {
            int c=Hue20[id-61];
            switch(id)
            {
                case 61:Phone20(x,y);break;
                case 62:Sun19(x,y,6);break;
                case 63:Crescent(x,y,9);Star(x+4,y-3,2,White);break;
                case 64:ScStar(x,y,9,Gold);ScStar(x,y,6,Cyan);break;
                case 65:Music20(x,y,Mint);Arc(x,y,9,6,-60,60,Gold);break;
                case 66:Strip20(x,y,Cream);break;
                case 67:Stick20(x,y,11,-50,Cyan);S7Butterfly(x+6,y-6,Lilac,frame);break;
                case 68:NCloud(x,y-4,5,Ice,Night);LKBolt(x,y,0,10);break;
                case 69:MoonPlate20(x,y,11,frame-1);break;
                case 70:ScCrown(x,y);break;
                case 71:Leaf20(x,y,NLeaf);break;
                case 72:Mask20(x,y,frame);break;
                case 73:for(int j=-3;j<=3;j++)Line(x,y+5,x+j*3,y-6+Math.Abs(j),j%2==0?Cyan:Ice);
                    Disk(x,y+3,4,White);Dot(x+1,y+4,Pink);break;
                case 74:Ribbon19(x-12,y+7,x+13,f*32,Blue,Ice);Banki20(Special,0,x,y-3,0,true);break;
                case 75:Paw20(x,y,Pink);break;
                case 76:case 77:Music20(x-3,y+3,c);Music20(x+4,y,Gold);Line(x-2,y-5,x+5,y-8,c);break;
                case 78:for(int s=-1;s<=1;s+=2){int u=x+4*s;NBox(u-1,y-6,3,13,s>0?Red:Ice);
                    PSpringShape(s>0?Red:Ice,u,y+10*s,u-5,y+4*s,u+5,y+4*s);}break;
                case 79:NSake(x,y,10,Cyan);break;
                case 80:Drum20(x,y,8,Red);break;
                case 81:Spirit20(x,y,8,Purple);break;
                case 82:NSparrow(x,y,1);break;
                case 83:Mallet20(x-3,y+5,-63);break;
                case 84:DNDango(x,y);break;
                case 85:S7Bubble(x,y,10);Crescent(x,y,5);break;
                case 86:NFeather(x,y,-38,10,White);break;
                case 87:Line(x,y,x,y+8,NWood);LKFlame(x,y-3,Amber,frame);break;
                case 88:LotusBud(x,y+5,10);LKFlame(x,y,Purple,frame);break;
                case 89:Globe20(x,y,8,frame);break;
            }
        }
    }
}
