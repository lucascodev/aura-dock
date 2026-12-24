namespace AuraDock.UseCases.Theming;

public sealed class EditHistory<T>(T initial)
{
    private const int Capacity = 100;
    private readonly LinkedList<T> previous = new();
    private object? lastGroup;

    public T Current { get; private set; } = initial;

    public bool CanUndo => previous.Count > 0;

    // Consecutive edits of the same group, such as one slider drag, undo as a single step.
    public void Apply(T value, object? group = null)
    {
        if (group is null || !group.Equals(lastGroup))
        {
            previous.AddLast(Current);
            if (previous.Count > Capacity) previous.RemoveFirst();
        }
        lastGroup = group;
        Current = value;
    }

    public void EndGroup() => lastGroup = null;

    public void Undo()
    {
        if (previous.Last is not { } last) return;
        Current = last.Value;
        previous.RemoveLast();
        lastGroup = null;
    }
}
