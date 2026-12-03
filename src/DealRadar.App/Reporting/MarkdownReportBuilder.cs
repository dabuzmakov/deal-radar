namespace DealRadar.App.Reporting;

public class MarkdownReportBuilder : IReportBuilder
{
    public FileFormat Format => new("markdown", ".md");

    public string Build()
    {
        throw new NotImplementedException();
    }
}
