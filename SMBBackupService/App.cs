using System.Windows;
using SMBBackupService.Panels;

namespace SMBBackupService;

public sealed class App : Application
{
    public App(MainWindow mainWindow)
    {
        MainWindow = mainWindow;
    }

    protected override void OnStartup(StartupEventArgs startupEventArgs)
    {
        ShutdownMode = ShutdownMode.OnMainWindowClose;

        MainWindow.Show();

        base.OnStartup(startupEventArgs);
    }
}
