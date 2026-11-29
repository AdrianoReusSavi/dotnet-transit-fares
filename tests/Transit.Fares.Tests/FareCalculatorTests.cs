using static Transit.Fares.Tests.TestTaps;

namespace Transit.Fares.Tests;

public class FareCalculatorTests
{
    private static long[] Fares(params Tap[] taps)
        => [.. FareCalculator.Price(taps).Select(p => p.FareCents)];

    [Fact]
    public void Price_No_Taps_Returns_Empty()
    {
        var price = Fares([]);

        Assert.Empty(price);
    }

    [Fact]
    public void Price_Single_Tap_Is_Full_Fare()
    {
        var price = Fares([Tap(At(8, 0), 10)]);

        Assert.Equal([500], price);
    }

    [Fact]
    public void Price_Tap_On_Another_Line_Within_Window_Is_Free()
    {
        var price = Fares([
            Tap(At(8, 0), 10),
            Tap(At(8, 40), 20)]);

        Assert.Equal([500, 0], price);
    }

    [Fact]
    public void Price_Tap_Exactly_At_120_Minutes_Integrates()
    {
        var price = Fares([
            Tap(At(8, 0), 10),
            Tap(At(10, 0), 20)]);

        Assert.Equal([500, 0], price);
    }

    [Fact]
    public void Price_Tap_After_120_Minutes_Opens_New_Journey()
    {
        var price = Fares([
            Tap(At(8, 0), 10),
            Tap(At(10, 0, 1), 20)]);

        Assert.Equal([500, 500], price);
    }

    [Fact]
    public void Price_Window_Counts_From_Journey_Start_Not_From_Last_Tap()
    {
        var price = Fares([
            Tap(At(8, 0), 10),
            Tap(At(9, 30), 20),
            Tap(At(10, 10), 30)]);

        Assert.Equal([500, 0, 500], price);
    }

    [Fact]
    public void Price_Opening_Line_Again_Is_Full_Fare()
    {
        var price = Fares([
            Tap(At(8, 0), 10),
            Tap(At(8, 30), 10)]);

        Assert.Equal([500, 500], price);
    }

    [Fact]
    public void Price_Integration_Line_Again_Is_Full_Fare()
    {
        var price = Fares([
            Tap(At(8, 0), 10),
            Tap(At(8, 20), 20),
            Tap(At(8, 40), 20)]);

        Assert.Equal([500, 0, 500], price);
    }

    [Fact]
    public void Price_Third_Integration_Is_Full_Fare()
    {
        var price = Fares([
            Tap(At(8, 0), 10),
            Tap(At(8, 40), 20),
            Tap(At(9, 10), 30),
            Tap(At(9, 30), 40)]);

        Assert.Equal([500, 0, 0, 500], price);
    }

    [Fact]
    public void Price_New_Journey_Resets_Integrations_And_Lines()
    {
        var price = Fares([
            Tap(At(8, 0), 10),
            Tap(At(8, 10), 20),
            Tap(At(8, 20), 30),
            Tap(At(8, 30), 10),
            Tap(At(8, 40), 20),
            Tap(At(8, 50), 30)]);

        Assert.Equal([500, 0, 0, 500, 0, 0], price);
    }

    [Fact]
    public void Price_Orders_Taps_By_Time()
    {
        var first = Tap(At(8, 0), 10, seq: 2);
        var second = Tap(At(8, 40), 20, seq: 1);

        var price = FareCalculator.Price([second, first]);

        Assert.Equal([first, second], price.Select(p => p.Tap));
        Assert.Equal([500, 0], price.Select(p => p.FareCents));
    }

    [Fact]
    public void Price_Same_Time_Orders_By_Device()
    {
        var fromA = Tap(At(8, 0), 10, "BUS-A", 2);
        var fromB = Tap(At(8, 0), 20, "BUS-B", 1);

        var price = FareCalculator.Price([fromB, fromA]);

        Assert.Equal([fromA, fromB], price.Select(p => p.Tap));
    }

    [Fact]
    public void Price_Same_Time_And_Device_Orders_By_Seq()
    {
        var earlier = Tap(At(8, 0), 10, "BUS-A", 7);
        var later = Tap(At(8, 0), 20, "BUS-A", 8);

        var price = FareCalculator.Price([later, earlier]);

        Assert.Equal([earlier, later], price.Select(p => p.Tap));
    }

    [Fact]
    public void Price_Late_Tap_Is_Full_Fare_And_Does_Not_Use_An_Integration()
    {
        var price = Fares([
            Tap(At(8, 0), 10),
            Tap(At(8, 20), 20, late: true),
            Tap(At(8, 30), 30),
            Tap(At(8, 40), 40)]);

        Assert.Equal([500, 500, 0, 0], price);
    }

    [Fact]
    public void Price_Late_Tap_Does_Not_Open_A_Journey()
    {
        var price = Fares([
            Tap(At(7, 50), 5, late: true),
            Tap(At(8, 0), 10)]);

        Assert.Equal([500, 500], price);
    }

    [Fact]
    public void Price_New_Journey_Window_Counts_From_New_Start()
    {
        var price = Fares([
            Tap(At(8, 0), 10),
            Tap(At(10, 10), 20),
            Tap(At(11, 0), 30)]);

        Assert.Equal([500, 500, 0], price);
    }
}