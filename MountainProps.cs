using static Pose;

static partial class StageArt
{
    sealed partial class Ink
    {
        // Logical coordinates here are 2 px. Props are drawn from the same
        // routes as the actors, so turning an entire scene keeps handoffs intact.
        void MWRest(int slot,int x,int y,int side,int start)
        {
            int t=Math.Max(f-start,0);
            int cel=t<8?t/2:t<12?4:t<16?5:t<21?7:t<24?6:t%11<4?4:5;
            Act(slot,x,y,Sit,side,cel);
        }
        void MWLeaves(int n,int offset,bool red)
        {
            for(int j=0;j<n;j++)
            {
                int phase=f+offset+j*13;
                int x=(j*39+phase*3)%220-110;
                int y=(j*7+phase*2)%100-60+R(4*Sin(phase*22));
                if(red) MWLeaf(x,y,j%2==0?Red:Amber);
                else Blossom(x,y);
            }
        }
        void MWLeaf(int x,int y,int c)
        {
            for(int j=-2;j<=2;j++)
            {
                int u=x+j*2,v=y-5+j*j*2;
                for(int i=-1;i<=1;i++)Line(x+i,y,u,v,i==1?Ruby:c);
                Dot(u,v,Gold);
            }
            Line(x,y+3,x+1,y-1,Gold);
        }
        void MWFlower(int x,int bottom,int h,int color)
        {
            int root=x+R(3*Sin(f*9+x*13));
            if(h<2)return;
            for(int i=0;i<2;i++)Line(x+i,bottom,root+i,bottom-h,i==0?0x297769:Mint);
            ScLeaf(x+3,bottom-5,0xabdb5a);
            if(h>=10)ScLeaf(root-3,bottom-h/2,0x7bd593);
            S7Bloom(root,bottom-h,Math.Min(4,h/4+1),color);
            if(color==Gold){Disk(root,bottom-h,3,Wine);Dot(root-1,bottom-h-1,Amber);}
        }
        void MWLily(int x,int y,int h)
        {
            if(h<2)return;
            int d=R(2*Sin(f*12+x)),top=y-h;
            Line(x,y,x+d-2,top+3,Mint);Arc(x+d+2,top+3,4,4,175,350,0x81e693);
            ScLeaf(x-4,y-3,0x57c790);
            for(int i=0;i<3;i++)
            {
                if(5*i>h)break;
                int u=x+d+4-i,v=top+4+5*i;
                Line(x+d-2,v-1,u,v-2,Mint);
                Stamp(u-2,v-2,"..g..",".wwi.","iwwwi","w.w.w");
            }
        }
        // The same silk and lining as the shoulder sprite, scaled to the
        // open parasol's radius. Duets place its crown, solos place the brim.
        void MWSunshade(int x,int y,int r) =>
            YuukaShade(x,y+R(.54*r),r,y+29);

        void YuukaShade(int x,int y,int r,int? grip=null)
        {
            const int edge=0x543969, inside=0x8b68a6, lavender=0xb290cb, trim=0xd9bff1;
            int rise=R(.54*r),top=y-rise, cap=x+r/6, bottom=grip??y+29;
            int Rim(int i)=>y+R(i*.12)+R(1.3*Math.Abs(Sin(360d*i/r)));
            for(int i=-r;i<=r;i++)
            {
                double t=(double)i/r;
                int lower=Rim(i)+R(.19*r*Math.Sqrt(1-t*t));
                Line(x+i,Rim(i),x+i,lower,i<0?inside:lavender);
                Dot(x+i,lower,edge);
            }
            Line(x,y,x,bottom,edge);Line(x+1,y,x+1,bottom,trim);
            Arc(x-3,bottom,3,3,0,180,edge);Arc(x-3,bottom,3,2,0,180,trim);
            for(int i=-r;i<=r;i++)
            {
                double t=(double)(x+i-cap)/(r-Math.Sign(x+i-cap)*(cap-x));
                int rim=Rim(i), crown=top+R((rise+i*.12)*(1-Math.Sqrt(1-t*t)));
                Line(x+i,crown,x+i,rim,i<-r*.7?trim:i<0?0xf3e4ff:White);
                Dot(x+i,crown,edge);
                Dot(x+i,rim-1,trim);Dot(x+i,rim,edge);
            }
            for(int j=-1;j<=1;j++)
            {
                int u=j*r/2, h=Rim(u)-top;
                for(int k=1;k<h;k++)
                {
                    double a=(double)k/h;
                    Dot(cap+R((x+u-cap)*(2*a-a*a)),top+k,trim);
                }
            }
            Line(cap,top,cap+1,top-3,edge);Dot(cap,top-1,White);
        }
        void MWPressKit(int x,int y,int flash)
        {
            Stamp(x-9,y-5,"...ddddd.....ddd..","...daaad.....drd..","dddddddddddddddddd","dwaaaaaaaaawwwwabd",
                "dbbbbbbbbbbbbbbbbd","dbbbbbbdddbbbggbbd","dbbbbbdddddbbbbbbd","dbbbbbdddddbbbbbbd","dbbbbbbbbbbbbbbbbd","dddddddddddddddddd");
            Disk(x,y+1,5,Velvet);Disk(x,y+1,4,0x8591af);Disk(x,y+1,3,Navy);Disk(x-1,y,1,Cyan);Dot(x+1,y+3,Ice);
            if(flash is >=0 and <6)
            {
                int r=15-2*flash;Star(x+5,y-5,r,White);
                for(int a=0;a<360;a+=45)Line(x+5+R(5*Cos(a)),y-5+R(5*Sin(a)),x+5+R(r*Cos(a)),y-5+R(r*Sin(a)),Cream);
            }
        }
        void MWNews(int x,int y,bool crow)
        {
            NPage(x,y,21,14,Navy);NBox(x-19,y-12,39,4,Ruby);
            for(int j=0;j<8;j++)Line(x-17+5*j,y-11,x-15+5*j,y-11,White);
            NBox(x-19,y-7,22,19,0x6e7cbd);
            Disk(x-8,y+3,7,Velvet);NOval(x-8,y+4,5,5,Silk);
            for(int s=-1;s<=1;s+=2)
            {
                NBox(x-9+s*3,y+2,2,3,Velvet);
                if(!crow)Stamp(x-11+s*5,y-5,"rrrrr","rwrwr","rrrrr");
                else Line(x-8+s*5,y-2,x-8+s*8,y+8,Velvet);
            }
            if(crow)NBox(x-11,y-5,7,3,Red);
            else NBox(x-10,y-4,4,3,Gold);
            Dot(x-8,y+6,Ruby);ScWord(x+12,y+3,false,Red,2);
        }
        void MWFliers(int n,int beat)
        {
            for(int i=0;i<n;i++)
            {
                int t=f-beat-2*i;
                if(t is <0 or >45)continue;
                int x=R(2*t*Cos(i*71+13))+R(6*Sin(t*18));
                int y=6+R(t*(t-38)/6.5);
                NPage(x,y,2+Math.Abs(R(3*Sin(t*12+i*6))),7,i%2==0?Red:Blue);
                Line(x-2,y-5,x+2,y-5,Ruby);
            }
        }
        void MWCameraFrame(int x,int y,int r,int h,int age)
        {
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
            {
                int a=x+i*r,b=y+j*h;
                Line(a,b,a-10*i,b,Ice);Line(a,b,a,b-8*j,Ice);
                if(age is >=0 and <8) Star(a,b,6-age/2,Gold);
            }
            if(age>=0 && age<8)Arc(x,y,r+age,h+age,0,360,White);
        }
        void MWTuber(int x,int y,int size,bool split=false)
        {
            int r=size;
            for(int i=-r;i<=r;i++)
            {
                int h=1+R(.56*Math.Sqrt(r*r-i*i)),v=y-i/3;
                Line(x+i,v-h,x+i,v+h,Wine);
                Line(x+i,v-h+1,x+i,v+h-1,i< -r/2?Ruby:0xcb496c);
                if(h>2)Dot(x+i,v-h+1,Pink);
                if(i%4==0)Dot(x+i,v+1,Ruby);
            }
            if(split){NOval(x+1,y-1,r-2,Math.Max(2,r/3),Amber);Line(x-r+3,y,x+r-2,y-3,Gold);Dot(x,y-1,Cream);}
        }
        void MWCrate(int x,int y,int stock)
        {
            for(int i=0;i<stock;i++)MWTuber(x+(i%3-1)*7,y-i/3*6-2,5);
            for(int j=0;j<11;j++)
            {
                int w=13-j/3;
                Line(x-w,y+j,x+w,y+j,j%3==0?NWood:NCopper);
                for(int k=-w+1;k<w;k+=4)Dot(x+k,y+j,Gold);
            }
            Line(x-13,y,x+13,y,Cream);
        }
        void MWCucumber(int x,int y,int n=7)
        {
            for(int k=-7;k<=n;k++)
            {
                int v=y-k/2;
                Line(x+k,v-2,x+k,v+2,0x175a57);Line(x+k,v-1,x+k,v+1,0x6ed25c);
                if(k%3==0)Dot(x+k,v-1,Cream);
            }
            Disk(x+n,y-n/2,2,0xbefe96);Dot(x+n,y-n/2,Mint);
        }
        void MWPropeller(int x,int y,int r)
        {
            for(int i=0;i<3;i++)
            {
                int a=120*i+f*31,u=x+R(r*Cos(a)),v=y+R(r*Sin(a));
                for(int j=-1;j<=1;j++)Line(x,y+j,u,v+j,Cyan);
                Disk(u,v,2,Ice);
            }
            Disk(x,y,3,Navy); Disk(x,y,2,Gold);
        }
        void MWTotem(int x,int y,int h)
        {
            if(h<=2)return;
            NBox(x-6,y-h,13,h,NWood);NBox(x-5,y-h,10,h-1,NCopper);
            for(int i=0;i<3;i++)Line(x-4+i*3,y-h,x-4+i*3,y-2,i==0?Gold:Amber);
            NOval(x,y-h,6,2,0xedc380);Dot(x+1,y-h,NWood);
            Stamp(x-7,y-h+5,"ggggggggggggggg","wwwwwwwwwwwwwww",".ww...ww...ww..","ww.....ww...ww.","iw....wi...wi..");
        }
        void MWFaith(int x,int y,int h,int c)
        {
            NBox(x-6,y-49,13,50,Velvet);
            NBox(x-4,y-h,9,h,c);
            for(int k=0;k<h;k+=4)Line(x-4,y-k,x+4,y-k,Cream);
            Star(x,y-2-h,3,Gold);
        }
        void MWBallot(int x,int y,int c)
        {
            NBox(x-13,y-11,27,14,NWood);NBox(x-12,y-10,25,11,NCopper);
            NBox(x-14,y-13,29,3,c);
            for(int j=-3;j<=3;j++)Line(x-1+j*4,y-13,x+1+j*4,y-11,Gold);
            Stamp(x-4,y-9,"...rrr...","..rwwwr..",".rrgrgrr.","rwwgggwwr",".rrgrgrr.","..rwwwr..","...rrr...");
        }
        void MWSeal(int x,int y,bool dark)
        {
            int c=dark?Plum:White;
            Disk(x,y-7,3,c);
            Line(x-7,y-3,x+7,y-3,c);Line(x-6,y-2,x+6,y-2,c);
            for(int j=-1;j<=1;j+=2)for(int k=-2;k<=2;k++)Line(x+k,y-3,x+4*j+k,y+5,c);
            Stamp(x-1,y-3,".r.","rrr",".r.");
        }
        void MWGavel(int x,int y,int angle)
        {
            for(int j=-2;j<=2;j++)
            {
                int u=R(j*Sin(angle)),v=R(-j*Cos(angle));
                Line(x+u,y+v,x+u+R(20*Cos(angle)),y+v+R(20*Sin(angle)),Math.Abs(j)==2?NWood:j==0?Gold:Cream);
            }
            Disk(x,y,2,Ruby);
        }
    }
}
