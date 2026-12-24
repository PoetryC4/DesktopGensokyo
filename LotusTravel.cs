// The opening miniature is also the object that gets passed between friends.
// All measurements below are in cells on the 2 px sprite grid.
static partial class StageArt
{
    sealed partial class Ink
    {
        static int LotusHue(int id)=>id switch {
            44=>0x92bbff,45=>0xff9389,46=>0x66eaa9,47=>0xffc956,48=>0x8bd968,49=>0xef884e,
            50=>0xff90bd,51=>0x6efadf,52=>0xffb442,53=>0x6bd79b,54=>0xbdabe7,
            55=>0x51ccee,56=>0xefb2f2,57=>0x73cdff,58=>Gold,59=>0xe596ee,_=>0xf27384
        };

        void LKBolt(int x,int y,int dx,int dy)
        {
            int a=x+dx/2,b=y+dy/2;
            PSpringStroke(Blue,x-1,y,a-5,b+1,a+3,b-2,x+dx-1,y+dy);
            PSpringStroke(Ice,x,y,a-4,b+1,a+4,b-2,x+dx,y+dy);
            Star(a,b,2,White);
        }
        void LKPeach(int x,int y)
        {
            for(int s=-1;s<=1;s+=2) {
                PSpringShape(0x2b975d,x,y,x+7*s,y-6,x+5*s,y-2);
                Line(x,y,x+6*s,y-5,0xacf668);
                NOval(x+2*s,y,4,5,Ruby);NOval(x+2*s,y-1,3,4,s<0?Pink:Rose);
            }
            PSpringShape(Rose,x-4,y+3,x+4,y+3,x,y+6);
            Line(x-1,y-2,x,y+2,0xf66b76);Line(x-4,y-2,x-3,y-3,Cream);
        }
        void LKBucket(int x,int y,bool eyes)
        {
            Arc(x,y,7,10,180,360,0xd9b184);
            PSpringShape(0x552c40,x-7,y-3,x+7,y-3,x+5,y+7,x-5,y+7);
            for(int j=-2;j<=2;j++)Line(x+j*3,y-2,x+j*2,y+5,0xebac5b);
            NOval(x,y-3,7,3,0xf1b876);NOval(x,y-3,6,2,Navy);
            if(eyes){Dot(x-2,y-3,Cyan);Dot(x+2,y-3,Cyan);}
            Line(x-5,y+4,x+5,y+4,0x8e94ad);Line(x-6,y+1,x+6,y+1,0x734654);
        }
        void LKWeb(int x,int y,int r,int spin)
        {
            for(int i=0;i<8;i++){
                int a=i*45+spin;
                Line(x,y,x+R(r*Cos(a)),y+R(r*Sin(a)),Ice);
                for(int b=3;b<r;b+=4){
                    int u=x+R((b-1)*Cos(a+22)),v=y+R((b-1)*Sin(a+22));
                    PSpringStroke(0xbbc9ed,x+R(b*Cos(a)),y+R(b*Sin(a)),u,v,x+R(b*Cos(a+45)),y+R(b*Sin(a+45)));
                }
            }
            Disk(x,y,2,Gold);Dot(x,y,White);
        }
        void LKFlame(int x,int y,int c,int phase)
        {
            int v=R(3*Sin(phase*43));
            PSpringShape(c,x-4,y,x-2,y-6,x+v,y-9,x+2,y-5,x+3,y-6,x+4,y);
            Disk(x,y,4,c);Disk(x,y,2,Cream);Dot(x-1,y-1,White);
        }
        void LKEye(int x,int y,bool open)
        {
            Disk(x,y,7,Plum);Disk(x,y,6,open?Rose:0x55a5b1);
            if(open) {
                NOval(x,y,5,3,White);Disk(x,y,3,Ruby);Disk(x,y,1,Navy);Dot(x+1,y-1,White);
            } else Arc(x,y-1,5,3,8,172,Navy);
            Line(x-3,y-4,x-1,y-5,White);
        }
        void LKMouse(int x,int y,int d)
        {
            Arc(x-6*d,y,4,3,d>0?144:0,d>0?360:216,Pink);
            NOval(x,y,6,3,0x625b89);NOval(x,y-1,5,2,0xb0a4db);
            Disk(x+2*d,y-3,3,0x706799);Disk(x+2*d,y-3,2,Pink);
            Dot(x+4*d,y-1,Navy);Dot(x+6*d,y,Rose);Dot(x+2*d,y+3,White);
        }
        void LKUmbrella(int x,int y,int phase)
        {
            Line(x,y-7,x,y+6,0xe79b57);Arc(x-2,y+6,2,2,0,180,Gold);
            for(int j=-9;j<=9;j++) {
                int w=R(6*Math.Sqrt(1-j*j/82d));
                Line(x+j,y-w,x+j,y+1-Math.Abs(j%3),j%4==0?0xd486f1:0x7240ac);
                Dot(x+j,y-w,Pink);
            }
            NOval(x,y-2,3,3,White);Disk(x,y-2,2,Ruby);Dot(x,y-2,Navy);Dot(x-1,y-3,White);
            int h=R(2*Sin(36*phase));
            for(int j=-1;j<=1;j++)PSpringStroke(Rose,x+j,y+1,x+3+j,y+3,x+5+j+h,y+1);
        }
        void LKAnchor(int x,int y)
        {
            for(int j=0;j<2;j++){
                int c=j==1?Ice:0x5360ab;
                Arc(x+j,y-6,3,3,0,360,c);Line(x+j,y-3,x+j,y+6,c);
                Arc(x+j,y,7,6,8,172,c);Line(x-4+j,y-2,x+4+j,y-2,c);
            }
            for(int s=-1;s<=1;s+=2)PSpringShape(White,x+5*s,y+2,x+8*s,y-2,x+8*s,y+3);
        }
        void LKTower(int x,int y)
        {
            NBox(x-4,y-1,9,7,0x934043);NBox(x-3,y-1,7,6,Gold);
            NBox(x-1,y,3,4,Red);Line(x-5,y+5,x+5,y+5,Cream);
            for(int i=0;i<2;i++){
                int v=y-1-3*i,w=7-2*i;
                PSpringShape(Amber,x-w,v,x,v-4,x+w,v);Line(x-w,v,x+w,v,Gold);
            }
            Star(x,y-8,2,Cream);
        }
        void LKLotus(int x,int y,int bloom)
        {
            NOval(x,y+2,10,2,0x328977);
            for(int j=-2;j<=2;j++){
                int dx=j*(2+bloom),dy=-8+2*Math.Abs(j);
                PSpringShape(j%2==0?Rose:Pink,x-3,y,x+dx-2,y+dy+3,x+dx,y+dy,x+dx+2,y+dy+3,x+3,y);
                Line(x+dx,y+dy,x+dx/2,y-2,White);
            }
            NOval(x,y,5,2,Pink);Line(x-2,y-1,x+2,y-1,Gold);
        }
        void LKSaucer(int x,int y,int t)
        {
            NOval(x,y-2,6,5,Night);NOval(x,y-3,5,3,Cyan);Dot(x-2,y-5,White);
            NOval(x,y+2,10,4,0x412856);NOval(x,y+1,10,3,Red);
            Line(x-9,y,x+9,y,Ice);
            for(int j=-2;j<=2;j++)Disk(x+4*j,y+2,1,(j+t+9)%3==0?Gold:Mint);
        }
        public void LotusToken(int id,int x,int y,int t)
        {
            switch(id){
                case 44: NCloud(x,y-3,4,Ice,Blue);LKBolt(x+2,y-2,-4,12);break;
                case 45: LKPeach(x,y);break;
                case 46: LKBucket(x,y,true);break;
                case 47: LKWeb(x,y,11,t*6);break;
                case 48: LKFlame(x,y,0x88e16d,t);break;
                case 49: NSake(x,y-4,10,Gold);break;
                case 50: LKEye(x,y,true);break;
                case 51: LKFlame(x,y,Mint,t);break;
                case 52:
                    for(int j=0;j<8;j++){
                        double a=j*45+t*12;
                        Line(x+R(7*Cos(a)),y+R(7*Sin(a)),x+R(10*Cos(a)),y+R(10*Sin(a)),Amber);
                    }
                    Disk(x,y,7,Red);Disk(x,y,6,Gold);Disk(x-1,y-1,4,Cream);break;
                case 53: LKEye(x,y,false);break;
                case 54: LKMouse(x,y,1);break;
                case 55: LKUmbrella(x,y,t);break;
                case 56:
                    NCloud(x,y,5,0xe4abee,0x974b9d);
                    for(int s=-1;s<=1;s+=2){Line(x+s,y-3,x+s*5,y-5,Navy);Dot(x+s*3,y-2,White);}
                    break;
                case 57: LKAnchor(x,y);break;
                case 58: LKTower(x,y);break;
                case 59: LKLotus(x,y+2,2);break;
                case 60: LKSaucer(x,y,t);break;
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
        }
    }
}
