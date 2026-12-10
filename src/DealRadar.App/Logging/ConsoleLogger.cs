namespace DealRadar.App.Logging;

public class ConsoleLogger : ILogger
{
    public void LogInfo(string message)
    {
        Console.Error.WriteLine(message);
    }
}
