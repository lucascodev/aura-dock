using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.UseCases.Icons.Processing;
using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.Desktop.Features.Terminal.Tabs;

internal static class ShellBadge
{
    private const double Size = 18;
    private const double LightLuminance = 160;

    public static Border Create(TerminalProfile profile) => new()
    {
        Width = Size,
        Height = Size,
        CornerRadius = new CornerRadius(5),
        Background = ThemeColors.ToBrush(profile.Color),
        VerticalAlignment = VerticalAlignment.Center,
        Child = new TextBlock
        {
            Text = GetSymbol(profile),
            FontFamily = new FontFamily("Cascadia Mono, Consolas"),
            FontSize = 10,
            FontWeight = FontWeights.Bold,
            Foreground = RgbColor.FromHex(profile.Color).Luminance > LightLuminance ? ThemeColors.ToBrush("#2A2105") : Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        }
    };

    private static string GetSymbol(TerminalProfile profile) => profile.Shell switch
    {
        ShellKind.PowerShell => ">_",
        ShellKind.Cmd => "C:",
        ShellKind.Bash => "$",
        _ => profile.Name.Length > 0 ? profile.Name[..1].ToUpperInvariant() : ">"
    };
}
