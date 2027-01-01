using System.Buffers;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Numerics;
using System.Runtime.InteropServices;
using static System.MathF;

internal static partial class WaveArt
{
    static void DrawYuding(Graphics g,PlayField f)
    {
        // A few rising curls before she levels the guandao, a few fading
        // cracks after. Only a live JadeEdge paints the bright cutting plane.
        var (u,flip)=f.LocalBeat>=193 ? (f.LocalBeat-193,-1):(f.LocalBeat,1);
        if(u is not (>=86 and <95 or >=121 and <=126) || f.Mobs.Count==0)return;
        using var ink=new WorldInk(g,f);
        ink.JadeMist(f.Mobs[0].Pos,flip,u);
    }

    sealed partial class WorldInk
    {
        const int Malachite=0x008875,Mint=0x60ffd0,Frosted=0xe3fff4,Pitch=0x04242d;

        public void JadeMist(Vector2 c,int dir,int u)
        {
            float w=c.X*2,h=c.Y/(dir>0?.52f:.48f)*.48f;
            float fade=u<95?(u-85)/10f:(127-u)/7f;
            Mist(c,w,h,dir,fade*.55f);
            if(u>=121)
            {
                StrokeLine(c-Vector2.UnitX*c.X,c+Vector2.UnitX*c.X,Mint,95*fade,3*s);
                for(int j=0;j<40;j++)
                {
                    float x=Sin(j*49f)*c.X;
                    var a=c+new Vector2(x*(1+(u-121)*.14f),dir*(u-121)*(17+j%7)*s);
                    StrokeLine(a,a+(a-c)*.14f,Mint,166*fade,3*s);
                }
            }
        }

        // Three octaves on a coarse pixel grid, with the velocity varying
        // in depth. Quantising the result retains small stepped silhouettes.
        static float JadeNoise(float x,float y)
        {
            static float Sample(int j,int k)
            {
                uint q=unchecked((uint)j*0x93ab41c3u+(uint)k*0x35ce18f1u);
                q=unchecked((q^(q>>11))*0xab35c5b3u);
                return (q>>16)/65535f;
            }
            int i=(int)Floor(x),l=(int)Floor(y);
            float u=x-i,v=y-l;
            u*=u*(3-2*u);v*=v*(3-2*v);
            return (Sample(i,l)*(1-u)+Sample(i+1,l)*u)*(1-v)
                +(Sample(i,l+1)*(1-u)+Sample(i+1,l+1)*u)*v;
        }

        void Mist(Vector2 c,float w,float h,float dir,float power)
        {
            const int cols=256,rows=72;
            using var image=new Bitmap(cols,rows,PixelFormat.Format32bppPArgb);
            var buffer=ArrayPool<int>.Shared.Rent(cols*rows);
            var rect=new Rectangle(0,0,cols,rows);
            var grid=image.LockBits(rect,ImageLockMode.WriteOnly,image.PixelFormat);
            try
            {
                for(int j=0;j<rows;j++)
                {
                    float v=j/(float)rows;
                    int row=(dir>0?j:rows-1-j)*cols;
                    float offset=Sin(t*.15f+v*9)*4+t*.71f;
                    for(int i=0;i<cols;i++)
                    {
                        float x=i+offset,y=j+t*.33f;
                        float large=JadeNoise(x*.04f,y*.067f);
                        float grain=JadeNoise(x*.12f,y*.161f+large*2);
                        float density=large*.6f+grain*.26f+JadeNoise(x*.3f,y*.36f)*.14f;
                        float m=Math.Clamp((Round(density*14)/14-.24f+.18f*(1-v))*1.58f,0,1);
                        int alpha=(int)((61+135*m)*(1-.46f*v)*power);
                        int r=(int)((.02f+.53f*m)*alpha);
                        int b=(int)((.15f+.58f*m)*alpha);
                        int green=(int)((.18f+.74f*m)*alpha);
                        buffer[row+i]=(alpha<<24)|(r<<16)|(green<<8)|b;
                    }
                }
                Marshal.Copy(buffer,0,grid.Scan0,cols*rows);
            }
            finally {image.UnlockBits(grid);ArrayPool<int>.Shared.Return(buffer);}
            var old=g.Save();
            g.InterpolationMode=InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode=PixelOffsetMode.Half;
            g.DrawImage(image,new Rectangle(0,(int)Round(c.Y+(dir>0?0:-h)),(int)Round(w),(int)Round(h)),
                rect,GraphicsUnit.Pixel);
            g.Restore(old);
            for(int i=0;i<75;i++)
            {
                float k=((i*37+t*2)%79)/79f;
                float q=1-k;
                var point=c+new Vector2(Cos(9.81f*i+.06f*t)*w*.48f,dir*h*(.098f+q*q*.85f));
                if(i%2==0)
                    StrokeLine(point,point+new Vector2(-1,-dir*(5+i%7))*s,
                        Mint,175*power*k,(i%4==0?3:1)*s);
            }
        }

        // Same width as the simulated plane. Foreshortened streaks run
        // away from the blade toward the viewer, not along the horizon.
        void WinePlane(PlayBeam b)
        {
            int age=b.Age-b.Warmup;
            float r=age<0?b.Radius:b.WidthAt(0);
            float w=b.Length,h=r*2,dir=Sign(b.Axis.X);
            var center=b.Origin+new Vector2(dir*w*.5f,-dir*r);
            var x=Vector2.UnitX;var y=dir*Vector2.UnitY;
            var l=center-w*.5f*x;var right=center+w*.5f*x;
            if(age<0)
            {
                float u=1+age/(float)b.Warmup;
                float ramp=Min(1,(u+.04f)*5);
                Mist(center,w,h,dir,(.43f+.57f*u)*ramp);
                var a=center-x*ramp*center.X;
                var z=center+x*ramp*center.X;
                StrokeLine(a,z,Pitch,245,7*s);
                StrokeLine(a,z,Mint,128,4*s);
                StrokeLine(a,z,Frosted,220,2*s);
                // Black chips are caught in the seam. Lengths collapse on
                // the last two held frames, revealing the release flash.
                for(int j=0;j<72;j++)
                {
                    float v=Sin(39.71f*j+t*.067f);
                    var pt=center+x*v*ramp*center.X;
                    float size=(1-u)*(.003f+.015f*Abs(Sin(j*34.5f)))*w;
                    StrokeLine(pt,pt-x*size,Pitch,230,3*s);
                    StrokeLine(pt-y*3*s,pt+x*size-y*3*s,Mint,181,2*s);
                }
                if(age>=-5)Starlet(center,55*s*(1.4f+age*.18f),0xddfff6,252);
                return;
            }
            float k=1-age*.14f;
            var planeOffset=y*(h*.5f);
            StrokeLine(l+planeOffset,right+planeOffset,0x065f54,149*k,h);
            for(int j=0;j<13;j++)
            {
                float d=1-j*.077f;
                StrokeLine(l+planeOffset*d,right+planeOffset*d,Mint,17*k,h*d);
            }
            // The fastest streaks reach the edge first. Cluster them into
            // bright bands separated by darker channels of turbulent jade.
            for(int i=-169;i<=169;i++)
            {
                float dx=(i+Sin(2.37f*i)*3)*w*.003f;
                float jitter=JadeNoise(i*6.35f,t*.51f);
                float energy=JadeNoise(dx*34/w,age*.11f+21.53f);
                var start=center+x*dx;
                var reach=x*dx*.91f+y*h;
                float gap=age*.16f*jitter;
                var tip=start+reach*(1.48f-jitter*.82f);
                int tone=energy<.44f?Pitch:energy<.7f?Mint:Frosted;
                StrokeLine(start+reach*gap,tip,tone,(183-92*jitter)*k,w*(.002f+.006f*jitter));
                if(jitter>.61f)
                    StrokeLine(start+reach*gap,tip,energy>.34f?Frosted:Mint,175*k,(1+energy*2)*s);
            }
            for(int j=-25;j<=25;j++)
            {
                var v=x*(j*w*.016f)-y*h*(.07f+.66f*JadeNoise(j*.39f,t*.188f));
                float e=JadeNoise(j*.46f,age*.25f);
                for(int n=0;n<6;n++)
                {
                    float d=n/6f;
                    StrokeLine(center+v*d,center+v*(d+.175f),0x9bffde,
                        (1-d)*93*k*e,(2+18*d+21*e)*s);
                }
            }
            for(int j=0;j<10;j++)
            {
                float scale=1-j*.09f;
                StrokeLine(l,right,j<7?Mint:Frosted,51*k,(8+51*scale*scale)*s);
                Spot(center,scale*w*.23f,scale*88*s,Frosted,30*k);
            }
            StrokeLine(l,right,Frosted,255,Max(3,11*k)*s);
        }

        public void JadeEdge(PlayBeam b)
        {
            if(b.Instant){WinePlane(b);return;}
            var a=b.Origin;var v=b.Axis;var n=new Vector2(-v.Y,v.X);
            float len=b.Length;
            var end=a+v*len;
            float r=b.WidthAt(0);
            if(b.Age<b.Warmup)
            {
                float phase=b.Age/(float)b.Warmup;
                StrokeLine(a,end,Pitch,191,6*s);
                StrokeLine(a,end,Mint,178,2*s);
                var cursor=a+v*len*phase;
                StrokeLine(cursor-v*11*s,cursor,Frosted,232,4*s);
                Starlet(cursor,10*s,Mint,235);
                for(int j=-1;j<=1;j+=2)
                {
                    var tail=end+j*n*b.Radius*(2-phase)-v*21*s;
                    StrokeLine(tail,end,Mint,234,2*s);
                }
                return;
            }
            if(r<=0)return;
            StrokeLine(a,end,Pitch,185,r*2.22f+3*s);
            StrokeLine(a,end,Malachite,232,r*2);
            StrokeLine(a,end,Mint,152,r*1.31f);
            for(int i=0;i<32;i++)
            {
                float q=i/32f;
                var start=a+v*q*len;
                var offset=n*r*Sin(i*12.422f-t*.31f);
                var e=start+v*(1-q)*.22f*len;
                StrokeLine(start+offset,e+offset*.67f,i%2==0?Mint:Pitch,165,Max(s,.22f*r));
                if(i%4==0)StrokeLine(start+offset*2,start+offset*2+v*11*s,Mint,139,2*s);
            }
            StrokeLine(a,end,Frosted,250,Max(2*s,r*.35f));
            Starlet(end,23*s,Mint,227);
        }
    }
}
