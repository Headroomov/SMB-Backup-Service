using System.IO;
using System.Windows;
using System.Windows.Controls;
using SMBBackupService.ApplicationLayer.Abstractions.Providers;
using SMBBackupService.ApplicationLayer.Extensions;
using SMBBackupService.ApplicationLayer.Files;
using SMBBackupService.ApplicationLayer.Logs.Entities;
using SMBBackupService.ApplicationLayer.Logs.Entities.Enums;
using SMBBackupService.ApplicationLayer.Models.Logging;
using SMBBackupService.Extensions;
using SMBBackupService.InfrastructureLayer.Implementations.Providers;

namespace SMBBackupService.Panels;

/// <summary>
/// Логика взаимодействия для SettingsWindow.xaml
/// </summary>
public partial class SettingsWindow : Window
{
    private readonly ClassLogger<SettingsWindow> _logger;
    private readonly AbstractSettingsFileProvider _settingsFileProvider;

    private string? _backupFrequencyTextBoxValidationError;
    private string? _targetDirectoryPathTextBoxValidationError;
    private string? _destinationDirectoryPathTextBoxValidationError;

    public SettingsWindow(Logger logger, AbstractSettingsFileProvider settingsFileProvider)
    {
        _logger = new ClassLogger<SettingsWindow>(logger);
        _settingsFileProvider = settingsFileProvider;

        _settingsFileProvider.SettingsUpdated += OnSettingsUpdated;

        InitializeComponent();

        _logger.WriteMessage(nameof(SettingsWindow), LogLevel.Information, $"Окно настроек инициализировано.");
    }

    public void Initialize() => Initialize(_settingsFileProvider.Settings ?? throw new NullReferenceException());

    private void Initialize(Settings settings)
    {
        Reset();

        BackupFrequencyTextBox.Text = TimeSpanExtensions.ToDurationString(settings.BackupFrequency);
        TargetDirectoryPathTextBox.Text = settings.TargetDirectoryPath;
        DestinationDirectoryPathTextBox.Text = settings.DestinationDirectoryPath;
    }

    public void Reset()
    {
        BackupFrequencyTextBox.ClearValidationError();
        TargetDirectoryPathTextBox.ClearValidationError();
        DestinationDirectoryPathTextBox.ClearValidationError();

        BackupFrequencyTextBox.Text = string.Empty;
        TargetDirectoryPathTextBox.Text = string.Empty;
        DestinationDirectoryPathTextBox.Text = string.Empty;

        _backupFrequencyTextBoxValidationError = null;
        _targetDirectoryPathTextBoxValidationError = null;
        _destinationDirectoryPathTextBoxValidationError = null;

        SaveButton.IsEnabled = false;
    }

    private Settings GetData() => new Settings()
    {
        BackupFrequency = TimeSpanExtensions.ParseDuration(BackupFrequencyTextBox.Text),
        TargetDirectoryPath = TargetDirectoryPathTextBox.Text,
        DestinationDirectoryPath = DestinationDirectoryPathTextBox.Text,
    };

    private void OnSettingsUpdated(Settings settings) => Initialize(settings);

    private void BackupFrequencyTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        //if (TimeSpanExtensions.TryParseDuration(BackupFrequencyTextBox.Text, out _) == false)
        //    _backupFrequencyTextBoxValidationError = "Ошибка формата";
        //else
        //    _backupFrequencyTextBoxValidationError = null;

        ValidateFields();
        UpdateValidationHighlights();
        UpdateSaveButtonState();
    }

    private void TargetDirectoryPathTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        ValidateFields();
        UpdateValidationHighlights();
        UpdateSaveButtonState();
    }

    private void DestinationDirectoryPathTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        ValidateFields();
        UpdateValidationHighlights();
        UpdateSaveButtonState();
    }

    private void UpdateSaveButtonState() => SaveButton.IsEnabled = HasValidationErrors() == false;

    private void UpdateValidationHighlights()
    {
        BackupFrequencyTextBox.SetValidationError(_backupFrequencyTextBoxValidationError);
        TargetDirectoryPathTextBox.SetValidationError(_targetDirectoryPathTextBoxValidationError);
        DestinationDirectoryPathTextBox.SetValidationError(_destinationDirectoryPathTextBoxValidationError);
    }

    private void ValidateFields()
    {
        _backupFrequencyTextBoxValidationError = TimeSpanExtensions.TryParseDuration(BackupFrequencyTextBox.Text, out _) == false ? "Неверный формат" : null;
        _targetDirectoryPathTextBoxValidationError = string.IsNullOrEmpty(TargetDirectoryPathTextBox.Text) == true ? "Не должен быть пустым" : null;
        _destinationDirectoryPathTextBoxValidationError = string.IsNullOrEmpty(DestinationDirectoryPathTextBox.Text) == true ? "Не должен быть пустым" : null;
    }

    private bool HasValidationErrors() => _backupFrequencyTextBoxValidationError is not null ||
                                          _targetDirectoryPathTextBoxValidationError is not null ||
                                          _destinationDirectoryPathTextBoxValidationError is not null;

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        Settings newSettings = GetData();

        if(_settingsFileProvider.TrySave(newSettings, out Exception? exception) == false)
            _logger.WriteMessage(nameof(SettingsWindow), LogLevel.Information, $"Произошла ошибка сохранения:\n{exception!.ToString()}");

        SaveButton.IsEnabled = false;
    }
}
