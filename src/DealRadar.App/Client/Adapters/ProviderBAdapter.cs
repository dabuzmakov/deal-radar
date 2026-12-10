using System.Text.Json;
using DealRadar.App.Client.DTO_s;
using DealRadar.App.Domain;
using DealRadar.App.Polling;

namespace DealRadar.App.Client.Adapters;

public sealed class ProviderBAdapter : IProviderAdapter
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly OfferValidator _offerValidator;

    public ProviderBAdapter(OfferValidator offerValidator)
    {
        _offerValidator = offerValidator;
    }

    public string ProviderId => "provider-b";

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
        var response = JsonSerializer.Deserialize<ProviderBResponse>(content, SerializerOptions)
            ?? throw new JsonException("Ответ провайдера не должен быть null.");

        if (response.Items is null)
        {
            throw new FormatException("Ответ provider-b не содержит поле items.");
        }

        if (response.Items.Count == 0)
        {
            return null;
        }

        var item = response.Items[0]
            ?? throw new FormatException("Ответ provider-b содержит null item.");

        if (item.Name is null
            || item.Cost?.Amount is null
            || item.Cost.CurrencyCode is null
            || item.Shipping?.Days is null
            || item.Available is null
            || item.Url is null)
        {
            throw new FormatException("Ответ provider-b не содержит обязательные поля оффера.");
        }

        var offer = new Offer(
            request.Product.Id,
            request.Provider.Id,
            item.Name,
            new Money(item.Cost.Amount.Value, item.Cost.CurrencyCode),
            item.Shipping.Days.Value,
            item.Available.Value,
            item.Url);

        _offerValidator.Validate(offer);
        return offer;
    }
}
