namespace DealRadar.App.Exceptions;

public class OptionsValidationException : Exception
{
    public OptionsValidationException(string message)
        : base(message)
    {
    }

    public OptionsValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
