namespace DealRadar.Tests.Mandatory.Mr2;

/// <summary>
/// Юнит-тесты MR2: устойчивость — параллельные запросы, timeout, retry,
/// частичная деградация. Для этого поднимается готовый mock-сервер
/// (<c>DealRadar.App.Mock.MockPartnerServer</c>) прямо из кода.
/// </summary>
public class ResilienceTest
{
    [Fact(DisplayName = "Долгий провайдер уходит в timeout, остальные обработаны",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void SlowProviderIsTimedOut()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Первый ответ 500, второй 200 — оффер в результате",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void RetryRecoversFromServerError()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Ошибка 429 не теряется",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void TooManyRequestsIsReported()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Деградация: A и C работают, B отвечает 500 — запуск успешен",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void PartialDegradationStillSucceeds()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Провайдеры опрашиваются параллельно",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void ProvidersAreQueriedInParallel()
    {
        Assert.Fail("Тест не реализован");
    }
}