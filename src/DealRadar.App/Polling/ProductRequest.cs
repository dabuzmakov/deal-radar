using DealRadar.App.Domain;

namespace DealRadar.App.Polling;

public record ProductRequest(
    Product Product,
    Provider Provider,
    RequestOptions Options);
