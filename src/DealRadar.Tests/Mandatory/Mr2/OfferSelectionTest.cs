namespace DealRadar.Tests.Mandatory.Mr2;

/// <summary>
/// Юнит-тесты MR2: правила выбора лучшего оффера. Применяются по порядку,
/// результат должен быть детерминированным:
///
/// <code>
/// 1. Только доступные офферы
/// 2. Только нужная валюта
/// 3. Минимальная цена
/// 4. При равной цене — меньший срок доставки
/// 5. При полном равенстве — лексикографически меньший providerId
/// </code>
/// </summary>
public class OfferSelectionTest
{
    [Fact(DisplayName = "Выбирается минимальная цена",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void CheapestOfferWins()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "При равной цене побеждает меньший срок доставки",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void DeliveryBreaksPriceTie()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "При полном равенстве побеждает меньший providerId",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void ProviderIdBreaksFullTie()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Недоступные офферы не учитываются",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void UnavailableOffersAreIgnored()
    {
        Assert.Fail("Тест не реализован");
    }
}