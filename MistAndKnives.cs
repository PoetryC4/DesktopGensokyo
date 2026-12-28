using System.Numerics;
using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // Moonlight Ray. Two symmetric arms close to +/-10 degrees, then fade.
    // The pearl rings keep travelling even after the moon goes dark.
    void Midboss(int t)
    {
        const int cycle = 46, warning = 4, sweep = 22, firing = 25;
        int age = t % cycle;
        if (age < warning + firing + 3)
        {
            const float initial = 3 * PI / 8, step = (initial - PI / 18) / sweep;
            int progress = Math.Clamp(age - warning - 1, 0, sweep);
            float gap = initial - step * progress;
            float closing = age > warning && progress < sweep ? step : 0;
            for (int side = -1; side <= 1; side += 2)
                Beam(source, Down + side * gap, -side * closing, 17 * scale,
                    age, warning, firing, moon:true);
        }
        if (t % 5 == 0)
            Ring(source, 48, phase + t / 5 * .043f, 22, Small, 1);
    }

    // Killing Doll. Stagger the spokes by launch time to draw a pinwheel.
    // Their common stop and release times are absolute within this volley.
    const int KnifePeriod=44, FreezeAt=14, ResumeAt=26;
    internal int ClockStop => Card.Figure==Figure.DollKnives && Tick-Release is >=0 and <3*KnifePeriod
        && (Tick-Release)%KnifePeriod is >=FreezeAt and <ResumeAt ? (Tick-Release)%KnifePeriod-FreezeAt : -1;
    void KillingDoll(int t)
    {
        const int period=KnifePeriod, freeze=FreezeAt, resume=ResumeAt;
        int volley = t / period, age = t % period;
        if (volley >= 3) return;
        // Freeze survivors too, without resetting their colour or direction.
        if (age==freeze)
            foreach (var knife in bullets) knife.HoldOlderThan(freeze,resume-freeze);
        if (age < 8)
        {
            for (int i = 0; i < 16; i++)
            for (int j = -1; j <= 1; j++)
            {
                float a = i * Tau / 16 + age * .061f + j * .037f;
                bool turn = (i + j + age) % 3 == 0;
                float next = a + 1.92f * Sin(phase + i * 2.71f + t * 4.63f + j);
                Fire(source, a, 24 + j, Knife, 0, waitAt:freeze-age, hold:resume-freeze,
                    then:turn ? Polar(next, 13 + i % 5) : null, releaseInk:turn ? 2 : -1);
            }

            // Only the straight, three-deep blue stream is aimed. The rest of
            // the clock is shared by all visitors, including its eight red hands.
            if (age is 0 or 3 or 6)
                foreach (var target in LockOn(volley))
                    for (int j = 0; j < 3; j++)
                        Fire(source, target.From(source), 20 + 2 * j, Knife, 0,
                            waitAt:freeze-age, hold:resume-freeze, target:target.Id);
        }

        if (age is >= 6 and < 12)
            for (int i = 0; i < 8; i++)
            for (int j = -1; j <= 1; j++)
            {
                float a = i * Tau / 8 + j * .043f;
                float turn = phase + t * 2.4f + i * 1.78f + j * .91f;
                Fire(source, a, 21, Knife, 1, waitAt:freeze-age, hold:resume-freeze,
                    then:Polar(turn, 12 + (i + age) % 5), releaseInk:2);
            }

        // During the time stop green knives appear between the stationary
        // spokes in successive rows. The whole formation restarts on one beat.
        const int focus = 3;
        if (age > freeze && age <= resume - focus)
        {
            int row = age - freeze;
            for (int i = 0; i < 16; i++)
            {
                float a = (i + .5f) * Tau / 16 + row * .061f;
                Vector2 p = source + Polar(a, (342 - 25 * row) * scale);
                if (p.X < 0 || p.Y < 0 || p.X > width || p.Y > height) continue;
                float b = a + 2.53f * Sin(phase + i * 2.37f + row * 4.08f);
                Fire(p, b, 13 + i % 4, Knife, 2, hold:resume-age, bloom:focus);
            }
        }
    }
}
