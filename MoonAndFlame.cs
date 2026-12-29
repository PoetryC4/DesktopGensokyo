using static System.MathF;
using static Shot;

internal sealed partial class PlayField
{
    // The rain has its own stream. Dodging and the number of guests must not
    // affect its density, or the next droplet in a replay.
    Random? moonRain;

    void SilentSelene(int t)
    {
        // Open from the upper crescent, extending the two horns downwards.
        // Keep each bearing constant so the cyan rice forms long dotted rays.
        const int spokes = 28;
        int pairs = Math.Min(spokes / 2, 6 + t / 10);
        for (int i = -pairs; i < pairs; i++)
        {
            float bearing = -Down + (i + .5f) * Tau / spokes;
            Fire(source + Polar(bearing, 40 * scale), bearing, 22, Rice, 0);
        }

        // Indigo moons hang in the upper third before condensing into rain.
        // Unlike the rays these descend vertically, without tracking a guest.
        moonRain ??= new Random(Seed);
        int count = compact ? 2 : 3;
        for (int i = 0; i < count; i++)
        {
            float x = .02f + .96f * moonRain.NextSingle();
            float y = .035f + .31f * moonRain.NextSingle();
            Fire(new(width * x, height * y), Down, 11 + 7 * moonRain.NextSingle(),
                Rice, 1, hold: 4, bloom: 4);
        }
    }

    void RoyalFlare(int t)
    {
        // The *emitters* sweep out spirals. Each leaves behind a strand of
        // parallel shots, so a glowing pinwheel opens into a moving polygon
        // and then crosses over itself. Reverse the sweep on the next sun.
        var sun = At(.5f, .5f);
        var (age, arms, speed, sweep) = t switch
        {
            < 48 => (t,      3, 16f,  .144f),
            < 96 => (t - 48, 4, 16f, -.144f),
            <120 => (t - 96, 5, 25f,  .212f),
            <162 => (t -120, 3, 16f, -.144f),
            _    => (t -162, 3, 19f,  .173f)
        };
        float heading = -.22f + (arms - 3) * .39f;

        // The third burst starts with a rapidly expanding solar rim.
        if (t == 96)
            for (int i = 0; i < 32; i++)
                Fire(sun, Tau * i / 32, 23, Medium, 0, bloom: 4);

        // Sample along the moving arc to avoid gaps at the outer tips.
        // All samples still advance in discrete 100 ms game ticks.
        int samples = Math.Clamp((int)Ceiling(age * Abs(sweep) * speed / 19), 1, 4);
        for (int arm = 0; arm < arms; arm++)
        {
            float course = heading + Tau * arm / arms;
            for (int j = 0; j < samples; j++)
            {
                float s = age + j / (float)samples;
                var p = sun + Polar(course + sweep * s, s * speed * scale);
                if (p.X < 0 || p.X > width || p.Y < 0 || p.Y > height) continue;
                Fire(p, course, speed, Medium, 0, hold: 4, bloom: 4);
            }
        }
    }
}
