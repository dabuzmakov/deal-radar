using System.Net;
using DealRadar.App.Domain;

namespace DealRadar.App.Polling;

public record ProductResponse(
    ProductRequest Request,
    Offer? Offer,
    string? Error,
    HttpStatusCode? StatusCode = null);
