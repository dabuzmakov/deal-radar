using System.Text.Json;
using DealRadar.App.Client.DTO_s;
using DealRadar.App.Domain;
using DealRadar.App.Polling;

namespace DealRadar.App.Client.Adapters;

public sealed class ProviderAAdapter : IProviderAdapter
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly OfferValidator _offerValidator;

    public ProviderAAdapter(OfferValidator offerValidator)
    {
        _offerValidator = offerValidator;
    }

    public string ProviderId => "provider-a";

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
        var response = JsonSerializer.Deserialize<ProviderAResponse>(content, SerializerOptions)
            ?? throw new JsonException("Ответ провайдера не должен быть null.");

        if (response.Title is null
            || response.Price is null
            || response.Currency is null
            || response.DeliveryDays is null
            || response.InStock is null
            || response.Link is null)
        {
            throw new FormatException("Ответ provider-a не содержит обязательные поля оффера.");
        }

        var offer = new Offer(
            request.Product.Id,
            request.Provider.Id,
            response.Title,
            new Money(response.Price.Value, response.Currency),
            response.DeliveryDays.Value,
            response.InStock.Value,
            response.Link);

        _offerValidator.Validate(offer);
        return offer;
    }
}
