namespace DealRadar.Tests.Mandatory.Mr2;

/// <summary>
/// Юнит-тесты MR2: адаптеры, превращающие три разных формата партнёров
/// в единый доменный <c>Offer</c>.
/// </summary>
public class AdapterTest
{
    [Fact(DisplayName = "Формат провайдера A превращается в Offer",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void AdapterAProducesOffer()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Формат провайдера B превращается в Offer",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void AdapterBProducesOffer()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Формат провайдера C превращается в Offer",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void AdapterCProducesOffer()
    {
        Assert.Fail("Тест не реализован");
    }

    [Fact(DisplayName = "Битый JSON не роняет адаптер",
          Skip = "MR2: реализуй тест и удали эту строку")]
    public void InvalidJsonDoesNotCrash()
    {
        Assert.Fail("Тест не реализован");
    }
}