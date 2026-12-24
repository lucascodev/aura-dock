using AuraDock.Infrastructure.Files.Browsing;
using AuraDock.Infrastructure.Files.Transfer;
using AuraDock.Infrastructure.Launcher;
using AuraDock.Infrastructure.Tests.Common;
using AuraDock.UseCases.Files.Changes;

namespace AuraDock.Infrastructure.Tests.Files;

// Real files and the real copy of Windows, because what matters is that none of them is lost.
public sealed class ChangeFilesTests : IDisposable
{
    private readonly TemporaryFolder files = new();
    private readonly FileHistory history = new();
    private readonly TrashFolder trash;
    private readonly ChangeFiles changes;

    public ChangeFilesTests()
    {
        trash = new TrashFolder(files.CreateFolder("trash"));
        var system = new LocalFileSystem(new DriveCatalog(), new NetworkNeighborhood(), new LinuxDistributionCatalog(), new LaunchFocus());
        changes = new ChangeFiles(system, new FileTransfer(), trash, history);
        files.CreateFile("from/one.txt", "one");
        files.CreateFile("from/album/two.txt", "two");
        files.CreateFolder("to");
    }

    [Fact]
    public async Task UndoingACopyTakesOnlyTheCopiesToTheTrash()
    {
        if (!OperatingSystem.IsWindows()) return;
        await changes.CopyAsync([GetPath("from/one.txt"), GetPath("from/album")], GetPath("to"));
        Assert.Equal("two", Read("to/album/two.txt"));
        Assert.Equal(ChangeKind.Copy, history.Last);

        await history.UndoAsync();

        Assert.Empty(Directory.GetFileSystemEntries(GetPath("to")));
        Assert.Equal(2, trash.GetSummary().Count);
        Assert.Equal("one", Read("from/one.txt"));
        Assert.Null(history.Last);
    }

    [Fact]
    public async Task ACopyInTheSameFolderIsUndoneAndTheOriginalStays()
    {
        if (!OperatingSystem.IsWindows()) return;
        await changes.CopyAsync([GetPath("from/one.txt")], GetPath("from"));
        Assert.Equal(2, Directory.GetFiles(GetPath("from")).Length);

        await history.UndoAsync();

        Assert.Equal(GetPath("from/one.txt"), Assert.Single(Directory.GetFiles(GetPath("from"))));
    }

    [Fact]
    public async Task UndoingAMovePutsEverythingBackEvenWhenTheFolderIsGone()
    {
        if (!OperatingSystem.IsWindows()) return;
        await changes.MoveAsync([GetPath("from/one.txt"), GetPath("from/album")], GetPath("to"));
        Directory.Delete(GetPath("from"));

        await history.UndoAsync();

        Assert.Equal("one", Read("from/one.txt"));
        Assert.Equal("two", Read("from/album/two.txt"));
        Assert.Empty(Directory.GetFileSystemEntries(GetPath("to")));
    }

    [Fact]
    public async Task UndoingAMoveNeverReplacesAFileThatTookThePlace()
    {
        if (!OperatingSystem.IsWindows()) return;
        await changes.MoveAsync([GetPath("from/one.txt"), GetPath("from/album")], GetPath("to"));
        files.CreateFile("from/one.txt", "new");

        Assert.True(await FailsAsync());
        Assert.Equal("new", Read("from/one.txt"));
        Assert.Equal("one", Read("to/one.txt"));
        Assert.True(Directory.Exists(GetPath("to/album")));

        File.Delete(GetPath("from/one.txt"));
        await history.UndoAsync();
        Assert.Equal("one", Read("from/one.txt"));
    }

    [Fact]
    public async Task WhatWentToTheTrashComesBack()
    {
        if (!OperatingSystem.IsWindows()) return;
        await changes.MoveToTrashAsync([GetPath("from/one.txt"), GetPath("from/album")]);
        Assert.False(Directory.Exists(GetPath("from/album")));

        await history.UndoAsync();

        Assert.Equal("one", Read("from/one.txt"));
        Assert.Equal("two", Read("from/album/two.txt"));
    }

    [Fact]
    public async Task ANewFolderWithFilesInsideGoesToTheTrashWithThem()
    {
        changes.CreateFolder(GetPath("to"), "New");
        files.CreateFile("to/New/later.txt");

        await history.UndoAsync();

        Assert.Empty(Directory.GetFileSystemEntries(GetPath("to")));
        Assert.True(File.Exists(Path.Combine(Assert.Single(Directory.GetDirectories(GetPath("trash"))), "later.txt")));
    }

    [Fact]
    public async Task AFolderThatJoinedAnotherIsNotUndoneAndHoldsItsPlace()
    {
        if (!OperatingSystem.IsWindows()) return;
        changes.CreateTextFile(GetPath("to"), "older");
        files.CreateFile("to/album/three.txt", "three");
        await changes.CopyAsync([GetPath("from/album")], GetPath("to"));
        Assert.Equal("two", Read("to/album/two.txt"));

        Assert.True(await FailsAsync());
        Assert.Equal("three", Read("to/album/three.txt"));
        Assert.True(File.Exists(GetPath("to/older.txt")));

        await history.UndoAsync();
        Assert.False(File.Exists(GetPath("to/older.txt")));
    }

    public void Dispose() => files.Dispose();

    private string GetPath(string name) => files.GetPath(name);

    private string Read(string name) => File.ReadAllText(GetPath(name));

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
