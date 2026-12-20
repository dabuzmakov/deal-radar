using System.CommandLine;
using DealRadar.App.Alerts;
using DealRadar.App.Configuration;
using DealRadar.App.Domain;
using DealRadar.App.History;
using DealRadar.App.Logging;
using DealRadar.App.Polling;
using DealRadar.App.Reporting.Builders;

namespace DealRadar.App.Cli.Commands.CheckCommand;

public class CheckCommand : CommandFactory<RootCommand>
{
    private readonly ILogger _logger;
    private readonly IConfigReader _configReader;
    private readonly CheckCommandValidator _validator;
    private readonly ProviderPoller _providerPoller;
    private readonly PriceHistory _history;
    private readonly AlertManager _alertManager;
    private readonly AlertWriter _alertWriter;
    private readonly BestOfferSelector _bestOfferSelector;
    private IReadOnlyList<ReportBuilder> _reportBuilders;

    public CheckCommand(
        ILogger logger,
        IConfigReader configReader,
        CheckCommandValidator commandValidator,
        ProviderPoller providerPoller,
        PriceHistory history,
        AlertManager alertManager,
        AlertWriter alertWriter,
        BestOfferSelector bestOfferSelector,
        IEnumerable<ReportBuilder> reportBuilders)
    {
        _logger = logger;
        _configReader = configReader;
        _validator = commandValidator;
        _providerPoller = providerPoller;
        _history = history;
        _alertManager = alertManager;
        _alertWriter = alertWriter;
        _bestOfferSelector = bestOfferSelector;
        _reportBuilders = reportBuilders.ToList();
    }

    protected override RootCommand CreateCommand() =>
        new("Deal Radar — поиск лучшего предложения на товары.");

    protected override IEnumerable<Option> CreateOptions() =>
    [
        new Option<string>("--config")
        {
            Description = "Путь к JSON-конфигу.",
            Required = true,
        },
        new Option<string>("--product")
        {
            Description = "ID товара из конфига. Нельзя использовать вместе с --all.",
        },
        new Option<bool>("--all")
        {
            Description = "Проверить все товары из конфига. Нельзя использовать вместе с --product.",
            Arity = ArgumentArity.Zero,
        },
        new Option<string>("--output-format")
        {
            Description = "Формат отчёта.",
            DefaultValueFactory = _ => "markdown",
        },
        new Option<string>("--output-path")
        {
            Description = "Путь к файлу с отчётом",
        },
        new Option<string>("--notify-file")
        {
            Description = "Путь к файлу для перенаправления консольных алертов.",
        },
    ];

    protected override async Task<int> ExecuteAsync(
        ParseResult result,
        CancellationToken cancellationToken)
    {
        _validator.Validate(result);

        var configPath = result.GetValue<string>("--config");
        var config = await _configReader.ReadAsync(configPath!);

        if (!result.GetValue<bool>("--all"))
        {
            config = config.WithProduct(result.GetValue<string>("--product")!);
        }

        var priceHistory = await _history.LoadLastPricesAsync();
        var responses = await _providerPoller.PollAsync(config);

        var offers = responses
            .Where(response => response.Offer is not null)
            .Select(response => response.Offer!);

        var bestOffers = _bestOfferSelector.SelectBestOffers(offers, config.Currency);
        var alerts = _alertManager.CreateAlerts(config.Products, bestOffers, priceHistory);

        var notifyFile = result.GetValue<string>("--notify-file");

        if (!string.IsNullOrWhiteSpace(notifyFile))
        {
            await _alertWriter.WriteAsync(notifyFile, alerts);
        }

        foreach (var (productId, offer) in bestOffers)
        {
            await _history.WriteAsync(new PriceHistoryEntry(productId, offer.Price));
        }

        var outputFormat = result.GetValue<string>("--output-format");
        var reportBuilder = _reportBuilders.Single(builder => builder.OutputFormat.Name == outputFormat);
        var reportData = reportBuilder.Build(responses, bestOffers, alerts);

        var outputPath = result.GetValue<string>("--output-path");

        if (!string.IsNullOrWhiteSpace(outputPath))
        {
            await reportBuilder.SaveAsync(outputPath, reportData);
        }
        else
        {
            var report = reportBuilder.BuildReport(reportData);
            _logger.LogInfo(report);
        }

        return responses.All(response => response.Error is not null) ? 1 : 0;
    }
}
