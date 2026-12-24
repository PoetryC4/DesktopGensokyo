internal static class FaunaArt
{
    public static Bitmap Paint(string key,int phase,int frame)
    {
        if((uint)phase>=4 || (uint)frame>=8)throw new ArgumentOutOfRangeException();
        return new Tile(phase,frame).Draw(key);
    }

    sealed class Tile(int phase,int f)
    {
        readonly int[,] ink=new int[48,40];
        const int K=0x30213e,V=0x62506e,M=0xa997b2,L=0xddcfe2,W=0xfffaf2,
            C=0xffedbe,Y=0xffcb4d,A=0xf0913a,O=0xd36b37,B=0x88414a,
            R=0xe6474d,P=0xff9186,Q=0xffd4bd,H=0xd43970,
            D=0x175362,J=0x299477,G=0x72cb54,F=0xd5f475,
            Teal=0x54d7cb,I=0xc6fbf9,S=0x69cafa,U=0x4675bc,N=0x3f396b;
        static readonly int[] Bob=[0,1,1,1,0,-1,-1,0];
        int Wave(int n=0)=>Bob[(f+n)&7];
        bool Moving=>phase is 0 or 3;
        bool Meet=>phase==2;
        public Bitmap Draw(string key)
        {
            switch(key)
            {
                case "cat":case "fox":case "rabbit":case "squirrel":case "tanuki":case "mouse": Beast(key); break;
                case "crow":case "owl":case "sparrow": Bird(key); break;
                case "butterfly": Butterfly(); break;
                case "firefly": Firefly(); break;
                case "dragonfly": Dragonfly(); break;
                case "frog": Frog(); break;
                case "koi": Koi(); break;
                case "snail": Snail(); break;
                case "sunflower":case "mushroom":case "dandelion": Garden(key);break;
                default:throw new ArgumentOutOfRangeException(nameof(key));
            }
            // Small trailing marks distinguish the walk home from the arrival.
            if(phase==3)
            {
                int d=f%4;
                switch(key)
                {
                    case "cat":case "fox":case "rabbit":case "squirrel":case "tanuki":case "mouse":
                        Box(10-d,33-d,3-d,1,key=="rabbit"?W:C);
                        Box(6-d,33-f/2,2,1,f<4?C:M);break;
                    case "crow":case "sparrow":case "owl":
                        Box(9-f/2,26-f,2,1,L);Dot(10-f/2,26-f,W);
                        Dot(10-f/2,25-f,M);break;
                    case "firefly":Shine(10,28,F,0);break;
                    case "dragonfly":Shine(8,27,S,4);break;
                    case "snail":Shine(7,33,Teal,4);break;
                }
            }
            var b=new Bitmap(96,80);
            for(int y=0;y<40;y++)for(int x=0;x<48;x++)
            {
                int c=ink[x,y];if(c==0)continue;
                var color=Color.FromArgb(unchecked((int)0xff000000)|c);
                for(int i=0;i<4;i++)b.SetPixel(x*2+i%2,y*2+i/2,color);
            }
            return b;
        }
        void Dot(int x,int y,int c)=>ink[x,y]=c;
        void Box(int x,int y,int w,int h,int c)
        {
            for(int i=0;i<h;i++)for(int j=0;j<w;j++)Dot(x+j,y+i,c);
        }
        void Line(int x,int y,int u,int v,int c,int size=1)
        {
            int n=Math.Max(1,Math.Max(Math.Abs(x-u),Math.Abs(y-v)));
            for(int i=0;i<=n;i++)Box(x+(int)Math.Round((u-x)*i/(double)n),y+(int)Math.Round((v-y)*i/(double)n),size,size,c);
        }
        void Oval(int x,int y,int w,int h,int c)
        {
            for(int i=-h;i<=h;i++)
            {
                int d=(int)Math.Round(w*Math.Sqrt(1-i*i/((h+.25)*(h+.25))));
                Box(x-d,y+i,d*2+1,1,c);
            }
        }
        void Gem(int x,int y,int w,int h,int c,int edge=K)
        {
            Oval(x,y,w,h,edge);
            Oval(x,y,w-1,h-1,c);
        }
        void Shine(int x,int y,int c,int seed)
        {
            int n=(f+seed)&7;
            if(n==7)return;
            int d=n==3?2:n is 2 or 4?1:0;
            Box(x-d,y,d*2+1,1,c);Box(x,y-d,1,d*2+1,c);
            if(d>0)Dot(x,y,W);
        }
        void Eye(int x,int y,bool blink)
        {
            Box(x,y,2,blink?1:3,K);
            if(!blink)Dot(x+1,y,W);
        }
        void Tune(int x,int y,int c)
        {
            Box(x,y,3,1,c);Box(x,y,1,5,c);
            Box(x-2,y+4,3,2,c);Dot(x+2,y+1,c);
        }
        void Leaf(int x,int y,int sign)
        {
            for(int i=0;i<=7;i++)
            {
                int h=i is 0 or 7?0:i is 1 or 6?1:2;
                int u=x+sign*i,v=y-(i+1)/2;
                Box(u,v-h,1,h*2+1,D);
                if(h>0)Box(u,v-h+1,1,h*2-1,i<3?J:G);
                if(h>1)Dot(u,v-1,F);
            }
        }
        void Beast(string key)
        {
            bool hare=key=="rabbit", fox=key=="fox",cat=key=="cat",mouse=key=="mouse",
                squirrel=key=="squirrel",tanuki=key=="tanuki";
            var (fur,shade,light)=key switch {
                "cat" or "rabbit"=>(W,L,W),"fox"=>(A,O,Y),"mouse"=>(M,V,L),
                "squirrel"=>(O,B,A),_=>(0xc1805b,0x824455,0xe6ab76)};
            int step=Moving?Wave():0,x=26,y=23+(Moving?Math.Abs(step):0);
            if(cat && phase==1)y+=3+Wave();
            if(mouse)y+=2;
            int tx=15,ty=24+Wave();
            // Each tail follows a different arc behind the haunches.
            if(cat || mouse)
            {
                int u=9+Wave(2),v=ty-(cat?4:0);
                void Curl(int w,int c,int dx)
                {
                    Line(19+dx,30+dx,u+dx,27+dx,c,w);
                    Line(u+dx,27+dx,u+dx,v+dx,c,w);
                    Line(u+dx,v+dx,u+3+dx,v-2+dx,c,w);
                }
                Curl(mouse?3:5,K,0);Curl(mouse?1:3,mouse?P:A,1);
                if(cat)Box(u+1,v+2,3,2,V);
            }
            else if(hare)Gem(14,27+step,3,3,W);
            else
            {
                Gem(tx,ty+1,6,7,shade);
                Gem(tx-2,ty-3,5,6,fox?W:fur);
                if(squirrel)
                {
                    Gem(tx+2,ty-7,6,4,fur);Oval(tx+2,ty-5,3,3,shade);
                    Oval(tx,ty-7,4,1,light);
                }
                if(tanuki){Box(9,ty-4,8,3,V);Box(10,ty+1,7,2,V);}
                if(fox){Oval(tx,ty+2,4,4,fur);Box(tx-4,ty+1,2,2,Y);}
            }
            foreach(int a in new[]{-1,1})
                Gem(23+a*4-step*a,33-(Moving && a==step?2:0),3,2,a<0?shade:W);
            Gem(22,28,8,6,shade);Oval(22,27,6,4,fur);
            Oval(26,30,4,3,C);
            if(cat){Oval(18,27,3,3,A);Box(19,24,3,2,V);}
            if(squirrel){Line(16,26,20,24,C,2);Line(16,29,19,27,C);}
            if(tanuki && phase==1)
            {
                Box(28,26,7,5,K);Box(33,24,3,4,K);Box(29,27,5,2,J);Box(33,25,2,2,G);
            }
            foreach(int a in new[]{-1,1})
            {
                int e=x+a*5;
                if(mouse || tanuki || squirrel)
                {
                    Gem(e,y-5,mouse?4:3,mouse?4:3,mouse?P:shade);
                    Box(e-1,y-6,2,2,mouse?Q:light);
                }
                else if(hare)
                {
                    int u=e+(Moving?-6:2*a),v=y-(Moving?10:14)+Wave(a+2);
                    Line(e-2,y-6,u-2,v,K,5);Line(e-1,y-6,u-1,v+1,W,3);
                    Line(e,y-6,u,v+2,P);
                }
                else
                {
                    for(int i=0;i<7;i++)
                    {
                        int u=e+a*(6-i)/3-i/2;
                        Box(u,y-10+i,i+1,1,K);
                        if(i>1)Box(u+1,y-10+i,i-1,1,fox?B:P);
                    }
                }
            }
            Gem(x,y,mouse?6:8,6,shade);
            Oval(x,y-1,mouse?5:7,4,fur);
            if(cat){Oval(x-4,y-3,2,2,A);Oval(x+3,y-4,2,1,V);}
            if(squirrel)Box(x-3,y-5,5,2,A);
            if(fox || tanuki || squirrel)Oval(x+1,y+2,6,2,C);
            if(tanuki)
            {
                Oval(x-2,y,3,2,V);Oval(x+5,y,2,2,V);
                Line(x-6,y-7,x+1,y-7,D);Leaf(x+1,y-7,-1);
                Leaf(x+1,y-7,1);
            }
            if(!mouse)
            {
                Eye(x-3,y-1,!Moving && f==6);
                Box(x-5,y+2,2,1,P);
            }
            else
            {
                Box(x-2,y+2,2,1,P);
                Line(x+4,y+2,x+7,y+3,C);Box(x+5,y,4,1,M);
                Dot(x+2,y-1,L);
            }
            Eye(x+(mouse?1:4),y-1,!Moving && f==6);
            Box(x+(mouse?6:1),y+1,2,1,mouse?B:K);
            if(cat)
            {
                Line(x-6,y+1,x-9,y,L);Line(x-6,y+2,x-9,y+3,L);
                Box(23,y+5,8,1,R);Gem(28,y+7,2,2,Y);
                if(phase==1 || Meet)
                {
                    int u=36+Wave()*2;
                    Gem(u,31,4,4,H);
                    Line(u-2,32,u+1,29,P);Line(u-1,33,u+2,30,R);
                    Line(u,34,44,35,H);Dot(44,34,H);
                }
            }
            if(squirrel || mouse || hare || tanuki)
            {
                int paw=Moving?31:30+Wave();
                Gem(24+step,paw,2,2,fur);
                if(!Moving)Gem(30,30-Wave(),2,2,fur);
            }
            if(hare && phase==1)
            {
                Line(30,29,35,33,O,3);Line(31,29,35,33,A,2);
                Line(36,34,40,32,G,2);Box(37,35,4,1,J);
            }
            if(squirrel && !Moving)
            {
                int h=Meet?26+Wave():30;
                Gem(33,h,3,4,A);Box(30,h-2,7,2,B);Dot(33,h-4,B);Dot(32,h,Y);
            }
            if((mouse || fox) && !Moving)
            {
                int u=36,v=phase==1?31:22+Wave();
                Gem(u,v,3,3,Y,B);Box(u-1,v-1,2,2,O);Dot(u-1,v-2,C);
                if(Meet)Shine(u+3,v-4,Y,0);
            }
            if(tanuki && Meet)Tune(37,17+Wave(),Y);
            if(hare && Meet){Shine(37,15,P,0);Shine(39,20,Y,3);}
        }
        void Bird(string key)
        {
            bool owl=key=="owl",crow=key=="crow",sparrow=key=="sparrow";
            var (wing,chest,crown,bar)=key switch
            {
                "owl"=>(M,W,W,V),"crow"=>(N,N,V,U),_=>(O,C,O,B)
            };
            int flap=(f%4) switch {0=>-9,1=>-3,2=>5,_=>-2};
            int y=Moving?24+Wave():26;
            if(Moving && !owl)
            {
                Line(25,y-2,31,y-4+flap,K,4);Line(26,y-1,32,y-3+flap,wing,2);
            }
            foreach(int foot in new[]{20,26})
            {
                int v=Moving?y+5:31;
                Box(foot,v,1,4,B);Box(foot-1,v+3,4,1,A);
                if(!Moving)Dot(foot+3,v+3,B);
            }
            if(!owl)
            {
                int u=crow?7:10;
                Line(17,y+2,u,y+Wave(1),K,4);
                Line(18,y+3,u+1,y+Wave(1)+1,bar,2);
            }
            Gem(23,y+1,8,6,wing);Oval(25,y+2,5,4,chest);
            if(owl)
            {
                foreach(int s in new[]{-1,1})
                {
                    Line(23+s,y+2,23+s*2,y+3,M);
                    Line(23+s*3,y+1,23+s*4,y,L);
                    Line(23+s*2,y+5,23+s*3,y+4,M);
                }
            }
            int x=owl?24:28,t=y-5;
            if(!Moving)
            {
                if(phase==1)t+=owl?Wave()+2:sparrow?(f%4==2?7:2):Wave()+1;
                else t+=Wave();
            }
            void Wing(int sign)
            {
                if(!Moving)
                {
                    int u=22+sign*(owl?6:2);
                    Gem(u,y+1,owl?2:5,owl?5:3,wing);
                    if(!owl)
                    {
                        Box(u-2,y-1,4,1,bar);Box(u-3,y+1,4,1,bar);Box(u-2,y+2,4,1,bar);
                        if(sparrow)Box(u-1,y,4,1,C);
                    }
                    return;
                }
                int start=23+(owl?4:0)*sign;
                for(int i=0;i<12;i++)
                {
                    int u=start+sign*i,h=y-3+flap*i/11;
                    int d=i<4?6:i<8?5:i<10?3:2;
                    Box(u,h,1,d+2,K); Box(u,h+1,1,d,wing);
                    Dot(u,h+1,bar);
                    if(i>=5 && i%3==2)Box(u,h+d-2,1,3,bar);
                    if(sparrow && i is 4 or 5)Box(u,h+2,1,3,C);
                }
            }
            if(owl)
            {
                Wing(1);Gem(x,t,9,7,M);Oval(x,t+1,8,5,W);
                for(int s=-1;s<=1;s+=2)
                {
                    int u=x+4*s;
                    Oval(u,t,3,3,L);
                    if(phase==1 || f==6 && !Meet)Box(u-2,t,4,1,V);
                    else
                    {
                        Gem(u,t,2,2,Y);
                        if(Meet)Box(u-1,t-1,3,3,K);
                        Dot(u,t,K);Dot(u-1,t-1,W);
                    }
                    Line(u,t-3,u+s*2,t-4,V);
                }
                Box(x-1,t+1,3,1,O); Dot(x,t+2,A);
            }
            else
            {
                Gem(x,t,6,6,wing);Oval(x,t-1,5,4,crown);
                if(sparrow)
                {
                    Oval(x,t+2,5,2,W);Oval(x-2,t+1,2,1,B);
                }
                else
                {
                    Box(x-4,t-4,3,1,M);Box(x-3,t+3,2,1,U);
                }
                Eye(x+2,t-1,f==5 && phase==1);
                Box(x+5,t,4,2,K);Dot(x+9,t,K);Box(x+6,t,3,1,crow?M:Y);
                if(crow)
                {
                    int u=x+4,v=t+2;
                    Box(u,v,10,7,B);Box(u+1,v+1,8,5,C);
                    Line(u,v,u+4,v+3,O);Line(u+9,v,u+5,v+3,O);Box(u+4,v+3,2,2,R);
                }
                if(sparrow && phase==1)
                    for(int i=0;i<3;i++)Box(32+i*4,34-(i&1),2,1,Y);
            }
            Wing(-1);
            if(Meet)
            {
                if(owl)Shine(37,14+Wave(),Y,3);
                if(sparrow){Tune(38,14+Wave(),Y);Tune(33,9+Wave(2),P);}
                if(crow)Shine(39,16+Wave(),C,2);
            }
        }

        void Butterfly()
        {
            int x=24+Wave(2),y=23+Wave();
            int puff=Meet?Wave()+1:(f%4) switch{0=>0,2=>8,_=>4};
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=1;i<=14-puff;i++)
                {
                    int u=x+s*i,top=y-3-i*2/3,bottom=y+3+(i<5?i:10-i);
                    Box(u,top,1,y-top+2,N);
                    if(i<11-puff/2)Box(u,y,1,bottom-y+1,N);
                    if(i<13-puff)
                    {
                        Box(u,top+1,1,y-top-2,U);
                        if(i>2)Box(u,top+2,1,2,S);
                        if(i%3==2)Dot(u,top+1,I);
                    }
                    if(i<10-puff/2)
                    {
                        Box(u,y+1,1,bottom-y-1,U);
                        if(i>2)Box(u,y+1,1,2,Teal);
                    }
                }
                Line(x+4*s,y+5,x+6*s,y+10,N);
                Dot(x+6*s,y+10,I);
                Line(x,y-2,x+s*3,y-6,K);
            }
            Box(x-1,y-2,3,6,K);Box(x,y-1,1,4,S);
            if(phase!=0)Shine(x-8,y+10,C,3);
            if(Meet){Shine(x+12,y+4,Y,0);Shine(x+9,y+7,C,5);}
            if(phase==3)Shine(x-16,y-5,S,1);
        }

        void Firefly()
        {
            // The three lights trade places before drawing the heart.
            void Bug(int x,int y,int n)
            {
                int a=(f+n)&7;
                if(a%2==0)
                {
                    Line(x-1,y-1,x-3,y-4,I,2);Line(x,y-1,x+3,y-4,S);
                }
                else Box(x-3,y-2,7,1,I);
                Oval(x,y,3,2,D);Box(x+1,y-1,2,2,N);Dot(x+2,y-1,W);
                if(a is 2 or 3 or 4)Oval(x-2,y+1,3,3,J);
                Oval(x-2,y+1,2,2,a is 0 or 7?G:F);Box(x-3,y,2,2,a==3?W:Y);
            }
            if(Meet)
            {
                int h=18+Wave();
                for(int s=-1;s<=1;s+=2)
                {
                    Line(24,h,24+s*4,h-4,F);
                    Line(24+s*6,h-4,24+s*9,h,G);
                    Line(24+s*9,h+2,24,h+11,F);
                    Bug(24+s*6,h-3,s+2);
                }
                Bug(25,h+11,5);
            }
            else
            {
                Bug(28,18+Wave()*2,0);
                if(phase!=0)Bug(16+Wave(),24-Wave(1)*3,4);
                if(phase==1 || phase==3)Bug(29+Wave(3)*2,29+Wave(2),1);
            }
            Shine(11,17,Y,3);Shine(35,23,F,0);Shine(21,26,C,5);
        }

        void Ripple(int x,int y)
        {
            int w=5+f%4*3;
            Box(x-w,y,5,1,S);Box(x+w-4,y,5,1,Teal);
            Box(x-w+4,y+1,2*w-7,1,U);Box(x-2,y+1,5,1,I);
            if(f<4)Dot(x+4+f,y-3+f/2,S);
        }
        void Dragonfly()
        {
            int y=phase==1?23+Wave()*3:20+Wave();
            int a=Meet?3:((f&1)==1?1:6);
            for(int s=-1;s<=1;s+=2)
            {
                Line(25,y,17,y+s*a,I,2);Line(25,y,33,y+s*(a+2),S,2);
                Line(25,y,32,y+s*(a+1),I);
                Dot(17,y+s*a,Teal);Dot(34,y+s*(a+2),Teal);
            }
            int h=phase==1?y+6:y-Wave();
            Line(28,y,11,h,B,2);Line(28,y,11,h,R);
            for(int i=0;i<4;i++)Dot(12+i*4,h+(y-h)*i/4,P);
            Gem(27,y,4,2,R);Gem(32,y-1,3,3,R);
            Box(33,y-2,2,3,K);Dot(33,y-2,W);
            if(phase!=0)Ripple(15,34);
            if(Meet)Tune(38,y-8+Wave(2),P);
        }
        void Frog()
        {
            int y=Moving?27:26+Wave();
            if(!Moving)
            {
                Oval(23,33,13,3,D);Oval(23,32,12,2,J);
                Line(23,33,32,32,G);Line(23,33,14,32,G);
                Box(25,33,5,1,F);
            }
            else
            {
                int w=f is 3 or 4 or 5?5:1;
                Line(20,29,15-w,32,K,3);Line(21,30,16-w,33,G);
            }
            Gem(21,y+2,6,4,G,D);Gem(26,y,8,6,J,D);
            Oval(26,y-1,7,4,G);
            int puff=Moving?0:1+Wave(2);
            Oval(27,y+3,4+puff,2+puff,C);
            for(int s=-1;s<=1;s+=2)
            {
                int x=26+s*5;
                Gem(x,y-5,3,4,G,D);Oval(x,y-5,2,2,W);Eye(x,y-6,f==6);
                Box(x-1,y,2,1,P);Box(x-2,y+5,4,1,G);
            }
            Box(25,y,5,1,D);
            if(puff==2)Box(26,y,3,2,B);
            if(Meet)Tune(36,15+Wave(),Y);
            if(phase==3)Shine(11,25,S,1);
        }

        void Koi()
        {
            int y=24+Wave(),v=y+Wave(1)*2;
            Ripple(23,34);
            for(int s=-1;s<=1;s+=2)
            {
                Line(17,y,10,v+4*s,B,3);Line(17,y,10,v+5*s,W,2);
                Line(17,y,11,v+4*s,P);
            }
            Gem(24,y,10,6,Q,B);Oval(24,y-1,9,4,W);
            Oval(20,y,2,4,R);Oval(28,y-3,4,2,R);
            Box(24,y-5,2,2,A);Box(19,y-3,2,1,A);
            Line(24,y+2,22,y+5+Wave(),O,3);Line(24,y+2,22,y+5+Wave(),Y,2);
            Eye(29,y-1,false);Box(33,y+1,3,1,R);Dot(35,y,P);
            if(phase==1 || phase==3)
                for(int i=0;i<3;i++)
                {
                    int h=(f+i*3)%8,u=37+h%3,t=y-h*2;
                    Gem(u,t,2,2,S,U);Dot(u-1,t-1,W);
                }
            if(Meet){Oval(37,y-7+f,1,1,O);Shine(12,20+Wave(),I,3);}
        }

        void Snail()
        {
            int x=30+Wave();
            Box(8,35,18,1,Teal);Shine(11,34,I,0);
            Line(15,32,x,31,D,4);Line(16,33,x,32,G,2);
            for(int s=-1;s<=1;s+=2)
            {
                int u=x+2+s*4,v=Meet?23:17+Wave();
                Line(x+2,26,u,v,D,2);
                Gem(u,v,2,2,W,D);Dot(u+1,v,K);
            }
            Gem(x+2,27,4,5,G,D);Box(x+3,28,2,1,D);Box(x,27,2,1,P);
            Gem(21,26,8,8,Meet?Y:O,B);Oval(21,25,6,6,Meet?C:A);
            Box(20,22,4,1,O);Box(23,23,1,5,B);Box(19,27,4,1,B);Box(19,25,1,2,B);
            Dot(20,25,B);Box(16,23,2,2,C);
            if(phase==1){Gem(39,15+Wave(),2,3,S,U);Dot(38,14+Wave(),W);}
            if(Meet){Shine(14,18,C,1);Shine(24,16,Y,5);}
        }
        void Garden(string key)
        {
            Oval(24,34,12,2,D);Oval(24,33,11,2,J);
            Leaf(22,34,-1);Leaf(25,34,1);
            if(key=="mushroom")
            {
                void Cap(int x,int y,int w)
                {
                    Box(x-2,y,5,34-y,B);Box(x-1,y,3,33-y,C);
                    Gem(x,y,w,3,B);
                    Oval(x,y-2,w-1,w/2,R);
                    Box(x-2,y-w/2-2,4,2,P);
                    for(int i=-1;i<=1;i++)
                    {
                        int u=x+i*(w/2),v=y-4+Math.Abs(i)*3;
                        Box(u-1,v,2,2,Meet?Y:W);
                        if(Meet)Shine(u,v,W,i+2);
                    }
                }
                Cap(23,phase==0?29+Wave():23+Wave(),9);
                if(phase!=0){Cap(15,29+Wave(1),5);Cap(32,29+Wave(4),6);}
                if(phase==3)for(int i=0;i<5;i++)Shine(12+i*5,24+(i*3+f)%10,Y,i);
                return;
            }
            int x=24+Wave(),y=phase==0?26:18;
            Line(24,32,x,y,D,2);Line(24,32,x,y,G);
            Leaf(24,29,1);Leaf(24,26,-1);
            if(phase==0 || key=="sunflower" && phase==1)
            {
                Gem(x,y,4,5,G,D);Oval(x,y-2,3,3,Y);Box(x-2,y-3,3,1,C);
                if(key=="dandelion"){Leaf(x,y+2,-1);Shine(34,22,I,1);}
                else Shine(16,20,Y,3);
                return;
            }
            bool puff=key=="dandelion" && (Meet || phase==3 || f>=4);
            int[] dx=[0,3,6,7,6,3,0,-3,-6,-7,-6,-3],dy=[-7,-6,-3,0,3,6,7,6,3,0,-3,-6];
            for(int i=0;i<12;i++)
            {
                int u=x+dx[i],v=y+dy[i];
                if(!puff)Gem(u,v,3,3,Y,O);
                else
                {
                    if(phase==3 && i<6)continue;
                    Line(x,y,u,v,L);Box(u-2,v,5,1,W);Box(u,v-2,1,4,W);
                }
            }
            if(puff)Oval(x,y,2,2,C);
            else
            {
                Gem(x,y,6,6,O,B);
                for(int i=0;i<12;i++)Dot(x+dx[i]/2,y+dy[i]/2,i%2==0?Y:B);
                Box(x-2,y-1,2,1,Y);
            }
            if(phase==3)
            {
                int u=33+f,v=17-f;
                Line(u,v,u+2,v-3,B);Box(u+1,v-3,4,1,puff?W:Y);
                Shine(u,v-5,C,2);
            }
            else Shine(36,15+Wave(),puff?I:C,2);
        }
    }
}
