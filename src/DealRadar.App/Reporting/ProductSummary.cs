using DealRadar.App.Alerts;
using DealRadar.App.Domain;
using DealRadar.App.Polling;

namespace DealRadar.App.Reporting;

public record ProductSummary(
    string ProductId,
    IReadOnlyList<ProductResponse> ProviderResponses,
    Offer? BestOffer,
    IReadOnlyList<Alert> Alerts);
