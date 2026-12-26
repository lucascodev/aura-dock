using AuraDock.Domain.Files;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Tests.Files;

public sealed class FileSorterTests
{
    private static readonly FileItem[] Items = [CreateFolder("a"), CreateFolder("b"), CreateFolder("c"), CreateFile("small.txt", 1), CreateFile("large.txt", 900)];
    private static readonly Dictionary<string, long> Sizes = new() { ["b"] = 500, ["c"] = 20 };

    [Fact]
    public void FoldersThatWereMeasuredComeFromTheLargestToTheSmallest() =>
        Assert.Equal(["b", "c", "a", "large.txt", "small.txt"], Sort(FileSort.Size));

    [Fact]
    public void TheReverseOrderKeepsTheFoldersOnTop() =>
        Assert.Equal(["a", "c", "b", "small.txt", "large.txt"], Sort(FileSort.Size, true));

    [Fact]
    public void TheOtherOrdersIgnoreTheSizeOfTheFolders() =>
        Assert.Equal(["a", "b", "c", "large.txt", "small.txt"], Sort(FileSort.Name));

    [Fact]
    public void TheLastUsedStayInTheOrderInWhichTheyCame()
    {
        Assert.Equal(["a", "b", "c", "small.txt", "large.txt"], Sort(FileSort.Used));
        Assert.Equal(["c", "b", "a", "large.txt", "small.txt"], Sort(FileSort.Used, true));
    }

    private static List<string> Sort(FileSort sort, bool isReversed = false) =>
        FileSorter.Sort(Items, sort, isReversed, item => Sizes.TryGetValue(item.Name, out var size) ? size : null).Select(item => item.Name).ToList();

    private static FileItem CreateFolder(string name) => new(name, $@"C:\{name}", true, 0, default);

    private static FileItem CreateFile(string name, long size) => new(name, $@"C:\{name}", false, size, default);
}
