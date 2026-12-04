using System.CommandLine;
using System.CommandLine.Invocation;
using DealRadar.App.Cli.Commands.CheckCommand;
using DealRadar.App.Cli.Commands.MockServerCommand;
using DealRadar.App.Exceptions;
using DealRadar.App.Logging;

namespace DealRadar.App.Cli;

public class CliRunner
{
    private readonly CheckCommand _checkCommand;
    private readonly MockServerCommand _mockServerCommand;
    private readonly ILogger _logger;

    public CliRunner(
        CheckCommand checkCommand,
        MockServerCommand mockServerCommand,
        ILogger logger)
    {
        _checkCommand = checkCommand;
        _mockServerCommand = mockServerCommand;
        _logger = logger;
    }

    public async Task<int> RunAsync(string[] args)
    {
        try
        {
            var root = _checkCommand.Create();
            root.Subcommands.Add(_mockServerCommand.Create());

            var parseResult = root.Parse(args);

            if (parseResult.Action is ParseErrorAction)
            {
                throw new UserInputException(string.Join(
                    Environment.NewLine,
                    parseResult.Errors.Select(error => error.Message)));
            }

            return await parseResult.InvokeAsync(new InvocationConfiguration
            {
                EnableDefaultExceptionHandler = false,
            });
        }
        catch (Exception exception) when (exception 
            is UserInputException or OptionsValidationException)
        {
            _logger.LogInfo(exception.Message);
            return 2;
        }
        catch (Exception exception)
        {
            _logger.LogInfo(exception.Message);
            return 1;
        }
    }
}
