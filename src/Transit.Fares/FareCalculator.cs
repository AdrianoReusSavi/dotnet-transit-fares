namespace Transit.Fares;

public sealed record PricedTap(Tap Tap, long FareCents);

public static class FareCalculator
{
    public static IReadOnlyList<PricedTap> Price(IEnumerable<Tap> taps)
    {
        var ordered = taps
            .OrderBy(tap => tap.Time)
            .ThenBy(tap => tap.Id.DeviceId, StringComparer.Ordinal)
            .ThenBy(tap => tap.Id.Seq);

        DateTimeOffset? journeyStart = null;
        var integrations = 0;
        var linesUsed = new HashSet<int>();

        var result = new List<PricedTap>();

        foreach (var tap in ordered)
        {
            if (tap.Late)
            {
                result.Add(new PricedTap(tap, FareRules.FullFareCents));
                continue;
            }

            if (journeyStart is { } start
                && tap.Time - start <= FareRules.IntegrationWindow
                && integrations < FareRules.MaxIntegrations
                && !linesUsed.Contains(tap.Line))
            {
                result.Add(new PricedTap(tap, 0));

                integrations++;
                linesUsed.Add(tap.Line);
            }
            else
            {
                result.Add(new PricedTap(tap, FareRules.FullFareCents));

                journeyStart = tap.Time;
                integrations = 0;
                linesUsed = [tap.Line];
            }
        }

        return result;
    }
}