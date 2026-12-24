using AuraDock.Infrastructure.Files.Transfer;
using AuraDock.Infrastructure.Tests.Common;

namespace AuraDock.Infrastructure.Tests.Files;

public sealed class FileTransferTests : IDisposable
{
    private readonly TemporaryFolder files = new();
    private readonly FileTransfer transfer = new();

    [Fact]
    public async Task AFolderComesBackFromAZip()
    {
        files.CreateFile("project/docs/note.txt", "hello");
        await transfer.CompressAsync([files.GetPath("project")], files.Root);

        await transfer.ExtractAsync(files.GetPath("project.zip"), files.Root);

        Assert.Equal("hello", File.ReadAllText(files.GetPath("project 2/project/docs/note.txt")));
    }

    // The mark is a hidden part of the file that only the disks of Windows have.
    [Fact]
    public async Task ExtractedFilesKeepTheMarkOfTheInternet()
    {
        if (!OperatingSystem.IsWindows()) return;
        const string mark = "[ZoneTransfer]\r\nZoneId=3\r\n";
        files.CreateFile("tool/run.txt");
        await transfer.CompressAsync([files.GetPath("tool")], files.Root);
        File.WriteAllText(files.GetPath("tool.zip") + ":Zone.Identifier", mark);

        await transfer.ExtractAsync(files.GetPath("tool.zip"), files.Root);

        Assert.Equal(mark, File.ReadAllText(files.GetPath("tool 2/tool/run.txt") + ":Zone.Identifier"));
    }

    public void Dispose() => files.Dispose();
}
