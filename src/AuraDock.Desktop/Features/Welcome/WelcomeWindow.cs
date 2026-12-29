using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;

namespace AuraDock.Desktop.Features.Welcome;

internal sealed class WelcomeWindow : GlassWindow
{
    private const double WindowWidth = 600;
    private const double LargestHeight = 760;
    private const double ScreenMargin = 48;
    private const double MarkSize = 72;

    private readonly WelcomeServices services;
    private readonly Button hiding = PillButton.Create("", () => { });

    public WelcomeWindow(WelcomeServices services, ShellTheme theme, Action<SettingsPage> showSettings) : base(T("Welcome"), theme, false)
    {
        WindowIdentity.Set(this, OwnApp.Welcome);
        this.services = services;
        // Marking it changes the answer, and the order of the parts depends on it.
        var isAfterUpdate = services.Opening.IsAfterUpdate;
        services.Opening.MarkSeen();

        Width = WindowWidth;
        SizeToContent = SizeToContent.Height;
        MaxHeight = Math.Min(LargestHeight, PrimaryScreen.WorkArea.Height - ScreenMargin);
        ApplyCards(theme);

        var content = new StackPanel { Margin = new Thickness(24, 4, 24, 12) };
        content.Children.Add(CreateTitle(isAfterUpdate));
        RowCards.Fill(content, CreateRows(new WelcomeRows(services, showSettings), isAfterUpdate));

        var footer = CreateFooter();
        DockPanel.SetDock(footer, System.Windows.Controls.Dock.Bottom);
        var body = new DockPanel();
        body.Children.Add(footer);
        body.Children.Add(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = content });
        SetBody(body);
    }

    protected override void OnThemeChanged(ShellTheme theme) => ApplyCards(theme);

    // The cards are the ones of the settings, which change with the style.
    private void ApplyCards(ShellTheme theme) => PreferencesLook.For(theme).Apply(Resources, theme);

    // Who has just updated wants to know what changed, and who has just installed wants to know where to start.
    private static IEnumerable<PreferenceRow> CreateRows(WelcomeRows rows, bool isAfterUpdate) => isAfterUpdate
        ? [.. rows.CreateNews(), .. rows.CreateOptions(), .. rows.CreateFirstSteps()]
        : [.. rows.CreateFirstSteps(), .. rows.CreateOptions(), .. rows.CreateNews()];

    private StackPanel CreateTitle(bool isAfterUpdate)
    {
        var title = new StackPanel { Margin = new Thickness(0, 0, 0, 8) };
        title.Children.Add(new Image { Source = BrandMark.Image, Width = MarkSize, Height = MarkSize, Margin = new Thickness(0, 0, 0, 12) });
        title.Children.Add(new TextBlock { Text = isAfterUpdate ? T("Aura Dock was updated") : T("Welcome to Aura Dock"), FontSize = 24, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap });
        title.Children.Add(new TextBlock { Text = T($"Version {services.Version}"), FontSize = 13, Opacity = 0.65, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 2, 0, 0) });
        return title;
    }

    private Border CreateFooter()
    {
        hiding.Click += (_, _) => ChangeHiding();
        hiding.Margin = new Thickness(0);
        ShowHiding();
        var close = PillButton.Create(T("Close"), Close, true);
        close.Margin = new Thickness(0);
        DockPanel.SetDock(close, System.Windows.Controls.Dock.Right);

        var buttons = new DockPanel { LastChildFill = false };
        buttons.Children.Add(close);
        buttons.Children.Add(hiding);
        var footer = new Border { Child = buttons, Padding = new Thickness(24, 12, 24, 16), BorderThickness = new Thickness(0, 1, 0, 0) };
        footer.SetResourceReference(Border.BorderBrushProperty, "Divider");
        return footer;
    }

    // Asking not to see it again also closes it. Opened later from the settings, the same button brings it back.
    private void ChangeHiding()
    {
        services.Opening.IsHidden = !services.Opening.IsHidden;
        if (services.Opening.IsHidden) Close();
        else ShowHiding();
    }

    private void ShowHiding() => hiding.Content = services.Opening.IsHidden ? T("Show it after each update") : T("Do not show again");
}
