using DealRadar.App.Cli;
using DealRadar.App.Cli.Commands.CheckCommand;
using DealRadar.App.Cli.Commands.MockServerCommand;
using DealRadar.App.Client;
using DealRadar.App.Client.Adapters;
using DealRadar.App.Configuration;
using DealRadar.App.Logging;
using DealRadar.App.Polling;
using DealRadar.App.Reporting;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Text;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        CultureInfo.CurrentUICulture = new CultureInfo("ru-RU");
        CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("ru-RU");

        var services = new ServiceCollection();

        services.AddSingleton<IReportBuilder, MarkdownReportBuilder>();
        services.AddSingleton<IReportBuilder, JsonReportBuilder>();
        services.AddSingleton<IConfigReader, JsonConfigReader>();
        services.AddSingleton<DealRadarConfigValidator>();

        services.AddSingleton<ILogger, ConsoleLogger>();

        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddSingleton<DealRadarClientFactory>();
        services.AddSingleton<IProviderAdapter, ProviderAAdapter>();
        services.AddSingleton<ProviderPoller>();

        services.AddSingleton<CheckCommand>();
        services.AddSingleton<CheckCommandValidator>();
        services.AddSingleton<MockServerCommand>();
        services.AddSingleton<CliRunner>();

        using var provider = services.BuildServiceProvider();

        var runner = provider.GetRequiredService<CliRunner>();
        return await runner.RunAsync(args);
    }
}
