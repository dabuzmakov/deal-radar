using DealRadar.App.Reporting;

namespace DealRadar.App.Configuration;

public interface IConfigReader
{
    FileFormat InputFormat { get; }

    Task<DealRadarConfig> ReadAsync(string path);
}
