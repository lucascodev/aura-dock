namespace AuraDock.UseCases.AppUpdates;

public sealed record UpdateNoticeSettings
{
    // Off until the person asks for it, because nothing reaches the internet by itself.
    public bool IsOn { get; init; }
    public DateTimeOffset? LastSearch { get; init; }
    // Each version is announced once.
    public string AnnouncedVersion { get; init; } = "";
}
