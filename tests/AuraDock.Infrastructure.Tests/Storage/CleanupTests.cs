using AuraDock.Infrastructure.Storage.Cleaning;
using AuraDock.Infrastructure.Tests.Common;

namespace AuraDock.Infrastructure.Tests.Storage;

public sealed class CleanupTests : IDisposable
{
    private readonly TemporaryFolder files = new();
    private readonly TrashStub trash = new();

    [Fact]
    public async Task RemovesTheCacheAndNothingAroundIt()
    {
        files.CreateFile("cache/a/b/old.bin", "123");
        var important = files.CreateFile("documents/important.txt");

        var result = await CreateCleanup(TimeSpan.Zero).CleanAsync(["cache"]);

        Assert.Equal(3L, result.FreedBytes);
        Assert.True(Directory.Exists(files.GetPath("cache")));
        Assert.False(Directory.Exists(files.GetPath("cache/a")));
        Assert.True(File.Exists(important));
        Assert.False(trash.WasEmptied);
    }

    [Fact]
    public async Task NeverFollowsALink()
    {
        files.CreateFile("cache/old.bin");
        var important = files.CreateFile("documents/important.txt");
        if (!files.TryCreateLink("cache/link", files.GetPath("documents"))) return;

        await CreateCleanup(TimeSpan.Zero).CleanAsync(["cache"]);

        Assert.True(File.Exists(important));
    }

    [Fact]
    public async Task KeepsWhatIsRecent()
    {
        var recent = files.CreateFile("cache/recent.bin");

        await CreateCleanup(TimeSpan.FromDays(1)).CleanAsync(["cache"]);

        Assert.True(File.Exists(recent));
    }

    [Fact]
    public async Task EmptiesTheTrashOnlyWhenAsked()
    {
        await CreateCleanup(TimeSpan.Zero).CleanAsync(["trash"]);

        Assert.True(trash.WasEmptied);
    }

    public void Dispose() => files.Dispose();

    private Cleanup CreateCleanup(TimeSpan minimumAge) => new(trash, [new CleanupTarget("cache", "Cache", "", files.GetPath("cache"), minimumAge, true)], TimeProvider.System);
}
