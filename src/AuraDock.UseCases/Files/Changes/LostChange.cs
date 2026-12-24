namespace AuraDock.UseCases.Files.Changes;

// Holds the place of a change that cannot be undone. Without it, Ctrl+Z would undo an older one, which is not what the person expects.
internal sealed class LostChange(ChangeKind kind) : IFileChange
{
    public ChangeKind Kind => kind;

    public Task<IFileChange?> UndoAsync() =>
        throw new FileNotFoundException(T("This change cannot be undone, because items were replaced, joined with others or erased for good. Nothing was changed."));
}
