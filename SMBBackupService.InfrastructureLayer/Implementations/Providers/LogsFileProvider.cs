using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using SMBBackupService.ApplicationLayer.Abstractions.Providers;
using SMBBackupService.ApplicationLayer.Logs.Entities;

namespace SMBBackupService.InfrastructureLayer.Implementations.Providers;

public sealed class LogsFileProvider : ILogsFileProvider
{
    public const string DIRECTORY_NAME = "Logs";

    private readonly ApplicationDirectoryProvider _applicationDirectoryProvider;

    private BlockingCollection<LogUnit> _messagesToWriteQueue;
    private Thread _workerThread;

    public LogsFileProvider(ApplicationDirectoryProvider applicationDirectoryProvider)
    {
        _applicationDirectoryProvider = applicationDirectoryProvider;

        Initialize();
    }

    private void Initialize()
    {
        _messagesToWriteQueue = new BlockingCollection<LogUnit>();
        _workerThread = new Thread(WriteMessages);

        _workerThread.Start();
    }

    public void Dispose()
    {
        _messagesToWriteQueue.CompleteAdding();

        _workerThread.Join();
    }

    public void EnqueueMessageToWrite(LogUnit logUnit) => _messagesToWriteQueue.Add(logUnit);

    private void WriteMessages()
    {
        string saveDirectoryPath = GenerateLogSaveDirectoryPath();

        if (Directory.Exists(saveDirectoryPath) == false)
            Directory.CreateDirectory(saveDirectoryPath);

        foreach (LogUnit logUnit in _messagesToWriteQueue.GetConsumingEnumerable())
        {
            string text = $"{logUnit.Timestamp.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture)} " +
                          $"[{logUnit.LogLevel.ToString()}] " +
                          $"{logUnit.Caller}: " +
                          $"{logUnit.Message}";

            string saveFilePath = GenerateLogSaveFilePath(saveDirectoryPath, logUnit.Timestamp);

            using (FileStream stream = new FileStream(saveFilePath, FileMode.Append, FileAccess.Write, FileShare.Read))
            using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8))
                writer.WriteLine(text);
        }
    }

    private string GenerateLogSaveFilePath(string saveDirectoryPath, DateTime dateTime) => Path.Combine(saveDirectoryPath,
                                                                                                        $"log_{dateTime.ToString("dd.MM.yyyy")}.txt");

    private string GenerateLogSaveDirectoryPath() => Path.Combine(_applicationDirectoryProvider.ApplicationDirectory,
                                                                  DIRECTORY_NAME);
}