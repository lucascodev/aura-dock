using AuraDock.Domain.Files.Places;
using AuraDock.UseCases.Files.Tags;
using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.Infrastructure.Files.Tags;

// The tags go along with the files.
public sealed class TaggedTransfer(IFileTransfer transfer, FileTags tags) : IFileTransfer
{
    public async Task<TransferResult> CopyAsync(IReadOnlyList<string> paths, string destination)
    {
        var result = await transfer.CopyAsync(paths, destination).ConfigureAwait(false);
        tags.Copy(result.Items);
        return result;
    }

    public async Task<TransferResult> MoveAsync(IReadOnlyList<string> paths, string destination)
    {
        var result = await transfer.MoveAsync(paths, destination).ConfigureAwait(false);
        tags.Move(result.Items);
        return result;
    }

    public async Task<TransferResult> PutBackAsync(IReadOnlyList<TransferredItem> items)
    {
        var result = await transfer.PutBackAsync(items).ConfigureAwait(false);
        tags.Move(result.Items);
        return result;
    }

    // A new file with the same name must not begin with the tag of the old one.
    public async Task DeletePermanentlyAsync(IReadOnlyList<string> paths)
    {
        await transfer.DeletePermanentlyAsync(paths).ConfigureAwait(false);
        var deleted = paths.Where(path => !Path.Exists(path)).ToList();
        tags.Forget(path => deleted.Any(folder => LocationPath.IsInside(path, folder)));
    }

    public Task<string> CompressAsync(IReadOnlyList<string> paths, string destination) => transfer.CompressAsync(paths, destination);

    public bool CanExtract(string name) => transfer.CanExtract(name);

    public Task<string> ExtractAsync(string archive, string destination) => transfer.ExtractAsync(archive, destination);
}
