using DealRadar.IntegrationTests.Support;

namespace DealRadar.IntegrationTests.Mandatory.Mr2;

/// <summary>
/// Интеграционные тесты MR2: запускают собранный исполняемый файл отдельным
/// процессом и проверяют частичную деградацию и коды возврата при опросе
/// трёх провайдеров.
///
/// Адаптеры и правила выбора лучшего оффера проверяются юнит-тестами в
/// <c>DealRadar.Tests.Mandatory.Mr2</c>.
/// </summary>
public class CliAdapterAndResilienceTest
{
    [Fact(DisplayName = "Деградация: A и C работают, B отвечает 500 -> exit code 0",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void DegradedRunStillSucceeds()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Не ответил ни один провайдер -> exit code 1",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void AllProvidersDownExitsWithOne()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Отчёт по товару содержит лучшее предложение",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void ReportContainsBestOfferForProduct()
    {
        Assert.Fail("Тест не реализован");
    }
}