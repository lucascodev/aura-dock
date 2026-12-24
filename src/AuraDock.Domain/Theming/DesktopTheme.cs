using AuraDock.Domain.DesktopArea.Grid;

namespace AuraDock.Domain.Theming;

public sealed record DesktopTheme
{
    public bool Enabled { get; init; } = true;
    public bool ShowWidgets { get; init; } = true;
    public double IconSize { get; init; } = 64;
    public double FontSize { get; init; } = 13;
    public double Spacing { get; init; } = 12;
    public DesktopSide Side { get; init; } = DesktopSide.Right;
    public DesktopOrder Order { get; init; } = DesktopOrder.Free;
    public bool UseStacks { get; init; }
    public string TextColor { get; init; } = "#FFFFFF";
}
