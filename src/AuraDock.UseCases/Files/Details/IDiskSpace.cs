namespace AuraDock.UseCases.Files.Details;

public interface IDiskSpace
{
    // What the person can still use in the disk of a folder. Nothing when it does not say.
    Task<long?> GetFreeAsync(string folder);
}
