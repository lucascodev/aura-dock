using AuraDock.Domain.Theming.Docking;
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

    public bool FillsSide => Dock.Position != DockPosition.Bottom
        && (Dock.SideShape == DockSideShape.WholeSide || (Dock.SideShape == DockSideShape.Automatic && Style == ShellStyle.Gnome));

    // A dock that takes the whole side touches the edges, whatever was chosen for the floating one.
    public ShellTheme WithFittedDock() => FillsSide ? this with { Dock = Dock with { EdgeDistance = 0, CornerRadius = 0 } } : this;
}
