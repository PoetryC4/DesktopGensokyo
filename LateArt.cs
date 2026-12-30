using System.Drawing.Drawing2D;

internal static class LateArt
{
    // 声场与飞头均是发射源。外圈、发饰不额外参与碰撞。
    internal static void Stage(Graphics g, PlayField field)
    {
        int beat=field.Tick-PlayField.Release;
        if(beat<0 || field.Tick>=field.ClearTick) return;
        switch(field.Card.Figure)
        {
            case Figure.ChargedYahoo:
            {
                int age=beat%PlayField.EchoPeriod;
                if(age>=PlayField.EchoBurst || beat>=field.AttackTicks) break;
                var (center,r)=field.EchoDisk(beat/PlayField.EchoPeriod,age+1);
                int x=(int)center.X, y=(int)center.Y, radius=(int)r;
                using var tint=new SolidBrush(Color.FromArgb(27,75,226,255));
                using var rim=new Pen(Color.FromArgb(187,115,244,255),2);
                using var wave=new Pen(Color.FromArgb(121,166,251,255));
                g.FillEllipse(tint,x-radius,y-radius,2*radius,2*radius);
                g.DrawEllipse(rim,x-radius,y-radius,2*radius,2*radius);
                for(int i=0;i<2;i++)
                {
                    int inner=radius-4-i*4;
                    g.DrawArc(wave,x-inner,y-inner,2*inner,2*inner,beat*7+180*i,112);
                }
                break;
            }
            case Figure.NinthHead:
            {
                // 借用赤蛮奇待机帧的发饰、面孔与围巾，避开肩膀下方的衣裙。
                if(beat>=field.AttackTicks) break;
                var head=Sprites.Frame(74,Pose.Stand,0,false);
                int size=(int)Math.Clamp(32*field.PixelScale,24,48);
                var state=g.Save();
                g.InterpolationMode=InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode=PixelOffsetMode.Half;
                for(int i=0;i<9;i++)
                {
                    var p=field.NinthHeadAt(i,beat);
                    var box=new Rectangle((int)p.X-size/2,(int)p.Y-size/2,size,size);
                    g.DrawImage(head,box,10,0,50,48,GraphicsUnit.Pixel);
                }
                g.Restore(state);
                break;
            }
            case Figure.TanukiChanges:
            {
                if(beat<17 || beat>=field.AttackTicks) break;
                int size=(int)Math.Clamp(46*field.PixelScale,32,66);
                var state=g.Save();
                g.InterpolationMode=InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode=PixelOffsetMode.Half;
                for(int side=-1;side<=1;side+=2)
                {
                    var clone=Sprites.Frame(71,Pose.Stand,0,side<0);
                    for(int group=0;group<=Math.Min(2,(beat-17)/220);group++)
                    for(int row=group==0?0:-1;row<=1;row+=2)
                    {
                        var p=field.TanukiAt(group,side,row);
                        g.DrawImage(clone,new Rectangle((int)p.X-size/2,(int)p.Y-size*11/18,size,size*11/9));
                    }
                }
                g.Restore(state);
                break;
            }
        }
    }
}
