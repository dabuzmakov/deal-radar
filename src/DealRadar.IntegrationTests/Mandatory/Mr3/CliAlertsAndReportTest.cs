using System.Text.Json;
using DealRadar.App.Mock;
using DealRadar.IntegrationTests.Support;
using FluentAssertions;

namespace DealRadar.IntegrationTests.Mandatory.Mr3;

/// <summary>
/// Интеграционные тесты MR3: запускают собранный CLI отдельным процессом
/// и проверяют запись алертов и JSON-отчёта.
/// </summary>
public sealed class CliAlertsAndReportTest : IDisposable
{
    private readonly string _directory =
        Directory.CreateTempSubdirectory("DealRadar.CliAlertsAndReportTest-").FullName;

    [Fact(DisplayName = "Алерт + --notify-file -> файл создан, есть товар, цена, провайдер")]
    public void AlertFileIsWritten()
    {
        using var server = MockPartnerServer.Start(0);
        var configPath = WriteConfig(server.Port);
        var alertPath = Path.Combine(_directory, "alerts.log");

        var result = CliRunner.Run(
            _directory,
            null,
            "--config", configPath,
            "--product", "headphones-x",
            "--notify-file", alertPath);

        result.ExitCode.Should().Be(0);
        File.Exists(alertPath).Should().BeTrue();
        var alert = File.ReadAllText(alertPath);
        alert.Should()
            .Contain("target_price_reached")
            .And.Contain("headphones-x")
            .And.Contain("provider-c")
            .And.Contain("739000 RUB");
    }

    [Fact(DisplayName = "JSON-отчёт содержит предложения, лучшее предложение и алерты")]
    public void JsonReportHasAllRequiredFields()
    {
        using var server = MockPartnerServer.Start(0);
        var configPath = WriteConfig(server.Port);
        var reportPath = Path.Combine(_directory, "report.json");

        var result = CliRunner.Run(
            _directory,
            null,
            "--config", configPath,
            "--product", "headphones-x",
            "--output-format", "json",
            "--output-path", reportPath);

        result.ExitCode.Should().Be(0);
        File.Exists(reportPath).Should().BeTrue();

        using var document = JsonDocument.Parse(File.ReadAllText(reportPath));
        var root = document.RootElement;
        var product = root.GetProperty("products").EnumerateArray().Should().ContainSingle().Subject;

        root.TryGetProperty("generatedAt", out _).Should().BeTrue();
        root.TryGetProperty("status", out _).Should().BeTrue();
        product.GetProperty("productId").GetString().Should().Be("headphones-x");
        product.GetProperty("offers").GetArrayLength().Should().Be(3);
        product.GetProperty("bestOffer").GetProperty("providerId").GetString().Should().Be("provider-c");
        product.GetProperty("alerts").EnumerateArray()
            .Should().ContainSingle()
            .Which.GetProperty("type").GetString().Should().Be("target_price_reached");
        product.GetProperty("providerErrors").GetArrayLength().Should().Be(0);
    }

    private string WriteConfig(int port)
    {
        var configPath = Path.Combine(_directory, "config.json");
        var config = new
        {
            timeoutMs = 2_000,
            retryCount = 0,
            currency = "RUB",
            providers = new[] { "provider-a", "provider-b", "provider-c" }
                .Select(providerId => new
                {
                    id = providerId,
                    url = $"http://localhost:{port}/{providerId}/offers",
                }),
            products = new[]
            {
                new { id = "headphones-x", targetPriceMinor = 800_000 },
            },
        };

        File.WriteAllText(configPath, JsonSerializer.Serialize(config));
        return configPath;
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
