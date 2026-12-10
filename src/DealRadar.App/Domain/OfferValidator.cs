using DealRadar.App.Exceptions;

namespace DealRadar.App.Domain;

public class OfferValidator
{
    public void Validate(Offer? offer)
    {
        if (offer is null)
        {
            throw new OfferValidationException("Оффер не должен быть null.");
        }

        if (string.IsNullOrWhiteSpace(offer.ProductId))
        {
            throw new OfferValidationException("Идентификатор товара в оффере не должен быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(offer.ProviderId))
        {
            throw new OfferValidationException("Идентификатор провайдера в оффере не должен быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(offer.Title))
        {
            throw new OfferValidationException("Название товара в оффере не должно быть пустым.");
        }

        if (offer.Price is null)
        {
            throw new OfferValidationException("Цена в оффере должна быть задана.");
        }

        if (offer.Price.AmountMinor < 0)
        {
            throw new OfferValidationException("Цена в оффере не может быть отрицательной.");
        }

        if (string.IsNullOrWhiteSpace(offer.Price.Currency))
        {
            throw new OfferValidationException("Валюта в оффере должна быть задана.");
        }

        if (offer.DeliveryDays < 0)
        {
            throw new OfferValidationException("Срок доставки в оффере не может быть отрицательным.");
        }

        if (string.IsNullOrWhiteSpace(offer.Url))
        {
            throw new OfferValidationException("Ссылка в оффере не должна быть пустой.");
        }
    }
}
