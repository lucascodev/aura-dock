using AuraDock.Domain.Files;

namespace AuraDock.UseCases.Files.Browsing;

public sealed record FolderViewSettings
{
    public const double SmallestPanel = 120;
    public const double LargestPanel = 900;

    public double Zoom { get; init; } = FolderZoom.Normal;
    public FolderLayout Layout { get; init; }
    public FileGrouping Grouping { get; init; }
    public FileSort Sort { get; init; }
    public bool IsReversed { get; init; }
    public bool ShowsInformation { get; init; }
    public double InformationWidth { get; init; } = 250;
    public double TerminalHeight { get; init; } = 220;
}
