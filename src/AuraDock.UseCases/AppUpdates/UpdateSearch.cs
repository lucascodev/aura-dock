using AuraDock.Domain.AppUpdates;

namespace AuraDock.UseCases.AppUpdates;

public sealed class UpdateSearch(IReleaseSource source, string currentVersion)
{
    private readonly ReleaseVersion? current = ReleaseVersion.Parse(currentVersion);

    // Null when this is already the newest one.
    public async Task<AppRelease?> FindNewerAsync()
    {
        var latest = await source.GetLatestAsync();
        return latest is not null && current is not null && latest.Version.IsNewerThan(current) ? latest : null;
    }
}
