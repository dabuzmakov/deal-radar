namespace DealRadar.Tests.Mandatory.Mr3;

/// <summary>
/// Юнит-тесты MR3: алерты, локальная история цен, отчёты, уведомления в файл
/// и коды возврата.
///
/// CLI-поведение (коды возврата, созданные файлы) проверяется интеграционными
/// тестами в <c>DealRadar.IntegrationTests.Mandatory.Mr3.CliAlertsAndReportTest</c>.
/// </summary>
public class AlertsAndReportTest
{
    [Fact(DisplayName = "Цена <= целевой -> алерт target_price_reached",
          Skip = "MR3: реализуй тест и удали эту строку")]
    public void TargetPriceAlertIsRaised()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Цена ниже предыдущей -> алерт price_drop",
          Skip = "MR3: реализуй тест и удали эту строку")]
    public void PriceDropAlertIsRaised()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "История создаётся, дополняется, отдаёт предыдущую лучшую цену",
          Skip = "MR3: реализуй тест и удали эту строку")]
    public void PriceHistoryIsPersisted()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "JSON-отчёт содержит все обязательные поля",
          Skip = "MR3: реализуй тест и удали эту строку")]
    public void JsonReportIsComplete()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Алерт + --notify-file -> файл с товаром, ценой и провайдером",
          Skip = "MR3: реализуй тест и удали эту строку")]
    public void NotificationFileIsWritten()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "0 при частичной деградации, 2 при некорректном использовании",
          Skip = "MR3: реализуй тест и удали эту строку")]
    public void ExitCodesFollowTheContract()
    {
        Assert.Fail("Тест не реализован");
    }
}