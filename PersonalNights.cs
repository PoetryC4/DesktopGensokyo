static partial class StageArt
{
    sealed partial class Ink
    {
        void Later(int id,int t,int hand,int h)
        {
            switch(id)
            {
                case 11:
                    int r=5+t*2;
                    Arc(26,1,r,r,0,360,Ice);
                    Arc(26,1,r-2,r-2,201,240,White);
                    Line(26-r/2,2+r,26+r/2,2+r,Blue);
                    Line(25-r/2,3+r,27+r/2,3+r,Night);
                    Snowflake(26,1,3+t);
                    for(int j=0;j<8;j++)
                    {
                        int a=j*45+f*20;
                        Dot(26+R((r-3)*Cos(a)),1+R((r-3)*Sin(a)),White);
                    }
                    break;
                case 12:
                    ReadOnlySpan<int> px=[19,23,26,31,34,29,24,17,12], py=[15,11,3,-8,-14,-10,-1,8,12];
                    int x=px[f], y=py[f];
                    Arc(22,12,12,4,0,190,Rose);
                    Line(34,12,x,y,Rose);
                    Disk(x,y,6,Ruby); Disk(x,y,5,Rose);
                    for(int j=-3;j<=3;j+=3) Line(x-3,y-1+j,x+3,y+1+j,Silk);
                    if(f>=6) SpringToken(12,26,1+3*(f-6));
                    break;
                case 13:
                    int doll=16+f*3,sag=3-Math.Abs(4-f);
                    Line(hand,h,doll,9+sag,Ice); Line(doll,9+sag,47,4,Ice);
                    SpringToken(13,doll,4+sag);
                    Line(doll-8,3+sag,doll+8,1+sag,Gold);
                    if(f>5) Star(45,0,2,Gold);
                    break;
                case 14:
                    for(int j=0;j<3;j++)
                    {
                        int a=20+9*j, lift=Math.Clamp((f-j)*3,0,16);
                        Line(a,17,a,17-lift,0x77c573);
                        Disk(a,17,1,Amber);
                        if(lift>4) { Line(a,14,a+3,10,Mint); Line(a,12,a-3,9,Mint); }
                        if(lift>9) Daisy(a,17-lift,2+j%2);
                        if(f>=6) Blossom(a+f-6,2-lift-j);
                    }
                    break;
                case 15:
                    Crescent(-24,-12,5+t);
                    for(int j=0;j<4;j++)
                    {
                        int u=18+j*7,v=6-j*4+R(4*Sin(j*50-f*45));
                        if(f<6) Music(id,u,v);
                        else Stamp(u,v,"...ww","..ww",".ww","wwww","..ww",".ww");
                    }
                    break;
                case 16:
                    for(int j=0;j<4;j++)
                    {
                        int q=(f+2*j)%9,u=16+q*3,v=6-q*4;
                        if(q>=7) { Star(u,v,3,Gold); continue; }
                        Arc(u,v,4+q/2,4+q/2,0,360,Cyan);
                        Dot(u-2,v-2,White); Music(id,u-1,v+1);
                    }
                    break;
                case 17:
                    for(int j=0;j<7;j++)
                    {
                        int u=13+j*5,v=9-j*3+(f%7==j?3:0);
                        for(int k=0;k<7;k++) Line(u,v+k,u+4,v+k,k==6?Plum:j==f%7?Rose:White);
                        Line(u+4,v,u+4,v+3,Navy);
                    }
                    Music(id,15+5*(f%7),4-3*(f%7));
                    break;
                case 18:
                    int part=Math.Max(0,f-4)*3;
                    int cut=f<4?10-f*6:-14+(f-4)*6;
                    Stamp(26-part,cut,"..s.s","sssw.","swws.",".Rsw","..ss",".R.");
                    Stamp(30+part,cut,"s.s",".ssws","swss","wsR","ss",".R");
                    if(f is 3 or 4 or 5)
                    {
                        Arc(16,-23,23,28,10,103,Mint);
                        Arc(16,-23,24,29,10,87,White);
                        Star(30,-12,3,White);
                    }
                    if(f>=6) Blossom(42,cut-7);
                    break;
                case 19:
                    int treat=18+t*4;
                    Stamp(treat-5,1,"..sssss",".sswwsss","sswssssss","ssssssssR","RRRRRRRRR",".ppppppp");
                    Line(treat-5,5,treat+2,2,0x3d955e);
                    SpringToken(19,treat-6, -7+R(Sin(f*63)*5));
                    if(f>5) Blossom(39,-10);
                    break;
                case 20:
                    for(int j=0;j<=5;j++)
                    {
                        int v=-12+5*j;
                        Line(16,v,40,v,Amber);
                        if(j==5) continue;
                        int pos=18+Math.Clamp(f-j,0,3)*3;
                        for(int k=0;k<3;k++)
                        {
                            Disk(pos+4*k,v+2,2,0xbd5828);
                            Disk(pos+4*k,v+1,1,Gold);
                        }
                    }
                    Line(16,-12,16,13,Ruby); Line(40,-12,40,13,Ruby);
                    if(f>=6) Star(39,-16,2,Gold);
                    break;
                case 21:
                    Gap(-25,9,5+t); Gap(25,9,5+t);
                    int side=f<4?-1:1;
                    if(f!=4) TeaCup(25*side, f<4?-8+4*f:4-(f-5)*4);
                    else { Star(-25,6,3,Gold); Star(25,6,3,Gold); }
                    break;
                case 22:
                    NightToken(22,0,4);
                    for(int i=-1;i<=1;i+=2)
                    {
                        int u=i*(9+4*t);
                        Stamp(u-4,3,"wwwwwwwww","rRgggggRr",".rRRRRRr","..rrrrr","....g","..rRrRr");
                        if(t>=3) Arc(u,1,t*2,5,20*f,20*f+290,White);
                    }
                    break;
                case 23:
                    int boat=8+4*f;
                    Stamp(boat-6,6,"......g",".....gg","....gwg","...gwwg","..gwwwg","wwwwwwwwwwwww",".iaaaaaaaaai","..iiiiiiiii");
                    Arc(boat,15,10,2,5,175,Cyan);
                    for(int i=0;i<5;i++) LightBug(boat-8+4*i,1-i*3+R(4*Sin(72*i+40*f)),1+i%2);
                    break;
                case 24:
                    Line(13,-17,44,-17,Navy);
                    for(int j=0;j<3;j++)
                    {
                        int u=16+12*j;
                        Line(u,-17,u,-8,Gold); Lantern(u,-4);
                        if(f<j*2+1) Disk(u,-4,3,Wine);
                        else { Disk(u,-4,3,Gold); Star(u,-4,2,Cream); }
                        if(f>4+j) Music(17,u,11);
                    }
                    break;
                case 25:
                    for(int j=0;j<23;j++) Line(16,j-13,35,j-13,j==0||j==22 ? Amber : Cream);
                    for(int j=0;j<4;j++) Line(18,-10+5*j,29,-10+5*j,Iris);
                    for(int j=0;j<3;j++)
                    {
                        int end=Math.Clamp(180*(f-j*2),0,360);
                        if(end>0) Arc(31,-9+6*j,3,3,-90,end-90,Red);
                    }
                    Line(33,Math.Min(6,2*f-9),40,Math.Min(0,2*f-16),Red);
                    if(f>6) Star(36,-15,3,Gold);
                    break;
                case 26:
                    ReadOnlySpan<int> ax=[4,5,7,13,19,25,30,32,32], ay=[5,3,1,-7,-18,-24,-18,-8,4];
                    GoldCoin(ax[f],ay[f],f==4?2:4);
                    if(f>3) Bunny(32,12);
                    if(f==8) { Star(40,-5,3,Gold); Star(24,-3,2,White); }
                    break;
                case 27:
                    for(int j=0;j<3;j++)
                    {
                        int phase=(j*3+f)%9;
                        for(int s=-1;s<=1;s+=2)
                            Arc(9*s,-4,5+phase*4,7+phase*3,s>0?-65:115,s>0?65:245,phase%2==0?Rose:Lilac);
                    }
                    if(f>=3 && f<=6) NightToken(27,0,-28);
                    break;
                case 28:
                    Bottle(23,11,Mint);
                    for(int j=0;j<6;j++)
                    {
                        int phase=(j+f)%9, a=phase*47+j*60;
                        int dx=R(Cos(a)*(9-phase)*2);
                        Star(23+dx,-23+phase*3,phase>6?1:2,j%2==0?Cyan:Gold);
                    }
                    if(f>=6) Arc(23,11,9,3,0,360,Ice);
                    break;
                case 29:
                    int length=Math.Min(26,4+4*f);
                    for(int j=0;j<length;j++)
                    {
                        Line(20,17-j,26,17-j,j%7==0 ? 0x409767 : 0x7ecc70);
                        Dot(22,17-j,Mint);
                    }
                    if(f>2)
                    {
                        Line(26,8,33,1,Mint); Line(33,1,33,5,0x86d781);
                        if(f>=5) NightToken(29,23,8-length-(f-5)*2);
                        else Star(23,15-length,3,Gold);
                    }
                    break;
                case 30:
                    int wing=2+t;
                    int birdX=R(31*Cos(200+f*40)), birdY=R(27*Sin(200+f*40));
                    for(int j=1;j<=4;j++) Star(R(31*Cos(200+f*40-j*7)),R(27*Sin(200+f*40-j*7)),j==1?2:1,Amber);
                    for(int s=-1;s<=1;s+=2) for(int j=1;j<wing+3;j++)
                    {
                        int root=birdY+(f%2==0 ? -1:1)*(j/2), tip=birdY+(f%2==0 ? -1:1)*j;
                        Line(birdX+s*j,root+2-j%2,birdX+s*j,tip,Red);
                        Line(birdX+s*j,root,birdX+s*j,(root+tip)/2,Amber);
                        Dot(birdX+s*j,root,Gold);
                    }
                    Stamp(birdX-3,birdY-5,"...r","..rrrg","..rgdggo","..rgg","rrgwgrr",".rgwgr","..rgr","..rr","..r");
                    break;
            }
        }
    }
}
