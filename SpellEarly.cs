using System.Numerics;
using static System.MathF;
using static Shot;

internal static partial class SpellBook
{
    private static SpellCard[] EarlyCards() =>
    [
        new(9,Figure.ScarletGensokyo,"「红色的幻想乡」",Post.Roving,"紫大玉先展开外轮，红色小玉从团簇里旋开，前一波未尽下一波再起",[Red,Rose,Purple,0x912ef0]),
        new(10,Figure.FragileWing,"咒弹「易碎之翼」",Post.Roving,"每束彩带起手锁定目标，展开的扇面共用一份，回收后重新瞄准",[Red,Amber,Yellow,Green,Aqua,Blue,Purple]),
        new(10,Figure.BarrageHeart,"「弹幕的心脏」",Post.High,"成对的红色心核向外分离，反向弯曲的粉色弹链在瓣间交错",[Red,0xff99d2,Rose,White]),
        new(11,Figure.TableTurning,"怪符「桌灵转」",Post.Roving,"霜蓝鳞弹从偏心小涡向外卷，前后两圈交替换向",[Blue,0x8196ff,White,Sky]),
        new(12,Figure.GuardianDance,"童符「护法天童乱舞」",Post.Roving,"橙沿折线疾行，沿途散开蓝、红、黄鳞弹，回到中央绽开橙色螺旋",[Blue,Red,Yellow,Amber]),
        new(13,Figure.WhiteDolls,"白符「白垩的俄罗斯人偶」",Post.Roving,"方阵中飞出小人偶，沿弧线依次定点，放出成束的蓝白、红白六瓣花",[0x7687ff,Red,White,0xa8a6dc]),
        new(15,Figure.Stygian,"骚葬「幽冥河畔」",Post.Roving,"主奏展出八股彩色旋流，伴奏者交叉换边，各从所在处瞄准同一组目标",[Yellow,0xccee64,Green,Aqua,Sky,0x9497ff,0xec88ff,0xff98b6]),
        new(18,Figure.KarmicSlash,"狱神剑「业风神闪斩」",Post.Roving,"妖梦横贯两侧，上方半灵独立铺开蓝玉弧，横斩后原地碎成红紫珠群",[0x5248ff,0xbd45ff,Rose,Red]),
        new(21,Figure.LifeAndDeath,"结界「生与死的境界」",Post.Roving,"蓝米旋出，紫珠排成短列，成对红玉套环，深蓝扇加密，末段金青两股从两侧卷出",[0x8885ee,0xca77ec,Red,Yellow,Aqua,0x544bff]),
        new(21,Figure.DanmakuBarrier,"紫奥义「弹幕结界」",Post.Center,"蓝紫两色分段向内收拢，弧墙、碎段和交错长环逐幕变换",[0x7775ff,0xe540ff,Sky,Rose]),
        new(23,Figure.FireflyNight,"隐虫「永夜蛰居」",Post.Roving,"白点卷成弧链，先后在弧上分解为青黄两色的萤火",[White,0xcbff58,0x76ffab,Yellow]),
        new(24,Figure.OwlCry,"声符「木菟的咆哮」",Post.Roving,"两道红色声波沿圆周逐段闭合，外层变蓝，前后波心错位",[Red,0xfe778c,Blue,Sky]),
        new(25,Figure.GensokyoLegend,"虚史「幻想乡传说」",Post.High,"三处光源先架起交叉光阵，再分束展开，赤色环弹从内圈压出",[Red,Rose,0xff9477,White]),
        new(0,Figure.DragonSeal,"神技「八方龙杀阵」",Post.High,"八方红札卷曲放射，外缘散成红金符札，白珠环间歇追出",[Red,Yellow,White,0xff806e]),
        new(1,Figure.DoubleSpark,"恋心「二重火花」",Post.Roving,"首轮双炮朝下，换位后在预告时锁定，双炮夹向目标，星环贯穿间隙",[Red,0x7375ff,Green,Yellow,Aqua,Amber,Purple]),
        new(28,Figure.RisingGame,"苏生「苏生游戏」",Post.Roving,"蓝珠逐批锁定来客所在位置，显形后留在原处，红色大小玉从永琳身边旋出",[Blue,Sky,Red,0xff8155]),
        new(29,Figure.BuddhistDiamond,"神宝「佛体的舍利子」",Post.High,"两圈蓝色舍利逐层亮起，射出疏密相间的光线，红色珠群随后涌出",[0x658bff,Sky,Red,0xff7ba4]),
        new(29,Figure.RadiantWorld,"「永夜返 -光明之世-」",Post.High,"蓝珠、青玉、绿粒、黄星、红米、紫札接力，末段六色同拍合流",[Blue,Aqua,0xadff65,Yellow,Red,0xe56fff]),
        new(25,Figure.ReturningBridge,"转世「一条归桥」",Post.Roving,"红蓝链向两侧弯成花瓣，断开为短弧，换位后每颗紫色大玉单独瞄准",[Rose,0x818aff,Purple,White])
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
        // The waves start at 0, 3.3, 6.7, 10, 13.3 and 16.7 seconds.
        int wave=(3*t+1)/100, beat=t-(wave*100+1)/3;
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
        // A narrow aimed ribbon opens into a shared fan, then
        // returns to the original chase for the closing pair.
        if(t is >=90 and <143)
        {
            int age=t-90;
            if(age>=25) return;
            if(age==0) wingOrigin=source;
            var pivot=wingOrigin;
            for(int i=0;i<9;i++)
            {
                float axis=phase+i*Tau/9;
                for(int n=0;n<2;n++)
                {
                    float u=age+n*.5f;
                    var p=pivot+(Polar(axis,14*u)+Polar(axis+Down,Sin(u*.49f)*Min(45,5*u)))*scale;
                    float a=axis+.46f*Sin(u*.38f);
                    Fire(p,a,0,Rice,i+age+n,hold:9,
                        then:Polar(a+1.3f*Sin(i*2.08f+u),11+3*Cos(i+u)));
                }
            }
            return;
        }
        int wave=t<90?t/30:3+(t-143)/34;
        int beat=t<90?t%30:(t-143)%34;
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
        int age=t<100?t:t-100, wave=t<100?0:1;
        if(age is >=16 and <55 && age%3==1)
        {
            float a=wave*.53f+age*.099f;
            Ring(source,18,a,8+age*.072f,Rice,1,spin:.026f);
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
                float reach=beats*8.6f;
                float spread=Min(1,beats/16f)*(19+74*(1-Cos(beats*.1225f)));
                return center+(Polar(a,reach)+Polar(a+hand*Down,spread))*scale;
            }
            Fire(center,a,0,Heart,0,size:4,path:k=>Trail(k));
            for(int j=1;j<=16;j++)
            {
                float lag=j*1.60f;
                Fire(center,a,0,Rice,1,size:1,path:k=>
                {
                    float d=Max(0,k-lag);
                    // The chain stays attached initially, then fans out.
                    float free=Max(0,k-48);
                    return Trail(d)+Polar(a+hand*.82f,free*scale*(1+1.5f*Sin(lag*.5f)));
                });
            }
        }
    }

    Vector2 frostPivot;
    void EarlyFrost(int t)
    {
        int wave=t/87*2+(t%87>=44?1:0);
        int age=t%87-(wave%2==0?0:44);
        if (age>=27) return;
        int side=wave%2==0?1:-1;
        // Each whorl starts at its own displaced pivot. The following
        // whorl turns against it while the older scales continue outward.
        if(age==0) frostPivot=source+Polar(phase+wave*2.40f,52*scale);
        for(int i=0;i<6;i++)
        {
            float a=phase+i*Tau/6+side*age*.119f;
            var p=frostPivot+Polar(a,39*scale);
            Ring(p,3,a+.59f*side,13+2*Sin(age*.26f),Scale,i%2,side*.012f);
        }
    }

    // The trail joins the two displayed positions, including any detour
    // taken by the caster to avoid a runner. There is no second emitter.
    internal Vector2 DanceTrail { get; private set; }
    Vector2 lastDance;
    void EarlyDance(int t)
    {
        int age=t%100;
        DanceTrail=t==0?source:lastDance;
        lastDance=source;
        var p=source;
        if(age is <18 or >=22 and <38 or >=43 and <62)
        {
            int color=age<18?0:age<38?1:2;
            float axis=phase+age*.38f;
            for(int i=0;i<10;i++)
            {
                float a=axis+i*Tau/10;
                Fire(p+Polar(a,15),a,9,Scale,color);
                if(age%2==0) Fire(p+Polar(a+.10f,15),a+.1f,12,Scale,color);
            }
        }
        else if(age is >=70 and <83)
            Ring(p,12,phase+(age-70)*.12f,10+(age-70)*.84f,Scale,3);
    }

    void EarlyDolls(int t)
    {
        // Square seals travel out from Alice before the puppets fire.
        // The next colour starts at the opposite side of the work area.
        int wave=t/42, beat=t%42, row=wave%2;
        for (int i=0;i<10;i++)
        {
            int age=beat-2*i;
            if (age<0 || age>21) continue;
            float x=(i+.6f)/10.2f;
            if (row!=0) x=1-x;
            float y=.25f+.09f*Sin(x*Tau*1.1f+wave*1.5f)+.21f*Square(i/9f)+.126f*(i%2);
            var p=At(x,y);
            if (age==0)
            {
                var origin=source;
                float bend=(row==0?-1:1)*Min(90*scale,height*.12f);
                Fire(origin,0,0,Shot.Doll,row,lifetime:21,size:3,path:k=>
                {
                    float u=Min(1,k/12f);
                    return Vector2.Lerp(origin,p,u)+new Vector2(0,bend*4*u*(1-u));
                });
            }
            if (age==15 || age==19 && i%2==0)
            {
                // Three grains form a tight petal, not three concentric
                // wheels. Vary the petal's direction for each new doll.
                float axis=phase+wave*.31f+i*.67f+(age-15)*.043f;
                for(int n=-1;n<=1;n++)
                    Ring(p,6,axis+n*.047f,12+n*.7f,Rice,row,size:1);
            }
        }
        static float Square(float x)=>x*x;
    }

    internal Vector2 Musician(int side,int age)
    {
        // Their Enemy markers cross in alternation. Offset the two turns
        // so the lead and the answering passage do not swap at once.
        int t=(age+(side>0?84:0))%106;
        float u=t switch { <10=>0, <47=>(t-10)/37f, <59=>1, <88=>(88-t)/29f, _=>0 };
        float y=t<59 ? .29f+.20f*Sin(t*PI/59) : .29f;
        return At(.5f+side*(.33f-.66f*u),y);
    }

    void EarlyStygian(int t)
    {
        int ink=t switch { <38=>0, <62=>1, <89=>2, <119=>3, <139=>4, <163=>5, <190=>6, _=>7 };
        // Eight straight spokes first, then eight curved ones. The two
        // accompanying sisters keep playing through each colour change.
        // Each passage reverses the turn, without resetting the
        // orientation when the palette steps to the next colour.
        int u=Math.Max(0,t-5);
        float angle=1.72f*(1-Cos(u*.074f));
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
        int age=t%70, wave=t/70;
        // The blue arcs keep entering from the upper right on later
        // passes even after Youmu has dashed to the other side.
        ReadOnlySpan<float> spawns=[.73f,.59f,.46f,.36f,.43f];
        var point=At(spawns[Math.Min(4,age/12)],.04f);
        if (age is 0 or 12 or 24 or 36 or 48)
            for(int i=0;i<32;i++)
            {
                float a=phase+.27f*wave+age*.024f+i*Tau/32;
                // The rings freeze together while the horizontal cuts
                // are visible. Only the surviving pearls can shatter.
                Fire(point,a,10,Bubble,0,waitAt:50-age,hold:11,size:7);
            }
        if (age!=65) return;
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
            for (int j=0;j<6;j++)
            {
                float a=phase+n*2.39f+j*Tau/6;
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
        if(t>=95 && (t-95)%16 is 0 or 1 or 2)
            Ring(source,28,phase-.073f*((t-95)/16),13,Small,1);
        if(t>=170 && (t-170)%18==0)
            for(int side=-1;side<=1;side+=2)
                Ring(source,16,phase-.027f*t+side*.044f,16,Bubble,2,size:5);
        // A tighter indigo fan winds up before the two broad, brightly
        // coloured fans join the older layers in the last twenty seconds.
        if(t>=264 && t%2==0)
            Fan(source,5,phase-.125f*t,.083f,13,Rice,5);
        if(t>=366)
        {
            float a=phase+t*.065f;
            for(int j=-2;j<=2;j++)
            {
                Fire(source,a+.112f*j,16,Medium,3);
                if(t>=455) Fire(source,a+PI+.112f*j,16,Medium,4);
            }
        }
    }

    void EarlyBoundary(int t)
    {
        // Five closures, not five copies of a wavy ring. Early arcs leave
        // broad doors. Short shutters follow, then long interlocking walls.
        ReadOnlySpan<int> starts=[0,130,260,400,550];
        int stage=0;
        while(stage<4 && t>=starts[stage+1]) stage++;
        int age=t-starts[stage];
        int gap=stage==4?9:12;
        int lastLaunch=stage switch { 0 or 1=>72, 2=>84, 3=>96, _=>63 };
        if(age>lastLaunch || age%gap!=0) return;
        int ring=age/gap;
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
                    _=>.82f*u
                };
                var p=center+Polar(a,radius);
                int travel=stage==4?66:59;
                float slant=stage switch
                {
                    0=>0,
                    1=>u*.21f*sign,
                    2=>.06f*Sin(gate*3.12f+ring),
                    3=>.11f*Cos(a*3+ring),
                    _=>.18f*Sin(a*2+ring*.72f)
                };
                Fire(p,a+PI,0,Scale,(gate+ring)%2,bloom:3,lifetime:travel,path:k=>
                {
                    float f=k/(float)travel;
                    float reach=1-f*.84f+slant*Sin(PI*f);
                    return center+Polar(a+f*bend,radius*reach);
                });
            }
        }
    }

    Vector2 fireflyOrigin;
    void EarlyFireflies(int t)
    {
        int age=t%50, wave=t/50;
        if(age==0) fireflyOrigin=source;
        if(age<17)
        {
            // Five close pairs. The head travels farther than the tail,
            // but all points approach the same pair of radii before breakup.
            var origin=fireflyOrigin;
            for(int i=0;i<10;i++)
            for(int j=0;j<3;j++)
            {
                float u=age+j/3f;
                float a=phase+(i/2)*Tau/5-u*.133f+wave*.41f+(i%2)*.16f;
                float r=height*(i%2==0?.44f:.27f);
                float duration=30-u;
                Fire(origin,a,0,Pellet,0,size:2,path:k=>
                {
                    float f=Min(1,k/duration);
                    return origin+Polar(a+(1-f)*.83f,r*f);
                });
            }
        }
        if (age<30 || age>39) return;
        // Start the breakup at successive points of the spiral, emitting
        // actual green or yellow grains at each white point's last location.
        for (int i=bullets.Count-1;i>=0;i--)
        {
            if (bullets[i].Style!=Pellet || age<39 && (i+wave)%4!=age%4) continue;
            var p=bullets[i].Pos;
            bullets.RemoveAt(i);
            float a=Atan2(p.Y-fireflyOrigin.Y,p.X-fireflyOrigin.X)+Sin(i*2.37f+age)*1.14f;
            Fire(p,a,12+3*Cos(i),Rice,1+i%3,size:2);
        }
    }

    Vector2 cryCenter;
    void EarlyCry(int t)
    {
        // Roll two concentric arcs closed from one edge, then release the
        // paired scales in opposite tangential directions as the rings expand.
        int wave=t/65*2+(t%65>=33?1:0);
        int age=t%65-(wave%2==0?0:33);
        if (age>=15) return;
        if(age==0) cryCenter=source;
        var center=cryCenter;
        for(int row=0;row<2;row++)
        for(int i=0;i<4;i++)
        {
            int index=age*4+i;
            float a=PI-index*Tau/60;
            float radius=(row==0?172:111)*scale;
            var p=center+Polar(a,radius);
            int wait=19-age;
            Fire(p,a,0,Scale,0,hold:wait,then:Polar(a+.22f,12));
            Fire(p,a,0,Scale,0,hold:wait+age/3,then:Polar(a-.28f,16),releaseInk:2);
        }
    }

    void EarlyLegend(int t)
    {
        // The rays initially coincide. The Y junctions point up and
        // diagonally down, with a separate horizontal line below them.
        for(int node=-1;node<=1;node++)
        {
            var p=source+new Vector2(node*201,node==0 ? 174 : 0)*scale;
            if(t==0) Fire(p,0,0,Large,3,hold:AttackTicks,bloom:5,lifetime:AttackTicks);
            int arms=node==0?2:3;
            for(int i=0;i<arms;i++)
            {
                float a=(node==0?0:-Down)+i*Tau/arms;
                if(t==0)
                    Fire(p+Polar(a+PI,48*scale),0,0,Medium,3,hold:16,bloom:3,lifetime:16);
                for(int j=-1;j<=1;j++)
                {
                    // The junctions never restart between red pulses.
                    // After the initial split, sweep each fan as one.
                    int run=Math.Max(0,t-17);
                    float hand=node==0?1:-node;
                    float split=.31f*j*Min(1,run/14f);
                    float turn=hand*run*.018f+split;
                    float rate=t<17?0:hand*.018f+(run<14?.31f*j/14:0);
                    Beam(p,a+turn,rate,2.7f*scale,t,9,AttackTicks-12,ink:1);
                }
            }
        }
        if(t<22) return;
        int age=(t-22)%16, wave=(t-22)/16;
        if(age is 0 or 2 or 4)
            Ring(source,44,phase+.29f*wave+.028f*age,20-age*.75f,Small,0,size:1);
    }

    void EarlyDragon(int t)
    {
        for(int i=0;i<8;i++)
        {
            float a=phase+i*Tau/8+.152f*t;
            for(int j=0;j<2;j++)
            {
                float direction=a+.066f*j;
                Fire(source,direction,13+j*.6f,Talisman,0,.014f,waitAt:14,
                    then:Polar(direction+Sin(t*1.9f+i+j*.71f)*.62f,11+i%4),size:3,releaseInk:(i+j)%2);
            }
        }
        // The first red wheel gets a head start. Closely spaced white
        // fronts run through it before separating into red/gold beads.
        if(t<40) return;
        int age=(t-40)%20;
        if(age is 0 or 1 or 2 or 3 or 4 or 5)
            for(int i=0;i<60;i++)
            {
                float a=phase+i*Tau/60+t*.013f;
                Fire(source,a,21,Small,2,waitAt:12,then:Polar(a+.23f*Cos(i*3.1f),14+i%4),size:1,
                    releaseInk:i%2);
            }
    }

    Vector2 doubleMuzzle;
    void EarlyDouble(int t)
    {
        int age=t%80, wave=t/80;
        // At 00:09 the runner is at the right edge but the pair points
        // straight down. Later pairs bracket the runner as the guide rays
        // appear. Both the muzzle and the bearing stay put until fade-out.
        if(age==0) doubleMuzzle=source;
        if(age<59)
        {
            if(wave==0) Pair(Down,-1);
            else foreach(var target in LockOn(wave))
                Pair(target.From(doubleMuzzle),target.Id);
        }
        void Pair(float axis,int id)
        {
            for(int side=-1;side<=1;side+=2)
                Beam(doubleMuzzle,axis+side*.175f,0,119*scale,age,7,49,target:id);
        }
        // Both barrels share the same ignition. The stars begin later
        // and keep pouring out while the two light columns collapse.
        if(t%6==0)
        {
            int row=t/6;
            Fire(source,0,0,Large,row%4,hold:6,lifetime:6,size:9);
        }
        if(t>=15 && t%3==0)
        {
            int row=(t-15)/3;
            Ring(source,24,phase+row*.068f,13+row%3,Star,row%4,size:2);
        }
    }

    // Each flash samples the guest once. The blue pearls form over a few
    // beats around that point and never follow a guest who has flown away.
    void EarlyRevival(int t)
    {
        ReadOnlySpan<int> flashes=[0,11,22,33,44,55,86,97,130,141,153];
        int wave=flashes.IndexOf(t);
        if(wave>=0)
            foreach(var target in LockOn(wave))
                RevivalLattice(target,wave);
        if(t<33 || (t-33)%2!=0) return;
        int n=(t-33)/2;
        for(int i=0;i<9;i++)
        {
            float a=phase+.205f*n+i*Tau/9;
            bool big=n%6==0;
            Fire(source,a,big?19:15,big?Bubble:Medium,2,spin:-.022f,size:big?7:1);
            Fire(source,a+.13f,13,Small,3,spin:-.022f);
        }
    }

    void RevivalLattice(Target target,int wave)
    {
        float pitch=Max(24,36*scale);
        bool upper=wave%2==0;
        var centre=target.Position;
        if(upper) centre.Y+=centre.Y<5*pitch ? 4.5f*pitch : -4.5f*pitch;
        // Pick the nearest in-bounds cells on the staggered rows. A guest
        // near an edge gets the same number of pearls as one in the centre.
        int count=upper ? 84 : 52;
        float hole=Max(38,pitch*1.68f);
        var cells=new List<(float Key,Vector2 Point)>(480);
        for(int row=-15;row<=15;row++)
        for(int col=-15;col<=15;col++)
        {
            var delta=pitch*new Vector2(col+.5f*(row&1),.8660254f*row);
            var p=centre+delta;
            if(p.X<6 || p.X>width-6 || p.Y<6 || p.Y>height-6 ||
                Vector2.DistanceSquared(p,target.Position)<hole*hole) continue;
            float edge=1+.16f*Sin(row*2.3f+col*3.1f+wave);
            cells.Add((delta.LengthSquared()*edge,p));
        }
        cells.Sort((a,b)=>a.Key.CompareTo(b.Key));
        for(int i=0;i<Math.Min(cells.Count,count);i++)
        {
            var p=cells[i].Point;
            int haze=upper && i==0 ? 0 : 3+i*3/count;
            Fire(p,0,0,Small,0,hold:21,bloom:haze,lifetime:21,size:1,target:target.Id);
        }
    }

    void EarlyDiamond(int t)
    {
        // The pearls persist. Their beams blink in five passages,
        // without rebuilding the two semicircles or silencing the red rain.
        for(int row=0;row<2;row++)
        {
            int half=row==0?4:6;
            int step=t-5*row;
            if(step<0) continue;
            for(int i=-half;i<=half;i++)
            {
                float a=Down+i*Down/half;
                var p=source+Polar(a,(row==0?115:195)*scale);
                if(step==0)
                    Fire(p,a,0,Medium,row,bloom:5,hold:AttackTicks-t,lifetime:AttackTicks-t);
                if(t<10) continue;
                int wave=(t-10)/30, age=(t-10)%30;
                if(wave>=5) continue;
                float bias=row==0?.083f*(wave%2==0?1:-1):0;
                int warmup=wave==0?7+row*2:5+row*2;
                Beam(p,a+bias,0,3.3f*scale,age,warmup,20,moon:true,ink:row);
            }
        }
        if(t>=34 && (t-34)%3==0)
            for(int j=0;j<14;j++)
            {
                float a=phase+j*Tau/14+.41f*Sin(j*1.24f+t*.2f);
                Fire(source,a,12+j%4,Small,2+j%2,.024f*Sin(phase+j));
            }
    }

    void EarlyRadiance(int t)
    {
        ReadOnlySpan<Shot> shapes=[Small,Medium,Scale,Star,Rice,Talisman];
        ReadOnlySpan<int> starts=[0,42,66,98,135,162,201];
        int section=0;
        while(section<6 && t>=starts[section+1]) section++;
        if(section<6 && t==starts[section] || section==6 && (t-201)%4==0)
        {
            int life=section<6?starts[section+1]-t:Math.Min(4,AttackTicks-t);
            Fire(source,0,0,Large,section<6?section:t/4%6,hold:life,lifetime:life,size:10);
        }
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
        // The long opening petals fragment. Smaller, shorter arcs now
        // continue to spin behind them as the aimed orbs begin to arrive.
        if(t>=44)
        {
            int beat=(t-44)%12, turn=(t-44)/12;
            if(beat<8)
                for(int i=0;i<16;i++)
                {
                    int side=i%2==0?1:-1;
                    float angle=Down+i*Tau/16+turn*.19f+side*beat*.051f;
                    Fire(source,angle,14,beat==0?Small:Rice,i%2,spin:side*.038f,
                        waitAt:13,then:Polar(angle+side*.13f,17),size:1);
                }
            // Each denser flower after a side change adds a single orb.
            if(t>=70 && (t-70)%36==0)
                Snipe(source,(t-70)/36,1,0,15,Bubble,2,7);
            return;
        }
        int wave=t/19, age=t%19;
        if(wave<2 && age<18)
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
    }
}
