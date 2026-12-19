// Four of a Kind. A different hand, eye and wing performance for every colour.
// The red figure remains the click target. Echoes are drawn at native size.
static partial class CastArt
{
    public static Bitmap QuartetLead(int key)
    {
        Gesture pose = key switch {
            0 => new(15,26,20,26,0,1,false,false,0),
            1 => new(5,19,30,19,0,0,false,true,1),
            _ => new(8,27,26,15,1,0,false,true,2)
        };
        return new Cel(Flandre,Pose.Special,key,motion:pose,prism:0).Paint();
    }

    internal static Bitmap Echo(int n, int beat)
    {
        int t = beat % 4, flutter = t == 3 ? 1 : t;
        Gesture g = n switch {
            // A two-beat wave, elbow out and wrist high.
            1 => new(11,27,t is 0 or 2 ? 31 : 27,t is 0 or 2 ? 16 : 11,
                     t-1, t == 0 ? 1 : 0,t == 0,true,flutter),
            // The turn has a back view between the two profiles.
            2 => new(4+t,21-flutter,31-t,20+flutter,0,0,t==0,true,flutter),
            // Hands fly up to protect her cap as the facets rain down.
            _ => new(7+flutter,10+flutter,28-flutter,10+flutter,
                     1-flutter,1+flutter/2,t is 1 or 2,true,2-flutter)
        };
        var side = n==2 && t%2==1;
        return new Cel(Flandre, side ? Pose.Cruise : Pose.Special, flutter, motion:g, prism:n, back:n==2 && t==2).Paint();
    }
    sealed partial class Cel
    {
        // Coat, cap band, bow, hair and eyes use the character's own indexed inks.
        // Never tint skin, lace or crystal drops.
        static readonly int[][] echoColours = [
            [0xb5ffff,0x5aeadf,0x26a9cb,0x255393, 0xa7ffec,0x22d8d4,0x137caf,0x253e7f, 0x63fbff,0x287eab,0xe4fff2,0x9debfa,0x6284d6,0x414683],
            [0xe6cbff,0xc18bff,0x8652cb,0x4a286c, 0xf9c7ff,0xcd7eff,0x9a49c3,0x502777, 0xd587ff,0x7a42a2,0xffe9fe,0xffb4d3,0xcf689f,0x7e4478],
            [0xfff3a4,0xffb945,0xf27028,0x983c3b, 0xfff6b0,0xffbe46,0xf56c28,0xb33b36, 0xffab40,0xbd3f28,0xffffd5,0xffed96,0xffb349,0xad4c30]
        ];
        int PrismInk(char c, int slot)
        {
            int i = "CcvVTRrKIiHhdD".IndexOf(c);
            return i<0 || c=='K' ? Ink(c) : echoColours[slot-1][i];
        }
        void TurnAway()
        {
            Art(7,8,
                "DdhhhhhhhdhhhhhhhhdhhD","Dhhhhhhhdhhhhhhhdhhhhd","Dhhhhdhhhdhhhhhdhhhhhd",
                "Dhhhhdhhhhhhhhhdhhhhhd","Dhhhhdhhhhdhhhhdhhdhhd","Dhdhhdhhhhdhhhhdhhdhhd",
                "Dhdhhdhhhdhhhhhdhhdhhd","Dhdhhdhhhdhhhdhdhhdhhd","Dhdhhdhhhdhhhdhdhhdhhd",
                "Ddhhhdhhddhhhdhdhhdhhd","DddhhdhhddhhhdhdddhhdD","DdDddDdhddhhddhdDdddDD",
                ".DDdD.DdDdhdddDD.DdD","..D....D.DddDD....D","..........DD");
            Art(12,21,"VccwwwwwwccV","vccvwwwwvccv","cccvvwwvvccc","cccccvvccccc",
                "cccccccccccc","cVccvvvvccVc","vVWWwwwwWWVv","vWwwWwwWwwWv","vwwWcWWcWwwv",
                "vwWcvwwvcWwv","vWccvwwvccWv");
            for(int s=0;s<2;s++) for(int i=0;i<10;i++)
            {
                int x = s==0 ? 7+i : 28-i, y=17+i/2;
                Dot(x,y,'K'); Dot(x,y+1,'M'); Dot(x,y+2,'K');
            }
        }
    }
}

static partial class StageArt
{
    const string QuartetBody = "0001111212211000";

    sealed partial class Ink
    {
        // Composite a complete cel on an even logical grid, independent of source DPI.
        void PlaceCel(Bitmap cel, int x, int y, bool flip=false)
        {
            if (flip) cel.RotateFlip(RotateFlipType.RotateNoneFlipX);
            using var g=Graphics.FromImage(Image);
            Glass.PaintPixels(g, cel, new Point(stage.AnchorX+2*x-36,stage.AnchorY-88+2*y));
        }
        void Figure(int id, Pose p, int frame, int x, int y, bool flip=false)
        {
            using var cel=Effects.Paint(id,p,frame);
            PlaceCel(cel,x,y,flip);
        }

        // Faceted spinning hearts at each of the four compass points.
        void Facet(int x,int y,int h,int col)
        {
            int w=Math.Max(2,h*2/3);
            for(int i=-h;i<=h;i++)
            {
                int r=(h-Math.Abs(i))*w/h;
                Line(x-r,y+i,x+r,y+i,i<0?col:Plum);
                if(r>=1)Line(x-r+1,y+i,x,y+i,i<0?Cream:col);
            }
            Line(x-w,y,x,y-h,White); Line(x,y-h,x+w,y,col);
            Line(x-w,y,x,y+h,col); Line(x,y+h,x+w,y,White);
            Dot(x,y,White);
        }

        void GlassWing(int sign, int lift)
        {
            // Branches sweep up from the central bow and unfold like a bat wing.
            int lastX=0,lastY=-16;
            for(int i=0;i<=7;i++)
            {
                int x=sign*(14+8*i), y=-30-R(32*Sin(18*i))-lift+i/3;
                for(int k=-1;k<=2;k++)Line(lastX,lastY+k,x,y+k,k==0?Lilac:k==1?Rose:Plum);
                int drop=5+(i*5+f)%8;
                Line(x,y,x,y+drop,Night);
                if(i>0)Facet(x,y+drop,3+i%3,Spectrum[i-1]);
                Star(x,y,2,Cream);
                lastX=x; lastY=y;
            }
        }
        public void Quartet()
        {
            int[] colours=[Rose,Cyan,Lilac,Gold];
            if(f<=1)
            {
                for(int i=0;i<4;i++)
                {
                    int a=45+90*i+f*34;
                    Arc(0,-2,23+f*4,18+f*8,a-42,a,colours[i]);
                    Facet(R((23+f*4)*Cos(a)),R((18+f*8)*Sin(a))-2,3+f,colours[i]);
                }
                return;
            }
            if(f>=13)
            {
                // The three trails snap shut together. The last glint returns to her hand.
                int d=f==13?34:f==14?49:17;
                for(int i=0;i<(f==15?5:24);i++)
                {
                    int angle=i*137+f*11, r=d-(i%3)*4;
                    int x=R(r*Cos(angle)), y=R(r*Sin(angle)*.72)-5;
                    if(f==15) {x=R(12*Cos(i*72))-1; y=R(9*Sin(i*72))+4;}
                    if(f<15)
                    {
                        int t=f==13?14:4;
                        Line(x,y,x+R(t*Cos(angle)),y+R(t*Sin(angle)),colours[i%4]);
                    }
                    Star(x,y,f==13?3:f==14?2:i%2,colours[i%4]);
                }
                if(f==13) {Arc(0,-5,29,26,0,360,Gold); Arc(0,-5,30,28,0,360,Cream);}
                if(f==15) Facet(-1,4,3,Rose);
                return;
            }
            int phase=f-2;
            int[] aX=[12,28,42,49,51,49,46,45,48,37,15];
            int[] aY=[-1,-7,-17,-22,-17,-11,-9,-13,-18,-10,-2];
            int[] bY=[0,0,-15,-32,-44,-48,-49,-47,-44,-30,-9];
            int[] cX=[0,16,30,43,47,45,46,50,52,35,12];
            int[] cY=[0,-4,-11,-15,-10,-12,-18,-22,-19,-9,-4];
            (int x,int y) Spot(int n,int k) => n switch {
                1 => (-aX[k],aY[k]), 2 => (R(6*Sin(54*k)),bY[k]),
                3 => (cX[k],cY[k]), _ => (0,0)
            };
            if(f is >=5 and <=11)
            {
                int lift=f switch{5 or 11=>-14,6 or 10=>-6,8=>3,_=>0};
                foreach(int s in new[]{-1,1})GlassWing(s,lift);
                // Rotating paired rings on the floor, with the four suits as jewels.
                for(int j=0;j<12;j++)
                {
                    int a=f*11+j*30;
                    Arc(0,13,62,16,a,a+23,colours[j%4]);
                    Arc(0,13,58,14,a+4,a+27,Cream);
                    if(j%3==0)Gem(R(62*Cos(a)),13+R(16*Sin(a)),3,colours[j/3]);
                }
                for(int i=0;i<4;i++)
                {
                    var v=Spot(i,phase); var u=Spot((i+1)%4,phase);
                    for(int k=0;k<4;k++)
                    {
                        var t=(k+(f%4)*.25)/4;
                        Gem(R(v.x+(u.x-v.x)*t),R(v.y+(u.y-v.y)*t),2,colours[i]);
                    }
                }
                for(int i=0;i<22;i++)
                {
                    int a=137*i+f*7;
                    Star(R(72*Cos(a)),-20+R(44*Sin(a)),(i+f)%3,colours[i%4]);
                }
            }
            foreach(int n in new[]{2,3,1})
            {
                if ((n==3 && f<3) || (n==2 && f<4)) continue;
                var (x,y)=Spot(n,phase);
                var last=Spot(n,Math.Max(0,phase-1));
                for(int j=-2;j<=2;j+=2)
                    Line(last.x,last.y+6+j,x,y+6+j,j==0?White:colours[n]);
                Arc(x,y+18,18,4,0,360,colours[n]);
                Arc(x,y+18,15,3,0,180,Cream);
                using var clone=CastArt.Echo(n,f);
                PlaceCel(clone,x,y,n==3 || n==2 && f%4==3);
                if(f is >=6 and <=10)
                {
                    if(n==1) {Star(x+15,y-14,3,Cyan);Arc(x+11,y-8,7,9,235,300,Ice);}
                    if(n==2) {Arc(x,y+4,22,7,f*60,f*60+135,Lilac);Arc(x,y+5,22,7,f*60+175,f*60+285,Pink);}
                    if(n==3) for(int j=-1;j<=1;j++)Line(x+j*4,y-23,x+j*6,y-27-Math.Abs(j),Gold);
                }
            }
            // Redraw the foreground at the overlap so the emerging copies pass behind her.
            Figure(10,Pose.Special,QuartetBody[f]-'0',0,0);
            if(QuartetBody[f]=='2')Star(12,-10,3,Cream);
        }
    }
}
