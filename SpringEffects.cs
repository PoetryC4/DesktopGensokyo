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

        public void SpringVisit(int id,bool enter)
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


    }
}
