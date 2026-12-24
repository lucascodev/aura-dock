using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;

namespace AuraDock.Desktop.Features.Windowing.Snapping;

internal sealed class SnapPreviewWindow : Window
{
    private const double FillOpacity = 0.2;
    private const double BorderOpacity = 0.7;

    private readonly nint handle;

    public SnapPreviewWindow(ShellTheme theme)
    {
        Title = "Prévia do encaixe";
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ShowInTaskbar = false;
        ShowActivated = false;
        IsHitTestVisible = false;
        Topmost = true;
        Content = new Border
        {
            Margin = new Thickness(4),
            CornerRadius = new CornerRadius(10),
            BorderThickness = new Thickness(2),
            BorderBrush = ThemeColors.ToBrush(theme.Appearance.AccentColor, BorderOpacity),
            Background = ThemeColors.ToBrush(theme.Appearance.AccentColor, FillOpacity)
        };
        handle = new WindowInteropHelper(this).EnsureHandle();
        WindowPlatform.Surfaces.DisableActivation(handle);
    }

    // Goes under the bar, which must stay readable.
    public void ShowAt(ScreenRect bounds, nint bar)
    {
        WindowPlatform.Surfaces.PlaceUnder(handle, bar, bounds);
        if (IsVisible) return;
        Show();
        WindowPlatform.Surfaces.PlaceUnder(handle, bar, bounds);
    }
}
