using AuraDock.Domain.Files;
using AuraDock.Infrastructure.Files.Details;
using AuraDock.Infrastructure.Tests.Common;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Infrastructure.Tests.Files;

public sealed class MeasureSelectionTests : IDisposable
{
    private readonly TemporaryFolder files = new();
    private readonly MeasureSelection measure = new(new FileTools());

    [Fact]
    public async Task AddsTheContentOfTheFoldersAndTheFiles()
    {
        files.CreateFile("photos/beach/one.txt", "12345");
        files.CreateFile("photos/two.txt", "123");
        files.CreateFile("notes.txt", "12");

        var size = await MeasureAsync(Folder("photos"), File("notes.txt", 2));

        Assert.Equal(10, size.Bytes);
        Assert.Equal(3, size.Files);
        Assert.Equal(2, size.Folders);
        Assert.Equal(0, size.Unread);
    }

    [Fact]
    public async Task ShowsTheLargestItemsFirst()
    {
        files.CreateFile("small/file.txt", "1");
        files.CreateFile("large/file.txt", "123456");

        var size = await MeasureAsync(Folder("small"), File("middle.txt", 3), Folder("large"));

        Assert.Equal(["large", "middle.txt", "small"], size.Largest.Select(item => item.Name).ToList());
    }

    [Fact]
    public async Task DoesNotCountTwiceWhatIsInsideASelectedFolder()
    {
        files.CreateFile("photos/beach/one.txt", "12345");

        var size = await MeasureAsync(Folder("photos"), Folder("photos/beach"), File("photos/beach/one.txt", 5));

        Assert.Equal(5, size.Bytes);
        Assert.Equal(1, size.Files);
        Assert.Equal(2, size.Folders);
    }

    [Fact]
    public async Task AFolderThatIsGoneDoesNotHideTheOthers()
    {
        files.CreateFile("photos/one.txt", "12345");

        var size = await MeasureAsync(Folder("missing"), Folder("photos"));

        Assert.Equal(5, size.Bytes);
        Assert.Equal(1, size.Unread);
    }

    public void Dispose() => files.Dispose();

    private Task<SelectionSize> MeasureAsync(params FileItem[] items) => measure.ExecuteAsync(items, null, CancellationToken.None);

    private FileItem Folder(string path) => new(Path.GetFileName(path), files.GetPath(path).Replace('/', '\\'), true, 0, default);

    private FileItem File(string path, long size) => new(Path.GetFileName(path), files.GetPath(path).Replace('/', '\\'), false, size, default);
}
