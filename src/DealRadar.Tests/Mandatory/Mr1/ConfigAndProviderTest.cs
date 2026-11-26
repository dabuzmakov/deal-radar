namespace DealRadar.Tests.Mandatory.Mr1;

/// <summary>
/// Юнит-тесты MR1: валидация конфига и превращение ответа одного провайдера
/// в доменную модель. Вызывают классы приложения напрямую, без запуска
/// исполняемого файла.
///
/// CLI-поведение проверяется интеграционными тестами в
/// <c>DealRadar.IntegrationTests.Mandatory.Mr1.CliConfigAndProviderTest</c>.
/// </summary>
public class ConfigAndProviderTest
{
    [Fact(DisplayName = "Пустые products/providers отклоняются",
          Skip = "MR1: реализуй тест и удали эту строку")]
    public void EmptyProductsOrProvidersAreRejected()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "timeoutMs <= 0 и retryCount < 0 отклоняются",
          Skip = "MR1: реализуй тест и удали эту строку")]
    public void InvalidTimeoutOrRetryIsRejected()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Отрицательная цена и пустая валюта отклоняются",
          Skip = "MR1: реализуй тест и удали эту строку")]
    public void InvalidMoneyIsRejected()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Ответ одного провайдера превращается в Offer",
          Skip = "MR1: реализуй тест и удали эту строку")]
    public void SingleProviderResponseBecomesOffer()
    {
        Assert.Fail("Тест не реализован");
    }
}