static class Encore
{
    public static readonly string[] Titles = [
        "阴阳玉巡游","星屑快递","糖纸捉迷藏","雏菊小信使","冰剑失控","落叶推手","一本都不能少","新月书签","方糖停在半空","红线织心","棱镜全开",
        "雪绒玻璃球","线团偷袭","人偶走钢丝","花种醒了","月下休止符","号角气泡","琴键跳房子","一刀两瓣","追着樱饼的蝶","算筹归位","隙间传茶",
        "雾里分杯","萤火起航","深夜开灯","红笔圈满分","幸运投币","月兔回声","星砂入药","竹节藏月","火鸟归巢",
        "小小舞伴","伞下春雨","快门连拍","一竿钓月","判笔朱印",
        "掌心暖秋","掰开第一颗","折纸寄愿","扳手磁悬","枫盾接飞盘","流星御币","云端干杯","帽檐开花",
        "指尖雷鼓","桃核发芽","小桶套大桶","露珠项链","酸柠檬","拇指碎石",
        "心锁开了","猫爪盖章","烤焦的蛋","会走的玫瑰",
        "鼠尾风向标","伞下晴天","云山猜拳","纸船归港","宝塔夜灯","掌中莲","问号孵化",
        ..FinaleTitles.Encore
    ];
}

static partial class StageArt
{
    sealed partial class Ink
    {
        static int EntryHue(int id) => id switch { 3=>Mint, 5=>Gold, 6=>Red, 7=>Lilac, _=>Rose };
        void Daisy(int x,int y,int r)
        {
            for(int a=0;a<360;a+=60)
            {
                int u=R(Cos(a)*r), v=R(Sin(a)*r);
                Disk(x+u,y+v,Math.Max(1,r/2),White);
                Dot(x+u,y+v+1,Ice);
            }
            Disk(x,y,Math.Max(1,r/2),Gold); Dot(x,y,White);
        }
        void LotusBud(int x,int y,int r)
        {
            for(int a=-60;a<=60;a+=30)
            {
                int dx=R(r*Sin(a)),dy=R(r*Cos(a));
                for(int j=0;j<=r;j++)
                {
                    int u=x+dx*j/r,v=y-dy*j/r;
                    int span=Math.Min(j,r-j)/2;
                    Line(u-span,v,u+span,v,a==0 ? Cream : Rose);
                    Dot(u-span,v,White);
                }
            }
            Arc(x,y-2,r,3,14,166,Mint);
        }
        void Spellbook(int x,int y,int color)
        {
            Stamp(x-6,y-5,".ddddddddddd","dwwwaaaaawwwd","dassaassssaad","ddddddddddddd","dgdddddddddgD",
                "dgdddddddddgD","dgdddddddddgD","dgdddddddddgD","dgggggggggggD",".ddddddddddd");
            for(int j=-1;j<=2;j++) Line(x-4,y+j,x+4,y+j,color);
            Star(x,y,2,Gold);
            Line(x+4,y-4,x+4,y-1,Red);
        }
        void Crescent(int x,int y,int size)
        {
            for(int v=-size;v<=size;v++) for(int u=-size;u<=size;u++)
                if(u*u+v*v<=size*size && (u-3)*(u-3)+(v+2)*(v+2)>size*size)
                    Dot(x+u,y+v,u<0 ? Gold : Cream);
        }



        void ScarletVisit(int id,bool enter)
        {
            int t=enter ? f : 9-f, c=EntryHue(id), spread=9+3*t;
            switch(id)
            {
                case 3:
                    for(int j=0;j<5;j++)
                    {
                        int a=j*72+12*t;
                        int x=R(spread*Cos(a)),y=R(spread*Sin(a));
                        if(t<7) Daisy(x,y,t<4?3:2); else Star(x,y,9-t,Mint);
                    }
                    break;
                case 5:
                    Arc(0,20,spread+4,4,t*20,t*20+270,Gold);
                    for(int j=-1;j<=1;j++) LotusBud(j*spread,20-Math.Abs(j)*(t+1),t<=6?3+t:10-t);
                    break;
                case 6:
                    for(int j=-1;j<=1;j+=2)
                    {
                        int x=j*(15+2*t),y=20-5*t;
                        PaperLeaf(x,y,j==1);
                        if(t<7) Spellbook(x-4*j,y+9,Red);
                        Star(x+4*j,y-7,2,Gold);
                    }
                    break;
                case 7:
                    Crescent(0,-10-2*t,7);
                    Arc(0,4,spread,spread/2,0,360,Lilac,10);
                    for(int a=0;a<360;a+=60) Star(R(spread*Cos(a+8*t)),4+R(spread*Sin(a+8*t)/2),2,Cream);
                    break;
                case 10:
                    for(int j=0;j<7;j++)
                    {
                        int a=360*j/7+t*12;
                        Gem(R(spread*Cos(a)),R(spread*Sin(a)),t<6?4:10-t,Spectrum[j]);
                    }
                    break;
            }
        }
    }
}
