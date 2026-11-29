using static Transit.Fares.Tests.TestTaps;

namespace Transit.Fares.Tests;

public class FareRecalculatorTests
{
    [Fact]
    public void Recalculate_New_Taps_Get_Fare_Entries_Including_Free_Ones()
    {
        var first = Tap(At(8, 0), 10);
        var second = Tap(At(8, 40), 20);

        var entries = FareRecalculator.Recalculate([
            new(first, null),
            new(second, null)]);

        Assert.Equal(
            [new FareEntry(first.Id, FareEntryKind.Fare, 500), new FareEntry(second.Id, FareEntryKind.Fare, 0)],
            entries);
    }

    [Fact]
    public void Recalculate_Taps_Already_Charged_Correctly_Returns_No_Entries()
    {
        Assert.Empty(FareRecalculator.Recalculate([
            new(Tap(At(8, 0), 10), 500),
            new(Tap(At(8, 40), 20), 0)]));
    }

    [Fact]
    public void Recalculate_Late_Tap_At_0750_Adjusts_Following_Taps()
    {
        var t0800 = Tap(At(8, 0), 10);
        var t0840 = Tap(At(8, 40), 20);
        var t0910 = Tap(At(9, 10), 30);
        var t0930 = Tap(At(9, 30), 40);
        var t0750 = Tap(At(7, 50), 5);

        var entries = FareRecalculator.Recalculate([
            new(t0800, 500),
            new(t0840, 0),
            new(t0910, 0),
            new(t0930, 500),
            new(t0750, null)]);

        Assert.Equal([
            new FareEntry(t0750.Id, FareEntryKind.Fare, 500),
            new FareEntry(t0800.Id, FareEntryKind.FareAdjustment, -500),
            new FareEntry(t0910.Id, FareEntryKind.FareAdjustment, 500),
            new FareEntry(t0930.Id, FareEntryKind.FareAdjustment, -500)],
            entries);
        Assert.Equal(0, entries.Sum(s => s.AmountCents));
    }

    [Fact]
    public void Recalculate_After_Applying_Entries_Returns_No_Entries()
    {
        var t0800 = Tap(At(8, 0), 10);
        var t0840 = Tap(At(8, 40), 20);
        var t0910 = Tap(At(9, 10), 30);
        var t0930 = Tap(At(9, 30), 40);
        var t0750 = Tap(At(7, 50), 5);

        ChargedTap[] taps = [
            new(t0800, 500),
            new(t0840, 0),
            new(t0910, 0),
            new(t0930, 500),
            new(t0750, null)];

        var entries = FareRecalculator.Recalculate(taps);

        var applied = taps
            .Select(t => t with {
                ChargedCents = (t.ChargedCents ?? 0) + entries.Where(e => e.TapId == t.Tap.Id).Sum(e => e.AmountCents)
            })
            .ToList();

        Assert.Empty(FareRecalculator.Recalculate(applied));
    }
}