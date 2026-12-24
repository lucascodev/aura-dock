using AuraDock.UseCases.Files.Transfer;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.Infrastructure.Tests.Files;

// A folder in the place of the trash, so the tests leave nothing in the one of the computer.
internal sealed class TrashFolder(string folder) : ITrash
{
    public TrashSummary GetSummary() => new(Directory.GetFileSystemEntries(folder).Length, 0);

    public IReadOnlyList<TrashItem> GetItems() => [];

    public void Restore(TrashItem item)
    {
    }

    public void Empty()
    {
    }

    public Task<TransferResult> MoveToTrashAsync(IReadOnlyList<string> paths)
    {
        var items = paths.Where(Path.Exists).Select(path => new TransferredItem(path, Path.Combine(folder, $"{Guid.NewGuid():N}{Path.GetExtension(path)}"))).ToList();
        if (items.Count == 0) throw new FileNotFoundException();
        foreach (var item in items) Directory.Move(item.From, item.To);
        return Task.FromResult(new TransferResult(items, false, false));
    }
}
