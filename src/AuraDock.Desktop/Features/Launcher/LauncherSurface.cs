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
    private const double ListWidth = 360;
    private const double TallestMenu = 580;
    private const double MenuGap = 2;

    public static FrameworkElement Create(LauncherView view, ShellTheme theme, GlassRenderer glass) =>
        theme.Launcher.Layout == LauncherLayout.FullScreen ? CreateFullScreen(view, theme, glass) : CreatePanel(view, theme);

    public static Point Place(Size size, ShellTheme theme)
    {
        if (theme.Launcher.Layout == LauncherLayout.FullScreen) return new Point(0, theme.BarRoom);
        var screen = new Size(SystemParameters.PrimaryScreenWidth, SystemParameters.PrimaryScreenHeight);
        var reserved = theme.Dock.Position == DockPosition.Bottom ? theme.Dock.Thickness + (2 * theme.Dock.EdgeDistance) : 0;
        var left = (screen.Width - size.Width) / 2;
        var center = new Point(left, theme.BarRoom + ((screen.Height - theme.BarRoom - reserved - size.Height) / 2));
        return theme.Launcher.Layout switch
        {
            LauncherLayout.List => new Point(left, screen.Height - reserved - size.Height),
            LauncherLayout.Menu when theme.Dock.Position == DockPosition.Bottom => new Point(
                theme.HasPanel ? theme.Dock.EdgeDistance - PopupSurface.ShadowRoom : left,
                screen.Height - reserved - size.Height + PopupSurface.ShadowRoom - MenuGap),
            _ => center
        };
    }

    private static FrameworkElement CreateFullScreen(LauncherView view, ShellTheme theme, GlassRenderer glass)
    {
        var width = SystemParameters.PrimaryScreenWidth;
        var height = SystemParameters.PrimaryScreenHeight - theme.BarRoom;
        var bottomRoom = theme.Dock.Position == DockPosition.Bottom ? theme.Dock.Thickness + 40 : 40;
        view.Margin = new Thickness(0, 44, 0, bottomRoom);
        view.Width = Math.Min(width * 0.86, GetGridWidth(theme.Launcher));
        view.HorizontalAlignment = HorizontalAlignment.Center;

        var surface = new Grid { Width = width, Height = height };
        surface.Children.Add(new Border { Background = glass.CreateBrush(new Rect(0, theme.BarRoom, width, height), theme.Launcher.Blur) ?? Brushes.Black });
        surface.Children.Add(new Border { Background = ThemeColors.ToBrush(theme.Menu.BackgroundColor, theme.Menu.BackgroundOpacity * FullScreenTintFactor) });
        surface.Children.Add(view);
        return surface;
    }

    public static double GetGridWidth(LauncherTheme launcher) => launcher.Columns * launcher.IconSize * CellRatio;

    private static PopupSurface CreatePanel(LauncherView view, ShellTheme theme)
    {
        var height = SystemParameters.PrimaryScreenHeight * 0.6;
        var isMenu = theme.Launcher.Layout == LauncherLayout.Menu;
        view.Width = theme.Launcher.Layout switch
        {
            LauncherLayout.List => ListWidth,
            LauncherLayout.Menu => GetGridWidth(theme.Launcher) + LauncherFilterBar.SidebarWidth,
            _ => GetGridWidth(theme.Launcher)
        };
        view.Height = isMenu ? Math.Min(height, TallestMenu) : height;
        return new PopupSurface(view, theme, isMenu ? 12 : 20);
    }
}
