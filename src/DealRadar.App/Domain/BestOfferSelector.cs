namespace DealRadar.App.Domain;

public class BestOfferSelector
{
    public IReadOnlyDictionary<string, Offer> SelectBestOffers(
        IEnumerable<Offer> offers, string currency)
    {
        ArgumentNullException.ThrowIfNull(offers);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);

        return offers
            .Where(offer =>
                offer.InStock
                && string.Equals(offer.Price.Currency, currency, StringComparison.OrdinalIgnoreCase))
            .GroupBy(offer => offer.ProductId, StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => group
                    .OrderBy(offer => offer.Price.AmountMinor)
                    .ThenBy(offer => offer.DeliveryDays)
                    .ThenBy(offer => offer.ProviderId, StringComparer.Ordinal)
                    .First(),
                StringComparer.Ordinal);
    }
}
