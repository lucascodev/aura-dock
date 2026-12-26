using System.IO.Compression;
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

    [Fact]
    public async Task AnExtractionThatFailsLeavesNoHalfOfTheFiles()
    {
        using (var zip = ZipFile.Open(files.GetPath("bad.zip"), ZipArchiveMode.Create))
        {
            foreach (var name in new[] { "good.txt", "../outside.txt" })
            {
                using var writer = new StreamWriter(zip.CreateEntry(name).Open());
                writer.Write("x");
            }
        }
        var failed = false;

        try
        {
            await transfer.ExtractAsync(files.GetPath("bad.zip"), files.Root);
        }
        catch (IOException)
        {
            failed = true;
        }

        Assert.True(failed);
        Assert.Equal(files.GetPath("bad.zip"), Assert.Single(Directory.GetFileSystemEntries(files.Root)));
    }

    [Fact]
    public async Task CopiesAndMovesToAnotherFolder()
    {
        if (!OperatingSystem.IsWindows()) return;
        files.CreateFile("from/copied.txt", "one");
        files.CreateFile("from/moved.txt", "two");
        files.CreateFile("to/other.txt");

        await transfer.CopyAsync([files.GetPath("from/copied.txt")], files.GetPath("to"));
        await transfer.MoveAsync([files.GetPath("from/moved.txt")], files.GetPath("to"));

        Assert.True(File.Exists(files.GetPath("from/copied.txt")));
        Assert.False(File.Exists(files.GetPath("from/moved.txt")));
        Assert.Equal("one", File.ReadAllText(files.GetPath("to/copied.txt")));
        Assert.Equal("two", File.ReadAllText(files.GetPath("to/moved.txt")));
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
