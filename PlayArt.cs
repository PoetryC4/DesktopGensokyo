using System.Drawing.Drawing2D;
using System.Drawing.Text;

/// <summary>Pixel art on a transparent spell surface. Announce is painted above the actors.</summary>
internal static partial class PlayArt
{
    static Color Rgb(int rgb) => Color.FromArgb(unchecked((int)0xff000000) | rgb);
    static readonly Color Ink = Rgb(0x241e36), Paper = Rgb(0xfff2d6), Gold = Rgb(0xffcf74),
        Scarlet = Rgb(0xb3393c), Mint = Rgb(0x8bf8db), White = Rgb(0xfffef8), Plum = Rgb(0x443457);

    // Each crest uses the same palette as the actual card, including its warnings.
    readonly record struct Seal(int Sides, int Step, Shot Motif, int[] Colors)
    {
        public Color Tone(int i) => Rgb(Colors[i % Colors.Length]);
        public static Seal For(PlayField field)
        {
            int[] c = field.Palette;
            return field.Card.Figure switch
            {
                Figure.Barrier => new(8,2,Shot.Talisman,c),
                Figure.DivineWind => new(5,2,Shot.WindSeal,c),
                Figure.FinalSpark => new(10,3,Shot.Star,c),
                Figure.Moonlight => new(6,2,Shot.Small,c),
                Figure.Freeze => new(6,2,Shot.Crystal,c),
                Figure.Rainbow => new(7,3,Shot.Rice,c),
                Figure.Selene => new(8,3,Shot.Rice,c),
                Figure.RoyalFlare or Figure.Phoenix => new(8,3,Shot.Flame,c),
                Figure.DollKnives => new(12,1,Shot.Knife,c),
                Figure.Scarlet => new(8,3,Shot.Small,c),
                Figure.Ripples => new(8,3,Shot.Rice,c),
                Figure.Copies => new(4,1,Shot.Crystal,c),
                Figure.Resurrection => new(5,2,Shot.Butterfly,c),
                Figure.Fox => new(9,4,Shot.Flame,c),
                Figure.Wave when field.Card.RecalledFrom.HasValue => new(7,3,Shot.Rice,c),
                Figure.Wave => new(5,2,Shot.Rice,c),
                Figure.Steps => new(6,2,Shot.Medium,c),
                Figure.Recitation => new(7,2,Shot.Medium,c),
                Figure.Constitution => new(17,1,Shot.Needle,c),
                Figure.Hell => new(9,2,Shot.Small,c),
                Figure.KillingLily => new(6,2,Shot.Lily,c),
                Figure.ShiroAsh or Figure.CherrySnow => new(6,2,Shot.Blossom,c),
                Figure.SubterraneanRose => new(8,3,Shot.Rosette,c),
                Figure.TanukiChanges => new(10,3,Shot.PaperMan,c),
                Figure.IndigoDream => new(5,2,Shot.Dream,c),
                Figure.WhiteDolls => new(6,1,Shot.Doll,c),
                Figure.NightTrain or Figure.DanmakuBarrier => new(8,2,Shot.Square,c),
                Figure.Egret or Figure.OwlCry => new(6,2,Shot.Bird,c),
                Figure.Gagouji or Figure.ReverseBow or Figure.Yorimasa or Figure.EagleShot => new(6,2,Shot.Arrow,c),
                Figure.DoubleSpark or Figure.ShiveringStar => new(10,3,Shot.Star,c),
                Figure.DragonSeal or Figure.FamilySecret or Figure.GensokyoLegend => new(8,2,Shot.Talisman,c),
                Figure.Stygian or Figure.KotoRequiem or Figure.SpiritDrum or Figure.Sticking => new(9,3,Shot.Scale,c),
                Figure.BarrageHeart or Figure.UnconsciousGene => new(8,2,Shot.Heart,c),
                Figure.FragileWing or Figure.LifeAndDeath or Figure.FireflyNight => new(8,3,Shot.Butterfly,c),
                Figure.KarmicSlash or Figure.AncientNeedles => new(7,3,Shot.Needle,c),
                Figure.KappaFalls or Figure.TidalScale or Figure.RainFrog or Figure.NinthHead => new(8,2,Shot.Scale,c),
                Figure.GrazeInferno or Figure.GreatBellFire => new(6,2,Shot.Flame,c),
                Figure.GoldScanner or Figure.ShrineRitual or Figure.BuddhistDiamond => new(8,3,Shot.Crystal,c),
                _ => new(8,3,Shot.Small,c)
            };
        }
    }

    // Original pixel masters. The arrow-type shots travel to the right.
    // x shadow, o pigment, t half-light, + white, * gold. The one-pixel silhouette
    // is added after rotation so even a narrow diagonal needle stays readable.
    static readonly Dictionary<Shot, string[]> Masks = new()
    {
        [Shot.Rice] = [
            ".....ooo.....",
            "...ot+++to...",
            ".ot+++++++to.",
            "ot+++++++++to",
            ".ot+++++++to.",
            "...ot+++to...",
            ".....ooo....."
        ],
        [Shot.Scale] = [
            ".............",
            "oooot........",
            ".xt+ttoo.....",
            "..oootttoo...",
            "....xxooo+to.",
            "...ot++too+to",
            "..ot++++tooto",
            "...ot++too+to",
            "....xxooo+to.",
            "..oootttoo...",
            ".xt+ttoo.....",
            "oooot........",
            "............."
        ],
        [Shot.Talisman] = [
            "ooooooooooooooo",
            "ot+++++++++++to",
            "o+oo+o+ooooo++o",
            "o++ooo+o+++oo+o",
            "o+ooo++oooo+++o",
            "o++ooo+o+o+oo+o",
            "o+oo+o+oooo+++o",
            "ot+++++++++++to",
            "ooooooooooooooo"
        ],
        [Shot.Knife] = [
            ".....oo................",
            ".....ot................",
            ".....otottttt..........",
            "oooooott+++++++ttt.....",
            "ot++too+++++++++++++tto",
            "xooooxo+++++++++tttoo..",
            ".....oxotttttoo........",
            ".....ox................",
            ".....oo................"
        ],
        [Shot.Star] = [
            ".......t.......",
            "......tot......",
            "......txt......",
            ".....totot.....",
            ".....tt+tt.....",
            "tttto+++++otttt",
            ".txot+++++toxt.",
            "..tot+++++tot..",
            "...ot+++++to...",
            "....tt+++tt....",
            "...tootttoot...",
            "...txt...txt...",
            "..tot.....tot..",
            "..tt.......tt..",
            "..............."
        ],
        [Shot.Butterfly] = [
            "..............ttoo.",
            "............ot++to.",
            "...........ot++otx.",
            "..........ot++tot..",
            "..otto...ot++tot...",
            "ot+++to.ot+ttot....",
            "ottot+to++otot.....",
            ".ottot++t+tox..t...",
            "..xoottt+tto.ot....",
            ".....ot++++oto.....",
            "..xoottt+tto.ot....",
            ".ottot++t+tox..t...",
            "ottot+to++otot.....",
            "ot+++to.ot+ttot....",
            "..otto...ot++tot...",
            "..........ot++tot..",
            "...........ot++otx.",
            "............ot++to.",
            "..............ttoo."
        ],
        [Shot.IceChunk] = [
            ".......##........",
            ".....##tt###.....",
            "...##t++++tt#....",
            "..#t+++++ooxt#...",
            ".#t+++++ooxxt##..",
            ".#t++ttttotxxxt#.",
            "#ttttoo++++txxt#.",
            "#xoto+++++otxott#",
            "#xoto++oooottttx#",
            "#xotooooootttttx#",
            ".#xtoooottttttx#.",
            ".#xtottottxxxx##.",
            "..#xtttttooxx#...",
            "..#xxttttoox#....",
            "...##xxxttx#.....",
            ".....##xxx#......",
            ".......###......."
        ],
        [Shot.Crystal] = [
            "......t......",
            ".....oto.....",
            ".....o+o.....",
            "....tt+tt....",
            "...to+++ot...",
            "..oot+++too..",
            "tt+++++++++tt",
            "..oot+++too..",
            "...to+++ot...",
            "....tt+tt....",
            ".....o+o.....",
            ".....oto.....",
            "......t......"
        ],
        [Shot.Heart] = [
            "...ooo...ooo...",
            "..o++to.ot++o..",
            ".o+tttotott++o.",
            "ottt+++++++ttto",
            "ot+++++++++++to",
            "ot+++++++++++to",
            "ot+++++++++++to",
            ".ot+++++++++to.",
            "..ot+++++++to..",
            "...ot+++++to...",
            "....ot+++to....",
            ".....ot+to.....",
            "......oto......",
            ".......o.......",
            "..............."
        ],
        [Shot.Petal] = [
            ".............",
            "....otttto...",
            ".oot++++++to.",
            "..ot+++++++to",
            "...ot+++++++o",
            "..ot+++++++to",
            ".oot++++++to.",
            "....otttto...",
            "............."
        ],
        [Shot.Flame] = [
            ".................",
            ".......ooo.......",
            ".....oottttoo....",
            "..oooot++++ttoo..",
            "...ot++++++++too.",
            ".oot+++++++++++to",
            "oot++++++++++++to",
            "..ot+++++++++++to",
            "...xot+++++++too.",
            ".oooottt+++ttoo..",
            "......oottttoo...",
            "........ooo......",
            "................."
        ],
        [Shot.Needle] = [
            "........oooooo.......",
            "..oooottt+++++ttoo...",
            "ott++++++++++++++++to",
            "..oooottt+++++ttoo...",
            "........oooooo......."
        ],
        [Shot.Lily] = [
            ".............oo......",
            ".........ootttto.....",
            "......oot++too.......",
            "...ooot+to...........",
            ".oot++ttooooooooo....",
            "ot+++++++++++++++ttto",
            ".oot++ttooooooooo....",
            "...oo*t+to...........",
            "......oot++too.......",
            ".........ootttoo.....",
            ".............xx......"
        ],
        [Shot.Doll] = [
            ".....ooooo.....",
            "...oot+++too...",
            "..ot++t+t++to..",
            "..o+tooooot+o..",
            ".otxt+++++txto.",
            ".otot#+++#+too.",
            ".otot+++++toxo.",
            ".xoxxotttoxxox.",
            "...ttxo*oxtt...",
            "..t++to*ot++t..",
            "..otot+++toto..",
            ".t+oot+++too+t.",
            ".oxxt+++++txxo.",
            "...ot+++++to...",
            "..ottt+++ttto..",
            ".xotototototox.",
            "...xox...xox...",
            "...xxx...xxx..."
        ],
        [Shot.Blossom] = [
            "......ot.to......",
            ".....ot+t+to.....",
            ".....ot+++to.....",
            ".ot.o.ot+to.o.to.",
            "ot+tto.ottoo.tt+o",
            ".t+++to.t.ot+++t.",
            "..ot+++o*o+++to..",
            "....oto*+*oto....",
            "..ot+++o*o+++to..",
            ".t+++to.t.ot+++t.",
            "ot+tto.ottoo.tt+o",
            ".ot.o.ot+to.o.to.",
            ".....ot+++to.....",
            ".....ot+t+to.....",
            "......ot.to......"
        ],
        [Shot.WindSeal] = [
            "tooooooooooooot",
            "o+++++++++++++o",
            "o+ttttttttttt+o",
            "o+t+ooooo+o+t+o",
            "o+tooo+oooott+o",
            "o+t+o+oo+oo+t+o",
            "o+t+ooooooo+t+o",
            "o+t+++oo++++t+o",
            "o+toooooooo+t+o",
            "o+t+oo+o++o+t+o",
            "o+t+++ooooo+t+o",
            "o+t+oo++o+++t+o",
            "o+ttttttttttt+o",
            "o+++++++++++++o",
            "tooooooooooooot"
        ],
        [Shot.Square] = [
            "ottttttttttto",
            "ot+++++++++to",
            "ot+oooooootto",
            "ot+o.....o+to",
            "ot+o.....o+to",
            "ot+o.....o+to",
            "ot+o..+..o+to",
            "ot+o.....o+to",
            "ot+o.....o+to",
            "ot+o.....o+to",
            "otttttoooo+to",
            "xot++++++++to",
            "xxxxxxxxxxxxx"
        ],
        [Shot.Beast] = [
            ".............o..o..",
            ".o...........too+o.",
            ".to.........o+ttto.",
            ".ot+oooooooo+oo#ot.",
            "..otttttttttx..ttto",
            "...o+o..........oox",
            "...oto.........otx.",
            "..otxottttttttooto.",
            ".ot..otx....ot..ot.",
            ".xx..ot.....ot..xx.",
            "......x.....xx....."
        ],
        [Shot.Bird] = [
            "....ot.............",
            "...ot+o......ot....",
            "...o.ot.....ott....",
            "...o..to...ot.o....",
            "...o..ot..ot..to...",
            "...xo..toot...o....",
            ".o..to.......ottoo.",
            ".otooto.....ot+ottt",
            "..ot.......oooo....",
            "..oto....otx.......",
            ".ot..otootx........",
            ".xootx.oto.........",
            "..xx...xx.........."
        ],
        [Shot.PaperMan] = [
            ".....ooo.....",
            "....ot+to....",
            "....ot+to....",
            ".....oto.....",
            "oooootttooooo",
            "ott+++++++tto",
            "xooott+ttooox",
            "....ot+to....",
            "....ot+to....",
            "...ottotto...",
            "..ot+o.ot+o..",
            "..oto...oto..",
            ".oto.....oto.",
            "..x.......x.."
        ],
        [Shot.Arrow] = [
            "..............o......",
            "..............oto....",
            "..............o+to...",
            "..oo...........o++to.",
            "ottttttttttttt++++++t",
            "..oo...........o++to.",
            "..............o+to...",
            "..............oto....",
            "..............o......"
        ],
        [Shot.RedBolt] = [
            "..............o..",
            ".......o....oo...",
            ".....oto...too...",
            "....ot+to.otto...",
            "...ot+++tttttoo..",
            ".oooottt+++ttttoo",
            "....oot++++ttoo..",
            "...ott++ttoo.....",
            "..ottttoo........",
            ".otto...o........",
            "oo..............."
        ],
        [Shot.WispFire] = [
            ".......o.......",
            "........oo.....",
            "...oo....oto...",
            "....oto..otto..",
            ".....ottoot+to.",
            "ooo.ootttt+++t.",
            "..ooottt+++++to",
            "....ott++**++to",
            "...ottt++**+to.",
            "..oootttt+tto..",
            ".o...ootttoo...",
            "....ooo........",
            "...o..........."
        ],
        [Shot.BrushDrop] = [
            ".....ooooo.....",
            "....ot+++too...",
            ".oo.otttxxtoo..",
            "..oot+txxxttoo.",
            "ooott+txxxotttt",
            ".xootttxxxxoo..",
            "...xootttto....",
            "..xo..oooo.....",
            ".o............."
        ],
        [Shot.LoomPin] = [
            "....ooooo..............",
            "..oottttto.............",
            ".ottto.otttoooo........",
            "ottoo...ot++++tttttttoo",
            ".ottto.otttoooo........",
            "..oottttto.............",
            "....ooooo.............."
        ],
        [Shot.DewSpike] = [
            "..........o..........",
            ".........oto.........",
            "........ot+to........",
            "......ot++x++to......",
            "...ott+++xxx+++tto...",
            "ott+++++xxoxx+++++tto",
            "...ott+++xxx+++tto...",
            "......ot++x++to......",
            "........ot+to........",
            ".........oto.........",
            "..........o.........."
        ],
        [Shot.Cantabile] = [
            ".......oooooo......",
            ".....ott+++ttoo....",
            "....ottto.oot+to...",
            "...ot+o......t+to..",
            "..ot+o..ooottt+to..",
            "..ot+ootttt+tot+to.",
            ".ot+ottto.ott.ot+o.",
            ".ot+ttto...tt.ot+to",
            "ot+tt+o....tt.ot+t.",
            "ot+ott...otttottto.",
            "ot+o.ttotttott+to..",
            ".tt+ootto..ot+to...",
            ".ot+to...oot+to....",
            "..ot+ttott++to.....",
            "...ooottttto.......",
            "......ooo.........."
        ],
        [Shot.CinderRock] = [
            ".......o.......",
            "....o.otoooo...",
            "...ooot##xxto..",
            "..otxxo##xxxoo.",
            ".otx##t**oxxxto",
            ".oxx#o+oxto#xxo",
            "ooxxtoox#xo##xo",
            "otx#*t###xtooo.",
            ".oxtxtoxxx*txo.",
            ".otxxxooo*+oxo.",
            "..ooxxx#txxo...",
            "...otxxxto.....",
            "....oooto......"
        ],
        [Shot.JadeArc] = [
            "..o..........",
            "..oto........",
            "...o+to......",
            "....o++to....",
            "....xo+++o...",
            ".....xo++to..",
            ".....xtt++o..",
            "....oxtt++o..",
            "...oott+++to.",
            ".oott+ot++to.",
            ".....xtt++o..",
            ".....xo++to..",
            "....xo+++o...",
            "....o++to....",
            "...o+to......",
            "..oto........",
            "..o.........."
        ],
        [Shot.GravityStone] = [
            "........ooooo..........",
            "......ottttttoo........",
            ".....ot+ttoxxxto...ot+o",
            "....ot+tox##xxxto.ot.oo",
            "...otttox##x##xxtoo.ot.",
            "...otxx#xxooxx#xxtoot..",
            "..otxo#x*oxx##xxt+to...",
            "..otxxxoxxx#xoot+to....",
            "..otxx#xxoot+++otxo....",
            "..otxoott+++toxxxxt....",
            ".oott+++tooxx#oxxto....",
            "ot+++toxox##xx##xto....",
            "ttootxx###ox##xxto.....",
            "to.ootxxx#xxxxxot......",
            "o...otoxxxxxotto.......",
            "......oottttoo.........",
            "........oooo..........."
        ],
        [Shot.Dream] = [
            "......ooooooo......",
            "...ootttttttttoo...",
            "..ot++tooooott+to..",
            ".ot+to.......ot+to.",
            ".ot+o.........ot+o.",
            "ot+to.........ot+to",
            ".ot+o.........ot+o.",
            ".ot+to.......ot+to.",
            "..ott+tooooott+to..",
            "...xootttttttoox...",
            "......xxxxxxx......"
        ]
    };

    const int Turns = 32;
    // Crater centres in a 76-pixel master, shaded from upper left.
    static readonly (int X,int Y,int R)[] Craters =
        [(-18,-20,7),(-8,-26,3),(12,-12,10),(19,-21,4),(23,8,6),(-15,8,9),
         (-22,19,4),(5,22,8),(-3,14,3),(-26,-3,5),(0,-7,4),(30,-2,2)];

    // Quantise the light over a sphere, then inset the craters. The shadow
    // stays attached to the moon while the target and bearing change.
    static Color LunarPixel(int x,int y,int r)
    {
        float d=MathF.Sqrt(x*x+y*y);
        if(d>r) return Color.Transparent;
        if(d>=r-1.5f) return Rgb(0xe43b58);
        int u=(int)MathF.Round(x*38f/r),v=(int)MathF.Round(y*38f/r);
        float z=MathF.Sqrt(MathF.Max(0,38*38-u*u-v*v));
        float light=(z*.65f-.54f*u-.45f*v)/38;
        float grain=((u*317+v*127+u*v*13)&15)/140f;
        foreach(var (cx,cy,size) in Craters)
        {
            int dx=u-cx,dy=v-cy,q=dx*dx+dy*dy;
            if(q>size*size) continue;
            float rim=q/(float)(size*size);
            light+=rim>.68f ? (dx+dy<0 ? .12f : -.16f) : -.22f+.18f*(dx+dy)/size;
            break;
        }
        float shade=MathF.Round(9*(.36f+.6f*light+grain))/9;
        Color stone=Blend(Rgb(0x403747),Rgb(0xfff6eb),shade);
        return d>r-4 ? Blend(stone,Rgb(0xff6e65),.40f) : stone;
    }

    public static void Draw(Graphics g, PlayField field, int width, int height)
    {
        var state = g.Save();
        try
        {
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Default;
            g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
            using var art = new Painter(g);
            var seal = Seal.For(field);
            if (!field.Scored)
            {
                // Crest, emitters and fading shards use the cast clock only.
                int left = field.ResultTick + PlayField.ReturnBeats - field.Tick;
                if(field.IsWave) WaveArt.Draw(g,field);
                if (field.Card.Figure == Figure.Barrier && !field.Entering)
                    art.Boundaries(field);
                if (field.ClockStop>=0) art.StopDial(field);
                if(field.Card.Figure==Figure.KillingLily) art.Lily(field);
                else foreach(var beam in field.Beams)
                {
                    if(field.IsWorld || field.IsNight && WaveArt.GroundStrike(field,beam))continue;
                    art.Ray(beam,width,height,field.Tick);
                }
                if(field.IsWorld && field.CurrentWave.Kind==WaveKind.Placidusax)WaveArt.RuinLight(g,field);
                if(field.IsWorld && field.CurrentWave.Kind==WaveKind.Metyr)WaveArt.MetyrLight(g,field);
                if (field.IsNight && field.CurrentWave.Kind==WaveKind.Nightlord)WaveArt.DrawSkyKnight(g,field);
                if (!field.IsWave && field.Beams.Count != 0 && field.Beams[0].Ink<0) art.Charge(field);
                else if (field.Card.Figure == Figure.RunawayFusion)
                    art.Sun(Point.Round(field.Caster), field.Tick, left);
                else if(!field.IsWave)
                    art.Circle(Point.Round(field.Caster), field.Tick, left, seal);
                if (!field.IsWave && field.Tick>=PlayField.Release-4 && field.Tick<PlayField.Release+field.AttackTicks)
                    for(int i=0;i<field.EmitterCount;i++)
                    {
                        var pos=field.Emitter(i);
                        art.Familiar(new((int)pos.X,(int)pos.Y), seal.Tone(i));
                    }
                if (!field.IsWave && left>20) EarlyPageant.Draw(g,field);
                if (!field.IsWave && left>20 && field.Tick>=PlayField.Release) LateArt.Stage(g,field);
                foreach (var mark in field.Marks)
                {
                    // A warning at the release point would be hidden by the caster.
                    int radius = mark.Center == field.Caster ? 62 : (int)mark.Radius;
                    art.Warning(Point.Round(mark.Center), radius, mark.Ticks, seal.Tone(mark.ColorIndex));
                }
                if (left>20)
                    foreach (var b in field.Bullets)
                        if (b.Forming) art.Bloom(b, seal.Tone(b.ColorIndex),field.PixelScale);
                // Keep live spirals visible against the next wave of white nuclei.
                bool fusion=field.Card.Figure==Figure.RunawayFusion;
                if(fusion)
                    foreach(var b in field.Bullets)
                        if(b.Style==Shot.SunOrb) art.Bullet(b,field.Tick,left,seal.Tone(b.ColorIndex));
                foreach (var b in field.Bullets)
                    if ((!fusion || b.Style!=Shot.SunOrb) && (left<=20 || !b.Forming)) art.Bullet(b,field.Tick,left,seal.Tone(b.ColorIndex),field.Card.Figure==Figure.KillingLily);
                foreach (var runner in field.Runners)
                    art.Reaction(runner, field.Tick, width, height);
            }
            if (field.Tick >= 28) art.Banner(field, width, field.Duration-field.Tick, field.Scored, Rgb(field.Accent));
        }
        finally { g.Restore(state); }
    }

    public static void Announce(Graphics g, PlayField field, int width, int height)
    {
        if (field.Tick is <12 or >=28) return;
        var state=g.Save();
        try
        {
            g.SmoothingMode=SmoothingMode.None;
            g.PixelOffsetMode=PixelOffsetMode.Default;
            g.TextRenderingHint=TextRenderingHint.SingleBitPerPixelGridFit;
            using var art=new Painter(g);
            art.Declare(field,width);
        }
        finally { g.Restore(state); }
    }

    sealed partial class Painter(Graphics g) : IDisposable
    {
        readonly SolidBrush brush = new(Ink);
        readonly Pen pen = new(Ink) { LineJoin = LineJoin.Bevel };
        readonly Font title = new("Microsoft YaHei UI", 16, FontStyle.Bold, GraphicsUnit.Pixel);
        readonly Font small = new("Microsoft YaHei UI", 13, FontStyle.Regular, GraphicsUnit.Pixel);
        readonly StringFormat center = new()
        {
            Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.NoWrap, Trimming = StringTrimming.EllipsisCharacter
        };
        public void Dispose()
        {
            brush.Dispose(); pen.Dispose(); title.Dispose(); small.Dispose(); center.Dispose();
        }

        void Box(int x, int y, int w, int h, Color color)
        {
            brush.Color = color;
            g.FillRectangle(brush, x, y, w, h);
        }

        void Line(Point a, Point b, Color color, int width = 1)
        {
            pen.Color = color;
            pen.Width = width;
            g.DrawLine(pen, a, b);
        }

        public void Familiar(Point p, Color tone)
        {
            // Tiny hollow diamonds, visually distinct from solid, live pellets.
            for(int j=-3;j<=3;j++)
            {
                int half=7-2*Math.Abs(j);
                Box(p.X-half-1,p.Y+j*2-1,2*half+3,4,Ink);
            }
            for(int j=-3;j<=3;j++)
            {
                int half=7-2*Math.Abs(j);
                Box(p.X-half,p.Y+j*2,2*half+1,2,tone);
                if(half>2) Box(p.X-half+2,p.Y+j*2,2*half-3,2,Ink);
            }
            Box(p.X-1,p.Y-1,3,4,White);
        }

        void Spark(Point p, int r, Color color)
        {
            Box(p.X - 2, p.Y - 2, 5, 5, Ink);
            Box(p.X - r, p.Y - 1, r * 2 + 1, 3, color);
            Box(p.X - 1, p.Y - r, 3, r * 2 + 1, color);
            Box(p.X - 1, p.Y - 1, 3, 3, White);
        }

        static Point Offset(Point p, float r, float a) =>
            new(p.X + (int)MathF.Round(MathF.Cos(a) * r), p.Y + (int)MathF.Round(MathF.Sin(a) * r));

        public void Bullet(PlayBullet b, int tick, int left, Color tone,bool lily=false)
        {
            var p = Point.Round(b.Center);
            if (left<=20)
            {
                Spark(p,left-15+(b.ColorIndex&1),tone);
                return;
            }
            if (b.Style==Shot.Doll) { AlicePuppets.Draw(g, b, tick); return; }
            if (b.Style is Shot.Moon)
            {
                Color halo=Rgb(0xff3252);
                for(int band=5;band>=1;band--) Disc(p,b.Radius+band*3,Fade(halo,15+(5-band)*9));
            }
            var v = b.Velocity == PointF.Empty ? b.Heading : b.Velocity;
            int turn = b.Style switch
            {
                Shot.Small or Shot.Large or Shot.Medium or Shot.Bubble or Shot.Pellet or Shot.Heart or Shot.Crystal => 0,
                Shot.Moon or Shot.SunOrb or Shot.Square or Shot.Beast or Shot.Bird or Shot.PaperMan or Shot.Doll => 0,
                Shot.WindSeal => (int)MathF.Round(b.StampAngle*Turns/MathF.Tau),
                Shot.Cantabile => tick*2+b.ColorIndex,
                Shot.CinderRock => (tick+b.ColorIndex*7)%Turns,
                Shot.GravityStone => (b.ColorIndex%3-1)*2,
                Shot.Star => tick/2+b.ColorIndex*3,
                Shot.Rosette => (b.ColorIndex==2 ? 1 : -1)*tick/3+(int)MathF.Round(MathF.Atan2(v.Y,v.X)*Turns/MathF.Tau),
                Shot.Blossom => tick/5+b.ColorIndex*3,
                _ => (int)MathF.Round(MathF.Atan2(v.Y,v.X)*Turns/MathF.Tau)
            };
            if(lily && b.Style==Shot.Bubble)
                Print(p,Shot.Large,(int)b.Radius,0,Rgb(0xffb2be));
            else Print(p,b.Style,(int)b.Radius,turn,tone);
        }

        // A decorative corona behind the caster, below all live projectiles.
        // Its stepped rim stays inside the same footprint as the regular crest.
        public void Sun(Point p, int tick, int left)
        {
            int beat = tick / 2;
            int radius = 48 - Math.Max(0, 12 - tick) * 2 - Math.Max(0, 21 - left) * 4;
            Color fire = Rgb(0xff6721), hot = Rgb(0xffc327), light = Rgb(0xfff074);
            for (int i=0; i<24; i++)
            {
                float a = (i + (beat % 96) * .25f) * MathF.Tau / 24;
                int extent = radius + (i%3==0 ? 15 : 8) + (beat+i)%4;
                var start = Offset(p,radius-4,a);
                var tip = Offset(p,extent,a);
                Line(start,tip,Ink,7);
                Line(start,tip,fire,5);
                Line(start,tip,light,2);
                if (i%3==0) Spark(tip,4,Gold);
            }
            void Disc(int r, Color tone)
            {
                for (int y=-r; y<=r; y+=2)
                {
                    int half = (int)MathF.Sqrt(r*r-y*y);
                    Box(p.X-half,p.Y+y,half*2+1,2,tone);
                }
            }
            Disc(radius+4, Ink);
            Disc(radius+2, fire);
            Disc(radius, hot);
            Disc(radius-4, light);
            Disc(radius-8, White);
        }

        public void Circle(Point caster, int tick, int left, Seal seal)
        {
            int n = seal.Sides, radius = 56 + Math.Max(0, 10 - tick) * 2 - Math.Max(0, 21 - left) * 4;
            float shift = tick / 2 * MathF.Tau / 80 - MathF.PI / 2;
            float span = MathF.Tau / n;
            Point Vertex(int i) => Offset(caster, radius, shift + i * span);
            // Ink under the fine lines keeps the crest legible on pale and dark desktops alike.
            for (int pass = 0; pass < 2; pass++)
            {
                pen.Width = pass == 0 ? 3 : 1;
                pen.Color = pass == 0 ? Ink : Gold;
                g.DrawEllipse(pen, caster.X - radius, caster.Y - radius, radius * 2, radius * 2);
                for (int i = 0; i < n; i++)
                    Line(Vertex(i), Vertex(i + seal.Step), pass == 0 ? Ink : seal.Tone(i), pass == 0 ? 3 : 1);
            }
            for (int i = 0; i < n; i++)
            {
                float a = -shift + (i + .5f) * span;
                var p = Offset(caster, radius + 5, a);
                Line(p, Offset(caster, radius + 10, a), Ink, 3);
                Line(p, Offset(caster, radius + 10, a), Paper);
                if (seal.Motif == Shot.Knife && i % 3 != 0)
                    Spark(Vertex(i), 3, seal.Tone(i));
                else
                    Print(Vertex(i), seal.Motif, 4, (int)MathF.Round((shift + i * span) * Turns / MathF.Tau), seal.Tone(i));
            }
        }

        public void Warning(Point p, int radius, int ticks, Color tone)
        {
            int r = radius + ticks;
            for (int i = 0; i < 4; i++)
            {
                float angle = i * MathF.PI / 2;
                var a = Offset(p, r - 5, angle);
                var b = Offset(p, r + 3, angle);
                Line(a, b, Ink, 5);
                Line(a, b, tone, 3);
                var q = Offset(p, r, angle + MathF.PI / 4);
                Box(q.X - 2, q.Y - 2, 5, 5, Ink);
                Box(q.X - 1, q.Y - 1, 3, 3, Gold);
            }
            Spark(p, Math.Clamp(8 - ticks, 2, 7), tone);
        }

        public void Reaction(PlayRunner runner, int tick, int width, int height)
        {
            var p = Point.Round(runner.Center);
            int inv = runner.Invincible;
            if (inv <= 0 && runner.GrazeFlash <= 0) return;
            if (inv > 0)
            {
                for (int i = 0; i < 12; i++)
                {
                    float angle = (tick + i * 4) * MathF.Tau / 48;
                    int radius = runner.HitAge<5 ? 44 + 3 * runner.HitAge : runner.Resting ? 45 : 45+2*(PlayRunner.EscapeBeats-inv);
                    var a = Offset(p, radius, angle);
                    var b = runner.HitAge<5 ? Offset(a, 10-runner.HitAge, angle) : Offset(p, radius, angle + .25f);
                    Line(a, b, Ink, 4);
                    Line(a, b, runner.HitAge<5 ? Gold : Mint, 2);
                }
                if (runner.HitAge>=5) return;
            }
            int age = inv > 0 ? runner.HitAge : 5 - runner.GrazeFlash;
            // Only milestone grazes get a caption; dense streams still get a tiny spark.
            int sign = p.X + 74 > width ? -1 : 1;
            int x = p.X + 54 * sign;
            int y = p.Y + (p.Y > 115 || p.Y + 60 > height ? -29 - age * 3 : 38 - age * 3);
            if (inv <= 0 && runner.Grazes > 1 && runner.Grazes % 10 != 0)
            {
                Spark(new(x - sign * 9, y + 4), 6 - age, Mint);
                Spark(new(x + sign * 2, y - 5), 3, Gold);
                return;
            }
            Box(x - 16, y - 10, 32, 20, Ink);
            Box(x - 18, y - 8, 36, 16, Ink);
            Text(inv > 0 ? "哎呀" : "擦弹", small, inv > 0 ? Gold : Mint, x - 18, y - 10, 36, 20);
            Spark(new(x - 17, y - 8), 5 - age / 2, inv > 0 ? Scarlet : Mint);
        }

        void Text(string text, Font face, Color color, int x, int y, int w, int h)
        {
            brush.Color = color;
            g.DrawString(text, face, brush, new RectangleF(x, y, w, h), center);
        }

        void Fitted(string text, Font face, Color color, int x, int y, int w, int h)
        {
            float extent = g.MeasureString(text,face).Width;
            if (extent <= w) { Text(text,face,color,x,y,w,h); return; }
            using var smaller = new Font(face.FontFamily,face.Size*w/extent*.97f,face.Style,GraphicsUnit.Pixel);
            Text(text,smaller,color,x,y,w,h);
        }

        public void Declare(PlayField f, int width)
        {
            // A folded navy streamer unfurls on two beats. Its tip slides
            // back above the screen before the first pellets appear.
            int w = Math.Min(width-32,Math.Clamp(width/2,556,718)) & ~1;
            int x = (width-w)/2;
            int y = f.Tick switch { 12=>-56,13=>-22,26=>-16,27=>-53,_=>8 };
            int mid = width/2;
            Color accent=Rgb(f.Accent);
            for (int i=0;i<11;i++)
            {
                int inset = Math.Min(i,10-i)*4;
                Box(x+inset,y+i*8,w-inset*2,8,Ink);
                Box(x+inset+4,y+i*8,4,8,accent);
                Box(x+w-inset-8,y+i*8,4,8,accent);
            }
            Box(x+12,y+3,w-24,2,Gold);
            Box(x+12,y+83,w-24,2,Gold);
            Box(x+24,y+8,w-48,72,Plum);
            Box(x+28,y+11,w-56,66,Ink);
            int badge = x+56;
            Box(badge-22,y+22,44,44,Scarlet);

            for (int i=0;i<4;i++)
                Text((f.IsNight ? NightRaid.Badge(f.CurrentWave.Kind) : f.IsWave ? "道中遭遇" : f.Card.RecalledFrom.HasValue ? "心眼想起" : "符卡宣言")[i].ToString(),title,Paper,badge-20+(i%2)*20,y+23+i/2*20,20,20);
            int c = x+w-56;
            var pivot = new Point(c,y+44);
            for (int i=0; i<8; i++)
            {
                float a = MathF.Tau*i/8;
                Line(Offset(pivot,22,a),Offset(pivot,22,a+MathF.PI*.75f),accent,2);
            }
            Spark(pivot,12,Gold);
            string heading = f.IsNight ? f.CurrentWave.Epithet+"  ·  Lunatic" : f.IsWave ? $"{f.Card.Route!.Place}  ·  Lunatic" : f.Card.RecalledFrom is int from
                ? $"古明地觉  ·  {Roster.Names[from]}的记忆  ·  {f.Card.Tier}"
                : $"{Roster.Names[f.CasterId]}  ·  {f.Card.Tier}";
            int names = Math.Clamp(heading.Length*8+14,90,w/2-114);
            for (int side=-1;side<=1;side+=2)
            {
                int a = mid+side*names;
                int b = mid+side*(w/2-101);
                Line(new(a,y+27),new(b,y+27),Gold);
                Spark(new(a,y+27),4,accent);
                Spark(new(b,y+27),4,Gold);
            }
            using var caption = new Font("Microsoft YaHei UI",18,FontStyle.Bold,GraphicsUnit.Pixel);
            using var main = new Font("Microsoft YaHei UI",30,FontStyle.Bold,GraphicsUnit.Pixel);
            Fitted(heading,caption,Gold,mid-names+4,y+12,names*2-8,27);
            Fitted(f.IsNight ? f.NightLabel : f.IsWave ? f.SectionName : f.CardName,main,White,x+82,y+34,w-164,44);
        }

        public void Banner(PlayField field, int width, int left, bool result, Color tone)
        {
            int grazes = 0, hits = 0, clean = 0;
            PlayRunner? best = null;
            foreach (var runner in field.Runners)
            {
                grazes += runner.Grazes;
                hits += runner.Hits;
                if (runner.Hits == 0) clean++;
                if (best == null || runner.Grazes > best.Grazes) best = runner;
            }
            int w = Math.Clamp(width - 12, 315, 436), x = (width - w) / 2;
            Box(x + 5, 4, w - 10, 56, Ink);
            Box(x, 9, w, 46, Ink);
            Box(x + 4, 8, w - 8, 25, Paper);
            Box(x + 4, 8, 28, 25, Scarlet);
            Box(x + w - 77, 8, 73, 25, result ? Mint : Gold);
            for (int i = 0; i < 2; i++)
            {
                int u = i == 0 ? x : x + w - 1;
                Box(u - 1, 21, 3, 34, Ink);
                Box(u, 28, 1, 29, Gold);
                Box(u - 2, 50, 5, 7, Scarlet);
                Spark(new(u, 20), 5, tone);
            }
            string heading = field.IsNight ? field.SectionName+" · "+field.CurrentWave.Place : field.IsWave ? field.SectionName : $"{Roster.Names[field.CasterId].Split('·')[0]}  {field.CardName}";
            if (result)
                heading = field.IsNight ? $"反击成功 {field.NightWins}/{field.Card.Route!.Parts.Length} 场　·　命中 {field.NightTotal} 次" : best != null && best.Grazes > 0
                    ? $"擦弹最多   {Roster.Names[best.Id]} · {best.Grazes} 次"
                    : field.IsWave ? $"道中通过  ·  击破 {field.Defeated} 体" : $"{Roster.Names[field.CasterId]}  收起了符卡";
            Text(result ? "报" : field.IsWorld ? "战" : field.IsNight ? "夜" : field.IsWave ? "道" : "符", title, White, x + 4, 8, 28, 25);
            Fitted(heading, title, Ink, x + 32, 8, w - 109, 25);
            Text($"{left / 10f:0.0} s", title, Ink, x + w - 77, 8, 73, 25);
            int split = w / 4;
            Text($"擦弹 {grazes}", small, Mint, x, 33, split, 21);
            Text($"中弹 {hits}", small, Gold, x + split, 33, split, 21);
            Fitted(result ? $"无伤过关  {clean} / {field.Runners.Count} 人" : field.IsNight ? field.NightStatus+"　·　Ctrl Alt P" : field.IsWave && field.CurrentWave.Kind==WaveKind.Ota ? "钻过星链　·　Ctrl Alt P 收场" :
                field.IsWave && field.CurrentWave.Kind!=WaveKind.Meteor ? $"击破 {field.Defeated}　·　Ctrl Alt P 收场" : "Ctrl + Alt + P  关闭玩闹",
                small, Paper, x + split * 2, 33, w - split * 2, 21);
            int remaining = (w - 12) * left / Math.Max(1, field.Duration);
            if (remaining > 0) Box(x + 6, 55, remaining, 2, result ? Mint : tone);
        }
    }
}
