using DealRadar.App.Client.Adapters;
using DealRadar.App.Configuration;
using DealRadar.App.Domain;
using DealRadar.App.Exceptions;
using DealRadar.App.Polling;
using DealRadar.Tests.Support;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace DealRadar.Tests.Mandatory.Mr1;

/// <summary>
/// Юнит-тесты MR1: валидация конфига и превращение ответа одного провайдера
/// в доменную модель. Вызывают классы приложения напрямую, без запуска
/// исполняемого файла.
///
/// CLI-поведение проверяется интеграционными тестами в
/// <c>DealRadar.IntegrationTests.Mandatory.Mr1.CliConfigAndProviderTest</c>.
/// </summary>
public class ConfigAndProviderTest : IClassFixture<TestServiceProvider>
{
    private readonly TestServiceProvider _serviceProvider;
    private readonly DealRadarConfig _testConfig;
    private readonly DealRadarConfigValidator _validator;

    public ConfigAndProviderTest(TestServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;

        _testConfig = new()
        {
            TimeoutMs = 2_000,
            RetryCount = 2,
            Currency = "RUB",
            Providers =
            [
                new Provider("provider-a", new Uri("http://localhost:8085/provider-a/offers")),
            ],
            Products =
            [
                new Product("headphones-x", 700_000),
            ],
        };

        _validator = _serviceProvider.Services.GetRequiredService<DealRadarConfigValidator>();
    }

    [Fact(DisplayName = "Пустые products/providers отклоняются")]
    public void EmptyProductsOrProvidersAreRejected()
    {
        var emptyProducts = () => _validator.Validate(_testConfig with { Products = [] });
        var emptyProviders = () => _validator.Validate(_testConfig with { Providers = [] });

        emptyProducts.Should().Throw<OptionsValidationException>();
        emptyProviders.Should().Throw<OptionsValidationException>();
    }

    [Fact(DisplayName = "timeoutMs <= 0 и retryCount < 0 отклоняются")]
    public void InvalidTimeoutOrRetryIsRejected()
    {
        var invalidTimeout = () => _validator.Validate(_testConfig with { TimeoutMs = 0 });
        var invalidRetryCount = () => _validator.Validate(_testConfig with { RetryCount = -1 });

        invalidTimeout.Should().Throw<OptionsValidationException>();
        invalidRetryCount.Should().Throw<OptionsValidationException>();
    }

    [Fact(DisplayName = "Отрицательная цена и пустая валюта отклоняются")]
    public void InvalidMoneyIsRejected()
    {
        var negativePrice = () => _validator.Validate(_testConfig with
        {
            Products = [new Product("headphones-x", -1)],
        });

        var emptyCurrency = () => _validator.Validate(_testConfig with { Currency = " " });

        negativePrice.Should().Throw<OptionsValidationException>();
        emptyCurrency.Should().Throw<OptionsValidationException>();
    }

    [Fact(DisplayName = "Ответ одного провайдера превращается в Offer")]
    public void SingleProviderResponseBecomesOffer()
    {
        var adapter = _serviceProvider.Services
            .GetServices<IProviderAdapter>()
            .Single(providerAdapter => providerAdapter.ProviderId == "provider-a");

        var request = new ProductRequest(
            new Product("headphones-x", 700_000),
            new Provider("provider-a", new Uri("http://localhost:8085/provider-a/offers")));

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
}
