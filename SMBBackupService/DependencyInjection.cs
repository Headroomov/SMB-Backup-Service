using Microsoft.Extensions.DependencyInjection;
using SMBBackupService.Panels;

namespace SMBBackupService;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddSingleton<App>();

        services.AddSingleton<MainWindow>();
        services.AddSingleton<JournalWindow>();
        services.AddSingleton<SettingsWindow>();

        return services;
    }
}
