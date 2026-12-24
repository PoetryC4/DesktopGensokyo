static partial class StageArt
{
    sealed partial class Ink
    {
        public void LotusVisit(int id,bool enter)
        {
            int t=enter?f:9-f, q=enter?1:-1, c=LotusHue(id);
            int phase=t*24,spread=18+3*t;
            switch(id){
                case 44:
                    for(int s=-1;s<=1;s+=2){
                        NCloud(s*(18+t*2),-23,5,0x837fb8,Night);
                        LKBolt(s*(18+t*2),-23,-s*(t+6),24+2*t);
                        for(int j=0;j<22;j++){
                            int y=R(6*Sin(phase+j*15))+15-j;
                            Dot(s*(16+j),y,White);Dot(s*(16+j),y+1,Blue);
                        }
                    }
                    break;
                case 45:
                    for(int s=-1;s<=1;s+=2){
                        NCloud(s*(9+3*t),23+R(3*Sin(phase)),6,White,0xbeb7ec);
                        LKPeach(s*spread,-8-R(20*Sin(phase)));
                    }
                    PSpringShape(Navy,-17,22,18,22,12,30,-7,34);
                    Line(-16,23,17,23,0xb4b9ca);Line(-12,27,13,27,Gold);
                    break;
                case 46:
                    for(int s=-1;s<=1;s+=2){
                        Line(s*17,-42,s*(18+R(3*Sin(phase))),15,0xc49562);
                        for(int j=0;j<8;j++)Dot(s*17,-38+j*7+t%7,Cream);
                        for(int j=0;j<3;j++)
                            Arc(s*(13+j*11),22-R((j*6+3*t)%24),3,3,0,360,Cyan);
                    }
                    Arc(0,24,24+t*2,3+t%4,0,359,Ice);
                    break;
                case 47:
                    for(int s=-1;s<=1;s+=2){
                        int x=s*(24+2*t);
                        LKWeb(x,-19,12,phase/6);Line(x,-19,s*15,13,White);
                        Disk(s*23,7-t*2,2,Cyan);
                    }
                    break;
                case 48:
                    for(int j=0;j<3;j++)Arc(0,22+j*3,13+(j*13+t*3)%34,5,0,360,j==1?Mint:0x59b46b);
                    for(int s=-1;s<=1;s+=2)for(int j=0;j<3;j++)
                        LKFlame(s*(21+j*12),17-(t*4+j*9)%40,j%2==0?c:0x49a36d,t+j);
                    break;
                case 49:
                    for(int s=-1;s<=1;s+=2){
                        int x=s*(18+3*t);
                        PSpringStroke(Amber,s*4,21,x/2,25,x/2+4*s,20,x,27);
                        NSake(x,4-R(18*Sin(phase)),8,Gold);
                        for(int j=0;j<4;j++)Star(s*(22+6*j),17-(j*11+t*5)%41,1+j%2,Cream);
                    }
                    break;
                case 50: case 53:
                    for(int s=-1;s<=1;s+=2){
                        int a=phase+s*60;
                        int x=s*(27+R(6*Sin(a))), y=-10+R(5*Cos(a));
                        int edge=id==50?Ruby:Blue, strand=id==50?Rose:Cyan;
                        var tip=HeartLead(x,y,9+(9-t)/2,edge,strand,Cream,q*a*2);
                        int v=15+R(6*Sin(a));
                        for(int j=1;j>=0;j--)
                            PSpringStroke(j==0?strand:edge,tip.X,tip.Y+j,x,10+j,s*29,v+j,s*22,v+6+j,s*14,21+j);
                        if(id==50)LKEye(s*29,v,t%5!=2);
                        else {
                            Line(s*29,v,s*26,v+9,0x39987e);
                            Disk(s*29,v,5,Ruby);Arc(s*29,v,4,4,80,325,Rose);Arc(s*29,v,2,2,195,415,Pink);
                        }
                    }
                    break;
                case 51:
                    for(int s=-1;s<=1;s+=2){
                        int x=s*18;
                        JGear(x,26,phase*q);
                        for(int j=0;j<2;j++)LKFlame(s*(26+j*12),16-(t*5+j*15)%34,Mint,t+j);
                    }
                    Line(-22,20,22,20,0xb86954);Line(-22,21,22,21,Gold);
                    for(int j=0;j<4;j++)Line(-48+j*3,13+j*4,-38+j*4,13+j*4,Ice);
                    break;
                case 52:
                    for(int j=0;j<12;j++){
                        int a=j*30+phase,r=22+(j+t)%3*6;
                        Line(R(21*Cos(a)),R(21*Sin(a)),R(r*Cos(a)),R(r*Sin(a)),j%2==0?Amber:Gold);
                        Star(R((r+3)*Cos(a)),R((r+3)*Sin(a)),2,Cream);
                    }
                    for(int s=-1;s<=1;s+=2)NCloud(s*(20+t*2),22,5,0x746484,Navy);
                    break;
                case 54:
                    for(int s=-1;s<=1;s+=2){
                        LKMouse(s*(40-t*2),20-R(Math.Abs(6*Sin(phase))),-s*q);
                        JCoin(s*26,13-R(32*Sin(phase*.8)));
                        for(int j=0;j<5;j++)Disk(s*(4+j*8),27-R(7*Sin(phase+j*30)),2,0xb87347);
                    }
                    break;
                case 55:
                    for(int j=0;j<12;j++){
                        int x=(j*29+4*t)%96-48,y=(17*j+8*t)%65-36;
                        if(Math.Abs(x)>17||y<-24)Line(x,y,x-1,y+4,Ice);
                    }
                    for(int s=-1;s<=1;s+=2){
                        LKUmbrella(s*(23+t*2),R(12*Sin(phase))-14,t);
                        Arc(s*21,24,t*2+5,3+t%3,0,360,Cyan);
                    }
                    break;
                case 56:
                    for(int s=-1;s<=1;s+=2){
                        int x=s*(14+3*t), y=12-R(9*Sin(phase));
                        NCloud(x,y,6,Pink,0x8c61bd);
                        for(int j=0;j<4;j++)NOval(x+s*(j*3-5),y-7-j%2*3,2,6,0xf2b0dd);
                        NOval(x-s*7,y-2,4,3,Pink);
                    }
                    NCloud(0,26,5,White,Lilac);
                    break;
                case 57:
                    for(int s=-1;s<=1;s+=2) {
                        int x=s*(21+2*t),y=-26+4*t;
                        for(int v=y-6,j=0;v>=-42 && j<7;v-=5,j++)Arc(x,v,1+j%2,3,0,360,0x84c0df);
                        LKAnchor(x,y);
                        for(int j=0;j<3;j++)Arc(s*(12+j*12),26+R(3*Sin(phase+j*40)),11,4,0,180,j==1?Cyan:White);
                    }
                    break;
                case 58:
                    for(int j=0;j<4;j++){
                        int a=phase*j/6+t*6;
                        Arc(0,0,28+j*4,22+j*4,a+j*90,a+j*90+65,Gold);
                        Star(R((28+j*4)*Cos(a+j*90)),R((22+j*4)*Sin(a+j*90)),3,Cream);
                    }
                    for(int s=-1;s<=1;s+=2)LKTower(s*27,R(16*Sin(phase+s*70)));
                    break;
                case 59:
                    for(int j=-2;j<=2;j++){
                        int x=j*20,y=26-R(3*Sin(phase+60*j));
                        LKLotus(x,y,1+(j+2+t)%2);
                        if(j!=0)Star(x,14-(t*5+11*j+44)%48,2+j%2,Cream);
                    }
                    break;
                case 60:
                    for(int s=-1;s<=1;s+=2){
                        int x=s*(26+R(12*Cos(phase))),y=R(13*Sin(phase*s))-13;
                        LKSaucer(x,y,t);
                        for(int j=1;j<=3;j++)Arc(x,y+5+6*j+t%6,4+j*2,2,0,360,j==2?Mint:Lilac);
                    }
                    break;
            }
            // A travelling glint links the two halves of the arrival. Keep the face clear.
            for(int side=-1;side<=1;side+=2)
                Star(side*(16+3*t),q*side*(t*5-22),1+(t%3),c);
        }
    }
}
