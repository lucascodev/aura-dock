using AuraDock.UseCases.Theming;

namespace AuraDock.Tests.Theming;

public sealed class EditHistoryTests
{
    // Dragging a slider makes many changes, and they are undone as one.
    [Fact]
    public void UndoesAWholeMovementAtOnce()
    {
        var history = new EditHistory<int>(0);
        history.Apply(1, "size");
        history.Apply(2, "size");
        history.EndGroup();
        history.Apply(3, "size");

        history.Undo();
        Assert.Equal(2, history.Current);

        history.Undo();
        Assert.Equal(0, history.Current);
        Assert.False(history.CanUndo);
    }
}
