using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Animations;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming.TopBar;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Panels.Focus;

internal sealed class ToastWindow : Window
{
    private static readonly TimeSpan VisibleTime = TimeSpan.FromSeconds(6);

    private ToastWindow(string title, string message, ShellTheme theme, Action? open)
    {
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        SizeToContent = SizeToContent.WidthAndHeight;
        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        Foreground = ThemeColors.ToBrush(theme.Menu.TextColor);

        var content = new StackPanel { Width = 280 };
        content.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.Bold, FontSize = 14 });
        content.Children.Add(new TextBlock { Text = message, FontSize = 13, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) });
        var surface = new PopupSurface(content, theme, 14);
        Content = surface;

        surface.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        var room = SystemParameters.PrimaryScreenWidth - surface.DesiredSize.Width;
        // Messages appear under the clock when it is in the center.
        Left = theme.TopBar.Clock == ClockPlacement.Center && !theme.HasPanel ? room / 2 : room;
        Top = theme.HasPanel ? SystemParameters.PrimaryScreenHeight - theme.Dock.Thickness - (2 * theme.Dock.EdgeDistance) - surface.DesiredSize.Height : theme.BarRoom;
        MouseLeftButtonUp += (_, _) =>
        {
            Close();
            open?.Invoke();
        };
        Loaded += (_, _) => PopupAnimator.Play(surface, theme.Menu, false);
    }

    public static void Show(string title, string message, ShellTheme theme, Action? open = null)
    {
        var toast = new ToastWindow(title, message, theme, open);
        WindowPlatform.Surfaces.DisableActivation(new WindowInteropHelper(toast).EnsureHandle());
        var timer = new DispatcherTimer { Interval = VisibleTime };
        timer.Tick += (_, _) => toast.Close();
        toast.Closed += (_, _) => timer.Stop();
        toast.Show();
        timer.Start();
    }
}
