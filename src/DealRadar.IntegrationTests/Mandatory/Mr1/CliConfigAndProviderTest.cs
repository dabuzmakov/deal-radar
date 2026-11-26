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
public class CliConfigAndProviderTest
{
    [Fact(DisplayName = "Без --product и --all -> exit code 2",
          Skip = "MR1: реализуй тест и удали эту строку")]
    public void MissingProductAndAllExitsWithTwo()
    {
        // var result = CliRunner.Run("--config", "config.json");
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Неизвестный товар -> exit code 2",
          Skip = "MR1: реализуй тест и удали эту строку")]
    public void UnknownProductExitsWithTwo()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Битый конфиг -> exit code 2",
          Skip = "MR1: реализуй тест и удали эту строку")]
    public void BrokenConfigExitsWithTwo()
    {
        Assert.Fail("Тест не реализован");
    }
}