using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Windowing.Surfaces;

internal static class GlassFrame
{
    private const int AcrylicBackdrop = 3;
    private const int RoundedCorners = 2;

    public static void Apply(nint window, bool isDark)
    {
        Set(window, Dwmapi.DarkModeAttribute, isDark ? 1 : 0);
        Set(window, Dwmapi.CornerPreferenceAttribute, RoundedCorners);
        Set(window, Dwmapi.BackdropAttribute, AcrylicBackdrop);
    }

    private static void Set(nint window, int attribute, int value) =>
        Dwmapi.DwmSetWindowAttribute(window, attribute, ref value, sizeof(int));
}
