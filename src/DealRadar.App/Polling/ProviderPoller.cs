using DealRadar.App.Client;
using DealRadar.App.Client.Adapters;
using DealRadar.App.Configuration;

namespace DealRadar.App.Polling;

public class ProviderPoller
{
    private readonly DealRadarClientFactory _clientFactory;
    private readonly DealRadarConfigValidator _configValidator;
    private readonly IEnumerable<IProviderAdapter> _adapters;

    public ProviderPoller(
        DealRadarClientFactory clientFactory,
        DealRadarConfigValidator configValidator,
        IEnumerable<IProviderAdapter> adapters)
    {
        _clientFactory = clientFactory;
        _configValidator = configValidator;
        _adapters = adapters;
    }

    public async Task<IReadOnlyList<ProductResponse>> PollAsync(DealRadarConfig config)
    {
        _configValidator.Validate(config);

        var clientConfig = new ClientConfig(_adapters, config.RetryCount, config.TimeoutMs);
        using var client = _clientFactory.Create(clientConfig);

        var tasks = new List<Task<ProductResponse>>();

        foreach (var product in config.Products)
        {
            foreach (var provider in config.Providers)
            {
                var request = new ProductRequest(product, provider);
                tasks.Add(client.GetAsync(request));
            }
        }

        return await Task.WhenAll(tasks);
    }
}
