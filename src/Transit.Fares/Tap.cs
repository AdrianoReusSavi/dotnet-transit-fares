namespace Transit.Fares;

public readonly record struct TapId(string DeviceId, long Seq);

public sealed record Tap(TapId Id, DateTimeOffset Time, int Line, bool Late = false);