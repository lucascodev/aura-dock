using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Launcher;

internal static class LauncherSurface
{
    private const double FullScreenTintFactor = 0.55;
    private const double CellRatio = 2.2;

    public static FrameworkElement Create(LauncherView view, ShellTheme theme, GlassRenderer glass) =>
        theme.Launcher.Layout == LauncherLayout.FullScreen ? CreateFullScreen(view, theme, glass) : CreatePanel(view, theme);

    public static Point Place(Size size, ShellTheme theme)
    {
        if (theme.Launcher.Layout == LauncherLayout.FullScreen) return new Point(0, theme.TopBar.Height);
        var left = (SystemParameters.PrimaryScreenWidth - size.Width) / 2;
        var reserved = theme.Dock.Position == DockPosition.Bottom ? theme.Dock.Thickness + (2 * theme.Dock.EdgeDistance) : 0;
        return new Point(left, SystemParameters.PrimaryScreenHeight - reserved - size.Height);
    }

    private static FrameworkElement CreateFullScreen(LauncherView view, ShellTheme theme, GlassRenderer glass)
    {
        var width = SystemParameters.PrimaryScreenWidth;
        var height = SystemParameters.PrimaryScreenHeight - theme.TopBar.Height;
        var bottomRoom = theme.Dock.Position == DockPosition.Bottom ? theme.Dock.Thickness + 40 : 40;
        view.Margin = new Thickness(0, 44, 0, bottomRoom);
        view.Width = Math.Min(width * 0.86, GetGridWidth(theme.Launcher));
        view.HorizontalAlignment = HorizontalAlignment.Center;

        var surface = new Grid { Width = width, Height = height };
        surface.Children.Add(new Border { Background = glass.CreateBrush(new Rect(0, theme.TopBar.Height, width, height), theme.Launcher.Blur) ?? Brushes.Black });
        surface.Children.Add(new Border { Background = ThemeColors.ToBrush(theme.Menu.BackgroundColor, theme.Menu.BackgroundOpacity * FullScreenTintFactor) });
        surface.Children.Add(view);
        return surface;
    }

    public static double GetGridWidth(LauncherTheme launcher) => launcher.Columns * launcher.IconSize * CellRatio;

    private static PopupSurface CreatePanel(LauncherView view, ShellTheme theme)
    {
        var isList = theme.Launcher.Layout == LauncherLayout.List;
        view.Width = isList ? 360 : GetGridWidth(theme.Launcher);
        view.Height = SystemParameters.PrimaryScreenHeight * 0.6;
        return new PopupSurface(view, theme, 20);
    }
}
