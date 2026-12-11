using System.Text.Json;
using DealRadar.App.Client.Adapters;
using DealRadar.App.Domain;
using DealRadar.App.Polling;
using DealRadar.Tests.Support;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace DealRadar.Tests.Mandatory.Mr2;

/// <summary>
/// Юнит-тесты MR2: адаптеры, превращающие три разных формата партнёров
/// в единый доменный <c>Offer</c>.
/// </summary>
public class AdapterTest : IClassFixture<TestServiceProvider>
{
    private readonly TestServiceProvider _serviceProvider;

    public AdapterTest(TestServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    [Fact(DisplayName = "Формат провайдера A превращается в Offer")]
    public void AdapterAProducesOffer()
    {
        var adapter = GetAdapter("provider-a");
        var request = CreateRequest("provider-a");

        var offer = adapter.ParseResponse(request, """
            {
              "title": "Наушники X (a)",
              "price": 749000,
              "currency": "RUB",
              "deliveryDays": 2,
              "inStock": true,
              "link": "https://partner-a.example/headphones-x"
            }
            """);

        offer.Should().BeEquivalentTo(new Offer(
            "headphones-x",
            "provider-a",
            "Наушники X (a)",
            new Money(749_000, "RUB"),
            2,
            true,
            "https://partner-a.example/headphones-x"));
    }

    [Fact(DisplayName = "Формат провайдера B превращается в Offer")]
    public void AdapterBProducesOffer()
    {
        var adapter = GetAdapter("provider-b");
        var request = CreateRequest("provider-b");

        var offer = adapter.ParseResponse(request, """
            {
              "items": [
                {
                  "name": "Наушники X (b)",
                  "cost": {
                    "amount": 739000,
                    "currencyCode": "RUB"
                  },
                  "shipping": {
                    "days": 3
                  },
                  "available": true,
                  "url": "https://partner-b.example/headphones-x"
                }
              ]
            }
            """);

        offer.Should().BeEquivalentTo(new Offer(
            "headphones-x",
            "provider-b",
            "Наушники X (b)",
            new Money(739_000, "RUB"),
            3,
            true,
            "https://partner-b.example/headphones-x"));
    }

    [Fact(DisplayName = "Формат провайдера C превращается в Offer")]
    public void AdapterCProducesOffer()
    {
        var adapter = GetAdapter("provider-c");
        var request = CreateRequest("provider-c");

        var offer = adapter.ParseResponse(request, """
            {
              "offers": [
                {
                  "caption": "Наушники X (c)",
                  "price_rub_minor": 729000,
                  "in_stock": true,
                  "delivery_days": 1,
                  "deeplink": "https://partner-c.example/headphones-x"
                }
              ]
            }
            """);

        offer.Should().BeEquivalentTo(new Offer(
            "headphones-x",
            "provider-c",
            "Наушники X (c)",
            new Money(729_000, "RUB"),
            1,
            true,
            "https://partner-c.example/headphones-x"));
    }

    [Fact(DisplayName = "Битый JSON не роняет адаптер")]
    public void InvalidJsonDoesNotCrash()
    {
        var adapter = GetAdapter("provider-a");
        var request = CreateRequest("provider-a");

        var act = () => adapter.ParseResponse(request, "{ invalid json }");

        act.Should().Throw<JsonException>();
    }

    private IProviderAdapter GetAdapter(string providerId) => _serviceProvider.Services
        .GetServices<IProviderAdapter>()
        .Single(adapter => adapter.ProviderId == providerId);

    private static ProductRequest CreateRequest(string providerId) => new(
        new Product("headphones-x", 700_000),
        new Provider(providerId, new Uri($"http://localhost/{providerId}/offers")));
}
