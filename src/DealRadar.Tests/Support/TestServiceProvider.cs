using DealRadar.App.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;

namespace DealRadar.Tests.Support;

public sealed class TestServiceProvider : IDisposable
{
    public ServiceProvider Services { get; }
    public FakeTimeProvider TimeProvider { get; }

    public TestServiceProvider()
    {
        var services = new ServiceCollection();
        services.AddDealRadar();

        services.RemoveAll<TimeProvider>();
        TimeProvider = new FakeTimeProvider();
        services.AddSingleton(TimeProvider);
        services.AddSingleton<TimeProvider>(TimeProvider);

        Services = services.BuildServiceProvider();
    }

    public void Dispose() => Services.Dispose();
}
