using System.Numerics;
using static System.MathF;
using static Shot;

internal static partial class SpellBook
{
    private static SpellCard[] MiddleCards() =>
    [
        new(37,Figure.HarvestPromise,"丰收「谷物神的允诺」",Post.High,"三簇谷穗亮起细线，交叠的金芒齐放，红米随后落下",[0xffca54,0xffed97,0xfd7849,0xe63241]),
        new(38,Figure.GreatBellFire,"悲运「大钟婆之火」",Post.High,"八条火舌盘成钟口，外缘的火珠先散，内圈接连涌出",[0xf93355,0xff6393,0xff7753,0xffade4]),
        new(39,Figure.KappaFalls,"水符「河童之幻想大瀑布」",Post.High,"水线横过上空，浪花向上翻，蓄满的瀑布分段倾落",[Sky,Blue,0xb8edff,Aqua]),
        new(33,Figure.PeerlessWind,"「无双风神」",Post.Roving,"浅绿米弹被横风卷走，赤色风刃从两侧斜切入场",[0xb6fba6,0x70eacc,0xff504b,0xff9991]),
        new(33,Figure.RadiantNation,"塞符「天上天下的照国」",Post.High,"层层金色鸦羽围住太阳，明亮的光环穿过羽列",[Yellow,0xffa729,0xffeb96,White]),
        new(41,Figure.FamilySecret,"秘术「一脉单传之弹幕」",Post.High,"五枚星印围成花冠，蓝白五芒星沿笔画分裂成曲线",[0xa398ff,0xffd5a2,0x66c7ff,0xff9a6a]),
        new(42,Figure.YamatoTorus,"神秘「大和环面」",Post.High,"翡翠梭形弹沿两条带状弧线穿梭，交点来回摇摆",[0x47eaa6,0xa9ffef,0x58d7ef,0x68fe72]),
        new(43,Figure.ShrineRitual,"开宴「二拜二拍一拜」",Post.High,"两道朱线先后扫过，明暗蓝珠与空心大玉随拍手声涌来",[0x707dfb,0xb0acff,White,0xff8763]),
        new(43,Figure.RainFrog,"土著神「小小青蛙不输风雨」",Post.High,"白色水柱在两侧打弯，冰蓝雨点从水冠下洒落",[0x92dbff,0xb9f4ff,0x5f91fa,0x53eeeb]),

        new(47,Figure.MiasmaFever,"瘴气「原因不明的热病」",Post.High,"三团毒雾交替换色，中心与左右两翼的涡旋先后散开",[0xff7056,0xff9ca4,0xf590ff,0xd476ed]),
        new(48,Figure.ShiroAsh,"开花爷爷「小白的灰烬」",Post.Roving,"青色灰球飞出，六瓣花沿枝桠绽开，花心再落下青珠",[0x6be054,0xffa4c5,0xff746f,0xffdfe8]),
        new(51,Figure.AncientNeedles,"赎罪「古时之针与痛楚的怨灵」",Post.High,"赤针与白针交错旋开，淡蓝怨灵沿针山外缘逆行",[0xf4484c,0xffb2aa,0xc2ecff,0xa1a5ff]),
        new(52,Figure.RunawayFusion,"核热「核反应失控」",Post.High,"白热的核球膨开，三条深蓝粒子流从光心卷出",[0xfe5042,0xff9571,0x445dea,0x7898ff]),
        new(53,Figure.UnconsciousGene,"深层「无意识的基因」",Post.Center,"青蓝双链沿曲折的轨道交织，尾端一节节松脱",[0x51fb9e,0x4977ff,0xb9ffd5,0x9baeff]),
        new(53,Figure.SubterraneanRose,"「地底蔷薇」",Post.Center,"红蓝同心圆轮流扩张，橙蓝蔷薇沿圆周追逐，末段花带变宽",[0x426cfb,0xff5b44,0x3063ff,0xff921d]),

        new(54,Figure.GoldScanner,"搜符「黄金探测器」",Post.Roving,"金线从探针上逐根展开，扫过边缘时洒下金屑",[0xffd24e,0xfff19b,0xffaf38,White]),
        new(55,Figure.NightTrain,"化铁「备用伞特急夜晚狂欢号」",Post.High,"蓝色车窗沿两条弯轨穿过桌面，红弹从车窗缝隙中放射",[0x5677ff,0x65d7ff,0xf83b49,0xff7381]),
        new(55,Figure.UmbrellaFlash,"光晕「唐伞惊吓闪光」",Post.Roving,"伞缘凝成发光圆环，伞骨在预告后突然闪亮，下一圈错开半格",[0xee95ff,0xfe596c,0x7387ff,0xf9d5ff]),
        new(58,Figure.FlawlessVajra,"法灯「无瑕佛法之独钴杵」",Post.Center,"碧绿光杵交叉旋转，红色梭弹从交点向四面扩散",[0x47ed47,0xabff67,0xff6054,0xffac93]),
        new(59,Figure.Superhuman,"超人「圣白莲」",Post.Center,"银蓝折线横纵交替疾驰，残影散成一串串弧形珠链",[0x829bff,0xd1e6ff,0x7179ec,0xc8a2ff]),
        new(60,Figure.HeianDream,"「平安京的恶梦」",Post.Center,"朱色街道由纵转横，白影沿街疾驰，红珠交织成棋盘",[0xff4056,0xff99aa,White,0xffdbed]),
        new(60,Figure.Yorimasa,"恨弓「源三位赖政之弓」",Post.High,"成对的光矢张成弓形，弦松时白羽纷纷洒下",[0xecadff,0xff74af,0xffdaec,0xc9bdff])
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

    // TH10. Each beam group stays in a stable lane throughout its warning and flash.
    void MiddleHarvest(int t)
    {
        int age=t%34;
        float axis=phase+t/34*.26f;
        for(int k=0;k<3;k++)
        {
            float a=axis+k*Tau/3;
            Vector2 ear=source+Polar(a,58*scale);
            if(age==0) Ring(ear,9,a,4,Rice,2);
            if(age<19)
                for(int i=-4;i<=4;i++)
                    Beam(ear,a+i*.237f,0,4*scale,age,9,10,ink:k&1);
            if(age is 10 or 14 or 18)
                Fan(ear,10,a,.213f,10+age*.37f,Rice,age==14?2:3);
        }
    }

    void MiddleBell(int t)
    {
        int row=t%37;
        if(row>=22) return;
        int side=(t/37%2==0 ? 1 : -1);
        for(int k=0;k<8;k++)
        {
            float a=phase+k*Tau/8+side*(row*.147f-row*row*.0027f);
            Fire(source,a,14-row*.16f,row==0 ? Flame : Small,row%6<3?0:1,
                side*.016f,waitAt:14,then:Polar(a+side*.44f,14+(row%3)),size:row==0?5:1);
            if(row%3==0) Fire(source,a-.10f*side,10.5f,Medium,2,-side*.017f);
        }
    }

    void MiddleFalls(int t)
    {
        // The lip of the waterfall descends, stalls, then spills in successive sections.
        float y=.18f+.18f*Min(1,t/32f);
        if(t%2!=0) return;
        for(int i=0;i<21;i++)
        {
            float x=(i+.5f+.29f*Sin(phase+3.2f*i+t))/21;
            float u=Sin(5.75f*i+t*1.73f+phase);
            Vector2 lip=At(x,y+.009f*u);
            if((i+t/2)%3==0)
                Fire(lip,-Down+u*.46f,6+4*Abs(u),Small,2,gravity:.93f,lifetime:26);
            else if(t<20 || Cos(x*Tau*2+.11f*t)>.18f)
                Fire(lip,Down+u*.12f,9+u*2,Small,i%2,hold:4,gravity:.29f,bloom:4);
        }
    }

    void MiddleWind(int t)
    {
        int streams=compact?5:8;
        for(int i=0;i<streams;i++)
        {
            float w=phase+i*9.1f+1.98f*t;
            float x=(i+.5f+.46f*Sin(w))/streams;
            Fire(At(x,.02f),Down+.49f*Sin(t*.095f)+.25f*Cos(w*5),12+4*Sin(w*3),
                Rice,i&1,.008f*Cos(w));
        }
        int age=t%34;
        if(age>19) return;
        bool left=t/34%2==0;
        var edge=At(left?0:1,.17f+.17f*(t/34));
        for(int j=-1;j<=1;j++)
            Beam(edge,(left?0:PI)+(left?1:-1)*(.16f+j*.23f),0,5*scale,age,10,10,ink:j==0?2:3);
    }

    void MiddleSunlight(int t)
    {
        int ways=compact?17:24;
        if(t%8==0)
            for(int i=0;i<ways;i++)
            {
                float a=phase+i*Tau/ways+t*.023f;
                for(int j=-1;j<=1;j++)
                    Fire(source,a+j*.045f,12+(j==0?1.5f:0),Scale,j==0?1:0);
            }
        if(t%25==0) Ring(source,compact?36:54,phase,17,Small,2);
    }

    void MiddlePentagrams(int t)
    {
        // Draw the five chords in order. Release the whole constellation together
        // so the individual stars remain readable before their tips uncurl.
        int age=t%40;
        if(age>=10) return;
        float a=phase+t/40*.52f;
        for(int k=0;k<5;k++)
        {
            float b=a+k*Tau/5;
            Vector2 centre=source+Polar(b,116*scale);
            float radius=69*scale;
            for(int edge=0;edge<5;edge++)
            {
                float p=b+edge*Tau*2/5;
                Vector2 v=Vector2.Lerp(Polar(p,radius),Polar(p+Tau*2/5,radius),age*.1f);
                Vector2 offset=centre+v-source;
                var speed=offset/(12*scale);
                Fire(source+offset,Atan2(speed.Y,speed.X),speed.Length(),Small,(k+t/40)%2,
                    (edge%2==0?1:-1)*.035f,hold:15-age,bloom:4,lifetime:60);
            }
        }
    }

    void MiddleTorus(int t)
    {
        // Three parallel bands converge and part as they swing across the centre.
        for(int side=-1;side<=1;side+=2)
        for(int i=-1;i<=1;i++)
        {
            float a=Down+side*(.95f*Cos(.145f*t+phase)+i*.115f);
            Fire(source+new Vector2(side*36*scale,0),a,15+2*i,Rice,i+1,
                side*.031f*Sin(.145f*t+phase),size:3);
        }
    }

    void MiddleClap(int t)
    {
        int age=t%40;
        // The two sweeping bands are offset by one bow. The clap sends bubbles
        // through the gap at the positions the guests occupied on that beat.
        for(int k=0;k<2;k++)
        {
            int j=age-k*7;
            if(j<0 || age>=27) continue;
            float a=phase+t/40*1.72f+k*PI+.033f*Max(0,j-8);
            for(int i=-1;i<=1;i++)
                Beam(source,a+i*.045f,j<8?0:.033f,2.5f*scale,j,8,19-k*7,ink:3);
        }
        if(age==0 || age==7) Ring(source,22,phase+.11f*age,12,Small,0);
        if(age is not (14 or 21 or 34)) return;
        foreach(var target in LockOn(t))
        {
            float a=target.From(source);
            for(int i=-4;i<=4;i++)
            {
                Fire(source,a+i*.096f,13+Cos(i*3f)*3,Small,i&1,target:target.Id);
                if(i%3==0) Fire(source,a+i*.085f,10,Bubble,0,size:5,target:target.Id);
            }
        }
    }

    void MiddleFrog(int t)
    {
        for(int i=0;i<8;i++)
        {
            float a=phase+i*Tau/8+.113f*t;
            Fire(source,a,13,Small,i%2,.044f*Sin(t*.157f+phase),size:2);
        }
        if(t%(compact?4:2)==0)
            for(int i=0;i<10;i++)
            {
                float u=Sin(phase+i*3.75f+t*3.42f);
                Fire(source+new Vector2((i-4.5f)*36*scale,0),Down+u*.65f,
                    10+2*u,Rice,3,gravity:.19f);
            }
    }

    // TH11. Alternate the broad wheel and its two smaller satellites.
    void MiddleFever(int t)
    {
        int row=t%39;
        if(row>=16 || row%2!=0) return;
        for(int k=-1;k<=1;k++)
        {
            bool main=k==0;
            bool red=(t/39%2==0)==main;
            Vector2 p=source+new Vector2(k*width*.235f,main?0:-height*.064f);
            int n=main?(compact?16:24):(compact?9:13);
            float hand=red?1:-1;
            for(int j=0;j<n;j++)
            {
                float a=phase+j*Tau/n+hand*row*.047f;
                float turn=hand*(main?.48f:.77f);
                Fire(p,a,main?11:8,Rice,red?row/2%2:2+row/2%2,hand*.028f,
                    waitAt:18-row,then:Polar(a+turn+.11f*row,14),bloom:3);
            }
        }
    }

    void MiddleAsh(int t)
    {
        if(t%22!=0) return;
        for(int i=0;i<7;i++)
        {
            float a=phase*.1f+Down+(i-3)*.45f+.24f*Sin(.13f*t);
            // Seven branches leave the seed, then split into clusters of flowers.
            Fire(source,a,15,Bubble,0,size:5);
            for(int j=-2;j<=2;j++)
                Fire(source,a,15,Blossom,1+(i+j+2)%3,waitAt:8,then:Polar(a+j*.51f,9),bloom:8);
        }
    }

    void MiddleNeedles(int t)
    {
        int ways=compact?19:29;
        if(t%3==0)
            for(int i=0;i<ways;i++)
            {
                float a=phase+Tau*i/ways+.026f*t;
                Fire(source,a,15,Needle,t%6==0?0:1,.005f,size:1);
            }
        if(t%12==0)
            Ring(source,13,phase-.041f*t,10,Flame,2+t/12%2,-.026f,size:2);
    }

    void MiddleFusion(int t)
    {
        if(t%28==0)
        {
            float a=phase+t*.024f;
            for(int i=0;i<8;i++)
            {
                float b=a+Tau*i/8;
                Fire(source,b,9,SunOrb,i%2,waitAt:12,then:Polar(b,14),bloom:6,size:9);
            }
        }
        if(t<8) return;
        for(int k=0;k<3;k++)
        {
            float a=phase+k*Tau/3+.127f*t;
            float jitter=Sin(1.91f*t+3*k);
            Fire(source,a,11+jitter*2,Small,2,.012f,size:1);
            Fire(source,a+jitter*.14f,13-jitter,Small,3,.009f);
        }
    }

    void MiddleHelix(int t)
    {
        // Walk a sinusoidal path at sub-beat spacing. The two strands cross
        // on that path, then the oldest beads come loose in opposite directions.
        for(int i=0;i<5;i++)
        {
            float u=t+i*.2f;
            float a=u*.058f+phase;
            var centre=At(.5f+.335f*Sin(a),.47f+.28f*Sin(2*a));
            var tangent=new Vector2(width*.335f*Cos(a),height*.56f*Cos(2*a));
            float normal=Atan2(tangent.Y,tangent.X)+Down;
            for(int strand=0;strand<2;strand++)
            {
                float b=normal+strand*PI;
                var point=centre+Polar(b,53*scale*Sin(.39f*u));
                Fire(point,b,9,Small,strand,hold:27,bloom:5,lifetime:64);
            }
        }
    }

    void MiddleRose(int t)
    {
        // Each head of roses tracks one already-expanding ring. A short lifetime
        // lets the colour trail round the rim without filling the whole circle.
        if(t%16==0) Ring(source,compact?31:55,phase,10,Small,(t/16)&1);
        for(int age=t%16;age<58 && age<=t;age+=16)
        {
            int band=(t-age)/16;
            float theta=phase+band*.87f+age*.155f;
            int blossoms=4+Math.Min(band,6);
            for(int i=0;i<blossoms;i++)
            {
                float a=theta+i*.091f;
                float radius=10*age+9*Sin(3.7f*i);
                Vector2 p=source+Polar(a,radius*scale);
                if(p.X<0 || p.Y<0 || p.X>=width || p.Y>=height) continue;
                Fire(p,a,10,Rosette,2+(band&1),bloom:2,lifetime:6);
            }
        }
    }

    // TH12. A travelling fan of golden probes. The first sparks emerge
    // exactly where each line reaches the edge of the current monitor.
    void MiddleGold(int t)
    {
        int age=t%31;
        float hand=t/31%2==0?1:-1;
        if(age==0) Ring(source,18,phase,11,Rice,0);
        if(age>=25) return;
        for(int i=-5;i<=5;i++)
        {
            int delay=i+5;
            if(age<delay) break;
            float baseAngle=Down+hand*(.38f-.009f*age-i*.204f);
            Vector2 p=source+Polar(baseAngle+hand*.9f,66*scale);
            Beam(p,baseAngle,hand*-.009f,3*scale,age-delay,9,16-delay,ink:i%2==0?1:0);
            if(age!=10+delay) continue;
            Vector2 v=Polar(baseAngle,1);
            float x=(v.X>0?width-p.X:p.X)/Max(.001f,Abs(v.X));
            float y=(v.Y>0?height-p.Y:p.Y)/Max(.001f,Abs(v.Y));
            Vector2 rim=p+v*Min(x,y);
            Fan(rim,compact?5:7,baseAngle+PI,.29f,11,Rice,2);
        }
    }

    void MiddleTrain(int t)
    {
        // Paired columns snake toward each other. A row of windows detaches
        // into loose blue squares just as it reaches the lower half.
        if(t%(compact?3:2)==0)
            for(int k=-1;k<=1;k+=2)
            {
                float x=.5f+k*(.27f+.165f*Sin(.093f*t+phase));
                for(int i=-3;i<=3;i++)
                {
                    float wobble=Sin(7.7f*i+3.3f*t);
                    Fire(At(x+i*.016f,.017f),Down,15,Square,0,waitAt:22,
                        then:Polar(Down+wobble*.59f,11+4*wobble),releaseInk:1);
                }
            }
        if(t%21<4) Ring(source,15,phase+.37f*(t/21),14,Small,2);
    }

    void MiddleUmbrella(int t)
    {
        int age=t%27;
        float a=phase+(t/27)*PI/28;
        for(int i=0;i<28;i++)
        {
            float b=a+i*Tau/28;
            Vector2 rim=source+Polar(b,96*scale);
            if(age==0 || age==13)
                Fire(rim,b,11,Small,i%2+1,hold:9,bloom:3);
            if(age<18) Beam(rim,b,0,3.5f*scale,age,11,7,ink:0);
        }
    }

    void MiddleVajra(int t)
    {
        int age=t%34;
        float hand=t/34%2==0?1:-1;
        float heading=phase+hand*.022f*Max(age-10,0)+.58f*(t/34);
        Vector2 p=source+Polar(phase+t*.061f,Min(90,t*2)*scale);
        if(age<30)
            for(int i=0;i<4;i++)
                Beam(p,heading+i*Down,age<10?0:hand*.022f,12*scale,age,10,20,ink:i%2);
        if(t%6==0)
            Ring(p,18,heading,11,Rice,2+t/6%2,-hand*.02f,size:2);
    }

    void MiddleDash(int t)
    {
        // Eight connected dashes. The horizontal comb leaves a vertical one
        // in its wake. Break the old comb into hanging strings of beads.
        int age=t%24;
        bool sideways=(t/24)%2==0;
        for(int i=0;i<8;i++)
        {
            float x=(i&1)==0?.081f:.919f;
            float y=.14f+i*.087f;
            var a=sideways ? At(x,y) : At(y,x);
            var b=sideways ? At(1-x,y+.087f) : At(y+.087f,1-x);
            var line=b-a;
            float dir=Atan2(line.Y,line.X);
            if(age>=i && age<15)
                Beam(a,dir,0,5*scale,age-i,6,9-i,length:line.Length(),ink:i%2);
            if(age==i) Fire(a,dir,8,Medium,1,bloom:5,lifetime:14);
            if(age==15)
            {
                const int n=26;
                for(int j=0;j<n;j++)
                {
                    float u=j/(float)n;
                    var p=Vector2.Lerp(a,b,u);
                    float arc=Sin(u*Tau*2);
                    Fire(p,dir+Down+arc*.55f,4+2*arc,Small,i%2==0?0:2,bloom:3,lifetime:32);
                }
            }
        }
    }

    void MiddleCity(int t)
    {
        // Vertical streets, horizontal streets, then both at once.
        int age=t%45, level=t/45;
        int lane=0;
        for(int axis=0;axis<2;axis++)
        {
            if(level<2 && level!=axis) continue;
            bool vertical=axis==0;
            for(int i=1;i<=5;i++)
            {
                float x=i/6f;
                var p=vertical ? At(x,0) : At(0,x);
                if(age<17) Beam(p,vertical?Down:0,0,4*scale,age,9,8,ink:0);
                if(age==16)
                    for(int j=0;j<26;j++)
                    {
                        float u=(j+.5f)/26;
                        float direction=(i+j)%2==0?0:PI;
                        var point=vertical?At(x,u):At(u,x);
                        Fire(point,vertical?direction:direction+Down,5,Small,0,
                            spin:(j&1)==0?.045f:-.045f,hold:5,lifetime:26);
                    }
                if(i<5 && age%12==0 && lane%4==age/12)
                {
                    float mid=x+1/12f;
                    float a=vertical?Down:0;
                    for(int j=0;j<3;j++)
                        Fire(vertical?At(mid,0):At(0,mid),a,23,Large,2,
                            hold:j*2,bloom:5,size:5);
                }
                if(i<5) lane++;
            }
        }
    }

    void MiddleBow(int t)
    {
        int age=t%34;
        if(age==0) Ring(source,12,phase,10,Rice,3);
        for(int k=-1;k<=1;k+=2)
        {
            var p=source+new Vector2(k*53,-41)*scale;
            if(age<=19)
            {
                float a=-Down+k*(.48f+.027f*Max(age-9,0));
                for(int i=-3;i<=3;i++)
                    Beam(p,a+i*.18f,age<9?0:k*.027f,4*scale,age,9,11,ink:i%2==0?0:1);
            }
            // The upper bow splinters into descending, staggered arrowheads.
            if(age is >=12 and <25)
            {
                int row=age-12;
                float x=.5f+k*(.47f-.031f*row);
                Fire(At(x,0),Down+k*.15f,24,Arrow,0,size:3);
                if(row%2==0)
                    Fan(p,8,Down+k*(.85f-.053f*row),.14f,12,Rice,2,k*.007f);
            }
        }
    }
}
