using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        // The set follows the same two-pixel grid as the actors. Draw hard
        // surfaces in bands, with the top edge also serving as a landing mark.
        void LTStone(int x,int y)
        {
            Stamp(x-15,y-3,"...bbbbbbbbbbbbbbbbbbbbbbbbb...",
                "..baaiiiiiiaaaiaaaaaavvvvbbbbb.",".baaaaaaaavvvavaavvvvvvvvbbbbbd",
                "bvvvvvvvvvvbbbbbbbbbbbbbbbbbbbd","dbbbwwbbbbbbbwwbbbbbbwwbbbbbbbd",
                ".dgggwwgggggggwwggggggwwgggggd.","..dbwwwbbbbbbwwwbbbbbwwwbbbbd..",
                "....dbwwbbbbbbwwbbbbbbwwbbbd...",".....dbbbbbbvvvvbbbbbbbbbd.....",
                ".......dddddddddddddddd........");
        }
        void LTFruit(int x,int y)
        {
            Stamp(x-6,y-5,".vvv...vvv...","..vvv.vvv....","...svvsvs....",
                "..RRRssRRRR..",".RwwRRRRRRRr.",".RwwRRRRRRrr.",".RRRRRRRRrrr.",
                "..RRRRRRrrr..","...rrrrrrr...",".....rrr.....");
            Line(x,y-4,x-5,y-6,Mint);Line(x,y-4,x+4,y-6,0x43a781);
        }
        void LTArc(int a,int b,int x,int y,int c)
        {
            int u=a,v=b;
            for(int j=1;j<=10;j++)
            {
                int p=a+j*(x-a)/10,q=b+j*(y-b)/10;
                if(j<10){ p+=R(4*Sin(f*37+j*113)); q+=R(4*Cos(f*23+j*143)); }
                Line(u,v,p,q,c);Line(u+1,v,p+1,q,White);
                if(j%3==1)Line(p,q,p+R(8*Sin(f*42+j)),q+5,c);
                u=p;v=q;
            }
            Star(x,y,3+f%3,c);
        }
        void LTRibbon(int x,int y,int end,int height,int c)
        {
            int d=Math.Sign(end-x);
            for(int k=0;k<Math.Abs(end-x);k++)
            {
                int u=x+d*k,v=y+R(height*Sin(k*5-f*21)*Math.Min(1,k/18.0));
                Line(u,v,u,v+6,c);Dot(u,v,Rose);Dot(u,v+1,White);Dot(u,v+5,Gold);
            }
        }
        void LTWeb(int x,int y,int r,int cut)
        {
            for(int j=0;j<8;j++)
            {
                int a=j*45;
                Line(x,y,x+R(r*Cos(a)),y+R(r*Sin(a)),Ice);
                if(j==cut) continue;
                for(int d=5;d<=r;d+=5)
                    Line(x+R(d*Cos(a)),y+R(d*Sin(a)),x+R(d*Cos(a+45)),y+R(d*Sin(a+45)),d%2==0?Lilac:Cyan);
                Gem(x+R(r*Cos(a)),y+R(r*Sin(a)),2,Gold);
            }
        }
        void LTBridge(int x,int y,int w,int sag)
        {
            for(int i=0;i<w;i++)
            {
                int v=y+R(sag*Sin(i*180.0/w));
                Line(x+i,v,x+i,v+4,i%7==0?Velvet:NWood);
                Dot(x+i,v+1,Gold); Dot(x+i,v-9,White); Dot(x+i,v-10,Ice);
                if(i%14==0){Line(x+i,v-12,x+i,v,NWood);Disk(x+i,v-12,1,Amber);}
            }
        }
        void LTFizz(int x,int y,int n,bool heart=false)
        {
            for(int j=0;j<n;j++)
            {
                int k=(f+7*j)%30,u=x+(j%2==0?1:-1)*(j*4+k/3),v=y-k*2;
                if(heart)NightHeart(u,v,2+k/7,Rose);
                else {Arc(u,v,2+k/7,2+k/7,0,360,0x54c57a);Dot(u-1,v-1,Mint);}
            }
        }
        void LTJar(int x,int y)
        {
            Stamp(x-8,y-10,"......ggggg......",".....grrrrgg.....",".....dvvvavd.....",
                "....dwwwiiiiid...","...dvwwiiiiiaad..","..dvwwiiiiiiiaad.",".dvwwiiiiiiiiaaad",
                ".drrgggggggggrrrd",".drrrgggggggrrrrd",".dviargrrrgraaaad",".dviaagrrrgaaaavd",
                ".dviiaaggggaaaavd","..diiiiaaaaaaavd.","...diiiaaaaaavd..","....dddddddddd...");
        }
        void LTHand(int x,int y,int d,int to,int h,int c)
        {
            int dx=x+d*8;
            int length=Math.Max(Math.Abs(to-dx),Math.Abs(h-y));
            if(length>14)
            {
                // A distant pat travels on a loose strand of magic.
                int px=dx,py=y;
                for(int j=1;j<=length;j++){
                    int u=dx+(to-dx)*j/length,v=y+(h-y)*j/length+R((5+2*Sin(f*24))*Sin(j*180.0/length));
                    Line(px,py,u,v,c);Line(px,py+1,u,v+1,Lilac);
                    if((j+f)%10==0)Star(u,v,2,Gold);
                    px=u;py=v;
                }
                dx=to-d*7;y=h+2;
            }
            for(int j=-3;j<=3;j++)Line(dx,y+j,to-d*2,h+j,Math.Abs(j)==3?Velvet:c);
            Line(to-d*4,h-2,to-d*4,h+2,Gold);
            Disk(to,h,3,NWood);Disk(to,h,2,0xffd5b9);Disk(to-d,h-2,1,Cream);
        }
        void LTEye(int x,int y,int r,bool closed=false)
        {
            NOval(x,y,r,r*3/4,Velvet);NOval(x,y,r-1,r*3/4-1,Ruby);
            if(closed)Arc(x,y-1,r-2,3,0,180,Plum);
            else{
                NOval(x,y,r-2,r/2,White);Disk(x,y,r/2,Red);Disk(x,y,r/3,Navy);
                Disk(x-1,y-1,1,White);
            }
        }
        void LTChair(int x,int y)
        {
            for(int d=-1;d<=1;d+=2)
            {
                NBox(x+18*d-2,y-29,5,51,Velvet);Line(x+18*d,y-29,x+18*d,y+21,NCopper);
                Gem(x+18*d,y-29,4,Gold);NBeam(x+18*d-4,y+6,9);
                Line(x+d*12,y+18,x+d*14,y+23,Gold);
            }
            NBeam(x-18,y-28,37); LTEye(x,y-29,7);
            NBeam(x-18,y+17,37);
        }
        void LTWagon(int x,int y,bool full)
        {
            if(full)for(int i=-1;i<=1;i++)S7Soul(x+10*i,y-10+R(4*Sin(23*f+i*90)),f*20);
            Line(x-13,y,x-27,y-11,NWood);Line(x-13,y+1,x-27,y-10,Gold);
            for(int i=0;i<10;i++){
                int w=19-i/2;
                Line(x-w,y+i,x+w,y+i,i%3==0?Velvet:0x805266);
            }
            Line(x-19,y,x+19,y,Gold);
            for(int d=-1;d<=1;d+=2){
                int u=x+d*11;
                Disk(u,y+10,5,Velvet);Disk(u,y+10,4,NCopper); Disk(u,y+10,3,Navy);
                Line(u,y+10,u+R(4*Sin(45*f)),y+10+R(4*Cos(45*f)),Cream); Dot(u,y+10,Gold);
            }
            Stamp(x-3,y,".wwwww.","wwwwwww","wddwddw","wddwddw",".wwdww.","..w.w..");
        }
        void LTOrb(int x,int y,int r)
        {
            if(r<2)return;
            for(int j=0;j<12;j++)
            {
                int a=f*8+30*j,h=r+3+(f+j)%5;
                Line(x+R(r*Cos(a)),y+R(r*Sin(a)),x+R(h*Cos(a)),y+R(h*Sin(a)),j%2==0?Red:Gold);
            }
            Disk(x,y,r,Ruby);Disk(x,y,r-1,Amber);Disk(x,y,r*3/4,Gold);Disk(x-1,y-1,r/2,Cream);
            Arc(x,y,r+3,r/2,f*11,f*11+130,White);Arc(x,y,r+3,r/2,f*11+180,f*11+310,Rose);
        }
        void LTSmoke(int x,int y,int n,int born)
        {
            for(int j=0;j<n;j++)
            {
                int k=(f-born+40-j*3)%20;
                if(f-born<j*3)continue;
                int u=x+R(k*Sin(j*119+f*4)),v=y-2*k;
                NCloud(u,v,2+k/4,0x5a4d71,0x3c3559);
                if(k%3==0)Star(u,v-3,2,Amber);
            }
        }
        void LTMouse(int x,int y,int d)
        {
            Arc(x-d*7,y,5,4,d==1?0:90,d==1?210:180,Rose);
            NOval(x,y,6,4,Velvet);NOval(x,y,5,3,0x9993ba);
            Disk(x+3*d,y-4,3,Velvet); Disk(x+3*d,y-4,2,Pink);
            Dot(x+4*d,y-1,Navy); Dot(x+6*d,y,Rose);
            Dot(x-d*(f%2+1),y+4,White);Dot(x+3*d,y+4,White);
        }
        void LTRods(int x,int y,int a)
        {
            for(int d=-1;d<=1;d+=2)
            {
                int u=x+d*5+R(24*Cos(a*d)),v=y+R(24*Sin(a*d));
                Line(x+d*5,y+4,x+d*5,y-3,Navy);
                Line(x+d*5,y,u,v,Velvet);Line(x+d*5,y-1,u,v-1,White);
                Disk(u,v,2,Gold);
            }
        }
        void LTTower(int x,int y,bool glow=true)
        {
            if(glow)NSparks(x,y,15,7,Gold);
            Gem(x,y-11,3,Gold);
            for(int j=-1;j<=1;j++)
            {
                int v=y+j*6,w=8+j;
                NBox(x-4,v,9,5,NCopper);NBox(x-2,v,5,4,Gold);
                PSpringShape(Amber,x-w,v,x,v-5,x+w,v);
                Line(x-w,v,x+w,v,Gold); Dot(x-w,v-1,Cream);Dot(x+w,v-1,Cream);
                Dot(x-1,v+2,Cream);Dot(x+1,v+2,Ruby);
            }
            NBeam(x-8,y+10,17); Star(x,y-11,3+f%3,Cream);
        }
        void LTGrandpa(int x,int y,bool yawn)
        {
            for(int j=0;j<7;j++) {
                int a=j*50;
                NCloud(x+R(15*Cos(a)),y+R(10*Sin(a)),7,0xf3a1cd,0xac578e);
            }
            NOval(x,y,16,13,0xce6fa6);
            for(int d=-1;d<=1;d+=2)
            {
                Line(x+d*2,y-2,x+d*10,y-6,White); Line(x+d*2,y-3,x+d*10,y-7,Cream);
                Line(x+d*4,y,x+d*9,y,Velvet); if(!yawn)Dot(x+d*6,y+1,Velvet);
                NCloud(x+d*6,y+7,4,0xffdef0,0xc36b9c);
            }
            NOval(x,y+10,3,yawn?5:1,Velvet); Disk(x,y+3,2,Rose);
        }
        void LTHull(int x,int y,int w)
        {
            for(int i=0;i<12;i++)
            {
                int h=w-i*i/11;
                Line(x-h,y+i,x+h,y+i,i%4==3?Velvet:i==0?Gold:0x9e5c48);
            }
            for(int k=-w+10;k<w-5;k+=11)GoldCoin(x+k,y+5,2);
            for(int d=-1;d<=1;d+=2) {
                Line(x+d*w,y,x+d*(w+3),y-4,NWood);Disk(x+d*(w+3),y-5,2,Gold);
            }
        }
        void LTWaves(int y)
        {
            for(int j=0;j<3;j++)for(int x=-114;x<=114;x++)
            {
                int v=y+5*j+R(2*Sin(x*10+f*16+j*110));
                if((x+150+f+j*13)%29<25){
                    Dot(x,v,j==0?White:Ice);Dot(x,v+1,j==0?Cyan:Blue);
                }
            }
        }
        void LTAnchor(int x,int y)
        {
            Arc(x,y-9,3,3,0,360,Navy);
            for(int i=0;i<3;i++) {
                int c=i==1?Ice:Navy;
                Arc(x,y-2,10+i,9+i,8,172,c); Line(x-1+i,y-6,x-1+i,y+8,c);
                Line(x-6,y-4+i,x+6,y-4+i,c);
            }
            for(int d=-1;d<=1;d+=2)PSpringShape(Navy,x+d*13,y+3,x+d*10,y-4,x+d*7,y+2);
        }
        void LTUfo(int x,int y)
        {
            int c=Spectrum[(f/3)%7];
            Disk(x,y-3,7,Navy); Disk(x,y-3,6,Cyan);Disk(x-2,y-6,2,White);
            NOval(x,y,15,5,Velvet);NOval(x,y-1,14,4,c);
            for(int i=-2;i<=2;i++)Disk(x+5*i,y,(f+i)%3==1?2:1,White);
        }
        void LTMonster(int x,int y,int size)
        {
            if(size<3)return;
            for(int d=-1;d<=1;d+=2)
            {
                for(int j=0;j<3;j++)
                {
                    int u=x+d*size/2,v=y+j*6;
                    for(int k=0;k<size;k++)
                    {
                        Disk(u+k*d,v+R(6*Sin(k*8+f*16+j*75))-k/4,Math.Max(1,(size-k)/7),d>0?Blue:Ruby);
                    }
                }
                PSpringShape(Velvet,x+d*size/3,y,x+d*size,y,x+d*size,y-size);
            }
            NOval(x,y,size,size*3/4,Velvet);
            if(size<12)return;
            for(int d=-1;d<=1;d+=2)
            {
                NOval(x+d*size/2,y-size/4,size/5,4,Red);Disk(x+d*size/2,y-size/4,2,Gold);
            }
            int r=size*3/4;
            NOval(x,y+size/4,r,size/4,Ruby);
            for(int k=-r+4;k<r;k+=7) {
                PSpringShape(Cream,x+k-3,y+3,x+k+3,y+3,x+k,y+9);
                Dot(x+k,y+size/3,White);
            }
        }
        void LTParasol(int x,int y,int tongue)
        {
            Line(x,y,x,y+29,NWood);Line(x+1,y,x+1,y+29,Gold);
            Arc(x-4,y+29,5,4,0,180,NWood);
            PSpringShape(Velvet,x-27,y+4,x-14,y-9,x,y-14,x+15,y-9,x+27,y+4);
            for(int j=-2;j<=2;j++)
            {
                PSpringShape(j%2==0?Purple:0x9359b7,x,y-13,x+10*j-5,y+3,x+10*j+5,y+3);
                Arc(x+10*j,y+3,5,3,0,180,Lilac);
            }
            Disk(x,y-15,2,Gold);
            for(int k=0;k<tongue;k++)
            {
                int u=x+R(7*Sin(k*10)*Cos(22*f));
                Line(u-3,y+4+k,u+3,y+4+k,Ruby);Line(u-2,y+4+k,u+2,y+4+k,Rose);Dot(u-1,y+4+k,Pink);
            }
            LTEye(x,y-4,7);
        }
        void LTShower(int x,int y,int w,int h,int c)
        {
            for(int j=0;j<w/3;j++) {
                int u=x-w/2+(j*37+11)%w,v=y+(f*6+j*13)%h;
                Line(u,v,u-1,v+3,c); Dot(u,v,White);
            }
        }
    }
}
