namespace Transit.Simulator.Tests;

public class CityBuilderTests
{
    private static readonly SimulationOptions Options = new()
    {
        Lines = 5,
        BusesPerLine = 3,
        Cards = 7,
        Year2000Device = false,
    };

    [Fact]
    public void Build_Creates_Buses_For_Every_Line()
    {
        var city = CityBuilder.Build(Options, new Random(1));

        Assert.Equal([101, 102, 103, 104, 105], city.Lines);
        Assert.Equal(15, city.Buses.Count);
        Assert.Equal([3, 3, 3, 3, 3], city.Buses.GroupBy(bus => bus.Line).Select(group => group.Count()));
        Assert.Distinct(city.Buses.Select(bus => bus.DeviceId));
    }

    [Fact]
    public void Build_Creates_Cards()
    {
        var city = CityBuilder.Build(Options, new Random(1));
        var cards = city.Cards;

        Assert.Equal("CARD-00001", cards[0]);
        Assert.Distinct(cards);
        Assert.Equal(7, cards.Count);
    }

    [Fact]
    public void Build_Clock_Errors_Stay_Within_Limit()
    {
        var options = Options with { Lines = 20, BusesPerLine = 10 };

        var city = CityBuilder.Build(options, new Random(1));
        var errors = city.Buses.Select(bus => bus.ClockError);

        Assert.All(errors, error
            => Assert.InRange(error, -options.MaxClockError, options.MaxClockError));
        Assert.Contains(errors, error => error < TimeSpan.Zero);
        Assert.Contains(errors, error => error > TimeSpan.Zero);
    }

    [Fact]
    public void Build_Year2000_Device_Clock_Shows_Year_2000_At_Day_Start()
    {
        var options = Options with { Year2000Device = true };

        var city = CityBuilder.Build(options, new Random(1));

        var bus = Assert.Single(city.Buses, candidate => candidate.ClockError.Duration() > options.MaxClockError);

        Assert.Equal(CityBuilder.Year2000, options.DayStart.Add(bus.ClockError));
    }

    [Fact]
    public void Build_Fewer_Lines_Than_A_Trip_Needs_Throws()
    {
        var options = Options with { Lines = CityBuilder.MinLines - 1 };

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CityBuilder.Build(options, new Random(1)));
    }
}