using DealRadar.IntegrationTests.Support;

namespace DealRadar.IntegrationTests.Mandatory.Mr3;

/// <summary>
/// Интеграционные тесты MR3: запускают собранный исполняемый файл отдельным
/// процессом и проверяют уведомления в файл и полноту JSON-отчёта.
///
/// Логика алертов, истории цен и отчётов проверяется юнит-тестами в
/// <c>DealRadar.Tests.Mandatory.Mr3.AlertsAndReportTest</c>.
/// </summary>
public class CliAlertsAndReportTest
{
    [Fact(DisplayName = "Алерт + --notify-file -> файл создан, есть товар, цена, провайдер",
          Skip = "MR3: реализуй тест и удали эту строку")]
    public void AlertFileIsWritten()
    {
        // Запусти приложение с рабочей директорией @TempDir и проверь alerts.log.
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "JSON-отчёт содержит все обязательные поля",
          Skip = "MR3: реализуй тест и удали эту строку")]
    public void JsonReportHasAllRequiredFields()
    {
        Assert.Fail("Тест не реализован");
    }
}