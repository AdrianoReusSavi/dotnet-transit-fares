namespace Transit.Simulator;

public sealed record SimulationOptions
{
    public int Seed { get; init; } = 42;
    public DateOnly Day { get; init; } = new(2026, 11, 23);
    public int Lines { get; init; } = 20;
    public int BusesPerLine { get; init; } = 3;
    public int Cards { get; init; } = 1000;
    public double LowBalanceShare { get; init; } = 0.1;
    public double MiddayTopUpShare { get; init; } = 0.1;
    public TimeSpan MaxClockError { get; init; } = TimeSpan.FromMinutes(15);
    public bool Year2000Device { get; init; } = true;
    public double ResendShare { get; init; } = 0.1;
    public double ReassembleShare { get; init; } = 0.05;
    public double DelayedShare { get; init; } = 0.02;

    public DateTimeOffset DayStart
        => new(Day.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
}