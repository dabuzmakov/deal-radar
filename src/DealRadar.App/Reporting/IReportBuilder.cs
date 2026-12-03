namespace DealRadar.App.Reporting;

public interface IReportBuilder
{
    FileFormat Format { get; }

    string Build();
}
