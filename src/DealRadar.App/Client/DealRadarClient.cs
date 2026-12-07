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

    public Task<ProductResponse> GetAsync(ProductRequest request)
    {
        throw new NotImplementedException();
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
