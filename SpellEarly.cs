using System.Numerics;
using static System.MathF;
using static Shot;

internal static partial class SpellBook
{
    private static SpellCard[] EarlyCards() =>
    [
        new(9,Figure.ScarletGensokyo,"「红色的幻想乡」",Post.Roving,"紫大玉先展开外轮，红色小玉从团簇里旋开，前一波未尽下一波再起",[Red,Rose,Purple,0x912ef0]),
        new(10,Figure.FragileWing,"咒弹「易碎之翼」",Post.Roving,"沿卷曲的彩带向目标落下，轨迹上留下的七色米弹依次脱离",[Red,Amber,Yellow,Green,Aqua,Blue,Purple]),
        new(10,Figure.BarrageHeart,"「弹幕的心脏」",Post.High,"成对的红色心核向外分离，反向弯曲的粉色弹链在瓣间交错",[Red,0xff99d2,Rose,White]),
        new(11,Figure.TableTurning,"怪符「桌灵转」",Post.Roving,"霜蓝鳞弹从偏心小涡向外卷，前后两圈交替换向",[Blue,0x8196ff,White,Sky]),
        new(12,Figure.GuardianDance,"童符「护法天童乱舞」",Post.High,"分身沿折线疾行，蓝、红、黄鳞弹沿路展开，回中绽开橙色螺旋",[Blue,Red,Yellow,Amber]),
        new(13,Figure.WhiteDolls,"白符「白垩的俄罗斯人偶」",Post.High,"方阵中飞出小人偶，沿弧线依次定点，放出成束的蓝白、红白六瓣花",[0x7687ff,Red,White,0xa8a6dc]),
        new(15,Figure.Stygian,"骚葬「幽冥河畔」",Post.High,"主旋律先展开八股旋流，色调由金转紫，两侧副机穿插交叉光针",[Yellow,0xccee64,Green,Aqua,Sky,0x9497ff,0xec88ff]),
        new(18,Figure.KarmicSlash,"狱神剑「业风神闪斩」",Post.High,"上方半灵铺开多重蓝玉弧，横斩过后每颗大玉从原位碎成红紫珠群",[0x5248ff,0xbd45ff,Rose,Red]),
        new(21,Figure.LifeAndDeath,"结界「生与死的境界」",Post.High,"蓝米旋出，紫珠排成短列，成对红玉套环，末段金青两股从两侧卷出",[0x8885ee,0xca77ec,Red,Yellow,Aqua]),
        new(21,Figure.DanmakuBarrier,"紫奥义「弹幕结界」",Post.Center,"蓝紫两色分段向内收拢，弧墙、碎段和交错长环逐幕变换",[0x7775ff,0xe540ff,Sky,Rose]),
        new(23,Figure.FireflyNight,"隐虫「永夜蛰居」",Post.High,"白点卷成弧链，先后在弧上分解为青黄两色的萤火",[White,0xcbff58,0x76ffab,Yellow]),
        new(24,Figure.OwlCry,"声符「木菟的咆哮」",Post.Roving,"两道红色声波沿圆周逐段闭合，外层变蓝，前后波心错位",[Red,0xfe778c,Blue,Sky]),
        new(25,Figure.GensokyoLegend,"虚史「幻想乡传说」",Post.High,"三处光源先架起交叉光阵，再分束展开，赤色环弹从内圈压出",[Red,Rose,0xff9477,White]),
        new(0,Figure.DragonSeal,"神技「八方龙杀阵」",Post.High,"八方红札卷曲放射，外缘散成红金符札，白珠环间歇追出",[Red,Yellow,White,0xff806e]),
        new(1,Figure.DoubleSpark,"恋心「二重火花」",Post.High,"两道光炮同时张开成扇，炮口变色，光柱消退后星环仍持续涌出",[Red,0x7375ff,Green,Yellow,Aqua,Amber,Purple]),
        new(28,Figure.RisingGame,"苏生「苏生游戏」",Post.High,"蓝色方格分批在下方凝聚，珠格与上方的红色大小玉螺旋重叠",[Blue,Sky,Red,0xff8155]),
        new(29,Figure.BuddhistDiamond,"神宝「佛体的舍利子」",Post.High,"两圈蓝色舍利逐层亮起，射出疏密相间的光线，红色珠群随后涌出",[0x658bff,Sky,Red,0xff7ba4]),
        new(29,Figure.RadiantWorld,"「永夜返 -光明之世-」",Post.High,"蓝珠、青玉、绿粒、黄星、红米、紫札接力，末段六色同拍合流",[Blue,Aqua,0xadff65,Yellow,Red,0xe56fff]),
        new(25,Figure.ReturningBridge,"转世「一条归桥」",Post.High,"红蓝链向两侧弯成花瓣，断开为短弧，随后追加紫色大玉狙击",[Rose,0x818aff,Purple,White])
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
        int wave=t/26, beat=t%26;
        float axis=phase+wave*1.89f;
        if (beat is 0 or 2)
            Ring(source,18,axis+.03f*beat,23-beat,Bubble,2+beat/2,size:6);
        // A densely wound red core follows the leading purple rim. Release
        // the slowest strands before the fast ones have cleared the field.
        if (beat>=17) return;
        for (int i=0;i<16;i++)
        {
            float a=axis+beat*.077f+i*Tau/16;
            float skew=Sin((wave*37+beat)*2.37f+i*4.17f);
            Fire(source,a,10+2*Sin(i*.78f+beat*.18f),Small,0,waitAt:12-beat/2,
                then:Polar(a+.38f*skew,12+4*skew),size:1);
        }
    }

    Vector2 wingOrigin;
    void EarlyWing(int t)
    {
        int wave=t/32, beat=t%32;
        if (beat==0)
        {
            wingOrigin=source;
            for (int i=0;i<42;i++)
            {
                float a=phase+i*Tau/42;
                Fire(source,a,15,Rice,i,waitAt:6,hold:6+i/7,then:Polar(a+.42f,11));
            }
        }
        if (beat>=21) return;
        foreach (var target in LockOn(wave))
        {
            var origin=wingOrigin;
            var axis=target.From(origin);
            var goal=target.Position;
            // Trace the same corkscrew with both the luminous head and its
            // beads. Free each bead a few beats after the head has gone by.
            Vector2 Head(float age)
            {
                // Ease the lateral excursion down to zero at the locked
                // point. A close or edge-hugging guest still gets a full
                // ribbon, without planting any beads outside the desktop.
                var p=Vector2.Lerp(origin,goal,age/21);
                float margin=Min(Min(p.X,p.Y),Min(width-p.X,height-p.Y));
                float side=Sin(age*.55f)*Min(Min(age,21-age)*11*scale,Min(62*scale,margin));
                return p+Polar(axis+Down,side);
            }
            if(beat==0)
                Fire(origin,axis,0,Medium,wave,target:target.Id,lifetime:21,size:3,path:k=>Head(k));
            for (int step=0;step<4;step++)
            {
                float age=beat+.25f*step;
                var p=Head(age);
                float heading=axis+phase+age*.79f;
                Fire(p,heading,0,Rice,beat*4+step,hold:6,
                    then:Polar(heading,10+2*Cos(age)),target:target.Id);
            }
        }
    }

    void EarlyHeart(int t)
    {
        // In the recording each tip is a pair. The lobes open, cross the
        // neighbouring trails and leave a clean split down the middle.
        int age=t%42, wave=t/42;
        if(age is >=8 and <21 && age%2==0)
        {
            float a=wave*.53f+age*.17f;
            Ring(source,18,a,11+age*.17f,Rice,1,spin:.026f);
        }
        if (age!=0) return;
        int arms=wave%2==0?6:8;
        var center=source;
        for (int i=0;i<arms;i++)
        for (int side=-1;side<=1;side+=2)
        {
            float a=Down+i*Tau/arms, hand=side;
            Vector2 Trail(float beats)
            {
                float reach=beats*17;
                float spread=Min(1,beats/8f)*(19+74*(1-Cos(beats*.245f)));
                return center+(Polar(a,reach)+Polar(a+hand*Down,spread))*scale;
            }
            Fire(center,a,0,Heart,0,size:4,path:k=>Trail(k));
            for(int j=1;j<=16;j++)
            {
                float lag=j*.80f;
                Fire(center,a,0,Rice,1,size:1,path:k=>
                {
                    float d=Max(0,k-lag);
                    // The chain stays attached initially, then fans out.
                    float free=Max(0,k-24);
                    return Trail(d)+Polar(a+hand*.82f,free*scale*(2+3*Sin(lag)));
                });
            }
        }
    }

    void EarlyFrost(int t)
    {
        int age=t%23, wave=t/23;
        if (age>=17) return;
        int side=wave%2==0?1:-1;
        // Each whorl starts at its own displaced pivot. The following
        // whorl turns against it while the older scales continue outward.
        var pivot=source+Polar(phase+wave*2.40f,52*scale);
        for(int i=0;i<6;i++)
        {
            float a=phase+i*Tau/6+side*age*.155f;
            var p=pivot+Polar(a,39*scale);
            Ring(p,3,a+.59f*side,12+2*Sin(age*.33f),Scale,i%2,side*.012f);
        }
    }

    // Extended positions are reserved for the moving afterimage. Keeping
    // the caster's own centre in its safe band preserves runner clearance.
    internal Vector2 DancePoint(float t)
    {
        ReadOnlySpan<Vector2> points=[new(.5f,.26f),new(.86f,.22f),new(.13f,.83f),
            new(.82f,.80f),new(.14f,.27f),new(.5f,.51f),new(.5f,.26f)];
        int phaseIndex=Math.Clamp((int)t/8,0,5);
        Vector2 p=Vector2.Lerp(points[phaseIndex],points[phaseIndex+1],
            Math.Clamp((t-phaseIndex*8)/8,0,1));
        return At(p.X,p.Y);
    }
    void EarlyDance(int t)
    {
        int age=t%52;
        var p=DancePoint(age);
        if (age<40)
        {
            int color=age<16 ? 0 : age<26 ? 1 : 2;
            float axis=phase+age*.38f;
            // Start outside the silhouette so the moving dancer remains visible.
            for(int i=0;i<10;i++)
            {
                float a=axis+i*Tau/10;
                Fire(p+Polar(a,15),a,9,Scale,color);
                if(age%2==0) Fire(p+Polar(a+.10f,15),a+.1f,12,Scale,color);
            }
        }
        else if (age<47)
            Ring(DancePoint(40),16,phase+(age-40)*.12f,10+(age-40)*1.7f,Scale,3);
    }

    void EarlyDolls(int t)
    {
        // Square seals travel out from Alice before the puppets fire.
        // The next colour starts at the opposite side of the work area.
        int wave=t/25, beat=t%25, row=wave%2;
        if (wave>=5) return;
        for (int i=0;i<10;i++)
        {
            int age=beat-i;
            if (age<0 || age>16) continue;
            float x=(i+.6f)/10.2f;
            if (row!=0) x=1-x;
            float y=.25f+.09f*Sin(x*Tau*1.1f+wave*1.5f)+.21f*Square(i/9f)+.126f*(i%2);
            var p=At(x,y);
            if (age==0)
            {
                var origin=source;
                float bend=(row==0?-1:1)*Min(90*scale,height*.12f);
                Fire(origin,0,0,Shot.Doll,row,lifetime:16,size:3,path:k=>
                {
                    float u=Min(1,k/8f);
                    return Vector2.Lerp(origin,p,u)+new Vector2(0,bend*4*u*(1-u));
                });
            }
            if (age==10 || age==13 && i%2==0)
            {
                // Three grains form a tight petal, not three concentric
                // wheels. Vary the petal's direction for each new doll.
                float axis=phase+wave*.31f+i*.67f+(age-10)*.053f;
                for(int n=-1;n<=1;n++)
                    Ring(p,6,axis+n*.047f,12+n*.7f,Rice,row,size:1);
            }
        }
        static float Square(float x)=>x*x;
    }

    internal Vector2 Musician(int side,int age)
    {
        float a=.11f*age;
        return At(.5f+side*(.26f+.10f*Cos(a)),.35f+.16f*Sin(a+side*.38f));
    }

    void EarlyStygian(int t)
    {
        int ink=Math.Min(6,t/19);
        // Eight straight spokes first, then eight curved ones. The two
        // accompanying sisters keep playing through each colour change.
        int u=Math.Max(0,t-4);
        float angle=.112f*u+.52f*Sin(u*.132f);
        Ring(source,8,angle,15,Rice,ink,size:1);
        Ring(source,8,angle+.040f,12,Rice,ink,size:1);
        if(t%14==9)
            for(int side=-1;side<=1;side+=2)
            {
                var p=Musician(side,t);
                foreach(var target in LockOn(t/14))
                    for(int j=0;j<6;j++)
                        Fire(p,target.From(p),26-j*2,Needle,4,hold:3,bloom:3,
                            size:2,target:target.Id);
            }
    }

    void EarlySlash(int t)
    {
        int age=t%36, wave=t/36;
        var point=At(wave%2==0?.72f:.28f,.04f);
        if (age is 0 or 7 or 14)
            Ring(point,32,phase+.27f*wave+age*.041f,16,Bubble,0,size:7);
        if (age!=23) return;
        // Cut only the blue spheres which actually survived on screen.
        // Do not invent an independent shard ring around a fixed radius.
        int n=0;
        for(int i=bullets.Count-1;i>=0;i--)
        {
            var b=bullets[i];
            if(b.Style!=Bubble) continue;
            var p=b.Pos;
            bullets.RemoveAt(i);
            int ink=p.X<point.X ? 1 : 3;
            for (int j=0;j<7;j++)
            {
                float a=phase+n*2.39f+j*Tau/7;
                Fire(p,a,9+4*Sin(n*1.61f+j),Small,ink,bloom:2,size:1);
            }
            n++;
        }
    }

    void EarlyLife(int t)
    {
        // Each layer keeps its own launch phase. The outer red pairs
        // share a radius, while the late streams curl in opposite hands.
        if(t%2==0)
            Ring(source,12,phase+.018f*t,13,Rice,0);
        if(t>=22 && (t-22)%11 is 0 or 1 or 2)
            Ring(source,28,phase-.073f*((t-22)/11),13,Small,1);
        if(t>=42 && (t-42)%14==0)
            for(int side=-1;side<=1;side+=2)
                Ring(source,16,phase-.027f*t+side*.044f,16,Bubble,2,size:5);
        if(t>=77)
        {
            float a=phase+t*.133f;
            for(int j=-2;j<=2;j++)
            {
                Fire(source,a+.112f*j,16,Medium,3);
                if(t>=96) Fire(source,a+PI+.112f*j,16,Medium,4);
            }
        }
    }

    void EarlyBoundary(int t)
    {
        // Five closures, not five copies of a wavy ring. Early arcs leave
        // broad doors. Short shutters follow, then long interlocking walls.
        int stage=t/27, age=t%27;
        if (age%6!=0 || age>18) return;
        int ring=age/6;
        int gates=stage switch { 0=>4, 1=>6, 2=>18, 3=>14, _=>2 };
        int dots=Math.Max(5,108/gates);
        float radius=Min(width*.48f,height*.465f);
        float fill=stage switch { 0=>.81f, 1=>.73f, 2=>.51f, 3=>.63f, _=>.94f };
        var center=source;
        for(int gate=0;gate<gates;gate++)
        {
            int sign=gate%2==0?1:-1;
            float bias=phase+stage*.48f+ring*(stage==4?.88f:.30f)+gate*Tau/gates;
            for(int i=0;i<dots;i++)
            {
                float u=(i+.5f)/dots-.5f;
                float a=bias+u*fill*Tau/gates;
                float bend=stage switch
                {
                    0=>.04f*sign,
                    1=>.43f*u*sign,
                    2=>.22f*sign,
                    3=>.31f*sign+.13f*Sin(u*Tau),
                    _=>.49f*u
                };
                var p=center+Polar(a,radius);
                int travel=24;
                Fire(p,a+PI,0,Scale,(gate+ring)%2,bloom:3,lifetime:travel,path:k=>
                {
                    float f=k/(float)travel;
                    return center+Polar(a+f*bend,radius*(1-f*.84f));
                });
            }
        }
    }

    void EarlyFireflies(int t)
    {
        int age=t%35, wave=t/35;
        if(age<16)
        {
            for(int i=0;i<8;i++)
            for(int j=0;j<2;j++)
            {
                float u=age+.5f*j;
                float a=phase+(i/2)*Tau/4-u*.085f+wave*.41f+(i%2)*.12f;
                float r=(25-u)*(i%2==0?16:10)*scale;
                var origin=source;
                Fire(origin,a,0,Pellet,0,size:1,path:k=>
                {
                    float f=Min(1,k/(25-u));
                    return origin+Polar(a+(1-f)*.68f,r*f);
                });
            }
        }
        if (age<23) return;
        // Start the breakup at successive points of the spiral, emitting
        // actual green or yellow grains at each white point's last location.
        for (int i=bullets.Count-1;i>=0;i--)
        {
            if (bullets[i].Style!=Pellet || age<31 && (i+wave)%4!=age%4) continue;
            var p=bullets[i].Pos;
            bullets.RemoveAt(i);
            float a=Atan2(p.Y-source.Y,p.X-source.X)+Sin(i*2.37f+age)*1.14f;
            Fire(p,a,12+3*Cos(i),Rice,1+i%3,size:1);
        }
    }

    void EarlyCry(int t)
    {
        // Roll two concentric arcs closed from one edge, then release the
        // paired scales in opposite tangential directions as the rings expand.
        int wave=t/22, age=t%22;
        if (age>=12) return;
        var center=perch+Polar(wave*2.4f,Min(72*scale,height*.12f));
        for(int row=0;row<2;row++)
        for(int i=0;i<5;i++)
        {
            int index=age*5+i;
            float a=PI-index*Tau/60;
            float radius=(row==0?172:111)*scale;
            var p=center+Polar(a,radius);
            int wait=12-age;
            Fire(p,a,0,Scale,0,hold:wait,then:Polar(a+.22f,12));
            Fire(p,a,0,Scale,0,hold:wait+age/3,then:Polar(a-.28f,16),releaseInk:2);
        }
    }

    void EarlyLegend(int t)
    {
        int age=t%38, wave=t/38;
        // The rays initially coincide. The Y junctions point up and
        // diagonally down, with a separate horizontal line below them.
        for(int node=-1;node<=1;node++)
        {
            var p=source+new Vector2(node*201,node==0 ? 174 : 0)*scale;
            if(age==0) Fire(p,0,0,Large,3,hold:33,bloom:5,lifetime:33);
            if(age>=34) continue;
            int arms=node==0?2:3;
            for(int i=0;i<arms;i++)
            {
                float a=(node==0?0:-Down)+i*Tau/arms;
                if(age==0)
                    Fire(p+Polar(a+PI,48*scale),0,0,Medium,3,hold:16,bloom:3,lifetime:16);
                for(int j=-1;j<=1;j++)
                {
                    float rate=(wave%2==0?1:-1)*(.004f*node+.021f*j);
                    float turn=Math.Clamp(age-12,0,17)*rate;
                    Beam(p,a+turn,age is >=12 and <29?rate:0,2.7f*scale,age,8,23,ink:1);
                }
            }
        }
        if(age is 16 or 18 or 20)
            Ring(source,44,phase+.29f*wave+.028f*age,20-(age-16)*.75f,Small,0,size:1);
    }

    void EarlyDragon(int t)
    {
        for(int i=0;i<8;i++)
        {
            float a=phase+i*Tau/8+.152f*t;
            Fire(source,a,13,Talisman,0,.014f,waitAt:14,
                then:Polar(a+Sin(t*1.9f+i)*.62f,11+i%4),releaseInk:i%2);
        }
        // The first red wheel gets a head start. Closely spaced white
        // fronts run through it before separating into red/gold beads.
        int age=t%25;
        if(age is 13 or 15 or 17)
            for(int i=0;i<52;i++)
            {
                float a=phase+i*Tau/52+t*.013f;
                Fire(source,a,22,Small,2,waitAt:12,then:Polar(a+.23f*Cos(i*3.1f),14+i%4),
                    releaseInk:i%2);
            }
    }

    void EarlyDouble(int t)
    {
        int age=t%44, wave=t/44;
        float axis=Down+.20f*Sin(wave*PI*.5f);
        if(age<34 && wave<3)
            for(int side=-1;side<=1;side+=2)
                Beam(source,axis+side*.175f,0,119*scale,age,8,23);
        // Both barrels share the same ignition. The stars begin later
        // and keep pouring out while the two light columns collapse.
        if(age%4==0 && wave<3)
        {
            int row=age/4;
            Fire(source,0,0,Large,row%4,hold:4,lifetime:4,size:9);
        }
        if(t>=10 && t%3==1)
        {
            int row=(t-10)/3;
            Ring(source,24,phase+row*.068f,13+row%3,Star,row%4,size:2);
        }
    }

    void EarlyRevival(int t)
    {
        // The blue lattice rekindles in place. Brighten neighbouring
        // rows at different times instead of dropping the whole board.
        int age=t%42;
        if(age<13 && t<126)
        {
            int row=age-6;
            for(int col=-7;col<=7;col++)
            {
                if(Abs(col)+Abs(row)>9 || (col+row+14)%6==0) continue;
                var p=At(.5f+col*.036f+.018f*(row&1),.634f+row*.045f);
                int ink=(col+row+t/42)&1;
                Fire(p,0,0,Small,ink,hold:37,bloom:6,lifetime:37,size:1);
            }
        }
        if(t<17 || (t-17)%2!=0) return;
        int n=(t-17)/2;
        for(int i=0;i<9;i++)
        {
            float a=phase+.205f*n+i*Tau/9;
            bool big=n%6==0;
            Fire(source,a,big?19:15,big?Bubble:Medium,2,spin:-.022f,size:big?7:1);
            Fire(source,a+.13f,13,Small,3,spin:-.022f);
        }
    }

    void EarlyDiamond(int t)
    {
        if(t>=132) return;
        int age=t%44;
        for(int row=0;row<2;row++)
        {
            int half=row==0?4:6;
            int step=age-4*row;
            if(step<0) continue;
            for(int i=-half;i<=half;i++)
            {
                float a=Down+i*Down/half;
                var p=source+Polar(a,(row==0?115:195)*scale);
                if(step==0) Fire(p,a,0,Medium,row,bloom:5,hold:38,lifetime:38);
                // Outer beams radiate through the row of pearls while
                // the inner beams bracket the gaps on alternating waves.
                float bias=row==0?.083f*Cos(t/44*PI):0;
                if(step<33)
                    Beam(p,a+bias,0,3.3f*scale,step,10,20,moon:true,ink:row);
            }
        }
        if(age>=21 && age%3==0)
            for(int j=0;j<14;j++)
            {
                float a=phase+j*Tau/14+.41f*Sin(j*1.24f+t*.2f);
                Fire(source,a,12+j%4,Small,2+j%2,.024f*Sin(phase+j));
            }
    }

    void EarlyRadiance(int t)
    {
        ReadOnlySpan<Shot> shapes=[Small,Medium,Scale,Star,Rice,Talisman];
        int section=t/17;
        if(t%17==0 || section>=6 && t%4==0)
            Fire(source,0,0,Large,section<6?section:t/4%6,
                hold:section<6?17:4,lifetime:section<6?17:4,size:10);
        if(t%2!=0)return;
        int n=section<6?16:24;
        for(int i=0;i<n;i++)
        {
            int ink=section<6?section:(i+t/2)%6;
            float a=phase+i*Tau/n+.16f*section+.32f*Sin(t*.21f+i*.7f);
            float d=Sin(phase+i*2.38f+t*1.95f);
            Fire(source,a,14+d*5,shapes[ink],ink,.012f*d,size:ink==1?2:0);
        }
    }

    void EarlyBridge(int t)
    {
        int age=t%35, wave=t/35;
        if(age<18)
            for(int i=0;i<8;i++)
            for(int side=-1;side<=1;side+=2)
            {
                var center=source;
                float a=Down+i*Tau/8+wave*.39f, hand=side;
                // Across each adjoining pair the tips meet, separate
                // and cross. The tails follow the same curve until the
                // outer strands break into independently turning arcs.
                int segment=age/6;
                bool head=age%6==0;
                Fire(center,a,0,head?Small:Rice,side<0?0:1,size:1,path:k=>
                {
                    float free=Max(0,k+age-22);
                    float bend=.47f*Sin(k*.13f)+segment*.012f*free;
                    return center+Polar(a+hand*bend,(k*16+free*(2-segment))*scale);
                });
            }
        if(wave>0 && age==19) Snipe(source,wave,1,0,14,Bubble,2,4);
    }
}
