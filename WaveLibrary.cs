using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // Positions in the 384 x 448 playfield of the New Edition L recording.
    // The desktop changes the spacing between emitters, not the shapes of
    // their circular salvos. One beat of travel is measured in field heights.
    Vector2 LibraryPoint(float x,float y)=>At(x/384,y/448);
    float LibrarySpeed(float distance)=>distance*height/(448*scale);

    void LibraryWave(WaveKind kind,int t)
    {
        if(kind==WaveKind.Fur)
        {
            FurFlight(t,0);
            FurFlight(t-40,1);
            LibraryGuards(t-85);
        }
        else if(kind==WaveKind.Books)GreenStacks(t);
        else LaserStacks(t);
    }

    // 10:38.5, 10:42.5. The first file makes a single upward hook;
    // the second curls back down and makes a second, tighter bend.
    // Keep the 20-frame spacing between members even on the 10 Hz clock.
    static readonly Vector2[][] FurTracks=[
        [new(402,169),new(377,169),new(352,170),new(327,169),new(302,169),
         new(276,168),new(254,158),new(237,139),new(228,116),new(229,91),
         new(239,68),new(257,51),new(279,38),new(301,25),new(323,13),
         new(345,0),new(367,-13),new(389,-26)],
        [new(388,122),new(375,100),new(363,78),new(350,57),new(331,40),
         new(307,31),new(283,31),new(260,42),new(243,60),new(234,83),
         new(230,108),new(212,125),new(187,123),new(171,104),new(173,80),
         new(192,63),new(214,50),new(237,38),new(258,25),new(280,12),
         new(302,0),new(324,-13),new(346,-26)]
    ];
    void FurFlight(int beat,int file)
    {
        // Stagger the first flash, then repeat every 40 game frames. Each
        // fan has eight spokes, both speeds aimed at the same snapshot.
        ReadOnlySpan<int> first=file==0?[8,3,12,0,10,5,0,12]:[13,20,6,5,16,8,0,5];
        var track=FurTracks[file];
        for(int i=0;i<first.Length;i++)
        {
            int frames=beat*6-i*20;
            if(frames<0 || frames>=(track.Length-1)*6)continue;
            int k=frames/6;
            var point=Vector2.Lerp(track[k],track[k+1],frames%6/6f);
            var p=LibraryPoint(point.X,point.Y);
            int since=frames-6-first[i];
            bool firing=since>=0 && since%40<6 && point.Y>14;
            if(!Mob(8*file+i,MobKind.Fur,p,k,1,firing) || !firing)continue;
            Snipe(p,beat+1,8,PI/12,LibrarySpeed(10.5f),Rice,1);
            Snipe(p,beat+1,8,PI/12,LibrarySpeed(13.5f),Rice,1);
        }
    }

    // 11:01.5. Each vertical approach is joined by a second fairy from
    // the side. The four stationary attackers cancel bullets on defeat.
    void LibraryGuards(int t)
    {
        for(int i=0;i<4;i++)
        {
            bool flank=i>=2, left=i%2==0;
            int age=t-(flank?4:0);
            if(age<0)continue;
            float approach=Min(1,age/10f);
            float x=flank?-12+88*approach:96;
            float y=flank?96:-10+86*approach;
            var p=LibraryPoint(left?x:384-x,y);
            int fire=age-11;
            bool firing=fire>=0 && fire%2==0;
            if(!Mob(20+i,MobKind.Sunflower,p,age,6,firing) || !firing)continue;
            float angle=((left?-4:10)+(left?-1:1)*(fire/2)*14+(flank?18:0))*PI/180;
            for(int rank=0;rank<3;rank++)
                Ring(p,flank?3:9,angle,LibrarySpeed(11+rank*3),Rice,1);
        }
    }

    // Pages turn every 50 frames, not every eight desktop beats. Round the
    // absolute times, so successive periods alternate between 8 and 9 beats.
    static int PageAt(int elapsed)
    {
        if(elapsed<0)return -1;
        int page=(elapsed*3+1)/25;
        return elapsed==(page*25+1)/3?page:-1;
    }

    // 11:19.4. A tight group of six volumes forms on the left. Each flash
    // produces paired beads on fifteen spokes, with two radii per pair.
    void GreenStacks(int t)
    {
        ReadOnlySpan<(int X,int Y,int Open)> books=[
            (116,31,0),(203,126,7),(36,142,13),(165,64,22),(145,74,30),(114,94,40)];
        for(int i=0;i<books.Length;i++)
        {
            var (x,y,open)=books[i];
            int age=t-open;
            if(age<0)continue;
            var p=LibraryPoint(x,y);
            int page=PageAt(age-4);
            if(!Mob(i,MobKind.GreenBook,p,age,15,page>=0))continue;
            if(age<4)Mark(p,4-age,6);
            if(page<0)continue;
            float angle=(5.5f+7*i+5*(page/2)+2*Sin(i+page))*PI/180;
            for(int pair=-1;pair<=1;pair+=2)
            for(int rank=0;rank<2;rank++)
                Ring(p,15,angle+pair*PI/45,LibrarySpeed(13.5f+rank*4.5f),Small,6);
        }
    }

    // 12:01–12:24.5. Two sequences of ten simultaneous triple rings.
    // After the second sequence only the last set of glyphs remains.
    void LaserStacks(int t)
    {
        if(t==0)placedGlyphs=0;
        if(t<188)
        {
            int page=PageAt(t-(t>=99?105:6));
            bool firing=page is >=0 and <10;
            for(int side=0;side<2;side++)
            {
                var p=LibraryPoint(side==0?48:336,96);
                if(!Mob(side,MobKind.RedBook,p,t,39,firing) || !firing)continue;
                float angle=((t>=99?4:-3.5f)-1.25f*page+side*.6f)*PI/180;
                for(int rank=0;rank<3;rank++)
                    Ring(p,32,angle,LibrarySpeed(12+rank*4.5f),Small,1);
            }
        }
        for(int i=0;i<LibraryLanes.Length;i++)LibraryLane(i,t);
    }

    // Three pairs per wave. In the replay a different fairy is shot down
    // before placing its glyph in each wave. Missing departure headings are
    // inferred from the surviving partner. Defeating a carrier after the
    // placement does not extinguish the independent glyph.
    static readonly (int Drop,int X,float Left,float Right)[] LibraryLanes=[
        (23,32,5.8f,-6.3f),(28,64,2.8f,4.9f),(34,128,-.7f,.7f),
        (122,48,6.1f,-.8f),(127,128,2.2f,-2.2f),(133,160,-5.6f,7.4f),
        (166,24,-3.3f,3.3f),(171,96,-3.8f,3.8f),(176,144,-4.9f,-2.1f)];
    int placedGlyphs;
    void LibraryLane(int i,int t)
    {
        var lane=LibraryLanes[i];
        int pair=i%3, age=t-lane.Drop, approach=8+pair*2;
        if(age < -approach || age>=56)return;
        for(int side=0;side<2;side++)
        {
            int id=i*2+side;
            float x=side==0?lane.X:384-lane.X;
            float y=pair switch {0=>60,1=>76,_=>96};
            float vx=side==0?lane.Left:lane.Right;
            float vy=Sqrt(11*11-vx*vx);
            // Descend at full speed, slow to a stop, then peel off on a
            // straight diagonal. The beam always stays at the drop point.
            var pos=age<=0 ? LibraryPoint(x,y-(age>=-4?age*age*1.4f:-age*11.5f-23.6f))
                           : LibraryPoint(x+age*vx,y+age*vy);
            if(pos.Y<=height+16 && pos.X>=-16 && pos.X<=width+16 &&
                Mob(10+id,MobKind.Fairy,pos,age+approach,2,age==0) && age==0)
                placedGlyphs|=1<<id;
            if((placedGlyphs&(1<<id))==0)continue;
            var p=LibraryPoint(x,y);
            Mob(40+id,MobKind.Glyph,p,age,0,age>=20);
            if(age<20)continue;
            if(age==20)
            {
                Ring(p,32,PI/12,LibrarySpeed(6),Arrow,9);
                Ring(p,32,PI/12+PI/32,LibrarySpeed(10.5f),Arrow,9);
            }
            Beam(p,Down,0,16*scale,age-20,10,26,ink:1,emitter:id);
        }
    }
}
