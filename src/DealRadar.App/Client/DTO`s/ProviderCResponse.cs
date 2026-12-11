namespace DealRadar.App.Client.DTO_s;

public record ProviderCResponse(
    IReadOnlyList<ProviderCOffer>? Offers);

public record ProviderCOffer(
    string? Caption,
    long? PriceRubMinor,
    bool? InStock,
    int? DeliveryDays,
    string? Deeplink);
