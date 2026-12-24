using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.ShellObjects;
using AuraDock.UseCases.Files.Transfer;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.Infrastructure.Files.Transfer;

public sealed class RecycleBin : ITrash
{
    private const int RecycleBinFolder = 10;
    private const int OriginalFolderColumn = 1;
    private const int DeletedAtColumn = 2;
    private const int SizeColumn = 3;
    private const uint EmptyWithoutPrompts = 0x7;

    public TrashSummary GetSummary()
    {
        var info = new RecycleBinInfo { Length = Marshal.SizeOf<RecycleBinInfo>() };
        return Shell32.SHQueryRecycleBinW(null, ref info) == 0 ? new TrashSummary(info.Count, info.Bytes) : new TrashSummary(0, 0);
    }

    public IReadOnlyList<TrashItem> GetItems()
    {
        var result = new List<TrashItem>();
        dynamic folder = OpenFolder();
        foreach (dynamic item in folder.Items())
        {
            result.Add(new TrashItem(
                (string)item.Name,
                Clean((string)folder.GetDetailsOf(item, OriginalFolderColumn)),
                Clean((string)folder.GetDetailsOf(item, DeletedAtColumn)),
                (bool)item.IsFolder ? "" : Clean((string)folder.GetDetailsOf(item, SizeColumn)),
                (string)item.Path,
                (bool)item.IsFolder));
        }
        return result;
    }

    public void Restore(TrashItem item)
    {
        dynamic folder = OpenFolder();
        foreach (dynamic candidate in folder.Items())
        {
            if ((string)candidate.Path != item.Path) continue;
            candidate.InvokeVerb("undelete");
            return;
        }
    }

    public void Empty() => Shell32.SHEmptyRecycleBinW(0, null, EmptyWithoutPrompts);

    public Task<TransferResult> MoveToTrashAsync(IReadOnlyList<string> paths) => StaThread.RunAsync(() =>
    {
        const uint flags = ShellFileOperation.AllowUndo | ShellFileOperation.RecycleOnDelete | ShellFileOperation.NoConfirmation | ShellFileOperation.WarnBeforePermanentDelete;
        var present = paths.Where(Path.Exists).ToList();
        if (present.Count == 0) throw new FileNotFoundException(T("The item is no longer there."));
        return ShellFileOperation.Delete(present, flags);
    }, true);

    private static dynamic OpenFolder()
    {
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application")!)!;
        return shell.NameSpace(RecycleBinFolder);
    }

    // Explorer wraps dates with invisible direction marks.
    private static string Clean(string text) => text.Replace("\u200E", "").Replace("\u200F", "");
}
