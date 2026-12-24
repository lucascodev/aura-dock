using AuraDock.Domain.Theming.Icons;

namespace AuraDock.Domain.Theming;

public sealed record AppearanceTheme
{
    public string FontFamily { get; init; } = "Segoe UI Variable Text, Segoe UI";
    public string AccentColor { get; init; } = "#E4572E";
    public string BorderColor { get; init; } = "#FFFFFF";
    public double BorderThickness { get; init; } = 1;
    public double BorderOpacity { get; init; } = 0.4;
    public double ShadowOpacity { get; init; } = 0.35;
    public IconStyle IconStyle { get; init; } = IconStyle.Original;
    public string IconColor { get; init; } = "#C93F2B";
}
