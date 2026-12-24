using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.UseCases.Files.Changes;

// Also serves what went to the trash, which is one more place where the items are.
internal sealed class MovedItems(ChangeKind kind, IReadOnlyList<TransferredItem> items, IFileTransfer transfer) : IFileChange
{
    public ChangeKind Kind => kind;

    public async Task<IFileChange?> UndoAsync()
    {
        var result = await transfer.PutBackAsync(items.Select(item => new TransferredItem(item.To, item.From)).ToList()).ConfigureAwait(false);
        if (!result.WasStopped) return null;
        var returned = result.Items.Select(item => item.From).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var left = items.Where(item => !returned.Contains(item.To)).ToList();
        return left.Count > 0 ? new MovedItems(kind, left, transfer) : null;
    }
}
