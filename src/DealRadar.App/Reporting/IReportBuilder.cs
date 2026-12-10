namespace DealRadar.App.Reporting;

public interface IReportBuilder
{
    FileFormat OutputFormat { get; }

    string Build();
}
