using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // Chroma Lampmaster. Lanterns hang on moving chains. The scythe and
    // successive hands attack first. A new ignition sets off a bright burst
    // from the crown, then its narrow, late follow-up reaches the marked floor.
    void Lamps(int t)
    {
        var a=At(.31f,.31f);var b=At(.71f,.51f);var c=At(.50f,.34f);
        var p=t switch
        {
            <24=>LerpBeat(At(-.16f,-.22f),a,t,0,21)+At(.03f*Sin(t*.15f),0),
            <65=>LerpBeat(a,b,t,33,16)-At(0,.19f*Sin(PI*Part(t,33,16))),
            <135=>LerpBeat(b,c,t,91,26),
            >=270=>LerpBeat(c,At(.46f,.55f),t,276,14),
            _=>c
        };
        int dusk=t-113;
        float night=Min(Part(dusk,0,16),1-Part(t,267,18));
        if(night>0)FieldMark(Emblem.Eclipse,p,night*height/scale,3,t);
        bool low=t is >=36 and <55 or >=279 and <299;
        int pose=low?2:t<32?1:t is >110 and <140?5:t>140?6+(t/5)%2:t/7%2+3;
        NightActor(0,MobKind.Lampmaster,p,pose,t is >=52 and <118,size:1.24f,hit:t is >=36 and <49?19:0);
        if(t<55)
        {
            Trace(Stroke.Claw,1100,a,b,13,t-18,15,1,4);
            if(t is >=33 and <49)
            {
                FieldMark(Emblem.Cleave,p,124,4,t,Part(t,33,16)*4-PI);
                StrokeTrail(p,b-a,t,8,Knife,3,14);
            }
            if(t==49)BrokenCrown(p,5,10,.73f,17,Knife,4,.021f,40);
        }
        for(int i=0;i<4;i++)
        {
            int k=t-62-i*10;
            int dir=i%2==0?1:-1;
            if(k is < -10 or >14)continue;
            var hand=p+Polar((i-1.5f)*1.7f,82*scale);
            if(k==-10)AimAt(i,2701,At(.21f+i*.2f,.6f),i);
            var end=pins[i];
            var pt=Vector2.Lerp(hand,end,Part(k,0,4)-Part(k,5,9));
            FieldMark(Emblem.Ribbon,hand,10,3,k,to:pt);
            FieldMark(Emblem.Spark,pt,17,8,k);
            Trace(Stroke.Spear,1101+i,hand,end,9,k+10,10,7,8,recipients[i]);
            if(k==4)
            {
                Impact(end,0xff8927,67);
                Crest(end,AngleOf(hand-end),2.74f,13,14,Rice,3,dir*.016f,34);
            }
        }
        for(int i=0;i<4;i++)
        {
            // The orange light is in the lantern itself. It disappears when
            // drawn in. Strings stay fixed to the actor through the approach.
            int sign=(i%2==0?-1:1);
            var top=p+new Vector2(38*sign,-47)*scale;
            var lamp=p+At(sign*((i<2?.154f:.296f)+.018f*Sin(t*.13f+i)),
                (i<2?-.10f:.148f)+.03f*Sin(t*.146f+i*1.3f));
            int start=142+i*33;
            int k=t-start;
            bool hot=t<117? t>=i*13+11:t>=119+i*4 && k<0;
            if(k is >=-8 and <0)lamp=Vector2.Lerp(lamp,p,Part(k,-8,10));
            FieldMark(Emblem.Ribbon,top,2,3,t,to:lamp);
            if(hot)FieldMark(Emblem.Aura,lamp,58,8,t);
            NightActor(4+i,MobKind.Brazier,lamp,hot?1:0,size:.98f,target:false);
            if(k is < -10 or >32)continue;
            if(k==-10)AimAt(6+i,2750+i,At(.15f+i*.2f,.67f));
            var aim=pins[6+i];
            var delta=aim-p;
            float bearing=AngleOf(delta);
            if(k<0)Callout="点灯 · "+(4-i)+" 盏";
            else if(k<23)Callout="光明爆炸 · "+(i+1);
            if(k is >=-5 and <10)
            {
                float size=k<0?75+k*10:100+k*13;
                FieldMark(Emblem.Lamp,p,size,5,k,bearing);
            }
            if(k==0)
            {
                Impact(p,0xf7fbff,165);
                BrokenCrown(p,8,11,bearing,20,Needle,5,.006f*sign,46,.27f);
            }
            if(k==3)BrokenCrown(p,8,8,bearing+.09f,14,Small,2,-.012f*sign,40,.39f);
            if(k is >=3 and <22)FieldMark(Emblem.Drop,aim,43,0,t);
            if(k is >=6 and <=18)
            {
                var ball=Vector2.Lerp(p,aim,Part(k,9,9));
                FieldMark(Emblem.Ember,ball,19,8,t);
            }
            Trace(Stroke.Comet,1111+i,p,aim,9,k-3,12,6,8,recipients[6+i]);
            if(k==18)
            {
                Impact(aim,0xff5c2a,125);
                BrokenCrown(aim,4,11,bearing,13,Flame,8,.028f*sign,37,.34f,3);
            }
        }
        if(t is >=271 and <302)
        {
            if(t==271)Callout="复明";
            for(int i=-1;i<=1;i+=2)
            {
                float angle=Down+i*(1.6f-3.03f*Part(t,283,16));
                var edge=p+Polar(angle,.49f*height);
                Trace(Stroke.Claw,1121+i,p,edge,14,t-271,12,17,4,turn:t<283?0:-.19f*i);
                if(t>=283 && t<300 && t%2==0)Crest(edge,angle+PI,1.1f,3,15,Star,4,.043f*i,21);
            }
        }
    }

    // Clea paints a slash into motion, then calls a different creature. A
    // mounted lance and a folded stone guardian form the two-part heavy
    // summon. The latter actually bounces before hitting a second time.
    void Atelier(int t)
    {
        // Finish the descent before the first summon. Only the puppets
        // travel across the stage, while Clea conducts from this point.
        var p=LerpBeat(At(.50f,-.16f),At(.50f,.295f),t,0,18);
        if(t is >=18 and <339)
            FieldMark(Emblem.Dial,p,117*(.23f+.77f*Part(t,18,11)),4,t);
        NightActor(0,MobKind.Clea,p,t switch{<22=>0, <71=>1, <132=>2, <160=>0, <246=>3, <325=>4,_=>1},
            size:1.15f);
        if(t is >=17 and <108)Callout="强大经怪 · "+(t<70?"突枪":"双震");
        if(t==23)AimAt(0,3010,At(.32f,.68f));
        if(t is >=23 and <=69)
        {
            Vector2 pt=pins[0];
            float d=pt.X>p.X?1:-1;
            var from=p-At(.126f*d,.06f);
            var to=pt+Dir(pt-from)*(.39f*width);
            var x=LerpBeat(from,to,t,39,22);
            FieldMark(Emblem.Aura,x,83,4,t);
            NightActor(5,MobKind.Nevron,x,t<39?0:1,d<0,size:.7f+Part(t,23,11)*.54f,hit:t is >=40 and <61?24:0,target:false);
            Trace(Stroke.Spear,1200,from,to,14,t-25,14,1,4,recipients[0]);
            if(t is >=39 and <61)
            {
                FieldMark(Emblem.Ribbon,from,11,4,t,to:x);
                StrokeTrail(x,to-from,t,4,Needle,3,12);
                if((t-39)%5==0)
                {
                    Impact(x,0xfaa544,87);
                    Crest(x,AngleOf(to-from)-d*Down,1.81f,10,15,Scale,8,d*.016f,29);
                }
            }
        }
        if(t==56)AimAt(1,3011,At(.38f,.62f));
        if(t is >=56 and <135)
        {
            var ground=Framed(pins[1],.22f,.54f,.78f);
            var x=t switch
            {
                <72=>LerpBeat(p,ground-At(0,.45f),t,56,16)-At(0,.17f*Sin(PI*Part(t,56,16))),
                <84=>LerpBeat(ground-At(0,.45f),ground,t,74,10),
                <114=>ground-At(0,.31f*Sin(PI*Part(t,92,22))),
                _=>LerpBeat(ground,p,t,124,11)
            };
            var grow=.69f+.69f*Part(t,58,16)-.64f*Part(t,124,11);
            bool stomp=t is >=78 and <89 or >=108 and <120;
            NightActor(6,MobKind.Nevron,x,stomp?3:2,false,size:grow,hit:stomp?27:0,target:false);
            FieldMark(Emblem.Aura,x,109,8,t);
            for(int j=0;j<2;j++)
            {
                int age=t-84-30*j;
                if(age is < -14 or >24)continue;
                if(age<0)FieldMark(Emblem.Drop,ground,106-age*6,8,t);
                if(age==0)
                {
                    Impact(ground,0xffad3c,177);
                    BrokenCrown(ground,6,11,j*.43f,18,Square,8,j==0?.017f:-.017f,41,.32f);
                    for(int k=-12;k<=12;k++)
                        if(k%5!=0)Fire(ground,-Down+k*.102f,19+(k%5),Medium,4,gravity:.93f,lifetime:44);
                }
                if(age>=0)
                {
                    float r=height*(.13f+.04f*age);
                    BrokenLoop(Stroke.Brush,1210+j*60,ground,new(r,r*.51f),5,10,4,j*.62f,9,age,4,21,8);
                }
            }
        }
        // Fan out around the conductor, leaving space for the middle caster.
        for(int i=0;i<3;i++)
        {
            int a=t-(162+26*i);
            if(a is < -18 or >31)continue;
            if(a==-18)AimAt(3+i,3040+i,At(.17f+i*.31f,.69f));
            var spot=pins[3+i];
            var spawn=At(.24f+.26f*i,i==1?.615f:.34f);
            var actor=LerpBeat(p,spawn,a,-18,12)-At(0,.02f*Sin(t*.26f));
            int hue=i==0?5:i==1?0:3;
            if(a<14)
            {
                NightActor(8+i,MobKind.Nevron,actor,a<0?4:5,i>0,size:.92f,hit:0,target:false);
                Callout="投掷法咒 · "+(i+1);
                FieldMark(Emblem.Aura,actor,62,hue,t);
                var drop=LerpBeat(actor,spot,a,0,13)-At(0,.16f*Sin(PI*Part(a,0,13)));
                FieldMark(Emblem.Orb,drop,a<0?Math.Max(5,26+a):26,hue,t);
                if(a<12)FieldMark(Emblem.Ring,spot,41,hue,t);
                if(a==0)
                {
                    var start=actor;
                    Fire(start,0,0,Large,hue,lifetime:13,target:recipients[3+i],keepForPath:true,
                        path:k=>Vector2.Lerp(start,spot,k/13f)-At(0,.16f*Sin(PI*k/13)));
                }
            }
            if(a==13)
            {
                Impact(spot,i==0?0xfffedd:i==1?0xe5203e:0xcc73ef,143);
                BrokenCrown(spot,8,7,i*.34f,16,Star,hue,.019f,41,.24f,3);
            }
            if(a==18)BrokenCrown(spot,8,7,i*.34f+.12f,12,Small,hue,-.019f,39,.34f);
        }
        // A line of painted silhouettes runs across the floor. Empty lanes
        // alternate with the direction of the second pass.
        for(int round=0;round<2;round++)
        {
            int phase=t-255-44*round;
            if(phase is < -13 or >45)continue;
            Callout="墨线 · 奔袭";
            for(int j=0;j<9;j++)
            {
                if(j%4==1+round || j==8 && TightField)continue;
                int k=phase-(j%3)*3;
                int side=round==0?1:-1;
                var from=At(round==0?-.05f:1.05f,.136f+j*.098f);
                var to=At(round==0?1.05f:-.05f,.136f+j*.098f+side*.032f);
                var x=LerpBeat(from,to,k,0,30);
                Trace(Stroke.Spear,1350+round*10+j,from,to,8,k+12,12,1,4);
                if(k is <0 or >=31)continue;
                NightActor(16+round*10+j,MobKind.Nevron,x,6+k/3%2,side<0,size:.72f,hit:18,target:false);
                FieldMark(Emblem.Ribbon,x,8,4,t,to:x-At(side*.112f,0));
                if(k%4==2)Fire(x,side>0?PI:0,9,Small,8,spin:side*.028f,lifetime:22);
            }
        }
        if(t==331)BrokenCrown(p,7,10,.38f,19,Scale,4,.019f,34);
    }

    // Each entry is one pillar, one colour and one sword stroke. Left-to-right
    // order in the long combo is WGY / WGRY / WGY / WGR / WR / W.
    static readonly int[][] swordGroups=[[5,6,4],[5,6,7,4],[5,6,4],[5,6,7],[5,7],[5]];
    static readonly int[] swordEntries=[35,94,166,224,282,332];

    Vector2 SwordStep(int group)
    {
        return group switch
        {
            0=>At(.34f,.32f),1=>At(.74f,.48f),2=>At(.42f,.72f),
            3=>At(.24f,.33f),4=>At(.71f,.26f),_=>At(.55f,.230f)
        };
    }
    void StarSword(int t)
    {
        int group=-1;
        while(group+1<swordEntries.Length && t>=swordEntries[group+1])group++;
        if(group<0)
        {
            var landing=SwordStep(0);
            var point=LerpBeat(At(-.14f,.04f),landing,t,2,19);
            NightActor(0,MobKind.Simon,point,t<20?1:0,size:1.23f);
            if(t is >=3 and <21)FieldMark(Emblem.Ribbon,point,17,5,t,to:point-At(.22f,.128f));
            if(t==21)
            {
                Impact(point,0xe1efff,186);
                BrokenCrown(point,6,10,.18f,15,Needle,5,-.019f,42);
            }
            return;
        }
        var order=swordGroups[group];
        var start=SwordStep(group);
        var next=SwordStep(Math.Min(group+1,5));
        int age=t-swordEntries[group];
        bool last=group==5;
        int setup=last?23:14,interval=12;
        int tail=setup+(order.Length-1)*interval+6;
        int phase=last?0:swordEntries[group+1]-swordEntries[group];
        var p=last?LerpBeat(start,At(.55f,.69f),age,setup,6):LerpBeat(start,next,age,tail,phase-tail);
        int pose=last?6:group%2==0?0:1;
        bool left=group is 1 or 4;
        int pending=0;
        for(int j=0;j<order.Length;j++)
        {
            int k=age-setup-j*interval;
            int ink=order[j];
            if(k<0)
            {
                pending++;
                float gap=Min(92*scale,width*.088f);
                // Keep the middle count readable even with the raised sword.
                float x=start.X+(j-(order.Length-1)*.5f+(order.Length%2==1?.46f:0))*gap;
                float y=Max(height*.42f,start.Y+height*.12f);
                var foot=new Vector2(x,y);
                var zenith=new Vector2(x,0);
                FieldMark(Emblem.Crystal,foot,12,ink,age,k,zenith);
            }
            if(k is < -10 or >9)continue;
            int slot=group*4+j;
            if(k==-10)
            {
                var q=AimAt(slot,3140+slot,At(.50f,.59f));
                // The point is fixed at the glint. No tracking after that.
                var u=Dir(q-start);
                if(group==1)u=Dir(new Vector2(-1,(j-1.5f)*.23f));
                if(group==2)u=Dir(new Vector2((j-1)*.62f,-1));
                if(group==4)u=Dir(new Vector2(-.34f-j*.55f,1));
                if(last)u=Vector2.UnitY;
                pins[slot]=start+u*(last?height*.84f:Min(width*.64f,height*.88f));
                if(group is 1 or 2 or 4 or 5)recipients[slot]=-1;
            }
            var edge=pins[slot];
            var blade=edge-start;
            float angle=AngleOf(blade);
            var sign=(j+group)%2==0?1:-1;
            if(k>=-6)
            {
                left=blade.X<0;
                // Match the cel to the actual locked cut, including aimed
                // diagonals and the two descending blows before the finale.
                float slope=blade.Y/Max(1,Abs(blade.X));
                pose=k<0?(group>=4?6:1):k>=5?(last && k<=7?4:0):
                    slope switch{< -1.5f=>3,< -.35f=>5,< .35f=>2,< 1.65f=>4,_=>7};
            }
            Trace(Stroke.Flash,1400+slot,start,edge,last?32:group==4?19:14,k+10,10,last?12:7,ink,recipients[slot]);
            if(k<0)
            {
                FieldMark(Emblem.Spark,start+Dir(blade)*70*scale,17+(k+10)*4,ink,t);
                continue;
            }
            if(k==0)
            {
                Impact(start,Palette[ink],last?169:92);
                for(int m=1;m<=11;m++)
                {
                    if((m+j)%4==0)continue;
                    var o=start+blade*(m/12f);
                    if(o.X<0 || o.X>=width || o.Y<0 || o.Y>=height)continue;
                    for(int side=-1;side<=1;side+=2)
                        Fire(o,angle+side*Down,12+m%3*2,Needle,ink,spin:.012f*sign,bloom:2,lifetime:32);
                }
            }
            if(k<=6)
            {
                float turn=angle+sign*.076f*(k-5);
                var end=start+Polar(turn,blade.Length()*.94f);
                FieldMark(Emblem.Cleave,start,161+k*12,ink,t,turn-1.12f);
                FieldMark(Emblem.Ribbon,start,13-k*1.5f,ink,t,to:end);
            }
            if(k==3)
            {
                Crest(start,angle,1.24f,last?23:11,19,Knife,ink,.013f*sign,31,1);
                // The released colour peels away from the middle of the
                // edge. Vary the fan with the stroke, keeping one cut per cue.
                float turn=group switch{1=>.026f,2=>-.012f,3=>.017f,_=>.01f};
                var hinge=Framed(start+blade*.50f,.045f,.08f,.94f);
                int count=TightField?7:12;
                for(int side=-1;side<=1;side+=2)
                for(int m=1;m<=count;m++)
                {
                    if(m%6==0)continue;
                    float phi=(m-.5f)*PI/count;
                    Fire(hinge,angle+side*phi,15+m%3*2,m%3==0?Knife:Scale,ink,
                        spin:turn*side*sign,bloom:2,lifetime:41);
                }
            }
            if(last && k==6)
            {
                Impact(p,0xffffff,230);
                BrokenCrown(p,8,14,.147f,20,Scale,5,.011f,38,.32f);
                BrokenCrown(p,8,9,.147f,13,Needle,4,-.016f,36,.38f);
            }
        }
        if(pending>0)Callout=$"长连击 · 第 {group+1} 式 · 余 {pending} 斩";
        else if(last && age<setup+14)Callout="终式 · 落星";
        if(!last && age>=tail)
        {
            FieldMark(Emblem.Ribbon,start,10,5,t,to:p);
            pose=group>=4?6:1;
        }
        NightActor(0,MobKind.Simon,p,pose,left,size:1.26f,hit:last && age-setup is >=0 and <=6?25:0);
    }

    // Every brushstroke left by the close-range sequence is remembered.
    // The monolith pulls the ink upward, exposing the same cut in white at
    // the end. There is no new aim assist on the reprise.
    void Canvas(int t)
    {
        const float painterSize=1.25f;
        var home=At(.66f,.33f);
        var p=LerpBeat(At(.36f,-.19f),home,t,0,24);
        bool left=true;
        int pose=t<23?3:0;
        int[] hues=[5,4,5];
        for(int j=0;j<3;j++)
        {
            int k=t-(42+30*j);
            if(k< -16)continue;
            var from=j==0?home:pins[j-1];
            int flip=j%2==0?-1:1;
            if(k==-16)
            {
                var target=AimAt(j,3200+j,At(.5f+flip*.27f,.60f));
                if(Vector2.Distance(target,from)<height*.28f)
                    target=Framed(target-At(.31f*Sign(from.X-width*.5f),0));
                pins[j]=Framed(target+Dir(target-from)*height*.18f,.117f,.17f);
                var d=Dir(pins[j]-from);
                pins[4+j]=from-d*height*.17f;
                pins[8+j]=pins[j]+d*height*.16f;
            }
            var to=pins[j];
            var v=to-from;
            left=v.X<0;
            p=LerpBeat(from,to,k,0,7);
            if(k>=14)continue;
            pose=k<0?1:k<8?2+j%2:4;
            if(k<0)
            {
                // PaintPainter's raised brush points upwards, even when
                // the remembered stroke goes down towards a guest.
                float unit=NightUnit(MobKind.Paintress,new(pose,left,false,painterSize,0));
                var tip=p+new Vector2(left?-53:53,-28)*unit;
                FieldMark(Emblem.Spark,tip,32,hues[j],t);
            }
            Trace(Stroke.Brush,1600+j,pins[4+j],pins[8+j],15,k+13,13,10,hues[j],recipients[j]);
            if(k is >=0 and <8)
            {
                FieldMark(Emblem.Cleave,p,97+k*10,hues[j],t,AngleOf(v)-1.2f);
                if(k%2==0)StrokeTrail(p,v,t,4,BrushDrop,4,10);
            }
            if(k==7)
            {
                Impact(to,0xdccc9d,114);
                Crest(to,AngleOf(-v),2.76f,20,16,Scale,5,.021f*flip,39,2);
            }
        }
        var center=At(.5f,.39f);
        if(t>=119)
        {
            p=LerpBeat(p,center,t,119,22)-At(0,.21f*Sin(PI*Part(t,119,22)));
            pose=t<147?5:t<216?6:7;
            left=false;
            if(t is >=132 and <243)
            {
                FieldMark(Emblem.Pool,p,129,4,t);
                if(t==138)Callout="绘月";
            }
            for(int i=0;i<3;i++)
            {
                int k=t-153-24*i;
                int side=i%2==0?1:-1;
                if(k is < -12 or >31)continue;
                if(k==-12)AimAt(13+i,3220+i,At(.23f+i*.24f,.64f));
                if(k<=12)
                {
                    var drop=pins[13+i];
                    var start=new Vector2(drop.X+side*.115f*width,-height*.068f);
                    Trace(Stroke.Spear,1620+i,start,drop,12,k+12,12,9,4,recipients[13+i]);
                    FieldMark(Emblem.Drop,drop,41,4,t);
                    if(k<6)FieldMark(Emblem.Gem,LerpBeat(start,drop,k,0,5),11,4,t);
                    if(k==5)
                    {
                        Impact(drop,0xffe6ab,137);
                        BrokenCrown(drop,6,10,i*.44f,13,BrushDrop,4,side*.03f,45,.26f);
                    }
                }
            }
        }
        if(t is >=209 and <308)
        {
            float weight=Min(Part(t,209,18),1-Part(t,290,18));
            FieldMark(Emblem.Root,center,weight*height/scale,5,t,weight);
            if(t is >=221 and <=263)Callout="巨石碑 · 开卷";
            for(int j=0;j<11;j++)
            {
                // Dark and light spines separate in pairs like opening pages.
                if(j==2 || j==8 || TightField && j==5)continue;
                int k=t-241-Math.Abs(5-j)*5;
                if(k is < -15 or >18)continue;
                var foot=At(.05f+.09f*j,.91f);
                var top=At(.5f+.127f*(j-5),-.1f);
                var head=LerpBeat(foot,top,k,0,6);
                Trace(Stroke.Brush,1630+j,foot,k<0?top:head,18,k+15,15,12,j%2==0?4:5);
                if(k==5)
                    for(int i=1;i<=8;i++)
                    {
                        var o=Vector2.Lerp(foot,top,i/9f);
                        Fire(o,PI*(j<5?0:1),14+i%3*3,BrushDrop,i%2==0?5:4,(j<5?1:-1)*.024f,bloom:2,lifetime:32);
                    }
            }
        }
        if(t>=268)
        {
            if(t<316)Callout="复笔 · "+Math.Min(3,1+(t-268)/15);
            for(int i=0;i<3;i++)
            {
                int j=2-i,k=t-284-14*i;
                if(k is < -16 or >19)continue;
                var from=pins[8+j];var to=pins[4+j];
                Trace(Stroke.Brush,1650+j,from,to,17,k+16,16,10,5);
                if(k<0)FieldMark(Emblem.Brand,from,11,4,t,to:to);
                if(k is >=0 and <=8)
                {
                    pose=4+i%2;
                    StrokeTrail(Vector2.Lerp(from,to,k/8f),to-from,t,5,BrushDrop,4,14);
                }
                if(k==6)
                {
                    Impact(to,0xffefc1,142);
                    // Ink flies off the brush edge in both directions.
                    BrokenCrown(Vector2.Lerp(from,to,.49f),5,8,AngleOf(to-from),14,BrushDrop,4,.026f,34,.34f);
                }
            }
            if(t==317)BrokenCrown(p,7,13,.43f,18,Needle,5,.014f,34,.28f);
        }
        NightActor(0,MobKind.Paintress,p,pose,left,size:painterSize,hit:pose is 2 or 3 && t>26?18:0);
    }
}
