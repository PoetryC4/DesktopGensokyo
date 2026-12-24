static partial class StageArt
{
    sealed partial class Ink
    {
        // The host speaks, the guest answers and the host gets the final beat.
        // Props stay below the line reserved for the speech balloon.
        void LotusChat(string motif)
        {
            int x=Tw(3,15,-9,8)-Tw(21,32,0,13);
            int y=10-TAJump(3,15,8)-TAJump(21,32,5);
            int phase=f*20, floatY=R(2*Sin(phase));
            switch(motif)
            {
                case "peach":
                    NCloud(0,15,4,Ice,0x788ec9);
                    LKPeach(x,Math.Min(9,18-Tw(0,5,0,9))-TAJump(6,17,17)-TAJump(22,32,8));
                    if(f>=22)LKPeach(8,-3+floatY);
                    break;
                case "web":
                    int d=3+Tw(0,12,0,10)-Tw(29,35,0,5);
                    LKWeb(0,6,d,8+R(7*Sin(phase)));
                    Line(-12,11,0,6,White);Line(0,6,12,11,White);
                    if(f>=12)LKBucket(0,3-TAJump(12,21,6)-TAJump(21,31,9),f%6!=4);
                    break;
                case "rose":
                    int a=f<17?-8:8,stem=13-TAJump(0,16,9)-TAJump(17,34,11);
                    if(f==16 || f==17 || f==33)Star(a,1,4,Mint);
                    Line(a,14,a,stem-5,TAFern);Line(a,stem,a-4,stem-3,Mint);
                    Disk(a,stem-6,5,Ruby);Arc(a,stem-6,4,4,65,341,Rose);
                    Arc(a,stem-6,2,2,180,404,Pink);
                    TAHeart(-a,4+floatY);
                    break;
                case "sunball":
                    NOval(0,16,11,2,0xac5a4b);NOval(0,15,9,1,Gold);
                    int h=4-Tw(1,14,0,8)+Tw(19,29,0,8)+floatY;
                    if(f<25)LotusToken(52,x/2,h,f);
                    else {
                        NCloud(x/2,h-3,4,Ice,0x96c4e7);
                        for(int i=-2;i<=2;i++) {
                            int b=4+(i*5+f)%10;Line(i*4,b,i*4-1,b+2,Cyan);
                        }
                    }
                    break;
                case "pagoda":
                    LKMouse(Tw(0,12,-10,2)-Tw(26,35,0,10),13+f%2,f<26?1:-1);
                    LKTower(x,y-4-TAJump(12,25,8));Star(x+5,y-9,1+f%2,Gold);
                    break;
                case "boat":
                    for(int i=0;i<4;i++){
                        int u=(i*7+f)%22-13;
                        Arc(u,14,4,2,0,180,i%2==0?Ice:Cyan);
                    }
                    TAArt(x-7,y+1+floatY,1,".......k.......","......kwk......",
                        ".....kwywk.....","....kwyyywk....","...kwyyyyywk...",
                        "kwwwwwwkwwwwwwk",".kiiiikkwwwwkk.","..kkkkkkkkkkk..");
                    if(f is >=12 and <=28)NCloud(x,y-2+floatY,3,Pink,Lilac);
                    break;
                case "lotus":
                    for(int i=-1;i<=1;i++) {
                        int v=15-TAJump(4+i*3,26+i*3,6);
                        LKLotus(i*10,v,1+(f/3+i+2)%2);
                    }
                    Star(0,-1+floatY,1+f%3,Gold);
                    break;
                case "saucer":
                    int ufo=Tw(1,12,0,-9)+Tw(22,31,0,7)+floatY;
                    if(f is >=8 and <=25) {
                        PSpringShape(0x527783,x/2-2,ufo+3,x/2+2,ufo+3,6,14,-6,14);
                        JCoin(0,13-TAJump(8,25,12));
                    } else JCoin(0,13);
                    LKSaucer(x/2,ufo,f);break;
                case "umbrella":
                    for(int i=0;i<7;i++){
                        int u=i*4-12,v=(f*3+i*5)%20-8;
                        if(v<0||Math.Abs(u)>8)Line(u,v,u-1,v+2,Ice);
                    }
                    LKUmbrella(x/2,3+floatY,f);
                    Arc(0,15,8+f%4,2,0,180,Cyan);break;
            }
        }
    }
}
