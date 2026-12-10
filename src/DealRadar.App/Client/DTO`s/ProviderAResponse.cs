namespace DealRadar.App.Client.DTO_s;

public record ProviderAResponse(
    long? Price,
    string? Currency,
    int? DeliveryDays,
    bool? InStock,
    string? Link,
    string? Title);
