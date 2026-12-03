using System.CommandLine;
using DealRadar.App.Logging;

namespace DealRadar.App.Cli.Commands.CheckCommand;

public class CheckCommand : CommandFactory<RootCommand>
{
    private readonly ILogger _logger;
    private readonly CheckCommandValidator _validator;

    public CheckCommand(ILogger logger, CheckCommandValidator validator)
    {
        _logger = logger;
        _validator = validator;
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

    protected override Task<int> ExecuteAsync(
        ParseResult result,
        CancellationToken cancellationToken)
    {
        _validator.Validate(result);
        return Task.FromResult(1);
    }
}
