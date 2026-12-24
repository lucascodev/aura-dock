using AuraDock.Domain.Files;

namespace AuraDock.Infrastructure.Files.Browsing;

internal static class LocalItem
{
    private const FileAttributes RecallOnOpen = (FileAttributes)0x40000;
    private const FileAttributes RecallOnRead = (FileAttributes)0x400000;
    private const FileAttributes OnlineOnly = FileAttributes.Offline | RecallOnOpen | RecallOnRead;

    public static FileItem? Find(string path)
    {
        if (Directory.Exists(path)) return Create(new DirectoryInfo(path));
        return File.Exists(path) ? Create(new FileInfo(path)) : null;
    }

    public static FileItem Create(FileSystemInfo info) => new(
        info.Name,
        info.FullName,
        info is DirectoryInfo,
        info is FileInfo { Exists: true } file ? file.Length : 0,
        info.LastWriteTime)
    {
        IsOnlineOnly = (info.Attributes & OnlineOnly) != 0
    };
}
