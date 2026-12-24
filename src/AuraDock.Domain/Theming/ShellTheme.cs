using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Input;
using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming.TopBar;
using AuraDock.Domain.Theming.Windowing;

namespace AuraDock.Domain.Theming;

public sealed record ShellTheme
{
    public ShellStyle Style { get; init; } = ShellStyle.Mac;
    public AppearanceTheme Appearance { get; init; } = new();
    public DockTheme Dock { get; init; } = new();
    public AnimationTheme Animation { get; init; } = new();
    public TopBarTheme TopBar { get; init; } = new();
    public HeaderTheme Header { get; init; } = new();
    public SnapTheme Snap { get; init; } = new();
    public MenuTheme Menu { get; init; } = new();
    public LauncherTheme Launcher { get; init; } = new();
    public PanelTheme Panels { get; init; } = new();
    public DesktopTheme Desktop { get; init; } = new();
    public FilesTheme Files { get; init; } = new();
    public ShortcutTheme Shortcuts { get; init; } = new();
    public MouseTheme Mouse { get; init; } = new();

    // Without a dock at the bottom to join, the bar goes back to the top.
    public bool HasPanel => TopBar.Placement == BarPlacement.WithDock && Dock.Position == DockPosition.Bottom;

    public bool FillsSide => Dock.Position != DockPosition.Bottom
        && (Dock.SideShape == DockSideShape.WholeSide || (Dock.SideShape == DockSideShape.Automatic && Style != ShellStyle.Mac));

    public bool FillsEdge => HasPanel || FillsSide;

    // What the bar takes from the top of the screen.
    public double BarRoom => HasPanel ? 0 : TopBar.Height;

    // A dock that takes the whole side touches the edges, whatever was chosen for the floating one.
    // The panel only does it while there is a window against it.
    public ShellTheme WithFittedDock(bool isTouched = false) => FillsSide || (HasPanel && isTouched) ? this with { Dock = Dock with { EdgeDistance = 0, CornerRadius = 0 } } : this;
}
