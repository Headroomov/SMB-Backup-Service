using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace SMBBackupService.ApplicationLayer.Extensions;

public static class DirectoryInfoExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<FileInfo> GetAllFiles(this DirectoryInfo directory, BlockingCollection<DirectoryInfo> missedDirectories)
    {
        FileInfo[] files;

        try
        {
            files = directory.GetFiles();
        }
        catch
        {
            missedDirectories.Add(directory);
            files = Array.Empty<FileInfo>();
        }

        foreach (FileInfo file in files)
            yield return file;

        DirectoryInfo[] subdirectories;

        try
        {
            subdirectories = directory.GetDirectories();
        }
        catch
        {
            missedDirectories.Add(directory);
            subdirectories = Array.Empty<DirectoryInfo>();
        }

        foreach (DirectoryInfo subdirectory in subdirectories)
            foreach (FileInfo file in GetAllFiles(subdirectory, missedDirectories))
                yield return file;
    }
}
