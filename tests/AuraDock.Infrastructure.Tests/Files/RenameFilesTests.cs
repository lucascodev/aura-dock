using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Renaming;
using AuraDock.Infrastructure.Files.Transfer;
using AuraDock.Infrastructure.Tests.Common;
using AuraDock.UseCases.Files.Changes;
using AuraDock.UseCases.Files.Renaming;

namespace AuraDock.Infrastructure.Tests.Files;

// Real files, because what matters is that none of them is lost.
public sealed class RenameFilesTests : IDisposable
{
    private readonly TemporaryFolder files = new();
    private readonly FileHistory history = new();
    private readonly RenameFiles renaming;

    public RenameFilesTests() => renaming = new RenameFiles(new FileRenamer(), history);

    [Fact]
    public void RenamesAndUndoesAllAtOnce()
    {
        CreateFiles("a.txt", "b.txt");

        Rename(new NumberedNameRule("Trip"), "a.txt", "b.txt");
        Check(("Trip 01.txt", "a.txt"), ("Trip 02.txt", "b.txt"));

        Undo();
        Check(("a.txt", "a.txt"), ("b.txt", "b.txt"));
        Assert.Null(history.Last);
    }

    [Fact]
    public void SwapsNamesWithoutLosingAFile()
    {
        CreateFiles("Trip 01.txt", "Trip 02.txt", "Trip 03.txt");

        Rename(new NumberedNameRule("Trip"), "Trip 02.txt", "Trip 03.txt", "Trip 01.txt");
        Check(("Trip 01.txt", "Trip 02.txt"), ("Trip 02.txt", "Trip 03.txt"), ("Trip 03.txt", "Trip 01.txt"));

        Undo();
        Check(("Trip 01.txt", "Trip 01.txt"), ("Trip 02.txt", "Trip 02.txt"), ("Trip 03.txt", "Trip 03.txt"));
    }

    [Fact]
    public void RenamesAFolderAndWhatIsInsideIt()
    {
        CreateFiles("draft/draft.txt");
        IReadOnlyList<FileItem> items = [new("draft", files.GetPath("draft"), true, 0, default), CreateItem("draft/draft.txt")];

        renaming.Rename(RenamePlan.Create(items, new ReplaceTextRule("draft", "final"), renaming.ReadNames(items)));
        Check(("final/final.txt", "draft/draft.txt"));

        Undo();
        Check(("draft/draft.txt", "draft/draft.txt"));
    }

    [Fact]
    public void ChangesOnlyTheCapitalLetters()
    {
        CreateFiles("trip.txt");

        Rename(new ReplaceTextRule("trip", "Trip"), "trip.txt");

        Assert.Equal("Trip.txt", Path.GetFileName(Assert.Single(Directory.GetFiles(files.Root))));
    }

    [Fact]
    public void WhenOneFailsTheOthersGoBack()
    {
        CreateFiles("a.txt", "b.txt");
        using (File.Open(files.GetPath("b.txt"), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Assert.True(Fails(() => Rename(new NumberedNameRule("Trip"), "a.txt", "b.txt")));
        }

        Check(("a.txt", "a.txt"), ("b.txt", "b.txt"));
        Assert.Null(history.Last);
    }

    [Fact]
    public void WhenOneFailsInASwapNoTemporaryNameStays()
    {
        CreateFiles("Trip 01.txt", "Trip 02.txt");
        using (File.Open(files.GetPath("Trip 01.txt"), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Assert.True(Fails(() => Rename(new NumberedNameRule("Trip"), "Trip 02.txt", "Trip 01.txt")));
        }

        Check(("Trip 01.txt", "Trip 01.txt"), ("Trip 02.txt", "Trip 02.txt"));
    }

    [Fact]
    public void NeverReplacesAFileThatAppearedAfterThePreview()
    {
        CreateFiles("a.txt", "b.txt");
        var plan = Plan(new NumberedNameRule("Trip"), "a.txt", "b.txt");
        files.CreateFile("Trip 02.txt", "new");

        Assert.True(Fails(() => renaming.Rename(plan)));

        Check(("a.txt", "a.txt"), ("b.txt", "b.txt"), ("Trip 02.txt", "new"));
    }

    [Fact]
    public void UndoDoesNotReplaceAFileThatTookTheOldName()
    {
        CreateFiles("a.txt");
        renaming.Rename(CreateItem("a.txt"), "b.txt");
        files.CreateFile("a.txt", "new");

        Assert.True(Fails(Undo));

        Check(("a.txt", "new"), ("b.txt", "a.txt"));
    }

    [Fact]
    public void AnUndoThatCannotWorkDoesNotHoldTheOlderOnes()
    {
        CreateFiles("a.txt", "b.txt");
        renaming.Rename(CreateItem("a.txt"), "c.txt");
        renaming.Rename(CreateItem("b.txt"), "d.txt");
        File.Delete(files.GetPath("d.txt"));

        Assert.True(Fails(Undo));
        Undo();

        Check(("a.txt", "a.txt"));
    }

    [Fact]
    public void UndoesOneAtATimeWhenAskedManyTimesAtOnce()
    {
        CreateFiles("a.txt");
        foreach (var number in Enumerable.Range(0, 10)) renaming.Rename(CreateItem(number == 0 ? "a.txt" : $"{number}.txt"), $"{number + 1}.txt");

        Parallel.For(0, 15, _ => Undo());

        Check(("a.txt", "a.txt"));
        Assert.Null(history.Last);
    }

    [Theory]
    [InlineData("")]
    [InlineData("..")]
    [InlineData("other/a.txt")]
    [InlineData("b.txt")]
    public void RefusesANameThatIsNotValidOrIsTaken(string name)
    {
        CreateFiles("a.txt", "b.txt");

        Assert.True(Fails(() => renaming.Rename(CreateItem("a.txt"), name)));

        Check(("a.txt", "a.txt"), ("b.txt", "b.txt"));
    }

    public void Dispose() => files.Dispose();

    // Each file has its first name inside.
    private void CreateFiles(params string[] names)
    {
        foreach (var name in names) files.CreateFile(name, name);
    }

    private FileItem CreateItem(string name) => new(Path.GetFileName(name), files.GetPath(name), false, 0, default);

    private IReadOnlyList<PlannedRename> Plan(IRenameRule rule, params string[] names)
    {
        var items = names.Select(CreateItem).ToList();
        return RenamePlan.Create(items, rule, renaming.ReadNames(items));
    }

    private void Rename(IRenameRule rule, params string[] names) => renaming.Rename(Plan(rule, names));

    private void Check(params (string Name, string Content)[] expected)
    {
        Assert.Equal(expected.Length, Directory.GetFiles(files.Root, "*", SearchOption.AllDirectories).Length);
        foreach (var (name, content) in expected) Assert.Equal(content, File.ReadAllText(files.GetPath(name)));
    }

    private void Undo() => history.UndoAsync().GetAwaiter().GetResult();

    private static bool Fails(Action action)
    {
        try
        {
            action();
            return false;
        }
        catch (IOException)
        {
            return true;
        }
    }
}
