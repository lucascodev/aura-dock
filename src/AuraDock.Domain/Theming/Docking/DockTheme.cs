using AuraDock.Domain.Theming.Icons;

namespace AuraDock.Domain.Theming.Docking;

public sealed record DockTheme
{
    public DockPosition Position { get; init; } = DockPosition.Bottom;
    public DockSideShape SideShape { get; init; } = DockSideShape.Automatic;
    public double IconSize { get; init; } = 50;
    public bool Magnify { get; init; } = true;
    public double MagnifiedSize { get; init; } = 84;
    public double MagnifyRadius { get; init; } = 150;
    public double IconSpacing { get; init; } = 4;
    public double CornerRadius { get; init; } = 24;
    public double EdgeDistance { get; init; } = 5;
    public double Blur { get; init; } = 45;
    public string TintColor { get; init; } = "#FFFFFF";
    public double TintOpacity { get; init; } = 0.22;
    public IconShape IconShape { get; init; } = IconShape.Rounded;
    public IndicatorStyle Indicator { get; init; } = IndicatorStyle.Dot;
    public bool LauncherAtEnd { get; init; }
    public bool ShowLabels { get; init; } = true;
    public ManyWindowsAction ManyWindows { get; init; } = ManyWindowsAction.Choose;
    public bool ShowRunningApps { get; init; } = true;
    public bool ShowMinimizedWindows { get; init; } = true;
    public bool ShowRecycleBin { get; init; } = true;
    public bool AutoHide { get; init; }

    public double EffectiveMagnifiedSize => Magnify ? Math.Max(IconSize, MagnifiedSize) : IconSize;
    public double Thickness => IconSize + 18;
}
