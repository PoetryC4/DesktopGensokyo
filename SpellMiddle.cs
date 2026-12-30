using System.Numerics;
using static System.MathF;
using static Shot;

internal static partial class SpellBook
{
    private static SpellCard[] MiddleCards() =>
    [
        new(37,Figure.HarvestPromise,"丰收「谷物神的允诺」",Post.Roving,"六簇谷穗的金芒穿过彼此，红米沿光路追出",[0xffca54,0xffed97,0xfd7849,0xe63241]),
        new(38,Figure.GreatBellFire,"悲运「大钟婆之火」",Post.Roving,"八条火舌盘成钟口，外缘的火珠先散，内圈接连涌出",[0xf93355,0xff6393,0xff7753,0xffade4]),
        new(39,Figure.KappaFalls,"水符「河童之幻想大瀑布」",Post.Roving,"水线先压低再回升，翻起的浪花下方交替落下几段瀑布",[Sky,Blue,0xb8edff,Aqua]),
        new(33,Figure.PeerlessWind,"「无双风神」",Post.Roving,"浅绿米雨渐密，迟来的赤色横风自两侧交替掠过",[0xb6fba6,0x70eacc,0xff504b,0xff9991]),
        new(33,Figure.RadiantNation,"塞符「天上天下的照国」",Post.High,"成对的金羽一圈圈展开，明亮的光环自后方穿过羽列",[Yellow,0xffa729,0xffeb96,White]),
        new(41,Figure.FamilySecret,"秘术「一脉单传之弹幕」",Post.Roving,"内外两层五芒星先分开，星笔的末梢卷起再四散",[0xa398ff,0xffd5a2,0x66c7ff,0xff9a6a]),
        new(42,Figure.YamatoTorus,"神秘「大和环面」",Post.Roving,"翡翠梭弹先左后右弯成两道宽弧，三层长带交替穿过彼此",[0x47eaa6,0xa9ffef,0x58d7ef,0x68fe72]),
        new(42,Figure.DivineWind,"「风神之神德」",Post.High,"五瓣符环三层交织，逐层收向各自花心，再分成四枚一排的方札飞散",[0xf54460,0xbd51ef,0x5949ec,0x72cd6e,0x3dd194,0x44c8fa]),
        new(43,Figure.ShrineRitual,"开宴「二拜二拍一拜」",Post.Roving,"朱线与青光交错扫过，蓝珠与空心大玉每轮瞄住来客连拍两下",[0x707dfb,0xb0acff,White,0xff8763,0x5ad4fc]),
        new(43,Figure.RainFrog,"土著神「小小青蛙不输风雨」",Post.Roving,"白色水柱向上打弯，水冠展开后才降下冰蓝米雨",[0x92dbff,0xb9f4ff,0x5f91fa,0x53eeeb]),

        new(47,Figure.MiasmaFever,"瘴气「原因不明的热病」",Post.High,"三团毒雾同时凝聚、松脱换色，中心与两翼逆向旋开",[0xff7056,0xff9ca4,0xf590ff,0xd476ed]),
        new(48,Figure.ShiroAsh,"开花爷爷「小白的灰烬」",Post.Roving,"一颗青球分出六枝，粉花沿枝开成红花再落作青珠",[0x6be054,0xffa4c5,0xff746f,0xffdfe8]),
        new(51,Figure.AncientNeedles,"赎罪「古时之针与痛楚的怨灵」",Post.High,"淡蓝怨灵旋开引路，成排赤针在灵火之间摇摆",[0xf4484c,0xffb2aa,0xc2ecff,0xa1a5ff]),
        new(52,Figure.RunawayFusion,"核热「核反应失控」",Post.High,"十枚白热核球重叠成光幕，三股深蓝粒子流从中心卷出",[0xfe5042,0xff9571,0x445dea,0x7898ff]),
        new(53,Figure.UnconsciousGene,"深层「无意识的基因」",Post.Roving,"青蓝双链沿回环的轨迹交叉，尾端一节节松脱",[0x51fb9e,0x4977ff,0xb9ffd5,0x9baeff]),
        new(53,Figure.SubterraneanRose,"「地底蔷薇」",Post.High,"钴蓝与金橘花簇逆向绕行，同色花簇排成一线，短弧提速后铺成半圈，最后换成密集短簇",[0x426cfb,0xff5b44,0x3063ff,0xff921d]),

        new(54,Figure.GoldScanner,"搜符「黄金探测器」",Post.Roving,"六道金线探路，探针逐根扫到屏幕边缘，触壁才撒下金屑",[0xffd24e,0xfff19b,0xffaf38,White]),
        new(55,Figure.NightTrain,"化铁「备用伞特急夜晚狂欢号」",Post.Roving,"蓝色列车沿轨道往返，两轮十六路红弹先后瞄住来客的位置",[0x5677ff,0x65d7ff,0xf83b49,0xff7381]),
        new(55,Figure.UmbrellaFlash,"光晕「唐伞惊吓闪光」",Post.High,"伞缘凝成光环，伞骨在预告后突然闪亮，下一圈错开半格",[0xee95ff,0xfe596c,0x7387ff,0xf9d5ff]),
        new(58,Figure.FlawlessVajra,"法灯「无瑕佛法之独钴杵」",Post.Center,"碧绿长杵从一字转为十字，再分开绕行，红米从中央涌出",[0x47ed47,0xabff67,0xff6054,0xffac93]),
        new(59,Figure.Superhuman,"超人「圣白莲」",Post.Roving,"沿四角折返，横纵两道银线交叠，旧折线松成弯曲的珠链",[0x829bff,0xd1e6ff,0x7179ec,0xc8a2ff]),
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
            case Figure.DivineWind: WindRitual(t); break;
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
    private Vector2 harvestOrigin;

    void MiddleHarvest(int t)
    {
        int age=t%30, rays=compact ? 6 : 8;
        if(age==0) harvestOrigin=source;
        for(int i=0;i<6;i++)
        {
            float a=phase+i*Tau/6+t/30*.31f;
            var ear=harvestOrigin+Polar(a,68*scale);
            if(age==0) Fire(ear,a,0,Medium,0,bloom:3,lifetime:10);
            for(int j=0;j<rays;j++)
            {
                float angle=a+PI+(j-(rays-1)*.5f)*Tau/(rays*6);
                if(age<=18) Beam(ear,angle,0,6*scale,age,5,12,ink:i&1);
                if(age is 4 or 7 or 10 or 13 or 16 or 19)
                    Fire(ear,angle+.08f*Sin(j*4+i*2+age),16+(age-10)*.48f,Rice,2+(j&1),size:2);
            }
        }
    }

    // The eight arms are a single coiled shell. Leave an empty centre
    // behind it, then break the outer rows before the inner ones.
    void MiddleBell(int t)
    {
        // The next shell starts about 7.5 s after the last one.
        int row=t%75;
        if(row>=25) return;
        // Build the whole red wall in the opening second. The inner
        // edge keeps orbiting after the front ranks start coming apart.
        int side=(t/75%2==0 ? 1 : -1);
        var root=source;
        if(row<10)
        {
            for(int arm=0;arm<8;arm++)
            for(int j=0;j<7;j++)
            {
                float a=phase+arm*Tau/8+side*(row*.107f+j*.089f);
                float scatter=Sin(arm*33.1f+row*5.53f+j*19.7f+phase);
                float radius=height*(.315f+.035f*j-.011f*row+scatter*.017f);
                int split=19+row*2-j;
                Vector2 Path(int k)
                {
                    float turn=a+side*Min(k,split)*.033f;
                    var anchor=root+Polar(turn,radius*Min(1,k/7f));
                    return anchor+Polar(turn+scatter*1.25f,Max(0,k-split)*(9+4*scatter)*scale);
                }
                Fire(root,a,0,Small,(row+j)%2,size:4,path:Path);
            }
        }
        if(row==12) Ring(root,8,phase,12,Bubble,3,size:10);
        if(row>=15) Ring(root,16,phase+side*row*.22f,13+(row%4),Small,0,size:3);
    }

    void MiddleFalls(int t)
    {
        // The foam runs unbroken across the screen before any water
        // spills over the lip. The pouring section then travels sideways.
        int n=compact ? 17 : 29;
        if(t%2!=0) return;
        float y=.07f+.21f*Min(1,t/28f)+.041f*Sin((t-26)*Tau/45);
        // The water pours on the left first, then spreads across the
        // field and subsides from the left. This repeats above a moving
        // player, independently of the magic circle below the waterline.
        int wave=(t-26)%45;
        float centre=-.25f+wave*.041f;
        for(int i=0;i<n;i++)
        {
            float x=(i+.5f+.26f*Sin(3.2f*i+t))/n;
            float u=Sin(5.75f*i+t*1.73f+phase);
            var lip=At(x,y+.009f*u);
            Fire(lip,Down,0,Small,2,hold:5,lifetime:5,size:2);
            if((i+t/2)%4==0)
                Fire(lip,-Down+u*.56f,6+4*Abs(u),Small,2,gravity:.93f,lifetime:16);
            if(t>=26 && wave<38 && Abs(x-centre)<.39f+.12f*u)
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
        if(t<52) return;
        for(int lane=0;lane<4;lane++)
        {
            int launch=t-52-lane*4;
            int age=launch%17;
            if(launch<0 || launch>=102 || age>14) continue;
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
        int age=t%12;
        if(age is 0 or 6)
        {
            float start=phase+.07f*(t/12)+age*.019f;
            for(int i=0;i<ways;i++)
            for(int side=-1;side<=1;side+=2)
                Fire(source,start+i*Tau/ways+side*.017f,11+age*.16f,Scale,side>0?1:0,size:2);
        }
        if(age==3 || t>=108 && age==9)
            Ring(source,compact?42:68,phase+t*.03f,20,Small,2);
    }

    private Vector2 starOrigin;

    void MiddlePentagrams(int t)
    {
        // Stagger concentric stars at the origin. Each entire star travels
        // out as a rigid shape before its five strokes curl and separate.
        int cycle=t/65, age=t%65, steps=compact?7:10;
        if(age==0) starOrigin=source;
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
                var origin=starOrigin;
                var turn=Polar(p+Down,(1-2*band)*(6+u*5)*scale);
                Fire(origin+v,p,0,Small,band,bloom:3,lifetime:72,
                    path:tick=>{
                        float dt=tick+age;
                        float spread=Math.Clamp((dt-steps)/16,0,1);
                        float curl=Max(0,dt-40);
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
            int beat=t-(side<0?0:10);
            if(beat<0 || beat>=175) continue;
            for(int i=-1;i<=1;i++)
            {
                float a=Down+side*(1.18f-.51f*Cos(beat*Tau/35)+i*.105f);
                Fire(source,a,15+i*1.6f,Rice,i+1,-side*.031f,gravity:.17f,size:4,lifetime:63);
            }
        }
    }

    void MiddleClap(int t)
    {
        // The bows repeat every six seconds. The separate bubble clouds
        // alternate up and down at ~2 s intervals: only the descending
        // pair (10, 14, 18 ... s in the clip) takes a target snapshot.
        // Close the third sweep fully. The last pair of bubbles can
        // still fire without starting a fourth, truncated laser cycle.
        int age=t%60;
        for(int k=0;k<3 && t<180;k++)
        {
            int j=age-k*20;
            if(j<0 || j>=20) continue;
            float angle=1.98f+.094f*Max(0,j-5);
            for(int i=-2;i<=2;i++)
                Beam(source,angle+i*.041f,j<5?0:.094f,3*scale,j,5,15,ink:k==2?4:3);
        }
        int clap=t%40;
        if(clap<6)
            for(int i=-3;i<=3;i++)
                Fire(source,-Down+i*.26f,9+clap*1.1f,i%3==0?Bubble:Small,i&1,size:i%3==0?6:2);
        if(clap is not (24 or 27)) return;
        foreach(var target in LockOn(t/40))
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
            float wobble=.75f*i+t*Tau/52;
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
        if(t>=21 && t%2==1)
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
        int age=t%63, cycle=t/63;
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
                    float split=Max(0,dt-26);
                    return centre+Polar(a+side*(dt*.028f+.011f*split),
                        radius*Min(1,tick/6f)+split*driftSpeed);
                });
            }
        }
    }

    private Vector2[] ashOrigins=[];

    void MiddleAsh(int t)
    {
        // Seeds arrive every 1.5 s. Several generations coexist, so new
        // origins must not move the old branches or their falling grains.
        const int interval=15, rounds=8, redAt=29, dropAt=45;
        if(t==0) ashOrigins=new Vector2[rounds];
        if(t%interval==0 && t/interval<rounds)
        {
            ashOrigins[t/interval]=source;
            Fire(source,0,0,Bubble,0,bloom:3,size:14,lifetime:4);
        }
        for(int wave=0;wave<rounds;wave++)
        {
            int age=t-wave*interval;
            if(age<4) break;
            var centre=ashOrigins[wave];
            // The first six shoots point straight up/down. The next star
            // branches left/right, halfway between the previous shoots.
            float heading=(wave&1)==0?Down:0;
            // Edge seeds have less room. Keep the last blossom and its
            // secondary emission in bounds even if a guest interrupted
            // the approach, without separating the branch from its bud.
            float room=Min(Min(centre.X,width-centre.X),Min(centre.Y,height-centre.Y));
            float pace=Math.Clamp((room/scale-31)/18,1,16);
            if(age==4)
            {
                Ring(centre,6,heading,pace,Bubble,0,size:10);
                continue;
            }
            for(int row=7;row<=22;row+=3)
            {
                int swell=4+row/8;
                if(age!=row && age!=row+swell+dropAt) continue;
                for(int k=0;k<6;k++)
                for(int side=-1;side<=1;side+=2)
                {
                    float a=heading+k*Tau/6;
                    float aim=a+side*(.78f+.24f*Sin(row));
                    var tip=centre+Polar(a,pace*(row-4)*scale);
                    if(age!=row)
                    {
                        var bloom=tip+Polar(aim,swell*5*scale);
                        Fan(bloom,2,aim,1.1f,9,Small,0);
                        continue;
                    }
                    Fire(tip,aim,5,Blossom,1,waitAt:swell,hold:redAt,releaseInk:2,
                        then:Vector2.Zero,lifetime:swell+dropAt,size:4);
                    if(!compact) Fire(tip,aim,2.5f,Blossom,3,waitAt:swell,hold:redAt,
                        releaseInk:2,then:Vector2.Zero,lifetime:swell+dropAt);
                }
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
                float a=phase+j*Tau/n+t*Tau/87;
                Fire(source,a-.85f,14,Flame,2,.031f,waitAt:13,then:Polar(a,15),size:4);
                Fire(source,a-.92f,13,Small,3,.031f,waitAt:13,then:Polar(a-.07f,14));
            }
        }
        if(t<8 || t%2!=0) return;
        int count=compact?18:28;
        for(int i=0;i<count;i++)
        {
            float a=phase+i*Tau/count+.15f*Sin(t*Tau/29);
            Fire(source,a,15+Sin(i*3+t*.1f),Needle,i%6==0?1:0,-.006f,size:2);
        }
    }

    void MiddleFusion(int t)
    {
        int age=t%50;
        // The ten white disks overlap into a solid front before blue particles
        // appear. Neighbouring nuclei touch at first, then open a way out.
        if(age==0)
            Ring(source,10,Down,16,SunOrb,0,size:(int)Round(Math.Clamp(138*scale,74,240))-ShotSizes.Radius(SunOrb));
        if(age<20 || age>38) return;
        int side=t/50%2==0?1:-1;
        for(int i=0;i<3;i++)
        for(int j=0;j<(compact?3:5);j++)
        {
            float a=phase+i*Tau/3+side*(age*.1745f+.038f*j);
            float jitter=Sin(phase+i*4+age*1.29f+j*3.6f);
            Fire(source,a+.095f*jitter,11+j*1.25f+1.4f*jitter,Small,2+(j&1),side*.006f,size:3);
        }
    }

    private Vector2 helixPrevious, helixTangent;

    void MiddleHelix(int t)
    {
        // Lay each section along the route actually flown, including any
        // pauses caused by other guests. A second free-running curve used
        // to detach the chain when the sprite reached the flight limit.
        if(t==0)
        {
            helixPrevious=source;
            helixTangent=Vector2.Normalize(new Vector2(-1,1));
        }
        var step=source-helixPrevious;
        if(step.LengthSquared()>.01f) helixTangent=Vector2.Normalize(step);
        var normal=new Vector2(-helixTangent.Y,helixTangent.X);
        for(int j=0;j<3;j++)
        {
            float beat=Max(0,t-(2-j)/3f);
            var centre=Vector2.Lerp(helixPrevious,source,(j+1)/3f);
            for(int s=-1;s<=1;s+=2)
            {
                float d=s*Sin(beat*Tau/21);
                var at=centre+normal*(d*72*scale);
                float a=Atan2(normal.Y,normal.X)+(s<0?PI:0)+d*.32f;
                Fire(at,a,0,Small,s>0?0:1,hold:24,then:Polar(a,8+3*d),size:2);
                if(j==0) Fire(at,a,0,Medium,s>0?2:3,bloom:2,lifetime:2,size:3);
            }
        }
        helixPrevious=source;
    }

    void MiddleRose(int t)
    {
        // 6.5, 27, 44.5, 62.6 seconds in EX P13. The field clears
        // between changes. Keep the source's fractional inter-ring beats.
        int stage=t<205 ? 0 : t<380 ? 1 : t<561 ? 2 : 3;
        int age=t-(stage switch { 0=>0,1=>205,2=>380,_=>561 });
        if(age==0) bullets.Clear();
        int frames=stage switch { 1=>55,3=>40,_=>100 };
        int cycle=(age*6+3)/frames;
        if((cycle*frames+2)/6!=age) return;
        int ink=cycle&1;
        int count=stage==1 ? 48 : 64;
        int petals=stage switch { 0=>7,1=>5,2=>32,_=>4 };
        float speed=stage==1 ? 16 : 10.6f;
        float omega=PI/180*(stage==3 ? 6.84f : 18);
        float dir=ink==0 ? 1 : -1;
        float spacing=Tau/count;
        var centre=source;
        Ring(centre,count,cycle*spacing*.5f,speed,Small,ink,size:compact ? 1 : 2);

        // Same-colour garlands share the hand of a single clock:
        // the leading blooms cross the same spoke at the same time,
        // even after going above the window and returning to view.
        float reach=Vector2.Distance(centre,new(width,height))+50;
        int life=(int)Ceiling(reach/(speed*scale));
        int radius=(int)Round(Math.Clamp(26*scale,18,38));
        for(int j=0;j<petals;j++)
        {
            float a=dir*(-66*PI/180+omega*age+(j-(petals-1)*.5f)*spacing);
            Fire(centre,a,speed,Rosette,2+ink,size:radius-ShotSizes.Radius(Rosette),lifetime:life,
                path:tick=>centre+Polar(a+dir*omega*tick,speed*scale*tick));
        }
    }


    // TH12. A probe only scatters grains after the tip actually hits the
    // wall. The first six feelers then give way to a travelling fan.
    private readonly Vector2[] goldOrigins=new Vector2[36];

    void MiddleGold(int t)
    {
        // Six probes, a broad right-to-left sweep, two diverging fans
        // below, then the same broad sweep in the opposite direction.
        int sweep=t<16?0:t<54?1:t<77?2:3;
        int start=sweep switch { 0=>0, 1=>16, 2=>54, _=>77 };
        int age=t-start;
        if(age==0)
        {
            Fire(source,0,0,Medium,1,bloom:5,size:6,lifetime:5);
        }
        int count=sweep==0?6:sweep==2?(compact?16:24):(compact?24:36);
        for(int i=0;i<count;i++)
        {
            float u=sweep==2?(i/2+.5f)*2/count:(i+.5f)/count;
            int elapsed=age-(int)(u*(sweep==0?0:sweep==2?11:26));
            if(elapsed<0 || elapsed>=12) continue;
            float angle=sweep switch
            {
                0=>-Down+i*Tau/6,
                1=>.78f-4.7f*u,
                2=>Down+(i%2==0?1:-1)*1.57f*u,
                _=>PI-.78f+4.7f*u
            };
            // Launch the next ray from the moving detector, but never
            // drag the head of a growing ray away from its own launch.
            if(elapsed==0) goldOrigins[i]=source;
            var p=goldOrigins[i]+Polar(angle,55*scale);
            var v=Polar(angle,1);
            float x=(v.X>0?width-p.X:p.X)/Max(.0001f,Abs(v.X));
            float y=(v.Y>0?height-p.Y:p.Y)/Max(.0001f,Abs(v.Y));
            float reach=Min(x,y);
            // Keep the beat even if a nearby guest blocked the caster.
            // Stretch the tip to the actual wall on the scheduled beat.
            int travel=4+(int)Round(3*Abs(v.X)+2*Max(0,v.Y));
            if(elapsed>=3+travel) continue;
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
            int age=beat%30;
            if(age>19) continue;
            bool rising=(beat/30)%2!=0;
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
            float x=.5f+.32f*Sin(t*Tau/60-1.09f);
            for(int i=-3;i<=3;i++)
                Fire(At(x,0)+new Vector2(i*16*scale,0),Down,16,Square,0,size:2);
        }
        // At ~6, 10.2, 14.4 and 18.6 s the observed spokes are about
        // 0, -12, -2 and -13 degrees from vertical. The second red
        // burst within each stop turns again while the blue tracks stay put.
        int ageAtStop=t%42;
        int pulse=ageAtStop<15?0:1;
        if(ageAtStop-15*pulse>=4) return;
        foreach(var target in LockOn(t/42*2+pulse))
        {
            float angle=target.From(source);
            for(int i=0;i<16;i++)
                Fire(source,angle+Tau*i/16,16,Rice,2,size:1,target:target.Id);
        }
    }

    void MiddleUmbrella(int t)
    {
        // The white circle is a fixed luminous rim, not an outgoing salvo.
        // Shorten only the pause between flashes. Keep the lit phase
        // readable and preserve the alternating half-spoke offset.
        int gap=t<96?24:t<184?22:19;
        int start=t<96?0:t<184?96:184;
        int age=(t-start)%gap, n=compact?30:40;
        for(int i=0;i<n;i++)
        {
            float a=phase+i*Tau/n;
            var rim=source+Polar(a,106*scale);
            if(t==0) Fire(rim,a,0,Medium,i%2==0?0:3,bloom:4,lifetime:260,size:4);
            float aim=a+((t-start)/gap%2)*PI/n;
            if(age<gap-1)
                Beam(source+Polar(aim+.5f,37*scale),aim,0,4*scale,age,gap-9,8,ink:3);
        }
    }

    void MiddleVajra(int t)
    {
        // A single diameter comes first. A perpendicular one joins it,
        // then the two luminous crosses peel apart and orbit the rice rings.
        const float omega=-Tau/70;
        float heading=phase+omega*t;
        float radius=Min(1,Max(0,t-61)/38f)*(.31f+.08f*Sin(t*.094f));
        var separation=Polar((t-61)*Tau/62,radius*Min(width,height));
        if(t==0) Fire(source,0,0,Medium,1,bloom:5,lifetime:5,size:6);
        for(int cross=0;cross<2;cross++)
        {
            var at=source+(cross==0?separation:-separation);
            for(int axis=0;axis<2;axis++)
            {
                // The crosses join at different times but finish the orbit together.
                int start=cross==0?15*axis:55;
                int age=t-start;
                if(age<0) continue;
                for(int k=0;k<2;k++)
                    Beam(at,heading+axis*Down+k*PI,omega,13*scale,age,6,AttackTicks-start-6,ink:axis);
            }
        }
        if(t>=43 && t%7==0)
            Ring(source,compact?18:26,phase+t*.041f,12,Rice,2+(t/7)%2,size:2);
    }

    void MiddleDash(int t)
    {
        // Leave the old zigzag intact until the next one begins. Preserve
        // every joint during the transition from solid light to pearls.
        const int gap=33;
        for(int cycle=Math.Max(0,t/gap-1);cycle<=t/gap && cycle<6;cycle++)
        {
            int age=t-gap*cycle;
            if(age>gap+5) continue;
            bool horizontal=cycle%2==0;
            Vector2 Joint(int j)
            {
                float u=j/8f;
                // The tip visits the bottom-right, bottom-left, top-left
                // and top-right corners in that order. Each next line
                // starts at the previous endpoint instead of jumping back.
                float v=(j&1)==0?1:0;
                (float x,float y)=(cycle%4) switch
                {
                    0=>(v,u),
                    1=>(1-u,v),
                    2=>(1-v,1-u),
                    _=>(u,1-v)
                };
                return At(.12f+.76f*x,Max(.2f*height,158)*(1-y)/height+.5f*y);
            }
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
        // Five 3.6 s vertical cycles, six horizontal cycles, then six
        // 4.5 s grid rotations. Leave the last recombined lines visible.
        int level=t<180?0:t<396?1:2;
        int elapsed=t-(level==0?0:level==1?180:396);
        int period=level==2?45:36;
        int age=elapsed%period;
        int split=level==2?15:12;
        int travel=period-split;
        int round=elapsed/period;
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
                if(age<split)
                    Beam(p,vertical?Down:0,0,5*scale,age,4,split-4,ink:0);
                if(age==0 && t==0) Fire(p,Down,0,Small,0,bloom:4,lifetime:4);
                if(age!=split) continue;
                for(int j=0;j<dots;j++)
                {
                    float u=(j+.5f)/dots;
                    int sign=(j&1)==0?1:-1;
                    var point=vertical?At(x,u):At(u,x);
                    var hop=vertical?At(sign/5f,0):At(0,sign/6f);
                    if(level<2)
                    {
                        Fire(point,0,0,Small,0,lifetime:travel,size:2,
                            path:tick=>point+hop*(tick*2f/travel));
                        continue;
                    }
                    // In the final lattice short arms pivot about their
                    // nearest junction, rebuilding the perpendicular row.
                    float xCell=point.X*5/width, yCell=point.Y*6/height;
                    float cx=Round(xCell), cy=Round(yCell);
                    float speed=((int)(cx+cy+round)%2==0?1:-1)*Down/travel;
                    Fire(point,0,0,Small,0,lifetime:travel,size:2,path:tick=>
                    {
                        var (s,c)=SinCos(tick*speed);
                        return At((cx+(xCell-cx)*c-(yCell-cy)*s)/5,
                            (cy+(xCell-cx)*s+(yCell-cy)*c)/6);
                    });
                }
            }
            // The capsules enter after the first split. In the second
            // phase they arrive in closer succession from the right edge.
            if(level==2 || round==0) continue;
            if(age!=4 && !(age==22 && round>=2) && !(level==1 && round>=3 && age==13)) continue;
            int lane=(round*2+age/9)%cells;
            float centre=(lane+.5f)/cells;
            float direction=vertical?Down:PI;
            var start=vertical?At(centre,0):At(1,centre);
            for(int b=0;b<5;b++)
                Fire(start,direction,vertical?29:36,Large,2,hold:b,bloom:4,size:10);
        }
    }

    void MiddleBow(int t)
    {
        // The first bow opens upwards in pairs. A second fan sweeps
        // across the ceiling. Falling grains trace where the tips passed.
        // The later bows overlap their predecessors. Near the end a
        // returning fan also enters from the other side at the same time.
        ReadOnlySpan<int> starts=[0,57,111,145,202,253,275,306,337,368,399,428,457,486];
        for(int wave=0;wave<starts.Length;wave++)
        {
            int age=t-starts[wave];
            if(age<0) break;
            if(age>48) continue;
            int count=wave<3?6:wave<6?8:10;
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
            for(int pass=0;pass<(wave>=10?2:1);pass++)
            for(int i=0;i<count*2;i++)
            {
                float x=(i+.5f)/(2*count);
                int elapsed=age-15-(int)(x*25);
                if(elapsed<0 || elapsed>=10) continue;
                int sign=(wave+pass)%2==0?1:-1;
                var p=At(sign==1?x:1-x,0);
                float a=Down-sign*(x-.5f)*1.2f;
                float reach=height*(.30f+.055f*Sin(2.4f*i));
                Beam(p,a,0,4*scale,elapsed,3,7,length:reach*Min(1,(elapsed+1)/6f),ink:pass);
                if(elapsed==6)
                {
                    var tip=p+Polar(a,reach);
                    Fire(tip,a,19,Arrow,0,size:2);
                    Fan(tip,compact?4:6,Down,.23f,12,Rice,2);
                }
            }
        }
    }
}
