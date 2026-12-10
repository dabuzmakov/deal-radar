using DealRadar.App.Client.Adapters;

namespace DealRadar.App.Client;

public record ClientConfig(
    IEnumerable<IProviderAdapter> Adapters,
    int RetryCount,
    int TimeoutMs);
