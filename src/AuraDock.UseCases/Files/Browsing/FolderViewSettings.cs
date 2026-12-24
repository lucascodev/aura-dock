using AuraDock.Domain.Files;

namespace AuraDock.UseCases.Files.Browsing;

public sealed record FolderViewSettings
{
    public double Zoom { get; init; } = FolderZoom.Normal;
}
