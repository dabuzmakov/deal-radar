using System.Text.Json;
using System.Text.Json.Serialization;
using DealRadar.App.Extensions;

namespace DealRadar.App.Reporting.Builders;

public class JsonReportBuilder : ReportBuilder
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public override FileFormat OutputFormat => new("json", ".json");

    public override string BuildReport(ReportData reportData)
    {
        var report = new
        {
            generatedAt = reportData.LaunchTime,
            status = reportData.Status,
            products = reportData.Products.Values.Select(product => new
            {
                productId = product.ProductId,
                offers = product.ProviderResponses
                    .Where(response => response.Offer is not null)
                    .Select(response => response.Offer)
                    .ToArray(),
                bestOffer = product.BestOffer,
                alerts = product.Alerts.Select(alert => new
                {
                    type = alert.Type.GetName(),
                    alert.ProductId,
                }),
                providerErrors = product.ProviderResponses
                    .Where(response => response.Error is not null)
                    .Select(response => new
                    {
                        providerId = response.Request.Provider.Id,
                        message = response.Error,
                        status = response.Status.GetName(response.StatusCode),
                        statusCode = response.StatusCode is { } code ? (int?)code : null,
                    }),
            }),
        };

        return JsonSerializer.Serialize(report, SerializerOptions);
    }
}
