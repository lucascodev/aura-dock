using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing;

internal static class StyleNames
{
    public static IReadOnlyList<(ShellStyle Style, string Name)> All { get; } =
        [(ShellStyle.Mac, "macOS"), (ShellStyle.Gnome, "Linux (GNOME)"), (ShellStyle.Kde, "Linux (KDE)")];
}
