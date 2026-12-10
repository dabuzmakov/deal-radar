using System.Text;
using System.Text.Json;
using DealRadar.App.Domain;

namespace DealRadar.App.History;

public sealed class PriceHistory
{
    private readonly string _filePath;

    public PriceHistory(string filePath)
    {
        _filePath = Path.GetFullPath(filePath);
    }

    public async Task<IReadOnlyDictionary<string, Money>> LoadLastPricesAsync()
    {
        var lastPrices = new Dictionary<string, Money>(StringComparer.Ordinal);

        if (!File.Exists(_filePath))
        {
            return lastPrices;
        }

        await using var stream = new FileStream(_filePath, FileMode.Open);
        using var reader = new StreamReader(stream);

        while (await reader.ReadLineAsync() is { } line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var record = JsonSerializer.Deserialize<PriceHistoryEntry>(line);
            lastPrices[record!.ProductId] = record.Price;
        }

        return lastPrices;
    }

    public async Task WriteAsync(PriceHistoryEntry entry)
    {
        var line = JsonSerializer.Serialize(entry);

        await File.AppendAllTextAsync(_filePath, line + Environment.NewLine, Encoding.UTF8);
    }
}
