using AuraDock.Domain.Files;

namespace AuraDock.Infrastructure.Files.Browsing;

internal static class LocalItem
{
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
        info.LastWriteTime);
}
