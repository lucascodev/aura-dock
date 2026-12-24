namespace AuraDock.Infrastructure.Storage.Analysis;

internal static class FileSearch
{
    private const FileAttributes OnlineOnly = (FileAttributes)0x400000 | FileAttributes.Offline;

    // Files kept only in the cloud report their full size but take no room on the disk.
    public static bool IsOnlyInCloud(FileInfo file) => (file.Attributes & OnlineOnly) != 0;

    // Links are never followed, because they lead to files that are counted somewhere else.
    public static EnumerationOptions GetOptions(bool isRecursive) => new()
    {
        IgnoreInaccessible = true,
        RecurseSubdirectories = isRecursive,
        AttributesToSkip = FileAttributes.ReparsePoint
    };
}
