static partial class StageArt
{
    sealed partial class Ink
    {
        void MountainChat(string motif)
        {
            int x=Tw(2,15,-9,8)+Tw(21,34,0,-9);
            int y=12-TAJump(2,15,8)-TAJump(21,34,6);
            switch(motif)
            {
                case "coin":
                    // The coin lands perfectly on its edge.
                    y=13-TAJump(2,17,20)-TAJump(17,25,8)-TAJump(25,29,3);
                    x=Tw(2,17,-10,6)+Tw(17,29,0,-6);
                    NOval(x,16,3,1,TADeep);
                    if(f>=29 || f%4==2) {
                        NBox(x-1,y-5,3,9,TAWood);NBox(x-1,y-5,2,8,Gold);
                        Line(x,y-5,x,y-2,White);
                    }else JCoin(x,y);
                    if(f>28) Star(x-4,y-4,1+f%3,Gold);
                    break;
                case "news":
                    // Fold a newspaper into a camera and expose the plate.
                    if(f is >=11 and <=21) {
                        TAArt(-6,5,1,"..kkk..kkkk..",".krrkkkkcckk.","kkkkkkkkkkkkk",
                        "kggkkssskkkik","kukkiswcskkkk","kkkkscciskkkk","kkkkkssskkkkk",".kkkkkkkkkkk.");
                        if(f is 14 or 15 or 16) Star(4,4,6-2*(f-14),Cream);
                    }else {
                        TAArt(x-7,y-5,1,".kkkkkkkkkkkkk.","kwwwwwwkwwwwwwk","kwrrrwwkwkkkkwk",
                            "kwkkwkwkwiisswk","kwkkwkwkwsffswk","kwkkwkwkwfffmwk","kwkkwkwkwkkkkwk",
                            "kwwwwwwkwwwwwwk",".kkkkkkkkkkkkk.");
                    }
                    if(f>21)Star(9,4+f%4,2,Gold);
                    break;
                case "maple":
                    Line(-10,16,10,16,TAWood);
                    for(int i=0;i<3;i++) {
                        int h=(f+i*9)%26;
                        int dx=R(7*Sin(15*h+110*i));
                        JMaple(dx,-7+Math.Min(20,h),i==0?Amber:i==1?Red:0xe95326,R(2*Cos(18*h)));
                    }
                    break;
                case "gear":
                    JGear(-6,10,5*f); JGear(6,10,22-5*f);
                    if(f<14 || f>25) {
                        int v=Tw(0,13,1,7)-Tw(26,35,0,6);
                        NBox(-8,17,16,2,Navy);Line(0,0,0,v,TAWood);JPinwheel(0,v-7,f*15,Rose,6);
                    }else Star(0,4-TAJump(14,25,7),2+f%2,Gold);
                    break;
                case "doll":
                    for(int i=0;i<3;i++){
                        int u=-13+(f*2+i*8)%22;
                        Line(u,16+i,u+4,16+i,i==0?White:Cyan);
                    }
                    JPaper(Tw(3,15,-10,5),8+R(2*Sin(f*30)),1);
                    if(f>=13)JPaper(Tw(13,28,-11,-5),9+R(2*Cos(f*30)),-1);
                    if(f>25)TAHeart(0,-1-TAJump(26,35,4));
                    break;
                case "frog":
                    NOval(0,16,12,2,TAFern);NOval(0,15,10,2,TALime);
                    x=Tw(1,11,-9,7)-Tw(13,23,0,14)+Tw(25,33,0,7);
                    y=11-TAJump(1,11,13)-TAJump(13,23,15)-TAJump(25,33,8);
                    JFrog(x,y,f%9==0?1:0);
                    if(f>=30)TAArt(8,1-(f-30),1,".rrr",".r.r",".r..","rr..");
                    break;
            }
        }
    }
}
