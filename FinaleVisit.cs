using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {

        // Entry and departure use the same emblem as the first and last body
        // frame. The second half of each flourish moves away from the face.
        public void FinaleVisit(int id,bool enter)
        {
            int t=enter?f:9-f,dir=enter?1:-1,r=13+3*t,spin=26*t*dir,c=Hue20[id-61];
            switch(id)
            {
                case 61:
                    for(int s=-1;s<=1;s+=2)
                    {
                        int x=s*r,y=s*(r-2);
                        Line(x,y,x-8*s,y,White);Line(x,y,x,y-8*s,White);
                        Line(x,-y,x-8*s,-y,White);Line(x,-y,x,-y+8*s,White);
                    }
                    if(t<=4)NSparks(0,0,8+t*3,8,Ice);else NPage(-r,-25+t,9,6,Rose);
                    break;
                case 62: for(int j=0;j<7;j++)Arc(0,15,r+7+j,r+j,190,350,Spectrum[j]);break;
                case 63:
                    Crescent(-r,-20,8);NCloud(r,16,7,White,Ice);S7Sleep(r-4,-4);break;
                case 64:
                    for(int j=0;j<5;j++){
                        int a=72*j+spin;
                        Line(R(r*Cos(a)),R(r*Sin(a)),R(r*Cos(a+144)),R(r*Sin(a+144)),0x608ec5);
                        ScStar(R(r*Cos(a)),R(r*Sin(a)),4,Gold);}
                    break;
                case 65:
                    for(int s=-1;s<=1;s+=2)for(int j=0;j<3;j++){
                        int a=(s>0?0:180);
                        Arc(0,0,r-j*5,21,a-55,a+55,j==1?White:Mint);
                    }
                    Music20(r+3,-10-t,Cream);break;
                case 66:
                    int h=26-t;
                    NBox(-22,h,45,9,NWood);NBeam(-23,h,47);
                    for(int s=-1;s<=1;s+=2)Ghost9(s*r,10-3*t,spin);
                    break;
                case 67:
                    for(int side=-1;side<=1;side+=2){
                        Pillar10(side*r,22,50,3);
                        Strip20(side*r,-4,Cream);}
                    NBeam(-r-4,-31,2*r+9);break;
                case 68:
                    NCloud(0,25,11,Mint,Night);
                    foreach(int s in new[]{-1,1})Bolt19(s*r,-30,s*20,23);break;
                case 69:
                    MoonPlate20(0,22,r,Float9);for(int s=-1;s<=1;s+=2)MoonPlate20(s*r,3*t-35,8,s*Float9);break;
                case 70:
                    for(int j=0;j<7;j++){int a=195+j*25;S7Bubble(R((r+3)*Cos(a)),R((r+3)*Sin(a)),4);}
                    Arc(0,25,r+2,4,spin,spin+280,Gold);break;
                case 71:
                    if(t<5)ScSmoke(-6*dir,3,7+t,Silk);
                    for(int j=0;j<5;j++)Leaf20(R(r*Cos(spin+j*72)),R(30*Sin(spin+j*72)),j%2==0?NLeaf:Amber);
                    break;
                case 72:
                    for(int j=0;j<4;j++)Mask20(R(r*Cos(spin+90*j)),R(31*Sin(spin+90*j)),j);break;
                case 73: case 79:
                    Ripple19(0,24,r+4);
                    for(int j=0;j<8;j++){
                        int a=200+j*20;
                        Drop19(R(r*Cos(a)),21+R(32*Sin(a)),Cyan);}
                    if(id==79)Stick20(19,12,16,30+spin/4,Cream);
                    break;
                case 74:Ribbon19(-r,4,r,spin,Red,Cream);Ribbon19(r,8,-r,spin*2,Ruby,Amber);break;
                case 75:
                    NMoon(-r,-23,9);
                    for(int j=0;j<4;j++)Paw20(r-10*j,21+j%2*5,Pink);break;
                case 76:case 77:
                    for(int s=-2;s<=2;s++)for(int u=-45;u<=45;u++)
                        Dot(u,22+s*3+R(4*Sin(spin+u*10)),s%2==0?c:Cream);
                    for(int j=-1;j<=1;j+=2)Music20(j*r,-4+j*Float9,c);break;
                case 78:
                    for(int s=-1;s<=1;s+=2){int a=s*180;
                        Arc(0,0,r,r,spin+a,spin+a+136,s<0?Ice:Red);
                        int x=R(r*Cos(spin+a)),y=R(r*Sin(spin+a));
                        PSpringShape(s<0?Ice:Red,x,y,x+R(8*Cos(spin+a+122)),y+R(8*Sin(spin+a+122)),
                            x+R(8*Cos(spin+a+58)),y+R(8*Sin(spin+a+58)));}
                    break;
                case 80:
                    for(int s=-1;s<=1;s+=2){Drum20(s*r,16,9,Red);Stick20(s*r,-5,9,spin,White);
                        if(t%3==1)LKBolt(s*r,7,s*8,-26);}
                    break;
                case 81:
                    for(int j=0;j<7;j++){
                        int a=spin+j*51;
                        Spirit20(R(r*Cos(a)),R(31*Sin(a)),4,c);}
                    Arc(0,0,r,31,0,360,c,11);break;
                case 82:
                    S7Cloud(-r,21,Ice);S7Cloud(r,22,White);
                    NSparrow(-r,-24+t,1);NSparrow(r,-12-t,-1);break;
                case 83:
                    Arc(0,0,r,37,-90,264,Cyan);Arc(0,0,r-2,34,45,305,White);
                    for(int j=0;j<6;j++)Gem(R(r*Cos(spin+60*j)),R(37*Sin(spin+60*j)),3,Blue);break;
                case 84:
                    NBeam(-r,25,2*r+1);
                    for(int j=-1;j<=1;j+=2)DNDango(j*(r-1),16-2*(t%3));break;
                case 85:
                    for(int j=0;j<3;j++)S7Bubble(R(r*Cos(spin+120*j)),R(29*Sin(spin+120*j)),12-j*3);
                    S7Sleep(18,-8);break;
                case 86:
                    for(int j=0;j<9;j++)NFeather(((j*31+t*4)%70-35)*dir,((t*6+j*17)%64)-32,25+j*15,10,White);
                    break;
                case 87:
                    for(int s=-1;s<=1;s+=2){LKFlame(s*r,12-t,Red,spin);ScStar(s*(r-4),-24,5,Cream);}
                    Ribbon19(-r,25,r,spin,Blue,White);break;
                case 88:
                    for(int j=0;j<7;j++){
                        int a=j*360/7+spin;
                        LKFlame(R(r*Cos(a)),R(27*Sin(a)),Purple,t+j);}
                    LotusBud(0,28,11);break;
                case 89:
                    Arc(0,0,r,30,0,360,Plum,6);
                    for(int j=0;j<3;j++)Globe20(R(r*Cos(spin+j*120)),R(30*Sin(spin+j*120)),7,j);
                    break;
            }
        }

        // Miniature encore cues stay tied to the live wrist, not to the camera.
        void FinaleEncore(int id,int t,int hand,int h)
        {
            int x=hand+4*t,y=h-t*3,a=f*44,c=Hue20[id-61];
            switch(id)
            {
                case 61: Phone20(17,h); if(f<6)NSparks(28,h-10,t+3,6,c);else NightHeart(30,-17,9,c);break;
                case 62: Sun19(x,y,t+2);NSparks(x,y,8+t,9,Gold);break;
                case 63:
                    TeaCup(13,h+4);
                    int cookie=21+2*t,top=-7-t;
                    for(int i=-8;i<=8;i++)for(int j=-8;j<=8;j++)
                    {
                        int d=i*i+j*j;
                        if(d>64||f>3&&(i-6)*(i-6)+(j+5)*(j+5)<25)continue;
                        Dot(cookie+i,top+j,d>49||i%5==1&&j%4==1?NWood:j<0?Cream:Gold);
                    }
                    if(f>3)for(int j=0;j<3;j++)Dot(cookie+6+j,top+4*f-j*2,Gold);
                    break;
                case 64: for(int i=0;i<7;i++){
                    int u=11+4*i,v=h+R(7*Sin(i*56+t*14))-t*3;
                    if(i<=t+1)Star(u,v,2,Gold);if(i<=t)Line(u,v,u+4,h+R(7*Sin(i*56+t*14+56))-t*3,White);}break;
                case 65: for(int i=0;i<3;i++)Arc(hand,h,t*4+i*5,8+i*3,-60,60,Mint);break;
                case 66: Strip20(13+R(11*Sin(a)),19-7*t,Gold);Ghost9(26,h-t*4,a);break;
                case 67: NBox(18,-12,19,29,Velvet);NBox(20,-10,15,25,Cyan);Stick20(x,y,9,a,Mint);break;
                case 68: LKBolt(hand,h,4+t*5,0);Disk(19+3*t,h,5,t%2==0?White:Gold);break;
                case 69: MoonPlate20(x,y,7+t,Float9);break;
                case 70: Stick20(hand,h,11,-55-a/3,Cream);NFeather(x,y,a,12,Gold);break;
                case 71: NBeam(18,12,25);Leaf20(28,4-3*t,NLeaf);if(t>2)Tanuki20(27,4);Leaf20(34+f,9-f*3,NLime);break;
                case 72: Mask20(x,y,0);for(int s=-1;s<=1;s+=2)Line(x+7*s,y-6,x+10*s,y-13,Red);break;
                case 73: FinaleToken(id,17,h+5,f);Disk(21,y-3,t+1,White);S7Bubble(21,y-3,t+3);S7Bubble(29+f,6-f*3,2);break;
                case 74: Ribbon19(-8,8,15+5*t,a,Red,Gold);break;
                case 75: Stick20(x,y,10,a,NLeaf);Paw20(24,15,Gold);break;
                case 76: Music20(x,y,Lilac);S7Bloom(x+8,y+7,4,Pink);break;
                case 77: ScStar(x,y,6,c);for(int j=0;j<4;j++)Dot(x+3*j,y-2*j,White);break;
                case 78: ScDial(25,h-9,11,-a);break;
                case 79: Line(hand,h,x+3,y-8,Ice);NBox(19,7,17,3,Red);Arc(23,3,11,11,a,a+268,Rose);break;
                case 80: Drum20(23,8,10,Rose);Stick20(16,h-6,9,-f*71,Gold);break;
                case 81: GoldCoin(x,y,6);Arc(x,y,9,4,a,a+270,Lilac);break;
                case 82: NSparrow(x+4,y+1,-1);S7Cloud(22,10,White);break;
                case 83: NOval(25,h+10,11,5,Cream);NOval(25,h+9,6,2+2*t,White);break;
                case 84: DNDango(x,y);if(f>4)NightHeart(26,-24,5,Pink);break;
                case 85: ScStar(x,y,t+2,Gold);S7Bubble(x,y,t+7);break;
                case 86: for(int j=0;j<3;j++)NFeather(x+3*j,y+j*4,a+j*10,13,White);break;
                case 87: LKFlame(x,y,Amber,f);ScStar(x,y-7,5,Cream);break;
                case 88: LotusBud(x,y+6,12);LKFlame(x,y,Purple,f);break;
                case 89: for(int j=0;j<3;j++)Globe20(25+R(13*Cos(a+120*j)),h+R(10*Sin(a+120*j)),5,j);break;
            }
        }
    }
}
