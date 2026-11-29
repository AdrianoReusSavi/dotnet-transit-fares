namespace Transit.Fares.Tests;

internal static class TestTaps
{
    private static long _seq;

    public static DateTimeOffset At(int hour, int minute, int second = 0)
        => new(2026, 11, 23, hour, minute, second, TimeSpan.Zero);

    public static Tap Tap(DateTimeOffset time, int line, string device = "BUS-1", long? seq = null, bool late = false)
        => new(new TapId(device, seq ?? Interlocked.Increment(ref _seq)), time, line, late);
}