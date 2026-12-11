using System.Text.Json;
using DealRadar.App.Mock;
using DealRadar.IntegrationTests.Support;
using FluentAssertions;

namespace DealRadar.IntegrationTests.Mandatory.Mr2;

/// <summary>
/// Интеграционные тесты MR2: запускают собранный исполняемый файл отдельным
/// процессом и проверяют частичную деградацию и коды возврата при опросе
/// трёх провайдеров.
///
/// Адаптеры и правила выбора лучшего оффера проверяются юнит-тестами в
/// <c>DealRadar.Tests.Mandatory.Mr2</c>.
/// </summary>
public class CliAdapterAndResilienceTest : IDisposable
{
    private readonly string _directory =
        Directory.CreateTempSubdirectory("DealRadar.CliAdapterAndResilienceTest-").FullName;

    [Fact(DisplayName = "Деградация: A и C работают, B отвечает 500 -> exit code 0")]
    public void DegradedRunStillSucceeds()
    {
        using var server = MockPartnerServer.Start(0);
        var configPath = WriteConfig(server.Port, ["provider-b"]);

        var result = CliRunner.Run(
            _directory,
            null,
            "--config", configPath,
            "--product", "headphones-x");

        result.ExitCode.Should().Be(0);
    }

    [Fact(DisplayName = "Не ответил ни один провайдер -> exit code 1")]
    public void AllProvidersDownExitsWithOne()
    {
        using var server = MockPartnerServer.Start(0);
        var configPath = WriteConfig(server.Port, ["provider-a", "provider-b", "provider-c"]);

        var result = CliRunner.Run(
            _directory,
            null,
            "--config", configPath,
            "--product", "headphones-x");

        result.ExitCode.Should().Be(1);
    }

    [Fact(DisplayName = "Отчёт по товару содержит лучшее предложение")]
    public void ReportContainsBestOfferForProduct()
    {
        using var server = MockPartnerServer.Start(0);
        var configPath = WriteConfig(server.Port, []);

        var result = CliRunner.Run(
            _directory,
            null,
            "--config", configPath,
            "--product", "headphones-x");

        result.ExitCode.Should().Be(0);
        result.Stderr.Should()
            .Contain("## headphones-x")
            .And.Contain("Лучшее предложение: provider-c")
            .And.Contain("amountMinor=739000");
    }

    private string WriteConfig(int port, IReadOnlyCollection<string> failingProviders)
    {
        var providers = new[] { "provider-a", "provider-b", "provider-c" }
            .Select(providerId => new
            {
                id = providerId,
                url = $"http://localhost:{port}/{providerId}/offers" +
                      (failingProviders.Contains(providerId) ? "?mode=500" : string.Empty),
            })
            .ToArray();

        var config = new
        {
            timeoutMs = 2000,
            retryCount = 0,
            currency = "RUB",
            providers,
            products = new[]
            {
                new { id = "headphones-x", targetPriceMinor = 700_000 },
            },
        };

        var configPath = Path.Combine(_directory, "config.json");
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
