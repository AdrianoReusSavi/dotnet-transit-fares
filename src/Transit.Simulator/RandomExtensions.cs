namespace Transit.Simulator;

internal static class RandomExtensions
{
    public static TimeSpan Between(this Random random, TimeSpan min, TimeSpan max)
    {
        var length = (long)(max - min).TotalSeconds;

        var range = TimeSpan.FromSeconds(random.NextInt64(0, length + 1));

        return min + range;
    }

    public static bool Chance(this Random random, double share)
        => random.NextDouble() < share;
}