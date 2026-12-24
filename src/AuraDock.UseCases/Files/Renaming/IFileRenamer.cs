using AuraDock.Domain.Files.Renaming;

namespace AuraDock.UseCases.Files.Renaming;

public interface IFileRenamer
{
    IReadOnlySet<string> GetNames(string folder);

    // All of the steps or none of them. A file that is in the way is never replaced.
    void Run(IReadOnlyList<RenameStep> steps);
}
