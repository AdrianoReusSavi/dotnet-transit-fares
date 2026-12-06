namespace Transit.Simulator;

public sealed record Bus(string DeviceId, int Line, TimeSpan ClockError);

public sealed record City(IReadOnlyList<int> Lines, IReadOnlyList<Bus> Buses, IReadOnlyList<string> Cards);

public static class CityBuilder
{
    public const int MinLines = 4;
    public static readonly DateTimeOffset Year2000 = new(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public static City Build(SimulationOptions options, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(options.Lines, MinLines);

        ArgumentOutOfRangeException.ThrowIfLessThan(options.BusesPerLine, 1);

        var lines = Enumerable.Range(101, options.Lines).ToList();

        var buses = lines
            .SelectMany(line => Enumerable.Range(1, options.BusesPerLine)
                .Select(number => new Bus(
                    $"BUS-{line}-{number}",
                    line,
                    random.Between(-options.MaxClockError, options.MaxClockError))))
            .ToList();

        if (options.Year2000Device)
            buses[0] = buses[0] with { ClockError = Year2000 - options.DayStart };

        var cards = Enumerable.Range(1, options.Cards).Select(number => $"CARD-{number:D5}").ToList();

        return new City(lines, buses, cards);
    }
}