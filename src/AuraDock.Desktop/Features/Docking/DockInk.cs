using AuraDock.Domain.Theming.Docking;
using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.Desktop.Features.Docking;

// What is drawn over the dock is dark when the dock itself is light.
internal static class DockInk
{
    private const string Dark = "#2E2E32";
    private const string Light = "#FFFFFF";
    private const double LightLuminance = 150;
    private const double SolidOpacity = 0.6;

    public static string GetColor(DockTheme dock) => RgbColor.FromHex(dock.TintColor).Luminance > LightLuminance && dock.TintOpacity > SolidOpacity ? Dark : Light;
}
