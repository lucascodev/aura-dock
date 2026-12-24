namespace AuraDock.Domain.Theming.Panels;

public sealed record MenuTheme
{
    public double CornerRadius { get; init; } = 12;
    public string BackgroundColor { get; init; } = "#2B2B30";
    public double BackgroundOpacity { get; init; } = 0.62;
    public string TextColor { get; init; } = "#FFFFFF";
    public double RowPadding { get; init; } = 6;
    public PopupEntrance Entrance { get; init; } = PopupEntrance.Grow;
    public int EntranceDurationMs { get; init; } = 160;
}
