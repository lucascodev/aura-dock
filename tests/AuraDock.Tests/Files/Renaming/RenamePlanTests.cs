using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Renaming;

namespace AuraDock.Tests.Files.Renaming;

public sealed class RenamePlanTests
{
    private const string Folder = @"C:\photos";

    [Fact]
    public void ReplacesTheTextInEveryName() =>
        Assert.Equal(["plan final.txt", "final 2.txt"], Rename(new ReplaceTextRule("draft", "final"), "plan draft.txt", "Draft 2.txt"));

    [Fact]
    public void AddsTextAroundTheNameAndNotAfterTheExtension() =>
        Assert.Equal(["2026 beach v2.jpg"], Rename(new AddTextRule("2026 ", " v2"), "beach.jpg"));

    [Fact]
    public void NumbersInTheOrderOfTheItems() =>
        Assert.Equal(["Trip 01.jpg", "Trip 02.png"], Rename(new NumberedNameRule("Trip"), "b.jpg", "a.png"));

    [Fact]
    public void ManyItemsHaveNumbersOfTheSameLength()
    {
        var names = Rename(new NumberedNameRule("Trip"), [.. Enumerable.Range(1, 100).Select(number => $"{number}.jpg")]);

        Assert.Equal("Trip 001.jpg", names[0]);
        Assert.Equal("Trip 100.jpg", names[99]);
    }

    [Fact]
    public void NeverChangesTheExtension() => Assert.Equal(["photo.jpg"], Rename(new ReplaceTextRule("jpg", "png"), "photo.jpg"));

    [Fact]
    public void AFolderHasNoExtension()
    {
        var folder = new FileItem("v1.0", $@"{Folder}\v1.0", true, 0, default);

        Assert.Equal("v1.0 old", Plan(new AddTextRule("", " old"), [folder]).Single().NewName);
    }

    [Fact]
    public void WithoutTextNothingChanges()
    {
        IRenameRule[] rules = [new ReplaceTextRule("", "x"), new AddTextRule("", ""), new NumberedNameRule("")];

        Assert.All(rules, rule => Assert.False(Plan(rule, [CreateFile("a.txt")]).Single().HasChange));
    }

    [Fact]
    public void ShowsTheNameThatWindowsWouldGive()
    {
        var folder = new FileItem("notes", $@"{Folder}\notes", true, 0, default);

        Assert.Equal("notes old", Plan(new AddTextRule("", " old. "), [folder]).Single().NewName);
    }

    [Theory]
    [InlineData("a/b")]
    [InlineData("..\\a")]
    [InlineData("a:b")]
    [InlineData("a\nb")]
    public void RefusesANameThatWindowsDoesNotAccept(string name) =>
        Assert.Equal(RenameProblem.InvalidName, Plan(new NumberedNameRule(name), [CreateFile("a.txt")]).Single().Problem);

    [Fact]
    public void RefusesToLeaveOnlyTheExtension() =>
        Assert.Equal(RenameProblem.InvalidName, Plan(new ReplaceTextRule("draft", ""), [CreateFile("draft.txt")]).Single().Problem);

    [Fact]
    public void RefusesANameThatIsTooLong() =>
        Assert.Equal(RenameProblem.InvalidName, Plan(new AddTextRule(new string('a', 252), ""), [CreateFile("a.txt")]).Single().Problem);

    [Fact]
    public void RefusesTwoItemsWithTheSameName()
    {
        var plan = Plan(new ReplaceTextRule("1", ""), [CreateFile("a1.txt"), CreateFile("A11.txt")]);

        Assert.All(plan, rename => Assert.Equal(RenameProblem.RepeatedName, rename.Problem));
    }

    [Fact]
    public void RefusesTheNameOfAnItemThatStays()
    {
        var plan = Plan(new ReplaceTextRule("draft", "final"), [CreateFile("draft.txt"), CreateFile("final.txt")]);

        Assert.Equal([RenameProblem.RepeatedName, RenameProblem.None], plan.Select(rename => rename.Problem).ToList());
    }

    [Fact]
    public void RefusesANameThatTheFolderAlreadyHas() =>
        Assert.Equal(RenameProblem.TakenName, Plan(new ReplaceTextRule("draft", "final"), [CreateFile("draft.txt")], "FINAL.txt").Single().Problem);

    [Fact]
    public void AcceptsTheNameOfAnItemThatIsAlsoChanging()
    {
        var plan = Plan(new NumberedNameRule("Trip"), [CreateFile("Trip 02.jpg"), CreateFile("Trip 01.jpg")]);

        Assert.All(plan, rename => Assert.Equal(RenameProblem.None, rename.Problem));
    }

    [Fact]
    public void AcceptsChangingOnlyTheCapitalLetters()
    {
        var rename = Plan(new ReplaceTextRule("trip", "Trip"), [CreateFile("trip.jpg")]).Single();

        Assert.True(rename.HasChange);
        Assert.Equal(RenameProblem.None, rename.Problem);
    }

    [Fact]
    public void TheSameNameInAnotherFolderIsNotAProblem()
    {
        var other = new FileItem("a1.txt", @"C:\other\a1.txt", false, 0, default);
        var plan = Plan(new ReplaceTextRule("1", ""), [CreateFile("a1.txt"), other]);

        Assert.All(plan, rename => Assert.Equal(RenameProblem.None, rename.Problem));
    }

    private static FileItem CreateFile(string name) => new(name, $@"{Folder}\{name}", false, 0, default);

    private static IReadOnlyList<string> Rename(IRenameRule rule, params string[] names) =>
        Plan(rule, [.. names.Select(CreateFile)]).Select(rename => rename.NewName).ToList();

    private static IReadOnlyList<PlannedRename> Plan(IRenameRule rule, IReadOnlyList<FileItem> items, params string[] others)
    {
        var names = items.GroupBy(RenamePlan.GetFolder).ToDictionary(
            folder => folder.Key,
            folder => (IReadOnlySet<string>)folder.Select(item => item.Name).Concat(others).ToHashSet(StringComparer.OrdinalIgnoreCase));
        return RenamePlan.Create(items, rule, names);
    }
}
