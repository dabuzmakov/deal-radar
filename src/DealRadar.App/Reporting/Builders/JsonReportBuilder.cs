namespace DealRadar.App.Reporting.Builders;

public class JsonReportBuilder : ReportBuilder
{
    public override FileFormat OutputFormat => new("json", ".json");

    public override string BuildReport(ReportData reportData)
    {
        throw new NotImplementedException();
    }
}
