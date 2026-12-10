namespace DealRadar.App.Reporting;

public record ReportData(
    DateTimeOffset LaunchTime,
    LaunchStatus Status,
    IReadOnlyDictionary<string, ProductSummary> Products);
