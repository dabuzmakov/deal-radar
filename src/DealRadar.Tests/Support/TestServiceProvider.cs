using DealRadar.App.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace DealRadar.Tests.Support;

public sealed class TestServiceProvider
{
    public ServiceProvider Services { get; }

    public TestServiceProvider()
    {
        var services = new ServiceCollection();
        services.AddDealRadar();

        Services = services.BuildServiceProvider();
    }
}
