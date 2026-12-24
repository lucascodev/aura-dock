using AuraDock.Domain.Theming.Docking;

namespace AuraDock.Domain.Docking;

public static class Magnifier
{
    public static double GetSize(double distance, DockTheme theme)
    {
        if (distance >= theme.MagnifyRadius) return theme.IconSize;
        var weight = (Math.Cos(Math.PI * distance / theme.MagnifyRadius) + 1) / 2;
        return theme.IconSize + ((theme.EffectiveMagnifiedSize - theme.IconSize) * weight);
    }
}
