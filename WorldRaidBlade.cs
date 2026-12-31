using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // A closed curve is a sequence of short finite hazards. Cut whole
    // segments out of both the art and hit tests, never just the glow.
    void BrokenLoop(Stroke style,int key,Vector2 origin,Vector2 radii,int repeats,int pieces,int open,
        float heading,float widthPx,int age,int warn,int sustain,int col)
    {
        if(age<0 || age>=warn+sustain)return;
        int n=repeats*pieces;
        for(int j=0;j<n;j++)
        {
            if(j%pieces<open)continue;
            float theta=heading+Tau*j/n;
            var a=origin+radii*Polar(theta,1);
            var b=origin+radii*Polar(theta+Tau/n,1);
            Trace(style,key+j,a,b,widthPx,age,warn,sustain,col);
        }
    }

    // Two bronze chain weights pull back before the mask comes off.
    // The second phase uses green ghost fire, not the first phase's brass.
    void Firewheels(int t)
    {
        var core=At(.5f,.47f);
        var p=t switch
        {
            <20=>LerpBeat(At(1.14f,.43f),At(.68f,.32f),t,0,20),
            <71=>LerpBeat(At(.68f,.32f),core,t,38,30),
            <173=>core,
            <218=>LerpBeat(core,At(.26f,.32f),t,176,20)-At(0,.14f*Sin(PI*Part(t,176,20))),
            _=>LerpBeat(At(.26f,.32f),At(.73f,.42f),t,218,58)
        };
        int pose=t switch
        {
            <20=>1,<45=>2,<59=>3,<69=>0,<73=>4,<85=>5,<163=>6+(t/3)%2,<183=>8,
            <216=>5, <276=>7+(t/5)%2,_=>5
        };
        NightActor(0,MobKind.Firewheel,p,pose,t<52,size:1.18f);
        if(t is >=14 and <=65)
        {
            if(t==14)
            {
                AimAt(0,2201,At(.235f,.64f));
                AimAt(1,2201,At(.83f,.67f),1);
            }
            for(int j=0;j<2;j++)
            {
                float side=j==0?-1:1;
                int a=t-17-12*j;
                var palm=p+new Vector2(side*59,-8)*scale;
                var foot=pins[j];
                float outwards=Part(a,8,9)-Part(a,21,12);
                var ball=Vector2.Lerp(palm,foot,outwards)+At(side*.065f,-.17f)*Sin(PI*outwards);
                FieldMark(Emblem.Ribbon,palm,4,4,t,to:ball);
                FieldMark(Emblem.Gem,ball,15,4,t);
                if(a>=0 && a<17)FieldMark(Emblem.Drop,foot,32,4,t);
                // The real chain bites as it straightens, not on its way out.
                Trace(Stroke.Chain,410+j,palm,ball,8,a-10,7,15,4,recipients[j]);
                if(a==17)
                {
                    Impact(foot,0xffb639,139);
                    BrokenCrown(foot,5,9,.09f,14,Square,4,side*.022f,42);
                }
                if(a is >=21 and <=31 && a%2==1)StrokeTrail(ball,foot-palm,t,4,Small,2,10);
            }
        }
        if(t is >=60 and <89)
        {
            Callout="鬼火 · 解面";
            FieldMark(Emblem.Aura,p-new Vector2(0,55*scale),54,6,t);
            if(t==72)Impact(p,0xbdff47,173);
            if(t is 74 or 79 or 84)
            {
                for(int i=0;i<7;i++)
                {
                    float a=Tau*i/7+(t-74)*.026f;
                    for(int j=0;j<6;j++)
                        Fire(p,a+.04f*j,10+j*1.9f,j%2==0?WispFire:Small,6,spin:.014f,lifetime:40);
                }
            }
        }

        // Inner and outer arms revolve in opposite directions. The weights
        // lay down a trail, the pair hangs overhead, then the rims rain down.
        for(int ring=0;ring<2;ring++)
        {
            int a=t-84-ring*12;
            if(a is <0 or >=104)continue;
            int sign=ring==0?1:-1;
            var span=At(ring==0?.397f:.213f,ring==0?.336f:.184f);
            float growth=.17f+.83f*Part(a,0,15);
            float roll=Part(t,149,20);
            float angle=1.1f*ring+sign*(Min(64,a)*.066f+Max(0,a-64)*.017f);
            var center=core+At(0,-.10f*Part(t,129,19)+roll*.20f);
            var radius=span*(growth+roll*.065f);
            var end=center+radius*Polar(angle,1);
            if(t<=160)
            {
                FieldMark(Emblem.Gem,end,17,6,t);
                if(a<38)FieldMark(Emblem.Ribbon,p,4,6,t,to:end);
                FieldMark(Emblem.Ember,end,17,6,t);
                int alive=161-(84+ring*12)-14;
                BrokenLoop(Stroke.Chain,440+ring*64,center,radius,3,16,TightField?5:4,
                    angle,9,a,14,alive,6);
                for(int j=0;j<48;j++)
                {
                    if(j%16<(TightField?5:4))continue;
                    float theta=angle+Tau*j/48;
                    var tip=center+radius*Polar(theta,1);
                    if(a>=14 && (j+a)%3==0)FieldMark(Emblem.Ember,tip,15,6,t);
                    if(a is >=18 and <52 && a%5==0 && j%4==0)
                        Fire(tip,theta+sign*Down,13,WispFire,6,spin:sign*.035f,lifetime:27);
                }
                if(t is >=114 and <149)Callout="双轮 · 内外逆转";
            }
            // A snapshot at the hang. Each curtain occupies a piece of the
            // former circumference. The holes are staggered on the two rims.
            for(int j=0;j<15;j++)
            {
                if(j%5==ring || j%5==2 && TightField)continue;
                int b=t-146-ring*9-j%3;
                float theta=Tau*j/15+.34f*ring;
                var foot=core+span*Polar(theta,1)+At(0,.07f);
                Trace(Stroke.Tide,580+ring*20+j,foot-At(0,.245f),foot,11,b,12,8,6);
                if(b==12)
                {
                    Impact(foot,0xb5f53d,59);
                    Fire(foot,theta,12,WispFire,6,spin:sign*.042f,lifetime:32);
                }
            }
        }
        // The open collar launches jets that curve down into toxic fountains.
        for(int salvo=0;salvo<3;salvo++)
        {
            int a=t-193-salvo*25;
            if(a<0 || a>42)continue;
            if(a==0)
            {
                var mouth=p-Vector2.UnitY*56*scale;
                Impact(mouth,0xb5ed23,79);
                for(int j=0;j<9;j++)
                {
                    float x=.07f+.105f*j+.03f*(salvo%2);
                    var foot=At(x,.76f+.11f*Sin(j*1.68f+salvo));
                    int delay=17+j%3;
                    for(int k=0;k<4;k++)
                    {
                        int life=delay+k;
                        Fire(mouth,-Down,0,k==0?Medium:Small,6,bloom:2,lifetime:life,
                            keepForPath:true,path:n=>Vector2.Lerp(mouth,foot,n/(float)life)-At(0,.33f*Sin(PI*n/life)));
                    }
                }
            }
            for(int j=0;j<9;j++)
            {
                float x=.07f+.105f*j+.03f*(salvo%2);
                var foot=At(x,.76f+.11f*Sin(j*1.68f+salvo));
                int b=a-17-j%3;
                if(b is >=-8 and <=12)FieldMark(Emblem.Drop,foot,29,6,t);
                if((j+salvo)%4!=0 && b is >=0 and <=13)
                {
                    float erupt=Min(Part(b+1,0,4),1-Part(b,8,6));
                    FieldMark(Emblem.Ember,foot,31*erupt,6,t+j);
                    if(b==4)
                        for(int n=-2;n<=2;n++)
                            Fire(foot,-Down+n*.116f,19+n%2,WispFire,6,gravity:.71f,lifetime:39);
                }
                if(b==0)
                {
                    Impact(foot,0xbcff3a,73);
                    if((j+salvo)%4!=0)Crest(foot,-Down,.83f,4,13+j%3,WispFire,6,(j%2==0?1:-1)*.013f,35,1);
                }
            }
        }
    }

    // The hand strikes first. Steel pillars rise in successive ranks from
    // the shock front. The last one gets torn free and swung across the lane.
    void RedDragon(int t)
    {
        var a=At(.24f,.43f);var b=At(.76f,.53f);
        var high=At(.51f,.235f);var basePt=At(.5f,.545f);
        var p=t switch
        {
            <18=>LerpBeat(At(-.15f,.79f),a,t,0,18),
            <48=>LerpBeat(a,b,t,31,9),
            <83=>LerpBeat(b,a,t,61,8),
            <110=>LerpBeat(a,high,t,86,12)-At(0,.14f*Sin(PI*Part(t,86,12))),
            <187=>LerpBeat(high,basePt,t,110,9),
            <235=>LerpBeat(basePt,At(.75f,.38f),t,187,16),
            <277=>LerpBeat(At(.75f,.38f),At(.23f,.30f),t,255,21),
            _=>LerpBeat(At(.23f,.30f),At(.67f,.63f),t,291,9)
        };
        int pose=t switch
        {
            <23=>0,<31 or >=49 and <61 or >=280 and <291=>1,
            <44 or >=61 and <73 or >=291 and <300=>2,
            >=85 and <119=>3,>=119 and <132 or >=300 and <309=>4,
            >=193 and <254=>5+(t/4)%2,_=>0
        };
        NightActor(0,MobKind.Moyuan,p,pose,t is >=43 and <73 or >=195 and <277,
            size:1.19f,hit:t is >=32 and <=40 or >=62 and <=69 or >=112 and <=119 or >=292 and <=300?26:0);
        for(int i=0;i<3;i++)
        {
            int age=t-(i==0?31:i==1?61:291);
            if(age is < -10 or >20)continue;
            var from=i==2?At(.23f,.30f):i==1?b:a;
            var to=i==2?At(.67f,.63f):i==1?a:b;
            Trace(Stroke.Claw,800+i,from,to,13,age+10,10,1,0);
            if(age<0)FieldMark(Emblem.Spark,from,56,0,t);
            if(age is >=0 and <9)
            {
                StrokeTrail(p,to-from,t,0,Scale,3,13);
                FieldMark(Emblem.Ribbon,from,16,0,t,to:p);
            }
            if(age==9)
            {
                Impact(to,0xe92028,151);
                Crest(to,AngleOf(from-to),2.7f,21,15,Knife,8,.012f,33,2);
            }
        }

        if(t is >=92 and <=119)
        {
            FieldMark(Emblem.Ring,basePt,179-(t-92)*4,0,t);
            Trace(Stroke.Dragon,804,high,basePt,21,t-97,13,1,0);
            if(t==119)
            {
                Impact(basePt,0xe13432,210);
                BrokenCrown(basePt,6,11,.1f,18,Square,0,.013f,35);
            }
        }
        for(int wave=0;wave<3;wave++)
        {
            // Each rank erupts only after the red lotus marks are visible.
            int n=wave==0?7:wave==1?11:15;
            for(int j=0;j<n;j++)
            {
                if((j+wave)%5==1)continue;
                float angle=Tau*(j+.27f*wave)/n;
                var spot=basePt+At(.145f+.155f*wave,.13f+.124f*wave)*Polar(angle,1);
                int age=t-(132+wave*18+j%3);
                if(age is < -12 or >18)continue;
                if(age<0)
                {
                    FieldMark(Emblem.Drop,spot,31,0,t);
                    FieldMark(Emblem.Ribbon,basePt,2,0,t,to:spot);
                }
                if(age==0)
                {
                    Impact(spot,0xda3220,77);
                    for(int k=0;k<6;k++)Fire(spot,k*Tau/6+angle,10+k%2*3,Square,k%2==0?0:8,bloom:3,lifetime:24);
                }
                var top=spot-At(0,(.17f+wave*.042f)*(.2f+.8f*Part(age,0,3)));
                if(age<0)top=spot-At(0,.17f+wave*.042f);
                Trace(Stroke.Dragon,830+wave*20+j,spot,top,16,age+12,12,13,0);
                if(age>=0 && age<13)FieldMark(Emblem.Column,spot,16,0,age,angle,to:top);
                if(age==11 && j%2==0)
                {
                    float back=AngleOf(basePt-top);
                    Crest(top,back,1.33f,4,14,Scale,8,(wave%2==0?1:-1)*.027f,33,1);
                }
            }
        }
        if(t is >=183 and <=254)
        {
            var socket=At(.75f,.40f);
            if(t<212)
            {
                FieldMark(Emblem.Column,socket,26,0,t,0,socket-At(0,.36f));
                Callout="龙柱 · 拔地";
            }
            for(int swing=0;swing<2;swing++)
            {
                int age=t-212-swing*22;
                if(age is < -8 or >18)continue;
                int sign=swing==0?1:-1;
                float d=PI+sign*(-1.32f+2.63f*Part(age,0,17));
                var head=p+Polar(d,Min(width*.44f,height*.61f));
                Trace(Stroke.Dragon,912+swing,p,head,24,age+8,8,18,8,turn:age<0?0:sign*.155f);
                if(age<0)continue;
                Callout="龙柱 · 横扫";
                FieldMark(Emblem.Column,p,24,8,age,d,head);
                FieldMark(Emblem.Cleave,p,181,0,t,d-1.24f);
                if(age%2==0)
                {
                    Impact(head,0xe36121,72);
                    for(int j=-4;j<=4;j++)
                        Fire(head,d+j*.24f,12+Abs(j)*2,Scale,j%2==0?8:0,sign*.025f,bloom:2,lifetime:39);
                }
            }
        }
        if(t==255)
        {
            Impact(p,0xef451f,190);
            for(int j=-24;j<=24;j++)
                if(j%8!=0)Fire(p,PI*.85f+j*.05f,16+Abs(j)%5*2,Knife,0,spin:-.008f,lifetime:43);
        }
        if(t==300)BrokenCrown(p,6,12,.04f,19,Rice,8,.017f,34);
        // The final blow snaps the shaft. Fragments split in sequence
        // along the last charge, starting at the clenched fist.
        for(int j=0;j<8;j++)
        {
            int age=t-302-j*2;
            if(age is < -9 or >10)continue;
            var fissure=Vector2.Lerp(At(.67f,.63f),At(.23f,.30f),j/7f);
            if(age<0)FieldMark(Emblem.Drop,fissure,23,8,t);
            if(age==0)
            {
                Impact(fissure,0xeb7423,83);
                for(int i=-1;i<=1;i+=2)
                    Crest(fissure,AngleOf(At(.44f,.33f))+i*Down,1.05f,5,16,Scale,0,i*.028f,26,1);
            }
        }
    }

    // The snow pocket stays where the swordsman set it. A dash crosses
    // the pocket and exits it. Slowing the entire desktop would remove
    // the option to step out of the combo.
    void SnowDuel(int t)
    {
        var ledge=At(.70f,.32f);
        var p=LerpBeat(At(1.16f,.78f),ledge,t,0,17);
        bool left=true;
        int pose=t<17?2:0;
        float contact=0;
        if(t is 26 or 137)
        {
            int index=t==26?0:1;
            pins[index]=Framed(AimAt(index,2400+index,At(.48f,.55f)),.245f,.38f,.66f);
        }
        if(t>=26)
        {
            int side=t<137?0:1,a=t-(side==0?26:137);
            if(side==1)p=At(.28f,.22f);
            var center=pins[side];
            if(a<102)
            {
                SnowCenter=center;
                SnowRadius=height*.34f*Min(Part(a+1,0,10),1-Part(a,92,10));
                FieldMark(Emblem.Snow,center,SnowRadius/scale,2,a);
                if(a<16)
                {
                    FieldMark(Emblem.Ribbon,side==0?ledge:At(.28f,.22f),4,2,a,to:center);
                    Callout="风雪 · 迟行";
                    pose=1;
                }
                if(a==9)
                {
                    Impact(center,0x9ee7ff,113);
                    BrokenCrown(center,5,9,side*.57f,13,Petal,5,.018f,44,.36f,3);
                }
            }
            // A red flash on the guard announces the final return stroke.
            for(int i=0;i<3;i++)
            {
                int k=a-(i==0?25:i==1?48:75);
                if(k< -10)continue;
                int sign=((side+i)%2==0?-1:1);
                var off=At(.285f,.157f);
                var from=i==0?(side==0?ledge:At(.28f,.22f)):center+off*new Vector2(-sign,i==1?1:-1);
                var to=center+off*new Vector2(sign,i==1?-1:1);
                to=Framed(to,.076f,.17f,.90f);
                from=Framed(from,.076f,.17f,.90f);
                left=sign<0;
                var d=to-from;
                int hue=i==2?0:2;
                p=LerpBeat(from,to,k,0,i==2?5:6);
                if(k>17)continue;
                if(k<0)
                {
                    FieldMark(Emblem.Spark,p+new Vector2(sign*37,-18)*scale,25+(k+10)*5,hue,t);
                    pose=i==2?4:1;
                }
                Trace(Stroke.Frost,940+i,from,to,i==2?17:11,k+10,10,7,hue);
                if(k is >=0 and <=6)
                {
                    pose=i==2?5:2;
                    contact=18;
                    if(k%2==0)StrokeTrail(p,d,t,hue,Needle,4,11);
                    FieldMark(Emblem.Cleave,p,103,hue,t,AngleOf(d)-1.12f);
                }
                if(k==6)
                {
                    Impact(to,i==2?0xff183b:0x8abbec,110);
                    Crest(to,AngleOf(-d),2.8f,i==2?24:14,15,Knife,hue,-sign*.011f,39,1);
                }
                if(k>6)
                {
                    pose=k<13?3:0;
                    FieldMark(Emblem.Cleave,to,89+(k-6)*7,hue,t,AngleOf(-d)-1.14f);
                }
            }
            if(a>=89)
            {
                var destination=side==0?At(.28f,.22f):At(.58f,.20f);
                int leap=side==0?18:13;
                p=LerpBeat(p,destination,a,89,leap)-At(0,.11f*Sin(PI*Part(a,89,leap)));
                pose=a<89+leap?6:1;
                left=side==1;
            }
        }
        if(t>=239)
        {
            if(t==239)AimAt(5,2490,At(.5f,.7f));
            var end=Framed(pins[5],.18f,.53f,.79f);
            var start=At(.58f,.20f);
            left=start.X>end.X;
            p=LerpBeat(start,end,t,252,6);
            if(t<258)
            {
                Callout="飞雪 · 断";
                FieldMark(Emblem.Ring,end,195-(t-239)*6,0,t);
                FieldMark(Emblem.Aura,p,63,0,t);
                Trace(Stroke.Frost,971,start,end,18,t-239,13,6,0);
                pose=t<252?4:6;
            }
            else
            {
                if(t==258)Impact(p,0xdaf5ff,219);
                pose=t<272?3:0;
                for(int i=0;i<2;i++)
                {
                    int k=t-258-11*i;
                    if(k<0 || k>27)continue;
                    float r=height*(.03f+.034f*k);
                    BrokenLoop(Stroke.Frost,975+i*60,p,new(r,r*.82f),6,10,4,i*.31f,9,k,5,23,i==0?2:5);
                    if(k==6)BrokenCrown(p,6,10,i*.31f,16,Scale,i==0?2:5,0,34,.39f);
                }
            }
        }
        NightActor(0,MobKind.Snowblade,p,pose,left,size:1.22f,hit:contact);
    }
}
