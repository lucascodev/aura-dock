using AuraDock.Domain.Terminal.Screen;
using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.UseCases.Terminal.Options;

public sealed record TerminalSettings
{
    public string DefaultProfile { get; init; } = "";
    public string FontFamily { get; init; } = "Cascadia Mono, Consolas";
    public double FontSize { get; init; } = 14;
    public string Scheme { get; init; } = TerminalScheme.All[0].Name;
    public double Opacity { get; init; } = 0.94;
    public CursorShape Cursor { get; init; } = CursorShape.Bar;
    public bool CursorBlinks { get; init; } = true;
    public bool CopiesOnSelect { get; init; }
    public bool OpensFromFiles { get; init; } = true;
    public IReadOnlyList<string> DisabledPlugins { get; init; } = [];
    public IReadOnlyList<TerminalProfile> CustomProfiles { get; init; } = [];

    public bool IsEnabled(string plugin) => !DisabledPlugins.Contains(plugin);

    public TerminalSettings SetEnabled(string plugin, bool isEnabled) => this with
    {
        DisabledPlugins = isEnabled ? DisabledPlugins.Where(id => id != plugin).ToList() : [.. DisabledPlugins.Where(id => id != plugin), plugin]
    };
}
