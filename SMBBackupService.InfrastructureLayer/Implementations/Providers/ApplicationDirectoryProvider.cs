namespace SMBBackupService.InfrastructureLayer.Implementations.Providers;

public sealed class ApplicationDirectoryProvider
{
    public const string APPLICATION_NAME = nameof(SMBBackupService);

    public readonly string ApplicationDirectory;

    public ApplicationDirectoryProvider()
    {
        ApplicationDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                            APPLICATION_NAME);
    }
}
