using static Pose;

static partial class StageArt
{
    internal static string GrandFinaleBody(int id, Pose p) => "00------------10";

    sealed partial class Ink
    {
        public void GrandFinale(int id, Pose p)
        {
            int c=Hue20[id-61];
            // Two beats of anticipation, then twelve whole-body cels, then settle.
            if(!Journey)
            {
                int a=f<2?1:-1, k=f<2?f:15-f;
                int x=a*(20+6*k),y=4-f;
                switch(id)
                {
                    case 65:case 76:case 77:case 80: Music20(x,y,c);break;
                    case 66:case 67:case 70: Strip20(x,y,Cream);break;
                    case 68:case 83: Bolt19(x,y,x+6*a,y+9);break;
                    case 71: Leaf20(x,y,NLeaf);break;
                    case 73:case 85: S7Bubble(x,y,3+2*k);break;
                    case 75: Paw20(x,y+9,Pink);break;
                    case 82:case 86: Feather20(x,y,9+2*k,-43);break;
                    case 87:case 88: LKFlame(x,y,c,f);break;
                    default: Star(x,y,2+k,c);break;
                }
                int phase=p switch{Special=>0,Trick=>36,Treasure=>72,Skill=>108,_=>144};
                Arc(0,20,12+7*k,4,phase,phase+56,c);
                return;
            }
            if(id<=65) Fairies20(id,p);
            else if(id<=72) Spirits20(id,p);
            else if(id<=80) Castle20(id,p);
            else if(id<=84) Occult20(id,p);
            else Moons20(id,p);
        }


        int Key20 => f%4==3?1:f%4;
        void Play20(int id,Pose p,int x=0,int y=0,bool flip=false) =>
            Figure(id,p,Key20,x,y,flip);
        void Spin20(int id,Pose p,int x,int y,int a) =>
            Roll19(id,p,Key20,x,y,a);

        // A miniature guest drawn from the same outfit and expression as the full cel.
        void Guest20(int id,int x,int y,bool flip=false)
        {
            using var b=Effects.Paint(id,Pose.Special,Key20);
            for(int j=0;j<22;j++)
            for(int i=0;i<18;i++)
            {
                var rgb=b.GetPixel(i*4+2,j*4+2);
                if(rgb.A!=0) Dot(x+(flip?8-i:i-9),y+j-11,rgb.ToArgb()&0xffffff);
            }
        }

        void Stars20(int x,int y,int radius,int n,int c)
        {
            for(int j=0;j<n;j++)
            {
                int a=f*13+360*j/n;
                Star(x+R(radius*Cos(a)),y+R(radius*Sin(a)),1+(f+j)%3,c);
            }
        }
        void Target20(int x,int y,int r)
        {
            NBox(x-1,y,3,r+4,NWood);
            for(int k=r;k>0;k-=2)Disk(x,y,k,k%4==r%4?Red:Cream);
        }
    }
}
