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

        if (string.IsNullOrWhiteSpace(response.Currency)
            || response.Price is null
            || response.DeliveryDays is null
            || response.InStock is null
            || string.IsNullOrWhiteSpace(response.Link)
            || string.IsNullOrWhiteSpace(response.Title))
        {
            throw new FormatException("Ответ provider-a не содержит обязательные поля оффера.");
        }

        return new Offer(
            request.Product.Id,
            request.Provider.Id,
            response.Title,
            new Money(response.Price.Value, response.Currency),
            response.DeliveryDays.Value,
            response.InStock.Value,
            response.Link);
    }
}
