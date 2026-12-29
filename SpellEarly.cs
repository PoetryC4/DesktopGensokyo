using System.Numerics;
using static System.MathF;
using static Shot;

internal static partial class SpellBook
{
    private static SpellCard[] EarlyCards() =>
    [
        new(9,Figure.ScarletGensokyo,"「红色的幻想乡」",Post.Roving,"紫色大玉拖着红雾推出，红玉螺旋在内圈爆开",[Red,Rose,Purple,0x912ef0]),
        new(10,Figure.FragileWing,"咒弹「易碎之翼」",Post.Roving,"彩色晶翼拖出卷曲的长尾，在拐点碎成七色米雨",[Red,Amber,Yellow,Green,Aqua,Blue,Purple]),
        new(10,Figure.BarrageHeart,"「弹幕的心脏」",Post.High,"八颗心核随搏动推出，蔷薇色的米弹在相邻心核间交织",[Red,0xff99d2,Rose,White]),
        new(11,Figure.TableTurning,"怪符「桌灵转」",Post.Roving,"成簇的霜蓝鳞弹轮流偏转，向外拧成冰涡",[Blue,0x8196ff,White,Sky]),
        new(12,Figure.GuardianDance,"童符「护法天童乱舞」",Post.Roving,"分身沿折线换位，蓝红金三色鳞弹接力绽开",[Blue,Red,Yellow,Amber]),
        new(13,Figure.WhiteDolls,"白符「白垩的俄罗斯人偶」",Post.High,"两列人偶沿弧线布阵，先后绽放蓝白和红白米花",[0x7687ff,Red,White,0xa8a6dc]),
        new(15,Figure.Stygian,"骚葬「幽冥河畔」",Post.High,"三重奏的音阶从金到紫，交错光针穿过九股旋流",[Yellow,0xccee64,Green,Aqua,Sky,0x9497ff,0xec88ff]),
        new(18,Figure.KarmicSlash,"狱神剑「业风神闪斩」",Post.High,"半灵在两侧结出巨大蓝玉环，剑闪时转红并碎裂",[0x5248ff,0xbd45ff,Rose,Red]),
        new(21,Figure.LifeAndDeath,"结界「生与死的境界」",Post.High,"蓝米、紫珠、红色大玉依次加入，金青两束从间隙穿出",[0x8885ee,0xca77ec,Red,Yellow,Aqua]),
        new(21,Figure.DanmakuBarrier,"紫奥义「弹幕结界」",Post.Center,"两色鳞弹分段收拢，沿错位缝隙交替穿过结界",[0x7775ff,0xe540ff,Sky,Rose]),
        new(23,Figure.FireflyNight,"隐虫「永夜蛰居」",Post.Roving,"白点汇成弧线短暂停驻，化作青黄色萤火四散",[White,0xcbff58,0x76ffab,Yellow]),
        new(24,Figure.OwlCry,"声符「木菟的咆哮」",Post.Roving,"红色声波一圈圈扩散，外缘反向分出蓝色鳞弹",[Red,0xfe778c,Blue,Sky]),
        new(25,Figure.GensokyoLegend,"虚史「幻想乡传说」",Post.High,"三方使魔牵出交叉光线，赤色环弹由内向外扩散",[Red,Rose,0xff9477,White]),
        new(0,Figure.DragonSeal,"神技「八方龙杀阵」",Post.High,"红札八方回旋，白珠环追上符阵后散成红金两色",[Red,Yellow,White,0xff806e]),
        new(1,Figure.DoubleSpark,"恋心「二重火花」",Post.Roving,"两重光炮先后点亮，七色星弹从炮口向外铺开",[Red,0x7375ff,Green,Yellow,Aqua,Amber,Purple]),
        new(28,Figure.RisingGame,"苏生「苏生游戏」",Post.High,"蓝色珠格整列冻结后逐行苏醒，红色大玉沿螺旋压下",[Blue,Sky,Red,0xff8155]),
        new(29,Figure.BuddhistDiamond,"神宝「佛体的舍利子」",Post.High,"双层蓝色舍利向外放射冷光，红色小珠穿梭其中",[0x658bff,Sky,Red,0xff7ba4]),
        new(29,Figure.RadiantWorld,"「永夜返 -光明之世-」",Post.High,"蓝珠、青玉、星粒、红米和紫札轮番迸出，最终五色合流",[Blue,Aqua,Yellow,Red,0xe56fff]),
        new(25,Figure.ReturningBridge,"转世「一条归桥」",Post.High,"红蓝米链交出八瓣花，错开成桥，紫色大玉从缝中追至",[Rose,0x818aff,Purple,White])
    ];
}

internal sealed partial class PlayField
{
    private void EarlyPattern(int t)
    {
        switch(Card.Figure)
        {
            case Figure.ScarletGensokyo: EarlyScarlet(t); break;
            case Figure.FragileWing: EarlyWing(t); break;
            case Figure.BarrageHeart: EarlyHeart(t); break;
            case Figure.TableTurning: EarlyFrost(t); break;
            case Figure.GuardianDance: EarlyDance(t); break;
            case Figure.WhiteDolls: EarlyDolls(t); break;
            case Figure.Stygian: EarlyStygian(t); break;
            case Figure.KarmicSlash: EarlySlash(t); break;
            case Figure.LifeAndDeath: EarlyLife(t); break;
            case Figure.DanmakuBarrier: EarlyBoundary(t); break;
            case Figure.FireflyNight: EarlyFireflies(t); break;
            case Figure.OwlCry: EarlyCry(t); break;
            case Figure.GensokyoLegend: EarlyLegend(t); break;
            case Figure.DragonSeal: EarlyDragon(t); break;
            case Figure.DoubleSpark: EarlyDouble(t); break;
            case Figure.RisingGame: EarlyRevival(t); break;
            case Figure.BuddhistDiamond: EarlyDiamond(t); break;
            case Figure.RadiantWorld: EarlyRadiance(t); break;
            case Figure.ReturningBridge: EarlyBridge(t); break;
        }
    }

    void EarlyScarlet(int t)
    {
        int wave=t/24, beat=t%24;
        float axis=phase+wave*1.89f;
        if(beat==0)
            for(int i=0;i<18;i++)
            {
                float a=axis+i*Tau/18;
                Fire(source,a,22,Bubble,2+i%2,size:4);
                Fire(source,a,18,Small,0,bloom:3);
            }
        // A fast, regular rim separates from a knot of red pearls. Vary
        // both heading and speed on release so the knot unravels.
        if(beat<14)
            for(int i=0;i<11;i++)
            {
                float a=axis+beat*.125f+i*Tau/11;
                float skew=Sin(t*2.37f+i*4.17f);
                Fire(source,a,8+beat*.36f,Small,0,waitAt:12-beat/2,
                    then:Polar(a+.34f*skew,12+4*skew));
            }
        if(beat==17) Snipe(source,wave,5,.185f,18,Medium,1);
    }

    void EarlyWing(int t)
    {
        int wave=t/34, beat=t%34;
        // The path of the rainbow head curls independently from its
        // fragments. Two tails follow a common spine until the final split.
        if(beat<28)
            foreach(var target in LockOn(wave))
            {
                float axis=target.From(source);
                for(int part=0;part<2;part++)
                {
                    float age=beat+.5f*part;
                    float turn=age*.44f+(wave%2)*PI;
                    var p=source+Polar(axis,age*14*scale)+Polar(axis+turn,Min(52,age*9)*scale);
                    Fire(p,axis+turn,11,Rice,(beat*2+part)%7,hold:7,bloom:3,
                        then:Polar(axis+.94f*Sin(turn)+part*.32f,12),target:target.Id);
                }
            }
        if(t%2==0) Ring(source,9,phase+t*.17f,10,Rice,t/2,.012f);
        if(beat==28) Ring(source,21,phase-t*.23f,17,Crystal,wave+2);
    }

    void EarlyHeart(int t)
    {
        const int period=31;
        int age=t%period;
        float twist=t/period%2*PI/8;
        // Each leading sphere leaves two curved trails. Paired trails
        // nearly meet between the eight spokes, then peel apart.
        for(int i=0;i<8;i++)
        {
            float a=Down+twist+i*Tau/8;
            if(age==0) Fire(source,a,19,Heart,0,bloom:3,size:6);
            if(age<10)
            {
                var p=source+Polar(a,19*age*scale);
                for(int sign=-1;sign<=1;sign+=2)
                    Fire(p,a+sign*(.21f+.171f*age),13,Rice,1,spin:-sign*.043f);
            }
            if(age==13)
                Fan(source,3,a+PI/8,.065f,17,Rice,2);
        }
    }

    void EarlyFrost(int t)
    {
        int side=t/22%2==0?1:-1;
        if(t%3!=0)return;
        for(int i=0;i<9;i++)
        {
            float a=phase+i*Tau/9+side*(t%22)*.127f;
            for(int j=-1;j<=1;j++)
                Fire(source,a+j*.06f,12+2*j,Scale,j==1?0:1,
                    spin:side*.018f, waitAt:10,then:Polar(a+j*.21f,10+2*j));
        }
    }

    void EarlyDance(int t)
    {
        int wave=t/16, beat=t%16;
        ReadOnlySpan<float> x=[.69f,.35f,.55f,.29f,.64f,.42f];
        var p=At(x[wave%x.Length],.26f+.13f*(wave%3));
        if(beat==0)
        {
            var v=(p-source)/(6*scale);
            Fire(source,Atan2(v.Y,v.X),v.Length(),Large,wave,lifetime:6,bloom:3);
        }
        Mark(p,6-beat,wave);
        if(beat is >=6 and <=11)
            Ring(p,12,phase+wave*.27f+(wave%2==0?1:-1)*(beat-6)*.126f,
                12+(beat-6)*1.13f,Scale,wave);
        if(beat==8) Snipe(p,wave,3,.16f,17,Scale,wave+1);
    }

    void EarlyDolls(int t)
    {
        int wave=t/31, beat=t%31;
        // Two rows of puppets bloom at staggered positions along an arc.
        for(int row=0;row<2;row++)
        for(int i=0;i<6;i++)
        {
            float x=(i+.5f+row*.25f)/6.25f;
            var p=At(x,.21f+row*.15f+.13f*Sin(phase+wave*1.31f+x*Tau));
            int age=beat-(row*10+i);
            if(age==0)
                Fire(p,0,0,Shot.Doll,2,hold:12,bloom:3,lifetime:12);
            if(age is 5 or 6 or 7)
                Ring(p,6,phase+wave*.41f+i*.61f+age*.052f,10+(age-5)*2,Rice,row);
        }
        if(beat is 0 or 14)
            Snipe(source,2*wave+beat/14,1,0,16,Large,beat/14);
    }

    void EarlyStygian(int t)
    {
        int ink=Math.Min(6,t/18);
        float angle=phase+.133f*t+.54f*Sin(t*.088f);
        for(int i=0;i<9;i++)
            Fire(source,angle+i*Tau/9,14+1.8f*Sin(.21f*t),Rice,ink,.019f,size:1);
        if(t%3==0)
            Ring(source,9,angle-.18f,12,Rice,ink,.019f);
        if(t%18==0)
            for(int side=-1;side<=1;side+=2)
            {
                var p=At(.5f+side*(.2f+.045f*Cos(t*.11f)),.34f+.11f*Sin(t*.14f));
                foreach(var target in LockOn(t/18))
                    for(int j=0;j<6;j++)
                        Fire(p,target.From(p),23-j*2,Needle,4,hold:3,bloom:3,
                            size:2,target:target.Id);
            }
    }

    void EarlySlash(int t)
    {
        // The half-phantom suspends rings above alternating flanks.
        // The cut crosses each ring and sends shards in two directions.
        int age=t%34, wave=t/34;
        int side=wave%2==0?1:-1;
        var p=At(.5f+.21f*side,.16f);
        if(age is 0 or 5)
            for(int i=0;i<28;i++)
            {
                float a=phase+i*Tau/28;
                Fire(p,a,14,Bubble,0,waitAt:10-age,hold:5,
                    then:Polar(a+.24f*side,16),releaseInk:1,lifetime:18-age,bloom:3);
            }
        if(age is >=10 and <16)
            Mark(p+Polar(Down,130*scale),16-age,1);
        if(age==16)
        {
            for(int i=0;i<37;i++)
            {
                float a=phase+i*Tau/37;
                var q=p+Polar(a,136*scale);
                float split=.55f*Sin(2*a+wave);
                for(int j=-2;j<=2;j++)
                    Fire(q,a+split+j*.083f,11+j*2,Small,j<0?1:3,bloom:2);
            }
            Snipe(p,wave,5,.17f,21,Knife,2,2);
        }
    }

    void EarlyLife(int t)
    {
        // The Phantasm pattern accumulates layers in a fixed order.
        if(t%3==0) Ring(source,16,phase+.024f*t,13,Rice,0);
        if(t>=21 && t%4==1) Ring(source,12,phase-.048f*t,10,Small,1);
        if(t>=40 && t%12==4) Ring(source,16,phase-t*.051f,17,Bubble,2,size:2);
        if(t>=72 && t%3==0)
            for(int i=0;i<5;i++)
            {
                float a=phase+t*.14f+i*Tau/5;
                Fire(source,a,13,Medium,3);
                if(t>=97) Fire(source,-a,16,Medium,4);
            }
    }

    void EarlyBoundary(int t)
    {
        int stage=t/31, age=t%31;
        if(age is not (0 or 9 or 18))return;
        int ring=age/9;
        // Two opposing groups of shutters. Change the number of openings,
        // angle and inward offset at every seam rather than aiming at guests.
        float radius=Min(width*.46f,height*.45f);
        int gates=4+stage*2;
        int dots=Math.Max(6,104/gates);
        for(int gate=0;gate<gates;gate++)
        {
            int sign=gate%2==0?1:-1;
            float bias=phase+stage*.48f+ring*.34f+gate*Tau/gates;
            for(int i=0;i<dots;i++)
            {
                float u=(i+.5f)/dots-.5f;
                float a=bias+u*.79f*Tau/gates;
                float r=radius*(.95f+.048f*Sin(u*Tau*2+stage));
                var p=source+Polar(a,r);
                float bend=sign*(.09f+stage*.035f)+.35f*u;
                int travel=24-4*ring;
                var v=(source-p+Polar(a+Down,bend*r))/(scale*travel);
                Fire(p,Atan2(v.Y,v.X),v.Length(),Scale,gate%2,
                    waitAt:travel-5,hold:2,then:Polar(a+PI+sign*.58f,15),
                    bloom:5,lifetime:travel+13);
            }
        }
    }

    void EarlyFireflies(int t)
    {
        int age=t%33, wave=t/33;
        if(age>=19)return;
        for(int i=0;i<8;i++)
        {
            float a=phase+i*Tau/8+age*.134f+wave*.41f;
            float twist=Sin(i*2.9f+age*1.71f);
            Fire(source,a,16,Pellet,0,spin:.013f,waitAt:17-age/2,hold:5,
                then:Polar(a+twist*1.24f,11+twist*3),releaseInk:1+i%3);
            if(age%2==0)
                Fire(source,a,14,Rice,1+i%2,waitAt:18-age/2,hold:4,
                    then:Polar(a-.85f*twist,13));
        }
    }

    void EarlyCry(int t)
    {
        int wave=t/23, age=t%23;
        if(age is not (0 or 5 or 10))return;
        var p=source+Polar(phase+wave*2.4f,(10-age)*7*scale);
        int n=age==5?42:36;
        for(int i=0;i<n;i++)
        {
            float a=phase+i*Tau/n;
            Fire(p,a,13,Scale,age==5?1:0,waitAt:17,then:Polar(a+.25f,15));
            if(age==0)
                Fire(p,a,12,Scale,0,waitAt:16,then:Polar(a-.31f,18),releaseInk:2);
        }
    }

    void EarlyLegend(int t)
    {
        int age=t%32, wave=t/32;
        // Three pairs of converging rays pivot on the familiars, leaving
        // gaps between the moving intersections.
        for(int i=0;i<3;i++)
        {
            float baseAngle=Down+Tau*i/3;
            var p=source+Polar(baseAngle,118*scale);
            if(age==0) Fire(p,0,0,Large,3,hold:26,bloom:5,lifetime:26);
            if(age>=28)continue;
            for(int side=-1;side<=1;side+=2)
            {
                float velocity=side*(wave%2==0?.027f:-.027f);
                float angle=baseAngle+PI+side*PI/6+velocity*(Math.Clamp(age-8,0,16)-8);
                Beam(p,angle,age is >=8 and <24?velocity:0,3.5f*scale,age,8,17,ink:1);
            }
        }
        if(age is 0 or 4 or 12 or 16)
            Ring(source,38,phase+.18f*wave+.073f*age,13,Scale,0);
        if(age==10)
            for(int i=0;i<3;i++) Ring(source+Polar(Down+Tau*i/3,118*scale),12,
                phase+i*1.3f,19,Needle,2);
    }

    void EarlyDragon(int t)
    {
        for(int i=0;i<8;i++)
        {
            float a=phase+i*Tau/8+.147f*t;
            Fire(source,a,12,Talisman,0,.014f,
                waitAt:17,then:Polar(a+Sin(t*1.9f+i)*.62f,11+i%4),releaseInk:i%2);
        }
        if(t%23 is 0 or 2)
        {
            for(int i=0;i<48;i++)
            {
                float a=phase+i*Tau/48+t*.013f;
                Fire(source,a,19,Small,2,waitAt:13,then:Polar(a+.13f*Cos(i*3.1f),14),
                    releaseInk:i%2);
            }
        }
    }

    void EarlyDouble(int t)
    {
        int age=t%44;
        if(age<37)
        {
            var targets=LockOn(t/44);
            float radius=(targets.Length>1?44:68)*scale;
            foreach(var target in targets)
            {
                float angle=target.From(source);
                for(int side=-1;side<=1;side+=2)
                {
                    int warning=side<0?8:14;
                    // Each pair shares a single lock. The second trace
                    // opens later, with an overlapping bright waist.
                    Beam(source,angle+side*.066f,0,radius,age,warning,20,
                        target:target.Id,ink:side<0?0:1);
                }
            }
        }
        if(age%3==0 && age<=30)
        {
            int row=age/3;
            Ring(source,20,phase+row*.076f,13+row%3,Star,row%7,size:2);
            if(age%6==0)
                Fire(source,0,0,Large,row%3,hold:6,bloom:2,lifetime:6,size:6);
        }
    }

    void EarlyRevival(int t)
    {
        int age=t%47;
        // A stationary blue lattice reawakens row by row. Every other
        // tile leaves a corridor instead of enclosing a single guest.
        if(age==0)
        {
            for(int row=0;row<8;row++)
            for(int col=-7;col<=7;col++)
            {
                if(Abs(col)+Abs(row-4)>9 || (col+row+9)%5==0)continue;
                var p=At(.5f+col*.041f,.38f+row*.053f);
                float a=Down+.17f*Sin(col+phase)+.23f*row;
                Fire(p,a,10,Small,0,hold:13+row*2,then:Polar(a,10+row*.55f),
                    bloom:9,releaseInk:col%2==0?0:1,lifetime:72);
            }
        }
        if(age is >=8 and <=39 && age%2==0)
            for(int i=0;i<8;i++)
            {
                float a=phase+.116f*t+i*Tau/8;
                Fire(source,a,14+(age%3),i%3==0?Bubble:Medium,2,spin:-.017f,size:2);
                Fire(source,a+.15f,12,Small,3,spin:-.017f);
            }
    }

    void EarlyDiamond(int t)
    {
        int age=t%42;
        // Two offset semicircles of beads, each lighting its own ray.
        for(int i=-4;i<=4;i++)
        {
            int row=i&1;
            float turn=Cos(t/42*PI)*.09f;
            float a=Down+i*.33f+turn;
            var p=source+Polar(a,(row==0?150:84)*scale);
            if(age==0)Fire(p,a,0,Medium,row,bloom:5,hold:34,lifetime:34);
            if(age<37)
                Beam(p,a+.11f*(row==0?1:-1),0,3.6f*scale,age,9+row*4,21,
                    moon:true,ink:row);
        }
        if(t%3==0)
            for(int j=0;j<12;j++)
            {
                float a=phase+j*Tau/12+.41f*Sin(j*1.24f+t*.2f);
                Fire(source,a,12+j%4,Small,2+j%2,.034f*Sin(phase+j));
            }
    }

    void EarlyRadiance(int t)
    {
        ReadOnlySpan<Shot> shapes=[Small,Medium,Star,Rice,Talisman];
        int section=t/21;
        if(t%2!=0)return;
        int n=section<5?16:19;
        for(int i=0;i<n;i++)
        {
            int ink=section<5?section:(i+t/2)%5;
            float a=phase+i*Tau/n+.16f*section+.32f*Sin(t*.21f+i*.7f);
            float d=Sin(phase+i*2.38f+t*1.95f);
            Fire(source,a,13+d*5,shapes[ink],ink,.012f*d,size:ink==1?2:0);
        }
        if(t%10==0) Fire(source,0,0,Large,section%5,hold:9,bloom:3,lifetime:9,size:8);
    }

    void EarlyBridge(int t)
    {
        int age=t%32, wave=t/32;
        // Eight ribbon pairs start together. Opposite hands of rotation
        // open the petals and split the outward chains into shorter arches.
        if(age<16)
            for(int i=0;i<8;i++)
            for(int side=-1;side<=1;side+=2)
            {
                float a=Down+i*Tau/8+side*.049f*age+wave*.32f;
                Fire(source,a,16,Rice,side<0?0:1,spin:side*.048f,
                    waitAt:15,then:Polar(a-side*.28f,15));
            }
        if(wave>0 && age==19)Snipe(source,wave,1,0,14,Bubble,2,4);
    }
}
