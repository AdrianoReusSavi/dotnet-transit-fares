namespace Transit.Fares;

public sealed record ChargedTap(Tap Tap, long? ChargedCents);

public enum FareEntryKind
{
    Fare,
    FareAdjustment,
}

public sealed record FareEntry(TapId TapId, FareEntryKind Kind, long AmountCents);

public static class FareRecalculator
{
    public static IReadOnlyList<FareEntry> Recalculate(IReadOnlyList<ChargedTap> taps)
    {
        var chargedById = taps.ToDictionary(t => t.Tap.Id, t => t.ChargedCents);

        var priced = FareCalculator.Price(taps.Select(t => t.Tap));

        var entries = new List<FareEntry>();

        foreach (var pricedTap in priced)
        {
            var fareCents = chargedById[pricedTap.Tap.Id];

            if (fareCents is null)
            {
                entries.Add(new FareEntry(pricedTap.Tap.Id, FareEntryKind.Fare, pricedTap.FareCents));

                continue;
            }

            if (fareCents != pricedTap.FareCents)
                entries.Add(new FareEntry(pricedTap.Tap.Id, FareEntryKind.FareAdjustment, pricedTap.FareCents - fareCents.Value));
        }

        return entries;
    }
}