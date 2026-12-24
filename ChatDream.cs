static partial class StageArt
{
    sealed partial class Ink
    {
        // Hand the object over twice. The second pass shows the punch line.
        void DreamChat(string motif)
        {
            int x=Tw(3,15,-8,8)-Tw(21,32,0,14), y=9-TAJump(3,15,9)-TAJump(21,32,7);
            double a=f*20;
            int u=R(9*Cos(a)),v=R(3*Sin(a));
            switch(motif)
            {
                case "photo":
                    if(f is 5 or 19)Star(x,0,6,Cream);
                    for(int j=-5;j<=5;j++)Line(x-4,y+j,x+4,y+j,White);
                    for(int j=-4;j<=2;j++)Line(x-3,y+j,x+3,y+j,f<6?TADeep:Blue);
                    if(f>=6) {
                        Disk(x-1,y,2,Gold);Dot(x-1,y,TADeep);
                        if(f>=19){Disk(x+2,y-2,2,Rose);Dot(x+2,y-2,TADeep);}
                    }
                    Line(x-2,y+4,x+1,y+4,Lilac);break;
                case "mask":
                    Disk(x,y,5,Ruby);Disk(x,y-1,5,Cream);
                    foreach(int s in new[]{-1,1}) {
                        Line(x+s,y-1,x+s*3,y+(f<14?0:f<24?-1:-2),TADeep);
                        Dot(x+3*s,y+1,Rose);
                    }
                    if(f<14)Arc(x,y+1,1,1,0,180,Ruby);
                    else if(f>=24)Disk(x,y+2,1,Ruby);
                    else Line(x-1,y+2,x+1,y+2,Ruby);
                    break;
                case "bolt":
                    NCloud(0,-4+v,5,Lilac,Night);
                    Gem(-9,10,4,Cyan);Gem(9,10,4,Gold);
                    int d=f%5-2;
                    if(f%9<7){
                        Line(u/2,-3+v,d,3,Cream);Line(d,3,d+3,2,White);
                        Line(d+3,2,f<18?9:-9,10,Gold);
                        Star(f<18?9:-9,10,f%4,White);
                    }
                    break;
                case "dish":
                    int dir=f<18?1:-1;
                    for(int j=0;j<5;j++)Line(x-6+j,y+j*dir,x+6-j,y+j*dir,j==0?Blue:j==3?Ice:White);
                    Line(x-2,y+5*dir,x+2,y+5*dir,Blue);
                    if(f>=18){Line(x-3,y+1,x-3,y+5,TAWood);Line(x+3,y+1,x+3,y+5,TAWood);}
                    break;
                case "drum":
                    int rise=f%12, nx=R(4*Sin(a)), ny=-2-rise;
                    Disk(nx,ny,1,Gold);Line(nx+1,ny,nx+1,ny-4,Cream);Line(nx+1,ny-4,nx+3,ny-3,Gold);
                    int h=10-TAJump(7,10,2)-TAJump(22,26,2);
                    Disk(0,h,7,Ruby);Disk(0,h-2,6,Gold);Disk(0,h-2,5,Cream);
                    for(int j=-1;j<=1;j+=2) {
                        int b=(f+(j==1?4:0))%8,r=h-2-Math.Abs(4-b)*3;
                        Line(j*11,8,j*2,r,TAWood);Disk(j*2,r,1,Amber);
                        if(b==4)Star(j*4,r-2,3,White);
                    }
                    break;
                case "dream":
                    for(int i=0;i<3;i++) {
                        int k=(f+i*12)%36,z=12-k*3/4,w=R(7*Sin(10*k));
                        int r=2+k/9;
                        Arc(w,z,r,r,0,360,i==0?Cyan:Pink);
                        Arc(w,z,r-1,r-1,200,260,White);
                        if(k>22)Star(w,z,2,Gold);
                    }
                    break;
                case "planet":
                    if(v<=0)Disk(u,4+v,2,Rose);
                    Disk(0,5,6,Night);Disk(0,4,5,Blue);
                    Disk(-2+u/4,3,2,Mint);Disk(2+u/4,6,1,Mint);
                    Arc(0,4,10,3,0,180,Ice);
                    if(v>0)Disk(u,4+v,2,Rose);
                    Disk(-u,4-v,1,Gold);break;
            }
        }
    }
}
