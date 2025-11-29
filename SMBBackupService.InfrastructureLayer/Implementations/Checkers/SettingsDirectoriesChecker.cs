using System;
using System.Collections.Generic;
using System.Text;
using SMBBackupService.ApplicationLayer.Abstractions.Checkers;
using SMBBackupService.ApplicationLayer.Abstractions.Providers;
using SMBBackupService.ApplicationLayer.Files;
using SMBBackupService.InfrastructureLayer.Implementations.Providers;

namespace SMBBackupService.InfrastructureLayer.Implementations.Checkers;

public sealed class SettingsDirectoriesChecker : AbstractSettingsDirectoriesChecker
{
    public override bool IsValid { get; protected set; }

    private readonly AbstractSettingsFileProvider _settingsFileProvider;

    public SettingsDirectoriesChecker(AbstractSettingsFileProvider settingsFileProvider)
    {
        _settingsFileProvider = settingsFileProvider;

        _settingsFileProvider.SettingsUpdated += Check;
    
        IsValid = false;    
    }

    private void Check(Settings settings)
    {
        if (Directory.Exists(settings.TargetDirectoryPath) == false)
        {
            IsValid = false;
            return;
        }

        if (Directory.Exists(settings.DestinationDirectoryPath) == false)
        {
            IsValid = false;
            return;
        }

        IsValid = true;
    }
}
