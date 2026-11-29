namespace Transit.Fares;

public static class FareRules
{
    public const long FullFareCents = 500;
    public const int MaxIntegrations = 2;
    public static readonly TimeSpan IntegrationWindow = TimeSpan.FromMinutes(120);
    public static readonly TimeSpan LateTapCutoff = TimeSpan.FromDays(7);

    public static bool IsLate(DateTimeOffset tappedAt, DateTimeOffset receivedAt)
        => receivedAt - tappedAt > LateTapCutoff;
}