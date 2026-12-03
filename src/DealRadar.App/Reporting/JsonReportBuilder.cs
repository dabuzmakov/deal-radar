namespace DealRadar.App.Reporting;

public class JsonReportBuilder : IReportBuilder
{
    public FileFormat Format => new("json", ".json");

    public string Build()
    {
        throw new NotImplementedException();
    }
}