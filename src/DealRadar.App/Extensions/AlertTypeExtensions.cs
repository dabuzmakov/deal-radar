using DealRadar.App.Alerts;

namespace DealRadar.App.Extensions;

public static class AlertTypeExtensions
{
    public static string GetName(this AlertType alertType) => alertType switch
    {
        AlertType.TargetPriceReached => "target_price_reached",
        AlertType.PriceDrop => "price_drop",
        _ => throw new ArgumentOutOfRangeException(nameof(alertType), alertType, null),
    };
}
