namespace DealRadar.App.Client;

public class DealRadarClientFactory
{
    public DealRadarClient Create(ClientConfig config)
    {
        var httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMilliseconds(config.TimeoutMs),
        };

        return new DealRadarClient(httpClient, config);
    }
}
