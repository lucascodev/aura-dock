using System.Windows;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Windowing;

internal static class OpenWindows
{
    public static void Apply(ShellTheme theme)
    {
        foreach (var window in Application.Current.Windows.OfType<IThemedWindow>().ToList()) window.Apply(theme);
    }
}
