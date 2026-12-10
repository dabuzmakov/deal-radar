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

        var item = response.Items[0];

        if (string.IsNullOrWhiteSpace(item.Name)
            || item.Cost?.Amount is null
            || string.IsNullOrWhiteSpace(item.Cost.CurrencyCode)
            || item.Shipping?.Days is null
            || item.Available is null
            || string.IsNullOrWhiteSpace(item.Url))
        {
            throw new FormatException("Ответ provider-b не содержит обязательные поля оффера.");
        }

        return new Offer(
            request.Product.Id,
            request.Provider.Id,
            item.Name,
            new Money(item.Cost.Amount.Value, item.Cost.CurrencyCode),
            item.Shipping.Days.Value,
            item.Available.Value,
            item.Url);
    }
}
