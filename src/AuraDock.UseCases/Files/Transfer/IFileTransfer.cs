namespace AuraDock.UseCases.Files.Transfer;

public interface IFileTransfer
{
    Task CopyAsync(IReadOnlyList<string> paths, string destination);
    Task MoveAsync(IReadOnlyList<string> paths, string destination);
    Task DeletePermanentlyAsync(IReadOnlyList<string> paths);
    Task CompressAsync(IReadOnlyList<string> paths, string destination);
    Task ExtractAsync(string archive, string destination);
}
