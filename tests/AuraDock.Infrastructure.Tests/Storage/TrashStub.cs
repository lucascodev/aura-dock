using AuraDock.UseCases.Files.Transfer;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.Infrastructure.Tests.Storage;

internal sealed class TrashStub : ITrash
{
    public bool WasEmptied { get; private set; }

    public TrashSummary GetSummary() => new(1, 50);

    public IReadOnlyList<TrashItem> GetItems() => [];

    public void Restore(TrashItem item)
    {
    }

    public void Empty() => WasEmptied = true;

    public Task<TransferResult> MoveToTrashAsync(IReadOnlyList<string> paths) => Task.FromResult(TransferResult.Nothing);
}
