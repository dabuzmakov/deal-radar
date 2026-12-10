using System.CommandLine;
using DealRadar.App.Logging;
using DealRadar.App.Mock;

namespace DealRadar.App.Cli.Commands.MockServerCommand;

public class MockServerCommand : CommandFactory<Command>
{
    private readonly ILogger _logger;

    public MockServerCommand(ILogger logger)
    {
        _logger = logger;
    }

    protected override Command CreateCommand() =>
        new("mockserver", "Запустить локальный mock-сервер партнёров.");

    protected override IEnumerable<Option> CreateOptions()
    {
        var portOption = new Option<int>("--port")
        {
            Description = "Порт mock-сервера, 0 - случайный выбор свободного порта",
            DefaultValueFactory = _ => MockPartnerServer.DefaultPort,
        };

        portOption.Validators.Add(result =>
        {
            if (result.Tokens.Count == 0)
            {
                return;
            }

            var value = result.Tokens[0].Value;

            if (!int.TryParse(value, out var port)
                || port is < 0 or > 65535)
            {
                result.AddError(
                    "Порт должен быть целым числом в диапазоне от 0 до 65535.");
            }
        });

        yield return portOption;
    }

    protected override async Task<int> ExecuteAsync(
        ParseResult result,
        CancellationToken cancellationToken)
    {
        using var server = MockPartnerServer.Start(result.GetValue<int>("--port"));

        _logger.LogInfo($"Mock-сервер запущен: http://localhost:{server.Port}");
        _logger.LogInfo("Для остановки нажмите Ctrl+C.");

        try
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInfo("Mock-сервер остановлен.");
        }

        return 0;
    }
}
