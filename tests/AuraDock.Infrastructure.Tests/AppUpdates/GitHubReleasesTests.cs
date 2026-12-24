using System.Net;
using System.Text;
using AuraDock.Infrastructure.AppUpdates;
using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Infrastructure.Tests.AppUpdates;

public sealed class GitHubReleasesTests
{
    private const string Address = "https://github.com/lucascodev/aura-dock/releases/download/v0.2.0/AuraDock-0.2.0-win-x64-setup.exe";
    private static readonly string Digest = "sha256:" + new string('a', 64);

    [Fact]
    public async Task ReadsTheInstallerOfTheRelease()
    {
        var release = await ReadAsync(HttpStatusCode.OK, CreateAnswer(Address, Digest));

        Assert.Equal("0.2.0", release!.Version.ToString());
        Assert.Equal(new ReleaseFile(Address, new string('a', 64), 10), release.Installer);
    }

    [Theory]
    [InlineData("https://example.com/AuraDock-0.2.0-win-x64-setup.exe", true)]
    [InlineData(Address, false)]
    public async Task LeavesOutAnInstallerItCannotTrust(string address, bool hasDigest)
    {
        var release = await ReadAsync(HttpStatusCode.OK, CreateAnswer(address, hasDigest ? Digest : ""));

        Assert.NotNull(release);
        Assert.Null(release!.Installer);
    }

    [Fact]
    public async Task NothingPublishedIsNotAFailure() => Assert.Null(await ReadAsync(HttpStatusCode.NotFound, "{}"));

    [Theory]
    [InlineData(HttpStatusCode.Forbidden, "{}")]
    [InlineData(HttpStatusCode.OK, "<html>")]
    public async Task SaysWhenThereIsNoAnswer(HttpStatusCode status, string content)
    {
        var hasFailed = false;
        try
        {
            await ReadAsync(status, content);
        }
        catch (UpdateFailedException)
        {
            hasFailed = true;
        }
        Assert.True(hasFailed);
    }

    private static async Task<AppRelease?> ReadAsync(HttpStatusCode status, string content)
    {
        using var client = new HttpClient(new AnswerStub(status, Encoding.UTF8.GetBytes(content)));
        return await new GitHubReleases(client).GetLatestAsync();
    }

    private static string CreateAnswer(string address, string digest) =>
        $$"""{"tag_name":"v0.2.0","assets":[{"name":"AuraDock-0.2.0-win-x64.zip","size":5},{"name":"AuraDock-0.2.0-win-x64-setup.exe","browser_download_url":"{{address}}","digest":"{{digest}}","size":10}]}""";
}
