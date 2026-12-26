using System.Formats.Tar;
using System.IO.Compression;
using System.Text;
using AuraDock.Infrastructure.Files.Transfer;
using AuraDock.Infrastructure.Tests.Common;

namespace AuraDock.Infrastructure.Tests.Files.Archives;

// The real library of Windows. In a version that does not have these formats there is nothing to test.
public sealed class ArchiveExtractionTests : IDisposable
{
    private static readonly DateTimeOffset Date = new(2020, 5, 17, 10, 30, 0, TimeSpan.Zero);

    private readonly TemporaryFolder files = new();
    private readonly FileTransfer transfer = new();
    private readonly bool isAvailable;

    public ArchiveExtractionTests() => isAvailable = transfer.CanExtract("a.7z");

    [Fact]
    public async Task TheFilesComeWithTheirNamesInAnyLanguage()
    {
        if (!isAvailable) return;
        CreateSample("Férias 日本.7z", SampleArchives.Plain);

        var target = await ExtractAsync("Férias 日本.7z");

        Assert.Equal(files.GetPath("Férias 日本"), target);
        Assert.Equal("hello", Read(target, "pasta/nota.txt"));
        Assert.Equal("mundo", Read(target, "日本 é.txt"));
    }

    [Fact]
    public async Task ATarKeepsTheDatesAndTheFoldersThatAreEmpty()
    {
        if (!isAvailable) return;
        CreateTar("site.tar.gz", File("./ação/página.html", "<p>"), new PaxTarEntry(TarEntryType.Directory, "vazia/"));

        var target = await ExtractAsync("site.tar.gz");

        Assert.Equal(files.GetPath("site"), target);
        Assert.Equal("<p>", Read(target, "ação/página.html"));
        Assert.Equal(Date.UtcDateTime, System.IO.File.GetLastWriteTimeUtc(Path.Combine(target, "ação", "página.html")));
        Assert.True(Directory.Exists(Path.Combine(target, "vazia")));
    }

    [Theory]
    [InlineData("../outside.txt")]
    [InlineData(@"ok\..\..\outside.txt")]
    public async Task AFileThatAsksToLeaveTheFolderIsRefused(string name)
    {
        if (!isAvailable) return;
        CreateTar("bad.tar", File("good.txt", "x"), File(name, "x"));

        await FailsAndLeavesNothingAsync("bad.tar");
    }

    [Fact]
    public async Task ALinkIsLeftOutAndNothingGoesThroughIt()
    {
        if (!isAvailable) return;
        files.CreateFolder("outside");
        CreateTar("link.tar", new PaxTarEntry(TarEntryType.SymbolicLink, "door") { LinkName = files.GetPath("outside") }, File("door/in.txt", "x"));

        var target = await ExtractAsync("link.tar");

        Assert.Empty(Directory.GetFiles(files.GetPath("outside")));
        Assert.Equal("x", Read(target, "door/in.txt"));
    }

    [Fact]
    public async Task ItemsThatWindowsWouldMixAreAllKept()
    {
        if (!isAvailable) return;
        CreateTar("names.tar", File("Read.txt", "one"), File("read.txt", "two"), File("read.txt", "newer"), File("a.txt:b", "c"), new PaxTarEntry(TarEntryType.HardLink, "same.txt") { LinkName = "read.txt" });

        var target = await ExtractAsync("names.tar");

        Assert.Equal("one", Read(target, "Read.txt"));
        Assert.Equal("newer", Read(target, "read 2.txt"));
        Assert.Equal("newer", Read(target, "same.txt"));
        Assert.Equal("c", Read(target, "a.txt_b"));
    }

    [Theory]
    [InlineData(SampleArchives.Locked)]
    [InlineData(SampleArchives.LockedWithNames)]
    public async Task AFileWithAPasswordSaysSo(string sample)
    {
        if (!isAvailable) return;
        CreateSample("locked.7z", sample);

        Assert.True((await FailsAndLeavesNothingAsync("locked.7z")).Contains("password", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ADamagedFileLeavesNothingBehind()
    {
        if (!isAvailable) return;
        var whole = Convert.FromBase64String(SampleArchives.Plain);
        System.IO.File.WriteAllBytes(files.GetPath("cut.7z"), whole[..^20]);

        await FailsAndLeavesNothingAsync("cut.7z");
        System.IO.File.Delete(files.GetPath("cut.7z"));
        files.CreateFile("text.rar", "this is not a rar");
        await FailsAndLeavesNothingAsync("text.rar");
    }

    [Fact]
    public async Task ADividedFileNeedsAllOfItsParts()
    {
        if (!isAvailable) return;
        files.CreateFile("trip.part2.rar");

        Assert.True((await FailsAndLeavesNothingAsync("trip.part2.rar")).Contains("part", StringComparison.Ordinal));
    }

    [Fact]
    public async Task TheMarkOfTheInternetGoesToTheFiles()
    {
        if (!isAvailable) return;
        const string mark = "[ZoneTransfer]\r\nZoneId=3\r\n";
        CreateSample("tool.7z", SampleArchives.Plain);
        System.IO.File.WriteAllText(files.GetPath("tool.7z") + ":Zone.Identifier", mark);

        var target = await ExtractAsync("tool.7z");

        Assert.Equal(mark, System.IO.File.ReadAllText(Path.Combine(target, "pasta", "nota.txt") + ":Zone.Identifier"));
    }

    [Fact]
    public void OtherFilesAreNotOffered()
    {
        Assert.True(transfer.CanExtract("a.zip"));
        Assert.False(transfer.CanExtract("a.txt"));
        Assert.False(transfer.CanExtract("a.iso"));
    }

    public void Dispose() => files.Dispose();

    private static PaxTarEntry File(string name, string content) =>
        new(TarEntryType.RegularFile, name) { DataStream = new MemoryStream(Encoding.UTF8.GetBytes(content)), ModificationTime = Date };

    private static string Read(string folder, string name) => System.IO.File.ReadAllText(Path.Combine(folder, name));

    private Task<string> ExtractAsync(string name) => transfer.ExtractAsync(files.GetPath(name), files.Root);

    private void CreateSample(string name, string content) => System.IO.File.WriteAllBytes(files.GetPath(name), Convert.FromBase64String(content));

    private void CreateTar(string name, params PaxTarEntry[] entries)
    {
        using var file = System.IO.File.Create(files.GetPath(name));
        using Stream content = name.EndsWith(".gz", StringComparison.Ordinal) ? new GZipStream(file, CompressionLevel.Fastest) : file;
        using var writer = new TarWriter(content);
        foreach (var entry in entries) writer.WriteEntry(entry);
    }

    private async Task<string> FailsAndLeavesNothingAsync(string name)
    {
        try
        {
            await ExtractAsync(name);
        }
        catch (IOException exception)
        {
            Assert.Equal(files.GetPath(name), Assert.Single(Directory.GetFileSystemEntries(files.Root)));
            return exception.Message;
        }
        throw new InvalidOperationException($"{name} was extracted.");
    }
}
