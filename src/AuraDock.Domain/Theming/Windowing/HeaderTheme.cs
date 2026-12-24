using AuraDock.Domain.Windowing.Headers;

namespace AuraDock.Domain.Theming.Windowing;

public sealed record HeaderTheme
{
    public const string AutomaticColor = "auto";

    public bool Enabled { get; init; } = true;
    public WindowButtonStyle Buttons { get; init; } = WindowButtonStyle.Colors;
    public bool ReplaceAppButtons { get; init; } = true;
    public string BackgroundColor { get; init; } = AutomaticColor;
    public string TextColor { get; init; } = AutomaticColor;
    public double FontSize { get; init; } = 13;
    public bool ShowTitle { get; init; } = true;
    public IReadOnlyList<string> ExcludedApps { get; init; } = [];
    public IReadOnlyList<string> UnpinnedApps { get; init; } = ["claude"];

    public bool Covers(WindowHeader header) =>
        Covers(header.ProcessName) && (header.Coverage == HeaderCoverage.Full || ReplaceAppButtons);

    public bool Covers(string processName) => Enabled && !ExcludedApps.Contains(processName, StringComparer.OrdinalIgnoreCase);

    public HeaderTheme Exclude(string processName) =>
        ExcludedApps.Contains(processName, StringComparer.OrdinalIgnoreCase) ? this : this with { ExcludedApps = [.. ExcludedApps, processName] };
}
