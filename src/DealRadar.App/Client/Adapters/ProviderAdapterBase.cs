using System.Text.Json;
using DealRadar.App.Domain;
using DealRadar.App.Polling;

namespace DealRadar.App.Client.Adapters;

public abstract class ProviderAdapterBase<TResponse> : IProviderAdapter
{
    private static readonly JsonSerializerOptions DefaultSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly OfferValidator _offerValidator;

    protected ProviderAdapterBase(OfferValidator offerValidator)
    {
        _offerValidator = offerValidator;
    }

    public abstract string ProviderId { get; }

    protected virtual JsonSerializerOptions SerializerOptions => DefaultSerializerOptions;

    public HttpRequestMessage CreateRequest(ProductRequest request)
    {
        var uriBuilder = new UriBuilder(request.Provider.Url);
        var productQuery = $"product={Uri.EscapeDataString(request.Product.Id)}";
        var existingQuery = uriBuilder.Query.TrimStart('?');
        uriBuilder.Query = string.IsNullOrEmpty(existingQuery)
            ? productQuery
            : $"{existingQuery}&{productQuery}";

        return new HttpRequestMessage(HttpMethod.Get, uriBuilder.Uri);
    }

    public Offer? ParseResponse(ProductRequest request, string content)
    {
        var response = JsonSerializer.Deserialize<TResponse>(content, SerializerOptions)
            ?? throw new JsonException("Ответ провайдера не должен быть null.");

        var offer = MapResponse(request, response);

        if (offer is not null)
        {
            _offerValidator.Validate(offer);
        }

        return offer;
    }

    protected abstract Offer? MapResponse(ProductRequest request, TResponse response);
}
