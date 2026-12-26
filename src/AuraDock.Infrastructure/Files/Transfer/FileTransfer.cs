using System.IO.Compression;
using AuraDock.Domain.Files.Archives;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Files.Archives;
using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.Infrastructure.Files.Transfer;

public sealed class FileTransfer : IFileTransfer
{
    public Task<TransferResult> CopyAsync(IReadOnlyList<string> paths, string destination)
    {
        var isSameFolder = paths.Any(path => IsInside(path, destination));
        var flags = ShellFileOperation.AllowUndo | (isSameFolder ? ShellFileOperation.RenameOnCollision : 0);
        return RunAsync(() => ShellFileOperation.Copy(paths, destination, flags));
    }

    public Task<TransferResult> MoveAsync(IReadOnlyList<string> paths, string destination)
    {
        var moved = paths.Where(path => !IsInside(path, destination)).ToList();
        return moved.Count > 0 ? RunAsync(() => ShellFileOperation.Move(moved, destination, ShellFileOperation.AllowUndo)) : Task.FromResult(TransferResult.Nothing);
    }

    public Task<TransferResult> PutBackAsync(IReadOnlyList<TransferredItem> items) => RunAsync(() =>
    {
        var present = items.Where(item => Path.Exists(item.From)).ToList();
        if (present.Count == 0) throw new FileNotFoundException(T("The item is no longer there."));
        if (present.FirstOrDefault(item => Path.Exists(item.To)) is { } blocked) throw new IOException(T($"There is already an item named \"{Path.GetFileName(blocked.To)}\" in the original folder."));
        foreach (var item in present) Directory.CreateDirectory(Path.GetDirectoryName(item.To)!);
        return ShellFileOperation.MoveTo(present, ShellFileOperation.AllowUndo);
    });

    // Without the no-confirmation flag, Windows itself asks before erasing.
    public Task DeletePermanentlyAsync(IReadOnlyList<string> paths) => RunAsync(() => ShellFileOperation.Delete(paths, 0));

    public Task<string> CompressAsync(IReadOnlyList<string> paths, string destination) => Task.Run(() =>
    {
        var name = paths.Count == 1 ? Path.GetFileNameWithoutExtension(paths[0]) : T("Files");
        var target = AvailablePath.Find(destination, name, ".zip");
        using var archive = ZipFile.Open(target, ZipArchiveMode.Create);
        foreach (var path in paths) AddEntry(archive, path);
        return target;
    });

    public bool CanExtract(string name) => ArchiveName.IsZip(name) || (ArchiveName.IsOther(name) && ArchiveSupport.IsAvailable);

    public Task<string> ExtractAsync(string archive, string destination) => Task.Run(() =>
    {
        var target = AvailablePath.Find(destination, ArchiveName.GetFolderName(Path.GetFileName(archive)), "");
        try
        {
            if (ArchiveName.IsZip(archive)) ZipFile.ExtractToDirectory(archive, target);
            else ArchiveExtractor.Extract(archive, target);
            if (DownloadMark.Read(archive) is { } mark) DownloadMark.Write(target, mark);
            return target;
        }
        catch (InvalidDataException exception)
        {
            DeleteIncomplete(target);
            throw new IOException(T("The compressed file is damaged or uses an unsupported format."), exception);
        }
        catch
        {
            DeleteIncomplete(target);
            throw;
        }
    });

    // Half of the files would look like all of them. The folder is new, so nothing of the person is in it.
    private static void DeleteIncomplete(string target)
    {
        try
        {
            if (Directory.Exists(target)) Directory.Delete(target, true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Another program is reading one of the files. The person still sees why the extraction stopped.
        }
    }

    // Closing Aura Dock in the middle would leave half of a file behind, so the program waits for the end.
    private static Task<TransferResult> RunAsync(Func<TransferResult> operation) => StaThread.RunAsync(operation, true);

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
