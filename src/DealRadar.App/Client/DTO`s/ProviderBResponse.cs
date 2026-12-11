namespace DealRadar.App.Client.DTO_s;

public record ProviderBResponse(
    IReadOnlyList<ProviderBItem>? Items);

public record ProviderBItem(
    string? Name,
    ProviderBCost? Cost,
    ProviderBShipping? Shipping,
    bool? Available,
    string? Url);

public record ProviderBCost(
    long? Amount,
    string? CurrencyCode);

public record ProviderBShipping(
    int? Days);
