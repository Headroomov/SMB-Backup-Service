namespace SMBBackupService.ApplicationLayer.Files;

public sealed class Settings
{
    public TimeSpan BackupFrequency { get; init; } = TimeSpan.FromDays(1);
    public string? TargetDirectoryPath { get; init; } = null;
    public string? DestinationDirectoryPath { get; init; } = null;
}
