using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // A needle casts a tell from one side, then the POINT, not a full
    // width laser, crosses the playfield. The dark needles stay embedded.
    void ShuttlePass(int id,Vector2 from,Vector2 to,int age,int speed,bool upright)
    {
        const int delay=10;
        if(age<0 || age>delay+speed+11)return;
        var dir=Dir(to-from);
        var h=dir*86*scale;
        var tip=LerpBeat(from,to,age,delay,speed);
        var start=tip-h;
        float length=(to-from).Length();
        if(age<delay)
        {
            start=from;
            tip=to;
        }
        Trace(Stroke.Silk,2000+id,start,tip,8,age,delay,speed+1,4);
        bool moving=age>=delay && age<=delay+speed;
        var actor=age<delay?from+dir*23*scale:tip-h*.49f;
        NightActor(id,MobKind.Shuttle,actor,(upright?0:2)+(moving?1:0),dir.X<0,
            size:1.02f,target:false);
        if(moving)
        {
            FieldMark(Emblem.Ribbon,tip,5,5,age,to:tip-dir*Min(length*.25f,162*scale));
            if(age%4==0)StrokeTrail(actor,dir,age,5,LoomPin,1,8);
        }
        if(age==delay+speed)
        {
            Impact(to,0xffe6b3,59);
            for(int j=-2;j<=2;j++)
                Fire(to,AngleOf(-dir)+j*.31f,14+2*Abs(j),LoomPin,4,bloom:2,lifetime:26);
        }
    }

    void LastLoom(int t)
    {
        var a=At(.38f,.345f);var b=At(.76f,.42f);var c=At(.22f,.6f);
        var p=t switch
        {
            <29=>LerpBeat(At(.38f,-.22f),a,t,0,24),
            <85=>LerpBeat(a,b,t,55,23),
            <135=>LerpBeat(b,c,t,116,9),
            <180=>LerpBeat(c,At(.5f,.265f),t,138,25)-At(0,.128f*Sin(PI*Part(t,138,25))),
            <227=>LerpBeat(At(.5f,.265f),At(.84f,.345f),t,192,29),
            <267=>LerpBeat(At(.84f,.345f),At(.20f,.67f),t,247,10),
            _=>LerpBeat(At(.20f,.67f),At(.51f,.40f),t,268,29)-At(0,.20f*Sin(PI*Part(t,268,29)))
        };
        bool rushing=t is >=116 and <126 or >=247 and <258;
        int pose=t switch
        {
            <22=>0, >=105 and <116 or >=235 and <247=>4,
            >=116 and <126 or >=247 and <258=>5,>=126 and <134 or >=258 and <267=>6,
            >=73 and <95 or >=276 and <310=>3,_=>1+(t/7)%2
        };
        FieldMark(Emblem.Veil,p,pose==5?300:376,5,t,pose);
        NightActor(0,MobKind.Silk,p,pose,t is >=62 and <=132 or >=185 and <=269,size:1.34f,hit:rushing?26:0);
        // Two combs of three above the shoulders before each needle throw.
        for(int set=0;set<3;set++)
        {
            int age=t-(set==0?26:set==1?155:215);
            if(age is < -18 or >78)continue;
            if(age<0)
            {
                for(int side=-1;side<=1;side+=2)
                    for(int j=0;j<3;j++)
                    {
                        var x=p+new Vector2(side*(84+29*j),-62+4*j)*scale;
                        NightActor(80+(side+1)*2+j,MobKind.Shuttle,x,0,size:.82f,target:false);
                    }
            }
            int n=set==0?9:11;
            for(int j=0;j<n;j++)
            {
                if((j+2*set)%5==2 || TightField && j%4==0)continue;
                float x=(j+.52f)/n;
                ShuttlePass(1+j+set*24,At(x,.02f),At(x,.978f),age-(j%3)*3,16,true);
            }
            for(int j=0;j<7;j++)
            {
                if((j+set)%4==2)continue;
                int side=(j+set)%2==0?1:-1;
                float y=.16f+j*.123f;
                ShuttlePass(15+j+set*24,At(side>0?.018f:.982f,y),At(side>0?.982f:.018f,y),
                    age-17-3*(j%2),23,false);
            }
        }

        for(int k=0;k<2;k++)
        {
            // She tilts her crown, flies across, then the floor answers.
            int j=t-(k==0?116:247);
            var from=k==0?b:At(.84f,.345f);
            var to=k==0?c:At(.20f,.67f);
            Trace(Stroke.Silk,2120+k,from,to,18,j+13,13,1,5);
            if(j is >=0 and <=9)
            {
                FieldMark(Emblem.Ribbon,from,18,5,t,to:p);
                if(j%2==0)StrokeTrail(p,to-from,t,4,LoomPin,4,15);
            }
            if(j==10)
            {
                Impact(to,0xffeee4,160);
                BrokenCrown(to,5,11,.75f,17,LoomPin,5,-.013f,37);
            }
            if(k==0 || j<0 || j>45)continue;
            for(int i=0;i<23;i++)
            {
                if(i%7 is 3 or 4)continue;
                float x=.029f+.043f*i;
                var root=At(x,1.01f);
                int h=j-i/3;
                var tip=At(x,.99f-(.25f+.11f*Sin(i*.34f))*(h<12?1:Part(h,12,3)));
                Trace(Stroke.Spear,2130+i,root,tip,11,h,12,15,2);
            }
        }
        // Two star-shaped weaves. Both layers flash together. No hitboxes
        // remain during the loose silk that falls after the net tears.
        for(int l=0;l<2;l++)
        {
            int age=t-(l==0?69:275);
            if(age is <0 or >37)continue;
            Callout=age<17?"织丝 · 张网":age<27?"绷紧":"断丝";
            var center=At(.47f+l*.045f,.49f);
            var span=At(.58f,.655f);
            int n=TightField?9:11;
            for(int j=0;j<n;j++)
            {
                float d=Tau*j/n+.42f*l;
                var u=center+span*Polar(d,1);
                var v=center+span*Polar(d+Tau*(n/2-1)/n,1);
                Trace(Stroke.Silk,2160+j,u,v,9,age,17,10,5);
                if(age is 17 or 26)
                {
                    var cut=Vector2.Lerp(u,v,.49f);
                    FieldMark(Emblem.Spark,cut,22,4,t);
                    if(age==26)
                        for(int i=1;i<8;i++)
                            Fire(Vector2.Lerp(u,v,i/8f),d+Down,9+i%3,LoomPin,5,spin:-.018f,gravity:.39f,bloom:3,lifetime:30);
                }
            }
        }
    }

    // Unlike silk strands, the hovering lights show where the next waterfalls
    // will be. Each droplet is then drawn *along* the active stream.
    void BlueTide(int t)
    {
        var left=At(.22f,.36f);var right=At(.79f,.39f);var c=At(.53f,.42f);
        var p=t switch
        {
            <22=>LerpBeat(At(.22f,1.16f),left,t,2,18),
            <111=>LerpBeat(left,right,t,54,12)-At(0,.16f*Sin(PI*Part(t,54,12))),
            <165=>LerpBeat(right,c,t,111,21),
            <234=>LerpBeat(c,left,t,165,10),
            _=>LerpBeat(left,right,t,234,13)-At(0,.13f*Sin(PI*Part(t,234,13)))
        };
        bool blink=t is >=54 and <66 or >=165 and <175 or >=234 and <247;
        int pose=blink?4:t switch
        {
            <19=>0,>=68 and <85 or >=189 and <202 or >=271 and <290=>3,
            >=115 and <143 or >=244 and <268=>5,_=>1+t/3%2
        };
        NightActor(0,MobKind.Dia,p,pose,p.X>width*.5f,size:blink?.86f:1.18f);
        if(t<30)
        {
            var bottom=At(.22f,.95f);
            FieldMark(Emblem.Drop,bottom,94,2,t);
            if(t<19)FieldMark(Emblem.Wave,p,58,2,t,to:bottom);
            if(t==18)
            {
                Impact(bottom,0x9ffffe,164);
                Crest(bottom,-Down,2.75f,28,17,DewSpike,2,.004f,39,2);
            }
        }
        if(blink)
        {
            FieldMark(Emblem.Aura,p,67,2,t);
            if(t%2==0)
                for(int j=0;j<3;j++)
                    Fire(p,Down+j*2.09f,6+j,Bubble,2,.035f,bloom:4,lifetime:22);
        }
        // Two quick aimed fans at each stop. The second one comes from the
        // new position, not from a light that was left floating in the air.
        foreach(int start in new[]{30,72,146,178,221,269})
        {
            int k=t-start;
            if(k is <0 or >15)continue;
            if(k==0)AimAt(0,3400+start,At(.51f,.67f));
            var dest=pins[0];
            float v=AngleOf(dest-p);
            if(k<7)FieldMark(Emblem.Spark,p+Polar(v,60*scale),41,2,k);
            if(k is 6 or 10 or 14)
            {
                for(int j=-4;j<=4;j++)
                    Fire(p,v+j*.106f+(k==10?.05f:0),27+Abs(j)*1.4f,DewSpike,j==0?5:2,
                        spin:.004f*j,target:j==0?recipients[0]:-1,bloom:1,lifetime:35);
            }
        }
        for(int row=0;row<3;row++)
        {
            int k=t-(row==0?71:row==1?181:255);
            if(k is <0 or >=50)continue;
            int count=5+row;
            for(int j=0;j<count;j++)
            {
                float x=(j+.49f+.14f*(row%2))/count;
                var source=At(x,.083f);
                var bottom=At(x+.03f*Sin(j*3.74f+row),.985f);
                int age=k-2*(j%2);
                if(age<0 || age>=31)continue;
                FieldMark(Emblem.Ripples,source,24,2,age);
                Trace(Stroke.Tide,2260+j,source,bottom,12,age,14,15,2);
                if(age is >=14 and <29)
                {
                    FieldMark(Emblem.Wave,source,11,2,age,to:bottom);
                    if(age==17)
                    {
                        Impact(bottom,0x76fbff,82);
                        Crest(bottom,-Down,1.78f,5,14,DewSpike,2,j%2==0?.007f:-.007f,37,1);
                    }
                }
            }
        }
        for(int i=0;i<2;i++)
        {
            // Three circles far apart at first. Their CENTRES draw together,
            // which is why staying at the original overlap is unsafe.
            int phase=t-(i==0?95:222);
            if(phase is <0 or >59)continue;
            if(phase==0) pins[5+i]=Framed(AimAt(5+i,3520+i,At(.55f,.6f)),.26f,.34f,.67f);
            var spot=pins[5+i];
            if(phase<37)
            {
                Callout="三潮 · 合鸣";
                float r=height*(.145f+.026f*Part(phase,0,24));
                for(int j=0;j<3;j++)
                {
                    float angle=-Down+j*Tau/3+i*.52f;
                    var o=spot+Polar(angle,height*.325f*(1-Part(phase,7,27)));
                    if(phase<13 || phase>=34)FieldMark(Emblem.Ring,o,r/scale,2,phase);
                    if(phase<34)BrokenLoop(Stroke.Tide,2300+j*50,o,new(r,r),4,12,3,angle,7,
                        phase,13,21,2);
                }
                FieldMark(Emblem.Aura,spot,32+phase,2,t);
            }
            if(phase==35)
            {
                Impact(spot,0x66fbff,216);
                BrokenCrown(spot,7,12,.16f,21,DewSpike,5,-.015f,35,.31f);
            }
            if(phase==39)BrokenCrown(spot,7,10,.31f,16,DewSpike,2,.01f,32,.4f);
        }
        if(t is >=272 and <307)
        {
            if(t==272)pins[9]=Framed(AimAt(9,3540,At(.48f,.57f)),.20f,.45f,.72f);
            var spot=pins[9];
            for(int j=-6;j<=6;j++)
            {
                if(j is -3 or 2)continue;
                var src=spot+Polar(-Down+.148f*j,height*.61f);
                int k=t-272-(j+6)%3;
                var landing=spot+At(.026f*j,0);
                Trace(Stroke.Tide,2470+j,src,landing,7,k,14,8,2);
                if(k==18)
                {
                    Impact(landing,0x69f5fa,81);
                    Crest(landing,Down,.94f,4,16,DewSpike,2,j*.004f,22);
                }
            }
            if(t==298)BrokenCrown(spot,8,8,.29f,18,DewSpike,6,.021f,26,.4f);
        }
    }

    // Carmelita's opening duet hands the rhythm to her. Her rushing skirt
    // plants lances in order. The reprise moves the gap and brings a pair
    // of the masked dancers back on the opposite diagonal.
    void AntOpera(int t)
    {
        var perch=At(.79f,.59f);
        var left=At(.14f,.71f);var right=At(.86f,.71f);
        var p=t switch
        {
            <37=>LerpBeat(At(1.18f,.032f),perch,t,0,29)-At(0,.13f*Sin(PI*Part(t,0,29))),
            <95=>LerpBeat(perch,left,t,55,21)-At(0,.235f*Sin(PI*Part(t,55,21))),
            <145=>LerpBeat(left,right,t,113,24),
            <198=>LerpBeat(right,At(.44f,.65f),t,164,27)-At(0,.53f*Sin(PI*Part(t,164,27))),
            <258=>LerpBeat(At(.44f,.65f),left,t,214,16)-At(0,.123f*Sin(PI*Part(t,214,16))),
            <291=>LerpBeat(left,right,t,262,20),
            _=>LerpBeat(right,At(.5f,.63f),t,290,17)-At(0,.46f*Sin(PI*Part(t,290,17)))
        };
        bool globed=t is >=164 and <188 or >=290 and <305;
        bool run=t is >=113 and <=137 or >=262 and <=282;
        bool spin=t is >=53 and <=81 or >=212 and <=233;
        // Keep the paired blades raised through all five throws, including
        // the opening note and the first chord after the rolling dive.
        ReadOnlySpan<int> chords=[32,79,136,191,228];
        bool throwing=false;
        foreach(int start in chords)throwing|=t-start is >=0 and <27;
        int pose=globed?5+t/2%3:run?3+t/3%2:spin?8+t/2%2:throwing?2:t/6%2;
        bool facesLeft=t<87 || t is >=141 and <235 or >=289;
        float size=t<37?.83f+.4f*Part(t,25,12):1.23f;
        NightActor(0,MobKind.Carmelita,p,pose,facesLeft,size:size,hit:globed || spin || run?24:0);
        if(spin || run || globed)FieldMark(Emblem.Cleave,p,globed?71:104,5,t,-1.4f+t*.61f);
        // One dancer leaps, the other skims the ground. They trade parts
        // before leaving, and again during the closing stanza.
        for(int scene=0;scene<2;scene++)
        for(int j=0;j<4;j++)
        {
            int a=t-(scene==0?2:206)-j*11;
            if(a is <0 or >36)continue;
            int side=(j+scene)%2==0?1:-1;
            bool high=j is 0 or 3;
            var from=At(side>0?-.04f:1.04f,high?.15f:.68f);
            var to=At(side>0?1.04f:-.04f,high?.81f:.48f);
            var q=LerpBeat(from,to,a,11,22);
            Trace(Stroke.Spear,2570+j,from,to,11,a,11,1,4);
            NightActor(7+j,MobKind.Chorus,q,high?0:1,side<0,size:.93f,hit:a>=11?17:0,target:false);
            if(a>=11)
            {
                FieldMark(Emblem.Ribbon,q,9,4,t,to:q-Dir(to-from)*96*scale);
                if(a%3==1)Fire(q,high?-Down:Down,13,Petal,7,side*.016f,lifetime:28);
                if(a==21)
                    Crest(q,AngleOf(to-from),1.31f,7,18,Knife,4,-side*.012f,22,1);
            }
        }
        // Rolling high notes rebound once. A side-step beats the middle
        // note while the rest of the chord curves away.
        foreach(int start in chords)
        {
            int k=t-start;
            if(k is <0 or >27)continue;
            if(k==0)AimAt(1,3680+start,At(.45f,.49f));
            var aim=pins[1];
            float unit=NightUnit(MobKind.Carmelita,new(pose,facesLeft,false,size,0));
            var hand=p+new Vector2(facesLeft?-18:18,-20)*unit;
            if(k<9)FieldMark(Emblem.Ripples,hand,21,4,t);
            if(k is 9 or 16 or 23)
            {
                int reverse=k==16?-1:1;
                float angle=AngleOf(aim-hand);
                for(int j=-3;j<=3;j++)
                {
                    float turn=j*reverse*.006f;
                    Fire(hand,angle+j*.206f,20+Abs(j),Cantabile,j==0?5:4,spin:turn,
                        reflect:1,size:j==0?2:0,target:j==0?recipients[1]:-1,bloom:1,lifetime:56);
                }
            }
        }
        for(int j=0;j<2;j++)
        {
            int age=t-(j==0?55:214);
            if(age is < -10 or >23)continue;
            var from=j==0?perch:At(.44f,.65f);
            for(int i=0;i<9;i++)
            {
                int k=age-i*(j==0?2:1);
                var pos=Vector2.Lerp(from,left,i/8f)-At(0,(j==0?.235f:.123f)*Sin(PI*i/8));
                if(k is >=0 and <=7)FieldMark(Emblem.Cleave,pos,88,7,t,-2+age*.3f);
                if(k==0)
                    for(int sign=-1;sign<=1;sign+=2)
                        Fire(pos,sign*Down+.057f*sign*i,13,Petal,7,sign*.026f,lifetime:37);
            }
        }
        for(int act=0;act<2;act++)
        {
            int start=act==0?113:262;
            int age=t-start;
            if(age is < -14 or >51)continue;
            Callout="舞步 · "+(act==0?"列枪":"返场");
            Trace(Stroke.Spear,2590+act,left,right,14,age+13,13,1,7);
            int n=TightField?23:35;
            for(int j=0;j<n;j++)
            {
                // An advancing comb never closes the entire bottom edge.
                if((j+act*4)%11 is 4 or 5)continue;
                float x=.095f+.82f*j/(n-1);
                int k=age-(int)Round((act==0?23:19)*j/(float)(n-1));
                if(k is < -3 or >28)continue;
                float rise=k<6?1:Part(k,6,4)*(1-Part(k,18,6));
                float heightHere=.35f+.087f*act+.06f*Sin(j*.43f+act);
                var root=At(x,1);
                var tip=At(x-.036f*rise,1-rise*heightHere);
                Trace(Stroke.Spear,2600+j,root,tip,8,k+3,9,18,5);
                if(k is >=9 and <=22)FieldMark(Emblem.Brand,tip,7,0,t,to:root);
                if(k==10 && j%3==1)
                    for(int f=-2;f<=2;f++)
                        Fire(tip,-Down-.24f+f*.17f,11+f%2,Knife,f==0?5:7,spin:.01f,lifetime:34);
            }
        }
        for(int j=0;j<2;j++)
        {
            int k=t-(j==0?191:307);
            if(k is < -15 or >31)continue;
            var land=j==0?At(.44f,.65f):At(.5f,.63f);
            if(k<0)FieldMark(Emblem.Drop,land,74-k*3,7,t);
            if(k==0)
            {
                Impact(land,0xff5164,205);
                BrokenCrown(land,6,10,.12f,19,Petal,7,-.03f,33);
                Callout="落幕";
            }
            if(k==5)BrokenCrown(land,6,6,.17f,14,Cantabile,4,.019f,29,.4f);
            if(k>=0)
            {
                float r=height*(.059f+.031f*k);
                BrokenLoop(Stroke.Song,2700,land,new(r,r*.7f),5,12,5,j*.29f,9,k,4,25,7);
            }
        }
    }
}
