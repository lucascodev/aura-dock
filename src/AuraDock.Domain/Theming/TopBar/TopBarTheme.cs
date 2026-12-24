namespace AuraDock.Domain.Theming.TopBar;

public sealed record TopBarTheme
{
    public const string AutomaticColor = "auto";

    public BarMenu Menu { get; init; } = BarMenu.System;
    public bool HotCorner { get; init; }
    public double Height { get; init; } = 28;
    public BarBackground Background { get; init; } = BarBackground.Transparent;
    public string BackgroundColor { get; init; } = "#1C1C20";
    public string TextColor { get; init; } = AutomaticColor;
    public double FontSize { get; init; } = 13;
    public bool ShowWindowButtons { get; init; }
    public bool ShowActiveApp { get; init; } = true;
    public bool ShowTray { get; init; } = true;
    public IReadOnlyList<string> HiddenTrayApps { get; init; } = [];
    public bool ShowNetworkAndSound { get; init; } = true;
    public bool ShowSearch { get; init; } = true;
    public bool ShowQuickSettings { get; init; } = true;
    public bool ShowDate { get; init; } = true;
    public bool ShowSeconds { get; init; }
    public ClockPlacement Clock { get; init; } = ClockPlacement.Right;
}
