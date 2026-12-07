using DealRadar.App.Client.Adapters;
using DealRadar.App.Polling;

namespace DealRadar.App.Client;

public class DealRadarClient
{
    private readonly HttpClient _httpClient;
    private readonly IEnumerable<IProviderAdapter> _adapters;

    public DealRadarClient(
        HttpClient httpClient,
        IEnumerable<IProviderAdapter> adapters)
    {
        _httpClient = httpClient;
        _adapters = adapters;
    }

    public Task<ProductResponse> GetAsync(ProductRequest request)
    {
        throw new NotImplementedException();
    }
}
