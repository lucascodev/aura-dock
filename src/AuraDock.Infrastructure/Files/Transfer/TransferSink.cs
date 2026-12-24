using AuraDock.Infrastructure.Native.ShellObjects;
using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.Infrastructure.Files.Transfer;

// Windows tells here where each item ended up, which is not always where it was asked to go.
internal sealed class TransferSink : IFileOperationProgressSink
{
    private const uint FileSystemPath = 0x80058000;
    private const int Done = 0;

    private readonly HashSet<string> asked = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> taken = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<TransferredItem> items = [];
    private bool hasLoss;

    public void Expect(string path, string? target)
    {
        asked.Add(Path.GetFullPath(path));
        if (target is not null && Path.Exists(target)) taken.Add(Path.GetFullPath(target));
    }

    public TransferResult GetResult(bool wasStopped) => new(items, hasLoss, wasStopped);

    public int PostMoveItem(uint flags, IShellItem item, IShellItem destination, nint name, int result, IShellItem? created) => Add(item, result, created);

    public int PostCopyItem(uint flags, IShellItem item, IShellItem destination, nint name, int result, IShellItem? created) => Add(item, result, created);

    public int PostDeleteItem(uint flags, IShellItem item, int result, IShellItem? created)
    {
        // Erased for good, as in a folder of the network, which has no trash.
        if (result >= 0 && created is null) hasLoss = true;
        return Add(item, result, created);
    }

    public int StartOperations() => Done;
    public int FinishOperations(int result) => Done;
    public int PreRenameItem(uint flags, IShellItem item, nint name) => Done;
    public int PostRenameItem(uint flags, IShellItem item, nint name, int result, IShellItem? created) => Done;
    public int PreMoveItem(uint flags, IShellItem item, IShellItem destination, nint name) => Done;
    public int PreCopyItem(uint flags, IShellItem item, IShellItem destination, nint name) => Done;
    public int PreDeleteItem(uint flags, IShellItem item) => Done;
    public int PreNewItem(uint flags, IShellItem destination, nint name) => Done;
    public int PostNewItem(uint flags, IShellItem destination, nint name, nint template, uint attributes, int result, IShellItem? created) => Done;
    public int UpdateProgress(uint total, uint done) => Done;
    public int ResetTimer() => Done;
    public int PauseTimer() => Done;
    public int ResumeTimer() => Done;

    private int Add(IShellItem item, int result, IShellItem? created)
    {
        if (result < 0 || created is null || GetPath(item) is not { } from || GetPath(created) is not { } to) return Done;
        // The files inside a folder also pass here.
        if (!asked.Contains(from)) return Done;
        if (taken.Contains(to)) hasLoss = true;
        else items.Add(new TransferredItem(from, to));
        return Done;
    }

    private static string? GetPath(IShellItem item) => item.GetDisplayName(FileSystemPath, out var path) >= 0 ? path : null;
}
