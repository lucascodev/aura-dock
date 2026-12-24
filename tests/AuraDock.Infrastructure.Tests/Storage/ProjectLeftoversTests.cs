using AuraDock.Infrastructure.Storage.Cleaning;
using AuraDock.Infrastructure.Tests.Common;

namespace AuraDock.Infrastructure.Tests.Storage;

public sealed class ProjectLeftoversTests : IDisposable
{
    private static readonly string Large = new('x', 2_000_000);

    private readonly TemporaryFolder files = new();
    private readonly ProjectLeftovers leftovers = new();

    [Fact]
    public async Task DeletesOnlyWhatTheProjectMakesAgain()
    {
        files.CreateFile("app/package.json", "{}");
        var source = files.CreateFile("app/src/main.js");
        files.CreateFile("app/node_modules/library/index.js", Large);
        files.CreateFile("tool/bin/tool.exe", Large);

        var found = Assert.Single(await leftovers.FindAsync([files.Root], CancellationToken.None));
        Assert.Equal(("app", "node_modules"), (found.Project, found.Name));

        Assert.Equal(0, await leftovers.DeleteAsync(found));
        Assert.False(Directory.Exists(files.GetPath("app/node_modules")));
        Assert.True(File.Exists(source));
        Assert.True(File.Exists(files.GetPath("tool/bin/tool.exe")));
    }

    [Fact]
    public async Task ChecksAgainBeforeDeleting()
    {
        var project = files.CreateFile("app/package.json", "{}");
        files.CreateFile("app/node_modules/library/index.js", Large);
        var found = Assert.Single(await leftovers.FindAsync([files.Root], CancellationToken.None));

        File.Delete(project);
        var isRefused = false;
        try
        {
            await leftovers.DeleteAsync(found);
        }
        catch (InvalidOperationException)
        {
            isRefused = true;
        }

        Assert.True(isRefused);
        Assert.True(Directory.Exists(files.GetPath("app/node_modules")));
    }

    public void Dispose() => files.Dispose();
}
