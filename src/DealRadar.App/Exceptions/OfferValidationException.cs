namespace DealRadar.App.Exceptions;

public class OfferValidationException : Exception
{
    public OfferValidationException(string message)
        : base(message)
    {
    }
}
