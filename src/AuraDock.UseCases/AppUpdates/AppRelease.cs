using AuraDock.Domain.AppUpdates;

namespace AuraDock.UseCases.AppUpdates;

// The installer is missing when the release does not have one that can be checked.
public sealed record AppRelease(ReleaseVersion Version, ReleaseFile? Installer)
{
    public string Page => $"https://github.com/lucascodev/aura-dock/releases/tag/v{Version}";
}
