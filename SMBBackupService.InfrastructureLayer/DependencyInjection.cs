using Microsoft.Extensions.DependencyInjection;
using SMBBackupService.ApplicationLayer.Abstractions.Checkers;
using SMBBackupService.ApplicationLayer.Abstractions.Providers;
using SMBBackupService.InfrastructureLayer.Implementations.Checkers;
using SMBBackupService.InfrastructureLayer.Implementations.Providers;

namespace SMBBackupService.InfrastructureLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<AbstractSettingsDirectoriesChecker, SettingsDirectoriesChecker>();

        services.AddSingleton<ApplicationDirectoryProvider>();
        services.AddSingleton<ILogsFileProvider, LogsFileProvider>();
        services.AddSingleton<AbstractSettingsFileProvider, SettingsFileProvider>();

        return services;
    }
}
