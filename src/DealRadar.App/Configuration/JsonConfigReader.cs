using DealRadar.App.Reporting;

namespace DealRadar.App.Configuration;

public class JsonConfigReader : IConfigReader
{
    public FileFormat Format => new("json", ".json");
}
