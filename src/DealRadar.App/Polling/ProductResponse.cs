using System.Net;
using DealRadar.App.Domain;

namespace DealRadar.App.Polling;

public record ProductResponse(
    ProductRequest Request,
    Offer? Offer,
    string? Error,
    HttpStatusCode? StatusCode = null)
{
    public ProductResponseStatus Status { get; init; } = Error is not null
        ? ProductResponseStatus.Error
        : Offer is null
            ? ProductResponseStatus.NoOffer
            : ProductResponseStatus.Success;
}
