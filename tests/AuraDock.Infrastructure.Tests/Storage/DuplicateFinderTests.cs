using AuraDock.Infrastructure.Storage.Analysis;
using AuraDock.Infrastructure.Tests.Common;

namespace AuraDock.Infrastructure.Tests.Storage;

public sealed class DuplicateFinderTests : IDisposable
{
    private readonly TemporaryFolder files = new();

    [Fact]
    public async Task ComparesTheWholeContent()
    {
        var content = new string('x', 6_000_000);
        files.CreateFile("a/video.mp4", content);
        files.CreateFile("b/copy.mp4", content);
        files.CreateFile("b/almost.mp4", content[..^1] + "y");

        var group = Assert.Single(await new DuplicateFinder().FindAsync(files.Root, CancellationToken.None));

        Assert.Equal(["copy.mp4", "video.mp4"], group.Files.Select(file => file.Name).Order().ToList());
    }

    public void Dispose() => files.Dispose();
}
