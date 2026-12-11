using System.Globalization;
using System.Text;
using DealRadar.App.Alerts;
using DealRadar.App.Domain;
using DealRadar.App.Polling;

namespace DealRadar.App.Reporting.Builders;

public class MarkdownReportBuilder : ReportBuilder
{
    public override FileFormat OutputFormat => new("markdown", ".md");

    public override string BuildReport(ReportData reportData)
    {
        var report = new StringBuilder();

        report.AppendLine("# Deal Radar");
        report.AppendLine($"Время запуска: {reportData.LaunchTime:O}");
        report.AppendLine($"Статус: {GetStatusText(reportData.Status)}");

        foreach (var product in reportData.Products.Values)
        {
            AppendProduct(report, product);
        }

        return report.ToString().TrimEnd();
    }

    private static void AppendProduct(StringBuilder report, ProductSummary product)
    {
        report.AppendLine();
        report.AppendLine($"## {Escape(product.ProductId)}");
        report.AppendLine();
        report.AppendLine("| Провайдер | Цена | Доставка | Результат |");
        report.AppendLine("|---|---:|---:|---|");

        foreach (var response in product.ProviderResponses)
        {
            var providerId = Escape(response.Request.Provider.Id);
            var price = response.Offer is null ? "—" : FormatPrice(response.Offer.Price);
            var delivery = response.Offer is null
                ? "—"
                : $"{response.Offer.DeliveryDays} дн.";
            var result = response.Error is not null
                ? Escape(response.Error)
                : response.Offer is null
                    ? FormatStatusCode(response) ?? "Предложение не найдено"
                    : FormatStatusCode(response) ?? "OK";

            report.AppendLine($"| {providerId} | {price} | {delivery} | {result} |");
        }

        if (product.BestOffer is { } bestOffer)
        {
            report.AppendLine();
            report.AppendLine(
                $"Лучшее предложение: {Escape(bestOffer.ProviderId)}, {FormatPrice(bestOffer.Price)}");
        }

        if (product.Alerts.Count > 0)
        {
            report.AppendLine();
            foreach (var alert in product.Alerts)
            {
                report.AppendLine($"Алерт: {GetAlertText(alert.Type)}");
            }
        }

        var errors = product.ProviderResponses
            .Where(response => response.Error is not null)
            .ToArray();

        if (errors.Length > 0)
        {
            report.AppendLine();
            report.AppendLine("Ошибки провайдеров:");
            foreach (var response in errors)
            {
                report.AppendLine(
                    $"- {Escape(response.Request.Provider.Id)}: {Escape(response.Error!)}");
            }
        }
    }

    private static string FormatPrice(Money price) =>
        $"amountMinor={price.AmountMinor.ToString(CultureInfo.InvariantCulture)}, currency={Escape(price.Currency)}";

    private static string? FormatStatusCode(ProductResponse response) => response.StatusCode is { } code
        ? $"HTTP {(int)code} {code}"
        : null;

    private static string GetStatusText(LaunchStatus status) => status switch
    {
        LaunchStatus.Succeeded => "завершено успешно",
        LaunchStatus.CompletedWithProviderErrors => "завершено с ошибками отдельных провайдеров",
        LaunchStatus.Failed => "завершено с ошибкой",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

    private static string GetAlertText(AlertType type) => type switch
    {
        AlertType.TargetPriceReached => "target_price_reached",
        AlertType.PriceDrop => "price_drop",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
    };

    private static string Escape(string value) => value
        .Replace("|", "\\|", StringComparison.Ordinal)
        .Replace("\r", " ", StringComparison.Ordinal)
        .Replace("\n", " ", StringComparison.Ordinal);
}
