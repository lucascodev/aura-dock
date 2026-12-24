using AuraDock.Domain.Files;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Tests.Files;

public sealed class FileGrouperTests
{
    private static readonly DateTime Now = new(2026, 8, 20, 15, 0, 0);

    [Theory]
    [InlineData("2026-08-21", "Today")]
    [InlineData("2026-08-20", "Today")]
    [InlineData("2026-08-19", "Yesterday")]
    [InlineData("2026-08-13", "Previous 7 days")]
    [InlineData("2026-07-21", "Previous 30 days")]
    [InlineData("2026-07-20", "July")]
    [InlineData("2026-01-01", "January")]
    [InlineData("2025-12-31", "2025")]
    public void GroupsByDate(string day, string group) =>
        Assert.Equal(group, FileGrouper.GetGroup(CreateFile("a.txt", modified: DateTime.Parse(day)), FileGrouping.Modified, Now).Name);

    [Theory]
    [InlineData(0, "Empty")]
    [InlineData(1, "Less than 1 MB")]
    [InlineData(1024 * 1024, "1 MB to 100 MB")]
    [InlineData(100L * 1024 * 1024, "100 MB to 1 GB")]
    [InlineData(1024L * 1024 * 1024, "1 GB or more")]
    public void GroupsBySize(long size, string group) =>
        Assert.Equal(group, FileGrouper.GetGroup(CreateFile("a.txt", size), FileGrouping.Size, Now).Name);

    [Fact]
    public void TheNewestDatesComeFirst()
    {
        FileItem[] files = [CreateFile("old", modified: new DateTime(2020, 1, 1)), CreateFile("may", modified: new DateTime(2026, 5, 1)), CreateFile("last", modified: new DateTime(2025, 5, 1)), CreateFile("june", modified: new DateTime(2026, 6, 1)), CreateFile("now", modified: Now)];

        Assert.Equal(["now", "june", "may", "last", "old"], FileGrouper.Arrange(files, FileGrouping.Modified, Now).Select(entry => entry.Item.Name).ToList());
    }

    [Fact]
    public void FoldersComeBeforeTheTypesAndTheOrderInsideAGroupStays()
    {
        FileItem[] files = [CreateFile("z.png"), CreateFile("b.zip"), CreateFile("a.PNG"), CreateFile("what"), new("folder", @"C:\folder", true, 0, Now)];

        var arranged = FileGrouper.Arrange(files, FileGrouping.Type, Now);

        Assert.Equal(["folder", "z.png", "a.PNG", "b.zip", "what"], arranged.Select(entry => entry.Item.Name).ToList());
        Assert.Equal(["Folders", "Pictures", "Pictures", "Archives", "Others"], arranged.Select(entry => entry.Group).ToList());
    }

    [Fact]
    public void DrivesHaveNoGroup() =>
        Assert.Equal("", FileGrouper.GetGroup(FileItem.ForLocation("C:", @"C:\", ItemKind.Drive), FileGrouping.Size, Now).Name);

    private static FileItem CreateFile(string name, long size = 1, DateTime? modified = null) => new(name, $@"C:\{name}", false, size, modified ?? Now);
}
