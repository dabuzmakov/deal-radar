using System.Globalization;
using DealRadar.App.Extensions;

namespace DealRadar.App.Alerts;

public class AlertWriter
{
    public Task WriteAsync(string path, IReadOnlyList<Alert> alerts)
    {
        if (alerts.Count == 0)
        {
            return Task.CompletedTask;
        }

        var lines = alerts.Select(alert =>
            $"{alert.Type.GetName()} | product={alert.ProductId} | " +
            $"provider={alert.ProviderId} | price={alert.Price.AmountMinor.ToString(CultureInfo.InvariantCulture)} {alert.Price.Currency}");

        return File.AppendAllLinesAsync(path, lines);
    }
}
