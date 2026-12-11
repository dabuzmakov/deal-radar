using DealRadar.App.Client.DTO_s;
using DealRadar.App.Domain;
using DealRadar.App.Polling;

namespace DealRadar.App.Client.Adapters;

public sealed class ProviderAAdapter : ProviderAdapterBase<ProviderAResponse>
{
    public ProviderAAdapter(OfferValidator offerValidator)
        : base(offerValidator)
    {
    }

    public override string ProviderId => "provider-a";

    protected override Offer? MapResponse(ProductRequest request, ProviderAResponse response)
    {
        if (response.Title is null
            && response.Price is null
            && response.Currency is null
            && response.DeliveryDays is null
            && response.InStock is null
            && response.Link is null)
        {
            return null;
        }

        if (response.Title is null
            || response.Price is null
            || response.Currency is null
            || response.DeliveryDays is null
            || response.InStock is null
            || response.Link is null)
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
