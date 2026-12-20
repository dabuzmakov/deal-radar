using DealRadar.App.Extensions;
using DealRadar.App.History;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;

namespace DealRadar.Tests.Support;

public sealed class TestServiceProvider : IDisposable
{
    public ServiceProvider Services { get; }
    public FakeTimeProvider TimeProvider { get; }
    public string TestDirectory { get; }
    public string PriceHistoryPath { get; }

    public TestServiceProvider()
    {
        TestDirectory = Path.Combine(Path.GetTempPath(), $"DealRadar.Tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(TestDirectory);
        PriceHistoryPath = Path.Combine(TestDirectory, "price-history.jsonl");

        var services = new ServiceCollection();
        services.AddDealRadar();

        services.RemoveAll<PriceHistory>();
        services.AddSingleton(_ => new PriceHistory(PriceHistoryPath));

        services.RemoveAll<TimeProvider>();
        TimeProvider = new FakeTimeProvider();
        services.AddSingleton(TimeProvider);
        services.AddSingleton<TimeProvider>(TimeProvider);

        Services = services.BuildServiceProvider();
    }

    public void Dispose()
    {
        Services.Dispose();

        if (Directory.Exists(TestDirectory))
        {
            Directory.Delete(TestDirectory, recursive: true);
        }
    }
}
