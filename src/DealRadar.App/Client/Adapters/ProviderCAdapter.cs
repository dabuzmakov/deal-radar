using System.Text.Json;
using DealRadar.App.Client.DTO_s;
using DealRadar.App.Domain;
using DealRadar.App.Polling;

namespace DealRadar.App.Client.Adapters;

public sealed class ProviderCAdapter : IProviderAdapter
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
    };

    private readonly OfferValidator _offerValidator;

    public ProviderCAdapter(OfferValidator offerValidator)
    {
        _offerValidator = offerValidator;
    }

    public string ProviderId => "provider-c";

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
        var response = JsonSerializer.Deserialize<ProviderCResponse>(content, SerializerOptions)
            ?? throw new JsonException("Ответ провайдера не должен быть null.");

        if (response.Offers is null)
        {
            throw new FormatException("Ответ provider-c не содержит поле offers.");
        }

        if (response.Offers.Count == 0)
        {
            return null;
        }

        var offer = response.Offers[0]
            ?? throw new FormatException("Ответ provider-c содержит null offer.");

        if (offer.Caption is null
            || offer.PriceRubMinor is null
            || offer.InStock is null
            || offer.DeliveryDays is null
            || offer.Deeplink is null)
        {
            throw new FormatException("Ответ provider-c не содержит обязательные поля оффера.");
        }

        var normalizedOffer = new Offer(
            request.Product.Id,
            request.Provider.Id,
            offer.Caption,
            new Money(offer.PriceRubMinor.Value, "RUB"),
            offer.DeliveryDays.Value,
            offer.InStock.Value,
            offer.Deeplink);

        _offerValidator.Validate(normalizedOffer);
        return normalizedOffer;
    }
}
