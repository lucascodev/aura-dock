using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.Panels.Focus;
using AuraDock.Desktop.Features.Panels.Notifications;
using AuraDock.Domain.Common.Languages;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Notifications;

namespace AuraDock.Desktop.Features.Panels.Calendar;

internal static class CalendarPanel
{
    private const double Padding = 14;
    private const double CalendarRoom = 440;
    private const double MinimumNotificationRoom = 160;

    public static FrameworkElement Create(
        ShellTheme theme,
        FocusSession focus,
        NotificationFeed feed,
        IconLoader icons,
        Action<AppNotification> openNotification,
        Action openNotificationSettings)
    {
        if (theme.Panels.Layout == PanelLayout.SideBySide) return CreateSideBySide(theme, focus, feed, icons, openNotification, openNotificationSettings);
        var brushes = new PopupBrushes(theme);
        var width = theme.Panels.Width - (2 * Padding);
        var panel = new StackPanel();

        if (theme.Panels.ShowNotifications)
        {
            var room = Math.Max(MinimumNotificationRoom, PrimaryScreen.Height - theme.BarRoom - CalendarRoom - theme.Dock.Thickness);
            var notifications = new NotificationsView(feed, brushes, icons, room, openNotification, openNotificationSettings) { Width = width };
            // The two cards overlap their shadow margins to sit close together.
            panel.Children.Add(new PopupSurface(notifications, theme, Padding, theme.Panels.CornerRadius) { Margin = new Thickness(PopupSurface.ShadowRoom, PopupSurface.ShadowRoom, PopupSurface.ShadowRoom, 10) });
        }

        var calendar = new StackPanel { Width = width };
        calendar.Children.Add(new CalendarView(theme, brushes));
        if (theme.Panels.ShowFocusTimer) calendar.Children.Add(new FocusView(focus, brushes));
        var surface = new PopupSurface(calendar, theme, Padding, theme.Panels.CornerRadius);
        if (theme.Panels.ShowNotifications) surface.Margin = new Thickness(PopupSurface.ShadowRoom, 0, PopupSurface.ShadowRoom, PopupSurface.ShadowRoom);
        panel.Children.Add(surface);
        return panel;
    }

    private static PopupSurface CreateSideBySide(ShellTheme theme, FocusSession focus, NotificationFeed feed, IconLoader icons, Action<AppNotification> openNotification, Action openNotificationSettings)
    {
        const double calendarWidth = 280;
        const double notificationRoom = 420;
        var brushes = new PopupBrushes(theme);
        var today = DateTime.Today;
        var calendar = new StackPanel { Width = calendarWidth };
        calendar.Children.Add(new TextBlock { Text = today.ToString("dddd", Translator.Culture), Opacity = 0.7, FontWeight = FontWeights.SemiBold });
        calendar.Children.Add(new TextBlock { Text = today.ToString(T("MMMM d, yyyy"), Translator.Culture), FontSize = 20, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 14) });
        calendar.Children.Add(new Border { Background = brushes.Fill, CornerRadius = new CornerRadius(Math.Min(12, theme.Menu.CornerRadius)), Padding = new Thickness(12), Child = new CalendarView(theme, brushes) });
        if (theme.Panels.ShowFocusTimer) calendar.Children.Add(new FocusView(focus, brushes));

        var columns = new StackPanel { Orientation = Orientation.Horizontal };
        if (theme.Panels.ShowNotifications)
        {
            columns.Children.Add(new NotificationsView(feed, brushes, icons, notificationRoom, openNotification, openNotificationSettings) { Width = theme.Panels.Width });
            columns.Children.Add(new Border { Width = 1, Background = brushes.Divider, Margin = new Thickness(16, 0, 16, 0) });
        }
        columns.Children.Add(calendar);
        return new PopupSurface(columns, theme, 18, theme.Panels.CornerRadius);
    }
}
