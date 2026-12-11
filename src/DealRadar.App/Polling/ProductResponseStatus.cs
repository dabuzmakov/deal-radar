namespace DealRadar.App.Polling;

public enum ProductResponseStatus
{
    Success,
    NoOffer,
    Timeout,
    HttpError,
    RequestError,
    InvalidResponse,
    Error,
}
