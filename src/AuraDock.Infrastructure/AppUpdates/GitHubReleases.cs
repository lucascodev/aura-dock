using System.Net;
using System.Text.Json;
using AuraDock.Domain.AppUpdates;
using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Infrastructure.AppUpdates;

public sealed class GitHubReleases(HttpClient client) : IReleaseSource
{
    private const string LatestAddress = "https://api.github.com/repos/lucascodev/aura-dock/releases/latest";
    private const string HashPrefix = "sha256:";
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    public async Task<AppRelease?> GetLatestAsync()
    {
        using var limit = new CancellationTokenSource(Timeout);
        try
        {
            using var response = await client.GetAsync(LatestAddress, limit.Token).ConfigureAwait(false);
            if (response.StatusCode == HttpStatusCode.NotFound) return null;
            response.EnsureSuccessStatusCode();
            return Read(await response.Content.ReadAsStringAsync(limit.Token).ConfigureAwait(false));
        }
        catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException or IOException or JsonException)
        {
            throw new UpdateFailedException("Não foi possível consultar o GitHub. Verifique a internet e tente de novo.", exception);
        }
    }

    private static AppRelease? Read(string content)
    {
        var release = JsonSerializer.Deserialize<GitHubRelease>(content);
        if (ReleaseVersion.Parse(release?.Tag ?? "") is not { } version) return null;
        var installer = release?.Assets?.FirstOrDefault(asset => asset.Name == $"AuraDock-{version}-win-x64-setup.exe");
        return new AppRelease(version, installer is null ? null : ReadFile(installer));
    }

    private static ReleaseFile? ReadFile(GitHubAsset asset)
    {
        if (asset.Address is null || asset.Digest?.StartsWith(HashPrefix, StringComparison.Ordinal) != true) return null;
        var file = new ReleaseFile(asset.Address, asset.Digest[HashPrefix.Length..], asset.Size);
        return file.IsTrusted ? file : null;
    }
}
