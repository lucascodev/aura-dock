using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.TopBar;

// Feels the corner of the screen when there is no bar at the top to do it.
internal sealed class HotCornerWindow : Window
{
    private const double Side = 2;
    private const double HitTestOpacity = 0.004;

    private bool isNeeded;
    private bool isSuspended;

    public HotCornerWindow()
    {
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = ThemeColors.ToBrush("#000000", HitTestOpacity);
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        MinWidth = MinHeight = 0;
        Width = Height = Side;
        Left = Top = 0;
        MouseEnter += (_, _) => Reached?.Invoke();
    }

    public event Action? Reached;

    public void Apply(ShellTheme theme)
    {
        isNeeded = theme.HasPanel && theme.TopBar.HotCorner;
        UpdateVisibility();
    }

    // The corner belongs to the app in full screen.
    public void Suspend(bool suspends)
    {
        isSuspended = suspends;
        UpdateVisibility();
    }

    private void UpdateVisibility()
    {
        var shows = isNeeded && !isSuspended;
        if (shows == IsVisible) return;
        if (shows)
        {
            WindowPlatform.Surfaces.DisableActivation(new WindowInteropHelper(this).EnsureHandle());
            Show();
        }
        else Hide();
    }
}
