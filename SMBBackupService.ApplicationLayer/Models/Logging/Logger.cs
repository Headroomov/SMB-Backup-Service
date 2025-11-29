using SMBBackupService.ApplicationLayer.Abstractions.Providers;
using SMBBackupService.ApplicationLayer.Logs.Entities;
using SMBBackupService.ApplicationLayer.Logs.Entities.Enums;

namespace SMBBackupService.ApplicationLayer.Models.Logging;

public sealed class Logger
{
    public event Action<LogUnit>? MessageAdded;

    private readonly ILogsFileProvider _logsFileProvider;

    public Logger(ILogsFileProvider logsFileProvider)
    {
        _logsFileProvider = logsFileProvider;
    }

    public void WriteMessage(LogUnit logUnit)
    {
        _logsFileProvider.EnqueueMessageToWrite(logUnit);

        MessageAdded?.Invoke(logUnit);
    }

    public void WriteMessage(string callClassName, string callMethodName, LogLevel logLevel, string message) => WriteMessage(new LogUnit(timestamp: DateTime.Now,
                                                                                                                                         logLevel: logLevel,
                                                                                                                                         caller: $"{callClassName}.{callMethodName}()",
                                                                                                                                         threadId: Environment.CurrentManagedThreadId,
                                                                                                                                         message: message));
}
