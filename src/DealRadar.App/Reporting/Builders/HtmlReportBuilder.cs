using System.Globalization;
using System.Net;
using System.Text;
using DealRadar.App.Domain;
using DealRadar.App.Extensions;

namespace DealRadar.App.Reporting.Builders;

public class HtmlReportBuilder : ReportBuilder
{
    public override FileFormat OutputFormat => new("html", ".html");

    public override string BuildReport(ReportData reportData)
    {
        var report = new StringBuilder();

        report.AppendLine("<!doctype html>");
        report.AppendLine("<html lang=\"ru\">");
        report.AppendLine("<head>");
        report.AppendLine("  <meta charset=\"utf-8\">");
        report.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">");
        report.AppendLine("  <title>Deal Radar</title>");
        report.AppendLine("  <style>body{font-family:Arial,sans-serif;max-width:1000px;margin:2rem auto;padding:0 1rem;color:#222}table{border-collapse:collapse;width:100%;margin:1rem 0}th,td{border:1px solid #ccc;padding:.5rem;text-align:left}th{background:#f2f2f2}section{margin:2rem 0}.muted{color:#666}</style>");
        report.AppendLine("</head>");
        report.AppendLine("<body>");
        report.AppendLine("  <h1>Deal Radar</h1>");
        report.AppendLine($"  <p>Время запуска: {Encode(reportData.LaunchTime.ToString("O", CultureInfo.InvariantCulture))}</p>");
        report.AppendLine($"  <p>Статус: {Encode(reportData.Status.GetName())}</p>");

        foreach (var product in reportData.Products.Values)
        {
            AppendProduct(report, product);
        }

        report.AppendLine("</body>");
        report.AppendLine("</html>");

        return report.ToString().TrimEnd();
    }

    private static void AppendProduct(StringBuilder report, ProductSummary product)
    {
        report.AppendLine("  <section>");
        report.AppendLine($"    <h2>{Encode(product.ProductId)}</h2>");
        report.AppendLine("    <table>");
        report.AppendLine("      <thead><tr><th>Провайдер</th><th>Цена</th><th>Доставка</th><th>В наличии</th><th>Результат</th></tr></thead>");
        report.AppendLine("      <tbody>");

        foreach (var response in product.ProviderResponses)
        {
            var price = response.Offer is null ? "—" : FormatPrice(response.Offer.Price);
            var delivery = response.Offer is null ? "—" : $"{response.Offer.DeliveryDays} дн.";
            var availability = response.Offer is null ? "—" : response.Offer.InStock ? "да" : "нет";
            var result = response.Status.GetName(response.StatusCode);

            report.AppendLine(
                $"        <tr><td>{Encode(response.Request.Provider.Id)}</td><td>{Encode(price)}</td><td>{Encode(delivery)}</td><td>{Encode(availability)}</td><td>{Encode(result)}</td></tr>");
        }

        report.AppendLine("      </tbody>");
        report.AppendLine("    </table>");

        if (product.BestOffer is { } bestOffer)
        {
            report.AppendLine(
                $"    <p><strong>Лучшее предложение:</strong> {Encode(bestOffer.ProviderId)}, {Encode(FormatPrice(bestOffer.Price))}</p>");
        }

        if (product.Alerts.Count > 0)
        {
            report.AppendLine("    <h3>Алерты</h3>");
            report.AppendLine("    <ul>");
            foreach (var alert in product.Alerts)
            {
                report.AppendLine($"      <li>{Encode(alert.Type.GetName())}</li>");
            }
            report.AppendLine("    </ul>");
        }

        var errors = product.ProviderResponses
            .Where(response => response.Error is not null)
            .ToArray();

        if (errors.Length > 0)
        {
            report.AppendLine("    <h3>Ошибки провайдеров</h3>");
            report.AppendLine("    <ul>");
            foreach (var response in errors)
            {
                report.AppendLine(
                    $"      <li>{Encode(response.Request.Provider.Id)}: {Encode(response.Error!)}</li>");
            }
            report.AppendLine("    </ul>");
        }

        report.AppendLine("  </section>");
    }

    private static string FormatPrice(Money price)
        => $"amountMinor={price.AmountMinor.ToString(CultureInfo.InvariantCulture)}, currency={price.Currency}";

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
