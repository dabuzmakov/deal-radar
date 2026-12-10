using System.CommandLine;
using DealRadar.App.Configuration;
using DealRadar.App.Exceptions;
using DealRadar.App.Logging;
using DealRadar.App.Polling;

namespace DealRadar.App.Cli.Commands.CheckCommand;

public class CheckCommand : CommandFactory<RootCommand>
{
    private readonly ILogger _logger;
    private readonly IConfigReader _configReader;
    private readonly CheckCommandValidator _validator;
    private readonly DealRadarConfigValidator _configValidator;
    private readonly ProviderPoller _providerPoller;

    public CheckCommand(
        ILogger logger,
        IConfigReader configReader,
        CheckCommandValidator commandValidator,
        DealRadarConfigValidator configValidator,
        ProviderPoller providerPoller)
    {
        _logger = logger;
        _configReader = configReader;
        _validator = commandValidator;
        _configValidator = configValidator;
        _providerPoller = providerPoller;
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

        var responses = await _providerPoller.PollAsync(config);

        foreach (var response in responses)
        {
            if (response.Offer is { } offer)
            {
                _logger.LogInfo(
                    $"{offer.ProviderId}: получен оффер для {offer.ProductId}: " +
                    $"{offer.Price.AmountMinor} {offer.Price.Currency}, " +
                    $"доставка {offer.DeliveryDays} дн.");
            }
            else if (response.Error is { } error)
            {
                _logger.LogInfo(
                    $"{response.Request.Provider.Id} для {response.Request.Product.Id}: {error}");
            }
            else
            {
                _logger.LogInfo(
                    $"{response.Request.Provider.Id} для {response.Request.Product.Id}: оффер не найден.");
            }
        }

        return responses.Any(response => response.Offer is not null) ? 0 : 1;
    }
}
