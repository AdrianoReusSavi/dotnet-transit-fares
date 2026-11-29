namespace Transit.Fares.Tests;

public class FareRulesTests
{
    private static readonly DateTimeOffset Tapped = new(2026, 11, 23, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void IsLate_Exactly_7_Days_Is_Not_Late()
    {
        var receivedAt = Tapped.AddDays(7);

        Assert.False(FareRules.IsLate(Tapped, receivedAt));
    }

    [Fact]
    public void IsLate_More_Than_7_Days_Is_Late()
    {
        var receivedAt = Tapped.AddDays(7).AddSeconds(1);

        Assert.True(FareRules.IsLate(Tapped, receivedAt));
    }
}