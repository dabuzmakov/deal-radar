using System.Text.Json;
using DealRadar.App.Reporting;

namespace DealRadar.App.Configuration;

public class JsonConfigReader : IConfigReader
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        RespectRequiredConstructorParameters = true,
    };

    public FileFormat InputFormat => new("json", ".json");

    public async Task<DealRadarConfig> ReadAsync(string path)
    {
        await using var stream = File.OpenRead(path);

        return await JsonSerializer.DeserializeAsync<DealRadarConfig>(stream, SerializerOptions)
            ?? throw new JsonException("Конфигурация не должна быть null.");
    }
}
