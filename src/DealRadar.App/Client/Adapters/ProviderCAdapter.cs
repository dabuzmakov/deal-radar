using System.Text.Json;
using DealRadar.App.Client.DTO_s;
using DealRadar.App.Domain;
using DealRadar.App.Polling;

namespace DealRadar.App.Client.Adapters;

public sealed class ProviderCAdapter : ProviderAdapterBase<ProviderCResponse>
{
    private static readonly JsonSerializerOptions CSerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
    };

    public ProviderCAdapter(OfferValidator offerValidator)
        : base(offerValidator)
    {
    }

    public override string ProviderId => "provider-c";

    protected override JsonSerializerOptions SerializerOptions => CSerializerOptions;

    protected override Offer? MapResponse(ProductRequest request, ProviderCResponse response)
    {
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

        return new Offer(
            request.Product.Id,
            request.Provider.Id,
            offer.Caption,
            new Money(offer.PriceRubMinor.Value, "RUB"),
            offer.DeliveryDays.Value,
            offer.InStock.Value,
            offer.Deeplink);
    }
}
