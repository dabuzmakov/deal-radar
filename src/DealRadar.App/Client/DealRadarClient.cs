using System.Net;
using System.Text.Json;
using DealRadar.App.Client.Adapters;
using DealRadar.App.Exceptions;
using DealRadar.App.Polling;

namespace DealRadar.App.Client;

public class DealRadarClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly ClientConfig _config;
    private readonly TimeProvider _timeProvider;

    public DealRadarClient(
        HttpClient httpClient,
        ClientConfig config,
        TimeProvider timeProvider)
    {
        _httpClient = httpClient;
        _config = config;
        _timeProvider = timeProvider;
    }

    public async Task<ProductResponse> GetAsync(ProductRequest request)
    {
        var adapter = _config.Adapters.FirstOrDefault(
            adapter => adapter.ProviderId == request.Provider.Id);

        if (adapter is null)
        {
            return CreateResponseWithError(
                request,
                $"Не найден адаптер для провайдера '{request.Provider.Id}'.",
                status: ProductResponseStatus.RequestError);
        }

        HttpStatusCode? statusCode = null;

        try
        {
            using var response = await SendWithRetryAsync(request, adapter);
            statusCode = response.StatusCode;

            if (!response.IsSuccessStatusCode)
            {
                return CreateResponseWithError(
                    request,
                    $"Провайдер '{request.Provider.Id}' вернул HTTP {(int)response.StatusCode}.",
                    statusCode,
                    ProductResponseStatus.HttpError);
            }

            var content = await response.Content.ReadAsStringAsync();
            var offer = adapter.ParseResponse(request, content);

            return new ProductResponse(request, offer, Error: null, statusCode);
        }
        catch (TimeoutException)
        {
            return CreateResponseWithError(
                request,
                $"Превышено время ожидания ответа от провайдера '{request.Provider.Id}' ({_config.TimeoutMs} мс).",
                statusCode,
                ProductResponseStatus.Timeout);
        }
        catch (HttpRequestException exception)
        {
            return CreateResponseWithError(
                request,
                $"Ошибка запроса к провайдеру '{request.Provider.Id}': {exception.Message}",
                statusCode,
                ProductResponseStatus.RequestError);
        }
        catch (Exception exception) when (exception is JsonException or FormatException or OfferValidationException)
        {
            return CreateResponseWithError(
                request,
                $"Некорректный ответ провайдера '{request.Provider.Id}': {exception.Message}",
                statusCode,
                ProductResponseStatus.InvalidResponse);
        }
    }

    private async Task<HttpResponseMessage> SendWithRetryAsync(
        ProductRequest request, IProviderAdapter adapter)
    {
        for (var retry = 0; ; retry++)
        {
            using var message = adapter.CreateRequest(request);
            var response = await SendAttemptAsync(message);

            if (!IsRetryable(response.StatusCode) || retry >= _config.RetryCount)
            {
                return response;
            }

            var retryDelay = GetRetryDelay(response, retry);
            response.Dispose();

            await Task.Delay(retryDelay, _timeProvider);
        }
    }

    private async Task<HttpResponseMessage> SendAttemptAsync(HttpRequestMessage message)
    {
        using var timeout = new CancellationTokenSource(
            TimeSpan.FromMilliseconds(_config.TimeoutMs),
            _timeProvider);

        try
        {
            return await _httpClient.SendAsync(message, timeout.Token);
        }
        catch (OperationCanceledException exception) when (timeout.IsCancellationRequested)
        {
            throw new TimeoutException("Превышено время ожидания HTTP-ответа.", exception);
        }
    }

    private TimeSpan GetRetryDelay(HttpResponseMessage response, int retry)
    {
        if (response.StatusCode == HttpStatusCode.TooManyRequests)
        {
            var retryAfter = response.Headers.RetryAfter;

            if (retryAfter?.Delta is { } delta)
            {
                return delta;
            }

            if (retryAfter?.Date is { } date)
            {
                var delay = date - _timeProvider.GetUtcNow();

                return delay > TimeSpan.Zero ? delay : TimeSpan.Zero;
            }
        }

        var milliseconds = Math.Min(200 * Math.Pow(2, Math.Min(retry, 5)), 5000);
        return TimeSpan.FromMilliseconds(milliseconds);
    }

    private static bool IsRetryable(HttpStatusCode statusCode) =>
        statusCode == HttpStatusCode.TooManyRequests || (int)statusCode is >= 500 and <= 599;

    private static ProductResponse CreateResponseWithError(
        ProductRequest request,
        string message,
        HttpStatusCode? statusCode = null,
        ProductResponseStatus status = ProductResponseStatus.Error) =>
        new ProductResponse(request, Offer: null, Error: message, StatusCode: statusCode)
        {
            Status = status,
        };

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
