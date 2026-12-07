using DealRadar.App.Domain;
using DealRadar.App.Polling;

namespace DealRadar.App.Client.Adapters;

public interface IProviderAdapter
{
    string ProviderId { get; }

    HttpRequestMessage CreateRequest(ProductRequest request);

    Offer? ParseResponse(ProductRequest request, string content);
}
