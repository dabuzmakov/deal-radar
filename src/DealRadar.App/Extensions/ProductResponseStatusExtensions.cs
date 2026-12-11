using System.Net;
using DealRadar.App.Polling;

namespace DealRadar.App.Extensions;

public static class ProductResponseStatusExtensions
{
    public static string GetName(this ProductResponseStatus status,
        HttpStatusCode? httpStatusCode = null)
        => status switch
        {
            ProductResponseStatus.Success => "OK",
            ProductResponseStatus.NoOffer => "no offer",
            ProductResponseStatus.Timeout => "timeout",
            ProductResponseStatus.HttpError => httpStatusCode is { } code
                ? $"HTTP {(int)code}"
                : "HTTP error",
            ProductResponseStatus.RequestError => "request error",
            ProductResponseStatus.InvalidResponse => "invalid response",
            ProductResponseStatus.Error => "error",
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
        };
}
