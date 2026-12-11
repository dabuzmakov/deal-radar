using System.Net;
using System.Net.Http.Headers;
using DealRadar.App.Client;
using DealRadar.App.Client.Adapters;
using DealRadar.App.Configuration;
using DealRadar.App.Domain;
using DealRadar.App.Mock;
using DealRadar.App.Polling;
using DealRadar.Tests.Support;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace DealRadar.Tests.Mandatory.Mr2;

/// <summary>
/// Юнит-тесты MR2: устойчивость — параллельные запросы, timeout, retry,
/// частичная деградация. Для этого поднимается готовый mock-сервер
/// (<c>DealRadar.App.Mock.MockPartnerServer</c>) прямо из кода.
/// </summary>
public class ResilienceTest : IClassFixture<TestServiceProvider>
{
    private readonly TestServiceProvider _serviceProvider;

    public ResilienceTest(TestServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    [Fact(DisplayName = "Долгий провайдер уходит в timeout, остальные обработаны")]
    public async Task SlowProviderIsTimedOut()
    {
        using var server = MockPartnerServer.Start(0);

        var config = CreateConfig(
            [
                new Provider("provider-a", new Uri($"http://localhost:{server.Port}/provider-a/offers?mode=slow")),
                new Provider("provider-b", new Uri($"http://localhost:{server.Port}/provider-b/offers")),
                new Provider("provider-c", new Uri($"http://localhost:{server.Port}/provider-c/offers")),
            ],
            timeoutMs: 300,
            retryCount: 0);

        var poller = _serviceProvider.Services.GetRequiredService<ProviderPoller>();
        var pollTask = poller.PollAsync(config);
        await Task.Delay(200);
        _serviceProvider.TimeProvider.Advance(TimeSpan.FromMilliseconds(300));
        var responses = await pollTask;

        responses.Single(response => response.Request.Provider.Id == "provider-a")
            .Status.Should().Be(ProductResponseStatus.Timeout);
        responses.Where(response => response.Request.Provider.Id is "provider-b" or "provider-c")
            .Should().OnlyContain(response => response.Offer != null);
    }

    [Fact(DisplayName = "Первый ответ 500, второй 200 — оффер в результате")]
    public async Task RetryRecoversFromServerError()
    {
        var timeProvider = new FakeTimeProvider();
        var responses = new Queue<HttpResponseMessage>(
        [
            new HttpResponseMessage(HttpStatusCode.InternalServerError),
            CreateSuccessResponse(),
        ]);

        using var client = CreateClient(
            timeProvider,
            timeoutMs: 10000,
            retryCount: 1,
            (_, _) => Task.FromResult(responses.Dequeue()));

        var responseTask = client.GetAsync(CreateRequest("provider-a"));
        timeProvider.Advance(TimeSpan.FromMilliseconds(200));
        var response = await responseTask;

        response.Offer.Should()
            .BeEquivalentTo(CreateExpectedOffer("provider-a")); ;
    }

    [Fact(DisplayName = "Ошибка 429 не теряется")]
    public async Task TooManyRequestsIsReported()
    {
        var timeProvider = new FakeTimeProvider();
        var responses = new Queue<HttpResponseMessage>(
        [
            CreateTooManyRequestsResponse(),
            CreateTooManyRequestsResponse(),
        ]);

        using var client = CreateClient(
            timeProvider,
            timeoutMs: 10000,
            retryCount: 1,
            (_, _) => Task.FromResult(responses.Dequeue()));

        var responseTask = client.GetAsync(CreateRequest("provider-a"));
        timeProvider.Advance(TimeSpan.FromSeconds(1));

        var response = await responseTask;

        response.StatusCode.Should()
            .Be(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "Деградация: A и C работают, B отвечает 500 — запуск успешен")]
    public async Task PartialDegradationStillSucceeds()
    {
        using var server = MockPartnerServer.Start(0);

        var config = CreateConfig(
            [
                new Provider("provider-a", new Uri($"http://localhost:{server.Port}/provider-a/offers")),
                new Provider("provider-b", new Uri($"http://localhost:{server.Port}/provider-b/offers?mode=500")),
                new Provider("provider-c", new Uri($"http://localhost:{server.Port}/provider-c/offers")),
            ],
            timeoutMs: 2000,
            retryCount: 0);

        var poller = _serviceProvider.Services.GetRequiredService<ProviderPoller>();
        var responses = await poller.PollAsync(config);

        responses.Where(response => response.Offer is not null)
            .Select(response => response.Request.Provider.Id)
            .Should().BeEquivalentTo("provider-a", "provider-c");

        var providerBResponse = responses
            .Single(response => response.Request.Provider.Id == "provider-b");

        providerBResponse.StatusCode.Should()
            .Be(HttpStatusCode.InternalServerError);
    }

    [Fact(DisplayName = "Провайдеры опрашиваются параллельно")]
    public async Task ProvidersAreQueriedInParallel()
    {
        using var server = MockPartnerServer.Start(0);

        var providers = new[] { "provider-a", "provider-b", "provider-c" }
            .Select(providerId => new Provider(
                providerId, new Uri($"http://localhost:{server.Port}/{providerId}/offers?mode=slow")))
            .ToArray();

        var config = CreateConfig(providers, timeoutMs: 500, retryCount: 0);
        var poller = _serviceProvider.Services.GetRequiredService<ProviderPoller>();

        var pollTask = poller.PollAsync(config);
        _serviceProvider.TimeProvider.Advance(TimeSpan.FromMilliseconds(500));
        var responses = await pollTask;

        responses.Should().HaveCount(3)
            .And.OnlyContain(response => response.Status == ProductResponseStatus.Timeout);
    }

    private DealRadarClient CreateClient(
        TimeProvider timeProvider,
        int timeoutMs,
        int retryCount,
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> sendAsync)
    {
        var adapters = _serviceProvider.Services.GetServices<IProviderAdapter>().ToArray();
        var handler = new FakeHttpMessageHandler(sendAsync);
        var httpClient = new HttpClient(handler)
        {
            Timeout = Timeout.InfiniteTimeSpan,
        };

        return new DealRadarClient(
            httpClient,
            new ClientConfig(adapters, retryCount, timeoutMs),
            timeProvider);
    }

    private ProductRequest CreateRequest(string providerId) => new(
        new Product("headphones-x", 700_000),
        new Provider(providerId, new Uri($"http://localhost/{providerId}/offers")));

    private static DealRadarConfig CreateConfig(IReadOnlyList<Provider> providers, int timeoutMs, int retryCount) => new()
    {
        TimeoutMs = timeoutMs,
        RetryCount = retryCount,
        Currency = "RUB",
        Providers = providers,
        Products = [new Product("headphones-x", 700_000)],
    };

    private static HttpResponseMessage CreateSuccessResponse() => new(HttpStatusCode.OK)
    {
        Content = new StringContent("""
            {
              "title": "Наушники X (a)",
              "price": 749000,
              "currency": "RUB",
              "deliveryDays": 2,
              "inStock": true,
              "link": "https://partner-a.example/headphones-x"
            }
            """),
    };

    private static HttpResponseMessage CreateTooManyRequestsResponse()
    {
        var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
        response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(1));
        return response;
    }

    private static Offer CreateExpectedOffer(string providerId) => new(
        "headphones-x",
        providerId,
        "Наушники X (a)",
        new Money(749_000, "RUB"),
        2,
        true,
        "https://partner-a.example/headphones-x");
}
