namespace AuraDock.UseCases.Storage.Cleaning;

public interface IProjectLeftovers
{
    IReadOnlyList<string> GetUsualFolders();
    Task<IReadOnlyList<ProjectLeftover>> FindAsync(IReadOnlyList<string> roots, CancellationToken cancellation);
    // Deleted for good, because sending thousands of small files to the trash takes too long. Returns what was in use and stayed.
    Task<int> DeleteAsync(ProjectLeftover leftover);
}
