namespace AuraDock.UseCases.Files.Changes;

public interface IFileChange
{
    ChangeKind Kind { get; }

    // Returns what is still left to undo when the person stops in the middle. Fails with FileNotFoundException when it can never be undone.
    Task<IFileChange?> UndoAsync();
}
