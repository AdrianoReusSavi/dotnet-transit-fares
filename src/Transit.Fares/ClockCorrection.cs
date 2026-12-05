namespace Transit.Fares;

public sealed record DeviceTap(long Seq, DateTimeOffset DeviceTime);

public static class ClockCorrection
{
    public static TimeSpan Offset(DateTimeOffset sentAt, DateTimeOffset receivedAt)
        => receivedAt - sentAt;

    public static DateTimeOffset Correct(DateTimeOffset deviceTime, TimeSpan offset)
        => deviceTime + offset;

    public static IReadOnlyList<long> FindBackwardJumps(IEnumerable<DeviceTap> taps)
    {
        var orderedTaps = taps.OrderBy(t => t.Seq).ToList();

        return [.. orderedTaps
            .Zip(orderedTaps.Skip(1))
            .Where(pair => pair.Second.DeviceTime < pair.First.DeviceTime)
            .Select(pair => pair.Second.Seq)];
    }
}