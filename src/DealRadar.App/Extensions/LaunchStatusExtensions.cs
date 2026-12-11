using DealRadar.App.Reporting;

namespace DealRadar.App.Extensions;

public static class LaunchStatusExtensions
{
    public static string GetName(this LaunchStatus status) => status switch
    {
        LaunchStatus.Succeeded => "завершено успешно",
        LaunchStatus.CompletedWithProviderErrors => "завершено с ошибками отдельных провайдеров",
        LaunchStatus.Failed => "завершено с ошибкой",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };
}
