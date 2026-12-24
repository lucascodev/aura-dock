namespace AuraDock.UseCases.Files.Transfer;

public interface IFileTransfer
{
    void Copy(IReadOnlyList<string> paths, string destination);
    void Move(IReadOnlyList<string> paths, string destination);
    void DeletePermanently(IReadOnlyList<string> paths);
    Task CompressAsync(IReadOnlyList<string> paths, string destination);
    Task ExtractAsync(string archive, string destination);
}
