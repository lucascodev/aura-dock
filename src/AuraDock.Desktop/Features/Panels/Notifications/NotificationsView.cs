using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Notifications;

namespace AuraDock.Desktop.Features.Panels.Notifications;

internal sealed class NotificationsView : DockPanel
{
    private const int VisiblePerApp = 2;

    private readonly NotificationFeed feed;
    private readonly PopupBrushes brushes;
    private readonly IconLoader icons;
    private readonly Action<AppNotification> open;
    private readonly Action openSettings;
    private readonly AppearanceTheme iconAppearance = new() { IconStyle = IconStyle.Original };
    private readonly StackPanel content = new();
    private readonly HashSet<string> expanded = [];
    private readonly HoverButton clear;

    public NotificationsView(NotificationFeed feed, PopupBrushes brushes, IconLoader icons, double maximumHeight, Action<AppNotification> open, Action openSettings)
    {
        this.feed = feed;
        this.brushes = brushes;
        this.icons = icons;
        this.open = open;
        this.openSettings = openSettings;
        clear = PanelButton.Create(T("Clear all"), brushes, feed.Clear);

        var header = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
        SetDock(clear, System.Windows.Controls.Dock.Right);
        header.Children.Add(clear);
        header.Children.Add(new TextBlock { Text = T("Notifications"), FontSize = 16, FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center });
        SetDock(header, System.Windows.Controls.Dock.Top);
        Children.Add(header);
        Children.Add(new ScrollViewer { Content = content, MaxHeight = maximumHeight, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });

        Loaded += (_, _) => feed.Changed += Render;
        Unloaded += (_, _) => feed.Changed -= Render;
        Render();
    }

    private void Render()
    {
        content.Children.Clear();
        clear.Visibility = feed.Notifications.Count > 0 ? Visibility.Visible : Visibility.Hidden;
        if (feed.Access != NotificationAccess.Allowed)
        {
            ShowAccessMessage();
            return;
        }
        if (feed.Notifications.Count == 0) content.Children.Add(CreateMessage(T("No new notifications")));
        foreach (var group in NotificationGroup.Create(feed.Notifications)) AddGroup(group);
    }

    private void ShowAccessMessage()
    {
        content.Children.Add(CreateMessage(feed.Access switch
        {
            NotificationAccess.Denied => T("Windows did not allow the notifications to be read. Turn on the access in Privacy and security > Notifications."),
            NotificationAccess.Unavailable => T("This Windows did not allow the notifications to be read."),
            _ => T("Loading notifications…")
        }));
        if (feed.Access == NotificationAccess.Denied) content.Children.Add(PanelButton.Create(T("Open settings"), brushes, openSettings));
    }

    private void AddGroup(NotificationGroup group)
    {
        content.Children.Add(CreateHeading(group));
        var isExpanded = expanded.Contains(group.AppName);
        foreach (var notification in group.Notifications.Take(isExpanded ? int.MaxValue : VisiblePerApp)) content.Children.Add(CreateCard(notification));

        var remaining = group.Notifications.Count - VisiblePerApp;
        if (remaining <= 0) return;
        var toggle = PanelButton.Create(isExpanded ? T("Show less") : T($"{remaining} more"), brushes, () =>
        {
            if (!expanded.Remove(group.AppName)) expanded.Add(group.AppName);
            Render();
        });
        toggle.HorizontalAlignment = HorizontalAlignment.Left;
        toggle.Margin = new Thickness(0, 0, 0, 6);
        content.Children.Add(toggle);
    }

    private DockPanel CreateHeading(NotificationGroup group)
    {
        var heading = new DockPanel { Margin = new Thickness(2, 8, 0, 6) };
        if (group.AppTarget.Length > 0)
        {
            var icon = new Image { Width = 20, Height = 20, Margin = new Thickness(0, 0, 8, 0) };
            icons.Load(group.AppTarget, iconAppearance, artwork => icon.Source = artwork.Scaled.Get(icon.Width * VisualTreeHelper.GetDpi(icon).DpiScaleX));
            heading.Children.Add(icon);
        }
        var dismiss = CreateDismiss(() => feed.Remove(group.Notifications));
        SetDock(dismiss, System.Windows.Controls.Dock.Right);
        heading.Children.Add(dismiss);
        heading.Children.Add(new TextBlock { Text = group.AppName, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis });
        return heading;
    }

    private HoverButton CreateCard(AppNotification notification)
    {
        var texts = new StackPanel();
        texts.Children.Add(new TextBlock { Text = NotificationTimeFormatter.Format(notification.ReceivedAt, DateTime.Now), FontSize = 12, Opacity = 0.65 });
        texts.Children.Add(new TextBlock { Text = notification.Title, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
        if (notification.Body.Length > 0) texts.Children.Add(new TextBlock { Text = notification.Body, FontSize = 13, Opacity = 0.8, TextWrapping = TextWrapping.Wrap, MaxHeight = 56, TextTrimming = TextTrimming.CharacterEllipsis });

        var layout = new DockPanel { Margin = new Thickness(12, 9, 8, 10) };
        var dismiss = CreateDismiss(() => feed.Remove([notification]));
        dismiss.VerticalAlignment = VerticalAlignment.Top;
        SetDock(dismiss, System.Windows.Controls.Dock.Right);
        layout.Children.Add(dismiss);
        layout.Children.Add(texts);
        return new HoverButton(layout, brushes.Fill, brushes.FillHover, 10, () => open(notification)) { Margin = new Thickness(0, 0, 0, 6) };
    }

    private HoverButton CreateDismiss(Action execute)
    {
        var glyph = new TextBlock { Text = "\uE711", FontFamily = GlyphText.Family, FontSize = 10, Margin = new Thickness(6) };
        return new HoverButton(glyph, Brushes.Transparent, brushes.FillHover, 11, execute) { ToolTip = T("Dismiss"), VerticalAlignment = VerticalAlignment.Center };
    }

    private static TextBlock CreateMessage(string text) =>
        new() { Text = text, Opacity = 0.7, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center, Margin = new Thickness(8, 14, 8, 14) };
}
