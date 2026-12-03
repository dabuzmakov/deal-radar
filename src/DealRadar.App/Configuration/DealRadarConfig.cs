using DealRadar.App.Domain;

namespace DealRadar.App.Configuration;

public record DealRadarConfig
{
    public required int TimeoutMs { get; init; }

    public required int RetryCount { get; init; }

    public required string Currency { get; init; }

    public required IReadOnlyList<Provider> Providers { get; init; }

    public required IReadOnlyList<Product> Products { get; init; }
}
