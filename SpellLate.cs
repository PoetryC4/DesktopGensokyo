using System.Numerics;
using static System.MathF;
using static Shot;

internal static partial class SpellBook
{
    private static SpellCard[] LateCards() =>
    [
        new(19,Figure.CherrySnow,"樱符「西行樱吹雪」",Post.High,"粉白樱瓣从花心成束涌出，旋向交替，余瓣乘风飘落",[Rose,White,Purple,0xff98d8]),
        new(65,Figure.ChargedYahoo,"大声「激动 Yahoo」",Post.Roving,"响子另发紫环，移动的声场收紧，在异处向四周爆开",[Purple,Rose,0xe674fe,White]),
        new(66,Figure.PoisonMurder,"毒爪「剧毒杀害」",Post.Roving,"两色锯齿交叉，爪尖与爪根脱开，毒针成束飞散",[0x706bff,0xfc69dd,Purple,White]),
        new(68,Figure.Gagouji,"雷矢「元兴寺的龙卷」",Post.Roving,"金珠牵出螺旋箭尾，箭尾追着金珠数次转折",[Yellow,Amber,0xffec95,White]),
        new(69,Figure.Banquet,"圣童女「大物忌正餐」",Post.Roving,"红白三叶结留在原处，布都升至上方，游走抛出蓝色方符",[0xff786a,White,0x6552ff,Blue]),
        new(71,Figure.TanukiChanges,"「猯藏化弹幕十变化」",Post.Roving,"分身分守两翼，绿兽交叉换阵，红鸟和纸人陆续加入",[Green,Red,0xff817f,Sky]),
        new(73,Figure.TidalScale,"鳞符「逆鳞的大惊涛」",Post.Roving,"四色鳞片依序追上浪尖，打旋后从弧边飞出",[Green,Aqua,Sky,Rose]),
        new(74,Figure.NinthHead,"飞头「第九个头」",Post.High,"九颗飞头高低就位，双束红光夹射，蓝珠从头畔散开",[Red,Rose,Blue,Sky]),
        new(75,Figure.FullMoonHowl,"咆哮「满月的远吠」",Post.High,"蓝白雾环短促迸发，雾中小红珠加速飞出",[0x8d96ff,White,Red,0xff727a]),
        new(77,Figure.KotoRequiem,"筝曲「下克上安魂曲」",Post.Roving,"银蓝琴弦从下方错拍上扬，八桥往返两侧，折返时拨出白珠",[0xb9beff,White,0x808aff,Sky]),
        new(78,Figure.ReverseBow,"逆弓「天壤梦弓的诏敕」",Post.Roving,"两肩的倒箭向上射出，越过顶边后从脚下换色穿回",[Red,Rose,Sky,Green]),
        new(79,Figure.SevenIssun,"「七个一寸法师」",Post.High,"七色双弧轮转张开，绿、黄、蓝、红大玉逐层加入",[Red,Amber,Yellow,Green,Aqua,Blue,Rose]),
        new(80,Figure.SpiritDrum,"二鼓「怨灵绫鼓」",Post.Roving,"金鼓先敲向边缘，接触后从落点反向推出三列红色雁阵",[Yellow,Red,White,Rose]),
        new(80,Figure.Sticking,"六鼓「Alternate Sticking」",Post.Roving,"金色大玉先行，细珠成波跟进，再换手从另一侧敲入",[Yellow,0xffed84,Amber,White]),
        new(83,Figure.EagleShot,"弹符「鹰已击中」",Post.Roving,"两重烟环下的红鳞沿切线折射，交织成星芒",[Red,0xff8a88,White,0xffccd4]),
        new(84,Figure.September,"赏月酒「月狂的九月」",Post.Roving,"十朵六色小环从花心推出，各自展开，花瓣向内外散落",[Red,Purple,Blue,Aqua,Green,Yellow]),
        new(85,Figure.IndigoDream,"月符「绀色的狂梦」",Post.High,"绀色梦带向上绕出四角，粉色卷线随后沿环绕行",[0x687cff,0xf58ee6,Blue,Rose]),
        new(86,Figure.Egret,"「孤翼的白鹭」",Post.Roving,"探女交替斜掠两翼，俯冲折返，沿途留下成束的金光",[Yellow,0xffef96,White,Amber]),
        new(87,Figure.GrazeInferno,"狱炎「擦弹的狱意」",Post.Roving,"密外环与疏内环向外推进，擦过的红珠原地停留",[Red,0xff4250,Rose,0xff828f]),
        new(88,Figure.KillingLily,"「杀意的百合」",Post.Roving,"前四投各自瞄准出手时的位置，白球直飞到第一面墙，沿墙面法线向内开花，末段三纵两横交叉绽放",[Red,0xff596e,0xff8c93,White]),
        new(88,Figure.ShiveringStar,"「战栗的寒冷之星」",Post.High,"每组八圈冷白珠，相邻圈错开半个弹距，沿交替空隙左右穿行",[0x8f83ff,0x868aff,0xb1baff,White]),
        new(89,Figure.LunarImpact,"月「月狂冲击」",Post.Roving,"红月触边震出星潮，停住后锁定来客，沿直线冲向下一处边缘",[Red,0x7687ff,0xa5caff,White])
    ];
}

internal sealed partial class PlayField
{
    private void LatePattern(int t)
    {
        switch(Card.Figure)
        {
            case Figure.CherrySnow: LateCherrySnow(t); break;
            case Figure.ChargedYahoo: LateChargedYahoo(t); break;
            case Figure.PoisonMurder: LatePoisonMurder(t); break;
            case Figure.Gagouji: LateGagouji(t); break;
            case Figure.Banquet: LateBanquet(t); break;
            case Figure.TanukiChanges: LateTanukiChanges(t); break;
            case Figure.TidalScale: LateTidalScale(t); break;
            case Figure.NinthHead: LateNinthHead(t); break;
            case Figure.FullMoonHowl: LateFullMoonHowl(t); break;
            case Figure.KotoRequiem: LateKotoRequiem(t); break;
            case Figure.ReverseBow: LateReverseBow(t); break;
            case Figure.SevenIssun: LateSevenIssun(t); break;
            case Figure.SpiritDrum: LateSpiritDrum(t); break;
            case Figure.Sticking: LateSticking(t); break;
            case Figure.EagleShot: LateEagleShot(t); break;
            case Figure.September: LateSeptember(t); break;
            case Figure.IndigoDream: LateIndigoDream(t); break;
            case Figure.Egret: LateEgret(t); break;
            case Figure.GrazeInferno: LateGrazeInferno(t); break;
            case Figure.KillingLily: LateKillingLily(t); break;
            case Figure.ShiveringStar: LateShiveringStar(t); break;
            case Figure.LunarImpact: LateLunarImpact(t); break;
        }
    }

    // 神灵庙
    void LateCherrySnow(int t)
    {
        // 花心和飘散的碎樱共用发射点，换向时上一阵落花仍在飞行。
        int n=t/27, beat=t%27;
        float hand=(n&1)==0?1:-1;
        float sweep=phase+n*.317f+hand*(beat*.052f+.061f*Sin(beat*.34f));
        if(beat%2!=0 || beat>18) return;
        for(int i=0;i<14;i++)
        {
            float a=sweep+Tau*i/14;
            float wind=Sin(i*2.53f+n*1.75f+beat*.46f);
            Fire(source,a,12+wind*2,Petal,(i+beat/2)%3==0?1:0,hand*.004f,
                waitAt:10,then:Polar(a+wind*.48f,10+wind*3),gravity:.065f);
            if((i+beat)%5==0)
                Fire(source,a-.1f,8+wind,Petal,3,-hand*.013f,gravity:.11f);
        }
    }

    // 同一条轨迹控制声场边缘和内部的反射。先在圆里折返，圆心移动时再收窄。
    internal const int EchoPeriod=66, EchoBurst=42;
    private Vector2 echoOrigin;
    internal (Vector2 Center,float Radius) EchoDisk(int cycle,int beat)
    {
        float u=Math.Clamp((beat-18)/(float)(EchoBurst-18),0,1);
        float r=Min(height*.25f,194*scale)*(1-.82f*u*u);
        var end=cycle switch
        {
            0=>At(.5f,.12f), 1=>At(.52f,.62f), 2=>At(.35f,.58f), _=>At(.62f,.57f)
        };
        return (Vector2.Lerp(echoOrigin,end,u*u),r);
    }

    void LateChargedYahoo(int t)
    {
        int cycle=t/EchoPeriod, beat=t%EchoPeriod;
        if(beat==0) echoOrigin=source;
        if(beat<=24 && beat%4==0)
        {
            for(int i=0;i<24;i++)
            {
                float a=phase+i*Tau/24+beat*.21f;
                Fire(echoOrigin,a,16,Scale,beat%8==0?0:2,size:1,lifetime:EchoBurst-beat,
                    path:age=>
                    {
                        var disk=EchoDisk(cycle,beat+age);
                        float ray=1-Abs(age%19-9.5f)/9.5f;
                        return disk.Center+Polar(a+age*.026f,disk.Radius*ray);
                    });
            }
        }
        // 收缩时本体仍有另一圈外发的紫弹。声场解体时向四周散开。
        if(beat is 33 or 37 or 41)
            Ring(source,24,phase+beat*.043f,15,Scale,2,size:1);
        if(beat!=EchoBurst) return;
        var (mouth,radius)=EchoDisk(cycle,beat);
        for(int i=0;i<96;i++)
        {
            float a=phase+Tau*i/96+cycle*.31f;
            float v=10+(i*5%13)*1.12f;
            Fire(mouth+Polar(a,radius*(.18f+.13f*(i%7))),a+.21f*Sin(i*7.3f),v,
                Scale,i%3==0?1:0,size:1);
        }
    }

    void LatePoisonMurder(int t)
    {
        int claw=t/55, beat=t%55;
        if(beat>=15) return;
        // The needles form two jaws, not a radial star. Successive strokes
        // start at alternate ends and unfold into teeth along each arc.
        const int points=120;
        for(int side=-1;side<=1;side+=2)
        for(int band=0;band<4;band++)
        for(int j=0;j<8;j++)
        {
            int n=beat*8+j;
            float u=n/(float)(points-1);
            int hand=((band+claw)&1)==0 ? side : -side;
            float tooth=1-Abs((n+band*3)%12-6)/3f;
            float angle=side*Down+hand*(u-.5f)*2.75f+.28f*Sin(claw*1.76f+band*.7f);
            float length=163+band*56+tooth*17;
            var origin=source;
            var toothTip=Polar(angle,length*scale);
            toothTip.X*=1.38f;
            float fan=angle+.46f*Sin(n*1.85f+claw+band);
            var velocity=Polar(fan,(8+(n*7+band)%10)*scale);
            int split=23-beat+band;
            Fire(origin,angle,13,Scale,side>0?1:0,size:1,bloom:2,path:age=>
                origin+toothTip*Min(1,age/8f)+velocity*Max(0,age-split));
        }
    }

    private Vector2 thunderHead;
    void LateGagouji(int t)
    {
        int turn=t/20, beat=t%20;
        if(beat==0) thunderHead=source;
        int sign=turn%2==0?1:-1;
        for(int i=0;i<20;i++)
        {
            float bearing=phase+Tau*i/20+sign*turn*.27f;
            var origin=thunderHead;
            // 金珠先行，同一条尾巴上的箭矢依次抵达相同的拐点。
            Fire(origin,bearing,15,beat==0?Medium:Arrow,beat%4==3?2:0,path:age=>
            {
                float u=Max(0,age-13);
                float bend=sign*(.049f*Min(age,13)+.024f*(4-Abs((u+4)%16-8)));
                return origin+Polar(bearing+bend,scale*(15*Min(age,13)+u*13));
            });
        }
    }

    private Vector2 banquetOrigin;
    void LateBanquet(int t)
    {
        // 珠链从结心穿出，绕三叶的外缘回卷。蓝方符逐层接替红线。
        if(t<210)
        {
            if(t==0) banquetOrigin=source;
            var knot=banquetOrigin;
            for(int i=0;i<3;i++)
            for(int j=0;j<2;j++)
            {
                float start=t+j*.5f;
                float bearing=i*Tau/3-Down+start*.027f;
                // 末段沿既有的三叶轨迹换成蓝色，老线先行离场。
                int recolor=Math.Max(1,209-t+i*6);
                Fire(knot,bearing,16,Rice,j,size:1,bloom:2,waitAt:recolor,releaseInk:j+2,
                    lifetime:77,path:age=>
                {
                    float u=age-(start-t);
                    float radius=75+u*2;
                    float turn=bearing+.055f*u;
                    return knot+(Polar(turn,radius)-Polar(turn-u*.137f,radius+Max(0,u-37)*9))*scale;
                });
            }
        }
        if(t<44 || t%4!=0) return;
        int count=6+2*(t/54)+(t>=207?6:0);
        for(int i=0;i<count;i++)
        {
            float a=phase+i*Tau/count-t*.053f;
            Fire(source,a,9,Square,i%2+2,-.011f);
        }
    }

    // 两翼、外四角、内四角。化身到达的落点也是下一段真正的发射点。
    internal Vector2 TanukiAt(int group,int side,int row)=>
        At(.5f+side*(group==2?.29f:.37f),.5f+row*.39f);

    void LateTanukiChanges(int t)
    {
        // 录像中有三次布阵，每次先用红光移到新的发射位，再拉开兽列。
        // 各段长短按换阵点取整，末段让三种队伍同时走完。
        int round=t<220?0:t<440?1:2;
        int beat=t-220*round;
        if(beat==0)
        {
            for(int side=-1;side<=1;side+=2)
            for(int dir=round==0?0:-1;dir<=1;dir+=2)
            {
                var start=round==0 ? source : TanukiAt(0,side,0);
                var end=TanukiAt(round,side,dir);
                Fire(start,side==1?0:PI,16,Medium,1,bloom:17,lifetime:17,
                    path:age=>Vector2.Lerp(start,end,age/17f));
            }
        }
        if(beat<17) return;
        int act=t switch
        {
            <83=>0, <157=>1, <220=>2, <299=>3, <370=>4,
            <440=>5, <517=>6, <575=>7, <633=>8, _=>9
        };
        int walk=beat-17;
        int step=walk%39;
        // 切换前给上一批留出退场时间。
        if((beat>=173 && round<2) || step>=32) return;
        if(step%2==0)
        {
            for(int side=-1;side<=1;side+=2)
            for(int dir=-1;dir<=1;dir+=2)
            {
                // 先直上直下，再逐发转向场内，在中央交叉。
                var p=TanukiAt(0,side,0);
                float turn=Math.Clamp((step-10)/18f,0,1);
                float a=dir*(Down+side*(1.74f+.08f*Sin(act))*turn);
                Fire(p,a,16+9*turn,Beast,0,size:1,bloom:2,lifetime:64);
            }
        }
        if(round>=1 && step%2==1 && (step<16 || act>=4))
        {
            for(int side=-1;side<=1;side+=2)
            for(int row=-1;row<=1;row+=2)
            {
                int direction=-side, sign=-row;
                var p=TanukiAt(1,side,row);
                float drift=.39f+.19f*Sin(step*.24f+act);
                Fire(p,side>0?PI:0,18,Bird,1,bloom:2,lifetime:64,path:age=>
                    p+new Vector2(direction*age*18,sign*(age*18*drift+77*Sin(age*.155f)))*scale);
            }
        }
        if(round==2 && walk%5==0)
        {
            for(int side=-1;side<=1;side+=2)
            for(int dir=-1;dir<=1;dir+=2)
            {
                var p=TanukiAt(2,side,-dir);
                Fire(p,dir*Down,15,PaperMan,dir==1?2:3,bloom:2);
            }
        }
    }

    // 辉针城
    void LateTidalScale(int t)
    {
        if(t%80>=60) return;
        int wave=t/80*4+t%80/15, beat=t%80%15;
        int side=(wave/4)%2==0?1:-1;
        var start=source;
        // 四色鳞片沿同一条浪脊前进。各鳞片抵达卷曲的浪尖才从圆弧上松开。
        for(int i=0;i<4;i++)
        {
            float lag=i*.25f;
            float lift=(beat+lag)*Tau/15;
            float along=17+6*Sin(2*lift);
            int release=25+(int)(4*Cos(lift));
            var tangent=Polar(lift+side*1.5f,(10+i*1.4f)*scale);
            Fire(start,0,15,Scale,wave%4,size:1,bloom:3,path:age=>
            {
                float u=Min(age,release)-lag;
                float arc=Max(0,u-12)*.417f;
                float x=along*Min(u,12)+96*Sin(arc);
                float y=26*Sin(u*.23f)+83*(Cos(arc)-1);
                return start+new Vector2(side*x,y)*scale+tangent*Max(0,age-release);
            });
        }
    }

    internal Vector2 NinthHeadAt(int index,int beat)
    {
        int column=index-4;
        float u=Math.Clamp(beat/16f,0,1);
        var end=At(.5f+column*.101f,Abs(column) switch
        {
            4=>.5f, 3=>.23f, 2=>.176f, 1=>.15f, _=>.13f
        });
        return Vector2.Lerp(source,end,u*(2-u));
    }

    void LateNinthHead(int t)
    {
        // 七个高位飞头、两个低位飞头。每对光束夹着锁定点穿过，不在交点截断。
        int pulse=(t-16)%20;
        for(int i=0;i<9;i++)
        {
            var head=NinthHeadAt(i,t);
            if(t==0)
            {
                int index=i;
                Fire(head,-Down,12,Small,2,bloom:4,lifetime:16,path:age=>NinthHeadAt(index,age));
            }
            if(t<16) continue;
            if(pulse==0)
                for(int j=0;j<6;j++)
                {
                    float a=phase+Tau*j/6+i*.33f+t*.02f;
                    Fire(head,a,3.4f,Small,2,waitAt:8,then:Polar(a,10),bloom:2);
                }
            if(pulse>=18) continue;
            foreach(var target in LockOn((t-16)/20))
            {
                float bearing=target.From(head);
                float distance=Vector2.Distance(head,target.Position);
                float slit=Atan2(Max(32,33*scale),Max(72,distance));
                for(int side=-1;side<=1;side+=2)
                {
                    float a=bearing+side*slit;
                    // 先指向目标，再让有限长的激光脉冲飞过锁定点。
                    float speed=Max(distance/7,25*scale);
                    float start=Max(0,pulse-8)*speed;
                    float length=pulse<4?distance:Min(5,pulse-3)*speed;
                    Beam(head+Polar(a,start),a,0,2.7f*scale,pulse,4,14,
                        target:target.Id,length:length,ink:0);
                }
            }
        }
    }

    void LateFullMoonHowl(int t)
    {
        const int period=66, inhale=18;
        int beat=t%period;
        // 残珠离场时先吸回一圈冷光。蓄力的雾不伤人，下一次咆哮才往外冲。
        if(beat==period-inhale && t+inhale<AttackTicks)
        {
            for(int i=0;i<24;i++)
            {
                float a=i*Tau/24;
                Fire(source+Polar(a,7*inhale*scale),a+PI,7,Bubble,i%2,bloom:inhale,lifetime:inhale);
            }
        }
        if(beat>=12) return;
        for(int i=0;i<36;i++)
        {
            float a=phase+Tau*i/36+beat*.17f;
            float v=14+Sin(i*4.53f+beat*3.71f)*4.2f;
            // 雾团自身会消散，雾里藏着的小珠才是第二波。小珠提前冲出月晕。
            Fire(source,a,v,beat%3==0?Large:Medium,beat%2,size:3,bloom:4,lifetime:23+(i*7+beat)%6-beat);
            if((i+beat)%2==0)
                Fire(source,a,v,Small,2+i%2,waitAt:21-beat,
                    then:Polar(a+.21f*Sin(i),19+i%4),bloom:20-beat,size:1,lifetime:62);
        }
    }

    void LateKotoRequiem(int t)
    {
        // 每逢左右折返，另有一圈白珠留在刚才的拨弦处。
        if(t is 22 or 72 or 122)
            Ring(source,20,Down,11,Medium,1);
        // 同一根弦上的小珠走相同的曲线，拨弦时左右相差半个周期。
        for(int side=-1;side<=1;side+=2)
        {
            int pulse=t-(side>0?21:0), beat=pulse%42;
            if(pulse<0 || pulse>=168 || beat>23) continue;
            int dir=side, group=pulse/42;
            float shift=phase+group*1.87f;
            for(int i=0;i<4;i++)
            {
                float lane=.28f+i*.048f+.025f*Cos(i+shift);
                float speed=13.5f+(i%2)*2;
                float arc=.23f+group*.075f-.018f*i;
                var p=At(.5f+side*lane,.995f);
                Fire(p,-Down,speed,Small,(i+group)%3,bloom:2,path:age=>
                {
                    float u=age*speed*scale/height;
                    float bow=.062f*(Sin(u*11+shift)-Sin(shift));
                    return p+At(-dir*(arc*u+bow),-u);
                });
            }
        }
    }

    void LateReverseBow(int t)
    {
        if(t%3!=0) return;
        // 倒箭从两肩射出。逐箭根据穿越顶边的时间和位置，衔接脚下第二程。
        int wave=t/39;
        for(int side=-1;side<=1;side+=2)
        for(int i=0;i<7;i++)
        {
            var p=source+new Vector2(side*76,-5)*scale;
            float limit=Atan2(width*.31f,p.Y);
            float a=-Down+side*limit*(.12f+i*.117f+.16f*Sin(phase+t*.13f+i));
            float speed=15+3*Sin(phase+i*3.18f+t*.89f);
            var v=Polar(a,speed*scale);
            int flight=(int)Ceiling(-p.Y/v.Y);
            Fire(p,a,speed,Arrow,wave%4,size:1,bloom:2);
            float x=p.X+v.X*flight;
            x=Math.Clamp(x,0,width);
            Fire(new(x,height),a,speed,Arrow,(wave+1)%4,size:1,hold:flight,bloom:flight);
        }
    }

    void LateSevenIssun(int t)
    {
        if(t%25==0)
        {
            for(int i=0;i<7;i++)
            for(int row=0;row<2;row++)
            for(int j=-6;j<=6;j++)
            {
                float b=phase+Tau*i/7+(j+row*.42f)*.049f+t*.019f;
                Fire(source,b,15-row*1.45f,Rice,i,.006f,size:1);
            }
        }
        // 历次加入的大玉不撤走，连同最初的七色双弧一起换向。
        ReadOnlySpan<int> colors=[3,2,5,0];
        ReadOnlySpan<int> entries=[17,48,186,234];
        for(int i=0;i<colors.Length;i++)
        {
            int age=t-entries[i];
            if(age<0 || age%24!=0) continue;
            float hand=i%2==0?1:-1;
            Ring(source,12,phase+hand*(age*.039f+i*1.3f),11+i,Large,colors[i],-hand*.005f);
        }
    }

    private Vector2 DrumPoint(int edge,float u)=>edge switch
    {
        0=>At(u,.022f), 1=>At(.978f,u), 2=>At(1-u,.978f), _=>At(.022f,1-u)
    };

    void LateSpiritDrum(int t)
    {
        // 一面鼓的七个落点依次敲响。后半轮四面夹击。
        for(int cycle=0;cycle<=5;cycle++)
        for(int edge=0;edge<4;edge++)
        {
            if(cycle<5 && edge!=Math.Max(0,cycle-1)) continue;
            int beat=t-(cycle switch {0=>0,1=>35,2=>76,3=>91,4=>106,_=>120});
            if(beat<0 || beat>36) continue;
            for(int i=0;i<7;i++)
            {
                int age=beat-2*i;
                var p=DrumPoint(edge,(i+.5f)/7);
                float a=Down+edge*Down;
                if(age==0)
                {
                    var start=source;
                    var bend=Polar(a+Down,69*scale);
                    Fire(start,a+PI,16,Medium,0,lifetime:12,path:k=>
                        Vector2.Lerp(start,p,k/12f)+bend*Sin(k*PI/12));
                }
                if(age==11) Fire(p,a,0,Medium,1,lifetime:12);
                if(age is not (12 or 17 or 22)) continue;
                for(int j=-2;j<=2;j++)
                {
                    var offset=Polar(a+Down,11*j*scale)-Polar(a,10*Abs(j)*scale);
                    Fire(p+offset,a,18,Rice,j==0?2:1,size:1);
                }
            }
        }
    }

    void LateSticking(int t)
    {
        int group=t/56, beat=t%56;
        int side=group%2==0?1:-1;
        float direction=side==1?PI:0;
        // 一侧连敲三排大玉，两次细珠夹在鼓点之间，再换手。
        if(beat is 0 or 19 or 40)
            for(int i=0;i<10;i++)
            {
                float wobble=Cos(phase+beat*.22f+i*1.05f);
                var p=At(.5f+side*.485f,(i+.5f+.17f*wobble)/10);
                Fire(p,direction,21+3*wobble,Large,1,side*.002f,bloom:2);
            }
        if(beat is not (8 or 29)) return;
        for(int i=0;i<27;i++)
        {
            float y=(i+.5f)/27;
            float bend=phase+group*1.72f+y*15+beat*.1f;
            var p=At(.5f+side*.49f,y);
            Fire(p,direction,18,Small,0,bloom:3,path:age=>
                p-new Vector2(side*(18*age+57*Sin(bend+age*.105f)*Min(1,age*.16f)),0)*scale);
        }
    }

    // 绀珠传
    void LateEagleShot(int t)
    {
        int wave=t/75, beat=t%75;
        if(beat==0) eagleOrigin=source;
        if(beat is 0 or 8)
            for(int i=0;i<32;i++)
                Fire(eagleOrigin,phase+i*Tau/32+beat*.22f,12,Bubble,2,bloom:4,lifetime:21);
        if(beat is 20 or 32)
            Ring(eagleOrigin,31,phase+t*.09f,13,Scale,1);
        if(beat>=18) return;
        // 烟团包住第一截弹道。鳞片在同一圈顶点上向两侧折弯，交织出星芒。
        for(int i=0;i<10;i++)
        {
            float a=phase+wave*.24f+Tau*i/10;
            for(int side=-1;side<=1;side+=2)
                Fire(eagleOrigin,a,11,Scale,0,waitAt:14,then:Polar(a+side*1.55f,14),
                    bloom:13,lifetime:78);
        }
    }
    private Vector2 eagleOrigin;

    void LateSeptember(int t)
    {
        if(t%77!=0) return;
        // 每朵花由六个独立小环组成。从施术者身边推出花冠，脱落时沿小环半径四散。
        for(int i=0;i<10;i++)
        {
            float bearing=phase+t/77*.24f+Tau*i/10;
            var start=source;
            var stem=Polar(bearing,246*scale);
            for(int j=0;j<6;j++)
            for(int k=0;k<12;k++)
            {
                float petal=-Down+j*Tau/6;
                float a=Tau*k/12+petal;
                var offset=(Polar(petal,40)+Polar(a,20))*scale;
                var exit=Polar(a+.19f*Sin(i*4.14f+k),(7+(j+k*3+i)%6)*scale);
                int release=22+(i+k)%3;
                Fire(start,bearing,14,Small,j,size:2,bloom:10,lifetime:77,path:age=>
                    start+stem*Min(1,age/17f)+offset*Min(1,age/14f)+exit*Max(0,age-release));
            }
        }
    }

    void LateIndigoDream(int t)
    {
        int beat=t%90;
        var start=source;
        if(beat<25)
        {
            // 蓝带从右侧向上绕行一圈，四个折角和边一起长大，再解开。
            for(int k=0;k<6;k++)
            {
                float u=(beat+k/6f)/25;
                float a=-u*Tau;
                float r=(105+46*u)/Max(Abs(Cos(a)),Abs(Sin(a)));
                int split=32-beat;
                var exit=Polar(a-.56f+Sin(a*4)*.47f,11*scale);
                Vector2 AtAge(int age)
                {
                    int ageOnBand=Math.Min(split,age);
                    return start+Polar(a-.013f*(beat+ageOnBand),(r+3.6f*ageOnBand)*scale)
                        +exit*Max(0,age-split);
                }
                Fire(AtAge(0),a,4,Dream,0,bloom:2,path:AtAge);
            }
        }
        if(beat is <27 or >=54) return;
        for(int k=0;k<7;k++)
        {
            // 粉色线头一边绕大环、一边自转，并非同时出现的多路放射弹。
            float u=(beat-27+k/7f)/27;
            float b=Down+Tau*u;
            float a=Tau*7*u;
            var p=start+(Polar(b,141)+Polar(a,47))*scale;
            Fire(p,b,4,Dream,1,waitAt:56-beat,then:Polar(a+b,10),bloom:2);
        }
    }

    private Vector2[]? egretLights;
    void LateEgret(int t)
    {
        // 每 25 拍换向，第八趟结束仍让余光走完。存下发射点，避免光条跟着本体平移。
        egretLights ??= new Vector2[26];
        for(int cycle=Math.Max(0,t/25-1);cycle<=Math.Min(7,t/25);cycle++)
        {
            int beat=t-cycle*25;
            int slot=cycle%2*13;
            float side=(cycle&1)==0?1:-1;
            if(beat<13)
            {
                egretLights[slot+beat]=source;
                Fire(source,0,0,Medium,0,bloom:2,lifetime:8);
            }
            for(int i=0;i<26;i++)
            {
                int age=beat-i/2;
                if(age<0 || age>=22) continue;
                float u=i/25f;
                var p=egretLights[slot+i/2];
                for(int k=0;k<3;k++)
                {
                    float a=Down+side*((u-.5f)*4.65f+k*Tau/3);
                    // Long luminous feathers unfurl along the recorded flight,
                    // stay attached at the root, then slide away as a fan.
                    float d=Max(0,age-14)*54*scale;
                    float length=(age<5?4:Min(10,age-3))*54*scale;
                    Beam(p+Polar(a,d),a,0,6.8f*scale,age,5,17,length:length,ink:k==1?1:0);
                }
            }
        }
    }

    void LateGrazeInferno(int t)
    {
        if(t%20!=0) return;
        // 没有预留的缺口。擦弹判定命中时只冻结被擦过的珠子，后排仍在向外推进。
        float bearing=phase+t*.031f;
        // The leading ring should read as a continuous white cord until grazed.
        int beads=Math.Clamp((int)Round(height*.38f),160,368);
        Ring(source,beads,bearing,14,Small,0,size:1);
        Ring(source,32,bearing+PI/32,11,Medium,1);
    }

    // Each seed follows the chord from Junko's hand to a real edge. The beam
    // starts on the following beat, at the exact last centre of the orb.
    const int LilyFlight=10;
    private float lilyCenter;
    readonly record struct LilyAim(Vector2 Root, Vector2 Inward, int Id);
    LilyAim[][]? lilyVolleys;

    LilyAim[] AimLilies(int volley)
    {
        var targets=LockOn(volley);
        if(targets.IsEmpty) return [new(new(source.X,height),-Vector2.UnitY,-1)];
        var aims=new LilyAim[targets.Length];
        for(int j=0;j<targets.Length;j++)
        {
            var target=targets[j];
            var root=RayToWall(source,target.Position-source,out var inward);
            aims[j]=new(root,inward,target.Id);
        }
        return aims;
    }

    void LateKillingLily(int t)
    {
        int cycle=t/116;
        t%=116;
        ReadOnlySpan<int> launches = [0,16,32,48,72];
        for (int i=0;i<launches.Length;i++)
        {
            int age=t-launches[i];
            if (age<0 || age>LilyFlight+21) continue;
            if (i==4)
            {
                // Three downward flowers and a pair crossing from the side
                // walls. In the film the side-wall seeds land a beat apart.
                if(age==0) lilyCenter=Math.Clamp(source.X/width,.20f,.80f);
                for (int j=-1;j<=1;j++)
                    LilySeed(At(lilyCenter+.17f*j,0),Vector2.UnitY,age,true);
                LilySeed(At(1,.52f),-Vector2.UnitX,age-1,true);
                LilySeed(At(0,.64f),Vector2.UnitX,age-2,true);
            }
            else
            {
                // A new throw can overlap an older bloom. Keep each impact
                // fixed even after the caster moves or LockOn rotates.
                lilyVolleys??=new LilyAim[4][];
                if(age==0) lilyVolleys[i]=AimLilies(cycle*4+i);
                foreach(var aim in lilyVolleys[i])
                    LilySeed(aim.Root,aim.Inward,age,false,aim.Id);
            }
        }
    }

    void LilySeed(Vector2 root,Vector2 axis,int age,bool finale,int target=-1)
    {
        if (age<0) return;
        if (age==0)
        {
            var origin=source;
            var v=(root-origin)/LilyFlight;
            Fire(origin,Atan2(v.Y,v.X),v.Length()/scale,Bubble,3,size:3,
                target:target,lifetime:LilyFlight, path:n=>n>=LilyFlight ? root : Vector2.Lerp(origin,root,n/(float)LilyFlight));
        }
        int bloom=age-LilyFlight;
        if (bloom<0) return;
        float angle=Atan2(axis.Y,axis.X);
        if (bloom==0)
            Fire(root,angle,0,Lily,0,size:7,lifetime:7);
        // Scattered seeds follow the impact, not the cast.
        if (bloom is 4 or 7 or 10)
        {
            int n=finale ? 5 : 10;
            for(int j=0;j<n;j++)
            {
                float a=angle+((j+.5f)/n-.5f)*2.84f+.09f*Sin(j*1.48f+bloom);
                Fire(root,a,10+(j*7+bloom*3)%11,Small,1);
            }
        }
        var normal=new Vector2(-axis.Y,axis.X);
        float length=axis.X==0 ? height : width;
        float open=Min(1,(bloom+1)/6f);
        float spread=Min(length*.235f,(finale?100:168)*scale)*Min(1,(bloom+2)/7f);
        float fold=1-.66f*Math.Clamp((bloom-13)/7f,0,1);
        Beam(root,angle,0,12*scale,bloom,5,14,length:length*open,ink:0);
        // The live part of each petal grows out of the point of impact.
        // Curve and collision use the same endpoints, including the crossing.
        for(int side=-1;side<=1;side+=2)
        {
            var p=root;
            for(int k=1;k<=12;k++)
            {
                float u=open*k/12;
                var end=root+axis*(u*length)+normal*(side*spread*fold*Sin(PI*1.32f*u));
                var delta=end-p;
                Beam(p,Atan2(delta.Y,delta.X),0,3*scale,bloom,3,16,length:delta.Length(),ink:1);
                p=end;
            }
        }
    }

    // At the outer edge of the fan there must be room for a visitor between
    // adjacent pearls. Each subsequent ring is exactly half a pitch out.
    int ColdLanes => Math.Clamp(2*(int)Round((height-source.Y-44)*PI/(54*Max(1,scale*.8f))),24,112);
    float ColdSpeed => Max(18,19*scale);
    const int ColdGroup=28, ColdStep=3, ColdRows=8;
    void LateShiveringStar(int t)
    {
        int age=t%ColdGroup;
        if(age%ColdStep!=0 || age/ColdStep>=ColdRows) return;
        int row=age/ColdStep;
        float pitch=Tau/ColdLanes;
        Ring(source,ColdLanes,Down+((row&1)==0 ? -.25f : .25f)*pitch,ColdSpeed/scale,Small,row&1);
    }

    // Choose the two gaps straddling the visitor's original bearing. Aim
    // for the next row, keeping ordinary hit, edge and neighbour checks.
    bool ColdStepFor(PlayRunner runner, out Vector2 move, out int horizon)
    {
        move=default; horizon=LookAhead;
        Vector2 offset=runner.Pos-source, home=runner.Home-source;
        float radius=offset.Length();
        float launch=Tick-Release+1-radius/ColdSpeed;
        int group=(int)Floor(launch/ColdGroup);
        int row=(int)Ceiling((launch-ColdGroup*group-.42f)/ColdStep);
        if (row>=ColdRows) { row=0; group++; }
        int fired=group*ColdGroup+row*ColdStep;
        float arrival=fired-launch;
        if (fired<0 || fired>Min(AttackTicks-1,Tick-Release) || arrival>4 || radius<1) return false;
        float pitch=Tau/ColdLanes;
        float lane=Round((Atan2(home.Y,home.X)-Down)*2/pitch);
        float shift=(((int)lane+row)&1)==0 ? .25f : -.25f;
        var goal=source+Polar(Down+(lane*.5f+shift)*pitch,radius);
        horizon=Math.Clamp((int)Round(arrival)+1,1,4);
        move=(Bound(goal)-runner.Pos)/horizon;
        if(move.LengthSquared()>18*18*scale*scale) move=Vector2.Normalize(move)*(18*scale);
        return true;
    }

    // 月心触边时仍露出半个月。每条轨迹只含一段直线和贴边停顿，
    // 让六拍预判读到落点，但不能提前知道停顿结束时来客会在哪里。
    const int LunarRest=7, LunarEntry=22, LunarInterval=84;
    readonly record struct LunarLeg(PlayBullet? Body, int Hit, bool Downward);
    LunarLeg[]? satellites;
    int lunarCursor;

    Target LunarLock()
    {
        if(runners.Length==0) return new(-1,At(.5f,.5f));
        // Each moon already exists. Distribute those bodies instead of cloning
        // the stage hazard per guest. Reuse a lock if three guests are busy.
        var occupied=new HashSet<int>();
        foreach(var leg in satellites!)
            if(leg.Body is {TargetId:>=0} b) occupied.Add(b.TargetId);
        bool share=occupied.Count>=MaxLocks || occupied.Count>=runners.Length;
        for(int i=0;i<runners.Length;i++)
        {
            var r=runners[lunarCursor];
            lunarCursor=(lunarCursor+1)%runners.Length;
            if(occupied.Contains(r.Id)==share)
                return new(r.Id,r.Pos);
        }
        var fallback=runners[lunarCursor];
        return new(fallback.Id,fallback.Pos);
    }

    // Choose the first wall intersected by the ray through the snapshot.
    // Runners lie strictly inside the playfield, even on very wide screens.
    Vector2 RayToWall(Vector2 from,Vector2 direction,out Vector2 inward)
    {
        if(direction==Vector2.Zero) direction=Vector2.UnitY;
        float dx=direction.X>0 ? (width-from.X)/direction.X :
            direction.X<0 ? -from.X/direction.X : float.PositiveInfinity;
        float dy=direction.Y>0 ? (height-from.Y)/direction.Y :
            direction.Y<0 ? -from.Y/direction.Y : float.PositiveInfinity;
        var end=from+direction*Min(dx,dy);
        if(dx<dy)
        {
            end.X=direction.X>0 ? width : 0;
            inward=direction.X>0 ? -Vector2.UnitX : Vector2.UnitX;
        }
        else
        {
            end.Y=direction.Y>0 ? height : 0;
            inward=direction.Y>0 ? -Vector2.UnitY : Vector2.UnitY;
        }
        return Vector2.Clamp(end,Vector2.Zero,new(width,height));
    }

    void LateLunarImpact(int t)
    {
        satellites??=new LunarLeg[4];
        if(t==0 && runners.Length>0) lunarCursor=(int)((uint)Seed%(uint)runners.Length);
        for(int slot=0;slot<satellites.Length;slot++)
        {
            ref var leg=ref satellites[slot];
            bool first=t==slot*LunarInterval;
            if(first || leg.Body!=null && t==leg.Hit+LunarRest+1)
            {
                Vector2 start=first ? source : leg.Body!.Pos;
                if(!first)
                {
                    bullets.Remove(leg.Body!);
                    leg=default;
                }
                var target=first ? new Target(-1,new(start.X,height)) : LunarLock();
                var edge=first ? target.Position : RayToWall(start,target.Position-start,out _);
                int travel=first ? LunarEntry :
                    Math.Clamp((int)Round(Vector2.Distance(start,edge)*15/Max(height,width*.56f)),5,27);
                int hit=t+travel-1;
                if(hit>=AttackTicks) continue;
                int radius=Math.Clamp((int)Round(Min(height,width)*.105f),32,220);
                Fire(start,target.From(start),0,Moon,0,size:radius-ShotSizes.Radius(Moon),
                    target:target.Id,bloom:first ? 3 : 0,lifetime:travel+LunarRest,
                    path:k=>k>=travel ? edge : Vector2.Lerp(start,edge,k/(float)travel));
                // A side impact also sends a horizontal row, never a vertical
                // curtain. Its upper/lower origin follows the incoming stroke.
                leg=new(bullets[^1],hit,edge.Y>=start.Y);
            }
            if(leg.Body==null || leg.Hit!=t) continue;
            for(int i=0;i<35;i++)
            {
                float x=(i+.5f+.26f*Sin(i*1.39f+t))/35;
                float speed=14+3.8f*Sin(i*.47f+phase+slot)+i%3*1.32f;
                Fire(At(x,leg.Downward?.01f:.99f),(leg.Downward?Down:-Down)+.025f*Cos(i),
                    speed,Star,1+i%2,bloom:2);
            }
        }
    }
}
