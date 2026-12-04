using DealRadar.App.Domain;
using DealRadar.App.Exceptions;

namespace DealRadar.App.Configuration;

public class DealRadarConfigValidator
{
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

    private static void ValidateProviders(IReadOnlyList<Provider>? providers)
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

            if (string.IsNullOrWhiteSpace(provider.ProviderId))
            {
                throw new OptionsValidationException("Идентификатор провайдера не должен быть пустым.");
            }

            if (!ids.Add(provider.ProviderId))
            {
                throw new OptionsValidationException($"Идентификатор провайдера повторяется: {provider.ProviderId}.");
            }

            ValidateProviderUrl(provider);
        }
    }

    private static void ValidateProviderUrl(Provider provider)
    {
        if (provider.BaseUrl is null
            || !provider.BaseUrl.IsAbsoluteUri
            || provider.BaseUrl.Scheme is not ("http" or "https"))
        {
            throw new OptionsValidationException($"Адрес провайдера {provider.ProviderId} должен быть абсолютным HTTP/HTTPS URL.");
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

            if (string.IsNullOrWhiteSpace(product.ProductId))
            {
                throw new OptionsValidationException("Идентификатор товара не должен быть пустым.");
            }

            if (!ids.Add(product.ProductId))
            {
                throw new OptionsValidationException($"Идентификатор товара повторяется: {product.ProductId}.");
            }

            if (product.TargetPriceMinor < 0)
            {
                throw new OptionsValidationException($"Целевая цена товара {product.ProductId} не должна быть отрицательной.");
            }
        }
    }
}
