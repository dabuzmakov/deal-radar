using DealRadar.App.Reporting;

namespace DealRadar.App.Configuration;

public interface IConfigReader
{
    FileFormat Format { get; }
}
