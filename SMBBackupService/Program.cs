using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SMBBackupService.ApplicationLayer;
using SMBBackupService.ApplicationLayer.Abstractions.Providers;
using SMBBackupService.ApplicationLayer.Models;
using SMBBackupService.InfrastructureLayer;
using SMBBackupService.Panels;

namespace SMBBackupService;

public sealed class Program
{
    [STAThread]
    public static void Main()
    {
        IHostBuilder hostBuilder = Host.CreateDefaultBuilder();

        hostBuilder.ConfigureServices(services => services.AddPresentation()
                                                          .AddApplication()
                                                          .AddInfrastructure());

        IHost host = hostBuilder.Build();

        App app = host.Services.GetService<App>() ?? throw new NullReferenceException();
        ILogsFileProvider logsFileProvider = host.Services.GetService<ILogsFileProvider>() ?? throw new NullReferenceException();

        app.Run();

        logsFileProvider.Dispose();
    }
}
