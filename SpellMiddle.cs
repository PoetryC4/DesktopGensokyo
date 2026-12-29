using System.Numerics;
using static System.MathF;
using static Shot;

internal static partial class SpellBook
{
    private static SpellCard[] MiddleCards() =>
    [
        new(37,Figure.HarvestPromise,"丰收「谷物神的允诺」",Post.High,"六簇谷穗的金芒穿过彼此，红米沿光路追出",[0xffca54,0xffed97,0xfd7849,0xe63241]),
        new(38,Figure.GreatBellFire,"悲运「大钟婆之火」",Post.High,"八条火舌盘成钟口，外缘的火珠先散，内圈接连涌出",[0xf93355,0xff6393,0xff7753,0xffade4]),
        new(39,Figure.KappaFalls,"水符「河童之幻想大瀑布」",Post.High,"整道水线先压低，浪花向上翻，瀑布从左到右分段倾落",[Sky,Blue,0xb8edff,Aqua]),
        new(33,Figure.PeerlessWind,"「无双风神」",Post.Roving,"浅绿米雨渐密，迟来的赤色横风自两侧交替掠过",[0xb6fba6,0x70eacc,0xff504b,0xff9991]),
        new(33,Figure.RadiantNation,"塞符「天上天下的照国」",Post.High,"成对的金羽一圈圈展开，明亮的光环自后方穿过羽列",[Yellow,0xffa729,0xffeb96,White]),
        new(41,Figure.FamilySecret,"秘术「一脉单传之弹幕」",Post.High,"内外两层五芒星先分开，星笔的末梢卷起再四散",[0xa398ff,0xffd5a2,0x66c7ff,0xff9a6a]),
        new(42,Figure.YamatoTorus,"神秘「大和环面」",Post.High,"翡翠梭弹先左后右弯成两道宽弧，三层长带交替穿过彼此",[0x47eaa6,0xa9ffef,0x58d7ef,0x68fe72]),
        new(43,Figure.ShrineRitual,"开宴「二拜二拍一拜」",Post.High,"两拜扫出朱线，空心大玉夹着蓝珠扑向来客，青光收尾",[0x707dfb,0xb0acff,White,0xff8763,0x5ad4fc]),
        new(43,Figure.RainFrog,"土著神「小小青蛙不输风雨」",Post.High,"白色水柱向上打弯，水冠展开后才降下冰蓝米雨",[0x92dbff,0xb9f4ff,0x5f91fa,0x53eeeb]),

        new(47,Figure.MiasmaFever,"瘴气「原因不明的热病」",Post.High,"三团毒雾同时凝聚、松脱换色，中心与两翼逆向旋开",[0xff7056,0xff9ca4,0xf590ff,0xd476ed]),
        new(48,Figure.ShiroAsh,"开花爷爷「小白的灰烬」",Post.Roving,"一颗青球分出六枝，粉花沿枝开成红花再落作青珠",[0x6be054,0xffa4c5,0xff746f,0xffdfe8]),
        new(51,Figure.AncientNeedles,"赎罪「古时之针与痛楚的怨灵」",Post.High,"淡蓝怨灵旋开引路，成排赤针在灵火之间摇摆",[0xf4484c,0xffb2aa,0xc2ecff,0xa1a5ff]),
        new(52,Figure.RunawayFusion,"核热「核反应失控」",Post.High,"白热核球先向外撑开，三股深蓝粒子流再从空心卷出",[0xfe5042,0xff9571,0x445dea,0x7898ff]),
        new(53,Figure.UnconsciousGene,"深层「无意识的基因」",Post.Roving,"青蓝双链沿回环的轨迹交叉，尾端一节节松脱",[0x51fb9e,0x4977ff,0xb9ffd5,0x9baeff]),
        new(53,Figure.SubterraneanRose,"「地底蔷薇」",Post.Center,"橙蓝蔷薇沿红蓝圆环相向滚动，花弧逐轮变长",[0x426cfb,0xff5b44,0x3063ff,0xff921d]),

        new(54,Figure.GoldScanner,"搜符「黄金探测器」",Post.Roving,"六道金线探路，探针逐根扫到屏幕边缘，触壁才撒下金屑",[0xffd24e,0xfff19b,0xffaf38,White]),
        new(55,Figure.NightTrain,"化铁「备用伞特急夜晚狂欢号」",Post.High,"两侧列车错时往返，蓝色车窗间穿过一阵阵红色放射弹",[0x5677ff,0x65d7ff,0xf83b49,0xff7381]),
        new(55,Figure.UmbrellaFlash,"光晕「唐伞惊吓闪光」",Post.High,"伞缘凝成光环，伞骨在预告后突然闪亮，下一圈错开半格",[0xee95ff,0xfe596c,0x7387ff,0xf9d5ff]),
        new(58,Figure.FlawlessVajra,"法灯「无瑕佛法之独钴杵」",Post.Center,"碧绿长杵从一字转为十字，再分开绕行，红米从中央涌出",[0x47ed47,0xabff67,0xff6054,0xffac93]),
        new(59,Figure.Superhuman,"超人「圣白莲」",Post.Roving,"横纵疾驰的银线先后交叠，旧折线松成弯曲的珠链",[0x829bff,0xd1e6ff,0x7179ec,0xc8a2ff]),
        new(60,Figure.HeianDream,"「平安京的恶梦」",Post.Center,"朱线拆成错行红珠又合拢，白影穿街过巷，终成棋盘",[0xff4056,0xff99aa,White,0xffdbed]),
        new(60,Figure.Yorimasa,"恨弓「源三位赖政之弓」",Post.High,"成对光矢朝天张开，第二重弓从上方扫回并洒下白羽",[0xecadff,0xff74af,0xffdaec,0xc9bdff])
    ];
}

internal sealed partial class PlayField
{
    private void MiddlePattern(int t)
    {
        switch (Card.Figure)
        {
            case Figure.HarvestPromise: MiddleHarvest(t); break;
            case Figure.GreatBellFire: MiddleBell(t); break;
            case Figure.KappaFalls: MiddleFalls(t); break;
            case Figure.PeerlessWind: MiddleWind(t); break;
            case Figure.RadiantNation: MiddleSunlight(t); break;
            case Figure.FamilySecret: MiddlePentagrams(t); break;
            case Figure.YamatoTorus: MiddleTorus(t); break;
            case Figure.ShrineRitual: MiddleClap(t); break;
            case Figure.RainFrog: MiddleFrog(t); break;
            case Figure.MiasmaFever: MiddleFever(t); break;
            case Figure.ShiroAsh: MiddleAsh(t); break;
            case Figure.AncientNeedles: MiddleNeedles(t); break;
            case Figure.RunawayFusion: MiddleFusion(t); break;
            case Figure.UnconsciousGene: MiddleHelix(t); break;
            case Figure.SubterraneanRose: MiddleRose(t); break;
            case Figure.GoldScanner: MiddleGold(t); break;
            case Figure.NightTrain: MiddleTrain(t); break;
            case Figure.UmbrellaFlash: MiddleUmbrella(t); break;
            case Figure.FlawlessVajra: MiddleVajra(t); break;
            case Figure.Superhuman: MiddleDash(t); break;
            case Figure.HeianDream: MiddleCity(t); break;
            case Figure.Yorimasa: MiddleBow(t); break;
        }
    }

    // TH10 P3. The rays from different parts of the ear cross before
    // spreading. A shower follows the same lines while they fade.
    void MiddleHarvest(int t)
    {
        int age=t%30, rays=compact ? 4 : 6;
        for(int i=0;i<6;i++)
        {
            float a=phase+i*Tau/6+t/30*.31f;
            var ear=source+Polar(a,68*scale);
            if(age==0) Fire(ear,a,0,Medium,0,bloom:3,lifetime:10);
            for(int j=0;j<rays;j++)
            {
                float angle=a+PI+(j-(rays-1)*.5f)*Tau/(rays*6);
                if(age<=18) Beam(ear,angle,0,4*scale,age,8,9,ink:i&1);
                if(age is 10 or 13 or 16 or 19)
                    Fire(ear,angle,16+(age-10)*.48f,Rice,2+(j&1),size:1);
            }
        }
    }

    // The eight arms are a single coiled shell. Leave an empty centre
    // behind it, then break the outer rows before the inner ones.
    void MiddleBell(int t)
    {
        int row=t%47;
        if(row>=25) return;
        int side=(t/47%2==0 ? 1 : -1);
        for(int k=0;k<8;k++)
        {
            float a=phase+k*Tau/8+side*row*.104f;
            float scatter=Sin(k*33.1f+row*5.53f+phase);
            int split=26-row/2;
            Fire(source,a,12+row*.12f,Small,(row/5)&1,side*.009f,
                waitAt:split,then:Polar(a+scatter*.8f,10+scatter*4),size:3,releaseInk:2);
            if(row<22 && row%2==0)
                Fire(source,a+.058f*side,11+row*.14f,Small,1,side*.009f,
                    waitAt:split,then:Polar(a-scatter*.66f,8+row*.17f),size:1);
            if(row==12)
                Fire(source,a,13,Bubble,3,waitAt:20,then:Polar(a+side*.38f,11),size:6,bloom:4);
        }
    }

    void MiddleFalls(int t)
    {
        // The foam runs unbroken across the screen before any water
        // spills over the lip. The pouring section then travels sideways.
        int n=compact ? 17 : 29;
        if(t%2!=0) return;
        float y=.055f+.32f*Min(1,t/24f)+.018f*Sin(t*.075f);
        float centre=.5f-.43f*Cos((t-16)*.074f);
        for(int i=0;i<n;i++)
        {
            float x=(i+.5f+.26f*Sin(3.2f*i+t))/n;
            float u=Sin(5.75f*i+t*1.73f+phase);
            var lip=At(x,y+.009f*u);
            Fire(lip,Down,0,Small,2,hold:5,lifetime:5,size:2);
            if((i+t/2)%4==0)
                Fire(lip,-Down+u*.56f,6+4*Abs(u),Small,2,gravity:.93f,lifetime:16);
            if(t>=16 && Abs(x-centre)<.23f+.10f*u)
                Fire(lip,Down+u*.26f,9+u*4,Small,i%2,gravity:.37f,bloom:3,size:2);
        }
    }

    void MiddleWind(int t)
    {
        // Survive a thin shower first. Only in the second half do flat
        // blades enter independently from both sides, above the lower lane.
        int streams=(compact?3:5)+Math.Min(6,t/17);
        for(int i=0;i<streams;i++)
        {
            float w=phase+i*9.1f+1.98f*t;
            float x=(i+.5f+.46f*Sin(w))/streams;
            Fire(At(x,0),Down+.28f*Sin(t*.07f)+.31f*Cos(w*5),11+4*Sin(w*3),
                Rice,i&1,.006f*Cos(w),size:1);
        }
        if(t<43) return;
        for(int lane=0;lane<4;lane++)
        {
            int launch=t-43-lane*4;
            int age=launch%17;
            if(launch<0 || age>14) continue;
            bool left=(lane+launch/17)%2==0;
            float u=phase+lane*2.5f+launch/17*4.4f;
            var edge=At(left?0:1,.35f+.24f*Sin(u));
            float angle=(left?0:PI)+.085f*Cos(u);
            float lead=Math.Clamp((age-4)*.19f,0,1);
            float tail=Math.Clamp((age-9)*.19f,0,1);
            float length=age<5 ? width : (lead-tail)*width;
            Beam(edge+Polar(angle,width*tail),angle,0,6*scale,age,5,10,length:length,ink:lane%2+2);
        }
    }

    void MiddleSunlight(int t)
    {
        // The gold feathers occur in pairs, the tight white ring overtakes
        // them, and each later burst catches up with more of the earlier one.
        int ways=compact?18:27;
        int age=t%18;
        if(age is 0 or 6 or 12)
        {
            float start=phase+.07f*(t/18)+age*.019f;
            for(int i=0;i<ways;i++)
            for(int side=-1;side<=1;side+=2)
                Fire(source,start+i*Tau/ways+side*.017f,11+age*.16f,Scale,side>0?1:0,size:2);
        }
        if(age==9 || t>=54 && age==16)
            Ring(source,compact?42:68,phase+t*.03f,20,Small,2);
    }

    void MiddlePentagrams(int t)
    {
        // Stagger concentric stars at the origin. Each entire star travels
        // out as a rigid shape before its five strokes curl and separate.
        int cycle=t/62, age=t%62, steps=compact?7:10;
        if(age>=steps*2) return;
        int band=age/steps;
        float radius=(band==0?93:68)*scale;
        for(int k=0;k<5;k++)
        {
            float b=Down+(k+.5f*band)*Tau/5+cycle*.33f;
            var reach=Polar(b,(band==0?247:132)*scale);
            for(int edge=0;edge<5;edge++)
            {
                float p=b+edge*Tau*2/5;
                float u=(age%steps)/(float)steps;
                var v=Vector2.Lerp(Polar(p,radius),Polar(p+Tau*2/5,radius),u);
                var origin=source;
                var turn=Polar(p+Down,(1-2*band)*(6+u*5)*scale);
                Fire(origin+v,p,0,Small,band,bloom:3,lifetime:72,
                    path:tick=>{
                        float dt=tick+age;
                        float spread=Math.Clamp((dt-steps)/16,0,1);
                        float curl=Max(0,dt-35);
                        return origin+reach*spread+v+turn*curl+Polar(p,curl*curl*.24f*scale);
                    });
            }
        }
    }

    void MiddleTorus(int t)
    {
        // One side opens before the other. Broad, near-horizontal launch
        // angles bend downwards. Three rows cross, then open again.
        for(int side=-1;side<=1;side+=2)
        {
            if(side>0 && t<8) continue;
            for(int i=-1;i<=1;i++)
            {
                float a=Down+side*(1.27f+.44f*Cos(.136f*t)+i*.105f);
                Fire(source,a,15+i*1.6f,Rice,i+1,-side*.031f,gravity:.17f,size:4,lifetime:63);
            }
        }
    }

    void MiddleClap(int t)
    {
        // Two successive bows start in the lower left, sweeping up.
        // The blue rays and a pair of compressed bubble clouds mark the claps.
        int age=t%46;
        for(int k=0;k<3;k++)
        {
            int j=age-k*11;
            if(j<0 || j>=22) continue;
            float angle=1.98f+.094f*Max(0,j-5);
            for(int i=-2;i<=2;i++)
                Beam(source,angle+i*.041f,j<5?0:.094f,3*scale,j,5,17,ink:k==2?4:3);
        }
        if(age<6)
            for(int i=-3;i<=3;i++)
                Fire(source,-Down+i*.26f,9+age*1.1f,i%3==0?Bubble:Small,i&1,size:i%3==0?6:2);
        if(age is not (15 or 18 or 34 or 37)) return;
        foreach(var target in LockOn(t/46*2+(age>=34?1:0)))
        {
            float a=target.From(source);
            for(int i=-5;i<=5;i++)
            {
                Fire(source,a+i*.056f,15+Cos(i*2.1f+age)*4,Small,(i+5)&1,target:target.Id,size:2);
                if(i%3==0) Fire(source,a+i*.085f,13+Sin(age),Bubble,0,size:9,target:target.Id);
            }
        }
    }

    void MiddleFrog(int t)
    {
        // The fountain oscillates mainly above the caster. Only after
        // its first crest does the second, falling layer spread underneath.
        var origin=source;
        for(int side=-1;side<=1;side+=2)
        for(int i=0;i<4;i++)
        {
            // Both jets double back around their crests. The emission
            // phase changes continuously, so the dotted loops travel too.
            float wobble=.75f*i+.12f*t;
            float speed=side*(11+i*1.8f)*scale;
            float lift=7+1.7f*i;
            Fire(origin,0,0,Small,i%2,size:3,lifetime:48,path:age=>
            {
                float theta=.28f*age+wobble;
                float x=speed*(age+5.9f*(Sin(theta)-Sin(wobble)));
                float y=scale*(age*(.32f*age-lift)+48*(Cos(theta)-Cos(wobble)));
                return origin+new Vector2(x,y);
            });
        }
        if(t>=13 && t%2==1)
        {
            int n=compact?10:16;
            for(int i=0;i<n;i++)
            {
                float u=Sin(phase+i*3.75f+t*3.42f);
                float a=Down+(i-(n-1)*.5f)*(2.3f/n)+u*.137f;
                Fire(source,a,10+3*u,Rice,2+i%2,gravity:.19f,size:1);
            }
        }
    }


    // TH11. All three colonies swell together. The delay is measured
    // against the round clock so every ring breaks on the same beat.
    void MiddleFever(int t)
    {
        int age=t%40, cycle=t/40;
        if(age>12 || age%2!=0) return;
        for(int k=-1;k<=1;k++)
        {
            bool central=k==0;
            int ink=(central?0:2)^(cycle%2*2);
            var centre=source+new Vector2(188*k,central?0:-72)*scale;
            float side=(ink==0?1:-1);
            int n=(compact?14:22)+(central?8:0);
            for(int i=0;i<n;i++)
            {
                float a=phase+i*Tau/n+side*age*.08f;
                float radius=(central?1:.68f)*(121-7*age)*scale;
                float driftSpeed=(11+3*Sin(i*1.75f+age))*scale;
                Fire(centre,a,0,Small,ink+((age/2)&1),size:2,lifetime:73,path:tick=>
                {
                    float dt=tick+age;
                    float split=Max(0,dt-18);
                    return centre+Polar(a+side*(dt*.028f+.011f*split),
                        radius*Min(1,tick/6f)+split*driftSpeed);
                });
            }
        }
    }

    private Vector2 ashOrigin, previousAshOrigin;

    void MiddleAsh(int t)
    {
        // Grow the flowers on the path just traced by the six green balls.
        // A branch turns red before its petals come loose as green grains.
        int age=t%35;
        if(age==0)
        {
            previousAshOrigin=ashOrigin;
            ashOrigin=source;
        }
        for(int row=6;row<=28;row+=2)
        {
            int swell=4+row/8;
            int launch=t-row-swell-20;
            if(launch<0 || launch%35!=0) continue;
            var start=launch/35==t/35?ashOrigin:previousAshOrigin;
            for(int k=0;k<6;k++)
            for(int side=-1;side<=1;side+=2)
            {
                float a=phase+launch/35*.72f+k*Tau/6;
                float aim=a+side*(.78f+.24f*Sin(row));
                var bloom=start+Polar(a,16*(row-4)*scale)+Polar(aim,swell*5*scale);
                Fan(bloom,2,aim,1.1f,9,Small,0);
            }
        }
        if(age<4)
        {
            if(age==0) Fire(ashOrigin,0,0,Bubble,0,bloom:3,size:14,lifetime:4);
            return;
        }
        if(age>28 || age%2==1) return;
        for(int i=0;i<6;i++)
        {
            float a=phase+t/35*.72f+i*Tau/6;
            if(age==4)
            {
                Fire(ashOrigin,a,16,Bubble,0,size:10);
                continue;
            }
            var tip=ashOrigin+Polar(a,16*(age-4)*scale);
            for(int j=-1;j<=1;j+=2)
            {
                float aim=a+j*(.78f+.24f*Sin(age));
                int swell=4+age/8;
                Fire(tip,aim,5,Blossom,1,waitAt:swell,hold:15,releaseInk:2,
                    then:Vector2.Zero,lifetime:swell+20,size:4);
                // A second, smaller bud fills in the stem.
                if(!compact) Fire(tip,aim,2.5f,Blossom,3,waitAt:swell,hold:15,
                    releaseInk:2,then:Vector2.Zero,lifetime:swell+20);
            }
        }
    }

    void MiddleNeedles(int t)
    {
        // The blue spirits form the leading front. The red needle rows
        // follow in waves with a small back-and-forth change of bearing.
        if(t%3==0)
        {
            int n=compact?8:12;
            for(int j=0;j<n;j++)
            {
                float a=phase+j*Tau/n+t*.074f;
                Fire(source,a-.85f,14,Flame,2,.031f,waitAt:13,then:Polar(a,15),size:4);
                Fire(source,a-.92f,13,Small,3,.031f,waitAt:13,then:Polar(a-.07f,14));
            }
        }
        if(t<8 || t%2!=0) return;
        int count=compact?18:28;
        for(int i=0;i<count;i++)
        {
            float a=phase+i*Tau/count+.15f*Sin(t*.22f);
            Fire(source,a,15+Sin(i*3+t*.1f),Needle,i%6==0?1:0,-.006f,size:2);
        }
    }

    void MiddleFusion(int t)
    {
        int age=t%36;
        // The white front clears the centre before any blue particles
        // appear. Neighbouring nuclei touch at first, then open a way out.
        if(age==0)
            Ring(source,9,phase+t*.008f,19,SunOrb,0,size:Math.Clamp((int)(64*scale),39,71)-25);
        if(age<9 || age>29) return;
        int side=t/36%2==0?1:-1;
        for(int i=0;i<3;i++)
        for(int j=0;j<(compact?3:5);j++)
        {
            float a=phase+i*Tau/3+side*(age*.231f+.049f*j);
            float jitter=Sin(phase+i*4+age*1.29f+j*3.6f);
            Fire(source,a+.135f*jitter,10+j*1.5f+2*jitter,Small,2+(j&1),side*.012f,size:2);
        }
    }

    // Keep the sprite in the desktop flight band and away from the guests;
    // the spell's moving tip can complete the rest of the route below it.
    void MiddleTravel(Vector2 wanted)
    {
        drift=0;
        var next=Vector2.Clamp(wanted,new(42,158),new(width-42,height*.5f));
        if(Vector2.Distance(source,next)>65*scale)
            next=source+Vector2.Normalize(next-source)*(65*scale);
        foreach(var r in runners)
            if(Vector2.DistanceSquared(r.Pos,next)<76*76) return;
        source=next;
    }

    void MiddleHelix(int t)
    {
        Vector2 Track(float beat)
        {
            float u=beat*.042f;
            return At(.5f-.326f*Sin(u)-.085f*Sin(u*2.3f),.49f-.235f*Cos(u*2));
        }
        MiddleTravel(Track(t));
        for(int j=0;j<3;j++)
        {
            float beat=t+j/3f;
            var centre=Track(beat);
            var tangent=Vector2.Normalize(Track(beat+.05f)-Track(beat-.05f));
            var normal=new Vector2(-tangent.Y,tangent.X);
            for(int s=-1;s<=1;s+=2)
            {
                float d=s*Sin(beat*.3927f);
                var at=centre+normal*(d*72*scale);
                float a=Atan2(normal.Y,normal.X)+(s<0?PI:0)+d*.32f;
                Fire(at,a,0,Small,s>0?0:1,hold:24,then:Polar(a,8+3*d),size:2);
                if(j==0) Fire(at,a,0,Medium,s>0?2:3,bloom:2,lifetime:2,size:3);
            }
        }
    }

    void MiddleRose(int t)
    {
        // Each arc rides the very same expanding circumference as its
        // sparse ring. The two colours move in opposite angular directions.
        int gap=t<75?15:10;
        if((t<75?t:t-75)%gap!=0) return;
        int cycle=t<75?t/15:5+(t-75)/10;
        int ink=cycle&1;
        float dir=ink==0?1:-1;
        float span=.95f+.71f*(cycle%6);
        float start=phase+dir*cycle*.59f;
        var centre=source;
        int flowers=(int)(span*(compact?15:21));
        Ring(centre,compact?44:68,start,11,Small,ink,size:1);
        for(int j=0;j<flowers;j++)
        {
            float a=start+span*j/flowers;
            Fire(centre,a,11,Rosette,2+ink,size:5,lifetime:90,
                path:tick=>centre+Polar(a+dir*.214f*tick,11*scale*tick));
        }
    }

    // TH12. A probe only scatters grains after the tip actually hits the
    // wall. The first six feelers then give way to a travelling fan.
    private Vector2 goldOrigin;

    void MiddleGold(int t)
    {
        int sweep=t/23, age=t%23;
        if(age==0)
        {
            goldOrigin=source;
            Fire(goldOrigin,0,0,Medium,1,bloom:5,size:6,lifetime:5);
        }
        int count=sweep==0?6:compact?13:19;
        for(int i=0;i<count;i++)
        {
            float u=(i+.5f)/count;
            int elapsed=age-(sweep==0?0:(int)(u*11));
            if(elapsed<0 || elapsed>12) continue;
            float angle=sweep==0?-Down+i*Tau/6:-(sweep-1)*Down+(1-2*u)*.94f;
            var p=goldOrigin+Polar(angle,55*scale);
            var v=Polar(angle,1);
            float x=(v.X>0?width-p.X:p.X)/Max(.0001f,Abs(v.X));
            float y=(v.Y>0?height-p.Y:p.Y)/Max(.0001f,Abs(v.Y));
            float reach=Min(x,y);
            int travel=4+(int)Min(5,reach/(125*scale));
            Beam(p,angle,0,4*scale,elapsed,3,travel,ink:i%2,
                length:reach*Min(1,(elapsed+1)/(float)travel));
            if(elapsed==travel-1)
            {
                float normal=x<y?(v.X>0?PI:0):(v.Y>0?-Down:Down);
                var rim=p+v*reach;
                Fire(rim,normal,0,Medium,1,bloom:3,lifetime:3,size:5);
                Fan(rim,compact?5:8,normal,.33f,11,Rice,2);
            }
        }
    }

    void MiddleTrain(int t)
    {
        // Two edge trains enter at different times and then return from
        // below. Window rows run down a separate winding track between them.
        for(int side=0;side<2;side++)
        {
            int beat=t-side*7;
            if(beat<0) continue;
            int age=beat%32;
            if(age>19) continue;
            bool rising=(beat/32)%2!=0;
            float x=side==0?.143f:.857f;
            var head=At(x,rising?1-age/17f:age/17f);
            if(age<=17)
            {
                float angle=rising?-Down:Down;
                for(int j=-1;j<=1;j+=2)
                {
                    var point=head+new Vector2(j*36*scale,0);
                    Fire(point,angle,0,Medium,1,bloom:3,lifetime:3,size:10);
                    for(int k=0;k<3;k++)
                    {
                        float u=Sin(phase+beat*15.51f+j*7+k*2.63f);
                        Fire(point,angle+u*1.5f,6+u*4,Square,1,lifetime:22);
                    }
                }
            }
        }
        if(t%2==0)
        {
            float x=.5f+.32f*Sin(t*.091f-1.09f);
            for(int i=-3;i<=3;i++)
                Fire(At(x,0)+new Vector2(i*16*scale,0),Down,16,Square,0,size:2);
        }
        if(t%17<4)
            Ring(source,compact?14:20,phase+.23f*(t/17),16,Rice,2,size:1);
    }

    void MiddleUmbrella(int t)
    {
        // The white circle is a fixed luminous rim, not an outgoing salvo.
        int age=t%21, n=compact?30:40;
        for(int i=0;i<n;i++)
        {
            float a=phase+i*Tau/n;
            var rim=source+Polar(a,106*scale);
            if(t==0) Fire(rim,a,0,Medium,i%2==0?0:3,bloom:4,lifetime:132,size:4);
            float aim=a+(t/21)*PI/n;
            if(age<18)
                Beam(source+Polar(aim+.5f,37*scale),aim,0,4*scale,age,12,6,ink:3);
        }
    }

    void MiddleVajra(int t)
    {
        // A single diameter comes first. A perpendicular one joins it,
        // then the two luminous crosses peel apart and orbit the rice rings.
        float heading=phase-.053f*t;
        float radius=Min(1,Max(0,t-29)/33f)*(.31f+.08f*Sin(t*.094f));
        var separation=Polar(.083f*t,radius*Min(width,height));
        if(t==0) Fire(source,0,0,Medium,1,bloom:5,lifetime:5,size:6);
        for(int cross=0;cross<2;cross++)
        {
            var at=source+(cross==0?separation:-separation);
            for(int axis=0;axis<2;axis++)
            {
                int age=t-(cross==0?13*axis:26);
                if(age<0) continue;
                for(int k=0;k<2;k++)
                    Beam(at,heading+axis*Down+k*PI,-.053f,13*scale,age,6,132,ink:axis);
            }
        }
        if(t>=27 && t%7==0)
            Ring(source,compact?18:26,phase+t*.041f,12,Rice,2+(t/7)%2,size:2);
    }

    void MiddleDash(int t)
    {
        // Leave the old zigzag intact until the next one begins. Preserve
        // every joint during the transition from solid light to pearls.
        const int gap=23;
        for(int cycle=Math.Max(0,t/gap-1);cycle<=t/gap;cycle++)
        {
            int age=t-gap*cycle;
            if(age>gap+5) continue;
            bool horizontal=cycle%2==0;
            Vector2 Joint(int j)
            {
                float u=j/8f;
                float x=(j&1)==0?.92f:.08f;
                float y=.12f+u*.52f;
                if(cycle%4>=2) x=1-x;
                return horizontal?At(x,y):At(.92f-u*.84f,.12f+(1-x)*.55f);
            }
            // The glowing tip can dash across the whole monitor at once.
            // The visible caster follows the end of that dash in short steps.
            if(cycle==t/gap) MiddleTravel(Joint(Math.Min(8,age+1)));
            for(int i=0;i<8;i++)
            {
                var from=Joint(i);
                var to=Joint(i+1);
                var line=to-from;
                float a=Atan2(line.Y,line.X);
                if(age==i) Fire(to,a,0,Medium,1,bloom:4,lifetime:4,size:7);
                if(age>=i && age<gap+5)
                    Beam(from,a,0,6*scale,age-i,5,gap-i,length:line.Length(),ink:i%2);
                if(age!=gap+5) continue;
                int n=compact?20:34;
                for(int j=0;j<n;j++)
                {
                    float u=(i+j/(float)n)/8;
                    var p=Vector2.Lerp(from,to,j/(float)n);
                    float w=Tau*(u*2.5f+(horizontal?p.X/width:p.Y/height)*1.9f);
                    Fire(p,a,0,Small,i%2,size:1,lifetime:32,path:tick=>
                    {
                        float r=tick*7*scale;
                        return p+new Vector2(Sin(w+tick*.072f)*r,Cos(w+tick*.072f)*r);
                    });
                }
            }
        }
    }

    void MiddleCity(int t)
    {
        // Each avenue splits into two interleaved walks to the neighbouring
        // avenues before it reforms. In the grid phase each side folds inward.
        int level=t/44;
        if(level>=3) return;
        int age=t%22;
        for(int axis=0;axis<2;axis++)
        {
            if(level<2 && level!=axis) continue;
            bool vertical=axis==0;
            int cells=vertical?5:6;
            int dots=(vertical?6:5)*(compact?4:6);
            for(int i=0;i<=cells;i++)
            {
                float x=i/(float)cells;
                var p=vertical?At(x,0):At(0,x);
                if(age<10)
                    Beam(p,vertical?Down:0,0,5*scale,age,4,6,ink:0);
                if(age==0 && t==0) Fire(p,Down,0,Small,0,bloom:4,lifetime:4);
                if(age!=10) continue;
                for(int j=0;j<dots;j++)
                {
                    float u=(j+.5f)/dots;
                    int sign=(j&1)==0?1:-1;
                    var point=vertical?At(x,u):At(u,x);
                    var hop=vertical?At(sign/5f,0):At(0,sign/6f);
                    if(level<2)
                    {
                        Fire(point,0,0,Small,0,lifetime:12,size:2,
                            path:tick=>point+hop*(tick/12f));
                        continue;
                    }
                    // In the final lattice short arms pivot about their
                    // nearest junction, rebuilding the perpendicular row.
                    float xCell=point.X*5/width, yCell=point.Y*6/height;
                    float cx=Round(xCell), cy=Round(yCell);
                    float speed=((int)(cx+cy)%2==0?1:-1)*Down/12;
                    Fire(point,0,0,Small,0,lifetime:12,size:2,path:tick=>
                    {
                        var (s,c)=SinCos(tick*speed);
                        return At((cx+(xCell-cx)*c-(yCell-cy)*s)/5,
                            (cy+(xCell-cx)*s+(yCell-cy)*c)/6);
                    });
                }
            }
            if(level==2 || age!=12) continue;
            int lane=(2*t/22+1)%cells;
            float centre=(lane+.5f)/cells;
            float direction=vertical?Down:PI;
            var start=vertical?At(centre,0):At(1,centre);
            for(int b=0;b<5;b++)
                Fire(start,direction,28,Large,2,hold:b,bloom:4,size:10);
        }
    }

    void MiddleBow(int t)
    {
        // The first bow opens upwards in pairs. A second fan sweeps
        // across the ceiling. Falling grains trace where the tips passed.
        int age=t%40;
        int count=t<80?6:8;
        for(int side=-1;side<=1;side+=2)
        {
            var bow=source+new Vector2(side*44,-48)*scale;
            if(age==0) Fire(bow,-Down,0,Medium,0,size:5,bloom:4,lifetime:6);
            for(int i=0;i<count;i++)
            {
                int elapsed=age-2*i;
                if(elapsed<0 || elapsed>18) continue;
                float angle=-Down+side*(.06f+Max(0,elapsed-4)*.105f);
                Beam(bow,angle,side*.105f,4*scale,elapsed,4,15,ink:i%2);
            }
        }
        for(int i=0;i<count*2;i++)
        {
            int elapsed=age-15-i;
            if(elapsed<0 || elapsed>=10) continue;
            int sign=t/40%2==0?1:-1;
            float x=(i+.5f)/(2*count);
            var p=At(sign==1?x:1-x,0);
            float a=Down-sign*(x-.5f)*1.2f;
            float reach=height*(.30f+.055f*Sin(2.4f*i));
            Beam(p,a,0,4*scale,elapsed,3,7,length:reach*Min(1,(elapsed+1)/6f),ink:0);
            if(elapsed==6)
            {
                var tip=p+Polar(a,reach);
                Fire(tip,a,19,Arrow,0,size:2);
                Fan(tip,compact?4:6,Down,.23f,12,Rice,2);
            }
        }
    }
}
