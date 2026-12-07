namespace DealRadar.App.Domain;

public record Offer(
    string ProductId,
    string ProviderId,
    string Title,
    Money Price,
    int DeliveryDays,
    bool InStock,
    string Url);
