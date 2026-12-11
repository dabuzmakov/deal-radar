using DealRadar.App.Client.Adapters;
using DealRadar.App.Domain;
using DealRadar.App.Exceptions;

namespace DealRadar.App.Configuration;

public class DealRadarConfigValidator
{
    private readonly IReadOnlySet<string> _registeredProviderIds;

    public DealRadarConfigValidator(IEnumerable<IProviderAdapter> adapters)
    {
        _registeredProviderIds = adapters
            .Select(adapter => adapter.ProviderId)
            .ToHashSet(StringComparer.Ordinal);
    }

    public void Validate(DealRadarConfig config)
    {
        if (config is null)
        {
            throw new OptionsValidationException("Конфигурация не задана.");
        }

        ValidateTimeout(config.TimeoutMs);
        ValidateRetryCount(config.RetryCount);
        ValidateCurrency(config.Currency);
        ValidateProviders(config.Providers);
        ValidateProducts(config.Products);
    }

    private static void ValidateTimeout(int timeoutMs)
    {
        if (timeoutMs <= 0)
        {
            throw new OptionsValidationException("TimeoutMs должен быть больше нуля.");
        }
    }

    private static void ValidateRetryCount(int retryCount)
    {
        if (retryCount < 0)
        {
            throw new OptionsValidationException("RetryCount не должен быть отрицательным.");
        }
    }

    private static void ValidateCurrency(string? currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new OptionsValidationException("Валюта должна быть задана.");
        }
    }

    private void ValidateProviders(IReadOnlyList<Provider>? providers)
    {
        if (providers is null || providers.Count == 0)
        {
            throw new OptionsValidationException("Список провайдеров не должен быть пустым.");
        }

        var ids = new HashSet<string>(StringComparer.Ordinal);

        foreach (var provider in providers)
        {
            if (provider is null)
            {
                throw new OptionsValidationException("Список провайдеров содержит пустой элемент.");
            }

            if (string.IsNullOrWhiteSpace(provider.Id))
            {
                throw new OptionsValidationException("Идентификатор провайдера не должен быть пустым.");
            }

            if (!_registeredProviderIds.Contains(provider.Id))
            {
                throw new OptionsValidationException(
                    $"Провайдер не зарегистрирован в приложении: {provider.Id}.");
            }

            if (!ids.Add(provider.Id))
            {
                throw new OptionsValidationException($"Идентификатор провайдера повторяется: {provider.Id}.");
            }

            ValidateProviderUrl(provider);
        }
    }

    private static void ValidateProviderUrl(Provider provider)
    {
        if (provider.Url is null
            || !provider.Url.IsAbsoluteUri
            || provider.Url.Scheme is not ("http" or "https"))
        {
            throw new OptionsValidationException($"Адрес провайдера {provider.Id} должен быть абсолютным HTTP/HTTPS URL.");
        }
    }

    private static void ValidateProducts(IReadOnlyList<Product>? products)
    {
        if (products is null || products.Count == 0)
        {
            throw new OptionsValidationException("Список товаров не должен быть пустым.");
        }

        var ids = new HashSet<string>(StringComparer.Ordinal);

        foreach (var product in products)
        {
            if (product is null)
            {
                throw new OptionsValidationException("Список товаров содержит пустой элемент.");
            }

            if (string.IsNullOrWhiteSpace(product.Id))
            {
                throw new OptionsValidationException("Идентификатор товара не должен быть пустым.");
            }

            if (!ids.Add(product.Id))
            {
                throw new OptionsValidationException($"Идентификатор товара повторяется: {product.Id}.");
            }

            if (product.TargetPriceMinor < 0)
            {
                throw new OptionsValidationException($"Целевая цена товара {product.Id} не должна быть отрицательной.");
            }
        }
    }
}
