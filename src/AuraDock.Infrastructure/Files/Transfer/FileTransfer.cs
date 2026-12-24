using System.IO.Compression;
using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.Infrastructure.Files.Transfer;

public sealed class FileTransfer : IFileTransfer
{
    public void Copy(IReadOnlyList<string> paths, string destination)
    {
        var isSameFolder = paths.Any(path => IsInside(path, destination));
        var flags = ShellFileOperation.AllowUndo | (isSameFolder ? ShellFileOperation.RenameOnCollision : 0);
        ShellFileOperation.Run(ShellFileOperation.Copy, paths, destination, (ushort)flags);
    }

    public void Move(IReadOnlyList<string> paths, string destination)
    {
        var moved = paths.Where(path => !IsInside(path, destination)).ToList();
        if (moved.Count > 0) ShellFileOperation.Run(ShellFileOperation.Move, moved, destination, ShellFileOperation.AllowUndo);
    }

    // Without the no-confirmation flag, Windows itself asks before erasing.
    public void DeletePermanently(IReadOnlyList<string> paths) => ShellFileOperation.Run(ShellFileOperation.Delete, paths, null, 0);

    public Task CompressAsync(IReadOnlyList<string> paths, string destination) => Task.Run(() =>
    {
        var name = paths.Count == 1 ? Path.GetFileNameWithoutExtension(paths[0]) : "Arquivos";
        var target = AvailablePath.Find(destination, name, ".zip");
        using var archive = ZipFile.Open(target, ZipArchiveMode.Create);
        foreach (var path in paths) AddEntry(archive, path);
    });

    public Task ExtractAsync(string archive, string destination) => Task.Run(() =>
    {
        try
        {
            var target = AvailablePath.Find(destination, Path.GetFileNameWithoutExtension(archive), "");
            ZipFile.ExtractToDirectory(archive, target);
            if (DownloadMark.Read(archive) is { } mark) DownloadMark.Write(target, mark);
        }
        catch (InvalidDataException exception)
        {
            throw new IOException("O arquivo compactado está corrompido ou usa um formato não suportado.", exception);
        }
    });

    private static void AddEntry(ZipArchive archive, string path)
    {
        if (File.Exists(path))
        {
            archive.CreateEntryFromFile(path, Path.GetFileName(path));
            return;
        }
        var parent = Path.GetDirectoryName(path)!;
        foreach (var file in Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories))
        {
            archive.CreateEntryFromFile(file, Path.GetRelativePath(parent, file).Replace('\\', '/'));
        }
    }

    private static bool IsInside(string path, string folder) =>
        string.Equals(Path.GetDirectoryName(path)?.TrimEnd('\\'), folder.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);
}
