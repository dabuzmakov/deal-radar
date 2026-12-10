using DealRadar.App.Cli;
using DealRadar.App.Extensions;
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

        var services = new ServiceCollection()
            .AddDealRadar();

        using var provider = services.BuildServiceProvider();

        var runner = provider.GetRequiredService<CliRunner>();
        return await runner.RunAsync(args);
    }
}
