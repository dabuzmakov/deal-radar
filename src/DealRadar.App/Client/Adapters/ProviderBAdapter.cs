using DealRadar.App.Client.DTO_s;
using DealRadar.App.Domain;
using DealRadar.App.Polling;

namespace DealRadar.App.Client.Adapters;

public sealed class ProviderBAdapter : ProviderAdapterBase<ProviderBResponse>
{
    public ProviderBAdapter(OfferValidator offerValidator)
        : base(offerValidator)
    {
    }

    public override string ProviderId => "provider-b";

    protected override Offer? MapResponse(ProductRequest request, ProviderBResponse response)
    {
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
