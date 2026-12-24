using AuraDock.UseCases.Terminal.Sessions;

namespace AuraDock.Tests.Terminal;

public sealed class FolderSyncTests
{
    private readonly FolderSync sync = new(@"C:\start");
    private readonly List<string> moves = [];

    public FolderSyncTests() => sync.Moved += moves.Add;

    [Fact]
    public void TheShellFollowsTheFolderOnTheScreen()
    {
        sync.Follow(@"C:\work");

        Assert.Equal(@"C:\work", sync.Update(@"C:\start", true));
        Assert.Null(sync.Update(@"C:\work", true));
        Assert.Empty(moves);
    }

    [Fact]
    public void WaitsForTheShellToBeFree()
    {
        sync.Follow(@"C:\work");

        Assert.Null(sync.Update(@"C:\start", false));
        Assert.Equal(@"C:\work", sync.Update(@"C:\start", true));
    }

    [Fact]
    public void WhenWaitingOnlyTheLastFolderMatters()
    {
        sync.Follow(@"C:\one");
        sync.Follow(@"C:\two");

        Assert.Equal(@"C:\two", sync.Update(@"C:\start", true));
    }

    [Fact]
    public void TheScreenFollowsTheShell()
    {
        sync.Update(@"C:\typed", true);

        Assert.Equal([@"C:\typed"], moves);
    }

    [Fact]
    public void AFolderAskedBeforeDoesNotMoveTheScreenBack()
    {
        sync.Follow(@"C:\one");
        sync.Update(@"C:\start", true);
        sync.Follow(@"C:\two");

        Assert.Equal(@"C:\two", sync.Update(@"C:\one", true));
        Assert.Empty(moves);
    }

    [Fact]
    public void WhatThePersonTypedWinsOverWhatWasWaiting()
    {
        sync.Follow(@"C:\work");
        sync.Update(@"C:\start", false);

        Assert.Null(sync.Update(@"C:\typed", true));
        Assert.Equal([@"C:\typed"], moves);
    }

    [Fact]
    public void TheSameFolderIsNotOpenedAgain()
    {
        sync.Follow(@"c:\START\");

        Assert.Null(sync.Update(@"C:\start", true));
    }

    [Fact]
    public void AFolderThatDidNotOpenIsAskedOnlyOnce()
    {
        sync.Follow(@"C:\gone");
        sync.Update(@"C:\start", true);
        sync.Follow(@"C:\gone");

        Assert.Null(sync.Update(@"C:\start", true));
    }

    [Fact]
    public void ComesBackFromAFolderOfTheNetwork()
    {
        sync.Follow(@"\\server\share");
        sync.Update(@"C:\start", true);
        sync.Follow(@"C:\start");

        Assert.Equal(@"C:\start", sync.Update(@"C:\start", true));
        Assert.Empty(moves);
    }
}
