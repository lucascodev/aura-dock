namespace AuraDock.Domain.Theming.Panels;

public sealed record PanelTheme
{
    public bool Enabled { get; init; } = true;
    public PanelLayout Layout { get; init; } = PanelLayout.Stacked;
    public TileStyle Tiles { get; init; } = TileStyle.Modules;
    // Without a value, the panels have the corners of the menus.
    public double? CornerRadius { get; init; }
    public double Width { get; init; } = 340;
    public DayMarker Today { get; init; } = DayMarker.Circle;
    public bool ShowNotifications { get; init; } = true;
    public bool ShowMedia { get; init; } = true;
    public bool ShowFocusTimer { get; init; } = true;
    public int QuickSettingsColumns { get; init; } = 2;
}
