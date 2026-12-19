using DealRadar.App.Cli;
using DealRadar.App.Cli.Commands.CheckCommand;
using DealRadar.App.Cli.Commands.MockServerCommand;
using DealRadar.App.Client;
using DealRadar.App.Client.Adapters;
using DealRadar.App.Configuration;
using DealRadar.App.Domain;
using DealRadar.App.History;
using DealRadar.App.Alerts;
using DealRadar.App.Logging;
using DealRadar.App.Polling;
using Microsoft.Extensions.DependencyInjection;
using DealRadar.App.Reporting.Builders;

namespace DealRadar.App.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDealRadar(this IServiceCollection services)
    {
        services.AddSingleton<ReportBuilder, MarkdownReportBuilder>();
        services.AddSingleton<ReportBuilder, JsonReportBuilder>();
        services.AddSingleton<ReportBuilder, HtmlReportBuilder>();
        services.AddSingleton<IConfigReader, JsonConfigReader>();
        services.AddSingleton<DealRadarConfigValidator>();
        services.AddSingleton<OfferValidator>();
        services.AddSingleton<BestOfferSelector>();
        services.AddSingleton<AlertManager>();
        services.AddSingleton<AlertWriter>();
        services.AddSingleton(_ => new PriceHistory(
            Path.Combine(AppContext.BaseDirectory, "price-history.jsonl")));

        services.AddSingleton<ILogger, ConsoleLogger>();

        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddSingleton<DealRadarClientFactory>();
        services.AddSingleton<IProviderAdapter, ProviderAAdapter>();
        services.AddSingleton<IProviderAdapter, ProviderBAdapter>();
        services.AddSingleton<IProviderAdapter, ProviderCAdapter>();
        services.AddSingleton<ProviderPoller>();

        services.AddSingleton<CheckCommand>();
        services.AddSingleton<CheckCommandValidator>();
        services.AddSingleton<MockServerCommand>();
        services.AddSingleton<CliRunner>();

        return services;
    }
}
