using AuraDock.Domain.Files;
using AuraDock.Infrastructure.Files.Details;
using AuraDock.Infrastructure.Tests.Common;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Infrastructure.Tests.Files;

public sealed class MeasureFoldersTests : IDisposable
{
    private readonly TemporaryFolder files = new();
    private readonly MeasureFolders measure = new(new FileTools());

    [Fact]
    public async Task TellsEachFolderAsItIsReadyAndGoesOnAfterOneThatIsGone()
    {
        files.CreateFile("large/inside/file.txt", "123456");
        files.CreateFile("small/file.txt", "1");
        var sizes = new List<(string, long?)>();

        await foreach (var (folder, bytes) in measure.ExecuteAsync([Folder("small"), Folder("missing"), Folder("large")], CancellationToken.None)) sizes.Add((folder.Name, bytes));

        Assert.Equal([("small", 1), ("missing", null), ("large", 6)], sizes);
    }

    [Fact]
    public async Task StopsBetweenTwoFolders()
    {
        files.CreateFolder("one");
        files.CreateFolder("two");
        using var cancellation = new CancellationTokenSource();
        var ready = 0;
        var isStopped = false;

        try
        {
            await foreach (var _ in measure.ExecuteAsync([Folder("one"), Folder("two")], cancellation.Token))
            {
                ready++;
                cancellation.Cancel();
            }
        }
        catch (OperationCanceledException)
        {
            isStopped = true;
        }

        Assert.True(isStopped);
        Assert.Equal(1, ready);
    }

    public void Dispose() => files.Dispose();

    private FileItem Folder(string name) => new(name, files.GetPath(name), true, 0, default);
}
