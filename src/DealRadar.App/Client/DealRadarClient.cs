using System.Net;
using System.Text.Json;
using DealRadar.App.Client.Adapters;
using DealRadar.App.Polling;

namespace DealRadar.App.Client;

public class DealRadarClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly ClientConfig _config;

    public DealRadarClient(
        HttpClient httpClient,
        ClientConfig config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    public async Task<ProductResponse> GetAsync(ProductRequest request)
    {
        var adapter = _config.Adapters.FirstOrDefault(
            adapter => adapter.ProviderId == request.Provider.Id);

        if (adapter is null)
        {
            return CreateResponseWithError(request, 
                $"Не найден адаптер для провайдера '{request.Provider.Id}'.");
        }

        try
        {
            using var response = await SendWithRetryAsync(request, adapter);

            if (!response.IsSuccessStatusCode)
            {
                return CreateResponseWithError(request, 
                    $"Провайдер '{request.Provider.Id}' вернул HTTP {(int)response.StatusCode}.");
            }

            var content = await response.Content.ReadAsStringAsync();
            var offer = adapter.ParseResponse(request, content);

            return new ProductResponse(request, offer, Error: null);
        }
        catch (OperationCanceledException exception) when (exception.InnerException is TimeoutException)
        {
            return CreateResponseWithError(
                request, $"Превышено время ожидания ответа от провайдера '{request.Provider.Id}' ({_config.TimeoutMs} мс).");
        }
        catch (HttpRequestException exception)
        {
            return CreateResponseWithError(
                request, $"Ошибка запроса к провайдеру '{request.Provider.Id}': {exception.Message}");
        }
        catch (Exception exception) when (exception is JsonException or FormatException)
        {
            return CreateResponseWithError(
                request, $"Некорректный ответ провайдера '{request.Provider.Id}': {exception.Message}");
        }
    }

    private async Task<HttpResponseMessage> SendWithRetryAsync(
        ProductRequest request, IProviderAdapter adapter)
    {
        for (var retry = 0; ; retry++)
        {
            using var message = adapter.CreateRequest(request);
            var response = await _httpClient.SendAsync(message);

            if (!IsRetryable(response.StatusCode) || retry >= _config.RetryCount)
            {
                return response;
            }

            response.Dispose();
        }
    }

    private static bool IsRetryable(HttpStatusCode statusCode) =>
        statusCode == HttpStatusCode.TooManyRequests || (int)statusCode is >= 500 and <= 599;

    private static ProductResponse CreateResponseWithError(ProductRequest request, string message) =>
        new(request, Offer: null, Error: message);

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
