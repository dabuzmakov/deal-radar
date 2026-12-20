using System.Net;
using System.Text.Json;
using DealRadar.App.Alerts;
using DealRadar.App.Cli;
using DealRadar.App.Domain;
using DealRadar.App.History;
using DealRadar.App.Mock;
using DealRadar.App.Polling;
using DealRadar.App.Reporting.Builders;
using DealRadar.Tests.Support;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace DealRadar.Tests.Mandatory.Mr3;

/// <summary>
/// Юнит-тесты MR3: алерты, локальная история цен, отчёты, уведомления в файл
/// и коды возврата.
///
/// CLI-поведение (коды возврата, созданные файлы) проверяется интеграционными
/// тестами в <c>DealRadar.IntegrationTests.Mandatory.Mr3.CliAlertsAndReportTest</c>.
/// </summary>
public class AlertsAndReportTest : IClassFixture<TestServiceProvider>
{
    private readonly TestServiceProvider _serviceProvider;

    public AlertsAndReportTest(TestServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    [Fact(DisplayName = "Цена <= целевой -> алерт target_price_reached")]
    public void TargetPriceAlertIsRaised()
    {
        var alertManager = _serviceProvider.Services.GetRequiredService<AlertManager>();
        var product = new Product("headphones-x", 700_000);
        var bestOffers = new Dictionary<string, Offer>
        {
            [product.Id] = CreateOffer("provider-a", 700_000),
        };

        var alerts = alertManager.CreateAlerts(
            [product],
            bestOffers,
            new Dictionary<string, Money>());

        alerts.Should().ContainSingle().Which.Should().BeEquivalentTo(
            new Alert(
                AlertType.TargetPriceReached,
                product.Id,
                "provider-a",
                new Money(700_000, "RUB")));
    }

    [Fact(DisplayName = "Цена ниже предыдущей -> алерт price_drop")]
    public void PriceDropAlertIsRaised()
    {
        var alertManager = _serviceProvider.Services.GetRequiredService<AlertManager>();
        var product = new Product("headphones-x", 700_000);
        var bestOffers = new Dictionary<string, Offer>
        {
            [product.Id] = CreateOffer("provider-b", 739_000),
        };
        var priceHistory = new Dictionary<string, Money>
        {
            [product.Id] = new Money(800_000, "RUB"),
        };

        var alerts = alertManager.CreateAlerts([product], bestOffers, priceHistory);

        alerts.Should().ContainSingle().Which.Should().BeEquivalentTo(
            new Alert(
                AlertType.PriceDrop,
                product.Id,
                "provider-b",
                new Money(739_000, "RUB")));
    }

    [Fact(DisplayName = "История создаётся, дополняется, отдаёт предыдущую лучшую цену")]
    public async Task PriceHistoryIsPersisted()
    {
        var history = _serviceProvider.Services.GetRequiredService<PriceHistory>();

        await history.WriteAsync(new PriceHistoryEntry("headphones-x", new Money(800_000, "RUB")));
        await history.WriteAsync(new PriceHistoryEntry("headphones-x", new Money(739_000, "RUB")));

        var lastPrices = await history.LoadLastPricesAsync();

        lastPrices.Should().ContainKey("headphones-x");
        lastPrices["headphones-x"].Should().Be(new Money(739_000, "RUB"));
    }

    [Fact(DisplayName = "JSON-отчёт содержит все обязательные поля")]
    public void JsonReportIsComplete()
    {
        var reportBuilder = _serviceProvider.Services.GetServices<ReportBuilder>()
            .Single(builder => builder.OutputFormat.Extension == ".json");
        var product = new Product("headphones-x", 700_000);
        var providerARequest = CreateRequest(product, "provider-a");
        var providerBRequest = CreateRequest(product, "provider-b");
        var offer = CreateOffer("provider-a", 690_000);
        var responses = new ProductResponse[]
        {
            new(providerARequest, offer, Error: null, HttpStatusCode.OK),
            new(providerBRequest, null, "provider-b недоступен", HttpStatusCode.InternalServerError)
            {
                Status = ProductResponseStatus.HttpError,
            },
        };
        var bestOffers = new Dictionary<string, Offer> { [product.Id] = offer };
        var alerts = new[]
        {
            new Alert(AlertType.TargetPriceReached, product.Id, offer.ProviderId, offer.Price),
        };

        var reportData = reportBuilder.Build(responses, bestOffers, alerts);
        using var document = JsonDocument.Parse(reportBuilder.BuildReport(reportData));
        var root = document.RootElement;
        var productSummary = root.GetProperty("products")[0];

        var topLevelFields = root.EnumerateObject().Select(property => property.Name);
        topLevelFields.Should().Contain("generatedAt").And
            .Contain("products").And
            .Contain("status");
        productSummary.GetProperty("offers").GetArrayLength().Should().Be(1);
        productSummary.GetProperty("bestOffer").GetProperty("providerId").GetString()
            .Should().Be("provider-a");
        productSummary.GetProperty("alerts").GetArrayLength().Should().Be(1);
        productSummary.GetProperty("providerErrors").GetArrayLength().Should().Be(1);
    }

    [Fact(DisplayName = "Алерт + --notify-file -> файл с товаром, ценой и провайдером")]
    public async Task NotificationFileIsWritten()
    {
        var alertWriter = _serviceProvider.Services.GetRequiredService<AlertWriter>();
        var path = Path.Combine(_serviceProvider.TestDirectory, "alerts.log");
        var alert = new Alert(
            AlertType.PriceDrop,
            "headphones-x",
            "provider-c",
            new Money(739_000, "RUB"));

        await alertWriter.WriteAsync(path, [alert]);

        var content = await File.ReadAllTextAsync(path);
        content.Should()
            .Contain("price_drop")
            .And.Contain("headphones-x")
            .And.Contain("739000 RUB")
            .And.Contain("provider-c");
    }

    [Fact(DisplayName = "0 при частичной деградации, 2 при некорректном использовании")]
    public async Task ExitCodesFollowTheContract()
    {
        using var server = MockPartnerServer.Start(0);
        var configPath = WriteConfig(server.Port);
        var cliRunner = _serviceProvider.Services.GetRequiredService<CliRunner>();

        var degradedExitCode = await cliRunner.RunAsync(
        [
            "--config", configPath,
            "--product", "headphones-x",
        ]);
        var invalidUsageExitCode = await cliRunner.RunAsync(
        [
            "--config", configPath,
        ]);

        degradedExitCode.Should().Be(0);
        invalidUsageExitCode.Should().Be(2);
    }

    private string WriteConfig(int port)
    {
        var providers = new[] { "provider-a", "provider-b", "provider-c" }
            .Select(providerId => new
            {
                id = providerId,
                url = $"http://localhost:{port}/{providerId}/offers" +
                      (providerId == "provider-b" ? "?mode=500" : string.Empty),
            })
            .ToArray();

        var config = new
        {
            timeoutMs = 2_000,
            retryCount = 0,
            currency = "RUB",
            providers,
            products = new[]
            {
                new { id = "headphones-x", targetPriceMinor = 700_000 },
            },
        };

        var configPath = Path.Combine(_serviceProvider.TestDirectory, "config.json");
        File.WriteAllText(configPath, JsonSerializer.Serialize(config));
        return configPath;
    }

    private static ProductRequest CreateRequest(Product product, string providerId) => new(
        product,
        new Provider(providerId, new Uri($"http://localhost/{providerId}/offers")));

    private static Offer CreateOffer(string providerId, long amountMinor) => new(
        "headphones-x",
        providerId,
        "Наушники X",
        new Money(amountMinor, "RUB"),
        3,
        true,
        $"https://{providerId}.example/headphones-x");
}
