using System.Windows;
using SMBBackupService.ApplicationLayer.Logs.Entities;
using SMBBackupService.ApplicationLayer.Logs.Entities.Enums;
using SMBBackupService.ApplicationLayer.Models.Logging;
using SMBBackupService.CustomControls;

namespace SMBBackupService.Panels;

/// <summary>
/// Логика взаимодействия для JournalWindow.xaml
/// </summary>
public partial class JournalWindow : Window
{
    private readonly ClassLogger<JournalWindow> _logger;

    public JournalWindow(Logger logger)
    {
        _logger = new ClassLogger<JournalWindow>(logger);

        JournalBox = new JournalBox();

        InitializeComponent();
        JournalBox.Initialize(logger);

        _logger.WriteMessage(nameof(MainWindow), LogLevel.Information, $"Окно журнала инициализировано.");
    }
}
