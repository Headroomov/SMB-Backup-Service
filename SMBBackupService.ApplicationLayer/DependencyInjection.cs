using Microsoft.Extensions.DependencyInjection;
using SMBBackupService.ApplicationLayer.Abstractions.Providers;
using SMBBackupService.ApplicationLayer.Models.Logging;

namespace SMBBackupService.ApplicationLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<Logger>();

        return services;
    }
}
