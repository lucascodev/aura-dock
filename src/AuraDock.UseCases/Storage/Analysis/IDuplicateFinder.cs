namespace AuraDock.UseCases.Storage.Analysis;

public interface IDuplicateFinder
{
    Task<IReadOnlyList<DuplicateGroup>> FindAsync(string root, CancellationToken cancellation);
}
