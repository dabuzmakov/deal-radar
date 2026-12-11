using DealRadar.App.Domain;

namespace DealRadar.App.History;

public record PriceHistoryEntry(
    string ProductId,
    Money Price);
