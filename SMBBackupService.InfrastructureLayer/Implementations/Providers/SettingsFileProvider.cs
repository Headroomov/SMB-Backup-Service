using SMBBackupService.ApplicationLayer.Abstractions.Providers;
using SMBBackupService.ApplicationLayer.Files;
using SMBBackupService.ApplicationLayer.Logs.Entities;
using SMBBackupService.ApplicationLayer.Logs.Entities.Enums;
using SMBBackupService.ApplicationLayer.Models.Logging;

namespace SMBBackupService.InfrastructureLayer.Implementations.Providers;

public sealed class SettingsFileProvider : AbstractSettingsFileProvider
{
    public const string FILE_NAME = "settings.yml";

    public override Settings? Settings { get; protected set; }

    private readonly ApplicationDirectoryProvider _applicationDirectoryProvider;
    private readonly ClassLogger<SettingsFileProvider> _logger;

    public override event Action<Settings>? SettingsUpdated;

    public SettingsFileProvider(ApplicationDirectoryProvider applicationDirectoryProvider, Logger logger)
    {
        _applicationDirectoryProvider = applicationDirectoryProvider;
        _logger = new ClassLogger<SettingsFileProvider>(logger);
    }

    public override void Load()
    {
        string filePath = GenerateFilePath();

        if (File.Exists(filePath) == true)
        {
            string fileContent = File.ReadAllText(filePath);
            Settings? settings = null;

            if (Serialization.TryDeserialize<Settings>(fileContent, out settings, out Exception? deserializeException) == false)
            {
                try
                {
                    File.Move(filePath, filePath + ".bak");
                }
                catch (Exception bakException)
                {
                    _logger.WriteMessage($"{nameof(Load)}", LogLevel.Error, $"Ошибка бэкапа старых настроек: {bakException!.ToString()}");
                }

                SaveNewSettings();
            }
            else
            {
                Settings = settings!;

                _logger.WriteMessage($"{nameof(Load)}", LogLevel.Information, $"Настройки по пути '{filePath}' - успешно загружены!");

                SettingsUpdated?.Invoke(Settings);
            }
        }
        else
        {
            SaveNewSettings();
        }
    }

    private string GenerateFilePath() => Path.Combine(_applicationDirectoryProvider.ApplicationDirectory,
                                                      FILE_NAME);

    private void SaveNewSettings()
    {
        if (TrySave(new Settings(), out Exception? saveException) == false)
            _logger.WriteMessage($"{nameof(SaveNewSettings)}", LogLevel.Error, $"Ошибка сохранения новых настроек: {saveException!.ToString()}");
    }

    public override bool TrySave(Settings settings, out Exception? exception)
    {
        Settings = settings;

        exception = null;

        try
        {
            string serializedSettings = Serialization.Serialize(settings);

            File.WriteAllText(path: GenerateFilePath(),
                              contents: serializedSettings);

            SettingsUpdated?.Invoke(settings);

            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }
}
