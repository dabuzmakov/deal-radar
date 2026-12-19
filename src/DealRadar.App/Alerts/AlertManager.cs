using DealRadar.App.Domain;

namespace DealRadar.App.Alerts;

public class AlertManager
{
    public IReadOnlyList<Alert> CreateAlerts(
        IReadOnlyList<Product> products,
        IReadOnlyDictionary<string, Offer> bestOffers,
        IReadOnlyDictionary<string, Money> priceHistory)
    {
        var alerts = new List<Alert>();

        foreach (var product in products)
        {
            if (!bestOffers.TryGetValue(product.Id, out var bestOffer))
            {
                continue;
            }

            if (bestOffer.Price.AmountMinor <= product.TargetPriceMinor)
            {
                alerts.Add(
                    new Alert(
                        AlertType.TargetPriceReached, 
                        product.Id, bestOffer.ProviderId, 
                        bestOffer.Price)
                    );
            }

            if (priceHistory.TryGetValue(product.Id, out var previousPrice)
                && string.Equals(
                    previousPrice.Currency,
                    bestOffer.Price.Currency,
                    StringComparison.OrdinalIgnoreCase)
                && bestOffer.Price.AmountMinor < previousPrice.AmountMinor)
            {
                alerts.Add(
                    new Alert(
                        AlertType.PriceDrop, 
                        product.Id, 
                        bestOffer.ProviderId, 
                        bestOffer.Price)
                    );
            }
        }

        return alerts;
    }
}
