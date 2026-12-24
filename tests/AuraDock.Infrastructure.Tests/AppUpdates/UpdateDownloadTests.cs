using System.Net;
using System.Security.Cryptography;
using System.Text;
using AuraDock.Infrastructure.AppUpdates;
using AuraDock.Infrastructure.Tests.Common;
using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Infrastructure.Tests.AppUpdates;

public sealed class UpdateDownloadTests
{
    private const string Address = "https://github.com/lucascodev/aura-dock/releases/download/v0.2.0/setup.exe";
    private static readonly byte[] Content = Encoding.UTF8.GetBytes("installer");
    private static readonly string Hash = Convert.ToHexString(SHA256.HashData(Content));

    [Fact]
    public async Task KeepsTheFileThatMatches()
    {
        using var folder = new TemporaryFolder();
        folder.CreateFile("update/old.exe");

        await using var file = await DownloadAsync(folder, new ReleaseFile(Address, Hash.ToLowerInvariant(), Content.Length));

        Assert.Equal(Content, await File.ReadAllBytesAsync(file.Name));
        Assert.Single(Directory.GetFiles(folder.GetPath("update")));
    }

    [Fact]
    public async Task DeletesTheFileThatWasChanged()
    {
        using var folder = new TemporaryFolder();

        Assert.True(await FailsAsync(folder, new ReleaseFile(Address, new string('a', 64), Content.Length)));
        Assert.Empty(Directory.GetFiles(folder.GetPath("update")));
    }

    [Fact]
    public async Task StopsWhenTheFileIsBiggerThanAnnounced()
    {
        using var folder = new TemporaryFolder();

        Assert.True(await FailsAsync(folder, new ReleaseFile(Address, Hash, Content.Length - 1)));
    }

    [Fact]
    public async Task DoesNotEvenAskForAFileFromElsewhere()
    {
        using var folder = new TemporaryFolder();
        var answers = new AnswerStub(HttpStatusCode.OK, Content);

        Assert.True(await FailsAsync(folder, new ReleaseFile("https://example.com/setup.exe", Hash, Content.Length), answers));
        Assert.Equal(0, answers.RequestCount);
    }

    private static async Task<bool> FailsAsync(TemporaryFolder folder, ReleaseFile file, AnswerStub? answers = null)
    {
        try
        {
            await using var result = await DownloadAsync(folder, file, answers);
            return false;
        }
        catch (UpdateFailedException)
        {
            return true;
        }
    }

    private static async Task<FileStream> DownloadAsync(TemporaryFolder folder, ReleaseFile file, AnswerStub? answers = null)
    {
        using var client = new HttpClient(answers ?? new AnswerStub(HttpStatusCode.OK, Content));
        return await new UpdateDownload(client, folder.GetPath("update")).GetAsync(file);
    }
}
