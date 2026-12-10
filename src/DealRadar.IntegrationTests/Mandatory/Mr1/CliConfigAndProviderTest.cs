using FluentAssertions;
using DealRadar.IntegrationTests.Support;

namespace DealRadar.IntegrationTests.Mandatory.Mr1;

/// <summary>
/// Интеграционные тесты MR1: запускают собранный исполняемый файл отдельным
/// процессом и проверяют валидацию конфига и коды возврата при некорректном
/// использовании CLI.
///
/// Разбор JSON-конфига и превращение ответа в модель проверяются юнит-тестами
/// в <c>DealRadar.Tests.Mandatory.Mr1.ConfigAndProviderTest</c>.
/// </summary>
public class CliConfigAndProviderTest : IDisposable
{
    private readonly string _directory =
        Directory.CreateTempSubdirectory("DealRadar.CliConfigAndProviderTest-").FullName;

    [Fact(DisplayName = "Без --product и --all -> exit code 2")]
    public void MissingProductAndAllExitsWithTwo()
    {
        var configPath = WriteConfig();
        var result = CliRunner.Run(null, null, "--config", configPath);

        result.ExitCode.Should().Be(2);
        result.Stderr.Should().NotBeEmpty();
    }

    [Fact(DisplayName = "Неизвестный товар -> exit code 2")]
    public void UnknownProductExitsWithTwo()
    {
        var configPath = WriteConfig();

        var result = CliRunner.Run(
            null,
            null,
            "--config", configPath,
            "--product", "unknown-product");

        result.ExitCode.Should().Be(2);
        result.Stderr.Should().NotBeEmpty();
    }

    [Theory(DisplayName = "Некорректный конфиг -> exit code 2")]
    [InlineData(0, 0, "RUB", true, true)]
    [InlineData(2000, -1, "RUB", true, true)]
    [InlineData(2000, 0, "", true, true)]
    [InlineData(2000, 0, "RUB", false, true)]
    [InlineData(2000, 0, "RUB", true, false)]
    public void InvalidConfigExitsWithTwo(
        int timeoutMs,
        int retryCount,
        string currency,
        bool includeProvider,
        bool includeProduct)
    {
        var configPath = WriteConfig(
            timeoutMs,
            retryCount,
            currency,
            includeProvider,
            includeProduct);

        var result = CliRunner.Run(
            null,
            null,
            "--config", configPath,
            "--product", "headphones-x");

        result.ExitCode.Should().Be(2);
        result.Stderr.Should().NotBeEmpty();
    }

    private string WriteConfig(
        int timeoutMs = 2_000,
        int retryCount = 0,
        string currency = "RUB",
        bool includeProvider = true,
        bool includeProduct = true)
    {
        var path = Path.Combine(_directory, "config.json");

        var providers = includeProvider
            ? "{ \"id\": \"provider-a\", \"url\": \"http://localhost:8085/provider-a/offers\" }"
            : string.Empty;

        var products = includeProduct
            ? "{ \"id\": \"headphones-x\", \"targetPriceMinor\": 700000 }"
            : string.Empty;

        File.WriteAllText(path, $$"""
            {
              "timeoutMs": {{timeoutMs}},
              "retryCount": {{retryCount}},
              "currency": "{{currency}}",
              "providers": [{{providers}}],
              "products": [{{products}}]
            }
            """);

        return path;
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
