using System.Numerics;

internal sealed partial class PlayField
{
    // One beat = 100 ms after the declaration. Repeated positions are holds.
    // Positions are fractions of the play area, measured from the top left.
    internal readonly record struct Stop(int Beat,float X,float Y);
    internal static Stop[] Route(Figure figure) => figure switch
    {
        Figure.FinalSpark => [new(0,.5f,.24f),new(107,.5f,.24f),new(122,.18f,.27f),new(176,.18f,.27f),new(191,.78f,.32f)],
        Figure.MasterSpark => [new(0,.5f,.25f),new(53,.5f,.25f),new(67,.34f,.30f),new(121,.34f,.30f),new(135,.55f,.21f)],
        Figure.Freeze => [new(0,.5f,.25f),new(17,.62f,.21f),new(29,.62f,.21f),new(40,.50f,.30f),new(54,.38f,.28f),new(66,.29f,.25f),
            new(86,.29f,.25f),new(115,.62f,.22f),new(128,.62f,.22f),new(150,.31f,.30f),new(169,.31f,.30f),new(182,.23f,.23f)],
        Figure.Rainbow => [new(0,.50f,.23f),new(13,.50f,.23f),new(26,.63f,.34f),new(41,.73f,.26f),new(56,.55f,.29f),
            new(71,.58f,.22f),new(91,.86f,.28f),new(96,.83f,.28f),new(111,.28f,.24f)],
        Figure.Selene => [new(0,.5f,.24f),new(13,.47f,.27f),new(35,.33f,.28f),new(44,.33f,.28f),new(59,.45f,.21f),
            new(77,.35f,.32f),new(92,.35f,.32f),new(113,.48f,.25f),new(125,.48f,.25f),new(140,.38f,.22f)],
        Figure.DollKnives => [new(0,.5f,.24f),new(26,.5f,.24f),new(40,.64f,.28f),new(70,.64f,.28f),new(82,.42f,.23f),
            new(114,.42f,.23f),new(127,.50f,.30f),new(158,.50f,.30f),new(170,.60f,.23f)],
        Figure.Scarlet => [new(0,.5f,.23f),new(10,.5f,.23f),new(22,.77f,.27f),new(32,.77f,.27f),new(50,.36f,.23f),
            new(62,.36f,.23f),new(75,.58f,.28f),new(84,.58f,.28f),new(101,.33f,.29f),new(114,.33f,.29f),
            new(127,.50f,.23f),new(136,.50f,.23f),new(151,.72f,.24f)],
        Figure.Copies => [new(0,.5f,.22f),new(45,.5f,.22f),new(58,.65f,.27f),new(96,.65f,.27f),new(109,.46f,.22f),
            new(127,.46f,.22f),new(141,.68f,.25f),new(187,.68f,.25f),new(202,.53f,.27f),new(236,.53f,.27f),new(249,.45f,.23f)],
        Figure.Fox => [new(0,.50f,.25f),new(61,.50f,.25f),new(76,.69f,.23f),new(99,.69f,.23f),new(113,.77f,.27f),
            new(130,.77f,.27f),new(141,.67f,.20f),new(156,.50f,.21f)],
        Figure.Phoenix => [new(0,.50f,.26f),new(84,.50f,.26f),new(112,.75f,.24f),new(128,.75f,.24f),new(140,.83f,.29f),
            new(159,.83f,.29f),new(193,.47f,.23f),new(220,.47f,.23f),new(242,.57f,.28f)],
        Figure.RisingGame => [new(0,.50f,.28f),new(11,.62f,.22f),new(52,.62f,.22f),new(73,.48f,.26f),new(90,.48f,.26f),
            new(104,.62f,.23f),new(126,.62f,.23f),new(140,.56f,.26f),new(149,.56f,.26f),new(163,.48f,.22f)],
        Figure.ScarletGensokyo => [new(0,.5f,.24f),new(89,.5f,.24f),new(106,.61f,.2f),new(123,.61f,.2f),new(135,.53f,.2f),new(147,.53f,.2f),new(155,.48f,.23f),new(170,.48f,.23f),new(181,.59f,.2f)],
        Figure.FragileWing => [new(0,.5f,.26f),new(12,.5f,.26f),new(22,.59f,.22f),new(41,.59f,.22f),new(55,.39f,.22f),new(72,.39f,.22f),new(84,.49f,.28f),new(130,.49f,.28f),new(142,.44f,.23f),new(161,.44f,.23f),new(174,.52f,.24f),new(197,.52f,.24f),new(209,.44f,.22f)],
        Figure.TableTurning => [new(0,.5f,.27f),new(19,.5f,.27f),new(30,.64f,.24f),new(46,.64f,.24f),new(55,.5f,.23f),new(157,.5f,.23f),new(164,.34f,.28f)],
        Figure.GuardianDance => [new(0,.85f,.23f),new(5,.85f,.23f),new(15,.14f,.5f),new(19,.14f,.5f),new(24,.15f,.21f),new(32,.85f,.49f),new(36,.85f,.49f),new(43,.15f,.21f),new(49,.15f,.21f),new(58,.14f,.48f),new(66,.5f,.34f),new(82,.5f,.34f),new(94,.5f,.25f),new(100,.5f,.25f),new(107,.84f,.49f),new(115,.18f,.3f),new(122,.84f,.23f),new(127,.84f,.23f),new(135,.17f,.48f),new(140,.17f,.48f),new(147,.66f,.33f),new(151,.66f,.33f),new(158,.14f,.28f),new(166,.5f,.34f),new(182,.5f,.34f),new(194,.5f,.25f)],
        Figure.WhiteDolls => [new(0,.5f,.22f),new(114,.5f,.22f),new(121,.34f,.29f),new(146,.34f,.29f),new(154,.47f,.23f)],
        Figure.Stygian => [new(0,.5f,.22f),new(94,.5f,.22f),new(105,.43f,.24f),new(120,.43f,.24f),new(132,.5f,.21f),new(145,.5f,.21f),new(154,.44f,.27f),new(171,.44f,.27f),new(184,.49f,.22f)],
        Figure.KarmicSlash => [new(0,.5f,.25f),new(5,.12f,.35f),new(56,.12f,.35f),new(60,.83f,.35f),new(124,.83f,.35f),new(130,.17f,.35f),new(194,.17f,.35f),new(200,.83f,.35f)],
        Figure.LifeAndDeath => [new(0,.5f,.27f),new(94,.5f,.27f),new(104,.34f,.23f),new(197,.34f,.23f),new(207,.45f,.26f),new(243,.45f,.26f),new(253,.33f,.22f)],
        Figure.FireflyNight => [new(0,.5f,.28f),new(31,.5f,.28f),new(42,.3f,.26f),new(81,.3f,.26f),new(92,.47f,.23f),new(131,.47f,.23f),new(142,.29f,.26f),new(181,.29f,.26f),new(192,.51f,.23f)],
        Figure.OwlCry => [new(0,.5f,.28f),new(24,.5f,.28f),new(33,.3f,.2f),new(88,.3f,.2f),new(98,.52f,.27f)],
        Figure.DoubleSpark => [new(0,.32f,.21f),new(59,.32f,.21f),new(73,.42f,.21f),new(139,.42f,.21f),new(153,.32f,.21f),new(219,.32f,.21f),new(233,.42f,.21f)],
        Figure.ReturningBridge => [new(0,.5f,.28f),new(60,.5f,.28f),new(70,.34f,.25f),new(89,.34f,.25f),new(99,.47f,.27f),new(120,.47f,.27f),new(130,.32f,.25f),new(150,.32f,.25f),new(160,.48f,.28f)],
        Figure.HarvestPromise => [new(0,.5f,.28f),new(21,.5f,.28f),new(29,.41f,.26f),new(51,.41f,.26f),new(59,.43f,.21f),new(81,.43f,.21f),new(89,.49f,.2f),new(109,.49f,.2f)],
        Figure.GreatBellFire => [new(0,.5f,.28f),new(30,.5f,.28f),new(46,.37f,.26f),new(79,.37f,.26f),new(99,.37f,.26f)],
        Figure.KappaFalls => [new(0,.5f,.27f),new(16,.5f,.27f),new(26,.46f,.25f),new(40,.46f,.25f),new(48,.58f,.22f),new(58,.58f,.22f),new(68,.81f,.21f),new(78,.81f,.21f),new(94,.58f,.23f),new(100,.58f,.23f),new(115,.46f,.24f),new(125,.46f,.24f),new(135,.55f,.26f)],
        Figure.PeerlessWind => [new(0,.5f,.25f),new(3,.23f,.26f),new(7,.88f,.27f),new(11,.88f,.24f),new(15,.12f,.2f),new(18,.12f,.2f),new(22,.88f,.22f),new(25,.88f,.21f),new(29,.12f,.2f),new(32,.12f,.26f),new(36,.88f,.35f),new(38,.88f,.23f),new(42,.12f,.2f),new(46,.12f,.2f),new(50,.88f,.32f),new(54,.88f,.3f),new(59,.12f,.2f),new(62,.12f,.2f),new(67,.88f,.35f),new(71,.88f,.3f),new(76,.12f,.36f),new(80,.12f,.38f),new(84,.88f,.28f),new(88,.88f,.24f),new(93,.12f,.21f),new(97,.12f,.21f),new(101,.88f,.26f),new(105,.88f,.31f),new(110,.12f,.36f),new(114,.12f,.36f),new(119,.88f,.3f),new(123,.88f,.27f),new(127,.12f,.25f),new(131,.12f,.27f),new(136,.88f,.3f),new(140,.88f,.3f),new(144,.12f,.35f),new(148,.12f,.31f),new(153,.88f,.29f),new(157,.88f,.29f),new(163,.5f,.25f)],
        Figure.FamilySecret => [new(0,.5f,.28f),new(33,.5f,.28f),new(51,.46f,.31f),new(103,.46f,.31f),new(120,.5f,.28f),new(149,.5f,.28f)],
        Figure.YamatoTorus => [new(0,.5f,.27f),new(25,.5f,.27f),new(41,.42f,.2f),new(61,.42f,.2f),new(72,.49f,.2f),new(81,.49f,.2f),new(87,.57f,.21f),new(98,.57f,.21f),new(113,.51f,.28f),new(126,.51f,.28f),new(139,.46f,.26f),new(151,.46f,.26f),new(164,.39f,.22f),new(175,.49f,.2f),new(184,.52f,.2f)],
        Figure.ShrineRitual => [new(0,.5f,.28f),new(32,.5f,.28f),new(40,.46f,.29f),new(71,.46f,.29f),new(79,.5f,.28f),new(110,.5f,.28f),new(121,.52f,.27f),new(151,.52f,.27f),new(160,.49f,.28f),new(188,.49f,.28f)],
        Figure.RainFrog => [new(0,.5f,.29f),new(15,.5f,.29f),new(31,.46f,.32f),new(47,.46f,.32f),new(67,.55f,.3f),new(89,.55f,.3f),new(110,.48f,.28f),new(132,.48f,.28f),new(149,.43f,.25f),new(170,.43f,.25f),new(191,.57f,.29f),new(212,.57f,.29f),new(230,.47f,.32f),new(249,.47f,.32f),new(259,.51f,.31f)],
        Figure.ShiroAsh => [new(0,.5f,.42f),new(3,.5f,.42f),new(14,.35f,.37f),new(18,.35f,.37f),new(29,.77f,.37f),new(33,.77f,.37f),new(44,.85f,.49f),new(48,.85f,.49f),new(59,.54f,.5f),new(63,.54f,.5f),new(74,.2f,.45f),new(78,.2f,.45f),new(89,.16f,.35f),new(93,.16f,.35f),new(104,.19f,.43f),new(110,.19f,.43f),new(124,.46f,.4f),new(138,.46f,.4f),new(150,.78f,.4f),new(155,.78f,.4f),new(168,.49f,.4f),new(178,.31f,.38f)],
        Figure.UnconsciousGene => [new(0,.5f,.27f),new(6,.45f,.3f),new(12,.34f,.36f),new(17,.26f,.4f),new(22,.16f,.46f),new(28,.12f,.49f),new(34,.12f,.5f),new(40,.17f,.46f),new(46,.14f,.41f),new(52,.12f,.35f),new(59,.14f,.27f),new(66,.23f,.22f),new(71,.32f,.2f),new(77,.41f,.21f),new(84,.5f,.27f),new(90,.61f,.31f),new(96,.72f,.36f),new(101,.81f,.41f),new(106,.86f,.46f),new(112,.88f,.49f),new(118,.86f,.5f),new(124,.84f,.46f),new(130,.86f,.41f),new(136,.88f,.35f),new(143,.85f,.27f),new(150,.78f,.22f),new(155,.68f,.2f),new(161,.59f,.21f),new(167,.5f,.27f)],
        Figure.GoldScanner => [new(0,.5f,.31f),new(14,.5f,.31f),new(21,.37f,.32f),new(33,.37f,.32f),new(41,.28f,.35f),new(47,.28f,.35f),new(61,.56f,.34f),new(70,.69f,.31f),new(78,.69f,.31f),new(87,.55f,.29f),new(91,.55f,.29f),new(98,.7f,.28f),new(104,.7f,.28f),new(114,.56f,.29f)],
        Figure.NightTrain => [new(0,.5f,.21f),new(25,.5f,.21f),new(39,.53f,.28f),new(66,.53f,.28f),new(81,.54f,.23f),new(108,.54f,.23f),new(123,.55f,.21f),new(149,.55f,.21f),new(165,.46f,.23f),new(179,.46f,.23f)],
        Figure.Superhuman => [new(0,.5f,.2f),new(8,.88f,.5f),new(33,.88f,.5f),new(41,.12f,.5f),new(66,.12f,.5f),new(74,.12f,.2f),new(99,.12f,.2f),new(107,.88f,.2f),new(132,.88f,.2f),new(140,.88f,.5f),new(165,.88f,.5f),new(173,.12f,.5f),new(203,.12f,.5f)],
        Figure.ChargedYahoo => [new(0,.5f,.35f),new(45,.5f,.35f),new(60,.55f,.3f),new(112,.55f,.3f),new(124,.67f,.3f),new(178,.67f,.3f),new(191,.66f,.27f)],
        Figure.PoisonMurder => [new(0,.5f,.33f),new(36,.5f,.33f),new(48,.62f,.38f),new(84,.62f,.38f),new(96,.45f,.38f),new(131,.45f,.38f),new(146,.31f,.34f)],
        Figure.Gagouji => [new(0,.5f,.3f),new(5,.49f,.24f),new(15,.41f,.23f),new(25,.38f,.24f),new(35,.39f,.21f),new(55,.31f,.28f),new(65,.31f,.29f),new(75,.3f,.27f),new(85,.23f,.26f),new(95,.24f,.24f),new(105,.22f,.26f),new(115,.25f,.24f),new(135,.31f,.24f),new(145,.33f,.26f),new(155,.42f,.29f)],
        Figure.Banquet => [new(0,.5f,.5f),new(24,.5f,.5f),new(47,.5f,.2f),new(59,.5f,.2f),new(75,.68f,.2f),new(90,.61f,.2f),new(115,.38f,.2f),new(135,.54f,.2f),new(164,.53f,.2f),new(177,.37f,.2f),new(215,.49f,.2f),new(235,.4f,.2f),new(256,.38f,.2f)],
        Figure.TanukiChanges => [new(0,.5f,.5f),new(8,.5f,.5f),new(19,.5f,.2f)],
        Figure.TidalScale => [new(0,.5f,.43f),new(10,.5f,.43f),new(26,.27f,.5f),new(67,.27f,.5f),new(77,.31f,.47f),new(93,.4f,.43f),new(111,.59f,.45f),new(119,.61f,.48f)],
        Figure.KotoRequiem => [new(0,.86f,.3f),new(27,.86f,.3f),new(32,.81f,.3f),new(61,.19f,.3f),new(66,.14f,.3f),new(76,.14f,.3f),new(81,.19f,.3f),new(110,.81f,.3f),new(115,.86f,.3f),new(125,.86f,.3f),new(130,.81f,.3f),new(159,.19f,.3f),new(164,.14f,.3f)],
        Figure.ReverseBow => [new(0,.5f,.31f),new(58,.5f,.31f),new(74,.44f,.31f)],
        Figure.SpiritDrum => [new(0,.5f,.32f),new(37,.5f,.32f),new(45,.44f,.34f),new(66,.44f,.34f),new(75,.4f,.34f),new(83,.4f,.34f),new(91,.36f,.33f),new(112,.36f,.33f),new(128,.3f,.33f)],
        Figure.Sticking => [new(0,.5f,.32f),new(12,.84f,.48f),new(43,.84f,.48f),new(61,.16f,.48f),new(99,.16f,.48f),new(117,.84f,.48f),new(155,.84f,.48f),new(173,.16f,.48f)],
        Figure.EagleShot => [new(0,.5f,.29f),new(10,.5f,.29f),new(22,.6f,.29f),new(54,.6f,.29f),new(68,.7f,.3f)],
        Figure.September => [new(0,.5f,.31f),new(55,.5f,.31f),new(68,.46f,.34f),new(127,.46f,.34f),new(141,.43f,.36f)],
        Figure.Egret => [new(0,.12f,.47f),new(12,.88f,.2f),new(15,.88f,.2f),new(22,.88f,.47f),new(25,.88f,.47f),new(37,.12f,.2f),new(40,.12f,.2f),new(47,.12f,.47f),new(50,.12f,.47f),new(62,.88f,.2f),new(65,.88f,.2f),new(72,.88f,.47f),new(75,.88f,.47f),new(87,.12f,.2f),new(90,.12f,.2f),new(97,.12f,.47f),new(100,.12f,.47f),new(112,.88f,.2f),new(115,.88f,.2f),new(122,.88f,.47f),new(125,.88f,.47f),new(137,.12f,.2f),new(140,.12f,.2f),new(147,.12f,.47f),new(150,.12f,.47f),new(162,.88f,.2f),new(165,.88f,.2f),new(172,.88f,.47f),new(175,.88f,.47f),new(187,.12f,.2f),new(190,.12f,.2f),new(197,.12f,.47f)],
        Figure.GrazeInferno => [new(0,.5f,.32f),new(45,.5f,.32f),new(56,.54f,.33f),new(110,.54f,.33f),new(124,.6f,.35f),new(148,.6f,.35f),new(158,.56f,.35f)],
        Figure.KillingLily => [new(0,.5f,.3f),new(12,.5f,.3f),new(27,.58f,.32f),new(40,.58f,.32f),new(53,.65f,.3f),new(67,.65f,.3f),new(78,.6f,.29f),new(95,.6f,.29f),new(104,.56f,.29f),new(121,.49f,.3f),new(140,.41f,.3f),new(164,.39f,.3f),new(180,.38f,.29f),new(195,.38f,.29f),new(206,.31f,.3f)],
        Figure.LunarImpact => [new(0,.5f,.29f),new(62,.5f,.29f),new(76,.55f,.23f),new(86,.59f,.23f),new(118,.59f,.23f),new(134,.67f,.22f),new(152,.67f,.22f),new(167,.63f,.21f),new(223,.63f,.21f),new(243,.67f,.22f),new(263,.47f,.21f),new(286,.55f,.22f),new(297,.63f,.21f),new(319,.53f,.23f),new(346,.56f,.21f),new(366,.39f,.24f),new(389,.31f,.23f)],
        _ => []
    };

    Vector2[]? BuildCourse()
    {
        var stops=Route(Card.Figure);
        if ((stops.Length>0)!=(Card.Post==Post.Roving))
            throw new InvalidOperationException("走位和符卡站位不一致 "+Card.Name);
        if(stops.Length==0) return null;
        if(stops.Length<2 || stops[0].Beat!=0)
            throw new InvalidOperationException("缺少起手位置 "+Card.Name);

        // Limit lateral travel on panoramic desktops. Reserve the caption
        // and map the top half into the space left on short work areas.
        Vector2 Project(Stop s)
        {
            float span=Math.Min(width,height*1.82f);
            float x=width*.5f+(s.X-.5f)*span;
            float y=height*s.Y;
            if(height<632) y=158+(height*.5f-158)*Math.Clamp((s.Y-.20f)/.30f,0,1);
            return new(Math.Clamp(x,40,width-40),Math.Clamp(y,158,height*.5f));
        }
        var path=new Vector2[AttackTicks];
        var previous=stops[0];
        var a=Project(previous);
        for(int i=1;i<stops.Length;i++)
        {
            var stop=stops[i];
            if(stop.Beat<=previous.Beat) throw new InvalidOperationException("走位时序错误 "+Card.Name);
            var b=Project(stop);
            for(int j=previous.Beat;j<Math.Min(stop.Beat,path.Length);j++)
                path[j]=a==b ? a : a+(b-a)*((j-previous.Beat)/(float)(stop.Beat-previous.Beat));
            a=b;
            previous=stop;
        }
        if(previous.Beat<path.Length) Array.Fill(path,a,previous.Beat,path.Length-previous.Beat);
        return path;
    }

    Vector2 Upcoming(int beats)
    {
        int age=Tick-Release+beats;
        return course!=null && (uint)age<course.Length ? course[age] : source;
    }

    void MoveCaster(int age)
    {
        if(course==null || age<=0 || age>=course.Length || course[age]==course[age-1]) return;
        // Give way to a trapped guest. Never catch up during a held laser,
        // jump through a guest or carry shots that have already been emitted.
        var delta=course[age]-source;
        float stride=Vector2.Distance(course[age],course[age-1]);
        float cap=MathF.Max(stride*1.25f,12*scale);
        if(delta.LengthSquared()>cap*cap) delta=Vector2.Normalize(delta)*cap;
        for(int k=0;k<4;k++,delta*=.5f)
        {
            var next=source+delta;
            bool free=true;
            foreach(var guest in runners)
                if(ClosestSquared(source-guest.Pos,next-guest.Pos)<74*74) { free=false; break; }
            if(!free) continue;
            if(Math.Abs(delta.X)>.01f) facingLeft=delta.X<0;
            CasterMoving=delta.LengthSquared()>.01f;
            source=next;
            return;
        }
    }
}
