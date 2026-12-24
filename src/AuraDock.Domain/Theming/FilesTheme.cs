namespace AuraDock.Domain.Theming;

public sealed record FilesTheme
{
    public ColorMode Mode { get; init; } = ColorMode.Dark;
    public double BackgroundOpacity { get; init; } = 0.78;
    public string FolderColor { get; init; } = "#3FA2F7";
    public double IconSize { get; init; } = 72;
    public bool ShowHidden { get; init; }
    public bool ShowTransfers { get; init; } = true;
    public IReadOnlyList<string> Favorites { get; init; } = [];
}
