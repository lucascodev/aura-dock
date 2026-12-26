using AuraDock.Domain.Files.Tags;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Files.Browsing;
using AuraDock.Infrastructure.Files.Recent;
using AuraDock.Infrastructure.Files.Tags;
using AuraDock.Infrastructure.Files.Transfer;
using AuraDock.Infrastructure.Launcher;
using AuraDock.Infrastructure.Tests.Common;
using AuraDock.UseCases.Files.Changes;
using AuraDock.UseCases.Files.Tags;

namespace AuraDock.Infrastructure.Tests.Files;

// Real files and the real copy of Windows, because what matters is that none of them is lost.
public sealed class ChangeFilesTests : IDisposable
{
    private readonly TemporaryFolder files = new();
    private readonly FileHistory history = new();
    private readonly TrashFolder trash;
    private readonly FileTags tags;
    private readonly ChangeFiles changes;

    public ChangeFilesTests()
    {
        trash = new TrashFolder(files.CreateFolder("trash"));
        tags = new FileTags(CreateRepository());
        var system = new LocalFileSystem(new DriveCatalog(), new NetworkNeighborhood(), new LinuxDistributionCatalog(), new TaggedItems(tags), new RecentFiles(files.GetPath("recent"), () => false), new LaunchFocus());
        changes = new ChangeFiles(system, new TaggedTransfer(new FileTransfer(), tags), new TaggedTrash(trash, tags), history);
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
    public async Task ADocumentFromATemplateIsNewAndUndoingKeepsTheTemplate()
    {
        if (!OperatingSystem.IsWindows()) return;
        var template = GetPath("from/one.txt");
        File.SetLastWriteTime(template, new DateTime(2020, 1, 1));
        File.SetAttributes(template, FileAttributes.ReadOnly);

        changes.CreateFromTemplate(template, GetPath("to"));
        changes.CreateFromTemplate(template, GetPath("to"));
        File.SetAttributes(template, FileAttributes.Normal);

        Assert.Equal("one", Read("to/one 2.txt"));
        Assert.False(File.GetAttributes(GetPath("to/one.txt")).HasFlag(FileAttributes.ReadOnly));
        Assert.True(File.GetLastWriteTime(GetPath("to/one.txt")) > DateTime.Now.AddMinutes(-5));

        await history.UndoAsync();

        Assert.Equal(GetPath("to/one.txt"), Assert.Single(Directory.GetFiles(GetPath("to"))));
        Assert.Equal("one", Read("from/one.txt"));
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
    public async Task APastedImageNeverReplacesAnotherAndCanBeUndone()
    {
        var now = new DateTime(2026, 12, 25, 9, 5, 3);

        changes.CreateImage(GetPath("to"), [1], now);
        changes.CreateImage(GetPath("to"), [2], now);
        Assert.Equal(1, Assert.Single(File.ReadAllBytes(GetPath("to/Image 2026-12-25 09.05.03.png"))));
        Assert.Equal(2, Assert.Single(File.ReadAllBytes(GetPath("to/Image 2026-12-25 09.05.03 2.png"))));

        await history.UndoAsync();

        Assert.Equal(GetPath("to/Image 2026-12-25 09.05.03.png"), Assert.Single(Directory.GetFiles(GetPath("to"))));
    }

    [Fact]
    public async Task ItemsGoToANewFolderAndUndoingLeavesNoTrace()
    {
        if (!OperatingSystem.IsWindows()) return;
        files.CreateFile("from/New/other.txt", "other");

        await changes.MoveToNewFolderAsync([GetPath("from/one.txt"), GetPath("from/album")], GetPath("from"), "New");
        Assert.Equal("one", Read("from/New 2/one.txt"));
        Assert.Equal("two", Read("from/New 2/album/two.txt"));
        Assert.Equal(ChangeKind.Gather, history.Last);

        await history.UndoAsync();

        Assert.Equal("one", Read("from/one.txt"));
        Assert.Equal("two", Read("from/album/two.txt"));
        Assert.False(Directory.Exists(GetPath("from/New 2")));
        Assert.Equal("other", Read("from/New/other.txt"));
        Assert.Null(history.Last);
    }

    [Fact]
    public async Task UndoingANewFolderKeepsWhatWasAddedLater()
    {
        if (!OperatingSystem.IsWindows()) return;
        await changes.MoveToNewFolderAsync([GetPath("from/one.txt")], GetPath("from"), "New");
        files.CreateFile("from/New/later.txt", "later");

        await history.UndoAsync();

        Assert.Equal("one", Read("from/one.txt"));
        Assert.Equal("later", Read("from/New/later.txt"));
    }

    [Fact]
    public async Task AnInvalidNameCreatesNoFolder()
    {
        foreach (var name in new[] { "", " . ", "a/b", @"..\outside" })
        {
            Assert.True(await FailsAsync(() => changes.MoveToNewFolderAsync([GetPath("from/one.txt")], GetPath("from"), name)));
        }
        Assert.Equal("one", Read("from/one.txt"));
        Assert.Equal(GetPath("from/album"), Assert.Single(Directory.GetDirectories(GetPath("from"))));
        Assert.Null(history.Last);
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

    [Fact]
    public async Task TheTagsGoToTheTrashWithTheFilesAndComeBack()
    {
        if (!OperatingSystem.IsWindows()) return;
        tags.Toggle([GetPath("from/one.txt"), GetPath("from/album/two.txt")], TagColor.Blue);

        await changes.MoveToTrashAsync([GetPath("from/one.txt"), GetPath("from/album")]);
        Assert.Empty(tags.Get(GetPath("from/one.txt")));

        await history.UndoAsync();
        Assert.Equal(TagColor.Blue, Assert.Single(tags.Get(GetPath("from/one.txt"))));
        Assert.Equal(TagColor.Blue, Assert.Single(tags.Get(GetPath("from/album/two.txt"))));
    }

    [Fact]
    public async Task TheTagsFollowACopyAndAMove()
    {
        if (!OperatingSystem.IsWindows()) return;
        tags.Toggle([GetPath("from/one.txt")], TagColor.Red);

        await changes.CopyAsync([GetPath("from/one.txt")], GetPath("to"));
        Assert.Equal(2, tags.FindPaths(TagColor.Red).Count);

        await history.UndoAsync();
        await changes.MoveAsync([GetPath("from/one.txt")], GetPath("to"));
        Assert.Equal(TagColor.Red, Assert.Single(tags.Get(GetPath("to/one.txt"))));
        Assert.Empty(tags.Get(GetPath("from/one.txt")));
    }

    [Fact]
    public void ATagKeepsThePathsAsTheyAreInTheFile()
    {
        new FileTags(CreateRepository()).Toggle([@"C:\Não é 'Nome' & É.txt"], TagColor.Purple);

        Assert.Equal(@"C:\Não é 'Nome' & É.txt", Assert.Single(new FileTags(CreateRepository()).FindPaths(TagColor.Purple)));
    }

    public void Dispose() => files.Dispose();

    // Without this folder, the tests would write in the configuration of the person.
    private JsonTagRepository CreateRepository()
    {
        files.CreateFolder("config");
        return new JsonTagRepository(new ConfigurationFolder(files.CreateFolder("app")));
    }

    private string GetPath(string name) => files.GetPath(name);

    private string Read(string name) => File.ReadAllText(GetPath(name));

    private Task<bool> FailsAsync() => FailsAsync(history.UndoAsync);

    private static async Task<bool> FailsAsync(Func<Task> action)
    {
        try
        {
            await action();
            return false;
        }
        catch (IOException)
        {
            return true;
        }
    }
}
