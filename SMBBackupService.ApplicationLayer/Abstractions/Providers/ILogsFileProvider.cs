using SMBBackupService.ApplicationLayer.Logs.Entities;

namespace SMBBackupService.ApplicationLayer.Abstractions.Providers;

public interface ILogsFileProvider : IDisposable
{
    public void EnqueueMessageToWrite(LogUnit logUnit);
}
