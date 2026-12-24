using System.Windows;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Icons.Processing;
using AuraDock.UseCases.Terminal.Options;

namespace AuraDock.Desktop.Features.Terminal.Painting;

// What is around a terminal follows its colors, which may be light while the rest of the system is dark.
internal static class TerminalColors
{
    private const double DarkLuminance = 128;

    public static bool IsDark(TerminalSettings settings) => RgbColor.FromHex(TerminalScheme.Find(settings.Scheme).Background).Luminance < DarkLuminance;

    public static void Apply(ResourceDictionary resources, TerminalSettings settings)
    {
        var scheme = TerminalScheme.Find(settings.Scheme);
        var ink = scheme.Foreground;
        var background = RgbColor.FromHex(scheme.Background);
        resources["Ink"] = ThemeColors.ToBrush(ink);
        resources["SidebarFill"] = ThemeColors.ToBrush(ink, 0.05);
        resources["Fill"] = ThemeColors.ToBrush(ink, 0.12);
        resources["Divider"] = ThemeColors.ToBrush(ink, 0.12);
        resources["Panel"] = ThemeColors.ToBrush(background.MixWith(RgbColor.FromHex(ink), 0.08).ToHex());
        resources["TerminalBack"] = ThemeColors.ToBrush(scheme.Background, settings.Opacity);
        resources["TerminalBar"] = ThemeColors.ToBrush(background.MixWith(RgbColor.Black, IsDark(settings) ? 0.4 : 0.09).ToHex(), settings.Opacity);
    }
}
