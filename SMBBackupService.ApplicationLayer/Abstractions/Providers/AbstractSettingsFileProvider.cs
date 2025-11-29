using SMBBackupService.ApplicationLayer.Files;

namespace SMBBackupService.ApplicationLayer.Abstractions.Providers;

public abstract class AbstractSettingsFileProvider
{
    public abstract Settings? Settings { get; protected set; }

    public abstract event Action<Settings> SettingsUpdated;

    public abstract void Load();

    public abstract bool TrySave(Settings settings, out Exception? exception);
}
