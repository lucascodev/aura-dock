using AuraDock.UseCases.Files.Changes;

namespace AuraDock.Tests.Files.Changes;

public sealed class FileHistoryTests
{
    private readonly FileHistory history = new();

    [Fact]
    public async Task UndoesFromTheLastToTheFirst()
    {
        var (first, second) = (new FileChangeStub(ChangeKind.Copy), new FileChangeStub(ChangeKind.Move));
        history.Add(first);
        history.Add(second);

        await history.UndoAsync();

        Assert.Equal((0, 1), (first.Undone, second.Undone));
        Assert.Equal(ChangeKind.Copy, history.Last);
    }

    [Fact]
    public async Task WhatWasLeftHalfwayIsTheNextToBeUndone()
    {
        var left = new FileChangeStub(ChangeKind.Move);
        history.Add(new FileChangeStub(ChangeKind.Move, left));

        await history.UndoAsync();
        await history.UndoAsync();

        Assert.Equal(1, left.Undone);
        Assert.Null(history.Last);
    }

    [Fact]
    public async Task AProblemThatMayPassKeepsTheChange()
    {
        history.Add(new FileChangeStub(ChangeKind.Move, problem: new IOException()));

        Assert.True(await FailsAsync());

        Assert.Equal(ChangeKind.Move, history.Last);
    }

    [Fact]
    public async Task AChangeThatCanNeverBeUndoneDoesNotHoldTheOlderOnes()
    {
        history.Add(new FileChangeStub(ChangeKind.Copy));
        history.Add(new FileChangeStub(ChangeKind.Move, problem: new FileNotFoundException()));

        Assert.True(await FailsAsync());

        Assert.Equal(ChangeKind.Copy, history.Last);
    }

    [Fact]
    public async Task KeepsOnlyTheLastTwenty()
    {
        foreach (var _ in Enumerable.Range(0, 30)) history.Add(new FileChangeStub(ChangeKind.Create));

        var count = 0;
        for (; history.Last is not null; count++) await history.UndoAsync();

        Assert.Equal(20, count);
    }

    private async Task<bool> FailsAsync()
    {
        try
        {
            await history.UndoAsync();
            return false;
        }
        catch (IOException)
        {
            return true;
        }
    }
}
