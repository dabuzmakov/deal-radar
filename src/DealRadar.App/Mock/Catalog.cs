namespace DealRadar.App.Mock;

/// <summary>
/// Данные mock-сервера: что каждый партнёр отвечает по каждому товару.
///
/// <para>Цены подобраны так, чтобы проверить все три развязки при выборе лучшего
/// предложения: <c>headphones-x</c> — равная цена, побеждает быстрая доставка;
/// <c>laptop-pro</c> — товара нет в наличии у c; <c>coffee-machine</c> — полное
/// равенство, побеждает меньший providerId.</para>
/// </summary>
public static class Catalog
{
    /// <summary>Предложение одного партнёра по одному товару. Цена — целое число копеек.</summary>
    public sealed record Entry(long PriceMinor, int DeliveryDays, bool Available);

    public static readonly IReadOnlyList<string> Products =
        new[] { "headphones-x", "laptop-pro", "coffee-machine" };

    private static readonly Dictionary<string, Dictionary<string, Entry>> Data = new()
    {
        ["headphones-x"] = new()
        {
            ["a"] = new Entry(749_000L, 2, true),
            ["b"] = new Entry(739_000L, 5, true),
            ["c"] = new Entry(739_000L, 3, true),
        },
        ["laptop-pro"] = new()
        {
            ["a"] = new Entry(12_990_000L, 7, true),
            ["b"] = new Entry(12_490_000L, 10, true),
            ["c"] = new Entry(12_100_000L, 1, false),
        },
        ["coffee-machine"] = new()
        {
            ["a"] = new Entry(3_490_000L, 3, true),
            ["b"] = new Entry(3_490_000L, 3, true),
            ["c"] = new Entry(3_990_000L, 1, true),
        },
    };

    /// <summary>Возвращает предложение партнёра по товару или <c>null</c>, если такого товара у него нет.</summary>
    public static Entry? Find(string product, string provider) =>
        Data.TryGetValue(product, out var byProvider) ? byProvider.GetValueOrDefault(provider) : null;

    public static string Title(string product, string provider) => product switch
    {
        "headphones-x" => $"Наушники X ({provider})",
        "laptop-pro" => $"Ноутбук Pro ({provider})",
        "coffee-machine" => $"Кофемашина ({provider})",
        _ => product,
    };
}