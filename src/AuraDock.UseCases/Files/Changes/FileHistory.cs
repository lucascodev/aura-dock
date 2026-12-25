namespace AuraDock.UseCases.Files.Changes;

// One for the whole program, so what was done in a window can be undone in another.
public sealed class FileHistory
{
    private const int Capacity = 20;

    private readonly Lock access = new();
    private readonly LinkedList<IFileChange> changes = new();
    // Holding Ctrl+Z asks for the next one before the first has finished.
    private readonly SemaphoreSlim turn = new(1, 1);

    // Comes from the thread where the files changed.
    public event Action? Changed;

    public ChangeKind? Last
    {
        get
        {
            lock (access) return changes.Last?.Value.Kind;
        }
    }

    public void Add(IFileChange change)
    {
        lock (access)
        {
            changes.AddLast(change);
            if (changes.Count > Capacity) changes.RemoveFirst();
        }
        Changed?.Invoke();
    }

    public async Task UndoAsync()
    {
        await turn.WaitAsync().ConfigureAwait(false);
        try
        {
            if (GetLast() is { } last) await UndoAsync(last).ConfigureAwait(false);
        }
        finally
        {
            turn.Release();
        }
    }

    private async Task UndoAsync(IFileChange change)
    {
        try
        {
            Replace(change, await change.UndoAsync().ConfigureAwait(false));
        }
        catch (FileNotFoundException)
        {
            // It will never work again, and would stay in front of the older ones.
            Replace(change, null);
            throw;
        }
    }

    private IFileChange? GetLast()
    {
        lock (access) return changes.Last?.Value;
    }

    private void Replace(IFileChange change, IFileChange? rest)
    {
        lock (access)
        {
            if (changes.Find(change) is not { } place) return;
            if (rest is not null) changes.AddAfter(place, rest);
            changes.Remove(place);
        }
        Changed?.Invoke();
    }
}
