// Held overlays share a foot anchor with the character. Only the overlay extends
// beyond the hit box. Visit motifs are reprised in the full-size solo actions.
static partial class StageArt
{
    sealed partial class Ink
    {
        static int SpringColor(int id) => id switch
        {
            11 => Ice, 12 => Amber, 13 => Blue, 14 => Pink, 15 => Gold, 16 => Cyan,
            17 => Rose, 18 => Mint, 19 => Silk, 20 => Cream, _ => Lilac
        };

        void Music(int id,int x,int y)
        {
            int color = SpringColor(id);
            Line(x+2,y-5,x+2,y+1,Navy);
            Line(x+1,y-4,x+1,y+1,color);
            Line(x+1,y-5,x+5,y-4,color);
            if(id == 17)
            {
                Line(x+5,y-4,x+5,y,color);
                Disk(x+4,y,1,color);
            }
            else if(id == 16) Line(x+2,y-3,x+4,y-2,color);
            Disk(x-1,y+1,2,Navy);
            Disk(x,y+1,2,color);
            Dot(x-1,y,White);
        }
        void Gap(int x,int y,int length)
        {
            for(int i=-length;i<=length;i++)
            {
                int r = 1 + (length-Math.Abs(i))*4/length;
                Line(x+i,y-r,x+i,y+r,Velvet);
                Dot(x+i,y-r,Plum); Dot(x+i,y+r,Lilac);
            }
            for(int i=0;i<=length/10-1;i++)
                for(int side=i == 0 ? 0 : -1;side<=1;side+=2)
                    Stamp(x+side*i*10-3,y-1,".wwrww.","wwrdrww",".wwrww.");
            foreach(int s in new[]{-1,1}) Stamp(x+length*s-3,y-2,"rr...rr","rRr.rRr","rrrrrrr",".rr.rr.","rR...Rr");
        }
        void Blossom(int x,int y)
        {
            Stamp(x-2,y-2,".s.s.","swsws",".sgs.","RswsR",".R.R.");
        }
        public void SpringToken(int id,int x,int y)
        {
            switch(id)
            {
                case 11: Snowflake(x,y,8); Star(x,y,2,White); break;
                case 12: Stamp(x-4,y-4,"..g...g..",".gsg.gsg.","g.g...g.g","sg..g..gs","...gsg...","..gsssg..",".gsssssg.",".ggg.ggg."); break;
                case 13: Stamp(x-4,y-6,"rrr...rrr","rRrgggrRr",".ggggggg.",".gwsssrg.",".gsdsdsg.",".ggwwwgg.","..cwrwc..",".ccwwwcc.","ccwwwwwcc","..dd.dd.."); break;
                case 14: for(int a=0;a<360;a+=60) Blossom(x+R(5*Cos(a)),y+R(5*Sin(a))); Star(x,y,3,Gold); break;
                case 15: case 16: case 17: Music(id,x,y); break;
                case 18: Stamp(x-5,y-7,".......i","......iw",".....iwi","....iwwi","..iiwwwii",".iwwwwwwii","iwwwwwwwwi","iwwiwwwwwi","iwicwwwwii","iwiicwwii",".iwwiiii","..iiiii"); break;
                case 19: Stamp(x-6,y-4,"pss.......ssp","sswp.s.s.pwss",".swwpspspwws.",".pssssdssssp.","..ppppdpppp..","..ssp.d.pss..",".psp..d..psp.",".p.........p."); break;
                case 20: Rune(x,y,false); Arc(x,y,8,8,0,360,Gold); break;
                case 21: Gap(x,y,12); break;
            }
        }

        void SpringVisit(int id,bool enter)
        {
            int t = enter ? f : 9-f;
            int tint = SpringColor(id);
            int spread = 8+3*t;
            if(id==21)
            {
                Gap(0,6+t*2,6+3*(t<=6 ? t : 10-t));
                Star(16+t*2,6+t*2,2,Pink);
                return;
            }
            if(id==13)
            {
                foreach(int s in new[]{-1,1})
                {
                    Line(s*18,-35,s*12,3-t*4,Ice);
                    SpringToken(id,s*(13+t),9+t*2);
                }
                return;
            }
            for(int i=0;i<3;i++)
            {
                int a = i*120 + t*(enter ? 24 : -24);
                int x = R(spread*Cos(a)), y = R((spread-2)*Sin(a));
                if(id == 12) { x = -10-i*12+t; y = 16-i*6+t; }
                if(id == 11) y = -30 + (t*5+i*16)%58;
                if(id is 15 or 16 or 17) { x = -28+i*28-t; y = 15-i*9-3*t; }
                if(i == 0 || t>=8) Star(x,y,2,tint);
                else if(id == 14) Blossom(x,y);
                else if(id == 11) Snowflake(x,y,4);
                else if(id == 20) Rune(x,y,i==2);
                else SpringToken(id,x,y);
                Star(x+4,y+3,1,White);
            }
        }

        public void Spring(int id,Pose pose)
        {
            if (pose != Pose.Special) { SpringVisit(id,pose==Pose.Arrive); return; }
            int radius = new[]{14,21,28,33,36,37,36,34}[f];
            int tint = SpringColor(id);
            for(int i=0;i<5;i++)
            {
                int a = f*28+i*72;
                int x = R(radius*Cos(a)), y = R((radius-4)*Sin(a));
                switch(id)
                {
                    case 11:
                        Arc(0,0,radius,radius/2,a,a+40,Cyan);
                        Snowflake(x,y,3+(i+f)%4); break;
                    case 12:
                        if(i<3)
                        {
                            int px = -36+18*i+4*f, py = 27-4*f-i*10;
                            SpringToken(12,px,py);
                            Line(px-9,py+5,px,py+5,Gold);
                        }
                        break;
                    case 13:
                        if (i==4) break;
                        x = (i<2 ? -1 : 1)*(radius-5+i%2*8);
                        y = (i%2==0 ? -15 : 15)+R(7*Sin(a));
                        Line(i<2 ? -10 : 9,0,x,y-6,i%2==0 ? Ice : Silk);
                        SpringToken(13,x,y); break;
                    case 14:
                        Blossom(x,y);
                        Arc(0,0,radius,radius,a-34,a-12,i%2==0 ? Pink : Mint,5);
                        Blossom(R(Cos(a-36)*26),R(Sin(a-36)*19)); break;
                    case 15: case 16: case 17:
                        int lift = (id-16)*4;
                        for(int u=-38;u<=38;u++)
                            if(Math.Abs(u)>12 && (u+40+f)%4!=0)
                                Dot(u, lift+i*3+R(6*Sin(u*5+f*26)), i==2 ? tint : Iris);
                        int key = (i*17+f*6)%84-42;
                        Music(id,key,lift-12+R(10*Sin(key*5+f*26)));
                        break;
                    case 18:
                        if (i==0)
                        {
                            // Follow the three held hand poses past the body canvas.
                            int n = f<2 ? -1 : f<5 ? 0 : 1;
                            for(int j=7; j<=29; j++)
                            {
                                int v = -1+6*n+R(j*n*.64)-Math.Max(0,j-16)/5;
                                if(j<27) Dot(11+j,v-1,Blue);
                                Dot(11+j,v,White);
                                if(j<29) Dot(11+j,v+1,Mint);
                            }
                            Star(39,-3+25*n,2,Ice);
                        }
                        if(i<2) Arc(0,-2,radius+3,radius-6,134+f*26+i*180,230+f*26+i*180,i==0 ? Mint : White);
                        Blossom(x,y); Line(x-4,y+3,x+1,y+1,Ice); break;
                    case 19:
                        if(i<3) SpringToken(19,x,y);
                        for(int j=0;j<3;j++)
                            Blossom(-39+(i*17+j*29+f*4)%78,-34+(i*13+j*19+f*7)%66);
                        break;
                    case 20:
                        if(i==0) for(int b=0;b<360;b+=40)
                        {
                            int px=R(radius*Cos(b+f*10)), py=R(radius*Sin(b+f*10));
                            Rune(px,py,b%80==0);
                            Arc(0,0,radius-6,radius-6,b+f*10,b+f*10+28,Gold);
                        }
                        break;
                    case 21:
                        if(i==0)
                        {
                            Gap(0,21,Math.Min(40,12+f*7));
                            Line(-41,23,41,23,Lilac);
                            for(int k=0;k<4;k++)
                            {
                                int px = -35+(f*11+18*k)%72;
                                Stamp(px-7,12,"..vvvvvvvvvvv.","vvbbbbbbbbbbvv","diridiidiidiid","diwidiidiidiwd",
                                    "drrrrrrrrrrrrd","dRRRRRRRRRRRRd","dbbbbbbbbbbbbd","..dd......dd..");
                            }
                        }
                        Star(x,y,2,Lilac); break;
                }
                if(id!=12) Star(x,y-6,1,White);
            }
        }
    }
}
