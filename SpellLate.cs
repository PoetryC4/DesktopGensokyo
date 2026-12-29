using System.Numerics;
using static System.MathF;
using static Shot;

internal static partial class SpellBook
{
    private static SpellCard[] LateCards() =>
    [
        new(19,Figure.CherrySnow,"樱符「西行樱吹雪」",Post.High,"六路粉白花瓣交替拧转，两边扇缘落下稀疏碎樱",[Rose,White,Purple,0xff98d8]),
        new(65,Figure.ChargedYahoo,"大声「激动 Yahoo」",Post.Roving,"紫色回声圈扩开，两翼折返，聚成声团再爆开",[Purple,Rose,0xe674fe,White]),
        new(66,Figure.PoisonMurder,"毒爪「剧毒杀害」",Post.Roving,"两色爪痕相互穿插，齿尖逐节分离，毒针向外迸散",[0x706bff,0xfc69dd,Purple,White]),
        new(68,Figure.Gagouji,"雷矢「元兴寺的龙卷」",Post.Roving,"金珠牵出螺旋箭尾，展开后化作折线雷网",[Yellow,Amber,0xffec95,White]),
        new(69,Figure.Banquet,"圣童女「大物忌正餐」",Post.Center,"三股朱红珠链绕成三叶结，青色方符穿过珠链",[0xff786a,White,0x6552ff,Blue]),
        new(71,Figure.TanukiChanges,"「猯藏化弹幕十变化」",Post.Center,"绿兽踏出交叉队列，红鸟与两色纸人陆续加入夜行",[Green,Red,0xff817f,Sky]),
        new(73,Figure.TidalScale,"鳞符「逆鳞的大惊涛」",Post.Roving,"四道彩鳞卷起浪头，打旋后向四周飞散",[Green,Aqua,Sky,Rose]),
        new(74,Figure.NinthHead,"飞头「第九个头」",Post.High,"九处飞头夹射红光，蓝玉从弧顶落到交点两侧",[Red,Rose,Blue,Sky]),
        new(75,Figure.FullMoonHowl,"咆哮「满月的远吠」",Post.Roving,"蓝白月晕迸成雾环，雾中红珠越过外沿",[0x8d96ff,White,Red,0xff727a]),
        new(77,Figure.KotoRequiem,"筝曲「下克上安魂曲」",Post.Roving,"银蓝琴弦从下方扬起，随琴音错拍左右摆动",[0xb9beff,White,0x808aff,Sky]),
        new(78,Figure.ReverseBow,"逆弓「天壤梦弓的诏敕」",Post.Roving,"红色倒箭向上飞，越过上沿又从脚下换色穿回",[Red,Rose,Sky,Green]),
        new(79,Figure.SevenIssun,"「七个一寸法师」",Post.High,"七色短弧轮转张开，大玉按绿、黄、蓝逐层加入",[Red,Amber,Yellow,Green,Aqua,Blue,Rose]),
        new(80,Figure.SpiritDrum,"二鼓「怨灵绫鼓」",Post.Roving,"金色鼓点敲向四边，红色雁阵从鼓点处往回传",[Yellow,Red,White,Rose]),
        new(80,Figure.Sticking,"六鼓「Alternate Sticking」",Post.Roving,"两侧金鼓交替，波状小珠与大玉错拍横贯",[Yellow,0xffed84,Amber,White]),
        new(83,Figure.EagleShot,"弹符「鹰已击中」",Post.High,"白色光团散开，红鳞向两侧抛出，编成星形网",[Red,0xff8a88,White,0xffccd4]),
        new(84,Figure.September,"赏月酒「月狂的九月」",Post.High,"花轮沿圆周排开，彩珠依次从花瓣中脱落",[Red,Purple,Blue,Aqua,Green,Yellow]),
        new(85,Figure.IndigoDream,"月符「绀色的狂梦」",Post.High,"空心绀色长环沿折角织成梦带，粉色小卷从中散开",[0x687cff,0xf58ee6,Blue,Rose]),
        new(86,Figure.Egret,"「孤翼的白鹭」",Post.Roving,"金色光球从两翼依次掠过，沿弧线展开金白扇光",[Yellow,0xffef96,White,Amber]),
        new(87,Figure.GrazeInferno,"狱炎「擦弹的狱意」",Post.Roving,"灼热外环包着间隔更宽的红珠，外缘留出擦身的缺口",[Red,0xff4250,Rose,0xff828f]),
        new(88,Figure.KillingLily,"「杀意的百合」",Post.High,"红白花柱从边缘冲起，弧瓣交叉闭合，花蕊斜射",[Red,0xff596e,0xff8c93,White]),
        new(88,Figure.ShiveringStar,"「战栗的寒冷之星」",Post.High,"冷白同心环成组扩散，每组依次错开细小的生路",[0x8f83ff,0x868aff,0xb1baff,White]),
        new(89,Figure.LunarImpact,"月「月狂冲击」",Post.Roving,"月球从上空接连坠下，落地将蓝星震向上下两方",[Red,0x7687ff,0xa5caff,White])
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
        int turn=t/22, sign=(turn&1)==0 ? 1 : -1;
        float theta=phase+turn*.24f+sign*(t%22)*.129f;
        for(int i=0;i<6;i++)
        {
            float b=theta+i*Tau/6;
            Fire(source,b,11+2*Sin(.3f*t),Petal,(turn+i)%2==0?0:3,sign*.005f);
        }
        if(t%3!=0) return;
        for(int side=-1;side<=1;side+=2)
        {
            float fan=Sin(t*.37f+side*.36f);
            Vector2 p=source+new Vector2(side*(165+64*fan),34*fan)*scale;
            Fire(p,Down+side*(.26f-.3f*fan),10+t%4,Rice,2,gravity:.12f);
        }
    }

    void LateChargedYahoo(int t)
    {
        int beat=t%45;
        if(beat<22 && beat%5==0) Ring(source,23,phase+beat*.087f,16,Scale,0,reflect:1,size:1);
        // 收声时所有回声同时汇向口前，停一拍再沿锁定的方向吐出。
        if(beat!=18) return;
        foreach(var target in LockOn(t/45))
        {
            float aim=target.From(source);
            var mouth=source+Polar(aim,106*scale);
            for(int i=0;i<29;i++)
            {
                float b=phase+i*2.4f;
                float r=74+i%5*14;
                var p=mouth+Polar(b,r*scale);
                Fire(p,b+PI,r/9,Scale,i%2==0?2:1,waitAt:9,hold:1,
                    then:Polar(aim+.68f*Sin(b),12+i%7*1.6f),target:target.Id,bloom:3);
            }
        }
    }

    void LatePoisonMurder(int t)
    {
        int tooth=t%28;
        if(tooth>=12) return;
        for(int side=-1;side<=1;side+=2)
        for(int i=-8;i<=8;i++)
        {
            // 两排锯齿先沿相反方向弯进来，整排同时脱开。
            float a=(side==1?Down:-Down)+i*.18f+side*tooth*.063f;
            int notch=(i+10)%3;
            float radius=66+tooth*12+(notch==0?26:0);
            var p=source+Polar(a,radius*scale);
            Fire(p,a+side*.56f,3,Crystal,side==1?1:0,waitAt:14-tooth,
                then:Polar(a+side*(.22f+notch*.175f),10+(i+tooth+8)%6),bloom:2);
        }
    }

    void LateGagouji(int t)
    {
        int beat=t%24;
        if(beat>=16) return;
        int sign=t/24%2==0?1:-1;
        for(int i=0;i<16;i++)
        {
            float baseAngle=phase+Tau*i/16+sign*(beat*.048f+t/24*.27f);
            float zig=(2-Abs((beat+2)%8-4))*.036f;
            Fire(source,baseAngle,16,beat==0?Medium:Arrow,beat<10?0:2,waitAt:14,
                then:Polar(baseAngle+sign*(.23f+zig*6),14));
        }
    }

    void LateBanquet(int t)
    {
        // 三股珠链围出三叶结，缓慢反向后生出第二个结。
        for(int i=0;i<3;i++)
        for(int k=0;k<2;k++)
        {
            float u=t+k*.5f;
            float a=phase+Tau*i/3+1.82f*Sin(u*.067f);
            Fire(source-Polar(a,k*5.1f*scale),a,10.2f,Rice,0,.018f*Cos(.068f*u));
        }
        if(t%8==0)
        {
            int n=7+3*(t/36);
            for(int i=0;i<n;i++)
            {
                float a=phase+Tau*i/n-t*.037f;
                Fire(source,a,11,Talisman,i%2+2,-.008f);
            }
        }
    }

    void LateTanukiChanges(int t)
    {
        // 逐段换队形。两条交错兽径始终留着，飞鸟、纸人分拍进入空档。
        int act=Math.Min(t/13,9);
        if(t%3==0)
        {
            for(int side=-1;side<=1;side+=2)
            {
                var p=At(.5f+side*(.32f-.13f*Sin(.092f*t)),.015f);
                float a=Down+side*(.82f+.27f*Cos(t*.11f));
                Fire(p,a,17,Beast,0,side*.002f,size:1,bloom:2);
                if(act>=1) Fire(At(.5f+side*.38f,.985f),-a,15,Beast,0,-side*.005f,bloom:2);
            }
        }
        if(act>=2 && t%13==0)
        {
            for(int side=-1;side<=1;side+=2)
            {
                float y=act%2==0?.27f:.73f;
                var p=At(.5f-side*.46f,y);
                for(int i=0;i<7;i++)
                {
                    float a=(side==1?0:PI)+side*(act%2==0?.37f:-.37f);
                    Fire(p,a,17,Bird,1,side*.016f*(act%2==0?-1:1),hold:i*2,bloom:i*2+1);
                }
            }
        }
        if(act>=4 && t%6==0)
            for(int i=0;i<2+act/3;i++)
            {
                float x=(i+.5f+.31f*Sin(.09f*t+i))/(2+act/3);
                bool up=act>=6 && i%2==0;
                Fire(At(x,up?.99f:.01f),up?-Down:Down,12+i%3,PaperMan,up?3:2,bloom:3);
            }
        if(act==9 && t%5==0) Ring(source,10,phase+t*.21f,13,Bird,1);
    }

    // 辉针城
    void LateTidalScale(int t)
    {
        // 卷起时鳞片沿浪尖的小圆弧排队，每道浪头在同一拍松开。
        int age=t%28;
        if(age>=23) return;
        int layer=t/28;
        float dir=(layer&1)==0 ? 1 : -1;
        for(int i=0;i<3;i++)
        {
            float a=(age+i/3f)*.425f;
            var p=source+new Vector2(dir*(142*Cos(a)+8*(age-10)),87*Sin(a))*scale;
            float b=a+phase+layer*1.7f;
            Fire(p,b,1.4f,Scale,layer%4,waitAt:23-age,hold:2,then:Polar(b,11+i*2),
                size:1,bloom:2);
            if(age is >=10 and <20)
            {
                float u=(age-10+i/3f)*Tau/10;
                Vector2 r=source+new Vector2(dir*235,-49)*scale+Polar(u,62*scale);
                Fire(r,u,2,Scale,(layer+1)%4,waitAt:23-age,then:Polar(u,13),bloom:2);
            }
        }
    }

    void LateNinthHead(int t)
    {
        int age=t%34, volley=t/34;
        Vector2 focus=At(.5f+.12f*Sin(phase+volley*2),.69f);
        for(int i=-4;i<=4;i++)
        {
            var p=At(.5f+.104f*i,.16f+.019f*i*i);
            if(age==0)
                Fire(p,Down,0,Bubble,0,hold:23,size:2,bloom:3,lifetime:23);
            if(age==4 || age==16)
                Ring(p,8,phase+i*.18f+age*.1f,9,Small,2);
            if(age>=23) continue;
            float b=Atan2(focus.Y-p.Y,focus.X-p.X);
            float length=Vector2.Distance(focus,p);
            for(int k=-1;k<=1;k+=2)
            {
                float spread=k*(.06f+.082f*Cos(age*.32f));
                Beam(p,b+spread,0,3*scale,age,8,14,length:length*1.27f,ink:1);
            }
        }
    }

    void LateFullMoonHowl(int t)
    {
        int age=t%40;
        if(age==0) Ring(source,34,phase+t*.061f,15,Medium,0);
        if(age>=13) return;
        for(int i=0;i<18;i++)
        {
            float a=phase+Tau*i/18+age*.217f;
            float v=11+2.4f*Sin(i*5.013f+age*3.71f);
            Fire(source,a,v,age%3==0?Bubble:Medium,age%2,waitAt:13,hold:1,
                then:Polar(a+.22f*Sin(i),16),bloom:3,releaseInk:2+i%2);
        }
    }

    void LateKotoRequiem(int t)
    {
        for(int side=-1;side<=1;side+=2)
        {
            int beat=(t+(side==1?15:0))%30;
            if(beat>21) continue;
            float bow=.25f*Sin(.3f*t+side);
            for(int i=0;i<3;i++)
            {
                float x=.5f+side*(.31f+.062f*i+.032f*Cos(beat*.33f+i));
                float a=-Down-side*(.42f-.15f*i)+bow;
                Fire(At(x,.995f),a,14+i%2,Small,(i+t/30)%3,
                    spin:side*.014f,waitAt:21,then:Polar(a-.32f*side,12),bloom:2);
            }
        }
    }

    void LateReverseBow(int t)
    {
        if(t%4!=0) return;
        // 先从头顶飞出，稍后从桌面下沿同一列反向穿场。
        for(int i=0;i<15;i++)
        {
            float x=(i+.5f+.35f*Sin(i*11.73f+t*3.41f+phase))/15;
            if(Abs(x-(.5f+.26f*Sin(t*.061f)))<.074f) continue;
            float velocity=12+3*Sin(i*3.18f+t*.89f);
            int ink=t/32%4;
            Fire(At(x,.3f+.08f*Cos(i+t)),-Down,velocity,Arrow,ink,bloom:2);
            Fire(At(x,.995f),-Down,velocity,Arrow,(ink+1)%4,hold:14,bloom:14);
        }
    }

    void LateSevenIssun(int t)
    {
        if(t%23==0)
            for(int i=0;i<7;i++)
            for(int j=-6;j<=6;j++)
            {
                float b=phase+Tau*i/7+j*.042f+t*.019f;
                Fire(source,b,13,Talisman,i,.006f);
            }
        if(t>=12 && t%14==12) Ring(source,12,.13f*t,11,Large,3);
        if(t>=40 && t%16==10)
            for(int side=-1;side<=1;side+=2)
                Ring(source+new Vector2(side*145,60)*scale,9,t*.16f,14,Large,2);
        if(t>=80 && t%10==4)
            Ring(source,16,phase-t*.11f,12,Large,5,-.009f);
    }

    void LateSpiritDrum(int t)
    {
        // 每个鼓点沿边缘依次亮起，再将三折雁阵推回场内。
        int cycle=t/21, age=t%21;
        if(cycle==0 && age==0) Ring(source,9,phase,15,Medium,0);
        if(age%3!=0) return;
        for(int edge=0;edge<=Math.Min(3,cycle);edge++)
        {
            float x=(age/3+.5f)/7;
            var p=edge switch
            {
                0 => At(x,.025f), 1 => At(.98f,x),
                2 => At(1-x,.975f), _ => At(.02f,1-x)
            };
            float a=Down+edge*Down;
            Fire(p,a,0,Medium,0,bloom:1,lifetime:5);
            for(int j=-2;j<=2;j++)
            {
                var offset=Polar(a+Down,10*j*scale)-Polar(a,11*Abs(j)*scale);
                Fire(p+offset,a,15,Rice,1,hold:4,bloom:4,size:1);
            }
        }
    }

    void LateSticking(int t)
    {
        int group=t/30, age=t%30;
        int side=group%2==0 ? 1:-1;
        float direction=side==1 ? PI:0;
        if(age==0)
        {
            for(int i=0;i<29;i++)
            {
                if((i+group*5)%10<3) continue;
                float x=.5f+side*(.455f+.032f*Cos(i*.3f+phase));
                Fire(At(x,(i+.5f)/29),direction,18,Small,0,bloom:4);
            }
        }
        if(age is 0 or 13)
            for(int i=0;i<13;i++)
            {
                if((i+2*group)%5==0) continue;
                float wobble=Cos(phase+age*.2f+i*1.05f);
                var p=At(.5f+side*(.455f+.032f*wobble),(i+.5f)/13);
                Fire(p,direction,15+3*wobble,Large,1,side*.003f,bloom:3);
            }
    }

    // 绀珠传
    void LateEagleShot(int t)
    {
        int age=t%42;
        if(age is 15 or 23)
            Ring(source,29,phase+t*.07f,12,Scale,1);
        if(age>=15) return;
        // 烟幕边的鳞弹先沿半径聚拢，再沿切线向两边飞，交织出大星形。
        for(int i=0;i<12;i++)
        {
            float a=phase+t/42*.24f+Tau*i/12;
            if(age%3==0)
                Fire(source,a+age*.15f,14,Bubble,2,bloom:4,lifetime:15);
            for(int side=-1;side<=1;side+=2)
                Fire(source,a,13,Scale,0,waitAt:15,then:Polar(a+side*1.33f,14),
                    bloom:9,lifetime:65);
        }
    }

    void LateSeptember(int t)
    {
        // 让每朵花的六色小环一同绽放，盛开后才变为各自的弹道。
        int row=t%43;
        if(row>5) return;
        for(int i=0;i<10;i++)
        {
            float angle=phase+t/43*.24f+Tau*i/10;
            var center=source+Polar(angle,scale*(168+row*4));
            for(int j=0;j<6;j++)
            {
                float petal=-Down+j*Tau/6;
                var p=center+Polar(petal,38*scale);
                float a=Tau*row/6+petal;
                Fire(p+Polar(a,19*scale),angle,3.5f,Small,j,waitAt:12-row,hold:2,
                    then:Polar(a+Sin(i*4.14f+row)*.36f,7+(j+row*3+i)%7),size:1,bloom:3,lifetime:57);
            }
        }
    }

    void LateIndigoDream(int t)
    {
        int age=t%57;
        if(age<26)
        {
            // 沿一个折角的蓝色梦带逐格织入，再放开各自的朝向。
            for(int k=0;k<5;k++)
            {
                float u=(age+k*.2f)/26;
                float a=phase+t/57*.73f+u*Tau;
                float r=131+124*u+37*Cos(5*a);
                var p=source+Polar(a,r*scale);
                Fire(p,a,4,Dream,0,waitAt:26-age,then:Polar(a+.45f*Sin(a*5),12),bloom:2);
            }
        }
        if(age is >=20 and <40)
            for(int k=0;k<9;k++)
            {
                float b=phase+k*Tau/9+age*.07f;
                float a=Tau*(age-20)/20;
                var p=source+(Polar(b,135)+Polar(a,46))*scale;
                Fire(p,a,3,Dream,1,waitAt:40-age,then:Polar(a+b,11),bloom:2);
            }
    }

    void LateEgret(int t)
    {
        // 白鹭的光源先在一条弧上相继点亮，金色细束随后从弧内次第扇开。
        int cycle=t/34, age=t%34;
        float side=(cycle&1)==0?1:-1;
        for(int i=0;i<24;i++)
        {
            int local=age-i/3;
            if(local<0 || local>=25) continue;
            float u=i/23f;
            var p=At(.5f+side*(.41f*u-.205f),.29f+.075f*Sin(u*Tau));
            float a=Down+side*((u-.5f)*4.65f+Math.Clamp(local-9,0,12)*.013f);
            if(local==0) Fire(p,a,0,Medium,0,bloom:3,lifetime:21);
            Beam(p,a,local>=9?side*.013f:0,3.4f*scale,local,9,13,ink:0);
        }
    }

    void LateGrazeInferno(int t)
    {
        if(t%20!=0) return;
        int ring=t/20;
        float gap=Down+.49f*Sin(phase+ring*1.41f);
        // 外圈每隔一段显露一小段缺口，内圈与缺口错位。
        for(int i=0;i<108;i++)
        {
            if(i%27 is <=2 or >=25) continue;
            float a=gap+Tau*i/108;
            Fire(source,a,16,Small,0,size:1);
        }
        Ring(source,30,gap+PI/30,12,Medium,1);
    }

    void LateKillingLily(int t)
    {
        // 先从画面两侧交替开花，第四拍同时升起三支，侧边一支横穿。
        int volley=t/22, age=t%22;
        if(volley>=6) return;
        bool flourish=volley==3;
        bool fromLeft=(volley&1)==0;
        int count=flourish ? 4:1;
        for(int i=0;i<count;i++)
        {
            bool horizontal=i==3;
            float x=flourish ? .26f+i*.24f : (fromLeft?.15f:.85f)+.095f*Sin(phase+volley*1.82f);
            var root=horizontal ? At(.995f,.35f):At(x,.995f);
            var axis=horizontal ? -Vector2.UnitX : -Vector2.UnitY;
            var normal=new Vector2(-axis.Y,axis.X);
            float distance=horizontal ? width:height;
            if(age==0)
            {
                Fire(root,Atan2(axis.Y,axis.X),0,Lily,0,bloom:3,size:4,lifetime:19);
                Fan(root,13,Atan2(axis.Y,axis.X),.17f,12,Lily,1);
            }
            if(age>=20) continue;
            Beam(root,Atan2(axis.Y,axis.X),0,10*scale,age,6,13,length:distance,ink:0);
            // 红白束两侧的弧瓣在上端交叉，再向花柱收束。
            float spread=scale*(flourish?99:160)*(1-.67f*Math.Clamp((age-12)/7f,0,1));
            for(int side=-1;side<=1;side+=2)
            {
                var p=root;
                for(int k=1;k<=9;k++)
                {
                    float u=k/9f;
                    var end=root+axis*(u*distance)+normal*(side*spread*Sin(PI*1.32f*u));
                    var delta=end-p;
                    Beam(p,Atan2(delta.Y,delta.X),0,4*scale,age,6,13,length:delta.Length(),ink:1);
                    p=end;
                }
            }
        }
    }

    void LateShiveringStar(int t)
    {
        // 同组各环共用空隙的朝向；只在下一组寒星出现时改变角度。
        int age=t%21;
        if(age>8 || age%2!=0) return;
        float theta=phase+.155f*(t/21);
        for(int i=0;i<60;i++)
        {
            if(i%15 is 0 or 1) continue;
            Fire(source,theta+i*Tau/60,17,Small,age/2%3,size:1);
        }
    }

    void LateLunarImpact(int t)
    {
        int moon=t/23, age=t%23;
        float x=.5f+.37f*Sin(phase+moon*2.39f);
        if(age==0)
        {
            // 固定落地拍数，以同一条轨迹同步触发撞击和两向星潮。
            float v=height*.94f/(29*scale);
            Fire(At(x,.01f),Down,v,Moon,0,bloom:5,lifetime:30);
        }
        if(moon==0) return;
        float last=.5f+.37f*Sin(phase+(moon-1)*2.39f);
        if(age<6) Mark(At(last,.95f),6-age,0);
        if(age is 6 or 10)
        {
            for(int i=0;i<36;i++)
            {
                float dx=(i+.5f+.37f*Sin(i*7.89f+t))/36;
                float y=.945f+.029f*Sin(phase+i*.83f);
                Fire(At(dx,y),-Down+.13f*Cos(i),15+(i%4),Star,1,gravity:.31f);
                Fire(At(dx,1-y),Down-.09f*Sin(i),10+i%3,Star,2,bloom:3);
            }
        }
    }
}
