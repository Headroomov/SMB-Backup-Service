using System.ComponentModel;
using System.Windows;
using SMBBackupService.ApplicationLayer.Abstractions.Checkers;
using SMBBackupService.ApplicationLayer.Abstractions.Providers;
using SMBBackupService.ApplicationLayer.Logs.Entities;
using SMBBackupService.ApplicationLayer.Logs.Entities.Enums;
using SMBBackupService.ApplicationLayer.Models.Backup;
using SMBBackupService.ApplicationLayer.Models.Backuping.Entities;
using SMBBackupService.ApplicationLayer.Models.Logging;
using SMBBackupService.InfrastructureLayer.Implementations.Checkers;
using SMBBackupService.InfrastructureLayer.Implementations.Providers;

namespace SMBBackupService.Panels;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly ClassLogger<MainWindow> _logger;
    private readonly BackupModel _backupModel;
    private readonly AbstractSettingsDirectoriesChecker _settingsDirectoriesChecker;

    private readonly JournalWindow _journalWindow;
    private readonly SettingsWindow _settingsWindow;

    public MainWindow(Logger logger, AbstractSettingsFileProvider settingsFileProvider, AbstractSettingsDirectoriesChecker settingsDirectoriesChecker)
    {
        _logger = new ClassLogger<MainWindow>(logger);
        _backupModel = new BackupModel(logger, settingsFileProvider);
        _settingsDirectoriesChecker = settingsDirectoriesChecker;

        _backupModel.BackupTaskCompleted += OnBackupTaskCompleted;
        _backupModel.RunScheduledBackupTried += OnRunScheduledBackupTried;
        _backupModel.BackupTaskScheduled += OnBackupTaskScheduled;

        InitializeComponent();

        _journalWindow = new JournalWindow(logger);
        _settingsWindow = new SettingsWindow(logger, settingsFileProvider);

        _logger.WriteMessage(nameof(MainWindow), LogLevel.Information, $"Главное окно инициализировано.");

        settingsFileProvider.Load();
        _backupModel.Start();

        Update();
    }

    private void OnBackupTaskCompleted(BackupTaskResult result) => Dispatcher.Invoke(() =>
    {
        Update();
        UpdateResultStatus(result);
    });
    
    private void UpdateResultStatus(BackupTaskResult result)
    {
        if (result.IsCanceled == true)
            StatusTextBlock.Text = "Отменено";
        else if (result.IsFaulted == true)
            StatusTextBlock.Text = "Ошибка";
        else if (result.IsCompletedSuccessfully == true)
            StatusTextBlock.Text = "Готово";
        else
            throw new NotImplementedException();
    }

    private void OnRunScheduledBackupTried() => Dispatcher.Invoke(Update);

    private void OnBackupTaskScheduled() => Dispatcher.Invoke(Update);

    private void Update()
    {
        LastBackupDateTimeTextBlock.Text = _backupModel.LastBackupDateTime?.ToString("dd.MM.yyyy HH-mm-ss") ?? " - ";
        NextBackupDateTimeTextBlock.Text = _backupModel.NextBackupDateTime?.ToString("dd.MM.yyyy HH-mm-ss") ?? " - ";

        if (_backupModel.IsBackupTaskRunning == true)
        {
            if(_backupModel.IsPaused == true)
                PlayPauseButton.SwitchToPlayButton();
            else
                PlayPauseButton.SwitchToPauseButton();

            StatusTextBlock.Text = "Выполняется...";

            if(_backupModel.DoCurrentBackupTaskWorkOvertime == true)
                StatusTextBlock.Text = "Выполняется с опозданием...";
        }
        else
        {
            PlayPauseButton.IsEnabled = _settingsDirectoriesChecker.IsValid == true;
        }

        StopButton.IsEnabled = _backupModel.IsBackupTaskRunning == true;
    }

    private void OpenJournalButton_Click(object sender, RoutedEventArgs e)
    {
        OpenJournalButton.IsEnabled = false;

        _journalWindow.Closing += OnJournalWindowClosing;

        _journalWindow.Show();
    }

    private void OnJournalWindowClosing(object? sender, CancelEventArgs e)
    {
        e.Cancel = true;

        _journalWindow.Hide();

        OpenJournalButton.IsEnabled = true;
    }

    private void OpenSettingsButton_Click(object sender, RoutedEventArgs e)
    {
        OpenSettingsButton.IsEnabled = false;

        _settingsWindow.Closing += OnSettingsWindowClosing;

        _settingsWindow.Initialize();
        _settingsWindow.Show();
    }

    private void OnSettingsWindowClosing(object? sender, CancelEventArgs e)
    {
        e.Cancel = true;

        _settingsWindow.Hide();

        OpenSettingsButton.IsEnabled = true;
    }

    private void StopButton_Click(object sender, RoutedEventArgs e)
    {
        _backupModel.Stop();

        Update();
    }

    private void PlayPauseButton_PlayButtonClicked()
    {
        if (_backupModel.IsBackupTaskRunning == false)
            _backupModel.RunBackupManually();
        else
            _backupModel.Resume();

        Update();
    }

    private void PlayPauseButton_PauseButtonClicked()
    {
        _backupModel.Pause();

        Update();
    }
}