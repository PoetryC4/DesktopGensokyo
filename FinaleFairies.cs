using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {

        void Fairies20(int id,Pose p)
        {
            int t=f-2,h=Float9,a=30*t,x,y;
            switch(id)
            {
                case 61:
                    if(p==Trick)
                    {
                        bool off=t>=7;
                        if(!off)Play20(id,p,0,h);
                        else
                        {
                            using var b=Effects.Paint(id,Sit,4+f%5);
                            for(int j=0;j<44;j++)for(int i=0;i<36;i++)
                            {
                                var rgb=b.GetPixel(i*2,j*2);if(rgb.A==0)continue;
                                int grey=(rgb.R+2*rgb.G+rgb.B)/4;
                                Dot(i-18,j-22,grey*0x010101);
                            }
                        }
                        Phone20(13,off?13:3,off);
                        NBox(20,-23,23,11,Velvet);NBox(43,-20,3,5,Cream);
                        NBox(22,-21,19,7,White);NBox(23,-20,Math.Max(0,14-2*t),5,t>3?Red:Mint);
                        PSpringStroke(Navy,17,14,26,27,39,27,46,16+h);
                        NBox(44,12+h,5,6,Cyan);NBox(45,10+h,3,2,White);
                        if(t>4)Say19(-22,-34,off?"关机…":"借个电！",Pink);
                    }
                    else if(p==Treasure)
                    {
                        Play20(id,p,0,t>6?h:0);
                        NBeam(-3,13,57);NBox(11,-31,6,49,NWood);Phone20(17,-5);
                        int u=34+2*t;
                        Guest20(1,u,3);
                        if(t<8)
                        {
                            for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k+=2)
                                PSpringStroke(White,u+j*6,3+k*13,u+j*10,3+k*13,u+j*10,3+k*9);
                        }
                        else Music20(-12-t,-6-t,Rose);
                    }
                    else if(p==Skill)
                    {
                        if(t<7) {Guest20(33,56-16*t,-24);Music20(-20,-6-t*2,Gold);}
                        Play20(id,p,0,h,t<7);
                        if(t>=7){Phone20(12,h);Say19(8,-34,"独家！",Pink);Stars20(18,0,t-2,5,Gold);}
                    }
                    else
                    {
                        Play20(id,p,-10,h);Phone20(3,h);
                        if(p==Special&&t<5)
                        {
                            Star(6,-4,1+t*2,White);Ghost9(38,-8,a);
                            Arc(37,-7,15,15,a,a+240,Pink);
                        }
                        else
                        {
                            x=Tw(4,9,20,35);y=p==Flourish?Tw(2,10,18,-16):h;
                            News9(x,y,p==Special?61:33);
                            if(p==Flourish)
                            {
                                NBeam(x-18,15,36);NBox(x-16,19,32,9,Navy);
                                NBox(x-12,21,4,4,Gold);Line(x,23,x+12,23,Mint);
                            }
                            Stars20(x,y,21,6,Pink);
                        }
                    }
                    break;
                case 62:
                    if(p==Special)
                    {
                        x=Swing19(2,8,13,26);y=h;
                        if(t<2||t>8) Play20(id,p,x,y);
                        else
                        {
                            using var b=Effects.Paint(id,p,Key20);
                            for(int j=0;j<44;j++)for(int i=0;i<36;i++)
                            {
                                if(b.GetPixel(i*2,j*2).A==0)continue;
                                if(i==0||i==35||j==0||j==43||b.GetPixel(i*2-2,j*2).A==0||
                                    b.GetPixel(i*2+2,j*2).A==0||b.GetPixel(i*2,j*2-2).A==0||b.GetPixel(i*2,j*2+2).A==0)
                                    Dot(x+i-18+R(Sin(20*j+a)),y+j-22,Spectrum[(j/3+t)%7]);
                            }
                        }
                        Stars20(x,y,24,6,Cream);
                    }
                    else if(p==Trick)
                    {
                        Sun19(-44,-29,8);Line(-41,-24,-15,3,Cream);
                        PSpringShape(Mint,-22,7,-15,-4,-9,7);
                        for(int j=0;j<7;j++)Arc(19,4,36-j,33-j,180,180+Math.Min(210,t*32),Spectrum[j]);
                        Play20(id,p,0,-DNPeak(7,13,9));
                        if(t>6)for(int j=0;j<9;j++)Drop19(53-j*9,(t-8)*6+j%3*4,Spectrum[j%7]);
                    }
                    else if(p==Treasure)
                    {
                        Guest20(63,-32,13+h);Guest20(64,32,13-h,true);
                        NBeam(-20,18,40);Play20(id,p,0,-3);
                        if(t>=8)Say19(0,-36,"然后…？",Gold);
                        else {S7Sleep(-36,-2); NPage(20,14,6,7,Navy);Stick20(22,10,5,a,Gold);}
                    }
                    else if(p==Skill)
                    {
                        x=DNTrack(0,(6,6),(10,-47),(13,0));
                        for(int j=0;j<3;j++)Ribbon19(x-4,10*j-9,x+21+t*2,a, Hue20[1+j],Cream);
                        Play20(id,p,x,h);Guest20(63,x+17,h+8);Guest20(64,x+31,-h-6);
                        if(t<7)Say19(0,-33,t<3?"糟了":"撤！",Cream);
                    }
                    else
                    {
                        for(int j=0;j<7;j++)
                        {
                            int b=a+j*360/7;
                            Arc(R(17*Cos(b)),R(17*Sin(b)),19,19,b-130,b+130,Spectrum[j]);
                            Gem(R(38*Cos(b)),R(38*Sin(b)),4,Spectrum[j]);
                        }
                        Play20(id,p,0,h);
                    }
                    break;
                case 63:
                    Play20(id,p,p==Treasure?Swing19(4,10,13,29):0,h);
                    if(p is Special or Trick)
                    {
                        int r=t*4;
                        for(int j=0;j<6;j++)
                        {
                            int d=10+j*7,u=R(Cos(a/3+j*60)*d),v=R(Sin(a/3+j*60)*d);
                            if(d>r)Music20(u,v,Lilac);
                            else S7Bubble(u,v,3);
                        }
                        if(p==Special) {Arc(0,0,r,r,0,359,Ice);Line(-r,r,r,-r,Cream);}
                        else if(t>=7)Say19(0,-34,"好听吗？",Cream);
                    }
                    else if(p==Treasure)
                    {
                        Leaf20(16+R(14*Sin(a)),-38+6*t,NLeaf);
                        if(t>6){Guest20(62,-14,10);Ribbon19(-11,11,23,a,Gold,Pink);}
                    }
                    else if(p==Skill)
                    {
                        DNTable(28,15,18);TeaCup(36,8);NSteam(36,3,8+h,White);
                        if(t<9)
                        {
                            x=Tw(6,10,16,2);y=Tw(6,10,8,-3);
                            int w=16-t;
                            NBox(x-w/2,y-5,w,10,Amber);NBox(x-w/2,y-5,w,3,White);
                            Line(x-w/2,y,x+w/2-1,y,Rose);Disk(x,y-7,2,Red);
                        }
                        else {DNSweat(14,-15);DNBlush(0,h);}
                    }
                    else
                    {
                        Arc(0,-5,33,33,12,168,Gold);Arc(0,-9,33,33,24,156,Cream);
                        for(int j=-1;j<=1;j+=2){Line(j*32,2,j*32,-26+h,Gold);ScStar(j*32,-26+h,5,Cream);}
                        S7Sleep(14,-16+h);
                    }
                    break;
                case 64:
                    if(p is Special or Flourish)
                    {
                        int u=0,v=0;
                        for(int j=0;j<8;j++)
                        {
                            int b=j*45,d=j%2==0?40:32;
                            x=R(d*Cos(b));y=R(d*Sin(b));
                            if(t>=j)
                            {
                                if(p==Flourish&&j>0) Line(u,v,x,y,Ice);
                                ScStar(x,y,3+(t+j)%4,Gold);
                            }
                            else Dot(x,y,White);
                            u=x;v=y;
                        }
                        if(p==Special)ScDial(0,0,37,a);
                        else Star(R(38*Cos(45*t)),R(38*Sin(45*t)),5,White);
                        Play20(id,p,0,h);
                    }
                    else if(p==Trick)
                    {
                        Play20(id,p,0,t>8?5:h);
                        for(int j=0;j<7;j++)
                        {
                            x=DNTrack(46-j*6,(6+j/2,8),(11,j*15-45),(13,12));
                            y=DNTrack(-25,(6+j/2,8),(8+j/2,-j),(12,21),(13,12));
                            Gem(x,y,4,Spectrum[j]);
                        }
                        if(t>6)DNSweat(14,-10);
                    }
                    else if(p==Treasure)
                    {
                        Play20(id,p);NPage(33,-7,13,16,Gold);
                        for(int j=0;j<Math.Min(4,t+1);j++)
                        {
                            int v=-16+j*6;Line(29,v,41,v,Navy);Star(24,v,(j+t)%3,Red);
                        }
                        if(t>6){Guest20(62,62-t*3,18);S7Surprise(-12,-23,Gold);}
                    }
                    else
                    {
                        x=DNTrack(16,(6,12),(9,-39),(13,-55));
                        Gem(x,19-DNPeak(6,11,12),6,Gold);
                        Spin20(id,p,0,0,h*4);NightHeart(22,-9-h,4,Pink);
                    }
                    break;
                case 65:
                    Play20(id,p,-14,h);
                    if(p==Trick)
                    {
                        int k=R(7*Sin(a*2));
                        PSpringStroke(NWood,-10,-8,14+k,16);
                        PSpringShape(Gold,14+k,13,14+k,21,26+k,21);
                        for(int j=0;j<7;j++)
                            Leaf20(24+R((t>5?24:7)*Cos(j*49+a)),20-DNPeak(6,13,8+3*j),Spectrum[j]);
                    }
                    else
                    {
                        if(p==Special)
                        {
                            PSpringShape(NPine,31,21,50,-26,69,21);PSpringShape(Ice,44,-11,50,-26,56,-11);
                        }
                        if(p==Treasure) {Guest20(63,45,10,true);Music20(46,-7-h,Gold);}
                        if(p==Skill)Stick20(-31,-DNPeak(6,13,29),11,a,Gold);
                        if(p==Flourish)
                        {
                            NBeam(27,-23,34);Line(44,-22,44,-14,NWood);
                            NOval(44,-3,11,14,NPine);NBeam(31,7,26);Line(34,-2,54,-2,Gold);
                            Disk(44,-4,4,NCopper);
                        }
                        for(int j=0;j<3;j++)
                        {
                            int u=t*8-j*8;
                            if(u>=0&&u<88)Arc(u>44?88-u:u,-5,5,5+j*4,u>44?110:-70,u>44?250:70,Mint);
                        }
                        if(t<5||t>7)Say19(-5,-34,t<5?"喂——":p==Skill?"哇！":"喂…",Ice);
                    }
                    break;
            }
        }
    }
}
