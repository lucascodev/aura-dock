namespace AuraDock.UseCases.Files.Transfer;

public interface IFileTransfer
{
    Task<TransferResult> CopyAsync(IReadOnlyList<string> paths, string destination);
    Task<TransferResult> MoveAsync(IReadOnlyList<string> paths, string destination);

    // Leaves out what is no longer there. With a place that is taken by another item, nothing moves.
    Task<TransferResult> PutBackAsync(IReadOnlyList<TransferredItem> items);

    Task DeletePermanentlyAsync(IReadOnlyList<string> paths);
    Task<string> CompressAsync(IReadOnlyList<string> paths, string destination);
    Task<string> ExtractAsync(string archive, string destination);
}
