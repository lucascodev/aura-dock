using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.ShellObjects;
using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.Infrastructure.Files.Transfer;

// Needs a single-threaded apartment.
internal static class ShellFileOperation
{
    public const uint AllowUndo = 0x40;
    public const uint NoConfirmation = 0x10;
    public const uint RenameOnCollision = 0x8;
    public const uint WarnBeforePermanentDelete = 0x4000;
    public const uint RecycleOnDelete = 0x80000;

    public static TransferResult Copy(IReadOnlyList<string> paths, string destination, uint flags) => Run(flags, (operation, sink) =>
    {
        var folder = Open(destination);
        foreach (var path in paths)
        {
            operation.CopyItem(Open(path), folder, null, null);
            sink.Expect(path, Path.Combine(destination, Path.GetFileName(path)));
        }
    });

    public static TransferResult Move(IReadOnlyList<string> paths, string destination, uint flags) =>
        MoveTo(paths.Select(path => new TransferredItem(path, Path.Combine(destination, Path.GetFileName(path)))).ToList(), flags);

    public static TransferResult MoveTo(IReadOnlyList<TransferredItem> items, uint flags) => Run(flags, (operation, sink) =>
    {
        foreach (var folder in items.GroupBy(item => Path.GetDirectoryName(item.To)!, StringComparer.OrdinalIgnoreCase))
        {
            var destination = Open(folder.Key);
            foreach (var item in folder)
            {
                operation.MoveItem(Open(item.From), destination, Path.GetFileName(item.To), null);
                sink.Expect(item.From, item.To);
            }
        }
    });

    public static TransferResult Delete(IReadOnlyList<string> paths, uint flags) => Run(flags, (operation, sink) =>
    {
        foreach (var path in paths)
        {
            operation.DeleteItem(Open(path), null);
            sink.Expect(path, null);
        }
    });

    private static TransferResult Run(uint flags, Action<IFileOperation, TransferSink> prepare)
    {
        var operation = (IFileOperation)new FileOperation();
        var sink = new TransferSink();
        operation.SetOperationFlags(flags);
        operation.Advise(sink);
        prepare(operation, sink);
        var result = operation.PerformOperations();
        var wasStopped = operation.GetAnyOperationsAborted();
        if (result < 0 && !wasStopped) throw new IOException(T("Windows did not finish the operation. One of the items may be in use or protected."));
        return sink.GetResult(wasStopped);
    }

    private static IShellItem Open(string path)
    {
        var id = typeof(IShellItem).GUID;
        Shell32.SHCreateItemFromParsingName(Path.GetFullPath(path), 0, ref id, out IShellItem item);
        return item;
    }
}
