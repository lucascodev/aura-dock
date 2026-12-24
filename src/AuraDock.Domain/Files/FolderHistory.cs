namespace AuraDock.Domain.Files;

public sealed class FolderHistory(string start)
{
    private readonly Stack<string> previous = new();
    private readonly Stack<string> next = new();

    public string Current { get; private set; } = start;
    public bool CanGoBack => previous.Count > 0;
    public bool CanGoForward => next.Count > 0;

    public void Visit(string path)
    {
        if (path == Current) return;
        previous.Push(Current);
        next.Clear();
        Current = path;
    }

    public void GoBack() => Move(previous, next);

    public void GoForward() => Move(next, previous);

    private void Move(Stack<string> source, Stack<string> destination)
    {
        if (source.Count == 0) return;
        destination.Push(Current);
        Current = source.Pop();
    }
}
