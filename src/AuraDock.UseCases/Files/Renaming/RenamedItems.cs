using AuraDock.Domain.Files.Renaming;
using AuraDock.UseCases.Files.Changes;

namespace AuraDock.UseCases.Files.Renaming;

internal sealed class RenamedItems(IReadOnlyList<RenameStep> steps, IFileRenamer renamer) : IFileChange
{
    public ChangeKind Kind => ChangeKind.Rename;

    public async Task<IFileChange?> UndoAsync()
    {
        await Task.Run(() => renamer.Run(steps.Reverse().Select(step => step.Reverse()).ToList())).ConfigureAwait(false);
        return null;
    }
}
