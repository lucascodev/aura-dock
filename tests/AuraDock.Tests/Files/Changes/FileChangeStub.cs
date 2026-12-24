using AuraDock.UseCases.Files.Changes;

namespace AuraDock.Tests.Files.Changes;

internal sealed class FileChangeStub(ChangeKind kind, IFileChange? rest = null, Exception? problem = null) : IFileChange
{
    public int Undone { get; private set; }

    public ChangeKind Kind => kind;

    public Task<IFileChange?> UndoAsync()
    {
        if (problem is not null) return Task.FromException<IFileChange?>(problem);
        Undone++;
        return Task.FromResult(rest);
    }
}
