using DealRadar.App.Domain;
using DealRadar.App.Exceptions;

namespace DealRadar.App.Configuration;

public record DealRadarConfig
{
    public required int TimeoutMs { get; init; }

    public required int RetryCount { get; init; }

    public required string Currency { get; init; }

    public required IReadOnlyList<Provider> Providers { get; init; }

    public required IReadOnlyList<Product> Products { get; init; }

    public DealRadarConfig WithProduct(string? productId)
    {
        var product = Products.FirstOrDefault(
                p => string.Equals(p.Id, productId, StringComparison.Ordinal));

        if (product is null)
        {
            throw new UserInputException($"Товар не найден в конфигурации: {productId}");
        }

        return this with { Products = [product] };
    }
}
