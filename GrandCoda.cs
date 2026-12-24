static partial class StageArt
{
    sealed partial class Ink
    {
        void LotusEncore(int id,int t,int hand,int h)
        {
            int x=18+3*t,y=5-Lift9(0,8,22);
            switch(id)
            {
                case 44:
                {
                    int v=-15+Float9;
                    Disk(33,v,11,Red);Disk(33,v,9,Gold);Disk(33,v,8,Velvet);
                    for(int j=0;j<3;j++)
                    {
                        int a=120*j-f*22;
                        Disk(33+R(5*Cos(a)),v+R(5*Sin(a)),2,Gold);
                    }
                    Bolt19(hand,h,24,v);break;
                }
                case 45:
                    if(f<4)Peach19(x,y,5);
                    else
                    {
                        int v=14-(f-4)*7;
                        Disk(31,15,4,NCopper);Line(31,15,31,v,NLeaf);
                        NOval(25,v,6,3,NLeaf);NOval(37,v-4,6,3,NLime);
                        if(f>=7)Daisy(31,v-8,4);
                    }
                    break;
                case 46:
                    Tub19(31,6,14);Tub19(31,1-Lift9(0,8,20),8);Tub19(31,-6-Lift9(1,8,22),4);
                    NSparks(31,1,16,4,Gold);break;
                case 47:
                    for(int i=-8;i<=8;i++)
                    {
                        int v=-13+t*4-i*i/4;
                        Disk(27+3*i,v,1,Ice);
                        if(i%2==0)Drop19(27+3*i,v+4,i==0?Pink:Cyan);
                    }
                    Star(3+6*f,4,3,Cream);break;
                case 48:
                    NOval(26,h,9,6,NLeaf);NOval(26,h-1,8,5,Gold);
                    for(int j=0;j<6;j++)
                    {
                        int a=60*j-f*16;
                        Line(26,h-1,26+R(7*Cos(a)),h-1+R(4*Sin(a)),Cream);
                    }
                    if(f>=3)for(int s=-1;s<=1;s+=2)Drop19(16*s,-6+3*(f-3),Cyan);
                    break;
                case 49:
                    if(f<4){Disk(x,y,8,Navy);Disk(x,y-2,6,Iris);Line(hand,h,x,y,Cream);}
                    else for(int i=0;i<7;i++)
                    {
                        int a=i*51+f*17,r=(f-3)*4;
                        Disk(30+R(r*Cos(a)),-7+R(r*Sin(a)),2+i%2,Iris);Star(30,-7,7-f,Gold);
                    }
                    break;
                case 50:
                    Arc(29+Tw(3,6,0,11),-10,7,9,180,360,Gold);
                    NBox(20,-10,19,14,Ruby);NBox(21,-10,17,12,Rose);Disk(29,-6,2,Wine);Line(29,-6,29,-1,Wine);
                    if(f>=4)NightHeart(31,-15-2*f,5,Pink);
                    else Mind19(-21,4,1+f);
                    break;
                case 51:
                {
                    NBox(21,6,26,23,Silk);
                    int v=f<5?y:Tw(5,7,-14,15);
                    Disk(34,v,5,Red);for(int j=-1;j<=1;j++)Disk(34+j*5,v-7+Math.Abs(j),2,Red);
                    if(f>=6)NSparks(34,15,9+f,7,Gold);
                    break;
                }
                case 52:
                    Sun19(28,-18,3+t);
                    NOval(29,3,10,8,f>=6?NCoal:White);Disk(29,3,4,f>=6?NCopper:Gold);
                    if(f>=5)NSteam(37,1,11+f,Velvet);
                    else Line(hand,h,21,3,Amber);
                    break;
                case 53:
                    Rose19(16+3*f,y,5);
                    for(int s=-1;s<=1;s+=2)Line(16+3*f,y+9,16+3*f+s*5,y+13+s*Float9,NPine);
                    break;
                case 54:
                {
                    int w=R(12*Cos(f*37));
                    Mouse19(29,16,f%3-1);Line(22,16,22,-15,Silk);Line(22-w,-10,22+w,-10,Gold);
                    Gem(22+w,-10,4,Rose);Line(22-w,-10,22-w,-22,Red);
                    for(int j=0;j<3;j++)Line(-43+5*j,-14+j*6,-21+(f*3+j)%9,-14+j*6,Ice);
                    break;
                }
                case 55:
                    Umbrella19(28,-19,15+t,6,f*48);Sun19(32,7,3+t);
                    Rain19(-31,-29,16,9,45);break;
                case 56:
                    Unzan19(28,-15,8);
                    if(f<4)Fist19(26+f*2,11+Float9,false);
                    else
                    {
                        Disk(29,13,9,Rose);Disk(29,12,8,Pink);
                        for(int s=-1;s<=1;s+=2)for(int j=0;j<14;j++)
                            Disk(29+s*(4+j/3),10-j,3,Pink);
                        Star(46,11-f,3,Gold);
                    }
                    break;
                case 57:
                {
                    int u=42-3*f;
                    Ripple19(26,19,22);NBeam(1,13,12);
                    for(int i=-10;i<=10;i++)
                    {
                        int edge=Math.Abs(i)/2;
                        Line(u+i,8-edge,u+i,13-edge,i<0?Ice:White);
                        if(i<0)Line(u+i,8-edge,u+i,7+i,Ice);
                    }
                    Line(u,8,u,-5,Cyan);NBox(u,-5,6,3,Rose);break;
                }
                case 58:
                    Pagoda19(29,h+5);Arc(29,h-11,6+2*t,6+2*t,0,360,Gold);
                    Star(29,h-11,3+t,Cream);NSparks(29,h-11,6+2*t,8,Gold);break;
                case 59:
                    Bloom19(hand+14,h+1,5+3*t);S7Butterfly(40,-6-2*f,Pink,f);break;
                case 60:
                    NOval(x,y,9,11,Purple);
                    if(f>=4)
                    {
                        NBox(x-9,y-6,19,9,NCoal);ScWord(x,y-(f-4)*4,true,Gold,2);
                        for(int j=0;j<4;j++)Gem(x-13+j*9,y+7-(j+f)%5,3,Spectrum[j]);
                    }
                    else NSparks(x,y,14,5,Lilac);
                    break;
            }
        }
    }
}
