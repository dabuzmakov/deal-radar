using DealRadar.App.Domain;
using DealRadar.Tests.Support;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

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
public class OfferSelectionTest : IClassFixture<TestServiceProvider>
{
    private readonly BestOfferSelector _selector;

    public OfferSelectionTest(TestServiceProvider serviceProvider)
    {
        _selector = serviceProvider.Services.GetRequiredService<BestOfferSelector>();
    }

    [Fact(DisplayName = "Выбирается минимальная цена")]
    public void CheapestOfferWins()
    {
        var offers = new[]
        {
            CreateOffer("provider-a", 900_000),
            CreateOffer("provider-b", 750_000),
            CreateOffer("provider-c", 100, currency: "USD"),
        };

        var bestOffers = _selector.SelectBestOffers(offers, "RUB");

        bestOffers.Should().ContainKey("headphones-x");
        bestOffers["headphones-x"].Should().BeEquivalentTo(CreateOffer("provider-b", 750_000));
    }

    [Fact(DisplayName = "При равной цене побеждает меньший срок доставки")]
    public void DeliveryBreaksPriceTie()
    {
        var offers = new[]
        {
            CreateOffer("provider-a", 750_000, deliveryDays: 5),
            CreateOffer("provider-b", 750_000, deliveryDays: 2),
        };

        var bestOffers = _selector.SelectBestOffers(offers, "RUB");

        bestOffers["headphones-x"].Should().BeEquivalentTo(
            CreateOffer("provider-b", 750_000, deliveryDays: 2));
    }

    [Fact(DisplayName = "При полном равенстве побеждает меньший providerId")]
    public void ProviderIdBreaksFullTie()
    {
        var offers = new[]
        {
            CreateOffer("provider-b", 750_000, deliveryDays: 2),
            CreateOffer("provider-a", 750_000, deliveryDays: 2),
        };

        var bestOffers = _selector.SelectBestOffers(offers, "RUB");

        bestOffers["headphones-x"].Should().BeEquivalentTo(
            CreateOffer("provider-a", 750_000, deliveryDays: 2));
    }

    [Fact(DisplayName = "Недоступные офферы не учитываются")]
    public void UnavailableOffersAreIgnored()
    {
        var offers = new[]
        {
            CreateOffer("provider-a", 100_000, inStock: false),
            CreateOffer("provider-b", 750_000, inStock: true),
        };

        var bestOffers = _selector.SelectBestOffers(offers, "RUB");

        bestOffers["headphones-x"].Should().BeEquivalentTo(
            CreateOffer("provider-b", 750_000, inStock: true));
    }

    private static Offer CreateOffer(
        string providerId,
        long amountMinor,
        int deliveryDays = 3,
        bool inStock = true,
        string currency = "RUB") => new(
            "headphones-x",
            providerId,
            "Наушники X",
            new Money(amountMinor, currency),
            deliveryDays,
            inStock,
            $"https://{providerId}.example/headphones-x");
}
