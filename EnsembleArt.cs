// Shared props for the reading club, the tea break and their two duets.
// The doll crosses between actors on the same 2 px grid as the figures.
static partial class StageArt
{
    sealed partial class Ink
    {
        static readonly string[] Cover = [
            ".dddddddddd", "drRRRRRRRrd", "drRgggggRrd", "drRgRwgRgRd", "drRgggggRrd",
            "drRRRRRRRrd", "drrrrrrrrrd", "dsswwwwwwsd", ".dddddddddd"
        ];
        void Grimoire(int x, int y, int reveal = 9) =>
            Stamp(x - 5, y - 4, reveal == 9 ? Cover : Cover[..reveal]);

        void EnsembleProp(Accent a)
        {
            switch (a)
            {
                case Accent.Notes:
                    Stamp(-6, 2, "ddddddddddddd","dwwwwwwwwwwsd","dsbbbbbbbwwsd","dwwwwwwwwwwsd",
                        "dsbbbbwwwwwsd","dwwwwwwwwwwsd","dwwwwwwwwwwsd","daaaaaaaaaaad","drrrrrrrrrrrd",".ddddddddddd");
                    int nib = f < 6 ? f - 4 : -4;
                    Line(-4, 8, Math.Max(-4, nib), 8, Iris);
                    Stamp(nib, f < 6 ? 0 : -1, ".....bbv","....bwiiv","...bwiib","..bwiib",
                        ".bwiiv",".bicv",".gb","g","b");
                    break;
                case Accent.Stow:
                    // Follow the rim of the hat, leaving the eyes clear.
                    ReadOnlySpan<int> sx = [10,15,18,20,19,16,12,8,5];
                    ReadOnlySpan<int> sy = [8,5,0,-7,-14,-18,-21,-21,-20];
                    Grimoire(sx[f], sy[f], Math.Min(9, 25 - 3 * f));
                    if (f > 4) Star(4,-22, f - 5, Gold);
                    break;
                case Accent.Fetch:
                case Accent.Retrieve:
                case Accent.HandBack:
                    CarryBook(a);
                    break;
                case Accent.Seal:
                    RecallBook();
                    break;
                case Accent.Fluster:
                    int drop = -14 + f * f / 5;
                    Stamp(-17,drop,"..b","..ib",".biib",".biwb","bcwicb","bciicb",".bccb","..bb");
                    Line(17,-9,20 + f % 2,-12,Gold);
                    Line(19,-6,23,-7,Amber);
                    break;
                case Accent.Leaves:
                    for (int j=0; j<3; j++)
                    {
                        int t = (f + 2 * j) % 6;
                        int x = 16 + R(6 * Sin(60 * t + j * 90)), y = -27 + t * 8;
                        Stamp(x,y,"....o","..oggo",".ogRRo","oRrro",".oo");
                        Dot(x,y+4,Gold);
                    }
                    break;
                case Accent.TeaTray:
                    int bob = R(Sin(f * 45));
                    Stamp(5,8+bob,"ddggggggggggggggggggdd",".bgwwwwwwwwwwwwwwwwgb.","...bbbbbbbbbbbbbbbb...");
                    for (int i=0; i<3; i++)
                        Stamp(6+7*i,4+bob, "bggggb","bwoowba",".bwwba","..bb");
                    Star(27,4+bob,1+f%2,Gold);
                    break;
                case Accent.Sip:
                    TeaCup();
                    break;
                case Accent.BatThought:
                case Accent.ButterflyThought:
                case Accent.PotionThought:
                    ThinkingOf(a);
                    break;
                case Accent.Sigh:
                    int breath = 8 + f * 3 / 2, rise = 1 - f * f / 6;
                    if (f < 4) Line(8 + f * 2, rise, breath + 2, rise, Ice);
                    if (f < 5)
                        Stamp(breath, rise - 4, "...aaa","..awwwa..a",".awwwwwaawa","awwwwwwwwwa",
                            "awwwwwwwwaa",".aiiiiiiia","..aaaaaaa");
                    else
                    {
                        Stamp(breath + f - 3, rise - 5, ".aa","awwa",".aa");
                        Dot(breath, rise, Ice);
                    }
                    break;
                case Accent.Smile:
                    int h = -14 - f * 3 / 2;
                    if (f is 0 or > 7) Stamp(13, h, "r.r","rRr",".r.");
                    else Stamp(12, h, ".rr.rr.","rRwrRRr","rRRRRRr",".rRRRr.","..rRr..","...r...");
                    Star(-16, -10 - (f + 3) % 6, 1 + f % 2, Gold);
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(a));
            }
        }

        void CarryBook(Accent a)
        {
            bool returning = a == Accent.HandBack;
            double t = f / (Props.Count(a) - 1.0);
            double ease = (1 - Cos(t * 180)) / 2;
            // The last leg starts on Alice's overlay. Earlier legs are relative
            // to Marisa, right of Alice by exactly 48 logical pixels.
            var (start, end, bottom, top, lift) = a switch
            {
                Accent.Fetch => (-40, -4, 1, -24, 5),
                Accent.Retrieve => (-4, -33, -24, -7, 5),
                _ => (15, -33, -7, -3, 20)
            };
            int x = R(start + (end - start) * ease);
            int y = R(bottom + (top - bottom) * ease - lift * Sin(t * 180));
            if (returning)
            {
                // Go above Alice's head. Never drag the strings across her face.
                if (x is > -11 and < 11) y = -26;
                Star(x + 8, y + 1, f % 3, Ice);
                Star(x + 12, y, (f + 1) % 2, Silk);
            }
            else
            {
                Line(-43, 3, x - 3, y - 5, Ice);
                Line(-41, 3, x + 3, y - 5, Silk);
            }
            SpringToken(13, x, y);
            if (a != Accent.Fetch)
                Grimoire(x, y + 8, returning ? 9 : Math.Min(9, 3 * f + 2));
            if (f % 3 != 1) Star(x + 7, y + 3, 1 + f % 2, Gold);
        }

        void RecallBook()
        {
            // Patchouli pulls the runaway volume back in an arc, then closes the clasp.
            double t = Math.Min(1, f / 11.0);
            int x = R(10 + 8 * Sin(360 * t) - 42 * t * t);
            int y = R(8 - 31 * Sin(180 * t) - 4 * t);
            Arc(x, y, 9, 6, 20 * f, 300 + 20 * f, Lilac);
            Arc(x, y, 9, 6, 10 + 20 * f, 270 + 20 * f, Cream, 20);
            Grimoire(x, y);
            if (f < 11) Star(x + 7, y - 3, 1 + f % 3, Pink);
            else
            {
                Stamp(x - 3, y - 6 + Math.Min(2, f - 11), "..bbb",".bgwgb",".bg.gb","bgggggb",
                    "bgwwggb","bggdggb","bgddggb",".bbbbb");
                if (f >= 13) Star(x+6, y-4, 16-f, Gold);
            }
        }

        void TeaCup()
        {
            int lift = Math.Min(4, Math.Min(f, 13 - f));
            int x = 1, y = 5 - lift;
            Stamp(x - 5, y, ".bbbbbbbb.", "bggggggggb", "bwroooorwbbb", "bwwwwiiaabwib",
                ".bwiiiiiab.bb",".bagggggabbb","..baaaabb","bgggggggggb",".baaaaaaab");
            for (int j=0; j<2; j++)
            {
                int t = (f + j * 3) % 6;
                int u = x + 5 + j * 3 + R(Sin(60 * t));
                Line(u,y - 1 - t, u+1,y - 2 - t, t < 4 ? White : Ice);
                Dot(u, y - 3 - t, Silk);
            }
        }

        void ThinkingOf(Accent a)
        {
            // A glimpse of each employer, without a speech window or text.
            int x = 20, y = -19 - Math.Min(3, f);
            Disk(x,y,9,Velvet);
            Disk(x,y,8,White);
            Disk(x,y,7,a == Accent.BatThought ? 0xffeedf : Iris);
            Disk(x-6,y+8,2,Velvet); Disk(x-6,y+8,1,White);
            Dot(x-9,y+10,White);
            if (a == Accent.BatThought)
                Stamp(x-7,y-3,"..bbb.....bbb.",".bppbb...bbppb","bpppbb.b.bbpppb","bppbbbbbbbbpppb",
                    "bb..bbbrbbb..bb","b....bbbbb....b","......bbb");
            else if (a == Accent.ButterflyThought) SpringToken(19,x,y);
            else Bottle(x,y,Mint);
        }
    }
}
