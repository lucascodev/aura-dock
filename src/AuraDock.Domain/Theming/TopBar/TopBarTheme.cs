namespace AuraDock.Domain.Theming.TopBar;

public sealed record TopBarTheme
{
    public const string AutomaticColor = "auto";

    public BarPlacement Placement { get; init; } = BarPlacement.Top;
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
    public BarDate DateFormat { get; init; } = BarDate.Weekday;
    public bool ShowSeconds { get; init; }
    // Only in the panel with the dock, where the corner is free for it.
    public bool ShowDesktopButton { get; init; } = true;
    public ClockPlacement Clock { get; init; } = ClockPlacement.Right;
}
