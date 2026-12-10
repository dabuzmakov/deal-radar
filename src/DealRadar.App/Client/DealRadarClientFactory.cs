namespace DealRadar.App.Client;

public class DealRadarClientFactory
{
    private readonly TimeProvider _timeProvider;

    public DealRadarClientFactory(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public DealRadarClient Create(ClientConfig config)
    {
        var httpClient = new HttpClient
        {
            Timeout = Timeout.InfiniteTimeSpan,
        };

        return new DealRadarClient(httpClient, config, _timeProvider);
    }
}
