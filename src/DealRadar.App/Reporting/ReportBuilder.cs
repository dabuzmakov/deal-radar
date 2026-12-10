using DealRadar.App.Alerts;
using DealRadar.App.Domain;
using DealRadar.App.Polling;

namespace DealRadar.App.Reporting;

public class ReportBuilder
{
    public ReportData Build(
        IReadOnlyList<ProductResponse> responses,
        IReadOnlyDictionary<string, Offer> bestOffers,
        IReadOnlyList<Alert> alerts)
    {
        var productSummaries = responses
            .GroupBy(response => response.Request.Product.Id, StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => new ProductSummary(
                    group.Key,
                    group.ToArray(),
                    bestOffers.GetValueOrDefault(group.Key),
                    alerts.Where(alert => string.Equals(
                            alert.ProductId,
                            group.Key,
                            StringComparison.Ordinal))
                        .ToArray()),
                StringComparer.Ordinal);

        return new ReportData(
            DateTime.UtcNow,
            DetermineLaunchStatus(responses),
            productSummaries);
    }

    private static LaunchStatus DetermineLaunchStatus(IReadOnlyCollection<ProductResponse> responses)
    {
        if (responses.Count == 0 || responses.All(response => response.Error is not null))
        {
            return LaunchStatus.Failed;
        }

        return responses.Any(response => response.Error is not null)
            ? LaunchStatus.CompletedWithProviderErrors
            : LaunchStatus.Succeeded;
    }
}
